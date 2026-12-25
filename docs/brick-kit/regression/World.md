# 回归核对清单 · World

> 200 个组件的断言映射：每条都能在 `YamaEngine.Tests/BrickKitTests.cs` 或目录中找到对应项。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

### `BkWorChunkCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorChunkCompact`
- [ ] `ComponentKind` 等于 `BkWorChunkCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `257420702347146`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ChunkCompact`

### `BkWorChunkFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorChunkFast`
- [ ] `ComponentKind` 等于 `BkWorChunkFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `47271880594433`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ChunkFast`

### `BkWorChunkPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorChunkPooled`
- [ ] `ComponentKind` 等于 `BkWorChunkPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `174406176072104`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ChunkPooled`

### `BkWorChunkBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorChunkBatched`
- [ ] `ComponentKind` 等于 `BkWorChunkBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `60120621309086`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ChunkBatched`

### `BkWorChunkCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorChunkCached`
- [ ] `ComponentKind` 等于 `BkWorChunkCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `277159565410955`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ChunkCached`

### `BkWorChunkStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorChunkStreamed`
- [ ] `ComponentKind` 等于 `BkWorChunkStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `27180171170179`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ChunkStreamed`

### `BkWorChunkShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorChunkShared`
- [ ] `ComponentKind` 等于 `BkWorChunkShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `8716806201312`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ChunkShared`

### `BkWorChunkDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorChunkDeterministic`
- [ ] `ComponentKind` 等于 `BkWorChunkDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `119565082699999`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ChunkDeterministic`

### `BkWorChunkIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorChunkIncremental`
- [ ] `ComponentKind` 等于 `BkWorChunkIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `69330651705423`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ChunkIncremental`

### `BkWorChunkVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorChunkVerified`
- [ ] `ComponentKind` 等于 `BkWorChunkVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `107746718957364`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ChunkVerified`

### `BkWorTileCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTileCompact`
- [ ] `ComponentKind` 等于 `BkWorTileCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `78870984328603`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TileCompact`

### `BkWorTileFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTileFast`
- [ ] `ComponentKind` 等于 `BkWorTileFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `182144808707208`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TileFast`

### `BkWorTilePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTilePooled`
- [ ] `ComponentKind` 等于 `BkWorTilePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `105249236522330`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TilePooled`

### `BkWorTileBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTileBatched`
- [ ] `ComponentKind` 等于 `BkWorTileBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `226105369849497`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TileBatched`

### `BkWorTileCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTileCached`
- [ ] `ComponentKind` 等于 `BkWorTileCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `27125504321581`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TileCached`

### `BkWorTileStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTileStreamed`
- [ ] `ComponentKind` 等于 `BkWorTileStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `134974388251080`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TileStreamed`

### `BkWorTileShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTileShared`
- [ ] `ComponentKind` 等于 `BkWorTileShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `22508488638834`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TileShared`

### `BkWorTileDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTileDeterministic`
- [ ] `ComponentKind` 等于 `BkWorTileDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `101476291608203`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TileDeterministic`

### `BkWorTileIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTileIncremental`
- [ ] `ComponentKind` 等于 `BkWorTileIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `192798531037000`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TileIncremental`

### `BkWorTileVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTileVerified`
- [ ] `ComponentKind` 等于 `BkWorTileVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `54911310619022`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TileVerified`

### `BkWorBiomeCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBiomeCompact`
- [ ] `ComponentKind` 等于 `BkWorBiomeCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `271327750389762`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BiomeCompact`

### `BkWorBiomeFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBiomeFast`
- [ ] `ComponentKind` 等于 `BkWorBiomeFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `200097635279140`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BiomeFast`

### `BkWorBiomePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBiomePooled`
- [ ] `ComponentKind` 等于 `BkWorBiomePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `369451918825`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BiomePooled`

### `BkWorBiomeBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBiomeBatched`
- [ ] `ComponentKind` 等于 `BkWorBiomeBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `41216450653646`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BiomeBatched`

### `BkWorBiomeCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBiomeCached`
- [ ] `ComponentKind` 等于 `BkWorBiomeCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `268378193869675`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BiomeCached`

### `BkWorBiomeStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBiomeStreamed`
- [ ] `ComponentKind` 等于 `BkWorBiomeStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `13123128228984`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BiomeStreamed`

### `BkWorBiomeShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBiomeShared`
- [ ] `ComponentKind` 等于 `BkWorBiomeShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `7700200271695`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BiomeShared`

