# 回归核对清单 · Vfx

> 200 个组件的断言映射：每条都能在 `YamaEngine.Tests/BrickKitTests.cs` 或目录中找到对应项。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

### `BkVfxEmitterCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxEmitterCompact`
- [ ] `ComponentKind` 等于 `BkVfxEmitterCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `29121423665686`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `EmitterCompact`

### `BkVfxEmitterFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxEmitterFast`
- [ ] `ComponentKind` 等于 `BkVfxEmitterFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `180263269363799`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `EmitterFast`

### `BkVfxEmitterPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxEmitterPooled`
- [ ] `ComponentKind` 等于 `BkVfxEmitterPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `165406319135754`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `EmitterPooled`

### `BkVfxEmitterBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxEmitterBatched`
- [ ] `ComponentKind` 等于 `BkVfxEmitterBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `265467295020847`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `EmitterBatched`

### `BkVfxEmitterCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxEmitterCached`
- [ ] `ComponentKind` 等于 `BkVfxEmitterCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `135936794381244`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `EmitterCached`

### `BkVfxEmitterStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxEmitterStreamed`
- [ ] `ComponentKind` 等于 `BkVfxEmitterStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `248673606143376`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `EmitterStreamed`

### `BkVfxEmitterShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxEmitterShared`
- [ ] `ComponentKind` 等于 `BkVfxEmitterShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `184805011979026`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `EmitterShared`

### `BkVfxEmitterDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxEmitterDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxEmitterDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `57074629313501`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `EmitterDeterministic`

### `BkVfxEmitterIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxEmitterIncremental`
- [ ] `ComponentKind` 等于 `BkVfxEmitterIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `164084947813370`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `EmitterIncremental`

### `BkVfxEmitterVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxEmitterVerified`
- [ ] `ComponentKind` 等于 `BkVfxEmitterVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `103776088580512`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `EmitterVerified`

### `BkVfxParticleCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxParticleCompact`
- [ ] `ComponentKind` 等于 `BkVfxParticleCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `154354199692137`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ParticleCompact`

### `BkVfxParticleFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxParticleFast`
- [ ] `ComponentKind` 等于 `BkVfxParticleFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `255650306798794`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ParticleFast`

### `BkVfxParticlePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxParticlePooled`
- [ ] `ComponentKind` 等于 `BkVfxParticlePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `56696008125508`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ParticlePooled`

### `BkVfxParticleBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxParticleBatched`
- [ ] `ComponentKind` 等于 `BkVfxParticleBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `13928741447204`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ParticleBatched`

### `BkVfxParticleCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxParticleCached`
- [ ] `ComponentKind` 等于 `BkVfxParticleCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `147205615456990`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ParticleCached`

### `BkVfxParticleStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxParticleStreamed`
- [ ] `ComponentKind` 等于 `BkVfxParticleStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `81689131524772`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ParticleStreamed`

### `BkVfxParticleShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxParticleShared`
- [ ] `ComponentKind` 等于 `BkVfxParticleShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `91225751278751`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ParticleShared`

### `BkVfxParticleDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxParticleDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxParticleDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `218061528207181`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ParticleDeterministic`

### `BkVfxParticleIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxParticleIncremental`
- [ ] `ComponentKind` 等于 `BkVfxParticleIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `69044523618915`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ParticleIncremental`

### `BkVfxParticleVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxParticleVerified`
- [ ] `ComponentKind` 等于 `BkVfxParticleVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `65682829208646`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ParticleVerified`

### `BkVfxBurstCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxBurstCompact`
- [ ] `ComponentKind` 等于 `BkVfxBurstCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `17387322940712`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `BurstCompact`

### `BkVfxBurstFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxBurstFast`
- [ ] `ComponentKind` 等于 `BkVfxBurstFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `272579689337175`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `BurstFast`

### `BkVfxBurstPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxBurstPooled`
- [ ] `ComponentKind` 等于 `BkVfxBurstPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `262259996922369`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `BurstPooled`

### `BkVfxBurstBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxBurstBatched`
- [ ] `ComponentKind` 等于 `BkVfxBurstBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `272889561170825`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `BurstBatched`

