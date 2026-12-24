# 深度说明 · Gameplay

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 20 |
| 类型声明 | 381 |
| 公开/受保护成员 | 2698 |
| 源码行数 | 28578 |
| 命名空间 | 3 |
| 外部 using 命名空间 | 23 |
| 平均成员/类型 | 7.08 |

---

## 结构画像

本组共 381 个类型声明，类型形态分布：`class` 273、`enum` 76、`struct` 20、`interface` 12。
公开/受保护成员 2698 个，平均每个类型 7.08 个。
命名空间分布：`YamaEngine.Gameplay` 333、`YamaEngine.Gameplay.Full` 30、`YamaEngine.Gameplay.Effects` 18。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3406 | 44 | 260 |
| `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2519 | 30 | 304 |
| `YamaEngine/Gameplay/InventorySystem.cs` | 2071 | 17 | 165 |
| `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1954 | 30 | 158 |
| `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1914 | 21 | 154 |
| `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1824 | 31 | 200 |
| `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1796 | 18 | 204 |
| `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1686 | 22 | 139 |
| `YamaEngine/Gameplay/QuestSystem.cs` | 1671 | 21 | 161 |
| `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1591 | 14 | 100 |
| `YamaEngine/Gameplay/SaveSystem.cs` | 1336 | 12 | 96 |
| `YamaEngine/Gameplay/NPCDialogSystem.cs` | 1298 | 24 | 133 |
| `YamaEngine/Gameplay/DialogueSystem.cs` | 1198 | 17 | 127 |
| `YamaEngine/Gameplay/CharacterCustomization.cs` | 1112 | 18 | 114 |
| `YamaEngine/Gameplay/EffectsSystem.cs` | 1008 | 18 | 124 |
| `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 1000 | 20 | 115 |
| `YamaEngine/Gameplay/GameplayFramework.cs` | 501 | 11 | 68 |
| `YamaEngine/Gameplay/SaveGameSystem.cs` | 338 | 4 | 34 |
| `YamaEngine/Gameplay/AchievementSystem.cs` | 268 | 4 | 34 |
| `YamaEngine/Gameplay/AbilitySystem.cs` | 87 | 5 | 8 |

## 行数最高的十个文件

