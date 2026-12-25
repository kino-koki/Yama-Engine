# 回归核对清单 · Physics

> 200 个组件的断言映射：每条都能在 `YamaEngine.Tests/BrickKitTests.cs` 或目录中找到对应项。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

### `BkPhyRigidBodyCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRigidBodyCompact`
- [ ] `ComponentKind` 等于 `BkPhyRigidBodyCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `147764326588918`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RigidBodyCompact`

### `BkPhyRigidBodyFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRigidBodyFast`
- [ ] `ComponentKind` 等于 `BkPhyRigidBodyFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `172198654170874`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RigidBodyFast`

### `BkPhyRigidBodyPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRigidBodyPooled`
- [ ] `ComponentKind` 等于 `BkPhyRigidBodyPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `267004567349860`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RigidBodyPooled`

### `BkPhyRigidBodyBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRigidBodyBatched`
- [ ] `ComponentKind` 等于 `BkPhyRigidBodyBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `89171233850091`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RigidBodyBatched`

### `BkPhyRigidBodyCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRigidBodyCached`
- [ ] `ComponentKind` 等于 `BkPhyRigidBodyCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `206833084231478`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RigidBodyCached`

### `BkPhyRigidBodyStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRigidBodyStreamed`
- [ ] `ComponentKind` 等于 `BkPhyRigidBodyStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `236005552898786`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RigidBodyStreamed`

### `BkPhyRigidBodyShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRigidBodyShared`
- [ ] `ComponentKind` 等于 `BkPhyRigidBodyShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `46741645243735`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RigidBodyShared`

### `BkPhyRigidBodyDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRigidBodyDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyRigidBodyDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `272557326461916`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RigidBodyDeterministic`

### `BkPhyRigidBodyIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRigidBodyIncremental`
- [ ] `ComponentKind` 等于 `BkPhyRigidBodyIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `18681434466202`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RigidBodyIncremental`

### `BkPhyRigidBodyVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRigidBodyVerified`
- [ ] `ComponentKind` 等于 `BkPhyRigidBodyVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `164344149267330`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RigidBodyVerified`

### `BkPhyColliderCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyColliderCompact`
- [ ] `ComponentKind` 等于 `BkPhyColliderCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `107461726479868`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ColliderCompact`

### `BkPhyColliderFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyColliderFast`
- [ ] `ComponentKind` 等于 `BkPhyColliderFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `245534965315481`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ColliderFast`

### `BkPhyColliderPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyColliderPooled`
- [ ] `ComponentKind` 等于 `BkPhyColliderPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `265219777206108`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ColliderPooled`

### `BkPhyColliderBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyColliderBatched`
- [ ] `ComponentKind` 等于 `BkPhyColliderBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `77370804694591`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ColliderBatched`

### `BkPhyColliderCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyColliderCached`
- [ ] `ComponentKind` 等于 `BkPhyColliderCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `230757268133959`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ColliderCached`

### `BkPhyColliderStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyColliderStreamed`
- [ ] `ComponentKind` 等于 `BkPhyColliderStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `251749756137495`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ColliderStreamed`

### `BkPhyColliderShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyColliderShared`
- [ ] `ComponentKind` 等于 `BkPhyColliderShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `276369457904682`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ColliderShared`

### `BkPhyColliderDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyColliderDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyColliderDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `260513720069740`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ColliderDeterministic`

### `BkPhyColliderIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyColliderIncremental`
- [ ] `ComponentKind` 等于 `BkPhyColliderIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `172259668721634`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ColliderIncremental`

### `BkPhyColliderVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyColliderVerified`
- [ ] `ComponentKind` 等于 `BkPhyColliderVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `10526073254466`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ColliderVerified`

### `BkPhyJointCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyJointCompact`
- [ ] `ComponentKind` 等于 `BkPhyJointCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `181488116050932`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `JointCompact`

### `BkPhyJointFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyJointFast`
- [ ] `ComponentKind` 等于 `BkPhyJointFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `228069579370606`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `JointFast`

### `BkPhyJointPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyJointPooled`
- [ ] `ComponentKind` 等于 `BkPhyJointPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `235526195380154`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `JointPooled`

### `BkPhyJointBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyJointBatched`
- [ ] `ComponentKind` 等于 `BkPhyJointBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `121426323934681`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `JointBatched`

