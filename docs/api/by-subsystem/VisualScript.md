# API 参考 · VisualScript

> 源码目录 `VisualScript` 下 9 个 C# 文件、100 个类型声明、831 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 9 |
| 类型声明 | 100 |
| 公开/受保护成员 | 831 |
| 带 XML/行注释的类型 | 37 |
| 源码行数（含注释与空行） | 12580 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.VisualScript` — 100 个类型

## 类型与成员

### 源文件 `YamaEngine/VisualScript/AnimationNodeScriptSystem.cs`

该文件 1285 行；下列 33 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Text.Json`

#### `YamaEngine.VisualScript.AnimPinDataType`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 动画蓝图专用引脚数据类型。 / /summary>

#### `YamaEngine.VisualScript.AnimNodeCategory`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 动画蓝图节点分类。 / /summary>

#### `YamaEngine.VisualScript.AnimNodeScriptPin`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 122 | summary>引脚 ID。</summary> |
| `Guid OwnerNodeId` | 125 | summary>所属节点 ID。</summary> |
| `GraphPinDirection Direction` | 128 | summary>引脚方向。</summary> |
| `AnimPinDataType DataType` | 131 | summary>引脚数据类型。</summary> |
| `string Name` | 134 | summary>引脚名称。</summary> |
| `string? DefaultValue` | 137 | summary>引脚默认值。</summary> |
| `List<Guid> ConnectionIds` | 140 | summary>连接列表。</summary> |
| `int OrderIndex` | 143 | summary>引脚显示顺序。</summary> |
| `bool IsOptional` | 146 | summary>是否可选。</summary> |
| `bool IsConnected` | 150 |  |
| `static AnimNodeScriptPin CreateInput(string name, AnimPinDataType type, string? defaultValue = null, int order = 0)` | 153 | summary>创建输入引脚。</summary> |
| `static AnimNodeScriptPin CreateOutput(string name, AnimPinDataType type, int order = 0)` | 159 | summary>创建输出引脚。</summary> |

#### `YamaEngine.VisualScript.AnimNodeScriptConnection`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:169`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 172 | summary>连接 ID。</summary> |
| `Guid SourceNodeId` | 175 | summary>源节点 ID。</summary> |
| `Guid SourcePinId` | 178 | summary>源引脚 ID。</summary> |
| `Guid TargetNodeId` | 181 | summary>目标节点 ID。</summary> |
| `Guid TargetPinId` | 184 | summary>目标引脚 ID。</summary> |
| `string ColorHex` | 187 | summary>连接颜色。</summary> |
| `AnimPinDataType DataType` | 190 | summary>数据类型。</summary> |

#### `YamaEngine.VisualScript.AnimNodeScriptNode`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:197`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 200 | summary>节点 ID。</summary> |
| `string NodeType` | 203 | summary>节点类型名称。</summary> |
| `string Title` | 206 | summary>节点标题。</summary> |
| `AnimNodeCategory Category` | 209 | summary>节点分类。</summary> |
| `string? Description` | 212 | summary>节点描述。</summary> |
| `Vector2 Position` | 215 | summary>节点位置。</summary> |
| `Vector2 Size` | 218 | summary>节点大小。</summary> |
| `string ColorHex` | 221 | summary>节点颜色。</summary> |
| `bool IsEnabled` | 224 | summary>是否启用。</summary> |
| `bool IsCollapsed` | 227 | summary>是否折叠。</summary> |
| `List<AnimNodeScriptPin> InputPins` | 230 | summary>输入引脚。</summary> |
| `List<AnimNodeScriptPin> OutputPins` | 233 | summary>输出引脚。</summary> |
| `Dictionary<string, string> Metadata` | 236 | summary>自定义元数据。</summary> |
| `AnimNodeScriptPin? GetPin(Guid pinId)` | 239 | summary>获取引脚。</summary> |
| `AnimNodeScriptPin AddInput(string name, AnimPinDataType type, string? defaultValue = null, bool isOptional = false)` | 245 | summary>添加输入引脚。</summary> |
| `AnimNodeScriptPin AddOutput(string name, AnimPinDataType type)` | 255 | summary>添加输出引脚。</summary> |
| `virtual void Execute(Dictionary<string, object?> context)` | 264 | summary>执行节点（子类重写）。</summary> |
| `virtual object? GetOutputValue(string pinName, Dictionary<string, object?> context)` | 267 | summary>获取节点输出值。</summary> |

#### `YamaEngine.VisualScript.AnimBP_EventInitialize`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:279`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_EventInitialize()` | 281 |  |
| `override void Execute(Dictionary<string, object?> context)` | 292 |  |

#### `YamaEngine.VisualScript.AnimBP_EventNodeScriptUpdate`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:300`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_EventNodeScriptUpdate()` | 302 |  |
| `override void Execute(Dictionary<string, object?> context)` | 315 |  |

#### `YamaEngine.VisualScript.AnimBP_EventPostEvaluate`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:323`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_EventPostEvaluate()` | 325 |  |
| `override void Execute(Dictionary<string, object?> context)` | 336 |  |

#### `YamaEngine.VisualScript.AnimBP_GetBoneTransform`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:348`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_GetBoneTransform()` | 350 |  |
| `override object? GetOutputValue(string pinName, Dictionary<string, object?> context)` | 363 |  |

#### `YamaEngine.VisualScript.AnimBP_SetBoneTransform`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:376`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_SetBoneTransform()` | 378 |  |

#### `YamaEngine.VisualScript.AnimBP_GetBoneLocation`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:397`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_GetBoneLocation()` | 399 |  |

#### `YamaEngine.VisualScript.AnimBP_GetBoneRotation`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:415`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_GetBoneRotation()` | 417 |  |

#### `YamaEngine.VisualScript.AnimBP_GetCurveValue`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:437`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_GetCurveValue()` | 439 |  |

#### `YamaEngine.VisualScript.AnimBP_SetCurveValue`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:455`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_SetCurveValue()` | 457 |  |

#### `YamaEngine.VisualScript.AnimBP_GetSocketTransform`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:476`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_GetSocketTransform()` | 478 |  |

#### `YamaEngine.VisualScript.AnimBP_GetSocketLocation`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:493`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_GetSocketLocation()` | 495 |  |

#### `YamaEngine.VisualScript.AnimBP_GetSocketRotation`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:510`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_GetSocketRotation()` | 512 |  |

#### `YamaEngine.VisualScript.AnimBP_GetMeshScale`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:527`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_GetMeshScale()` | 529 |  |

#### `YamaEngine.VisualScript.AnimBP_GetOwnerRotation`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:542`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_GetOwnerRotation()` | 544 |  |

#### `YamaEngine.VisualScript.AnimBP_MultiplyFloat`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:561`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_MultiplyFloat()` | 563 |  |

#### `YamaEngine.VisualScript.AnimBP_ClampFloat`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:578`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_ClampFloat()` | 580 |  |

#### `YamaEngine.VisualScript.AnimBP_LerpFloat`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:596`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_LerpFloat()` | 598 |  |

#### `YamaEngine.VisualScript.AnimBP_TransformBone`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:618`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_TransformBone()` | 620 |  |

#### `YamaEngine.VisualScript.AnimBP_ForwardSolve`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:642`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_ForwardSolve()` | 644 |  |

#### `YamaEngine.VisualScript.AnimBP_TwoBoneIK`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:663`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_TwoBoneIK()` | 665 |  |

#### `YamaEngine.VisualScript.AnimBP_LookAtIK`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:690`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_LookAtIK()` | 692 |  |

#### `YamaEngine.VisualScript.AnimBP_SpringIK`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:713`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_SpringIK()` | 715 |  |

#### `YamaEngine.VisualScript.AnimBP_ApplyAdditive`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:740`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_ApplyAdditive()` | 742 |  |

#### `YamaEngine.VisualScript.AnimBP_BlendPoses`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:759`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_BlendPoses()` | 761 |  |

#### `YamaEngine.VisualScript.AnimBP_LayeredBoneBlend`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:778`
- 继承/泛型尾缀：`: AnimNodeScriptNode`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimBP_LayeredBoneBlend()` | 780 |  |

#### `YamaEngine.VisualScript.AnimNodeScript`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:809`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 812 | summary>蓝图唯一标识符。</summary> |
| `string Name` | 815 | summary>蓝图名称。</summary> |
| `string DisplayName` | 818 | summary>蓝图显示标题。</summary> |
| `string? Description` | 821 | summary>蓝图描述。</summary> |
| `string? TargetSkeleton` | 824 | summary>目标骨骼资产名称。</summary> |
| `List<AnimNodeScriptNode> EventGraphNodes` | 827 | summary>事件图（节点和连接）。</summary> |
| `List<AnimNodeScriptConnection> EventGraphConnections` | 830 | summary>事件图连接。</summary> |
| `List<AnimNodeScriptNode> UpdateGraphNodes` | 833 | summary>更新图节点。</summary> |
| `List<AnimNodeScriptConnection> UpdateGraphConnections` | 836 | summary>更新图连接。</summary> |
| `List<AnimNodeScriptNode> AnimGraphNodes` | 839 | summary>AnimGraph 节点。</summary> |
| `List<AnimNodeScriptConnection> AnimGraphConnections` | 842 | summary>AnimGraph 连接。</summary> |
| `List<ScriptVariable> Variables` | 845 | summary>蓝图变量。</summary> |
| `List<GraphFunction> Functions` | 848 | summary>蓝图函数。</summary> |
| `int Version` | 851 | summary>蓝图版本。</summary> |
| `Dictionary<string, string> Metadata` | 854 | summary>自定义元数据。</summary> |
| `AnimNodeScriptNode AddEventGraphNode(AnimNodeScriptNode node)` | 859 | summary> |
| `AnimNodeScriptNode AddUpdateGraphNode(AnimNodeScriptNode node)` | 868 | summary> |
| `AnimNodeScriptNode AddAnimGraphNode(AnimNodeScriptNode node)` | 877 | summary> |
| `AnimNodeScriptConnection? Connect(` | 886 | summary> |
| `string SerializeToJson()` | 920 | summary> |
| `static AnimNodeScript? DeserializeFromJson(string json)` | 934 | summary> |
| `void SaveToFile(string filePath)` | 945 | summary>保存到文件。</summary> |
| `static AnimNodeScript? LoadFromFile(string filePath)` | 951 | summary>从文件加载。</summary> |

