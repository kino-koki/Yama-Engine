# 回归核对清单 · Rendering

> 200 个组件的断言映射：每条都能在 `YamaEngine.Tests/BrickKitTests.cs` 或目录中找到对应项。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

### `BkRenMeshCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMeshCompact`
- [ ] `ComponentKind` 等于 `BkRenMeshCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `278369298166163`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MeshCompact`

### `BkRenMeshFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMeshFast`
- [ ] `ComponentKind` 等于 `BkRenMeshFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `3729433079657`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MeshFast`

### `BkRenMeshPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMeshPooled`
- [ ] `ComponentKind` 等于 `BkRenMeshPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `34333390824196`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MeshPooled`

### `BkRenMeshBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMeshBatched`
- [ ] `ComponentKind` 等于 `BkRenMeshBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `29392136246684`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MeshBatched`

### `BkRenMeshCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMeshCached`
- [ ] `ComponentKind` 等于 `BkRenMeshCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `94555057131745`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MeshCached`

### `BkRenMeshStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMeshStreamed`
- [ ] `ComponentKind` 等于 `BkRenMeshStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `213483624060833`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MeshStreamed`

### `BkRenMeshShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMeshShared`
- [ ] `ComponentKind` 等于 `BkRenMeshShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `3489172444681`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MeshShared`

### `BkRenMeshDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMeshDeterministic`
- [ ] `ComponentKind` 等于 `BkRenMeshDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `275550007123747`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MeshDeterministic`

### `BkRenMeshIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMeshIncremental`
- [ ] `ComponentKind` 等于 `BkRenMeshIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `220376533117399`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MeshIncremental`

### `BkRenMeshVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMeshVerified`
- [ ] `ComponentKind` 等于 `BkRenMeshVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `218444047329417`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MeshVerified`

### `BkRenMaterialCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMaterialCompact`
- [ ] `ComponentKind` 等于 `BkRenMaterialCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `68479497694480`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MaterialCompact`

### `BkRenMaterialFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMaterialFast`
- [ ] `ComponentKind` 等于 `BkRenMaterialFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `31790052448872`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MaterialFast`

### `BkRenMaterialPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMaterialPooled`
- [ ] `ComponentKind` 等于 `BkRenMaterialPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `210055346401189`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MaterialPooled`

### `BkRenMaterialBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMaterialBatched`
- [ ] `ComponentKind` 等于 `BkRenMaterialBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `178524127989950`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MaterialBatched`

### `BkRenMaterialCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMaterialCached`
- [ ] `ComponentKind` 等于 `BkRenMaterialCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `62329170790288`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MaterialCached`

### `BkRenMaterialStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMaterialStreamed`
- [ ] `ComponentKind` 等于 `BkRenMaterialStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `163167243228551`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MaterialStreamed`

### `BkRenMaterialShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMaterialShared`
- [ ] `ComponentKind` 等于 `BkRenMaterialShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `235156956190031`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MaterialShared`

### `BkRenMaterialDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMaterialDeterministic`
- [ ] `ComponentKind` 等于 `BkRenMaterialDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `29593623926301`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MaterialDeterministic`

### `BkRenMaterialIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMaterialIncremental`
- [ ] `ComponentKind` 等于 `BkRenMaterialIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `11604588750291`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MaterialIncremental`