### `BkVfxBurstCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxBurstCached`
- [ ] `ComponentKind` 等于 `BkVfxBurstCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `224851999870725`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `BurstCached`

### `BkVfxBurstStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxBurstStreamed`
- [ ] `ComponentKind` 等于 `BkVfxBurstStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `39623512334049`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `BurstStreamed`

### `BkVfxBurstShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxBurstShared`
- [ ] `ComponentKind` 等于 `BkVfxBurstShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `176919434999850`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `BurstShared`

### `BkVfxBurstDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxBurstDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxBurstDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `49886677036994`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `BurstDeterministic`

### `BkVfxBurstIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxBurstIncremental`
- [ ] `ComponentKind` 等于 `BkVfxBurstIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `173217438566795`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `BurstIncremental`

### `BkVfxBurstVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxBurstVerified`
- [ ] `ComponentKind` 等于 `BkVfxBurstVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `70159729147207`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `BurstVerified`

### `BkVfxAttractorCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxAttractorCompact`
- [ ] `ComponentKind` 等于 `BkVfxAttractorCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `11090548955028`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `AttractorCompact`

### `BkVfxAttractorFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxAttractorFast`
- [ ] `ComponentKind` 等于 `BkVfxAttractorFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `17525747930344`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `AttractorFast`

### `BkVfxAttractorPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxAttractorPooled`
- [ ] `ComponentKind` 等于 `BkVfxAttractorPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `121123930730652`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `AttractorPooled`

### `BkVfxAttractorBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxAttractorBatched`
- [ ] `ComponentKind` 等于 `BkVfxAttractorBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `48290720411632`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `AttractorBatched`

### `BkVfxAttractorCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxAttractorCached`
- [ ] `ComponentKind` 等于 `BkVfxAttractorCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `87891024552065`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `AttractorCached`

### `BkVfxAttractorStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxAttractorStreamed`
- [ ] `ComponentKind` 等于 `BkVfxAttractorStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `234117525053590`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `AttractorStreamed`

### `BkVfxAttractorShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxAttractorShared`
- [ ] `ComponentKind` 等于 `BkVfxAttractorShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `142163742701210`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `AttractorShared`

### `BkVfxAttractorDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxAttractorDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxAttractorDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `267803235266670`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `AttractorDeterministic`

### `BkVfxAttractorIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxAttractorIncremental`
- [ ] `ComponentKind` 等于 `BkVfxAttractorIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `124703455728985`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `AttractorIncremental`

### `BkVfxAttractorVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxAttractorVerified`
- [ ] `ComponentKind` 等于 `BkVfxAttractorVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `17684411644386`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `AttractorVerified`

### `BkVfxNoiseCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxNoiseCompact`
- [ ] `ComponentKind` 等于 `BkVfxNoiseCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `13476999022003`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `NoiseCompact`

### `BkVfxNoiseFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxNoiseFast`
- [ ] `ComponentKind` 等于 `BkVfxNoiseFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `240423281220528`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `NoiseFast`

### `BkVfxNoisePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxNoisePooled`
- [ ] `ComponentKind` 等于 `BkVfxNoisePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `137131095944923`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `NoisePooled`

### `BkVfxNoiseBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxNoiseBatched`
- [ ] `ComponentKind` 等于 `BkVfxNoiseBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `9003555645388`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `NoiseBatched`

### `BkVfxNoiseCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxNoiseCached`
- [ ] `ComponentKind` 等于 `BkVfxNoiseCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `132256823057219`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `NoiseCached`

### `BkVfxNoiseStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxNoiseStreamed`
- [ ] `ComponentKind` 等于 `BkVfxNoiseStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `103290790352343`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `NoiseStreamed`

### `BkVfxNoiseShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxNoiseShared`
- [ ] `ComponentKind` 等于 `BkVfxNoiseShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `119137655985619`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `NoiseShared`

### `BkVfxNoiseDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxNoiseDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxNoiseDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `240836088468885`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `NoiseDeterministic`

### `BkVfxNoiseIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxNoiseIncremental`
- [ ] `ComponentKind` 等于 `BkVfxNoiseIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `16698855917787`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `NoiseIncremental`

### `BkVfxNoiseVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxNoiseVerified`
- [ ] `ComponentKind` 等于 `BkVfxNoiseVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `271004662106135`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `NoiseVerified`