### `BkPhyJointCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyJointCached`
- [ ] `ComponentKind` 等于 `BkPhyJointCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `276847556403209`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `JointCached`

### `BkPhyJointStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyJointStreamed`
- [ ] `ComponentKind` 等于 `BkPhyJointStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `35632186445506`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `JointStreamed`

### `BkPhyJointShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyJointShared`
- [ ] `ComponentKind` 等于 `BkPhyJointShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `73445307751914`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `JointShared`

### `BkPhyJointDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyJointDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyJointDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `172373637101204`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `JointDeterministic`

### `BkPhyJointIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyJointIncremental`
- [ ] `ComponentKind` 等于 `BkPhyJointIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `262058218219152`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `JointIncremental`

### `BkPhyJointVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyJointVerified`
- [ ] `ComponentKind` 等于 `BkPhyJointVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `172998556566769`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `JointVerified`

### `BkPhySpringCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySpringCompact`
- [ ] `ComponentKind` 等于 `BkPhySpringCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `176347351075242`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SpringCompact`

### `BkPhySpringFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySpringFast`
- [ ] `ComponentKind` 等于 `BkPhySpringFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `118500213328351`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SpringFast`

### `BkPhySpringPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySpringPooled`
- [ ] `ComponentKind` 等于 `BkPhySpringPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `191393191158294`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SpringPooled`

### `BkPhySpringBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySpringBatched`
- [ ] `ComponentKind` 等于 `BkPhySpringBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `187862926394266`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SpringBatched`

### `BkPhySpringCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySpringCached`
- [ ] `ComponentKind` 等于 `BkPhySpringCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `213649373113424`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SpringCached`

### `BkPhySpringStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySpringStreamed`
- [ ] `ComponentKind` 等于 `BkPhySpringStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `62360900982710`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SpringStreamed`

### `BkPhySpringShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySpringShared`
- [ ] `ComponentKind` 等于 `BkPhySpringShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `196489790304935`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SpringShared`

### `BkPhySpringDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySpringDeterministic`
- [ ] `ComponentKind` 等于 `BkPhySpringDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `112563905036743`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SpringDeterministic`

### `BkPhySpringIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySpringIncremental`
- [ ] `ComponentKind` 等于 `BkPhySpringIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `245794727819304`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SpringIncremental`

### `BkPhySpringVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySpringVerified`
- [ ] `ComponentKind` 等于 `BkPhySpringVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `208076923700078`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SpringVerified`

### `BkPhyDamperCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyDamperCompact`
- [ ] `ComponentKind` 等于 `BkPhyDamperCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `91837190679355`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `DamperCompact`

### `BkPhyDamperFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyDamperFast`
- [ ] `ComponentKind` 等于 `BkPhyDamperFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `81064815682917`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `DamperFast`

### `BkPhyDamperPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyDamperPooled`
- [ ] `ComponentKind` 等于 `BkPhyDamperPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `34180741596152`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `DamperPooled`

### `BkPhyDamperBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyDamperBatched`
- [ ] `ComponentKind` 等于 `BkPhyDamperBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `249015392181543`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `DamperBatched`

### `BkPhyDamperCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyDamperCached`
- [ ] `ComponentKind` 等于 `BkPhyDamperCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `134709999999996`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `DamperCached`

### `BkPhyDamperStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyDamperStreamed`
- [ ] `ComponentKind` 等于 `BkPhyDamperStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `92240746761307`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `DamperStreamed`

### `BkPhyDamperShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyDamperShared`
- [ ] `ComponentKind` 等于 `BkPhyDamperShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `239213569969397`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `DamperShared`

### `BkPhyDamperDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyDamperDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyDamperDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `268728458672120`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `DamperDeterministic`

### `BkPhyDamperIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyDamperIncremental`
- [ ] `ComponentKind` 等于 `BkPhyDamperIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `174416598034927`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `DamperIncremental`

### `BkPhyDamperVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyDamperVerified`
- [ ] `ComponentKind` 等于 `BkPhyDamperVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `30933411084095`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `DamperVerified`

### `BkPhyFrictionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFrictionCompact`
- [ ] `ComponentKind` 等于 `BkPhyFrictionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `89020705159243`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FrictionCompact`