### `BkRenMaterialVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenMaterialVerified`
- [ ] `ComponentKind` 等于 `BkRenMaterialVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `94063332239763`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `MaterialVerified`

### `BkRenShaderCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShaderCompact`
- [ ] `ComponentKind` 等于 `BkRenShaderCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `168260080992051`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShaderCompact`

### `BkRenShaderFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShaderFast`
- [ ] `ComponentKind` 等于 `BkRenShaderFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `104692362456881`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShaderFast`

### `BkRenShaderPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShaderPooled`
- [ ] `ComponentKind` 等于 `BkRenShaderPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `90774111404395`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShaderPooled`

### `BkRenShaderBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShaderBatched`
- [ ] `ComponentKind` 等于 `BkRenShaderBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `95792718782340`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShaderBatched`

### `BkRenShaderCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShaderCached`
- [ ] `ComponentKind` 等于 `BkRenShaderCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `61951962677529`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShaderCached`

### `BkRenShaderStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShaderStreamed`
- [ ] `ComponentKind` 等于 `BkRenShaderStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `125548987455320`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShaderStreamed`

### `BkRenShaderShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShaderShared`
- [ ] `ComponentKind` 等于 `BkRenShaderShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `49909804603969`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShaderShared`

### `BkRenShaderDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShaderDeterministic`
- [ ] `ComponentKind` 等于 `BkRenShaderDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `241421251528576`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShaderDeterministic`

### `BkRenShaderIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShaderIncremental`
- [ ] `ComponentKind` 等于 `BkRenShaderIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `250599316539977`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShaderIncremental`

### `BkRenShaderVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShaderVerified`
- [ ] `ComponentKind` 等于 `BkRenShaderVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `222236849052483`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShaderVerified`

### `BkRenTextureCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTextureCompact`
- [ ] `ComponentKind` 等于 `BkRenTextureCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `193263877998966`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TextureCompact`

### `BkRenTextureFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTextureFast`
- [ ] `ComponentKind` 等于 `BkRenTextureFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `78614724563516`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TextureFast`

### `BkRenTexturePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTexturePooled`
- [ ] `ComponentKind` 等于 `BkRenTexturePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `224280807566774`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TexturePooled`

### `BkRenTextureBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTextureBatched`
- [ ] `ComponentKind` 等于 `BkRenTextureBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `261836436253457`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TextureBatched`

### `BkRenTextureCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTextureCached`
- [ ] `ComponentKind` 等于 `BkRenTextureCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `60619377213404`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TextureCached`

### `BkRenTextureStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTextureStreamed`
- [ ] `ComponentKind` 等于 `BkRenTextureStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `70576193402220`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TextureStreamed`

### `BkRenTextureShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTextureShared`
- [ ] `ComponentKind` 等于 `BkRenTextureShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `211882652498290`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TextureShared`

### `BkRenTextureDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTextureDeterministic`
- [ ] `ComponentKind` 等于 `BkRenTextureDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `225301533815193`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TextureDeterministic`

### `BkRenTextureIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTextureIncremental`
- [ ] `ComponentKind` 等于 `BkRenTextureIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `147786310945628`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TextureIncremental`

### `BkRenTextureVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTextureVerified`
- [ ] `ComponentKind` 等于 `BkRenTextureVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `128022009920092`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TextureVerified`

### `BkRenCullingCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenCullingCompact`
- [ ] `ComponentKind` 等于 `BkRenCullingCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `249418201668396`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `CullingCompact`

### `BkRenCullingFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenCullingFast`
- [ ] `ComponentKind` 等于 `BkRenCullingFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `5362346244278`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `CullingFast`

### `BkRenCullingPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenCullingPooled`
- [ ] `ComponentKind` 等于 `BkRenCullingPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `272641938950821`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `CullingPooled`

### `BkRenCullingBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenCullingBatched`
- [ ] `ComponentKind` 等于 `BkRenCullingBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `158613674783618`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `CullingBatched`

### `BkRenCullingCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenCullingCached`
- [ ] `ComponentKind` 等于 `BkRenCullingCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `99823484081988`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `CullingCached`

### `BkRenCullingStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenCullingStreamed`
- [ ] `ComponentKind` 等于 `BkRenCullingStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `237742185071036`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `CullingStreamed`

### `BkRenCullingShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenCullingShared`
- [ ] `ComponentKind` 等于 `BkRenCullingShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `202111746564985`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `CullingShared`

### `BkRenCullingDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenCullingDeterministic`
- [ ] `ComponentKind` 等于 `BkRenCullingDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `154779808539747`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `CullingDeterministic`

### `BkRenCullingIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenCullingIncremental`
- [ ] `ComponentKind` 等于 `BkRenCullingIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `23298886197499`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `CullingIncremental`