### `BkVfxForceCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxForceCompact`
- [ ] `ComponentKind` 等于 `BkVfxForceCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `86822181740000`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ForceCompact`

### `BkVfxForceFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxForceFast`
- [ ] `ComponentKind` 等于 `BkVfxForceFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `6283079941411`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ForceFast`

### `BkVfxForcePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxForcePooled`
- [ ] `ComponentKind` 等于 `BkVfxForcePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `275986949683211`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ForcePooled`

### `BkVfxForceBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxForceBatched`
- [ ] `ComponentKind` 等于 `BkVfxForceBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `69568087855193`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ForceBatched`

### `BkVfxForceCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxForceCached`
- [ ] `ComponentKind` 等于 `BkVfxForceCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `255134062102340`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ForceCached`

### `BkVfxForceStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxForceStreamed`
- [ ] `ComponentKind` 等于 `BkVfxForceStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `84685676891839`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ForceStreamed`

### `BkVfxForceShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxForceShared`
- [ ] `ComponentKind` 等于 `BkVfxForceShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `50681773271301`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ForceShared`

### `BkVfxForceDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxForceDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxForceDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `109045119599589`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ForceDeterministic`

### `BkVfxForceIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxForceIncremental`
- [ ] `ComponentKind` 等于 `BkVfxForceIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `109082658921047`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ForceIncremental`

### `BkVfxForceVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxForceVerified`
- [ ] `ComponentKind` 等于 `BkVfxForceVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `63685794434194`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ForceVerified`

### `BkVfxribbonCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxribbonCompact`
- [ ] `ComponentKind` 等于 `BkVfxribbonCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `88771915440102`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ribbonCompact`

### `BkVfxribbonFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxribbonFast`
- [ ] `ComponentKind` 等于 `BkVfxribbonFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `169254653583634`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ribbonFast`

### `BkVfxribbonPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxribbonPooled`
- [ ] `ComponentKind` 等于 `BkVfxribbonPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `2627615595256`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ribbonPooled`

### `BkVfxribbonBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxribbonBatched`
- [ ] `ComponentKind` 等于 `BkVfxribbonBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `270646829241620`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ribbonBatched`

### `BkVfxribbonCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxribbonCached`
- [ ] `ComponentKind` 等于 `BkVfxribbonCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `96144233210983`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ribbonCached`

### `BkVfxribbonStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxribbonStreamed`
- [ ] `ComponentKind` 等于 `BkVfxribbonStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `159443776862762`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ribbonStreamed`

### `BkVfxribbonShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxribbonShared`
- [ ] `ComponentKind` 等于 `BkVfxribbonShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `278740483585319`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ribbonShared`

### `BkVfxribbonDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxribbonDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxribbonDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `228638974459869`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ribbonDeterministic`

### `BkVfxribbonIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxribbonIncremental`
- [ ] `ComponentKind` 等于 `BkVfxribbonIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `57725727146602`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ribbonIncremental`

### `BkVfxribbonVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxribbonVerified`
- [ ] `ComponentKind` 等于 `BkVfxribbonVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `131735151933421`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ribbonVerified`

### `BkVfxRibbonCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxRibbonCompact`
- [ ] `ComponentKind` 等于 `BkVfxRibbonCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `122991317553549`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `RibbonCompact`

### `BkVfxRibbonFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxRibbonFast`
- [ ] `ComponentKind` 等于 `BkVfxRibbonFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `41000941367443`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `RibbonFast`

### `BkVfxRibbonPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxRibbonPooled`
- [ ] `ComponentKind` 等于 `BkVfxRibbonPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `80729934843180`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `RibbonPooled`

### `BkVfxRibbonBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxRibbonBatched`
- [ ] `ComponentKind` 等于 `BkVfxRibbonBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `63044288964920`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `RibbonBatched`

### `BkVfxRibbonCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxRibbonCached`
- [ ] `ComponentKind` 等于 `BkVfxRibbonCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `186871456411456`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `RibbonCached`

### `BkVfxRibbonStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxRibbonStreamed`
- [ ] `ComponentKind` 等于 `BkVfxRibbonStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `94518753495995`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `RibbonStreamed`