### `BkPhyFrictionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFrictionFast`
- [ ] `ComponentKind` 等于 `BkPhyFrictionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `69712742105203`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FrictionFast`

### `BkPhyFrictionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFrictionPooled`
- [ ] `ComponentKind` 等于 `BkPhyFrictionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `49834230119136`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FrictionPooled`

### `BkPhyFrictionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFrictionBatched`
- [ ] `ComponentKind` 等于 `BkPhyFrictionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `91758913411558`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FrictionBatched`

### `BkPhyFrictionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFrictionCached`
- [ ] `ComponentKind` 等于 `BkPhyFrictionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `172270920514783`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FrictionCached`

### `BkPhyFrictionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFrictionStreamed`
- [ ] `ComponentKind` 等于 `BkPhyFrictionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `240662017487211`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FrictionStreamed`

### `BkPhyFrictionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFrictionShared`
- [ ] `ComponentKind` 等于 `BkPhyFrictionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `66311697976073`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FrictionShared`

### `BkPhyFrictionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFrictionDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyFrictionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `212596961370980`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FrictionDeterministic`

### `BkPhyFrictionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFrictionIncremental`
- [ ] `ComponentKind` 等于 `BkPhyFrictionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `277590731778417`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FrictionIncremental`

### `BkPhyFrictionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFrictionVerified`
- [ ] `ComponentKind` 等于 `BkPhyFrictionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `98088734860271`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FrictionVerified`

### `BkPhyRestitutionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRestitutionCompact`
- [ ] `ComponentKind` 等于 `BkPhyRestitutionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `15515840415630`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RestitutionCompact`

### `BkPhyRestitutionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRestitutionFast`
- [ ] `ComponentKind` 等于 `BkPhyRestitutionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `289512390205`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RestitutionFast`

### `BkPhyRestitutionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRestitutionPooled`
- [ ] `ComponentKind` 等于 `BkPhyRestitutionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `270128738497534`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RestitutionPooled`

### `BkPhyRestitutionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRestitutionBatched`
- [ ] `ComponentKind` 等于 `BkPhyRestitutionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `160149483015814`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RestitutionBatched`

### `BkPhyRestitutionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRestitutionCached`
- [ ] `ComponentKind` 等于 `BkPhyRestitutionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `54379315356670`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RestitutionCached`

### `BkPhyRestitutionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRestitutionStreamed`
- [ ] `ComponentKind` 等于 `BkPhyRestitutionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `21594381847074`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RestitutionStreamed`

### `BkPhyRestitutionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRestitutionShared`
- [ ] `ComponentKind` 等于 `BkPhyRestitutionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `200693280473534`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RestitutionShared`

### `BkPhyRestitutionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRestitutionDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyRestitutionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `146815502569031`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RestitutionDeterministic`

### `BkPhyRestitutionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRestitutionIncremental`
- [ ] `ComponentKind` 等于 `BkPhyRestitutionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `217641760352871`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RestitutionIncremental`

### `BkPhyRestitutionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRestitutionVerified`
- [ ] `ComponentKind` 等于 `BkPhyRestitutionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `69132501253017`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RestitutionVerified`

### `BkPhyMassCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMassCompact`
- [ ] `ComponentKind` 等于 `BkPhyMassCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `53435828242381`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MassCompact`

### `BkPhyMassFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMassFast`
- [ ] `ComponentKind` 等于 `BkPhyMassFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `235853104008810`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MassFast`

### `BkPhyMassPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMassPooled`
- [ ] `ComponentKind` 等于 `BkPhyMassPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `107780340306597`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MassPooled`

### `BkPhyMassBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMassBatched`
- [ ] `ComponentKind` 等于 `BkPhyMassBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `87850113626675`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MassBatched`

### `BkPhyMassCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMassCached`
- [ ] `ComponentKind` 等于 `BkPhyMassCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `274658477769518`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MassCached`

### `BkPhyMassStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMassStreamed`
- [ ] `ComponentKind` 等于 `BkPhyMassStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `136325609780860`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MassStreamed`

### `BkPhyMassShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMassShared`
- [ ] `ComponentKind` 等于 `BkPhyMassShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `165064777738322`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MassShared`

### `BkPhyMassDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMassDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyMassDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `140504654132006`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MassDeterministic`

