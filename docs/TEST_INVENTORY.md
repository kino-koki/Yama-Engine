# 测试清单台账（反射发现 vs 显式调用清单）

由 `scripts/test_inventory_gate.py` 静态解析生成。仓库有两条执行路径：`XunitAdapter` 反射发现全部 `public static void Test*()`（`dotnet test` 走这条），与 `YamaEngine.Tests/Program.cs` 顶层语句中的**显式调用清单**（另一条 runner 路径）。

- 声明的 Test* 用例：**3486**（232 个类）
- Program.cs 显式登记调用：**1763**
- 声明但未登记（历史欠账）：**1723**
- 已登记但解析不到声明：**0**

**口径**：历史欠账由 XunitAdapter 反射覆盖，`dotnet test` 仍会执行它们；本台账不宣称显式清单路径覆盖全部用例，也**不假装修平历史欠账**，只保证两条路径的差距不再悄悄扩大——新增用例必须同时登记，补登记或重算欠账须显式 `--init-baseline`。声明解析按**大括号配对的 class 块**归属（先屏蔽注释/字符串），避免同文件嵌套辅助类把后续 Test* 错配到嵌套类。

## 欠账最多的类（前 15）

| 类 | 声明 | 已登记 | 未登记 |
|---|---|---|---|
| `ApiSurfaceContractTests` | 89 | 0 | 89 |
| `BrickKitTests` | 89 | 0 | 89 |
| `AudioDSPRealDepthTests` | 75 | 0 | 75 |
| `CelBehaviorTreeV2DepthTests` | 65 | 0 | 65 |
| `AIControllerDepthTests` | 60 | 0 | 60 |
| `CelStateTreeDepthTests` | 58 | 0 | 58 |
| `CelEQSDepthTests` | 51 | 0 | 51 |
| `LLMIntelligenceDepthTests` | 51 | 0 | 51 |
| `SmartObjectsDepthTests` | 51 | 0 | 51 |
| `CelGOAPDepthTests` | 47 | 0 | 47 |
| `EnhancedPerceptionDepthTests` | 46 | 0 | 46 |
| `MassCrowdDepthTests` | 45 | 0 | 45 |
| `UnityCinemachineDepthTests` | 41 | 0 | 41 |
| `SubsystemExecutionDeepTests` | 40 | 0 | 40 |
| `NavMeshQueryRealDepthTests` | 39 | 0 | 39 |

## 门禁不变式

- 每个类「声明但未登记」与「已登记但无声明」集合的哈希必须等于基线；
- 声明用例数、显式登记调用数只增不减；
- 新出现的测试类不允许带欠账或无声明调用；
- 任何基线变化须 `python3 scripts/test_inventory_gate.py --init-baseline`。