### `BkVfxRibbonShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxRibbonShared`
- [ ] `ComponentKind` 等于 `BkVfxRibbonShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `219541277837622`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `RibbonShared`

### `BkVfxRibbonDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxRibbonDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxRibbonDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `90480197920697`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `RibbonDeterministic`

### `BkVfxRibbonIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxRibbonIncremental`
- [ ] `ComponentKind` 等于 `BkVfxRibbonIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `100591710263168`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `RibbonIncremental`

### `BkVfxRibbonVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxRibbonVerified`
- [ ] `ComponentKind` 等于 `BkVfxRibbonVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `41704250036778`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `RibbonVerified`

### `BkVfxTrailCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxTrailCompact`
- [ ] `ComponentKind` 等于 `BkVfxTrailCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `71549166777055`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `TrailCompact`

### `BkVfxTrailFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxTrailFast`
- [ ] `ComponentKind` 等于 `BkVfxTrailFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `77519914135867`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `TrailFast`

### `BkVfxTrailPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxTrailPooled`
- [ ] `ComponentKind` 等于 `BkVfxTrailPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `162411226023380`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `TrailPooled`

### `BkVfxTrailBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxTrailBatched`
- [ ] `ComponentKind` 等于 `BkVfxTrailBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `221152605990610`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `TrailBatched`

### `BkVfxTrailCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxTrailCached`
- [ ] `ComponentKind` 等于 `BkVfxTrailCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `192259402374977`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `TrailCached`

### `BkVfxTrailStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxTrailStreamed`
- [ ] `ComponentKind` 等于 `BkVfxTrailStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `25745225626815`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `TrailStreamed`

### `BkVfxTrailShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxTrailShared`
- [ ] `ComponentKind` 等于 `BkVfxTrailShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `237319117077086`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `TrailShared`

### `BkVfxTrailDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxTrailDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxTrailDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `135119308049295`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `TrailDeterministic`

### `BkVfxTrailIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxTrailIncremental`
- [ ] `ComponentKind` 等于 `BkVfxTrailIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `159270568747338`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `TrailIncremental`

### `BkVfxTrailVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxTrailVerified`
- [ ] `ComponentKind` 等于 `BkVfxTrailVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `18038874154817`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `TrailVerified`

### `BkVfxGlowCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxGlowCompact`
- [ ] `ComponentKind` 等于 `BkVfxGlowCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `228469248653421`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `GlowCompact`

### `BkVfxGlowFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxGlowFast`
- [ ] `ComponentKind` 等于 `BkVfxGlowFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `85349272946103`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `GlowFast`

### `BkVfxGlowPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxGlowPooled`
- [ ] `ComponentKind` 等于 `BkVfxGlowPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `39883055201364`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `GlowPooled`

### `BkVfxGlowBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxGlowBatched`
- [ ] `ComponentKind` 等于 `BkVfxGlowBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `276033751671695`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `GlowBatched`

### `BkVfxGlowCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxGlowCached`
- [ ] `ComponentKind` 等于 `BkVfxGlowCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `177596152194549`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `GlowCached`

### `BkVfxGlowStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxGlowStreamed`
- [ ] `ComponentKind` 等于 `BkVfxGlowStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `58483747701867`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `GlowStreamed`

### `BkVfxGlowShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxGlowShared`
- [ ] `ComponentKind` 等于 `BkVfxGlowShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `68363881695525`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `GlowShared`

### `BkVfxGlowDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxGlowDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxGlowDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `230709701291011`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `GlowDeterministic`

### `BkVfxGlowIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxGlowIncremental`
- [ ] `ComponentKind` 等于 `BkVfxGlowIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `245249881322779`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `GlowIncremental`

### `BkVfxGlowVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxGlowVerified`
- [ ] `ComponentKind` 等于 `BkVfxGlowVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `217814891895295`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `GlowVerified`

### `BkVfxShockwaveCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxShockwaveCompact`
- [ ] `ComponentKind` 等于 `BkVfxShockwaveCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `167055450190571`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ShockwaveCompact`