### `BkRenCullingVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenCullingVerified`
- [ ] `ComponentKind` 等于 `BkRenCullingVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `132892996320381`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `CullingVerified`

### `BkRenLightmapCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLightmapCompact`
- [ ] `ComponentKind` 等于 `BkRenLightmapCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `107674409617782`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LightmapCompact`

### `BkRenLightmapFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLightmapFast`
- [ ] `ComponentKind` 等于 `BkRenLightmapFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `259816104935669`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LightmapFast`

### `BkRenLightmapPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLightmapPooled`
- [ ] `ComponentKind` 等于 `BkRenLightmapPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `273559248844009`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LightmapPooled`

### `BkRenLightmapBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLightmapBatched`
- [ ] `ComponentKind` 等于 `BkRenLightmapBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `230512374211888`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LightmapBatched`

### `BkRenLightmapCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLightmapCached`
- [ ] `ComponentKind` 等于 `BkRenLightmapCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `146058407714240`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LightmapCached`

### `BkRenLightmapStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLightmapStreamed`
- [ ] `ComponentKind` 等于 `BkRenLightmapStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `278136590051026`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LightmapStreamed`

### `BkRenLightmapShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLightmapShared`
- [ ] `ComponentKind` 等于 `BkRenLightmapShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `100213263984903`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LightmapShared`

### `BkRenLightmapDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLightmapDeterministic`
- [ ] `ComponentKind` 等于 `BkRenLightmapDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `57381356435222`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LightmapDeterministic`

### `BkRenLightmapIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLightmapIncremental`
- [ ] `ComponentKind` 等于 `BkRenLightmapIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `95995200297875`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LightmapIncremental`

### `BkRenLightmapVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLightmapVerified`
- [ ] `ComponentKind` 等于 `BkRenLightmapVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `197977966880659`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LightmapVerified`

### `BkRenShadowCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShadowCompact`
- [ ] `ComponentKind` 等于 `BkRenShadowCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `18051932552118`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShadowCompact`

### `BkRenShadowFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShadowFast`
- [ ] `ComponentKind` 等于 `BkRenShadowFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `35742096560657`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShadowFast`

### `BkRenShadowPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShadowPooled`
- [ ] `ComponentKind` 等于 `BkRenShadowPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `59515363072761`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShadowPooled`

### `BkRenShadowBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShadowBatched`
- [ ] `ComponentKind` 等于 `BkRenShadowBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `270708569616418`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShadowBatched`

### `BkRenShadowCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShadowCached`
- [ ] `ComponentKind` 等于 `BkRenShadowCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `156242390650912`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShadowCached`

### `BkRenShadowStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShadowStreamed`
- [ ] `ComponentKind` 等于 `BkRenShadowStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `134577365567057`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShadowStreamed`

### `BkRenShadowShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShadowShared`
- [ ] `ComponentKind` 等于 `BkRenShadowShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `90549642233029`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShadowShared`

### `BkRenShadowDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShadowDeterministic`
- [ ] `ComponentKind` 等于 `BkRenShadowDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `117003468400116`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShadowDeterministic`

### `BkRenShadowIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShadowIncremental`
- [ ] `ComponentKind` 等于 `BkRenShadowIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `274143274903787`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShadowIncremental`

### `BkRenShadowVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenShadowVerified`
- [ ] `ComponentKind` 等于 `BkRenShadowVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `64898227745416`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ShadowVerified`

### `BkRenReflectionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenReflectionCompact`
- [ ] `ComponentKind` 等于 `BkRenReflectionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `206831731745190`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ReflectionCompact`

### `BkRenReflectionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenReflectionFast`
- [ ] `ComponentKind` 等于 `BkRenReflectionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `157254109705695`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ReflectionFast`

### `BkRenReflectionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenReflectionPooled`
- [ ] `ComponentKind` 等于 `BkRenReflectionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `112331491266756`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ReflectionPooled`

### `BkRenReflectionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenReflectionBatched`
- [ ] `ComponentKind` 等于 `BkRenReflectionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `154210343737624`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ReflectionBatched`

### `BkRenReflectionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenReflectionCached`
- [ ] `ComponentKind` 等于 `BkRenReflectionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `178415278399121`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ReflectionCached`

### `BkRenReflectionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenReflectionStreamed`
- [ ] `ComponentKind` 等于 `BkRenReflectionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `200006111929305`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ReflectionStreamed`

### `BkRenReflectionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenReflectionShared`
- [ ] `ComponentKind` 等于 `BkRenReflectionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `257829089928542`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ReflectionShared`

### `BkRenReflectionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenReflectionDeterministic`
- [ ] `ComponentKind` 等于 `BkRenReflectionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `66054076955077`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ReflectionDeterministic`

### `BkRenReflectionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenReflectionIncremental`
- [ ] `ComponentKind` 等于 `BkRenReflectionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `23177453920202`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ReflectionIncremental`

### `BkRenReflectionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenReflectionVerified`
- [ ] `ComponentKind` 等于 `BkRenReflectionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `31876336179665`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `ReflectionVerified`