#### `YamaEngine.VisualScript.AnimGraphInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:964`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 动画蓝图运行时实例：将 AnimNodeScript 实例化为可执行的运行时对象。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimNodeScript NodeScript` | 967 | summary>关联的动画蓝图。</summary> |
| `Dictionary<string, object?> Variables` | 970 | summary>运行时变量值表。</summary> |
| `bool IsInitialized` | 973 | summary>是否已初始化。</summary> |
| `float TotalTime` | 976 | summary>总运行时间。</summary> |
| `float DeltaTime` | 979 | summary>当前帧增量时间。</summary> |
| `event Action? OnInitialized` | 985 | summary>初始化事件。</summary> |
| `event Action<float>? OnUpdated` | 986 |  |
| `event Action? OnPostEvaluated` | 987 |  |
| `AnimGraphInstance(AnimNodeScript nodescript)` | 992 | summary> |
| `void Initialize()` | 1006 | summary> |
| `void Update(float deltaTime)` | 1025 | summary> |
| `void Evaluate(float deltaTime)` | 1044 | summary> |
| `T? GetVariableValue<T>(string name)` | 1065 | summary> |
| `void SetVariableValue(string name, object? value)` | 1078 | summary> |

#### `YamaEngine.VisualScript.AnimBPDebugger`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/AnimationNodeScriptSystem.cs:1121`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 动画蓝图调试器：提供实时预览、变量监视、节点状态和曲线值调试功能。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AnimGraphInstance Instance` | 1124 | summary>关联的运行时实例。</summary> |
| `bool IsEnabled` | 1127 | summary>是否启用调试。</summary> |
| `Guid? ActiveNodeId` | 1130 | summary>当前正在执行的节点 ID。</summary> |
| `Dictionary<Guid, double> NodeExecutionTimes` | 1133 | summary>节点执行计时器（节点 ID → 执行时间毫秒）。</summary> |
| `Dictionary<Guid, int> NodeExecutionCounts` | 1136 | summary>节点执行计数。</summary> |
| `Dictionary<string, float> CurveValues` | 1139 | summary>曲线值监视（曲线名 → 当前值）。</summary> |
| `Dictionary<string, string> BoneTransforms` | 1142 | summary>骨骼变换监视（骨骼名 → 变换字符串）。</summary> |
| `List<string> DebugLog` | 1145 | summary>调试日志。</summary> |
| `int MaxLogEntries` | 1148 | summary>最大日志条数。</summary> |
| `bool EnableLivePreview` | 1151 | summary>是否启用实时预览。</summary> |
| `bool EnableNodeTracing` | 1154 | summary>是否启用节点执行追踪。</summary> |
| `int PreviewFrameRate` | 1157 | summary>预览帧率限制。</summary> |
| `AnimBPDebugger(AnimGraphInstance instance)` | 1162 | summary> |
| `void UpdateDebugInfo()` | 1170 | summary> |
| `void RecordNodeExecution(Guid nodeId, double executionTimeMs)` | 1184 | summary> |
| `void RecordCurveValue(string curveName, float value)` | 1210 | summary> |
| `void RecordBoneTransform(string boneName, string transformStr)` | 1218 | summary> |
| `void Log(string message)` | 1226 | summary> |
| `Dictionary<string, object> GetDebugPanelData()` | 1238 | summary> |
| `string GetPerformanceStats()` | 1257 | summary> |
| `void Clear()` | 1275 | summary> |

### 源文件 `YamaEngine/VisualScript/BlueprintAsset.cs`

该文件 95 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Text.Json`, `System.Text.Json.Serialization`

#### `YamaEngine.VisualScript.BlueprintAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VisualScript/BlueprintAsset.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary>可视化蓝图资产：包装 <see cref="BlueprintClass"/> 为可持久化、可被内容浏览器管理的资产。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 21 | summary>资产唯一标识。</summary> |
| `string Name` | 24 | summary>资产名（如 "BP_Player"）。</summary> |
| `string DisplayName` | 27 | summary>显示名。</summary> |
| `string AssetPath` | 30 | summary>资产路径（相对项目根，如 "Blueprints/BP_Player.ybp"）。</summary> |
| `BlueprintClass Class` | 34 |  |
| `static BlueprintAsset Create(string name, string assetPath = "")` | 37 | summary>创建蓝图资产。</summary> |
| `string SerializeToJson()` | 49 | summary>序列化资产为 JSON（变量 + 事件图 + 元数据）。</summary> |
| `static BlueprintAsset? DeserializeFromJson(string json)` | 65 | summary>从 JSON 反序列化资产（恢复事件图 OwnerGraph 挂接）。</summary> |
| `Guid Id` | 87 |  |
| `string Name` | 88 |  |
| `string DisplayName` | 89 |  |
| `string AssetPath` | 90 |  |
| `string ParentClass` | 91 |  |
| `List<BlueprintVariable>? Variables` | 92 |  |
| `string EventGraphJson` | 93 |  |

### 源文件 `YamaEngine/VisualScript/BlueprintClassSystem.cs`

该文件 163 行；下列 3 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Text.Json`, `System.Text.Json.Serialization`

#### `YamaEngine.VisualScript.BlueprintVariable`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VisualScript/BlueprintClassSystem.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary>蓝图变量定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 24 | summary>变量名。</summary> |
| `GraphPinDataType Type` | 27 | summary>变量数据类型。</summary> |
| `string DefaultValueText` | 30 | summary>默认值文本（由 <see cref="NodeGraph.ParseDefaultValue"/> 解析）。</summary> |
| `object? GetDefaultValue()` | 33 | summary>解析默认值为强类型对象（失败回退 null）。</summary> |
| `string ToJson()` | 38 |  |
| `static BlueprintVariable? FromJson(string json)` | 43 |  |

#### `YamaEngine.VisualScript.BlueprintClass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VisualScript/BlueprintClassSystem.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary>蓝图类（Blueprint Class）：持有事件图 + 变量，可实例化为运行时对象。</summary> / remarks>提供 UE4.7 蓝图类互操作：一个蓝图类可被多次实例化，每实例持有自己的运行时状态。</remarks>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 54 | summary>类名（资产内唯一标识，如 "BP_Player"）。</summary> |
| `string DisplayName` | 57 | summary>显示名。</summary> |
| `string ParentClass` | 60 | summary>父类名（蓝图继承；空 = 根，UE4.7 Object 基类）。</summary> |
| `NodeGraph EventGraph` | 64 |  |
| `List<BlueprintVariable> Variables` | 67 | summary>蓝图变量定义列表。</summary> |
| `string EventGraphJson` | 72 | summary>事件图序列化（供蓝图资产持久化）。</summary> |
| `void LoadEventGraphJson(string json)` | 75 | summary>从 JSON 恢复事件图。</summary> |
| `BlueprintVariable AddVariable(string name, GraphPinDataType type, string defaultValueText = "")` | 83 | summary>添加变量定义。</summary> |
| `BlueprintVariable? GetVariable(string name)` | 91 | summary>按名查找变量定义。</summary> |
| `BlueprintInstance Instantiate()` | 97 | summary>实例化蓝图：创建独立的运行时实例（各实例运行时状态隔离）。</summary> |

#### `YamaEngine.VisualScript.BlueprintInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/VisualScript/BlueprintClassSystem.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary>蓝图运行时实例：绑定蓝图类的事件图，提供 BeginPlay 触发与变量读写。</summary> / remarks>运行时状态由 NodeGraph 的 Runtime* 字段持有，实例间相互隔离（各自持有独立 EventGraph 副本的运行时字段）。</remarks>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BlueprintClass Blueprint` | 110 | summary>所属蓝图类。</summary> |
| `NodeGraph Graph` | 113 | summary>本实例的事件图（每次实例化复制类的事件图，保证运行时状态隔离）。</summary> |
| `IReadOnlyList<string> RuntimeLog` | 116 | summary>运行时日志（PrintString 等节点写入）。</summary> |
| `int ExecutedCount` | 119 | summary>已触发的执行（调试/测试可读）。</summary> |
| `BlueprintInstance(BlueprintClass blueprint)` | 121 |  |
| `void BeginPlay()` | 146 | summary>触发 BeginPlay：重置运行时状态并执行事件图。</summary> |
| `object? GetVariable(string name)` | 159 | summary>读取变量运行时值。</summary> |
| `void SetVariable(string name, object? value)` | 162 | summary>设置变量运行时值。</summary> |

### 源文件 `YamaEngine/VisualScript/NodeGraphSystem.cs`

该文件 2665 行；下列 15 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Text.Json`, `System.Text.Json.Serialization`, `YamaEngine.UI`

#### `YamaEngine.VisualScript.GraphPinDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/NodeGraphSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 节点图引脚方向。 / /summary>

#### `YamaEngine.VisualScript.GraphPinDataType`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/NodeGraphSystem.cs:44`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 节点图引脚支持的数据类型。 / /summary>

#### `YamaEngine.VisualScript.VariableAccessLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/NodeGraphSystem.cs:95`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 变量访问权限。 / /summary>

#### `YamaEngine.VisualScript.FunctionAccessModifier`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/NodeGraphSystem.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 函数访问修饰符。 / /summary>

#### `YamaEngine.VisualScript.PinDisplayType`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/NodeGraphSystem.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 引脚显示类型（用于编辑器可视化区分）。 / /summary>

#### `YamaEngine.VisualScript.CompileOutputFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/NodeGraphSystem.cs:144`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 蓝图编译输出格式。 / /summary>

#### `YamaEngine.VisualScript.GraphPin`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeGraphSystem.cs:165`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 168 | summary>引脚唯一标识符。</summary> |
| `Guid OwnerNodeId` | 171 | summary>引脚所属节点的 ID。</summary> |
| `GraphPinDirection Direction` | 174 | summary>引脚方向（输入或输出）。</summary> |
| `GraphPinDataType DataType` | 177 | summary>引脚数据类型。</summary> |
| `string Name` | 180 | summary>引脚显示名称。</summary> |
| `string? DefaultValue` | 183 | summary>引脚默认值（JSON 字符串形式）。</summary> |
| `List<Guid> ConnectionIds` | 186 | summary>与该引脚相连的所有连接 ID。</summary> |
| `PinDisplayType DisplayType` | 189 | summary>引脚显示类型。</summary> |
| `bool IsOptional` | 192 | summary>该引脚是否可选（未连接时不报错）。</summary> |
| `bool IsArray` | 195 | summary>该引脚是否为数组类型。</summary> |
| `GraphPinDataType ArrayElementType` | 198 | summary>数组元素类型（当 IsArray 为 true 时有效）。</summary> |
| `int OrderIndex` | 201 | summary>引脚在节点上的显示顺序索引。</summary> |
| `float YOffset` | 204 | summary>引脚在节点上的 Y 偏移量（用于渲染定位）。</summary> |
| `string? SubTypeName` | 207 | summary>自定义子类型名称（用于 Struct / Enum / Object 等）。</summary> |
| `bool IsConnected` | 211 |  |
| `bool HasDefaultValue` | 215 |  |
| `static GraphPin CreateInput(string name, GraphPinDataType dataType, string? defaultValue = null, int orderIndex = 0)` | 220 | summary> |
| `static GraphPin CreateOutput(string name, GraphPinDataType dataType, int orderIndex = 0)` | 235 | summary> |
| `static GraphPin CreateExecInput(string name = "Exec", int orderIndex = 0)` | 249 | summary> |
| `static GraphPin CreateExecOutput(string name = "Then", int orderIndex = 0)` | 257 | summary> |
| `string ToJson()` | 265 | summary> |
| `static GraphPin? FromJson(string json)` | 273 | summary> |

