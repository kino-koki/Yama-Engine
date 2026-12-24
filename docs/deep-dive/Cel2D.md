# 深度说明 · Cel2D

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 14 |
| 类型声明 | 63 |
| 公开/受保护成员 | 456 |
| 源码行数 | 3876 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 4 |
| 平均成员/类型 | 7.24 |

---

## 结构画像

本组共 63 个类型声明，类型形态分布：`class` 42、`struct` 16、`enum` 5。
公开/受保护成员 456 个，平均每个类型 7.24 个。
命名空间分布：`YamaEngine.Cel2D` 63。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Cel2D/CelPhysics2D.cs` | 1138 | 11 | 93 |
| `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 358 | 12 | 60 |
| `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 299 | 6 | 22 |
| `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 252 | 4 | 40 |
| `YamaEngine/Cel2D/CelShading2D.cs` | 231 | 6 | 45 |
| `YamaEngine/Cel2D/CelLight2D.cs` | 227 | 3 | 21 |
| `YamaEngine/Cel2D/CelGame2D.cs` | 224 | 3 | 38 |
| `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 213 | 2 | 30 |
| `YamaEngine/Cel2D/CelShading2DSystem.cs` | 179 | 3 | 18 |
| `YamaEngine/Cel2D/Cel9Slice.cs` | 166 | 3 | 15 |
| `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 160 | 2 | 20 |
| `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 154 | 3 | 24 |
| `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 151 | 2 | 25 |
| `YamaEngine/Cel2D/CelSpriteSorter2D.cs` | 124 | 3 | 5 |

## 行数最高的十个文件