### `BkRenFogVolumeCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenFogVolumeCompact`
- [ ] `ComponentKind` 等于 `BkRenFogVolumeCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `39779660686992`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `FogVolumeCompact`

### `BkRenFogVolumeFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenFogVolumeFast`
- [ ] `ComponentKind` 等于 `BkRenFogVolumeFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `213878973064122`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `FogVolumeFast`

### `BkRenFogVolumePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenFogVolumePooled`
- [ ] `ComponentKind` 等于 `BkRenFogVolumePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `258168965146501`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `FogVolumePooled`

### `BkRenFogVolumeBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenFogVolumeBatched`
- [ ] `ComponentKind` 等于 `BkRenFogVolumeBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `202973820327709`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `FogVolumeBatched`

### `BkRenFogVolumeCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenFogVolumeCached`
- [ ] `ComponentKind` 等于 `BkRenFogVolumeCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `138754415898885`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `FogVolumeCached`

### `BkRenFogVolumeStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenFogVolumeStreamed`
- [ ] `ComponentKind` 等于 `BkRenFogVolumeStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `90689307758114`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `FogVolumeStreamed`

### `BkRenFogVolumeShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenFogVolumeShared`
- [ ] `ComponentKind` 等于 `BkRenFogVolumeShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `216298029979102`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `FogVolumeShared`

### `BkRenFogVolumeDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenFogVolumeDeterministic`
- [ ] `ComponentKind` 等于 `BkRenFogVolumeDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `221282338363330`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `FogVolumeDeterministic`

### `BkRenFogVolumeIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenFogVolumeIncremental`
- [ ] `ComponentKind` 等于 `BkRenFogVolumeIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `11908719641638`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `FogVolumeIncremental`

### `BkRenFogVolumeVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenFogVolumeVerified`
- [ ] `ComponentKind` 等于 `BkRenFogVolumeVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `178067067693765`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `FogVolumeVerified`

### `BkRenDecalCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenDecalCompact`
- [ ] `ComponentKind` 等于 `BkRenDecalCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `135920132005232`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `DecalCompact`

### `BkRenDecalFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenDecalFast`
- [ ] `ComponentKind` 等于 `BkRenDecalFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `165043251943999`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `DecalFast`

### `BkRenDecalPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenDecalPooled`
- [ ] `ComponentKind` 等于 `BkRenDecalPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `59466141755764`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `DecalPooled`

### `BkRenDecalBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenDecalBatched`
- [ ] `ComponentKind` 等于 `BkRenDecalBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `62062236379697`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `DecalBatched`

### `BkRenDecalCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenDecalCached`
- [ ] `ComponentKind` 等于 `BkRenDecalCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `137338910071866`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `DecalCached`

### `BkRenDecalStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenDecalStreamed`
- [ ] `ComponentKind` 等于 `BkRenDecalStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `38647206156582`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `DecalStreamed`

### `BkRenDecalShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenDecalShared`
- [ ] `ComponentKind` 等于 `BkRenDecalShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `217403728245506`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `DecalShared`

### `BkRenDecalDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenDecalDeterministic`
- [ ] `ComponentKind` 等于 `BkRenDecalDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `276253051098582`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `DecalDeterministic`

### `BkRenDecalIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenDecalIncremental`
- [ ] `ComponentKind` 等于 `BkRenDecalIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `114613155048143`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `DecalIncremental`

### `BkRenDecalVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenDecalVerified`
- [ ] `ComponentKind` 等于 `BkRenDecalVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `137918446706056`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `DecalVerified`

### `BkRenSpriteCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSpriteCompact`
- [ ] `ComponentKind` 等于 `BkRenSpriteCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `48492110533490`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SpriteCompact`

### `BkRenSpriteFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSpriteFast`
- [ ] `ComponentKind` 等于 `BkRenSpriteFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `251835493159954`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SpriteFast`

### `BkRenSpritePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSpritePooled`
- [ ] `ComponentKind` 等于 `BkRenSpritePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `130170660057789`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SpritePooled`