### `BkPhyMassIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMassIncremental`
- [ ] `ComponentKind` 等于 `BkPhyMassIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `171976708659399`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MassIncremental`

### `BkPhyMassVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMassVerified`
- [ ] `ComponentKind` 等于 `BkPhyMassVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `44809912977023`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MassVerified`

### `BkPhyInertiaCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyInertiaCompact`
- [ ] `ComponentKind` 等于 `BkPhyInertiaCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `126138978039273`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `InertiaCompact`

### `BkPhyInertiaFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyInertiaFast`
- [ ] `ComponentKind` 等于 `BkPhyInertiaFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `190854514643348`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `InertiaFast`

### `BkPhyInertiaPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyInertiaPooled`
- [ ] `ComponentKind` 等于 `BkPhyInertiaPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `1915229506831`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `InertiaPooled`

### `BkPhyInertiaBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyInertiaBatched`
- [ ] `ComponentKind` 等于 `BkPhyInertiaBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `221287797476131`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `InertiaBatched`

### `BkPhyInertiaCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyInertiaCached`
- [ ] `ComponentKind` 等于 `BkPhyInertiaCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `217540930343739`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `InertiaCached`

### `BkPhyInertiaStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyInertiaStreamed`
- [ ] `ComponentKind` 等于 `BkPhyInertiaStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `107288735929148`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `InertiaStreamed`

### `BkPhyInertiaShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyInertiaShared`
- [ ] `ComponentKind` 等于 `BkPhyInertiaShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `21591633512808`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `InertiaShared`

### `BkPhyInertiaDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyInertiaDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyInertiaDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `239455951392132`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `InertiaDeterministic`

### `BkPhyInertiaIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyInertiaIncremental`
- [ ] `ComponentKind` 等于 `BkPhyInertiaIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `142392574198551`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `InertiaIncremental`

### `BkPhyInertiaVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyInertiaVerified`
- [ ] `ComponentKind` 等于 `BkPhyInertiaVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `237077103900429`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `InertiaVerified`

### `BkPhyConstraintCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyConstraintCompact`
- [ ] `ComponentKind` 等于 `BkPhyConstraintCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `188603468814638`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ConstraintCompact`

### `BkPhyConstraintFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyConstraintFast`
- [ ] `ComponentKind` 等于 `BkPhyConstraintFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `257965190996756`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ConstraintFast`

### `BkPhyConstraintPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyConstraintPooled`
- [ ] `ComponentKind` 等于 `BkPhyConstraintPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `127940406202412`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ConstraintPooled`

### `BkPhyConstraintBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyConstraintBatched`
- [ ] `ComponentKind` 等于 `BkPhyConstraintBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `217258139235411`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ConstraintBatched`

### `BkPhyConstraintCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyConstraintCached`
- [ ] `ComponentKind` 等于 `BkPhyConstraintCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `113296044370316`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ConstraintCached`

### `BkPhyConstraintStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyConstraintStreamed`
- [ ] `ComponentKind` 等于 `BkPhyConstraintStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `73920524401254`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ConstraintStreamed`

### `BkPhyConstraintShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyConstraintShared`
- [ ] `ComponentKind` 等于 `BkPhyConstraintShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `162695544309268`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ConstraintShared`

### `BkPhyConstraintDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyConstraintDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyConstraintDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `248108542009416`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ConstraintDeterministic`

### `BkPhyConstraintIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyConstraintIncremental`
- [ ] `ComponentKind` 等于 `BkPhyConstraintIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `88427492325550`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ConstraintIncremental`

### `BkPhyConstraintVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyConstraintVerified`
- [ ] `ComponentKind` 等于 `BkPhyConstraintVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `156648954713232`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ConstraintVerified`

### `BkPhyTriggerCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyTriggerCompact`
- [ ] `ComponentKind` 等于 `BkPhyTriggerCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `37117503505862`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `TriggerCompact`

### `BkPhyTriggerFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyTriggerFast`
- [ ] `ComponentKind` 等于 `BkPhyTriggerFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `158505869652058`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `TriggerFast`

### `BkPhyTriggerPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyTriggerPooled`
- [ ] `ComponentKind` 等于 `BkPhyTriggerPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `126104891281943`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `TriggerPooled`

### `BkPhyTriggerBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyTriggerBatched`
- [ ] `ComponentKind` 等于 `BkPhyTriggerBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `236219908438166`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `TriggerBatched`