#### `YamaEngine.VisualScript.GraphConnection`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeGraphSystem.cs:287`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 290 | summary>连接唯一标识符。</summary> |
| `Guid SourceNodeId` | 293 | summary>源节点 ID。</summary> |
| `Guid SourcePinId` | 296 | summary>源引脚 ID。</summary> |
| `Guid TargetNodeId` | 299 | summary>目标节点 ID。</summary> |
| `Guid TargetPinId` | 302 | summary>目标引脚 ID。</summary> |
| `string ColorHex` | 305 | summary>连线颜色（可按类型自动分配或自定义）。</summary> |
| `bool IsEnabled` | 308 | summary>连线是否启用。</summary> |
| `static GraphConnection Create(Guid sourceNode, Guid sourcePin, Guid targetNode, Guid targetPin, string colorHex = "#FFFFFF")` | 313 | summary> |
| `string ToJson()` | 328 | summary> |
| `static GraphConnection? FromJson(string json)` | 336 | summary> |

#### `YamaEngine.VisualScript.GraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeGraphSystem.cs:351`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：34
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 354 | summary>节点唯一标识符。</summary> |
| `string NodeType` | 357 | summary>节点类型名称（如 "Add"/"Branch"/"EventBeginPlay" 等）。</summary> |
| `string Title` | 360 | summary>节点标题。</summary> |
| `string? Subtitle` | 363 | summary>节点子标题（可选，显示额外信息）。</summary> |
| `string Category` | 366 | summary>节点分类（用于编辑器分组和颜色）。</summary> |
| `Vector2 Position` | 369 | summary>节点在画布上的位置 (X, Y)。</summary> |
| `Vector2 Size` | 372 | summary>节点大小 (Width, Height)。</summary> |
| `string ColorHex` | 375 | summary>节点颜色（十六进制字符串）。</summary> |
| `bool IsCompilable` | 378 | summary>节点是否可编译（注释节点等不可编译）。</summary> |
| `bool IsEnabled` | 381 | summary>节点是否已启用。</summary> |
| `bool IsCollapsed` | 384 | summary>节点是否被折叠。</summary> |
| `bool IsAdvanced` | 387 | summary>节点是否为高级节点（默认在搜索中隐藏）。</summary> |
| `string? Comment` | 390 | summary>节点注释。</summary> |
| `List<GraphPin> InputPins` | 393 | summary>节点输入引脚列表。</summary> |
| `List<GraphPin> OutputPins` | 396 | summary>节点输出引脚列表。</summary> |
| `Dictionary<string, string> Metadata` | 399 | summary>节点自定义数据（扩展用，JSON 存储）。</summary> |
| `NodeGraph? OwnerGraph` | 403 |  |
| `DateTime CreatedAt` | 411 | summary>节点创建时间戳。</summary> |
| `DateTime ModifiedAt` | 414 | summary>节点最后修改时间戳。</summary> |
| `IEnumerable<GraphPin> AllPins` | 418 |  |
| `GraphPin? GetPin(Guid pinId)` | 421 | summary>通过 ID 获取引脚。</summary> |
| `GraphPin? GetInputPin(string name)` | 428 | summary>通过名称获取输入引脚。</summary> |
| `GraphPin? GetOutputPin(string name)` | 434 | summary>通过名称获取输出引脚。</summary> |
| `GraphPin AddInputPin(string name, GraphPinDataType dataType, string? defaultValue = null, bool isOptional = false)` | 442 | summary> |
| `GraphPin AddOutputPin(string name, GraphPinDataType dataType)` | 454 | summary> |
| `GraphPin AddExecInput(string name = "Exec")` | 465 | summary> |
| `GraphPin AddExecOutput(string name = "Then")` | 473 | summary> |
| `bool RemovePin(Guid pinId)` | 481 | summary> |
| `virtual void Execute(Dictionary<Guid, object?> context)` | 490 | summary> |
| `IEnumerable<GraphPin> GetActiveExecOutputs()` | 730 | summary> |
| `object? GetInputValue(string pinName, NodeGraph? graph, Dictionary<Guid, object?> context)` | 740 | summary> |
| `void SetOutput(NodeGraph graph, string pinName, object? value)` | 778 | summary>写入输出引脚值到图运行时缓存。</summary> |
| `string ToJson()` | 834 | summary> |
| `static GraphNode? FromJson(string json)` | 842 | summary> |

#### `YamaEngine.VisualScript.GraphVariable`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeGraphSystem.cs:856`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 859 | summary>变量唯一标识符。</summary> |
| `string Name` | 862 | summary>变量名称。</summary> |
| `GraphPinDataType DataType` | 865 | summary>变量数据类型。</summary> |
| `string? DefaultValue` | 868 | summary>变量默认值（JSON 字符串）。</summary> |
| `VariableAccessLevel AccessLevel` | 871 | summary>变量访问权限。</summary> |
| `bool IsSerializable` | 874 | summary>变量是否可序列化（持久化）。</summary> |
| `bool IsArray` | 877 | summary>变量是否为数组。</summary> |
| `GraphPinDataType ArrayElementType` | 880 | summary>数组元素类型（当 IsArray 为 true）。</summary> |
| `Guid InstanceId` | 883 | summary>变量实例 ID（用于实例级变量覆盖）。</summary> |
| `string? Comment` | 886 | summary>变量注释。</summary> |
| `Dictionary<string, string> Metadata` | 889 | summary>自定义元数据。</summary> |
| `string ToJson()` | 894 | summary> |
| `static GraphVariable? FromJson(string json)` | 902 | summary> |

#### `YamaEngine.VisualScript.GraphEvent`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeGraphSystem.cs:917`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 920 | summary>事件唯一标识符。</summary> |
| `string EventName` | 923 | summary>事件名称（如 "BeginPlay", "Tick", "OnHit" 等）。</summary> |
| `string Category` | 926 | summary>事件分类（如 "Game"/"Actor"/"Input"/"Collision"/"Custom"）。</summary> |
| `string? Description` | 929 | summary>事件描述。</summary> |
| `List<GraphPin> OutputPins` | 932 | summary>事件的输出引脚（事件参数）。</summary> |
| `Guid NodeId` | 935 | summary>事件关联的节点 ID（用于图内映射）。</summary> |
| `Vector2 Position` | 938 | summary>事件节点在画布上的位置。</summary> |
| `bool IsCustomEvent` | 941 | summary>事件是否为蓝图自定义事件。</summary> |
| `bool IsCollapsed` | 944 | summary>事件是否在编辑器中折叠。</summary> |
| `string ColorHex` | 947 | summary>事件颜色。</summary> |
| `string? Comment` | 950 | summary>事件节点注释。</summary> |
| `static GraphEvent Create(string eventName, string category = "Custom", Vector2 position = default)` | 955 | summary> |
| `GraphPin AddOutputPin(string name, GraphPinDataType dataType, string? defaultValue = null)` | 981 | summary> |
| `string ToJson()` | 993 | summary> |
| `static GraphEvent? FromJson(string json)` | 1001 | summary> |

#### `YamaEngine.VisualScript.GraphFunction`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeGraphSystem.cs:1016`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 1019 | summary>函数唯一标识符。</summary> |
| `string FunctionName` | 1022 | summary>函数名称。</summary> |
| `string DisplayName` | 1025 | summary>函数显示标题。</summary> |
| `string? Description` | 1028 | summary>函数描述。</summary> |
| `FunctionAccessModifier AccessModifier` | 1031 | summary>函数访问修饰符。</summary> |
| `bool IsPure` | 1034 | summary>函数是否为纯函数（无副作用，可内联）。</summary> |
| `GraphPinDataType? ReturnType` | 1037 | summary>函数返回类型（输出引脚的第一个数据引脚）。</summary> |
| `List<GraphPin> InputPins` | 1040 | summary>函数输入参数引脚。</summary> |
| `List<GraphPin> OutputPins` | 1043 | summary>函数输出引脚（含返回值）。</summary> |
| `Guid EntryNodeId` | 1046 | summary>函数关联的入口节点 ID。</summary> |
| `List<GraphNode> InnerNodes` | 1049 | summary>函数内部节点图（子图）。</summary> |
| `List<GraphConnection> InnerConnections` | 1052 | summary>函数内部连接。</summary> |
| `Vector2 Position` | 1055 | summary>函数节点在画布上的位置。</summary> |
| `string ColorHex` | 1058 | summary>函数颜色。</summary> |
| `bool IsCollapsed` | 1061 | summary>函数是否在编辑器中折叠。</summary> |
| `string? Comment` | 1064 | summary>函数注释。</summary> |
| `static GraphFunction Create(string functionName, FunctionAccessModifier access = FunctionAccessModifier.Public, Vector2 position = default)` | 1069 | summary> |
| `GraphPin AddInputPin(string name, GraphPinDataType dataType, string? defaultValue = null, bool isOptional = false)` | 1097 | summary> |
| `GraphPin AddOutputPin(string name, GraphPinDataType dataType)` | 1108 | summary> |
| `string ToJson()` | 1118 | summary> |
| `static GraphFunction? FromJson(string json)` | 1126 | summary> |

#### `YamaEngine.VisualScript.ValidationSeverity`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/NodeGraphSystem.cs:1139`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 验证消息严重程度。 / /summary>

#### `YamaEngine.VisualScript.GraphValidationMessage`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeGraphSystem.cs:1153`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ValidationSeverity Severity` | 1156 | summary>严重程度。</summary> |
| `Guid? NodeId` | 1159 | summary>关联的节点 ID（可选）。</summary> |
| `Guid? PinId` | 1162 | summary>关联的引脚 ID（可选）。</summary> |
| `Guid? ConnectionId` | 1165 | summary>关联的连接 ID（可选）。</summary> |
| `string Message` | 1168 | summary>验证消息描述。</summary> |
| `string? Suggestion` | 1171 | summary>修复建议（可选）。</summary> |
| `override string ToString()` | 1173 |  |

