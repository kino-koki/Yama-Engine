# 组件目录 · Rendering

> 200 个组件，命名空间 `YamaEngine.Bricks.Rendering`。

> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；
> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。
> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。

---

## 本域组件索引

| # | 组件 | 概念 | 变体 | 登记 ticks |
| ---: | --- | --- | --- | ---: |
| 1 | `BkRenMeshCompact` | Mesh | 紧凑布局 | 69 |
| 2 | `BkRenMeshFast` | Mesh | 热路径优先 | 77 |
| 3 | `BkRenMeshPooled` | Mesh | 池化复用 | 91 |
| 4 | `BkRenMeshBatched` | Mesh | 批处理 | 75 |
| 5 | `BkRenMeshCached` | Mesh | 缓存结果 | 95 |
| 6 | `BkRenMeshStreamed` | Mesh | 流式加载 | 99 |
| 7 | `BkRenMeshShared` | Mesh | 共享配置 | 64 |
| 8 | `BkRenMeshDeterministic` | Mesh | 确定性 | 77 |
| 9 | `BkRenMeshIncremental` | Mesh | 增量更新 | 75 |
| 10 | `BkRenMeshVerified` | Mesh | 强校验 | 119 |
| 11 | `BkRenMaterialCompact` | Material | 紧凑布局 | 69 |
| 12 | `BkRenMaterialFast` | Material | 热路径优先 | 77 |
| 13 | `BkRenMaterialPooled` | Material | 池化复用 | 91 |
| 14 | `BkRenMaterialBatched` | Material | 批处理 | 75 |
| 15 | `BkRenMaterialCached` | Material | 缓存结果 | 95 |
| 16 | `BkRenMaterialStreamed` | Material | 流式加载 | 99 |
| 17 | `BkRenMaterialShared` | Material | 共享配置 | 64 |
| 18 | `BkRenMaterialDeterministic` | Material | 确定性 | 77 |
| 19 | `BkRenMaterialIncremental` | Material | 增量更新 | 75 |
| 20 | `BkRenMaterialVerified` | Material | 强校验 | 119 |
| 21 | `BkRenShaderCompact` | Shader | 紧凑布局 | 69 |
| 22 | `BkRenShaderFast` | Shader | 热路径优先 | 77 |
| 23 | `BkRenShaderPooled` | Shader | 池化复用 | 91 |
| 24 | `BkRenShaderBatched` | Shader | 批处理 | 75 |
| 25 | `BkRenShaderCached` | Shader | 缓存结果 | 95 |
| 26 | `BkRenShaderStreamed` | Shader | 流式加载 | 99 |
| 27 | `BkRenShaderShared` | Shader | 共享配置 | 64 |
| 28 | `BkRenShaderDeterministic` | Shader | 确定性 | 77 |
| 29 | `BkRenShaderIncremental` | Shader | 增量更新 | 75 |
| 30 | `BkRenShaderVerified` | Shader | 强校验 | 119 |
| 31 | `BkRenTextureCompact` | Texture | 紧凑布局 | 69 |
| 32 | `BkRenTextureFast` | Texture | 热路径优先 | 77 |
| 33 | `BkRenTexturePooled` | Texture | 池化复用 | 91 |
| 34 | `BkRenTextureBatched` | Texture | 批处理 | 75 |
| 35 | `BkRenTextureCached` | Texture | 缓存结果 | 95 |
| 36 | `BkRenTextureStreamed` | Texture | 流式加载 | 99 |
| 37 | `BkRenTextureShared` | Texture | 共享配置 | 64 |
| 38 | `BkRenTextureDeterministic` | Texture | 确定性 | 77 |
| 39 | `BkRenTextureIncremental` | Texture | 增量更新 | 75 |
| 40 | `BkRenTextureVerified` | Texture | 强校验 | 119 |
| 41 | `BkRenCullingCompact` | Culling | 紧凑布局 | 69 |
| 42 | `BkRenCullingFast` | Culling | 热路径优先 | 77 |
| 43 | `BkRenCullingPooled` | Culling | 池化复用 | 91 |
| 44 | `BkRenCullingBatched` | Culling | 批处理 | 75 |
| 45 | `BkRenCullingCached` | Culling | 缓存结果 | 95 |
| 46 | `BkRenCullingStreamed` | Culling | 流式加载 | 99 |
| 47 | `BkRenCullingShared` | Culling | 共享配置 | 64 |
| 48 | `BkRenCullingDeterministic` | Culling | 确定性 | 77 |
| 49 | `BkRenCullingIncremental` | Culling | 增量更新 | 75 |
| 50 | `BkRenCullingVerified` | Culling | 强校验 | 119 |
| 51 | `BkRenLightmapCompact` | Lightmap | 紧凑布局 | 69 |
| 52 | `BkRenLightmapFast` | Lightmap | 热路径优先 | 77 |
| 53 | `BkRenLightmapPooled` | Lightmap | 池化复用 | 91 |
| 54 | `BkRenLightmapBatched` | Lightmap | 批处理 | 75 |
| 55 | `BkRenLightmapCached` | Lightmap | 缓存结果 | 95 |
| 56 | `BkRenLightmapStreamed` | Lightmap | 流式加载 | 99 |
| 57 | `BkRenLightmapShared` | Lightmap | 共享配置 | 64 |
| 58 | `BkRenLightmapDeterministic` | Lightmap | 确定性 | 77 |
| 59 | `BkRenLightmapIncremental` | Lightmap | 增量更新 | 75 |
| 60 | `BkRenLightmapVerified` | Lightmap | 强校验 | 119 |
| 61 | `BkRenShadowCompact` | Shadow | 紧凑布局 | 69 |
| 62 | `BkRenShadowFast` | Shadow | 热路径优先 | 77 |
| 63 | `BkRenShadowPooled` | Shadow | 池化复用 | 91 |
| 64 | `BkRenShadowBatched` | Shadow | 批处理 | 75 |
| 65 | `BkRenShadowCached` | Shadow | 缓存结果 | 95 |
| 66 | `BkRenShadowStreamed` | Shadow | 流式加载 | 99 |
| 67 | `BkRenShadowShared` | Shadow | 共享配置 | 64 |
| 68 | `BkRenShadowDeterministic` | Shadow | 确定性 | 77 |
| 69 | `BkRenShadowIncremental` | Shadow | 增量更新 | 75 |
| 70 | `BkRenShadowVerified` | Shadow | 强校验 | 119 |
| 71 | `BkRenReflectionCompact` | Reflection | 紧凑布局 | 69 |
| 72 | `BkRenReflectionFast` | Reflection | 热路径优先 | 77 |
| 73 | `BkRenReflectionPooled` | Reflection | 池化复用 | 91 |
| 74 | `BkRenReflectionBatched` | Reflection | 批处理 | 75 |
| 75 | `BkRenReflectionCached` | Reflection | 缓存结果 | 95 |
| 76 | `BkRenReflectionStreamed` | Reflection | 流式加载 | 99 |
| 77 | `BkRenReflectionShared` | Reflection | 共享配置 | 64 |
| 78 | `BkRenReflectionDeterministic` | Reflection | 确定性 | 77 |
| 79 | `BkRenReflectionIncremental` | Reflection | 增量更新 | 75 |
| 80 | `BkRenReflectionVerified` | Reflection | 强校验 | 119 |
| 81 | `BkRenFogVolumeCompact` | FogVolume | 紧凑布局 | 69 |
| 82 | `BkRenFogVolumeFast` | FogVolume | 热路径优先 | 77 |
| 83 | `BkRenFogVolumePooled` | FogVolume | 池化复用 | 91 |
| 84 | `BkRenFogVolumeBatched` | FogVolume | 批处理 | 75 |
| 85 | `BkRenFogVolumeCached` | FogVolume | 缓存结果 | 95 |
| 86 | `BkRenFogVolumeStreamed` | FogVolume | 流式加载 | 99 |
| 87 | `BkRenFogVolumeShared` | FogVolume | 共享配置 | 64 |
| 88 | `BkRenFogVolumeDeterministic` | FogVolume | 确定性 | 77 |
| 89 | `BkRenFogVolumeIncremental` | FogVolume | 增量更新 | 75 |
| 90 | `BkRenFogVolumeVerified` | FogVolume | 强校验 | 119 |
| 91 | `BkRenDecalCompact` | Decal | 紧凑布局 | 69 |
| 92 | `BkRenDecalFast` | Decal | 热路径优先 | 77 |
| 93 | `BkRenDecalPooled` | Decal | 池化复用 | 91 |
| 94 | `BkRenDecalBatched` | Decal | 批处理 | 75 |
| 95 | `BkRenDecalCached` | Decal | 缓存结果 | 95 |
| 96 | `BkRenDecalStreamed` | Decal | 流式加载 | 99 |
| 97 | `BkRenDecalShared` | Decal | 共享配置 | 64 |
| 98 | `BkRenDecalDeterministic` | Decal | 确定性 | 77 |
| 99 | `BkRenDecalIncremental` | Decal | 增量更新 | 75 |
| 100 | `BkRenDecalVerified` | Decal | 强校验 | 119 |
| 101 | `BkRenSpriteCompact` | Sprite | 紧凑布局 | 69 |
| 102 | `BkRenSpriteFast` | Sprite | 热路径优先 | 77 |
| 103 | `BkRenSpritePooled` | Sprite | 池化复用 | 91 |
| 104 | `BkRenSpriteBatched` | Sprite | 批处理 | 75 |
| 105 | `BkRenSpriteCached` | Sprite | 缓存结果 | 95 |
| 106 | `BkRenSpriteStreamed` | Sprite | 流式加载 | 99 |
| 107 | `BkRenSpriteShared` | Sprite | 共享配置 | 64 |
| 108 | `BkRenSpriteDeterministic` | Sprite | 确定性 | 77 |
| 109 | `BkRenSpriteIncremental` | Sprite | 增量更新 | 75 |
| 110 | `BkRenSpriteVerified` | Sprite | 强校验 | 119 |
| 111 | `BkRenSplatCompact` | Splat | 紧凑布局 | 69 |
| 112 | `BkRenSplatFast` | Splat | 热路径优先 | 77 |
| 113 | `BkRenSplatPooled` | Splat | 池化复用 | 91 |
| 114 | `BkRenSplatBatched` | Splat | 批处理 | 75 |
| 115 | `BkRenSplatCached` | Splat | 缓存结果 | 95 |
| 116 | `BkRenSplatStreamed` | Splat | 流式加载 | 99 |
| 117 | `BkRenSplatShared` | Splat | 共享配置 | 64 |
| 118 | `BkRenSplatDeterministic` | Splat | 确定性 | 77 |
| 119 | `BkRenSplatIncremental` | Splat | 增量更新 | 75 |
| 120 | `BkRenSplatVerified` | Splat | 强校验 | 119 |
| 121 | `BkRenLodCompact` | Lod | 紧凑布局 | 69 |
| 122 | `BkRenLodFast` | Lod | 热路径优先 | 77 |
| 123 | `BkRenLodPooled` | Lod | 池化复用 | 91 |
| 124 | `BkRenLodBatched` | Lod | 批处理 | 75 |
| 125 | `BkRenLodCached` | Lod | 缓存结果 | 95 |
| 126 | `BkRenLodStreamed` | Lod | 流式加载 | 99 |
| 127 | `BkRenLodShared` | Lod | 共享配置 | 64 |
| 128 | `BkRenLodDeterministic` | Lod | 确定性 | 77 |
| 129 | `BkRenLodIncremental` | Lod | 增量更新 | 75 |
| 130 | `BkRenLodVerified` | Lod | 强校验 | 119 |
| 131 | `BkRenOcclusionCompact` | Occlusion | 紧凑布局 | 69 |
| 132 | `BkRenOcclusionFast` | Occlusion | 热路径优先 | 77 |
| 133 | `BkRenOcclusionPooled` | Occlusion | 池化复用 | 91 |
| 134 | `BkRenOcclusionBatched` | Occlusion | 批处理 | 75 |
| 135 | `BkRenOcclusionCached` | Occlusion | 缓存结果 | 95 |
| 136 | `BkRenOcclusionStreamed` | Occlusion | 流式加载 | 99 |
| 137 | `BkRenOcclusionShared` | Occlusion | 共享配置 | 64 |
| 138 | `BkRenOcclusionDeterministic` | Occlusion | 确定性 | 77 |
| 139 | `BkRenOcclusionIncremental` | Occlusion | 增量更新 | 75 |
| 140 | `BkRenOcclusionVerified` | Occlusion | 强校验 | 119 |
| 141 | `BkRenTessellationCompact` | Tessellation | 紧凑布局 | 69 |
| 142 | `BkRenTessellationFast` | Tessellation | 热路径优先 | 77 |
| 143 | `BkRenTessellationPooled` | Tessellation | 池化复用 | 91 |
| 144 | `BkRenTessellationBatched` | Tessellation | 批处理 | 75 |
| 145 | `BkRenTessellationCached` | Tessellation | 缓存结果 | 95 |
| 146 | `BkRenTessellationStreamed` | Tessellation | 流式加载 | 99 |
| 147 | `BkRenTessellationShared` | Tessellation | 共享配置 | 64 |
| 148 | `BkRenTessellationDeterministic` | Tessellation | 确定性 | 77 |
| 149 | `BkRenTessellationIncremental` | Tessellation | 增量更新 | 75 |
| 150 | `BkRenTessellationVerified` | Tessellation | 强校验 | 119 |
| 151 | `BkRenBillboardCompact` | Billboard | 紧凑布局 | 69 |
| 152 | `BkRenBillboardFast` | Billboard | 热路径优先 | 77 |
| 153 | `BkRenBillboardPooled` | Billboard | 池化复用 | 91 |
| 154 | `BkRenBillboardBatched` | Billboard | 批处理 | 75 |
| 155 | `BkRenBillboardCached` | Billboard | 缓存结果 | 95 |
| 156 | `BkRenBillboardStreamed` | Billboard | 流式加载 | 99 |
| 157 | `BkRenBillboardShared` | Billboard | 共享配置 | 64 |
| 158 | `BkRenBillboardDeterministic` | Billboard | 确定性 | 77 |
| 159 | `BkRenBillboardIncremental` | Billboard | 增量更新 | 75 |
| 160 | `BkRenBillboardVerified` | Billboard | 强校验 | 119 |
| 161 | `BkRenTrailCompact` | Trail | 紧凑布局 | 69 |
| 162 | `BkRenTrailFast` | Trail | 热路径优先 | 77 |
| 163 | `BkRenTrailPooled` | Trail | 池化复用 | 91 |
| 164 | `BkRenTrailBatched` | Trail | 批处理 | 75 |
| 165 | `BkRenTrailCached` | Trail | 缓存结果 | 95 |
| 166 | `BkRenTrailStreamed` | Trail | 流式加载 | 99 |
| 167 | `BkRenTrailShared` | Trail | 共享配置 | 64 |
| 168 | `BkRenTrailDeterministic` | Trail | 确定性 | 77 |
| 169 | `BkRenTrailIncremental` | Trail | 增量更新 | 75 |
| 170 | `BkRenTrailVerified` | Trail | 强校验 | 119 |
| 171 | `BkRenOutlineCompact` | Outline | 紧凑布局 | 69 |
| 172 | `BkRenOutlineFast` | Outline | 热路径优先 | 77 |
| 173 | `BkRenOutlinePooled` | Outline | 池化复用 | 91 |
| 174 | `BkRenOutlineBatched` | Outline | 批处理 | 75 |
| 175 | `BkRenOutlineCached` | Outline | 缓存结果 | 95 |
| 176 | `BkRenOutlineStreamed` | Outline | 流式加载 | 99 |
| 177 | `BkRenOutlineShared` | Outline | 共享配置 | 64 |
| 178 | `BkRenOutlineDeterministic` | Outline | 确定性 | 77 |
| 179 | `BkRenOutlineIncremental` | Outline | 增量更新 | 75 |
| 180 | `BkRenOutlineVerified` | Outline | 强校验 | 119 |
| 181 | `BkRenTransparencyCompact` | Transparency | 紧凑布局 | 69 |
| 182 | `BkRenTransparencyFast` | Transparency | 热路径优先 | 77 |
| 183 | `BkRenTransparencyPooled` | Transparency | 池化复用 | 91 |
| 184 | `BkRenTransparencyBatched` | Transparency | 批处理 | 75 |
| 185 | `BkRenTransparencyCached` | Transparency | 缓存结果 | 95 |
| 186 | `BkRenTransparencyStreamed` | Transparency | 流式加载 | 99 |
| 187 | `BkRenTransparencyShared` | Transparency | 共享配置 | 64 |
| 188 | `BkRenTransparencyDeterministic` | Transparency | 确定性 | 77 |
| 189 | `BkRenTransparencyIncremental` | Transparency | 增量更新 | 75 |
| 190 | `BkRenTransparencyVerified` | Transparency | 强校验 | 119 |
| 191 | `BkRenTonemapCompact` | Tonemap | 紧凑布局 | 69 |
| 192 | `BkRenTonemapFast` | Tonemap | 热路径优先 | 77 |
| 193 | `BkRenTonemapPooled` | Tonemap | 池化复用 | 91 |
| 194 | `BkRenTonemapBatched` | Tonemap | 批处理 | 75 |
| 195 | `BkRenTonemapCached` | Tonemap | 缓存结果 | 95 |
| 196 | `BkRenTonemapStreamed` | Tonemap | 流式加载 | 99 |
| 197 | `BkRenTonemapShared` | Tonemap | 共享配置 | 64 |
| 198 | `BkRenTonemapDeterministic` | Tonemap | 确定性 | 77 |
| 199 | `BkRenTonemapIncremental` | Tonemap | 增量更新 | 75 |
| 200 | `BkRenTonemapVerified` | Tonemap | 强校验 | 119 |