### `BkVfxShockwaveFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxShockwaveFast`
- [ ] `ComponentKind` 等于 `BkVfxShockwaveFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `147785074356172`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ShockwaveFast`

### `BkVfxShockwavePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxShockwavePooled`
- [ ] `ComponentKind` 等于 `BkVfxShockwavePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `151283991493372`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ShockwavePooled`

### `BkVfxShockwaveBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxShockwaveBatched`
- [ ] `ComponentKind` 等于 `BkVfxShockwaveBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `219967715284427`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ShockwaveBatched`

### `BkVfxShockwaveCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxShockwaveCached`
- [ ] `ComponentKind` 等于 `BkVfxShockwaveCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `126762479794136`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ShockwaveCached`

### `BkVfxShockwaveStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxShockwaveStreamed`
- [ ] `ComponentKind` 等于 `BkVfxShockwaveStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `173131994860948`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ShockwaveStreamed`

### `BkVfxShockwaveShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxShockwaveShared`
- [ ] `ComponentKind` 等于 `BkVfxShockwaveShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `6006442847518`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ShockwaveShared`

### `BkVfxShockwaveDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxShockwaveDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxShockwaveDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `27894619765488`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ShockwaveDeterministic`

### `BkVfxShockwaveIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxShockwaveIncremental`
- [ ] `ComponentKind` 等于 `BkVfxShockwaveIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `255656944087097`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ShockwaveIncremental`