### `BkPhyTriggerCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyTriggerCached`
- [ ] `ComponentKind` 等于 `BkPhyTriggerCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `48933294586274`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `TriggerCached`

### `BkPhyTriggerStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyTriggerStreamed`
- [ ] `ComponentKind` 等于 `BkPhyTriggerStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `180980951024963`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `TriggerStreamed`

### `BkPhyTriggerShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyTriggerShared`
- [ ] `ComponentKind` 等于 `BkPhyTriggerShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `142995946883404`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `TriggerShared`

### `BkPhyTriggerDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyTriggerDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyTriggerDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `199519068514192`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `TriggerDeterministic`

### `BkPhyTriggerIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyTriggerIncremental`
- [ ] `ComponentKind` 等于 `BkPhyTriggerIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `265517258391754`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `TriggerIncremental`

### `BkPhyTriggerVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyTriggerVerified`
- [ ] `ComponentKind` 等于 `BkPhyTriggerVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `212063935451658`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `TriggerVerified`

### `BkPhyRaycastCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRaycastCompact`
- [ ] `ComponentKind` 等于 `BkPhyRaycastCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `50020884522798`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RaycastCompact`

### `BkPhyRaycastFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRaycastFast`
- [ ] `ComponentKind` 等于 `BkPhyRaycastFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `217203969200143`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RaycastFast`

### `BkPhyRaycastPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRaycastPooled`
- [ ] `ComponentKind` 等于 `BkPhyRaycastPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `277159894060274`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RaycastPooled`

### `BkPhyRaycastBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRaycastBatched`
- [ ] `ComponentKind` 等于 `BkPhyRaycastBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `238200853700623`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RaycastBatched`

### `BkPhyRaycastCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRaycastCached`
- [ ] `ComponentKind` 等于 `BkPhyRaycastCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `140329125898348`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RaycastCached`

### `BkPhyRaycastStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRaycastStreamed`
- [ ] `ComponentKind` 等于 `BkPhyRaycastStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `49758757636256`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RaycastStreamed`

### `BkPhyRaycastShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRaycastShared`
- [ ] `ComponentKind` 等于 `BkPhyRaycastShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `270929191441048`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RaycastShared`

### `BkPhyRaycastDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRaycastDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyRaycastDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `30038578679595`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RaycastDeterministic`

### `BkPhyRaycastIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRaycastIncremental`
- [ ] `ComponentKind` 等于 `BkPhyRaycastIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `106694859401101`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RaycastIncremental`

