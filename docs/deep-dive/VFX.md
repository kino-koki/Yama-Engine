# 深度说明 · VFX

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 11 |
| 类型声明 | 177 |
| 公开/受保护成员 | 1509 |
| 源码行数 | 9470 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 7 |
| 平均成员/类型 | 8.53 |

---

## 结构画像

本组共 177 个类型声明，类型形态分布：`class` 120、`enum` 41、`struct` 16。
公开/受保护成员 1509 个，平均每个类型 8.53 个。
命名空间分布：`YamaEngine.VFX` 177。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/VFX/ParticleSystem.cs` | 2055 | 42 | 320 |
| `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1518 | 20 | 155 |
| `YamaEngine/VFX/PostProcessSystem.cs` | 1295 | 35 | 271 |
| `YamaEngine/VFX/ScreenEffectSystem.cs` | 881 | 15 | 180 |
| `YamaEngine/VFX/BeamTrailSystem.cs` | 857 | 13 | 141 |
| `YamaEngine/VFX/ParticleModules.cs` | 832 | 19 | 120 |
| `YamaEngine/VFX/WeatherSystem.cs` | 798 | 13 | 157 |
| `YamaEngine/VFX/ParticleRenderingSystem.cs` | 449 | 12 | 80 |
| `YamaEngine/VFX/DecalSystem.cs` | 425 | 6 | 79 |
| `YamaEngine/VFX/ParticleDemo.cs` | 276 | 1 | 4 |
| `YamaEngine/VFX/FlowVFXRenderBridge.cs` | 84 | 1 | 2 |

## 行数最高的十个文件