### `BkVfxShockwaveVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxShockwaveVerified`
- [ ] `ComponentKind` 等于 `BkVfxShockwaveVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `95004803761026`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `ShockwaveVerified`

### `BkVfxDebrisCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDebrisCompact`
- [ ] `ComponentKind` 等于 `BkVfxDebrisCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `192522619910750`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DebrisCompact`

### `BkVfxDebrisFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDebrisFast`
- [ ] `ComponentKind` 等于 `BkVfxDebrisFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `63342561045004`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DebrisFast`

### `BkVfxDebrisPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDebrisPooled`
- [ ] `ComponentKind` 等于 `BkVfxDebrisPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `245413341432893`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DebrisPooled`

### `BkVfxDebrisBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDebrisBatched`
- [ ] `ComponentKind` 等于 `BkVfxDebrisBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `83895935815770`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DebrisBatched`

### `BkVfxDebrisCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDebrisCached`
- [ ] `ComponentKind` 等于 `BkVfxDebrisCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `41819585592134`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DebrisCached`

### `BkVfxDebrisStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDebrisStreamed`
- [ ] `ComponentKind` 等于 `BkVfxDebrisStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `259587331541142`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DebrisStreamed`

### `BkVfxDebrisShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDebrisShared`
- [ ] `ComponentKind` 等于 `BkVfxDebrisShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `139888797333110`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DebrisShared`

### `BkVfxDebrisDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDebrisDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxDebrisDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `240888387980484`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DebrisDeterministic`

### `BkVfxDebrisIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDebrisIncremental`
- [ ] `ComponentKind` 等于 `BkVfxDebrisIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `257518131237549`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DebrisIncremental`

### `BkVfxDebrisVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDebrisVerified`
- [ ] `ComponentKind` 等于 `BkVfxDebrisVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `149171027335161`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DebrisVerified`

### `BkVfxSplashCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSplashCompact`
- [ ] `ComponentKind` 等于 `BkVfxSplashCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `172765291652734`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SplashCompact`

### `BkVfxSplashFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSplashFast`
- [ ] `ComponentKind` 等于 `BkVfxSplashFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `149609544147277`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SplashFast`

### `BkVfxSplashPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSplashPooled`
- [ ] `ComponentKind` 等于 `BkVfxSplashPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `224381088270873`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SplashPooled`

### `BkVfxSplashBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSplashBatched`
- [ ] `ComponentKind` 等于 `BkVfxSplashBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `210933871157827`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SplashBatched`

### `BkVfxSplashCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSplashCached`
- [ ] `ComponentKind` 等于 `BkVfxSplashCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `165381051904306`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SplashCached`

### `BkVfxSplashStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSplashStreamed`
- [ ] `ComponentKind` 等于 `BkVfxSplashStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `157549574808609`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SplashStreamed`

### `BkVfxSplashShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSplashShared`
- [ ] `ComponentKind` 等于 `BkVfxSplashShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `241524444880366`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SplashShared`

### `BkVfxSplashDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSplashDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxSplashDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `22489082519687`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SplashDeterministic`

### `BkVfxSplashIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSplashIncremental`
- [ ] `ComponentKind` 等于 `BkVfxSplashIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `64977497080196`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SplashIncremental`

### `BkVfxSplashVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSplashVerified`
- [ ] `ComponentKind` 等于 `BkVfxSplashVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `18765029901628`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SplashVerified`

### `BkVfxSmokeCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSmokeCompact`
- [ ] `ComponentKind` 等于 `BkVfxSmokeCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `144239703584920`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SmokeCompact`

### `BkVfxSmokeFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSmokeFast`
- [ ] `ComponentKind` 等于 `BkVfxSmokeFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `667872206015`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SmokeFast`

### `BkVfxSmokePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSmokePooled`
- [ ] `ComponentKind` 等于 `BkVfxSmokePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `148543630082642`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SmokePooled`

### `BkVfxSmokeBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSmokeBatched`
- [ ] `ComponentKind` 等于 `BkVfxSmokeBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `26205442865027`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SmokeBatched`

### `BkVfxSmokeCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSmokeCached`
- [ ] `ComponentKind` 等于 `BkVfxSmokeCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `139726675566067`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SmokeCached`

### `BkVfxSmokeStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSmokeStreamed`
- [ ] `ComponentKind` 等于 `BkVfxSmokeStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `225855438270175`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SmokeStreamed`

### `BkVfxSmokeShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSmokeShared`
- [ ] `ComponentKind` 等于 `BkVfxSmokeShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `22548192188883`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SmokeShared`

### `BkVfxSmokeDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSmokeDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxSmokeDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `158004087791289`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SmokeDeterministic`

### `BkVfxSmokeIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSmokeIncremental`
- [ ] `ComponentKind` 等于 `BkVfxSmokeIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `273685334711733`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SmokeIncremental`

### `BkVfxSmokeVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSmokeVerified`
- [ ] `ComponentKind` 等于 `BkVfxSmokeVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `114333621050909`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SmokeVerified`

### `BkVfxSparkCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSparkCompact`
- [ ] `ComponentKind` 等于 `BkVfxSparkCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `15820841459486`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SparkCompact`

### `BkVfxSparkFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSparkFast`
- [ ] `ComponentKind` 等于 `BkVfxSparkFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `125959093779225`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SparkFast`

### `BkVfxSparkPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSparkPooled`
- [ ] `ComponentKind` 等于 `BkVfxSparkPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `246409259267313`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SparkPooled`

### `BkVfxSparkBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSparkBatched`
- [ ] `ComponentKind` 等于 `BkVfxSparkBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `27806598682080`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SparkBatched`

### `BkVfxSparkCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSparkCached`
- [ ] `ComponentKind` 等于 `BkVfxSparkCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `244617876166081`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SparkCached`

### `BkVfxSparkStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSparkStreamed`
- [ ] `ComponentKind` 等于 `BkVfxSparkStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `150204342381430`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SparkStreamed`

### `BkVfxSparkShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSparkShared`
- [ ] `ComponentKind` 等于 `BkVfxSparkShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `209800610349069`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SparkShared`

### `BkVfxSparkDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSparkDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxSparkDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `42426177654854`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SparkDeterministic`

### `BkVfxSparkIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSparkIncremental`
- [ ] `ComponentKind` 等于 `BkVfxSparkIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `75701866614451`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SparkIncremental`

### `BkVfxSparkVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxSparkVerified`
- [ ] `ComponentKind` 等于 `BkVfxSparkVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `62865280151924`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `SparkVerified`

### `BkVfxDissolveCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDissolveCompact`
- [ ] `ComponentKind` 等于 `BkVfxDissolveCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `253499020130634`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DissolveCompact`

### `BkVfxDissolveFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDissolveFast`
- [ ] `ComponentKind` 等于 `BkVfxDissolveFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `209996276444143`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DissolveFast`

