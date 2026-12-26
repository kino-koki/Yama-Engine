# 签名倒排索引 · `YamaEngine.VFX`

> 1510 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 1510 |
| 不同成员名 | 1053 |
| 涉及类型 | 135 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `A` | `ToneMappingEffect` | `float A = 2.51f, B = 0.03f, C = 2.43f, D = 0.59f, E = 0.14f` | `YamaEngine/VFX/PostProcessSystem.cs` | 200 |
| `AOIntensity` | `DecalMaterial` | `float AOIntensity` | `YamaEngine/VFX/DecalSystem.cs` | 76 |
| `Acceleration` | `Particle` | `Vector3 Acceleration` | `YamaEngine/VFX/ParticleSystem.cs` | 273 |
| `AccumulationRate` | `SnowEffect` | `float AccumulationRate` | `YamaEngine/VFX/WeatherSystem.cs` | 299 |
| `Accumulator` | `SpawnRateModule` | `float Accumulator` | `YamaEngine/VFX/ParticleSystem.cs` | 535 |
| `ActiveBeams` | `BeamEmitter` | `readonly List<BeamComponent> ActiveBeams = new List<BeamComponent>()` | `YamaEngine/VFX/BeamTrailSystem.cs` | 258 |
| `ActiveCount` | `DecalManager` | `int ActiveCount` | `YamaEngine/VFX/DecalSystem.cs` | 297 |
| `ActiveEmitterCount` | `FlowVFXStackSystem` | `int ActiveEmitterCount` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1430 |
| `ActiveParticleCount` | `GPUParticleSystem` | `int ActiveParticleCount` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 210 |
| `ActiveParticleCount` | `ParticleEmitter` | `int ActiveParticleCount` | `YamaEngine/VFX/ParticleSystem.cs` | 1296 |
| `ActiveVolumeCount` | `PostProcessManager` | `int ActiveVolumeCount` | `YamaEngine/VFX/PostProcessSystem.cs` | 1114 |
| `ActorName` | `DecalActor` | `string ActorName` | `YamaEngine/VFX/DecalSystem.cs` | 233 |
| `ActorTag` | `DecalActor` | `string ActorTag` | `YamaEngine/VFX/DecalSystem.cs` | 235 |
| `AdaptationSpeed` | `ExposureEffect` | `float AdaptationSpeed` | `YamaEngine/VFX/PostProcessSystem.cs` | 278 |
| `AddBurst` | `BurstInfo` | `void AddBurst(float time, int count, float countVariance = 0, int cycleCount = 1, float cycleInterval = 0)` | `YamaEngine/VFX/ParticleSystem.cs` | 474 |
| `AddConnection` | `ModuleOutputPin` | `void AddConnection(ModuleInputPin target)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 144 |
| `AddControlPoint` | `SplineBeam` | `void AddControlPoint(Vector3 point)` | `YamaEngine/VFX/BeamTrailSystem.cs` | 740 |
| `AddCurve` | `CurveDataInterface` | `void AddCurve(string name, FloatCurve curve)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 531 |
| `AddDamage` | `DamageIndicator` | `void AddDamage(Vector3 sourcePosition, float damageAmount, bool isCritical = false)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 89 |
| `AddDependency` | `ModuleDependencyGraph` | `void AddDependency(ModuleDependency dep)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 204 |
| `AddEffect` | `PostProcessChain` | `void AddEffect(PostProcessEffect effect)` | `YamaEngine/VFX/PostProcessSystem.cs` | 927 |
| `AddEffect` | `PostProcessVolume` | `void AddEffect(PostProcessEffect effect)` | `YamaEngine/VFX/PostProcessSystem.cs` | 134 |
| `AddEffect` | `ScreenEffectManager` | `void AddEffect(ScreenEffect effect)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 844 |
| `AddEmitter` | `ParticleSystem` | `void AddEmitter(ParticleEmitter emitter)` | `YamaEngine/VFX/ParticleSystem.cs` | 1722 |
| `AddInput` | `StackModule` | `ModuleInputPin AddInput(string name, PinDataType type, object? defaultValue = null, bool required = true)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 656 |
| `AddKey` | `ColorCurve` | `void AddKey(float time, Vector4 value)` | `YamaEngine/VFX/ParticleSystem.cs` | 238 |
| `AddKey` | `FloatCurve` | `void AddKey(float time, float value)` | `YamaEngine/VFX/ParticleSystem.cs` | 208 |
| `AddModule` | `ModuleDependencyGraph` | `void AddModule(StackModule module)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 194 |
| `AddModule` | `ModulePipeline` | `void AddModule(ParticleModule module)` | `YamaEngine/VFX/ParticleModules.cs` | 718 |
| `AddModule` | `ParticleSystem` | `void AddModule(ParticleModuleCore module)` | `YamaEngine/VFX/ParticleSystem.cs` | 1728 |
| `AddModule` | `StackEmitter` | `void AddModule(StackModule module)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 787 |
| `AddOutput` | `StackModule` | `ModuleOutputPin AddOutput(string name, PinDataType type, object? value = null)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 671 |
| `AddParameter` | `StackParameterCollection` | `void AddParameter(StackParameter param)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 385 |
| `AddPoint` | `TrailData` | `void AddPoint(Vector3 position, float width, Vector4 color, float life)` | `YamaEngine/VFX/ParticleSystem.cs` | 384 |
| `AddPoint` | `TrailDataExtended` | `void AddPoint(Vector3 position, Vector4 color, float width)` | `YamaEngine/VFX/BeamTrailSystem.cs` | 398 |
| `AddVolume` | `WeatherSystem` | `void AddVolume(WeatherVolume volume)` | `YamaEngine/VFX/WeatherSystem.cs` | 633 |
| `AdvanceTime` | `ScreenEffect` | `void AdvanceTime(float dt)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 51 |
| `AffectAudio` | `SlowMotionEffect` | `bool AffectAudio` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 406 |
| `AffectCloth` | `WindSystem` | `bool AffectCloth` | `YamaEngine/VFX/WeatherSystem.cs` | 455 |
| `AffectDynamic` | `BeamComponent` | `bool AffectDynamic` | `YamaEngine/VFX/BeamTrailSystem.cs` | 92 |
| `AffectFlags` | `WindSystem` | `bool AffectFlags` | `YamaEngine/VFX/WeatherSystem.cs` | 456 |
| `AffectParticles` | `WindSystem` | `bool AffectParticles` | `YamaEngine/VFX/WeatherSystem.cs` | 452 |
| `AffectPosition` | `NoiseModule` | `bool AffectPosition = true` | `YamaEngine/VFX/ParticleModules.cs` | 385 |
| `AffectVegetation` | `WindSystem` | `bool AffectVegetation` | `YamaEngine/VFX/WeatherSystem.cs` | 453 |
| `AffectVelocity` | `NoiseModule` | `bool AffectVelocity = true` | `YamaEngine/VFX/ParticleModules.cs` | 387 |
| `AffectWater` | `WindSystem` | `bool AffectWater` | `YamaEngine/VFX/WeatherSystem.cs` | 454 |
| `AffectsFOV` | `ShakeParams` | `bool AffectsFOV` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 249 |
| `AffectsRotation` | `ForceType` | `bool AffectsRotation` | `YamaEngine/VFX/ParticleSystem.cs` | 1005 |
| `AffectsWorld` | `LightModule` | `bool AffectsWorld = true` | `YamaEngine/VFX/ParticleSystem.cs` | 1071 |
| `Age` | `Particle` | `float Age` | `YamaEngine/VFX/ParticleSystem.cs` | 292 |
| `AliveCount` | `ParticlePool` | `int AliveCount` | `YamaEngine/VFX/ParticleSystem.cs` | 1571 |
| `Alpha` | `Particle` | `float Alpha` | `YamaEngine/VFX/ParticleSystem.cs` | 280 |
| `AlphaModule` | `AlphaModule` | `AlphaModule()` | `YamaEngine/VFX/ParticleSystem.cs` | 815 |
| `AlphaOverLife` | `AlphaModule` | `FloatCurve AlphaOverLife` | `YamaEngine/VFX/ParticleSystem.cs` | 813 |
| `AmbientIntensity` | `WeatherParameters` | `float AmbientIntensity` | `YamaEngine/VFX/WeatherSystem.cs` | 101 |
| `Amount` | `SharpenEffect` | `float Amount` | `YamaEngine/VFX/PostProcessSystem.cs` | 690 |
| `Amplitude` | `ShakeParams` | `float Amplitude` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 240 |
| `AngularSpeed` | `OrbitModule` | `float AngularSpeed = 1f` | `YamaEngine/VFX/ParticleModules.cs` | 538 |
| `Animate` | `RadialBlurEffect` | `bool Animate` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 488 |
| `Animated` | `NoiseModule` | `bool Animated = true` | `YamaEngine/VFX/ParticleModules.cs` | 381 |
| `AnimationMode` | `BeamComponent` | `BeamAnimationMode AnimationMode` | `YamaEngine/VFX/BeamTrailSystem.cs` | 67 |
| `AnimationPhase` | `BeamComponent` | `float AnimationPhase` | `YamaEngine/VFX/BeamTrailSystem.cs` | 69 |
| `AnimationSpeed` | `BeamComponent` | `float AnimationSpeed` | `YamaEngine/VFX/BeamTrailSystem.cs` | 68 |
| `AnimationSpeed` | `FilmGrainEffect` | `float AnimationSpeed` | `YamaEngine/VFX/PostProcessSystem.cs` | 643 |
| `AnimationSpeed` | `RadialBlurEffect` | `float AnimationSpeed` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 489 |
| `AnimationTime` | `SplineBeam` | `float AnimationTime` | `YamaEngine/VFX/BeamTrailSystem.cs` | 731 |
| `ApplyProfile` | `PostProcessManager` | `void ApplyProfile(PostProcessProfile profile)` | `YamaEngine/VFX/PostProcessSystem.cs` | 1257 |
| `ApplySRGB` | `ToneMappingEffect` | `bool ApplySRGB` | `YamaEngine/VFX/PostProcessSystem.cs` | 194 |
| `ApplyWind` | `RainEffect` | `void ApplyWind(Vector3 windDirection, float windSpeed)` | `YamaEngine/VFX/WeatherSystem.cs` | 278 |
| `ArrayDataInterface` | `ArrayDataInterface` | `ArrayDataInterface()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 483 |
| `Atlas` | `ParticleRenderer` | `TextureAtlas? Atlas` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 303 |
| `AudioPitchScale` | `SlowMotionEffect` | `float AudioPitchScale` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 405 |
| `AutoExposure` | `ExposureEffect` | `bool AutoExposure` | `YamaEngine/VFX/PostProcessSystem.cs` | 276 |
| `AutoRecover` | `SlowMotionEffect` | `bool AutoRecover` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 399 |
| `AutumnTemp` | `SeasonParameters` | `float AutumnTemp` | `YamaEngine/VFX/WeatherSystem.cs` | 522 |
| `Axis` | `OrbitModule` | `Vector3 Axis = Vector3.UnitY` | `YamaEngine/VFX/ParticleModules.cs` | 530 |
| `BarrelIntensity` | `LensDistortionEffect` | `float BarrelIntensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 585 |
| `BatchRender` | `ParticleRenderer` | `void BatchRender(List<(Particle[] Particles, int Count)> batches, Vector3 cameraPosition)` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 404 |
| `BeamTemplate` | `BeamEmitter` | `BeamComponent BeamTemplate` | `YamaEngine/VFX/BeamTrailSystem.cs` | 248 |
| `BendAmount` | `BeamComponent` | `float BendAmount` | `YamaEngine/VFX/BeamTrailSystem.cs` | 74 |
| `BendFrequency` | `BeamComponent` | `float BendFrequency` | `YamaEngine/VFX/BeamTrailSystem.cs` | 75 |
| `BendMode` | `BeamComponent` | `BeamBendMode BendMode` | `YamaEngine/VFX/BeamTrailSystem.cs` | 73 |
| `BendSeed` | `BeamComponent` | `float BendSeed` | `YamaEngine/VFX/BeamTrailSystem.cs` | 76 |
| `Bias` | `SSAOEffect` | `float Bias` | `YamaEngine/VFX/PostProcessSystem.cs` | 500 |
| `Bind` | `ArrayDataInterface` | `override bool Bind(object dataSource)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 494 |
| `Bind` | `CurveDataInterface` | `override bool Bind(object dataSource)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 544 |
| `Bind` | `StackDataInterface` | `abstract bool Bind(object dataSource)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 463 |
| `Bind` | `TextureDataInterface` | `override bool Bind(object dataSource)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 585 |
| `BindParameter` | `StackEmitter` | `void BindParameter(string gameParamName, string emitterParamName)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 822 |
| `BlendActiveVolumes` | `PostProcessManager` | `void BlendActiveVolumes()` | `YamaEngine/VFX/PostProcessSystem.cs` | 1174 |
| `BlendFactor` | `TAAEffect` | `float BlendFactor` | `YamaEngine/VFX/PostProcessSystem.cs` | 742 |
| `BlendMode` | `ParticleRenderer` | `ParticleBlendMode BlendMode = ParticleBlendMode.Alpha` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 289 |
| `BlendWeight` | `PostProcessEffect` | `float BlendWeight` | `YamaEngine/VFX/PostProcessSystem.cs` | 85 |
| `BlendWeight` | `PostProcessRenderContext` | `float BlendWeight` | `YamaEngine/VFX/PostProcessSystem.cs` | 61 |
| `BlendWeight` | `PostProcessVolume` | `float BlendWeight` | `YamaEngine/VFX/PostProcessSystem.cs` | 112 |
| `BlendWeight` | `WeatherVolume` | `float BlendWeight` | `YamaEngine/VFX/WeatherSystem.cs` | 241 |
| `BloodAmount` | `ScreenBloodEffect` | `float BloodAmount` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 134 |
| `BloodColor` | `ScreenBloodEffect` | `Vector4 BloodColor` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 136 |
| `BloodIntensity` | `ScreenBloodEffect` | `float BloodIntensity` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 135 |
| `BloodTexture` | `ScreenBloodEffect` | `string BloodTexture` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 138 |
| `BloomEffect` | `BloomEffect` | `BloomEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 155 |
| `BloomTint` | `BloomEffect` | `Vector3 BloomTint` | `YamaEngine/VFX/PostProcessSystem.cs` | 149 |
| `BlurSharpness` | `SSAOEffect` | `float BlurSharpness` | `YamaEngine/VFX/PostProcessSystem.cs` | 509 |
| `BokehQuality` | `DepthOfFieldEffect` | `int BokehQuality` | `YamaEngine/VFX/PostProcessSystem.cs` | 435 |
| `Bounciness` | `CollisionModule` | `float Bounciness = 0.5f` | `YamaEngine/VFX/ParticleSystem.cs` | 857 |
| `BoundingFrustum` | `BoundingFrustum` | `BoundingFrustum(Matrix4x4 viewProjection)` | `YamaEngine/VFX/ParticleSystem.cs` | 1471 |
| `BoxDepth` | `DecalComponent` | `float BoxDepth` | `YamaEngine/VFX/DecalSystem.cs` | 130 |
| `BoxExtent` | `WeatherVolume` | `Vector3 BoxExtent` | `YamaEngine/VFX/WeatherSystem.cs` | 234 |
| `BoxHeight` | `DecalComponent` | `float BoxHeight` | `YamaEngine/VFX/DecalSystem.cs` | 129 |
| `BoxSize` | `ParticleEmitter` | `Vector3 BoxSize` | `YamaEngine/VFX/ParticleSystem.cs` | 1276 |
| `BoxWidth` | `DecalComponent` | `float BoxWidth` | `YamaEngine/VFX/DecalSystem.cs` | 128 |
| `BurstCount` | `StackEmitter` | `int BurstCount` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 764 |
| `Bursts` | `BurstInfo` | `List<BurstInfo> Bursts = new List<BurstInfo>()` | `YamaEngine/VFX/ParticleSystem.cs` | 464 |
| `CameraForward` | `PostProcessRenderContext` | `Vector2 CameraForward` | `YamaEngine/VFX/PostProcessSystem.cs` | 59 |
| `CameraMotionBlur` | `MotionBlurEffect` | `bool CameraMotionBlur` | `YamaEngine/VFX/PostProcessSystem.cs` | 476 |
| `CameraPosition` | `ModuleData` | `Vector3 CameraPosition` | `YamaEngine/VFX/ParticleModules.cs` | 132 |
| `CameraPosition` | `PostProcessRenderContext` | `Vector3 CameraPosition` | `YamaEngine/VFX/PostProcessSystem.cs` | 58 |
| `Capacity` | `ParticlePool` | `int Capacity` | `YamaEngine/VFX/ParticleSystem.cs` | 1570 |
| `CasEffect` | `CasEffect` | `CasEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 783 |
| `CastShadows` | `BeamComponent` | `bool CastShadows` | `YamaEngine/VFX/BeamTrailSystem.cs` | 90 |
| `CastShadows` | `ParticleEmitter` | `bool CastShadows` | `YamaEngine/VFX/ParticleSystem.cs` | 1289 |
| `Category` | `StackModule` | `string Category` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 633 |
| `Center` | `LensDistortionEffect` | `Vector2 Center` | `YamaEngine/VFX/PostProcessSystem.cs` | 588 |
| `Center` | `OrbitModule` | `Vector3 Center = Vector3.Zero` | `YamaEngine/VFX/ParticleModules.cs` | 522 |
| `Center` | `PostProcessVolume` | `Vector3 Center` | `YamaEngine/VFX/PostProcessSystem.cs` | 121 |
| `Center` | `RadialBlurEffect` | `Vector2 Center` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 483 |
| `ChainName` | `PostProcessChain` | `string ChainName` | `YamaEngine/VFX/PostProcessSystem.cs` | 923 |
| `ChromaticAberration` | `LensFlareEffect` | `float ChromaticAberration` | `YamaEngine/VFX/PostProcessSystem.cs` | 613 |
| `ChromaticAberration` | `SlowMotionEffect` | `float ChromaticAberration` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 410 |
| `ChromaticAberrationEffect` | `ChromaticAberrationEffect` | `ChromaticAberrationEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 671 |
| `CircleCenter` | `ScreenTransitionEffect` | `Vector2 CircleCenter` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 608 |
| `CircleOpenTransition` | `ScreenTransitionEffect` | `void CircleOpenTransition(float duration, Vector2? center = null)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 650 |
| `Clear` | `ModuleDependencyGraph` | `void Clear()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 308 |
| `ClearAll` | `DecalManager` | `void ClearAll()` | `YamaEngine/VFX/DecalSystem.cs` | 407 |
| `Clone` | `PostProcessProfile` | `PostProcessProfile Clone()` | `YamaEngine/VFX/PostProcessSystem.cs` | 1066 |
| `Clone` | `StackParameterCollection` | `StackParameterCollection Clone()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 427 |
| `Closed` | `RibbonRenderer` | `bool Closed` | `YamaEngine/VFX/BeamTrailSystem.cs` | 597 |
| `CloudCoverage` | `WeatherParameters` | `float CloudCoverage` | `YamaEngine/VFX/WeatherSystem.cs` | 76 |
| `CollectActiveVolumes` | `PostProcessManager` | `void CollectActiveVolumes(Vector3 cameraPosition)` | `YamaEngine/VFX/PostProcessSystem.cs` | 1150 |
| `CollisionHeight` | `CollisionModule` | `float CollisionHeight = 0.01f` | `YamaEngine/VFX/ParticleSystem.cs` | 855 |
| `CollisionModule` | `CollisionModule` | `CollisionModule()` | `YamaEngine/VFX/ParticleSystem.cs` | 863 |
| `CollisionPlaneNormal` | `CollisionModule` | `Vector3 CollisionPlaneNormal = Vector3.UnitY` | `YamaEngine/VFX/ParticleSystem.cs` | 859 |
| `CollisionPlaneOffset` | `CollisionModule` | `float CollisionPlaneOffset` | `YamaEngine/VFX/ParticleSystem.cs` | 860 |
| `CollisionRadius` | `BeamComponent` | `float CollisionRadius` | `YamaEngine/VFX/BeamTrailSystem.cs` | 96 |
| `CollisionRadius` | `CollisionModule` | `float CollisionRadius = 0.01f` | `YamaEngine/VFX/ParticleSystem.cs` | 854 |
| `Color` | `BeamComponent` | `Vector4 Color` | `YamaEngine/VFX/BeamTrailSystem.cs` | 60 |
| `Color` | `BeamPoint` | `Vector4 Color` | `YamaEngine/VFX/BeamTrailSystem.cs` | 841 |
| `Color` | `DamageIndicator` | `Vector4 Color` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 65 |
| `Color` | `FogEffect` | `Vector3 Color` | `YamaEngine/VFX/WeatherSystem.cs` | 325 |
| `Color` | `Particle` | `Vector4 Color` | `YamaEngine/VFX/ParticleSystem.cs` | 276 |
| `Color` | `RibbonVertex` | `Vector4 Color` | `YamaEngine/VFX/BeamTrailSystem.cs` | 518 |
| `Color` | `ScreenTransitionEffect` | `Vector4 Color` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 602 |
| `Color` | `SplineBeam` | `Vector4 Color` | `YamaEngine/VFX/BeamTrailSystem.cs` | 711 |
| `Color` | `TrailPoint` | `Vector4 Color` | `YamaEngine/VFX/ParticleSystem.cs` | 362 |
| `Color` | `VignetteEffect` | `Vector4 Color` | `YamaEngine/VFX/PostProcessSystem.cs` | 402 |
| `ColorEnd` | `BeamComponent` | `Vector4 ColorEnd` | `YamaEngine/VFX/BeamTrailSystem.cs` | 62 |
| `ColorEnd` | `RibbonRenderer` | `Vector4 ColorEnd` | `YamaEngine/VFX/BeamTrailSystem.cs` | 606 |
| `ColorEnd` | `SplineBeam` | `Vector4 ColorEnd` | `YamaEngine/VFX/BeamTrailSystem.cs` | 713 |
| `ColorEnd` | `TrailDataExtended` | `Vector4 ColorEnd` | `YamaEngine/VFX/BeamTrailSystem.cs` | 392 |
| `ColorFromParticle` | `LightModule` | `bool ColorFromParticle = true` | `YamaEngine/VFX/ParticleSystem.cs` | 1068 |
| `ColorFromParticle` | `TrailModule` | `bool ColorFromParticle = true` | `YamaEngine/VFX/ParticleSystem.cs` | 1105 |
| `ColorGradingEffect` | `ColorGradingEffect` | `ColorGradingEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 334 |
| `ColorLookupEffect` | `ColorLookupEffect` | `ColorLookupEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 901 |
| `ColorMultiplier` | `ModuleData` | `Vector4 ColorMultiplier` | `YamaEngine/VFX/ParticleModules.cs` | 130 |
| `ColorOverLifeEnd` | `TrailRenderer` | `Vector4 ColorOverLifeEnd` | `YamaEngine/VFX/BeamTrailSystem.cs` | 541 |
| `ColorOverLifeStart` | `TrailRenderer` | `Vector4 ColorOverLifeStart` | `YamaEngine/VFX/BeamTrailSystem.cs` | 540 |
| `ColorStart` | `BeamComponent` | `Vector4 ColorStart` | `YamaEngine/VFX/BeamTrailSystem.cs` | 61 |
| `ColorStart` | `RibbonRenderer` | `Vector4 ColorStart` | `YamaEngine/VFX/BeamTrailSystem.cs` | 605 |
| `ColorStart` | `SplineBeam` | `Vector4 ColorStart` | `YamaEngine/VFX/BeamTrailSystem.cs` | 712 |
| `ColorStart` | `TrailDataExtended` | `Vector4 ColorStart` | `YamaEngine/VFX/BeamTrailSystem.cs` | 391 |
| `Columns` | `SubUVModule` | `int Columns = 4` | `YamaEngine/VFX/ParticleSystem.cs` | 1158 |
| `Columns` | `TextureAtlas` | `int Columns = 4` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 111 |
| `Compare` | `ParticleSortComparer` | `int Compare(int a, int b)` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 443 |
| `ComputeMode` | `ParticleSystem` | `ParticleComputeMode ComputeMode` | `YamaEngine/VFX/ParticleSystem.cs` | 1681 |
| `ComputeShader` | `GPUParticleSystem` | `object? ComputeShader` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 195 |
| `ComputeTarget` | `StackModule` | `ModuleComputeTarget ComputeTarget` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 638 |
| `Condition` | `KillModule` | `KillConditionType Condition = KillConditionType.Age` | `YamaEngine/VFX/ParticleModules.cs` | 651 |
| `ConeAngle` | `ParticleEmitter` | `float ConeAngle` | `YamaEngine/VFX/ParticleSystem.cs` | 1274 |
| `ConeAngle` | `VelocityModule` | `float ConeAngle = 15f; // 度` | `YamaEngine/VFX/ParticleSystem.cs` | 619 |
| `Connect` | `ModuleInputPin` | `void Connect(ModuleOutputPin source)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 89 |
| `ConnectedSource` | `ModuleInputPin` | `ModuleOutputPin? ConnectedSource` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 79 |
| `Connections` | `ModuleOutputPin` | `IReadOnlyList<ModuleInputPin> Connections` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 142 |
| `Constant` | `MinMaxColorCurve` | `Vector4 Constant` | `YamaEngine/VFX/ParticleSystem.cs` | 165 |
| `Constant` | `MinMaxCurve` | `float Constant` | `YamaEngine/VFX/ParticleSystem.cs` | 109 |
| `Contains` | `BoundingFrustum` | `bool Contains(Vector3 point)` | `YamaEngine/VFX/ParticleSystem.cs` | 1476 |
| `ContainsPoint` | `PostProcessVolume` | `bool ContainsPoint(Vector3 point)` | `YamaEngine/VFX/PostProcessSystem.cs` | 126 |
| `ContainsPoint` | `WeatherVolume` | `bool ContainsPoint(Vector3 point)` | `YamaEngine/VFX/WeatherSystem.cs` | 244 |
| `Contrast` | `ColorGradingEffect` | `float Contrast` | `YamaEngine/VFX/PostProcessSystem.cs` | 330 |
| `Contrast` | `ToneMappingEffect` | `float Contrast` | `YamaEngine/VFX/PostProcessSystem.cs` | 197 |
| `Contribution` | `ColorLookupEffect` | `float Contribution` | `YamaEngine/VFX/PostProcessSystem.cs` | 896 |
| `ControlPoints` | `SplineBeam` | `readonly List<Vector3> ControlPoints = new List<Vector3>()` | `YamaEngine/VFX/BeamTrailSystem.cs` | 706 |
| `ConvertToLog` | `ColorLookupEffect` | `bool ConvertToLog` | `YamaEngine/VFX/PostProcessSystem.cs` | 899 |
| `CornerRounding` | `FXAAEffect` | `float CornerRounding` | `YamaEngine/VFX/PostProcessSystem.cs` | 716 |
| `Count` | `BurstInfo` | `int Count` | `YamaEngine/VFX/ParticleSystem.cs` | 457 |
| `Count` | `StackParameterCollection` | `int Count` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 382 |
| `Count` | `TrailData` | `int Count` | `YamaEngine/VFX/ParticleSystem.cs` | 371 |
| `CountVariance` | `BurstInfo` | `float CountVariance` | `YamaEngine/VFX/ParticleSystem.cs` | 458 |
| `CreateEmitter` | `FlowVFXStackSystem` | `StackEmitter CreateEmitter(string name = "NewEmitter")` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1433 |
| `CreateExplosionEffect` | `ParticleDemo` | `static FlowVFXParticleSimulationReal CreateExplosionEffect(Vector3 position, int maxParticles = 4096)` | `YamaEngine/VFX/ParticleDemo.cs` | 144 |
| `CreateFireEffect` | `ParticleDemo` | `static FlowVFXParticleSimulationReal CreateFireEffect(Vector3 position, int maxParticles = 2048)` | `YamaEngine/VFX/ParticleDemo.cs` | 22 |
| `CreateMagicEffect` | `ParticleDemo` | `static FlowVFXParticleSimulationReal CreateMagicEffect(Vector3 position, int maxParticles = 1024)` | `YamaEngine/VFX/ParticleDemo.cs` | 203 |
| `CreatePreset` | `WeatherParameters` | `static WeatherParameters CreatePreset(WeatherType type)` | `YamaEngine/VFX/WeatherSystem.cs` | 146 |
| `CreateSmokeEffect` | `ParticleDemo` | `static FlowVFXParticleSimulationReal CreateSmokeEffect(Vector3 position, int maxParticles = 1536)` | `YamaEngine/VFX/ParticleDemo.cs` | 83 |
| `CriticalColor` | `DamageIndicator` | `Vector4 CriticalColor` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 80 |
| `CriticalFlashDuration` | `DamageIndicator` | `float CriticalFlashDuration` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 78 |
| `CullDistance` | `DecalManager` | `float CullDistance` | `YamaEngine/VFX/DecalSystem.cs` | 293 |
| `CulledCount` | `DecalManager` | `int CulledCount` | `YamaEngine/VFX/DecalSystem.cs` | 299 |
| `CulledCount` | `ParticleCullingSystem` | `int CulledCount` | `YamaEngine/VFX/ParticleSystem.cs` | 1519 |
| `CullingSystem` | `ParticleSystem` | `ParticleCullingSystem CullingSystem` | `YamaEngine/VFX/ParticleSystem.cs` | 1697 |
| `CurrentAccumulation` | `SnowEffect` | `float CurrentAccumulation` | `YamaEngine/VFX/WeatherSystem.cs` | 301 |
| `CurrentAlpha` | `ScreenFlashEffect` | `float CurrentAlpha` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 186 |
| `CurrentEV` | `ExposureEffect` | `float CurrentEV` | `YamaEngine/VFX/PostProcessSystem.cs` | 281 |
| `CurrentExposure` | `PostProcessRenderContext` | `float CurrentExposure` | `YamaEngine/VFX/PostProcessSystem.cs` | 60 |
| `CurrentFOVOffset` | `ShakeParams` | `float CurrentFOVOffset` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 260 |
| `CurrentFrustum` | `ParticleCullingSystem` | `BoundingFrustum CurrentFrustum` | `YamaEngine/VFX/ParticleSystem.cs` | 1518 |
| `CurrentGustSpeed` | `WindSystem` | `float CurrentGustSpeed` | `YamaEngine/VFX/WeatherSystem.cs` | 446 |
| `CurrentLOD` | `ParticleLODSystem` | `int CurrentLOD` | `YamaEngine/VFX/ParticleSystem.cs` | 1438 |
| `CurrentOffset` | `ShakeParams` | `Vector3 CurrentOffset` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 258 |
| `CurrentProfile` | `PostProcessManager` | `PostProcessProfile CurrentProfile` | `YamaEngine/VFX/PostProcessSystem.cs` | 1096 |
| `CurrentRotation` | `ShakeParams` | `Quaternion CurrentRotation` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 259 |
| `CurrentSeason` | `SeasonParameters` | `Season CurrentSeason` | `YamaEngine/VFX/WeatherSystem.cs` | 515 |
| `CurrentWeather` | `WeatherSystem` | `WeatherParameters CurrentWeather` | `YamaEngine/VFX/WeatherSystem.cs` | 574 |
| `CurveDataInterface` | `CurveDataInterface` | `CurveDataInterface()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 526 |
| `CustomBlackPoint` | `ToneMappingEffect` | `float CustomBlackPoint` | `YamaEngine/VFX/PostProcessSystem.cs` | 196 |
| `CustomCondition` | `KillModule` | `Func<float, bool>? CustomCondition` | `YamaEngine/VFX/ParticleModules.cs` | 663 |
| `CustomData` | `Particle` | `Vector4 CustomData` | `YamaEngine/VFX/ParticleSystem.cs` | 287 |
| `CustomData0` | `Particle` | `float CustomData0` | `YamaEngine/VFX/ParticleSystem.cs` | 293 |
| `CustomData1` | `Particle` | `float CustomData1` | `YamaEngine/VFX/ParticleSystem.cs` | 294 |
| `CustomData2` | `Particle` | `float CustomData2` | `YamaEngine/VFX/ParticleSystem.cs` | 295 |
| `CustomMask` | `VignetteEffect` | `string CustomMask` | `YamaEngine/VFX/PostProcessSystem.cs` | 405 |
| `CustomSharpeningPass` | `CasEffect` | `bool CustomSharpeningPass` | `YamaEngine/VFX/PostProcessSystem.cs` | 781 |
| `CustomWhitePoint` | `ToneMappingEffect` | `float CustomWhitePoint` | `YamaEngine/VFX/PostProcessSystem.cs` | 195 |
| `CycleCount` | `BurstInfo` | `int CycleCount` | `YamaEngine/VFX/ParticleSystem.cs` | 460 |
| `CycleInterval` | `BurstInfo` | `float CycleInterval` | `YamaEngine/VFX/ParticleSystem.cs` | 461 |
| `DLSSFakeEffect` | `DLSSQualityPreset` | `DLSSFakeEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 851 |
| `DamageAmount` | `DamageIndicator` | `float DamageAmount` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 64 |
| `DamageIndicator` | `ScreenEffectManager` | `DamageIndicatorEffect DamageIndicator` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 820 |
| `DamageIndicatorEffect` | `DamageIndicator` | `DamageIndicatorEffect()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 82 |
| `DamageSourcePosition` | `DamageIndicator` | `Vector3 DamageSourcePosition` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 63 |
| `DataInterfaces` | `StackModule` | `Dictionary<string, StackDataInterface> DataInterfaces = new Dictionary<string, StackDataInterface>()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 650 |
| `DataType` | `ModuleInputPin` | `PinDataType DataType` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 75 |
| `DataType` | `ModuleOutputPin` | `PinDataType DataType` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 137 |
| `DayLength` | `SeasonParameters` | `float DayLength` | `YamaEngine/VFX/WeatherSystem.cs` | 516 |
| `Dead` | `Particle` | `static Particle Dead()` | `YamaEngine/VFX/ParticleSystem.cs` | 313 |
| `DeadCount` | `ParticlePool` | `int DeadCount` | `YamaEngine/VFX/ParticleSystem.cs` | 1572 |
| `Decal` | `DecalActor` | `DecalComponent Decal` | `YamaEngine/VFX/DecalSystem.cs` | 250 |
| `DecalActor` | `DecalActor` | `DecalActor()` | `YamaEngine/VFX/DecalSystem.cs` | 253 |
| `DecalActor` | `DecalActor` | `DecalActor(string materialAsset, Vector3 position, Vector3 normal)` | `YamaEngine/VFX/DecalSystem.cs` | 255 |
| `DecalSize` | `DecalComponent` | `Vector3 DecalSize` | `YamaEngine/VFX/DecalSystem.cs` | 127 |
| `Decay` | `ShakeParams` | `float Decay` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 244 |
| `DefaultValue` | `ModuleInputPin` | `object? DefaultValue` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 76 |
| `DefaultValue` | `StackParameter` | `object? DefaultValue` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 342 |
| `DeltaTime` | `GPUSimParameters` | `float DeltaTime` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 264 |
| `DeltaTime` | `ModuleData` | `float DeltaTime` | `YamaEngine/VFX/ParticleModules.cs` | 122 |
| `DeltaTime` | `PostProcessRenderContext` | `float DeltaTime` | `YamaEngine/VFX/PostProcessSystem.cs` | 53 |
| `Density` | `FogEffect` | `float Density` | `YamaEngine/VFX/WeatherSystem.cs` | 323 |
| `DependencyGraph` | `StackEmitter` | `ModuleDependencyGraph DependencyGraph` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 756 |
| `DependencyIds` | `StackModule` | `readonly List<string> DependencyIds = new List<string>()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 647 |
| `DependencyType` | `ModuleDependency` | `string DependencyType` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 174 |
| `DepthOfFieldEffect` | `DepthOfFieldEffect` | `DepthOfFieldEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 441 |
| `DepthTest` | `ParticleRenderer` | `bool DepthTest = true` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 295 |
| `DepthWrite` | `ParticleRenderer` | `bool DepthWrite = false` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 293 |
| `DesaturationAmount` | `ScreenBloodEffect` | `float DesaturationAmount` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 139 |
| `Description` | `ModuleInputPin` | `string Description` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 82 |
| `Description` | `ModuleOutputPin` | `string Description` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 139 |
| `Description` | `StackModule` | `string Description` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 632 |
| `Description` | `StackParameter` | `string Description` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 343 |
| `DiffuseColor` | `DecalMaterial` | `Vector4 DiffuseColor` | `YamaEngine/VFX/DecalSystem.cs` | 67 |
| `DiffuseTexture` | `DecalMaterial` | `string DiffuseTexture` | `YamaEngine/VFX/DecalSystem.cs` | 60 |
| `Direction` | `ChromaticAberrationEffect` | `Vector2 Direction` | `YamaEngine/VFX/PostProcessSystem.cs` | 667 |
| `Direction` | `GPUEmitParameters` | `Vector3 Direction` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 248 |
| `Direction` | `VelocityModule` | `Vector3 Direction = Vector3.UnitY` | `YamaEngine/VFX/ParticleSystem.cs` | 620 |
| `Direction` | `WindSystem` | `Vector3 Direction` | `YamaEngine/VFX/WeatherSystem.cs` | 439 |
| `DirectionFromEmitter` | `VelocityModule` | `bool DirectionFromEmitter` | `YamaEngine/VFX/ParticleSystem.cs` | 621 |
| `DirtIntensity` | `BloomEffect` | `float DirtIntensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 147 |
| `DirtTexture` | `BloomEffect` | `string DirtTexture` | `YamaEngine/VFX/PostProcessSystem.cs` | 148 |
| `DisableCollision` | `ParticleLODLevel` | `bool DisableCollision` | `YamaEngine/VFX/ParticleSystem.cs` | 1421 |
| `DisableLighting` | `ParticleLOD` | `bool DisableLighting = false` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 176 |
| `DisableTrails` | `ParticleLOD` | `bool DisableTrails = false` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 174 |
| `DisableTrails` | `ParticleLODLevel` | `bool DisableTrails` | `YamaEngine/VFX/ParticleSystem.cs` | 1420 |
| `Disconnect` | `ModuleInputPin` | `void Disconnect()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 97 |
| `DisplayName` | `ModuleInputPin` | `string DisplayName` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 74 |
| `DisplayName` | `ModuleOutputPin` | `string DisplayName` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 136 |
| `DisplayName` | `StackModule` | `string DisplayName` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 631 |
| `DisplayName` | `StackParameter` | `string DisplayName` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 339 |
| `Dispose` | `GPUParticleSystem` | `void Dispose()` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 238 |
| `DissolveTransition` | `ScreenTransitionEffect` | `void DissolveTransition(float duration, string mask = null)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 641 |
| `DistanceAccumulator` | `SpawnRateModule` | `float DistanceAccumulator` | `YamaEngine/VFX/ParticleSystem.cs` | 536 |
| `DistanceScale` | `SSAOEffect` | `float DistanceScale` | `YamaEngine/VFX/PostProcessSystem.cs` | 507 |
| `DistanceThreshold` | `ParticleLOD` | `float DistanceThreshold` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 166 |
| `DistortionMask` | `HeatDistortionEffect` | `Vector4 DistortionMask` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 552 |
| `DistortionStrength` | `HeatDistortionEffect` | `float DistortionStrength` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 548 |
| `DomainType` | `NoiseModule` | `NoiseDomainType DomainType = NoiseDomainType.ThreeD` | `YamaEngine/VFX/ParticleModules.cs` | 379 |
| `DoubleFlashInterval` | `LightningEffect` | `float DoubleFlashInterval` | `YamaEngine/VFX/WeatherSystem.cs` | 369 |
| `DownsamplePasses` | `BloomEffect` | `int DownsamplePasses` | `YamaEngine/VFX/PostProcessSystem.cs` | 152 |
| `Drag` | `DragModule` | `float Drag = 0f` | `YamaEngine/VFX/ParticleSystem.cs` | 744 |
| `Drag` | `GPUSimParameters` | `float Drag` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 266 |
| `Drag` | `TurbulenceModule` | `float Drag = 0f` | `YamaEngine/VFX/ParticleSystem.cs` | 921 |
| `DragCurve` | `DragModule` | `FloatCurve DragCurve` | `YamaEngine/VFX/ParticleSystem.cs` | 742 |
| `DragModule` | `DragModule` | `DragModule(float linearDrag = 0f, float quadraticDrag = 0f)` | `YamaEngine/VFX/ParticleSystem.cs` | 748 |
| `DragOverLife` | `DragModule` | `bool DragOverLife` | `YamaEngine/VFX/ParticleSystem.cs` | 741 |
| `DripAcceleration` | `WaterDroplet` | `float DripAcceleration` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 719 |
| `DripSpeed` | `ScreenBloodEffect` | `float DripSpeed` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 137 |
| `DripSpeed` | `WaterDroplet` | `float DripSpeed` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 718 |
| `DriverVersion` | `DLSSQualityPreset` | `string DriverVersion` | `YamaEngine/VFX/PostProcessSystem.cs` | 849 |
| `DropAngle` | `RainEffect` | `float DropAngle` | `YamaEngine/VFX/WeatherSystem.cs` | 268 |
| `DropSize` | `RainEffect` | `float DropSize` | `YamaEngine/VFX/WeatherSystem.cs` | 266 |
| `DropSpeed` | `RainEffect` | `float DropSpeed` | `YamaEngine/VFX/WeatherSystem.cs` | 267 |
| `Duration` | `DamageIndicator` | `float Duration` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 69 |
| `Duration` | `ParticleSystem` | `float Duration` | `YamaEngine/VFX/ParticleSystem.cs` | 1683 |
| `Duration` | `ScreenEffect` | `float Duration` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 33 |
| `Duration` | `ShakeParams` | `float Duration` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 242 |
| `Dust` | `WeatherSystem` | `DustEffect Dust` | `YamaEngine/VFX/WeatherSystem.cs` | 584 |
| `DustIntensity` | `DustEffect` | `float DustIntensity` | `YamaEngine/VFX/WeatherSystem.cs` | 347 |
| `DustTexture` | `DustEffect` | `string DustTexture` | `YamaEngine/VFX/WeatherSystem.cs` | 352 |
| `DynamicSorting` | `ParticleRenderer` | `bool DynamicSorting = true` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 299 |
| `EdgeDarkening` | `ScreenBloodEffect` | `float EdgeDarkening` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 141 |
| `EdgeSoftness` | `ScreenTransitionEffect` | `float EdgeSoftness` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 604 |
| `EdgeThreshold` | `FXAAEffect` | `float EdgeThreshold` | `YamaEngine/VFX/PostProcessSystem.cs` | 714 |
| `EdgeThresholdMin` | `FXAAEffect` | `float EdgeThresholdMin` | `YamaEngine/VFX/PostProcessSystem.cs` | 715 |
| `EdgeWidth` | `ScreenTransitionEffect` | `float EdgeWidth` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 605 |
| `EffectName` | `PostProcessEffect` | `string EffectName` | `YamaEngine/VFX/PostProcessSystem.cs` | 81 |
| `EffectName` | `ScreenEffect` | `string EffectName` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 29 |
| `EffectSettings` | `PostProcessProfile` | `Dictionary<string, Dictionary<string, object>> EffectSettings` | `YamaEngine/VFX/PostProcessSystem.cs` | 1032 |
| `Effects` | `PostProcessVolume` | `List<PostProcessEffect> Effects` | `YamaEngine/VFX/PostProcessSystem.cs` | 116 |
| `Elapsed` | `DamageIndicator` | `float Elapsed` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 68 |
| `Elapsed` | `ScreenEffect` | `float Elapsed` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 34 |
| `Elapsed` | `ShakeParams` | `float Elapsed` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 243 |
| `EmissiveColor` | `DecalMaterial` | `Vector3 EmissiveColor` | `YamaEngine/VFX/DecalSystem.cs` | 68 |
| `EmissiveIntensity` | `DecalMaterial` | `float EmissiveIntensity` | `YamaEngine/VFX/DecalSystem.cs` | 69 |
| `EmissiveTexture` | `DecalMaterial` | `string EmissiveTexture` | `YamaEngine/VFX/DecalSystem.cs` | 63 |
| `Emit` | `GPUParticleSystem` | `void Emit(int count)` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 223 |
| `EmitCount` | `GPUEmitParameters` | `int EmitCount` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 254 |
| `EmitLight` | `LightModule` | `bool EmitLight` | `YamaEngine/VFX/ParticleSystem.cs` | 1065 |
| `EmitMode` | `BeamEmitter` | `BeamEmitMode EmitMode` | `YamaEngine/VFX/BeamTrailSystem.cs` | 239 |
| `EmitRate` | `GPUEmitParameters` | `float EmitRate` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 247 |
| `EmitterId` | `StackEmitter` | `string EmitterId` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 752 |
| `EmitterIndex` | `Particle` | `int EmitterIndex` | `YamaEngine/VFX/ParticleSystem.cs` | 301 |
| `EmitterName` | `StackEmitter` | `string EmitterName` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 751 |
| `EmitterPosition` | `ModuleData` | `Vector3 EmitterPosition` | `YamaEngine/VFX/ParticleModules.cs` | 134 |
| `EmitterRotation` | `ModuleData` | `Quaternion EmitterRotation` | `YamaEngine/VFX/ParticleModules.cs` | 136 |
| `EmitterTime` | `StackEmitter` | `float EmitterTime` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 769 |
| `Emitters` | `ParticleSystem` | `readonly List<ParticleEmitter> Emitters = new List<ParticleEmitter>()` | `YamaEngine/VFX/ParticleSystem.cs` | 1685 |
| `EnableAccumulation` | `SnowEffect` | `bool EnableAccumulation` | `YamaEngine/VFX/WeatherSystem.cs` | 298 |
| `EnableCollision` | `BeamComponent` | `bool EnableCollision` | `YamaEngine/VFX/BeamTrailSystem.cs` | 95 |
| `EnableCulling` | `DecalManager` | `bool EnableCulling` | `YamaEngine/VFX/DecalSystem.cs` | 294 |
| `EnableDistanceCulling` | `ParticleCullingSystem` | `bool EnableDistanceCulling` | `YamaEngine/VFX/ParticleSystem.cs` | 1516 |
| `EnableDoubleFlash` | `LightningEffect` | `bool EnableDoubleFlash` | `YamaEngine/VFX/WeatherSystem.cs` | 370 |
| `EnableFootprints` | `SnowEffect` | `bool EnableFootprints` | `YamaEngine/VFX/WeatherSystem.cs` | 302 |
| `EnableFrustumCulling` | `ParticleCullingSystem` | `bool EnableFrustumCulling` | `YamaEngine/VFX/ParticleSystem.cs` | 1515 |
| `EnablePostProcessing` | `PostProcessManager` | `bool EnablePostProcessing` | `YamaEngine/VFX/PostProcessSystem.cs` | 1100 |
| `EnableRipples` | `RainEffect` | `bool EnableRipples` | `YamaEngine/VFX/WeatherSystem.cs` | 271 |
| `EnableScreenSizeCulling` | `ParticleCullingSystem` | `bool EnableScreenSizeCulling` | `YamaEngine/VFX/ParticleSystem.cs` | 1517 |
| `EnableSeasons` | `WeatherSystem` | `bool EnableSeasons` | `YamaEngine/VFX/WeatherSystem.cs` | 594 |
| `EnableSplashes` | `RainEffect` | `bool EnableSplashes` | `YamaEngine/VFX/WeatherSystem.cs` | 272 |
| `EnableVolumes` | `WeatherSystem` | `bool EnableVolumes` | `YamaEngine/VFX/WeatherSystem.cs` | 590 |
| `Enabled` | `GPUParticleSystem` | `bool Enabled = true` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 191 |
| `Enabled` | `ParticleModule` | `bool Enabled = true` | `YamaEngine/VFX/ParticleModules.cs` | 162 |
| `Enabled` | `ParticleModuleCore` | `bool Enabled` | `YamaEngine/VFX/ParticleSystem.cs` | 415 |
| `Enabled` | `PostProcessChain` | `bool Enabled` | `YamaEngine/VFX/PostProcessSystem.cs` | 924 |
| `Enabled` | `PostProcessEffect` | `bool Enabled` | `YamaEngine/VFX/PostProcessSystem.cs` | 82 |
| `Enabled` | `ScreenEffect` | `bool Enabled` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 30 |
| `Enabled` | `StackModule` | `bool Enabled` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 640 |
| `EndDistance` | `FogEffect` | `float EndDistance` | `YamaEngine/VFX/WeatherSystem.cs` | 327 |
| `EndPosition` | `BeamComponent` | `Vector3 EndPosition` | `YamaEngine/VFX/BeamTrailSystem.cs` | 52 |
| `EndScale` | `SizeModule` | `float EndScale = 0f` | `YamaEngine/VFX/ParticleModules.cs` | 303 |
| `EndSpace` | `BeamComponent` | `TransformSpace EndSpace` | `YamaEngine/VFX/BeamTrailSystem.cs` | 54 |
| `EnterSlowMotion` | `SlowMotionEffect` | `void EnterSlowMotion(float timeScale = 0.2f, float duration = 2f)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 421 |
| `Evaluate` | `ColorCurve` | `Vector4 Evaluate(float time)` | `YamaEngine/VFX/ParticleSystem.cs` | 240 |
| `Evaluate` | `FloatCurve` | `float Evaluate(float time)` | `YamaEngine/VFX/ParticleSystem.cs` | 210 |
| `Evaluate` | `MinMaxColorCurve` | `Vector4 Evaluate(float random)` | `YamaEngine/VFX/ParticleSystem.cs` | 187 |
| `Evaluate` | `MinMaxCurve` | `float Evaluate(float t, float random)` | `YamaEngine/VFX/ParticleSystem.cs` | 147 |
| `EvaluateLOD` | `ParticleLODSystem` | `ParticleLODLevel EvaluateLOD(float distance)` | `YamaEngine/VFX/ParticleSystem.cs` | 1440 |
| `EvaluateOverLife` | `MinMaxColorCurve` | `Vector4 EvaluateOverLife(float lifeRatio, float random)` | `YamaEngine/VFX/ParticleSystem.cs` | 193 |
| `EvaluateSpline` | `SplineBeam` | `Vector3 EvaluateSpline(float t)` | `YamaEngine/VFX/BeamTrailSystem.cs` | 746 |
| `EvaporationTime` | `WaterDroplet` | `float EvaporationTime` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 717 |
| `EventModule` | `EventModule` | `EventModule()` | `YamaEngine/VFX/ParticleSystem.cs` | 1216 |
| `Execute` | `PostProcessChain` | `void Execute(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 964 |
| `ExecutionOrder` | `ModuleStage` | `int ExecutionOrder` | `YamaEngine/VFX/ParticleSystem.cs` | 429 |
| `ExecutionOrder` | `PostProcessEffect` | `int ExecutionOrder` | `YamaEngine/VFX/PostProcessSystem.cs` | 83 |
| `ExecutionOrder` | `StackModule` | `int ExecutionOrder` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 639 |
| `ExitSlowMotion` | `SlowMotionEffect` | `void ExitSlowMotion()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 431 |
| `ExposureBias` | `ToneMappingEffect` | `float ExposureBias` | `YamaEngine/VFX/PostProcessSystem.cs` | 193 |
| `ExposureEffect` | `ExposureEffect` | `ExposureEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 287 |
| `Extent` | `PostProcessVolume` | `Vector3 Extent` | `YamaEngine/VFX/PostProcessSystem.cs` | 123 |
| `FNumber` | `DepthOfFieldEffect` | `float FNumber` | `YamaEngine/VFX/PostProcessSystem.cs` | 432 |
| `FOVOffset` | `ShakeParams` | `float FOVOffset` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 250 |
| `FSREffect` | `FSRQualityPreset` | `FSREffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 813 |
| `FXAAEffect` | `FXAAEffect` | `FXAAEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 719 |
| `FaceCamera` | `TrailRenderer` | `bool FaceCamera` | `YamaEngine/VFX/BeamTrailSystem.cs` | 536 |
| `FacingMode` | `SpriteModule` | `SpriteFacingMode FacingMode = SpriteFacingMode.CameraFacing` | `YamaEngine/VFX/ParticleModules.cs` | 452 |
| `FadeDuration` | `DamageIndicator` | `float FadeDuration` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 77 |
| `FadeDuration` | `DecalComponent` | `float FadeDuration` | `YamaEngine/VFX/DecalSystem.cs` | 140 |
| `FadeEnd` | `DecalMaterial` | `float FadeEnd` | `YamaEngine/VFX/DecalSystem.cs` | 81 |
| `FadeFromBlack` | `ScreenTransitionEffect` | `void FadeFromBlack(float duration)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 632 |
| `FadeIn` | `AlphaModule` | `bool FadeIn` | `YamaEngine/VFX/ParticleSystem.cs` | 809 |
| `FadeInDuration` | `AlphaModule` | `float FadeInDuration = 0.2f` | `YamaEngine/VFX/ParticleSystem.cs` | 810 |
| `FadeInDuration` | `BeamComponent` | `float FadeInDuration` | `YamaEngine/VFX/BeamTrailSystem.cs` | 84 |
| `FadeInDuration` | `SplineBeam` | `float FadeInDuration` | `YamaEngine/VFX/BeamTrailSystem.cs` | 734 |
| `FadeOut` | `AlphaModule` | `bool FadeOut` | `YamaEngine/VFX/ParticleSystem.cs` | 811 |
| `FadeOut` | `ScreenFlashEffect` | `bool FadeOut` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 185 |
| `FadeOutDuration` | `AlphaModule` | `float FadeOutDuration = 0.5f` | `YamaEngine/VFX/ParticleSystem.cs` | 812 |
| `FadeOutDuration` | `BeamComponent` | `float FadeOutDuration` | `YamaEngine/VFX/BeamTrailSystem.cs` | 85 |
| `FadeOutDuration` | `SplineBeam` | `float FadeOutDuration` | `YamaEngine/VFX/BeamTrailSystem.cs` | 735 |
| `FadePower` | `DecalMaterial` | `float FadePower` | `YamaEngine/VFX/DecalSystem.cs` | 82 |
| `FadeScreenSize` | `DecalComponent` | `float FadeScreenSize` | `YamaEngine/VFX/DecalSystem.cs` | 138 |
| `FadeSpeed` | `ScreenFlashEffect` | `float FadeSpeed` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 184 |
| `FadeStart` | `DecalMaterial` | `float FadeStart` | `YamaEngine/VFX/DecalSystem.cs` | 80 |
| `FadeStartDelay` | `DecalComponent` | `float FadeStartDelay` | `YamaEngine/VFX/DecalSystem.cs` | 139 |
| `FadeToBlack` | `ScreenTransitionEffect` | `void FadeToBlack(float duration)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 623 |
| `FallSpeed` | `SnowEffect` | `float FallSpeed` | `YamaEngine/VFX/WeatherSystem.cs` | 294 |
| `Falloff` | `AttractorModule` | `float Falloff = 2f` | `YamaEngine/VFX/ParticleModules.cs` | 588 |
| `Falloff` | `ForceType` | `float Falloff = 1f; // 0 = 常量, 1 = 线性衰减` | `YamaEngine/VFX/ParticleSystem.cs` | 1004 |
| `Falloff` | `RadialBlurEffect` | `float Falloff` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 486 |
| `Falloff` | `SSAOEffect` | `float Falloff` | `YamaEngine/VFX/PostProcessSystem.cs` | 503 |
| `FarFocusEnd` | `DepthOfFieldEffect` | `float FarFocusEnd` | `YamaEngine/VFX/PostProcessSystem.cs` | 431 |
| `FarFocusStart` | `DepthOfFieldEffect` | `float FarFocusStart` | `YamaEngine/VFX/PostProcessSystem.cs` | 430 |
| `FarTransitionWidth` | `DepthOfFieldEffect` | `float FarTransitionWidth` | `YamaEngine/VFX/PostProcessSystem.cs` | 439 |
| `FastMode` | `ChromaticAberrationEffect` | `bool FastMode` | `YamaEngine/VFX/PostProcessSystem.cs` | 669 |
| `FastMode` | `FXAAEffect` | `bool FastMode` | `YamaEngine/VFX/PostProcessSystem.cs` | 717 |
| `FilmGrainEffect` | `FilmGrainEffect` | `FilmGrainEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 647 |
| `FindEffectByType` | `PostProcessChainExtensions` | `static PostProcessEffect FindEffectByType(this PostProcessChain chain, Type effectType)` | `YamaEngine/VFX/PostProcessSystem.cs` | 1286 |
| `FireOnCollision` | `EventModule` | `bool FireOnCollision` | `YamaEngine/VFX/ParticleSystem.cs` | 1211 |
| `FireOnDeath` | `EventModule` | `bool FireOnDeath` | `YamaEngine/VFX/ParticleSystem.cs` | 1210 |
| `FireOnSpawn` | `EventModule` | `bool FireOnSpawn` | `YamaEngine/VFX/ParticleSystem.cs` | 1212 |
| `FixedDirection` | `SpriteModule` | `Vector3 FixedDirection = Vector3.UnitY` | `YamaEngine/VFX/ParticleModules.cs` | 454 |
| `FlakeSize` | `SnowEffect` | `float FlakeSize` | `YamaEngine/VFX/WeatherSystem.cs` | 293 |
| `FlareSize` | `LensFlareEffect` | `float FlareSize` | `YamaEngine/VFX/PostProcessSystem.cs` | 617 |
| `FlareTexture` | `LensFlareEffect` | `string FlareTexture` | `YamaEngine/VFX/PostProcessSystem.cs` | 619 |
| `FlashColor` | `ScreenFlashEffect` | `Vector4 FlashColor` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 182 |
| `FlashDuration` | `LightningEffect` | `float FlashDuration` | `YamaEngine/VFX/WeatherSystem.cs` | 368 |
| `FlashIntensity` | `ScreenFlashEffect` | `float FlashIntensity` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 183 |
| `FlashTimer` | `LightningEffect` | `float FlashTimer` | `YamaEngine/VFX/WeatherSystem.cs` | 375 |
| `Flipbook` | `SubUVModule` | `bool Flipbook` | `YamaEngine/VFX/ParticleSystem.cs` | 1162 |
| `FlowVFXRenderBridge` | `FlowVFXRenderBridge` | `FlowVFXRenderBridge(YamaEngine.Rendering.ParticleRenderer particleRenderer)` | `YamaEngine/VFX/FlowVFXRenderBridge.cs` | 26 |
| `FocalLength` | `DepthOfFieldEffect` | `float FocalLength` | `YamaEngine/VFX/PostProcessSystem.cs` | 433 |
| `FocusDistance` | `DepthOfFieldEffect` | `float FocusDistance` | `YamaEngine/VFX/PostProcessSystem.cs` | 426 |
| `FocusRange` | `DepthOfFieldEffect` | `float FocusRange` | `YamaEngine/VFX/PostProcessSystem.cs` | 427 |
| `Fog` | `WeatherSystem` | `FogEffect Fog` | `YamaEngine/VFX/WeatherSystem.cs` | 583 |
| `FogColor` | `WeatherParameters` | `Vector3 FogColor` | `YamaEngine/VFX/WeatherSystem.cs` | 93 |
| `FogDensity` | `WeatherParameters` | `float FogDensity` | `YamaEngine/VFX/WeatherSystem.cs` | 91 |
| `FogHeight` | `WeatherParameters` | `float FogHeight` | `YamaEngine/VFX/WeatherSystem.cs` | 92 |
| `FoliageDensity` | `SeasonParameters` | `float FoliageDensity` | `YamaEngine/VFX/WeatherSystem.cs` | 527 |
| `FollowEmitter` | `AttractorModule` | `bool FollowEmitter = true` | `YamaEngine/VFX/ParticleModules.cs` | 590 |
| `ForceDirection` | `ForceType` | `Vector3 ForceDirection = Vector3.UnitY` | `YamaEngine/VFX/ParticleSystem.cs` | 1001 |
| `ForceLOD` | `ParticleLODSystem` | `bool ForceLOD` | `YamaEngine/VFX/ParticleSystem.cs` | 1435 |
| `ForceModule` | `ForceType` | `ForceModule()` | `YamaEngine/VFX/ParticleSystem.cs` | 1008 |
| `ForcePosition` | `ForceType` | `Vector3 ForcePosition = Vector3.Zero` | `YamaEngine/VFX/ParticleSystem.cs` | 1000 |
| `ForcedLODLevel` | `ParticleLODSystem` | `int ForcedLODLevel` | `YamaEngine/VFX/ParticleSystem.cs` | 1436 |
| `Format` | `RenderTexture` | `string Format` | `YamaEngine/VFX/PostProcessSystem.cs` | 71 |
| `Forward` | `DecalComponent` | `Vector3 Forward` | `YamaEngine/VFX/DecalSystem.cs` | 118 |
| `FramesPerSecond` | `SubUVModule` | `float FramesPerSecond = 30f` | `YamaEngine/VFX/ParticleSystem.cs` | 1160 |
| `Frequency` | `LightningEffect` | `float Frequency` | `YamaEngine/VFX/WeatherSystem.cs` | 366 |
| `Frequency` | `NoiseModule` | `float Frequency = 1f` | `YamaEngine/VFX/ParticleModules.cs` | 377 |
| `Frequency` | `ShakeParams` | `float Frequency` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 241 |
| `Frequency` | `TurbulenceModule` | `float Frequency = 1f` | `YamaEngine/VFX/ParticleSystem.cs` | 917 |
| `Friction` | `CollisionModule` | `float Friction = 0.1f` | `YamaEngine/VFX/ParticleSystem.cs` | 858 |
| `GPUInstancing` | `ParticleRenderer` | `bool GPUInstancing = true` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 297 |
| `Gain` | `ColorGradingEffect` | `Vector4 Gain` | `YamaEngine/VFX/PostProcessSystem.cs` | 323 |
| `Gamma` | `ColorGradingEffect` | `Vector4 Gamma` | `YamaEngine/VFX/PostProcessSystem.cs` | 322 |
| `GenerateCameraMotion` | `MotionVectorsEffect` | `bool GenerateCameraMotion` | `YamaEngine/VFX/PostProcessSystem.cs` | 564 |
| `GenerateComputeShader` | `HLSLGenerator` | `string GenerateComputeShader(StackEmitter emitter, string csVersion = "5_0")` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 992 |
| `GenerateComputeShaderForEmitter` | `FlowVFXStackSystem` | `string? GenerateComputeShaderForEmitter(string emitterId)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1493 |
| `GenerateMesh` | `RibbonRenderer` | `void GenerateMesh(Vector3 start, Vector3 end, Vector3 up, float time)` | `YamaEngine/VFX/BeamTrailSystem.cs` | 612 |
| `GenerateObjectMotion` | `MotionVectorsEffect` | `bool GenerateObjectMotion` | `YamaEngine/VFX/PostProcessSystem.cs` | 563 |
| `GenerateParameterBuffer` | `HLSLGenerator` | `string GenerateParameterBuffer(StackParameterCollection parameters)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1387 |
| `GenerateVertexShader` | `HLSLGenerator` | `string GenerateVertexShader(StackEmitter emitter, string vsVersion = "5_0")` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1028 |
| `GenerateVertexShaderForEmitter` | `FlowVFXStackSystem` | `string? GenerateVertexShaderForEmitter(string emitterId)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1501 |
| `GetAliveIndices` | `ParticlePool` | `List<int> GetAliveIndices(List<int> buffer)` | `YamaEngine/VFX/ParticleSystem.cs` | 1643 |
| `GetAllParameters` | `StackParameterCollection` | `IEnumerable<StackParameter> GetAllParameters()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 416 |
| `GetAnimationOffset` | `BeamComponent` | `float GetAnimationOffset()` | `YamaEngine/VFX/BeamTrailSystem.cs` | 128 |
| `GetBeamPoints` | `SplineBeam` | `List<BeamPoint> GetBeamPoints()` | `YamaEngine/VFX/BeamTrailSystem.cs` | 778 |
| `GetBentPoints` | `BeamComponent` | `List<Vector3> GetBentPoints(int segmentCount)` | `YamaEngine/VFX/BeamTrailSystem.cs` | 146 |
| `GetBurstCount` | `BurstInfo` | `int GetBurstCount(float systemTime)` | `YamaEngine/VFX/ParticleSystem.cs` | 487 |
| `GetCameraOffset` | `ScreenEffectManager` | `Vector3 GetCameraOffset()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 874 |
| `GetCircleOfConfusion` | `DepthOfFieldEffect` | `float GetCircleOfConfusion(float depth)` | `YamaEngine/VFX/PostProcessSystem.cs` | 454 |
| `GetColorAt` | `BeamComponent` | `Vector4 GetColorAt(float t)` | `YamaEngine/VFX/BeamTrailSystem.cs` | 201 |
| `GetConfig` | `PostProcessEffect` | `virtual string GetConfig()` | `YamaEngine/VFX/PostProcessSystem.cs` | 96 |
| `GetCurrentAlpha` | `BeamComponent` | `float GetCurrentAlpha()` | `YamaEngine/VFX/BeamTrailSystem.cs` | 113 |
| `GetCurrentFlashIntensity` | `LightningEffect` | `float GetCurrentFlashIntensity()` | `YamaEngine/VFX/WeatherSystem.cs` | 429 |
| `GetCurrentFrame` | `SubUVModule` | `(int Column, int Row, float UVX, float UVY) GetCurrentFrame(float particleLife, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 1176 |
| `GetCurrentOpacity` | `DecalComponent` | `float GetCurrentOpacity()` | `YamaEngine/VFX/DecalSystem.cs` | 164 |
| `GetCurrentTimeScale` | `ScreenEffectManager` | `float GetCurrentTimeScale()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 871 |
| `GetData` | `ArrayDataInterface` | `override object? GetData(int index)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 511 |
| `GetData` | `CurveDataInterface` | `override object? GetData(int index)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 561 |
| `GetData` | `StackDataInterface` | `abstract object? GetData(int index)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 469 |
| `GetData` | `TextureDataInterface` | `override object? GetData(int index)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 598 |
| `GetDataCount` | `ArrayDataInterface` | `override int GetDataCount()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 518 |
| `GetDataCount` | `CurveDataInterface` | `override int GetDataCount()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 562 |
| `GetDataCount` | `StackDataInterface` | `abstract int GetDataCount()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 472 |
| `GetDataCount` | `TextureDataInterface` | `override int GetDataCount()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 599 |
| `GetDependencies` | `ModuleDependencyGraph` | `List<StackModule> GetDependencies(string moduleId)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 296 |
| `GetDependencies` | `StackModule` | `virtual List<string> GetDependencies()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 728 |
| `GetDroplets` | `WaterDroplet` | `IReadOnlyList<WaterDroplet> GetDroplets()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 808 |
| `GetEffectiveDirection` | `WindSystem` | `Vector3 GetEffectiveDirection(float seed = 0f)` | `YamaEngine/VFX/WeatherSystem.cs` | 465 |
| `GetEffectiveSpeed` | `WindSystem` | `float GetEffectiveSpeed()` | `YamaEngine/VFX/WeatherSystem.cs` | 459 |
| `GetEffects` | `PostProcessChain` | `IReadOnlyList<PostProcessEffect> GetEffects()` | `YamaEngine/VFX/PostProcessSystem.cs` | 937 |
| `GetEmitter` | `FlowVFXStackSystem` | `StackEmitter? GetEmitter(string emitterId)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1455 |
| `GetEndPosition` | `BeamEmitter` | `Func<Vector3> GetEndPosition` | `YamaEngine/VFX/BeamTrailSystem.cs` | 252 |
| `GetFOVOffset` | `ScreenEffectManager` | `float GetFOVOffset()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 877 |
| `GetFloat` | `ModuleData` | `float GetFloat(string key)` | `YamaEngine/VFX/ParticleModules.cs` | 145 |
| `GetIndicators` | `DamageIndicator` | `IReadOnlyList<DamageIndicator> GetIndicators()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 124 |
| `GetIndices` | `RibbonRenderer` | `IReadOnlyList<ushort> GetIndices()` | `YamaEngine/VFX/BeamTrailSystem.cs` | 689 |
| `GetInitialVelocity` | `VelocityModule` | `Vector3 GetInitialVelocity(float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 633 |
| `GetInput` | `StackModule` | `ModuleInputPin? GetInput(string name)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 685 |
| `GetJitterOffset` | `TAAEffect` | `Vector2 GetJitterOffset()` | `YamaEngine/VFX/PostProcessSystem.cs` | 758 |
| `GetLifetime` | `LifetimeModule` | `float GetLifetime(float random)` | `YamaEngine/VFX/ParticleSystem.cs` | 589 |
| `GetLightColor` | `LightModule` | `Vector3 GetLightColor(ref Particle particle)` | `YamaEngine/VFX/ParticleSystem.cs` | 1085 |
| `GetLightIntensity` | `LightModule` | `float GetLightIntensity(ref Particle particle)` | `YamaEngine/VFX/ParticleSystem.cs` | 1092 |
| `GetLightPosition` | `LightModule` | `Vector3 GetLightPosition(ref Particle particle)` | `YamaEngine/VFX/ParticleSystem.cs` | 1080 |
| `GetOutput` | `StackModule` | `ModuleOutputPin? GetOutput(string name)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 693 |
| `GetParameter` | `StackParameterCollection` | `StackParameter? GetParameter(string name)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 391 |
| `GetParticleRef` | `ParticleSystem` | `ref Particle GetParticleRef(int index)` | `YamaEngine/VFX/ParticleSystem.cs` | 1970 |
| `GetProgress` | `ScreenTransitionEffect` | `float GetProgress()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 690 |
| `GetProjectionMatrix` | `DecalComponent` | `Matrix4x4 GetProjectionMatrix()` | `YamaEngine/VFX/DecalSystem.cs` | 192 |
| `GetRenderData` | `TrailRenderer` | `IReadOnlyList<RibbonVertex> GetRenderData(Vector3 cameraForward)` | `YamaEngine/VFX/BeamTrailSystem.cs` | 564 |
| `GetRibbonVertices` | `TrailDataExtended` | `void GetRibbonVertices(List<RibbonVertex> vertices, Vector3 cameraForward)` | `YamaEngine/VFX/BeamTrailSystem.cs` | 455 |
| `GetScaledDeltaTime` | `SlowMotionEffect` | `float GetScaledDeltaTime(float dt)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 471 |
| `GetSeasonFromProgress` | `SeasonParameters` | `static Season GetSeasonFromProgress(float yearProgress)` | `YamaEngine/VFX/WeatherSystem.cs` | 543 |
| `GetSeasonTemperature` | `SeasonParameters` | `float GetSeasonTemperature()` | `YamaEngine/VFX/WeatherSystem.cs` | 531 |
| `GetSortedModules` | `StackEmitter` | `List<StackModule> GetSortedModules()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 862 |
| `GetSpawnCount` | `SpawnRateModule` | `int GetSpawnCount(float dt, float deltaDistance)` | `YamaEngine/VFX/ParticleSystem.cs` | 546 |
| `GetSpawnCount` | `StackEmitter` | `int GetSpawnCount(float dt)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 901 |
| `GetSpawnPosition` | `ParticleEmitter` | `Vector3 GetSpawnPosition(float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 1299 |
| `GetStartPosition` | `BeamEmitter` | `Func<Vector3> GetStartPosition` | `YamaEngine/VFX/BeamTrailSystem.cs` | 251 |
| `GetSubTextureUV` | `TextureAtlas` | `void GetSubTextureUV(int index, out Vector2 uvOffset, out Vector2 uvScale)` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 126 |
| `GetTimeOfDay` | `SeasonParameters` | `TimeOfDay GetTimeOfDay(float hourOfDay)` | `YamaEngine/VFX/WeatherSystem.cs` | 551 |
| `GetUSize` | `SubUVModule` | `float GetUSize()` | `YamaEngine/VFX/ParticleSystem.cs` | 1197 |
| `GetVSize` | `SubUVModule` | `float GetVSize()` | `YamaEngine/VFX/ParticleSystem.cs` | 1198 |
| `GetValue` | `ModuleInputPin` | `object? GetValue(StackParameterCollection parameters)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 108 |
| `GetValue` | `ModuleOutputPin` | `object? GetValue(StackParameterCollection parameters)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 147 |
| `GetVector` | `ModuleData` | `Vector3 GetVector(string key)` | `YamaEngine/VFX/ParticleModules.cs` | 147 |
| `GetVertices` | `RibbonRenderer` | `IReadOnlyList<RibbonVertex> GetVertices()` | `YamaEngine/VFX/BeamTrailSystem.cs` | 688 |
| `GetVisibleDecals` | `DecalManager` | `List<DecalComponent> GetVisibleDecals()` | `YamaEngine/VFX/DecalSystem.cs` | 389 |
| `GetVisibleParticles` | `ParticleSystem` | `void GetVisibleParticles(Vector3 cameraPos, ref Matrix4x4 viewProj, List<int> visibleIndices)` | `YamaEngine/VFX/ParticleSystem.cs` | 1983 |
| `GetVolumeWeather` | `WeatherSystem` | `WeatherParameters GetVolumeWeather(Vector3 position)` | `YamaEngine/VFX/WeatherSystem.cs` | 642 |
| `GetWidthAt` | `BeamComponent` | `float GetWidthAt(float t)` | `YamaEngine/VFX/BeamTrailSystem.cs` | 195 |
| `GetWindDirectionVector` | `WeatherParameters` | `Vector3 GetWindDirectionVector()` | `YamaEngine/VFX/WeatherSystem.cs` | 107 |
| `GhostCount` | `LensFlareEffect` | `float GhostCount` | `YamaEngine/VFX/PostProcessSystem.cs` | 611 |
| `GhostRejection` | `TAAEffect` | `bool GhostRejection` | `YamaEngine/VFX/PostProcessSystem.cs` | 743 |
| `GhostSpread` | `LensFlareEffect` | `float GhostSpread` | `YamaEngine/VFX/PostProcessSystem.cs` | 612 |
| `GlobalIntensity` | `PostProcessRenderContext` | `float GlobalIntensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 62 |
| `GlobalIntensity` | `PostProcessVolume` | `float GlobalIntensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 114 |
| `GlobalIntensityMultiplier` | `PostProcessManager` | `float GlobalIntensityMultiplier` | `YamaEngine/VFX/PostProcessSystem.cs` | 1106 |
| `GlobalTime` | `ModuleData` | `float GlobalTime` | `YamaEngine/VFX/ParticleModules.cs` | 120 |
| `GradeColor` | `ColorGradingEffect` | `Vector4 GradeColor(Vector4 color)` | `YamaEngine/VFX/PostProcessSystem.cs` | 346 |
| `Gravity` | `GPUSimParameters` | `Vector3 Gravity` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 263 |
| `Gravity` | `ModuleData` | `Vector3 Gravity` | `YamaEngine/VFX/ParticleModules.cs` | 126 |
| `GravityModule` | `GravityModule` | `GravityModule(float gravityY = -9.81f)` | `YamaEngine/VFX/ParticleSystem.cs` | 722 |
| `GravityScale` | `GravityModule` | `float GravityScale = 1f` | `YamaEngine/VFX/ParticleSystem.cs` | 715 |
| `GroundFriction` | `WeatherSystem` | `float GroundFriction` | `YamaEngine/VFX/WeatherSystem.cs` | 600 |
| `GroundWetness` | `WeatherSystem` | `float GroundWetness` | `YamaEngine/VFX/WeatherSystem.cs` | 599 |
| `GustDuration` | `WindSystem` | `float GustDuration` | `YamaEngine/VFX/WeatherSystem.cs` | 442 |
| `GustInterval` | `WeatherParameters` | `float GustInterval` | `YamaEngine/VFX/WeatherSystem.cs` | 82 |
| `GustInterval` | `WindSystem` | `float GustInterval` | `YamaEngine/VFX/WeatherSystem.cs` | 443 |
| `GustSpeed` | `WeatherParameters` | `float GustSpeed` | `YamaEngine/VFX/WeatherSystem.cs` | 81 |
| `GustSpeed` | `WindSystem` | `float GustSpeed` | `YamaEngine/VFX/WeatherSystem.cs` | 441 |
| `HaloIntensity` | `LensFlareEffect` | `float HaloIntensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 614 |
| `HaloSize` | `LensFlareEffect` | `float HaloSize` | `YamaEngine/VFX/PostProcessSystem.cs` | 615 |
| `HasCycle` | `ModuleDependencyGraph` | `bool HasCycle()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 261 |
| `HasEmissive` | `DecalMaterial` | `bool HasEmissive` | `YamaEngine/VFX/DecalSystem.cs` | 96 |
| `HasFired` | `BurstInfo` | `bool HasFired` | `YamaEngine/VFX/ParticleSystem.cs` | 459 |
| `HasNormal` | `DecalMaterial` | `bool HasNormal` | `YamaEngine/VFX/DecalSystem.cs` | 90 |
| `HasRoughness` | `DecalMaterial` | `bool HasRoughness` | `YamaEngine/VFX/DecalSystem.cs` | 93 |
| `HasSnowOnTrees` | `SeasonParameters` | `bool HasSnowOnTrees` | `YamaEngine/VFX/WeatherSystem.cs` | 528 |
| `Head` | `TrailData` | `int Head` | `YamaEngine/VFX/ParticleSystem.cs` | 370 |
| `HeatDistortion` | `ScreenEffectManager` | `HeatDistortionEffect HeatDistortion` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 826 |
| `HeatDistortionEffect` | `HeatDistortionEffect` | `HeatDistortionEffect()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 557 |
| `HeatRadius` | `HeatDistortionEffect` | `float HeatRadius` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 555 |
| `HeatSourcePosition` | `HeatDistortionEffect` | `Vector3 HeatSourcePosition` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 554 |
| `Height` | `FogEffect` | `float Height` | `YamaEngine/VFX/WeatherSystem.cs` | 324 |
| `Height` | `RenderTexture` | `int Height` | `YamaEngine/VFX/PostProcessSystem.cs` | 70 |
| `Height` | `TextureAtlas` | `int Height = 512` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 109 |
| `Height` | `TextureAtlasEntry` | `int Height` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 151 |
| `HeightFog` | `FogEffect` | `bool HeightFog` | `YamaEngine/VFX/WeatherSystem.cs` | 328 |
| `HeightFogDensity` | `FogEffect` | `float HeightFogDensity` | `YamaEngine/VFX/WeatherSystem.cs` | 329 |
| `HeightFogFalloff` | `FogEffect` | `float HeightFogFalloff` | `YamaEngine/VFX/WeatherSystem.cs` | 330 |
| `HexagonalBokeh` | `DepthOfFieldEffect` | `bool HexagonalBokeh` | `YamaEngine/VFX/PostProcessSystem.cs` | 436 |
| `HexagonalDiffraction` | `LensFlareEffect` | `bool HexagonalDiffraction` | `YamaEngine/VFX/PostProcessSystem.cs` | 616 |
| `HistogramHighPercent` | `ExposureEffect` | `float HistogramHighPercent` | `YamaEngine/VFX/PostProcessSystem.cs` | 283 |
| `HistogramLowPercent` | `ExposureEffect` | `float HistogramLowPercent` | `YamaEngine/VFX/PostProcessSystem.cs` | 282 |
| `HistoryWeight` | `TAAEffect` | `float HistoryWeight` | `YamaEngine/VFX/PostProcessSystem.cs` | 744 |
| `HueShift` | `ColorGradingEffect` | `float HueShift` | `YamaEngine/VFX/PostProcessSystem.cs` | 331 |
| `Humidity` | `WeatherParameters` | `float Humidity` | `YamaEngine/VFX/WeatherSystem.cs` | 73 |
| `Id` | `DecalActor` | `Guid Id` | `YamaEngine/VFX/DecalSystem.cs` | 234 |
| `Id` | `DecalComponent` | `Guid Id` | `YamaEngine/VFX/DecalSystem.cs` | 111 |
| `Id` | `WeatherVolume` | `Guid Id` | `YamaEngine/VFX/WeatherSystem.cs` | 229 |
| `Identity` | `Matrix3x3` | `static readonly Matrix3x3 Identity = new Matrix3x3` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 19 |
| `Index` | `TextureAtlasEntry` | `int Index` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 141 |
| `IndicatorRadius` | `DamageIndicator` | `float IndicatorRadius` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 75 |
| `IndicatorSize` | `DamageIndicator` | `float IndicatorSize` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 76 |
| `IndirectArgsBuffer` | `GPUParticleSystem` | `object? IndirectArgsBuffer` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 201 |
| `InitialAlpha` | `AlphaModule` | `float InitialAlpha = 1f` | `YamaEngine/VFX/ParticleSystem.cs` | 808 |
| `InitialRotationMax` | `RotationModule` | `float InitialRotationMax = MathF.PI * 2` | `YamaEngine/VFX/ParticleSystem.cs` | 775 |
| `InitialRotationMin` | `RotationModule` | `float InitialRotationMin` | `YamaEngine/VFX/ParticleSystem.cs` | 774 |
| `Initialize` | `ColorModule` | `override void Initialize(ref Particle particle, Random rng, ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 245 |
| `Initialize` | `DecalActor` | `void Initialize()` | `YamaEngine/VFX/DecalSystem.cs` | 263 |
| `Initialize` | `FlowVFXStackSystem` | `void Initialize()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1478 |
| `Initialize` | `GPUParticleSystem` | `void Initialize()` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 218 |
| `Initialize` | `MeshModule` | `override void Initialize(ref Particle particle, Random rng, ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 508 |
| `Initialize` | `ModulePipeline` | `void Initialize(ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 768 |
| `Initialize` | `OrbitModule` | `override void Initialize(ref Particle particle, Random rng, ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 542 |
| `Initialize` | `Particle` | `void Initialize(float maxLife, float seed)` | `YamaEngine/VFX/ParticleSystem.cs` | 327 |
| `Initialize` | `ParticleModule` | `virtual void Initialize(ref Particle particle, Random rng, ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 169 |
| `Initialize` | `SizeModule` | `override void Initialize(ref Particle particle, Random rng, ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 305 |
| `Initialize` | `SpawnModule` | `override void Initialize(ref Particle particle, Random rng, ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 208 |
| `Initialize` | `SpriteModule` | `override void Initialize(ref Particle particle, Random rng, ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 460 |
| `Initialize` | `StackEmitter` | `void Initialize()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 870 |
| `InitializeParticle` | `AlphaModule` | `override void InitializeParticle(ref Particle particle, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 821 |
| `InitializeParticle` | `CollisionModule` | `override void InitializeParticle(ref Particle particle, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 869 |
| `InitializeParticle` | `EventModule` | `override void InitializeParticle(ref Particle particle, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 1253 |
| `InitializeParticle` | `LifetimeModule` | `override void InitializeParticle(ref Particle particle, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 596 |
| `InitializeParticle` | `ModuleStage` | `virtual void InitializeParticle(ref Particle particle, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 435 |
| `InitializeParticle` | `RotationModule` | `override void InitializeParticle(ref Particle particle, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 787 |
| `InitializeParticle` | `TrailModule` | `override void InitializeParticle(ref Particle particle, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 1120 |
| `InitializeParticle` | `VelocityModule` | `override void InitializeParticle(ref Particle particle, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 656 |
| `InputScale` | `FSREffect` | `float InputScale` | `YamaEngine/VFX/PostProcessSystem.cs` | 803 |
| `Inputs` | `StackModule` | `readonly List<ModuleInputPin> Inputs = new List<ModuleInputPin>()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 643 |
| `Intensity` | `BloomEffect` | `new float Intensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 145 |
| `Intensity` | `ChromaticAberrationEffect` | `new float Intensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 666 |
| `Intensity` | `FilmGrainEffect` | `new float Intensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 640 |
| `Intensity` | `LensFlareEffect` | `new float Intensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 610 |
| `Intensity` | `LightningEffect` | `float Intensity` | `YamaEngine/VFX/WeatherSystem.cs` | 367 |
| `Intensity` | `MotionBlurEffect` | `new float Intensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 473 |
| `Intensity` | `MotionVectorBlur` | `new float Intensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 872 |
| `Intensity` | `PostProcessEffect` | `float Intensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 84 |
| `Intensity` | `RadialBlurEffect` | `new float Intensity` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 484 |
| `Intensity` | `SSAOEffect` | `new float Intensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 501 |
| `Intensity` | `SSREffect` | `new float Intensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 537 |
| `Intensity` | `ScreenEffect` | `float Intensity` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 32 |
| `Intensity` | `VignetteEffect` | `new float Intensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 399 |
| `IntensityOverLife` | `LightModule` | `float IntensityOverLife = 1f` | `YamaEngine/VFX/ParticleSystem.cs` | 1070 |
| `InterfaceName` | `StackDataInterface` | `string InterfaceName` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 459 |
| `IntersectsSphere` | `BoundingFrustum` | `ContainmentType IntersectsSphere(Vector3 center, float radius)` | `YamaEngine/VFX/ParticleSystem.cs` | 1487 |
| `InverseViewProjection` | `PostProcessRenderContext` | `Matrix4x4 InverseViewProjection` | `YamaEngine/VFX/PostProcessSystem.cs` | 56 |
| `Invert` | `VignetteEffect` | `bool Invert` | `YamaEngine/VFX/PostProcessSystem.cs` | 404 |
| `IsActive` | `ScreenEffect` | `bool IsActive` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 31 |
| `IsActive` | `TrailData` | `bool IsActive` | `YamaEngine/VFX/ParticleSystem.cs` | 373 |
| `IsActive` | `TrailDataExtended` | `bool IsActive` | `YamaEngine/VFX/BeamTrailSystem.cs` | 386 |
| `IsAlive` | `Particle` | `bool IsAlive` | `YamaEngine/VFX/ParticleSystem.cs` | 300 |
| `IsAvailable` | `DLSSQualityPreset` | `bool IsAvailable` | `YamaEngine/VFX/PostProcessSystem.cs` | 848 |
| `IsBound` | `StackDataInterface` | `bool IsBound` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 460 |
| `IsConnected` | `ModuleInputPin` | `bool IsConnected` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 78 |
| `IsCritical` | `DamageIndicator` | `bool IsCritical` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 70 |
| `IsCurve` | `MinMaxCurve` | `bool IsCurve` | `YamaEngine/VFX/ParticleSystem.cs` | 113 |
| `IsDripping` | `WaterDroplet` | `bool IsDripping` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 709 |
| `IsEnabled` | `BeamComponent` | `bool IsEnabled` | `YamaEngine/VFX/BeamTrailSystem.cs` | 47 |
| `IsEnabled` | `BeamEmitter` | `bool IsEnabled` | `YamaEngine/VFX/BeamTrailSystem.cs` | 238 |
| `IsEnabled` | `DecalComponent` | `bool IsEnabled` | `YamaEngine/VFX/DecalSystem.cs` | 112 |
| `IsEnabled` | `ParticleEmitter` | `bool IsEnabled` | `YamaEngine/VFX/ParticleSystem.cs` | 1270 |
| `IsEnabled` | `PostProcessVolume` | `bool IsEnabled` | `YamaEngine/VFX/PostProcessSystem.cs` | 108 |
| `IsEnabled` | `RibbonRenderer` | `bool IsEnabled` | `YamaEngine/VFX/BeamTrailSystem.cs` | 587 |
| `IsEnabled` | `SplineBeam` | `bool IsEnabled` | `YamaEngine/VFX/BeamTrailSystem.cs` | 702 |
| `IsEnabled` | `StackEmitter` | `bool IsEnabled` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 766 |
| `IsEnabled` | `TrailRenderer` | `bool IsEnabled` | `YamaEngine/VFX/BeamTrailSystem.cs` | 532 |
| `IsEnabled` | `WeatherVolume` | `bool IsEnabled` | `YamaEngine/VFX/WeatherSystem.cs` | 230 |
| `IsExposed` | `StackParameter` | `bool IsExposed` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 344 |
| `IsFinished` | `ScreenEffect` | `virtual bool IsFinished` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 49 |
| `IsFlashing` | `LightningEffect` | `bool IsFlashing` | `YamaEngine/VFX/WeatherSystem.cs` | 374 |
| `IsGlobal` | `PostProcessVolume` | `bool IsGlobal` | `YamaEngine/VFX/PostProcessSystem.cs` | 119 |
| `IsGusting` | `WindSystem` | `bool IsGusting` | `YamaEngine/VFX/WeatherSystem.cs` | 445 |
| `IsInitialized` | `FlowVFXStackSystem` | `bool IsInitialized` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1429 |
| `IsOptional` | `ModuleDependency` | `bool IsOptional` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 175 |
| `IsPaused` | `ParticleSystem` | `bool IsPaused` | `YamaEngine/VFX/ParticleSystem.cs` | 1680 |
| `IsPlaying` | `ParticleSystem` | `bool IsPlaying` | `YamaEngine/VFX/ParticleSystem.cs` | 1679 |
| `IsRequired` | `ModuleInputPin` | `bool IsRequired` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 77 |
| `IsShaking` | `ShakeParams` | `bool IsShaking` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 261 |
| `IsShockwave` | `RadialBlurEffect` | `bool IsShockwave` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 490 |
| `IsTemporary` | `RenderTexture` | `bool IsTemporary` | `YamaEngine/VFX/PostProcessSystem.cs` | 73 |
| `IsTransitioning` | `WeatherSystem` | `bool IsTransitioning` | `YamaEngine/VFX/WeatherSystem.cs` | 578 |
| `IsTwoValues` | `MinMaxColorCurve` | `bool IsTwoValues` | `YamaEngine/VFX/ParticleSystem.cs` | 168 |
| `IsTwoValues` | `MinMaxCurve` | `bool IsTwoValues` | `YamaEngine/VFX/ParticleSystem.cs` | 112 |
| `IsValid` | `DecalActor` | `bool IsValid` | `YamaEngine/VFX/DecalSystem.cs` | 276 |
| `IsValid` | `StackDataInterface` | `virtual bool IsValid()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 475 |
| `IsVisible` | `BeamComponent` | `bool IsVisible` | `YamaEngine/VFX/BeamTrailSystem.cs` | 48 |
| `IsVisible` | `DecalComponent` | `bool IsVisible` | `YamaEngine/VFX/DecalSystem.cs` | 113 |
| `IsVisible` | `ParticleCullingSystem` | `bool IsVisible(ref Particle particle, Vector3 cameraPos, ref Matrix4x4 viewProj)` | `YamaEngine/VFX/ParticleSystem.cs` | 1522 |
| `IsVisible` | `SplineBeam` | `bool IsVisible` | `YamaEngine/VFX/BeamTrailSystem.cs` | 703 |
| `JitterSpread` | `TAAEffect` | `float JitterSpread` | `YamaEngine/VFX/PostProcessSystem.cs` | 738 |
| `KeyCount` | `ColorCurve` | `int KeyCount` | `YamaEngine/VFX/ParticleSystem.cs` | 236 |
| `KeyCount` | `FloatCurve` | `int KeyCount` | `YamaEngine/VFX/ParticleSystem.cs` | 206 |
| `Kill` | `ParticlePool` | `void Kill(int index)` | `YamaEngine/VFX/ParticleSystem.cs` | 1619 |
| `KillDeadParticles` | `ParticlePool` | `void KillDeadParticles()` | `YamaEngine/VFX/ParticleSystem.cs` | 1630 |
| `LODLevels` | `ParticleLODSystem` | `List<ParticleLODLevel> LODLevels = new List<ParticleLODLevel>` | `YamaEngine/VFX/ParticleSystem.cs` | 1427 |
| `LODSystem` | `ParticleSystem` | `ParticleLODSystem LODSystem` | `YamaEngine/VFX/ParticleSystem.cs` | 1696 |
| `Lacunarity` | `NoiseModule` | `float Lacunarity = 2f` | `YamaEngine/VFX/ParticleModules.cs` | 393 |
| `Lacunarity` | `TurbulenceModule` | `float Lacunarity = 2f` | `YamaEngine/VFX/ParticleSystem.cs` | 919 |
| `LastDrawCallCount` | `ParticleRenderer` | `int LastDrawCallCount` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 317 |
| `LastFrameCPUTime` | `ParticleSystem` | `float LastFrameCPUTime` | `YamaEngine/VFX/ParticleSystem.cs` | 1709 |
| `LastFrameGPUTime` | `ParticleSystem` | `float LastFrameGPUTime` | `YamaEngine/VFX/ParticleSystem.cs` | 1708 |
| `LastRenderedParticleCount` | `ParticleRenderer` | `int LastRenderedParticleCount` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 319 |
| `LeafFallAmount` | `SeasonParameters` | `float LeafFallAmount` | `YamaEngine/VFX/WeatherSystem.cs` | 529 |
| `Length` | `RibbonRenderer` | `float Length` | `YamaEngine/VFX/BeamTrailSystem.cs` | 594 |
| `LensDistortionEffect` | `LensDistortionEffect` | `LensDistortionEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 590 |
| `LensFlareEffect` | `LensFlareEffect` | `LensFlareEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 621 |
| `Lerp` | `MathHelperExt` | `static float Lerp(float a, float b, float t)` | `YamaEngine/VFX/BeamTrailSystem.cs` | 853 |
| `Lerp` | `WeatherParameters` | `static WeatherParameters Lerp(WeatherParameters a, WeatherParameters b, float t)` | `YamaEngine/VFX/WeatherSystem.cs` | 114 |
| `Level` | `ParticleLOD` | `int Level` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 164 |
| `Level` | `ParticleLODLevel` | `int Level` | `YamaEngine/VFX/ParticleSystem.cs` | 1416 |
| `Life` | `Particle` | `float Life` | `YamaEngine/VFX/ParticleSystem.cs` | 283 |
| `Life` | `TrailPoint` | `float Life` | `YamaEngine/VFX/ParticleSystem.cs` | 363 |
| `Life` | `WaterDroplet` | `float Life` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 705 |
| `LifeRatio` | `Particle` | `readonly float LifeRatio` | `YamaEngine/VFX/ParticleSystem.cs` | 307 |
| `Lifetime` | `BeamComponent` | `float Lifetime` | `YamaEngine/VFX/BeamTrailSystem.cs` | 86 |
| `Lifetime` | `DecalComponent` | `float Lifetime` | `YamaEngine/VFX/DecalSystem.cs` | 141 |
| `Lifetime` | `GPUEmitParameters` | `float Lifetime` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 252 |
| `Lifetime` | `Particle` | `float Lifetime` | `YamaEngine/VFX/ParticleSystem.cs` | 291 |
| `Lifetime` | `SplineBeam` | `float Lifetime` | `YamaEngine/VFX/BeamTrailSystem.cs` | 736 |
| `LifetimeMax` | `SpawnModule` | `float LifetimeMax = 2f` | `YamaEngine/VFX/ParticleModules.cs` | 196 |
| `LifetimeMin` | `SpawnModule` | `float LifetimeMin = 1f` | `YamaEngine/VFX/ParticleModules.cs` | 194 |
| `LifetimeModule` | `LifetimeModule` | `LifetimeModule(float minLife = 1f, float maxLife = 1f)` | `YamaEngine/VFX/ParticleSystem.cs` | 580 |
| `LifetimeVariance` | `GPUEmitParameters` | `float LifetimeVariance` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 253 |
| `Lift` | `ColorGradingEffect` | `Vector4 Lift` | `YamaEngine/VFX/PostProcessSystem.cs` | 321 |
| `LightColor` | `LightModule` | `Vector3 LightColor = Vector3.One` | `YamaEngine/VFX/ParticleSystem.cs` | 1069 |
| `LightColor` | `LightningEffect` | `Vector3 LightColor` | `YamaEngine/VFX/WeatherSystem.cs` | 371 |
| `LightIntensity` | `LightModule` | `float LightIntensity = 1f` | `YamaEngine/VFX/ParticleSystem.cs` | 1067 |
| `LightModule` | `LightModule` | `LightModule()` | `YamaEngine/VFX/ParticleSystem.cs` | 1073 |
| `LightRadius` | `LightModule` | `float LightRadius = 5f` | `YamaEngine/VFX/ParticleSystem.cs` | 1066 |
| `LightRadius` | `LightningEffect` | `float LightRadius` | `YamaEngine/VFX/WeatherSystem.cs` | 372 |
| `LightingMode` | `ParticleRenderer` | `ParticleLighting LightingMode = ParticleLighting.Unlit` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 291 |
| `Lightning` | `WeatherSystem` | `LightningEffect Lightning` | `YamaEngine/VFX/WeatherSystem.cs` | 585 |
| `LightningFrequency` | `WeatherParameters` | `float LightningFrequency` | `YamaEngine/VFX/WeatherSystem.cs` | 96 |
| `LightningIntensity` | `WeatherParameters` | `float LightningIntensity` | `YamaEngine/VFX/WeatherSystem.cs` | 97 |
| `LinearDrag` | `DragModule` | `float LinearDrag` | `YamaEngine/VFX/ParticleSystem.cs` | 739 |
| `LoadEffectSettings` | `PostProcessProfile` | `bool LoadEffectSettings(PostProcessEffect effect)` | `YamaEngine/VFX/PostProcessSystem.cs` | 1048 |
| `Looping` | `ParticleSystem` | `bool Looping` | `YamaEngine/VFX/ParticleSystem.cs` | 1682 |
| `LuminanceResponse` | `FilmGrainEffect` | `float LuminanceResponse` | `YamaEngine/VFX/PostProcessSystem.cs` | 642 |
| `LutSize` | `ColorLookupEffect` | `float LutSize` | `YamaEngine/VFX/PostProcessSystem.cs` | 897 |
| `LutTexture` | `ColorLookupEffect` | `string LutTexture` | `YamaEngine/VFX/PostProcessSystem.cs` | 895 |
| `M13` | `Matrix3x3` | `float M11, M12, M13` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 14 |
| `M23` | `Matrix3x3` | `float M21, M22, M23` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 15 |
| `M33` | `Matrix3x3` | `float M31, M32, M33` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 16 |
| `ManualEV` | `ExposureEffect` | `float ManualEV` | `YamaEngine/VFX/PostProcessSystem.cs` | 275 |
| `MaskTexture` | `ScreenTransitionEffect` | `string MaskTexture` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 603 |
| `Mass` | `SpawnModule` | `float Mass = 1f` | `YamaEngine/VFX/ParticleModules.cs` | 206 |
| `MasterChain` | `PostProcessManager` | `PostProcessChain MasterChain` | `YamaEngine/VFX/PostProcessSystem.cs` | 1095 |
| `Material` | `DecalComponent` | `DecalMaterial Material` | `YamaEngine/VFX/DecalSystem.cs` | 134 |
| `Material` | `ParticleRenderer` | `object? Material` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 301 |
| `Material` | `RibbonRenderer` | `string Material` | `YamaEngine/VFX/BeamTrailSystem.cs` | 588 |
| `Material` | `TrailRenderer` | `string Material` | `YamaEngine/VFX/BeamTrailSystem.cs` | 533 |
| `MaterialAsset` | `DecalComponent` | `string MaterialAsset` | `YamaEngine/VFX/DecalSystem.cs` | 135 |
| `MaterialAsset` | `ParticleEmitter` | `string MaterialAsset` | `YamaEngine/VFX/ParticleSystem.cs` | 1291 |
| `Matrix` | `BoundingFrustum` | `Matrix4x4 Matrix` | `YamaEngine/VFX/ParticleSystem.cs` | 1469 |
| `Matrix3x3` | `Matrix3x3` | `Matrix3x3(` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 24 |
| `Max` | `MinMaxColorCurve` | `Vector4 Max` | `YamaEngine/VFX/ParticleSystem.cs` | 167 |
| `Max` | `MinMaxCurve` | `float Max` | `YamaEngine/VFX/ParticleSystem.cs` | 111 |
| `MaxAccumulation` | `SnowEffect` | `float MaxAccumulation` | `YamaEngine/VFX/WeatherSystem.cs` | 300 |
| `MaxActiveDecals` | `DecalManager` | `int MaxActiveDecals` | `YamaEngine/VFX/DecalSystem.cs` | 291 |
| `MaxAge` | `KillModule` | `float MaxAge = 10f` | `YamaEngine/VFX/ParticleModules.cs` | 655 |
| `MaxBlurRadius` | `BloomEffect` | `float MaxBlurRadius` | `YamaEngine/VFX/PostProcessSystem.cs` | 151 |
| `MaxBokehRadius` | `DepthOfFieldEffect` | `float MaxBokehRadius` | `YamaEngine/VFX/PostProcessSystem.cs` | 434 |
| `MaxCollisionCount` | `KillModule` | `int MaxCollisionCount = 5` | `YamaEngine/VFX/ParticleModules.cs` | 661 |
| `MaxDistance` | `ParticleCullingSystem` | `float MaxDistance` | `YamaEngine/VFX/ParticleSystem.cs` | 1513 |
| `MaxDistance` | `ParticleLODLevel` | `float MaxDistance` | `YamaEngine/VFX/ParticleSystem.cs` | 1417 |
| `MaxDistance` | `SSREffect` | `float MaxDistance` | `YamaEngine/VFX/PostProcessSystem.cs` | 534 |
| `MaxDrawDistance` | `DecalManager` | `float MaxDrawDistance` | `YamaEngine/VFX/DecalSystem.cs` | 292 |
| `MaxDroplets` | `WaterDroplet` | `int MaxDroplets` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 712 |
| `MaxEV` | `ExposureEffect` | `float MaxEV` | `YamaEngine/VFX/PostProcessSystem.cs` | 280 |
| `MaxEventsPerFrame` | `EventModule` | `int MaxEventsPerFrame = 10` | `YamaEngine/VFX/ParticleSystem.cs` | 1213 |
| `MaxFloat` | `StackParameter` | `float MaxFloat` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 346 |
| `MaxIndicators` | `DamageIndicator` | `int MaxIndicators` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 74 |
| `MaxInt` | `StackParameter` | `int MaxInt` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 348 |
| `MaxIntensity` | `FilmGrainEffect` | `float MaxIntensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 645 |
| `MaxLife` | `Particle` | `float MaxLife` | `YamaEngine/VFX/ParticleSystem.cs` | 284 |
| `MaxLife` | `WaterDroplet` | `float MaxLife` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 706 |
| `MaxParticles` | `GPUParticleSystem` | `int MaxParticles = 1_000_000` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 193 |
| `MaxParticles` | `ParticleEmitter` | `int MaxParticles` | `YamaEngine/VFX/ParticleSystem.cs` | 1283 |
| `MaxParticles` | `StackEmitter` | `float MaxParticles` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 765 |
| `MaxPoints` | `RibbonModule` | `int MaxPoints = 100` | `YamaEngine/VFX/ParticleModules.cs` | 485 |
| `MaxPoints` | `TrailData` | `int MaxPoints` | `YamaEngine/VFX/ParticleSystem.cs` | 372 |
| `MaxPoints` | `TrailDataExtended` | `int MaxPoints` | `YamaEngine/VFX/BeamTrailSystem.cs` | 379 |
| `MaxRadius` | `MotionBlurEffect` | `float MaxRadius` | `YamaEngine/VFX/PostProcessSystem.cs` | 474 |
| `MaxRange` | `BeamComponent` | `float MaxRange` | `YamaEngine/VFX/BeamTrailSystem.cs` | 97 |
| `MaxSize` | `WaterDroplet` | `float MaxSize` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 715 |
| `MaxSpeed` | `GPUSimParameters` | `float MaxSpeed` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 267 |
| `MaxSteps` | `SSREffect` | `int MaxSteps` | `YamaEngine/VFX/PostProcessSystem.cs` | 533 |
| `MaxTotalParticles` | `ParticleSystem` | `int MaxTotalParticles` | `YamaEngine/VFX/ParticleSystem.cs` | 1692 |
| `MaxTrailPoints` | `TrailModule` | `int MaxTrailPoints = 64` | `YamaEngine/VFX/ParticleSystem.cs` | 1102 |
| `MaxValue` | `ModuleInputPin` | `float MaxValue` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 86 |
| `MaxVelocity` | `MotionVectorBlur` | `float MaxVelocity` | `YamaEngine/VFX/PostProcessSystem.cs` | 873 |
| `MaxVisibleParticles` | `ParticleRenderer` | `int MaxVisibleParticles = 10000` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 305 |
| `MeshAsset` | `MeshModule` | `object? MeshAsset` | `YamaEngine/VFX/ParticleModules.cs` | 502 |
| `MeshAsset` | `ParticleEmitter` | `string MeshAsset` | `YamaEngine/VFX/ParticleSystem.cs` | 1292 |
| `MeshScale` | `MeshModule` | `Vector3 MeshScale = Vector3.One` | `YamaEngine/VFX/ParticleModules.cs` | 506 |
| `MetallicScale` | `DecalMaterial` | `float MetallicScale` | `YamaEngine/VFX/DecalSystem.cs` | 75 |
| `Min` | `MinMaxColorCurve` | `Vector4 Min` | `YamaEngine/VFX/ParticleSystem.cs` | 166 |
| `Min` | `MinMaxCurve` | `float Min` | `YamaEngine/VFX/ParticleSystem.cs` | 110 |
| `MinAge` | `KillModule` | `float MinAge = 0f` | `YamaEngine/VFX/ParticleModules.cs` | 653 |
| `MinEV` | `ExposureEffect` | `float MinEV` | `YamaEngine/VFX/PostProcessSystem.cs` | 279 |
| `MinFloat` | `StackParameter` | `float MinFloat` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 345 |
| `MinInt` | `StackParameter` | `int MinInt` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 347 |
| `MinIntensity` | `FilmGrainEffect` | `float MinIntensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 644 |
| `MinMaxColorCurve` | `MinMaxColorCurve` | `MinMaxColorCurve(Vector4 value)` | `YamaEngine/VFX/ParticleSystem.cs` | 170 |
| `MinMaxColorCurve` | `MinMaxColorCurve` | `MinMaxColorCurve(Vector4 min, Vector4 max)` | `YamaEngine/VFX/ParticleSystem.cs` | 178 |
| `MinMaxColorCurve` | `MinMaxColorCurve` | `static implicit operator MinMaxColorCurve(Vector4 v)` | `YamaEngine/VFX/ParticleSystem.cs` | 199 |
| `MinMaxCurve` | `LifetimeModule` | `MinMaxCurve MinLifetime = new MinMaxCurve(1f)` | `YamaEngine/VFX/ParticleSystem.cs` | 576 |
| `MinMaxCurve` | `LifetimeModule` | `MinMaxCurve MaxLifetime = new MinMaxCurve(1f)` | `YamaEngine/VFX/ParticleSystem.cs` | 577 |
| `MinMaxCurve` | `MinMaxCurve` | `MinMaxCurve(float value)` | `YamaEngine/VFX/ParticleSystem.cs` | 116 |
| `MinMaxCurve` | `MinMaxCurve` | `MinMaxCurve(float min, float max)` | `YamaEngine/VFX/ParticleSystem.cs` | 126 |
| `MinMaxCurve` | `MinMaxCurve` | `MinMaxCurve(float min, float max, bool useCurve)` | `YamaEngine/VFX/ParticleSystem.cs` | 136 |
| `MinMaxCurve` | `MinMaxCurve` | `static implicit operator MinMaxCurve(float v)` | `YamaEngine/VFX/ParticleSystem.cs` | 159 |
| `MinMaxCurve` | `RotationModule` | `MinMaxCurve RotationSpeed = new MinMaxCurve(0f)` | `YamaEngine/VFX/ParticleSystem.cs` | 777 |
| `MinMaxCurve` | `TrailModule` | `MinMaxCurve WidthOverLife = new MinMaxCurve(0.5f)` | `YamaEngine/VFX/ParticleSystem.cs` | 1104 |
| `MinMaxCurve` | `VelocityModule` | `MinMaxCurve Speed = new MinMaxCurve(1f)` | `YamaEngine/VFX/ParticleSystem.cs` | 617 |
| `MinScreenSize` | `ParticleCullingSystem` | `float MinScreenSize` | `YamaEngine/VFX/ParticleSystem.cs` | 1514 |
| `MinSize` | `KillModule` | `float MinSize = 0f` | `YamaEngine/VFX/ParticleModules.cs` | 657 |
| `MinSize` | `WaterDroplet` | `float MinSize` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 714 |
| `MinSpeed` | `KillModule` | `float MinSpeed = 0f` | `YamaEngine/VFX/ParticleModules.cs` | 659 |
| `MinValue` | `ModuleInputPin` | `float MinValue` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 85 |
| `MipContributions` | `BloomEffect` | `float[] MipContributions` | `YamaEngine/VFX/PostProcessSystem.cs` | 150 |
| `ModuleDependency` | `ModuleDependency` | `ModuleDependency(StackModule source, StackModule target, string depType = "Data")` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 177 |
| `ModuleId` | `StackModule` | `string ModuleId` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 629 |
| `ModuleName` | `ParticleModuleCore` | `string ModuleName` | `YamaEngine/VFX/ParticleSystem.cs` | 416 |
| `ModuleName` | `ParticleModuleCoreCore` | `string ModuleName` | `YamaEngine/EngineSubsystemScaffold.cs` | 259 |
| `ModuleName` | `StackModule` | `string ModuleName` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 630 |
| `ModuleStack` | `StackEmitter` | `readonly List<StackModule> ModuleStack = new List<StackModule>()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 755 |
| `Modules` | `ModulePipeline` | `List<ParticleModule> Modules` | `YamaEngine/VFX/ParticleModules.cs` | 710 |
| `Modules` | `ParticleSystem` | `readonly List<ParticleModuleCore> Modules = new List<ParticleModuleCore>()` | `YamaEngine/VFX/ParticleSystem.cs` | 1686 |
| `MotionBlurEffect` | `MotionBlurEffect` | `MotionBlurEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 479 |
| `MotionVectorBlur` | `MotionVectorBlur` | `MotionVectorBlur()` | `YamaEngine/VFX/PostProcessSystem.cs` | 875 |
| `MotionVectorsEffect` | `MotionVectorsEffect` | `MotionVectorsEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 566 |
| `MultiAxis` | `OrbitModule` | `bool MultiAxis = false` | `YamaEngine/VFX/ParticleModules.cs` | 532 |
| `Name` | `BeamComponent` | `string Name` | `YamaEngine/VFX/BeamTrailSystem.cs` | 46 |
| `Name` | `BeamEmitter` | `string Name` | `YamaEngine/VFX/BeamTrailSystem.cs` | 237 |
| `Name` | `DecalComponent` | `string Name` | `YamaEngine/VFX/DecalSystem.cs` | 110 |
| `Name` | `DecalMaterial` | `string Name` | `YamaEngine/VFX/DecalSystem.cs` | 59 |
| `Name` | `GPUParticleSystem` | `string Name = "GPUParticles"` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 189 |
| `Name` | `ModuleInputPin` | `string Name` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 73 |
| `Name` | `ModuleOutputPin` | `string Name` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 135 |
| `Name` | `ParticleEmitter` | `string Name` | `YamaEngine/VFX/ParticleSystem.cs` | 1269 |
| `Name` | `ParticleModule` | `string Name = "Module"` | `YamaEngine/VFX/ParticleModules.cs` | 160 |
| `Name` | `ParticleRenderer` | `string Name = "ParticleRenderer"` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 283 |
| `Name` | `PostProcessVolume` | `string Name` | `YamaEngine/VFX/PostProcessSystem.cs` | 106 |
| `Name` | `RibbonRenderer` | `string Name` | `YamaEngine/VFX/BeamTrailSystem.cs` | 586 |
| `Name` | `SplineBeam` | `string Name` | `YamaEngine/VFX/BeamTrailSystem.cs` | 701 |
| `Name` | `StackParameter` | `string Name` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 338 |
| `Name` | `TextureAtlas` | `string Name = ""` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 105 |
| `Name` | `TextureAtlasEntry` | `string Name = ""` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 143 |
| `Name` | `TrailRenderer` | `string Name` | `YamaEngine/VFX/BeamTrailSystem.cs` | 531 |
| `Name` | `WeatherVolume` | `string Name` | `YamaEngine/VFX/WeatherSystem.cs` | 228 |
| `NativeResource` | `RenderTexture` | `object NativeResource` | `YamaEngine/VFX/PostProcessSystem.cs` | 72 |
| `NearFocusEnd` | `DepthOfFieldEffect` | `float NearFocusEnd` | `YamaEngine/VFX/PostProcessSystem.cs` | 429 |
| `NearFocusStart` | `DepthOfFieldEffect` | `float NearFocusStart` | `YamaEngine/VFX/PostProcessSystem.cs` | 428 |
| `NearTransitionWidth` | `DepthOfFieldEffect` | `float NearTransitionWidth` | `YamaEngine/VFX/PostProcessSystem.cs` | 438 |
| `NeedsCountReadback` | `GPUParticleSystem` | `bool NeedsCountReadback` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 213 |
| `NoiseFrequency` | `BeamComponent` | `float NoiseFrequency` | `YamaEngine/VFX/BeamTrailSystem.cs` | 80 |
| `NoiseFrequency` | `SplineBeam` | `float NoiseFrequency` | `YamaEngine/VFX/BeamTrailSystem.cs` | 725 |
| `NoiseScale` | `HeatDistortionEffect` | `float NoiseScale` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 549 |
| `NoiseScale` | `ScreenTransitionEffect` | `float NoiseScale` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 607 |
| `NoiseSeed` | `SplineBeam` | `float NoiseSeed` | `YamaEngine/VFX/BeamTrailSystem.cs` | 727 |
| `NoiseSpeed` | `BeamComponent` | `float NoiseSpeed` | `YamaEngine/VFX/BeamTrailSystem.cs` | 81 |
| `NoiseSpeed` | `HeatDistortionEffect` | `float NoiseSpeed` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 550 |
| `NoiseSpeed` | `SplineBeam` | `float NoiseSpeed` | `YamaEngine/VFX/BeamTrailSystem.cs` | 726 |
| `NoiseStrength` | `BeamComponent` | `float NoiseStrength` | `YamaEngine/VFX/BeamTrailSystem.cs` | 79 |
| `NoiseStrength` | `SplineBeam` | `float NoiseStrength` | `YamaEngine/VFX/BeamTrailSystem.cs` | 724 |
| `NoiseTexture` | `HeatDistortionEffect` | `string NoiseTexture` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 551 |
| `Normal` | `RibbonVertex` | `Vector3 Normal` | `YamaEngine/VFX/BeamTrailSystem.cs` | 519 |
| `NormalColor` | `DamageIndicator` | `Vector4 NormalColor` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 79 |
| `NormalIntensity` | `DecalMaterial` | `float NormalIntensity` | `YamaEngine/VFX/DecalSystem.cs` | 73 |
| `NormalTexture` | `DecalMaterial` | `string NormalTexture` | `YamaEngine/VFX/DecalSystem.cs` | 61 |
| `NormalizedAge` | `Particle` | `readonly float NormalizedAge` | `YamaEngine/VFX/ParticleSystem.cs` | 310 |
| `NotifyCollision` | `EventModule` | `void NotifyCollision(ref Particle particle)` | `YamaEngine/VFX/ParticleSystem.cs` | 1231 |
| `NotifyDeath` | `EventModule` | `void NotifyDeath(ref Particle particle)` | `YamaEngine/VFX/ParticleSystem.cs` | 1222 |
| `NotifySpawn` | `EventModule` | `void NotifySpawn(ref Particle particle)` | `YamaEngine/VFX/ParticleSystem.cs` | 1240 |
| `ORMTexture` | `DecalMaterial` | `string ORMTexture` | `YamaEngine/VFX/DecalSystem.cs` | 64 |
| `ObjectMotionBlur` | `MotionBlurEffect` | `bool ObjectMotionBlur` | `YamaEngine/VFX/PostProcessSystem.cs` | 475 |
| `Octaves` | `NoiseModule` | `int Octaves = 1` | `YamaEngine/VFX/ParticleModules.cs` | 389 |
| `Octaves` | `TurbulenceModule` | `int Octaves = 3` | `YamaEngine/VFX/ParticleSystem.cs` | 918 |
| `Offset` | `ColorGradingEffect` | `Vector4 Offset` | `YamaEngine/VFX/PostProcessSystem.cs` | 324 |
| `Offset` | `DecalMaterial` | `Vector2 Offset` | `YamaEngine/VFX/DecalSystem.cs` | 86 |
| `Offset` | `ShakeParams` | `Vector3 Offset` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 245 |
| `OnEvent` | `StackModule` | `virtual void OnEvent(string eventType, ref Particle particle, StackParameterCollection parameters)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 719 |
| `OnInitialize` | `StackModule` | `virtual void OnInitialize(StackParameterCollection parameters)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 707 |
| `OnLightningFlash` | `LightningEffect` | `event Action OnLightningFlash` | `YamaEngine/VFX/WeatherSystem.cs` | 380 |
| `OnParticleCollision` | `EventModule` | `event ParticleEventAction OnParticleCollision` | `YamaEngine/VFX/ParticleSystem.cs` | 1207 |
| `OnParticleDeath` | `EventModule` | `event ParticleEventAction OnParticleDeath` | `YamaEngine/VFX/ParticleSystem.cs` | 1206 |
| `OnParticleSpawn` | `EventModule` | `event ParticleEventAction OnParticleSpawn` | `YamaEngine/VFX/ParticleSystem.cs` | 1208 |
| `OnRender` | `StackModule` | `virtual void OnRender(ref Particle particle, StackParameterCollection parameters)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 716 |
| `OnReset` | `StackModule` | `virtual void OnReset()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 725 |
| `OnSeasonChanged` | `WeatherSystem` | `event Action<Season> OnSeasonChanged` | `YamaEngine/VFX/WeatherSystem.cs` | 606 |
| `OnSpawn` | `StackModule` | `virtual void OnSpawn(ref Particle particle, StackParameterCollection parameters)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 710 |
| `OnSystemInitialize` | `ParticleModule` | `virtual void OnSystemInitialize(ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 179 |
| `OnThunderSound` | `LightningEffect` | `event Action OnThunderSound` | `YamaEngine/VFX/WeatherSystem.cs` | 381 |
| `OnTick` | `StackModule` | `virtual void OnTick(float systemTime, float dt, StackParameterCollection parameters)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 722 |
| `OnTransitionComplete` | `ScreenTransitionEffect` | `event Action OnTransitionComplete` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 613 |
| `OnTransitionHalf` | `ScreenTransitionEffect` | `event Action OnTransitionHalf` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 612 |
| `OnTransitionStart` | `ScreenTransitionEffect` | `event Action OnTransitionStart` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 611 |
| `OnUpdate` | `StackModule` | `virtual void OnUpdate(ref Particle particle, float dt, StackParameterCollection parameters)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 713 |
| `OnWeatherChanged` | `WeatherSystem` | `event Action<WeatherType> OnWeatherChanged` | `YamaEngine/VFX/WeatherSystem.cs` | 605 |
| `OnlyEdgeSharpen` | `SharpenEffect` | `bool OnlyEdgeSharpen` | `YamaEngine/VFX/PostProcessSystem.cs` | 692 |
| `Opacity` | `DecalMaterial` | `float Opacity` | `YamaEngine/VFX/DecalSystem.cs` | 72 |
| `Operator` | `ToneMappingEffect` | `ToneMappingOperator Operator` | `YamaEngine/VFX/PostProcessSystem.cs` | 192 |
| `OrbitAngle` | `Particle` | `float OrbitAngle` | `YamaEngine/VFX/ParticleSystem.cs` | 297 |
| `OrbitRadius` | `Particle` | `float OrbitRadius` | `YamaEngine/VFX/ParticleSystem.cs` | 296 |
| `OrbitSpeed` | `OrbitModule` | `float OrbitSpeed = 1f` | `YamaEngine/VFX/ParticleModules.cs` | 526 |
| `Outputs` | `StackModule` | `readonly List<ModuleOutputPin> Outputs = new List<ModuleOutputPin>()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 644 |
| `OverrideSortMode` | `ParticleLOD` | `ParticleSortMode? OverrideSortMode` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 172 |
| `OverrideVolume` | `PostProcessManager` | `bool OverrideVolume` | `YamaEngine/VFX/PostProcessSystem.cs` | 1107 |
| `OverrideVolumeInstance` | `PostProcessManager` | `PostProcessVolume OverrideVolumeInstance` | `YamaEngine/VFX/PostProcessSystem.cs` | 1108 |
| `Padding` | `GPUEmitParameters` | `int Padding` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 255 |
| `Padding1` | `GPUSimParameters` | `int Padding1` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 268 |
| `Padding2` | `GPUSimParameters` | `int Padding2` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 269 |
| `Padding3` | `GPUSimParameters` | `int Padding3` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 270 |
| `Parameters` | `StackEmitter` | `StackParameterCollection Parameters` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 760 |
| `ParticleBuffer` | `GPUParticleSystem` | `object? ParticleBuffer` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 199 |
| `ParticleEventAction` | `EventModule` | `delegate void ParticleEventAction(ref Particle particle)` | `YamaEngine/VFX/ParticleSystem.cs` | 1204 |
| `ParticleModule` | `ModulePipeline` | `T? GetModule<T>() where T : ParticleModule` | `YamaEngine/VFX/ParticleModules.cs` | 735 |
| `ParticleModule` | `ModulePipeline` | `List<T> GetModules<T>() where T : ParticleModule` | `YamaEngine/VFX/ParticleModules.cs` | 747 |
| `ParticleModuleCoreCore` | `ParticleSystem` | `T FindModule<T>(string name) where T : ParticleModuleCoreCore` | `YamaEngine/VFX/ParticleSystem.cs` | 1760 |
| `ParticleMultiplier` | `ParticleLOD` | `float ParticleMultiplier = 1f` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 168 |
| `ParticlePool` | `ParticlePool` | `ParticlePool(int capacity)` | `YamaEngine/VFX/ParticleSystem.cs` | 1576 |
| `ParticleSize` | `DustEffect` | `float ParticleSize` | `YamaEngine/VFX/WeatherSystem.cs` | 348 |
| `ParticleSortComparer` | `ParticleSortComparer` | `ParticleSortComparer(float[] distances)` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 438 |
| `ParticleSystem` | `ParticleSystem` | `ParticleSystem(int maxParticles = 50000)` | `YamaEngine/VFX/ParticleSystem.cs` | 1715 |
| `Particles` | `ParticlePool` | `Span<Particle> Particles` | `YamaEngine/VFX/ParticleSystem.cs` | 1574 |
| `Pause` | `ParticleSystem` | `void Pause()` | `YamaEngine/VFX/ParticleSystem.cs` | 1778 |
| `PendingProfile` | `PostProcessManager` | `PostProcessProfile PendingProfile` | `YamaEngine/VFX/PostProcessSystem.cs` | 1097 |
| `PerlinShake` | `ShakeParams` | `void PerlinShake(float amplitude, float frequency, float duration, float decay = 1f)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 285 |
| `Persistence` | `NoiseModule` | `float Persistence = 0.5f` | `YamaEngine/VFX/ParticleModules.cs` | 391 |
| `Persistence` | `TurbulenceModule` | `float Persistence = 0.5f` | `YamaEngine/VFX/ParticleSystem.cs` | 920 |
| `PhysicalCamera` | `DepthOfFieldEffect` | `bool PhysicalCamera` | `YamaEngine/VFX/PostProcessSystem.cs` | 437 |
| `PincushionIntensity` | `LensDistortionEffect` | `float PincushionIntensity` | `YamaEngine/VFX/PostProcessSystem.cs` | 586 |
| `PipelineMode` | `StackEmitter` | `ExecutionPipelineMode PipelineMode` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 757 |
| `PlaneHeight` | `ParticleEmitter` | `float PlaneHeight` | `YamaEngine/VFX/ParticleSystem.cs` | 1278 |
| `PlaneWidth` | `ParticleEmitter` | `float PlaneWidth` | `YamaEngine/VFX/ParticleSystem.cs` | 1277 |
| `Play` | `ParticleSystem` | `void Play()` | `YamaEngine/VFX/ParticleSystem.cs` | 1771 |
| `PointCount` | `TrailDataExtended` | `int PointCount` | `YamaEngine/VFX/BeamTrailSystem.cs` | 385 |
| `PointLifetime` | `TrailDataExtended` | `float PointLifetime` | `YamaEngine/VFX/BeamTrailSystem.cs` | 380 |
| `Points` | `TrailData` | `TrailPoint[] Points` | `YamaEngine/VFX/ParticleSystem.cs` | 369 |
| `Pool` | `ParticleSystem` | `ParticlePool Pool` | `YamaEngine/VFX/ParticleSystem.cs` | 1693 |
| `PoolCount` | `DecalManager` | `int PoolCount` | `YamaEngine/VFX/DecalSystem.cs` | 298 |
| `Position` | `AttractorModule` | `Vector3 Position = Vector3.Zero` | `YamaEngine/VFX/ParticleModules.cs` | 580 |
| `Position` | `BeamPoint` | `Vector3 Position` | `YamaEngine/VFX/BeamTrailSystem.cs` | 839 |
| `Position` | `DecalActor` | `Vector3 Position` | `YamaEngine/VFX/DecalSystem.cs` | 238 |
| `Position` | `DecalComponent` | `Vector3 Position` | `YamaEngine/VFX/DecalSystem.cs` | 116 |
| `Position` | `GPUEmitParameters` | `Vector3 Position` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 246 |
| `Position` | `Particle` | `Vector3 Position` | `YamaEngine/VFX/ParticleSystem.cs` | 271 |
| `Position` | `RibbonVertex` | `Vector3 Position` | `YamaEngine/VFX/BeamTrailSystem.cs` | 516 |
| `Position` | `TrailPoint` | `Vector3 Position` | `YamaEngine/VFX/ParticleSystem.cs` | 360 |
| `Position` | `WaterDroplet` | `Vector2 Position` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 702 |
| `Position` | `WeatherVolume` | `Vector3 Position` | `YamaEngine/VFX/WeatherSystem.cs` | 233 |
| `PositionOffset` | `ParticleEmitter` | `Vector3 PositionOffset` | `YamaEngine/VFX/ParticleSystem.cs` | 1279 |
| `PostProcessEffect` | `PostProcessChain` | `T FindEffect<T>() where T : PostProcessEffect` | `YamaEngine/VFX/PostProcessSystem.cs` | 940 |
| `Power` | `ColorGradingEffect` | `Vector4 Power` | `YamaEngine/VFX/PostProcessSystem.cs` | 326 |
| `PreallocatePool` | `DecalManager` | `void PreallocatePool(int count)` | `YamaEngine/VFX/DecalSystem.cs` | 415 |
| `PrecipitationIntensity` | `WeatherParameters` | `float PrecipitationIntensity` | `YamaEngine/VFX/WeatherSystem.cs` | 86 |
| `PrecipitationSize` | `WeatherParameters` | `float PrecipitationSize` | `YamaEngine/VFX/WeatherSystem.cs` | 87 |
| `PrepareRenderData` | `ParticleRenderer` | `void PrepareRenderData(Particle[] particles, int count, Matrix4x4 viewProjection, float sizeMultiplier)` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 374 |
| `Pressure` | `WeatherParameters` | `float Pressure` | `YamaEngine/VFX/WeatherSystem.cs` | 74 |
| `PrevViewProjection` | `PostProcessRenderContext` | `Matrix4x4 PrevViewProjection` | `YamaEngine/VFX/PostProcessSystem.cs` | 57 |
| `PreviousPosition` | `Particle` | `Vector3 PreviousPosition` | `YamaEngine/VFX/ParticleSystem.cs` | 304 |
| `Priority` | `DecalComponent` | `float Priority` | `YamaEngine/VFX/DecalSystem.cs` | 148 |
| `Priority` | `PostProcessVolume` | `int Priority` | `YamaEngine/VFX/PostProcessSystem.cs` | 110 |
| `Priority` | `WeatherVolume` | `float Priority` | `YamaEngine/VFX/WeatherSystem.cs` | 240 |
| `ProfileBlendTime` | `PostProcessManager` | `float ProfileBlendTime` | `YamaEngine/VFX/PostProcessSystem.cs` | 1101 |
| `ProfileName` | `PostProcessProfile` | `string ProfileName` | `YamaEngine/VFX/PostProcessSystem.cs` | 1031 |
| `ProjectionType` | `DecalComponent` | `DecalProjectionType ProjectionType` | `YamaEngine/VFX/DecalSystem.cs` | 123 |
| `PulseDuration` | `BeamEmitter` | `float PulseDuration` | `YamaEngine/VFX/BeamTrailSystem.cs` | 243 |
| `PulseFadeIn` | `BeamEmitter` | `float PulseFadeIn` | `YamaEngine/VFX/BeamTrailSystem.cs` | 244 |
| `PulseFadeOut` | `BeamEmitter` | `float PulseFadeOut` | `YamaEngine/VFX/BeamTrailSystem.cs` | 245 |
| `PulseIntensity` | `DamageIndicator` | `float PulseIntensity` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 67 |
| `PulseInterval` | `BeamEmitter` | `float PulseInterval` | `YamaEngine/VFX/BeamTrailSystem.cs` | 242 |
| `PulseSpeed` | `DamageIndicator` | `float PulseSpeed` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 66 |
| `PulseSpeed` | `SplineBeam` | `float PulseSpeed` | `YamaEngine/VFX/BeamTrailSystem.cs` | 721 |
| `PulsingWidth` | `SplineBeam` | `bool PulsingWidth` | `YamaEngine/VFX/BeamTrailSystem.cs` | 720 |
| `Quadratic` | `DragModule` | `bool Quadratic` | `YamaEngine/VFX/ParticleSystem.cs` | 746 |
| `QuadraticDrag` | `DragModule` | `float QuadraticDrag` | `YamaEngine/VFX/ParticleSystem.cs` | 740 |
| `Quality` | `SSAOEffect` | `int Quality` | `YamaEngine/VFX/PostProcessSystem.cs` | 505 |
| `Quality` | `SSREffect` | `int Quality` | `YamaEngine/VFX/PostProcessSystem.cs` | 540 |
| `QualityPreset` | `DLSSQualityPreset` | `DLSSQualityPreset QualityPreset` | `YamaEngine/VFX/PostProcessSystem.cs` | 847 |
| `QualityPreset` | `FSRQualityPreset` | `FSRQualityPreset QualityPreset` | `YamaEngine/VFX/PostProcessSystem.cs` | 811 |
| `Radial` | `ChromaticAberrationEffect` | `bool Radial` | `YamaEngine/VFX/PostProcessSystem.cs` | 668 |
| `RadialBlur` | `ScreenEffectManager` | `RadialBlurEffect RadialBlur` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 825 |
| `RadialBlurEffect` | `RadialBlurEffect` | `RadialBlurEffect()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 495 |
| `RadialBlurIntensity` | `SlowMotionEffect` | `float RadialBlurIntensity` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 409 |
| `Radius` | `ForceType` | `float Radius = 10f` | `YamaEngine/VFX/ParticleSystem.cs` | 1003 |
| `Radius` | `SSAOEffect` | `float Radius` | `YamaEngine/VFX/PostProcessSystem.cs` | 499 |
| `Radius` | `SharpenEffect` | `float Radius` | `YamaEngine/VFX/PostProcessSystem.cs` | 691 |
| `RadiusDecay` | `OrbitModule` | `float RadiusDecay = 0f` | `YamaEngine/VFX/ParticleModules.cs` | 540 |
| `RadiusOffset` | `OrbitModule` | `float RadiusOffset = 0f` | `YamaEngine/VFX/ParticleModules.cs` | 524 |
| `Rain` | `WeatherSystem` | `RainEffect Rain` | `YamaEngine/VFX/WeatherSystem.cs` | 581 |
| `RainIntensity` | `RainEffect` | `float RainIntensity` | `YamaEngine/VFX/WeatherSystem.cs` | 265 |
| `RainTexture` | `RainEffect` | `string RainTexture` | `YamaEngine/VFX/WeatherSystem.cs` | 273 |
| `RandomDirection` | `VelocityModule` | `bool RandomDirection` | `YamaEngine/VFX/ParticleSystem.cs` | 622 |
| `RandomInitialRotation` | `RotationModule` | `bool RandomInitialRotation` | `YamaEngine/VFX/ParticleSystem.cs` | 776 |
| `RandomOffset` | `OrbitModule` | `float RandomOffset = 0.5f` | `YamaEngine/VFX/ParticleModules.cs` | 528 |
| `RandomSeed` | `Particle` | `float RandomSeed` | `YamaEngine/VFX/ParticleSystem.cs` | 288 |
| `RandomSeed` | `ShakeParams` | `float RandomSeed` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 247 |
| `RandomSeed` | `WaterDroplet` | `float RandomSeed` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 708 |
| `RandomStartColumn` | `SubUVModule` | `int RandomStartColumn` | `YamaEngine/VFX/ParticleSystem.cs` | 1163 |
| `RandomStartFrame` | `SubUVModule` | `bool RandomStartFrame` | `YamaEngine/VFX/ParticleSystem.cs` | 1161 |
| `RandomStartRow` | `SubUVModule` | `int RandomStartRow` | `YamaEngine/VFX/ParticleSystem.cs` | 1164 |
| `Range` | `AttractorModule` | `float Range = 10f` | `YamaEngine/VFX/ParticleModules.cs` | 586 |
| `Rate` | `SpawnRateModule` | `MinMaxCurve Rate` | `YamaEngine/VFX/ParticleSystem.cs` | 533 |
| `RateMultiplier` | `ParticleLODLevel` | `float RateMultiplier` | `YamaEngine/VFX/ParticleSystem.cs` | 1418 |
| `RateOverDistance` | `SpawnRateModule` | `float RateOverDistance` | `YamaEngine/VFX/ParticleSystem.cs` | 534 |
| `ReceiveShadows` | `BeamComponent` | `bool ReceiveShadows` | `YamaEngine/VFX/BeamTrailSystem.cs` | 91 |
| `ReceiveShadows` | `ParticleEmitter` | `bool ReceiveShadows` | `YamaEngine/VFX/ParticleSystem.cs` | 1290 |
| `RecoverySpeed` | `ScreenBloodEffect` | `float RecoverySpeed` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 142 |
| `RecoverySpeed` | `SlowMotionEffect` | `float RecoverySpeed` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 398 |
| `RedFlash` | `ScreenFlashEffect` | `void RedFlash(float intensity = 0.8f, float duration = 0.3f)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 207 |
| `Refraction` | `WaterDroplet` | `float Refraction` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 716 |
| `RefractionStrength` | `WaterDroplet` | `float RefractionStrength` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 704 |
| `RegisterDataInterface` | `StackModule` | `void RegisterDataInterface(string name, StackDataInterface dataInterface)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 701 |
| `RegisterVolume` | `PostProcessManager` | `void RegisterVolume(PostProcessVolume volume)` | `YamaEngine/VFX/PostProcessSystem.cs` | 1117 |
| `Release` | `PostProcessChain` | `void Release()` | `YamaEngine/VFX/PostProcessSystem.cs` | 1016 |
| `Release` | `PostProcessEffect` | `virtual void Release()` | `YamaEngine/VFX/PostProcessSystem.cs` | 93 |
| `RemoveConnection` | `ModuleOutputPin` | `void RemoveConnection(ModuleInputPin target)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 145 |
| `RemoveDecal` | `DecalManager` | `void RemoveDecal(DecalComponent decal)` | `YamaEngine/VFX/DecalSystem.cs` | 340 |
| `RemoveEffect` | `PostProcessChain` | `bool RemoveEffect(PostProcessEffect effect)` | `YamaEngine/VFX/PostProcessSystem.cs` | 934 |
| `RemoveEffect` | `ScreenEffectManager` | `bool RemoveEffect(ScreenEffect effect)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 847 |
| `RemoveEmitter` | `FlowVFXStackSystem` | `bool RemoveEmitter(string emitterId)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1441 |
| `RemoveModule` | `ModulePipeline` | `bool RemoveModule(ParticleModule module)` | `YamaEngine/VFX/ParticleModules.cs` | 727 |
| `RemoveModule` | `ParticleSystem` | `bool RemoveModule(ParticleModuleCore module)` | `YamaEngine/VFX/ParticleSystem.cs` | 1749 |
| `RemoveModule` | `StackEmitter` | `bool RemoveModule(string moduleId)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 796 |
| `RemoveVolume` | `WeatherSystem` | `bool RemoveVolume(WeatherVolume volume)` | `YamaEngine/VFX/WeatherSystem.cs` | 639 |
| `Render` | `BloomEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 162 |
| `Render` | `CasEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 789 |
| `Render` | `ChromaticAberrationEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 677 |
| `Render` | `ColorGradingEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 340 |
| `Render` | `ColorLookupEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 907 |
| `Render` | `DLSSQualityPreset` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 858 |
| `Render` | `DamageIndicator` | `override void Render(object renderContext)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 119 |
| `Render` | `DepthOfFieldEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 448 |
| `Render` | `ExposureEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 293 |
| `Render` | `FSRQualityPreset` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 826 |
| `Render` | `FXAAEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 725 |
| `Render` | `FilmGrainEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 653 |
| `Render` | `GPUParticleSystem` | `void Render()` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 233 |
| `Render` | `HeatDistortionEffect` | `override void Render(object renderContext)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 569 |
| `Render` | `LensDistortionEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 596 |
| `Render` | `LensFlareEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 627 |
| `Render` | `MotionBlurEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 486 |
| `Render` | `MotionVectorBlur` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 882 |
| `Render` | `MotionVectorsEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 572 |
| `Render` | `ParticleRenderer` | `void Render()` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 395 |
| `Render` | `PostProcessEffect` | `abstract void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 90 |
| `Render` | `PostProcessManager` | `void Render(RenderTexture source, RenderTexture destination, Vector3 cameraPosition)` | `YamaEngine/VFX/PostProcessSystem.cs` | 1193 |
| `Render` | `RadialBlurEffect` | `override void Render(object renderContext)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 535 |
| `Render` | `SSAOEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 518 |
| `Render` | `SSREffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 550 |
| `Render` | `ScreenBloodEffect` | `override void Render(object renderContext)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 169 |
| `Render` | `ScreenEffect` | `abstract void Render(object renderContext)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 40 |
| `Render` | `ScreenEffectManager` | `void Render(object renderContext)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 861 |
| `Render` | `ScreenFlashEffect` | `override void Render(object renderContext)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 222 |
| `Render` | `ScreenTransitionEffect` | `override void Render(object renderContext)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 684 |
| `Render` | `ShakeParams` | `override void Render(object renderContext)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 375 |
| `Render` | `SharpenEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 700 |
| `Render` | `SlowMotionEffect` | `override void Render(object renderContext)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 466 |
| `Render` | `TAAEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 767 |
| `Render` | `ToneMappingEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 209 |
| `Render` | `VignetteEffect` | `override void Render(RenderTexture source, RenderTexture destination, PostProcessRenderContext context)` | `YamaEngine/VFX/PostProcessSystem.cs` | 413 |
| `Render` | `WaterDroplet` | `override void Render(object renderContext)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 803 |
| `RenderContext` | `PostProcessManager` | `PostProcessRenderContext RenderContext` | `YamaEngine/VFX/PostProcessSystem.cs` | 1111 |
| `RenderDevice` | `PostProcessRenderContext` | `object RenderDevice` | `YamaEngine/VFX/PostProcessSystem.cs` | 63 |
| `RenderMode` | `ParticleEmitter` | `VFXParticleRenderMode RenderMode` | `YamaEngine/VFX/ParticleSystem.cs` | 1287 |
| `RenderMode` | `ParticleRenderer` | `ParticleRenderMode RenderMode = ParticleRenderMode.Sprite` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 285 |
| `RenderMode` | `TrailModule` | `TrailRenderMode RenderMode = TrailRenderMode.Ribbon` | `YamaEngine/VFX/ParticleSystem.cs` | 1101 |
| `RenderModules` | `ParticleSystem` | `readonly List<ParticleModuleCore> RenderModules = new List<ParticleModuleCore>()` | `YamaEngine/VFX/ParticleSystem.cs` | 1689 |
| `RenderParticle` | `StackEmitter` | `void RenderParticle(ref Particle particle)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 943 |
| `RenderShader` | `GPUParticleSystem` | `object? RenderShader` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 197 |
| `Repulse` | `AttractorModule` | `bool Repulse = false` | `YamaEngine/VFX/ParticleModules.cs` | 592 |
| `RequiresGPU` | `ModuleStage` | `bool RequiresGPU` | `YamaEngine/VFX/ParticleSystem.cs` | 432 |
| `RequiresHalfResolution` | `PostProcessChain` | `bool RequiresHalfResolution()` | `YamaEngine/VFX/PostProcessSystem.cs` | 956 |
| `RequiresHalfResolution` | `PostProcessEffect` | `bool RequiresHalfResolution` | `YamaEngine/VFX/PostProcessSystem.cs` | 86 |
| `RequiresMotionVectors` | `PostProcessChain` | `bool RequiresMotionVectors()` | `YamaEngine/VFX/PostProcessSystem.cs` | 948 |
| `RequiresMotionVectors` | `PostProcessEffect` | `bool RequiresMotionVectors` | `YamaEngine/VFX/PostProcessSystem.cs` | 87 |
| `Reset` | `BurstInfo` | `override void Reset()` | `YamaEngine/VFX/ParticleSystem.cs` | 514 |
| `Reset` | `FlowVFXStackSystem` | `void Reset()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1486 |
| `Reset` | `ModuleStage` | `virtual void Reset()` | `YamaEngine/VFX/ParticleSystem.cs` | 444 |
| `Reset` | `ParticleEmitter` | `void Reset()` | `YamaEngine/VFX/ParticleSystem.cs` | 1402 |
| `Reset` | `ParticlePool` | `void Reset()` | `YamaEngine/VFX/ParticleSystem.cs` | 1655 |
| `Reset` | `ParticleSystem` | `void Reset()` | `YamaEngine/VFX/ParticleSystem.cs` | 1792 |
| `Reset` | `PostProcessProfile` | `void Reset()` | `YamaEngine/VFX/PostProcessSystem.cs` | 1077 |
| `Reset` | `SpawnRateModule` | `override void Reset()` | `YamaEngine/VFX/ParticleSystem.cs` | 562 |
| `Reset` | `StackEmitter` | `void Reset()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 879 |
| `Reset` | `StackParameter` | `void Reset()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 370 |
| `Reset` | `TrailData` | `void Reset()` | `YamaEngine/VFX/ParticleSystem.cs` | 398 |
| `Reset` | `TrailDataExtended` | `void Reset()` | `YamaEngine/VFX/BeamTrailSystem.cs` | 445 |
| `Reset` | `TrailModule` | `override void Reset()` | `YamaEngine/VFX/ParticleSystem.cs` | 1148 |
| `ResetAccumulation` | `SnowEffect` | `void ResetAccumulation()` | `YamaEngine/VFX/WeatherSystem.cs` | 317 |
| `ResetAge` | `DecalComponent` | `void ResetAge()` | `YamaEngine/VFX/DecalSystem.cs` | 219 |
| `ResetAll` | `StackParameterCollection` | `void ResetAll()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 419 |
| `ResetStats` | `ParticleCullingSystem` | `void ResetStats()` | `YamaEngine/VFX/ParticleSystem.cs` | 1550 |
| `ResetTrail` | `TrailRenderer` | `void ResetTrail()` | `YamaEngine/VFX/BeamTrailSystem.cs` | 571 |
| `ResetUpdateTimer` | `TrailDataExtended` | `void ResetUpdateTimer()` | `YamaEngine/VFX/BeamTrailSystem.cs` | 442 |
| `Response` | `CollisionModule` | `VFXCollisionResponse Response = VFXCollisionResponse.Bounce` | `YamaEngine/VFX/ParticleSystem.cs` | 856 |
| `Right` | `DecalComponent` | `Vector3 Right` | `YamaEngine/VFX/DecalSystem.cs` | 120 |
| `RippleLifetime` | `RainEffect` | `float RippleLifetime` | `YamaEngine/VFX/WeatherSystem.cs` | 270 |
| `RippleTexture` | `RainEffect` | `string RippleTexture` | `YamaEngine/VFX/WeatherSystem.cs` | 275 |
| `RotateWithVelocity` | `MeshModule` | `bool RotateWithVelocity = false` | `YamaEngine/VFX/ParticleModules.cs` | 504 |
| `Rotation` | `DecalActor` | `Quaternion Rotation` | `YamaEngine/VFX/DecalSystem.cs` | 243 |
| `Rotation` | `DecalComponent` | `Quaternion Rotation` | `YamaEngine/VFX/DecalSystem.cs` | 117 |
| `Rotation` | `DecalMaterial` | `float Rotation` | `YamaEngine/VFX/DecalSystem.cs` | 87 |
| `Rotation` | `Particle` | `float Rotation` | `YamaEngine/VFX/ParticleSystem.cs` | 278 |
| `RotationEuler` | `ParticleEmitter` | `Vector3 RotationEuler` | `YamaEngine/VFX/ParticleSystem.cs` | 1280 |
| `RotationModule` | `RotationModule` | `RotationModule()` | `YamaEngine/VFX/ParticleSystem.cs` | 780 |
| `RotationOffset` | `ShakeParams` | `Quaternion RotationOffset` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 246 |
| `RotationOverLife` | `RotationModule` | `FloatCurve RotationOverLife` | `YamaEngine/VFX/ParticleSystem.cs` | 778 |
| `RotationSpeed` | `Particle` | `float RotationSpeed` | `YamaEngine/VFX/ParticleSystem.cs` | 279 |
| `RotationStrength` | `ForceType` | `float RotationStrength = 1f` | `YamaEngine/VFX/ParticleSystem.cs` | 1006 |
| `RoughnessScale` | `DecalMaterial` | `float RoughnessScale` | `YamaEngine/VFX/DecalSystem.cs` | 74 |
| `RoughnessTexture` | `DecalMaterial` | `string RoughnessTexture` | `YamaEngine/VFX/DecalSystem.cs` | 62 |
| `RoughnessThreshold` | `SSREffect` | `float RoughnessThreshold` | `YamaEngine/VFX/PostProcessSystem.cs` | 536 |
| `Rounded` | `VignetteEffect` | `bool Rounded` | `YamaEngine/VFX/PostProcessSystem.cs` | 403 |
| `Roundness` | `VignetteEffect` | `float Roundness` | `YamaEngine/VFX/PostProcessSystem.cs` | 401 |
| `Rows` | `SubUVModule` | `int Rows = 4` | `YamaEngine/VFX/ParticleSystem.cs` | 1159 |
| `Rows` | `TextureAtlas` | `int Rows = 4` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 113 |
| `SSAOEffect` | `SSAOEffect` | `SSAOEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 511 |
| `SSREffect` | `SSREffect` | `SSREffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 543 |
| `SampleCount` | `MotionBlurEffect` | `int SampleCount` | `YamaEngine/VFX/PostProcessSystem.cs` | 477 |
| `SampleCount` | `RadialBlurEffect` | `int SampleCount` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 487 |
| `SampleCount` | `SSAOEffect` | `int SampleCount` | `YamaEngine/VFX/PostProcessSystem.cs` | 502 |
| `SampleCount` | `TAAEffect` | `int SampleCount` | `YamaEngine/VFX/PostProcessSystem.cs` | 741 |
| `SampleCurve` | `CurveDataInterface` | `float SampleCurve(string name, float time)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 537 |
| `SamplingMode` | `MinMaxCurve` | `CurveSamplingMode SamplingMode` | `YamaEngine/VFX/ParticleSystem.cs` | 114 |
| `Saturation` | `ColorGradingEffect` | `float Saturation` | `YamaEngine/VFX/PostProcessSystem.cs` | 329 |
| `SaturationBoost` | `SlowMotionEffect` | `float SaturationBoost` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 411 |
| `SaveEffectSettings` | `PostProcessProfile` | `void SaveEffectSettings(PostProcessEffect effect)` | `YamaEngine/VFX/PostProcessSystem.cs` | 1036 |
| `SaveToProfile` | `PostProcessManager` | `void SaveToProfile(PostProcessProfile profile)` | `YamaEngine/VFX/PostProcessSystem.cs` | 1266 |
| `Scale` | `LensDistortionEffect` | `float Scale` | `YamaEngine/VFX/PostProcessSystem.cs` | 587 |
| `Scatter` | `BloomEffect` | `float Scatter` | `YamaEngine/VFX/PostProcessSystem.cs` | 146 |
| `ScreenBlood` | `ScreenEffectManager` | `ScreenBloodEffect ScreenBlood` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 821 |
| `ScreenBloodEffect` | `ScreenBloodEffect` | `ScreenBloodEffect()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 144 |
| `ScreenEffectManager` | `ScreenEffectManager` | `ScreenEffectManager()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 830 |
| `ScreenFlash` | `ScreenEffectManager` | `ScreenFlashEffect ScreenFlash` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 822 |
| `ScreenFlashEffect` | `ScreenFlashEffect` | `ScreenFlashEffect()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 188 |
| `ScreenHeight` | `PostProcessRenderContext` | `int ScreenHeight` | `YamaEngine/VFX/PostProcessSystem.cs` | 52 |
| `ScreenShake` | `ScreenEffectManager` | `ScreenShakeSystem ScreenShake` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 823 |
| `ScreenShakeSystem` | `ShakeParams` | `ScreenShakeSystem()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 263 |
| `ScreenSpace` | `LensFlareEffect` | `bool ScreenSpace` | `YamaEngine/VFX/PostProcessSystem.cs` | 618 |
| `ScreenTransition` | `ScreenEffectManager` | `ScreenTransitionEffect ScreenTransition` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 827 |
| `ScreenTransitionEffect` | `ScreenTransitionEffect` | `ScreenTransitionEffect()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 616 |
| `ScreenWidth` | `PostProcessRenderContext` | `int ScreenWidth` | `YamaEngine/VFX/PostProcessSystem.cs` | 51 |
| `ScrollSpeed` | `NoiseModule` | `float ScrollSpeed = 1f` | `YamaEngine/VFX/ParticleModules.cs` | 383 |
| `ScrollSpeed` | `SplineBeam` | `float ScrollSpeed` | `YamaEngine/VFX/BeamTrailSystem.cs` | 730 |
| `Season` | `WeatherSystem` | `SeasonParameters Season` | `YamaEngine/VFX/WeatherSystem.cs` | 593 |
| `SecondaryAxis` | `OrbitModule` | `Vector3 SecondaryAxis = Vector3.UnitX` | `YamaEngine/VFX/ParticleModules.cs` | 534 |
| `SecondarySpeed` | `OrbitModule` | `float SecondarySpeed = 0.5f` | `YamaEngine/VFX/ParticleModules.cs` | 536 |
| `Segments` | `RibbonRenderer` | `int Segments` | `YamaEngine/VFX/BeamTrailSystem.cs` | 595 |
| `Segments` | `SplineBeam` | `int Segments` | `YamaEngine/VFX/BeamTrailSystem.cs` | 707 |
| `SelectLOD` | `ParticleRenderer` | `int SelectLOD(float cameraDistance)` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 418 |
| `SetActiveCount` | `ParticleEmitter` | `void SetActiveCount(int count)` | `YamaEngine/VFX/ParticleSystem.cs` | 1397 |
| `SetArray` | `ArrayDataInterface` | `void SetArray(Array? array)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 488 |
| `SetDirection` | `DecalComponent` | `void SetDirection(Vector3 forward)` | `YamaEngine/VFX/DecalSystem.cs` | 203 |
| `SetFloat` | `ModuleData` | `void SetFloat(string key, float value)` | `YamaEngine/VFX/ParticleModules.cs` | 144 |
| `SetGlobalParameter` | `FlowVFXStackSystem` | `void SetGlobalParameter(string name, object value)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1463 |
| `SetModuleData` | `ModulePipeline` | `void SetModuleData(ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 760 |
| `SetNormal` | `DecalComponent` | `void SetNormal(Vector3 normal)` | `YamaEngine/VFX/DecalSystem.cs` | 213 |
| `SetParameterValue` | `StackParameterCollection` | `void SetParameterValue(string name, object? value)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 408 |
| `SetParticle` | `ParticleSystem` | `void SetParticle(int index, in Particle particle)` | `YamaEngine/VFX/ParticleSystem.cs` | 1977 |
| `SetPreset` | `FSRQualityPreset` | `void SetPreset(FSRQualityPreset preset)` | `YamaEngine/VFX/PostProcessSystem.cs` | 820 |
| `SetTexture` | `TextureDataInterface` | `void SetTexture(object? texture, int width, int height)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 577 |
| `SetValue` | `StackParameter` | `void SetValue(object? value)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 365 |
| `SetVector` | `ModuleData` | `void SetVector(string key, Vector3 value)` | `YamaEngine/VFX/ParticleModules.cs` | 146 |
| `SetWeather` | `WeatherSystem` | `void SetWeather(WeatherType type)` | `YamaEngine/VFX/WeatherSystem.cs` | 611 |
| `SetWeather` | `WeatherSystem` | `void SetWeather(WeatherParameters target)` | `YamaEngine/VFX/WeatherSystem.cs` | 617 |
| `SetWeatherImmediate` | `WeatherSystem` | `void SetWeatherImmediate(WeatherType type)` | `YamaEngine/VFX/WeatherSystem.cs` | 624 |
| `SetupDefaultChain` | `PostProcessManager` | `void SetupDefaultChain()` | `YamaEngine/VFX/PostProcessSystem.cs` | 1126 |
| `Shake` | `ShakeParams` | `void Shake(float amplitude, float frequency, float duration, float decay = 1f)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 270 |
| `ShakeWithFOV` | `ShakeParams` | `void ShakeWithFOV(float amplitude, float frequency, float duration, float fovOffset)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 300 |
| `Shape` | `ParticleEmitter` | `EmitterShape Shape` | `YamaEngine/VFX/ParticleSystem.cs` | 1273 |
| `Shape` | `VelocityModule` | `EmitterShape Shape = EmitterShape.Cone` | `YamaEngine/VFX/ParticleSystem.cs` | 618 |
| `SharpenClamp` | `TAAEffect` | `float SharpenClamp` | `YamaEngine/VFX/PostProcessSystem.cs` | 740 |
| `SharpenEffect` | `SharpenEffect` | `SharpenEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 694 |
| `SharpenStrength` | `TAAEffect` | `float SharpenStrength` | `YamaEngine/VFX/PostProcessSystem.cs` | 739 |
| `Sharpness` | `CasEffect` | `float Sharpness` | `YamaEngine/VFX/PostProcessSystem.cs` | 780 |
| `Sharpness` | `FSREffect` | `float Sharpness` | `YamaEngine/VFX/PostProcessSystem.cs` | 802 |
| `ShockwaveRadius` | `RadialBlurEffect` | `float ShockwaveRadius` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 491 |
| `ShockwaveSpeed` | `RadialBlurEffect` | `float ShockwaveSpeed` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 493 |
| `ShockwaveWidth` | `RadialBlurEffect` | `float ShockwaveWidth` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 492 |
| `ShouldAddPoint` | `TrailDataExtended` | `bool ShouldAddPoint()` | `YamaEngine/VFX/BeamTrailSystem.cs` | 440 |
| `Simulate` | `GPUParticleSystem` | `void Simulate(float deltaTime)` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 228 |
| `SimulationSpace` | `ModuleData` | `ParticleSimulationSpace SimulationSpace` | `YamaEngine/VFX/ParticleModules.cs` | 138 |
| `SimulationSpace` | `ParticleEmitter` | `ParticleSimulationSpace SimulationSpace` | `YamaEngine/VFX/ParticleSystem.cs` | 1284 |
| `Size` | `FilmGrainEffect` | `float Size` | `YamaEngine/VFX/PostProcessSystem.cs` | 641 |
| `Size` | `GPUEmitParameters` | `float Size` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 251 |
| `Size` | `Particle` | `Vector2 Size` | `YamaEngine/VFX/ParticleSystem.cs` | 277 |
| `Size` | `WaterDroplet` | `float Size` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 703 |
| `SizeMax` | `SpawnModule` | `float SizeMax = 0.2f` | `YamaEngine/VFX/ParticleModules.cs` | 200 |
| `SizeMin` | `SpawnModule` | `float SizeMin = 0.1f` | `YamaEngine/VFX/ParticleModules.cs` | 198 |
| `SizeMultiplier` | `ModuleData` | `float SizeMultiplier` | `YamaEngine/VFX/ParticleModules.cs` | 128 |
| `SizeMultiplier` | `ParticleLODLevel` | `float SizeMultiplier` | `YamaEngine/VFX/ParticleSystem.cs` | 1419 |
| `SkyBrightness` | `WeatherParameters` | `float SkyBrightness` | `YamaEngine/VFX/WeatherSystem.cs` | 104 |
| `SkyColor` | `WeatherParameters` | `Vector3 SkyColor` | `YamaEngine/VFX/WeatherSystem.cs` | 102 |
| `Slope` | `ColorGradingEffect` | `Vector4 Slope` | `YamaEngine/VFX/PostProcessSystem.cs` | 325 |
| `SlowMotion` | `ScreenEffectManager` | `SlowMotionEffect SlowMotion` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 824 |
| `SlowMotionDuration` | `SlowMotionEffect` | `float SlowMotionDuration` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 400 |
| `SlowMotionEffect` | `SlowMotionEffect` | `SlowMotionEffect()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 414 |
| `Smoothness` | `VignetteEffect` | `float Smoothness` | `YamaEngine/VFX/PostProcessSystem.cs` | 400 |
| `Snow` | `WeatherSystem` | `SnowEffect Snow` | `YamaEngine/VFX/WeatherSystem.cs` | 582 |
| `SnowAccumulation` | `WeatherParameters` | `float SnowAccumulation` | `YamaEngine/VFX/WeatherSystem.cs` | 88 |
| `SnowIntensity` | `SnowEffect` | `float SnowIntensity` | `YamaEngine/VFX/WeatherSystem.cs` | 292 |
| `SnowTexture` | `SnowEffect` | `string SnowTexture` | `YamaEngine/VFX/WeatherSystem.cs` | 303 |
| `SortMode` | `ParticleEmitter` | `VFXParticleSortMode SortMode` | `YamaEngine/VFX/ParticleSystem.cs` | 1288 |
| `SortMode` | `ParticleRenderer` | `ParticleSortMode SortMode = ParticleSortMode.ViewSort` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 287 |
| `SortOrder` | `DecalComponent` | `DecalSortOrder SortOrder` | `YamaEngine/VFX/DecalSystem.cs` | 124 |
| `SortOrder` | `SpriteModule` | `float SortOrder = 0f` | `YamaEngine/VFX/ParticleModules.cs` | 456 |
| `SortOrderValue` | `DecalComponent` | `int SortOrderValue` | `YamaEngine/VFX/DecalSystem.cs` | 145 |
| `SortParticles` | `ParticleRenderer` | `void SortParticles(Particle[] particles, int count, Vector3 cameraPosition, Vector3 cameraForward)` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 324 |
| `SortVisibleDecals` | `DecalManager` | `void SortVisibleDecals()` | `YamaEngine/VFX/DecalSystem.cs` | 401 |
| `SoundDampening` | `WeatherSystem` | `float SoundDampening` | `YamaEngine/VFX/WeatherSystem.cs` | 601 |
| `Source` | `ModuleDependency` | `StackModule Source` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 172 |
| `SpawnBurstModule` | `BurstInfo` | `SpawnBurstModule()` | `YamaEngine/VFX/ParticleSystem.cs` | 467 |
| `SpawnDecal` | `DecalManager` | `DecalComponent SpawnDecal(Vector3 position, Vector3 normal, Vector3 size,` | `YamaEngine/VFX/DecalSystem.cs` | 302 |
| `SpawnModules` | `ParticleSystem` | `readonly List<ParticleModuleCore> SpawnModules = new List<ParticleModuleCore>()` | `YamaEngine/VFX/ParticleSystem.cs` | 1687 |
| `SpawnParticle` | `ModulePipeline` | `void SpawnParticle(ref Particle particle, Random rng)` | `YamaEngine/VFX/ParticleModules.cs` | 780 |
| `SpawnParticle` | `StackEmitter` | `void SpawnParticle(ref Particle particle)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 911 |
| `SpawnParticles` | `ModulePipeline` | `void SpawnParticles(Particle[] particles, int count, Random rng)` | `YamaEngine/VFX/ParticleModules.cs` | 810 |
| `SpawnRate` | `StackEmitter` | `float SpawnRate` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 763 |
| `SpawnRate` | `WaterDroplet` | `float SpawnRate` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 713 |
| `SpawnRateModule` | `SpawnRateModule` | `SpawnRateModule(float rate = 10f)` | `YamaEngine/VFX/ParticleSystem.cs` | 538 |
| `Speed` | `GPUEmitParameters` | `float Speed` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 249 |
| `Speed` | `WindSystem` | `float Speed` | `YamaEngine/VFX/WeatherSystem.cs` | 440 |
| `SpeedDown` | `ExposureEffect` | `float SpeedDown` | `YamaEngine/VFX/PostProcessSystem.cs` | 285 |
| `SpeedMax` | `SpawnModule` | `float SpeedMax = 5f` | `YamaEngine/VFX/ParticleModules.cs` | 204 |
| `SpeedMin` | `SpawnModule` | `float SpeedMin = 1f` | `YamaEngine/VFX/ParticleModules.cs` | 202 |
| `SpeedOverLife` | `VelocityModule` | `FloatCurve SpeedOverLife` | `YamaEngine/VFX/ParticleSystem.cs` | 623 |
| `SpeedUp` | `ExposureEffect` | `float SpeedUp` | `YamaEngine/VFX/PostProcessSystem.cs` | 284 |
| `SpeedVariance` | `GPUEmitParameters` | `float SpeedVariance` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 250 |
| `SphereRadius` | `DecalComponent` | `float SphereRadius` | `YamaEngine/VFX/DecalSystem.cs` | 131 |
| `SphereRadius` | `ParticleEmitter` | `float SphereRadius` | `YamaEngine/VFX/ParticleSystem.cs` | 1275 |
| `SphereRadius` | `WeatherVolume` | `float SphereRadius` | `YamaEngine/VFX/WeatherSystem.cs` | 235 |
| `Splash` | `WaterDroplet` | `void Splash(Vector2 position, int count = 5, float spread = 0.1f)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 731 |
| `SplashSize` | `RainEffect` | `float SplashSize` | `YamaEngine/VFX/WeatherSystem.cs` | 269 |
| `SplashTexture` | `RainEffect` | `string SplashTexture` | `YamaEngine/VFX/WeatherSystem.cs` | 274 |
| `SpringTemp` | `SeasonParameters` | `float SpringTemp` | `YamaEngine/VFX/WeatherSystem.cs` | 520 |
| `StackEmitter` | `StackEmitter` | `StackEmitter()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 776 |
| `StackModule` | `StackEmitter` | `T? FindModule<T>(string name) where T : StackModule` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 811 |
| `StackParameter` | `StackParameter` | `StackParameter(string name, StackParameterType type, object? defaultValue)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 350 |
| `Stage` | `AttractorModule` | `override ModuleExecutionStage Stage` | `YamaEngine/VFX/ParticleModules.cs` | 575 |
| `Stage` | `ColorModule` | `override ModuleExecutionStage Stage` | `YamaEngine/VFX/ParticleModules.cs` | 234 |
| `Stage` | `KillModule` | `override ModuleExecutionStage Stage` | `YamaEngine/VFX/ParticleModules.cs` | 648 |
| `Stage` | `MeshModule` | `override ModuleExecutionStage Stage` | `YamaEngine/VFX/ParticleModules.cs` | 499 |
| `Stage` | `ModuleStage` | `ModuleStage Stage` | `YamaEngine/VFX/ParticleSystem.cs` | 426 |
| `Stage` | `NoiseModule` | `override ModuleExecutionStage Stage` | `YamaEngine/VFX/ParticleModules.cs` | 372 |
| `Stage` | `OrbitModule` | `override ModuleExecutionStage Stage` | `YamaEngine/VFX/ParticleModules.cs` | 519 |
| `Stage` | `ParticleModule` | `abstract ModuleExecutionStage Stage` | `YamaEngine/VFX/ParticleModules.cs` | 164 |
| `Stage` | `RibbonModule` | `override ModuleExecutionStage Stage` | `YamaEngine/VFX/ParticleModules.cs` | 472 |
| `Stage` | `SizeModule` | `override ModuleExecutionStage Stage` | `YamaEngine/VFX/ParticleModules.cs` | 294 |
| `Stage` | `SpawnModule` | `override ModuleExecutionStage Stage` | `YamaEngine/VFX/ParticleModules.cs` | 191 |
| `Stage` | `SpriteModule` | `override ModuleExecutionStage Stage` | `YamaEngine/VFX/ParticleModules.cs` | 449 |
| `Stage` | `StackModule` | `StackModuleStage Stage` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 637 |
| `StartDistance` | `FogEffect` | `float StartDistance` | `YamaEngine/VFX/WeatherSystem.cs` | 326 |
| `StartPosition` | `BeamComponent` | `Vector3 StartPosition` | `YamaEngine/VFX/BeamTrailSystem.cs` | 51 |
| `StartScale` | `SizeModule` | `float StartScale = 1f` | `YamaEngine/VFX/ParticleModules.cs` | 301 |
| `StartSpace` | `BeamComponent` | `TransformSpace StartSpace` | `YamaEngine/VFX/BeamTrailSystem.cs` | 53 |
| `StepSize` | `SSREffect` | `float StepSize` | `YamaEngine/VFX/PostProcessSystem.cs` | 539 |
| `Stop` | `ParticleSystem` | `void Stop()` | `YamaEngine/VFX/ParticleSystem.cs` | 1784 |
| `Stop` | `ScreenEffect` | `virtual void Stop()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 46 |
| `Strength` | `AttractorModule` | `float Strength = 10f` | `YamaEngine/VFX/ParticleModules.cs` | 584 |
| `Strength` | `ForceType` | `float Strength = 10f` | `YamaEngine/VFX/ParticleSystem.cs` | 1002 |
| `Strength` | `GravityModule` | `float Strength = 9.81f` | `YamaEngine/VFX/ParticleSystem.cs` | 720 |
| `Strength` | `NoiseModule` | `float Strength = 1f` | `YamaEngine/VFX/ParticleModules.cs` | 375 |
| `Strength` | `TurbulenceModule` | `float Strength = 1f` | `YamaEngine/VFX/ParticleSystem.cs` | 916 |
| `SubTextureCount` | `TextureAtlas` | `int SubTextureCount` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 115 |
| `SubUVModule` | `SubUVModule` | `SubUVModule(int columns = 4, int rows = 4)` | `YamaEngine/VFX/ParticleSystem.cs` | 1167 |
| `SubpixelQuality` | `FXAAEffect` | `float SubpixelQuality` | `YamaEngine/VFX/PostProcessSystem.cs` | 713 |
| `SummerTemp` | `SeasonParameters` | `float SummerTemp` | `YamaEngine/VFX/WeatherSystem.cs` | 521 |
| `SunColor` | `WeatherParameters` | `Vector3 SunColor` | `YamaEngine/VFX/WeatherSystem.cs` | 103 |
| `SunIntensity` | `WeatherParameters` | `float SunIntensity` | `YamaEngine/VFX/WeatherSystem.cs` | 100 |
| `SwitchProfile` | `PostProcessManager` | `void SwitchProfile(PostProcessProfile newProfile)` | `YamaEngine/VFX/PostProcessSystem.cs` | 1229 |
| `SwitchToCPU` | `ParticleSystem` | `void SwitchToCPU()` | `YamaEngine/VFX/ParticleSystem.cs` | 2042 |
| `SwitchToGPU` | `ParticleSystem` | `void SwitchToGPU()` | `YamaEngine/VFX/ParticleSystem.cs` | 2034 |
| `SystemName` | `ParticleSystem` | `string SystemName` | `YamaEngine/VFX/ParticleSystem.cs` | 1678 |
| `SystemTime` | `ParticleEmitter` | `float SystemTime` | `YamaEngine/VFX/ParticleSystem.cs` | 1295 |
| `SystemTime` | `ParticleSystem` | `float SystemTime` | `YamaEngine/VFX/ParticleSystem.cs` | 1700 |
| `SystemTime` | `PostProcessRenderContext` | `float SystemTime` | `YamaEngine/VFX/PostProcessSystem.cs` | 54 |
| `T` | `StackParameter` | `T GetValue<T>()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 359 |
| `TAAEffect` | `TAAEffect` | `TAAEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 751 |
| `Target` | `ModuleDependency` | `StackModule Target` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 173 |
| `TargetBrightness` | `ExposureEffect` | `float TargetBrightness` | `YamaEngine/VFX/PostProcessSystem.cs` | 277 |
| `TargetTimeScale` | `SlowMotionEffect` | `float TargetTimeScale` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 396 |
| `TargetWeather` | `WeatherSystem` | `WeatherParameters TargetWeather` | `YamaEngine/VFX/WeatherSystem.cs` | 575 |
| `Temperature` | `ColorGradingEffect` | `float Temperature` | `YamaEngine/VFX/PostProcessSystem.cs` | 327 |
| `Temperature` | `WeatherParameters` | `float Temperature` | `YamaEngine/VFX/WeatherSystem.cs` | 72 |
| `TemporalFilter` | `SSAOEffect` | `bool TemporalFilter` | `YamaEngine/VFX/PostProcessSystem.cs` | 508 |
| `TemporalFilter` | `SSREffect` | `bool TemporalFilter` | `YamaEngine/VFX/PostProcessSystem.cs` | 538 |
| `Texture` | `BeamComponent` | `string Texture` | `YamaEngine/VFX/BeamTrailSystem.cs` | 63 |
| `Texture` | `RibbonRenderer` | `string Texture` | `YamaEngine/VFX/BeamTrailSystem.cs` | 589 |
| `Texture` | `SplineBeam` | `string Texture` | `YamaEngine/VFX/BeamTrailSystem.cs` | 714 |
| `Texture` | `TextureAtlas` | `object? Texture` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 117 |
| `Texture` | `TrailRenderer` | `string Texture` | `YamaEngine/VFX/BeamTrailSystem.cs` | 534 |
| `TextureDataInterface` | `TextureDataInterface` | `TextureDataInterface()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 572 |
| `TextureTiling` | `RibbonModule` | `float TextureTiling = 1f` | `YamaEngine/VFX/ParticleModules.cs` | 483 |
| `Thickness` | `SSAOEffect` | `float Thickness` | `YamaEngine/VFX/PostProcessSystem.cs` | 504 |
| `Thickness` | `SSREffect` | `float Thickness` | `YamaEngine/VFX/PostProcessSystem.cs` | 535 |
| `Threshold` | `BloomEffect` | `float Threshold` | `YamaEngine/VFX/PostProcessSystem.cs` | 144 |
| `Threshold` | `LensFlareEffect` | `float Threshold` | `YamaEngine/VFX/PostProcessSystem.cs` | 609 |
| `ThunderDelay` | `LightningEffect` | `float ThunderDelay` | `YamaEngine/VFX/WeatherSystem.cs` | 373 |
| `Tick` | `FlowVFXStackSystem` | `void Tick(float dt)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1509 |
| `Tick` | `ParticleEmitter` | `void Tick(float dt)` | `YamaEngine/VFX/ParticleSystem.cs` | 1391 |
| `Tick` | `StackEmitter` | `void Tick(float dt)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 888 |
| `TileCount` | `BeamComponent` | `float TileCount` | `YamaEngine/VFX/BeamTrailSystem.cs` | 64 |
| `Tiling` | `DecalMaterial` | `Vector2 Tiling` | `YamaEngine/VFX/DecalSystem.cs` | 85 |
| `Time` | `BurstInfo` | `float Time` | `YamaEngine/VFX/ParticleSystem.cs` | 456 |
| `TimeOfDayHours` | `WeatherSystem` | `float TimeOfDayHours` | `YamaEngine/VFX/WeatherSystem.cs` | 595 |
| `TimeScale` | `SlowMotionEffect` | `float TimeScale` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 395 |
| `TimeScale` | `TurbulenceModule` | `float TimeScale = 1f` | `YamaEngine/VFX/ParticleSystem.cs` | 923 |
| `TimeSpeed` | `WeatherSystem` | `float TimeSpeed` | `YamaEngine/VFX/WeatherSystem.cs` | 596 |
| `Tint` | `ColorGradingEffect` | `float Tint` | `YamaEngine/VFX/PostProcessSystem.cs` | 328 |
| `Tint` | `ColorLookupEffect` | `Vector4 Tint` | `YamaEngine/VFX/PostProcessSystem.cs` | 898 |
| `ToneMappingEffect` | `ToneMappingEffect` | `ToneMappingEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 202 |
| `TonemapColor` | `ToneMappingEffect` | `Vector3 TonemapColor(Vector3 color, float exposure)` | `YamaEngine/VFX/PostProcessSystem.cs` | 216 |
| `TopologicalSort` | `ModuleDependencyGraph` | `List<StackModule> TopologicalSort()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 217 |
| `TotalActiveParticles` | `ParticleSystem` | `int TotalActiveParticles` | `YamaEngine/VFX/ParticleSystem.cs` | 1701 |
| `TotalBurstParticlesEmitted` | `BurstInfo` | `int TotalBurstParticlesEmitted` | `YamaEngine/VFX/ParticleSystem.cs` | 465 |
| `TotalChecked` | `ParticleCullingSystem` | `int TotalChecked` | `YamaEngine/VFX/ParticleSystem.cs` | 1520 |
| `TotalKilledThisFrame` | `ParticleSystem` | `int TotalKilledThisFrame` | `YamaEngine/VFX/ParticleSystem.cs` | 1707 |
| `TotalSpawnedThisFrame` | `ParticleSystem` | `int TotalSpawnedThisFrame` | `YamaEngine/VFX/ParticleSystem.cs` | 1706 |
| `TraceBehind` | `SSREffect` | `bool TraceBehind` | `YamaEngine/VFX/PostProcessSystem.cs` | 541 |
| `Trail` | `TrailRenderer` | `TrailDataExtended Trail` | `YamaEngine/VFX/BeamTrailSystem.cs` | 546 |
| `TrailData` | `TrailData` | `TrailData(int maxPoints)` | `YamaEngine/VFX/ParticleSystem.cs` | 375 |
| `TrailLifetime` | `TrailModule` | `float TrailLifetime = 0.5f` | `YamaEngine/VFX/ParticleSystem.cs` | 1106 |
| `TrailModule` | `TrailModule` | `TrailModule()` | `YamaEngine/VFX/ParticleSystem.cs` | 1113 |
| `TrailSegments` | `TrailModule` | `int TrailSegments = 16` | `YamaEngine/VFX/ParticleSystem.cs` | 1107 |
| `TrailWidth` | `TrailModule` | `float TrailWidth = 0.5f` | `YamaEngine/VFX/ParticleSystem.cs` | 1103 |
| `TransitionProgress` | `WeatherSystem` | `float TransitionProgress` | `YamaEngine/VFX/WeatherSystem.cs` | 576 |
| `TransitionSpeed` | `FogEffect` | `float TransitionSpeed` | `YamaEngine/VFX/WeatherSystem.cs` | 331 |
| `TransitionSpeed` | `SlowMotionEffect` | `float TransitionSpeed` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 397 |
| `TransitionSpeed` | `WeatherSystem` | `float TransitionSpeed` | `YamaEngine/VFX/WeatherSystem.cs` | 577 |
| `Trigger` | `ScreenBloodEffect` | `override void Trigger()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 150 |
| `Trigger` | `ScreenEffect` | `virtual void Trigger()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 43 |
| `Trigger` | `ScreenTransitionEffect` | `override void Trigger()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 658 |
| `TriggerEvent` | `BeamEmitter` | `void TriggerEvent()` | `YamaEngine/VFX/BeamTrailSystem.cs` | 326 |
| `TriggerEvent` | `StackEmitter` | `void TriggerEvent(string eventType, ref Particle particle)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 956 |
| `TriggerFlash` | `ScreenFlashEffect` | `void TriggerFlash(Vector4 color, float intensity, float duration)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 194 |
| `TriggerShockwave` | `RadialBlurEffect` | `void TriggerShockwave(Vector2 center, float width, float speed, float duration)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 512 |
| `TriggerSpeedLines` | `RadialBlurEffect` | `void TriggerSpeedLines(float intensity, float duration, Vector2? center = null)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 502 |
| `TryGetTrail` | `TrailModule` | `bool TryGetTrail(int particleHash, out TrailData trail)` | `YamaEngine/VFX/ParticleSystem.cs` | 1143 |
| `TrySpawn` | `ParticlePool` | `bool TrySpawn(out int index, out Particle particle)` | `YamaEngine/VFX/ParticleSystem.cs` | 1592 |
| `Turbulence` | `WeatherParameters` | `float Turbulence` | `YamaEngine/VFX/WeatherSystem.cs` | 83 |
| `Turbulence` | `WindSystem` | `float Turbulence` | `YamaEngine/VFX/WeatherSystem.cs` | 444 |
| `TurbulenceModule` | `TurbulenceModule` | `TurbulenceModule(float strength = 1f)` | `YamaEngine/VFX/ParticleSystem.cs` | 927 |
| `TwoSided` | `SpriteModule` | `bool TwoSided = true` | `YamaEngine/VFX/ParticleModules.cs` | 458 |
| `Type` | `AttractorModule` | `AttractorType Type = AttractorType.Point` | `YamaEngine/VFX/ParticleModules.cs` | 578 |
| `Type` | `ForceType` | `ForceType Type = ForceType.Attract` | `YamaEngine/VFX/ParticleSystem.cs` | 999 |
| `Type` | `ScreenTransitionEffect` | `TransitionType Type` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 601 |
| `Type` | `StackParameter` | `StackParameterType Type` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 340 |
| `Type` | `WeatherParameters` | `WeatherType Type` | `YamaEngine/VFX/WeatherSystem.cs` | 69 |
| `UV` | `BeamPoint` | `Vector2 UV` | `YamaEngine/VFX/BeamTrailSystem.cs` | 842 |
| `UV` | `RibbonVertex` | `Vector2 UV` | `YamaEngine/VFX/BeamTrailSystem.cs` | 517 |
| `UVOffset` | `TextureAtlasEntry` | `Vector2 UVOffset` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 145 |
| `UVScale` | `TextureAtlasEntry` | `Vector2 UVScale` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 147 |
| `Unbind` | `ArrayDataInterface` | `override void Unbind()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 505 |
| `Unbind` | `CurveDataInterface` | `override void Unbind()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 555 |
| `Unbind` | `StackDataInterface` | `abstract void Unbind()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 466 |
| `Unbind` | `TextureDataInterface` | `override void Unbind()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 592 |
| `UnregisterVolume` | `PostProcessManager` | `bool UnregisterVolume(PostProcessVolume volume)` | `YamaEngine/VFX/PostProcessSystem.cs` | 1123 |
| `Up` | `DecalComponent` | `Vector3 Up` | `YamaEngine/VFX/DecalSystem.cs` | 119 |
| `Update` | `AttractorModule` | `override void Update(ref Particle particle, float deltaTime, ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 594 |
| `Update` | `BeamComponent` | `void Update(float dt)` | `YamaEngine/VFX/BeamTrailSystem.cs` | 100 |
| `Update` | `BeamEmitter` | `void Update(float dt)` | `YamaEngine/VFX/BeamTrailSystem.cs` | 261 |
| `Update` | `ColorModule` | `override void Update(ref Particle particle, float deltaTime, ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 253 |
| `Update` | `DamageIndicator` | `override void Update(float dt)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 107 |
| `Update` | `DecalActor` | `void Update(float dt)` | `YamaEngine/VFX/DecalSystem.cs` | 270 |
| `Update` | `DecalComponent` | `void Update(float dt)` | `YamaEngine/VFX/DecalSystem.cs` | 151 |
| `Update` | `DecalManager` | `void Update(float dt, Vector3 cameraPosition)` | `YamaEngine/VFX/DecalSystem.cs` | 350 |
| `Update` | `DustEffect` | `void Update(float dt, float intensity, Vector3 windDir, float windSpd)` | `YamaEngine/VFX/WeatherSystem.cs` | 354 |
| `Update` | `EventModule` | `override void Update(float systemTime, float dt)` | `YamaEngine/VFX/ParticleSystem.cs` | 1248 |
| `Update` | `FogEffect` | `void Update(float dt, float targetDensity)` | `YamaEngine/VFX/WeatherSystem.cs` | 337 |
| `Update` | `HeatDistortionEffect` | `override void Update(float dt)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 563 |
| `Update` | `KillModule` | `override void Update(ref Particle particle, float deltaTime, ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 665 |
| `Update` | `LightningEffect` | `void Update(float dt)` | `YamaEngine/VFX/WeatherSystem.cs` | 383 |
| `Update` | `ModuleStage` | `virtual void Update(float systemTime, float dt)` | `YamaEngine/VFX/ParticleSystem.cs` | 441 |
| `Update` | `NoiseModule` | `override void Update(ref Particle particle, float deltaTime, ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 395 |
| `Update` | `OrbitModule` | `override void Update(ref Particle particle, float deltaTime, ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 548 |
| `Update` | `ParticleModule` | `virtual void Update(ref Particle particle, float deltaTime, ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 174 |
| `Update` | `ParticleSystem` | `void Update(float dt, Vector3 cameraPosition, ref Matrix4x4 viewProjection)` | `YamaEngine/VFX/ParticleSystem.cs` | 1811 |
| `Update` | `RadialBlurEffect` | `override void Update(float dt)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 523 |
| `Update` | `RainEffect` | `void Update(float dt, float intensity)` | `YamaEngine/VFX/WeatherSystem.cs` | 283 |
| `Update` | `RibbonModule` | `override void Update(ref Particle particle, float deltaTime, ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 487 |
| `Update` | `ScreenBloodEffect` | `override void Update(float dt)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 156 |
| `Update` | `ScreenEffect` | `abstract void Update(float dt)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 37 |
| `Update` | `ScreenEffectManager` | `void Update(float dt)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 850 |
| `Update` | `ScreenFlashEffect` | `override void Update(float dt)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 210 |
| `Update` | `ScreenTransitionEffect` | `override void Update(float dt)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 665 |
| `Update` | `ShakeParams` | `override void Update(float dt)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 316 |
| `Update` | `SizeModule` | `override void Update(ref Particle particle, float deltaTime, ModuleData data)` | `YamaEngine/VFX/ParticleModules.cs` | 317 |
| `Update` | `SlowMotionEffect` | `override void Update(float dt)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 436 |
| `Update` | `SnowEffect` | `void Update(float dt, float intensity)` | `YamaEngine/VFX/WeatherSystem.cs` | 305 |
| `Update` | `SplineBeam` | `void Update(float dt)` | `YamaEngine/VFX/BeamTrailSystem.cs` | 820 |
| `Update` | `TrailDataExtended` | `void Update(float dt)` | `YamaEngine/VFX/BeamTrailSystem.cs` | 418 |
| `Update` | `TrailRenderer` | `void Update(float dt, Vector3 currentPosition, Vector4 color, float width, Vector3 cameraForward)` | `YamaEngine/VFX/BeamTrailSystem.cs` | 550 |
| `Update` | `WaterDroplet` | `override void Update(float dt)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 753 |
| `Update` | `WeatherSystem` | `void Update(float dt, Vector3? cameraPosition = null)` | `YamaEngine/VFX/WeatherSystem.cs` | 660 |
| `Update` | `WindSystem` | `void Update(float dt)` | `YamaEngine/VFX/WeatherSystem.cs` | 477 |
| `UpdateAllBindings` | `FlowVFXStackSystem` | `void UpdateAllBindings()` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 1469 |
| `UpdateAndRender` | `FlowVFXRenderBridge` | `void UpdateAndRender(RHICommandList cmd, FlowVFXParticleSimulationReal simulation, in CameraData camera)` | `YamaEngine/VFX/FlowVFXRenderBridge.cs` | 34 |
| `UpdateAutoExposure` | `ExposureEffect` | `void UpdateAutoExposure(float dt, float averageLuminance)` | `YamaEngine/VFX/PostProcessSystem.cs` | 298 |
| `UpdateAutoExposure` | `PostProcessManager` | `void UpdateAutoExposure(float dt, float averageLuminance)` | `YamaEngine/VFX/PostProcessSystem.cs` | 1275 |
| `UpdateBindings` | `StackEmitter` | `void UpdateBindings(Dictionary<string, object> gameParams)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 828 |
| `UpdateInterval` | `TrailDataExtended` | `float UpdateInterval` | `YamaEngine/VFX/BeamTrailSystem.cs` | 381 |
| `UpdateInterval` | `TrailModule` | `float UpdateInterval = 0.01f` | `YamaEngine/VFX/ParticleSystem.cs` | 1108 |
| `UpdateModules` | `ParticleSystem` | `readonly List<ParticleModuleCore> UpdateModules = new List<ParticleModuleCore>()` | `YamaEngine/VFX/ParticleSystem.cs` | 1688 |
| `UpdateParticle` | `AlphaModule` | `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 826 |
| `UpdateParticle` | `CollisionModule` | `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 874 |
| `UpdateParticle` | `DragModule` | `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 756 |
| `UpdateParticle` | `ForceType` | `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 1014 |
| `UpdateParticle` | `GravityModule` | `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 729 |
| `UpdateParticle` | `LifetimeModule` | `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 602 |
| `UpdateParticle` | `ModulePipeline` | `void UpdateParticle(ref Particle particle, float deltaTime)` | `YamaEngine/VFX/ParticleModules.cs` | 795 |
| `UpdateParticle` | `ModuleStage` | `virtual void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 438 |
| `UpdateParticle` | `RotationModule` | `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 795 |
| `UpdateParticle` | `StackEmitter` | `void UpdateParticle(ref Particle particle, float dt)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 927 |
| `UpdateParticle` | `TrailModule` | `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 1125 |
| `UpdateParticle` | `TurbulenceModule` | `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 934 |
| `UpdateParticle` | `VelocityModule` | `override void UpdateParticle(ref Particle particle, float dt, float randomSeed)` | `YamaEngine/VFX/ParticleSystem.cs` | 661 |
| `UpdateParticles` | `ModulePipeline` | `void UpdateParticles(Particle[] particles, int count, float deltaTime)` | `YamaEngine/VFX/ParticleModules.cs` | 822 |
| `UseBox` | `WeatherVolume` | `bool UseBox` | `YamaEngine/VFX/WeatherSystem.cs` | 236 |
| `UseColorOverLife` | `TrailDataExtended` | `bool UseColorOverLife` | `YamaEngine/VFX/BeamTrailSystem.cs` | 394 |
| `UseCurve` | `ColorModule` | `bool UseCurve = false` | `YamaEngine/VFX/ParticleModules.cs` | 241 |
| `UseCurve` | `SizeModule` | `bool UseCurve = false` | `YamaEngine/VFX/ParticleModules.cs` | 299 |
| `UseDepthNormals` | `SSAOEffect` | `bool UseDepthNormals` | `YamaEngine/VFX/PostProcessSystem.cs` | 506 |
| `UseDitheredOpacity` | `DecalMaterial` | `bool UseDitheredOpacity` | `YamaEngine/VFX/DecalSystem.cs` | 79 |
| `UseHQ` | `BloomEffect` | `bool UseHQ` | `YamaEngine/VFX/PostProcessSystem.cs` | 153 |
| `UseHeatMap` | `HeatDistortionEffect` | `bool UseHeatMap` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 553 |
| `UseIndirectRendering` | `GPUParticleSystem` | `bool UseIndirectRendering = true` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 207 |
| `UseLegacyMode` | `ColorGradingEffect` | `bool UseLegacyMode` | `YamaEngine/VFX/PostProcessSystem.cs` | 332 |
| `UseMotionVectors` | `TAAEffect` | `bool UseMotionVectors` | `YamaEngine/VFX/PostProcessSystem.cs` | 745 |
| `UseNoiseDissolve` | `ScreenTransitionEffect` | `bool UseNoiseDissolve` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 606 |
| `UseParticleColor` | `RibbonModule` | `bool UseParticleColor = true` | `YamaEngine/VFX/ParticleModules.cs` | 481 |
| `UsePerlinNoise` | `ShakeParams` | `bool UsePerlinNoise` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 248 |
| `UseRandomRange` | `LifetimeModule` | `bool UseRandomRange` | `YamaEngine/VFX/ParticleSystem.cs` | 578 |
| `UseSimplifiedShader` | `ParticleLOD` | `bool UseSimplifiedShader = false` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 170 |
| `UseTextureArray` | `TextureAtlas` | `bool UseTextureArray = false` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 121 |
| `UseWidthOverLife` | `TrailDataExtended` | `bool UseWidthOverLife` | `YamaEngine/VFX/BeamTrailSystem.cs` | 395 |
| `UseWorldCollision` | `CollisionModule` | `bool UseWorldCollision` | `YamaEngine/VFX/ParticleSystem.cs` | 861 |
| `Utilization` | `ParticlePool` | `float Utilization` | `YamaEngine/VFX/ParticleSystem.cs` | 1573 |
| `Value` | `ModuleOutputPin` | `object? Value` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 138 |
| `Value` | `StackParameter` | `object? Value` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 341 |
| `Vector3` | `AttractorModule` | `Vector3 LineEnd = new Vector3(0, 5, 0)` | `YamaEngine/VFX/ParticleModules.cs` | 582 |
| `Vector3` | `GravityModule` | `Vector3 Gravity = new Vector3(0, -9.81f, 0)` | `YamaEngine/VFX/ParticleSystem.cs` | 714 |
| `Vector3` | `GravityModule` | `Vector3 Direction = new Vector3(0, -1, 0)` | `YamaEngine/VFX/ParticleSystem.cs` | 718 |
| `Vector4` | `ColorModule` | `Vector4 ColorStart = new Vector4(1, 1, 1, 1)` | `YamaEngine/VFX/ParticleModules.cs` | 237 |
| `Vector4` | `ColorModule` | `Vector4 ColorEnd = new Vector4(1, 1, 1, 0)` | `YamaEngine/VFX/ParticleModules.cs` | 239 |
| `Vector4` | `RibbonModule` | `Vector4 RibbonColor = new Vector4(1, 1, 1, 1)` | `YamaEngine/VFX/ParticleModules.cs` | 479 |
| `VegetationGreenness` | `SeasonParameters` | `float VegetationGreenness` | `YamaEngine/VFX/WeatherSystem.cs` | 526 |
| `VehicleSlippery` | `WeatherSystem` | `bool VehicleSlippery` | `YamaEngine/VFX/WeatherSystem.cs` | 602 |
| `Velocity` | `Particle` | `Vector3 Velocity` | `YamaEngine/VFX/ParticleSystem.cs` | 272 |
| `Velocity` | `WaterDroplet` | `float Velocity` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 707 |
| `VelocityModule` | `VelocityModule` | `VelocityModule(float speed = 1f)` | `YamaEngine/VFX/ParticleSystem.cs` | 625 |
| `Version` | `StackModule` | `int Version` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 634 |
| `VertexCount` | `RibbonRenderer` | `int VertexCount` | `YamaEngine/VFX/BeamTrailSystem.cs` | 592 |
| `ViewProjection` | `PostProcessRenderContext` | `Matrix4x4 ViewProjection` | `YamaEngine/VFX/PostProcessSystem.cs` | 55 |
| `VignetteBoost` | `SlowMotionEffect` | `float VignetteBoost` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 412 |
| `VignetteEffect` | `VignetteEffect` | `VignetteEffect()` | `YamaEngine/VFX/PostProcessSystem.cs` | 407 |
| `VignetteIntensity` | `ScreenBloodEffect` | `float VignetteIntensity` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 140 |
| `Visibility` | `DustEffect` | `float Visibility` | `YamaEngine/VFX/WeatherSystem.cs` | 349 |
| `Visibility` | `WeatherParameters` | `float Visibility` | `YamaEngine/VFX/WeatherSystem.cs` | 75 |
| `VolumeCount` | `PostProcessManager` | `int VolumeCount` | `YamaEngine/VFX/PostProcessSystem.cs` | 1113 |
| `VolumetricFog` | `FogEffect` | `bool VolumetricFog` | `YamaEngine/VFX/WeatherSystem.cs` | 332 |
| `VolumetricFogScattering` | `FogEffect` | `float VolumetricFogScattering` | `YamaEngine/VFX/WeatherSystem.cs` | 333 |
| `WaterDropletEffect` | `WaterDroplet` | `WaterDropletEffect()` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 724 |
| `WaterDroplets` | `ScreenEffectManager` | `WaterDropletEffect WaterDroplets` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 828 |
| `WaveAmplitude` | `RibbonRenderer` | `float WaveAmplitude` | `YamaEngine/VFX/BeamTrailSystem.cs` | 600 |
| `WaveFrequency` | `RibbonRenderer` | `float WaveFrequency` | `YamaEngine/VFX/BeamTrailSystem.cs` | 601 |
| `WaveSpeed` | `RibbonRenderer` | `float WaveSpeed` | `YamaEngine/VFX/BeamTrailSystem.cs` | 602 |
| `Weather` | `WeatherVolume` | `WeatherParameters Weather` | `YamaEngine/VFX/WeatherSystem.cs` | 239 |
| `WhiteFlash` | `ScreenFlashEffect` | `void WhiteFlash(float intensity = 1f, float duration = 0.5f)` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 203 |
| `Width` | `BeamComponent` | `float Width` | `YamaEngine/VFX/BeamTrailSystem.cs` | 57 |
| `Width` | `BeamPoint` | `float Width` | `YamaEngine/VFX/BeamTrailSystem.cs` | 840 |
| `Width` | `RadialBlurEffect` | `float Width` | `YamaEngine/VFX/ScreenEffectSystem.cs` | 485 |
| `Width` | `RenderTexture` | `int Width` | `YamaEngine/VFX/PostProcessSystem.cs` | 69 |
| `Width` | `RibbonModule` | `float Width = 0.1f` | `YamaEngine/VFX/ParticleModules.cs` | 475 |
| `Width` | `RibbonRenderer` | `float Width` | `YamaEngine/VFX/BeamTrailSystem.cs` | 593 |
| `Width` | `SplineBeam` | `float Width` | `YamaEngine/VFX/BeamTrailSystem.cs` | 710 |
| `Width` | `TextureAtlas` | `int Width = 512` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 107 |
| `Width` | `TextureAtlasEntry` | `int Width` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 149 |
| `Width` | `TrailPoint` | `float Width` | `YamaEngine/VFX/ParticleSystem.cs` | 361 |
| `WidthEnd` | `BeamComponent` | `float WidthEnd` | `YamaEngine/VFX/BeamTrailSystem.cs` | 59 |
| `WidthEnd` | `SplineBeam` | `float WidthEnd` | `YamaEngine/VFX/BeamTrailSystem.cs` | 719 |
| `WidthEnd` | `TrailDataExtended` | `float WidthEnd` | `YamaEngine/VFX/BeamTrailSystem.cs` | 390 |
| `WidthMultiplier` | `TrailDataExtended` | `float WidthMultiplier` | `YamaEngine/VFX/BeamTrailSystem.cs` | 393 |
| `WidthMultiplier` | `TrailRenderer` | `float WidthMultiplier` | `YamaEngine/VFX/BeamTrailSystem.cs` | 535 |
| `WidthOverLength` | `SplineBeam` | `bool WidthOverLength` | `YamaEngine/VFX/BeamTrailSystem.cs` | 717 |
| `WidthOverLifeEnd` | `TrailRenderer` | `float WidthOverLifeEnd` | `YamaEngine/VFX/BeamTrailSystem.cs` | 543 |
| `WidthOverLifeStart` | `TrailRenderer` | `float WidthOverLifeStart` | `YamaEngine/VFX/BeamTrailSystem.cs` | 542 |
| `WidthScale` | `RibbonModule` | `float WidthScale = 1f` | `YamaEngine/VFX/ParticleModules.cs` | 477 |
| `WidthStart` | `BeamComponent` | `float WidthStart` | `YamaEngine/VFX/BeamTrailSystem.cs` | 58 |
| `WidthStart` | `SplineBeam` | `float WidthStart` | `YamaEngine/VFX/BeamTrailSystem.cs` | 718 |
| `WidthStart` | `TrailDataExtended` | `float WidthStart` | `YamaEngine/VFX/BeamTrailSystem.cs` | 389 |
| `WidthTaper` | `RibbonRenderer` | `float WidthTaper` | `YamaEngine/VFX/BeamTrailSystem.cs` | 596 |
| `Wind` | `GPUSimParameters` | `Vector3 Wind` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 265 |
| `Wind` | `ModuleData` | `Vector3 Wind` | `YamaEngine/VFX/ParticleModules.cs` | 124 |
| `Wind` | `WeatherSystem` | `WindSystem Wind` | `YamaEngine/VFX/WeatherSystem.cs` | 586 |
| `WindDirection` | `DustEffect` | `Vector3 WindDirection` | `YamaEngine/VFX/WeatherSystem.cs` | 350 |
| `WindDirection` | `WeatherParameters` | `float WindDirection` | `YamaEngine/VFX/WeatherSystem.cs` | 80 |
| `WindEffect` | `SnowEffect` | `float WindEffect` | `YamaEngine/VFX/WeatherSystem.cs` | 295 |
| `WindSpeed` | `DustEffect` | `float WindSpeed` | `YamaEngine/VFX/WeatherSystem.cs` | 351 |
| `WindSpeed` | `WeatherParameters` | `float WindSpeed` | `YamaEngine/VFX/WeatherSystem.cs` | 79 |
| `WinterTemp` | `SeasonParameters` | `float WinterTemp` | `YamaEngine/VFX/WeatherSystem.cs` | 523 |
| `WobbleAmount` | `SnowEffect` | `float WobbleAmount` | `YamaEngine/VFX/WeatherSystem.cs` | 296 |
| `WobbleFrequency` | `SnowEffect` | `float WobbleFrequency` | `YamaEngine/VFX/WeatherSystem.cs` | 297 |
| `WorldGravity` | `GravityModule` | `bool WorldGravity` | `YamaEngine/VFX/ParticleSystem.cs` | 716 |
| `WorldPosition` | `ParticleSystem` | `Vector3 WorldPosition` | `YamaEngine/VFX/ParticleSystem.cs` | 1702 |
| `WorldRotation` | `ParticleSystem` | `Quaternion WorldRotation` | `YamaEngine/VFX/ParticleSystem.cs` | 1703 |
| `WorldSpaceTrail` | `TrailRenderer` | `bool WorldSpaceTrail` | `YamaEngine/VFX/BeamTrailSystem.cs` | 537 |
| `YearProgress` | `SeasonParameters` | `float YearProgress` | `YamaEngine/VFX/WeatherSystem.cs` | 517 |
| `_updateTimer` | `TrailModule` | `float _updateTimer` | `YamaEngine/VFX/ParticleSystem.cs` | 1109 |
| `name` | `StackParameterCollection` | `T GetParameterValue<T>(string name)` | `YamaEngine/VFX/FlowVFXStackSystem.cs` | 398 |
| `new` | `ColorModule` | `List<(float Time, Vector4 Color)> GradientStops = new()` | `YamaEngine/VFX/ParticleModules.cs` | 243 |
| `new` | `GPUParticleSystem` | `GPUEmitParameters EmitParams = new()` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 203 |
| `new` | `GPUParticleSystem` | `GPUSimParameters SimParams = new()` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 205 |
| `new` | `ModuleData` | `Dictionary<string, float> FloatData = new()` | `YamaEngine/VFX/ParticleModules.cs` | 140 |
| `new` | `ModuleData` | `Dictionary<string, Vector3> VectorData = new()` | `YamaEngine/VFX/ParticleModules.cs` | 141 |
| `new` | `ModuleData` | `Dictionary<string, object?> ObjectData = new()` | `YamaEngine/VFX/ParticleModules.cs` | 142 |
| `new` | `ParticleRenderer` | `List<ParticleLOD> LODSettings = new()` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 313 |
| `new` | `SizeModule` | `List<(float Time, float Scale)> SizeCurve = new()` | `YamaEngine/VFX/ParticleModules.cs` | 297 |
| `new` | `TextureAtlas` | `List<TextureAtlasEntry> Entries = new()` | `YamaEngine/VFX/ParticleRenderingSystem.cs` | 119 |