### `BkPhyRaycastVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyRaycastVerified`
- [ ] `ComponentKind` 等于 `BkPhyRaycastVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `229530321400929`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `RaycastVerified`

### `BkPhyBuoyancyCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBuoyancyCompact`
- [ ] `ComponentKind` 等于 `BkPhyBuoyancyCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `265666944473093`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BuoyancyCompact`

### `BkPhyBuoyancyFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBuoyancyFast`
- [ ] `ComponentKind` 等于 `BkPhyBuoyancyFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `150113319337322`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BuoyancyFast`

### `BkPhyBuoyancyPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBuoyancyPooled`
- [ ] `ComponentKind` 等于 `BkPhyBuoyancyPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `105972413467620`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BuoyancyPooled`

### `BkPhyBuoyancyBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBuoyancyBatched`
- [ ] `ComponentKind` 等于 `BkPhyBuoyancyBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `174267512465912`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BuoyancyBatched`

### `BkPhyBuoyancyCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBuoyancyCached`
- [ ] `ComponentKind` 等于 `BkPhyBuoyancyCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `166823036811423`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BuoyancyCached`

### `BkPhyBuoyancyStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBuoyancyStreamed`
- [ ] `ComponentKind` 等于 `BkPhyBuoyancyStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `276287400700604`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BuoyancyStreamed`

### `BkPhyBuoyancyShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBuoyancyShared`
- [ ] `ComponentKind` 等于 `BkPhyBuoyancyShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `160703210165705`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BuoyancyShared`

### `BkPhyBuoyancyDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBuoyancyDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyBuoyancyDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `22663034348467`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BuoyancyDeterministic`

### `BkPhyBuoyancyIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBuoyancyIncremental`
- [ ] `ComponentKind` 等于 `BkPhyBuoyancyIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `251206692008834`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BuoyancyIncremental`

### `BkPhyBuoyancyVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBuoyancyVerified`
- [ ] `ComponentKind` 等于 `BkPhyBuoyancyVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `159072349712819`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BuoyancyVerified`

### `BkPhySoftBodyCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySoftBodyCompact`
- [ ] `ComponentKind` 等于 `BkPhySoftBodyCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `60870085028326`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SoftBodyCompact`

### `BkPhySoftBodyFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySoftBodyFast`
- [ ] `ComponentKind` 等于 `BkPhySoftBodyFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `48935754656857`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SoftBodyFast`

### `BkPhySoftBodyPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySoftBodyPooled`
- [ ] `ComponentKind` 等于 `BkPhySoftBodyPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `267976287958940`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SoftBodyPooled`

### `BkPhySoftBodyBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySoftBodyBatched`
- [ ] `ComponentKind` 等于 `BkPhySoftBodyBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `211003935716447`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SoftBodyBatched`

### `BkPhySoftBodyCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySoftBodyCached`
- [ ] `ComponentKind` 等于 `BkPhySoftBodyCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `5293628752827`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SoftBodyCached`

### `BkPhySoftBodyStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySoftBodyStreamed`
- [ ] `ComponentKind` 等于 `BkPhySoftBodyStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `156379811099659`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SoftBodyStreamed`

### `BkPhySoftBodyShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySoftBodyShared`
- [ ] `ComponentKind` 等于 `BkPhySoftBodyShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `21040908502990`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SoftBodyShared`

### `BkPhySoftBodyDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySoftBodyDeterministic`
- [ ] `ComponentKind` 等于 `BkPhySoftBodyDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `23667135810490`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SoftBodyDeterministic`

### `BkPhySoftBodyIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySoftBodyIncremental`
- [ ] `ComponentKind` 等于 `BkPhySoftBodyIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `211692019691967`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SoftBodyIncremental`

### `BkPhySoftBodyVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySoftBodyVerified`
- [ ] `ComponentKind` 等于 `BkPhySoftBodyVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `93602545475394`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SoftBodyVerified`

### `BkPhyClothCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyClothCompact`
- [ ] `ComponentKind` 等于 `BkPhyClothCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `244348803298447`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ClothCompact`

### `BkPhyClothFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyClothFast`
- [ ] `ComponentKind` 等于 `BkPhyClothFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `111118398973490`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ClothFast`

### `BkPhyClothPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyClothPooled`
- [ ] `ComponentKind` 等于 `BkPhyClothPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `76766540433034`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ClothPooled`

### `BkPhyClothBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyClothBatched`
- [ ] `ComponentKind` 等于 `BkPhyClothBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `73306275494552`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ClothBatched`

### `BkPhyClothCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyClothCached`
- [ ] `ComponentKind` 等于 `BkPhyClothCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `159434029507783`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ClothCached`

### `BkPhyClothStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyClothStreamed`
- [ ] `ComponentKind` 等于 `BkPhyClothStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `78131442808918`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ClothStreamed`

### `BkPhyClothShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyClothShared`
- [ ] `ComponentKind` 等于 `BkPhyClothShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `113038610269844`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ClothShared`

### `BkPhyClothDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyClothDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyClothDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `142420941030643`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ClothDeterministic`

### `BkPhyClothIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyClothIncremental`
- [ ] `ComponentKind` 等于 `BkPhyClothIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `176411458338962`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ClothIncremental`

### `BkPhyClothVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyClothVerified`
- [ ] `ComponentKind` 等于 `BkPhyClothVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `24953811263380`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ClothVerified`

### `BkPhyFluidCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFluidCompact`
- [ ] `ComponentKind` 等于 `BkPhyFluidCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `8880271055733`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FluidCompact`

### `BkPhyFluidFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFluidFast`
- [ ] `ComponentKind` 等于 `BkPhyFluidFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `173311622638995`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FluidFast`

### `BkPhyFluidPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFluidPooled`
- [ ] `ComponentKind` 等于 `BkPhyFluidPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `75031772817153`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FluidPooled`

### `BkPhyFluidBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFluidBatched`
- [ ] `ComponentKind` 等于 `BkPhyFluidBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `21744278599389`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FluidBatched`

### `BkPhyFluidCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFluidCached`
- [ ] `ComponentKind` 等于 `BkPhyFluidCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `27784748243955`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FluidCached`

### `BkPhyFluidStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFluidStreamed`
- [ ] `ComponentKind` 等于 `BkPhyFluidStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `227346501043816`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FluidStreamed`

### `BkPhyFluidShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFluidShared`
- [ ] `ComponentKind` 等于 `BkPhyFluidShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `271670833706926`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FluidShared`

### `BkPhyFluidDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFluidDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyFluidDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `188310640736120`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FluidDeterministic`

### `BkPhyFluidIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFluidIncremental`
- [ ] `ComponentKind` 等于 `BkPhyFluidIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `78785425908261`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FluidIncremental`

### `BkPhyFluidVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyFluidVerified`
- [ ] `ComponentKind` 等于 `BkPhyFluidVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `179769879089260`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `FluidVerified`