### `BkWorBiomeDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBiomeDeterministic`
- [ ] `ComponentKind` 等于 `BkWorBiomeDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `37471816064031`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BiomeDeterministic`

### `BkWorBiomeIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBiomeIncremental`
- [ ] `ComponentKind` 等于 `BkWorBiomeIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `58356265360140`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BiomeIncremental`

### `BkWorBiomeVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBiomeVerified`
- [ ] `ComponentKind` 等于 `BkWorBiomeVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `175207502335265`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BiomeVerified`

### `BkWorWeatherCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWeatherCompact`
- [ ] `ComponentKind` 等于 `BkWorWeatherCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `262093648145566`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WeatherCompact`

### `BkWorWeatherFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWeatherFast`
- [ ] `ComponentKind` 等于 `BkWorWeatherFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `104414072277970`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WeatherFast`

### `BkWorWeatherPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWeatherPooled`
- [ ] `ComponentKind` 等于 `BkWorWeatherPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `223250574120245`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WeatherPooled`

### `BkWorWeatherBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWeatherBatched`
- [ ] `ComponentKind` 等于 `BkWorWeatherBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `260560942088770`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WeatherBatched`

### `BkWorWeatherCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWeatherCached`
- [ ] `ComponentKind` 等于 `BkWorWeatherCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `266718984058473`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WeatherCached`

### `BkWorWeatherStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWeatherStreamed`
- [ ] `ComponentKind` 等于 `BkWorWeatherStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `221140859701684`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WeatherStreamed`

### `BkWorWeatherShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWeatherShared`
- [ ] `ComponentKind` 等于 `BkWorWeatherShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `235127334088531`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WeatherShared`

### `BkWorWeatherDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWeatherDeterministic`
- [ ] `ComponentKind` 等于 `BkWorWeatherDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `159211957194617`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WeatherDeterministic`

### `BkWorWeatherIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWeatherIncremental`
- [ ] `ComponentKind` 等于 `BkWorWeatherIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `212938478108216`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WeatherIncremental`

### `BkWorWeatherVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWeatherVerified`
- [ ] `ComponentKind` 等于 `BkWorWeatherVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `225863005384952`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WeatherVerified`

### `BkWorTimeOfDayCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTimeOfDayCompact`
- [ ] `ComponentKind` 等于 `BkWorTimeOfDayCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `124690989785549`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TimeOfDayCompact`

### `BkWorTimeOfDayFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTimeOfDayFast`
- [ ] `ComponentKind` 等于 `BkWorTimeOfDayFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `60896169075185`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TimeOfDayFast`

### `BkWorTimeOfDayPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTimeOfDayPooled`
- [ ] `ComponentKind` 等于 `BkWorTimeOfDayPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `145715987412112`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TimeOfDayPooled`

### `BkWorTimeOfDayBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTimeOfDayBatched`
- [ ] `ComponentKind` 等于 `BkWorTimeOfDayBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `28587974433072`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TimeOfDayBatched`

### `BkWorTimeOfDayCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTimeOfDayCached`
- [ ] `ComponentKind` 等于 `BkWorTimeOfDayCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `233121441298964`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TimeOfDayCached`

### `BkWorTimeOfDayStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTimeOfDayStreamed`
- [ ] `ComponentKind` 等于 `BkWorTimeOfDayStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `154452731917311`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TimeOfDayStreamed`

### `BkWorTimeOfDayShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTimeOfDayShared`
- [ ] `ComponentKind` 等于 `BkWorTimeOfDayShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `27149976596017`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TimeOfDayShared`

### `BkWorTimeOfDayDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTimeOfDayDeterministic`
- [ ] `ComponentKind` 等于 `BkWorTimeOfDayDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `56829798908466`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TimeOfDayDeterministic`

### `BkWorTimeOfDayIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTimeOfDayIncremental`
- [ ] `ComponentKind` 等于 `BkWorTimeOfDayIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `53205454423951`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TimeOfDayIncremental`

### `BkWorTimeOfDayVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTimeOfDayVerified`
- [ ] `ComponentKind` 等于 `BkWorTimeOfDayVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `114415224626370`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TimeOfDayVerified`

### `BkWorTerrainCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTerrainCompact`
- [ ] `ComponentKind` 等于 `BkWorTerrainCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `6862765455872`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TerrainCompact`

### `BkWorTerrainFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTerrainFast`
- [ ] `ComponentKind` 等于 `BkWorTerrainFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `42166075683298`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TerrainFast`

### `BkWorTerrainPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTerrainPooled`
- [ ] `ComponentKind` 等于 `BkWorTerrainPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `164006780672654`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TerrainPooled`