## 逐组件规格

### `BkRenMeshCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Mesh / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`278369298166163`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMeshCompact
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMeshFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Mesh / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`3729433079657`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMeshFast
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMeshPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Mesh / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`34333390824196`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMeshPooled
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMeshBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Mesh / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`29392136246684`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMeshBatched
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMeshCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Mesh / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`94555057131745`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMeshCached
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMeshStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Mesh / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`213483624060833`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMeshStreamed
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMeshShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Mesh / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`3489172444681`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMeshShared
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMeshDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Mesh / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`275550007123747`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMeshDeterministic
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMeshIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Mesh / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`220376533117399`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMeshIncremental
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMeshVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Mesh / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`218444047329417`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMeshVerified
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMaterialCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Material / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`68479497694480`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMaterialCompact
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMaterialFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Material / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`31790052448872`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMaterialFast
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMaterialPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Material / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`210055346401189`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMaterialPooled
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMaterialBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Material / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`178524127989950`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMaterialBatched
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMaterialCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Material / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`62329170790288`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMaterialCached
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMaterialStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Material / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`163167243228551`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMaterialStreamed
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMaterialShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Material / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`235156956190031`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMaterialShared
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMaterialDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Material / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`29593623926301`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMaterialDeterministic
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMaterialIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Material / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`11604588750291`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMaterialIncremental
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenMaterialVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Material / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`94063332239763`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenMaterialVerified
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShaderCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shader / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`168260080992051`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShaderCompact
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShaderFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shader / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`104692362456881`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShaderFast
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShaderPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shader / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`90774111404395`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShaderPooled
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShaderBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shader / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`95792718782340`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShaderBatched
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShaderCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shader / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`61951962677529`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShaderCached
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShaderStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shader / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`125548987455320`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShaderStreamed
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShaderShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shader / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`49909804603969`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShaderShared
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShaderDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shader / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`241421251528576`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShaderDeterministic
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShaderIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shader / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`250599316539977`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShaderIncremental
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShaderVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shader / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`222236849052483`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShaderVerified
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTextureCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Texture / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`193263877998966`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTextureCompact
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTextureFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Texture / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`78614724563516`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTextureFast
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTexturePooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Texture / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`224280807566774`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTexturePooled
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTextureBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Texture / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`261836436253457`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTextureBatched
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTextureCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Texture / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`60619377213404`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTextureCached
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTextureStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Texture / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`70576193402220`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTextureStreamed
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTextureShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Texture / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`211882652498290`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTextureShared
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTextureDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Texture / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`225301533815193`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTextureDeterministic
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTextureIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Texture / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`147786310945628`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTextureIncremental
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTextureVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Texture / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`128022009920092`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTextureVerified
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenCullingCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Culling / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`249418201668396`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenCullingCompact
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenCullingFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Culling / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`5362346244278`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenCullingFast
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenCullingPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Culling / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`272641938950821`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenCullingPooled
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenCullingBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Culling / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`158613674783618`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenCullingBatched
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenCullingCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Culling / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`99823484081988`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenCullingCached
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenCullingStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Culling / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`237742185071036`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenCullingStreamed
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenCullingShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Culling / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`202111746564985`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenCullingShared
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenCullingDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Culling / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`154779808539747`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenCullingDeterministic
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenCullingIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Culling / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23298886197499`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenCullingIncremental
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenCullingVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Culling / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`132892996320381`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenCullingVerified
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLightmapCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lightmap / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`107674409617782`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLightmapCompact
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLightmapFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lightmap / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`259816104935669`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLightmapFast
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLightmapPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lightmap / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`273559248844009`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLightmapPooled
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLightmapBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lightmap / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`230512374211888`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLightmapBatched
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLightmapCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lightmap / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`146058407714240`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLightmapCached
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLightmapStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lightmap / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`278136590051026`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLightmapStreamed
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLightmapShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lightmap / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`100213263984903`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLightmapShared
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLightmapDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lightmap / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`57381356435222`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLightmapDeterministic
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLightmapIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lightmap / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`95995200297875`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLightmapIncremental
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLightmapVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lightmap / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`197977966880659`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLightmapVerified
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShadowCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shadow / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`18051932552118`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShadowCompact
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShadowFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shadow / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`35742096560657`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShadowFast
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShadowPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shadow / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`59515363072761`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShadowPooled
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShadowBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shadow / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`270708569616418`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShadowBatched
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShadowCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shadow / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`156242390650912`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShadowCached
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShadowStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shadow / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`134577365567057`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShadowStreamed
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShadowShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shadow / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`90549642233029`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShadowShared
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShadowDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shadow / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`117003468400116`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShadowDeterministic
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShadowIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shadow / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`274143274903787`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShadowIncremental
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenShadowVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Shadow / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`64898227745416`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenShadowVerified
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenReflectionCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Reflection / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`206831731745190`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenReflectionCompact
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenReflectionFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Reflection / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`157254109705695`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenReflectionFast
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenReflectionPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Reflection / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`112331491266756`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenReflectionPooled
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenReflectionBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Reflection / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`154210343737624`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenReflectionBatched
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenReflectionCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Reflection / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`178415278399121`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenReflectionCached
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenReflectionStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Reflection / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`200006111929305`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenReflectionStreamed
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenReflectionShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Reflection / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`257829089928542`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenReflectionShared
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenReflectionDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Reflection / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`66054076955077`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenReflectionDeterministic
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenReflectionIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Reflection / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`23177453920202`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenReflectionIncremental
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenReflectionVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Reflection / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`31876336179665`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenReflectionVerified
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenFogVolumeCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：FogVolume / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`39779660686992`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenFogVolumeCompact
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenFogVolumeFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：FogVolume / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`213878973064122`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenFogVolumeFast
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenFogVolumePooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：FogVolume / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`258168965146501`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenFogVolumePooled
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenFogVolumeBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：FogVolume / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`202973820327709`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenFogVolumeBatched
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenFogVolumeCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：FogVolume / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`138754415898885`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenFogVolumeCached
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenFogVolumeStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：FogVolume / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`90689307758114`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenFogVolumeStreamed
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenFogVolumeShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：FogVolume / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`216298029979102`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenFogVolumeShared
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenFogVolumeDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：FogVolume / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`221282338363330`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenFogVolumeDeterministic
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenFogVolumeIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：FogVolume / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`11908719641638`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenFogVolumeIncremental
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenFogVolumeVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：FogVolume / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`178067067693765`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenFogVolumeVerified
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenDecalCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Decal / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`135920132005232`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenDecalCompact
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenDecalFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Decal / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`165043251943999`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenDecalFast
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenDecalPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Decal / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`59466141755764`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenDecalPooled
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenDecalBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Decal / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`62062236379697`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenDecalBatched
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenDecalCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Decal / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`137338910071866`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenDecalCached
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenDecalStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Decal / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`38647206156582`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenDecalStreamed
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenDecalShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Decal / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`217403728245506`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenDecalShared
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenDecalDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Decal / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276253051098582`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenDecalDeterministic
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenDecalIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Decal / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`114613155048143`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenDecalIncremental
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenDecalVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Decal / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`137918446706056`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenDecalVerified
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSpriteCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Sprite / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`48492110533490`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSpriteCompact
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSpriteFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Sprite / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251835493159954`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSpriteFast
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSpritePooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Sprite / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`130170660057789`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSpritePooled
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSpriteBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Sprite / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`122075555461136`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSpriteBatched
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSpriteCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Sprite / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`163637644391905`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSpriteCached
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSpriteStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Sprite / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`272959659147076`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSpriteStreamed
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSpriteShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Sprite / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`80729927779904`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSpriteShared
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSpriteDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Sprite / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`206827252898539`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSpriteDeterministic
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSpriteIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Sprite / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`236423232029420`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSpriteIncremental
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSpriteVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Sprite / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`54403696327506`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSpriteVerified
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSplatCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Splat / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`245319014692155`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSplatCompact
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSplatFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Splat / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`280594934342006`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSplatFast
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSplatPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Splat / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`141735220067960`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSplatPooled
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSplatBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Splat / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`140888648221100`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSplatBatched
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSplatCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Splat / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`136776812721281`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSplatCached
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSplatStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Splat / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`230235623087887`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSplatStreamed
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSplatShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Splat / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`44720704111137`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSplatShared
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSplatDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Splat / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`275465410220388`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSplatDeterministic
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSplatIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Splat / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`13692122838632`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSplatIncremental
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenSplatVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Splat / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`10380837914510`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenSplatVerified
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLodCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lod / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276603185770944`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLodCompact
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLodFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lod / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251895408401793`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLodFast
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLodPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lod / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`164032479190108`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLodPooled
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLodBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lod / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`164188208868436`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLodBatched
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLodCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lod / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`251890878658428`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLodCached
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLodStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lod / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`73620000739361`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLodStreamed
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLodShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lod / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`237394802789475`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLodShared
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLodDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lod / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`30136690715117`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLodDeterministic
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLodIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lod / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`147007011652914`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLodIncremental
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenLodVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Lod / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`169826895412648`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenLodVerified
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOcclusionCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Occlusion / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`60154941797597`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOcclusionCompact
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOcclusionFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Occlusion / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`199536365596221`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOcclusionFast
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOcclusionPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Occlusion / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`263294689828288`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOcclusionPooled
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOcclusionBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Occlusion / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`273785809874512`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOcclusionBatched
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOcclusionCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Occlusion / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`158998740933408`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOcclusionCached
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOcclusionStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Occlusion / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`103212139895527`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOcclusionStreamed
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOcclusionShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Occlusion / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`206466364628969`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOcclusionShared
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOcclusionDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Occlusion / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`96689291706843`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOcclusionDeterministic
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOcclusionIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Occlusion / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`132804827565325`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOcclusionIncremental
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOcclusionVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Occlusion / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`255813722364364`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOcclusionVerified
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTessellationCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tessellation / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`244643796421086`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTessellationCompact
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTessellationFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tessellation / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`47582282900275`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTessellationFast
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTessellationPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tessellation / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`230125937375110`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTessellationPooled
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTessellationBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tessellation / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`19932891741773`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTessellationBatched
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTessellationCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tessellation / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`200262294531184`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTessellationCached
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTessellationStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tessellation / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`255082289768201`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTessellationStreamed
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTessellationShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tessellation / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`27457431629043`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTessellationShared
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTessellationDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tessellation / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`157029590754753`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTessellationDeterministic
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTessellationIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tessellation / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`10993279116932`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTessellationIncremental
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTessellationVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tessellation / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`58464597655426`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTessellationVerified
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenBillboardCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Billboard / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`178796791050408`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenBillboardCompact
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenBillboardFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Billboard / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276094320629501`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenBillboardFast
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenBillboardPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Billboard / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`68454686872275`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenBillboardPooled
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenBillboardBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Billboard / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`12284133482688`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenBillboardBatched
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenBillboardCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Billboard / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`9493539336267`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenBillboardCached
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenBillboardStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Billboard / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`242858539338350`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenBillboardStreamed
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenBillboardShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Billboard / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`112465266033046`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenBillboardShared
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenBillboardDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Billboard / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`13313739047872`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenBillboardDeterministic
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenBillboardIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Billboard / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`237090831805424`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenBillboardIncremental
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenBillboardVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Billboard / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`24924726225929`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenBillboardVerified
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTrailCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Trail / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`276044060639665`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTrailCompact
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTrailFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Trail / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`150774427304840`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTrailFast
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTrailPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Trail / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`42921695985095`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTrailPooled
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTrailBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Trail / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`99121418976851`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTrailBatched
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTrailCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Trail / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`272373288811432`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTrailCached
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTrailStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Trail / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`275634742783825`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTrailStreamed
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTrailShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Trail / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`137009772898747`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTrailShared
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTrailDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Trail / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`7361917346150`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTrailDeterministic
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTrailIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Trail / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`178128678719125`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTrailIncremental
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTrailVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Trail / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`167147651303639`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTrailVerified
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOutlineCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Outline / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`86662991124650`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOutlineCompact
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOutlineFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Outline / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`260892985795233`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOutlineFast
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOutlinePooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Outline / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`197357195723937`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOutlinePooled
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOutlineBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Outline / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`275067678306979`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOutlineBatched
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOutlineCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Outline / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`92238625951547`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOutlineCached
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOutlineStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Outline / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`204392092880968`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOutlineStreamed
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOutlineShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Outline / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`2680512003353`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOutlineShared
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOutlineDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Outline / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`209916736067183`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOutlineDeterministic
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOutlineIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Outline / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`154041577720768`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOutlineIncremental
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenOutlineVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Outline / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`48757544851640`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenOutlineVerified
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTransparencyCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Transparency / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`119472633900010`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTransparencyCompact
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTransparencyFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Transparency / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`155248790292471`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTransparencyFast
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTransparencyPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Transparency / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`60401405400964`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTransparencyPooled
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTransparencyBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Transparency / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`31473554506509`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTransparencyBatched
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTransparencyCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Transparency / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`163069631054284`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTransparencyCached
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTransparencyStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Transparency / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`38875892400279`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTransparencyStreamed
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTransparencyShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Transparency / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`165560391821228`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTransparencyShared
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTransparencyDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Transparency / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`217307402244386`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTransparencyDeterministic
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTransparencyIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Transparency / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`242415567510973`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTransparencyIncremental
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTransparencyVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Transparency / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`206923635363038`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTransparencyVerified
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTonemapCompact`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tonemap / 紧凑布局（Compact）
- 策略说明：字段裁剪为最小集，适合海量实体的内存敏感场景
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`239614438438799`（用于校验目录与实现同源）
- 登记预算：CPU ticks `69`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.414%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `PackFlags` | `int` | `0` | - | 0 .. 65535 | Data | 压缩标志位 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `PackFlags`：默认值 `0`，序列化键 `PackFlags`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTonemapCompact
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
PackFlags=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「紧凑布局」策略：字段裁剪为最小集，适合海量实体的内存敏感场景。
- `EstimateCost` 返回登记预算 `69/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTonemapFast`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tonemap / 热路径优先（Fast）
- 策略说明：内联校验与顺序访问，牺牲可配置性换取热路径稳定
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`162397426445477`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `InlineBudget` | `int` | `8` | ticks | 0 .. 65535 | Budget | 内联预算 |

#### 逐字段核对清单

- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `InlineBudget`：默认值 `8`，序列化键 `InlineBudget`，校验规则 范围 0 .. 65535，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTonemapFast
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
InlineBudget=8
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「热路径优先」策略：内联校验与顺序访问，牺牲可配置性换取热路径稳定。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTonemapPooled`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tonemap / 池化复用（Pooled）
- 策略说明：实例由 BrickPool 复用，避免逐帧托管分配
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`124901446166899`（用于校验目录与实现同源）
- 登记预算：CPU ticks `91`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.546%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `PoolId` | `int` | `0` | - | 0 .. 4096 | Data | 池编号 |