### `BkVfxDissolvePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDissolvePooled`
- [ ] `ComponentKind` 等于 `BkVfxDissolvePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `77616781545256`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DissolvePooled`

### `BkVfxDissolveBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDissolveBatched`
- [ ] `ComponentKind` 等于 `BkVfxDissolveBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `149338101051485`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DissolveBatched`

### `BkVfxDissolveCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDissolveCached`
- [ ] `ComponentKind` 等于 `BkVfxDissolveCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `244974795413999`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DissolveCached`

### `BkVfxDissolveStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDissolveStreamed`
- [ ] `ComponentKind` 等于 `BkVfxDissolveStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `133130946566262`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DissolveStreamed`

### `BkVfxDissolveShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDissolveShared`
- [ ] `ComponentKind` 等于 `BkVfxDissolveShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `213387059839993`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DissolveShared`

### `BkVfxDissolveDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDissolveDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxDissolveDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `257736620652660`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DissolveDeterministic`

### `BkVfxDissolveIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDissolveIncremental`
- [ ] `ComponentKind` 等于 `BkVfxDissolveIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `253413622666256`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DissolveIncremental`

### `BkVfxDissolveVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDissolveVerified`
- [ ] `ComponentKind` 等于 `BkVfxDissolveVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `93774735516777`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DissolveVerified`

### `BkVfxDistortionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDistortionCompact`
- [ ] `ComponentKind` 等于 `BkVfxDistortionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `157216085370415`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DistortionCompact`

### `BkVfxDistortionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDistortionFast`
- [ ] `ComponentKind` 等于 `BkVfxDistortionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `59723165697729`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DistortionFast`

### `BkVfxDistortionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDistortionPooled`
- [ ] `ComponentKind` 等于 `BkVfxDistortionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `248672355330851`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DistortionPooled`

### `BkVfxDistortionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDistortionBatched`
- [ ] `ComponentKind` 等于 `BkVfxDistortionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `200842137213071`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DistortionBatched`

### `BkVfxDistortionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDistortionCached`
- [ ] `ComponentKind` 等于 `BkVfxDistortionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `206006351885754`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DistortionCached`

### `BkVfxDistortionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDistortionStreamed`
- [ ] `ComponentKind` 等于 `BkVfxDistortionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `240987164955386`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DistortionStreamed`

### `BkVfxDistortionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDistortionShared`
- [ ] `ComponentKind` 等于 `BkVfxDistortionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `90674390482834`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DistortionShared`

### `BkVfxDistortionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDistortionDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxDistortionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `21870256818374`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DistortionDeterministic`

### `BkVfxDistortionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDistortionIncremental`
- [ ] `ComponentKind` 等于 `BkVfxDistortionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `95223505408077`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DistortionIncremental`

### `BkVfxDistortionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDistortionVerified`
- [ ] `ComponentKind` 等于 `BkVfxDistortionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `175425351863987`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DistortionVerified`

### `BkVfxLightCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxLightCompact`
- [ ] `ComponentKind` 等于 `BkVfxLightCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `69023947660374`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `LightCompact`

### `BkVfxLightFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxLightFast`
- [ ] `ComponentKind` 等于 `BkVfxLightFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `277318189967057`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `LightFast`

### `BkVfxLightPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxLightPooled`
- [ ] `ComponentKind` 等于 `BkVfxLightPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `53661107511651`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `LightPooled`

### `BkVfxLightBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxLightBatched`
- [ ] `ComponentKind` 等于 `BkVfxLightBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `147393410461377`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `LightBatched`

### `BkVfxLightCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxLightCached`
- [ ] `ComponentKind` 等于 `BkVfxLightCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `121257048416589`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `LightCached`

### `BkVfxLightStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxLightStreamed`
- [ ] `ComponentKind` 等于 `BkVfxLightStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `49652440061076`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `LightStreamed`

### `BkVfxLightShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxLightShared`
- [ ] `ComponentKind` 等于 `BkVfxLightShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `196381019898367`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `LightShared`

### `BkVfxLightDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxLightDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxLightDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `169057554128856`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `LightDeterministic`