### `BkWorTerrainBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTerrainBatched`
- [ ] `ComponentKind` 等于 `BkWorTerrainBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `32146821315295`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TerrainBatched`

### `BkWorTerrainCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTerrainCached`
- [ ] `ComponentKind` 等于 `BkWorTerrainCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `185430551018167`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TerrainCached`

### `BkWorTerrainStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTerrainStreamed`
- [ ] `ComponentKind` 等于 `BkWorTerrainStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `240381139014964`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TerrainStreamed`

### `BkWorTerrainShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTerrainShared`
- [ ] `ComponentKind` 等于 `BkWorTerrainShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `133926736197707`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TerrainShared`

### `BkWorTerrainDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTerrainDeterministic`
- [ ] `ComponentKind` 等于 `BkWorTerrainDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `227742291281501`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TerrainDeterministic`

### `BkWorTerrainIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTerrainIncremental`
- [ ] `ComponentKind` 等于 `BkWorTerrainIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `202744061598058`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TerrainIncremental`

### `BkWorTerrainVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorTerrainVerified`
- [ ] `ComponentKind` 等于 `BkWorTerrainVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `247501112640550`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `TerrainVerified`

### `BkWorFoliageCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorFoliageCompact`
- [ ] `ComponentKind` 等于 `BkWorFoliageCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `66227339620267`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `FoliageCompact`

### `BkWorFoliageFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorFoliageFast`
- [ ] `ComponentKind` 等于 `BkWorFoliageFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `61948595043601`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `FoliageFast`

### `BkWorFoliagePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorFoliagePooled`
- [ ] `ComponentKind` 等于 `BkWorFoliagePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `259519034963177`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `FoliagePooled`

### `BkWorFoliageBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorFoliageBatched`
- [ ] `ComponentKind` 等于 `BkWorFoliageBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `141998928885244`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `FoliageBatched`

### `BkWorFoliageCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorFoliageCached`
- [ ] `ComponentKind` 等于 `BkWorFoliageCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `263614311390369`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `FoliageCached`

### `BkWorFoliageStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorFoliageStreamed`
- [ ] `ComponentKind` 等于 `BkWorFoliageStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `236571829856244`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `FoliageStreamed`

### `BkWorFoliageShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorFoliageShared`
- [ ] `ComponentKind` 等于 `BkWorFoliageShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `103100382988402`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `FoliageShared`

### `BkWorFoliageDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorFoliageDeterministic`
- [ ] `ComponentKind` 等于 `BkWorFoliageDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `242863845049936`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `FoliageDeterministic`

### `BkWorFoliageIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorFoliageIncremental`
- [ ] `ComponentKind` 等于 `BkWorFoliageIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `246520957933248`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `FoliageIncremental`

### `BkWorFoliageVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorFoliageVerified`
- [ ] `ComponentKind` 等于 `BkWorFoliageVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `254344233018054`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `FoliageVerified`

### `BkWorWaterCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWaterCompact`
- [ ] `ComponentKind` 等于 `BkWorWaterCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `22366754735451`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WaterCompact`

### `BkWorWaterFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWaterFast`
- [ ] `ComponentKind` 等于 `BkWorWaterFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `9351728932726`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WaterFast`

### `BkWorWaterPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWaterPooled`
- [ ] `ComponentKind` 等于 `BkWorWaterPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `167657958138109`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WaterPooled`

### `BkWorWaterBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWaterBatched`
- [ ] `ComponentKind` 等于 `BkWorWaterBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `161899725988558`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WaterBatched`

### `BkWorWaterCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWaterCached`
- [ ] `ComponentKind` 等于 `BkWorWaterCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `85886010086782`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WaterCached`

### `BkWorWaterStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWaterStreamed`
- [ ] `ComponentKind` 等于 `BkWorWaterStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `236010917923020`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WaterStreamed`

### `BkWorWaterShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWaterShared`
- [ ] `ComponentKind` 等于 `BkWorWaterShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `95025821240063`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WaterShared`

### `BkWorWaterDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWaterDeterministic`
- [ ] `ComponentKind` 等于 `BkWorWaterDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `121797956339455`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WaterDeterministic`

### `BkWorWaterIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWaterIncremental`
- [ ] `ComponentKind` 等于 `BkWorWaterIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `260789274460474`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WaterIncremental`

### `BkWorWaterVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorWaterVerified`
- [ ] `ComponentKind` 等于 `BkWorWaterVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `56185234870700`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `WaterVerified`

