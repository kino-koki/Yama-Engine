# 签名倒排索引 · `YamaEngine.Scripting.Generated`

> 24 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 24 |
| 不同成员名 | 24 |
| 涉及类型 | 3 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Clear` | `NodeScriptRegistry` | `void Clear()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1366 |
| `Contains` | `NodeScriptRegistry` | `bool Contains(string name)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1363 |
| `Count` | `NodeScriptRegistry` | `int Count` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1358 |
| `CreateInstanceVariables` | `NodeScriptExecutionSystem` | `static Dictionary<string, object?> CreateInstanceVariables(NodeScriptGraph graph)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1348 |
| `Find` | `NodeScriptRegistry` | `NodeScriptGraph? Find(string name)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1362 |
| `GetAll` | `NodeScriptRegistry` | `IEnumerable<NodeScriptGraph> GetAll()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1365 |
| `GetAllNames` | `NodeScriptRegistry` | `IEnumerable<string> GetAllNames()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1364 |
| `HasBegun` | `NodeScriptComponent` | `bool HasBegun` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1273 |
| `InstanceVariables` | `NodeScriptComponent` | `Dictionary<string, object?> InstanceVariables` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1271 |
| `IsEnabled` | `NodeScriptComponent` | `bool IsEnabled` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1272 |
| `LoadAllFromJson` | `NodeScriptRegistry` | `int LoadAllFromJson(string json)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1371 |
| `LoadFromJson` | `NodeScriptRegistry` | `string LoadFromJson(string json)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1369 |
| `LoadFromJsonFile` | `NodeScriptRegistry` | `string LoadFromJsonFile(string filePath)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1374 |
| `Name` | `NodeScriptExecutionSystem` | `string Name` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1278 |
| `NodeScriptExecutionSystem` | `NodeScriptExecutionSystem` | `NodeScriptExecutionSystem(NodeScriptInterpreter interpreter, NodeScriptRegistry registry)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1285 |
| `NodeScriptName` | `NodeScriptComponent` | `string NodeScriptName` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1270 |
| `NotifyDestroyed` | `NodeScriptExecutionSystem` | `void NotifyDestroyed(EntityComponentSystem ecs, int entity)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1346 |
| `Register` | `NodeScriptRegistry` | `void Register(NodeScriptGraph graph)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1360 |
| `SaveAllToJson` | `NodeScriptRegistry` | `string SaveAllToJson()` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1370 |
| `SaveToJson` | `NodeScriptRegistry` | `string SaveToJson(string name)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1368 |
| `SaveToJsonFile` | `NodeScriptRegistry` | `bool SaveToJsonFile(string name, string filePath)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1373 |
| `TriggerEvent` | `NodeScriptExecutionSystem` | `void TriggerEvent(EntityComponentSystem ecs, int entity, string eventName, Dictionary<string, object?>? args = null, float dt = 0f)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1335 |
| `Unregister` | `NodeScriptRegistry` | `bool Unregister(string name)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1361 |
| `Update` | `NodeScriptExecutionSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Scripting/NodeScriptSystem.cs` | 1291 |