#### `YamaEngine.VisualScript.NodeGraph`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeGraphSystem.cs:1185`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：57
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 1188 | summary>图唯一标识符。</summary> |
| `string Name` | 1191 | summary>图名称。</summary> |
| `string DisplayName` | 1194 | summary>图的显示标题。</summary> |
| `string? Description` | 1197 | summary>图描述。</summary> |
| `string GraphType` | 1200 | summary>图类型（如 "EventGraph"/"ConstructionScript"/"AnimGraph"）。</summary> |
| `string? OwnerAssetPath` | 1203 | summary>所属蓝图/资源路径。</summary> |
| `List<GraphNode> Nodes` | 1206 | summary>图中的所有节点。</summary> |
| `List<GraphConnection> Connections` | 1209 | summary>图中的所有连接。</summary> |
| `List<GraphVariable> Variables` | 1212 | summary>图中定义的变量。</summary> |
| `List<GraphEvent> Events` | 1215 | summary>图中定义的事件。</summary> |
| `List<GraphFunction> Functions` | 1218 | summary>图中定义的函数。</summary> |
| `bool IsReadOnly` | 1221 | summary>图是否为只读。</summary> |
| `int Version` | 1224 | summary>图的版本号（用于增量编译和版本管理）。</summary> |
| `Dictionary<string, string> Metadata` | 1227 | summary>图的自定义元数据。</summary> |
| `Dictionary<Guid, object?> RuntimePinValues` | 1233 |  |
| `Dictionary<Guid, object?> RuntimeVariableValues` | 1237 |  |
| `List<string> RuntimeLog` | 1241 |  |
| `int RuntimeFrame` | 1257 |  |
| `void ResetRuntime()` | 1260 | summary>清空所有运行时状态（值缓存、日志、计数、触发标记）。</summary> |
| `object? GetPinValue(Guid pinId)` | 1272 | summary>读取引脚运行时值。</summary> |
| `void SetPinValue(Guid pinId, object? value)` | 1278 | summary>写入引脚运行时值。</summary> |
| `object? GetVariableValue(string name)` | 1284 | summary>读取图变量当前值（未写入时回退到变量默认值）。</summary> |
| `void SetVariableValue(string name, object? value)` | 1295 | summary>写入图变量当前值。</summary> |
| `static object? ParseDefaultValue(string? text, GraphPinDataType type)` | 1303 | summary>将引脚默认值字符串解析为强类型值。</summary> |
| `GraphNode AddNode(GraphNode node)` | 1367 | summary>添加节点到图中。</summary> |
| `bool RemoveNode(Guid nodeId)` | 1375 | summary>从图中移除节点及其所有连接。</summary> |
| `GraphNode? GetNode(Guid nodeId)` | 1388 | summary>通过 ID 获取节点。</summary> |
| `List<GraphNode> FindNodesByType(string nodeType)` | 1394 | summary>通过类型名称查找节点。</summary> |
| `List<GraphNode> SearchNodes(string keyword)` | 1400 | summary>通过标题搜索节点（模糊匹配）。</summary> |
| `GraphConnection? Connect(Guid sourceNode, Guid sourcePin, Guid targetNode, Guid targetPin)` | 1415 | summary>创建连接。</summary> |
| `bool Disconnect(Guid connectionId)` | 1445 | summary>断开连接。</summary> |
| `void RemoveNodeConnections(Guid nodeId)` | 1461 | summary>移除与指定节点相关的所有连接。</summary> |
| `GraphConnection? GetConnection(Guid connectionId)` | 1471 | summary>获取连接。</summary> |
| `List<GraphConnection> GetConnectionsForPin(Guid pinId)` | 1477 | summary>获取连接到指定引脚的所有连接。</summary> |
| `GraphVariable AddVariable(GraphVariable variable)` | 1485 | summary>添加变量。</summary> |
| `bool RemoveVariable(Guid variableId)` | 1492 | summary>移除变量。</summary> |
| `GraphVariable? GetVariable(string name)` | 1498 | summary>通过名称查找变量。</summary> |
| `GraphEvent AddEvent(GraphEvent evt)` | 1506 | summary>添加事件。</summary> |
| `bool RemoveEvent(Guid eventId)` | 1513 | summary>移除事件。</summary> |
| `GraphEvent? GetEvent(string eventName)` | 1519 | summary>通过名称查找事件。</summary> |
| `GraphFunction AddFunction(GraphFunction func)` | 1527 | summary>添加函数。</summary> |
| `bool RemoveFunction(Guid functionId)` | 1534 | summary>移除函数。</summary> |
| `GraphFunction? GetFunction(string functionName)` | 1540 | summary>通过名称查找函数。</summary> |
| `void ExecuteGraph(Dictionary<Guid, object?> context)` | 1551 | summary> |
| `void ExecuteFromEvent(string eventName, Dictionary<Guid, object?> context)` | 1567 | summary> |
| `List<GraphNode> TopologicalSort()` | 1619 | summary> |
| `string Compile(CompileOutputFormat format = CompileOutputFormat.CSharp)` | 1676 | summary> |
| `List<GraphValidationMessage> Validate()` | 2226 | summary> |
| `string SerializeToJson()` | 2432 | summary> |
| `static NodeGraph? DeserializeFromJson(string json)` | 2446 | summary> |
| `void SaveToFile(string filePath)` | 2468 | summary> |
| `static NodeGraph? LoadFromFile(string filePath)` | 2477 | summary> |
| `static string GetDataTypeColorHex(GraphPinDataType type)` | 2488 | summary> |
| `static bool AreTypesCompatible(GraphPinDataType source, GraphPinDataType target)` | 2521 | summary> |
| `static string DataTypeToCSharpType(GraphPinDataType type)` | 2545 | summary> |
| `void Clear()` | 2646 | summary> |
| `string GetStatistics()` | 2660 | summary> |

### 源文件 `YamaEngine/VisualScript/NodeScriptCompiler.cs`

该文件 1719 行；下列 9 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Text`, `System.Text.Json`

#### `YamaEngine.VisualScript.IROpCode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/NodeScriptCompiler.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 中间表示（IR）操作码。 / /summary>

#### `YamaEngine.VisualScript.IRInstruction`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeScriptCompiler.cs:205`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IROpCode OpCode` | 208 | summary>操作码。</summary> |
| `string Destination` | 211 | summary>目标寄存器（结果存储位置）。</summary> |
| `string Operand1` | 214 | summary>源操作数 1。</summary> |
| `string Operand2` | 217 | summary>源操作数 2。</summary> |
| `string Operand3` | 220 | summary>源操作数 3（可选）。</summary> |
| `string? ConstantValue` | 223 | summary>常量值（当 OpCode == LoadConst 时使用）。</summary> |
| `GraphPinDataType ConstDataType` | 226 | summary>常量数据类型。</summary> |
| `Guid SourceNodeId` | 229 | summary>源节点 ID（用于调试和错误报告）。</summary> |
| `Guid SourcePinId` | 232 | summary>源引脚 ID（用于调试和错误报告）。</summary> |
| `string? Label` | 235 | summary>标签名称（用于 JumpLabel/Call）。</summary> |
| `string? Comment` | 238 | summary>注释（用于 IR 可读性）。</summary> |
| `int Index` | 241 | summary>指令在 IR 列表中的索引。</summary> |
| `static IRInstruction LoadConstant(string dest, string value, GraphPinDataType type, Guid nodeId = default)` | 246 | summary> |
| `static IRInstruction BinaryOp(IROpCode op, string dest, string src1, string src2, Guid nodeId = default)` | 261 | summary> |
| `static IRInstruction UnaryOp(IROpCode op, string dest, string src, Guid nodeId = default)` | 276 | summary> |
| `static IRInstruction BranchInst(string condition, string trueLabel, string falseLabel, Guid nodeId = default)` | 290 | summary> |
| `static IRInstruction LabelInst(string label)` | 305 | summary> |
| `static IRInstruction CallInst(string functionName, string dest, string[] args, Guid nodeId = default)` | 317 | summary> |
| `static IRInstruction LoadVarInst(string varName, string dest, Guid nodeId = default)` | 335 | summary> |
| `static IRInstruction StoreVarInst(string varName, string src, Guid nodeId = default)` | 349 | summary> |
| `override string ToString()` | 363 | summary> |

#### `YamaEngine.VisualScript.IRGenerator`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeScriptCompiler.cs:427`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 中间表示生成器：将节点图转换为三地址码 IR。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<IRInstruction> Instructions` | 430 | summary>生成的 IR 指令列表。</summary> |
| `List<GraphValidationMessage> Messages` | 433 | summary>编译消息列表。</summary> |
| `List<IRInstruction> Generate(NodeGraph graph)` | 450 | summary> |

#### `YamaEngine.VisualScript.IROptimizer`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeScriptCompiler.cs:926`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / IR 优化器：对 IR 指令列表进行多种优化。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ConstantFoldCount` | 929 | summary>优化统计信息。</summary> |
| `int DeadCodeCount` | 930 |  |
| `int CSECount` | 931 |  |
| `int StrengthReductionCount` | 932 |  |
| `int LICMCount` | 933 |  |
| `List<IRInstruction> Optimize(List<IRInstruction> instructions)` | 938 | summary> |
| `List<IRInstruction> ConstantFolding(List<IRInstruction> instructions)` | 968 | summary> |
| `List<IRInstruction> DeadCodeElimination(List<IRInstruction> instructions)` | 1014 | summary> |
| `List<IRInstruction> CommonSubexpressionElimination(List<IRInstruction> instructions)` | 1065 | summary> |
| `List<IRInstruction> StrengthReduction(List<IRInstruction> instructions)` | 1102 | summary> |

#### `YamaEngine.VisualScript.CSharpCodeGenerator`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeScriptCompiler.cs:1174`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / C# 代码生成器：将 IR 指令列表转换为 C# 源代码。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Generate(string className, string namespaceName,` | 1183 | summary> |

#### `YamaEngine.VisualScript.CompileMessage`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeScriptCompiler.cs:1467`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ValidationSeverity Severity` | 1470 | summary>消息严重程度。</summary> |
| `Guid? NodeId` | 1473 | summary>关联的节点 ID。</summary> |
| `int? InstructionIndex` | 1476 | summary>关联的 IR 指令索引。</summary> |
| `string Message` | 1479 | summary>消息描述。</summary> |
| `string? Suggestion` | 1482 | summary>修复建议。</summary> |
| `int? LineNumber` | 1485 | summary>源代码行号（代码生成后）。</summary> |
| `override string ToString()` | 1487 |  |

#### `YamaEngine.VisualScript.CompileResult`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeScriptCompiler.cs:1494`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 1497 | summary>编译是否成功。</summary> |
| `string OutputCode` | 1500 | summary>生成的 C# 源代码（或 IR 文本）。</summary> |
| `List<IRInstruction> Instructions` | 1503 | summary>生成的 IR 指令列表。</summary> |
| `List<CompileMessage> Messages` | 1506 | summary>编译消息（错误/警告/信息）。</summary> |
| `long ElapsedMs` | 1509 | summary>编译耗时（毫秒）。</summary> |
| `string OptimizationStats` | 1512 | summary>优化统计。</summary> |