### `BkWorSkyCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSkyCompact`
- [ ] `ComponentKind` 等于 `BkWorSkyCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `34473878471618`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SkyCompact`

### `BkWorSkyFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSkyFast`
- [ ] `ComponentKind` 等于 `BkWorSkyFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `280871071876834`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SkyFast`

### `BkWorSkyPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSkyPooled`
- [ ] `ComponentKind` 等于 `BkWorSkyPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `168590749445595`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SkyPooled`

### `BkWorSkyBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSkyBatched`
- [ ] `ComponentKind` 等于 `BkWorSkyBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `187175845864931`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SkyBatched`

### `BkWorSkyCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSkyCached`
- [ ] `ComponentKind` 等于 `BkWorSkyCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `15395009828269`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SkyCached`

### `BkWorSkyStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSkyStreamed`
- [ ] `ComponentKind` 等于 `BkWorSkyStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `59024416230381`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SkyStreamed`

### `BkWorSkyShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSkyShared`
- [ ] `ComponentKind` 等于 `BkWorSkyShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `279654316756646`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SkyShared`

### `BkWorSkyDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSkyDeterministic`
- [ ] `ComponentKind` 等于 `BkWorSkyDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `44756151997372`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SkyDeterministic`

### `BkWorSkyIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSkyIncremental`
- [ ] `ComponentKind` 等于 `BkWorSkyIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `65039225615025`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SkyIncremental`

### `BkWorSkyVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSkyVerified`
- [ ] `ComponentKind` 等于 `BkWorSkyVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `51647780429141`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SkyVerified`

### `BkWorNavRegionCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorNavRegionCompact`
- [ ] `ComponentKind` 等于 `BkWorNavRegionCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `174050008112134`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `NavRegionCompact`

### `BkWorNavRegionFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorNavRegionFast`
- [ ] `ComponentKind` 等于 `BkWorNavRegionFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `267624512789522`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `NavRegionFast`

### `BkWorNavRegionPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorNavRegionPooled`
- [ ] `ComponentKind` 等于 `BkWorNavRegionPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `46854147425074`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `NavRegionPooled`

### `BkWorNavRegionBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorNavRegionBatched`
- [ ] `ComponentKind` 等于 `BkWorNavRegionBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `59521240944505`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `NavRegionBatched`

### `BkWorNavRegionCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorNavRegionCached`
- [ ] `ComponentKind` 等于 `BkWorNavRegionCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `107468091508556`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `NavRegionCached`

### `BkWorNavRegionStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorNavRegionStreamed`
- [ ] `ComponentKind` 等于 `BkWorNavRegionStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `49543546813054`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `NavRegionStreamed`

### `BkWorNavRegionShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorNavRegionShared`
- [ ] `ComponentKind` 等于 `BkWorNavRegionShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `55382485625818`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `NavRegionShared`

### `BkWorNavRegionDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorNavRegionDeterministic`
- [ ] `ComponentKind` 等于 `BkWorNavRegionDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `190876944841536`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `NavRegionDeterministic`

### `BkWorNavRegionIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorNavRegionIncremental`
- [ ] `ComponentKind` 等于 `BkWorNavRegionIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `150389697515201`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `NavRegionIncremental`

### `BkWorNavRegionVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorNavRegionVerified`
- [ ] `ComponentKind` 等于 `BkWorNavRegionVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `62968477613230`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `NavRegionVerified`

### `BkWorPortalCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPortalCompact`
- [ ] `ComponentKind` 等于 `BkWorPortalCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `139796034109785`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PortalCompact`

### `BkWorPortalFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPortalFast`
- [ ] `ComponentKind` 等于 `BkWorPortalFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `264247269191419`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PortalFast`

### `BkWorPortalPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPortalPooled`
- [ ] `ComponentKind` 等于 `BkWorPortalPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `228743125079829`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PortalPooled`

### `BkWorPortalBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPortalBatched`
- [ ] `ComponentKind` 等于 `BkWorPortalBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `202735662607140`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PortalBatched`

### `BkWorPortalCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPortalCached`
- [ ] `ComponentKind` 等于 `BkWorPortalCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `246214093697477`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PortalCached`

### `BkWorPortalStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPortalStreamed`
- [ ] `ComponentKind` 等于 `BkWorPortalStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `266519245672380`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PortalStreamed`

### `BkWorPortalShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPortalShared`
- [ ] `ComponentKind` 等于 `BkWorPortalShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `165143401198120`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PortalShared`