- `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` — 3406 行
- `YamaEngine/Gameplay/GameplayFrameworkFull.cs` — 2519 行
- `YamaEngine/Gameplay/InventorySystem.cs` — 2071 行
- `YamaEngine/Gameplay/GameplayEffectSystem.cs` — 1954 行
- `YamaEngine/Gameplay/GameplayAttributeSystem.cs` — 1914 行
- `YamaEngine/Gameplay/GameplayAbilitySystem.cs` — 1824 行
- `YamaEngine/Gameplay/GameplayTagSystem.cs` — 1796 行
- `YamaEngine/Gameplay/GameplayCueSystem.cs` — 1686 行
- `YamaEngine/Gameplay/QuestSystem.cs` — 1671 行
- `YamaEngine/Gameplay/GameplayTargetingSystem.cs` — 1591 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 368 |
| `System.Linq` | 270 |
| `System.Numerics` | 193 |
| `System.Text` | 187 |
| `YamaEngine.ECS` | 116 |
| `System.Text.Json` | 62 |
| `System.Threading.Tasks` | 56 |
| `System.Threading` | 44 |
| `System.Text.Json.Serialization` | 36 |
| `YamaEngine.Animation` | 31 |
| `System.IO` | 30 |
| `YamaEngine.Core` | 25 |
| `YamaEngine.Physics` | 20 |
| `YamaEngine.Modeling` | 18 |
| `YamaEngine.Skinning` | 18 |
| `YamaEngine.Audio` | 17 |
| `YamaEngine.UI` | 17 |
| `System.IO.Compression` | 16 |
| `System.Globalization` | 12 |
| `System.Reflection` | 12 |
| `YamaEngine.Assets` | 11 |
| `YamaEngine.GameFramework` | 11 |
| `System.Collections.Concurrent` | 8 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EntityComponentSystem` | 34 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Gameplay.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `AbilityInput` | `enum` | 0 | `YamaEngine/Gameplay/AbilitySystem.cs` | 4 |
| `AbilityState` | `enum` | 0 | `YamaEngine/Gameplay/AbilitySystem.cs` | 5 |
| `EffectType` | `enum` | 0 | `YamaEngine/Gameplay/AbilitySystem.cs` | 6 |
| `DamageType` | `enum` | 0 | `YamaEngine/Gameplay/AbilitySystem.cs` | 7 |
| `GameplayEffectManager` | `class` | 8 | `YamaEngine/Gameplay/AbilitySystem.cs` | 14 |
| `AchievementSystem` | `class` | 22 | `YamaEngine/Gameplay/AchievementSystem.cs` | 12 |
| `AchievementDef` | `class` | 6 | `YamaEngine/Gameplay/AchievementSystem.cs` | 243 |
| `AchievementState` | `class` | 4 | `YamaEngine/Gameplay/AchievementSystem.cs` | 254 |
| `AchievementSaveData` | `class` | 2 | `YamaEngine/Gameplay/AchievementSystem.cs` | 262 |
| `Gender` | `enum` | 0 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 29 |
| `BodyType` | `enum` | 0 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 32 |
| `CharacterPartSlot` | `enum` | 0 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 35 |
| `MorphCategory` | `enum` | 0 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 43 |
| `MorphPreset` | `enum` | 0 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 46 |
| `PartSocket` | `class` | 7 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 56 |
| `CharacterPartVariant` | `class` | 7 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 80 |
| `CharacterPart` | `class` | 10 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 106 |
| `BlendShape` | `class` | 5 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 143 |
| `CharacterMorph` | `class` | 10 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 182 |
| `CharacterAppearance` | `class` | 21 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 218 |
| `CharacterPreset` | `class` | 13 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 311 |
| `CharacterConfig` | `class` | 16 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 382 |
| `CharacterCustomizationComponent` | `struct` | 5 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 439 |
| `CharacterCustomizationSystem` | `class` | 4 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 461 |
| `CharacterCustomizer` | `class` | 13 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 669 |
| `DnaSystem` | `class` | 1 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 927 |
| `CharacterMeshMerger` | `class` | 2 | `YamaEngine/Gameplay/CharacterCustomization.cs` | 1013 |
| `CameraViewMode` | `enum` | 0 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 36 |
| `CameraBlendMode` | `enum` | 0 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 51 |
| `EaseType` | `enum` | 0 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 62 |
| `CameraComponent` | `class` | 22 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 75 |
| `SpringArmComponent` | `class` | 14 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 233 |
| `CinematicCameraSettings` | `struct` | 10 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 353 |
| `CinematicCamera` | `class` | 12 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 408 |
| `ShakeDecay` | `enum` | 0 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 527 |
| `CameraShake` | `class` | 9 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 538 |
| `NoiseCameraShake` | `class` | 2 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 581 |
| `CurveCameraShake` | `class` | 2 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 611 |
| `CameraModifier` | `class` | 5 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 645 |
| `FixedOffsetModifier` | `class` | 2 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 665 |
| `CameraModifierStack` | `class` | 4 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 676 |
| `CameraBlendState` | `struct` | 8 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 714 |
| `CameraBlending` | `class` | 4 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 729 |
| `RigType` | `enum` | 0 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 806 |
| `CameraRig` | `class` | 10 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 812 |
| `CameraCollision` | `class` | 1 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 884 |
| `CinematicCameraSystem` | `class` | 10 | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 924 |
| `DialogueNodeType` | `enum` | 0 | `YamaEngine/Gameplay/DialogueSystem.cs` | 39 |
| `DialogueVariableScope` | `enum` | 0 | `YamaEngine/Gameplay/DialogueSystem.cs` | 58 |
| `DialogueVariableType` | `enum` | 0 | `YamaEngine/Gameplay/DialogueSystem.cs` | 67 |
| `DialogueConditionType` | `enum` | 0 | `YamaEngine/Gameplay/DialogueSystem.cs` | 70 |
| `DialogueCameraMode` | `enum` | 0 | `YamaEngine/Gameplay/DialogueSystem.cs` | 85 |
| `DialogueVariable` | `class` | 12 | `YamaEngine/Gameplay/DialogueSystem.cs` | 107 |
| `DialogueCondition` | `class` | 7 | `YamaEngine/Gameplay/DialogueSystem.cs` | 176 |
| `DialogueSpeaker` | `class` | 11 | `YamaEngine/Gameplay/DialogueSystem.cs` | 213 |
| `DialogueChoice` | `class` | 6 | `YamaEngine/Gameplay/DialogueSystem.cs` | 258 |
| `DialogueNode` | `class` | 17 | `YamaEngine/Gameplay/DialogueSystem.cs` | 288 |
| `DialogueGraph` | `class` | 13 | `YamaEngine/Gameplay/DialogueSystem.cs` | 348 |
| `DialogueHistoryEntry` | `class` | 6 | `YamaEngine/Gameplay/DialogueSystem.cs` | 425 |
| `DialogueHistory` | `class` | 6 | `YamaEngine/Gameplay/DialogueSystem.cs` | 444 |
| `DialogueComponent` | `struct` | 4 | `YamaEngine/Gameplay/DialogueSystem.cs` | 493 |
| `DialogueSystem` | `class` | 28 | `YamaEngine/Gameplay/DialogueSystem.cs` | 513 |
| `DialogueUIController` | `class` | 14 | `YamaEngine/Gameplay/DialogueSystem.cs` | 934 |
| `DialogueUpdateSystem` | `class` | 3 | `YamaEngine/Gameplay/DialogueSystem.cs` | 1160 |
| `GameplayTagManager` | `class` | 5 | `YamaEngine/Gameplay/EffectsSystem.cs` | 49 |
| `AttributeModifierOp` | `enum` | 0 | `YamaEngine/Gameplay/EffectsSystem.cs` | 103 |
| `GameplayAttribute` | `class` | 15 | `YamaEngine/Gameplay/EffectsSystem.cs` | 129 |
| `EEffectDurationPolicy` | `enum` | 0 | `YamaEngine/Gameplay/EffectsSystem.cs` | 236 |
| `EStackingPolicy` | `enum` | 0 | `YamaEngine/Gameplay/EffectsSystem.cs` | 247 |
| `EffectModifierDef` | `struct` | 3 | `YamaEngine/Gameplay/EffectsSystem.cs` | 258 |
| `GameplayEffect` | `class` | 11 | `YamaEngine/Gameplay/EffectsSystem.cs` | 271 |
| `ActiveEffect` | `class` | 15 | `YamaEngine/Gameplay/EffectsSystem.cs` | 300 |
| `ECueEventType` | `enum` | 0 | `YamaEngine/Gameplay/EffectsSystem.cs` | 353 |
| `ParticleCueParams` | `struct` | 7 | `YamaEngine/Gameplay/EffectsSystem.cs` | 368 |
| `SoundCueParams` | `struct` | 6 | `YamaEngine/Gameplay/EffectsSystem.cs` | 397 |
| `CameraShakeParams` | `struct` | 8 | `YamaEngine/Gameplay/EffectsSystem.cs` | 423 |
| `TimeDilationParams` | `struct` | 5 | `YamaEngine/Gameplay/EffectsSystem.cs` | 455 |
| `GameplayCue` | `class` | 11 | `YamaEngine/Gameplay/EffectsSystem.cs` | 480 |
| `GameplayCueManager` | `class` | 11 | `YamaEngine/Gameplay/EffectsSystem.cs` | 515 |
| `AbilitySystemComponent` | `class` | 22 | `YamaEngine/Gameplay/EffectsSystem.cs` | 657 |
| `AbilitySystemComponentData` | `struct` | 2 | `YamaEngine/Gameplay/EffectsSystem.cs` | 960 |
| `AbilitySystem` | `class` | 3 | `YamaEngine/Gameplay/EffectsSystem.cs` | 971 |
| `GameplayTagManager` | `class` | 7 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 55 |
| `EAttributeModifierOp` | `enum` | 0 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 163 |
| `AttributeChangeInfo` | `struct` | 6 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 178 |
| `AttributeSet` | `class` | 17 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 198 |
| `EEffectDurationPolicy` | `enum` | 0 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 328 |
| `EStackingPolicy` | `enum` | 0 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 339 |
| `ScalableFloat` | `struct` | 5 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 352 |
| `EffectModifier` | `struct` | 4 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 371 |
| `EffectContext` | `class` | 7 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 389 |
| `GameplayEffectTags` | `class` | 5 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 419 |
| `GameplayEffect` | `class` | 13 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 437 |
| `EffectSpec` | `class` | 12 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 489 |
| `EAbilityState` | `enum` | 0 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 538 |
| `AbilityTags` | `class` | 6 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 557 |
| `WaitTargetDataTask` | `class` | 5 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 581 |
| `WaitInputReleaseTask` | `class` | 5 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 614 |
| `PlayMontageTask` | `class` | 4 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 645 |
| `MoveToTargetTask` | `class` | 3 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 686 |
| `GameplayAbility` | `class` | 16 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 728 |
| `IAbilityAnimationBridge` | `interface` | 0 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 847 |
| `AnimatorAbilityBridge` | `class` | 6 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 864 |
| `IAbilitySystemNetworkBridge` | `interface` | 0 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 911 |
| `AbilitySystemComponent` | `class` | 41 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 929 |
| `AbilitySystemComponentData` | `struct` | 2 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1535 |
| `AbilitySystemUpdateSystem` | `class` | 2 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1547 |
| `AbilitySystemActorComponent` | `class` | 4 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1571 |
| `GameplayEventData` | `struct` | 8 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1597 |
| `GameplayEventRouter` | `class` | 4 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1621 |
| `GameplayEventPresets` | `class` | 9 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1664 |
| `MeleeAttackAbility` | `class` | 5 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1720 |
| `StatusEffectPresets` | `class` | 4 | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1776 |
| `AbilityNetSyncMode` | `enum` | 0 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 20 |
| `AbilityActivationResult` | `enum` | 0 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 35 |
| `AbilityCancelReason` | `enum` | 0 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 60 |
| `AbilityInputId` | `enum` | 0 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 79 |
| `AbilityTriggerType` | `enum` | 0 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 97 |
| `AbilitySpec` | `class` | 44 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 119 |
| `AbilitySpecRepository` | `class` | 8 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 350 |
| `AbilityInstance` | `class` | 18 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 558 |
| `AbilityInstanceState` | `enum` | 0 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 679 |
| `GameplayAbilityComponent` | `class` | 28 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 704 |
| `GameplayAttributeSet` | `class` | 6 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1251 |
| `GameplayEffectContainer` | `class` | 4 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1351 |
| `GameplayAbilitySystem` | `class` | 12 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1401 |
| `AbilityTask` | `class` | 15 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1564 |
| `WaitTask` | `class` | 3 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1668 |
| `WaitForInputTask` | `class` | 4 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1693 |
| `LoopTask` | `class` | 3 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1725 |
| `AbilityTaskManager` | `class` | 4 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1762 |
| `AbilityEvent` | `class` | 7 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1843 |
| `AbilityEventDispatcher` | `class` | 4 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1871 |
| `AbilityActivationContext` | `class` | 12 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1961 |
| `AbilityActivator` | `class` | 3 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2024 |
| `AbilitySystemDebugger` | `class` | 3 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2098 |
| `AbilityConfigLoader` | `class` | 4 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2191 |
| `AbilityPermissionManager` | `class` | 4 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2259 |
| `ComboNode` | `class` | 5 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2342 |
| `ComboDefinition` | `class` | 3 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2354 |
| `ComboState` | `class` | 4 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2364 |
| `ComboSystem` | `class` | 3 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2375 |
| `CooldownGroupManager` | `class` | 6 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2500 |
| `AbilityPredictionData` | `class` | 6 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2602 |
| `AbilityPredictionManager` | `class` | 4 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2615 |
| `IAbilityModifier` | `interface` | 0 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2716 |
| `CooldownReductionModifier` | `class` | 3 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2725 |
| `RangeExpansionModifier` | `class` | 3 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2744 |
| `DamageBoostModifier` | `class` | 3 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2764 |
| `AbilityModifierManager` | `class` | 4 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2784 |
| `AbilityUIData` | `class` | 11 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2863 |
| `AbilityUIDataCollector` | `class` | 1 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2881 |
| `AbilityInstanceFactory` | `class` | 3 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2924 |
| `AbilitySystemBootstrap` | `class` | 3 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3017 |
| `AbilityActivationRecord` | `class` | 4 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3185 |
| `AbilityRecorder` | `class` | 6 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3196 |
| `AbilitySystemSerializer` | `class` | 2 | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3288 |
| `AttributeCategory` | `enum` | 0 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 19 |
| `AttributeValueType` | `enum` | 0 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 40 |
| `AttributeModifierOp` | `enum` | 0 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 59 |
| `AttributeModifier` | `class` | 18 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 85 |
| `IAttributeFormula` | `interface` | 0 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 215 |
| `AttributeCalculationContext` | `class` | 7 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 223 |
| `SimpleFormula` | `class` | 1 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 260 |
| `DerivedAttributeFormula` | `class` | 2 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 330 |
| `LinearAttributeFormula` | `class` | 2 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 353 |
| `AttributeDefinition` | `class` | 19 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 382 |
| `AttributeDefinitionRepository` | `class` | 6 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 447 |
| `GameplayAttributeFull` | `class` | 23 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 512 |
| `GameplayAttributeSetFull` | `class` | 20 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 857 |
| `GameplayAttributeSystem` | `class` | 9 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1149 |
| `AttributePresetFactory` | `class` | 20 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1275 |
| `AttributeUIData` | `class` | 12 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1646 |
| `AttributeUIDataCollector` | `class` | 2 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1665 |
| `AttributeSetSnapshot` | `class` | 3 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1745 |
| `ModifierSnapshot` | `class` | 6 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1755 |
| `AttributeSetSnapshotTool` | `class` | 2 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1768 |
| `AttributeSystemBootstrap` | `class` | 2 | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1844 |
| `CueType` | `enum` | 0 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 20 |
| `CueTriggerMoment` | `enum` | 0 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 41 |
| `CuePriority` | `enum` | 0 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 62 |
| `CuePlayMode` | `enum` | 0 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 77 |
| `CueParameters` | `class` | 17 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 94 |
| `GameplayCueSpec` | `class` | 26 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 191 |
| `GameplayCueSpecRepository` | `class` | 9 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 275 |
| `GameplayCueInstance` | `class` | 12 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 373 |
| `IGameplayCueHandler` | `interface` | 0 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 453 |
| `VisualCueHandler` | `class` | 4 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 477 |
| `AudioCueHandler` | `class` | 4 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 509 |
| `CameraShakeCueHandler` | `class` | 4 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 540 |
| `UICueHandler` | `class` | 4 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 565 |
| `CompositeCueHandler` | `class` | 5 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 590 |
| `GameplayCueManager` | `class` | 16 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 632 |
| `CueEvent` | `struct` | 4 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1056 |
| `CueEventHandler` | `class` | 5 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1073 |
| `GameplayCueFactory` | `class` | 12 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1159 |
| `GameplayCueNotifier` | `class` | 6 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1389 |
| `CueStatistics` | `class` | 5 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1491 |
| `CueAnalyzer` | `class` | 4 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1503 |
| `CueSystemBootstrap` | `class` | 2 | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1609 |
| `EffectDurationType` | `enum` | 0 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 17 |
| `EffectPeriodType` | `enum` | 0 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 30 |
| `EffectStackingMode` | `enum` | 0 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 45 |
| `EffectOperator` | `enum` | 0 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 62 |
| `EffectApplicationTarget` | `enum` | 0 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 89 |
| `EffectSourceType` | `enum` | 0 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 104 |
| `GameplayModifier` | `class` | 10 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 128 |
| `GameplayEffectSpec` | `class` | 40 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 198 |
| `GameplayEffectSpecRepository` | `class` | 7 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 385 |
| `GameplayEffectInstance` | `class` | 21 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 472 |
| `GameplayEffectContainerFull` | `class` | 17 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 595 |
| `EffectRemoveReason` | `enum` | 0 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1141 |
| `GameplayEffectSystem` | `class` | 9 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1160 |
| `GameplayEffectFactory` | `class` | 8 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1280 |
| `EffectCalculationContext` | `class` | 9 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1504 |
| `IEffectCalculator` | `interface` | 0 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1535 |
| `LinearCalculator` | `class` | 2 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1543 |
| `PercentCalculator` | `class` | 2 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1563 |
| `EffectCalculatorRegistry` | `class` | 2 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1584 |
| `IEffectCondition` | `interface` | 0 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1616 |
| `AttributeCondition` | `class` | 2 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1624 |
| `TagCondition` | `class` | 2 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1647 |
| `ChanceCondition` | `class` | 2 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1681 |
| `AndCondition` | `class` | 2 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1701 |
| `OrCondition` | `class` | 2 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1724 |
| `EffectPreset` | `class` | 4 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1752 |
| `EffectPresetRepository` | `class` | 3 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1763 |
| `EffectUIData` | `class` | 11 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1816 |
| `EffectUIDataCollector` | `class` | 1 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1834 |
| `EffectSystemBootstrap` | `class` | 2 | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1873 |
| `ActorLifecycleState` | `enum` | 0 | `YamaEngine/Gameplay/GameplayFramework.cs` | 15 |
| `Actor` | `class` | 18 | `YamaEngine/Gameplay/GameplayFramework.cs` | 27 |
| `ActorComponent` | `class` | 8 | `YamaEngine/Gameplay/GameplayFramework.cs` | 138 |
| `SceneObjectComponent` | `class` | 3 | `YamaEngine/Gameplay/GameplayFramework.cs` | 170 |
| `Pawn` | `class` | 6 | `YamaEngine/Gameplay/GameplayFramework.cs` | 188 |
| `Controller` | `class` | 5 | `YamaEngine/Gameplay/GameplayFramework.cs` | 222 |
| `PlayerController` | `class` | 1 | `YamaEngine/Gameplay/GameplayFramework.cs` | 252 |
| `PlayerInputKind` | `enum` | 0 | `YamaEngine/Gameplay/GameplayFramework.cs` | 275 |
| `PlayerInputCommand` | `struct` | 4 | `YamaEngine/Gameplay/GameplayFramework.cs` | 285 |
| `GameMode` | `class` | 9 | `YamaEngine/Gameplay/GameplayFramework.cs` | 302 |
| `GameplayWorld` | `class` | 14 | `YamaEngine/Gameplay/GameplayFramework.cs` | 356 |
| `GLifecyclePhase` | `enum` | 0 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 35 |
| `GMatchState` | `enum` | 0 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 52 |
| `GMovementMode` | `enum` | 0 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 71 |
| `GNetRole` | `enum` | 0 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 84 |
| `GDamageType` | `enum` | 0 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 97 |
| `GCollisionResponse` | `enum` | 0 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 124 |
| `GCollisionChannel` | `enum` | 5 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 132 |
| `GRpcMode` | `enum` | 0 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 163 |
| `GActorComponent` | `class` | 17 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 183 |
| `GMovementComponent` | `class` | 15 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 278 |
| `GCollisionComponent` | `class` | 0 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 393 |
| `GCollisionShape` | `enum` | 15 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 396 |
| `GHealthComponent` | `class` | 15 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 475 |
| `GActor` | `class` | 37 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 587 |
| `GPawn` | `class` | 16 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 881 |
| `GController` | `class` | 7 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1016 |
| `GInputBinding` | `struct` | 4 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1072 |
| `GRpcCall` | `struct` | 4 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1089 |
| `GPlayerController` | `class` | 17 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1107 |
| `GPlayerState` | `class` | 22 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1263 |
| `GGameState` | `class` | 28 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1383 |
| `GDamageEvent` | `class` | 13 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1585 |
| `GDamageModifier` | `class` | 7 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1648 |
| `GArmorComponent` | `class` | 12 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1683 |
| `DamageSystem` | `class` | 4 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1768 |
| `GLoginResult` | `enum` | 0 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1867 |
| `GGameMode` | `class` | 38 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 1881 |
| `GGameWorld` | `class` | 23 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2217 |
| `GameplayBridge` | `class` | 0 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2480 |
| `GPawnBridgeComponent` | `class` | 5 | `YamaEngine/Gameplay/GameplayFrameworkFull.cs` | 2485 |
| `GameplayTagNode` | `class` | 19 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 22 |
| `GameplayTag` | `struct` | 17 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 181 |
| `GameplayTagContainer` | `class` | 26 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 251 |
| `GameplayTagTree` | `class` | 12 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 332 |
| `GameplayTagContainerFull` | `class` | 23 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 592 |
| `GameplayTagQuery` | `class` | 6 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1002 |
| `GameplayTagQueryBuilder` | `class` | 4 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1068 |
| `TagRelationType` | `enum` | 0 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1103 |
| `GameplayTagRelation` | `class` | 3 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1116 |
| `GameplayTagRelationManager` | `class` | 5 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1126 |
| `GameplayTagCatalog` | `class` | 54 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1231 |
| `GameplayTagSystem` | `class` | 13 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1333 |
| `TagChangedEventArgs` | `class` | 4 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1487 |
| `TagEventBus` | `class` | 4 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1504 |
| `DynamicTagGenerator` | `class` | 5 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1594 |
| `TagStatistics` | `class` | 4 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1647 |
| `TagAnalyzer` | `class` | 3 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1658 |
| `TagSystemBootstrap` | `class` | 2 | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1732 |
| `TargetingType` | `enum` | 0 | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 19 |
| `TargetFilterType` | `enum` | 0 | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 52 |
| `TargetSortType` | `enum` | 0 | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 71 |
| `ITargetable` | `interface` | 0 | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 97 |
| `TargetInfo` | `class` | 6 | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 130 |
| `TargetingResult` | `class` | 10 | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 147 |
| `TargetingConfig` | `class` | 25 | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 213 |
| `TargetingConfigRepository` | `class` | 5 | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 296 |
| `GameplayTargetSelector` | `class` | 7 | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 350 |
| `TargetSpatialHash` | `class` | 8 | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 948 |
| `GameplayTargetingSystem` | `class` | 11 | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1131 |
| `TargetingPresetFactory` | `class` | 15 | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1238 |
| `TestTarget` | `class` | 11 | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1486 |
| `TargetingSystemBootstrap` | `class` | 2 | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1519 |
| `ItemType` | `enum` | 0 | `YamaEngine/Gameplay/InventorySystem.cs` | 19 |
| `ItemRarity` | `enum` | 0 | `YamaEngine/Gameplay/InventorySystem.cs` | 50 |
| `EquipSlot` | `enum` | 0 | `YamaEngine/Gameplay/InventorySystem.cs` | 69 |
| `ItemOperationResult` | `enum` | 0 | `YamaEngine/Gameplay/InventorySystem.cs` | 110 |
| `ItemSpec` | `class` | 30 | `YamaEngine/Gameplay/InventorySystem.cs` | 145 |
| `ItemSpecRepository` | `class` | 8 | `YamaEngine/Gameplay/InventorySystem.cs` | 243 |
| `ItemInstance` | `class` | 23 | `YamaEngine/Gameplay/InventorySystem.cs` | 328 |
| `InventorySlot` | `class` | 9 | `YamaEngine/Gameplay/InventorySystem.cs` | 473 |
| `Inventory` | `class` | 33 | `YamaEngine/Gameplay/InventorySystem.cs` | 537 |
| `EquipmentManager` | `class` | 12 | `YamaEngine/Gameplay/InventorySystem.cs` | 1184 |
| `InventorySystem` | `class` | 8 | `YamaEngine/Gameplay/InventorySystem.cs` | 1461 |
| `ItemFactory` | `class` | 10 | `YamaEngine/Gameplay/InventorySystem.cs` | 1577 |
| `ItemUIData` | `class` | 16 | `YamaEngine/Gameplay/InventorySystem.cs` | 1798 |
| `InventoryUIData` | `class` | 7 | `YamaEngine/Gameplay/InventorySystem.cs` | 1821 |
| `InventoryUIDataCollector` | `class` | 1 | `YamaEngine/Gameplay/InventorySystem.cs` | 1835 |
| `ItemTrade` | `class` | 6 | `YamaEngine/Gameplay/InventorySystem.cs` | 1889 |
| `InventorySystemBootstrap` | `class` | 2 | `YamaEngine/Gameplay/InventorySystem.cs` | 1992 |
| `DialogNode` | `class` | 12 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 34 |
| `DialogChoice` | `class` | 7 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 87 |
| `IDialogCondition` | `interface` | 0 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 118 |
| `IDialogContext` | `interface` | 0 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 140 |
| `DialogCondition_HasItem` | `class` | 6 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 181 |
| `DialogCondition_QuestState` | `class` | 6 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 213 |
| `DialogCondition_Flag` | `class` | 6 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 246 |
| `DialogCondition_StatCheck` | `class` | 7 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 278 |
| `DialogCondition_Composite` | `class` | 6 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 325 |
| `CompositeLogicOperator` | `enum` | 0 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 389 |
| `ConditionFactory` | `class` | 2 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 399 |
| `IDialogConsequence` | `interface` | 0 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 432 |
| `DialogConsequence_GiveItem` | `class` | 6 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 453 |
| `DialogConsequence_RemoveItem` | `class` | 6 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 482 |
| `DialogConsequence_SetFlag` | `class` | 6 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 507 |
| `DialogConsequence_ModifyStat` | `class` | 6 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 532 |
| `DialogConsequence_StartQuest` | `class` | 5 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 557 |
| `DialogConsequence_CompleteQuest` | `class` | 5 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 580 |
| `DialogConsequence_Script` | `class` | 5 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 603 |
| `ConsequenceFactory` | `class` | 2 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 626 |
| `DialogGraph` | `class` | 12 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 660 |
| `DialogGraphValidationResult` | `class` | 6 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 859 |
| `DialogGraphSerializerContext` | `class` | 0 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 885 |
| `DialogEngine` | `class` | 22 | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 895 |
| `QuestType` | `enum` | 0 | `YamaEngine/Gameplay/QuestSystem.cs` | 19 |
| `QuestState` | `enum` | 0 | `YamaEngine/Gameplay/QuestSystem.cs` | 40 |
| `QuestObjectiveType` | `enum` | 0 | `YamaEngine/Gameplay/QuestSystem.cs` | 63 |
| `QuestOperationResult` | `enum` | 0 | `YamaEngine/Gameplay/QuestSystem.cs` | 88 |
| `QuestObjective` | `class` | 10 | `YamaEngine/Gameplay/QuestSystem.cs` | 110 |
| `QuestObjectiveProgress` | `class` | 9 | `YamaEngine/Gameplay/QuestSystem.cs` | 146 |
| `QuestRewardType` | `enum` | 0 | `YamaEngine/Gameplay/QuestSystem.cs` | 218 |
| `QuestReward` | `class` | 6 | `YamaEngine/Gameplay/QuestSystem.cs` | 245 |
| `QuestDefinition` | `class` | 27 | `YamaEngine/Gameplay/QuestSystem.cs` | 262 |
| `QuestDefinitionRepository` | `class` | 7 | `YamaEngine/Gameplay/QuestSystem.cs` | 351 |
| `QuestInstance` | `class` | 21 | `YamaEngine/Gameplay/QuestSystem.cs` | 420 |
| `PlayerQuestLog` | `class` | 27 | `YamaEngine/Gameplay/QuestSystem.cs` | 617 |
| `QuestSystem` | `class` | 8 | `YamaEngine/Gameplay/QuestSystem.cs` | 1029 |
| `QuestFactory` | `class` | 8 | `YamaEngine/Gameplay/QuestSystem.cs` | 1144 |
| `QuestUIData` | `class` | 13 | `YamaEngine/Gameplay/QuestSystem.cs` | 1352 |
| `ObjectiveUIData` | `class` | 5 | `YamaEngine/Gameplay/QuestSystem.cs` | 1372 |
| `QuestUIDataCollector` | `class` | 2 | `YamaEngine/Gameplay/QuestSystem.cs` | 1384 |
| `QuestEventBridge` | `class` | 8 | `YamaEngine/Gameplay/QuestSystem.cs` | 1438 |
| `QuestChain` | `class` | 5 | `YamaEngine/Gameplay/QuestSystem.cs` | 1511 |
| `QuestChainRepository` | `class` | 3 | `YamaEngine/Gameplay/QuestSystem.cs` | 1548 |
| `QuestSystemBootstrap` | `class` | 2 | `YamaEngine/Gameplay/QuestSystem.cs` | 1588 |
| `SaveGameSystem` | `class` | 13 | `YamaEngine/Gameplay/SaveGameSystem.cs` | 13 |
| `SaveMetadata` | `class` | 9 | `YamaEngine/Gameplay/SaveGameSystem.cs` | 285 |
| `SaveSlotInfo` | `class` | 9 | `YamaEngine/Gameplay/SaveGameSystem.cs` | 299 |
| `SaveFile` | `class` | 3 | `YamaEngine/Gameplay/SaveGameSystem.cs` | 331 |
| `SaveFormat` | `enum` | 0 | `YamaEngine/Gameplay/SaveSystem.cs` | 45 |
| `SaveCompression` | `enum` | 0 | `YamaEngine/Gameplay/SaveSystem.cs` | 56 |
| `SaveSlotStatus` | `enum` | 0 | `YamaEngine/Gameplay/SaveSystem.cs` | 65 |
| `SaveSlot` | `class` | 7 | `YamaEngine/Gameplay/SaveSystem.cs` | 83 |
| `ComponentSnapshot` | `class` | 2 | `YamaEngine/Gameplay/SaveSystem.cs` | 111 |
| `EntitySnapshot` | `class` | 6 | `YamaEngine/Gameplay/SaveSystem.cs` | 124 |
| `SaveData` | `class` | 9 | `YamaEngine/Gameplay/SaveSystem.cs` | 149 |
| `ISaveableObject` | `interface` | 1 | `YamaEngine/Gameplay/SaveSystem.cs` | 185 |
| `SaveLoadContext` | `class` | 6 | `YamaEngine/Gameplay/SaveSystem.cs` | 202 |
| `VersionMigration` | `class` | 3 | `YamaEngine/Gameplay/SaveSystem.cs` | 228 |
| `SaveSerializer` | `class` | 24 | `YamaEngine/Gameplay/SaveSystem.cs` | 269 |
| `SaveSystem` | `class` | 38 | `YamaEngine/Gameplay/SaveSystem.cs` | 690 |