#### 逐字段核对清单

- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `PoolId`：默认值 `0`，序列化键 `PoolId`，校验规则 范围 0 .. 4096，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTonemapPooled
Quality=2
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
PoolId=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「池化复用」策略：实例由 BrickPool 复用，避免逐帧托管分配。
- `EstimateCost` 返回登记预算 `91/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTonemapBatched`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tonemap / 批处理（Batched）
- 策略说明：按批合并更新，摊薄每实体调度开销
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`201635395587839`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `88`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `BatchSize` | `int` | `64` | count | 1 .. 65535 | Scheduling | 批大小 |

#### 逐字段核对清单

- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `BatchSize`：默认值 `64`，序列化键 `BatchSize`，校验规则 范围 1 .. 65535，分组 Scheduling。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTonemapBatched
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
BatchSize=64
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「批处理」策略：按批合并更新，摊薄每实体调度开销。
- `EstimateCost` 返回登记预算 `75/88/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTonemapCached`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tonemap / 缓存结果（Cached）
- 策略说明：缓存派生值，仅在脏标记变化时重算
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`44156810473836`（用于校验目录与实现同源）
- 登记预算：CPU ticks `95`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.57%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `CacheVersion` | `int` | `0` | - | 0 .. 65535 | Data | 缓存版本 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `CacheVersion`：默认值 `0`，序列化键 `CacheVersion`，校验规则 范围 0 .. 65535，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTonemapCached
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
CacheVersion=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「缓存结果」策略：缓存派生值，仅在脏标记变化时重算。
- `EstimateCost` 返回登记预算 `95/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTonemapStreamed`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tonemap / 流式加载（Streamed）
- 策略说明：字段按块读写，适配流式资产与分帧加载
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`256836615661465`（用于校验目录与实现同源）
- 登记预算：CPU ticks `99`、托管字节 `88`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.594%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `ChunkBytes` | `int` | `4096` | bytes | 0 .. 1048576 | Budget | 块大小 |