### `BkWorPortalDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPortalDeterministic`
- [ ] `ComponentKind` 等于 `BkWorPortalDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `225752852514648`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PortalDeterministic`

### `BkWorPortalIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPortalIncremental`
- [ ] `ComponentKind` 等于 `BkWorPortalIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `98132073766923`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PortalIncremental`

### `BkWorPortalVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPortalVerified`
- [ ] `ComponentKind` 等于 `BkWorPortalVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `137313280394335`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PortalVerified`

### `BkWorStreamingCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorStreamingCompact`
- [ ] `ComponentKind` 等于 `BkWorStreamingCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `81049341244504`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `StreamingCompact`

### `BkWorStreamingFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorStreamingFast`
- [ ] `ComponentKind` 等于 `BkWorStreamingFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `128439148358600`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `StreamingFast`

### `BkWorStreamingPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorStreamingPooled`
- [ ] `ComponentKind` 等于 `BkWorStreamingPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `276626267919004`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `StreamingPooled`

### `BkWorStreamingBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorStreamingBatched`
- [ ] `ComponentKind` 等于 `BkWorStreamingBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `77113925877339`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `StreamingBatched`

### `BkWorStreamingCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorStreamingCached`
- [ ] `ComponentKind` 等于 `BkWorStreamingCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `20910449296304`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `StreamingCached`

### `BkWorStreamingStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorStreamingStreamed`
- [ ] `ComponentKind` 等于 `BkWorStreamingStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `174762991523937`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `StreamingStreamed`

### `BkWorStreamingShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorStreamingShared`
- [ ] `ComponentKind` 等于 `BkWorStreamingShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `103821222234790`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `StreamingShared`

### `BkWorStreamingDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorStreamingDeterministic`
- [ ] `ComponentKind` 等于 `BkWorStreamingDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `105717242599599`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `StreamingDeterministic`

### `BkWorStreamingIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorStreamingIncremental`
- [ ] `ComponentKind` 等于 `BkWorStreamingIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `227817483276544`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `StreamingIncremental`

### `BkWorStreamingVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorStreamingVerified`
- [ ] `ComponentKind` 等于 `BkWorStreamingVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `275430856742268`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `StreamingVerified`

### `BkWorLightProbeCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLightProbeCompact`
- [ ] `ComponentKind` 等于 `BkWorLightProbeCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `272167753656034`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LightProbeCompact`

### `BkWorLightProbeFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLightProbeFast`
- [ ] `ComponentKind` 等于 `BkWorLightProbeFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `178841134738592`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LightProbeFast`

### `BkWorLightProbePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLightProbePooled`
- [ ] `ComponentKind` 等于 `BkWorLightProbePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `134783943935651`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LightProbePooled`

### `BkWorLightProbeBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLightProbeBatched`
- [ ] `ComponentKind` 等于 `BkWorLightProbeBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `215692319356951`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LightProbeBatched`

### `BkWorLightProbeCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLightProbeCached`
- [ ] `ComponentKind` 等于 `BkWorLightProbeCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `194986347228539`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LightProbeCached`

### `BkWorLightProbeStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLightProbeStreamed`
- [ ] `ComponentKind` 等于 `BkWorLightProbeStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `100205258349996`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LightProbeStreamed`

### `BkWorLightProbeShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLightProbeShared`
- [ ] `ComponentKind` 等于 `BkWorLightProbeShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `154132562308821`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LightProbeShared`

### `BkWorLightProbeDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLightProbeDeterministic`
- [ ] `ComponentKind` 等于 `BkWorLightProbeDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `9145543945046`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LightProbeDeterministic`

### `BkWorLightProbeIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLightProbeIncremental`
- [ ] `ComponentKind` 等于 `BkWorLightProbeIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `40315253491924`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LightProbeIncremental`

### `BkWorLightProbeVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLightProbeVerified`
- [ ] `ComponentKind` 等于 `BkWorLightProbeVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `153614454321783`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LightProbeVerified`

### `BkWorZoneCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorZoneCompact`
- [ ] `ComponentKind` 等于 `BkWorZoneCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `76629436026925`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ZoneCompact`

### `BkWorZoneFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorZoneFast`
- [ ] `ComponentKind` 等于 `BkWorZoneFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `97407397701880`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ZoneFast`

### `BkWorZonePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorZonePooled`
- [ ] `ComponentKind` 等于 `BkWorZonePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `241984335052670`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ZonePooled`

### `BkWorZoneBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorZoneBatched`
- [ ] `ComponentKind` 等于 `BkWorZoneBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `33560878854489`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ZoneBatched`

