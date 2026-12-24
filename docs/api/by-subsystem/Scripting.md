# API 参考 · Scripting

> 源码目录 `Scripting` 下 23 个 C# 文件、227 个类型声明、1016 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 23 |
| 类型声明 | 227 |
| 公开/受保护成员 | 1016 |
| 带 XML/行注释的类型 | 133 |
| 源码行数（含注释与空行） | 11028 |
| 涉及命名空间 | 3 |

---

## 本组命名空间

- `YamaEngine.Scripting` — 206 个类型
- `YamaEngine.Scripting.Abi` — 18 个类型
- `YamaEngine.Scripting.Generated` — 3 个类型

## 类型与成员

### 源文件 `YamaEngine/Scripting/Abi/FixedStepClock.cs`

该文件 99 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Scripting.Abi.FixedStepClock`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/Abi/FixedStepClock.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Scripting.Abi`
- 源码注释摘要：summary> / 确定性固定步长时钟：脚本 _physics_process 的**唯一入口**（第二十五轮指定）。 / 为什么不再用仓库里已有的两套：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const double DefaultFixedDeltaTime = 1.0 / 60.0` | 24 | summary>默认物理步长：1/60 秒。</summary> |
| `const int DefaultMaxStepsPerTick = 8` | 26 | summary>默认单帧最多步数，防止「死亡螺旋」。</summary> |
| `double FixedDeltaTime` | 30 |  |
| `int MaxStepsPerTick` | 31 |  |
| `double AccumulatorSeconds` | 32 |  |
| `long TotalSteps` | 33 |  |
| `long ClampedTicks` | 35 | summary>单帧步数触顶、超额累计被丢弃的次数。</summary> |
| `double DroppedSeconds` | 37 | summary>因触顶被丢弃的累计秒数（可观测，不静默吞掉）。</summary> |
| `long RejectedTicks` | 39 | summary>被拒绝的非法帧 delta（NaN / Infinity / 负数）次数。</summary> |
| `double TotalFixedTime` | 40 |  |
| `FixedStepClock(double fixedDeltaTime = DefaultFixedDeltaTime,` | 42 |  |
| `int Advance(double frameDeltaSeconds)` | 59 | summary> |
| `void Reset()` | 90 |  |

### 源文件 `YamaEngine/Scripting/Abi/LifecycleHooks.cs`

该文件 59 行；下列 2 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Scripting.Abi.IScriptLifecycle`

- 类别：`public interface`
- 声明位置：`YamaEngine/Scripting/Abi/LifecycleHooks.cs:7`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting.Abi`
- 源码注释摘要：summary>对齐 Godot 3 的 _ready / _process / _physics_process / _exit_tree 生命周期。</summary>

#### `YamaEngine.Scripting.Abi.LifecycleDispatcher`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/Abi/LifecycleHooks.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Scripting.Abi`
- 源码注释摘要：summary>生命周期调度器：单个脚本抛错被隔离，不中断整帧循环（硬约束 4）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Register(IScriptLifecycle script)` | 22 |  |
| `bool Unregister(IScriptLifecycle script)` | 28 |  |
| `int Count` | 34 |  |
| `int DispatchReady()` | 36 |  |
| `int DispatchProcess(double deltaSeconds)` | 37 |  |
| `int DispatchPhysics(double deltaSeconds)` | 38 |  |
| `int DispatchDestroy()` | 39 |  |
| `IReadOnlyList<Exception> Errors` | 41 |  |

### 源文件 `YamaEngine/Scripting/Abi/NodeRef.cs`

该文件 50 行；下列 2 个类型声明。
文件级 using（3）：`System`, `System.Collections.Concurrent`, `System.Threading`

#### `YamaEngine.Scripting.Abi.NodeRef`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Scripting/Abi/NodeRef.cs:8`
- 继承/泛型尾缀：`: IEquatable<NodeRef>`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Scripting.Abi`
- 源码注释摘要：summary>节点的不透明句柄。脚本只持有 Id，不持有原生指针（硬约束 2）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong Id` | 10 |  |
| `bool IsValid` | 11 |  |
| `NodeRef(ulong id)` | 13 |  |
| `bool Equals(NodeRef other)` | 14 |  |
| `override bool Equals(object? obj)` | 15 |  |
| `override int GetHashCode()` | 16 |  |
| `override string ToString()` | 17 |  |

#### `YamaEngine.Scripting.Abi.NodeHandleTable`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/Abi/NodeRef.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Scripting.Abi`
- 源码注释摘要：summary>句柄表：把脚本可见的 NodeRef 映射到引擎对象，支持释放与批量清空。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NodeRef Register(object target)` | 26 |  |
| `bool TryResolve(NodeRef node, out object? target)` | 35 |  |
| `bool Release(NodeRef node)` | 46 |  |
| `int Count` | 47 |  |
| `void Clear()` | 48 |  |

### 源文件 `YamaEngine/Scripting/Abi/PropertyBag.cs`

该文件 141 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Reflection`

#### `YamaEngine.Scripting.Abi.PropertyBag`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/Abi/PropertyBag.cs:8`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Scripting.Abi`
- 源码注释摘要：summary>脚本实例的键值状态；热重载时按 key 迁移，不依赖实例引用（硬约束 3）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 13 |  |
| `void Set(string key, ScriptVariant value)` | 15 |  |
| `ScriptVariant Get(string key, ScriptVariant fallback)` | 21 |  |
| `bool TryGet(string key, out ScriptVariant value)` | 27 |  |
| `bool Remove(string key)` | 33 |  |
| `IReadOnlyList<string> Keys` | 39 |  |
| `IDictionary<string, ScriptVariant> Snapshot()` | 44 |  |
| `PropertyBag Clone()` | 49 |  |
| `static int Migrate(PropertyBag previous, PropertyBag current)` | 57 | summary>把旧状态迁移到新实例：只补新实例里尚不存在的键，返回迁移条数。</summary> |
| `static PropertyBag CaptureFrom(object instance)` | 73 | summary>反射抓取带 [ScriptSerializeField] 的字段与可读属性。</summary> |
| `int ApplyTo(object instance)` | 99 | summary>把状态写回带 [ScriptSerializeField] 的字段与可写属性。</summary> |

### 源文件 `YamaEngine/Scripting/Abi/ScriptBinding.cs`

该文件 48 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Scripting.Abi.ScriptBinding`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/Abi/ScriptBinding.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Scripting.Abi`
- 源码注释摘要：summary> / 脚本绑定门面：把节点句柄、属性状态、信号、生命周期与注册表组合成唯一入口。 / 对应 docs/SCRIPTING_ABI_SPEC.md 的 L2 绑定 ABI 层。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TypeName` | 15 |  |
| `NodeRef Node` | 16 |  |
| `PropertyBag Properties` | 17 |  |
| `SignalBus Signals` | 18 |  |
| `LifecycleDispatcher Lifecycle` | 19 |  |
| `ScriptBinding(string typeName, NodeRef node, NodeHandleTable handles, ScriptRegistry registry)` | 21 |  |
| `bool TryResolveNode(out object? target)` | 32 |  |
| `object Instantiate()` | 34 |  |
| `PropertyBag CaptureState()` | 37 | summary>热重载前捕获状态。</summary> |
| `int RestoreState(PropertyBag previous)` | 40 | summary>热重载后迁移状态：只补新实例里缺失的键（硬约束 3）。</summary> |
| `IReadOnlyDictionary<string, ScriptVariant> DescribeState()` | 42 |  |

### 源文件 `YamaEngine/Scripting/Abi/ScriptRegistry.cs`

该文件 46 行；下列 2 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Scripting.Abi.ScriptDescriptor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/Abi/ScriptRegistry.cs:6`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting.Abi`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TypeName` | 8 |  |
| `Func<ScriptBinding, object> Factory` | 9 |  |
| `ScriptDescriptor(string typeName, Func<ScriptBinding, object> factory)` | 10 |  |

#### `YamaEngine.Scripting.Abi.ScriptRegistry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/Abi/ScriptRegistry.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Scripting.Abi`
- 源码注释摘要：summary>类型名 → 工厂，供场景反序列化时按名还原脚本实例。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Register(string typeName, Func<ScriptBinding, object> factory)` | 22 |  |
| `ScriptDescriptor? Find(string typeName)` | 29 |  |
| `object Create(string typeName, ScriptBinding binding)` | 35 |  |
| `IReadOnlyList<string> TypeNames` | 43 |  |
| `int Count` | 44 |  |

### 源文件 `YamaEngine/Scripting/Abi/ScriptSerializeFieldAttribute.cs`

该文件 12 行；下列 1 个类型声明。
文件级 using（1）：`System`

#### `YamaEngine.Scripting.Abi.ScriptSerializeFieldAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/Abi/ScriptSerializeFieldAttribute.cs:7`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting.Abi`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Key` | 9 |  |
| `ScriptSerializeFieldAttribute(string? key = null)` | 10 |  |

### 源文件 `YamaEngine/Scripting/Abi/ScriptVariant.cs`

该文件 96 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Globalization`

#### `YamaEngine.Scripting.Abi.ScriptVariant`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/Abi/ScriptVariant.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Scripting.Abi`
- 源码注释摘要：summary> / 脚本绑定 ABI 的值载体。所有跨边界数据都装箱为 <see cref="ScriptVariant"/>， / 脚本层不得直接持有引擎内部类型或非托管内存（SCRIPTING_ABI_SPEC.md 硬约束 1、2）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly ScriptVariant Null = new ScriptVariant(ScriptVariantKind.Null, null)` | 13 |  |
| `ScriptVariantKind Kind` | 15 |  |
| `object? Value` | 16 |  |
| `static ScriptVariant From(bool value)` | 24 |  |
| `static ScriptVariant From(int value)` | 25 |  |
| `static ScriptVariant From(long value)` | 26 |  |
| `static ScriptVariant From(float value)` | 27 |  |
| `static ScriptVariant From(double value)` | 28 |  |
| `static ScriptVariant From(string value)` | 29 |  |
| `static ScriptVariant From(System.Numerics.Vector2 value)` | 30 |  |
| `static ScriptVariant From(System.Numerics.Vector3 value)` | 31 |  |
| `static ScriptVariant From(System.Numerics.Vector4 value)` | 32 |  |
| `static ScriptVariant From(NodeRef value)` | 33 |  |
| `static ScriptVariant From(IReadOnlyList<ScriptVariant> value)` | 34 |  |
| `static ScriptVariant From(IReadOnlyDictionary<string, ScriptVariant> value)` | 35 |  |
| `static ScriptVariant FromObject(object? value)` | 38 | summary>把反射/脚本返回的普通 CLR 对象规整为 ABI 值；无法识别时保留为 Object。</summary> |
| `bool TryGet<T>(out T value)` | 57 |  |
| `bool AsBool(bool fallback = false)` | 68 |  |
| `int AsInt32(int fallback = 0)` | 70 |  |
| `double AsDouble(double fallback = 0.0)` | 79 |  |
| `string AsString(string fallback = "")` | 88 |  |
| `override string ToString()` | 90 |  |

### 源文件 `YamaEngine/Scripting/Abi/ScriptVariantKind.cs`

该文件 22 行；下列 1 个类型声明。

#### `YamaEngine.Scripting.Abi.ScriptVariantKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/Scripting/Abi/ScriptVariantKind.cs:4`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting.Abi`
- 源码注释摘要：summary>ABI 边界上允许传递的值类型。跨程序集/脚本域只暴露这些种类。</summary>

### 源文件 `YamaEngine/Scripting/Abi/SignalBus.cs`

该文件 91 行；下列 2 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Threading`

#### `YamaEngine.Scripting.Abi.SignalSubscription`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Scripting/Abi/SignalBus.cs:7`
- 继承/泛型尾缀：`: IEquatable<SignalSubscription>`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Scripting.Abi`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong Id` | 9 |  |
| `string Signal` | 10 |  |
| `SignalSubscription(ulong id, string signal)` | 11 |  |
| `bool Equals(SignalSubscription other)` | 12 |  |
| `override bool Equals(object? obj)` | 13 |  |
| `override int GetHashCode()` | 14 |  |

#### `YamaEngine.Scripting.Abi.SignalBus`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/Abi/SignalBus.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Scripting.Abi`
- 源码注释摘要：summary>信号总线：订阅/取消/触发，单个处理器抛错不影响其它处理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong Id` | 22 |  |
| `Action<IReadOnlyList<ScriptVariant>> Handler = null!` | 23 |  |
| `bool OneShot` | 24 |  |
| `SignalSubscription Connect(string signal, Action<IReadOnlyList<ScriptVariant>> handler, bool oneShot = false)` | 32 |  |
| `bool Disconnect(SignalSubscription subscription)` | 50 |  |
| `int Emit(string signal, params ScriptVariant[] args)` | 62 |  |
| `IReadOnlyList<Exception> Errors` | 81 |  |
| `int SubscriberCount(string signal)` | 86 |  |

### 源文件 `YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs`

该文件 181 行；下列 2 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.IO`

#### `YamaEngine.Scripting.Abi.YamaScriptBindingLoadResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Scripting.Abi`
- 源码注释摘要：summary> / 一次项目加载的结果。所有失败都显式进 Errors，宿主可据此 fail-closed； / 不吞异常、不静默跳过、不谎报挂载。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<ScriptBinding> Bindings` | 26 |  |
| `IReadOnlyList<object> Instances` | 27 |  |
| `IReadOnlyList<string> Errors` | 28 |  |
| `IReadOnlyList<string> LoadedFiles` | 29 |  |
| `int RegisteredLifecycleCount` | 30 |  |
| `bool IsClean` | 33 | summary>无错误且至少成功加载一个声明，才算干净。</summary> |

#### `YamaEngine.Scripting.Abi.YamaScriptBindingLoader`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting.Abi`
- 源码注释摘要：summary> / 运行时加载器：把项目 Content/Scripts/*.yscript 还原成一批 L2 绑定 ABI 对象。 / 这是第二十三轮补上的「声明 → 运行时」入口。第二十二轮只做到

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string DeclarationExtension = ".yscript"` | 51 |  |
| `const string DefaultScriptsFolder = "Content/Scripts"` | 52 |  |
| `static YamaScriptBindingLoadResult LoadProject(` | 54 |  |
| `static YamaScriptBindingLoadResult LoadProject(` | 64 | summary>用项目契约里的 scriptBinding 目录加载。</summary> |

### 源文件 `YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs`

该文件 301 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.Numerics`, `System.Text.Json`

#### `YamaEngine.Scripting.Abi.YamaScriptDeclaration`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Scripting.Abi`
- 源码注释摘要：summary> / YAMA 声明式脚本绑定：把 Content/Scripts/*.yscript 的 JSON 声明还原成 / 已实现的 L2 绑定 ABI 对象（ScriptBinding / PropertyBag / NodeRef）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string SchemaId = "yama.script-binding.v1"` | 21 |  |
| `string Schema` | 35 |  |
| `string TypeName` | 36 |  |
| `IReadOnlyDictionary<string, ScriptVariant> Properties` | 37 |  |
| `IReadOnlyList<string> DeclaredSignals` | 39 |  |
| `IReadOnlyList<string> LifecycleHooks` | 41 |  |
| `string Note` | 43 |  |
| `string TargetObjectName` | 46 | summary>startupScene 里真实存在的场景对象 Name；加载器据此解析节点。</summary> |
| `string TargetObjectId` | 48 | summary>可选；填了则必须与同一对象的 Id 一致（门禁校验）。</summary> |
| `static bool TryParse(string json, out YamaScriptDeclaration? declaration,` | 53 | summary>严格解析；任何不合法都返回 false 并给出原因，绝不吞异常。</summary> |
| `ScriptBinding CreateBinding(NodeHandleTable handles, ScriptRegistry registry,` | 264 | summary> |
| `bool TryRegisterLifecycle(LifecycleDispatcher dispatcher, object instance)` | 282 | summary> |
| `bool HasDeclaredSignal(string name)` | 294 | summary>声明的信号是连接点，不是已建立的 handler；不得谎报已连接。</summary> |

### 源文件 `YamaEngine/Scripting/Abi/YamaScriptHost.cs`

该文件 173 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `YamaEngine.CodeEditing`

#### `YamaEngine.Scripting.Abi.YamaScriptHost`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/Abi/YamaScriptHost.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Scripting.Abi`
- 源码注释摘要：summary> / 运行时脚本宿主：把 YamaScriptBindingLoadResult 真正接进帧循环。 / 第二十三轮做到「项目契约 → 声明 → ScriptBinding」，但结果集没有任何

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int FrameLine = 1` | 33 | summary>约定帧行：声明文件不是可执行源码，没有 PDB 行映射。</summary> |
| `FixedStepClock FixedStep` | 41 | summary>脚本 _physics_process 的唯一时间源（第二十五轮指定）。</summary> |
| `bool IsAttached` | 45 |  |
| `int AttachedScriptCount` | 46 |  |
| `int RegisteredLifecycleCount` | 47 |  |
| `long FramesDriven` | 48 |  |
| `long ProcessInvocations` | 49 |  |
| `long PhysicsInvocations` | 51 | summary>OnPhysics 成功派发次数 = 固定步累计执行次数（第二十五轮语义）。</summary> |
| `long PhysicsTicksWithSteps` | 53 | summary>本帧确实派发了至少 1 个固定物理步的帧数。</summary> |
| `long PausedFrames` | 54 |  |
| `long DebugPausedFrames` | 55 |  |
| `long DestroyInvocations` | 56 |  |
| `IReadOnlyList<ScriptBinding> Bindings` | 57 |  |
| `IReadOnlyList<object> Instances` | 58 |  |
| `IReadOnlyList<string> Sources` | 59 |  |
| `IReadOnlyList<string> Errors` | 60 |  |
| `IReadOnlyList<Exception> LifecycleErrors` | 61 |  |
| `DebugSession? Debug` | 62 |  |
| `bool Attach(YamaScriptBindingLoadResult result)` | 68 | summary> |
| `void AttachDebugSession(DebugSession session)` | 89 |  |
| `void DetachDebugSession()` | 95 |  |
| `void Tick(double deltaSeconds, bool paused = false)` | 101 | summary> |
| `void Detach()` | 142 | summary>卸载：派发 _destroy、清空状态、断开调试会话。</summary> |

### 源文件 `YamaEngine/Scripting/NodeScriptSystem.cs`

该文件 1408 行；下列 106 个类型声明。
文件级 using（11）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Globalization`, `System.Linq`, `System.Numerics`, `System.Reflection`, `System.Text`, `System.Text.Json`, `System.Text.Json.Nodes`, `YamaEngine.ECS`

#### `YamaEngine.Scripting.NodeScriptDataType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>NodeScript pin data types. Exec = execution flow pin (white).</summary>

#### `YamaEngine.Scripting.PinDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>Pin direction: Input (left) or Output (right).</summary>

#### `YamaEngine.Scripting.NodeCategory`

- 类别：`public enum`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>Node category for editor grouping and color coding.</summary>

#### `YamaEngine.Scripting.NodeScriptLog`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>NodeScript log hub. All debug output routes through here.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Action<string>? OnLog` | 54 |  |
| `static void Log(string message)` | 55 |  |

#### `YamaEngine.Scripting.NodeScriptTypeUtils`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>Type utilities shared by compiler and interpreter.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static object? GetDefault(NodeScriptDataType type)` | 61 |  |
| `static Type GetClrType(NodeScriptDataType type)` | 79 |  |
| `static bool AreCompatible(NodeScriptDataType from, NodeScriptDataType to)` | 97 |  |
| `static bool IsNarrowing(NodeScriptDataType from, NodeScriptDataType to)` | 112 |  |
| `static object? Convert(object? value, NodeScriptDataType target)` | 122 |  |
| `static object? Convert(object? value, Type targetType)` | 146 |  |
| `static Vector3 ParseVector3(string text)` | 158 |  |
| `static string FormatValue(object? value)` | 169 |  |
| `static Type? ResolveType(string typeName)` | 179 |  |

#### `YamaEngine.Scripting.NodeScriptPin`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:207`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>NodeScript pin (connection point on a node).</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id = Guid.NewGuid()` | 209 |  |
| `string Name = string.Empty` | 210 |  |
| `PinDirection Direction` | 211 |  |
| `NodeScriptDataType DataType` | 212 |  |
| `Guid OwnerNodeId` | 213 |  |
| `object? DefaultValue` | 214 |  |
| `string? Tooltip` | 215 |  |
| `string? SubType; // For Enum/Struct: type name` | 216 |  |
| `bool IsExec` | 217 |  |
| `NodeScriptPin Clone()` | 218 |  |

#### `YamaEngine.Scripting.NodeScriptEdge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:222`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>NodeScript edge (connection between two pins).</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id = Guid.NewGuid()` | 224 |  |
| `Guid FromPinId` | 225 |  |
| `Guid ToPinId` | 226 |  |
| `NodeScriptDataType ResolvedType = NodeScriptDataType.Object` | 227 |  |
| `bool IsExec` | 228 |  |

#### `YamaEngine.Scripting.NodeScriptVariable`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:236`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>NodeScript variable descriptor. Named storage slot with type and default value.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id = Guid.NewGuid()` | 238 |  |
| `string Name = string.Empty` | 239 |  |
| `NodeScriptDataType DataType = NodeScriptDataType.Float` | 240 |  |
| `string? DefaultValueText` | 241 |  |
| `bool IsEditable = true` | 242 |  |
| `bool IsInstanced = true` | 243 |  |
| `string Category = string.Empty` | 244 |  |
| `string? Description` | 245 |  |
| `bool IsArray; // Array variable support` | 246 |  |
| `object? GetDefaultValue()` | 248 |  |
| `NodeScriptVariable Clone()` | 266 |  |

#### `YamaEngine.Scripting.NodeScriptFunction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:270`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>NodeScript function: named callable unit with parameters, outputs, locals, and a graph.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 272 |  |
| `List<NodeScriptVariable> Parameters = new()` | 273 |  |
| `List<NodeScriptVariable> Outputs = new()` | 274 |  |
| `List<NodeScriptVariable> LocalVariables = new()` | 275 |  |
| `NodeScriptGraph Graph = new()` | 276 |  |
| `string? Description` | 277 |  |
| `bool IsPure` | 278 |  |

#### `YamaEngine.Scripting.NodeScriptExecutionContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:286`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>Execution context for one event trigger. Holds all runtime state.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NodeScriptGraph Graph = null!` | 288 |  |
| `NodeScriptInterpreter Interpreter = null!` | 289 |  |
| `EntityComponentSystem Ecs = null!` | 290 |  |
| `int SelfEntity` | 291 |  |
| `float DeltaTime` | 292 |  |
| `Dictionary<string, object?> Variables = new()` | 293 |  |
| `Dictionary<int, Dictionary<string, object?>> Attributes = new()` | 294 |  |
| `Dictionary<Guid, object?> PinCache = new()` | 295 |  |
| `HashSet<Guid> Evaluating = new()` | 296 |  |
| `Dictionary<string, object?> EventArguments = new()` | 297 |  |
| `int StepsUsed` | 298 |  |
| `int MaxExecutionSteps = 1_000_000` | 299 |  |
| `bool ShouldBreak` | 300 |  |
| `bool IsStepLimitExceeded` | 301 |  |
| `Dictionary<string, object?>? GlobalVariables` | 304 |  |
| `void ClearPureCaches()` | 306 |  |

#### `YamaEngine.Scripting.NodeScriptNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:324`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>NodeScript node base class. All nodes have input/output pins, category, position, metadata.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id = Guid.NewGuid()` | 326 |  |
| `string Title = string.Empty` | 327 |  |
| `NodeCategory Category = NodeCategory.Function` | 328 |  |
| `float PositionX` | 329 |  |
| `float PositionY` | 330 |  |
| `List<NodeScriptPin> InputPins = new()` | 331 |  |
| `List<NodeScriptPin> OutputPins = new()` | 332 |  |
| `Dictionary<string, string> Metadata = new()` | 333 |  |
| `virtual bool HasExecPins` | 334 |  |
| `virtual bool IsPure` | 335 |  |
| `NodeScriptPin AddInput(string name, NodeScriptDataType dt, object? defaultValue = null)` | 337 |  |
| `NodeScriptPin AddOutput(string name, NodeScriptDataType dt, object? defaultValue = null)` | 344 |  |
| `NodeScriptPin? FindInput(string name)` | 351 |  |
| `NodeScriptPin? FindOutput(string name)` | 352 |  |
| `NodeScriptPin? FindPin(Guid pinId)` | 353 |  |
| `virtual List<int> Execute(NodeScriptExecutionContext ctx)` | 356 | summary>Execution flow nodes override to produce side effects and return next exec pin indices.</summary> |
| `virtual void EvaluateOutputs(NodeScriptExecutionContext ctx)` | 359 | summary>Pure data nodes override to compute outputs from inputs.</summary> |
| `object? ReadInput(NodeScriptExecutionContext ctx, string name)` | 361 |  |
| `T ReadInputAs<T>(NodeScriptExecutionContext ctx, string name)` | 368 |  |
| `void WriteOutput(NodeScriptExecutionContext ctx, string name, object? value)` | 376 |  |
| `int ExecOutIndex(string name)` | 382 |  |
| `abstract NodeScriptNode Clone()` | 389 |  |
| `void CloneInto(NodeScriptNode target)` | 390 |  |

#### `YamaEngine.Scripting.GetVariableNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:405`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GetVariableNode()` | 407 |  |
| `override void EvaluateOutputs(NodeScriptExecutionContext ctx)` | 408 |  |
| `override NodeScriptNode Clone()` | 418 |  |

#### `YamaEngine.Scripting.SetVariableNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:421`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SetVariableNode()` | 423 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 424 |  |
| `override NodeScriptNode Clone()` | 425 |  |

#### `YamaEngine.Scripting.GetGlobalVariableNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:428`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GetGlobalVariableNode()` | 430 |  |
| `override void EvaluateOutputs(NodeScriptExecutionContext ctx)` | 431 |  |
| `override NodeScriptNode Clone()` | 432 |  |

#### `YamaEngine.Scripting.SetGlobalVariableNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:435`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SetGlobalVariableNode()` | 437 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 438 |  |
| `override NodeScriptNode Clone()` | 439 |  |

#### `YamaEngine.Scripting.GetAttributeNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:442`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GetAttributeNode()` | 444 |  |
| `override void EvaluateOutputs(NodeScriptExecutionContext ctx)` | 445 |  |
| `override NodeScriptNode Clone()` | 446 |  |

#### `YamaEngine.Scripting.SetAttributeNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:449`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SetAttributeNode()` | 451 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 452 |  |
| `override NodeScriptNode Clone()` | 453 |  |

#### `YamaEngine.Scripting.SequenceNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:458`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SequenceNode() : this(3)` | 460 |  |
| `SequenceNode(int outputs = 3)` | 461 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 462 |  |
| `override NodeScriptNode Clone()` | 463 |  |

#### `YamaEngine.Scripting.IfNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:466`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IfNode()` | 468 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 469 |  |
| `override NodeScriptNode Clone()` | 470 |  |

#### `YamaEngine.Scripting.WhileNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:473`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WhileNode()` | 475 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 476 |  |
| `override NodeScriptNode Clone()` | 477 |  |

#### `YamaEngine.Scripting.ForNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:480`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ForNode()` | 482 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 483 |  |
| `override NodeScriptNode Clone()` | 484 |  |

#### `YamaEngine.Scripting.ForEachNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:487`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ForEachNode()` | 489 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 490 |  |
| `override NodeScriptNode Clone()` | 491 |  |

#### `YamaEngine.Scripting.SwitchNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:494`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SwitchNode() : this(3)` | 496 |  |
| `SwitchNode(int cases = 3)` | 497 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 498 |  |
| `override NodeScriptNode Clone()` | 499 |  |

#### `YamaEngine.Scripting.DoOnceNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:502`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DoOnceNode()` | 505 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 506 |  |
| `override NodeScriptNode Clone()` | 507 |  |

#### `YamaEngine.Scripting.FlipFlopNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:510`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FlipFlopNode()` | 513 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 514 |  |
| `override NodeScriptNode Clone()` | 515 |  |

#### `YamaEngine.Scripting.EventNodeBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:520`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override bool IsPure` | 522 |  |
| `EventNodeBase()` | 523 |  |
| `string EventName` | 524 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 525 |  |

#### `YamaEngine.Scripting.OnBeginNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:528`
- 继承/泛型尾缀：`: EventNodeBase`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.OnTickNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:529`
- 继承/泛型尾缀：`: EventNodeBase`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.OnCollisionNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:530`
- 继承/泛型尾缀：`: EventNodeBase`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.OnTriggerNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:531`
- 继承/泛型尾缀：`: EventNodeBase`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.OnSpawnNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:532`
- 继承/泛型尾缀：`: EventNodeBase`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.OnDestroyNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:533`
- 继承/泛型尾缀：`: EventNodeBase`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.CustomEventNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:534`
- 继承/泛型尾缀：`: EventNodeBase`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.CallFunctionNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:538`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CallFunctionNode()` | 540 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 541 |  |
| `override NodeScriptNode Clone()` | 542 |  |

#### `YamaEngine.Scripting.CallMethodNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:545`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CallMethodNode()` | 547 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 548 |  |
| `override NodeScriptNode Clone()` | 549 |  |

#### `YamaEngine.Scripting.BinaryMathNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:554`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BinaryMathNode(string title)` | 556 |  |
| `abstract float Op(float a, float b)` | 557 |  |
| `override void EvaluateOutputs(NodeScriptExecutionContext ctx)` | 558 |  |

#### `YamaEngine.Scripting.AddNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:560`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.SubNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:561`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.MulNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:562`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.DivNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:563`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.MinNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:564`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.MaxNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:565`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.ModNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:566`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.AbsNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:567`
- 继承/泛型尾缀：`: BinaryMathNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.UnaryMathNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:569`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UnaryMathNode(string title)` | 571 |  |
| `abstract float Op(float a)` | 572 |  |
| `override void EvaluateOutputs(NodeScriptExecutionContext ctx)` | 573 |  |

#### `YamaEngine.Scripting.SqrtNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:575`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.SinNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:576`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.CosNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:577`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.TanNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:578`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.CeilNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:579`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.FloorNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:580`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.NegateNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:581`
- 继承/泛型尾缀：`: UnaryMathNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.PowNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:583`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.DotNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:584`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.CrossNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:585`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.LerpNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:586`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.ClampNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:587`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.RandomNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:588`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.LerpVectorNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:589`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.AndNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:593`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.OrNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:594`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.NotNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:595`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.XorNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:596`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.EqualNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:597`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.NotEqualNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:598`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.GreaterNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:599`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.LessNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:600`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.GreaterEqualNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:601`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.LessEqualNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:602`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.MakeVectorNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:606`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.BreakVectorNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:607`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.NormalizeNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:608`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.LengthNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:609`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.DistanceNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:610`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.ReflectNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:611`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.CastNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:615`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.ToStringNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:616`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.ToFloatNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:617`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.ToIntNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:618`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.ToBoolNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:619`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.SpawnEntityNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:623`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.DestroyEntityNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:624`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.GetEntityNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:625`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.GetComponentNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:626`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.SetComponentNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:627`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.PrintNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:631`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.LogNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:632`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.BreakpointNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:633`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.DelayNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:638`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>Delay node: pauses execution for a duration, then resumes.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DelayNode()` | 642 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 643 |  |
| `void Tick(float dt, NodeScriptExecutionContext ctx)` | 644 |  |
| `override NodeScriptNode Clone()` | 645 |  |

#### `YamaEngine.Scripting.TimelineNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:649`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>Timeline node: evaluates a curve over time, outputs current value each tick.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CurrentTime` | 651 |  |
| `float Duration = 5f` | 652 |  |
| `bool IsPlaying` | 653 |  |
| `bool Loop` | 654 |  |
| `TimelineNode()` | 656 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 657 |  |
| `void Tick(float dt, NodeScriptExecutionContext ctx)` | 662 |  |
| `void SetKeys(List<(float t, float v)> keys)` | 678 |  |
| `override NodeScriptNode Clone()` | 688 |  |

#### `YamaEngine.Scripting.SetTimerNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:692`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>Set Timer by Event: triggers a named timer that fires a custom event after duration.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SetTimerNode()` | 694 |  |
| `override List<int> Execute(NodeScriptExecutionContext ctx)` | 695 |  |
| `override NodeScriptNode Clone()` | 708 |  |

#### `YamaEngine.Scripting.NodeScriptNodeCatalog`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:715`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Initialize()` | 720 |  |
| `static void Register<T>(string key) where T : NodeScriptNode, new()` | 760 |  |
| `static NodeScriptNode? Create(string key)` | 761 |  |
| `static IEnumerable<string> GetAllKeys()` | 762 |  |
| `static string GetKey(NodeScriptNode node)` | 763 |  |

#### `YamaEngine.Scripting.NodeScriptGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:770`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 772 |  |
| `string? Description` | 773 |  |
| `string? ParentNodeScript` | 774 |  |
| `Dictionary<Guid, NodeScriptNode> Nodes = new()` | 775 |  |
| `List<NodeScriptEdge> Edges = new()` | 776 |  |
| `List<NodeScriptVariable> Variables = new()` | 777 |  |
| `List<NodeScriptFunction> Functions = new()` | 778 |  |
| `void AddNode(NodeScriptNode node)` | 782 |  |
| `bool RemoveNode(Guid nodeId)` | 783 |  |
| `void RemoveNodeWithEdges(Guid nodeId)` | 792 |  |
| `NodeScriptNode? FindNode(Guid nodeId)` | 793 |  |
| `NodeScriptNode? FindNodeByPin(Guid pinId)` | 794 |  |
| `NodeScriptEdge? FindEdgeTo(Guid inputPinId)` | 795 |  |
| `List<NodeScriptEdge> FindEdgesFrom(Guid outputPinId)` | 796 |  |
| `NodeScriptEdge? Connect(Guid fromPinId, Guid toPinId)` | 798 |  |
| `bool Disconnect(Guid edgeId)` | 812 |  |
| `List<EventNodeBase> GetEventEntries()` | 813 |  |
| `List<EventNodeBase> GetEventEntries(string eventName)` | 814 |  |
| `void RebuildPinIndex()` | 815 |  |
| `void AddVariable(NodeScriptVariable variable)` | 816 |  |
| `NodeScriptVariable? FindVariable(string name)` | 817 |  |
| `List<string> ValidateTopology()` | 818 |  |
| `List<NodeScriptNode> TopologicalSort()` | 821 | summary>Topological sort of exec-reachable nodes from event entries.</summary> |

#### `YamaEngine.Scripting.NodeScriptInterpreter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:841`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<int, Dictionary<string, object?>> GlobalAttributes = new()` | 843 |  |
| `Dictionary<string, object?> GlobalVariables = new()` | 844 |  |
| `void RunEvent(NodeScriptGraph graph, Dictionary<string, object?> instanceVars,` | 846 |  |
| `object? RunFunction(NodeScriptFunction fn, NodeScriptExecutionContext callerCtx, object? arg0)` | 859 |  |
| `void FollowExec(NodeScriptExecutionContext ctx, NodeScriptNode node)` | 875 |  |
| `void RunOutputChain(NodeScriptExecutionContext ctx, NodeScriptNode node, int outputIndex)` | 891 |  |
| `object? ReadInputPin(NodeScriptExecutionContext ctx, NodeScriptNode node, NodeScriptPin inputPin)` | 898 |  |

#### `YamaEngine.Scripting.NodeScriptOpCode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:920`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>Bytecode opcodes for the nodescript virtual machine.</summary>

#### `YamaEngine.Scripting.NodeScriptInstruction`

- 类别：`public struct`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:934`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>A single bytecode instruction.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NodeScriptOpCode OpCode` | 936 |  |
| `NodeScriptDataType OperandType` | 937 |  |
| `int OperandA;    // Usually a pin Id hash or variable index` | 938 |  |
| `int OperandB;    // Secondary operand` | 939 |  |
| `float FloatOperand; // For constant values` | 940 |  |
| `string StringOperand; // For variable names, metadata` | 941 |  |
| `NodeScriptInstruction(NodeScriptOpCode op)` | 942 |  |
| `override string ToString()` | 943 |  |

#### `YamaEngine.Scripting.NodeScriptBytecode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:947`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>Compiled bytecode for a nodescript graph.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<NodeScriptInstruction> Instructions = new()` | 949 |  |
| `Dictionary<string, int> VariableIndices = new()` | 950 |  |
| `Dictionary<string, object?> Constants = new()` | 951 |  |
| `int InstructionCount` | 952 |  |
| `void Emit(NodeScriptInstruction inst)` | 954 |  |
| `NodeScriptInstruction this[int index]` | 955 |  |

#### `YamaEngine.Scripting.NodeScriptBytecodeCompiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:959`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>Compiles a NodeScriptGraph into bytecode instructions.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NodeScriptBytecode Compile(NodeScriptGraph graph)` | 966 |  |

#### `YamaEngine.Scripting.NodeScriptVM`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:1055`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>NodeScript Virtual Machine: interprets compiled bytecode.</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, object?> GlobalVariables` | 1067 |  |
| `int InstructionPointer` | 1068 |  |
| `NodeScriptVM(Dictionary<string, object?>? globalVars = null)` | 1070 |  |
| `void Load(NodeScriptBytecode bytecode, NodeScriptGraph graph)` | 1075 |  |
| `void RunEvent(string eventName, EntityComponentSystem ecs, int entity, float dt, Dictionary<string, object?>? instanceVars = null)` | 1080 |  |
| `object? GetVariable(string name)` | 1126 |  |
| `void SetVariable(string name, object? value)` | 1127 |  |

#### `YamaEngine.Scripting.NodeScriptDiagnostic`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:1134`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.CompiledNodeScript`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:1135`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.ICompiledNodeScript`

- 类别：`public interface`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:1136`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.NodeScriptCompiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:1138`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EnableConstantFolding = true` | 1140 |  |
| `bool EnableDeadCodeElimination = true` | 1141 |  |
| `bool GenerateCSharp = false` | 1142 |  |
| `bool GenerateBytecode = true` | 1143 |  |
| `CompiledNodeScript Compile(NodeScriptGraph graph)` | 1145 |  |
| `string GenerateRoslynCSharp(NodeScriptGraph graph)` | 1199 |  |
| `CompileResult? CompileWithScriptEngine(NodeScriptGraph graph, ScriptEngine engine)` | 1261 |  |

#### `YamaEngine.Scripting.Generated.NodeScriptComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:1268`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting.Generated`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string NodeScriptName` | 1270 |  |
| `Dictionary<string, object?> InstanceVariables` | 1271 |  |
| `bool IsEnabled` | 1272 |  |
| `bool HasBegun` | 1273 |  |

#### `YamaEngine.Scripting.Generated.NodeScriptExecutionSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:1276`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Scripting.Generated`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1278 |  |
| `NodeScriptExecutionSystem(NodeScriptInterpreter interpreter, NodeScriptRegistry registry)` | 1285 |  |
| `void Update(float dt, EntityComponentSystem ecs)` | 1291 |  |
| `void TriggerEvent(EntityComponentSystem ecs, int entity, string eventName, Dictionary<string, object?>? args = null, float dt = 0f)` | 1335 |  |
| `void NotifyDestroyed(EntityComponentSystem ecs, int entity)` | 1346 |  |
| `static Dictionary<string, object?> CreateInstanceVariables(NodeScriptGraph graph)` | 1348 |  |

#### `YamaEngine.Scripting.Generated.NodeScriptRegistry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/NodeScriptSystem.cs:1355`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Scripting.Generated`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 1358 |  |
| `void Register(NodeScriptGraph graph)` | 1360 |  |
| `bool Unregister(string name)` | 1361 |  |
| `NodeScriptGraph? Find(string name)` | 1362 |  |
| `bool Contains(string name)` | 1363 |  |
| `IEnumerable<string> GetAllNames()` | 1364 |  |
| `IEnumerable<NodeScriptGraph> GetAll()` | 1365 |  |
| `void Clear()` | 1366 |  |
| `string SaveToJson(string name)` | 1368 |  |
| `string LoadFromJson(string json)` | 1369 |  |
| `string SaveAllToJson()` | 1370 |  |
| `int LoadAllFromJson(string json)` | 1371 |  |
| `bool SaveToJsonFile(string name, string filePath)` | 1373 |  |
| `string LoadFromJsonFile(string filePath)` | 1374 |  |

### 源文件 `YamaEngine/Scripting/ScriptAssemblyLoader.cs`

该文件 435 行；下列 3 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Reflection`, `System.Runtime.Loader`

#### `YamaEngine.Scripting.LoadedAssemblyInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptAssemblyLoader.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Metadata describing a successfully loaded script assembly. / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 20 | summary>The friendly name used for the assembly and its load context.</summary> |
| `Assembly Assembly` | 23 | summary>The loaded <see cref="Assembly"/> object.</summary> |
| `IReadOnlyList<Type> ScriptTypes` | 26 | summary>All concrete, non-abstract <see cref="ScriptComponent"/> types found in this assembly.</summary> |
| `DateTime LoadedAt` | 29 | summary>UTC timestamp when the assembly was loaded.</summary> |
| `int ScriptTypeCount` | 32 | summary>Number of script types discovered.</summary> |
| `string Summary` | 35 | summary>Human-readable summary.</summary> |

#### `YamaEngine.Scripting.ScriptLoadContext`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptAssemblyLoader.cs:50`
- 继承/泛型尾缀：`: AssemblyLoadContext`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / A collectible (unloadable) <see cref="AssemblyLoadContext"/> that hosts a single / script assembly and its transitive dependencies.  Framework and engine assemblies

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScriptLoadContext(string name, string? mainAssemblyPath = null)` | 90 | summary> |
| `override Assembly? Load(AssemblyName assemblyName)` | 97 |  |
| `override IntPtr LoadUnmanagedDll(string unmanagedDllName)` | 117 |  |

#### `YamaEngine.Scripting.ScriptAssemblyLoader`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptAssemblyLoader.cs:133`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Manages loading and unloading of compiled script assemblies using collectible / see cref="AssemblyLoadContext"/> instances.  Each load creates a new context;

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LoadedCount` | 140 | summary>Number of currently loaded script assemblies.</summary> |
| `IReadOnlyList<LoadedAssemblyInfo> LoadedAssemblies` | 149 | summary>All currently loaded assembly infos.</summary> |
| `LoadedAssemblyInfo LoadFromStream(Stream peStream, Stream? pdbStream, string name)` | 165 | summary> |
| `LoadedAssemblyInfo LoadFromFile(string assemblyPath, string? pdbPath = null, string? name = null)` | 222 | summary> |
| `bool Unload(LoadedAssemblyInfo info)` | 273 | summary> |
| `void UnloadAll()` | 298 | summary> |
| `void CollectGarbage()` | 316 | summary> |
| `bool IsContextAlive(LoadedAssemblyInfo info)` | 329 | summary> |
| `IReadOnlyList<Type> GetAllScriptTypes()` | 348 | summary> |
| `Type? FindScriptType(string fullName)` | 362 | summary> |
| `void Dispose()` | 419 | summary>Unloads all assemblies and releases resources.</summary> |
| `ScriptLoadContext Context` | 430 |  |
| `LoadedAssemblyInfo Info` | 431 |  |
| `WeakReference WeakRef` | 432 |  |

### 源文件 `YamaEngine/Scripting/ScriptComponent.cs`

该文件 671 行；下列 10 个类型声明。
文件级 using（7）：`System`, `System.Collections`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `YamaEngine.Core`, `YamaEngine.ECS`

#### `YamaEngine.Scripting.SerializeFieldAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptComponent.cs:20`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Tooltip` | 23 | summary>Optional tooltip shown in the inspector.</summary> |
| `float RangeMin` | 26 | summary>Optional inclusive lower bound for numeric fields.</summary> |
| `float RangeMax` | 29 | summary>Optional inclusive upper bound for numeric fields.</summary> |
| `SerializeFieldAttribute()` | 31 |  |
| `SerializeFieldAttribute(string tooltip)` | 33 |  |

#### `YamaEngine.Scripting.HideInInspectorAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptComponent.cs:43`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`

#### `YamaEngine.Scripting.RequireComponentAttribute`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptComponent.cs:50`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Type RequiredType` | 52 |  |
| `RequireComponentAttribute(Type type)` | 54 |  |

#### `YamaEngine.Scripting.WaitForSeconds`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptComponent.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Suspends coroutine execution for the given number of (scaled) seconds. / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Seconds` | 69 |  |
| `WaitForSeconds(float seconds)` | 71 |  |

#### `YamaEngine.Scripting.WaitForEndOfFrame`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptComponent.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Suspends coroutine execution until the end of the current frame / (after all LateUpdate calls and rendering).

#### `YamaEngine.Scripting.WaitForFixedUpdate`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptComponent.cs:86`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Suspends coroutine execution until the next FixedUpdate phase. / /summary>

#### `YamaEngine.Scripting.CustomYieldInstruction`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Scripting/ScriptComponent.cs:92`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Base class for custom yield instructions.  Override <see cref="KeepWaiting"/> / to control when the coroutine should resume.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract bool KeepWaiting` | 98 | summary> |

#### `YamaEngine.Scripting.CoroutinePhase`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Scripting/ScriptComponent.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Internal phase used to dispatch coroutine ticks to the correct update stage. / /summary>

#### `YamaEngine.Scripting.Coroutine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptComponent.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Represents a running coroutine started via <see cref="ScriptComponent.StartCoroutine"/>. / Can be passed to <see cref="ScriptComponent.StopCoroutine(Coroutine)"/> to stop it early.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsDone` | 131 | summary>Whether the coroutine has completed.</summary> |
| `bool IsRunning` | 134 | summary>Whether the coroutine is still running.</summary> |
| `CoroutineYield(Coroutine coroutine)` | 243 |  |
| `override bool KeepWaiting` | 244 |  |

#### `YamaEngine.Scripting.ScriptComponent`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Scripting/ScriptComponent.cs:257`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：43
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Base class for all user-authored gameplay scripts.  Derive from this class, / override the lifecycle methods you need, and attach instances to entities via

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 262 | summary>The ECS entity identifier this script is attached to.</summary> |
| `EntityComponentSystem ECS` | 265 | summary>The entity-component system the entity lives in.</summary> |
| `EngineSystems Engine` | 268 | summary>The engine systems (time, input, physics, audio, …).</summary> |
| `string TypeName` | 288 | summary> |
| `bool Enabled` | 297 | summary> |
| `TransformComponent GetTransform()` | 313 | summary>Returns a copy of the entity's transform component.</summary> |
| `void SetTransform(TransformComponent value)` | 319 | summary>Writes a transform component back to the entity.</summary> |
| `Vector3 Position` | 325 | summary>Position in world space.</summary> |
| `Quaternion Rotation` | 337 | summary>Rotation as a quaternion.</summary> |
| `Vector3 Scale` | 349 | summary>Non-uniform scale.</summary> |
| `Vector3 Forward` | 361 | summary>Local forward direction.</summary> |
| `Vector3 Right` | 364 | summary>Local right direction.</summary> |
| `Vector3 Up` | 367 | summary>Local up direction.</summary> |
| `void Translate(Vector3 delta)` | 372 | summary> |
| `void Rotate(Quaternion deltaRotation)` | 382 | summary> |
| `void Rotate(float yawDegrees, float pitchDegrees, float rollDegrees)` | 392 | summary> |
| `T GetComponent<T>() where T : struct, IComponent` | 403 | summary>Gets a struct component from the entity.</summary> |
| `bool HasComponent<T>() where T : struct, IComponent` | 409 | summary>Returns <c>true</c> if the entity has the given component.</summary> |
| `T AddComponent<T>(T component) where T : struct, IComponent` | 415 | summary>Adds or replaces a struct component on the entity.</summary> |
| `bool RemoveComponent<T>() where T : struct, IComponent` | 421 | summary>Removes a struct component from the entity.</summary> |
| `T? GetScript<T>() where T : ScriptComponent` | 442 | summary>Gets the first script of type <typeparamref name="T"/> on this entity.</summary> |
| `ScriptComponent? GetScript(string typeName)` | 448 | summary>Gets a script by its full type name on this entity.</summary> |
| `IReadOnlyList<ScriptComponent> GetScripts()` | 454 | summary>Returns all scripts attached to this entity (including this one).</summary> |
| `T? GetScriptOnEntity<T>(int entityId) where T : ScriptComponent` | 460 | summary>Looks up a script on another entity.</summary> |
| `string EntityName` | 468 | summary>The human-readable name of the attached entity.</summary> |
| `bool EntityExists` | 471 | summary>Whether the attached entity still exists.</summary> |
| `virtual void Awake()` | 479 | summary> |
| `virtual void OnEnable()` | 482 | summary>Called when the script becomes enabled (or after Awake if enabled).</summary> |
| `virtual void OnDisable()` | 485 | summary>Called when the script becomes disabled.</summary> |
| `virtual void Start()` | 491 | summary> |
| `virtual void Update(float deltaTime)` | 494 | summary>Called every frame while the script is enabled and started.</summary> |
| `virtual void FixedUpdate(float fixedDeltaTime)` | 497 | summary>Called at a fixed interval for physics calculations.</summary> |
| `virtual void LateUpdate(float deltaTime)` | 500 | summary>Called after all <see cref="Update"/> calls have finished.</summary> |
| `virtual void OnDestroy()` | 503 | summary>Called when the script is destroyed or the entity is removed.</summary> |
| `Coroutine StartCoroutine(IEnumerator routine)` | 513 | summary> |
| `void StopCoroutine(Coroutine coroutine)` | 522 | summary>Stops a previously started coroutine.</summary> |
| `void StopCoroutine(IEnumerator routine)` | 530 | summary>Stops the coroutine that was started with the given enumerator.</summary> |
| `void StopAllCoroutines()` | 544 | summary>Stops all coroutines started by this script.</summary> |
| `int CoroutineCount` | 552 | summary>Number of active coroutines on this script.</summary> |
| `void Destroy()` | 573 | summary> |
| `void Log(string message)` | 581 | summary>Logs an informational message prefixed with the script type name.</summary> |
| `void LogWarning(string message)` | 587 | summary>Logs a warning message prefixed with the script type name.</summary> |
| `void LogError(string message)` | 593 | summary>Logs an error message prefixed with the script type name.</summary> |

### 源文件 `YamaEngine/Scripting/ScriptEngine.cs`

该文件 914 行；下列 6 个类型声明。
文件级 using（14）：`Microsoft.CodeAnalysis`, `Microsoft.CodeAnalysis.CSharp`, `Microsoft.CodeAnalysis.Emit`, `Microsoft.CodeAnalysis.Text`, `System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Reflection`, `System.Runtime.InteropServices`, `YamaEngine.Core`, `YamaEngine.ECS`

#### `YamaEngine.Scripting.ScriptDiagnosticSeverity`

- 类别：`public enum`
- 声明位置：`YamaEngine/Scripting/ScriptEngine.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Severity levels for compilation diagnostics. / /summary>

#### `YamaEngine.Scripting.ScriptDiagnostic`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptEngine.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / A single compilation diagnostic message (error, warning, or info). / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScriptDiagnosticSeverity Severity` | 38 |  |
| `string Message` | 39 |  |
| `string? Id` | 40 |  |
| `string? FilePath` | 41 |  |
| `int Line` | 42 |  |
| `int Column` | 43 |  |
| `string? File` | 46 | summary>兼容别名：与 FilePath 同步。</summary> |
| `bool IsError` | 52 |  |
| `bool IsWarning` | 53 |  |
| `override string ToString()` | 55 |  |

#### `YamaEngine.Scripting.ScriptFile`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptEngine.cs:78`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Represents a single C# source file to be compiled. / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Path` | 81 | summary>Logical path (used for error reporting and source map).</summary> |
| `string Content` | 84 | summary>The C# source text.</summary> |
| `ScriptFile()` | 86 |  |
| `ScriptFile(string path, string content)` | 88 |  |
| `static ScriptFile FromFile(string filePath)` | 95 | summary>Creates a ScriptFile by reading a file from disk.</summary> |

#### `YamaEngine.Scripting.ScriptSource`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptEngine.cs:113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / A collection of source files to be compiled into a single assembly. / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssemblyName` | 116 | summary>The output assembly name (without .dll extension).</summary> |
| `IReadOnlyList<ScriptFile> Files` | 119 | summary>The source files to compile.</summary> |
| `IReadOnlyList<string> PreprocessorSymbols` | 125 | summary> |
| `ScriptSource()` | 127 |  |
| `ScriptSource(string assemblyName, IEnumerable<ScriptFile> files)` | 129 |  |
| `static ScriptSource FromString(string source, string assemblyName = "YamaScripts",` | 136 | summary>Creates a ScriptSource from a single source string.</summary> |
| `static ScriptSource FromDirectory(string directory,` | 147 | summary>Creates a ScriptSource by reading all .cs files from a directory.</summary> |
| `static ScriptSource FromFiles(IEnumerable<string> filePaths,` | 168 | summary>Creates a ScriptSource from explicit file paths.</summary> |

#### `YamaEngine.Scripting.CompileResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptEngine.cs:191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Result of a compilation attempt, containing diagnostics and (on success) / the loaded assembly info.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 194 | summary>Whether compilation and loading succeeded.</summary> |
| `LoadedAssemblyInfo? Assembly` | 197 | summary>The loaded assembly info (null on failure).</summary> |
| `IReadOnlyList<ScriptDiagnostic> Diagnostics` | 200 | summary>All diagnostics (errors, warnings, infos) from the compilation.</summary> |
| `int ErrorCount` | 203 | summary>Number of error diagnostics.</summary> |
| `int WarningCount` | 206 | summary>Number of warning diagnostics.</summary> |
| `string AssemblyName` | 209 | summary>The assembly name that was compiled.</summary> |
| `TimeSpan CompileTime` | 212 | summary>Total compilation time.</summary> |
| `bool WasHotReload` | 215 | summary>Whether this was a hot-reload (replaced a previous assembly).</summary> |
| `int ScriptTypeCount` | 218 | summary>Number of script types discovered in the assembly.</summary> |
| `IEnumerable<ScriptDiagnostic> GetErrors()` | 220 |  |
| `IEnumerable<ScriptDiagnostic> GetWarnings()` | 223 |  |
| `string GetSummary()` | 226 |  |

#### `YamaEngine.Scripting.ScriptEngine`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptEngine.cs:245`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：34
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / The main scripting engine.  Compiles C# source at runtime using Roslyn, / loads the resulting assembly via <see cref="ScriptAssemblyLoader"/>, registers

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScriptAssemblyLoader Loader` | 255 | summary>The assembly loader that manages collectible load contexts.</summary> |
| `ScriptRegistry Registry` | 258 | summary>The registry that manages script types and instances.</summary> |
| `bool EmitDebugInfo` | 275 | summary> |
| `OptimizationLevel OptimizationLevel` | 282 | summary> |
| `LanguageVersion LanguageVersion` | 287 | summary> |
| `bool AllowUnsafe` | 292 | summary> |
| `event Action<ScriptSource>? OnCompileStarted` | 297 | summary>Raised before a compilation begins.</summary> |
| `event Action<CompileResult>? OnCompileFinished` | 300 | summary>Raised after a compilation completes (success or failure).</summary> |
| `event Action? OnHotReloadStarted` | 303 | summary>Raised when a hot-reload cycle begins.</summary> |
| `event Action<CompileResult>? OnHotReloadFinished` | 306 | summary>Raised when a hot-reload cycle completes.</summary> |
| `LoadedAssemblyInfo? CurrentAssembly` | 311 | summary>The currently loaded script assembly, or null if none has been compiled.</summary> |
| `bool IsCompiled` | 314 | summary>Whether a script assembly is currently loaded.</summary> |
| `IReadOnlyList<ScriptDiagnostic> LastDiagnostics` | 317 | summary>Diagnostics from the last compilation.</summary> |
| `int CompileVersion` | 320 | summary>Monotonically increasing compilation version counter.</summary> |
| `ScriptSource? LastSource` | 323 | summary>The last compiled source (for hot-reload).</summary> |
| `ScriptEngine(EntityComponentSystem ecs, EngineSystems engine)` | 330 | summary> |
| `ScriptEngine(ScriptBackend backend)` | 340 | summary>以便捷的后端枚举构造脚本引擎 (延迟绑定 ECS 与引擎系统)。</summary> |
| `bool HotReloadEnabled` | 350 | summary>是否启用热重载。</summary> |
| `void Initialize()` | 353 | summary>初始化脚本引擎。</summary> |
| `void BindEngineAPIs(object hostEngine)` | 358 | summary>将宿主引擎 API 绑定到脚本运行时。</summary> |
| `CompileResult Compile(ScriptSource source)` | 369 | summary> |
| `CompileResult CompileSource(string source, string assemblyName = "YamaScripts",` | 520 | summary> |
| `CompileResult CompileFiles(IEnumerable<string> filePaths,` | 529 | summary> |
| `CompileResult CompileDirectory(string directory,` | 538 | summary> |
| `CompileResult? HotReload()` | 551 | summary> |
| `CompileResult? HotReloadFromDisk()` | 565 | summary> |
| `void Update(float deltaTime)` | 604 | summary> |
| `void FixedUpdate(float fixedDeltaTime)` | 613 | summary> |
| `void LateUpdate(float deltaTime)` | 622 | summary> |
| `IReadOnlyList<Type> GetScriptTypes()` | 630 | summary>Returns all script types discovered in the current assembly.</summary> |
| `IReadOnlyList<string> GetScriptTypeNames()` | 636 | summary>Returns the names of all registered script types.</summary> |
| `Type? FindScriptType(string typeName)` | 642 | summary>Finds a script type by name across loaded assemblies.</summary> |
| `void InvalidateReferences()` | 653 | summary> |
| `void Dispose()` | 899 | summary> |

### 源文件 `YamaEngine/Scripting/ScriptEventBus.cs`

该文件 138 行；下列 6 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Scripting.ScriptEventBus`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptEventBus.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 轻量事件总线：解耦游戏逻辑（脚本、ECS、系统）的事件发布/订阅。 / 线程不安全（应在主线程使用）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IDisposable Subscribe<T>(ScriptEventHandler<T> handler)` | 20 | summary>订阅事件。</summary> |
| `void Unsubscribe<T>(ScriptEventHandler<T> handler)` | 35 | summary>取消订阅。</summary> |
| `void Publish<T>(T eventData)` | 43 | summary>发布事件（所有订阅者依次调用）。</summary> |
| `bool HasSubscribers<T>()` | 55 | summary>是否存在某事件的订阅者。</summary> |
| `void Clear()` | 60 | summary>清空全部订阅。</summary> |
| `Subscription(ScriptEventBus bus, Type type, object handler)` | 75 |  |
| `void Dispose()` | 82 |  |

#### `YamaEngine.Scripting.GameStartedEvent`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Scripting/ScriptEventBus.cs:96`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>游戏开始事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string GameName` | 98 |  |
| `readonly double StartTimestamp` | 99 |  |
| `GameStartedEvent(string gameName, double startTimestamp)` | 100 |  |

#### `YamaEngine.Scripting.GamePauseEvent`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Scripting/ScriptEventBus.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>暂停/恢复事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly bool Paused` | 110 |  |
| `GamePauseEvent(bool paused)` | 111 |  |

#### `YamaEngine.Scripting.SceneLoadedEvent`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Scripting/ScriptEventBus.cs:115`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>场景加载事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string SceneName` | 117 |  |
| `SceneLoadedEvent(string sceneName)` | 118 |  |

#### `YamaEngine.Scripting.ObjectSpawnedEvent`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Scripting/ScriptEventBus.cs:122`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>对象生成/销毁事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string Name` | 124 |  |
| `readonly object? Instance` | 125 |  |
| `ObjectSpawnedEvent(string name, object? instance)` | 126 |  |

#### `YamaEngine.Scripting.ObjectDestroyedEvent`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Scripting/ScriptEventBus.cs:133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string Name` | 135 |  |
| `ObjectDestroyedEvent(string name)` | 136 |  |

### 源文件 `YamaEngine/Scripting/ScriptHotReload.cs`

该文件 876 行；下列 8 个类型声明。
文件级 using（13）：`Microsoft.CodeAnalysis`, `Microsoft.CodeAnalysis.CSharp`, `Microsoft.CodeAnalysis.Emit`, `System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Reflection`, `System.Text`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Scripting.ScriptReloadedEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptHotReload.cs:39`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>脚本重载完成事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssemblyName` | 42 | summary>重载的程序集名称。</summary> |
| `LoadedAssemblyInfo? NewAssemblyInfo` | 45 | summary>新加载的程序集信息。</summary> |
| `LoadedAssemblyInfo? OldAssemblyInfo` | 48 | summary>旧程序集信息（已卸载）。</summary> |
| `IReadOnlyList<Type> AffectedTypes` | 51 | summary>受影响的脚本类型列表。</summary> |
| `int MigratedInstanceCount` | 54 | summary>实例迁移统计：成功迁移的实例数。</summary> |
| `int FailedInstanceCount` | 57 | summary>实例迁移统计：失败的实例数。</summary> |
| `long ElapsedMs` | 60 | summary>耗时（毫秒）。</summary> |

#### `YamaEngine.Scripting.ScriptReloadFailedEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptHotReload.cs:64`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>脚本重载失败事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssemblyName` | 67 | summary>尝试重载的程序集名称。</summary> |
| `IReadOnlyList<ScriptDiagnostic> Diagnostics` | 70 | summary>编译诊断信息（错误/警告）。</summary> |
| `Exception? Exception` | 73 | summary>异常信息（如有）。</summary> |
| `bool RolledBack` | 76 | summary>是否已回滚到旧版本。</summary> |

#### `YamaEngine.Scripting.ScriptFileChangedEventArgs`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptHotReload.cs:80`
- 继承/泛型尾缀：`: EventArgs`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>脚本文件变更事件参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string RelativePath` | 83 | summary>变更的文件路径（相对于脚本项目根目录）。</summary> |
| `WatcherChangeTypes ChangeType` | 86 | summary>变更类型。</summary> |
| `string? AssemblyName` | 89 | summary>所属程序集名称（推断）。</summary> |

#### `YamaEngine.Scripting.ScriptInstanceState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptHotReload.cs:97`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>单个脚本组件实例的字段状态快照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TypeFullName` | 100 | summary>脚本类型全名（旧版本）。</summary> |
| `Guid EntityId` | 103 | summary>实例在 ECS 中的 Entity ID（用于重新关联）。</summary> |
| `Dictionary<string, object?> SerializedFields` | 106 | summary>被 [SerializeField] 标记的字段值字典。</summary> |
| `Dictionary<string, object?> PublicFields` | 109 | summary>公共字段/属性值（可选，用于无 SerializeField 的情况）。</summary> |

#### `YamaEngine.Scripting.AssemblyStateSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptHotReload.cs:113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>程序集级别的状态快照，包含所有脚本实例状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssemblyName` | 115 |  |
| `List<ScriptInstanceState> Instances` | 116 |  |
| `DateTime CapturedAt` | 117 |  |

#### `YamaEngine.Scripting.HotReloadOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptHotReload.cs:125`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>热重载系统配置选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ScriptProjectRoot` | 128 | summary>脚本项目根目录（包含 .csproj 的目录）。</summary> |
| `string OutputPath` | 131 | summary>编译输出目录（相对于 ScriptProjectRoot，默认 bin/Debug/net8.0）。</summary> |
| `int DebounceMs` | 134 | summary>文件变更防抖动延迟（毫秒），默认 300ms。</summary> |
| `int MaxParallelCompilations` | 137 | summary>最大并行编译数，默认 Environment.ProcessorCount。</summary> |
| `bool EnableIncrementalCompilation` | 140 | summary>是否启用增量编译（使用 Roslyn 增量编译器），默认 true。</summary> |
| `bool AutoRollbackOnFailure` | 143 | summary>是否在编译失败时自动回滚，默认 true。</summary> |
| `string[] IncludePatterns` | 146 | summary>文件监听包含模式，默认 *.cs。</summary> |
| `string[] ExcludePatterns` | 149 | summary>文件监听排除模式。</summary> |
| `List<string> EngineAssemblyReferences` | 152 | summary>引擎程序集引用路径列表（用于编译时引用）。</summary> |
| `List<string> AdditionalReferences` | 155 | summary>额外的 NuGet 包引用路径。</summary> |

#### `YamaEngine.Scripting.CompilationResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptHotReload.cs:163`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>单次编译的结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 165 |  |
| `string AssemblyName` | 166 |  |
| `byte[]? AssemblyBytes` | 167 |  |
| `byte[]? PdbBytes` | 168 |  |
| `List<ScriptDiagnostic> Diagnostics` | 169 |  |
| `TimeSpan CompilationTime` | 170 |  |
| `string? OutputPath` | 171 |  |
| `Exception? Exception` | 172 |  |

#### `YamaEngine.Scripting.ScriptHotReload`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptHotReload.cs:183`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / C# 脚本热重载管理器。 / 负责监听脚本文件变更、增量编译、AssemblyLoadContext 卸载/加载、实例状态迁移。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event EventHandler<ScriptFileChangedEventArgs>? OnFileChanged` | 199 |  |
| `event EventHandler<ScriptReloadedEventArgs>? OnScriptReloaded` | 200 |  |
| `event EventHandler<ScriptReloadFailedEventArgs>? OnReloadFailed` | 201 |  |
| `event EventHandler<string>? OnCompilationStarted` | 202 |  |
| `event EventHandler<string>? OnCompilationCompleted` | 203 |  |
| `bool IsCompiling` | 206 | summary>是否正在编译中。</summary> |
| `IReadOnlyList<LoadedAssemblyInfo> LoadedAssemblies` | 209 | summary>当前加载的程序集信息列表。</summary> |
| `ScriptHotReload(HotReloadOptions options, ScriptAssemblyLoader assemblyLoader, ScriptEngine scriptEngine)` | 217 | summary> |
| `async Task<bool> TriggerReloadAsync(string assemblyName)` | 798 | summary> |
| `async Task ReloadAllAsync()` | 817 | summary> |
| `AssemblyStateSnapshot? GetStateSnapshot(string assemblyName)` | 829 | summary> |
| `void SetWatcherEnabled(bool enabled)` | 838 | summary> |
| `void Dispose()` | 848 |  |
| `string FullPath` | 868 |  |
| `string RelativePath` | 869 |  |
| `WatcherChangeTypes ChangeType` | 870 |  |
| `string? AssemblyName` | 871 |  |
| `DateTime Timestamp` | 872 |  |
| `string? OldFullPath` | 873 |  |

### 源文件 `YamaEngine/Scripting/ScriptRegistry.cs`

该文件 862 行；下列 3 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Reflection`, `System.Runtime.CompilerServices`, `YamaEngine.Core`, `YamaEngine.ECS`

#### `YamaEngine.Scripting.ScriptInstanceSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptRegistry.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Snapshot of a single script instance's serializable state, used to preserve / data across hot-reload cycles.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 22 | summary>The entity the script was attached to.</summary> |
| `string TypeName` | 25 | summary>The full type name of the script.</summary> |
| `bool Enabled` | 28 | summary>Whether the script was enabled at snapshot time.</summary> |
| `Dictionary<string, object?> FieldValues` | 31 | summary>Captured field values keyed by field name.</summary> |

#### `YamaEngine.Scripting.ScriptStateSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptRegistry.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Snapshot of all script instances, captured before an assembly hot-reload / and restored after the new assembly is loaded.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<ScriptInstanceSnapshot> Instances` | 41 | summary>All instance snapshots.</summary> |
| `int Count` | 44 | summary>Number of captured instances.</summary> |

#### `YamaEngine.Scripting.ScriptRegistry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptRegistry.cs:56`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：38
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Registry of all discovered script types and live script instances.  Manages / instance creation, lifecycle dispatch (Awake → Start → Update → … → OnDestroy),

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int RegisteredTypeCount` | 83 | summary>Number of registered script types.</summary> |
| `int InstanceCount` | 86 | summary>Number of live script instances.</summary> |
| `int EntityWithScriptsCount` | 89 | summary>Number of entities that have at least one script.</summary> |
| `ScriptStateSnapshot CaptureStateSnapshot()` | 92 | summary>捕获所有脚本实例的当前状态快照（用于热重载保留状态）。</summary> |
| `void RestoreStateSnapshot(ScriptStateSnapshot snapshot)` | 117 | summary>从快照恢复脚本实例字段（热重载后保留状态）。</summary> |
| `ScriptRegistry(EntityComponentSystem ecs, EngineSystems engine)` | 137 |  |
| `ScriptRegistry()` | 147 | summary>无依赖的延迟构造 (引擎系统稍后通过 BindEngineAPIs 注入)。</summary> |
| `bool RegisterType(Type type)` | 158 | summary> |
| `int RegisterAssembly(LoadedAssemblyInfo info)` | 189 | summary> |
| `bool UnregisterType(string typeName)` | 206 | summary> |
| `void ClearTypes()` | 221 | summary> |
| `bool IsTypeRegistered(string typeName)` | 228 | summary>Checks whether a script type is registered.</summary> |
| `Type? GetRegisteredType(string typeName)` | 234 | summary>Looks up a registered script type by name.</summary> |
| `IReadOnlyList<Type> GetRegisteredTypes()` | 241 | summary>Returns all registered script types.</summary> |
| `IReadOnlyList<string> GetRegisteredTypeNames()` | 247 | summary>Returns the registered names of all script types.</summary> |
| `ScriptComponent? AddScript(int entityId, string typeName)` | 263 | summary> |
| `T? AddScript<T>(int entityId) where T : ScriptComponent` | 294 | summary> |
| `ScriptComponent? AddScript(int entityId, Type type)` | 302 | summary> |
| `ScriptComponent? AddScript(int entityId, ScriptComponent instance)` | 334 | summary> |
| `T? GetScript<T>(int entityId) where T : ScriptComponent` | 404 | summary>Gets the first script of type <typeparamref name="T"/> on an entity.</summary> |
| `ScriptComponent? GetScript(int entityId, string typeName)` | 417 | summary>Gets a script by its full type name on an entity.</summary> |
| `IReadOnlyList<ScriptComponent> GetScripts(int entityId)` | 431 | summary>Returns all scripts attached to an entity (copy of the list).</summary> |
| `List<T> GetScriptsOfType<T>() where T : ScriptComponent` | 439 | summary>Returns all scripts of type <typeparamref name="T"/> across all entities.</summary> |
| `IReadOnlyList<int> GetEntitiesWithScripts()` | 450 | summary>Returns all entity IDs that have at least one script.</summary> |
| `IReadOnlyList<ScriptComponent> GetAllInstances()` | 456 | summary>Returns all live script instances (copy).</summary> |
| `bool HasScript(int entityId, string typeName)` | 462 | summary>Checks whether an entity has at least one script of the given type name.</summary> |
| `bool HasScript<T>(int entityId) where T : ScriptComponent` | 468 | summary>Checks whether an entity has at least one script of type <typeparamref name="T"/>.</summary> |
| `bool RemoveScript(int entityId, string typeName)` | 480 | summary> |
| `bool RemoveScript<T>(int entityId) where T : ScriptComponent` | 497 | summary>Removes the first script of type <typeparamref name="T"/> from an entity.</summary> |
| `int RemoveAllScripts(int entityId)` | 512 | summary>Removes all scripts from an entity.</summary> |
| `void Destroy(ScriptComponent instance)` | 525 | summary> |
| `void Update(float deltaTime)` | 550 | summary> |
| `void FixedUpdate(float fixedDeltaTime)` | 587 | summary>Called at a fixed interval for physics-related script logic.</summary> |
| `void LateUpdate(float deltaTime)` | 605 | summary>Called after all Update calls have finished.</summary> |
| `void DestroyAllInstances()` | 664 | summary> |
| `ScriptStateSnapshot CaptureState()` | 683 | summary> |
| `int RestoreState(ScriptStateSnapshot snapshot)` | 730 | summary> |
| `void Dispose()` | 853 | summary>Destroys all instances and unregisters from ECS events.</summary> |

### 源文件 `YamaEngine/Scripting/ScriptRuntime.cs`

该文件 1390 行；下列 9 个类型声明。
文件级 using（18）：`Microsoft.CodeAnalysis`, `Microsoft.CodeAnalysis.CSharp`, `Microsoft.CodeAnalysis.Emit`, `Microsoft.CodeAnalysis.Text`, `System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Reflection`, `System.Runtime.InteropServices`, `System.Threading`, `YamaEngine.Audio`, `YamaEngine.Config.LogLevel = LogLevel`, `YamaEngine.ECS`, `YamaEngine.Input`, `YamaEngine.Physics`

#### `YamaEngine.Scripting.ScriptCompiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptRuntime.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 使用 Microsoft.CodeAnalysis.CSharp (Roslyn) 编译 C# 脚本源码到内存 Assembly。 / 不写磁盘, 所有编译产物仅在内存中。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EmitDebugInfo` | 52 | summary>是否生成调试信息 (PDB)。</summary> |
| `OptimizationLevel OptimizationLevel` | 55 | summary>优化级别。</summary> |
| `bool AllowUnsafe` | 58 | summary>是否允许 unsafe 代码。</summary> |
| `IReadOnlyList<ScriptDiagnostic> LastDiagnostics` | 61 | summary>上次编译的诊断信息 (错误 + 警告)。</summary> |
| `bool LastCompileSucceeded` | 64 | summary>上次编译是否成功。</summary> |
| `Assembly? Compile(ScriptSource source)` | 80 | summary> |
| `Assembly? CompileSource(string sourceCode, string assemblyName = "YamaScript", string filePath = "Script.cs")` | 249 | summary> |
| `void ClearReferenceCache()` | 322 | summary>清除引用缓存 (当引擎 Assembly 更新后调用)。</summary> |

#### `YamaEngine.Scripting.ScriptInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptRuntime.cs:336`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 脚本实例。从编译后的 Assembly 创建类型实例, 通过反射调用生命周期方法 / (OnStart/OnUpdate/OnDestroy), 并绑定到 ECS Entity。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `object Instance` | 341 | summary>脚本实例的实际对象。</summary> |
| `Type ScriptType` | 344 | summary>脚本类型的 Type 信息。</summary> |
| `int EntityId` | 347 | summary>绑定的 ECS 实体 ID。</summary> |
| `string FullName` | 350 | summary>脚本的全名 (命名空间.类名)。</summary> |
| `bool IsStarted` | 353 | summary>是否已调用 OnStart。</summary> |
| `bool IsDestroyed` | 356 | summary>是否已销毁。</summary> |
| `bool Enabled` | 359 | summary>是否启用。</summary> |
| `string SourcePath` | 362 | summary>编译来源文件路径 (用于热重载)。</summary> |
| `ScriptInstance(Type scriptType, int entityId, EntityComponentSystem? ecs = null)` | 383 | summary> |
| `void OnStart()` | 413 | summary> |
| `void OnUpdate(float deltaTime)` | 434 | summary> |
| `void OnDestroy()` | 456 | summary> |
| `void BindEntity(int entityId, EntityComponentSystem? ecs)` | 481 | summary> |
| `Dictionary<string, object?> GetFieldValues()` | 548 | summary> |
| `void SetFieldValue(string fieldName, object? value)` | 563 | summary> |
| `override string ToString()` | 612 | inheritdoc/> |
| `void Dispose()` | 615 | inheritdoc/> |

#### `YamaEngine.Scripting.ScriptRuntimeManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/ScriptRuntime.cs:629`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 脚本运行时管理器。管理所有脚本实例的生命周期、每帧更新和热重载。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EntityComponentSystem ECS` | 634 | summary>ECS 实体组件系统。</summary> |
| `PhysicsWorld? Physics` | 637 | summary>物理世界 (可为 null)。</summary> |
| `InputSystem Input` | 640 | summary>输入系统。</summary> |
| `AdvancedAudioEngine? Audio` | 643 | summary>音频引擎 (可为 null)。</summary> |
| `ScriptCompiler Compiler` | 646 | summary>脚本编译器。</summary> |
| `bool IsDisposed` | 657 | summary>是否已被释放。</summary> |
| `bool IsPaused` | 660 | summary>是否暂停脚本更新。</summary> |
| `ScriptRuntimeManager(` | 680 | summary> |
| `ScriptInstance? RegisterScript(Assembly assembly, string typeName, int entityId)` | 707 | summary> |
| `ScriptInstance? CompileAndRegister(ScriptSource source, string typeName, int entityId)` | 737 | summary> |
| `void UnregisterScript(ScriptInstance instance)` | 759 | summary> |
| `void UnregisterScriptsForEntity(int entityId)` | 770 | summary> |
| `IReadOnlyList<ScriptInstance> GetInstances()` | 785 | summary> |
| `List<ScriptInstance> GetScriptsForEntity(int entityId)` | 790 | summary> |
| `void StartAll()` | 803 | summary> |
| `void Tick(float deltaTime)` | 816 | summary> |
| `void EnableHotReload(string watchPath, string filePattern = "*.cs")` | 849 | summary> |
| `void DisableHotReload()` | 875 | summary> |
| `bool ReloadScript(string sourcePath, string typeName, string? sourceCode = null)` | 898 | summary> |
| `void Dispose()` | 1004 | inheritdoc/> |

#### `YamaEngine.Scripting.ScriptAPI`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/ScriptRuntime.cs:1029`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 脚本可用的静态 API。提供 Input / Transform / Physics / Audio / Debug 的简化访问。 / 脚本通过 <c>ScriptAPI.Input.IsKeyDown("W")</c> 等方式调用。

#### `YamaEngine.Scripting.Input`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/ScriptRuntime.cs:1058`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>输入 API。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool IsKeyDown(string key)` | 1064 | summary> |
| `static bool IsKeyDown(InputKey key)` | 1077 | summary> |
| `static bool IsKeyPressed(string key)` | 1085 | summary> |
| `static bool IsKeyReleased(string key)` | 1096 | summary> |

#### `YamaEngine.Scripting.Transform`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/ScriptRuntime.cs:1136`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>变换 API。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 GetPosition(int entity)` | 1139 | summary>获取实体的世界位置。</summary> |
| `static void SetPosition(int entity, Vector3 position)` | 1146 | summary>设置实体的世界位置。</summary> |
| `static Quaternion GetRotation(int entity)` | 1155 | summary>获取实体的旋转 (四元数)。</summary> |
| `static void SetRotation(int entity, Quaternion rotation)` | 1162 | summary>设置实体的旋转 (四元数)。</summary> |
| `static Vector3 GetScale(int entity)` | 1171 | summary>获取实体的缩放。</summary> |
| `static void SetScale(int entity, Vector3 scale)` | 1178 | summary>设置实体的缩放。</summary> |
| `static void Translate(int entity, Vector3 delta)` | 1187 | summary>平移实体。</summary> |
| `static Vector3 GetForward(int entity)` | 1196 | summary>获取实体的前向方向。</summary> |
| `static Vector3 GetRight(int entity)` | 1203 | summary>获取实体的右向方向。</summary> |
| `static Vector3 GetUp(int entity)` | 1210 | summary>获取实体的上向方向。</summary> |

#### `YamaEngine.Scripting.Physics`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/ScriptRuntime.cs:1222`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>物理 API。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RaycastHit Raycast(Vector3 origin, Vector3 direction, float maxDistance = 1000f)` | 1228 | summary> |
| `static List<RaycastHit> RaycastAll(Vector3 origin, Vector3 direction, float maxDistance = 1000f)` | 1254 | summary> |
| `static Vector3 GetGravity()` | 1283 | summary>获取重力。</summary> |
| `static void SetGravity(Vector3 gravity)` | 1290 | summary>设置重力。</summary> |

#### `YamaEngine.Scripting.Audio`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/ScriptRuntime.cs:1302`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>音频 API。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Play(string soundName, Vector3 position)` | 1309 | summary> |
| `static void Play2D(string soundName, float volume = 1f)` | 1332 | summary> |

#### `YamaEngine.Scripting.Debug`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/ScriptRuntime.cs:1358`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>调试 API。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static event Action<string, LogLevel>? OnLog` | 1361 | summary>日志消息事件 (编辑器可订阅)。</summary> |
| `static void Log(object? message)` | 1364 | summary>记录信息日志。</summary> |
| `static void LogWarning(object? message)` | 1372 | summary>记录警告日志。</summary> |
| `static void LogError(object? message)` | 1380 | summary>记录错误日志。</summary> |

### 源文件 `YamaEngine/Scripting/ScriptTemplates.cs`

该文件 353 行；下列 4 个类型声明。
文件级 using（3）：`System.Collections.Generic`, `System.Numerics`, `YamaEngine.Scripting`

#### `YamaEngine.Scripting.ScriptTemplates`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/ScriptTemplates.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 预置脚本模板集合。每个模板是完整的 C# 源码字符串, 可直接编译。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static IEnumerable<string> GetTemplateNames()` | 47 | summary>获取所有可用模板的名称。</summary> |
| `static string? GetTemplate(string name)` | 54 | summary> |
| `static IReadOnlyDictionary<string, string> GetAllTemplates()` | 62 | summary> |
| `const string PlayerControllerSource = @"using System` | 73 | summary> |
| `const string RotatingObjectSource = @"using System` | 88 | summary> |

#### `YamaEngine.Scripting.RotatingObject`

- 类别：`public class`
- 声明位置：`YamaEngine/Scripting/ScriptTemplates.cs:93`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>持续旋转的物体。可配置旋转轴和速度。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Axis = new Vector3(0, 1, 0)` | 98 | summary>旋转轴 (会被自动归一化)。</summary> |
| `float Speed = 45.0f` | 101 | summary>旋转速度 (度/秒)。</summary> |
| `bool RandomAxisOnStart = false` | 104 | summary>是否在 OnStart 时随机化旋转轴。</summary> |
| `int EntityId` | 109 | summary>绑定的实体 ID。</summary> |
| `void OnStart()` | 113 |  |
| `void OnUpdate(float dt)` | 133 |  |
| `void OnDestroy()` | 144 |  |
| `const string TriggerZoneSource = @"using System` | 160 | summary> |

#### `YamaEngine.Scripting.TriggerZone`

- 类别：`public class`
- 声明位置：`YamaEngine/Scripting/ScriptTemplates.cs:165`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>触发区域。当其他实体进入范围时触发事件。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TriggerRadius = 3.0f` | 170 | summary>触发半径。</summary> |
| `string EnterSound = ""TriggerEnter""` | 173 | summary>进入触发时播放的音效名称。</summary> |
| `string ExitSound = ""TriggerExit""` | 176 | summary>离开触发时播放的音效名称。</summary> |
| `float CheckInterval = 0.1f` | 179 | summary>检测间隔 (秒)。避免每帧检测。</summary> |
| `int EntityId` | 184 | summary>绑定的实体 ID。</summary> |
| `void OnStart()` | 197 |  |
| `void OnUpdate(float dt)` | 206 |  |
| `void OnDestroy()` | 256 |  |
| `const string FollowTargetSource = @"using System` | 271 | summary> |

#### `YamaEngine.Scripting.FollowTarget`

- 类别：`public class`
- 声明位置：`YamaEngine/Scripting/ScriptTemplates.cs:276`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>跟随目标。平滑追踪指定实体的位置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TargetEntityId = -1` | 281 | summary>目标实体 ID (-1 表示未设置)。</summary> |
| `float FollowSpeed = 3.0f` | 284 | summary>跟随速度 (越大越快)。</summary> |
| `float KeepDistance = 2.0f` | 287 | summary>与目标保持的距离。</summary> |
| `float HeightOffset = 0.0f` | 290 | summary>跟随高度偏移。</summary> |
| `bool LookAtTarget = true` | 293 | summary>是否面向目标。</summary> |
| `int EntityId` | 298 | summary>自身的实体 ID。</summary> |
| `void OnStart()` | 302 |  |
| `void OnUpdate(float dt)` | 307 |  |
| `void OnDestroy()` | 346 |  |

### 源文件 `YamaEngine/Scripting/VisualScriptingSystem.cs`

该文件 2662 行；下列 54 个类型声明。
文件级 using（10）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.Linq`, `System.Numerics`, `System.Reflection`, `System.Text`, `YamaEngine.Core`, `YamaEngine.ECS`, `YamaEngine.Gameplay`

#### `YamaEngine.Scripting.NodeScriptDataType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 蓝图引脚支持的数据类型。Exec 表示执行流引脚（白色脉冲引脚）， / 其余为数据引脚。该枚举同时用于类型检查与序列化。

#### `YamaEngine.Scripting.PinDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>引脚方向：输入或输出。</summary>

#### `YamaEngine.Scripting.NodeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:66`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>蓝图节点分类，用于编辑器分组与颜色标识。</summary>

#### `YamaEngine.Scripting.NodeScriptTypeUtils`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:86`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 蓝图数据类型工具集：提供默认值、CLR 类型映射与类型转换， / 供执行器与编译器共享。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static object? GetDefault(NodeScriptDataType type)` | 89 | summary>返回指定蓝图类型的默认值（盒装）。</summary> |
| `static Type GetClrType(NodeScriptDataType type)` | 104 | summary>返回蓝图类型对应的 CLR 类型。</summary> |
| `static bool TryConvert(object? value, NodeScriptDataType target, out object? result)` | 122 | summary> |
| `static bool AreCompatible(NodeScriptDataType a, NodeScriptDataType b)` | 153 | summary>判断两个蓝图类型是否可相互连接（含宽松数值转换）。</summary> |

#### `YamaEngine.Scripting.NodeScriptPin`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:176`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 蓝图引脚：节点上的连接点。分输入/输出，分执行(Exec)/数据。 / 数据引脚可持有字面量默认值（未连接时使用）与运行时缓存值。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 179 | summary>引脚唯一标识。</summary> |
| `string Name` | 182 | summary>引脚显示名称（如 "Then"、"True"、"A"）。</summary> |
| `PinDirection Direction` | 185 | summary>引脚方向。</summary> |
| `NodeScriptDataType DataType` | 188 | summary>引脚数据类型。</summary> |
| `object? DefaultValue` | 191 | summary>未连接时使用的字面量默认值（输入数据引脚常用）。</summary> |
| `object? CachedValue` | 194 | summary>运行时缓存值：执行型节点在 Execute 后将输出数据写入此处，供数据拉取读取。</summary> |
| `Vector2 EditorOffset` | 197 | summary>编辑器中的相对偏移（仅 UI 用途）。</summary> |
| `bool IsExec` | 200 | summary>是否为执行流引脚。</summary> |
| `NodeScriptPin(string name, PinDirection direction, NodeScriptDataType dataType, object? defaultValue = null)` | 203 | summary>构造引脚。</summary> |
| `void ResetCache()` | 213 | summary>重置运行时缓存（每次事件触发前调用）。</summary> |

#### `YamaEngine.Scripting.NodeScriptLink`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:221`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 蓝图连线：从源输出引脚到目标输入引脚的有向连接。 / 支持多对多（一个输出可连多个输入，一个输入仅接受一条来源——

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 224 | summary>连线唯一标识。</summary> |
| `Guid SourceNodeId` | 227 | summary>源节点 ID。</summary> |
| `Guid SourcePinId` | 230 | summary>源输出引脚 ID。</summary> |
| `Guid TargetNodeId` | 233 | summary>目标节点 ID。</summary> |
| `Guid TargetPinId` | 236 | summary>目标输入引脚 ID。</summary> |
| `NodeScriptLink(Guid sourceNodeId, Guid sourcePinId, Guid targetNodeId, Guid targetPinId)` | 239 | summary>构造连线。</summary> |

#### `YamaEngine.Scripting.NodeScriptNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:256`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 蓝图节点基类。所有节点拥有输入/输出引脚列表，并提供两个核心虚方法： / · <see cref="Execute"/> —— 执行流到达本节点时调用，返回下一个要跟随的输出执行引脚。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 259 | summary>节点唯一标识。</summary> |
| `string Title` | 262 | summary>节点显示标题。</summary> |
| `NodeType NodeType` | 265 | summary>节点分类。</summary> |
| `List<NodeScriptPin> InputPins` | 268 | summary>输入引脚列表。</summary> |
| `List<NodeScriptPin> OutputPins` | 271 | summary>输出引脚列表。</summary> |
| `Vector2 EditorPosition` | 274 | summary>编辑器坐标（仅 UI 用途）。</summary> |
| `virtual bool IsPure` | 277 | summary>是否为纯数据节点（无执行流引脚，由数据拉取驱动）。</summary> |
| `virtual string FactoryName` | 280 | summary>节点工厂名称（用于序列化反序列化与编译器识别）。</summary> |
| `NodeScriptNode(string title)` | 282 |  |
| `NodeScriptPin AddExecInput()` | 290 | summary>添加一个输入执行引脚（名为 "Exec"）。</summary> |
| `NodeScriptPin AddExecOutput(string name = "Then")` | 294 | summary>添加一个输出执行引脚。</summary> |
| `NodeScriptPin AddDataInput(string name, NodeScriptDataType type, object? defaultValue = null)` | 298 | summary>添加一个输入数据引脚。</summary> |
| `NodeScriptPin AddDataOutput(string name, NodeScriptDataType type)` | 302 | summary>添加一个输出数据引脚。</summary> |
| `NodeScriptPin AddPin(string name, PinDirection dir, NodeScriptDataType type, object? defaultValue = null)` | 305 |  |
| `NodeScriptPin? GetInputExecPin()` | 315 | summary>获取（唯一的）输入执行引脚，没有则返回 null。</summary> |
| `NodeScriptPin? GetOutputExecPin(string name)` | 318 | summary>按名获取输出执行引脚。</summary> |
| `IEnumerable<NodeScriptPin> OutputExecPins` | 322 | summary>所有输出执行引脚。</summary> |
| `NodeScriptPin? GetInputPin(string name)` | 325 | summary>按名获取输入数据引脚。</summary> |
| `NodeScriptPin? GetOutputPin(string name)` | 328 | summary>按名获取输出数据引脚。</summary> |
| `virtual NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 336 | summary> |
| `virtual object? EvaluateOutput(NodeScriptPin pin, NodeScriptExecutionContext ctx)` | 343 | summary> |
| `object? EvaluateInput(string pinName, NodeScriptExecutionContext ctx)` | 347 | summary>从输入数据引脚拉取值（经执行器解析连线与递归求值）。</summary> |
| `T? EvaluateInputAs<T>(string pinName, NodeScriptExecutionContext ctx)` | 355 | summary>从输入数据引脚拉取值并转换为指定类型。</summary> |
| `virtual void ResetCaches()` | 365 | summary>重置所有输出引脚缓存（事件触发前调用，避免脏读）。</summary> |

#### `YamaEngine.Scripting.NodeScriptGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:375`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 蓝图图：一组节点与连线的集合，包含事件入口点。 / 这是蓝图的逻辑结构容器，可序列化为 <see cref="NodeScriptAsset"/>。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<NodeScriptNode> Nodes` | 378 | summary>图中所有节点。</summary> |
| `List<NodeScriptLink> Links` | 381 | summary>图中所有连线。</summary> |
| `List<Guid> EntryPointNodeIds` | 384 | summary>事件入口节点 ID 列表（事件节点）。</summary> |
| `T AddNode<T>(T node) where T : NodeScriptNode` | 387 | summary>添加节点并返回该节点。</summary> |
| `NodeScriptNode? FindNode(Guid id)` | 397 | summary>按 ID 查找节点。</summary> |
| `NodeScriptNode? FindNodeByPin(Guid pinId)` | 400 | summary>按引脚 ID 查找所属节点。</summary> |
| `NodeScriptPin? FindPin(Guid pinId)` | 404 | summary>按 ID 查找引脚。</summary> |
| `NodeScriptLink? Link(Guid sourcePinId, Guid targetPinId)` | 417 | summary>创建一条连线（自动校验引脚方向与类型兼容性）。</summary> |
| `bool RemoveLink(Guid linkId)` | 439 | summary>移除一条连线。</summary> |
| `IEnumerable<NodeScriptLink> LinksFrom(Guid sourcePinId)` | 442 | summary>查找从指定输出引脚出发的连线。</summary> |
| `NodeScriptLink? LinkTo(Guid targetPinId)` | 446 | summary>查找连入指定输入引脚的连线（数据输入仅一条，执行可多条）。</summary> |
| `NodeScriptPin? GetLinkedTargetPin(NodeScriptPin sourceOutputPin)` | 450 | summary>获取从指定输出执行引脚连到的目标输入引脚（取第一条）。</summary> |
| `NodeScriptPin? GetLinkedSourcePin(NodeScriptPin targetInputPin)` | 457 | summary>获取连入指定输入引脚的源输出引脚。</summary> |
| `IEnumerable<EventNode> EventNodes` | 464 | summary>获取所有事件节点。</summary> |
| `EventNode? FindEvent(string eventName)` | 467 | summary>按事件名查找事件节点。</summary> |
| `void ResetAllCaches()` | 471 | summary>重置全图节点缓存。</summary> |

#### `YamaEngine.Scripting.EventNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:486`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 事件节点基类：蓝图的执行入口。每个事件节点有一个输出执行引脚 "Then"， / 以及若干输出数据引脚表示事件参数（从 <see cref="NodeScriptExecutionContext.EventArguments"/> 读取）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract string EventName` | 489 | summary>事件名称（如 "OnBeginPlay"），用于触发匹配。</summary> |
| `virtual string Description` | 492 | summary>事件描述（编辑器显示）。</summary> |
| `EventNode(string title) : base(title)` | 494 |  |
| `override object? EvaluateOutput(NodeScriptPin pin, NodeScriptExecutionContext ctx)` | 502 | summary>事件参数从上下文 EventArguments 读取。</summary> |

#### `YamaEngine.Scripting.OnBeginPlayNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:513`
- 继承/泛型尾缀：`: EventNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>游戏开始时触发（对应 Actor/Script 的 BeginPlay）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string EventName` | 515 |  |
| `OnBeginPlayNode() : base("On Begin Play")` | 516 |  |

#### `YamaEngine.Scripting.OnEndPlayNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:520`
- 继承/泛型尾缀：`: EventNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>游戏结束/销毁时触发。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string EventName` | 522 |  |
| `OnEndPlayNode() : base("On End Play")` | 523 |  |

#### `YamaEngine.Scripting.OnTickNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:527`
- 继承/泛型尾缀：`: EventNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>每帧触发，输出 DeltaSeconds 数据引脚。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string EventName` | 529 |  |
| `OnTickNode() : base("Event Tick")` | 530 |  |

#### `YamaEngine.Scripting.OnCollisionNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:537`
- 继承/泛型尾缀：`: EventNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>物理碰撞时触发，输出 Other Entity。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string EventName` | 539 |  |
| `OnCollisionNode() : base("On Collision")` | 540 |  |

#### `YamaEngine.Scripting.OnOverlapNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:549`
- 继承/泛型尾缀：`: EventNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>重叠区域进入时触发。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string EventName` | 551 |  |
| `OnOverlapNode() : base("On Overlap")` | 552 |  |

#### `YamaEngine.Scripting.OnCustomEventNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:559`
- 继承/泛型尾缀：`: EventNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>自定义事件节点：通过名称触发，可携带任意参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string EventName` | 561 |  |
| `string CustomName` | 563 | summary>自定义事件名（可编辑）。</summary> |
| `OnCustomEventNode() : base("Custom Event")` | 564 |  |

#### `YamaEngine.Scripting.OnKeyPressedNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:570`
- 继承/泛型尾缀：`: EventNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>按键按下时触发，输出 Key 名称。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string EventName` | 572 |  |
| `string KeyName` | 574 | summary>监听的按键名（默认空表示任意键）。</summary> |
| `OnKeyPressedNode() : base("Key Pressed")` | 575 |  |

#### `YamaEngine.Scripting.OnKeyReleasedNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:582`
- 继承/泛型尾缀：`: EventNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>按键松开时触发。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string EventName` | 584 |  |
| `string KeyName` | 585 |  |
| `OnKeyReleasedNode() : base("Key Released")` | 586 |  |

#### `YamaEngine.Scripting.OnAxisInputNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:593`
- 继承/泛型尾缀：`: EventNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>输入轴持续输入时触发，输出轴值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string EventName` | 595 |  |
| `string AxisName` | 597 | summary>轴名称（如 "MoveForward"）。</summary> |
| `OnAxisInputNode() : base("Axis Input")` | 598 |  |

#### `YamaEngine.Scripting.OnTakeDamageNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:607`
- 继承/泛型尾缀：`: EventNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>受到伤害时触发，输出 Damage 量与伤害来源实体。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string EventName` | 609 |  |
| `OnTakeDamageNode() : base("On Take Damage")` | 610 |  |

#### `YamaEngine.Scripting.OnDeathNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:618`
- 继承/泛型尾缀：`: EventNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>死亡时触发。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string EventName` | 620 |  |
| `OnDeathNode() : base("On Death")` | 621 |  |

#### `YamaEngine.Scripting.OnSpawnNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:628`
- 继承/泛型尾缀：`: EventNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>生成时触发。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string EventName` | 630 |  |
| `OnSpawnNode() : base("On Spawn")` | 631 |  |

#### `YamaEngine.Scripting.OnInteractNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:635`
- 继承/泛型尾缀：`: EventNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>交互时触发（玩家与对象交互）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string EventName` | 637 |  |
| `OnInteractNode() : base("On Interact")` | 638 |  |

#### `YamaEngine.Scripting.BranchNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:652`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 分支节点：根据布尔条件选择执行 True 或 False 分支。 / 两个分支各自作为独立子链执行（ExecuteChain），执行后当前链终止。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BranchNode() : base("Branch")` | 654 |  |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 662 |  |

#### `YamaEngine.Scripting.SequenceNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:676`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 顺序节点：依次执行多个输出执行引脚（Then 0..N），各为独立子链。 / 执行完所有子链后终止。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int OutputCount` | 678 |  |
| `SequenceNode(int outputCount = 4) : base("Sequence")` | 680 |  |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 689 |  |

#### `YamaEngine.Scripting.WhileLoopNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:704`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / While 循环节点：当 Condition 为真时反复执行 Loop Body 子链， / 结束后从 Completed 继续。含最大迭代数保护防止死循环。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WhileLoopNode() : base("While Loop")` | 706 |  |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 715 |  |

#### `YamaEngine.Scripting.ForLoopNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:735`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / For 循环节点：从 First 索引到 Last 索引（含），每次执行 Loop Body 并输出当前索引。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ForLoopNode() : base("For Loop")` | 737 |  |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 748 |  |

#### `YamaEngine.Scripting.ForEachLoopNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:774`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / ForEach 遍历节点：遍历数组（Object 类型，需为 IEnumerable）， / 每次输出当前元素与索引，执行 Loop Body，结束后从 Completed 继续。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ForEachLoopNode() : base("For Each Loop")` | 776 |  |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 787 |  |

#### `YamaEngine.Scripting.GateNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:818`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 门控节点：Open/Close/Toggle 控制开关，Enter 到来时若门开则从 Exit 输出，否则阻断。 / 状态保存在 <see cref="NodeScriptInstance.State"/>。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GateNode() : base("Gate")` | 820 |  |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 831 |  |

#### `YamaEngine.Scripting.DelayNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:853`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 延迟节点：将后续执行流挂起 DelaySeconds 秒后由执行器的 Update 恢复。 / 在顶层事件链中工作正确；循环体内的延迟为尽力而为（不阻塞循环）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DelayNode() : base("Delay")` | 855 |  |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 863 |  |

#### `YamaEngine.Scripting.DoOnceNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:878`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 只执行一次节点：首次执行时从 Then 输出并锁定；后续执行被阻断。 / 提供 Reset 输入引脚重置标志。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DoOnceNode() : base("Do Once")` | 880 |  |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 889 |  |

#### `YamaEngine.Scripting.SwitchOnIntNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:907`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 整数 Switch：根据 Selection 值选择对应 case 输出执行；无匹配则走 Default。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<int> CaseValues` | 910 | summary>case 值列表（可编辑）。</summary> |
| `SwitchOnIntNode() : base("Switch on Int")` | 912 |  |
| `NodeScriptPin AddCase(int value)` | 921 | summary>添加一个 case 并返回其执行输出引脚。</summary> |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 928 |  |

#### `YamaEngine.Scripting.SwitchOnStringNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:950`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>字符串 Switch：根据 Selection 字符串选择 case。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> CaseValues` | 952 |  |
| `SwitchOnStringNode() : base("Switch on String")` | 954 |  |
| `NodeScriptPin AddCase(string value)` | 962 |  |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 968 |  |

#### `YamaEngine.Scripting.GetVariableNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:993`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 读变量节点（纯）：从蓝图实例的局部变量表读取指定名称的变量值。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override bool IsPure` | 995 |  |
| `string VariableName` | 998 | summary>变量名。</summary> |
| `NodeScriptDataType VariableType` | 1001 | summary>变量类型。</summary> |
| `GetVariableNode() : base("Get Variable")` | 1003 |  |
| `override object? EvaluateOutput(NodeScriptPin pin, NodeScriptExecutionContext ctx)` | 1009 |  |

#### `YamaEngine.Scripting.SetVariableNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1019`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 写变量节点（执行型）：将输入值写入实例局部变量表，并从 Then 继续。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string VariableName` | 1022 | summary>变量名。</summary> |
| `NodeScriptDataType VariableType` | 1025 | summary>变量类型。</summary> |
| `SetVariableNode() : base("Set Variable")` | 1027 |  |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 1036 |  |

#### `YamaEngine.Scripting.MathOperatorNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1050`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 数学运算节点（纯）：支持加减乘除、取模、比较、逻辑运算。 / 两输入 A/B，一输出 Result。

#### `YamaEngine.Scripting.OpKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1053`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary>运算类型。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override bool IsPure` | 1060 |  |
| `OpKind Operation` | 1061 |  |
| `MathOperatorNode() : base("Math")` | 1063 |  |
| `override object? EvaluateOutput(NodeScriptPin pin, NodeScriptExecutionContext ctx)` | 1071 |  |

#### `YamaEngine.Scripting.CallFunctionNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1163`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 调用 C# 方法节点（执行型）：通过反射在目标对象上调用指定方法。 / 目标可为实例变量、实体组件或任意对象。结果输出到 Return Value。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TargetTypeName` | 1166 | summary>目标类型全名（静态方法或构造目标类型）。</summary> |
| `string MethodName` | 1169 | summary>方法名。</summary> |
| `bool IsStatic` | 1172 | summary>是否静态方法。</summary> |
| `List<NodeScriptDataType> ParameterTypes` | 1175 | summary>参数类型名列表（用于重载解析）。</summary> |
| `CallFunctionNode() : base("Call Function")` | 1177 |  |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 1187 |  |

#### `YamaEngine.Scripting.GetEntityPropertyNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1243`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 读取 ECS 实体组件属性节点（纯）：通过反射读取指定实体上指定组件的属性/字段。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override bool IsPure` | 1245 |  |
| `string ComponentTypeName` | 1248 | summary>组件类型全名。</summary> |
| `string PropertyName` | 1251 | summary>属性/字段名。</summary> |
| `GetEntityPropertyNode() : base("Get Entity Property")` | 1253 |  |
| `override object? EvaluateOutput(NodeScriptPin pin, NodeScriptExecutionContext ctx)` | 1260 |  |

#### `YamaEngine.Scripting.SetEntityPropertyNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1271`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 写入 ECS 实体组件属性节点（执行型）：通过反射设置属性并写回 ECS。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ComponentTypeName` | 1273 |  |
| `string PropertyName` | 1274 |  |
| `SetEntityPropertyNode() : base("Set Entity Property")` | 1276 |  |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 1285 |  |

#### `YamaEngine.Scripting.SpawnEntityNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1298`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 生成实体节点（执行型）：在 ECS 中创建新实体，输出其 ID。 / 可选输入 Name 与 Position。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SpawnEntityNode() : base("Spawn Entity")` | 1300 |  |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 1310 |  |

#### `YamaEngine.Scripting.DestroyEntityNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1324`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 销毁实体节点（执行型）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DestroyEntityNode() : base("Destroy Entity")` | 1326 |  |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 1334 |  |

#### `YamaEngine.Scripting.GetActorNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1346`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 获取 Actor 节点（纯）：返回当前蓝图所属 Actor，或按名在世界中查找。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override bool IsPure` | 1348 |  |
| `GetActorNode() : base("Get Actor")` | 1350 |  |
| `override object? EvaluateOutput(NodeScriptPin pin, NodeScriptExecutionContext ctx)` | 1357 |  |

#### `YamaEngine.Scripting.SetActorPropertyNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1372`
- 继承/泛型尾缀：`: NodeScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 设置 Actor 属性节点（执行型）：设置 Position/Rotation/Scale/Name。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PropertyName` | 1375 | summary>属性名。</summary> |
| `SetActorPropertyNode() : base("Set Actor Property")` | 1377 |  |
| `override NodeScriptPin? Execute(NodeScriptExecutionContext ctx)` | 1386 |  |

#### `YamaEngine.Scripting.NodeScriptExecutionContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1420`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 蓝图执行上下文：单次事件触发的运行时环境。 / 持有 ECS、引擎系统、世界、当前实例与实体、局部调用栈与事件参数。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EntityComponentSystem ECS` | 1423 | summary>ECS 实例。</summary> |
| `EngineSystems Engine` | 1426 | summary>引擎系统（时间/输入/日志等）。</summary> |
| `GameplayWorld? World` | 1429 | summary>玩法世界（可为空，若蓝图不依赖 Actor）。</summary> |
| `NodeScriptExecutor Executor` | 1432 | summary>执行器引用（用于子链执行、延迟调度、错误上报）。</summary> |
| `NodeScriptInstance Instance` | 1435 | summary>当前蓝图实例。</summary> |
| `int EntityId` | 1438 | summary>蓝图所附加的 ECS 实体 ID。</summary> |
| `Actor? Actor` | 1441 | summary>蓝图所附加的 Actor（若通过 ActorComponent 运行）。</summary> |
| `float DeltaTime` | 1444 | summary>当前帧 DeltaTime（OnTick 用）。</summary> |
| `Dictionary<string, object?> EventArguments` | 1447 | summary>事件参数（按引脚名索引）。</summary> |
| `Stack<Guid> CallStack` | 1450 | summary>调用栈（节点 ID），用于递归保护与调试。</summary> |
| `int Depth` | 1453 | summary>当前嵌套深度（执行 + 数据求值共用），超过阈值中断。</summary> |
| `NodeScriptPin? CurrentInputPin` | 1456 | summary>当前节点的入口输入引脚（多执行输入节点如 Gate/DoOnce 用于判定来源）。</summary> |

#### `YamaEngine.Scripting.NodeScriptExecutor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1468`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 蓝图执行器：核心运行时。负责： / · 注册/管理蓝图实例

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int MaxDepth = 256` | 1471 | summary>最大嵌套深度，防止无限递归。</summary> |
| `const int MaxLoopIterations = 1_000_000` | 1474 | summary>最大循环迭代数，防止死循环。</summary> |
| `string? LastError` | 1490 | summary>最近一次错误信息（调试用）。</summary> |
| `event Action<NodeScriptInstance, NodeScriptNode, Exception>? OnNodeError` | 1493 | summary>错误事件，可供编辑器/日志订阅。</summary> |
| `NodeScriptExecutor(EntityComponentSystem ecs, EngineSystems engine)` | 1495 |  |
| `void BindWorld(GameplayWorld? world)` | 1502 | summary>绑定玩法世界（用于 Actor 相关节点）。</summary> |
| `void RegisterInstance(NodeScriptInstance instance, int entityId, Actor? actor = null)` | 1507 | summary>注册一个蓝图实例到指定实体。</summary> |
| `void UnregisterInstance(NodeScriptInstance instance)` | 1515 | summary>取消注册。</summary> |
| `bool IsRegistered(int entityId)` | 1521 | summary>判断实体是否已注册蓝图。</summary> |
| `NodeScriptInstance? GetInstance(int entityId)` | 1524 | summary>获取实体上的首个蓝图实例。</summary> |
| `int InstanceCount` | 1528 | summary>已注册实例数。</summary> |
| `void TriggerEvent(NodeScriptInstance instance, string eventName,` | 1536 | summary> |
| `void ExecuteChain(NodeScriptPin? startOutputExecPin, NodeScriptExecutionContext ctx)` | 1571 | summary> |
| `object? EvaluateDataPin(NodeScriptPin inputPin, NodeScriptExecutionContext ctx)` | 1623 | summary> |
| `void ScheduleContinuation(NodeScriptExecutionContext ctx, Guid outputPinId, float delaySeconds)` | 1669 | summary>调度一个延迟续接：到时间后从指定输出执行引脚恢复执行。</summary> |
| `void Update(float dt)` | 1687 | summary> |
| `void ReportError(NodeScriptExecutionContext ctx, NodeScriptNode? node, string message)` | 1738 | summary>上报节点执行错误。</summary> |
| `void ReportError(NodeScriptExecutionContext ctx, NodeScriptNode? node, Exception ex)` | 1746 | summary>上报节点执行异常。</summary> |
| `NodeScriptInstance Instance = null!` | 1758 |  |
| `int EntityId` | 1759 |  |
| `Actor? Actor` | 1760 |  |
| `NodeScriptInstance Instance = null!` | 1765 |  |
| `int EntityId` | 1766 |  |
| `Actor? Actor` | 1767 |  |
| `Guid OutputPinId` | 1768 |  |
| `double TriggerTime` | 1769 |  |
| `Dictionary<string, object?> EventArgs = new()` | 1770 |  |

#### `YamaEngine.Scripting.NodeScriptAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1782`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 蓝图资产：可序列化的图结构容器。支持继承（ParentAsset）， / 子蓝图可扩展父蓝图的节点与变量。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 1785 | summary>资产唯一标识。</summary> |
| `string Name` | 1788 | summary>蓝图名称。</summary> |
| `string Description` | 1791 | summary>蓝图描述。</summary> |
| `NodeScriptGraph Graph` | 1794 | summary>蓝图图结构。</summary> |
| `Dictionary<string, NodeScriptDataType> VariableDefinitions` | 1797 | summary>蓝图变量定义表（变量名 → 类型）。</summary> |
| `Guid? ParentAssetId` | 1800 | summary>父蓝图 ID（继承），可为空。</summary> |
| `Dictionary<string, object?> DefaultVariableValues` | 1803 | summary>默认变量值表（变量名 → 盒装默认值）。</summary> |
| `void AddVariable(string name, NodeScriptDataType type, object? defaultValue = null)` | 1806 | summary>添加变量定义。</summary> |
| `void ApplyInheritance(NodeScriptAsset? parent)` | 1813 | summary>合并父蓝图的变量与节点（继承解析）。</summary> |

#### `YamaEngine.Scripting.NodeScriptInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1831`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 蓝图运行时实例：持有资产引用与实例局部状态（变量值 + 节点状态）。 / 同一资产可创建多个独立实例。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NodeScriptAsset Asset` | 1834 | summary>对应的蓝图资产。</summary> |
| `Dictionary<string, object?> Variables` | 1837 | summary>实例局部变量值表（变量名 → 值）。</summary> |
| `Dictionary<string, object?> State` | 1840 | summary>节点状态表（如 DoOnce 标志、Gate 开关），键为 "节点Id::状态名"。</summary> |
| `bool IsActive` | 1843 | summary>实例是否已激活。</summary> |
| `NodeScriptInstance(NodeScriptAsset asset)` | 1845 |  |
| `object? GetVariable(string name, object? defaultValue = null)` | 1854 | summary>读取变量（不存在则返回默认）。</summary> |
| `void SetVariable(string name, object? value)` | 1858 | summary>写入变量。</summary> |
| `T GetState<T>(string key, T defaultValue)` | 1861 | summary>读取节点状态。</summary> |
| `void SetState(string key, object? value)` | 1868 | summary>写入节点状态。</summary> |
| `void Reset()` | 1871 | summary>重置实例状态（变量回默认，清空节点状态）。</summary> |

#### `YamaEngine.Scripting.NodeScriptComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1885`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / ECS 蓝图组件（值类型，实现 IComponent）。 / 附加到 ECS 实体以标记其携带蓝图。实际运行时实例由

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string NodeScriptAssetId` | 1888 | summary>蓝图资产 ID（名称或 Guid 字符串）。</summary> |
| `bool AutoStart` | 1891 | summary>是否自动在 BeginPlay 时启动。</summary> |
| `bool TickEnabled` | 1894 | summary>是否启用 OnTick。</summary> |
| `NodeScriptComponent(string assetId, bool autoStart = true, bool tickEnabled = true)` | 1896 |  |

#### `YamaEngine.Scripting.NodeScriptActorComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1909`
- 继承/泛型尾缀：`: ActorComponent`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / Gameplay 层蓝图组件（OOP，继承 ActorComponent）。 / 将 Actor 生命周期事件桥接到蓝图事件系统。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static NodeScriptExecutor? SharedExecutor` | 1912 | summary>共享执行器（引擎启动时设置）。</summary> |
| `static GameplayWorld? SharedWorld` | 1915 | summary>共享玩法世界（引擎启动时设置）。</summary> |
| `NodeScriptAsset? Asset` | 1918 | summary>本组件使用的蓝图资产。</summary> |
| `NodeScriptInstance? Instance` | 1921 | summary>运行时实例。</summary> |
| `bool IsRegistered` | 1924 | summary>是否已注册到执行器。</summary> |
| `NodeScriptActorComponent()` | 1926 |  |
| `override void OnBeginPlay()` | 1932 |  |
| `override void OnTick(float deltaTime)` | 1942 |  |
| `override void OnEndPlay()` | 1947 |  |

#### `YamaEngine.Scripting.NodeScriptSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:1962`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 蓝图系统（实现 ISystem）：扫描 ECS 中携带 <see cref="NodeScriptComponent"/> 的实体， / 自动创建实例并交由执行器管理生命周期与每帧更新。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1965 | summary>系统名称。</summary> |
| `NodeScriptExecutor Executor` | 1972 | summary>暴露执行器供外部触发事件。</summary> |
| `NodeScriptSystem(EntityComponentSystem ecs, EngineSystems engine)` | 1974 |  |
| `void Update(float dt, EntityComponentSystem ecs)` | 1982 | summary>每帧更新：同步新实体 + 推进执行器。</summary> |

#### `YamaEngine.Scripting.NodeScriptAssetDatabase`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:2012`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 蓝图资产数据库：按 ID/名称注册与查找蓝图资产。 / 供 <see cref="NodeScriptSystem"/> 与编辑器使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Register(NodeScriptAsset asset)` | 2018 | summary>注册资产。</summary> |
| `static NodeScriptAsset? Get(string idOrName)` | 2026 | summary>按 ID 或名称查找。</summary> |
| `static NodeScriptAsset? Get(Guid id)` | 2035 | summary>按 Guid 查找。</summary> |
| `static bool Unregister(string name)` | 2038 | summary>取消注册。</summary> |
| `static void Clear()` | 2047 | summary>清空数据库。</summary> |
| `static IReadOnlyCollection<NodeScriptAsset> All` | 2054 | summary>所有已注册资产。</summary> |

#### `YamaEngine.Scripting.NodeScriptNodeFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:2061`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 节点工厂：按工厂名称创建节点实例，用于反序列化与编辑器拖放。 / 支持注册自定义节点类型。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Register(string factoryName, Func<NodeScriptNode> creator)` | 2071 | summary>注册一个节点构造器。</summary> |
| `static NodeScriptNode? Create(string factoryName)` | 2078 | summary>按工厂名创建节点。</summary> |

#### `YamaEngine.Scripting.NodeScriptRuntime`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:2133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 蓝图运行时反射助手：封装对 ECS 组件的非泛型反射访问、 / 类型与方法查找，供执行型节点与编译产物调用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Type? FindType(string fullName)` | 2136 | summary>按全名查找类型（扫描所有已加载程序集）。</summary> |
| `static MethodInfo? FindMethod(Type type, string methodName, Type[] argTypes)` | 2161 | summary>查找方法（按名与参数类型，含基类查找）。</summary> |
| `static object? GetEntityProperty(EntityComponentSystem ecs, int entityId, string componentTypeName, string propertyName)` | 2184 | summary>非泛型读取 ECS 实体组件属性。</summary> |
| `static void SetEntityProperty(EntityComponentSystem ecs, int entityId, string componentTypeName, string propertyName, object? value)` | 2203 | summary>非泛型写入 ECS 实体组件属性（读出→改→写回）。</summary> |

#### `YamaEngine.Scripting.NodeScriptCompiler`

- 类别：`public static class`
- 声明位置：`YamaEngine/Scripting/VisualScriptingSystem.cs:2266`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Scripting`
- 源码注释摘要：summary> / 蓝图编译器：将蓝图图结构编译为 C# 源码（派生自 <see cref="ScriptComponent"/>）， / 并可经 <see cref="ScriptEngine"/> 的 Roslyn 编译器编译为程序集，实现性能优化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string GenerateCSharp(NodeScriptAsset asset, string className, string ns = "YamaCompiledNodeScripts")` | 2274 | summary> |
| `static CompileResult? CompileWithRoslyn(NodeScriptAsset asset, ScriptEngine engine,` | 2365 | summary> |
| `NodeScriptAsset Asset` | 2391 |  |
| `Dictionary<Guid, string> PinExpr = new()` | 2392 |  |
| `Dictionary<Guid, string> PinTempVar = new()` | 2393 |  |
| `int TempCounter` | 2394 |  |
| `EmitContext(NodeScriptAsset asset)` | 2396 |  |
| `string NewTemp(string prefix = "tmp")` | 2398 |  |