#### 逐字段核对清单

- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `ChunkBytes`：默认值 `4096`，序列化键 `ChunkBytes`，校验规则 范围 0 .. 1048576，分组 Budget。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTonemapStreamed
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
Threshold=0.5f
ChunkBytes=4096
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「流式加载」策略：字段按块读写，适配流式资产与分帧加载。
- `EstimateCost` 返回登记预算 `99/88/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTonemapShared`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tonemap / 共享配置（Shared）
- 策略说明：多实体共享同一份只读配置，降低内存占用
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`208661828216304`（用于校验目录与实现同源）
- 登记预算：CPU ticks `64`、托管字节 `80`、每次分配字节 `0`
- 预算占 16667 ticks 帧预算比例：`0.384%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `RefCount` | `int` | `1` | - | 0 .. 1048576 | Data | 共享引用数 |

#### 逐字段核对清单

- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `RefCount`：默认值 `1`，序列化键 `RefCount`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTonemapShared
Intensity=1f
CpuTicks=32
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
RefCount=1
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「共享配置」策略：多实体共享同一份只读配置，降低内存占用。
- `EstimateCost` 返回登记预算 `64/80/0`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTonemapDeterministic`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tonemap / 确定性（Deterministic）
- 策略说明：固定步长与定点顺序，用于回放与网络同步
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`30634773769804`（用于校验目录与实现同源）
- 登记预算：CPU ticks `77`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.462%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `Threshold` | `float` | `0.5f` | - | 0f .. 1f | Quality | 质量阈值 |
| `Quality` | `int` | `2` | - | 0 .. 4 | Quality | 质量档位 |
| `Intensity` | `float` | `1f` | - | 0f .. 64f | Light | 强度系数 |
| `CpuTicks` | `int` | `32` | ticks | 0 .. 65535 | Budget | 登记 CPU 预算 |
| `StepIndex` | `int` | `0` | - | 0 .. 1048576 | Data | 固定步序号 |