### `BkWorZoneCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorZoneCached`
- [ ] `ComponentKind` 等于 `BkWorZoneCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `273136844850798`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ZoneCached`

### `BkWorZoneStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorZoneStreamed`
- [ ] `ComponentKind` 等于 `BkWorZoneStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `251796118209038`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ZoneStreamed`

### `BkWorZoneShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorZoneShared`
- [ ] `ComponentKind` 等于 `BkWorZoneShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `187843308835769`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ZoneShared`

### `BkWorZoneDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorZoneDeterministic`
- [ ] `ComponentKind` 等于 `BkWorZoneDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `239088277263922`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ZoneDeterministic`

### `BkWorZoneIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorZoneIncremental`
- [ ] `ComponentKind` 等于 `BkWorZoneIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `239013154511470`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ZoneIncremental`

### `BkWorZoneVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorZoneVerified`
- [ ] `ComponentKind` 等于 `BkWorZoneVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `63473881606502`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ZoneVerified`

### `BkWorLandmarkCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLandmarkCompact`
- [ ] `ComponentKind` 等于 `BkWorLandmarkCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `54568887568546`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LandmarkCompact`

### `BkWorLandmarkFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLandmarkFast`
- [ ] `ComponentKind` 等于 `BkWorLandmarkFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `253641800668832`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LandmarkFast`

### `BkWorLandmarkPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLandmarkPooled`
- [ ] `ComponentKind` 等于 `BkWorLandmarkPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `205980782835430`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LandmarkPooled`

### `BkWorLandmarkBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLandmarkBatched`
- [ ] `ComponentKind` 等于 `BkWorLandmarkBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `40412802162502`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LandmarkBatched`

### `BkWorLandmarkCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLandmarkCached`
- [ ] `ComponentKind` 等于 `BkWorLandmarkCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `67431390933942`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LandmarkCached`

### `BkWorLandmarkStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLandmarkStreamed`
- [ ] `ComponentKind` 等于 `BkWorLandmarkStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `36532261984238`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LandmarkStreamed`

### `BkWorLandmarkShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLandmarkShared`
- [ ] `ComponentKind` 等于 `BkWorLandmarkShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `239458400942512`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LandmarkShared`

### `BkWorLandmarkDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLandmarkDeterministic`
- [ ] `ComponentKind` 等于 `BkWorLandmarkDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `175237185665740`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LandmarkDeterministic`

### `BkWorLandmarkIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLandmarkIncremental`
- [ ] `ComponentKind` 等于 `BkWorLandmarkIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `73749762493107`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LandmarkIncremental`

### `BkWorLandmarkVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorLandmarkVerified`
- [ ] `ComponentKind` 等于 `BkWorLandmarkVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `1584448140074`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `LandmarkVerified`

### `BkWorResourceCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorResourceCompact`
- [ ] `ComponentKind` 等于 `BkWorResourceCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `219245110683536`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ResourceCompact`

### `BkWorResourceFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorResourceFast`
- [ ] `ComponentKind` 等于 `BkWorResourceFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `146425354502254`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ResourceFast`

### `BkWorResourcePooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorResourcePooled`
- [ ] `ComponentKind` 等于 `BkWorResourcePooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `115970792264857`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ResourcePooled`

### `BkWorResourceBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorResourceBatched`
- [ ] `ComponentKind` 等于 `BkWorResourceBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `264421459224030`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ResourceBatched`

### `BkWorResourceCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorResourceCached`
- [ ] `ComponentKind` 等于 `BkWorResourceCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `108223092566730`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ResourceCached`

### `BkWorResourceStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorResourceStreamed`
- [ ] `ComponentKind` 等于 `BkWorResourceStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `259546048967036`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ResourceStreamed`

### `BkWorResourceShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorResourceShared`
- [ ] `ComponentKind` 等于 `BkWorResourceShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `208767015444728`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ResourceShared`

### `BkWorResourceDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorResourceDeterministic`
- [ ] `ComponentKind` 等于 `BkWorResourceDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `200921697410544`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ResourceDeterministic`

### `BkWorResourceIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorResourceIncremental`
- [ ] `ComponentKind` 等于 `BkWorResourceIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `10505057897536`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ResourceIncremental`

### `BkWorResourceVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorResourceVerified`
- [ ] `ComponentKind` 等于 `BkWorResourceVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `171015155608285`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `ResourceVerified`