### `BkRenSpriteBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSpriteBatched`
- [ ] `ComponentKind` 等于 `BkRenSpriteBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `122075555461136`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SpriteBatched`

### `BkRenSpriteCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSpriteCached`
- [ ] `ComponentKind` 等于 `BkRenSpriteCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `163637644391905`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SpriteCached`

### `BkRenSpriteStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSpriteStreamed`
- [ ] `ComponentKind` 等于 `BkRenSpriteStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `272959659147076`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SpriteStreamed`

### `BkRenSpriteShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSpriteShared`
- [ ] `ComponentKind` 等于 `BkRenSpriteShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `80729927779904`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SpriteShared`

### `BkRenSpriteDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSpriteDeterministic`
- [ ] `ComponentKind` 等于 `BkRenSpriteDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `206827252898539`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SpriteDeterministic`

### `BkRenSpriteIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSpriteIncremental`
- [ ] `ComponentKind` 等于 `BkRenSpriteIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `236423232029420`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SpriteIncremental`

### `BkRenSpriteVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSpriteVerified`
- [ ] `ComponentKind` 等于 `BkRenSpriteVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `54403696327506`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SpriteVerified`

### `BkRenSplatCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSplatCompact`
- [ ] `ComponentKind` 等于 `BkRenSplatCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `245319014692155`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SplatCompact`

### `BkRenSplatFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSplatFast`
- [ ] `ComponentKind` 等于 `BkRenSplatFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `280594934342006`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SplatFast`

### `BkRenSplatPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSplatPooled`
- [ ] `ComponentKind` 等于 `BkRenSplatPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `141735220067960`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SplatPooled`

### `BkRenSplatBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSplatBatched`
- [ ] `ComponentKind` 等于 `BkRenSplatBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `140888648221100`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SplatBatched`

### `BkRenSplatCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSplatCached`
- [ ] `ComponentKind` 等于 `BkRenSplatCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `136776812721281`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SplatCached`

### `BkRenSplatStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSplatStreamed`
- [ ] `ComponentKind` 等于 `BkRenSplatStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `230235623087887`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SplatStreamed`

### `BkRenSplatShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSplatShared`
- [ ] `ComponentKind` 等于 `BkRenSplatShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `44720704111137`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SplatShared`

### `BkRenSplatDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSplatDeterministic`
- [ ] `ComponentKind` 等于 `BkRenSplatDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `275465410220388`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SplatDeterministic`

### `BkRenSplatIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSplatIncremental`
- [ ] `ComponentKind` 等于 `BkRenSplatIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `13692122838632`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SplatIncremental`

### `BkRenSplatVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenSplatVerified`
- [ ] `ComponentKind` 等于 `BkRenSplatVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `10380837914510`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `SplatVerified`

### `BkRenLodCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLodCompact`
- [ ] `ComponentKind` 等于 `BkRenLodCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `276603185770944`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LodCompact`

### `BkRenLodFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLodFast`
- [ ] `ComponentKind` 等于 `BkRenLodFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `251895408401793`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LodFast`

### `BkRenLodPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLodPooled`
- [ ] `ComponentKind` 等于 `BkRenLodPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `164032479190108`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LodPooled`

### `BkRenLodBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLodBatched`
- [ ] `ComponentKind` 等于 `BkRenLodBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `164188208868436`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LodBatched`

### `BkRenLodCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLodCached`
- [ ] `ComponentKind` 等于 `BkRenLodCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `251890878658428`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LodCached`

### `BkRenLodStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLodStreamed`
- [ ] `ComponentKind` 等于 `BkRenLodStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `73620000739361`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LodStreamed`

### `BkRenLodShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLodShared`
- [ ] `ComponentKind` 等于 `BkRenLodShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `237394802789475`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LodShared`

### `BkRenLodDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLodDeterministic`
- [ ] `ComponentKind` 等于 `BkRenLodDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `30136690715117`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LodDeterministic`

### `BkRenLodIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLodIncremental`
- [ ] `ComponentKind` 等于 `BkRenLodIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `147007011652914`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LodIncremental`

### `BkRenLodVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenLodVerified`
- [ ] `ComponentKind` 等于 `BkRenLodVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `169826895412648`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `LodVerified`