#### 逐字段核对清单

- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `Threshold`：默认值 `0.5f`，序列化键 `Threshold`，校验规则 范围 0f .. 1f，分组 Quality。
- `Quality`：默认值 `2`，序列化键 `Quality`，校验规则 范围 0 .. 4，分组 Quality。
- `Intensity`：默认值 `1f`，序列化键 `Intensity`，校验规则 范围 0f .. 64f，分组 Light。
- `CpuTicks`：默认值 `32`，序列化键 `CpuTicks`，校验规则 范围 0 .. 65535，分组 Budget。
- `StepIndex`：默认值 `0`，序列化键 `StepIndex`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTonemapDeterministic
LodBias=0f
Dirty=false
Threshold=0.5f
Quality=2
Intensity=1f
CpuTicks=32
StepIndex=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「确定性」策略：固定步长与定点顺序，用于回放与网络同步。
- `EstimateCost` 返回登记预算 `77/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTonemapIncremental`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tonemap / 增量更新（Incremental）
- 策略说明：只处理变更集，避免全量遍历
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`222313127632292`（用于校验目录与实现同源）
- 登记预算：CPU ticks `75`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.45%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `LodBias` | `float` | `0f` | - | -8f .. 8f | Quality | LOD 偏移 |
| `Dirty` | `bool` | `false` | - | 0 .. 0 | Data | 脏标记 |
| `DirtyMask` | `int` | `0` | - | 0 .. 1048576 | Data | 脏位掩码 |