### `BkPhyContactCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyContactCompact`
- [ ] `ComponentKind` 等于 `BkPhyContactCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `240376963498291`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ContactCompact`

### `BkPhyContactFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyContactFast`
- [ ] `ComponentKind` 等于 `BkPhyContactFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `189117342943246`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ContactFast`

### `BkPhyContactPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyContactPooled`
- [ ] `ComponentKind` 等于 `BkPhyContactPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `227044558045504`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ContactPooled`

### `BkPhyContactBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyContactBatched`
- [ ] `ComponentKind` 等于 `BkPhyContactBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `169692577168215`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ContactBatched`

### `BkPhyContactCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyContactCached`
- [ ] `ComponentKind` 等于 `BkPhyContactCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `3151496946925`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ContactCached`

### `BkPhyContactStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyContactStreamed`
- [ ] `ComponentKind` 等于 `BkPhyContactStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `105253226693063`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ContactStreamed`

### `BkPhyContactShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyContactShared`
- [ ] `ComponentKind` 等于 `BkPhyContactShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `178699792804602`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ContactShared`

### `BkPhyContactDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyContactDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyContactDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `174195165632618`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ContactDeterministic`

### `BkPhyContactIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyContactIncremental`
- [ ] `ComponentKind` 等于 `BkPhyContactIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `160887745742372`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ContactIncremental`

### `BkPhyContactVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyContactVerified`
- [ ] `ComponentKind` 等于 `BkPhyContactVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `186391880179467`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `ContactVerified`

### `BkPhySolverCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySolverCompact`
- [ ] `ComponentKind` 等于 `BkPhySolverCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `71484592899161`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SolverCompact`

### `BkPhySolverFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySolverFast`
- [ ] `ComponentKind` 等于 `BkPhySolverFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `5359863805867`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SolverFast`

### `BkPhySolverPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySolverPooled`
- [ ] `ComponentKind` 等于 `BkPhySolverPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `80189821664939`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SolverPooled`

### `BkPhySolverBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySolverBatched`
- [ ] `ComponentKind` 等于 `BkPhySolverBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `175541691412118`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SolverBatched`

### `BkPhySolverCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySolverCached`
- [ ] `ComponentKind` 等于 `BkPhySolverCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `28782279257929`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SolverCached`

### `BkPhySolverStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySolverStreamed`
- [ ] `ComponentKind` 等于 `BkPhySolverStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `7796272352482`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SolverStreamed`

### `BkPhySolverShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySolverShared`
- [ ] `ComponentKind` 等于 `BkPhySolverShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `17279653128749`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SolverShared`

### `BkPhySolverDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySolverDeterministic`
- [ ] `ComponentKind` 等于 `BkPhySolverDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `9038567867359`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SolverDeterministic`

### `BkPhySolverIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySolverIncremental`
- [ ] `ComponentKind` 等于 `BkPhySolverIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `221450768428502`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SolverIncremental`

### `BkPhySolverVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhySolverVerified`
- [ ] `ComponentKind` 等于 `BkPhySolverVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `153500570644914`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `SolverVerified`

### `BkPhyBroadphaseCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBroadphaseCompact`
- [ ] `ComponentKind` 等于 `BkPhyBroadphaseCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `125715793560241`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BroadphaseCompact`

