# 搭积木开发指南（类 Unity 组件化）

> 手写指南，配合 `scripts/gen_brick_kit.py` 生成的组件目录使用。示例 API 均对应
> `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` 中的真实实现。

## 心智模型

Unity 的核心是 GameObject + Component：对象本身几乎没有逻辑，功能由挂载的组件拼出来。
Brick Kit 用同样的三层结构：

| 概念 | Brick Kit 类型 | 职责 |
| --- | --- | --- |
| 功能块 | `BrickEntity` | 组件容器、层级、激活状态、序列化 |
| 积木 | `BrickComponent` 派生类 | 字段、校验、克隆、序列化、登记预算、策略 |
| 模板 | `BrickPrefab` | 组件模板集合，`Instantiate` 逐组件 Clone |
| 工作区 | `BrickScene` | 实体注册表、类型查询缓存、实体池、分帧预算 |

## 最小搭建流程

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var entity = scene.Create("玩家");
entity.Add(new YamaEngine.Bricks.Transform.BkTraPositionCompact());
entity.Add(new YamaEngine.Bricks.Physics.BkPhyRigidBodyFast());
bool ok = entity.Components[0].Validate(out var reason);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

`Add<T>` 会设置 `ComponentId` 与 `Owner` 并调用 `OnAttach`；`Remove` 调用 `OnDetach` 并清空 `Owner`。
这与 Unity 的 `AddComponent` / `Destroy(component)` 生命周期语义对齐。

## 用预制体批量搭

```csharp
var prefab = new YamaEngine.Bricks.BrickPrefab("敌人模板")
    .With(new YamaEngine.Bricks.AI.BkAIxNavigatorCached())
    .With(new YamaEngine.Bricks.Gameplay.BkGamHealthCompact());
var a = prefab.Instantiate(scene, "敌人A");
var b = prefab.Instantiate(scene, "敌人B");
```

`Instantiate` 对每个模板组件调用一次 `Clone`，两个实例的组件互不共享。
修改 `a` 的字段不会影响 `b`；这正是模板化搭建能安全复用的前提。

## 查询与批处理

`BrickScene.Query(Type)` 把结果缓存在 `_byType` 中，同类型重复查询返回同一列表；
结构变化（`Destroy` / `InvalidateQueries`）会让缓存失效。`FillScratch` 把结果复制进可复用
`_scratch` 缓冲区，配合 `BrickCursor`（ref struct）做顺序遍历，避免闭包与迭代器分配。

## 编辑器「属性面板」的数据来源

组件目录里每个字段都带类型、默认值、单位、范围、分组与提示，
`docs/brick-kit/catalog/` 的字段表就是 Inspector 元数据的可核对版本。
`Validate(out reason)` 负责把越界字段转成可读原因，供编辑器即时反馈。

## 序列化与存档

`BrickWriter` / `BrickReader` 采用无反射的 `key=value` 行格式：写入按目录字段顺序，
解析一次线性扫描进字典，缺失键回落到目录默认值。好处是格式稳定、可 diff、可手写修档，
代价是字符串解析成本——因此它用于搭建/存档，不放在逐帧热路径。

## 与现有 ECS 的关系

仓库已有 Archetype ECS（`YamaEngine/ECS/`），面向海量同构实体的缓存友好遍历；
Brick Kit 面向编辑器侧的直观搭建与模板复用。二者互补：搭好的积木可以在确认性能敏感后
迁移到 Archetype 路径，而不必一开始就把所有逻辑写成 chunk 遍历。