#### 逐字段核对清单

- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `LodBias`：默认值 `0f`，序列化键 `LodBias`，校验规则 范围 -8f .. 8f，分组 Quality。
- `Dirty`：默认值 `false`，序列化键 `Dirty`，校验规则 无范围约束，分组 Data。
- `DirtyMask`：默认值 `0`，序列化键 `DirtyMask`，校验规则 范围 0 .. 1048576，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTonemapIncremental
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
LodBias=0f
Dirty=false
DirtyMask=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「增量更新」策略：只处理变更集，避免全量遍历。
- `EstimateCost` 返回登记预算 `75/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

### `BkRenTonemapVerified`

- 命名空间：`YamaEngine.Bricks.Rendering`
- 概念 / 变体：Tonemap / 强校验（Verified）
- 策略说明：逐字段范围与一致性校验，用于编辑器与调试构建
- 源码目录：`YamaEngine/Gameplay/Bricks/`（`RenderingBricks*.cs`，由生成器按 40 个/文件分卷）
- 目录 Hash：`109288283094766`（用于校验目录与实现同源）
- 登记预算：CPU ticks `119`、托管字节 `80`、每次分配字节 `24`
- 预算占 16667 ticks 帧预算比例：`0.714%`（登记值推算，非实测）

#### 字段表

| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |
| --- | --- | --- | --- | --- | --- | --- |
| `Version` | `int` | `1` | - | 0 .. 65535 | Data | 配置版本号 |
| `LayerMask` | `int` | `1` | - | 0 .. 65535 | Scheduling | 渲染层掩码 |
| `Fade` | `float` | `0.2f` | - | 0f .. 1f | Dynamics | 淡入淡出 |
| `Radius` | `float` | `1f` | m | 0f .. 4096f | Shape | 影响半径 |
| `MaxInstances` | `int` | `1024` | count | 1 .. 1048576 | Budget | 批内最大实例数 |
| `Tag` | `string` | `""` | - | 0 .. 0 | Data | 语义标签 |
| `Checksum` | `int` | `0` | - | 0 .. 1073741824 | Data | 字段校验和 |

#### 逐字段核对清单

- `Version`：默认值 `1`，序列化键 `Version`，校验规则 范围 0 .. 65535，分组 Data。
- `LayerMask`：默认值 `1`，序列化键 `LayerMask`，校验规则 范围 0 .. 65535，分组 Scheduling。
- `Fade`：默认值 `0.2f`，序列化键 `Fade`，校验规则 范围 0f .. 1f，分组 Dynamics。
- `Radius`：默认值 `1f`，序列化键 `Radius`，校验规则 范围 0f .. 4096f，分组 Shape。
- `MaxInstances`：默认值 `1024`，序列化键 `MaxInstances`，校验规则 范围 1 .. 1048576，分组 Budget。
- `Tag`：默认值 `""`，序列化键 `Tag`，校验规则 长度上限 128，分组 Data。
- `Checksum`：默认值 `0`，序列化键 `Checksum`，校验规则 范围 0 .. 1073741824，分组 Data。

#### 序列化与往返

`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。

```text
kind=BkRenTonemapVerified
Version=1
LayerMask=1
Fade=0.2f
Radius=1f
MaxInstances=1024
Tag=""
Checksum=0
```

#### 校验、克隆与策略

- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。
- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。
- `ResetToDefault` 把 7 个字段恢复为目录默认值。
- `ApplyStrategy` 落实「强校验」策略：逐字段范围与一致性校验，用于编辑器与调试构建。
- `EstimateCost` 返回登记预算 `119/80/24`。
- 对应回归用例：`TestBrick_Rendering_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。

---