#### `YamaEngine.VisualScript.NodeScriptCompiler`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeScriptCompiler.cs:1519`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 蓝图编译器：完整的编译管线。 / para>流程：节点图 → 验证 → IR生成 → IR优化 → C#代码生成</para>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EnableOptimization` | 1531 | summary>是否启用优化。</summary> |
| `string TargetNamespace` | 1534 | summary>目标命名空间。</summary> |
| `CompileResult Compile(NodeGraph graph, CompileOutputFormat format = CompileOutputFormat.CSharp)` | 1545 | summary> |
| `void MarkDirty(Guid nodeId)` | 1638 | summary> |
| `CompileResult IncrementalCompile(NodeGraph graph)` | 1646 | summary> |
| `List<IRInstruction> GenerateIR(NodeGraph graph)` | 1681 | summary> |
| `List<IRInstruction> OptimizeIR(List<IRInstruction> ir)` | 1689 | summary> |

#### `YamaEngine.VisualScript.INodeScriptScript`

- 类别：`public interface`
- 声明位置：`YamaEngine/VisualScript/NodeScriptCompiler.cs:1710`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 蓝图脚本接口：所有编译生成的蓝图脚本都实现此接口。 / /summary>

### 源文件 `YamaEngine/VisualScript/NodeScriptNodeLibrary.cs`

该文件 2501 行；下列 4 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.VisualScript.NodeCategoryType`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/NodeScriptNodeLibrary.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 蓝图节点分类。 / /summary>

#### `YamaEngine.VisualScript.NodeScriptNodeDescriptor`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/NodeScriptNodeLibrary.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string NodeType` | 75 | summary>节点类型名称（唯一标识）。</summary> |
| `string Title` | 78 | summary>节点显示标题。</summary> |
| `NodeCategoryType Category` | 81 | summary>节点分类。</summary> |
| `string SubCategory` | 84 | summary>节点子分类路径（如 "Math/Trig"）。</summary> |
| `string Description` | 90 | summary>节点描述。</summary> |
| `string ColorHex` | 93 | summary>节点颜色。</summary> |
| `bool IsPure` | 96 | summary>是否为纯节点（无副作用，可内联）。</summary> |
| `bool IsAdvanced` | 99 | summary>是否为高级节点（默认隐藏）。</summary> |
| `Func<GraphNode>? Factory` | 102 | summary>节点工厂方法。</summary> |

#### `YamaEngine.VisualScript.NodeScriptNodeRegistry`

- 类别：`public static class`
- 声明位置：`YamaEngine/VisualScript/NodeScriptNodeLibrary.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 蓝图节点注册表：管理所有可用的蓝图节点类型。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static IReadOnlyDictionary<string, NodeScriptNodeDescriptor> AllNodes` | 114 | summary>获取所有已注册的节点描述符。</summary> |
| `static void EnsureInitialized()` | 126 | summary> |
| `static void RegisterNode(NodeScriptNodeDescriptor descriptor)` | 136 | summary> |
| `static NodeScriptNodeDescriptor? GetNodeDescriptor(string nodeType)` | 144 | summary> |
| `static GraphNode? CreateNode(string nodeType)` | 153 | summary> |
| `static List<NodeScriptNodeDescriptor> SearchNodes(string keyword, NodeCategoryType? categoryFilter = null)` | 166 | summary> |
| `static List<NodeScriptNodeDescriptor> GetNodesByCategory(NodeCategoryType category)` | 186 | summary> |

#### `YamaEngine.VisualScript.NodeScriptNodeExecutor`

- 类别：`public static class`
- 声明位置：`YamaEngine/VisualScript/NodeScriptNodeLibrary.cs:2206`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 蓝图节点执行器：运行时求值节点并返回输出值。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Dictionary<string, object?> Evaluate(GraphNode node, Dictionary<string, object?> inputs)` | 2211 | summary> |

### 源文件 `YamaEngine/VisualScript/ScriptVariableSystem.cs`

该文件 1122 行；下列 11 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Text.Json`

#### `YamaEngine.VisualScript.ScriptVariableScope`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/ScriptVariableSystem.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 脚本变量作用域。 / /summary>

#### `YamaEngine.VisualScript.VariableConstraintType`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/ScriptVariableSystem.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 变量约束类型。 / /summary>

#### `YamaEngine.VisualScript.NetworkSyncMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/ScriptVariableSystem.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 网络同步模式。 / /summary>

#### `YamaEngine.VisualScript.ScriptVariable`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/ScriptVariableSystem.cs:85`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 88 | summary>变量唯一标识符。</summary> |
| `string Name` | 91 | summary>变量名称。</summary> |
| `GraphPinDataType DataType` | 94 | summary>变量数据类型。</summary> |
| `ScriptVariableScope Scope` | 97 | summary>变量作用域。</summary> |
| `VariableAccessLevel AccessLevel` | 100 | summary>访问权限。</summary> |
| `string? DefaultValue` | 103 | summary>变量默认值（JSON 字符串）。</summary> |
| `object? Value` | 109 | summary>变量当前值。</summary> |
| `bool IsArray` | 125 | summary>是否为数组。</summary> |
| `GraphPinDataType ArrayElementType` | 128 | summary>数组元素类型。</summary> |
| `bool IsSerializable` | 131 | summary>变量是否可序列化。</summary> |
| `string? Description` | 134 | summary>变量描述。</summary> |
| `string? Category` | 137 | summary>变量分组名称（用于面板显示）。</summary> |
| `Action<ScriptVariable, object?, object?>? OnValueChanged` | 140 | summary>值变更回调。</summary> |
| `VariableConstraintType ConstraintType` | 143 | summary>变量约束类型。</summary> |
| `string? ConstraintMin` | 146 | summary>约束参数（范围最小值，JSON）。</summary> |
| `string? ConstraintMax` | 149 | summary>约束参数（范围最大值，JSON）。</summary> |
| `List<string> EnumValues` | 152 | summary>枚举约束的允许值列表。</summary> |
| `Func<object?, bool>? CustomConstraint` | 155 | summary>自定义约束的回调。</summary> |
| `DateTime LastModifiedTime` | 158 | summary>最后修改时间。</summary> |
| `NetworkSyncMode NetworkSync` | 161 | summary>网络同步模式。</summary> |
| `float NetworkSyncInterval` | 164 | summary>网络同步频率限制（秒，0=不限制）。</summary> |
| `Dictionary<string, string> Metadata` | 167 | summary>自定义元数据。</summary> |
| `T? GetValue<T>() where T : notnull` | 241 | summary> |
| `void InitializeToDefault()` | 251 | summary> |
| `static ScriptVariable Create(string name, GraphPinDataType type, ScriptVariableScope scope = ScriptVariableScope.Member,` | 302 | summary> |
| `string ToJson()` | 320 | summary> |
| `static ScriptVariable? FromJson(string json)` | 328 | summary> |

#### `YamaEngine.VisualScript.ScriptVariableTable`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/ScriptVariableSystem.cs:342`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 354 | summary>变量总数。</summary> |
| `ScriptVariable Create(string name, GraphPinDataType type, ScriptVariableScope scope,` | 359 | summary> |
| `bool Delete(Guid id)` | 382 | summary> |
| `ScriptVariable? Get(string name)` | 398 | summary> |
| `ScriptVariable? Get(Guid id)` | 410 | summary> |
| `List<ScriptVariable> GetByScope(ScriptVariableScope scope)` | 418 | summary> |
| `List<ScriptVariable> Search(string keyword)` | 429 | summary> |
| `T? GetValue<T>(string name) where T : notnull` | 442 | summary> |
| `void SetValue(string name, object? value)` | 451 | summary> |
| `bool Exists(string name)` | 463 | summary> |
| `string SerializeToJson()` | 471 | summary> |
| `void DeserializeFromJson(string json)` | 486 | summary> |
| `string GetStatistics()` | 515 | summary> |
| `void Clear()` | 532 | summary>清空所有变量。</summary> |

#### `YamaEngine.VisualScript.WatchEntry`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/ScriptVariableSystem.cs:548`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid VariableId` | 551 | summary>变量 ID。</summary> |
| `string VariableName` | 554 | summary>变量名称。</summary> |
| `GraphPinDataType DataType` | 557 | summary>变量类型。</summary> |
| `string CurrentValue` | 560 | summary>当前值（字符串形式）。</summary> |
| `string PreviousValue` | 563 | summary>上次值（用于检测变化）。</summary> |
| `bool HasChanged` | 566 | summary>是否已变化。</summary> |
| `string? ConditionExpression` | 569 | summary>条件表达式（满足时触发回调）。</summary> |
| `Action<string, object?>? OnConditionMet` | 572 | summary>条件回调。</summary> |
| `bool BreakOnChange` | 575 | summary>是否启用断点（值变化时暂停调试器）。</summary> |

#### `YamaEngine.VisualScript.VariableWatcher`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/ScriptVariableSystem.cs:581`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 变量监视器：运行时监控变量值、类型转换、范围约束和条件触发。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScriptVariableTable VariableTable` | 584 | summary>关联的变量表。</summary> |
| `List<WatchEntry> WatchEntries` | 587 | summary>监视条目列表。</summary> |
| `int MaxHistoryPerVariable` | 593 | summary>历史最大记录数。</summary> |
| `bool AutoUpdate` | 596 | summary>是否启用自动更新。</summary> |
| `event Action<string, object?>? OnConditionTriggered` | 599 | summary>条件触发事件。</summary> |
| `VariableWatcher(ScriptVariableTable table)` | 604 | summary> |
| `WatchEntry Watch(string variableName, string? condition = null)` | 612 | summary> |
| `bool Unwatch(string variableName)` | 641 | summary> |
| `void UpdateAll()` | 649 | summary> |
| `List<Dictionary<string, object>> GetWatchPanelData()` | 672 | summary> |
| `List<string> GetValueHistory(string variableName)` | 687 | summary> |

#### `YamaEngine.VisualScript.VariablePersistence`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/ScriptVariableSystem.cs:769`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScriptVariableTable VariableTable` | 772 | summary>关联的变量表。</summary> |
| `bool HasUnsavedChanges` | 778 | summary>是否有未保存的变更。</summary> |
| `DateTime? LastSaveTime` | 781 | summary>上次保存时间。</summary> |
| `event Action? OnSaved` | 784 | summary>值变更事件。</summary> |
| `event Action? OnLoaded` | 785 |  |
| `event Action? OnReset` | 786 |  |
| `VariablePersistence(ScriptVariableTable table)` | 791 | summary> |
| `void Save()` | 799 | summary> |
| `void Load()` | 828 | summary> |
| `void Reset()` | 856 | summary> |
| `void SaveToFile(string filePath)` | 874 | summary> |
| `void LoadFromFile(string filePath)` | 885 | summary> |
| `void MarkDirty()` | 901 | summary> |

#### `YamaEngine.VisualScript.NetworkSyncState`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/ScriptVariableSystem.cs:929`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 网络变量同步状态。 / /summary>