- `YamaEngine/Cel2D/CelPhysics2D.cs` — 1138 行
- `YamaEngine/Cel2D/CelSkeletalAnimation.cs` — 358 行
- `YamaEngine/Cel2D/CelSpriteRenderer.cs` — 299 行
- `YamaEngine/Cel2D/CelParticleSystem2D.cs` — 252 行
- `YamaEngine/Cel2D/CelShading2D.cs` — 231 行
- `YamaEngine/Cel2D/CelLight2D.cs` — 227 行
- `YamaEngine/Cel2D/CelGame2D.cs` — 224 行
- `YamaEngine/Cel2D/CelCameraFollow2D.cs` — 213 行
- `YamaEngine/Cel2D/CelShading2DSystem.cs` — 179 行
- `YamaEngine/Cel2D/Cel9Slice.cs` — 166 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Numerics` | 63 |
| `System.Collections.Generic` | 61 |
| `YamaEngine.RHI` | 9 |
| `System.Runtime.InteropServices` | 6 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Cel2D.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `Cel9SliceBorder` | `struct` | 7 | `YamaEngine/Cel2D/Cel9Slice.cs` | 20 |
| `CelQuad2D` | `struct` | 5 | `YamaEngine/Cel2D/Cel9Slice.cs` | 42 |
| `Cel9SliceBuilder` | `class` | 3 | `YamaEngine/Cel2D/Cel9Slice.cs` | 65 |
| `CelAnimState2D` | `class` | 6 | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 10 |
| `CelAnimTransition2D` | `class` | 5 | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 30 |
| `CelAnimationStateMachine2D` | `class` | 13 | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 50 |
| `CelCameraFollow2D` | `class` | 21 | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 10 |
| `Rectangle2D` | `struct` | 9 | `YamaEngine/Cel2D/CelCameraFollow2D.cs` | 186 |
| `CelScene2D` | `class` | 21 | `YamaEngine/Cel2D/CelGame2D.cs` | 12 |
| `CelRenderFrame2D` | `class` | 9 | `YamaEngine/Cel2D/CelGame2D.cs` | 166 |
| `CelGame2D` | `class` | 8 | `YamaEngine/Cel2D/CelGame2D.cs` | 184 |
| `CelLightType2D` | `enum` | 0 | `YamaEngine/Cel2D/CelLight2D.cs` | 10 |
| `CelLight2D` | `class` | 14 | `YamaEngine/Cel2D/CelLight2D.cs` | 26 |
| `CelLightRig2D` | `class` | 7 | `YamaEngine/Cel2D/CelLight2D.cs` | 155 |
| `CelParticle2D` | `struct` | 15 | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 22 |
| `CelEmitShape2D` | `enum` | 0 | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 42 |
| `CelParticleEmitter2D` | `class` | 16 | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 45 |
| `CelParticleSystem2D` | `class` | 9 | `YamaEngine/Cel2D/CelParticleSystem2D.cs` | 76 |
| `CelShapeType2D` | `enum` | 0 | `YamaEngine/Cel2D/CelPhysics2D.cs` | 12 |
| `CelShape2D` | `class` | 7 | `YamaEngine/Cel2D/CelPhysics2D.cs` | 21 |
| `CelCircleShape2D` | `class` | 5 | `YamaEngine/Cel2D/CelPhysics2D.cs` | 45 |
| `CelBoxShape2D` | `class` | 7 | `YamaEngine/Cel2D/CelPhysics2D.cs` | 62 |
| `CelCapsuleShape2D` | `class` | 7 | `YamaEngine/Cel2D/CelPhysics2D.cs` | 88 |
| `CelPolygonShape2D` | `class` | 8 | `YamaEngine/Cel2D/CelPhysics2D.cs` | 123 |
| `CelBody2D` | `class` | 29 | `YamaEngine/Cel2D/CelPhysics2D.cs` | 194 |
| `CelContact2D` | `struct` | 3 | `YamaEngine/Cel2D/CelPhysics2D.cs` | 328 |
| `CelManifold2D` | `class` | 6 | `YamaEngine/Cel2D/CelPhysics2D.cs` | 341 |
| `CelCollision2D` | `class` | 7 | `YamaEngine/Cel2D/CelPhysics2D.cs` | 352 |
| `CelPhysicsWorld2D` | `class` | 14 | `YamaEngine/Cel2D/CelPhysics2D.cs` | 834 |
| `CelRenderLayer2D` | `class` | 10 | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 11 |
| `CelRenderLayers2D` | `class` | 10 | `YamaEngine/Cel2D/CelRenderLayers2D.cs` | 50 |
| `CelToonMaterial` | `class` | 12 | `YamaEngine/Cel2D/CelShading2D.cs` | 23 |
| `CelSpriteData` | `class` | 11 | `YamaEngine/Cel2D/CelShading2D.cs` | 79 |
| `CelAnimationFrame` | `class` | 4 | `YamaEngine/Cel2D/CelShading2D.cs` | 114 |
| `CelAnimationClip` | `class` | 9 | `YamaEngine/Cel2D/CelShading2D.cs` | 131 |
| `CelPlaybackState` | `enum` | 0 | `YamaEngine/Cel2D/CelShading2D.cs` | 168 |
| `CelAnimationPlayer` | `class` | 9 | `YamaEngine/Cel2D/CelShading2D.cs` | 171 |
| `CelTextureRef` | `struct` | 4 | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 23 |
| `Cel2DCamera` | `struct` | 9 | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 37 |
| `CelShading2DSystem` | `class` | 5 | `YamaEngine/Cel2D/CelShading2DSystem.cs` | 100 |
| `CelBone2D` | `class` | 7 | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 22 |
| `CelBoneLocalTransform` | `struct` | 4 | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 38 |
| `CelPose2D` | `class` | 4 | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 52 |
| `CelSkeleton2D` | `class` | 7 | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 73 |
| `CelSkinWeight2D` | `struct` | 3 | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 146 |
| `CelSkinVertex2D` | `class` | 3 | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 158 |
| `CelSkinning2D` | `class` | 2 | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 171 |
| `CelBoneKeyframe2D` | `struct` | 5 | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 195 |
| `CelBoneTrack2D` | `class` | 6 | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 211 |
| `CelSkeletalClip2D` | `class` | 8 | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 257 |
| `CelSkeletalAnimator2D` | `class` | 8 | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 299 |
| `CelMath2D` | `class` | 3 | `YamaEngine/Cel2D/CelSkeletalAnimation.cs` | 337 |
| `CelAtlasRegion` | `struct` | 12 | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 21 |
| `CelSpriteAtlas` | `class` | 13 | `YamaEngine/Cel2D/CelSpriteAtlas.cs` | 75 |
| `CelDrawItem` | `struct` | 10 | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 23 |
| `CelInstance` | `struct` | 4 | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 39 |
| `CelFrameCB` | `struct` | 3 | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 49 |
| `CelSpriteRenderer` | `class` | 3 | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 60 |
| `CelInstance` | `struct` | 0 | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 110 |
| `VSOut` | `struct` | 2 | `YamaEngine/Cel2D/CelSpriteRenderer.cs` | 124 |
| `CelSortMode2D` | `enum` | 0 | `YamaEngine/Cel2D/CelSpriteSorter2D.cs` | 10 |
| `CelSpriteSorter2D` | `class` | 2 | `YamaEngine/Cel2D/CelSpriteSorter2D.cs` | 27 |
| `CelSpriteBatch2D` | `class` | 3 | `YamaEngine/Cel2D/CelSpriteSorter2D.cs` | 113 |