### `BkRenOcclusionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOcclusionCompact`
- [ ] `ComponentKind` 等于 `BkRenOcclusionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `60154941797597`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OcclusionCompact`

### `BkRenOcclusionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOcclusionFast`
- [ ] `ComponentKind` 等于 `BkRenOcclusionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `199536365596221`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OcclusionFast`

### `BkRenOcclusionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOcclusionPooled`
- [ ] `ComponentKind` 等于 `BkRenOcclusionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `263294689828288`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OcclusionPooled`

### `BkRenOcclusionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOcclusionBatched`
- [ ] `ComponentKind` 等于 `BkRenOcclusionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `273785809874512`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OcclusionBatched`

### `BkRenOcclusionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOcclusionCached`
- [ ] `ComponentKind` 等于 `BkRenOcclusionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `158998740933408`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OcclusionCached`

### `BkRenOcclusionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOcclusionStreamed`
- [ ] `ComponentKind` 等于 `BkRenOcclusionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `103212139895527`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OcclusionStreamed`

### `BkRenOcclusionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOcclusionShared`
- [ ] `ComponentKind` 等于 `BkRenOcclusionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `206466364628969`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OcclusionShared`

### `BkRenOcclusionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOcclusionDeterministic`
- [ ] `ComponentKind` 等于 `BkRenOcclusionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `96689291706843`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OcclusionDeterministic`

### `BkRenOcclusionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOcclusionIncremental`
- [ ] `ComponentKind` 等于 `BkRenOcclusionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `132804827565325`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OcclusionIncremental`

### `BkRenOcclusionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOcclusionVerified`
- [ ] `ComponentKind` 等于 `BkRenOcclusionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `255813722364364`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OcclusionVerified`

### `BkRenTessellationCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTessellationCompact`
- [ ] `ComponentKind` 等于 `BkRenTessellationCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `244643796421086`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TessellationCompact`

### `BkRenTessellationFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTessellationFast`
- [ ] `ComponentKind` 等于 `BkRenTessellationFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `47582282900275`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TessellationFast`

### `BkRenTessellationPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTessellationPooled`
- [ ] `ComponentKind` 等于 `BkRenTessellationPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `230125937375110`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TessellationPooled`

### `BkRenTessellationBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTessellationBatched`
- [ ] `ComponentKind` 等于 `BkRenTessellationBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `19932891741773`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TessellationBatched`

### `BkRenTessellationCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTessellationCached`
- [ ] `ComponentKind` 等于 `BkRenTessellationCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `200262294531184`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TessellationCached`

### `BkRenTessellationStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTessellationStreamed`
- [ ] `ComponentKind` 等于 `BkRenTessellationStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `255082289768201`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TessellationStreamed`

### `BkRenTessellationShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTessellationShared`
- [ ] `ComponentKind` 等于 `BkRenTessellationShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `27457431629043`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TessellationShared`

### `BkRenTessellationDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTessellationDeterministic`
- [ ] `ComponentKind` 等于 `BkRenTessellationDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `157029590754753`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TessellationDeterministic`

### `BkRenTessellationIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTessellationIncremental`
- [ ] `ComponentKind` 等于 `BkRenTessellationIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `10993279116932`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TessellationIncremental`

### `BkRenTessellationVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTessellationVerified`
- [ ] `ComponentKind` 等于 `BkRenTessellationVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `58464597655426`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TessellationVerified`

### `BkRenBillboardCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenBillboardCompact`
- [ ] `ComponentKind` 等于 `BkRenBillboardCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `178796791050408`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `BillboardCompact`

### `BkRenBillboardFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenBillboardFast`
- [ ] `ComponentKind` 等于 `BkRenBillboardFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `276094320629501`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `BillboardFast`

### `BkRenBillboardPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenBillboardPooled`
- [ ] `ComponentKind` 等于 `BkRenBillboardPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `68454686872275`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `BillboardPooled`

### `BkRenBillboardBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenBillboardBatched`
- [ ] `ComponentKind` 等于 `BkRenBillboardBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `12284133482688`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `BillboardBatched`

### `BkRenBillboardCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenBillboardCached`
- [ ] `ComponentKind` 等于 `BkRenBillboardCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `9493539336267`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `BillboardCached`

### `BkRenBillboardStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenBillboardStreamed`
- [ ] `ComponentKind` 等于 `BkRenBillboardStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `242858539338350`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `BillboardStreamed`