### `BkWorSettlementCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSettlementCompact`
- [ ] `ComponentKind` 等于 `BkWorSettlementCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `202142308433033`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SettlementCompact`

### `BkWorSettlementFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSettlementFast`
- [ ] `ComponentKind` 等于 `BkWorSettlementFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `171451799792062`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SettlementFast`

### `BkWorSettlementPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSettlementPooled`
- [ ] `ComponentKind` 等于 `BkWorSettlementPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `23260554652792`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SettlementPooled`

### `BkWorSettlementBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSettlementBatched`
- [ ] `ComponentKind` 等于 `BkWorSettlementBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `248429975794628`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SettlementBatched`

### `BkWorSettlementCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSettlementCached`
- [ ] `ComponentKind` 等于 `BkWorSettlementCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `47836077664978`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SettlementCached`

### `BkWorSettlementStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSettlementStreamed`
- [ ] `ComponentKind` 等于 `BkWorSettlementStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `44371945715517`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SettlementStreamed`

### `BkWorSettlementShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSettlementShared`
- [ ] `ComponentKind` 等于 `BkWorSettlementShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `55109389199716`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SettlementShared`

### `BkWorSettlementDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSettlementDeterministic`
- [ ] `ComponentKind` 等于 `BkWorSettlementDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `48607044404611`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SettlementDeterministic`

### `BkWorSettlementIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSettlementIncremental`
- [ ] `ComponentKind` 等于 `BkWorSettlementIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `16166027204036`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SettlementIncremental`

### `BkWorSettlementVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSettlementVerified`
- [ ] `ComponentKind` 等于 `BkWorSettlementVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `248786756233580`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SettlementVerified`

### `BkWorPathCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPathCompact`
- [ ] `ComponentKind` 等于 `BkWorPathCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `95765071572811`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PathCompact`

### `BkWorPathFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPathFast`
- [ ] `ComponentKind` 等于 `BkWorPathFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `77560914473130`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PathFast`

### `BkWorPathPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPathPooled`
- [ ] `ComponentKind` 等于 `BkWorPathPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `26771511116134`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PathPooled`

### `BkWorPathBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPathBatched`
- [ ] `ComponentKind` 等于 `BkWorPathBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `235300502197817`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PathBatched`

### `BkWorPathCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPathCached`
- [ ] `ComponentKind` 等于 `BkWorPathCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `61159394398771`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PathCached`

### `BkWorPathStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPathStreamed`
- [ ] `ComponentKind` 等于 `BkWorPathStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `229254282205313`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PathStreamed`

### `BkWorPathShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPathShared`
- [ ] `ComponentKind` 等于 `BkWorPathShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `4834449806798`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PathShared`

### `BkWorPathDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPathDeterministic`
- [ ] `ComponentKind` 等于 `BkWorPathDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `151050041986738`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PathDeterministic`

### `BkWorPathIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPathIncremental`
- [ ] `ComponentKind` 等于 `BkWorPathIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `66275497318808`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PathIncremental`

### `BkWorPathVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorPathVerified`
- [ ] `ComponentKind` 等于 `BkWorPathVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `1947817771392`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `PathVerified`

### `BkWorBoundaryCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBoundaryCompact`
- [ ] `ComponentKind` 等于 `BkWorBoundaryCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `197813710679505`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BoundaryCompact`

### `BkWorBoundaryFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBoundaryFast`
- [ ] `ComponentKind` 等于 `BkWorBoundaryFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `212292657617839`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BoundaryFast`

### `BkWorBoundaryPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBoundaryPooled`
- [ ] `ComponentKind` 等于 `BkWorBoundaryPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `153329212403036`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BoundaryPooled`

### `BkWorBoundaryBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBoundaryBatched`
- [ ] `ComponentKind` 等于 `BkWorBoundaryBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `92284371640389`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BoundaryBatched`

### `BkWorBoundaryCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBoundaryCached`
- [ ] `ComponentKind` 等于 `BkWorBoundaryCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `86052634364552`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BoundaryCached`

### `BkWorBoundaryStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBoundaryStreamed`
- [ ] `ComponentKind` 等于 `BkWorBoundaryStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `104003810779632`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BoundaryStreamed`

### `BkWorBoundaryShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBoundaryShared`
- [ ] `ComponentKind` 等于 `BkWorBoundaryShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `43971533590742`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BoundaryShared`

### `BkWorBoundaryDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBoundaryDeterministic`
- [ ] `ComponentKind` 等于 `BkWorBoundaryDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `105739905791750`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BoundaryDeterministic`

### `BkWorBoundaryIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBoundaryIncremental`
- [ ] `ComponentKind` 等于 `BkWorBoundaryIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `106967981298816`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BoundaryIncremental`

### `BkWorBoundaryVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorBoundaryVerified`
- [ ] `ComponentKind` 等于 `BkWorBoundaryVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `211160061264519`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `BoundaryVerified`