### `BkPhyBroadphaseFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBroadphaseFast`
- [ ] `ComponentKind` 等于 `BkPhyBroadphaseFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `105585220784562`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BroadphaseFast`

### `BkPhyBroadphasePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBroadphasePooled`
- [ ] `ComponentKind` 等于 `BkPhyBroadphasePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `236502719243260`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BroadphasePooled`

### `BkPhyBroadphaseBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBroadphaseBatched`
- [ ] `ComponentKind` 等于 `BkPhyBroadphaseBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `265529898298547`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BroadphaseBatched`

### `BkPhyBroadphaseCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBroadphaseCached`
- [ ] `ComponentKind` 等于 `BkPhyBroadphaseCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `145764117906730`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BroadphaseCached`

### `BkPhyBroadphaseStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBroadphaseStreamed`
- [ ] `ComponentKind` 等于 `BkPhyBroadphaseStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `1503728970998`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BroadphaseStreamed`

### `BkPhyBroadphaseShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBroadphaseShared`
- [ ] `ComponentKind` 等于 `BkPhyBroadphaseShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `23815044087396`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BroadphaseShared`

### `BkPhyBroadphaseDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBroadphaseDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyBroadphaseDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `211534021474431`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BroadphaseDeterministic`

### `BkPhyBroadphaseIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBroadphaseIncremental`
- [ ] `ComponentKind` 等于 `BkPhyBroadphaseIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `137530509763350`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BroadphaseIncremental`

### `BkPhyBroadphaseVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyBroadphaseVerified`
- [ ] `ComponentKind` 等于 `BkPhyBroadphaseVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `58895950690852`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `BroadphaseVerified`

### `BkPhyMotorCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMotorCompact`
- [ ] `ComponentKind` 等于 `BkPhyMotorCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `33179900531955`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MotorCompact`

### `BkPhyMotorFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMotorFast`
- [ ] `ComponentKind` 等于 `BkPhyMotorFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `212340167101722`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MotorFast`

### `BkPhyMotorPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMotorPooled`
- [ ] `ComponentKind` 等于 `BkPhyMotorPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `83/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `126345236760281`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 83
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MotorPooled`

### `BkPhyMotorBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMotorBatched`
- [ ] `ComponentKind` 等于 `BkPhyMotorBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `278385074539095`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MotorBatched`

### `BkPhyMotorCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMotorCached`
- [ ] `ComponentKind` 等于 `BkPhyMotorCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Restitution` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `127344926232797`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MotorCached`

### `BkPhyMotorStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMotorStreamed`
- [ ] `ComponentKind` 等于 `BkPhyMotorStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `94/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Mass` 的默认值为 `1f`，校验范围 0.001f .. 1e6f
- [ ] 序列化键 `Iterations` 的默认值为 `8`，校验范围 1 .. 256
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `185318376264264`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 94
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MotorStreamed`

### `BkPhyMotorShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMotorShared`
- [ ] `ComponentKind` 等于 `BkPhyMotorShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `54/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `71529607274080`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 54
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MotorShared`

### `BkPhyMotorDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMotorDeterministic`
- [ ] `ComponentKind` 等于 `BkPhyMotorDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Friction` 的默认值为 `0.5f`，校验范围 0f .. 2f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `276302815686928`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MotorDeterministic`

### `BkPhyMotorIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMotorIncremental`
- [ ] `ComponentKind` 等于 `BkPhyMotorIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `76/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Damping` 的默认值为 `0.1f`，校验范围 0f .. 1f
- [ ] 序列化键 `Substeps` 的默认值为 `2`，校验范围 1 .. 64
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `169840627277361`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 76
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MotorIncremental`

### `BkPhyMotorVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/PhysicsBricks*.cs`，类型 `YamaEngine.Bricks.Physics.BkPhyMotorVerified`
- [ ] `ComponentKind` 等于 `BkPhyMotorVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `125/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Stiffness` 的默认值为 `100f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Threshold` 的默认值为 `0.01f`，校验范围 0f .. 100f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `254027705158189`
- [ ] `docs/brick-kit/budget/Physics.md` 中登记 ticks 为 125
- [ ] `docs/brick-kit/recipes/Physics.md` 中存在场景 `MotorVerified`