### `BkRenBillboardShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenBillboardShared`
- [ ] `ComponentKind` 等于 `BkRenBillboardShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `112465266033046`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `BillboardShared`

### `BkRenBillboardDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenBillboardDeterministic`
- [ ] `ComponentKind` 等于 `BkRenBillboardDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `13313739047872`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `BillboardDeterministic`

### `BkRenBillboardIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenBillboardIncremental`
- [ ] `ComponentKind` 等于 `BkRenBillboardIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `237090831805424`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `BillboardIncremental`

### `BkRenBillboardVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenBillboardVerified`
- [ ] `ComponentKind` 等于 `BkRenBillboardVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `24924726225929`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `BillboardVerified`

### `BkRenTrailCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTrailCompact`
- [ ] `ComponentKind` 等于 `BkRenTrailCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `276044060639665`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TrailCompact`

### `BkRenTrailFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTrailFast`
- [ ] `ComponentKind` 等于 `BkRenTrailFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `150774427304840`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TrailFast`

### `BkRenTrailPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTrailPooled`
- [ ] `ComponentKind` 等于 `BkRenTrailPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `42921695985095`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TrailPooled`

### `BkRenTrailBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTrailBatched`
- [ ] `ComponentKind` 等于 `BkRenTrailBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `99121418976851`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TrailBatched`

### `BkRenTrailCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTrailCached`
- [ ] `ComponentKind` 等于 `BkRenTrailCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `272373288811432`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TrailCached`

### `BkRenTrailStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTrailStreamed`
- [ ] `ComponentKind` 等于 `BkRenTrailStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `275634742783825`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TrailStreamed`

### `BkRenTrailShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTrailShared`
- [ ] `ComponentKind` 等于 `BkRenTrailShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `137009772898747`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TrailShared`

### `BkRenTrailDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTrailDeterministic`
- [ ] `ComponentKind` 等于 `BkRenTrailDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `7361917346150`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TrailDeterministic`

### `BkRenTrailIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTrailIncremental`
- [ ] `ComponentKind` 等于 `BkRenTrailIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `178128678719125`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TrailIncremental`

### `BkRenTrailVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTrailVerified`
- [ ] `ComponentKind` 等于 `BkRenTrailVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `167147651303639`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TrailVerified`

### `BkRenOutlineCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOutlineCompact`
- [ ] `ComponentKind` 等于 `BkRenOutlineCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `86662991124650`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OutlineCompact`

### `BkRenOutlineFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOutlineFast`
- [ ] `ComponentKind` 等于 `BkRenOutlineFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `260892985795233`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OutlineFast`

### `BkRenOutlinePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOutlinePooled`
- [ ] `ComponentKind` 等于 `BkRenOutlinePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `197357195723937`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OutlinePooled`

### `BkRenOutlineBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOutlineBatched`
- [ ] `ComponentKind` 等于 `BkRenOutlineBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `275067678306979`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OutlineBatched`

### `BkRenOutlineCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOutlineCached`
- [ ] `ComponentKind` 等于 `BkRenOutlineCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `92238625951547`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OutlineCached`

### `BkRenOutlineStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOutlineStreamed`
- [ ] `ComponentKind` 等于 `BkRenOutlineStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `204392092880968`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OutlineStreamed`

### `BkRenOutlineShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOutlineShared`
- [ ] `ComponentKind` 等于 `BkRenOutlineShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `2680512003353`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OutlineShared`

### `BkRenOutlineDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOutlineDeterministic`
- [ ] `ComponentKind` 等于 `BkRenOutlineDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `209916736067183`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OutlineDeterministic`

### `BkRenOutlineIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOutlineIncremental`
- [ ] `ComponentKind` 等于 `BkRenOutlineIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `154041577720768`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OutlineIncremental`