- `YamaEngine/VFX/ParticleSystem.cs` — 2055 行
- `YamaEngine/VFX/FlowVFXStackSystem.cs` — 1518 行
- `YamaEngine/VFX/PostProcessSystem.cs` — 1295 行
- `YamaEngine/VFX/ScreenEffectSystem.cs` — 881 行
- `YamaEngine/VFX/BeamTrailSystem.cs` — 857 行
- `YamaEngine/VFX/ParticleModules.cs` — 832 行
- `YamaEngine/VFX/WeatherSystem.cs` — 798 行
- `YamaEngine/VFX/ParticleRenderingSystem.cs` — 449 行
- `YamaEngine/VFX/DecalSystem.cs` — 425 行
- `YamaEngine/VFX/ParticleDemo.cs` — 276 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Numerics` | 177 |
| `System.Collections.Generic` | 176 |
| `System.Runtime.CompilerServices` | 62 |
| `YamaEngine.Rendering` | 36 |
| `System.Text` | 20 |
| `YamaEngine.Particles` | 2 |
| `YamaEngine.RHI` | 1 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/VFX.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `BeamAnimationMode` | `enum` | 0 | `YamaEngine/VFX/BeamTrailSystem.cs` | 22 |
| `BeamBendMode` | `enum` | 0 | `YamaEngine/VFX/BeamTrailSystem.cs` | 32 |
| `BeamComponent` | `class` | 40 | `YamaEngine/VFX/BeamTrailSystem.cs` | 43 |
| `TransformSpace` | `enum` | 0 | `YamaEngine/VFX/BeamTrailSystem.cs` | 213 |
| `BeamEmitMode` | `enum` | 0 | `YamaEngine/VFX/BeamTrailSystem.cs` | 225 |
| `BeamEmitter` | `class` | 13 | `YamaEngine/VFX/BeamTrailSystem.cs` | 235 |
| `TrailDataExtended` | `class` | 18 | `YamaEngine/VFX/BeamTrailSystem.cs` | 370 |
| `RibbonVertex` | `struct` | 4 | `YamaEngine/VFX/BeamTrailSystem.cs` | 514 |
| `TrailRenderer` | `class` | 15 | `YamaEngine/VFX/BeamTrailSystem.cs` | 529 |
| `RibbonRenderer` | `class` | 18 | `YamaEngine/VFX/BeamTrailSystem.cs` | 584 |
| `SplineBeam` | `class` | 28 | `YamaEngine/VFX/BeamTrailSystem.cs` | 699 |
| `BeamPoint` | `struct` | 4 | `YamaEngine/VFX/BeamTrailSystem.cs` | 837 |
| `MathHelperExt` | `class` | 1 | `YamaEngine/VFX/BeamTrailSystem.cs` | 850 |
| `DecalSortOrder` | `enum` | 0 | `YamaEngine/VFX/DecalSystem.cs` | 22 |
| `DecalProjectionType` | `enum` | 0 | `YamaEngine/VFX/DecalSystem.cs` | 37 |
| `DecalMaterial` | `class` | 24 | `YamaEngine/VFX/DecalSystem.cs` | 56 |
| `DecalComponent` | `class` | 30 | `YamaEngine/VFX/DecalSystem.cs` | 107 |
| `DecalActor` | `class` | 11 | `YamaEngine/VFX/DecalSystem.cs` | 230 |
| `DecalManager` | `class` | 14 | `YamaEngine/VFX/DecalSystem.cs` | 284 |
| `FlowVFXRenderBridge` | `class` | 2 | `YamaEngine/VFX/FlowVFXRenderBridge.cs` | 21 |
| `Matrix3x3` | `struct` | 5 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 12 |
| `PinDataType` | `enum` | 0 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 52 |
| `ModuleInputPin` | `class` | 13 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 71 |
| `ModuleOutputPin` | `class` | 9 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 133 |
| `ModuleDependency` | `class` | 5 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 170 |
| `ModuleDependencyGraph` | `class` | 6 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 186 |
| `StackParameterType` | `enum` | 0 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 322 |
| `StackParameter` | `class` | 15 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 336 |
| `StackParameterCollection` | `class` | 8 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 377 |
| `StackDataInterface` | `class` | 7 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 457 |
| `ArrayDataInterface` | `class` | 6 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 479 |
| `CurveDataInterface` | `class` | 7 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 522 |
| `TextureDataInterface` | `class` | 6 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 566 |
| `StackModuleStage` | `enum` | 0 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 607 |
| `ModuleComputeTarget` | `enum` | 0 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 616 |
| `StackModule` | `class` | 27 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 626 |
| `ExecutionPipelineMode` | `enum` | 0 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 736 |
| `StackEmitter` | `class` | 26 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 748 |
| `HLSLGenerator` | `class` | 3 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 974 |
| `FlowVFXStackSystem` | `class` | 12 | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1423 |
| `ParticleDemo` | `class` | 4 | `YamaEngine/VFX/ParticleDemo.cs` | 17 |
| `ModuleExecutionStage` | `enum` | 0 | `YamaEngine/VFX/ParticleModules.cs` | 25 |
| `CollisionResponse` | `enum` | 0 | `YamaEngine/VFX/ParticleModules.cs` | 38 |
| `NoiseDomainType` | `enum` | 0 | `YamaEngine/VFX/ParticleModules.cs` | 53 |
| `SpriteFacingMode` | `enum` | 0 | `YamaEngine/VFX/ParticleModules.cs` | 66 |
| `KillConditionType` | `enum` | 0 | `YamaEngine/VFX/ParticleModules.cs` | 81 |
| `AttractorType` | `enum` | 0 | `YamaEngine/VFX/ParticleModules.cs` | 98 |
| `ModuleData` | `class` | 17 | `YamaEngine/VFX/ParticleModules.cs` | 117 |
| `ParticleModule` | `class` | 6 | `YamaEngine/VFX/ParticleModules.cs` | 157 |
| `SpawnModule` | `class` | 9 | `YamaEngine/VFX/ParticleModules.cs` | 189 |
| `ColorModule` | `class` | 7 | `YamaEngine/VFX/ParticleModules.cs` | 232 |
| `SizeModule` | `class` | 7 | `YamaEngine/VFX/ParticleModules.cs` | 292 |
| `NoiseModule` | `class` | 12 | `YamaEngine/VFX/ParticleModules.cs` | 370 |
| `SpriteModule` | `class` | 6 | `YamaEngine/VFX/ParticleModules.cs` | 447 |
| `RibbonModule` | `class` | 8 | `YamaEngine/VFX/ParticleModules.cs` | 470 |
| `MeshModule` | `class` | 5 | `YamaEngine/VFX/ParticleModules.cs` | 497 |
| `OrbitModule` | `class` | 13 | `YamaEngine/VFX/ParticleModules.cs` | 517 |
| `AttractorModule` | `class` | 10 | `YamaEngine/VFX/ParticleModules.cs` | 573 |
| `KillModule` | `class` | 9 | `YamaEngine/VFX/ParticleModules.cs` | 646 |
| `ModulePipeline` | `class` | 11 | `YamaEngine/VFX/ParticleModules.cs` | 707 |
| `ParticleRenderMode` | `enum` | 0 | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 28 |
| `ParticleSortMode` | `enum` | 0 | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 47 |
| `ParticleBlendMode` | `enum` | 0 | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 62 |
| `ParticleLighting` | `enum` | 0 | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 83 |
| `TextureAtlas` | `class` | 10 | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 102 |
| `TextureAtlasEntry` | `class` | 6 | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 138 |
| `ParticleLOD` | `class` | 7 | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 161 |
| `GPUParticleSystem` | `class` | 17 | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 186 |
| `GPUEmitParameters` | `struct` | 10 | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 244 |
| `GPUSimParameters` | `struct` | 8 | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 261 |
| `ParticleRenderer` | `class` | 20 | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 280 |
| `ParticleSortComparer` | `class` | 2 | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 434 |
| `ParticleSimulationSpace` | `enum` | 0 | `YamaEngine/VFX/ParticleSystem.cs` | 24 |
| `VFXParticleRenderMode` | `enum` | 0 | `YamaEngine/VFX/ParticleSystem.cs` | 32 |
| `VFXParticleSortMode` | `enum` | 0 | `YamaEngine/VFX/ParticleSystem.cs` | 46 |
| `VFXCollisionResponse` | `enum` | 0 | `YamaEngine/VFX/ParticleSystem.cs` | 55 |
| `EmitterShape` | `enum` | 0 | `YamaEngine/VFX/ParticleSystem.cs` | 65 |
| `ParticleComputeMode` | `enum` | 0 | `YamaEngine/VFX/ParticleSystem.cs` | 80 |
| `CurveSamplingMode` | `enum` | 0 | `YamaEngine/VFX/ParticleSystem.cs` | 87 |
| `TrailRenderMode` | `enum` | 0 | `YamaEngine/VFX/ParticleSystem.cs` | 95 |
| `MinMaxCurve` | `struct` | 11 | `YamaEngine/VFX/ParticleSystem.cs` | 107 |
| `MinMaxColorCurve` | `struct` | 9 | `YamaEngine/VFX/ParticleSystem.cs` | 163 |
| `FloatCurve` | `class` | 3 | `YamaEngine/VFX/ParticleSystem.cs` | 203 |
| `ColorCurve` | `class` | 3 | `YamaEngine/VFX/ParticleSystem.cs` | 233 |
| `Particle` | `struct` | 26 | `YamaEngine/VFX/ParticleSystem.cs` | 268 |
| `TrailPoint` | `struct` | 4 | `YamaEngine/VFX/ParticleSystem.cs` | 358 |
| `TrailData` | `struct` | 8 | `YamaEngine/VFX/ParticleSystem.cs` | 367 |
| `ParticleModuleCore` | `class` | 2 | `YamaEngine/VFX/ParticleSystem.cs` | 413 |
| `ModuleStage` | `enum` | 7 | `YamaEngine/VFX/ParticleSystem.cs` | 419 |
| `SpawnBurstModule` | `class` | 0 | `YamaEngine/VFX/ParticleSystem.cs` | 452 |
| `BurstInfo` | `struct` | 12 | `YamaEngine/VFX/ParticleSystem.cs` | 454 |
| `SpawnRateModule` | `class` | 7 | `YamaEngine/VFX/ParticleSystem.cs` | 531 |
| `LifetimeModule` | `class` | 7 | `YamaEngine/VFX/ParticleSystem.cs` | 574 |
| `VelocityModule` | `class` | 11 | `YamaEngine/VFX/ParticleSystem.cs` | 615 |
| `GravityModule` | `class` | 7 | `YamaEngine/VFX/ParticleSystem.cs` | 712 |
| `DragModule` | `class` | 8 | `YamaEngine/VFX/ParticleSystem.cs` | 737 |
| `RotationModule` | `class` | 8 | `YamaEngine/VFX/ParticleSystem.cs` | 772 |
| `AlphaModule` | `class` | 9 | `YamaEngine/VFX/ParticleSystem.cs` | 806 |
| `CollisionModule` | `class` | 11 | `YamaEngine/VFX/ParticleSystem.cs` | 852 |
| `TurbulenceModule` | `class` | 9 | `YamaEngine/VFX/ParticleSystem.cs` | 914 |
| `ForceModule` | `class` | 0 | `YamaEngine/VFX/ParticleSystem.cs` | 988 |
| `ForceType` | `enum` | 10 | `YamaEngine/VFX/ParticleSystem.cs` | 990 |
| `LightModule` | `class` | 11 | `YamaEngine/VFX/ParticleSystem.cs` | 1063 |
| `TrailModule` | `class` | 14 | `YamaEngine/VFX/ParticleSystem.cs` | 1099 |
| `SubUVModule` | `class` | 11 | `YamaEngine/VFX/ParticleSystem.cs` | 1156 |
| `EventModule` | `class` | 14 | `YamaEngine/VFX/ParticleSystem.cs` | 1202 |
| `ParticleEmitter` | `class` | 24 | `YamaEngine/VFX/ParticleSystem.cs` | 1266 |
| `ParticleLODLevel` | `struct` | 6 | `YamaEngine/VFX/ParticleSystem.cs` | 1414 |
| `ParticleLODSystem` | `class` | 5 | `YamaEngine/VFX/ParticleSystem.cs` | 1425 |
| `BoundingFrustum` | `struct` | 4 | `YamaEngine/VFX/ParticleSystem.cs` | 1467 |
| `ContainmentType` | `enum` | 0 | `YamaEngine/VFX/ParticleSystem.cs` | 1503 |
| `ParticleCullingSystem` | `class` | 10 | `YamaEngine/VFX/ParticleSystem.cs` | 1511 |
| `ParticlePool` | `class` | 11 | `YamaEngine/VFX/ParticleSystem.cs` | 1562 |
| `ParticleSystem` | `class` | 38 | `YamaEngine/VFX/ParticleSystem.cs` | 1675 |
| `VolumeShape` | `enum` | 0 | `YamaEngine/VFX/PostProcessSystem.cs` | 22 |
| `VolumeBlendMode` | `enum` | 0 | `YamaEngine/VFX/PostProcessSystem.cs` | 30 |
| `PostProcessRenderContext` | `class` | 13 | `YamaEngine/VFX/PostProcessSystem.cs` | 49 |
| `RenderTexture` | `class` | 5 | `YamaEngine/VFX/PostProcessSystem.cs` | 67 |
| `PostProcessEffect` | `class` | 10 | `YamaEngine/VFX/PostProcessSystem.cs` | 79 |
| `PostProcessVolume` | `class` | 11 | `YamaEngine/VFX/PostProcessSystem.cs` | 103 |
| `BloomEffect` | `class` | 12 | `YamaEngine/VFX/PostProcessSystem.cs` | 142 |
| `ToneMappingOperator` | `enum` | 0 | `YamaEngine/VFX/PostProcessSystem.cs` | 178 |
| `ToneMappingEffect` | `class` | 10 | `YamaEngine/VFX/PostProcessSystem.cs` | 190 |
| `ExposureEffect` | `class` | 14 | `YamaEngine/VFX/PostProcessSystem.cs` | 273 |
| `ColorGradingEffect` | `class` | 15 | `YamaEngine/VFX/PostProcessSystem.cs` | 319 |
| `VignetteEffect` | `class` | 9 | `YamaEngine/VFX/PostProcessSystem.cs` | 397 |
| `DepthOfFieldEffect` | `class` | 17 | `YamaEngine/VFX/PostProcessSystem.cs` | 424 |
| `MotionBlurEffect` | `class` | 7 | `YamaEngine/VFX/PostProcessSystem.cs` | 471 |
| `SSAOEffect` | `class` | 13 | `YamaEngine/VFX/PostProcessSystem.cs` | 497 |
| `SSREffect` | `class` | 11 | `YamaEngine/VFX/PostProcessSystem.cs` | 531 |
| `MotionVectorsEffect` | `class` | 4 | `YamaEngine/VFX/PostProcessSystem.cs` | 561 |
| `LensDistortionEffect` | `class` | 6 | `YamaEngine/VFX/PostProcessSystem.cs` | 583 |
| `LensFlareEffect` | `class` | 13 | `YamaEngine/VFX/PostProcessSystem.cs` | 607 |
| `FilmGrainEffect` | `class` | 8 | `YamaEngine/VFX/PostProcessSystem.cs` | 638 |
| `ChromaticAberrationEffect` | `class` | 6 | `YamaEngine/VFX/PostProcessSystem.cs` | 664 |
| `SharpenEffect` | `class` | 5 | `YamaEngine/VFX/PostProcessSystem.cs` | 688 |
| `FXAAEffect` | `class` | 7 | `YamaEngine/VFX/PostProcessSystem.cs` | 711 |
| `TAAEffect` | `class` | 11 | `YamaEngine/VFX/PostProcessSystem.cs` | 736 |
| `CasEffect` | `class` | 4 | `YamaEngine/VFX/PostProcessSystem.cs` | 778 |
| `FSREffect` | `class` | 2 | `YamaEngine/VFX/PostProcessSystem.cs` | 800 |
| `FSRQualityPreset` | `enum` | 4 | `YamaEngine/VFX/PostProcessSystem.cs` | 804 |
| `DLSSFakeEffect` | `class` | 0 | `YamaEngine/VFX/PostProcessSystem.cs` | 838 |
| `DLSSQualityPreset` | `enum` | 5 | `YamaEngine/VFX/PostProcessSystem.cs` | 840 |
| `MotionVectorBlur` | `class` | 4 | `YamaEngine/VFX/PostProcessSystem.cs` | 870 |
| `ColorLookupEffect` | `class` | 7 | `YamaEngine/VFX/PostProcessSystem.cs` | 893 |
| `PostProcessChain` | `class` | 10 | `YamaEngine/VFX/PostProcessSystem.cs` | 918 |
| `PostProcessProfile` | `class` | 6 | `YamaEngine/VFX/PostProcessSystem.cs` | 1029 |
| `PostProcessManager` | `class` | 21 | `YamaEngine/VFX/PostProcessSystem.cs` | 1088 |
| `PostProcessChainExtensions` | `class` | 1 | `YamaEngine/VFX/PostProcessSystem.cs` | 1284 |
| `ScreenEffect` | `class` | 12 | `YamaEngine/VFX/ScreenEffectSystem.cs` | 27 |
| `DamageIndicatorEffect` | `class` | 0 | `YamaEngine/VFX/ScreenEffectSystem.cs` | 59 |
| `DamageIndicator` | `struct` | 20 | `YamaEngine/VFX/ScreenEffectSystem.cs` | 61 |
| `ScreenBloodEffect` | `class` | 13 | `YamaEngine/VFX/ScreenEffectSystem.cs` | 132 |
| `ScreenFlashEffect` | `class` | 11 | `YamaEngine/VFX/ScreenEffectSystem.cs` | 180 |
| `ScreenShakeSystem` | `class` | 0 | `YamaEngine/VFX/ScreenEffectSystem.cs` | 236 |
| `ShakeParams` | `struct` | 21 | `YamaEngine/VFX/ScreenEffectSystem.cs` | 238 |
| `SlowMotionEffect` | `class` | 18 | `YamaEngine/VFX/ScreenEffectSystem.cs` | 393 |
| `RadialBlurEffect` | `class` | 16 | `YamaEngine/VFX/ScreenEffectSystem.cs` | 481 |
| `HeatDistortionEffect` | `class` | 11 | `YamaEngine/VFX/ScreenEffectSystem.cs` | 546 |
| `TransitionType` | `enum` | 0 | `YamaEngine/VFX/ScreenEffectSystem.cs` | 580 |
| `ScreenTransitionEffect` | `class` | 20 | `YamaEngine/VFX/ScreenEffectSystem.cs` | 599 |
| `WaterDropletEffect` | `class` | 0 | `YamaEngine/VFX/ScreenEffectSystem.cs` | 698 |
| `WaterDroplet` | `struct` | 21 | `YamaEngine/VFX/ScreenEffectSystem.cs` | 700 |
| `ScreenEffectManager` | `class` | 17 | `YamaEngine/VFX/ScreenEffectSystem.cs` | 816 |
| `WeatherType` | `enum` | 0 | `YamaEngine/VFX/WeatherSystem.cs` | 23 |
| `Season` | `enum` | 0 | `YamaEngine/VFX/WeatherSystem.cs` | 40 |
| `TimeOfDay` | `enum` | 0 | `YamaEngine/VFX/WeatherSystem.cs` | 49 |
| `WeatherParameters` | `class` | 27 | `YamaEngine/VFX/WeatherSystem.cs` | 66 |
| `WeatherVolume` | `class` | 11 | `YamaEngine/VFX/WeatherSystem.cs` | 226 |
| `RainEffect` | `class` | 13 | `YamaEngine/VFX/WeatherSystem.cs` | 263 |
| `SnowEffect` | `class` | 14 | `YamaEngine/VFX/WeatherSystem.cs` | 290 |
| `FogEffect` | `class` | 12 | `YamaEngine/VFX/WeatherSystem.cs` | 321 |
| `DustEffect` | `class` | 7 | `YamaEngine/VFX/WeatherSystem.cs` | 345 |
| `LightningEffect` | `class` | 14 | `YamaEngine/VFX/WeatherSystem.cs` | 364 |
| `WindSystem` | `class` | 16 | `YamaEngine/VFX/WeatherSystem.cs` | 437 |
| `SeasonParameters` | `class` | 14 | `YamaEngine/VFX/WeatherSystem.cs` | 513 |
| `WeatherSystem` | `class` | 29 | `YamaEngine/VFX/WeatherSystem.cs` | 571 |
