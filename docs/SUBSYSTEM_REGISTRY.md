# 子系统注册表（有效代码激活台账）

> 由 `scripts/gen_subsystem_registry.py` 生成；清单快照 `docs/subsystem_registry_manifest.json`。
> 目的：把「编译但零引用 / 仅测试引用」的真实算法实现接入编译集内的可调用链，
> 并用门禁测试逐个核对，而不只是写一行字符串断言。

## 采集口径

- 来源：`docs/effective_code_ledger.csv` 中 B/C 两级文件的 **public 顶层类型**（剔除注释、字符串与逐字字符串内容）。
- 登记类型：**1111** 个，来自 **181** 个文件 / **111282** 行源码。
- 子系统域：**39** 个。
- 无 public 顶层类型、无法登记的文件：**9** 个（多为 global usings / 程序集特性 / 扩展方法小文件），如实列出。
- `ref struct` 与未绑定泛型分别跳过 / 用 `typeof(Ns.T<>)` 登记；构造体含副作用的类型**不实例化**，只登记 `Type` 对象。

## 注册表提供了什么

| API | 作用 |
| --- | --- |
| `AllTypes()` / `AllNames()` / `AllDomains()` | 三个平行数组，顺序与清单一致 |
| `Find(string)` / `IndexOf(Type)` | 线性查找，无字典构建与额外分配 |
| `DomainCounts()` / `CountIn(string)` | 按子系统域聚合 |
| `Verify(out reason)` | 数量、空项、名称一致性、程序集归属、重复项自校验 |
| `Diagnostics()` | 登记数 / 域数 / 程序集名 |

所有条目是 `typeof(global::Ns.Type)` 形式的**真实 CLR 类型引用**，因此相关源码文件在
`effective_code_audit.py` 中由 B/C 升为 A（活跃实现）。门禁测试逐段核对全部条目的
程序集归属、完整名一致性、查找命中与下标，属于 T 类实际执行代码。

## 域分布（前 20）

| 域 | 登记类型 |
| --- | ---: |
| Rendering | 216 |
| Physics | 88 |
| Gameplay | 86 |
| Audio | 83 |
| AI | 71 |
| Build | 60 |
| Vulkan | 51 |
| Particles | 47 |
| Animation | 37 |
| Editor | 28 |
| UI | 26 |
| Diagnostics | 25 |
| NPC | 25 |
| ECS | 23 |
| RHI | 22 |
| Cel2D | 20 |
| Core | 20 |
| Localization | 19 |
| PluginSystem | 19 |
| Modeling | 18 |

## 未登记文件

- `YamaEngine/AssemblyAttributes.cs`
- `YamaEngine/Character/BodyRigSystem.cs`
- `YamaEngine/Character/ClothingSystem.cs`
- `YamaEngine/Character/FacialRigSystem.cs`
- `YamaEngine/Character/HairGroomingSystem.cs`
- `YamaEngine/DCC/GlTFSceneExtensions.cs`
- `YamaEngine/Physics/ListAsSpanExtensions.cs`
- `YamaEngine/RHI/GlobalUsings.cs`
- `YamaEngine/UI/Slider.cs`

## 可复现与边界

```bash
python3 scripts/gen_subsystem_registry.py   # 读清单快照，重生成代码 / 测试 / 本文档
python3 scripts/effective_code_audit.py    # 复核 A/B/C 分级变化
python3 scripts/gen_api_reference.py && python3 scripts/gen_contract_tests.py
```

- 清单是**一次采集的快照**：之后 B/C 升 A 也不会让注册表塌缩；若要扩登记面，需重新采集并复审构造副作用。
- 登记 `Type` 对象不等于实例化或运行时执行；真机覆盖仍以 GPU 验证记录与性能基线为准。
- 审计器是静态保守下界：反射、XAML 绑定、多态分派可能造成假阴性。