### `BkRenOutlineVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenOutlineVerified`
- [ ] `ComponentKind` 等于 `BkRenOutlineVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `48757544851640`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `OutlineVerified`

### `BkRenTransparencyCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTransparencyCompact`
- [ ] `ComponentKind` 等于 `BkRenTransparencyCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `119472633900010`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TransparencyCompact`

### `BkRenTransparencyFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTransparencyFast`
- [ ] `ComponentKind` 等于 `BkRenTransparencyFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `155248790292471`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TransparencyFast`

### `BkRenTransparencyPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTransparencyPooled`
- [ ] `ComponentKind` 等于 `BkRenTransparencyPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `60401405400964`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TransparencyPooled`

### `BkRenTransparencyBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTransparencyBatched`
- [ ] `ComponentKind` 等于 `BkRenTransparencyBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `31473554506509`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TransparencyBatched`

### `BkRenTransparencyCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTransparencyCached`
- [ ] `ComponentKind` 等于 `BkRenTransparencyCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `163069631054284`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TransparencyCached`

### `BkRenTransparencyStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTransparencyStreamed`
- [ ] `ComponentKind` 等于 `BkRenTransparencyStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `38875892400279`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TransparencyStreamed`

### `BkRenTransparencyShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTransparencyShared`
- [ ] `ComponentKind` 等于 `BkRenTransparencyShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `165560391821228`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TransparencyShared`

### `BkRenTransparencyDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTransparencyDeterministic`
- [ ] `ComponentKind` 等于 `BkRenTransparencyDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `217307402244386`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TransparencyDeterministic`

### `BkRenTransparencyIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTransparencyIncremental`
- [ ] `ComponentKind` 等于 `BkRenTransparencyIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `242415567510973`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TransparencyIncremental`

### `BkRenTransparencyVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTransparencyVerified`
- [ ] `ComponentKind` 等于 `BkRenTransparencyVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `206923635363038`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TransparencyVerified`

### `BkRenTonemapCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTonemapCompact`
- [ ] `ComponentKind` 等于 `BkRenTonemapCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `239614438438799`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TonemapCompact`

### `BkRenTonemapFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTonemapFast`
- [ ] `ComponentKind` 等于 `BkRenTonemapFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `162397426445477`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TonemapFast`

### `BkRenTonemapPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTonemapPooled`
- [ ] `ComponentKind` 等于 `BkRenTonemapPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `91/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `124901446166899`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 91
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TonemapPooled`

### `BkRenTonemapBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTonemapBatched`
- [ ] `ComponentKind` 等于 `BkRenTonemapBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `201635395587839`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TonemapBatched`

### `BkRenTonemapCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTonemapCached`
- [ ] `ComponentKind` 等于 `BkRenTonemapCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `95/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `44156810473836`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 95
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TonemapCached`

### `BkRenTonemapStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTonemapStreamed`
- [ ] `ComponentKind` 等于 `BkRenTonemapStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `99/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `256836615661465`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 99
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TonemapStreamed`

### `BkRenTonemapShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTonemapShared`
- [ ] `ComponentKind` 等于 `BkRenTonemapShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Intensity` 的默认值为 `1f`，校验范围 0f .. 64f
- [ ] 序列化键 `CpuTicks` 的默认值为 `32`，校验范围 0 .. 65535
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `208661828216304`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TonemapShared`

### `BkRenTonemapDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTonemapDeterministic`
- [ ] `ComponentKind` 等于 `BkRenTonemapDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `77/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `LodBias` 的默认值为 `0f`，校验范围 -8f .. 8f
- [ ] 序列化键 `Dirty` 的默认值为 `false`，校验范围 0 .. 0
- [ ] 序列化键 `Threshold` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `30634773769804`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 77
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TonemapDeterministic`

### `BkRenTonemapIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTonemapIncremental`
- [ ] `ComponentKind` 等于 `BkRenTonemapIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] 序列化键 `Radius` 的默认值为 `1f`，校验范围 0f .. 4096f
- [ ] 序列化键 `MaxInstances` 的默认值为 `1024`，校验范围 1 .. 1048576
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `222313127632292`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TonemapIncremental`

### `BkRenTonemapVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/RenderingBricks*.cs`，类型 `YamaEngine.Bricks.Rendering.BkRenTonemapVerified`
- [ ] `ComponentKind` 等于 `BkRenTonemapVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `119/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `LayerMask` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Fade` 的默认值为 `0.2f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `109288283094766`
- [ ] `docs/brick-kit/budget/Rendering.md` 中登记 ticks 为 119
- [ ] `docs/brick-kit/recipes/Rendering.md` 中存在场景 `TonemapVerified`