### `BkVfxLightIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxLightIncremental`
- [ ] `ComponentKind` 等于 `BkVfxLightIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `140452048493551`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `LightIncremental`

### `BkVfxLightVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxLightVerified`
- [ ] `ComponentKind` 等于 `BkVfxLightVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `139293938990505`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `LightVerified`

### `BkVfxDecalCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDecalCompact`
- [ ] `ComponentKind` 等于 `BkVfxDecalCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `178245712494422`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DecalCompact`

### `BkVfxDecalFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDecalFast`
- [ ] `ComponentKind` 等于 `BkVfxDecalFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `117635310983787`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DecalFast`

### `BkVfxDecalPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDecalPooled`
- [ ] `ComponentKind` 等于 `BkVfxDecalPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `203536571577539`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DecalPooled`

### `BkVfxDecalBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDecalBatched`
- [ ] `ComponentKind` 等于 `BkVfxDecalBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `3179497223016`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DecalBatched`

### `BkVfxDecalCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDecalCached`
- [ ] `ComponentKind` 等于 `BkVfxDecalCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `238783424865628`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DecalCached`

### `BkVfxDecalStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDecalStreamed`
- [ ] `ComponentKind` 等于 `BkVfxDecalStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `238580627259658`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DecalStreamed`

### `BkVfxDecalShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDecalShared`
- [ ] `ComponentKind` 等于 `BkVfxDecalShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `154318935554256`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DecalShared`

### `BkVfxDecalDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDecalDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxDecalDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `79994524970871`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DecalDeterministic`

### `BkVfxDecalIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDecalIncremental`
- [ ] `ComponentKind` 等于 `BkVfxDecalIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `46653301367983`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DecalIncremental`

### `BkVfxDecalVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxDecalVerified`
- [ ] `ComponentKind` 等于 `BkVfxDecalVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `183059370106229`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `DecalVerified`

### `BkVfxFieldCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxFieldCompact`
- [ ] `ComponentKind` 等于 `BkVfxFieldCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `70/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `7627223010858`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 70
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `FieldCompact`

### `BkVfxFieldFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxFieldFast`
- [ ] `ComponentKind` 等于 `BkVfxFieldFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `256921586644446`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `FieldFast`

### `BkVfxFieldPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxFieldPooled`
- [ ] `ComponentKind` 等于 `BkVfxFieldPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `87/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `203642962952038`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 87
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `FieldPooled`

### `BkVfxFieldBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxFieldBatched`
- [ ] `ComponentKind` 等于 `BkVfxFieldBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `12564432625169`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `FieldBatched`

### `BkVfxFieldCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxFieldCached`
- [ ] `ComponentKind` 等于 `BkVfxFieldCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `96/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `113803820419889`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 96
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `FieldCached`

### `BkVfxFieldStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxFieldStreamed`
- [ ] `ComponentKind` 等于 `BkVfxFieldStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Count` 的默认值为 `64`，校验范围 0 .. 1048576
- [ ] 序列化键 `Noise` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `216536531621064`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `FieldStreamed`

### `BkVfxFieldShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxFieldShared`
- [ ] `ComponentKind` 等于 `BkVfxFieldShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `66/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `110331906078969`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 66
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `FieldShared`

### `BkVfxFieldDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxFieldDeterministic`
- [ ] `ComponentKind` 等于 `BkVfxFieldDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `88/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `23590469078812`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 88
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `FieldDeterministic`

### `BkVfxFieldIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxFieldIncremental`
- [ ] `ComponentKind` 等于 `BkVfxFieldIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `85/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `Loop` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Rate` 的默认值为 `10f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `134525954987019`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 85
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `FieldIncremental`

### `BkVfxFieldVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/VfxBricks*.cs`，类型 `YamaEngine.Bricks.Vfx.BkVfxFieldVerified`
- [ ] `ComponentKind` 等于 `BkVfxFieldVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `111/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Strength` 的默认值为 `1f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Lifetime` 的默认值为 `1f`，校验范围 0f .. 600f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `215593967191684`
- [ ] `docs/brick-kit/budget/Vfx.md` 中登记 ticks 为 111
- [ ] `docs/brick-kit/recipes/Vfx.md` 中存在场景 `FieldVerified`