### `BkWorSeedCompact`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSeedCompact`
- [ ] `ComponentKind` 等于 `BkWorSeedCompact`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `81/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「紧凑布局」策略
- [ ] 目录 Hash 为 `202685192619814`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 81
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SeedCompact`

### `BkWorSeedFast`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSeedFast`
- [ ] `ComponentKind` 等于 `BkWorSeedFast`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `75/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] 序列化键 `Enabled` 的默认值为 `true`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「热路径优先」策略
- [ ] 目录 Hash 为 `114896097255934`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 75
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SeedFast`

### `BkWorSeedPooled`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSeedPooled`
- [ ] `ComponentKind` 等于 `BkWorSeedPooled`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `84/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Seed` 的默认值为 `0`，校验范围 0 .. 1073741824
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「池化复用」策略
- [ ] 目录 Hash 为 `35469267718177`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 84
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SeedPooled`

### `BkWorSeedBatched`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSeedBatched`
- [ ] `ComponentKind` 等于 `BkWorSeedBatched`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `64/88/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「批处理」策略
- [ ] 目录 Hash 为 `232137496729809`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 64
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SeedBatched`

### `BkWorSeedCached`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSeedCached`
- [ ] `ComponentKind` 等于 `BkWorSeedCached`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `100/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Version` 的默认值为 `1`，校验范围 0 .. 65535
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「缓存结果」策略
- [ ] 目录 Hash 为 `21791503593251`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 100
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SeedCached`

### `BkWorSeedStreamed`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSeedStreamed`
- [ ] `ComponentKind` 等于 `BkWorSeedStreamed`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `101/88/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「流式加载」策略
- [ ] 目录 Hash 为 `189861918188167`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 101
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SeedStreamed`

### `BkWorSeedShared`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSeedShared`
- [ ] `ComponentKind` 等于 `BkWorSeedShared`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `69/80/0`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「共享配置」策略
- [ ] 目录 Hash 为 `103457597494368`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 69
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SeedShared`

### `BkWorSeedDeterministic`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSeedDeterministic`
- [ ] `ComponentKind` 等于 `BkWorSeedDeterministic`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `90/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Density` 的默认值为 `0.5f`，校验范围 0f .. 1f
- [ ] 序列化键 `Quality` 的默认值为 `2`，校验范围 0 .. 4
- [ ] 序列化键 `Size` 的默认值为 `64f`，校验范围 0f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「确定性」策略
- [ ] 目录 Hash 为 `274199901865406`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 90
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SeedDeterministic`

### `BkWorSeedIncremental`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSeedIncremental`
- [ ] `ComponentKind` 等于 `BkWorSeedIncremental`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `71/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 7 个范围/长度约束
- [ ] 序列化键 `Budget` 的默认值为 `16`，校验范围 1 .. 65535
- [ ] 序列化键 `Level` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] 序列化键 `Priority` 的默认值为 `0`，校验范围 0 .. 1024
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「增量更新」策略
- [ ] 目录 Hash 为 `40902689707290`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 71
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SeedIncremental`

### `BkWorSeedVerified`

- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/WorldBricks*.cs`，类型 `YamaEngine.Bricks.World.BkWorSeedVerified`
- [ ] `ComponentKind` 等于 `BkWorSeedVerified`
- [ ] `FieldCount` 等于 7
- [ ] `EstimateCost` 等于 `116/80/24`
- [ ] 默认值共 7 项，与 `CATALOG.json` 一致
- [ ] `Validate` 覆盖 6 个范围/长度约束
- [ ] 序列化键 `Radius` 的默认值为 `128f`，校验范围 0f .. 1e6f
- [ ] 序列化键 `Tag` 的默认值为 `""`，校验范围 0 .. 0
- [ ] 序列化键 `Height` 的默认值为 `0f`，校验范围 -1e6f .. 1e6f
- [ ] `Clone` 不与原实例共享 Owner 与字段引用
- [ ] `ApplyStrategy` 体现「强校验」策略
- [ ] 目录 Hash 为 `250628788719317`
- [ ] `docs/brick-kit/budget/World.md` 中登记 ticks 为 116
- [ ] `docs/brick-kit/recipes/World.md` 中存在场景 `SeedVerified`