#### `YamaEngine.VisualScript.NetworkSyncEntry`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/ScriptVariableSystem.cs:947`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid VariableId` | 950 | summary>变量 ID。</summary> |
| `string VariableName` | 953 | summary>变量名称。</summary> |
| `NetworkSyncMode Mode` | 956 | summary>同步模式。</summary> |
| `NetworkSyncState State` | 959 | summary>当前同步状态。</summary> |
| `DateTime LastSyncTime` | 962 | summary>上次同步时间。</summary> |
| `string? LastSyncedValue` | 965 | summary>上次同步的值。</summary> |
| `float SyncInterval` | 968 | summary>同步频率限制（秒）。</summary> |
| `bool Reliable` | 971 | summary>可靠性模式（可靠/不可靠）。</summary> |
| `bool Compressed` | 974 | summary>是否压缩传输。</summary> |

#### `YamaEngine.VisualScript.NetworkVariableSync`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/ScriptVariableSystem.cs:981`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 网络变量同步接口：定义变量在网络环境下的同步行为。 / para>这是一个接口层，实际的网络传输实现由网络系统提供。</para>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScriptVariableTable VariableTable` | 984 | summary>关联的变量表。</summary> |
| `List<NetworkSyncEntry> SyncEntries` | 987 | summary>同步条目列表。</summary> |
| `bool IsEnabled` | 990 | summary>是否启用网络同步。</summary> |
| `int TotalSyncs` | 993 | summary>同步统计。</summary> |
| `int TotalSyncErrors` | 994 |  |
| `long TotalBytesSent` | 995 |  |
| `long TotalBytesReceived` | 996 |  |
| `event Action<NetworkSyncEntry, object?>? OnSyncRequested` | 999 | summary>变量同步请求事件。</summary> |
| `event Action<NetworkSyncEntry>? OnSyncCompleted` | 1002 | summary>变量同步完成事件。</summary> |
| `NetworkVariableSync(ScriptVariableTable table)` | 1007 | summary> |
| `NetworkSyncEntry RegisterSync(string variableName, NetworkSyncMode mode,` | 1015 | summary> |
| `bool UnregisterSync(string variableName)` | 1048 | summary> |
| `void RequestSync(NetworkSyncEntry entry, object? value)` | 1056 | summary> |
| `void HandleIncomingSync(string variableName, object? value)` | 1084 | summary> |
| `List<Dictionary<string, object>> GetSyncPanelData()` | 1101 | summary> |
| `string GetStatistics()` | 1117 | summary> |

### 源文件 `YamaEngine/VisualScript/StateMachineGraphSystem.cs`

该文件 1036 行；下列 7 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Text.Json`

#### `YamaEngine.VisualScript.StateGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/StateMachineGraphSystem.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 33 | summary>状态节点唯一标识符。</summary> |
| `string StateName` | 36 | summary>状态名称。</summary> |
| `string DisplayName` | 39 | summary>状态显示标题。</summary> |
| `string? Description` | 42 | summary>状态描述。</summary> |
| `Vector2 Position` | 45 | summary>节点在画布上的位置。</summary> |
| `Vector2 Size` | 48 | summary>节点大小。</summary> |
| `string ColorHex` | 51 | summary>节点颜色（十六进制字符串）。</summary> |
| `bool IsInitialState` | 54 | summary>是否为初始状态。</summary> |
| `bool IsAnyState` | 57 | summary>是否为任意状态（Any State，可从任何状态转换）。</summary> |
| `bool IsCollapsed` | 60 | summary>是否被折叠。</summary> |
| `bool IsEnabled` | 63 | summary>是否启用。</summary> |
| `string? Comment` | 66 | summary>状态注释。</summary> |
| `List<StateTransitionPin> TransitionPins` | 69 | summary>输出转换引脚列表（每个引脚代表一个可能的转换出口）。</summary> |
| `NodeGraph? OnEnterGraph` | 72 | summary>进入状态时执行的节点图。</summary> |
| `NodeGraph? OnUpdateGraph` | 75 | summary>状态更新时每帧执行的节点图。</summary> |
| `NodeGraph? OnExitGraph` | 78 | summary>退出状态时执行的节点图。</summary> |
| `int EnterPinCount` | 82 |  |
| `int UpdatePinCount` | 86 |  |
| `int ExitPinCount` | 90 |  |
| `StateTransitionPin AddTransitionPin(string name = "Transition")` | 95 | summary> |
| `bool RemoveTransitionPin(Guid pinId)` | 111 | summary> |
| `StateTransitionPin? GetTransitionPin(Guid pinId)` | 119 | summary> |
| `bool ContainsPoint(Vector2 point)` | 127 | summary> |
| `static StateGraphNode Create(string stateName, Vector2 position = default, bool isInitial = false)` | 136 | summary> |
| `string ToJson()` | 152 | summary> |
| `static StateGraphNode? FromJson(string json)` | 160 | summary> |

#### `YamaEngine.VisualScript.StateTransitionPin`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/StateMachineGraphSystem.cs:170`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 173 | summary>引脚唯一标识符。</summary> |
| `Guid OwnerStateId` | 176 | summary>所属状态节点 ID。</summary> |
| `string Name` | 179 | summary>引脚名称。</summary> |
| `int OrderIndex` | 182 | summary>引脚在节点上的显示顺序。</summary> |
| `float YOffset` | 185 | summary>引脚在节点上的 Y 偏移量。</summary> |
| `List<Guid> TransitionIds` | 188 | summary>该引脚的连接列表。</summary> |
| `bool IsConnected` | 192 |  |

#### `YamaEngine.VisualScript.TransitionGraphNode`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/StateMachineGraphSystem.cs:203`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 206 | summary>转换唯一标识符。</summary> |
| `string TransitionName` | 209 | summary>转换名称。</summary> |
| `string? Description` | 212 | summary>转换描述。</summary> |
| `Vector2 Position` | 215 | summary>节点在画布上的位置。</summary> |
| `Vector2 Size` | 218 | summary>节点大小。</summary> |
| `string ColorHex` | 221 | summary>节点颜色。</summary> |
| `Guid SourceStateId` | 224 | summary>源状态节点 ID。</summary> |
| `Guid SourcePinId` | 227 | summary>源转换引脚 ID。</summary> |
| `Guid TargetStateId` | 230 | summary>目标状态节点 ID。</summary> |
| `int Priority` | 233 | summary>转换优先级（数字越小优先级越高）。</summary> |
| `bool IsOneShot` | 236 | summary>是否为一次性转换（触发后自动禁用）。</summary> |
| `bool IsEnabled` | 239 | summary>转换是否启用。</summary> |
| `bool HasFired` | 243 |  |
| `NodeGraph? ConditionGraph` | 246 | summary>转换条件节点图（评估是否可以执行转换）。</summary> |
| `NodeGraph? ActionGraph` | 249 | summary>转换触发时执行的动作节点图。</summary> |
| `string? Comment` | 252 | summary>转换注释。</summary> |
| `Dictionary<string, string> Metadata` | 255 | summary>自定义元数据。</summary> |
| `bool EvaluateCondition(Dictionary<Guid, object?> context)` | 261 | summary> |
| `void ExecuteAction(Dictionary<Guid, object?> context)` | 285 | summary> |
| `static TransitionGraphNode Create(Guid sourceState, Guid sourcePin, Guid targetState, string name = "Transition")` | 301 | summary> |
| `string ToJson()` | 315 | summary> |
| `static TransitionGraphNode? FromJson(string json)` | 323 | summary> |

#### `YamaEngine.VisualScript.StateMachineGraph`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/StateMachineGraphSystem.cs:337`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 340 | summary>状态机图唯一标识符。</summary> |
| `string Name` | 343 | summary>状态机图名称。</summary> |
| `string DisplayName` | 346 | summary>状态机图显示标题。</summary> |
| `string? Description` | 349 | summary>状态机图描述。</summary> |
| `List<StateGraphNode> States` | 352 | summary>状态节点列表。</summary> |
| `List<TransitionGraphNode> Transitions` | 355 | summary>转换节点列表。</summary> |
| `Guid InitialStateId` | 358 | summary>初始状态节点 ID。</summary> |
| `Guid? AnyStateId` | 361 | summary>任意状态节点 ID（可选）。</summary> |
| `Dictionary<string, string> Metadata` | 364 | summary>图的自定义元数据。</summary> |
| `int Version` | 367 | summary>图版本号。</summary> |
| `StateGraphNode AddState(StateGraphNode state)` | 372 | summary>添加状态节点。</summary> |
| `bool RemoveState(Guid stateId)` | 383 | summary>移除状态节点及其所有转换。</summary> |
| `StateGraphNode? GetState(Guid stateId)` | 404 | summary>通过 ID 获取状态节点。</summary> |
| `StateGraphNode? GetStateByName(string name)` | 410 | summary>通过名称获取状态节点。</summary> |
| `void SetInitialState(Guid stateId)` | 416 | summary>设置初始状态。</summary> |
| `TransitionGraphNode? AddTransition(Guid sourceState, Guid sourcePin, Guid targetState, string name = "Transition")` | 428 | summary>创建转换。</summary> |
| `bool RemoveTransition(Guid transitionId)` | 446 | summary>移除转换。</summary> |
| `TransitionGraphNode? GetTransition(Guid transitionId)` | 461 | summary>通过 ID 获取转换。</summary> |
| `List<TransitionGraphNode> GetTransitionsFromState(Guid stateId)` | 467 | summary>获取从指定状态出发的所有转换。</summary> |
| `List<TransitionGraphNode> GetTransitionsToState(Guid stateId)` | 473 | summary>获取到达指定状态的所有转换。</summary> |
| `List<GraphValidationMessage> Validate()` | 483 | summary> |
| `string SerializeToJson()` | 565 | summary>序列化为 JSON。</summary> |
| `static StateMachineGraph? DeserializeFromJson(string json)` | 577 | summary>从 JSON 反序列化。</summary> |
| `void SaveToFile(string filePath)` | 588 | summary>保存到文件。</summary> |
| `static StateMachineGraph? LoadFromFile(string filePath)` | 594 | summary>从文件加载。</summary> |

#### `YamaEngine.VisualScript.StateMachineInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/StateMachineGraphSystem.cs:607`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 状态机运行时实例：将状态机图实例化为可执行的状态机。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StateMachineGraph Graph` | 610 | summary>关联的状态机图。</summary> |
| `Guid CurrentStateId` | 613 | summary>当前状态 ID。</summary> |
| `Guid PreviousStateId` | 616 | summary>上一帧的状态 ID。</summary> |
| `bool IsRunning` | 619 | summary>状态机是否正在运行。</summary> |
| `float TotalTime` | 622 | summary>总运行时间。</summary> |
| `float CurrentStateTime` | 625 | summary>当前状态持续时间。</summary> |
| `List<StateTransitionRecord> TransitionHistory` | 628 | summary>转换历史记录。</summary> |
| `Dictionary<Guid, object?> Context` | 631 | summary>每帧执行上下文。</summary> |
| `event Action<Guid, Guid>? OnStateChanged` | 634 | summary>状态变化事件。</summary> |
| `event Action<StateTransitionRecord>? OnTransition` | 637 | summary>转换触发事件。</summary> |
| `StateMachineInstance(StateMachineGraph graph)` | 642 | summary> |
| `void Start()` | 652 | summary> |
| `void Stop()` | 670 | summary> |
| `void Update(float deltaTime)` | 683 | summary> |
| `bool ForceTransition(Guid targetStateId)` | 700 | summary> |
| `StateGraphNode? GetCurrentState()` | 721 | summary> |
| `string GetCurrentStateName()` | 729 | summary> |

