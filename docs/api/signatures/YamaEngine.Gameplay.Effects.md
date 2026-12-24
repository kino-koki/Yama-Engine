# 签名倒排索引 · `YamaEngine.Gameplay.Effects`

> 124 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 124 |
| 不同成员名 | 111 |
| 涉及类型 | 14 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `ASC` | `AbilitySystemComponentData` | `AbilitySystemComponent? ASC` | `YamaEngine/Gameplay/EffectsSystem.cs` | 963 |
| `AbilitySystem` | `AbilitySystem` | `AbilitySystem(GameplayCueManager cueManager)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 980 |
| `ActiveEffect` | `ActiveEffect` | `ActiveEffect(GameplayEffect def)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 329 |
| `ActiveEffect` | `ActiveEffect` | `ActiveEffect()` | `YamaEngine/Gameplay/EffectsSystem.cs` | 334 |
| `ActiveEffect` | `ActiveEffect` | `ActiveEffect(int handle, YamaEngine.Gameplay.GameplayEffectSpec spec)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 339 |
| `ActiveEffectCount` | `AbilitySystemComponent` | `int ActiveEffectCount` | `YamaEngine/Gameplay/EffectsSystem.cs` | 895 |
| `ActiveEffects` | `AbilitySystemComponent` | `IReadOnlyList<ActiveEffect> ActiveEffects` | `YamaEngine/Gameplay/EffectsSystem.cs` | 898 |
| `AddDynamicTags` | `AbilitySystemComponent` | `void AddDynamicTags(GameplayTagContainer tags)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 712 |
| `AddModifier` | `GameplayAttribute` | `void AddModifier(AttributeModifier mod)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 161 |
| `Amplitude` | `CameraShakeParams` | `float Amplitude` | `YamaEngine/Gameplay/EffectsSystem.cs` | 428 |
| `ApplyEffect` | `AbilitySystemComponent` | `int ApplyEffect(GameplayEffect effect, float level = 1f)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 745 |
| `AttachBoneName` | `ParticleCueParams` | `string AttachBoneName` | `YamaEngine/Gameplay/EffectsSystem.cs` | 375 |
| `AttachToOwner` | `ParticleCueParams` | `bool AttachToOwner` | `YamaEngine/Gameplay/EffectsSystem.cs` | 373 |
| `AttributeName` | `EffectModifierDef` | `string AttributeName` | `YamaEngine/Gameplay/EffectsSystem.cs` | 261 |
| `Attributes` | `AbilitySystemComponent` | `AttributeSet Attributes` | `YamaEngine/Gameplay/EffectsSystem.cs` | 670 |
| `BaseValue` | `GameplayAttribute` | `float BaseValue` | `YamaEngine/Gameplay/EffectsSystem.cs` | 134 |
| `BuildTagContainer` | `AbilitySystemComponent` | `GameplayTagContainer BuildTagContainer()` | `YamaEngine/Gameplay/EffectsSystem.cs` | 695 |
| `CameraShake` | `GameplayCue` | `CameraShakeParams CameraShake` | `YamaEngine/Gameplay/EffectsSystem.cs` | 491 |
| `ChanceToApply` | `GameplayEffect` | `float ChanceToApply` | `YamaEngine/Gameplay/EffectsSystem.cs` | 294 |
| `Clear` | `GameplayCueManager` | `void Clear()` | `YamaEngine/Gameplay/EffectsSystem.cs` | 645 |
| `ClearModifiers` | `GameplayAttribute` | `void ClearModifiers()` | `YamaEngine/Gameplay/EffectsSystem.cs` | 170 |
| `ClipName` | `SoundCueParams` | `string ClipName` | `YamaEngine/Gameplay/EffectsSystem.cs` | 400 |
| `Count` | `GameplayTagManager` | `static int Count` | `YamaEngine/Gameplay/EffectsSystem.cs` | 58 |
| `CueCount` | `GameplayCueManager` | `int CueCount` | `YamaEngine/Gameplay/EffectsSystem.cs` | 642 |
| `CueManager` | `AbilitySystemComponent` | `GameplayCueManager? CueManager` | `YamaEngine/Gameplay/EffectsSystem.cs` | 672 |
| `CueTagsOnApply` | `GameplayEffect` | `GameplayTagContainer CueTagsOnApply` | `YamaEngine/Gameplay/EffectsSystem.cs` | 290 |
| `CueTagsOnRemove` | `GameplayEffect` | `GameplayTagContainer CueTagsOnRemove` | `YamaEngine/Gameplay/EffectsSystem.cs` | 292 |
| `CurrentValue` | `GameplayAttribute` | `float CurrentValue` | `YamaEngine/Gameplay/EffectsSystem.cs` | 136 |
| `Def` | `ActiveEffect` | `GameplayEffect Def` | `YamaEngine/Gameplay/EffectsSystem.cs` | 307 |
| `Default` | `CameraShakeParams` | `static CameraShakeParams Default` | `YamaEngine/Gameplay/EffectsSystem.cs` | 440 |
| `Default` | `ParticleCueParams` | `static ParticleCueParams Default` | `YamaEngine/Gameplay/EffectsSystem.cs` | 383 |
| `Default` | `SoundCueParams` | `static SoundCueParams Default` | `YamaEngine/Gameplay/EffectsSystem.cs` | 410 |
| `Default` | `TimeDilationParams` | `static TimeDilationParams Default` | `YamaEngine/Gameplay/EffectsSystem.cs` | 466 |
| `Duration` | `CameraShakeParams` | `float Duration` | `YamaEngine/Gameplay/EffectsSystem.cs` | 432 |
| `Duration` | `GameplayEffect` | `float Duration` | `YamaEngine/Gameplay/EffectsSystem.cs` | 278 |
| `Duration` | `TimeDilationParams` | `float Duration` | `YamaEngine/Gameplay/EffectsSystem.cs` | 460 |
| `DurationPolicy` | `GameplayEffect` | `EEffectDurationPolicy DurationPolicy` | `YamaEngine/Gameplay/EffectsSystem.cs` | 276 |
| `ElapsedTime` | `ActiveEffect` | `float ElapsedTime` | `YamaEngine/Gameplay/EffectsSystem.cs` | 311 |
| `EnableCameraShake` | `GameplayCue` | `bool EnableCameraShake` | `YamaEngine/Gameplay/EffectsSystem.cs` | 499 |
| `EnableParticle` | `GameplayCue` | `bool EnableParticle` | `YamaEngine/Gameplay/EffectsSystem.cs` | 495 |
| `EnableSound` | `GameplayCue` | `bool EnableSound` | `YamaEngine/Gameplay/EffectsSystem.cs` | 497 |
| `EnableTimeDilation` | `GameplayCue` | `bool EnableTimeDilation` | `YamaEngine/Gameplay/EffectsSystem.cs` | 501 |
| `EntityId` | `AbilitySystemComponent` | `int EntityId` | `YamaEngine/Gameplay/EffectsSystem.cs` | 666 |
| `EventType` | `GameplayCue` | `ECueEventType EventType` | `YamaEngine/Gameplay/EffectsSystem.cs` | 485 |
| `FadeInTime` | `TimeDilationParams` | `float FadeInTime` | `YamaEngine/Gameplay/EffectsSystem.cs` | 462 |
| `FadeOutTime` | `CameraShakeParams` | `float FadeOutTime` | `YamaEngine/Gameplay/EffectsSystem.cs` | 434 |
| `FadeOutTime` | `TimeDilationParams` | `float FadeOutTime` | `YamaEngine/Gameplay/EffectsSystem.cs` | 464 |
| `FindNode` | `GameplayTagManager` | `static GameplayTagNode? FindNode(string fullName)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 89 |
| `Frequency` | `CameraShakeParams` | `float Frequency` | `YamaEngine/Gameplay/EffectsSystem.cs` | 430 |
| `GameplayAttribute` | `GameplayAttribute` | `GameplayAttribute() : this("", 0f)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 148 |
| `GameplayAttribute` | `GameplayAttribute` | `GameplayAttribute(string name, float baseValue = 0f, float min = float.MinValue, float max = float.MaxValue)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 151 |
| `GameplayCue` | `GameplayCue` | `GameplayCue(GameplayTag tag)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 504 |
| `GetAttributeBaseValue` | `AbilitySystemComponent` | `float GetAttributeBaseValue(string name)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 690 |
| `GetAttributeValue` | `AbilitySystemComponent` | `float GetAttributeValue(string name)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 687 |
| `GrantedTags` | `ActiveEffect` | `GameplayTagContainer GrantedTags` | `YamaEngine/Gameplay/EffectsSystem.cs` | 315 |
| `GrantedTags` | `GameplayEffect` | `GameplayTagContainer GrantedTags` | `YamaEngine/Gameplay/EffectsSystem.cs` | 288 |
| `Handle` | `ActiveEffect` | `int Handle` | `YamaEngine/Gameplay/EffectsSystem.cs` | 305 |
| `HasAllTags` | `AbilitySystemComponent` | `bool HasAllTags(GameplayTagContainer? all)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 706 |
| `HasAnyTag` | `AbilitySystemComponent` | `bool HasAnyTag(GameplayTagContainer? any)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 709 |
| `HasTag` | `AbilitySystemComponent` | `bool HasTag(GameplayTag tag)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 703 |
| `IsExpired` | `ActiveEffect` | `bool IsExpired` | `YamaEngine/Gameplay/EffectsSystem.cs` | 318 |
| `IsRegistered` | `GameplayTagManager` | `static bool IsRegistered(string fullName)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 61 |
| `Lifetime` | `ParticleCueParams` | `float Lifetime` | `YamaEngine/Gameplay/EffectsSystem.cs` | 381 |
| `Loop` | `SoundCueParams` | `bool Loop` | `YamaEngine/Gameplay/EffectsSystem.cs` | 408 |
| `Magnitude` | `EffectModifierDef` | `float Magnitude` | `YamaEngine/Gameplay/EffectsSystem.cs` | 265 |
| `Max` | `GameplayAttribute` | `float Max` | `YamaEngine/Gameplay/EffectsSystem.cs` | 140 |
| `MaxStacks` | `GameplayEffect` | `int MaxStacks` | `YamaEngine/Gameplay/EffectsSystem.cs` | 284 |
| `Min` | `GameplayAttribute` | `float Min` | `YamaEngine/Gameplay/EffectsSystem.cs` | 138 |
| `ModifierCount` | `GameplayAttribute` | `int ModifierCount` | `YamaEngine/Gameplay/EffectsSystem.cs` | 173 |
| `Modifiers` | `GameplayEffect` | `List<EffectModifierDef> Modifiers` | `YamaEngine/Gameplay/EffectsSystem.cs` | 286 |
| `Name` | `AbilitySystem` | `string Name` | `YamaEngine/Gameplay/EffectsSystem.cs` | 974 |
| `Name` | `GameplayAttribute` | `string Name` | `YamaEngine/Gameplay/EffectsSystem.cs` | 132 |
| `Name` | `GameplayEffect` | `string Name` | `YamaEngine/Gameplay/EffectsSystem.cs` | 274 |
| `NextPeriodTime` | `ActiveEffect` | `float NextPeriodTime` | `YamaEngine/Gameplay/EffectsSystem.cs` | 313 |
| `Offset` | `ParticleCueParams` | `Vector3 Offset` | `YamaEngine/Gameplay/EffectsSystem.cs` | 377 |
| `OnCameraShake` | `GameplayCueManager` | `Action<string, float, float, float, float, Vector3, Vector3>? OnCameraShake` | `YamaEngine/Gameplay/EffectsSystem.cs` | 528 |
| `OnEffectApplied` | `AbilitySystemComponent` | `event Action<ActiveEffect>? OnEffectApplied` | `YamaEngine/Gameplay/EffectsSystem.cs` | 678 |
| `OnEffectRemoved` | `AbilitySystemComponent` | `event Action<ActiveEffect>? OnEffectRemoved` | `YamaEngine/Gameplay/EffectsSystem.cs` | 680 |
| `OnPlaySound` | `GameplayCueManager` | `Action<string, Vector3, float, float, bool, bool>? OnPlaySound` | `YamaEngine/Gameplay/EffectsSystem.cs` | 524 |
| `OnSpawnParticle` | `GameplayCueManager` | `Action<string, Vector3, Vector3, Vector3, float>? OnSpawnParticle` | `YamaEngine/Gameplay/EffectsSystem.cs` | 522 |
| `OnStopSound` | `GameplayCueManager` | `Action<string>? OnStopSound` | `YamaEngine/Gameplay/EffectsSystem.cs` | 526 |
| `OnTagChanged` | `AbilitySystemComponent` | `event Action<GameplayTag, bool>? OnTagChanged` | `YamaEngine/Gameplay/EffectsSystem.cs` | 682 |
| `OnTimeDilation` | `GameplayCueManager` | `Action<float, float, float, float>? OnTimeDilation` | `YamaEngine/Gameplay/EffectsSystem.cs` | 530 |
| `OnValueChanged` | `GameplayAttribute` | `event Action<string, float, float>? OnValueChanged` | `YamaEngine/Gameplay/EffectsSystem.cs` | 145 |
| `Op` | `EffectModifierDef` | `AttributeModifierOp Op` | `YamaEngine/Gameplay/EffectsSystem.cs` | 263 |
| `Particle` | `GameplayCue` | `ParticleCueParams Particle` | `YamaEngine/Gameplay/EffectsSystem.cs` | 487 |
| `Paused` | `ActiveEffect` | `bool Paused` | `YamaEngine/Gameplay/EffectsSystem.cs` | 326 |
| `Period` | `GameplayEffect` | `float Period` | `YamaEngine/Gameplay/EffectsSystem.cs` | 280 |
| `PeriodTimer` | `ActiveEffect` | `float PeriodTimer` | `YamaEngine/Gameplay/EffectsSystem.cs` | 324 |
| `Pitch` | `SoundCueParams` | `float Pitch` | `YamaEngine/Gameplay/EffectsSystem.cs` | 404 |
| `PositionAmplitude` | `CameraShakeParams` | `Vector3 PositionAmplitude` | `YamaEngine/Gameplay/EffectsSystem.cs` | 436 |
| `Recalculate` | `GameplayAttribute` | `void Recalculate()` | `YamaEngine/Gameplay/EffectsSystem.cs` | 179 |
| `RegisterCue` | `GameplayCueManager` | `void RegisterCue(GameplayCue cue)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 533 |
| `RegisterCue` | `GameplayCueManager` | `void RegisterCue(string tag, ECueEventType evt,` | `YamaEngine/Gameplay/EffectsSystem.cs` | 546 |
| `RegisterNative` | `GameplayTagManager` | `static GameplayTag RegisterNative(string fullName)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 65 |
| `RemainingTime` | `ActiveEffect` | `float RemainingTime` | `YamaEngine/Gameplay/EffectsSystem.cs` | 323 |
| `RemoveAllEffects` | `AbilitySystemComponent` | `void RemoveAllEffects()` | `YamaEngine/Gameplay/EffectsSystem.cs` | 888 |
| `RemoveDynamicTags` | `AbilitySystemComponent` | `void RemoveDynamicTags(GameplayTagContainer tags)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 727 |
| `RemoveEffect` | `AbilitySystemComponent` | `bool RemoveEffect(int handle)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 860 |
| `RemoveModifiersFrom` | `GameplayAttribute` | `void RemoveModifiersFrom(int sourceHandle)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 164 |
| `Root` | `GameplayTagManager` | `static GameplayTagNode Root` | `YamaEngine/Gameplay/EffectsSystem.cs` | 55 |
| `RotationAmplitude` | `CameraShakeParams` | `Vector3 RotationAmplitude` | `YamaEngine/Gameplay/EffectsSystem.cs` | 438 |
| `Scale` | `ParticleCueParams` | `Vector3 Scale` | `YamaEngine/Gameplay/EffectsSystem.cs` | 379 |
| `SetBaseValue` | `GameplayAttribute` | `void SetBaseValue(float value)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 209 |
| `ShakeName` | `CameraShakeParams` | `string ShakeName` | `YamaEngine/Gameplay/EffectsSystem.cs` | 426 |
| `Sound` | `GameplayCue` | `SoundCueParams Sound` | `YamaEngine/Gameplay/EffectsSystem.cs` | 489 |
| `SourceLevel` | `ActiveEffect` | `int SourceLevel` | `YamaEngine/Gameplay/EffectsSystem.cs` | 325 |
| `Spatial` | `SoundCueParams` | `bool Spatial` | `YamaEngine/Gameplay/EffectsSystem.cs` | 406 |
| `Spec` | `ActiveEffect` | `GameplayEffectSpec? Spec` | `YamaEngine/Gameplay/EffectsSystem.cs` | 322 |
| `StackingPolicy` | `GameplayEffect` | `EStackingPolicy StackingPolicy` | `YamaEngine/Gameplay/EffectsSystem.cs` | 282 |
| `Stacks` | `ActiveEffect` | `int Stacks` | `YamaEngine/Gameplay/EffectsSystem.cs` | 309 |
| `StopCueSounds` | `GameplayCueManager` | `void StopCueSounds(GameplayTag tag)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 626 |
| `SystemName` | `ParticleCueParams` | `string SystemName` | `YamaEngine/Gameplay/EffectsSystem.cs` | 371 |
| `Tag` | `GameplayCue` | `GameplayTag Tag` | `YamaEngine/Gameplay/EffectsSystem.cs` | 483 |
| `Tick` | `AbilitySystemComponent` | `void Tick(float dt)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 916 |
| `TickEnabled` | `AbilitySystemComponentData` | `bool TickEnabled` | `YamaEngine/Gameplay/EffectsSystem.cs` | 965 |
| `Time` | `AbilitySystemComponent` | `float Time` | `YamaEngine/Gameplay/EffectsSystem.cs` | 674 |
| `TimeDilation` | `GameplayCue` | `TimeDilationParams TimeDilation` | `YamaEngine/Gameplay/EffectsSystem.cs` | 493 |
| `TimeScale` | `TimeDilationParams` | `float TimeScale` | `YamaEngine/Gameplay/EffectsSystem.cs` | 458 |
| `ToString` | `GameplayAttribute` | `override string ToString()` | `YamaEngine/Gameplay/EffectsSystem.cs` | 216 |
| `Trigger` | `GameplayCueManager` | `void Trigger(GameplayTag tag, ECueEventType eventType, Vector3 worldPosition)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 575 |
| `Update` | `AbilitySystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Gameplay/EffectsSystem.cs` | 986 |
| `Volume` | `SoundCueParams` | `float Volume` | `YamaEngine/Gameplay/EffectsSystem.cs` | 402 |
| `WorldPosition` | `AbilitySystemComponent` | `Vector3 WorldPosition` | `YamaEngine/Gameplay/EffectsSystem.cs` | 668 |