#### `YamaEngine.VisualScript.StateTransitionRecord`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/StateMachineGraphSystem.cs:820`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TransitionName` | 823 | summary>转换名称。</summary> |
| `Guid TransitionId` | 826 | summary>转换 ID。</summary> |
| `Guid SourceStateId` | 829 | summary>源状态 ID。</summary> |
| `Guid TargetStateId` | 832 | summary>目标状态 ID。</summary> |
| `int Priority` | 835 | summary>转换优先级。</summary> |
| `float Timestamp` | 838 | summary>转换时间戳。</summary> |
| `float StateDuration` | 841 | summary>转换时当前状态的持续时间。</summary> |
| `Dictionary<string, string> Data` | 844 | summary>附加数据。</summary> |
| `override string ToString()` | 846 |  |

#### `YamaEngine.VisualScript.StateMachineDebugger`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/StateMachineGraphSystem.cs:857`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 状态机调试器：提供运行时状态机调试功能。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StateMachineInstance Instance` | 860 | summary>关联的状态机实例。</summary> |
| `bool IsEnabled` | 863 | summary>是否启用调试。</summary> |
| `List<string> DebugLog` | 866 | summary>调试日志列表。</summary> |
| `int MaxLogEntries` | 869 | summary>最大日志条数。</summary> |
| `HashSet<Guid> HighlightedStates` | 872 | summary>需要高亮的状态节点 ID 集合。</summary> |
| `HashSet<Guid> HighlightedTransitions` | 875 | summary>需要高亮的转换 ID 集合。</summary> |
| `Dictionary<Guid, bool> LastConditionValues` | 878 | summary>最后评估的转换条件值。</summary> |
| `int HistoryViewIndex` | 881 | summary>当前显示的转换历史索引（-1 = 不显示任何历史）。</summary> |
| `Dictionary<Guid, float> StateDurations` | 884 | summary>状态持续时间记录。</summary> |
| `bool BreakOnTransition` | 887 | summary>是否启用断点（在转换前暂停）。</summary> |
| `bool TrackStateDurations` | 890 | summary>是否启用状态时间追踪。</summary> |
| `StateMachineDebugger(StateMachineInstance instance)` | 895 | summary> |
| `string GetCurrentStateInfo()` | 905 | summary> |
| `string GetTransitionHistoryText(int maxEntries = 50)` | 916 | summary> |
| `string GetStateDurationStats()` | 941 | summary> |
| `Dictionary<string, object> GetDebugPanelData()` | 959 | summary> |
| `void ClearLog()` | 1028 | summary> |

### 源文件 `YamaEngine/VisualScript/VisualScriptEditorSystem.cs`

该文件 1994 行；下列 17 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.VisualScript.ConnectionStyle`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 连线渲染风格。 / /summary>

#### `YamaEngine.VisualScript.EditorTheme`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 编辑器主题。 / /summary>

#### `YamaEngine.VisualScript.GridDisplayMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:62`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 网格显示模式。 / /summary>

#### `YamaEngine.VisualScript.EditorPreferences`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float GridSize` | 79 | summary>网格大小（像素）。</summary> |
| `float SubGridSize` | 82 | summary>辅助网格大小（细分网格）。</summary> |
| `ConnectionStyle ConnectionStyle` | 85 | summary>连线渲染风格。</summary> |
| `float BezierTension` | 88 | summary>贝塞尔曲线张力（0-1）。</summary> |
| `float ConnectionThickness` | 91 | summary>连线粗细。</summary> |
| `EditorTheme Theme` | 94 | summary>编辑器主题。</summary> |
| `GridDisplayMode GridDisplayMode` | 97 | summary>网格显示模式。</summary> |
| `bool ShowAlignmentGuides` | 100 | summary>是否显示对齐辅助线。</summary> |
| `bool SnapToGrid` | 103 | summary>是否启用节点吸附到网格。</summary> |
| `float SnapGridSize` | 106 | summary>吸附网格大小。</summary> |
| `bool ShowMinimap` | 109 | summary>是否显示小地图。</summary> |
| `int MinimapPosition` | 112 | summary>小地图位置（0=左下, 1=右下, 2=右上, 3=左上）。</summary> |
| `float MinimapScale` | 115 | summary>小地图大小比例。</summary> |
| `bool ShowConnectionFlowAnimation` | 118 | summary>是否显示连线动画流动效果。</summary> |
| `float ConnectionFlowSpeed` | 121 | summary>连线流动动画速度。</summary> |
| `bool ShowBrokenConnections` | 124 | summary>是否显示断裂线（悬空的连接）。</summary> |
| `string SelectionHighlightColor` | 127 | summary>节点选中高亮颜色。</summary> |
| `string HoverHighlightColor` | 130 | summary>节点悬停高亮颜色。</summary> |
| `string CanvasBackgroundColor` | 133 | summary>画布背景颜色。</summary> |
| `string GridLineColor` | 136 | summary>网格线颜色。</summary> |
| `string SubGridLineColor` | 139 | summary>辅助网格线颜色。</summary> |
| `Dictionary<string, string> KeyBindings` | 142 | summary>快捷键映射（动作名 → 快捷键字符串，如 "Ctrl+Z"）。</summary> |
| `int AutoSaveIntervalSeconds` | 165 | summary>自动保存间隔（秒，0=禁用）。</summary> |
| `int MaxUndoSteps` | 168 | summary>最大撤销步数。</summary> |
| `float FontSize` | 171 | summary>编辑器字体大小。</summary> |
| `float NodeTitleFontSize` | 174 | summary>节点标题字体大小。</summary> |
| `float PinFontSize` | 177 | summary>节点引脚字体大小。</summary> |

#### `YamaEngine.VisualScript.NodeCanvas`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:188`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：35
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 PanOffset` | 191 | summary>画布平移偏移量。</summary> |
| `float ZoomLevel` | 194 | summary>画布缩放级别（0.1 - 5.0）。</summary> |
| `float Width` | 197 | summary>画布宽度。</summary> |
| `float Height` | 200 | summary>画布高度。</summary> |
| `float MinZoom` | 203 | summary>最小缩放级别。</summary> |
| `float MaxZoom` | 206 | summary>最大缩放级别。</summary> |
| `float ZoomStep` | 209 | summary>缩放步进值。</summary> |
| `Vector2? SelectionStart` | 212 | summary>框选起始位置（画布坐标）。</summary> |
| `Vector2? SelectionEnd` | 215 | summary>框选结束位置（画布坐标）。</summary> |
| `bool IsSelecting` | 218 | summary>是否正在框选。</summary> |
| `HashSet<Guid> SelectedNodeIds` | 221 | summary>当前选中的节点 ID 列表。</summary> |
| `HashSet<Guid> SelectedConnectionIds` | 224 | summary>当前选中的连接 ID 列表。</summary> |
| `Guid? HoveredNodeId` | 227 | summary>悬停的节点 ID。</summary> |
| `Guid? HoveredPinId` | 230 | summary>悬停的引脚 ID。</summary> |
| `bool IsDraggingNodes` | 233 | summary>是否正在拖拽节点。</summary> |
| `bool IsPanning` | 236 | summary>是否正在平移画布。</summary> |
| `bool IsConnecting` | 239 | summary>是否正在连接引脚。</summary> |
| `Guid? ConnectingSourcePinId` | 242 | summary>连接源引脚 ID。</summary> |
| `Vector2 MouseCanvasPosition` | 245 | summary>当前鼠标画布坐标。</summary> |
| `List<float> HorizontalGuides` | 248 | summary>对齐辅助线（水平线位置列表）。</summary> |
| `List<float> VerticalGuides` | 251 | summary>对齐辅助线（垂直线位置列表）。</summary> |
| `void ZoomTo(float level, Vector2? center = null)` | 256 | summary> |
| `void ZoomIn()` | 264 | summary> |
| `void ZoomOut()` | 269 | summary> |
| `void Pan(Vector2 delta)` | 274 | summary> |
| `Vector2 ScreenToCanvas(Vector2 screenPos)` | 282 | summary> |
| `Vector2 CanvasToScreen(Vector2 canvasPos)` | 290 | summary> |
| `void BeginSelection(Vector2 canvasPos)` | 298 | summary> |
| `void UpdateSelection(Vector2 canvasPos)` | 308 | summary> |
| `List<Guid> EndSelection(NodeGraph graph)` | 317 | summary> |
| `void SelectNode(Guid nodeId, bool addToSelection = false)` | 347 | summary> |
| `void DeselectAll()` | 360 | summary> |
| `void CalculateAlignmentGuides(NodeGraph graph, Vector2 draggingPosition)` | 371 | summary> |
| `void FitView(NodeGraph graph, float padding = 50)` | 405 | summary> |
| `(Vector2 minimapOffset, float minimapZoom, List<(Guid id, Vector2 pos, Vector2 size, string color)> nodes)` | 434 | summary> |

#### `YamaEngine.VisualScript.ConnectionRenderer`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:473`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ConnectionStyle Style` | 476 | summary>连线风格。</summary> |
| `float BezierTension` | 479 | summary>贝塞尔曲线张力。</summary> |
| `float DefaultThickness` | 482 | summary>连线默认粗细。</summary> |
| `float SelectedThickness` | 485 | summary>选中连线粗细。</summary> |
| `bool ShowFlowAnimation` | 488 | summary>是否显示流动动画。</summary> |
| `float FlowSpeed` | 491 | summary>流动动画速度。</summary> |
| `bool ShowBrokenConnections` | 494 | summary>是否显示断裂连接标记。</summary> |
| `string BrokenConnectionColor` | 497 | summary>断裂连接颜色。</summary> |
| `float BrokenDashInterval` | 500 | summary>断裂连接虚线间隔。</summary> |
| `Dictionary<GraphPinDataType, string> DataTypeColors` | 503 | summary>连接颜色编码（按数据类型）。</summary> |
| `string GetConnectionColor(GraphPinDataType dataType)` | 522 | summary> |
| `(Vector2 cp1, Vector2 cp2) GetBezierControlPoints(Vector2 start, Vector2 end)` | 530 | summary> |
| `Vector2[] GetStepPoints(Vector2 start, Vector2 end)` | 539 | summary> |
| `Vector2[] GetOrthogonalPoints(Vector2 start, Vector2 end)` | 554 | summary> |
| `float GetFlowOffset(float time)` | 569 | summary> |

#### `YamaEngine.VisualScript.NodeCommentBox`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:583`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 586 | summary>注释框唯一标识符。</summary> |
| `string Title` | 589 | summary>注释标题。</summary> |
| `string Content` | 592 | summary>注释内容。</summary> |
| `Vector2 Position` | 595 | summary>注释框位置。</summary> |
| `Vector2 Size` | 598 | summary>注释框大小。</summary> |
| `string ColorHex` | 601 | summary>背景颜色。</summary> |
| `string FontColorHex` | 604 | summary>字体颜色。</summary> |
| `List<Guid> AssociatedNodeIds` | 607 | summary>关联的节点 ID 列表。</summary> |
| `bool IsLocked` | 610 | summary>是否锁定（不可编辑）。</summary> |
| `float FontSize` | 613 | summary>字体大小。</summary> |
| `bool IsVisible` | 616 | summary>是否可见。</summary> |
| `bool IsCollapsed` | 619 | summary>是否被折叠。</summary> |
| `int ZOrder` | 622 | summary>Z 排序层级（越大越在前）。</summary> |
| `void AddNode(Guid nodeId)` | 627 | summary> |
| `void RemoveNode(Guid nodeId)` | 638 | summary> |
| `bool ContainsPoint(Vector2 point)` | 646 | summary> |
| `void AutoFitToNodes(NodeGraph graph)` | 655 | summary> |

#### `YamaEngine.VisualScript.NodeGroup`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:687`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 690 | summary>分组唯一标识符。</summary> |
| `string Name` | 693 | summary>分组名称。</summary> |
| `string Description` | 696 | summary>分组描述。</summary> |
| `string ColorHex` | 699 | summary>分组颜色。</summary> |
| `List<Guid> NodeIds` | 702 | summary>分组中的节点 ID 列表。</summary> |
| `bool IsCollapsed` | 705 | summary>是否折叠。</summary> |
| `Vector2 CollapsedSize` | 708 | summary>折叠时的替代显示大小。</summary> |
| `int ZOrder` | 711 | summary>Z 排序层级。</summary> |
| `bool IsLocked` | 714 | summary>是否锁定。</summary> |
| `void AddNode(Guid nodeId)` | 719 | summary> |
| `void RemoveNode(Guid nodeId)` | 730 | summary> |
| `void ToggleCollapse()` | 738 | summary> |

#### `YamaEngine.VisualScript.ContextMenuItem`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:752`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 755 | summary>菜单项唯一标识符。</summary> |
| `string Label` | 758 | summary>菜单项显示文本。</summary> |
| `string? Icon` | 761 | summary>菜单项图标名称（可选）。</summary> |
| `string? ShortcutHint` | 764 | summary>菜单项快捷键提示文本。</summary> |
| `List<ContextMenuItem> Children` | 767 | summary>子菜单项。</summary> |
| `Action? OnClick` | 770 | summary>菜单项动作回调。</summary> |
| `bool IsEnabled` | 773 | summary>菜单项是否可用。</summary> |
| `bool IsVisible` | 776 | summary>菜单项是否可见。</summary> |
| `bool IsSeparator` | 779 | summary>是否为分隔线。</summary> |
| `bool IsChecked` | 782 | summary>是否被选中（复选状态）。</summary> |
| `bool HasChildren` | 786 |  |

#### `YamaEngine.VisualScript.NodeContextMenu`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:793`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsVisible` | 796 | summary>菜单是否可见。</summary> |
| `Vector2 Position` | 799 | summary>菜单位置（画布坐标）。</summary> |
| `List<ContextMenuItem> RootItems` | 802 | summary>根菜单项列表。</summary> |
| `List<string> RecentlyUsedNodes` | 805 | summary>最近使用的节点类型列表。</summary> |
| `List<string> FavoriteNodes` | 808 | summary>收藏的节点类型列表。</summary> |
| `int MaxRecentNodes` | 811 | summary>最近使用的最大记录数。</summary> |
| `void AddRecentNode(string nodeType)` | 816 | summary> |
| `void BuildDefaultMenu(VisualScriptEditor editor)` | 829 | summary> |
| `void Show(Vector2 position, VisualScriptEditor editor)` | 914 | summary> |
| `void Hide()` | 924 | summary> |

#### `YamaEngine.VisualScript.NodeSearchResult`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:938`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string NodeType` | 941 | summary>节点类型。</summary> |
| `string Title` | 944 | summary>节点标题。</summary> |
| `string Category` | 947 | summary>节点分类。</summary> |
| `string Description` | 950 | summary>节点描述。</summary> |
| `string ColorHex` | 953 | summary>节点颜色。</summary> |
| `float MatchScore` | 956 | summary>匹配分数（用于排序）。</summary> |

#### `YamaEngine.VisualScript.NodeSearchPopup`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:963`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsVisible` | 966 | summary>搜索弹窗是否可见。</summary> |
| `Vector2 Position` | 969 | summary>弹窗位置（屏幕坐标）。</summary> |
| `string SearchQuery` | 972 | summary>当前搜索关键词。</summary> |
| `List<NodeSearchResult> Results` | 975 | summary>搜索结果列表。</summary> |
| `int SelectedIndex` | 978 | summary>当前选中索引。</summary> |
| `NodeCategoryType? CategoryFilter` | 981 | summary>分类过滤器。</summary> |
| `Dictionary<string, int> UsageFrequency` | 984 | summary>节点使用频率记录。</summary> |
| `List<string> RecentlyUsed` | 987 | summary>最近使用的节点列表。</summary> |
| `int MaxDisplayResults` | 990 | summary>最大显示结果数。</summary> |
| `float PopupWidth` | 993 | summary>弹窗宽度。</summary> |
| `float ItemHeight` | 996 | summary>每项高度。</summary> |
| `void Search()` | 1001 | summary> |
| `void SelectNext()` | 1087 | summary> |
| `void SelectPrevious()` | 1096 | summary> |
| `NodeSearchResult? ConfirmSelection()` | 1105 | summary> |
| `void Show(Vector2 position)` | 1127 | summary> |

#### `YamaEngine.VisualScript.EditorAction`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:1145`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Description` | 1148 | summary>操作描述。</summary> |
| `string ActionType` | 1151 | summary>操作类型。</summary> |
| `string BeforeSnapshot` | 1154 | summary>操作前的图快照（JSON）。</summary> |
| `string AfterSnapshot` | 1157 | summary>操作后的图快照（JSON）。</summary> |
| `DateTime Timestamp` | 1160 | summary>操作时间戳。</summary> |

#### `YamaEngine.VisualScript.EditorHistory`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:1167`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxHistorySize` | 1176 | summary>最大历史记录数。</summary> |
| `bool CanUndo` | 1180 |  |
| `bool CanRedo` | 1184 |  |
| `int UndoCount` | 1188 |  |
| `int RedoCount` | 1192 |  |
| `void BeginAction(string description, string actionType, NodeGraph graph)` | 1195 | summary>当前操作触发前记录图快照。</summary> |
| `void EndAction(NodeGraph graph)` | 1212 | summary> |
| `bool Undo(NodeGraph graph)` | 1235 | summary> |
| `bool Redo(NodeGraph graph)` | 1261 | summary> |
| `void Clear()` | 1286 | summary> |

#### `YamaEngine.VisualScript.AutoLayoutAlgorithm`

- 类别：`public enum`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:1320`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 自动布局算法类型。 / /summary>

#### `YamaEngine.VisualScript.NodeAutoLayout`

- 类别：`public static class`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:1337`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.VisualScript`
- 源码注释摘要：summary> / 节点自动布局：自动排列节点位置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Layout(NodeGraph graph, AutoLayoutAlgorithm algorithm, float horizontalSpacing = 300f, float verticalSpacing = 150f)` | 1342 | summary> |

#### `YamaEngine.VisualScript.VisualScriptEditor`

- 类别：`public class`
- 声明位置：`YamaEngine/VisualScript/VisualScriptEditorSystem.cs:1569`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.VisualScript`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EditorPreferences Preferences` | 1572 | summary>编辑器偏好设置。</summary> |
| `NodeCanvas Canvas` | 1575 | summary>节点画布。</summary> |
| `ConnectionRenderer ConnectionRenderer` | 1578 | summary>连线渲染器。</summary> |
| `NodeContextMenu ContextMenu` | 1581 | summary>右键菜单。</summary> |
| `NodeSearchPopup SearchPopup` | 1584 | summary>搜索弹窗。</summary> |
| `EditorHistory History` | 1587 | summary>撤销/重做系统。</summary> |
| `List<NodeCommentBox> CommentBoxes` | 1590 | summary>注释框列表。</summary> |
| `List<NodeGroup> Groups` | 1593 | summary>节点分组列表。</summary> |
| `NodeGraph? CurrentGraph` | 1596 | summary>当前编辑的节点图。</summary> |
| `bool IsDirty` | 1599 | summary>编辑器是否已修改（需要保存）。</summary> |
| `GraphNode? AddNodeAtPosition(string nodeType, Vector2 canvasPosition)` | 1612 | summary> |
| `void DeleteSelected()` | 1633 | summary> |
| `void CopySelected()` | 1657 | summary> |
| `void CopySelectedNodes()` | 1675 | summary>复制选中的节点（兼容别名，委托给 <see cref="CopySelected"/>）。</summary> |
| `void PasteNodes(Vector2 position)` | 1680 | summary> |
| `void DuplicateSelected()` | 1708 | summary> |
| `void Undo()` | 1761 | summary>撤销。</summary> |
| `void Redo()` | 1769 | summary>重做。</summary> |
| `void AlignLeft()` | 1779 | summary>将选中节点左对齐。</summary> |
| `void AlignRight()` | 1791 | summary>将选中节点右对齐。</summary> |
| `void AlignTop()` | 1803 | summary>将选中节点顶对齐。</summary> |
| `void AlignBottom()` | 1815 | summary>将选中节点底对齐。</summary> |
| `NodeCommentBox AddCommentBox(Vector2 position)` | 1829 | summary>在指定位置添加注释框。</summary> |
| `(bool success, string output, List<GraphValidationMessage> errors)` | 1858 | summary> |
| `void TidyLayout(AutoLayoutAlgorithm algorithm = AutoLayoutAlgorithm.ExecutionFlow)` | 1893 | summary> |
| `void OpenGraph(NodeGraph graph)` | 1908 | summary> |
| `NodeGraph NewGraph(string name = "Untitled")` | 1920 | summary> |
| `Dictionary<string, object> GetSelectedNodeProperties()` | 1932 | summary> |
| `List<Dictionary<string, object>> GetVariablesPanelData()` | 1961 | summary> |
| `List<Dictionary<string, object>> GetFunctionsPanelData()` | 1979 | summary> |

