# 签名倒排索引 · `YamaEngine.Gameplay`

> 2270 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 2270 |
| 不同成员名 | 1468 |
| 涉及类型 | 259 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `ASC` | `AbilitySystemActorComponent` | `AbilitySystemComponent ASC` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1574 |
| `AbandonQuest` | `PlayerQuestLog` | `QuestOperationResult AbandonQuest(int questId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 757 |
| `Ability` | `GameplayTagCatalog` | `const string Ability = "Ability"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1274 |
| `AbilityActivated` | `GameplayAbilityComponent` | `event Action<GameplayAbilityComponent, AbilityInstance, AbilityActivationResult>? AbilityActivated` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 743 |
| `AbilityActivator` | `AbilityActivator` | `AbilityActivator(GameplayAbilitySystem system)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2028 |
| `AbilityComponent` | `TestTarget` | `GameplayAbilityComponent? AbilityComponent` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1494 |
| `AbilityConfigLoader` | `AbilityConfigLoader` | `AbilityConfigLoader(GameplayAbilitySystem system)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2195 |
| `AbilityCount` | `AbilitySystemComponent` | `int AbilityCount` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1525 |
| `AbilityEnded` | `GameplayAbilityComponent` | `event Action<GameplayAbilityComponent, AbilityInstance, AbilityCancelReason>? AbilityEnded` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 746 |
| `AbilityEvent` | `AbilityEvent` | `AbilityEvent(string eventName)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1850 |
| `AbilityGranted` | `GameplayAbilityComponent` | `event Action<GameplayAbilityComponent, AbilityInstance>? AbilityGranted` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 749 |
| `AbilityId` | `AbilityActivationRecord` | `int AbilityId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3189 |
| `AbilityId` | `AbilityPredictionData` | `int AbilityId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2606 |
| `AbilityId` | `AbilitySpec` | `int AbilityId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 122 |
| `AbilityId` | `AbilityUIData` | `int AbilityId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2865 |
| `AbilityId` | `ComboNode` | `int AbilityId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2344 |
| `AbilityInstance` | `AbilityInstance` | `AbilityInstance(AbilitySpec spec)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 598 |
| `AbilityInstanceId` | `CueParameters` | `long AbilityInstanceId` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 133 |
| `AbilityRemoved` | `GameplayAbilityComponent` | `event Action<GameplayAbilityComponent, AbilityInstance>? AbilityRemoved` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 752 |
| `AbilitySpec` | `AbilitySpec` | `AbilitySpec()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 232 |
| `AbilitySpec` | `AbilitySpec` | `AbilitySpec(GameplayAbility def, int handle)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 235 |
| `AbilitySystemActorComponent` | `AbilitySystemActorComponent` | `AbilitySystemActorComponent() : this(0, null)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1576 |
| `AbilitySystemActorComponent` | `AbilitySystemActorComponent` | `AbilitySystemActorComponent(int entityId, EntityComponentSystem? ecs)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1578 |
| `AbilitySystemComponent` | `AbilitySystemComponent` | `AbilitySystemComponent(int entityId = 0, EntityComponentSystem? ecs = null)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 964 |
| `AbilitySystemDebugger` | `AbilitySystemDebugger` | `AbilitySystemDebugger(GameplayAbilitySystem system)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2110 |
| `AbilityTask` | `AbilityTaskManager` | `T AddTask<T>(T task) where T : AbilityTask` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1770 |
| `Ability_Attack` | `GameplayTagCatalog` | `const string Ability_Attack = "Ability.Attack"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1275 |
| `Ability_Buff` | `GameplayTagCatalog` | `const string Ability_Buff = "Ability.Buff"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1278 |
| `Ability_Debuff` | `GameplayTagCatalog` | `const string Ability_Debuff = "Ability.Debuff"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1279 |
| `Ability_Heal` | `GameplayTagCatalog` | `const string Ability_Heal = "Ability.Heal"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1277 |
| `Ability_Movement` | `GameplayTagCatalog` | `const string Ability_Movement = "Ability.Movement"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1280 |
| `Ability_Spell` | `GameplayTagCatalog` | `const string Ability_Spell = "Ability.Spell"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1276 |
| `Ability_Ultimate` | `GameplayTagCatalog` | `const string Ability_Ultimate = "Ability.Ultimate"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1281 |
| `AcceptNPCId` | `QuestDefinition` | `int AcceptNPCId` | `YamaEngine/Gameplay/QuestSystem.cs` | 304 |
| `AcceptQuest` | `PlayerQuestLog` | `QuestOperationResult AcceptQuest(QuestDefinition quest)` | `YamaEngine/Gameplay/QuestSystem.cs` | 733 |
| `AcceptTime` | `QuestInstance` | `DateTime AcceptTime` | `YamaEngine/Gameplay/QuestSystem.cs` | 435 |
| `AchievementSystem` | `AchievementSystem` | `AchievementSystem(string? savePath = null)` | `YamaEngine/Gameplay/AchievementSystem.cs` | 37 |
| `ActionEvent` | `DialogueChoice` | `string ActionEvent` | `YamaEngine/Gameplay/DialogueSystem.cs` | 269 |
| `ActionEvent` | `DialogueNode` | `string ActionEvent` | `YamaEngine/Gameplay/DialogueSystem.cs` | 322 |
| `Activate` | `AbilityActivator` | `AbilityActivationResult Activate(` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2036 |
| `Activate` | `AbilityTask` | `void Activate()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1587 |
| `ActivateAbility` | `GameplayAbility` | `void ActivateAbility(AbilitySystemComponent asc, EffectContext? context = null)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 783 |
| `ActivateByInput` | `AbilityActivator` | `List<AbilityActivationResult> ActivateByInput(` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2081 |
| `ActivationBlockedTags` | `AbilitySpec` | `List<string> ActivationBlockedTags` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 152 |
| `ActivationOwnedTags` | `AbilitySpec` | `List<string> ActivationOwnedTags` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 155 |
| `ActivationRequiredTags` | `AbilitySpec` | `List<string> ActivationRequiredTags` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 149 |
| `ActivationTime` | `AbilityInstance` | `float ActivationTime` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 576 |
| `Active` | `CameraBlendState` | `bool Active` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 722 |
| `ActiveByType` | `CueStatistics` | `Dictionary<CueType, int> ActiveByType` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1495 |
| `ActiveCueCount` | `GameplayCueManager` | `int ActiveCueCount` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 951 |
| `ActiveEffectCount` | `AbilitySystemComponent` | `int ActiveEffectCount` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1523 |
| `ActiveEffectCount` | `GameplayEffectContainer` | `int ActiveEffectCount` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1380 |
| `ActiveEffectCount` | `GameplayEffectContainerFull` | `int ActiveEffectCount` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1031 |
| `ActiveGraph` | `DialogueSystem` | `DialogueGraph? ActiveGraph` | `YamaEngine/Gameplay/DialogueSystem.cs` | 533 |
| `ActiveGraphId` | `DialogueComponent` | `string ActiveGraphId` | `YamaEngine/Gameplay/DialogueSystem.cs` | 502 |
| `ActiveInstances` | `CueStatistics` | `int ActiveInstances` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1494 |
| `ActiveQuestCount` | `PlayerQuestLog` | `int ActiveQuestCount` | `YamaEngine/Gameplay/QuestSystem.cs` | 653 |
| `ActiveTasks` | `AbilitySpec` | `List<AbilityTask> ActiveTasks` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 229 |
| `Actor` | `GameplayWorld` | `T RegisterActor<T>(T actor) where T : Actor` | `YamaEngine/Gameplay/GameplayFramework.cs` | 374 |
| `Actor` | `GameplayWorld` | `T? FindActor<T>() where T : Actor` | `YamaEngine/Gameplay/GameplayFramework.cs` | 432 |
| `Actor` | `GameplayWorld` | `IEnumerable<T> FindActors<T>() where T : Actor` | `YamaEngine/Gameplay/GameplayFramework.cs` | 438 |
| `ActorComponent` | `Actor` | `T AttachComponent<T>(T component) where T : ActorComponent` | `YamaEngine/Gameplay/GameplayFramework.cs` | 58 |
| `ActorComponent` | `Actor` | `T? GetComponent<T>() where T : ActorComponent` | `YamaEngine/Gameplay/GameplayFramework.cs` | 72 |
| `ActorComponent` | `Actor` | `IEnumerable<T> GetComponents<T>() where T : ActorComponent` | `YamaEngine/Gameplay/GameplayFramework.cs` | 79 |
| `Actors` | `GameplayWorld` | `IReadOnlyList<Actor> Actors` | `YamaEngine/Gameplay/GameplayFramework.cs` | 366 |
| `Add` | `AttributeSet` | `void Add(string name, float baseValue)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 229 |
| `Add` | `CameraModifierStack` | `void Add(CameraModifier modifier)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 680 |
| `Add` | `DialogueHistory` | `void Add(DialogueHistoryEntry entry)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 455 |
| `Add` | `GameplayTagContainer` | `void Add(GameplayTag tag)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 260 |
| `Add` | `GameplayTagContainer` | `void Add(string tagName)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 261 |
| `Add` | `TargetSpatialHash` | `void Add(ITargetable target)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 969 |
| `AddAbilityModifier` | `AbilityModifierManager` | `void AddAbilityModifier(int abilityId, IAbilityModifier modifier)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2805 |
| `AddAttributeSet` | `AbilitySystemComponent` | `void AddAttributeSet(AttributeSet set)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 980 |
| `AddDynamicTags` | `AbilitySystemComponent` | `void AddDynamicTags(GameplayTagContainer tags)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1030 |
| `AddError` | `DialogGraphValidationResult` | `void AddError(string error)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 866 |
| `AddGlobalModifier` | `AbilityModifierManager` | `void AddGlobalModifier(IAbilityModifier modifier)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2793 |
| `AddItem` | `Inventory` | `ItemOperationResult AddItem(ItemInstance item, out int addedCount)` | `YamaEngine/Gameplay/InventorySystem.cs` | 616 |
| `AddItem` | `Inventory` | `ItemOperationResult AddItem(ItemInstance item)` | `YamaEngine/Gameplay/InventorySystem.cs` | 717 |
| `AddItem` | `Inventory` | `ItemOperationResult AddItem(ItemSpec spec, int count)` | `YamaEngine/Gameplay/InventorySystem.cs` | 725 |
| `AddModifier` | `AttributeSet` | `void AddModifier(string attributeName, AttributeModifier mod)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 296 |
| `AddModifier` | `GameplayAttributeFull` | `void AddModifier(AttributeModifier modifier)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 560 |
| `AddModifier` | `GameplayAttributeSet` | `void AddModifier(string attributeName, AttributeModifier mod)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1304 |
| `AddModifier` | `GameplayAttributeSetFull` | `bool AddModifier(string name, AttributeModifier modifier)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1026 |
| `AddMovementInput` | `Pawn` | `void AddMovementInput(Vector3 worldDirection, float scale = 1f)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 194 |
| `AddNode` | `DialogueGraph` | `void AddNode(DialogueNode node)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 369 |
| `AddObjectiveProgress` | `QuestInstance` | `bool AddObjectiveProgress(QuestObjectiveType type, int targetId, int count)` | `YamaEngine/Gameplay/QuestSystem.cs` | 491 |
| `AddProgress` | `AchievementSystem` | `bool AddProgress(string id, double delta)` | `YamaEngine/Gameplay/AchievementSystem.cs` | 125 |
| `AddProgress` | `QuestObjectiveProgress` | `void AddProgress(int count)` | `YamaEngine/Gameplay/QuestSystem.cs` | 177 |
| `AddRange` | `GameplayTagContainer` | `void AddRange(params string[] names)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 263 |
| `AddRelation` | `GameplayTagRelationManager` | `void AddRelation(TagRelationType type, string tagA, string tagB)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1134 |
| `AddScore` | `GameMode` | `virtual void AddScore(int amount)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 320 |
| `AddSpeaker` | `DialogueGraph` | `void AddSpeaker(DialogueSpeaker speaker)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 377 |
| `AddStack` | `GameplayEffectInstance` | `bool AddStack()` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 563 |
| `AddTag` | `GameplayTagContainer` | `void AddTag(string tagName)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 262 |
| `AddTag` | `GameplayTagContainerFull` | `bool AddTag(string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 632 |
| `AddTag` | `GameplayTagContainerFull` | `bool AddTag(GameplayTag tag)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 674 |
| `AddTags` | `GameplayTagContainer` | `void AddTags(GameplayTagContainer other)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 264 |
| `AddTags` | `GameplayTagContainerFull` | `int AddTags(IEnumerable<string> tagPaths)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 659 |
| `AddTarget` | `AbilityActivationContext` | `void AddTarget(GameplayAbilityComponent target)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1989 |
| `AddTarget` | `TargetingResult` | `void AddTarget(ITargetable target, Vector3 origin)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 173 |
| `AddWarning` | `DialogGraphValidationResult` | `void AddWarning(string warning)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 867 |
| `Advance` | `DialogEngine` | `bool Advance(int choiceIndex)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 1022 |
| `Advance` | `DialogueSystem` | `void Advance()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 829 |
| `AdvanceText` | `DialogEngine` | `bool AdvanceText()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 999 |
| `AllOf` | `GameplayTagQueryBuilder` | `GameplayTagQueryBuilder AllOf(params string[] tags)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1072 |
| `AllOfTags` | `GameplayTagQuery` | `List<string> AllOfTags` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1005 |
| `AllTags` | `GameplayTagCatalog` | `static readonly string[] AllTags = new[]` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1298 |
| `AllowMultipleInstances` | `AbilitySpec` | `bool AllowMultipleInstances` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 167 |
| `AllowNegative` | `AttributeDefinition` | `bool AllowNegative` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 415 |
| `Alpha` | `CameraBlendState` | `readonly float Alpha` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 725 |
| `AltHeld` | `AbilityActivationContext` | `bool AltHeld` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1981 |
| `AlternateAssetPaths` | `GameplayCueSpec` | `List<string> AlternateAssetPaths` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 215 |
| `Amount` | `QuestReward` | `int Amount` | `YamaEngine/Gameplay/QuestSystem.cs` | 250 |
| `AndCondition` | `AndCondition` | `AndCondition(params IEffectCondition[] conditions)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1705 |
| `Angle` | `TargetInfo` | `float Angle` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 134 |
| `Angle` | `TargetingConfig` | `float Angle` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 240 |
| `AnimMontageId` | `AbilitySpec` | `int AnimMontageId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 194 |
| `AnimationBridge` | `AbilitySystemComponent` | `IAbilityAnimationBridge? AnimationBridge` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 946 |
| `AnimationTrigger` | `DialogueNode` | `string AnimationTrigger` | `YamaEngine/Gameplay/DialogueSystem.cs` | 303 |
| `AnimatorAbilityBridge` | `AnimatorAbilityBridge` | `AnimatorAbilityBridge(Animator animator)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 870 |
| `AnyOf` | `GameplayTagQueryBuilder` | `GameplayTagQueryBuilder AnyOf(params string[] tags)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1078 |
| `AnyOfTags` | `GameplayTagQuery` | `List<string> AnyOfTags` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1008 |
| `ApertureFStop` | `CinematicCameraSettings` | `float ApertureFStop` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 359 |
| `Appearance` | `CharacterConfig` | `CharacterAppearance Appearance` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 401 |
| `Appearance` | `CharacterPreset` | `CharacterAppearance Appearance` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 332 |
| `AppearanceDirty` | `CharacterCustomizationComponent` | `bool AppearanceDirty` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 451 |
| `ApplicationTarget` | `GameplayEffectSpec` | `EffectApplicationTarget ApplicationTarget` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 246 |
| `AppliedTime` | `GameplayEffectInstance` | `float AppliedTime` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 496 |
| `Apply` | `BlendShape` | `void Apply(List<Vector3> vertices, float weight)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 153 |
| `Apply` | `CameraModifierStack` | `(Vector3 position, Quaternion rotation) Apply(` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 695 |
| `ApplyEffect` | `GameplayEffectContainer` | `void ApplyEffect(int effectId)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1356 |
| `ApplyEffect` | `GameplayEffectContainerFull` | `GameplayEffectInstance? ApplyEffect(` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 624 |
| `ApplyEffect` | `GameplayEffectManager` | `void ApplyEffect(GameplayEffectSpec spec, GameplayTagContainer tags, int sourceLevel = 1)` | `YamaEngine/Gameplay/AbilitySystem.cs` | 20 |
| `ApplyEffectIds` | `AbilitySpec` | `List<int> ApplyEffectIds` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 188 |
| `ApplyEffectToSelf` | `AbilitySystemComponent` | `int ApplyEffectToSelf(GameplayEffect effect, EffectContext? context = null, float level = 1f)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1114 |
| `ApplyEffectToTarget` | `AbilitySystemComponent` | `static int ApplyEffectToTarget(GameplayEffect effect, AbilitySystemComponent target,` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1120 |
| `ApplyModifiers` | `AbilityModifierManager` | `void ApplyModifiers(AbilitySpec spec)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2822 |
| `ApplyMorphPreset` | `CharacterCustomizer` | `void ApplyMorphPreset(MorphPreset preset)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 772 |
| `ApplyPreset` | `CharacterMorph` | `void ApplyPreset(MorphPreset preset)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 205 |
| `ApplyPreset` | `EffectPresetRepository` | `int ApplyPreset(int presetId, GameplayEffectContainerFull target, GameplayAbilityComponent? source = null)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1790 |
| `AreAllObjectivesCompleted` | `QuestInstance` | `bool AreAllObjectivesCompleted()` | `YamaEngine/Gameplay/QuestSystem.cs` | 531 |
| `AsBoolean` | `DialogueVariable` | `bool AsBoolean()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 146 |
| `AsFloat` | `DialogueVariable` | `float AsFloat()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 148 |
| `AsInteger` | `DialogueVariable` | `int AsInteger()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 147 |
| `AsString` | `DialogueVariable` | `string AsString()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 149 |
| `AspectRatio` | `CameraComponent` | `float AspectRatio` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 81 |
| `AssetPath` | `GameplayCueSpec` | `string AssetPath` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 212 |
| `AttachCamera` | `SpringArmComponent` | `void AttachCamera(CameraComponent camera)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 326 |
| `AttachSocket` | `GameplayCueSpec` | `string AttachSocket` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 230 |
| `AttachToTarget` | `GameplayCueSpec` | `bool AttachToTarget` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 227 |
| `AttachedPartEntities` | `CharacterConfig` | `Dictionary<CharacterPartSlot, int> AttachedPartEntities` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 405 |
| `AttackRatio` | `CurveCameraShake` | `float AttackRatio = 0.1f` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 614 |
| `AttributeBonuses` | `ItemSpec` | `Dictionary<string, float> AttributeBonuses` | `YamaEngine/Gameplay/InventorySystem.cs` | 202 |
| `AttributeBonuses` | `ItemUIData` | `Dictionary<string, float> AttributeBonuses` | `YamaEngine/Gameplay/InventorySystem.cs` | 1813 |
| `AttributeChanged` | `GameplayAttributeSetFull` | `event Action<GameplayAttributeSetFull, GameplayAttributeFull, float, float>? AttributeChanged` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 872 |
| `AttributeCondition` | `AttributeCondition` | `AttributeCondition(string attributeName, float minValue = float.MinValue, float maxValue = float.MaxValue)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1630 |
| `AttributeModifier` | `AttributeModifier` | `AttributeModifier()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 130 |
| `AttributeModifier` | `AttributeModifier` | `AttributeModifier(AttributeModifierOp op, float magnitude, int sourceHandle = 0)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 138 |
| `AttributeName` | `AttributeCalculationContext` | `string AttributeName` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 229 |
| `AttributeName` | `AttributeChangeInfo` | `string AttributeName` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 183 |
| `AttributeName` | `EffectModifier` | `string AttributeName` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 374 |
| `AttributeName` | `GameplayModifier` | `string AttributeName` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 131 |
| `AttributeName` | `ModifierSnapshot` | `string AttributeName` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1757 |
| `AttributeNames` | `AttributeSet` | `IEnumerable<string> AttributeNames` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 290 |
| `AttributeSet` | `AttributeCalculationContext` | `GameplayAttributeSetFull? AttributeSet` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 226 |
| `AttributeSet` | `AttributeSet` | `AttributeSet()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 208 |
| `Attributes` | `GameplayAbilityComponent` | `GameplayAttributeSet? Attributes` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 722 |
| `AutoAccept` | `QuestDefinition` | `bool AutoAccept` | `YamaEngine/Gameplay/QuestSystem.cs` | 325 |
| `AutoComplete` | `QuestDefinition` | `bool AutoComplete` | `YamaEngine/Gameplay/QuestSystem.cs` | 322 |
| `AutoRegisterFromAssembly` | `AbilityInstanceFactory` | `int AutoRegisterFromAssembly(System.Reflection.Assembly assembly)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2982 |
| `AutoSaveEnabled` | `SaveSystem` | `bool AutoSaveEnabled` | `YamaEngine/Gameplay/SaveSystem.cs` | 729 |
| `AutoSaveInterval` | `SaveSystem` | `float AutoSaveInterval` | `YamaEngine/Gameplay/SaveSystem.cs` | 732 |
| `AutoSaveSlot` | `SaveSystem` | `int AutoSaveSlot` | `YamaEngine/Gameplay/SaveSystem.cs` | 735 |
| `AutoSaveSlotIndex` | `SaveSystem` | `const int AutoSaveSlotIndex = 0` | `YamaEngine/Gameplay/SaveSystem.cs` | 696 |
| `AvailableStackSpace` | `ItemInstance` | `int AvailableStackSpace` | `YamaEngine/Gameplay/InventorySystem.cs` | 392 |
| `BaseMesh` | `CharacterConfig` | `EditableMesh? BaseMesh` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 393 |
| `BasePositions` | `CharacterConfig` | `List<Vector3> BasePositions` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 395 |
| `BaseRewards` | `QuestDefinition` | `List<QuestReward> BaseRewards` | `YamaEngine/Gameplay/QuestSystem.cs` | 298 |
| `BaseValue` | `AttributeCalculationContext` | `float BaseValue` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 232 |
| `BaseValue` | `AttributeChangeInfo` | `float BaseValue` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 189 |
| `BaseValue` | `AttributeUIData` | `float BaseValue` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1651 |
| `BaseValue` | `GameplayAttributeFull` | `float BaseValue` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 518 |
| `BaseValue` | `ScalableFloat` | `float BaseValue` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 355 |
| `BaseValues` | `AttributeSetSnapshot` | `Dictionary<string, float> BaseValues` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1747 |
| `BasedOnAttribute` | `GameplayModifier` | `string? BasedOnAttribute` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 140 |
| `BasedOnCoefficient` | `GameplayModifier` | `float BasedOnCoefficient` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 143 |
| `BeardPartId` | `CharacterPreset` | `Guid BeardPartId` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 324 |
| `Bind` | `ItemInstance` | `void Bind(long playerId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 436 |
| `BindEntity` | `AbilitySystemComponent` | `void BindEntity(int entityId, EntityComponentSystem ecs)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 971 |
| `BindOnEquip` | `ItemSpec` | `bool BindOnEquip` | `YamaEngine/Gameplay/InventorySystem.cs` | 226 |
| `BindOnPickup` | `ItemSpec` | `bool BindOnPickup` | `YamaEngine/Gameplay/InventorySystem.cs` | 223 |
| `BindPose` | `CharacterConfig` | `SkeletonPose? BindPose` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 391 |
| `BindToSystem` | `AbilityRecorder` | `void BindToSystem(GameplayAbilitySystem system)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3266 |
| `BindWidgets` | `DialogueUIController` | `void BindWidgets(PanelWidget rootPanel, TextWidget speakerNameText, PanelWidget choicePanel)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 979 |
| `BlendShape` | `CharacterMorph` | `BlendShape? BlendShape` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 191 |
| `BlendTo` | `CameraBlending` | `void BlendTo(CinematicCamera from, CinematicCamera to, CameraBlendMode mode,` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 734 |
| `BlendTo` | `CinematicCameraSystem` | `void BlendTo(CinematicCamera from, CinematicCamera to, CameraBlendMode mode,` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 962 |
| `Blending` | `CinematicCameraSystem` | `CameraBlending Blending` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 934 |
| `BlockedTags` | `GameplayCueSpec` | `List<string> BlockedTags` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 261 |
| `BlockedTags` | `GameplayEffectSpec` | `List<string> BlockedTags` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 240 |
| `BlushColor` | `CharacterAppearance` | `Vector3 BlushColor` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 248 |
| `BlushIntensity` | `CharacterAppearance` | `float BlushIntensity` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 250 |
| `BodyType` | `CharacterPreset` | `BodyType BodyType` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 318 |
| `BokehIntensity` | `CinematicCameraSettings` | `float BokehIntensity` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 374 |
| `BoneName` | `PartSocket` | `string BoneName` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 61 |
| `BonusRewardIds` | `QuestObjective` | `List<int> BonusRewardIds` | `YamaEngine/Gameplay/QuestSystem.cs` | 140 |
| `Bool` | `DialogueVariable` | `static DialogueVariable Bool(string name, bool value, DialogueVariableScope scope = DialogueVariableScope.Local)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 152 |
| `BoundPlayerId` | `ItemInstance` | `long BoundPlayerId` | `YamaEngine/Gameplay/InventorySystem.cs` | 349 |
| `BranchCondition` | `DialogueNode` | `DialogueCondition? BranchCondition` | `YamaEngine/Gameplay/DialogueSystem.cs` | 316 |
| `Broadcast` | `GameplayEventRouter` | `static void Broadcast(GameplayEventData data)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1645 |
| `Build` | `GameplayTagQueryBuilder` | `GameplayTagQuery Build()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1090 |
| `BuildTagContainer` | `AbilitySystemComponent` | `GameplayTagContainer BuildTagContainer()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1103 |
| `Buy` | `ItemTrade` | `ItemOperationResult Buy(int itemId, int count, int price, long buyerPlayerId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1935 |
| `BuyPrice` | `ItemSpec` | `int BuyPrice` | `YamaEngine/Gameplay/InventorySystem.cs` | 187 |
| `CalcMagnitude` | `EffectSpec` | `float CalcMagnitude(EffectModifier mod)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 517 |
| `CalcMagnitude` | `GameplayEffectSpec` | `float CalcMagnitude(EffectModifier mod)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 315 |
| `Calculate` | `DerivedAttributeFormula` | `float Calculate(AttributeCalculationContext context)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 343 |
| `Calculate` | `LinearAttributeFormula` | `float Calculate(AttributeCalculationContext context)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 368 |
| `Calculate` | `SimpleFormula` | `float Calculate(AttributeCalculationContext context)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 262 |
| `CalculateMagnitude` | `GameplayModifier` | `float CalculateMagnitude(GameplayAttributeSet? attributes)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 157 |
| `CalculateMagnitude` | `LinearCalculator` | `float CalculateMagnitude(GameplayModifier modifier, EffectCalculationContext context)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1554 |
| `CalculateMagnitude` | `PercentCalculator` | `float CalculateMagnitude(GameplayModifier modifier, EffectCalculationContext context)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1574 |
| `CameraMode` | `DialogueNode` | `DialogueCameraMode CameraMode` | `YamaEngine/Gameplay/DialogueSystem.cs` | 308 |
| `CanAbandon` | `QuestUIData` | `bool CanAbandon` | `YamaEngine/Gameplay/QuestSystem.cs` | 1366 |
| `CanAccept` | `InventorySlot` | `bool CanAccept(ItemInstance item)` | `YamaEngine/Gameplay/InventorySystem.cs` | 500 |
| `CanAcceptQuest` | `PlayerQuestLog` | `QuestOperationResult CanAcceptQuest(QuestDefinition quest)` | `YamaEngine/Gameplay/QuestSystem.cs` | 667 |
| `CanActivate` | `AbilityUIData` | `bool CanActivate` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2874 |
| `CanActivateAbility` | `GameplayAbility` | `virtual bool CanActivateAbility(AbilitySystemComponent asc, EffectContext? context = null)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 744 |
| `CanAddTag` | `GameplayTagRelationManager` | `bool CanAddTag(GameplayTagContainerFull container, string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1161 |
| `CanAffordCost` | `GameplayAbility` | `virtual bool CanAffordCost(AbilitySystemComponent asc)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 769 |
| `CanApply` | `AndCondition` | `bool CanApply(EffectCalculationContext context)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1710 |
| `CanApply` | `AttributeCondition` | `bool CanApply(EffectCalculationContext context)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1637 |
| `CanApply` | `ChanceCondition` | `bool CanApply(EffectCalculationContext context)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1692 |
| `CanApply` | `OrCondition` | `bool CanApply(EffectCalculationContext context)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1733 |
| `CanApply` | `TagCondition` | `bool CanApply(EffectCalculationContext context)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1658 |
| `CanRevisit` | `DialogNode` | `bool CanRevisit` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 70 |
| `CanStackMore` | `ItemInstance` | `bool CanStackMore(int count)` | `YamaEngine/Gameplay/InventorySystem.cs` | 383 |
| `CanTurnIn` | `QuestUIData` | `bool CanTurnIn` | `YamaEngine/Gameplay/QuestSystem.cs` | 1365 |
| `CanUseAbility` | `AbilityPermissionManager` | `bool CanUseAbility(string className, int abilityId, int currentLevel)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2296 |
| `Cancel` | `AbilitySpec` | `void Cancel(AbilitySystemComponent asc)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 253 |
| `Cancel` | `AbilityTask` | `void Cancel()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1650 |
| `CancelAbility` | `AbilitySystemComponent` | `void CancelAbility(int handle)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1350 |
| `CancelAbility` | `GameplayAbility` | `virtual void CancelAbility(AbilitySystemComponent asc, EffectContext? context = null)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 805 |
| `CancelAbility` | `GameplayAbilityComponent` | `bool CancelAbility(AbilityInstance instance, AbilityCancelReason reason)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 991 |
| `CancelAll` | `AbilityTaskManager` | `void CancelAll()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1808 |
| `CancelAllAbilities` | `GameplayAbilityComponent` | `void CancelAllAbilities(AbilityCancelReason reason)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1018 |
| `CancelOnDamage` | `AbilitySpec` | `bool CancelOnDamage` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 209 |
| `CancelOnMove` | `AbilitySpec` | `bool CancelOnMove` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 206 |
| `CandidateCount` | `GameplayTargetSelector` | `int CandidateCount` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 912 |
| `CaptureBasePositions` | `CharacterConfig` | `void CaptureBasePositions()` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 412 |
| `CaptureFromECS` | `SaveSystem` | `SaveData CaptureFromECS(` | `YamaEngine/Gameplay/SaveSystem.cs` | 781 |
| `CastRadius` | `AbilitySpec` | `float CastRadius` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 179 |
| `CastRange` | `AbilitySpec` | `float CastRange` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 176 |
| `CastTime` | `AbilitySpec` | `float CastTime` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 200 |
| `Category` | `AttributeDefinition` | `AttributeCategory Category` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 394 |
| `Category` | `AttributeUIData` | `AttributeCategory Category` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1657 |
| `Category` | `CharacterMorph` | `MorphCategory Category` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 189 |
| `CellCount` | `TargetSpatialHash` | `int CellCount` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1098 |
| `ChainId` | `QuestChain` | `int ChainId` | `YamaEngine/Gameplay/QuestSystem.cs` | 1513 |
| `ChanceCondition` | `ChanceCondition` | `ChanceCondition(float probability, int? seed = null)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1686 |
| `Character` | `GameplayTagCatalog` | `const string Character = "Character"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1253 |
| `CharacterCustomizer` | `CharacterCustomizer` | `CharacterCustomizer(EntityComponentSystem ecs, int entityId)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 675 |
| `CharacterId` | `DialogueSpeaker` | `string CharacterId` | `YamaEngine/Gameplay/DialogueSystem.cs` | 216 |
| `Character_Enemy` | `GameplayTagCatalog` | `const string Character_Enemy = "Character.Enemy"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1255 |
| `Character_Enemy_Boss` | `GameplayTagCatalog` | `const string Character_Enemy_Boss = "Character.Enemy.Boss"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1260 |
| `Character_Enemy_Minion` | `GameplayTagCatalog` | `const string Character_Enemy_Minion = "Character.Enemy.Minion"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1261 |
| `Character_Hero` | `GameplayTagCatalog` | `const string Character_Hero = "Character.Hero"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1254 |
| `Character_Hero_Mage` | `GameplayTagCatalog` | `const string Character_Hero_Mage = "Character.Hero.Mage"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1258 |
| `Character_Hero_Rogue` | `GameplayTagCatalog` | `const string Character_Hero_Rogue = "Character.Hero.Rogue"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1259 |
| `Character_Hero_Warrior` | `GameplayTagCatalog` | `const string Character_Hero_Warrior = "Character.Hero.Warrior"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1257 |
| `Character_NPC` | `GameplayTagCatalog` | `const string Character_NPC = "Character.NPC"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1256 |
| `ChildCueIds` | `GameplayCueSpec` | `List<int> ChildCueIds` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 255 |
| `Children` | `GameplayTagNode` | `Dictionary<string, GameplayTagNode> Children` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 43 |
| `Choices` | `DialogNode` | `DialogChoice[] Choices` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 49 |
| `Choices` | `DialogueNode` | `List<DialogueChoice> Choices` | `YamaEngine/Gameplay/DialogueSystem.cs` | 313 |
| `CinematicSettings` | `CinematicCamera` | `CinematicCameraSettings CinematicSettings` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 411 |
| `CleanupExpired` | `AbilityPredictionManager` | `void CleanupExpired(float currentTime, float timeout = 5f)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2677 |
| `Clear` | `AbilityEventDispatcher` | `void Clear()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1944 |
| `Clear` | `AbilityModifierManager` | `void Clear()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2846 |
| `Clear` | `AbilitySpecRepository` | `void Clear()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 515 |
| `Clear` | `AttributeDefinitionRepository` | `void Clear()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 490 |
| `Clear` | `DialogueHistory` | `void Clear()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 466 |
| `Clear` | `GameplayAttributeSetFull` | `void Clear()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1116 |
| `Clear` | `GameplayCueSpecRepository` | `void Clear()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 351 |
| `Clear` | `GameplayEffectSpecRepository` | `void Clear()` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 445 |
| `Clear` | `GameplayEventRouter` | `static void Clear()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1657 |
| `Clear` | `GameplayTagContainer` | `void Clear()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 318 |
| `Clear` | `GameplayTagContainerFull` | `void Clear()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 930 |
| `Clear` | `GameplayTagRelationManager` | `void Clear()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1214 |
| `Clear` | `GameplayTagTree` | `void Clear()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 546 |
| `Clear` | `Inventory` | `void Clear()` | `YamaEngine/Gameplay/InventorySystem.cs` | 1125 |
| `Clear` | `InventorySlot` | `ItemInstance? Clear()` | `YamaEngine/Gameplay/InventorySystem.cs` | 522 |
| `Clear` | `ItemSpecRepository` | `void Clear()` | `YamaEngine/Gameplay/InventorySystem.cs` | 306 |
| `Clear` | `PlayerQuestLog` | `void Clear()` | `YamaEngine/Gameplay/QuestSystem.cs` | 1012 |
| `Clear` | `QuestDefinitionRepository` | `void Clear()` | `YamaEngine/Gameplay/QuestSystem.cs` | 399 |
| `Clear` | `TagEventBus` | `void Clear()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1577 |
| `Clear` | `TargetSpatialHash` | `void Clear()` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1086 |
| `Clear` | `TargetingConfigRepository` | `void Clear()` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 329 |
| `Clear` | `TargetingResult` | `void Clear()` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 200 |
| `ClearAllAbilities` | `GameplayAbilityComponent` | `void ClearAllAbilities()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1223 |
| `ClearAllCandidates` | `GameplayTargetSelector` | `void ClearAllCandidates()` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 926 |
| `ClearAllEffects` | `GameplayEffectContainerFull` | `void ClearAllEffects(EffectRemoveReason reason)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 979 |
| `ClearAllModifiers` | `GameplayAttributeFull` | `void ClearAllModifiers()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 807 |
| `ClearCameraPosition` | `CharacterCustomizationSystem` | `void ClearCameraPosition()` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 477 |
| `ClearDestroyed` | `CameraModifierStack` | `void ClearDestroyed()` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 689 |
| `ClearFlags` | `DialogueSystem` | `void ClearFlags()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 623 |
| `ClearQuickSaveCache` | `SaveSystem` | `void ClearQuickSaveCache()` | `YamaEngine/Gameplay/SaveSystem.cs` | 1163 |
| `Clone` | `AbilitySpec` | `AbilitySpec Clone()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 286 |
| `Clone` | `CharacterAppearance` | `CharacterAppearance Clone()` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 287 |
| `Clone` | `CharacterPreset` | `CharacterPreset Clone()` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 342 |
| `Clone` | `CueParameters` | `CueParameters Clone()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 156 |
| `Clone` | `GameplayEffectSpec` | `GameplayEffectSpec Clone()` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 319 |
| `Clone` | `GameplayModifier` | `GameplayModifier Clone()` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 173 |
| `Clone` | `GameplayTagContainer` | `GameplayTagContainer Clone()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 311 |
| `Collect` | `AbilityUIDataCollector` | `static List<AbilityUIData> Collect(GameplayAbilityComponent component)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2886 |
| `Collect` | `AttributeUIDataCollector` | `static List<AttributeUIData> Collect(GameplayAttributeSetFull set, bool onlyVisible = true)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1670 |
| `Collect` | `EffectUIDataCollector` | `static List<EffectUIData> Collect(GameplayEffectContainerFull container)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1836 |
| `Collect` | `InventoryUIDataCollector` | `static InventoryUIData Collect(Inventory inventory)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1837 |
| `Collect` | `QuestUIDataCollector` | `static QuestUIData Collect(QuestInstance instance)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1386 |
| `CollectAll` | `QuestUIDataCollector` | `static List<QuestUIData> CollectAll(PlayerQuestLog log)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1418 |
| `CollectByCategory` | `AttributeUIDataCollector` | `static List<AttributeUIData> CollectByCategory(GameplayAttributeSetFull set, AttributeCategory category)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1706 |
| `CollectStatistics` | `CueAnalyzer` | `CueStatistics CollectStatistics()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1528 |
| `CollectStatistics` | `TagAnalyzer` | `TagStatistics CollectStatistics()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1670 |
| `Color` | `CueParameters` | `Vector4 Color` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 121 |
| `ComboId` | `ComboDefinition` | `int ComboId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2356 |
| `ComboId` | `ComboState` | `int ComboId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2366 |
| `CommitAbility` | `GameplayAbility` | `virtual void CommitAbility(AbilitySystemComponent asc, EffectContext context)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 792 |
| `Complete` | `AbilityTask` | `void Complete()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1616 |
| `CompleteName` | `GameplayTagNode` | `string CompleteName` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 34 |
| `CompleteTime` | `QuestInstance` | `DateTime? CompleteTime` | `YamaEngine/Gameplay/QuestSystem.cs` | 438 |
| `Completed` | `AbilityTask` | `event Action<AbilityTask>? Completed` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1641 |
| `CompletionPercent` | `AchievementSystem` | `double CompletionPercent` | `YamaEngine/Gameplay/AchievementSystem.cs` | 35 |
| `Component` | `AbilitySystemComponentData` | `AbilitySystemComponent Component` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1538 |
| `ComponentId` | `AbilityActivationRecord` | `long ComponentId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3188 |
| `ComponentId` | `AbilityPredictionData` | `long ComponentId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2605 |
| `ComponentId` | `GameplayAbilityComponent` | `long ComponentId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 710 |
| `Components` | `Actor` | `IReadOnlyList<ActorComponent> Components` | `YamaEngine/Gameplay/GameplayFramework.cs` | 42 |
| `CompositeCueHandler` | `CompositeCueHandler` | `CompositeCueHandler(GameplayCueManager manager)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 596 |
| `Compress` | `SaveSerializer` | `static byte[] Compress(byte[] data)` | `YamaEngine/Gameplay/SaveSystem.cs` | 522 |
| `Compression` | `SaveSerializer` | `SaveCompression Compression` | `YamaEngine/Gameplay/SaveSystem.cs` | 278 |
| `Compression` | `SaveSystem` | `SaveCompression Compression` | `YamaEngine/Gameplay/SaveSystem.cs` | 717 |
| `ComputeBlend` | `CameraShake` | `float ComputeBlend(float dt)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 562 |
| `ComputeCrc32` | `SaveSerializer` | `static uint ComputeCrc32(byte[] data)` | `YamaEngine/Gameplay/SaveSystem.cs` | 543 |
| `ComputeEV100` | `CinematicCameraSettings` | `readonly float ComputeEV100()` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 397 |
| `ComputeHorizontalFOV` | `CinematicCameraSettings` | `readonly float ComputeHorizontalFOV(float sensorWidthMm = 36f)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 391 |
| `ComputeWorld` | `PartSocket` | `Matrix4x4 ComputeWorld(Matrix4x4 boneWorld)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 76 |
| `Condition` | `DialogueChoice` | `DialogueCondition? Condition` | `YamaEngine/Gameplay/DialogueSystem.cs` | 263 |
| `Condition` | `DialogueNode` | `DialogueCondition? Condition` | `YamaEngine/Gameplay/DialogueSystem.cs` | 318 |
| `ConditionType` | `DialogCondition_Composite` | `string ConditionType` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 327 |
| `ConditionType` | `DialogCondition_Flag` | `string ConditionType` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 248 |
| `ConditionType` | `DialogCondition_HasItem` | `string ConditionType` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 183 |
| `ConditionType` | `DialogCondition_QuestState` | `string ConditionType` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 215 |
| `ConditionType` | `DialogCondition_StatCheck` | `string ConditionType` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 280 |
| `Conditions` | `DialogChoice` | `IDialogCondition[] Conditions` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 96 |
| `Conditions` | `DialogNode` | `IDialogCondition[] Conditions` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 52 |
| `Config` | `CharacterCustomizationComponent` | `CharacterConfig? Config` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 442 |
| `Config` | `CharacterCustomizer` | `CharacterConfig Config` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 684 |
| `Configs` | `GameplayTargetingSystem` | `TargetingConfigRepository Configs` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1156 |
| `ConfirmPrediction` | `AbilityPredictionManager` | `bool ConfirmPrediction(long predictionId, AbilityActivationResult serverResult)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2646 |
| `ConsequenceType` | `DialogConsequence_CompleteQuest` | `string ConsequenceType` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 582 |
| `ConsequenceType` | `DialogConsequence_GiveItem` | `string ConsequenceType` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 455 |
| `ConsequenceType` | `DialogConsequence_ModifyStat` | `string ConsequenceType` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 534 |
| `ConsequenceType` | `DialogConsequence_RemoveItem` | `string ConsequenceType` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 484 |
| `ConsequenceType` | `DialogConsequence_Script` | `string ConsequenceType` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 605 |
| `ConsequenceType` | `DialogConsequence_SetFlag` | `string ConsequenceType` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 509 |
| `ConsequenceType` | `DialogConsequence_StartQuest` | `string ConsequenceType` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 559 |
| `Consequences` | `DialogChoice` | `IDialogConsequence[] Consequences` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 99 |
| `Consequences` | `DialogNode` | `IDialogConsequence[] Consequences` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 55 |
| `ConsumeMovementInput` | `Pawn` | `Vector3 ConsumeMovementInput()` | `YamaEngine/Gameplay/GameplayFramework.cs` | 201 |
| `ConsumeRootMotionDelta` | `AnimatorAbilityBridge` | `Vector3 ConsumeRootMotionDelta()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 898 |
| `Container` | `TagChangedEventArgs` | `GameplayTagContainerFull Container` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1489 |
| `Contains` | `GameplayTagContainer` | `bool Contains(string tagName)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 271 |
| `Context` | `DialogEngine` | `IDialogContext? Context` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 909 |
| `Context` | `EffectSpec` | `EffectContext Context` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 496 |
| `Continue` | `DialogEngine` | `bool Continue()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 1070 |
| `Cooldown` | `GameplayCueSpec` | `float Cooldown` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 248 |
| `CooldownDuration` | `AbilitySpec` | `float CooldownDuration` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 140 |
| `CooldownEffect` | `GameplayAbility` | `GameplayEffect? CooldownEffect` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 735 |
| `CooldownEffectId` | `AbilitySpec` | `int CooldownEffectId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 143 |
| `CooldownGroup` | `AbilitySpec` | `string CooldownGroup` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 173 |
| `CooldownProgress` | `AbilityUIData` | `float CooldownProgress` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2871 |
| `CooldownReductionModifier` | `CooldownReductionModifier` | `CooldownReductionModifier(float reductionPercent)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2730 |
| `CooldownRemaining` | `AbilityUIData` | `float CooldownRemaining` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2872 |
| `CooldownStartDelay` | `AbilitySpec` | `float CooldownStartDelay` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 170 |
| `CostEffect` | `GameplayAbility` | `GameplayEffect? CostEffect` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 737 |
| `Costs` | `AbilitySpec` | `Dictionary<string, float> Costs` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 146 |
| `Count` | `AbilitySpecRepository` | `int Count` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 533 |
| `Count` | `AttributeDefinitionRepository` | `int Count` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 498 |
| `Count` | `AttributeSet` | `int Count` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 293 |
| `Count` | `DialogConsequence_GiveItem` | `int Count` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 461 |
| `Count` | `DialogConsequence_RemoveItem` | `int Count` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 487 |
| `Count` | `DialogueHistory` | `int Count` | `YamaEngine/Gameplay/DialogueSystem.cs` | 450 |
| `Count` | `GameplayAttributeSetFull` | `int Count` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 882 |
| `Count` | `GameplayCueSpecRepository` | `int Count` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 360 |
| `Count` | `GameplayEffectSpecRepository` | `int Count` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 454 |
| `Count` | `GameplayTagContainer` | `int Count` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 256 |
| `Count` | `GameplayTagContainerFull` | `int Count` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 618 |
| `Count` | `GameplayTagTree` | `int Count` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 344 |
| `Count` | `ItemSpecRepository` | `int Count` | `YamaEngine/Gameplay/InventorySystem.cs` | 315 |
| `Count` | `QuestDefinitionRepository` | `int Count` | `YamaEngine/Gameplay/QuestSystem.cs` | 407 |
| `Count` | `TargetingConfigRepository` | `int Count` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 337 |
| `Count` | `TargetingResult` | `int Count` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 168 |
| `CraneArmLength` | `CameraRig` | `float CraneArmLength` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 827 |
| `CranePitch` | `CameraRig` | `float CranePitch` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 830 |
| `Create` | `ConditionFactory` | `static IDialogCondition Create(string type)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 417 |
| `Create` | `ConsequenceFactory` | `static IDialogConsequence Create(string type)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 644 |
| `Create` | `EffectContext` | `static EffectContext Create(AbilitySystemComponent? instigator, GameplayAbility? ability = null)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 404 |
| `Create` | `GameplayTagQuery` | `static GameplayTagQuery Create(` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1038 |
| `CreateAdd` | `AttributeModifier` | `static AttributeModifier CreateAdd(float magnitude, string sourceTag = "")` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 151 |
| `CreateAllAllies` | `TargetingPresetFactory` | `static TargetingConfig CreateAllAllies(float range = 20f)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1332 |
| `CreateAllEnemies` | `TargetingPresetFactory` | `static TargetingConfig CreateAllEnemies(float range = 20f)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1347 |
| `CreateAttack` | `AttributePresetFactory` | `static AttributeDefinition CreateAttack()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1394 |
| `CreateAttackSpeed` | `AttributePresetFactory` | `static AttributeDefinition CreateAttackSpeed()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1480 |
| `CreateAttribute` | `GameplayAttributeSetFull` | `GameplayAttributeFull? CreateAttribute(string name)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 896 |
| `CreateBoxEnemies` | `TargetingPresetFactory` | `static TargetingConfig CreateBoxEnemies(float range = 8f, float width = 3f)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1302 |
| `CreateBuffAuraCue` | `GameplayCueFactory` | `static GameplayCueSpec CreateBuffAuraCue(int cueId)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1298 |
| `CreateBurning` | `StatusEffectPresets` | `static GameplayEffect CreateBurning(float dps = 5f, float duration = 5f)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1779 |
| `CreateCameraShakeCue` | `GameplayCueFactory` | `static GameplayCueSpec CreateCameraShakeCue(int cueId, float intensity)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1277 |
| `CreateCapsuleForward` | `TargetingPresetFactory` | `static TargetingConfig CreateCapsuleForward(float range = 8f, float radius = 2f)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1417 |
| `CreateCastSoundCue` | `GameplayCueFactory` | `static GameplayCueSpec CreateCastSoundCue(int cueId)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1257 |
| `CreateChoiceButton` | `DialogueUIController` | `Func<string, int, TextWidget>? CreateChoiceButton` | `YamaEngine/Gameplay/DialogueSystem.cs` | 959 |
| `CreateCircleEnemies` | `TargetingPresetFactory` | `static TargetingConfig CreateCircleEnemies(float radius = 5f)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1272 |
| `CreateCollectQuest` | `QuestFactory` | `static QuestDefinition CreateCollectQuest(int questId, string name, int itemId, string itemName, int count)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1179 |
| `CreateConeEnemies` | `TargetingPresetFactory` | `static TargetingConfig CreateConeEnemies(float range = 6f, float angle = 90f)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1317 |
| `CreateContainer` | `GameplayEffectSystem` | `GameplayEffectContainerFull CreateContainer(GameplayAbilityComponent owner)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1197 |
| `CreateContainer` | `GameplayTagSystem` | `GameplayTagContainerFull CreateContainer()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1369 |
| `CreateCritDamage` | `AttributePresetFactory` | `static AttributeDefinition CreateCritDamage()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1515 |
| `CreateCritRate` | `AttributePresetFactory` | `static AttributeDefinition CreateCritRate()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1497 |
| `CreateDailyQuest` | `QuestFactory` | `static QuestDefinition CreateDailyQuest(int questId, string name, int monsterId, string monsterName, int count)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1288 |
| `CreateDamageEffect` | `GameplayEffectFactory` | `static GameplayEffectSpec CreateDamageEffect(int effectId, string name, float damage)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1285 |
| `CreateDamageNumberCue` | `GameplayCueFactory` | `static GameplayCueSpec CreateDamageNumberCue(int cueId)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1164 |
| `CreateDeathEffectCue` | `GameplayCueFactory` | `static GameplayCueSpec CreateDeathEffectCue(int cueId)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1336 |
| `CreateDebuffEffectCue` | `GameplayCueFactory` | `static GameplayCueSpec CreateDebuffEffectCue(int cueId)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1317 |
| `CreateDefaultSpec` | `AbilityConfigLoader` | `AbilitySpec CreateDefaultSpec(int id, string name)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2219 |
| `CreateDefense` | `AttributePresetFactory` | `static AttributeDefinition CreateDefense()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1428 |
| `CreateDotEffect` | `GameplayEffectFactory` | `static GameplayEffectSpec CreateDotEffect(int effectId, string name, float damagePerTick, float interval, float duration)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1335 |
| `CreateDurationAdd` | `GameplayEffect` | `static GameplayEffect CreateDurationAdd(string attr, float magnitude, float duration, string name = "DurationAdd")` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 469 |
| `CreateEscortQuest` | `QuestFactory` | `static QuestDefinition CreateEscortQuest(int questId, string name, int npcId, string npcName)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1238 |
| `CreateExperience` | `AttributePresetFactory` | `static AttributeDefinition CreateExperience()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1568 |
| `CreateFireImmunity` | `StatusEffectPresets` | `static GameplayEffect CreateFireImmunity(float duration = 8f)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1812 |
| `CreateFireballCue` | `GameplayCueFactory` | `static GameplayCueSpec CreateFireballCue(int cueId)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1219 |
| `CreateGold` | `AttributePresetFactory` | `static AttributeDefinition CreateGold()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1585 |
| `CreateGold` | `ItemFactory` | `static ItemSpec CreateGold(int itemId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1747 |
| `CreateHealEffect` | `GameplayEffectFactory` | `static GameplayEffectSpec CreateHealEffect(int effectId, string name, float heal)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1310 |
| `CreateHealNumberCue` | `GameplayCueFactory` | `static GameplayCueSpec CreateHealNumberCue(int cueId)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1182 |
| `CreateHealth` | `AttributePresetFactory` | `static AttributeDefinition CreateHealth()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1280 |
| `CreateHealthPotion` | `ItemFactory` | `static ItemSpec CreateHealthPotion(int itemId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1582 |
| `CreateHitEffectCue` | `GameplayCueFactory` | `static GameplayCueSpec CreateHitEffectCue(int cueId)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1200 |
| `CreateHitSoundCue` | `GameplayCueFactory` | `static GameplayCueSpec CreateHitSoundCue(int cueId)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1236 |
| `CreateHotEffect` | `GameplayEffectFactory` | `static GameplayEffectSpec CreateHotEffect(int effectId, string name, float healPerTick, float interval, float duration)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1365 |
| `CreateInstance` | `AbilityInstanceFactory` | `AbilityInstance? CreateInstance(AbilitySpec spec)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2946 |
| `CreateInstantAdd` | `GameplayEffect` | `static GameplayEffect CreateInstantAdd(string attr, float magnitude, string name = "InstantAdd")` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 461 |
| `CreateInventory` | `InventorySystem` | `Inventory CreateInventory(int slotCount, long ownerPlayerId = 0)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1494 |
| `CreateIronOre` | `ItemFactory` | `static ItemSpec CreateIronOre(int itemId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1710 |
| `CreateIronSword` | `ItemFactory` | `static ItemSpec CreateIronSword(int itemId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1625 |
| `CreateKillQuest` | `QuestFactory` | `static QuestDefinition CreateKillQuest(int questId, string name, int monsterId, string monsterName, int count)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1149 |
| `CreateLeatherArmor` | `ItemFactory` | `static ItemSpec CreateLeatherArmor(int itemId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1682 |
| `CreateLegendarySword` | `ItemFactory` | `static ItemSpec CreateLegendarySword(int itemId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1652 |
| `CreateLevel` | `AttributePresetFactory` | `static AttributeDefinition CreateLevel()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1550 |
| `CreateLinePiercing` | `TargetingPresetFactory` | `static TargetingConfig CreateLinePiercing(float range = 15f, float width = 1f)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1432 |
| `CreateLowestHealthAlly` | `TargetingPresetFactory` | `static TargetingConfig CreateLowestHealthAlly(float range = 15f)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1393 |
| `CreateMagicResist` | `AttributePresetFactory` | `static AttributeDefinition CreateMagicResist()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1445 |
| `CreateMainQuest` | `QuestFactory` | `static QuestDefinition CreateMainQuest(int questId, string name, string description, int minLevel)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1268 |
| `CreateMana` | `AttributePresetFactory` | `static AttributeDefinition CreateMana()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1321 |
| `CreateManaPotion` | `ItemFactory` | `static ItemSpec CreateManaPotion(int itemId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1605 |
| `CreateMaxHealth` | `AttributePresetFactory` | `static AttributeDefinition CreateMaxHealth()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1302 |
| `CreateMaxMana` | `AttributePresetFactory` | `static AttributeDefinition CreateMaxMana()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1342 |
| `CreateMaxStamina` | `AttributePresetFactory` | `static AttributeDefinition CreateMaxStamina()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1378 |
| `CreateMoveSpeed` | `AttributePresetFactory` | `static AttributeDefinition CreateMoveSpeed()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1462 |
| `CreateMultipleEnemies` | `TargetingPresetFactory` | `static TargetingConfig CreateMultipleEnemies(float range = 10f, int maxTargets = 3)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1377 |
| `CreatePercentAdd` | `AttributeModifier` | `static AttributeModifier CreatePercentAdd(float percent, string sourceTag = "")` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 164 |
| `CreatePeriodicDamage` | `GameplayEffect` | `static GameplayEffect CreatePeriodicDamage(string attr, float perTick, float period, float duration, string name = "Poison")` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 477 |
| `CreatePrediction` | `AbilityPredictionManager` | `AbilityPredictionData CreatePrediction(long componentId, int abilityId, float currentTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2624 |
| `CreateQuestItem` | `ItemFactory` | `static ItemSpec CreateQuestItem(int itemId, string name)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1728 |
| `CreateRandomEnemy` | `TargetingPresetFactory` | `static TargetingConfig CreateRandomEnemy(float range = 10f, int count = 1)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1361 |
| `CreateSelf` | `TargetingPresetFactory` | `static TargetingConfig CreateSelf()` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1243 |
| `CreateSet` | `GameplayAttributeSystem` | `GameplayAttributeSetFull CreateSet()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1185 |
| `CreateShield` | `AttributePresetFactory` | `static AttributeDefinition CreateShield()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1533 |
| `CreateShield` | `StatusEffectPresets` | `static GameplayEffect CreateShield(float defense = 50f, float duration = 10f)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1804 |
| `CreateShieldEffect` | `GameplayEffectFactory` | `static GameplayEffectSpec CreateShieldEffect(int effectId, string name, float shieldAmount, float duration)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1472 |
| `CreateSingleEnemy` | `TargetingPresetFactory` | `static TargetingConfig CreateSingleEnemy(float range = 10f)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1256 |
| `CreateSlowEffect` | `GameplayEffectFactory` | `static GameplayEffectSpec CreateSlowEffect(int effectId, string name, float slowPercent, float duration)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1443 |
| `CreateSnapshot` | `AttributeSetSnapshotTool` | `static AttributeSetSnapshot CreateSnapshot(GameplayAttributeSetFull set)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1773 |
| `CreateSpellPower` | `AttributePresetFactory` | `static AttributeDefinition CreateSpellPower()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1411 |
| `CreateSphereAll` | `TargetingPresetFactory` | `static TargetingConfig CreateSphereAll(float radius = 5f)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1288 |
| `CreateStamina` | `AttributePresetFactory` | `static AttributeDefinition CreateStamina()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1358 |
| `CreateStatBuffEffect` | `GameplayEffectFactory` | `static GameplayEffectSpec CreateStatBuffEffect(` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1393 |
| `CreateStun` | `StatusEffectPresets` | `static GameplayEffect CreateStun()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1790 |
| `CreateStunEffect` | `GameplayEffectFactory` | `static GameplayEffectSpec CreateStunEffect(int effectId, string name, float duration)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1422 |
| `CreateTalkQuest` | `QuestFactory` | `static QuestDefinition CreateTalkQuest(int questId, string name, int npcId, string npcName)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1208 |
| `CreateTemporary` | `AttributeModifier` | `static AttributeModifier CreateTemporary(AttributeModifierOp op, float magnitude, float duration, string sourceTag = "")` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 177 |
| `CreateTestComponent` | `AbilitySystemBootstrap` | `static GameplayAbilityComponent CreateTestComponent()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3110 |
| `CreateTestSpecs` | `AbilityConfigLoader` | `List<AbilitySpec> CreateTestSpecs(int count)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2240 |
| `CreatedTime` | `ItemInstance` | `DateTime CreatedTime` | `YamaEngine/Gameplay/InventorySystem.cs` | 355 |
| `CtrlHeld` | `AbilityActivationContext` | `bool CtrlHeld` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1980 |
| `CueAnalyzer` | `CueAnalyzer` | `CueAnalyzer(GameplayCueManager manager)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1511 |
| `CueEvent` | `CueEvent` | `CueEvent(int cueId, CueTriggerMoment moment, CueParameters parameters)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1062 |
| `CueEventHandler` | `CueEventHandler` | `CueEventHandler(GameplayCueManager manager)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1077 |
| `CueId` | `CueEvent` | `int CueId` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1058 |
| `CueId` | `GameplayCueSpec` | `int CueId` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 194 |
| `CueIds` | `AbilitySpec` | `List<int> CueIds` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 185 |
| `CuePlayed` | `GameplayCueManager` | `event Action<GameplayCueInstance>? CuePlayed` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 674 |
| `CueStopped` | `GameplayCueManager` | `event Action<GameplayCueInstance>? CueStopped` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 675 |
| `CurrentArmLength` | `SpringArmComponent` | `float CurrentArmLength` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 271 |
| `CurrentChoices` | `DialogEngine` | `IReadOnlyList<DialogChoice> CurrentChoices` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 916 |
| `CurrentController` | `Pawn` | `Controller? CurrentController` | `YamaEngine/Gameplay/GameplayFramework.cs` | 190 |
| `CurrentCount` | `ObjectiveUIData` | `int CurrentCount` | `YamaEngine/Gameplay/QuestSystem.cs` | 1375 |
| `CurrentCount` | `QuestObjectiveProgress` | `int CurrentCount` | `YamaEngine/Gameplay/QuestSystem.cs` | 152 |
| `CurrentGraph` | `DialogEngine` | `DialogGraph? CurrentGraph` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 931 |
| `CurrentLineIndex` | `DialogEngine` | `int CurrentLineIndex` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 919 |
| `CurrentLines` | `DialogEngine` | `string[] CurrentLines` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 922 |
| `CurrentLod` | `CharacterConfig` | `int CurrentLod` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 407 |
| `CurrentNode` | `DialogEngine` | `DialogNode? CurrentNode` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 913 |
| `CurrentNode` | `DialogueSystem` | `DialogueNode? CurrentNode` | `YamaEngine/Gameplay/DialogueSystem.cs` | 535 |
| `CurrentNodeIndex` | `ComboState` | `int CurrentNodeIndex` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2367 |
| `CurrentTime` | `AbilitySystemComponent` | `float CurrentTime` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1521 |
| `CurrentTime` | `GameplayAbilityComponent` | `float CurrentTime` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 740 |
| `CurrentTime` | `GameplayCueManager` | `float CurrentTime` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 678 |
| `CurrentValue` | `AttributeUIData` | `float CurrentValue` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1652 |
| `CurrentValue` | `GameplayAttributeFull` | `float CurrentValue` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 521 |
| `CurrentValues` | `AttributeSetSnapshot` | `Dictionary<string, float> CurrentValues` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1748 |
| `CurrentVariant` | `CharacterPart` | `CharacterPartVariant? CurrentVariant` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 126 |
| `CurrentVariantIndex` | `CharacterPart` | `int CurrentVariantIndex` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 119 |
| `CurrentVersion` | `VersionMigration` | `static readonly int CurrentVersion = 1` | `YamaEngine/Gameplay/SaveSystem.cs` | 231 |
| `Curve` | `ScalableFloat` | `Func<float, float>? Curve` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 357 |
| `CustomData` | `AbilityInstance` | `Dictionary<string, object?> CustomData` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 585 |
| `CustomData` | `AttributeCalculationContext` | `Dictionary<string, object?> CustomData` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 238 |
| `CustomData` | `CueParameters` | `Dictionary<string, object?> CustomData` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 127 |
| `CustomData` | `EffectCalculationContext` | `Dictionary<string, object?> CustomData` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1510 |
| `CustomData` | `GameplayEffectInstance` | `Dictionary<string, object?> CustomData` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 511 |
| `CustomData` | `ItemInstance` | `Dictionary<string, object?> CustomData` | `YamaEngine/Gameplay/InventorySystem.cs` | 367 |
| `CustomFilter` | `TargetingConfig` | `Func<ITargetable, bool>? CustomFilter` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 276 |
| `CustomName` | `PlayerInputCommand` | `string CustomName` | `YamaEngine/Gameplay/GameplayFramework.cs` | 289 |
| `CustomSort` | `TargetingConfig` | `Comparison<ITargetable>? CustomSort` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 279 |
| `CutTo` | `CameraBlending` | `void CutTo(CinematicCamera to)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 750 |
| `CutTo` | `CinematicCameraSystem` | `void CutTo(CinematicCamera to)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 967 |
| `Damage` | `GameplayEventPresets` | `static GameplayEventData Damage(AbilitySystemComponent target, AbilitySystemComponent instigator,` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1682 |
| `Damage` | `GameplayTagCatalog` | `const string Damage = "Damage"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1264 |
| `Damage` | `MeleeAttackAbility` | `float Damage = 15f` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1725 |
| `DamageBoostModifier` | `DamageBoostModifier` | `DamageBoostModifier(float boostPercent)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2769 |
| `Damage_Fire` | `GameplayTagCatalog` | `const string Damage_Fire = "Damage.Fire"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1268 |
| `Damage_Ice` | `GameplayTagCatalog` | `const string Damage_Ice = "Damage.Ice"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1269 |
| `Damage_Lightning` | `GameplayTagCatalog` | `const string Damage_Lightning = "Damage.Lightning"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1270 |
| `Damage_Magical` | `GameplayTagCatalog` | `const string Damage_Magical = "Damage.Magical"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1266 |
| `Damage_Physical` | `GameplayTagCatalog` | `const string Damage_Physical = "Damage.Physical"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1265 |
| `Damage_Poison` | `GameplayTagCatalog` | `const string Damage_Poison = "Damage.Poison"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1271 |
| `Damage_True` | `GameplayTagCatalog` | `const string Damage_True = "Damage.True"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1267 |
| `Decay` | `CameraShake` | `ShakeDecay Decay = ShakeDecay.Exponential` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 550 |
| `DecodeBinary` | `SaveSerializer` | `static SaveData DecodeBinary(byte[] payload)` | `YamaEngine/Gameplay/SaveSystem.cs` | 374 |
| `DecodeJson` | `SaveSerializer` | `static SaveData DecodeJson(byte[] payload)` | `YamaEngine/Gameplay/SaveSystem.cs` | 516 |
| `Decompress` | `SaveSerializer` | `static byte[] Decompress(byte[] compressed)` | `YamaEngine/Gameplay/SaveSystem.cs` | 531 |
| `Def` | `AbilitySpec` | `GameplayAbility? Def` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 217 |
| `Def` | `EffectSpec` | `GameplayEffect Def` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 492 |
| `Def` | `GameplayEffectSpec` | `GameplayEffect? Def` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 297 |
| `Default` | `CinematicCameraSettings` | `static CinematicCameraSettings Default` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 377 |
| `DefaultDuration` | `GameplayCueSpec` | `float DefaultDuration` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 218 |
| `DefaultPawnFactory` | `GameMode` | `Func<Pawn>? DefaultPawnFactory` | `YamaEngine/Gameplay/GameplayFramework.cs` | 308 |
| `DefaultValue` | `AttributeDefinition` | `float DefaultValue` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 400 |
| `DefineGroup` | `CooldownGroupManager` | `void DefineGroup(string groupName, float cooldownDuration)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2509 |
| `Definition` | `GameplayAttributeFull` | `AttributeDefinition Definition` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 515 |
| `Definition` | `QuestInstance` | `QuestDefinition Definition` | `YamaEngine/Gameplay/QuestSystem.cs` | 426 |
| `Definitions` | `AchievementSystem` | `IReadOnlyCollection<AchievementDef> Definitions` | `YamaEngine/Gameplay/AchievementSystem.cs` | 26 |
| `Definitions` | `GameplayAttributeSystem` | `AttributeDefinitionRepository Definitions` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1171 |
| `Definitions` | `QuestSystem` | `QuestDefinitionRepository Definitions` | `YamaEngine/Gameplay/QuestSystem.cs` | 1051 |
| `DeleteSlot` | `SaveGameSystem` | `bool DeleteSlot(string slotName)` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 65 |
| `DeleteSlot` | `SaveSystem` | `bool DeleteSlot(int slotIndex)` | `YamaEngine/Gameplay/SaveSystem.cs` | 1060 |
| `Delta` | `AttributeChangeInfo` | `float Delta` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 191 |
| `Delta` | `DialogConsequence_ModifyStat` | `float Delta` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 537 |
| `Deltas` | `BlendShape` | `List<(int Index, Vector3 Delta)> Deltas` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 150 |
| `Dependencies` | `AttributeDefinition` | `List<string> Dependencies` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 424 |
| `Depth` | `GameplayTagNode` | `int Depth` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 46 |
| `DerivedAttributeFormula` | `DerivedAttributeFormula` | `DerivedAttributeFormula(string sourceAttributeName, float coefficient, float offset = 0f)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 336 |
| `Description` | `AbilitySpec` | `string Description` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 128 |
| `Description` | `AbilityUIData` | `string Description` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2867 |
| `Description` | `AchievementDef` | `string Description` | `YamaEngine/Gameplay/AchievementSystem.cs` | 247 |
| `Description` | `AttributeDefinition` | `string Description` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 391 |
| `Description` | `AttributeUIData` | `string Description` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1650 |
| `Description` | `EffectUIData` | `string Description` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1821 |
| `Description` | `GameplayEffectSpec` | `string Description` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 207 |
| `Description` | `ItemSpec` | `string Description` | `YamaEngine/Gameplay/InventorySystem.cs` | 154 |
| `Description` | `ItemUIData` | `string Description` | `YamaEngine/Gameplay/InventorySystem.cs` | 1803 |
| `Description` | `ObjectiveUIData` | `string Description` | `YamaEngine/Gameplay/QuestSystem.cs` | 1374 |
| `Description` | `QuestDefinition` | `string Description` | `YamaEngine/Gameplay/QuestSystem.cs` | 271 |
| `Description` | `QuestObjective` | `string Description` | `YamaEngine/Gameplay/QuestSystem.cs` | 116 |
| `Description` | `QuestReward` | `string Description` | `YamaEngine/Gameplay/QuestSystem.cs` | 251 |
| `Description` | `QuestUIData` | `string Description` | `YamaEngine/Gameplay/QuestSystem.cs` | 1356 |
| `Deserialize` | `DialogCondition_Composite` | `void Deserialize(Dictionary<string, object> data)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 363 |
| `Deserialize` | `DialogCondition_Flag` | `void Deserialize(Dictionary<string, object> data)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 270 |
| `Deserialize` | `DialogCondition_HasItem` | `void Deserialize(Dictionary<string, object> data)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 205 |
| `Deserialize` | `DialogCondition_QuestState` | `void Deserialize(Dictionary<string, object> data)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 237 |
| `Deserialize` | `DialogCondition_StatCheck` | `void Deserialize(Dictionary<string, object> data)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 316 |
| `Deserialize` | `DialogConsequence_CompleteQuest` | `void Deserialize(Dictionary<string, object> data)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 596 |
| `Deserialize` | `DialogConsequence_GiveItem` | `void Deserialize(Dictionary<string, object> data)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 474 |
| `Deserialize` | `DialogConsequence_ModifyStat` | `void Deserialize(Dictionary<string, object> data)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 549 |
| `Deserialize` | `DialogConsequence_RemoveItem` | `void Deserialize(Dictionary<string, object> data)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 499 |
| `Deserialize` | `DialogConsequence_Script` | `void Deserialize(Dictionary<string, object> data)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 619 |
| `Deserialize` | `DialogConsequence_SetFlag` | `void Deserialize(Dictionary<string, object> data)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 524 |
| `Deserialize` | `DialogConsequence_StartQuest` | `void Deserialize(Dictionary<string, object> data)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 573 |
| `Deserialize` | `DialogGraph` | `static DialogGraph? Deserialize(string json)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 817 |
| `Deserialize` | `SaveSerializer` | `SaveData Deserialize(byte[] raw)` | `YamaEngine/Gameplay/SaveSystem.cs` | 304 |
| `Destroy` | `CameraModifier` | `virtual void Destroy()` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 661 |
| `DestroyActor` | `GameplayWorld` | `bool DestroyActor(Actor actor)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 391 |
| `DestroyContainer` | `GameplayEffectSystem` | `void DestroyContainer(GameplayEffectContainerFull container)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1218 |
| `DestroyContainer` | `GameplayTagSystem` | `void DestroyContainer(GameplayTagContainerFull container)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1384 |
| `DestroyInventory` | `InventorySystem` | `void DestroyInventory(Inventory inventory)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1512 |
| `DestroySet` | `GameplayAttributeSystem` | `void DestroySet(GameplayAttributeSetFull set)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1205 |
| `DialogueSystem` | `DialogueSystem` | `DialogueSystem(AudioSystem? audio = null)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 556 |
| `DialogueUIController` | `DialogueUIController` | `DialogueUIController(DialogueSystem system, AudioSystem? audio = null)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 967 |
| `DialogueUpdateSystem` | `DialogueUpdateSystem` | `DialogueUpdateSystem(DialogueSystem system, DialogueUIController? ui = null)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 1171 |
| `Direction` | `CueParameters` | `Vector3 Direction` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 100 |
| `Direction` | `TargetingResult` | `Vector3 Direction` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 159 |
| `DisableAutoSave` | `SaveSystem` | `void DisableAutoSave()` | `YamaEngine/Gameplay/SaveSystem.cs` | 1182 |
| `DisabledReason` | `DialogChoice` | `string DisabledReason` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 105 |
| `Dispatch` | `AbilityEventDispatcher` | `void Dispatch(AbilityEvent evt)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1915 |
| `DispatchInput` | `GameplayWorld` | `void DispatchInput(PlayerInputCommand command)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 443 |
| `DispelAll` | `GameplayEffectContainerFull` | `int DispelAll(int maxDispelLevel, EffectRemoveReason reason)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 910 |
| `DispelLevel` | `GameplayEffectSpec` | `int DispelLevel` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 267 |
| `DisplayName` | `AchievementDef` | `string DisplayName` | `YamaEngine/Gameplay/AchievementSystem.cs` | 246 |
| `DisplayName` | `AttributeDefinition` | `string DisplayName` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 388 |
| `DisplayName` | `AttributeUIData` | `string DisplayName` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1649 |
| `DisplayName` | `DialogGraph` | `string DisplayName` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 672 |
| `DisplayName` | `DialogueSpeaker` | `string DisplayName` | `YamaEngine/Gameplay/DialogueSystem.cs` | 218 |
| `Dispose` | `DialogEngine` | `void Dispose()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 1281 |
| `Dispose` | `DialogueUIController` | `void Dispose()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 1144 |
| `Distance` | `TargetInfo` | `float Distance` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 133 |
| `DistanceAttenuation` | `GameplayCueSpec` | `bool DistanceAttenuation` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 242 |
| `DoCollisionTest` | `SpringArmComponent` | `bool DoCollisionTest` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 248 |
| `DumpTree` | `GameplayTagSystem` | `string DumpTree()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1474 |
| `Durability` | `ItemInstance` | `int Durability` | `YamaEngine/Gameplay/InventorySystem.cs` | 343 |
| `Durability` | `ItemUIData` | `int Durability` | `YamaEngine/Gameplay/InventorySystem.cs` | 1811 |
| `Duration` | `AbilitySpec` | `float Duration` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 158 |
| `Duration` | `CameraBlendState` | `float Duration` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 720 |
| `Duration` | `CameraShake` | `float Duration = 0.5f` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 553 |
| `Duration` | `CueParameters` | `float Duration` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 124 |
| `Duration` | `GameplayEffect` | `float Duration = 5f` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 444 |
| `Duration` | `GameplayEffectSpec` | `float Duration` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 213 |
| `DurationPolicy` | `GameplayEffect` | `EEffectDurationPolicy DurationPolicy = EEffectDurationPolicy.HasDuration` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 442 |
| `DurationProgress` | `EffectUIData` | `float DurationProgress` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1825 |
| `DurationRemaining` | `EffectSpec` | `float DurationRemaining` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 500 |
| `DurationRemaining` | `GameplayEffectSpec` | `float DurationRemaining` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 303 |
| `DurationType` | `EffectUIData` | `EffectDurationType DurationType` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1828 |
| `DurationType` | `GameplayEffectSpec` | `EffectDurationType DurationType` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 210 |
| `DynamicTagGenerator` | `DynamicTagGenerator` | `DynamicTagGenerator(GameplayTagTree tree)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1599 |
| `ECS` | `AbilitySystemComponent` | `EntityComponentSystem? ECS` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 944 |
| `ECS` | `SaveLoadContext` | `EntityComponentSystem? ECS` | `YamaEngine/Gameplay/SaveSystem.cs` | 205 |
| `Ease` | `CameraBlendState` | `EaseType Ease` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 719 |
| `EffectApplied` | `GameplayEffectContainerFull` | `event Action<GameplayEffectContainerFull, GameplayEffectInstance>? EffectApplied` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 610 |
| `EffectId` | `EffectUIData` | `int EffectId` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1819 |
| `EffectId` | `GameplayEffectSpec` | `int EffectId` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 201 |
| `EffectIds` | `EffectPreset` | `List<int> EffectIds` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1756 |
| `EffectInstanceId` | `CueParameters` | `long EffectInstanceId` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 130 |
| `EffectModifier` | `EffectModifier` | `EffectModifier(string attr, EAttributeModifierOp op, float magnitude)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 380 |
| `EffectPeriodTriggered` | `GameplayEffectContainerFull` | `event Action<GameplayEffectContainerFull, GameplayEffectInstance>? EffectPeriodTriggered` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 619 |
| `EffectRemoved` | `GameplayEffectContainerFull` | `event Action<GameplayEffectContainerFull, GameplayEffectInstance, EffectRemoveReason>? EffectRemoved` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 613 |
| `EffectSpec` | `EffectCalculationContext` | `GameplayEffectSpec? EffectSpec` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1508 |
| `EffectSpec` | `EffectSpec` | `EffectSpec(GameplayEffect def, EffectContext context, float level = 1f)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 508 |
| `EffectStackChanged` | `GameplayEffectContainerFull` | `event Action<GameplayEffectContainerFull, GameplayEffectInstance>? EffectStackChanged` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 616 |
| `Effects` | `GameplayAbilityComponent` | `GameplayEffectContainer? Effects` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 725 |
| `Effects` | `GameplayEffectManager` | `IReadOnlyList<ActiveEffect> Effects` | `YamaEngine/Gameplay/AbilitySystem.cs` | 17 |
| `Elapsed` | `CameraBlendState` | `float Elapsed` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 721 |
| `Elapsed` | `CameraShake` | `float Elapsed` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 556 |
| `ElapsedDuration` | `AttributeModifier` | `float ElapsedDuration` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 109 |
| `ElapsedDuration` | `GameplayEffectInstance` | `float ElapsedDuration` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 487 |
| `ElapsedTime` | `AbilityInstance` | `float ElapsedTime` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 579 |
| `ElapsedTime` | `GameplayCueInstance` | `float ElapsedTime` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 388 |
| `ElapsedTime` | `SaveData` | `float ElapsedTime` | `YamaEngine/Gameplay/SaveSystem.cs` | 161 |
| `EnableAutoSave` | `SaveSystem` | `void EnableAutoSave(float intervalSeconds, Func<SaveData> dataProvider, int slotIndex = AutoSaveSlotIndex)` | `YamaEngine/Gameplay/SaveSystem.cs` | 1171 |
| `EnableDepthOfField` | `CinematicCameraSettings` | `bool EnableDepthOfField` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 371 |
| `Enabled` | `AbilitySystemComponentData` | `bool Enabled` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1540 |
| `Enabled` | `CameraModifier` | `bool Enabled` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 651 |
| `EnchantIds` | `ItemInstance` | `List<int> EnchantIds` | `YamaEngine/Gameplay/InventorySystem.cs` | 361 |
| `EncodeBinary` | `SaveSerializer` | `static byte[] EncodeBinary(SaveData data)` | `YamaEngine/Gameplay/SaveSystem.cs` | 364 |
| `EncodeJson` | `SaveSerializer` | `static byte[] EncodeJson(SaveData data)` | `YamaEngine/Gameplay/SaveSystem.cs` | 512 |
| `End` | `AbilitySpec` | `void End(AbilitySystemComponent asc)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 262 |
| `EndAbility` | `AbilitySystemComponent` | `void EndAbility(int handle)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1356 |
| `EndAbility` | `GameplayAbility` | `virtual void EndAbility(AbilitySystemComponent asc, EffectContext? context = null)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 815 |
| `EndDialogue` | `DialogueSystem` | `void EndDialogue()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 883 |
| `EndMatch` | `GameMode` | `virtual void EndMatch(string reason)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 327 |
| `EndReason` | `GameMode` | `string EndReason` | `YamaEngine/Gameplay/GameplayFramework.cs` | 317 |
| `EntityId` | `AbilitySystemComponent` | `int EntityId` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 942 |
| `EntityId` | `AttributeChangeInfo` | `int EntityId` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 181 |
| `EntityId` | `EntitySnapshot` | `int EntityId` | `YamaEngine/Gameplay/SaveSystem.cs` | 127 |
| `Entries` | `DialogueHistory` | `IReadOnlyList<DialogueHistoryEntry> Entries` | `YamaEngine/Gameplay/DialogueSystem.cs` | 452 |
| `EntryNodeId` | `DialogueGraph` | `string EntryNodeId` | `YamaEngine/Gameplay/DialogueSystem.cs` | 361 |
| `Equals` | `GameplayTag` | `bool Equals(GameplayTag other)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 239 |
| `Equals` | `GameplayTag` | `override bool Equals(object? o)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 241 |
| `Equals` | `GameplayTagNode` | `override bool Equals(object? obj)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 163 |
| `Equip` | `EquipmentManager` | `ItemOperationResult Equip(ItemInstance item, EquipSlot? specificSlot = null)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1218 |
| `EquipSlot` | `ItemSpec` | `EquipSlot EquipSlot` | `YamaEngine/Gameplay/InventorySystem.cs` | 199 |
| `EquipSlot` | `ItemUIData` | `EquipSlot? EquipSlot` | `YamaEngine/Gameplay/InventorySystem.cs` | 1810 |
| `EquipmentChanged` | `EquipmentManager` | `event Action<EquipmentManager, EquipSlot, ItemInstance?>? EquipmentChanged` | `YamaEngine/Gameplay/InventorySystem.cs` | 1199 |
| `EquipmentManager` | `EquipmentManager` | `EquipmentManager(Inventory inventory)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1201 |
| `Errors` | `DialogGraphValidationResult` | `List<string> Errors` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 861 |
| `Evaluate` | `DialogCondition_Composite` | `bool Evaluate(IDialogContext context)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 335 |
| `Evaluate` | `DialogCondition_Flag` | `bool Evaluate(IDialogContext context)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 256 |
| `Evaluate` | `DialogCondition_HasItem` | `bool Evaluate(IDialogContext context)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 191 |
| `Evaluate` | `DialogCondition_QuestState` | `bool Evaluate(IDialogContext context)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 223 |
| `Evaluate` | `DialogCondition_StatCheck` | `bool Evaluate(IDialogContext context)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 291 |
| `Evaluate` | `DialogueCondition` | `bool Evaluate(DialogueSystem system)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 198 |
| `Evaluate` | `ScalableFloat` | `float Evaluate(float level)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 363 |
| `EvaluateCondition` | `DialogueSystem` | `bool EvaluateCondition(DialogueCondition condition)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 631 |
| `EventName` | `AbilityEvent` | `string EventName` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1845 |
| `EventTag` | `DialogueNode` | `string EventTag` | `YamaEngine/Gameplay/DialogueSystem.cs` | 324 |
| `EventTag` | `GameplayEventData` | `GameplayTag EventTag` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1600 |
| `ExcludedTags` | `TargetingConfig` | `List<string> ExcludedTags` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 264 |
| `ExclusiveQuestIds` | `QuestDefinition` | `List<int> ExclusiveQuestIds` | `YamaEngine/Gameplay/QuestSystem.cs` | 292 |
| `Execute` | `DialogConsequence_CompleteQuest` | `void Execute(IDialogContext context)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 586 |
| `Execute` | `DialogConsequence_GiveItem` | `void Execute(IDialogContext context)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 463 |
| `Execute` | `DialogConsequence_ModifyStat` | `void Execute(IDialogContext context)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 539 |
| `Execute` | `DialogConsequence_RemoveItem` | `void Execute(IDialogContext context)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 489 |
| `Execute` | `DialogConsequence_Script` | `void Execute(IDialogContext context)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 609 |
| `Execute` | `DialogConsequence_SetFlag` | `void Execute(IDialogContext context)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 514 |
| `Execute` | `DialogConsequence_StartQuest` | `void Execute(IDialogContext context)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 563 |
| `ExitNodeIds` | `DialogueGraph` | `List<string> ExitNodeIds` | `YamaEngine/Gameplay/DialogueSystem.cs` | 363 |
| `Expand` | `Inventory` | `void Expand(int additionalSlots)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1076 |
| `ExpectedState` | `DialogCondition_QuestState` | `QuestState ExpectedState` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 221 |
| `ExpectedValue` | `DialogCondition_Flag` | `bool ExpectedValue` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 254 |
| `ExportReport` | `CueAnalyzer` | `string ExportReport()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1564 |
| `ExportReport` | `TagAnalyzer` | `string ExportReport()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1701 |
| `ExportText` | `DialogueHistory` | `string ExportText()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 473 |
| `ExportTree` | `GameplayTagTree` | `string ExportTree()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 558 |
| `ExpressionTrigger` | `DialogueNode` | `string ExpressionTrigger` | `YamaEngine/Gameplay/DialogueSystem.cs` | 305 |
| `ExternalEvaluator` | `DialogueCondition` | `static Func<DialogueCondition, DialogueSystem, bool>? ExternalEvaluator` | `YamaEngine/Gameplay/DialogueSystem.cs` | 195 |
| `EyeColor` | `CharacterAppearance` | `Vector3 EyeColor` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 232 |
| `EyeshadowColor` | `CharacterAppearance` | `Vector3 EyeshadowColor` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 252 |
| `EyeshadowIntensity` | `CharacterAppearance` | `float EyeshadowIntensity` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 254 |
| `FacialFeatureMorphs` | `CharacterPreset` | `Dictionary<string, float> FacialFeatureMorphs` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 326 |
| `FarClip` | `CameraComponent` | `float FarClip` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 87 |
| `FieldOfView` | `CameraComponent` | `float FieldOfView` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 78 |
| `FileSize` | `SaveSlotInfo` | `long FileSize` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 306 |
| `FileSizeFormatted` | `SaveSlotInfo` | `string FileSizeFormatted` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 309 |
| `FilterType` | `InventorySlot` | `ItemType? FilterType` | `YamaEngine/Gameplay/InventorySystem.cs` | 482 |
| `FilterType` | `TargetingConfig` | `TargetFilterType FilterType` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 222 |
| `FinalViewMatrix` | `CinematicCamera` | `Matrix4x4 FinalViewMatrix` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 503 |
| `FinalWorldPosition` | `CinematicCamera` | `Vector3 FinalWorldPosition` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 501 |
| `FinalWorldRotation` | `CinematicCamera` | `Quaternion FinalWorldRotation` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 502 |
| `Find` | `GameplayTagTree` | `GameplayTag Find(string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 432 |
| `FindAbilityByInput` | `AbilitySystemComponent` | `AbilitySpec? FindAbilityByInput(int inputId)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1318 |
| `FindChild` | `GameplayTagNode` | `GameplayTagNode? FindChild(string childName)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 90 |
| `FindEmptySlots` | `Inventory` | `List<int> FindEmptySlots()` | `YamaEngine/Gameplay/InventorySystem.cs` | 1062 |
| `FindMorph` | `CharacterConfig` | `CharacterMorph? FindMorph(string name)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 420 |
| `FindNode` | `GameplayTagManager` | `static GameplayTagNode? FindNode(string tagName)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 91 |
| `FindNode` | `GameplayTagTree` | `GameplayTagNode? FindNode(string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 451 |
| `FindSlotsWithItem` | `Inventory` | `List<int> FindSlotsWithItem(int itemId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1048 |
| `FindTag` | `GameplayTagSystem` | `GameplayTag FindTag(string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1426 |
| `Finish` | `AbilityTask` | `void Finish()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1627 |
| `FlagName` | `DialogCondition_Flag` | `string FlagName` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 251 |
| `FlagName` | `DialogConsequence_SetFlag` | `string FlagName` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 511 |
| `Float` | `DialogueVariable` | `static DialogueVariable Float(string name, float value, DialogueVariableScope scope = DialogueVariableScope.Local)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 160 |
| `FocalLengthMm` | `CinematicCameraSettings` | `float FocalLengthMm` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 356 |
| `FocusDistance` | `CinematicCameraSettings` | `float FocusDistance` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 368 |
| `ForceRemoveTag` | `GameplayTagContainerFull` | `void ForceRemoveTag(string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 961 |
| `Format` | `SaveSerializer` | `SaveFormat Format` | `YamaEngine/Gameplay/SaveSystem.cs` | 275 |
| `Format` | `SaveSystem` | `SaveFormat Format` | `YamaEngine/Gameplay/SaveSystem.cs` | 710 |
| `FormatVersion` | `SaveFile` | `string FormatVersion` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 335 |
| `Formula` | `AttributeDefinition` | `IAttributeFormula? Formula` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 421 |
| `Forward` | `CameraComponent` | `Vector3 Forward` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 124 |
| `Forward` | `TestTarget` | `Vector3 Forward` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1490 |
| `FrecklesIntensity` | `CharacterAppearance` | `float FrecklesIntensity` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 266 |
| `FreeSlotCount` | `Inventory` | `int FreeSlotCount` | `YamaEngine/Gameplay/InventorySystem.cs` | 561 |
| `Frequency` | `CameraShake` | `float Frequency = 10f` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 547 |
| `From` | `CameraBlendState` | `CinematicCamera From` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 716 |
| `FromInventory` | `ItemTrade` | `Inventory FromInventory` | `YamaEngine/Gameplay/InventorySystem.cs` | 1891 |
| `FromMeshes` | `BlendShape` | `static BlendShape FromMeshes(string name, EditableMesh baseMesh, EditableMesh targetMesh)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 164 |
| `FullName` | `GameplayTagNode` | `string FullName` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 31 |
| `FullPath` | `GameplayTag` | `readonly string FullPath` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 184 |
| `FullPath` | `GameplayTagNode` | `string FullPath` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 28 |
| `GameData` | `SaveFile` | `T? GameData` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 334 |
| `GameMode` | `GameplayWorld` | `GameMode GameMode` | `YamaEngine/Gameplay/GameplayFramework.cs` | 363 |
| `GameName` | `SaveMetadata` | `string GameName` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 288 |
| `GameName` | `SaveSlotInfo` | `string GameName` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 302 |
| `GameplayAbilityComponent` | `GameplayAbilityComponent` | `GameplayAbilityComponent()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 757 |
| `GameplayAttributeFull` | `GameplayAttributeFull` | `GameplayAttributeFull(AttributeDefinition definition)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 536 |
| `GameplayAttributeSetFull` | `GameplayAttributeSetFull` | `GameplayAttributeSetFull(AttributeDefinitionRepository defs)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 874 |
| `GameplayCueInstance` | `GameplayCueInstance` | `GameplayCueInstance(GameplayCueSpec spec, CueParameters parameters)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 399 |
| `GameplayEffectInstance` | `GameplayEffectInstance` | `GameplayEffectInstance(GameplayEffectSpec spec)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 516 |
| `GameplayEffectSpec` | `GameplayEffectSpec` | `static implicit operator GameplayEffectSpec(EffectSpec spec)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 366 |
| `GameplayTag` | `GameplayTag` | `GameplayTag(string fullPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 192 |
| `GameplayTag` | `GameplayTag` | `GameplayTag(string fullPath, GameplayTagNode? node)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 198 |
| `GameplayTagContainerFull` | `GameplayTagContainerFull` | `GameplayTagContainerFull(GameplayTagTree tree)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 610 |
| `GameplayTagNode` | `GameplayTagNode` | `GameplayTagNode(string name, string fullPath, GameplayTagNode? parent)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 57 |
| `GameplayWorld` | `GameplayWorld` | `GameplayWorld(GameMode? gameMode = null)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 369 |
| `GemSlots` | `ItemInstance` | `List<int?> GemSlots` | `YamaEngine/Gameplay/InventorySystem.cs` | 364 |
| `Gender` | `CharacterPreset` | `Gender Gender` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 316 |
| `GenerateAbilityTag` | `DynamicTagGenerator` | `GameplayTag GenerateAbilityTag(string category, int abilityId)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1615 |
| `GenerateCharacterTag` | `DynamicTagGenerator` | `GameplayTag GenerateCharacterTag(string type, int characterId)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1623 |
| `GenerateCustomTag` | `DynamicTagGenerator` | `GameplayTag GenerateCustomTag(params string[] parts)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1631 |
| `GenerateItemTag` | `DynamicTagGenerator` | `GameplayTag GenerateItemTag(string category, int itemId)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1607 |
| `GenerateOffspring` | `DnaSystem` | `static CharacterPreset GenerateOffspring(CharacterPreset parentA, CharacterPreset parentB, int seed = -1)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 933 |
| `Get` | `AttributeDefinitionRepository` | `AttributeDefinition? Get(string name)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 464 |
| `Get` | `AttributeSet` | `GameplayAttribute? Get(string name)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 239 |
| `Get` | `EffectCalculatorRegistry` | `IEffectCalculator? Get(string name)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1598 |
| `Get` | `TargetingConfigRepository` | `TargetingConfig? Get(string name)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 311 |
| `GetAbilitiesByInput` | `AbilitySpecRepository` | `List<int> GetAbilitiesByInput(AbilityInputId inputId)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 481 |
| `GetAbilitySpec` | `AbilitySystemComponent` | `AbilitySpec? GetAbilitySpec(int handle)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1314 |
| `GetActiveAbilities` | `GameplayAbilityComponent` | `List<AbilityInstance> GetActiveAbilities()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 839 |
| `GetActiveEffects` | `GameplayEffectContainer` | `List<int> GetActiveEffects()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1372 |
| `GetActiveQuest` | `PlayerQuestLog` | `QuestInstance? GetActiveQuest(int questId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 880 |
| `GetAll` | `AbilitySpecRepository` | `List<AbilitySpec> GetAll()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 499 |
| `GetAll` | `AttributeDefinitionRepository` | `List<AttributeDefinition> GetAll()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 474 |
| `GetAll` | `GameplayCueSpecRepository` | `List<GameplayCueSpec> GetAll()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 327 |
| `GetAll` | `GameplayEffectSpecRepository` | `List<GameplayEffectSpec> GetAll()` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 437 |
| `GetAll` | `ItemSpecRepository` | `List<ItemSpec> GetAll()` | `YamaEngine/Gameplay/InventorySystem.cs` | 298 |
| `GetAll` | `QuestChainRepository` | `List<QuestChain> GetAll()` | `YamaEngine/Gameplay/QuestSystem.cs` | 1572 |
| `GetAll` | `QuestDefinitionRepository` | `List<QuestDefinition> GetAll()` | `YamaEngine/Gameplay/QuestSystem.cs` | 391 |
| `GetAll` | `TargetingConfigRepository` | `List<TargetingConfig> GetAll()` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 321 |
| `GetAllActiveCues` | `GameplayCueManager` | `List<GameplayCueInstance> GetAllActiveCues()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 940 |
| `GetAllActiveEffects` | `GameplayEffectContainerFull` | `List<GameplayEffectInstance> GetAllActiveEffects()` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 996 |
| `GetAllActiveQuests` | `PlayerQuestLog` | `List<QuestInstance> GetAllActiveQuests()` | `YamaEngine/Gameplay/QuestSystem.cs` | 892 |
| `GetAllAncestors` | `GameplayTagNode` | `List<GameplayTagNode> GetAllAncestors()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 118 |
| `GetAllAttributeBonuses` | `ItemInstance` | `Dictionary<string, float> GetAllAttributeBonuses()` | `YamaEngine/Gameplay/InventorySystem.cs` | 414 |
| `GetAllAttributes` | `GameplayAttributeSet` | `List<GameplayAttribute> GetAllAttributes()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1293 |
| `GetAllAttributes` | `GameplayAttributeSetFull` | `List<GameplayAttributeFull> GetAllAttributes()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1047 |
| `GetAllComponents` | `GameplayAbilitySystem` | `List<GameplayAbilityComponent> GetAllComponents()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1479 |
| `GetAllContainers` | `GameplayTagSystem` | `List<GameplayTagContainerFull> GetAllContainers()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1399 |
| `GetAllDescendants` | `GameplayTagManager` | `static List<GameplayTag> GetAllDescendants(string tagName)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 111 |
| `GetAllDescendants` | `GameplayTagNode` | `List<GameplayTagNode> GetAllDescendants()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 99 |
| `GetAllEquipment` | `EquipmentManager` | `Dictionary<EquipSlot, ItemInstance> GetAllEquipment()` | `YamaEngine/Gameplay/InventorySystem.cs` | 1336 |
| `GetAllGrantedAbilities` | `GameplayAbilityComponent` | `List<AbilityInstance> GetAllGrantedAbilities()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 828 |
| `GetAllInventories` | `InventorySystem` | `List<Inventory> GetAllInventories()` | `YamaEngine/Gameplay/InventorySystem.cs` | 1537 |
| `GetAllItems` | `Inventory` | `List<ItemInstance> GetAllItems()` | `YamaEngine/Gameplay/InventorySystem.cs` | 1020 |
| `GetAllModifiers` | `GameplayAttributeFull` | `List<AttributeModifier> GetAllModifiers()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 611 |
| `GetAllPresets` | `AttributePresetFactory` | `static List<AttributeDefinition> GetAllPresets()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1602 |
| `GetAllPresets` | `GameplayCueFactory` | `static List<GameplayCueSpec> GetAllPresets()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1353 |
| `GetAllPresets` | `ItemFactory` | `static List<ItemSpec> GetAllPresets()` | `YamaEngine/Gameplay/InventorySystem.cs` | 1764 |
| `GetAllPresets` | `QuestFactory` | `static List<QuestDefinition> GetAllPresets()` | `YamaEngine/Gameplay/QuestSystem.cs` | 1320 |
| `GetAllPresets` | `TargetingPresetFactory` | `static List<TargetingConfig> GetAllPresets()` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1447 |
| `GetAllSets` | `GameplayAttributeSystem` | `List<GameplayAttributeSetFull> GetAllSets()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1218 |
| `GetAllSlots` | `Inventory` | `List<InventorySlot> GetAllSlots()` | `YamaEngine/Gameplay/InventorySystem.cs` | 605 |
| `GetAllTagPaths` | `GameplayTagContainerFull` | `List<string> GetAllTagPaths()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 864 |
| `GetAllTagPaths` | `GameplayTagTree` | `List<string> GetAllTagPaths()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 478 |
| `GetAllTags` | `GameplayTagContainerFull` | `List<GameplayTag> GetAllTags()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 853 |
| `GetAllTagsIncludingAncestors` | `GameplayTagContainerFull` | `List<GameplayTag> GetAllTagsIncludingAncestors()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 875 |
| `GetAncestorTags` | `GameplayTagTree` | `List<GameplayTag> GetAncestorTags(string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 506 |
| `GetAttribute` | `AttributeSet` | `GameplayAttribute? GetAttribute(string name)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 309 |
| `GetAttribute` | `GameplayAttributeSet` | `GameplayAttribute? GetAttribute(string name)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1257 |
| `GetAttribute` | `GameplayAttributeSetFull` | `GameplayAttributeFull? GetAttribute(string name)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 948 |
| `GetAttributeBaseValue` | `AbilitySystemComponent` | `float GetAttributeBaseValue(string name)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1001 |
| `GetAttributeBaseValue` | `AttributeCalculationContext` | `float GetAttributeBaseValue(string name)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 251 |
| `GetAttributeBaseValue` | `GameplayAttributeSetFull` | `float GetAttributeBaseValue(string name)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1017 |
| `GetAttributeValue` | `AbilitySystemComponent` | `float GetAttributeValue(string name)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 993 |
| `GetAttributeValue` | `AttributeCalculationContext` | `float GetAttributeValue(string name)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 243 |
| `GetAttributeValue` | `GameplayAttributeSetFull` | `float GetAttributeValue(string name)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1008 |
| `GetAttributesByCategory` | `GameplayAttributeSetFull` | `List<GameplayAttributeFull> GetAttributesByCategory(AttributeCategory category)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1058 |
| `GetAvailableChoices` | `DialogueSystem` | `List<DialogueChoice> GetAvailableChoices()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 870 |
| `GetAvailableQuests` | `PlayerQuestLog` | `List<QuestDefinition> GetAvailableQuests(QuestDefinitionRepository repo)` | `YamaEngine/Gameplay/QuestSystem.cs` | 947 |
| `GetBaseValue` | `AttributeSet` | `float GetBaseValue(string name)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 247 |
| `GetByCategory` | `AttributeDefinitionRepository` | `List<AttributeDefinition> GetByCategory(AttributeCategory category)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 482 |
| `GetById` | `AbilitySpecRepository` | `AbilitySpec? GetById(int abilityId)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 443 |
| `GetById` | `EffectPresetRepository` | `EffectPreset? GetById(int presetId)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1778 |
| `GetById` | `GameplayCueSpecRepository` | `GameplayCueSpec? GetById(int cueId)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 307 |
| `GetById` | `GameplayEffectSpecRepository` | `GameplayEffectSpec? GetById(int effectId)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 417 |
| `GetById` | `ItemSpecRepository` | `ItemSpec? GetById(int itemId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 262 |
| `GetById` | `QuestChainRepository` | `QuestChain? GetById(int chainId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1563 |
| `GetById` | `QuestDefinitionRepository` | `QuestDefinition? GetById(int questId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 366 |
| `GetByNPC` | `QuestDefinitionRepository` | `List<QuestDefinition> GetByNPC(int npcId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 383 |
| `GetByName` | `AbilitySpecRepository` | `AbilitySpec? GetByName(string name)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 460 |
| `GetByName` | `GameplayCueSpecRepository` | `GameplayCueSpec? GetByName(string name)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 316 |
| `GetByName` | `GameplayEffectSpecRepository` | `GameplayEffectSpec? GetByName(string name)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 426 |
| `GetByName` | `ItemSpecRepository` | `ItemSpec? GetByName(string name)` | `YamaEngine/Gameplay/InventorySystem.cs` | 271 |
| `GetByRarity` | `ItemSpecRepository` | `List<ItemSpec> GetByRarity(ItemRarity rarity)` | `YamaEngine/Gameplay/InventorySystem.cs` | 290 |
| `GetByTriggerMoment` | `GameplayCueSpecRepository` | `List<GameplayCueSpec> GetByTriggerMoment(CueTriggerMoment moment)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 343 |
| `GetByType` | `GameplayCueSpecRepository` | `List<GameplayCueSpec> GetByType(CueType type)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 335 |
| `GetByType` | `ItemSpecRepository` | `List<ItemSpec> GetByType(ItemType type)` | `YamaEngine/Gameplay/InventorySystem.cs` | 282 |
| `GetByType` | `QuestDefinitionRepository` | `List<QuestDefinition> GetByType(QuestType type)` | `YamaEngine/Gameplay/QuestSystem.cs` | 375 |
| `GetChainProgress` | `QuestChain` | `float GetChainProgress(PlayerQuestLog log)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1530 |
| `GetClassAbilities` | `AbilityPermissionManager` | `List<int> GetClassAbilities(string className)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2321 |
| `GetCompletedOptionalCount` | `QuestInstance` | `int GetCompletedOptionalCount()` | `YamaEngine/Gameplay/QuestSystem.cs` | 561 |
| `GetCompletedQuestIds` | `PlayerQuestLog` | `List<int> GetCompletedQuestIds()` | `YamaEngine/Gameplay/QuestSystem.cs` | 936 |
| `GetComponent` | `GameplayAbilitySystem` | `GameplayAbilityComponent? GetComponent(long componentId)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1490 |
| `GetCooldownProgress` | `AbilityInstance` | `float GetCooldownProgress(float currentTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 631 |
| `GetCooldownRemaining` | `AbilityInstance` | `float GetCooldownRemaining(float currentTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 618 |
| `GetCooldownRemaining` | `GameplayAbilityComponent` | `float GetCooldownRemaining(int abilityId)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1191 |
| `GetCurrentMeshPath` | `CharacterPart` | `string? GetCurrentMeshPath(int lod)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 130 |
| `GetCurrentValue` | `AttributeSet` | `float GetCurrentValue(string name)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 243 |
| `GetDescendantTags` | `GameplayTagTree` | `List<GameplayTag> GetDescendantTags(string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 489 |
| `GetDirectChildren` | `GameplayTagManager` | `static List<GameplayTag> GetDirectChildren(string tagName)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 98 |
| `GetDurationProgress` | `GameplayEffectInstance` | `float GetDurationProgress()` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 544 |
| `GetEffectsBySpecId` | `GameplayEffectContainerFull` | `List<GameplayEffectInstance> GetEffectsBySpecId(int specId)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1007 |
| `GetEntryNode` | `DialogueGraph` | `DialogueNode? GetEntryNode()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 384 |
| `GetEnumerator` | `GameplayTagContainer` | `IEnumerator<GameplayTag> GetEnumerator()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 320 |
| `GetEquipment` | `EquipmentManager` | `ItemInstance? GetEquipment(EquipSlot slot)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1325 |
| `GetGrantedAbility` | `GameplayAbilityComponent` | `AbilityInstance? GetGrantedAbility(int abilityId)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 816 |
| `GetGraph` | `DialogueSystem` | `DialogueGraph? GetGraph(string graphId)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 570 |
| `GetHashCode` | `GameplayTag` | `override int GetHashCode()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 242 |
| `GetHashCode` | `GameplayTagNode` | `override int GetHashCode()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 158 |
| `GetImpliedTags` | `GameplayTagRelationManager` | `List<string> GetImpliedTags(string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1193 |
| `GetInventory` | `InventorySystem` | `Inventory? GetInventory(long inventoryId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1525 |
| `GetItemCount` | `Inventory` | `int GetItemCount(int itemId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1007 |
| `GetItemsByType` | `Inventory` | `List<ItemInstance> GetItemsByType(ItemType type)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1034 |
| `GetLastAutoSaveSlot` | `SaveGameSystem` | `string? GetLastAutoSaveSlot()` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 220 |
| `GetLocalizedDisplayName` | `DialogueSpeaker` | `string GetLocalizedDisplayName()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 240 |
| `GetLocalizedText` | `DialogueChoice` | `string GetLocalizedText()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 272 |
| `GetLocalizedText` | `DialogueNode` | `string GetLocalizedText()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 327 |
| `GetMatchingTags` | `GameplayTagContainerFull` | `List<GameplayTag> GetMatchingTags(string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 906 |
| `GetMeshPath` | `CharacterPartVariant` | `string GetMeshPath(int lod)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 96 |
| `GetModifiers` | `CinematicCameraSystem` | `CameraModifierStack GetModifiers(CinematicCamera camera)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 951 |
| `GetMontageProgress` | `AnimatorAbilityBridge` | `float GetMontageProgress(string montageName)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 895 |
| `GetNextQuest` | `QuestChain` | `int? GetNextQuest(int currentQuestId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1520 |
| `GetNode` | `DialogueGraph` | `DialogueNode? GetNode(string id)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 388 |
| `GetObjectiveProgress` | `QuestInstance` | `List<QuestObjectiveProgress> GetObjectiveProgress()` | `YamaEngine/Gameplay/QuestSystem.cs` | 475 |
| `GetObjectiveProgress` | `QuestInstance` | `QuestObjectiveProgress? GetObjectiveProgress(int objectiveId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 483 |
| `GetOverallProgress` | `QuestInstance` | `float GetOverallProgress()` | `YamaEngine/Gameplay/QuestSystem.cs` | 544 |
| `GetPart` | `CharacterConfig` | `CharacterPart? GetPart(CharacterPartSlot slot)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 427 |
| `GetPercentage` | `GameplayAttributeFull` | `float GetPercentage()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 829 |
| `GetPlayerLog` | `QuestSystem` | `PlayerQuestLog GetPlayerLog(long playerId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1062 |
| `GetProgress` | `AchievementSystem` | `double GetProgress(string id)` | `YamaEngine/Gameplay/AchievementSystem.cs` | 132 |
| `GetProgress` | `GameplayCueInstance` | `float GetProgress()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 422 |
| `GetQuestsByState` | `PlayerQuestLog` | `List<QuestInstance> GetQuestsByState(QuestState state)` | `YamaEngine/Gameplay/QuestSystem.cs` | 903 |
| `GetRecentUnlocks` | `AchievementSystem` | `AchievementDef[] GetRecentUnlocks(int count = 5)` | `YamaEngine/Gameplay/AchievementSystem.cs` | 181 |
| `GetRecords` | `AbilityRecorder` | `List<AbilityActivationRecord> GetRecords()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3241 |
| `GetRefCount` | `GameplayTagContainerFull` | `int GetRefCount(string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 949 |
| `GetRemainingCooldown` | `CooldownGroupManager` | `float GetRemainingCooldown(string groupName, float currentTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2554 |
| `GetRewards` | `QuestInstance` | `List<QuestReward> GetRewards()` | `YamaEngine/Gameplay/QuestSystem.cs` | 590 |
| `GetRoots` | `GameplayTagTree` | `List<GameplayTagNode> GetRoots()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 467 |
| `GetSetCount` | `EquipmentManager` | `int GetSetCount(int setId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1396 |
| `GetSlot` | `Inventory` | `InventorySlot? GetSlot(int index)` | `YamaEngine/Gameplay/InventorySystem.cs` | 593 |
| `GetSlotLockPath` | `SaveSystem` | `string GetSlotLockPath(int slotIndex)` | `YamaEngine/Gameplay/SaveSystem.cs` | 996 |
| `GetSlotMetaPath` | `SaveSystem` | `string GetSlotMetaPath(int slotIndex)` | `YamaEngine/Gameplay/SaveSystem.cs` | 992 |
| `GetSlotPath` | `SaveSystem` | `string GetSlotPath(int slotIndex)` | `YamaEngine/Gameplay/SaveSystem.cs` | 988 |
| `GetSnapshot` | `AbilitySystemDebugger` | `string GetSnapshot()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2138 |
| `GetSourceAttribute` | `EffectCalculationContext` | `float GetSourceAttribute(string name)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1518 |
| `GetSpeaker` | `DialogueGraph` | `DialogueSpeaker? GetSpeaker(string characterId)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 392 |
| `GetStackCount` | `GameplayEffectManager` | `int GetStackCount(string name)` | `YamaEngine/Gameplay/AbilitySystem.cs` | 84 |
| `GetTargetAttribute` | `EffectCalculationContext` | `float GetTargetAttribute(string name)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1526 |
| `GetTargetComponents` | `TargetingResult` | `List<GameplayAbilityComponent> GetTargetComponents()` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 186 |
| `GetTotalDiskUsage` | `SaveGameSystem` | `long GetTotalDiskUsage()` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 85 |
| `GetTotalValue` | `Inventory` | `long GetTotalValue()` | `YamaEngine/Gameplay/InventorySystem.cs` | 1145 |
| `GetTotalWeight` | `Inventory` | `float GetTotalWeight()` | `YamaEngine/Gameplay/InventorySystem.cs` | 1158 |
| `GetTurnInReadyQuests` | `PlayerQuestLog` | `List<QuestInstance> GetTurnInReadyQuests()` | `YamaEngine/Gameplay/QuestSystem.cs` | 965 |
| `GetUnlockTime` | `AchievementSystem` | `DateTime? GetUnlockTime(string id)` | `YamaEngine/Gameplay/AchievementSystem.cs` | 144 |
| `GetVariable` | `DialogueSystem` | `DialogueVariable? GetVariable(string name)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 585 |
| `GetWorldMatrix` | `Actor` | `Matrix4x4 GetWorldMatrix()` | `YamaEngine/Gameplay/GameplayFramework.cs` | 44 |
| `GiveAbility` | `AbilitySystemComponent` | `int GiveAbility(GameplayAbility def, float level = 1f)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1305 |
| `GlobalAbilityActivated` | `GameplayAbilitySystem` | `event Action<GameplayAbilityComponent, AbilityInstance, AbilityActivationResult>? GlobalAbilityActivated` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1433 |
| `GlobalAbilityEnded` | `GameplayAbilitySystem` | `event Action<GameplayAbilityComponent, AbilityInstance, AbilityCancelReason>? GlobalAbilityEnded` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1434 |
| `GlobalAttributeChanged` | `GameplayAttributeSystem` | `event Action<GameplayAttributeSetFull, GameplayAttributeFull, float, float>? GlobalAttributeChanged` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1178 |
| `GlobalEffectApplied` | `GameplayEffectSystem` | `event Action<GameplayEffectContainerFull, GameplayEffectInstance>? GlobalEffectApplied` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1189 |
| `GlobalEffectRemoved` | `GameplayEffectSystem` | `event Action<GameplayEffectContainerFull, GameplayEffectInstance, EffectRemoveReason>? GlobalEffectRemoved` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1190 |
| `GlobalTime` | `GameplayAbilitySystem` | `float GlobalTime` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1521 |
| `GrantAbility` | `GameplayAbilityComponent` | `AbilityInstance? GrantAbility(AbilitySpec spec, int level = 1)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 765 |
| `GrantedTags` | `GameplayEffectSpec` | `List<string> GrantedTags` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 234 |
| `GraphID` | `DialogGraph` | `string GraphID` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 669 |
| `GraphId` | `DialogueHistoryEntry` | `string GraphId` | `YamaEngine/Gameplay/DialogueSystem.cs` | 428 |
| `HairColor` | `CharacterAppearance` | `Vector3 HairColor` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 236 |
| `HairRootColor` | `CharacterAppearance` | `Vector3 HairRootColor` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 238 |
| `HairStylePartId` | `CharacterPreset` | `Guid HairStylePartId` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 322 |
| `Handle` | `AbilitySpec` | `int Handle` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 220 |
| `HandleChoiceSelect` | `DialogueUIController` | `void HandleChoiceSelect(int index)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 1138 |
| `HandleClick` | `DialogueUIController` | `void HandleClick()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 1122 |
| `HandleGameplayEvent` | `AbilitySystemComponent` | `void HandleGameplayEvent(GameplayTag eventTag, GameplayEventData data)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1421 |
| `HandleInput` | `PlayerController` | `virtual void HandleInput(PlayerInputCommand command)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 257 |
| `HandlePlay` | `AudioCueHandler` | `GameplayCueInstance HandlePlay(GameplayCueSpec spec, CueParameters parameters)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 513 |
| `HandlePlay` | `CameraShakeCueHandler` | `GameplayCueInstance HandlePlay(GameplayCueSpec spec, CueParameters parameters)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 544 |
| `HandlePlay` | `CompositeCueHandler` | `GameplayCueInstance HandlePlay(GameplayCueSpec spec, CueParameters parameters)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 601 |
| `HandlePlay` | `UICueHandler` | `GameplayCueInstance HandlePlay(GameplayCueSpec spec, CueParameters parameters)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 569 |
| `HandlePlay` | `VisualCueHandler` | `GameplayCueInstance HandlePlay(GameplayCueSpec spec, CueParameters parameters)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 481 |
| `HandleStop` | `AudioCueHandler` | `void HandleStop(GameplayCueInstance instance)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 526 |
| `HandleStop` | `CameraShakeCueHandler` | `void HandleStop(GameplayCueInstance instance)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 551 |
| `HandleStop` | `CompositeCueHandler` | `void HandleStop(GameplayCueInstance instance)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 614 |
| `HandleStop` | `UICueHandler` | `void HandleStop(GameplayCueInstance instance)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 576 |
| `HandleStop` | `VisualCueHandler` | `void HandleStop(GameplayCueInstance instance)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 494 |
| `HandleUpdate` | `AudioCueHandler` | `void HandleUpdate(GameplayCueInstance instance, float deltaTime)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 531 |
| `HandleUpdate` | `CameraShakeCueHandler` | `void HandleUpdate(GameplayCueInstance instance, float deltaTime)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 556 |
| `HandleUpdate` | `CompositeCueHandler` | `void HandleUpdate(GameplayCueInstance instance, float deltaTime)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 620 |
| `HandleUpdate` | `UICueHandler` | `void HandleUpdate(GameplayCueInstance instance, float deltaTime)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 581 |
| `HandleUpdate` | `VisualCueHandler` | `void HandleUpdate(GameplayCueInstance instance, float deltaTime)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 500 |
| `HandledType` | `AudioCueHandler` | `CueType HandledType` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 511 |
| `HandledType` | `CameraShakeCueHandler` | `CueType HandledType` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 542 |
| `HandledType` | `CompositeCueHandler` | `CueType HandledType` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 592 |
| `HandledType` | `UICueHandler` | `CueType HandledType` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 567 |
| `HandledType` | `VisualCueHandler` | `CueType HandledType` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 479 |
| `Has` | `AttributeSet` | `bool Has(string name)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 236 |
| `HasActiveQuest` | `PlayerQuestLog` | `bool HasActiveQuest(int questId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 925 |
| `HasAll` | `AbilitySystemComponent` | `bool HasAll(GameplayTagContainer all)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1024 |
| `HasAll` | `GameplayTagContainer` | `bool HasAll(GameplayTagContainer? all)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 283 |
| `HasAllTags` | `GameplayTagContainer` | `bool HasAllTags(GameplayTagContainer? all)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 295 |
| `HasAllTags` | `GameplayTagContainer` | `bool HasAllTags(IEnumerable<string> names)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 297 |
| `HasAllTags` | `GameplayTagContainerFull` | `bool HasAllTags(IEnumerable<string> tagPaths)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 802 |
| `HasAny` | `AbilitySystemComponent` | `bool HasAny(GameplayTagContainer any)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1027 |
| `HasAny` | `GameplayTagContainer` | `bool HasAny(GameplayTagContainer? any)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 289 |
| `HasAnyTag` | `GameplayTagContainer` | `bool HasAnyTag(GameplayTagContainer? any)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 296 |
| `HasAnyTag` | `GameplayTagContainer` | `bool HasAnyTag(IEnumerable<string> names)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 303 |
| `HasAnyTag` | `GameplayTagContainerFull` | `bool HasAnyTag(IEnumerable<string> tagPaths)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 771 |
| `HasBegunPlay` | `ActorComponent` | `bool HasBegunPlay` | `YamaEngine/Gameplay/GameplayFramework.cs` | 144 |
| `HasCompletedQuest` | `PlayerQuestLog` | `bool HasCompletedQuest(int questId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 914 |
| `HasEffect` | `GameplayEffectContainerFull` | `bool HasEffect(int specId)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1020 |
| `HasEffect` | `GameplayEffectManager` | `bool HasEffect(string name)` | `YamaEngine/Gameplay/AbilitySystem.cs` | 83 |
| `HasFlag` | `DialogueSystem` | `bool HasFlag(string flagName)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 620 |
| `HasItem` | `Inventory` | `bool HasItem(int itemId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 996 |
| `HasMatchingTag` | `AbilitySystemComponent` | `bool HasMatchingTag(GameplayTag tag)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1018 |
| `HasMatchingTag` | `AbilitySystemComponent` | `bool HasMatchingTag(string tagName)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1021 |
| `HasMatchingTag` | `GameplayTagContainer` | `bool HasMatchingTag(GameplayTag tag)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 276 |
| `HasMatchingTag` | `GameplayTagContainer` | `bool HasMatchingTag(string tagName)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 281 |
| `HasMaxCap` | `AttributeDefinition` | `bool HasMaxCap` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 409 |
| `HasNoneOfTags` | `GameplayTagContainerFull` | `bool HasNoneOfTags(IEnumerable<string> tagPaths)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 845 |
| `HasSeenNode` | `DialogueHistory` | `bool HasSeenNode(string nodeId)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 463 |
| `HasTag` | `GameplayTagContainer` | `bool HasTag(string tagName)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 272 |
| `HasTag` | `GameplayTagContainer` | `bool HasTag(GameplayTag tag)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 273 |
| `HasTag` | `GameplayTagContainerFull` | `bool HasTag(string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 749 |
| `HasTag` | `GameplayTagContainerFull` | `bool HasTag(GameplayTag tag)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 761 |
| `HasTagExact` | `GameplayTagContainer` | `bool HasTagExact(string tagName)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 274 |
| `HasValue` | `GameplayTag` | `bool HasValue` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 218 |
| `HashCode` | `GameplayTagNode` | `int HashCode` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 49 |
| `Heal` | `GameplayEventPresets` | `static GameplayEventData Heal(AbilitySystemComponent target, AbilitySystemComponent instigator,` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1697 |
| `Height` | `TargetingConfig` | `float Height` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 234 |
| `Height` | `TestTarget` | `float Height` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1496 |
| `Hidden` | `AchievementDef` | `bool Hidden` | `YamaEngine/Gameplay/AchievementSystem.cs` | 249 |
| `Hide` | `DialogueUIController` | `void Hide()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 1114 |
| `History` | `DialogueSystem` | `DialogueHistory History` | `YamaEngine/Gameplay/DialogueSystem.cs` | 531 |
| `HitLocation` | `TargetInfo` | `Vector3 HitLocation` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 135 |
| `HitNormal` | `TargetInfo` | `Vector3 HitNormal` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 136 |
| `ID` | `DialogNode` | `string ID` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 37 |
| `ISO` | `CinematicCameraSettings` | `float ISO` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 365 |
| `IconPath` | `AbilitySpec` | `string IconPath` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 191 |
| `IconPath` | `AbilityUIData` | `string IconPath` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2868 |
| `IconPath` | `AchievementDef` | `string IconPath` | `YamaEngine/Gameplay/AchievementSystem.cs` | 248 |
| `IconPath` | `AttributeDefinition` | `string IconPath` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 427 |
| `IconPath` | `AttributeUIData` | `string IconPath` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1656 |
| `IconPath` | `EffectUIData` | `string IconPath` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1822 |
| `IconPath` | `GameplayEffectSpec` | `string IconPath` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 273 |
| `IconPath` | `ItemSpec` | `string IconPath` | `YamaEngine/Gameplay/InventorySystem.cs` | 211 |
| `IconPath` | `ItemUIData` | `string IconPath` | `YamaEngine/Gameplay/InventorySystem.cs` | 1807 |
| `Id` | `AchievementDef` | `string Id` | `YamaEngine/Gameplay/AchievementSystem.cs` | 245 |
| `Id` | `AchievementState` | `string Id` | `YamaEngine/Gameplay/AchievementSystem.cs` | 256 |
| `Id` | `Actor` | `Guid Id` | `YamaEngine/Gameplay/GameplayFramework.cs` | 32 |
| `Id` | `ActorComponent` | `Guid Id` | `YamaEngine/Gameplay/GameplayFramework.cs` | 140 |
| `Id` | `CharacterConfig` | `Guid Id` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 385 |
| `Id` | `CharacterMorph` | `Guid Id` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 185 |
| `Id` | `CharacterPart` | `Guid Id` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 109 |
| `Id` | `CharacterPartVariant` | `Guid Id` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 83 |
| `Id` | `DialogueGraph` | `string Id` | `YamaEngine/Gameplay/DialogueSystem.cs` | 351 |
| `Id` | `DialogueNode` | `string Id` | `YamaEngine/Gameplay/DialogueSystem.cs` | 291 |
| `ImmuneToCrit` | `GameplayModifier` | `bool ImmuneToCrit` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 149 |
| `InDialogue` | `DialogueComponent` | `bool InDialogue` | `YamaEngine/Gameplay/DialogueSystem.cs` | 500 |
| `IncludeSelf` | `TargetingConfig` | `bool IncludeSelf` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 252 |
| `Index` | `InventorySlot` | `int Index` | `YamaEngine/Gameplay/InventorySystem.cs` | 476 |
| `Init` | `AbilityTask` | `virtual void Init(YamaEngine.Gameplay.GameplayAbility ability, YamaEngine.Gameplay.AbilitySystemComponent asc)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1633 |
| `InitDefaults` | `AttributeSet` | `virtual void InitDefaults()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 211 |
| `Initialize` | `AbilitySystemBootstrap` | `static GameplayAbilitySystem Initialize()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3022 |
| `Initialize` | `AttributeSystemBootstrap` | `static GameplayAttributeSystem Initialize()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1846 |
| `Initialize` | `CueSystemBootstrap` | `static GameplayCueManager Initialize()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1611 |
| `Initialize` | `EffectSystemBootstrap` | `static GameplayEffectSystem Initialize()` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1875 |
| `Initialize` | `GameplayCueNotifier` | `static void Initialize(GameplayCueManager manager)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1393 |
| `Initialize` | `GameplayTagSystem` | `void Initialize()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1442 |
| `Initialize` | `InventorySystemBootstrap` | `static InventorySystem Initialize()` | `YamaEngine/Gameplay/InventorySystem.cs` | 1994 |
| `Initialize` | `QuestSystemBootstrap` | `static QuestSystem Initialize()` | `YamaEngine/Gameplay/QuestSystem.cs` | 1590 |
| `Initialize` | `TagSystemBootstrap` | `static GameplayTagSystem Initialize()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1734 |
| `Initialize` | `TargetingSystemBootstrap` | `static GameplayTargetingSystem Initialize()` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1521 |
| `InitializeFromDefinitions` | `GameplayAttributeSetFull` | `void InitializeFromDefinitions()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1071 |
| `InputId` | `AbilityActivationContext` | `AbilityInputId InputId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1976 |
| `InputId` | `AbilitySpec` | `AbilityInputId InputId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 137 |
| `InputId` | `AbilityUIData` | `AbilityInputId InputId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2875 |
| `InputId` | `ComboNode` | `AbilityInputId InputId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2345 |
| `InputId` | `GameplayAbility` | `int InputId = -1` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 739 |
| `Instance` | `GameplayAbilitySystem` | `static GameplayAbilitySystem Instance` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1410 |
| `Instance` | `GameplayAttributeSystem` | `static GameplayAttributeSystem Instance` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1155 |
| `Instance` | `GameplayCueManager` | `static GameplayCueManager Instance` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 638 |
| `Instance` | `GameplayEffectSystem` | `static GameplayEffectSystem Instance` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1166 |
| `Instance` | `GameplayTagSystem` | `static GameplayTagSystem Instance` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1339 |
| `Instance` | `GameplayTargetingSystem` | `static GameplayTargetingSystem Instance` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1137 |
| `Instance` | `InventorySystem` | `static InventorySystem Instance` | `YamaEngine/Gameplay/InventorySystem.cs` | 1467 |
| `Instance` | `QuestSystem` | `static QuestSystem Instance` | `YamaEngine/Gameplay/QuestSystem.cs` | 1035 |
| `InstanceAttributeBonuses` | `ItemInstance` | `Dictionary<string, float> InstanceAttributeBonuses` | `YamaEngine/Gameplay/InventorySystem.cs` | 358 |
| `InstanceId` | `AbilityInstance` | `long InstanceId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 561 |
| `InstanceId` | `EffectUIData` | `long InstanceId` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1818 |
| `InstanceId` | `GameplayCueInstance` | `long InstanceId` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 376 |
| `InstanceId` | `GameplayEffectInstance` | `long InstanceId` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 475 |
| `InstanceId` | `ItemInstance` | `long InstanceId` | `YamaEngine/Gameplay/InventorySystem.cs` | 331 |
| `InstanceId` | `ItemUIData` | `long InstanceId` | `YamaEngine/Gameplay/InventorySystem.cs` | 1801 |
| `InstanceId` | `QuestInstance` | `long InstanceId` | `YamaEngine/Gameplay/QuestSystem.cs` | 423 |
| `InstanceTypeName` | `AbilitySpec` | `string InstanceTypeName` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 164 |
| `Instigator` | `EffectContext` | `AbilitySystemComponent? Instigator` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 392 |
| `Instigator` | `GameplayEventData` | `AbilitySystemComponent? Instigator` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1604 |
| `InstigatorEntityId` | `EffectContext` | `int InstigatorEntityId` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 398 |
| `Int` | `DialogueVariable` | `static DialogueVariable Int(string name, int value, DialogueVariableScope scope = DialogueVariableScope.Local)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 156 |
| `Interrupt` | `DialogEngine` | `void Interrupt()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 1105 |
| `InterruptLowerPriority` | `GameplayAbilityComponent` | `int InterruptLowerPriority(int minPriority, AbilityCancelReason reason)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1035 |
| `Inventory` | `Inventory` | `Inventory(int slotCount)` | `YamaEngine/Gameplay/InventorySystem.cs` | 580 |
| `InventoryId` | `Inventory` | `long InventoryId` | `YamaEngine/Gameplay/InventorySystem.cs` | 540 |
| `InventoryId` | `InventoryUIData` | `long InventoryId` | `YamaEngine/Gameplay/InventorySystem.cs` | 1823 |
| `InventorySlot` | `InventorySlot` | `InventorySlot(int index)` | `YamaEngine/Gameplay/InventorySystem.cs` | 487 |
| `IsAbandonable` | `QuestDefinition` | `bool IsAbandonable` | `YamaEngine/Gameplay/QuestSystem.cs` | 310 |
| `IsActive` | `AbilityInstance` | `bool IsActive` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 573 |
| `IsActive` | `AbilityTask` | `bool IsActive` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1579 |
| `IsActive` | `AbilityUIData` | `bool IsActive` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2870 |
| `IsActive` | `ComboState` | `bool IsActive` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2369 |
| `IsActive` | `DialogueSystem` | `bool IsActive` | `YamaEngine/Gameplay/DialogueSystem.cs` | 537 |
| `IsActive` | `GameplayCueInstance` | `bool IsActive` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 391 |
| `IsActive` | `GameplayEffectInstance` | `bool IsActive` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 505 |
| `IsAlive` | `TestTarget` | `bool IsAlive` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1492 |
| `IsAncestorOf` | `GameplayTagNode` | `bool IsAncestorOf(GameplayTagNode other)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 133 |
| `IsAutoSave` | `SaveMetadata` | `bool IsAutoSave` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 291 |
| `IsAutoSave` | `SaveSlotInfo` | `bool IsAutoSave` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 305 |
| `IsBeneficial` | `EffectUIData` | `bool IsBeneficial` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1826 |
| `IsBeneficial` | `GameplayEffectSpec` | `bool IsBeneficial` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 270 |
| `IsBlending` | `CameraBlending` | `bool IsBlending` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 761 |
| `IsBound` | `ItemInstance` | `bool IsBound` | `YamaEngine/Gameplay/InventorySystem.cs` | 346 |
| `IsBound` | `ItemUIData` | `bool IsBound` | `YamaEngine/Gameplay/InventorySystem.cs` | 1808 |
| `IsBroken` | `ItemInstance` | `bool IsBroken` | `YamaEngine/Gameplay/InventorySystem.cs` | 409 |
| `IsCompleted` | `AbilityTask` | `bool IsCompleted` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1576 |
| `IsCompleted` | `ObjectiveUIData` | `bool IsCompleted` | `YamaEngine/Gameplay/QuestSystem.cs` | 1377 |
| `IsCompleted` | `QuestObjectiveProgress` | `bool IsCompleted` | `YamaEngine/Gameplay/QuestSystem.cs` | 155 |
| `IsDescendantOf` | `GameplayTagNode` | `bool IsDescendantOf(GameplayTagNode other)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 148 |
| `IsDestroyed` | `CameraModifier` | `bool IsDestroyed` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 654 |
| `IsDisabled` | `DialogChoice` | `bool IsDisabled` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 102 |
| `IsDispellable` | `EffectUIData` | `bool IsDispellable` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1827 |
| `IsDispellable` | `GameplayEffectSpec` | `bool IsDispellable` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 264 |
| `IsDroppable` | `ItemSpec` | `bool IsDroppable` | `YamaEngine/Gameplay/InventorySystem.cs` | 169 |
| `IsEmpty` | `GameplayTagContainer` | `bool IsEmpty` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 258 |
| `IsEmpty` | `InventorySlot` | `bool IsEmpty` | `YamaEngine/Gameplay/InventorySystem.cs` | 495 |
| `IsEnabled` | `CharacterPart` | `bool IsEnabled` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 123 |
| `IsEquipped` | `ItemUIData` | `bool IsEquipped` | `YamaEngine/Gameplay/InventorySystem.cs` | 1809 |
| `IsExitNode` | `DialogueNode` | `bool IsExitNode` | `YamaEngine/Gameplay/DialogueSystem.cs` | 336 |
| `IsExpired` | `AttributeModifier` | `bool IsExpired` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 118 |
| `IsExpired` | `GameplayEffectInstance` | `bool IsExpired` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 531 |
| `IsExpired` | `QuestInstance` | `bool IsExpired` | `YamaEngine/Gameplay/QuestSystem.cs` | 585 |
| `IsFinished` | `CameraShake` | `bool IsFinished` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 559 |
| `IsGranted` | `AbilityUIData` | `bool IsGranted` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2873 |
| `IsInstant` | `GameplayEffectInstance` | `bool IsInstant` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 526 |
| `IsLeaf` | `GameplayTagNode` | `bool IsLeaf` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 52 |
| `IsLocked` | `InventorySlot` | `bool IsLocked` | `YamaEngine/Gameplay/InventorySystem.cs` | 485 |
| `IsLocked` | `ItemInstance` | `bool IsLocked` | `YamaEngine/Gameplay/InventorySystem.cs` | 352 |
| `IsMain` | `CameraComponent` | `bool IsMain` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 96 |
| `IsMontagePlaying` | `AnimatorAbilityBridge` | `bool IsMontagePlaying(string montageName)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 892 |
| `IsOnCooldown` | `AbilityInstance` | `bool IsOnCooldown(float currentTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 606 |
| `IsOnCooldown` | `CooldownGroupManager` | `bool IsOnCooldown(string groupName, float currentTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2535 |
| `IsOnCooldown` | `GameplayAbility` | `bool IsOnCooldown(AbilitySystemComponent asc)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 759 |
| `IsOptional` | `ObjectiveUIData` | `bool IsOptional` | `YamaEngine/Gameplay/QuestSystem.cs` | 1378 |
| `IsOptional` | `QuestObjective` | `bool IsOptional` | `YamaEngine/Gameplay/QuestSystem.cs` | 137 |
| `IsOptional` | `QuestReward` | `bool IsOptional` | `YamaEngine/Gameplay/QuestSystem.cs` | 252 |
| `IsOrthographic` | `CameraComponent` | `bool IsOrthographic` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 90 |
| `IsPaused` | `DialogEngine` | `bool IsPaused` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 928 |
| `IsPeriodic` | `EffectSpec` | `bool IsPeriodic` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 523 |
| `IsPeriodic` | `GameplayEffectSpec` | `bool IsPeriodic` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 312 |
| `IsPersistent` | `EffectSpec` | `bool IsPersistent` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 520 |
| `IsRegistered` | `AchievementSystem` | `bool IsRegistered(string id)` | `YamaEngine/Gameplay/AchievementSystem.cs` | 73 |
| `IsRegistered` | `GameplayTagManager` | `static bool IsRegistered(string tagName)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 84 |
| `IsRemoved` | `GameplayEffectInstance` | `bool IsRemoved` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 508 |
| `IsRepeatable` | `QuestDefinition` | `bool IsRepeatable` | `YamaEngine/Gameplay/QuestSystem.cs` | 313 |
| `IsRunning` | `DialogEngine` | `bool IsRunning` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 925 |
| `IsSellable` | `ItemSpec` | `bool IsSellable` | `YamaEngine/Gameplay/InventorySystem.cs` | 172 |
| `IsShareable` | `QuestDefinition` | `bool IsShareable` | `YamaEngine/Gameplay/QuestSystem.cs` | 328 |
| `IsStackable` | `ItemSpec` | `bool IsStackable` | `YamaEngine/Gameplay/InventorySystem.cs` | 166 |
| `IsStopped` | `GameplayCueInstance` | `bool IsStopped` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 394 |
| `IsTemporary` | `AttributeModifier` | `bool IsTemporary` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 103 |
| `IsTemporary` | `ModifierSnapshot` | `bool IsTemporary` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1761 |
| `IsTradable` | `ItemSpec` | `bool IsTradable` | `YamaEngine/Gameplay/InventorySystem.cs` | 175 |
| `IsTyping` | `DialogueUIController` | `bool IsTyping` | `YamaEngine/Gameplay/DialogueSystem.cs` | 954 |
| `IsUnique` | `ItemSpec` | `bool IsUnique` | `YamaEngine/Gameplay/InventorySystem.cs` | 178 |
| `IsUniqueEquipped` | `ItemSpec` | `bool IsUniqueEquipped` | `YamaEngine/Gameplay/InventorySystem.cs` | 181 |
| `IsUnlocked` | `AchievementSystem` | `bool IsUnlocked(string id)` | `YamaEngine/Gameplay/AchievementSystem.cs` | 138 |
| `IsValid` | `DialogGraphValidationResult` | `bool IsValid` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 864 |
| `IsValid` | `EffectSpec` | `bool IsValid = true` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 506 |
| `IsValid` | `GameplayEffectSpec` | `bool IsValid` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 309 |
| `IsValid` | `GameplayTag` | `bool IsValid` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 216 |
| `IsVisible` | `AttributeDefinition` | `bool IsVisible` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 433 |
| `IsVisible` | `AttributeUIData` | `bool IsVisible` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1658 |
| `IsVisible` | `DialogueUIController` | `bool IsVisible` | `YamaEngine/Gameplay/DialogueSystem.cs` | 956 |
| `Item` | `GameplayTagCatalog` | `const string Item = "Item"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1284 |
| `Item` | `InventorySlot` | `ItemInstance? Item` | `YamaEngine/Gameplay/InventorySystem.cs` | 479 |
| `ItemAdded` | `Inventory` | `event Action<Inventory, ItemInstance, int>? ItemAdded` | `YamaEngine/Gameplay/InventorySystem.cs` | 571 |
| `ItemID` | `DialogCondition_HasItem` | `string ItemID` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 186 |
| `ItemID` | `DialogConsequence_GiveItem` | `string ItemID` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 458 |
| `ItemID` | `DialogConsequence_RemoveItem` | `string ItemID` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 486 |
| `ItemId` | `ItemSpec` | `int ItemId` | `YamaEngine/Gameplay/InventorySystem.cs` | 148 |
| `ItemId` | `ItemUIData` | `int ItemId` | `YamaEngine/Gameplay/InventorySystem.cs` | 1800 |
| `ItemInstance` | `ItemInstance` | `ItemInstance(ItemSpec spec)` | `YamaEngine/Gameplay/InventorySystem.cs` | 372 |
| `ItemRemoved` | `Inventory` | `event Action<Inventory, ItemInstance, int>? ItemRemoved` | `YamaEngine/Gameplay/InventorySystem.cs` | 572 |
| `ItemSpecs` | `InventorySystem` | `ItemSpecRepository ItemSpecs` | `YamaEngine/Gameplay/InventorySystem.cs` | 1483 |
| `ItemTrade` | `ItemTrade` | `ItemTrade(Inventory from, Inventory to)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1894 |
| `Item_Armor` | `GameplayTagCatalog` | `const string Item_Armor = "Item.Armor"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1286 |
| `Item_Consumable` | `GameplayTagCatalog` | `const string Item_Consumable = "Item.Consumable"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1287 |
| `Item_Material` | `GameplayTagCatalog` | `const string Item_Material = "Item.Material"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1288 |
| `Item_Quest` | `GameplayTagCatalog` | `const string Item_Quest = "Item.Quest"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1289 |
| `Item_Weapon` | `GameplayTagCatalog` | `const string Item_Weapon = "Item.Weapon"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1285 |
| `Key` | `DialogueCondition` | `string Key` | `YamaEngine/Gameplay/DialogueSystem.cs` | 182 |
| `Kind` | `PlayerInputCommand` | `PlayerInputKind Kind` | `YamaEngine/Gameplay/GameplayFramework.cs` | 287 |
| `LastActivationTime` | `AbilityInstance` | `float LastActivationTime` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 582 |
| `LastUpdated` | `AchievementSaveData` | `DateTime LastUpdated` | `YamaEngine/Gameplay/AchievementSystem.cs` | 265 |
| `LastWriteTime` | `SaveSlotInfo` | `DateTime LastWriteTime` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 307 |
| `Level` | `AbilityInstance` | `int Level` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 570 |
| `Level` | `AbilitySpec` | `float Level` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 223 |
| `Level` | `AbilityUIData` | `int Level` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2869 |
| `Level` | `EffectSpec` | `float Level = 1f` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 494 |
| `LevelName` | `SaveMetadata` | `string? LevelName` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 294 |
| `LifecycleState` | `Actor` | `ActorLifecycleState LifecycleState` | `YamaEngine/Gameplay/GameplayFramework.cs` | 40 |
| `LineOfSightOffset` | `TargetingConfig` | `float LineOfSightOffset` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 258 |
| `LinearAttributeFormula` | `LinearAttributeFormula` | `LinearAttributeFormula(string sourceAttr, float a, float b, float c)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 360 |
| `LinearCalculator` | `LinearCalculator` | `LinearCalculator(float coefficient, float baseValue)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1548 |
| `Lines` | `DialogNode` | `string[] Lines` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 46 |
| `LipSyncBoneName` | `DialogueSpeaker` | `string LipSyncBoneName` | `YamaEngine/Gameplay/DialogueSystem.cs` | 232 |
| `LipSyncMaxOpen` | `DialogueSpeaker` | `float LipSyncMaxOpen` | `YamaEngine/Gameplay/DialogueSystem.cs` | 234 |
| `LipstickColor` | `CharacterAppearance` | `Vector3 LipstickColor` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 244 |
| `LipstickIntensity` | `CharacterAppearance` | `float LipstickIntensity` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 246 |
| `ListSlots` | `SaveGameSystem` | `SaveSlotInfo[] ListSlots()` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 44 |
| `ListSlots` | `SaveSystem` | `List<SaveSlot> ListSlots()` | `YamaEngine/Gameplay/SaveSystem.cs` | 1076 |
| `Load` | `AchievementSystem` | `void Load()` | `YamaEngine/Gameplay/AchievementSystem.cs` | 217 |
| `Load` | `CharacterPreset` | `static CharacterPreset Load(string path)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 367 |
| `Load` | `SaveSystem` | `SaveData? Load(string filePath)` | `YamaEngine/Gameplay/SaveSystem.cs` | 973 |
| `LoadAsync` | `SaveSystem` | `Task<SaveData?> LoadAsync(string filePath)` | `YamaEngine/Gameplay/SaveSystem.cs` | 1211 |
| `LoadFromFile` | `DialogGraph` | `static DialogGraph? LoadFromFile(string filePath)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 832 |
| `LoadFromSlot` | `SaveSystem` | `SaveData? LoadFromSlot(int slotIndex)` | `YamaEngine/Gameplay/SaveSystem.cs` | 1045 |
| `LoadFromSlotAsync` | `SaveSystem` | `Task<SaveData?> LoadFromSlotAsync(int slotIndex)` | `YamaEngine/Gameplay/SaveSystem.cs` | 1219 |
| `LoadFromSpecs` | `AbilityConfigLoader` | `int LoadFromSpecs(IEnumerable<AbilitySpec> specs)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2205 |
| `LoadPreset` | `CharacterCustomizer` | `void LoadPreset(string path)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 841 |
| `LoadSpecsFromConfig` | `GameplayAbilitySystem` | `void LoadSpecsFromConfig(IEnumerable<AbilitySpec> specs)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1527 |
| `LoadSpecsFromConfig` | `GameplayEffectSystem` | `void LoadSpecsFromConfig(IEnumerable<GameplayEffectSpec> specs)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1247 |
| `LocalMatrix` | `PartSocket` | `Matrix4x4 LocalMatrix` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 70 |
| `LocalOffset` | `CameraComponent` | `Vector3 LocalOffset` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 99 |
| `LocalPlayerController` | `GameplayWorld` | `PlayerController? LocalPlayerController` | `YamaEngine/Gameplay/GameplayFramework.cs` | 364 |
| `LocalPlayerPawn` | `GameplayWorld` | `Pawn? LocalPlayerPawn` | `YamaEngine/Gameplay/GameplayFramework.cs` | 365 |
| `LocalPosition` | `PartSocket` | `Vector3 LocalPosition` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 63 |
| `LocalRotation` | `PartSocket` | `Quaternion LocalRotation` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 65 |
| `LocalScale` | `PartSocket` | `Vector3 LocalScale` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 67 |
| `LocalVariables` | `DialogueGraph` | `List<DialogueVariable> LocalVariables` | `YamaEngine/Gameplay/DialogueSystem.cs` | 366 |
| `Location` | `CueParameters` | `Vector3 Location` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 97 |
| `Location` | `EffectContext` | `Vector3? Location` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 402 |
| `Location` | `GameplayEventData` | `Vector3? Location` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1612 |
| `LocationOffset` | `GameplayCueSpec` | `Vector3 LocationOffset` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 233 |
| `LodDirty` | `CharacterCustomizationComponent` | `bool LodDirty` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 454 |
| `LodVariants` | `CharacterPartVariant` | `Dictionary<int, string> LodVariants` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 91 |
| `LogicOp` | `DialogCondition_Composite` | `CompositeLogicOperator LogicOp` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 330 |
| `LookAtLag` | `CinematicCamera` | `float LookAtLag` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 423 |
| `LookAtTarget` | `CinematicCamera` | `Vector3? LookAtTarget` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 417 |
| `LookAtUp` | `CinematicCamera` | `Vector3 LookAtUp` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 420 |
| `LookRotation` | `CameraComponent` | `static Quaternion LookRotation(Vector3 forward, Vector3 up)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 206 |
| `Loop` | `CameraRig` | `bool Loop` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 836 |
| `LoopTask` | `LoopTask` | `LoopTask(float interval, Action callback, int maxIterations = -1)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1733 |
| `Magic` | `SaveSerializer` | `const uint Magic = 0x50475953; // 'S','Y','G','P'` | `YamaEngine/Gameplay/SaveSystem.cs` | 272 |
| `Magnitude` | `AttributeModifier` | `float Magnitude` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 94 |
| `Magnitude` | `CueParameters` | `float Magnitude` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 115 |
| `Magnitude` | `EffectModifier` | `ScalableFloat Magnitude` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 378 |
| `Magnitude` | `GameplayEventData` | `float Magnitude` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1608 |
| `Magnitude` | `GameplayModifier` | `float Magnitude` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 137 |
| `Magnitude` | `ModifierSnapshot` | `float Magnitude` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1759 |
| `MakeupEnabled` | `CharacterAppearance` | `bool MakeupEnabled` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 242 |
| `MarkDirty` | `GameplayAttributeFull` | `void MarkDirty()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 732 |
| `MatchHasEnded` | `GameMode` | `bool MatchHasEnded` | `YamaEngine/Gameplay/GameplayFramework.cs` | 314 |
| `Matches` | `GameplayTag` | `bool Matches(GameplayTag other)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 230 |
| `Matches` | `GameplayTagQuery` | `bool Matches(GameplayTagContainerFull container)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1016 |
| `Matches` | `GameplayTagTree` | `bool Matches(string tagA, string tagB)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 523 |
| `MaterialOverride` | `CharacterPart` | `Dictionary<string, Vector4> MaterialOverride` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 121 |
| `MaterialOverride` | `CharacterPartVariant` | `Dictionary<string, Vector4> MaterialOverride` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 93 |
| `MaterialParameters` | `CharacterConfig` | `Dictionary<string, Vector4> MaterialParameters` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 409 |
| `Max` | `CharacterMorph` | `float Max` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 197 |
| `MaxAttribute` | `AttributeDefinition` | `string? MaxAttribute` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 412 |
| `MaxAttributeValues` | `TargetingConfig` | `Dictionary<string, float> MaxAttributeValues` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 273 |
| `MaxConcurrentPlays` | `GameplayCueSpec` | `int MaxConcurrentPlays` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 245 |
| `MaxDistance` | `TargetingConfig` | `float MaxDistance` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 249 |
| `MaxDurability` | `ItemSpec` | `int MaxDurability` | `YamaEngine/Gameplay/InventorySystem.cs` | 220 |
| `MaxDurability` | `ItemUIData` | `int MaxDurability` | `YamaEngine/Gameplay/InventorySystem.cs` | 1812 |
| `MaxLevel` | `QuestDefinition` | `int MaxLevel` | `YamaEngine/Gameplay/QuestSystem.cs` | 280 |
| `MaxPlayDistance` | `GameplayCueSpec` | `float MaxPlayDistance` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 239 |
| `MaxProgress` | `AchievementDef` | `double MaxProgress` | `YamaEngine/Gameplay/AchievementSystem.cs` | 250 |
| `MaxStack` | `ItemSpec` | `int MaxStack` | `YamaEngine/Gameplay/InventorySystem.cs` | 163 |
| `MaxStacks` | `GameplayEffect` | `int MaxStacks = 1` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 454 |
| `MaxStacks` | `GameplayEffectSpec` | `int MaxStacks` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 228 |
| `MaxTargets` | `TargetingConfig` | `int MaxTargets` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 243 |
| `MaxValue` | `AttributeDefinition` | `float MaxValue` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 406 |
| `MeleeAttackAbility` | `MeleeAttackAbility` | `MeleeAttackAbility()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1729 |
| `Merge` | `CharacterMeshMerger` | `static EditableMesh Merge(List<EditableMesh> meshes, List<Matrix4x4> transforms)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 1019 |
| `MergeCharacter` | `CharacterMeshMerger` | `static EditableMesh MergeCharacter(CharacterConfig cfg)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 1072 |
| `MeshGuid` | `CharacterPartVariant` | `Guid MeshGuid` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 87 |
| `MeshPath` | `CharacterPartVariant` | `string MeshPath` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 89 |
| `Meta` | `DialogGraph` | `Dictionary<string, object> Meta` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 681 |
| `Metadata` | `AbilitySpec` | `Dictionary<string, string> Metadata` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 212 |
| `Metadata` | `AttributeDefinition` | `Dictionary<string, string> Metadata` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 436 |
| `Metadata` | `AttributeModifier` | `Dictionary<string, string> Metadata` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 115 |
| `Metadata` | `EffectPreset` | `Dictionary<string, string> Metadata` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1757 |
| `Metadata` | `GameplayCueSpec` | `Dictionary<string, string> Metadata` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 264 |
| `Metadata` | `GameplayEffectSpec` | `Dictionary<string, string> Metadata` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 292 |
| `Metadata` | `GameplayModifier` | `Dictionary<string, string> Metadata` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 152 |
| `Metadata` | `GameplayTagNode` | `Dictionary<string, string> Metadata` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 55 |
| `Metadata` | `ItemSpec` | `Dictionary<string, string> Metadata` | `YamaEngine/Gameplay/InventorySystem.cs` | 232 |
| `Metadata` | `QuestDefinition` | `Dictionary<string, string> Metadata` | `YamaEngine/Gameplay/QuestSystem.cs` | 340 |
| `Metadata` | `SaveFile` | `SaveMetadata? Metadata` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 333 |
| `Migrate` | `VersionMigration` | `SaveData Migrate(SaveData data, SaveLoadContext context)` | `YamaEngine/Gameplay/SaveSystem.cs` | 243 |
| `Migration` | `SaveSystem` | `VersionMigration Migration` | `YamaEngine/Gameplay/SaveSystem.cs` | 724 |
| `Min` | `CharacterMorph` | `float Min` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 195 |
| `MinArmLength` | `SpringArmComponent` | `float MinArmLength` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 254 |
| `MinAttributeValues` | `TargetingConfig` | `Dictionary<string, float> MinAttributeValues` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 270 |
| `MinDistance` | `TargetingConfig` | `float MinDistance` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 246 |
| `MinLevel` | `QuestDefinition` | `int MinLevel` | `YamaEngine/Gameplay/QuestSystem.cs` | 277 |
| `MinValue` | `AttributeDefinition` | `float MinValue` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 403 |
| `Mode` | `CameraBlendState` | `CameraBlendMode Mode` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 718 |
| `ModelPath` | `ItemSpec` | `string ModelPath` | `YamaEngine/Gameplay/InventorySystem.cs` | 214 |
| `ModifierCount` | `GameplayAttributeFull` | `int ModifierCount` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 546 |
| `ModifierId` | `AttributeModifier` | `long ModifierId` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 88 |
| `ModifierName` | `CooldownReductionModifier` | `string ModifierName` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2727 |
| `ModifierName` | `DamageBoostModifier` | `string ModifierName` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2766 |
| `ModifierName` | `RangeExpansionModifier` | `string ModifierName` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2746 |
| `ModifierSources` | `AttributeUIData` | `List<string> ModifierSources` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1659 |
| `Modifiers` | `AttributeCalculationContext` | `List<AttributeModifier> Modifiers` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 235 |
| `Modifiers` | `AttributeSetSnapshot` | `List<ModifierSnapshot> Modifiers` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1749 |
| `Modifiers` | `GameplayEffectSpec` | `List<GameplayModifier> Modifiers` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 231 |
| `ModifyAttribute` | `GameplayAttributeSet` | `bool ModifyAttribute(string name, float delta)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1282 |
| `ModifyAttribute` | `GameplayAttributeSetFull` | `bool ModifyAttribute(string name, float delta)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 986 |
| `ModifyBaseValue` | `GameplayAttributeFull` | `void ModifyBaseValue(float delta)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 632 |
| `ModifyCurrentValue` | `GameplayAttributeFull` | `void ModifyCurrentValue(float delta)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 643 |
| `ModifySpec` | `CooldownReductionModifier` | `void ModifySpec(AbilitySpec spec)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2735 |
| `ModifySpec` | `DamageBoostModifier` | `void ModifySpec(AbilitySpec spec)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2774 |
| `ModifySpec` | `RangeExpansionModifier` | `void ModifySpec(AbilitySpec spec)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2754 |
| `Moment` | `CueEvent` | `CueTriggerMoment Moment` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1059 |
| `MontageName` | `MeleeAttackAbility` | `string MontageName = "Attack"` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1727 |
| `MorphWeights` | `CharacterPreset` | `Dictionary<string, float> MorphWeights` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 330 |
| `Morphs` | `CharacterConfig` | `List<CharacterMorph> Morphs` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 399 |
| `MorphsDirty` | `CharacterCustomizationComponent` | `bool MorphsDirty` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 448 |
| `MostUsedTags` | `TagStatistics` | `List<string> MostUsedTags` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1652 |
| `MoveItem` | `Inventory` | `ItemOperationResult MoveItem(int fromSlot, int toSlot)` | `YamaEngine/Gameplay/InventorySystem.cs` | 827 |
| `MoveSpeed` | `Pawn` | `float MoveSpeed` | `YamaEngine/Gameplay/GameplayFramework.cs` | 192 |
| `MoveToTargetTask` | `MoveToTargetTask` | `MoveToTargetTask(Vector3 destination, float speed, float acceptance = 0.1f)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 692 |
| `NPCID` | `DialogGraph` | `string NPCID` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 675 |
| `Name` | `AbilitySpec` | `string Name` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 125 |
| `Name` | `AbilitySystemUpdateSystem` | `string Name` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1550 |
| `Name` | `AbilityUIData` | `string Name` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2866 |
| `Name` | `Actor` | `string Name` | `YamaEngine/Gameplay/GameplayFramework.cs` | 33 |
| `Name` | `ActorComponent` | `string Name` | `YamaEngine/Gameplay/GameplayFramework.cs` | 141 |
| `Name` | `AttributeDefinition` | `string Name` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 385 |
| `Name` | `AttributeUIData` | `string Name` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1648 |
| `Name` | `BlendShape` | `string Name` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 146 |
| `Name` | `CharacterConfig` | `string Name` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 387 |
| `Name` | `CharacterCustomizationSystem` | `string Name` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 467 |
| `Name` | `CharacterMorph` | `string Name` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 187 |
| `Name` | `CharacterPart` | `string Name` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 111 |
| `Name` | `CharacterPartVariant` | `string Name` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 85 |
| `Name` | `CharacterPreset` | `string Name` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 314 |
| `Name` | `CinematicCameraSystem` | `string Name` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 932 |
| `Name` | `ComboDefinition` | `string Name` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2357 |
| `Name` | `DialogueGraph` | `string Name` | `YamaEngine/Gameplay/DialogueSystem.cs` | 353 |
| `Name` | `DialogueUpdateSystem` | `string Name` | `YamaEngine/Gameplay/DialogueSystem.cs` | 1163 |
| `Name` | `DialogueVariable` | `string Name` | `YamaEngine/Gameplay/DialogueSystem.cs` | 110 |
| `Name` | `EffectPreset` | `string Name` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1755 |
| `Name` | `EffectUIData` | `string Name` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1820 |
| `Name` | `EntitySnapshot` | `string Name = string.Empty` | `YamaEngine/Gameplay/SaveSystem.cs` | 130 |
| `Name` | `GameMode` | `string Name` | `YamaEngine/Gameplay/GameplayFramework.cs` | 305 |
| `Name` | `GameplayAbility` | `string Name = "Ability"` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 731 |
| `Name` | `GameplayCueSpec` | `string Name` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 197 |
| `Name` | `GameplayEffect` | `string Name = "Effect"` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 440 |
| `Name` | `GameplayEffectSpec` | `string Name` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 204 |
| `Name` | `GameplayTag` | `string Name` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 205 |
| `Name` | `GameplayTagNode` | `string Name` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 25 |
| `Name` | `Inventory` | `string Name` | `YamaEngine/Gameplay/InventorySystem.cs` | 543 |
| `Name` | `InventoryUIData` | `string Name` | `YamaEngine/Gameplay/InventorySystem.cs` | 1824 |
| `Name` | `ItemInstance` | `string Name` | `YamaEngine/Gameplay/InventorySystem.cs` | 337 |
| `Name` | `ItemSpec` | `string Name` | `YamaEngine/Gameplay/InventorySystem.cs` | 151 |
| `Name` | `ItemUIData` | `string Name` | `YamaEngine/Gameplay/InventorySystem.cs` | 1802 |
| `Name` | `PartSocket` | `string Name` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 59 |
| `Name` | `QuestChain` | `string Name` | `YamaEngine/Gameplay/QuestSystem.cs` | 1514 |
| `Name` | `QuestDefinition` | `string Name` | `YamaEngine/Gameplay/QuestSystem.cs` | 268 |
| `Name` | `QuestUIData` | `string Name` | `YamaEngine/Gameplay/QuestSystem.cs` | 1355 |
| `Name` | `SaveSlot` | `string Name = string.Empty` | `YamaEngine/Gameplay/SaveSystem.cs` | 86 |
| `Name` | `TargetingConfig` | `string Name` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 216 |
| `NearClip` | `CameraComponent` | `float NearClip` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 84 |
| `NeedsConfirmation` | `GameplayAbility` | `bool NeedsConfirmation` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 741 |
| `NeedsRepair` | `ItemInstance` | `bool NeedsRepair` | `YamaEngine/Gameplay/InventorySystem.cs` | 404 |
| `NetSyncMode` | `AbilitySpec` | `AbilityNetSyncMode NetSyncMode` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 131 |
| `NetworkBridge` | `AbilitySystemComponent` | `IAbilitySystemNetworkBridge? NetworkBridge` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 948 |
| `NewValue` | `AttributeChangeInfo` | `float NewValue` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 187 |
| `NextNodeID` | `DialogNode` | `string NextNodeID` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 61 |
| `NextNodeId` | `ComboNode` | `int NextNodeId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2348 |
| `NextNodeIds` | `DialogueNode` | `List<string> NextNodeIds` | `YamaEngine/Gameplay/DialogueSystem.cs` | 311 |
| `NextPeriodTime` | `EffectSpec` | `float NextPeriodTime` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 502 |
| `NextPeriodTime` | `GameplayEffectSpec` | `float NextPeriodTime` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 306 |
| `NextQuestIds` | `QuestDefinition` | `List<int> NextQuestIds` | `YamaEngine/Gameplay/QuestSystem.cs` | 331 |
| `Node` | `GameplayTag` | `readonly GameplayTagNode? Node` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 187 |
| `NodeId` | `DialogueHistoryEntry` | `string NodeId` | `YamaEngine/Gameplay/DialogueSystem.cs` | 430 |
| `Nodes` | `ComboDefinition` | `List<ComboNode> Nodes` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2358 |
| `Nodes` | `DialogGraph` | `Dictionary<string, DialogNode> Nodes` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 663 |
| `Nodes` | `DialogueGraph` | `Dictionary<string, DialogueNode> Nodes` | `YamaEngine/Gameplay/DialogueSystem.cs` | 356 |
| `NoiseCameraShake` | `NoiseCameraShake` | `NoiseCameraShake()` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 585 |
| `None` | `GameplayTag` | `static readonly GameplayTag None = default` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 190 |
| `NoneOf` | `GameplayTagQueryBuilder` | `GameplayTagQueryBuilder NoneOf(params string[] tags)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1084 |
| `NoneOfTags` | `GameplayTagQuery` | `List<string> NoneOfTags` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1011 |
| `NotifyCameraShake` | `GameplayCueNotifier` | `static void NotifyCameraShake(float intensity)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1471 |
| `NotifyCast` | `GameplayCueNotifier` | `static void NotifyCast(Vector3 location, Vector3 direction)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1455 |
| `NotifyDamage` | `GameplayCueNotifier` | `static void NotifyDamage(Vector3 location, float damage, bool isCrit = false)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1401 |
| `NotifyHeal` | `GameplayCueNotifier` | `static void NotifyHeal(Vector3 location, float heal)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1420 |
| `NotifyHit` | `GameplayCueNotifier` | `static void NotifyHit(Vector3 location, Vector3 direction)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1438 |
| `NotifyInput` | `WaitForInputTask` | `void NotifyInput(AbilityInputId inputId)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1703 |
| `NotifyObjectiveProgress` | `QuestSystem` | `void NotifyObjectiveProgress(long playerId, QuestObjectiveType type, int targetId, int count)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1097 |
| `NotifyReleased` | `WaitInputReleaseTask` | `void NotifyReleased()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 625 |
| `Objective` | `QuestObjectiveProgress` | `QuestObjective Objective` | `YamaEngine/Gameplay/QuestSystem.cs` | 149 |
| `ObjectiveId` | `QuestObjective` | `int ObjectiveId` | `YamaEngine/Gameplay/QuestSystem.cs` | 113 |
| `ObjectiveProgressChanged` | `PlayerQuestLog` | `event Action<PlayerQuestLog, QuestInstance, QuestObjectiveType, int, int>? ObjectiveProgressChanged` | `YamaEngine/Gameplay/QuestSystem.cs` | 643 |
| `Objectives` | `QuestDefinition` | `List<QuestObjective> Objectives` | `YamaEngine/Gameplay/QuestSystem.cs` | 295 |
| `Objectives` | `QuestUIData` | `List<ObjectiveUIData> Objectives` | `YamaEngine/Gameplay/QuestSystem.cs` | 1360 |
| `ObserverPosition` | `GameplayCueManager` | `Vector3 ObserverPosition` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 668 |
| `Offset` | `FixedOffsetModifier` | `Vector3 Offset = Vector3.Zero` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 667 |
| `Offset` | `TargetingConfig` | `Vector3 Offset` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 282 |
| `OldValue` | `AttributeChangeInfo` | `float OldValue` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 185 |
| `OnAbilityActivated` | `AbilitySystemComponent` | `event Action<GameplayAbility>? OnAbilityActivated` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 960 |
| `OnAbilityActivated` | `CueEventHandler` | `void OnAbilityActivated(GameplayAbilityComponent component, AbilityInstance instance, AbilityActivationResult result)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1135 |
| `OnAbilityEnded` | `AbilitySystemComponent` | `event Action<GameplayAbility>? OnAbilityEnded` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 962 |
| `OnAchievementUnlocked` | `AchievementSystem` | `event Action<AchievementDef>? OnAchievementUnlocked` | `YamaEngine/Gameplay/AchievementSystem.cs` | 20 |
| `OnActionTriggered` | `DialogueSystem` | `event Action<string>? OnActionTriggered` | `YamaEngine/Gameplay/DialogueSystem.cs` | 551 |
| `OnActivate` | `AbilityTask` | `abstract void OnActivate()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1597 |
| `OnActivate` | `LoopTask` | `override void OnActivate()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1740 |
| `OnActivate` | `MoveToTargetTask` | `override void OnActivate()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 699 |
| `OnActivate` | `PlayMontageTask` | `override void OnActivate()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 660 |
| `OnActivate` | `WaitForInputTask` | `override void OnActivate()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1711 |
| `OnActivate` | `WaitInputReleaseTask` | `override void OnActivate()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 631 |
| `OnActivate` | `WaitTargetDataTask` | `override void OnActivate()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 597 |
| `OnActivate` | `WaitTask` | `override void OnActivate()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1678 |
| `OnActivateAbility` | `GameplayAbility` | `abstract void OnActivateAbility(AbilitySystemComponent asc, EffectContext context)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 802 |
| `OnActivateAbility` | `MeleeAttackAbility` | `override void OnActivateAbility(AbilitySystemComponent asc, EffectContext context)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1737 |
| `OnActivated` | `AbilityInstance` | `event Action<AbilityInstance, AbilityActivationResult>? OnActivated` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 591 |
| `OnApplyCueIds` | `GameplayEffectSpec` | `List<int> OnApplyCueIds` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 255 |
| `OnAttributeChanged` | `AbilitySystemComponent` | `event Action<AttributeChangeInfo>? OnAttributeChanged` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 952 |
| `OnAttributeChanged` | `AttributeSet` | `event Action<AttributeChangeInfo>? OnAttributeChanged` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 203 |
| `OnBeginPlay` | `Actor` | `virtual void OnBeginPlay()` | `YamaEngine/Gameplay/GameplayFramework.cs` | 130 |
| `OnBeginPlay` | `ActorComponent` | `virtual void OnBeginPlay()` | `YamaEngine/Gameplay/GameplayFramework.cs` | 162 |
| `OnCancel` | `AbilityTask` | `virtual void OnCancel()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1662 |
| `OnCancel` | `PlayMontageTask` | `override void OnCancel()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 676 |
| `OnCancelAbility` | `GameplayAbility` | `virtual void OnCancelAbility(AbilitySystemComponent asc)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 812 |
| `OnChoiceMade` | `DialogEngine` | `event Action<DialogChoice, int>? OnChoiceMade` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 947 |
| `OnChoiceSelected` | `DialogueSystem` | `Action<int>? OnChoiceSelected` | `YamaEngine/Gameplay/DialogueSystem.cs` | 547 |
| `OnChoicesReady` | `DialogEngine` | `event Action<DialogChoice[]>? OnChoicesReady` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 944 |
| `OnCompleted` | `AbilityTask` | `event Action<AbilityTask>? OnCompleted` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1582 |
| `OnDamaged` | `GameplayAbilityComponent` | `void OnDamaged()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1153 |
| `OnDialogEnd` | `DialogEngine` | `event Action? OnDialogEnd` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 950 |
| `OnDialogStart` | `DialogEngine` | `event Action<DialogGraph>? OnDialogStart` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 935 |
| `OnDialogueEnd` | `DialogueSystem` | `event Action? OnDialogueEnd` | `YamaEngine/Gameplay/DialogueSystem.cs` | 549 |
| `OnDialogueStart` | `DialogueSystem` | `event Action<string>? OnDialogueStart` | `YamaEngine/Gameplay/DialogueSystem.cs` | 543 |
| `OnDungeonCompleted` | `QuestEventBridge` | `void OnDungeonCompleted(long playerId, int dungeonId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1490 |
| `OnEffectApplied` | `CueEventHandler` | `void OnEffectApplied(GameplayEffectContainerFull container, GameplayEffectInstance instance)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1085 |
| `OnEffectPeriodTriggered` | `CueEventHandler` | `void OnEffectPeriodTriggered(GameplayEffectContainerFull container, GameplayEffectInstance instance)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1118 |
| `OnEffectRemoved` | `CueEventHandler` | `void OnEffectRemoved(GameplayEffectContainerFull container, GameplayEffectInstance instance, EffectRemoveReason reason)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1102 |
| `OnEffectRemoved` | `GameplayEffectManager` | `event Action<GameplayEffectSpec, bool>? OnEffectApplied, OnEffectRemoved` | `YamaEngine/Gameplay/AbilitySystem.cs` | 18 |
| `OnEndPlay` | `Actor` | `virtual void OnEndPlay()` | `YamaEngine/Gameplay/GameplayFramework.cs` | 132 |
| `OnEndPlay` | `ActorComponent` | `virtual void OnEndPlay()` | `YamaEngine/Gameplay/GameplayFramework.cs` | 164 |
| `OnEnded` | `AbilityInstance` | `event Action<AbilityInstance, AbilityCancelReason>? OnEnded` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 592 |
| `OnError` | `SaveSystem` | `event Action<string, Exception>? OnError` | `YamaEngine/Gameplay/SaveSystem.cs` | 746 |
| `OnEventBroadcast` | `DialogueSystem` | `event Action<string>? OnEventBroadcast` | `YamaEngine/Gameplay/DialogueSystem.cs` | 553 |
| `OnGameplayEffectApplied` | `AbilitySystemComponent` | `event Action<ActiveEffect>? OnGameplayEffectApplied` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 954 |
| `OnGameplayEffectRemoved` | `AbilitySystemComponent` | `event Action<ActiveEffect>? OnGameplayEffectRemoved` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 956 |
| `OnItemCollected` | `QuestEventBridge` | `void OnItemCollected(long playerId, int itemId, int count = 1)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1458 |
| `OnItemUsed` | `QuestEventBridge` | `void OnItemUsed(long playerId, int itemId, int count = 1)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1482 |
| `OnLoadComplete` | `SaveGameSystem` | `event Action<string, bool>? OnLoadComplete` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 23 |
| `OnLoadCompleted` | `SaveSystem` | `event Action<string>? OnLoadCompleted` | `YamaEngine/Gameplay/SaveSystem.cs` | 743 |
| `OnMonsterKilled` | `QuestEventBridge` | `void OnMonsterKilled(long playerId, int monsterId, int count = 1)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1450 |
| `OnMove` | `GameplayAbilityComponent` | `void OnMove()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1172 |
| `OnNPCInteraction` | `QuestEventBridge` | `void OnNPCInteraction(long playerId, int npcId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1466 |
| `OnNodeEnter` | `DialogEngine` | `event Action<DialogNode>? OnNodeEnter` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 938 |
| `OnNodeEnter` | `DialogueSystem` | `event Action<DialogueNode>? OnNodeEnter` | `YamaEngine/Gameplay/DialogueSystem.cs` | 545 |
| `OnOwnerDeath` | `GameplayAbilityComponent` | `void OnOwnerDeath()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1145 |
| `OnPVPVictory` | `QuestEventBridge` | `void OnPVPVictory(long playerId, int count = 1)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1498 |
| `OnPeriodCueIds` | `GameplayEffectSpec` | `List<int> OnPeriodCueIds` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 261 |
| `OnPossess` | `Controller` | `virtual void OnPossess(Pawn pawn)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 244 |
| `OnProgressChanged` | `AchievementSystem` | `event Action<AchievementDef, double>? OnProgressChanged` | `YamaEngine/Gameplay/AchievementSystem.cs` | 23 |
| `OnReachLocation` | `QuestEventBridge` | `void OnReachLocation(long playerId, int locationId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1474 |
| `OnRemoveCueIds` | `GameplayEffectSpec` | `List<int> OnRemoveCueIds` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 258 |
| `OnSaveComplete` | `SaveGameSystem` | `event Action<string, bool>? OnSaveComplete` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 20 |
| `OnSaveCompleted` | `SaveSystem` | `event Action<string>? OnSaveCompleted` | `YamaEngine/Gameplay/SaveSystem.cs` | 740 |
| `OnShowPortrait` | `DialogueUIController` | `Action<string, Vector4>? OnShowPortrait` | `YamaEngine/Gameplay/DialogueSystem.cs` | 962 |
| `OnTagChanged` | `AbilitySystemComponent` | `event Action<GameplayTag, bool>? OnTagChanged` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 958 |
| `OnTick` | `AbilityInstance` | `event Action<AbilityInstance>? OnTick` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 593 |
| `OnTick` | `AbilitySystemActorComponent` | `override void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1584 |
| `OnTick` | `AbilityTask` | `virtual void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1611 |
| `OnTick` | `Actor` | `virtual void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 131 |
| `OnTick` | `ActorComponent` | `virtual void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 163 |
| `OnTick` | `CameraComponent` | `override void OnTick(float deltaTime)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 203 |
| `OnTick` | `LoopTask` | `override void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1742 |
| `OnTick` | `Pawn` | `override void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 208 |
| `OnTick` | `SceneObjectComponent` | `override void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 182 |
| `OnTick` | `SpringArmComponent` | `override void OnTick(float deltaTime)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 273 |
| `OnTick` | `WaitForInputTask` | `override void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1713 |
| `OnTick` | `WaitTask` | `override void OnTick(float deltaTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1680 |
| `OnUnPossess` | `Controller` | `virtual void OnUnPossess(Pawn pawn)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 245 |
| `Op` | `AttributeModifier` | `AttributeModifierOp Op` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 91 |
| `Op` | `EffectModifier` | `EAttributeModifierOp Op` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 376 |
| `Op` | `ModifierSnapshot` | `AttributeModifierOp Op` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1758 |
| `Operator` | `DialogCondition_StatCheck` | `string Operator` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 286 |
| `Operator` | `DialogueCondition` | `string Operator` | `YamaEngine/Gameplay/DialogueSystem.cs` | 184 |
| `Operator` | `GameplayModifier` | `EffectOperator Operator` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 134 |
| `OptionalPayload` | `EffectContext` | `object? OptionalPayload` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 400 |
| `OptionalPayload` | `GameplayEventData` | `object? OptionalPayload` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1610 |
| `OptionalRewards` | `QuestDefinition` | `List<QuestReward> OptionalRewards` | `YamaEngine/Gameplay/QuestSystem.cs` | 301 |
| `OrCondition` | `OrCondition` | `OrCondition(params IEffectCondition[] conditions)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1728 |
| `Origin` | `TargetingResult` | `Vector3 Origin` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 156 |
| `OrthographicSize` | `CameraComponent` | `float OrthographicSize` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 93 |
| `OverallProgress` | `QuestUIData` | `float OverallProgress` | `YamaEngine/Gameplay/QuestSystem.cs` | 1359 |
| `Owner` | `ActorComponent` | `Actor? Owner` | `YamaEngine/Gameplay/GameplayFramework.cs` | 143 |
| `Owner` | `AttributeSet` | `AbilitySystemComponent? Owner` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 206 |
| `OwnerASC` | `AbilityTask` | `YamaEngine.Gameplay.AbilitySystemComponent? OwnerASC` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1573 |
| `OwnerAbility` | `AbilityTask` | `AbilityInstance? OwnerAbility` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1567 |
| `OwnerActor` | `GameplayAbilityComponent` | `object? OwnerActor` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 707 |
| `OwnerComponent` | `AbilityInstance` | `GameplayAbilityComponent? OwnerComponent` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 567 |
| `OwnerComponent` | `EquipmentManager` | `GameplayAbilityComponent? OwnerComponent` | `YamaEngine/Gameplay/InventorySystem.cs` | 1193 |
| `OwnerComponent` | `GameplayAttributeSetFull` | `GameplayAbilityComponent? OwnerComponent` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 869 |
| `OwnerComponent` | `GameplayEffectContainerFull` | `GameplayAbilityComponent? OwnerComponent` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 598 |
| `OwnerPlayerId` | `Inventory` | `long OwnerPlayerId` | `YamaEngine/Gameplay/InventorySystem.cs` | 564 |
| `OwnerSet` | `GameplayAttributeFull` | `GameplayAttributeSetFull? OwnerSet` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 531 |
| `Parameters` | `AbilityActivationContext` | `Dictionary<string, object?> Parameters` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1984 |
| `Parameters` | `CueEvent` | `CueParameters Parameters` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1060 |
| `Parameters` | `GameplayCueInstance` | `CueParameters Parameters` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 382 |
| `Parent` | `GameplayTagNode` | `GameplayTagNode? Parent` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 37 |
| `Parse` | `GameplayEventPresets` | `static readonly GameplayTag OnHit = GameplayTag.Parse("GameplayEvent.OnHit")` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1667 |
| `Parse` | `GameplayEventPresets` | `static readonly GameplayTag OnKill = GameplayTag.Parse("GameplayEvent.OnKill")` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1669 |
| `Parse` | `GameplayEventPresets` | `static readonly GameplayTag OnDamaged = GameplayTag.Parse("GameplayEvent.OnDamaged")` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1671 |
| `Parse` | `GameplayEventPresets` | `static readonly GameplayTag OnHealed = GameplayTag.Parse("GameplayEvent.OnHealed")` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1673 |
| `Parse` | `GameplayEventPresets` | `static readonly GameplayTag OnStunned = GameplayTag.Parse("GameplayEvent.OnStunned")` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1675 |
| `Parse` | `GameplayEventPresets` | `static readonly GameplayTag OnDeath = GameplayTag.Parse("GameplayEvent.OnDeath")` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1677 |
| `Parse` | `GameplayEventPresets` | `static readonly GameplayTag OnSpawn = GameplayTag.Parse("GameplayEvent.OnSpawn")` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1679 |
| `Parse` | `GameplayTag` | `static GameplayTag Parse(string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 223 |
| `ParseQuaternion` | `SaveSerializer` | `static Quaternion ParseQuaternion(string s)` | `YamaEngine/Gameplay/SaveSystem.cs` | 580 |
| `ParseVector2` | `SaveSerializer` | `static Vector2 ParseVector2(string s)` | `YamaEngine/Gameplay/SaveSystem.cs` | 606 |
| `ParseVector3` | `SaveSerializer` | `static Vector3 ParseVector3(string s)` | `YamaEngine/Gameplay/SaveSystem.cs` | 568 |
| `ParseVector4` | `SaveSerializer` | `static Vector4 ParseVector4(string s)` | `YamaEngine/Gameplay/SaveSystem.cs` | 593 |
| `PartAssignments` | `CharacterPreset` | `Dictionary<CharacterPartSlot, Guid> PartAssignments` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 328 |
| `Participants` | `DialogueSystem` | `IReadOnlyList<DialogueSpeaker> Participants` | `YamaEngine/Gameplay/DialogueSystem.cs` | 539 |
| `Parts` | `CharacterConfig` | `Dictionary<CharacterPartSlot, CharacterPart> Parts` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 397 |
| `PartsDirty` | `CharacterCustomizationComponent` | `bool PartsDirty` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 445 |
| `Pause` | `DialogEngine` | `void Pause()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 1085 |
| `Payload` | `AbilityEvent` | `Dictionary<string, object?> Payload` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1848 |
| `PendingCount` | `AbilityPredictionManager` | `int PendingCount` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2696 |
| `PendingMovementInput` | `Pawn` | `Vector3 PendingMovementInput` | `YamaEngine/Gameplay/GameplayFramework.cs` | 191 |
| `PercentCalculator` | `PercentCalculator` | `PercentCalculator(string baseAttributeName, float percent)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1568 |
| `Percentage` | `AttributeUIData` | `float Percentage` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1653 |
| `Period` | `GameplayEffect` | `float Period = 0f` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 446 |
| `Period` | `GameplayEffectSpec` | `float Period` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 280 |
| `PeriodCount` | `GameplayEffectSpec` | `int PeriodCount` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 222 |
| `PeriodInterval` | `GameplayEffectSpec` | `float PeriodInterval` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 219 |
| `PeriodTimer` | `GameplayEffectInstance` | `float PeriodTimer` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 490 |
| `PeriodTriggeredCount` | `GameplayEffectInstance` | `int PeriodTriggeredCount` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 493 |
| `PeriodType` | `GameplayEffectSpec` | `EffectPeriodType PeriodType` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 216 |
| `PhysicsWorld` | `SpringArmComponent` | `PhysicsWorld? PhysicsWorld` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 257 |
| `Pitch` | `GameplayCueSpec` | `float Pitch` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 224 |
| `PlayCountBySpec` | `CueStatistics` | `Dictionary<int, int> PlayCountBySpec` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1496 |
| `PlayCue` | `GameplayCueManager` | `GameplayCueInstance? PlayCue(int cueId, CueParameters? parameters = null)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 709 |
| `PlayCueByName` | `GameplayCueManager` | `GameplayCueInstance? PlayCueByName(string name, CueParameters? parameters = null)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 720 |
| `PlayDuration` | `SaveSlot` | `float PlayDuration` | `YamaEngine/Gameplay/SaveSystem.cs` | 95 |
| `PlayMode` | `GameplayCueSpec` | `CuePlayMode PlayMode` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 209 |
| `PlayMontage` | `AnimatorAbilityBridge` | `float PlayMontage(string montageName, float rate = 1f, float blendIn = 0.2f)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 875 |
| `PlayMontageTask` | `PlayMontageTask` | `PlayMontageTask(string montageName, float playRate = 1f, float blendIn = 0.2f)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 653 |
| `PlayShake` | `CinematicCameraSystem` | `void PlayShake(CinematicCamera camera, CameraShake shake)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 944 |
| `PlayTime` | `SaveMetadata` | `TimeSpan PlayTime` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 292 |
| `PlayerClass` | `PlayerQuestLog` | `string PlayerClass` | `YamaEngine/Gameplay/QuestSystem.cs` | 626 |
| `PlayerId` | `PlayerQuestLog` | `long PlayerId` | `YamaEngine/Gameplay/QuestSystem.cs` | 620 |
| `PlayerId` | `QuestInstance` | `long PlayerId` | `YamaEngine/Gameplay/QuestSystem.cs` | 447 |
| `PlayerInputCommand` | `PlayerInputCommand` | `PlayerInputCommand(PlayerInputKind kind, float scale = 1f, string customName = "")` | `YamaEngine/Gameplay/GameplayFramework.cs` | 291 |
| `PlayerLevel` | `PlayerQuestLog` | `int PlayerLevel` | `YamaEngine/Gameplay/QuestSystem.cs` | 623 |
| `PlayerLevel` | `SaveMetadata` | `int PlayerLevel` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 295 |
| `PlayerQuestLog` | `PlayerQuestLog` | `PlayerQuestLog(long playerId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 645 |
| `PlayerScore` | `GameMode` | `int PlayerScore` | `YamaEngine/Gameplay/GameplayFramework.cs` | 311 |
| `PortraitTexture` | `DialogueSpeaker` | `string PortraitTexture` | `YamaEngine/Gameplay/DialogueSystem.cs` | 220 |
| `PortraitTint` | `DialogueSpeaker` | `Vector4 PortraitTint = Vector4.One` | `YamaEngine/Gameplay/DialogueSystem.cs` | 222 |
| `Position` | `Actor` | `Vector3 Position` | `YamaEngine/Gameplay/GameplayFramework.cs` | 35 |
| `Position` | `EntitySnapshot` | `Vector3 Position = Vector3.Zero` | `YamaEngine/Gameplay/SaveSystem.cs` | 133 |
| `Position` | `TestTarget` | `Vector3 Position` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1489 |
| `PositionAmplitude` | `CameraShake` | `Vector3 PositionAmplitude = Vector3.One * 0.1f` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 541 |
| `PositionLag` | `SpringArmComponent` | `float PositionLag` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 242 |
| `Possess` | `Controller` | `void Possess(Pawn pawn)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 226 |
| `PossessedPawn` | `Controller` | `Pawn? PossessedPawn` | `YamaEngine/Gameplay/GameplayFramework.cs` | 224 |
| `PredictedResult` | `AbilityPredictionData` | `AbilityActivationResult PredictedResult` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2608 |
| `PredictionId` | `AbilityPredictionData` | `long PredictionId` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2604 |
| `PredictionTime` | `AbilityPredictionData` | `float PredictionTime` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2607 |
| `PreferredTags` | `TargetingConfig` | `List<string> PreferredTags` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 267 |
| `PrerequisiteQuestIds` | `QuestDefinition` | `List<int> PrerequisiteQuestIds` | `YamaEngine/Gameplay/QuestSystem.cs` | 286 |
| `Preset` | `CharacterConfig` | `CharacterPreset Preset` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 403 |
| `PresetId` | `EffectPreset` | `int PresetId` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1754 |
| `PresetWeights` | `CharacterMorph` | `Dictionary<MorphPreset, float> PresetWeights` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 199 |
| `Priority` | `AbilitySpec` | `int Priority` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 161 |
| `Priority` | `AttributeModifier` | `int Priority` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 100 |
| `Priority` | `CameraModifier` | `int Priority` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 648 |
| `Priority` | `DialogNode` | `int Priority` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 73 |
| `Priority` | `GameplayCueSpec` | `CuePriority Priority` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 206 |
| `Priority` | `GameplayEffect` | `float Priority` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 458 |
| `Priority` | `GameplayEffectSpec` | `int Priority` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 252 |
| `ProbeRadius` | `SpringArmComponent` | `float ProbeRadius` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 251 |
| `Progress` | `AchievementState` | `double Progress` | `YamaEngine/Gameplay/AchievementSystem.cs` | 259 |
| `Progress` | `CameraRig` | `float Progress` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 833 |
| `Progress` | `QuestObjectiveProgress` | `float Progress` | `YamaEngine/Gameplay/QuestSystem.cs` | 165 |
| `ProjectionMatrix` | `CameraComponent` | `Matrix4x4 ProjectionMatrix` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 144 |
| `ProvideTargetData` | `WaitTargetDataTask` | `void ProvideTargetData(object data)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 591 |
| `Publish` | `TagEventBus` | `void Publish(TagChangedEventArgs args)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1548 |
| `Query` | `TargetSpatialHash` | `List<ITargetable> Query(Vector3 center, float radius)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1047 |
| `QuestAbandoned` | `PlayerQuestLog` | `event Action<PlayerQuestLog, QuestInstance>? QuestAbandoned` | `YamaEngine/Gameplay/QuestSystem.cs` | 641 |
| `QuestAccepted` | `PlayerQuestLog` | `event Action<PlayerQuestLog, QuestInstance>? QuestAccepted` | `YamaEngine/Gameplay/QuestSystem.cs` | 638 |
| `QuestCompleted` | `PlayerQuestLog` | `event Action<PlayerQuestLog, QuestInstance>? QuestCompleted` | `YamaEngine/Gameplay/QuestSystem.cs` | 639 |
| `QuestEventBridge` | `QuestEventBridge` | `QuestEventBridge(QuestSystem system)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1442 |
| `QuestFailed` | `PlayerQuestLog` | `event Action<PlayerQuestLog, QuestInstance>? QuestFailed` | `YamaEngine/Gameplay/QuestSystem.cs` | 642 |
| `QuestID` | `DialogCondition_QuestState` | `string QuestID` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 218 |
| `QuestID` | `DialogConsequence_CompleteQuest` | `string QuestID` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 584 |
| `QuestID` | `DialogConsequence_StartQuest` | `string QuestID` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 561 |
| `QuestId` | `QuestDefinition` | `int QuestId` | `YamaEngine/Gameplay/QuestSystem.cs` | 265 |
| `QuestId` | `QuestUIData` | `int QuestId` | `YamaEngine/Gameplay/QuestSystem.cs` | 1354 |
| `QuestIds` | `QuestChain` | `List<int> QuestIds` | `YamaEngine/Gameplay/QuestSystem.cs` | 1515 |
| `QuestInstance` | `QuestInstance` | `QuestInstance(QuestDefinition definition)` | `YamaEngine/Gameplay/QuestSystem.cs` | 455 |
| `QuestObjectiveProgress` | `QuestObjectiveProgress` | `QuestObjectiveProgress(QuestObjective objective)` | `YamaEngine/Gameplay/QuestSystem.cs` | 157 |
| `QuestTurnedIn` | `PlayerQuestLog` | `event Action<PlayerQuestLog, QuestInstance>? QuestTurnedIn` | `YamaEngine/Gameplay/QuestSystem.cs` | 640 |
| `QuickLoad` | `SaveSystem` | `SaveData? QuickLoad()` | `YamaEngine/Gameplay/SaveSystem.cs` | 1156 |
| `QuickSave` | `SaveSystem` | `void QuickSave(SaveData data, string? thumbnailPath = null)` | `YamaEngine/Gameplay/SaveSystem.cs` | 1148 |
| `QuickSaveSlotIndex` | `SaveSystem` | `const int QuickSaveSlotIndex = -1` | `YamaEngine/Gameplay/SaveSystem.cs` | 693 |
| `Radius` | `TargetingConfig` | `float Radius` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 231 |
| `Radius` | `TestTarget` | `float Radius` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1491 |
| `RandomDelayMax` | `GameplayCueSpec` | `float RandomDelayMax` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 252 |
| `RandomDelayMin` | `GameplayCueSpec` | `float RandomDelayMin` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 251 |
| `Randomize` | `CharacterCustomizer` | `void Randomize(int seed)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 863 |
| `Range` | `TargetingConfig` | `float Range` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 228 |
| `RangeExpansionModifier` | `RangeExpansionModifier` | `RangeExpansionModifier(float expansionPercent)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2749 |
| `Rarity` | `ItemSpec` | `ItemRarity Rarity` | `YamaEngine/Gameplay/InventorySystem.cs` | 160 |
| `Rarity` | `ItemUIData` | `ItemRarity Rarity` | `YamaEngine/Gameplay/InventorySystem.cs` | 1805 |
| `ReachRadius` | `QuestObjective` | `float ReachRadius` | `YamaEngine/Gameplay/QuestSystem.cs` | 134 |
| `Read` | `SaveSerializer` | `override Vector3 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)` | `YamaEngine/Gameplay/SaveSystem.cs` | 620 |
| `Read` | `SaveSerializer` | `override Quaternion Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)` | `YamaEngine/Gameplay/SaveSystem.cs` | 652 |
| `Recalculate` | `GameplayAttributeFull` | `void Recalculate()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 673 |
| `RecalculateAll` | `AttributeSet` | `void RecalculateAll()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 303 |
| `RecalculateAll` | `GameplayAttributeSetFull` | `void RecalculateAll()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1099 |
| `RecalculateIfNeeded` | `GameplayAttributeFull` | `void RecalculateIfNeeded()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 721 |
| `RecalculatePerFrame` | `AttributeDefinition` | `bool RecalculatePerFrame` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 418 |
| `RecalculatePerTick` | `GameplayEffectSpec` | `bool RecalculatePerTick` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 276 |
| `RecomputeAllAttributes` | `AbilitySystemComponent` | `void RecomputeAllAttributes()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1259 |
| `RecomputeAttribute` | `AbilitySystemComponent` | `void RecomputeAttribute(string name)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1222 |
| `Record` | `AbilityRecorder` | `void Record(AbilityActivationRecord record)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3228 |
| `RecordCount` | `AbilityRecorder` | `int RecordCount` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3252 |
| `RecoveryTime` | `AbilitySpec` | `float RecoveryTime` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 203 |
| `ReduceAllDurability` | `EquipmentManager` | `void ReduceAllDurability(int amount)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1410 |
| `ReduceDurability` | `ItemInstance` | `void ReduceDurability(int amount)` | `YamaEngine/Gameplay/InventorySystem.cs` | 445 |
| `RefreshAllBonuses` | `EquipmentManager` | `void RefreshAllBonuses()` | `YamaEngine/Gameplay/InventorySystem.cs` | 1378 |
| `RefreshDuration` | `GameplayEffectInstance` | `void RefreshDuration()` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 554 |
| `Register` | `AbilitySpecRepository` | `bool Register(AbilitySpec spec)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 367 |
| `Register` | `AchievementSystem` | `AchievementDef Register(string id, string displayName, string description,` | `YamaEngine/Gameplay/AchievementSystem.cs` | 48 |
| `Register` | `AttributeDefinitionRepository` | `bool Register(AttributeDefinition def)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 452 |
| `Register` | `CinematicCameraSystem` | `void Register(CinematicCamera camera)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 938 |
| `Register` | `ConditionFactory` | `static void Register(string type, Func<IDialogCondition> creator)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 411 |
| `Register` | `ConsequenceFactory` | `static void Register(string type, Func<IDialogConsequence> creator)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 639 |
| `Register` | `EffectCalculatorRegistry` | `void Register(string name, IEffectCalculator calculator)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1589 |
| `Register` | `EffectPresetRepository` | `bool Register(EffectPreset preset)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1768 |
| `Register` | `GameplayCueSpecRepository` | `bool Register(GameplayCueSpec spec)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 281 |
| `Register` | `GameplayEffectSpecRepository` | `bool Register(GameplayEffectSpec spec)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 391 |
| `Register` | `GameplayEventRouter` | `static void Register(string eventTag, Action<GameplayEventData> handler)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1626 |
| `Register` | `GameplayTagTree` | `GameplayTag Register(string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 359 |
| `Register` | `ItemSpecRepository` | `bool Register(ItemSpec spec)` | `YamaEngine/Gameplay/InventorySystem.cs` | 249 |
| `Register` | `QuestChainRepository` | `bool Register(QuestChain chain)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1553 |
| `Register` | `QuestDefinitionRepository` | `bool Register(QuestDefinition quest)` | `YamaEngine/Gameplay/QuestSystem.cs` | 356 |
| `Register` | `TargetingConfigRepository` | `bool Register(TargetingConfig config)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 301 |
| `Register` | `VersionMigration` | `void Register(int fromVersion, SaveMigrator migrator)` | `YamaEngine/Gameplay/SaveSystem.cs` | 236 |
| `RegisterAll` | `AttributePresetFactory` | `static void RegisterAll(GameplayAttributeSystem system)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1630 |
| `RegisterAll` | `GameplayCueFactory` | `static void RegisterAll(GameplayCueManager manager)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1373 |
| `RegisterAll` | `GameplayTagCatalog` | `static void RegisterAll(GameplayTagTree tree)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1318 |
| `RegisterAll` | `ItemFactory` | `static void RegisterAll(InventorySystem system)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1782 |
| `RegisterAll` | `QuestFactory` | `static void RegisterAll(QuestSystem system)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1336 |
| `RegisterAll` | `TargetingPresetFactory` | `static void RegisterAll(GameplayTargetingSystem system)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1470 |
| `RegisterCombo` | `ComboSystem` | `void RegisterCombo(ComboDefinition combo)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2384 |
| `RegisterComponent` | `GameplayAbilitySystem` | `void RegisterComponent(GameplayAbilityComponent component)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1447 |
| `RegisterConfig` | `GameplayTargetingSystem` | `bool RegisterConfig(TargetingConfig config)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1215 |
| `RegisterDefinition` | `GameplayAttributeSystem` | `bool RegisterDefinition(AttributeDefinition def)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1246 |
| `RegisterGraph` | `DialogueSystem` | `void RegisterGraph(DialogueGraph graph)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 564 |
| `RegisterHandler` | `GameplayCueManager` | `void RegisterHandler(IGameplayCueHandler handler)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 697 |
| `RegisterItemSpec` | `InventorySystem` | `bool RegisterItemSpec(ItemSpec spec)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1548 |
| `RegisterMany` | `GameplayTagManager` | `static void RegisterMany(IEnumerable<string> tagNames)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 73 |
| `RegisterNative` | `GameplayTagManager` | `static GameplayTag RegisterNative(string tagName)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 61 |
| `RegisterQuest` | `QuestSystem` | `bool RegisterQuest(QuestDefinition quest)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1089 |
| `RegisterRange` | `AchievementSystem` | `void RegisterRange(params (string id, string name, string desc, bool hidden)[] achievements)` | `YamaEngine/Gameplay/AchievementSystem.cs` | 66 |
| `RegisterRange` | `GameplayTagTree` | `int RegisterRange(IEnumerable<string> tagPaths)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 417 |
| `RegisterSaveable` | `SaveSystem` | `void RegisterSaveable(ISaveableObject saveable)` | `YamaEngine/Gameplay/SaveSystem.cs` | 764 |
| `RegisterTag` | `GameplayTagSystem` | `GameplayTag RegisterTag(string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1410 |
| `RegisterTags` | `GameplayTagSystem` | `int RegisterTags(IEnumerable<string> tagPaths)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1418 |
| `RegisterTarget` | `GameplayTargetSelector` | `void RegisterTarget(ITargetable target)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 366 |
| `RegisterTarget` | `GameplayTargetingSystem` | `void RegisterTarget(ITargetable target)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1191 |
| `RegisterType` | `AbilityInstanceFactory` | `void RegisterType(string typeName, Type type)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2933 |
| `RegisteredCount` | `GameplayTagManager` | `static int RegisteredCount` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 149 |
| `RelationType` | `GameplayTagRelation` | `TagRelationType RelationType` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1118 |
| `Relations` | `GameplayTagSystem` | `GameplayTagRelationManager Relations` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1358 |
| `RemainingDuration` | `AttributeModifier` | `float RemainingDuration` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 106 |
| `RemainingDuration` | `EffectUIData` | `float RemainingDuration` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1824 |
| `RemainingDuration` | `GameplayEffectInstance` | `float RemainingDuration` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 484 |
| `RemainingDuration` | `ModifierSnapshot` | `float RemainingDuration` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1762 |
| `RemainingTime` | `QuestInstance` | `float RemainingTime` | `YamaEngine/Gameplay/QuestSystem.cs` | 450 |
| `RemainingTime` | `QuestUIData` | `float RemainingTime` | `YamaEngine/Gameplay/QuestSystem.cs` | 1364 |
| `Remove` | `CameraModifierStack` | `bool Remove(CameraModifier modifier)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 687 |
| `Remove` | `GameplayEffectManager` | `void Remove(string name)` | `YamaEngine/Gameplay/AbilitySystem.cs` | 82 |
| `Remove` | `GameplayTagContainer` | `bool Remove(GameplayTag tag)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 266 |
| `Remove` | `GameplayTagContainer` | `bool Remove(string tagName)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 267 |
| `Remove` | `TargetSpatialHash` | `void Remove(ITargetable target)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 990 |
| `RemoveAbility` | `AbilitySystemComponent` | `bool RemoveAbility(int handle)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1325 |
| `RemoveAbility` | `GameplayAbilityComponent` | `bool RemoveAbility(int abilityId)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 794 |
| `RemoveActiveEffect` | `AbilitySystemComponent` | `bool RemoveActiveEffect(int handle)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1266 |
| `RemoveAll` | `GameplayEffectManager` | `void RemoveAll()` | `YamaEngine/Gameplay/AbilitySystem.cs` | 81 |
| `RemoveAllBuffs` | `GameplayEffectContainerFull` | `int RemoveAllBuffs(EffectRemoveReason reason)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 956 |
| `RemoveAllBySpecId` | `GameplayEffectContainerFull` | `int RemoveAllBySpecId(int specId, EffectRemoveReason reason)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 888 |
| `RemoveAllDebuffs` | `GameplayEffectContainerFull` | `int RemoveAllDebuffs(EffectRemoveReason reason)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 933 |
| `RemoveComponent` | `Actor` | `bool RemoveComponent(ActorComponent component)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 85 |
| `RemoveDynamicTags` | `AbilitySystemComponent` | `void RemoveDynamicTags(GameplayTagContainer tags)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1048 |
| `RemoveEffect` | `GameplayEffectContainer` | `void RemoveEffect(int effectId)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1364 |
| `RemoveEffect` | `GameplayEffectContainerFull` | `bool RemoveEffect(long instanceId, EffectRemoveReason reason)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 850 |
| `RemoveEffectsWithTag` | `AbilitySystemComponent` | `int RemoveEffectsWithTag(GameplayTag tag)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1283 |
| `RemoveItem` | `Inventory` | `ItemOperationResult RemoveItem(int slotIndex, int count = -1)` | `YamaEngine/Gameplay/InventorySystem.cs` | 750 |
| `RemoveItem` | `Inventory` | `ItemOperationResult RemoveItem(int itemId, int count, out int removedCount)` | `YamaEngine/Gameplay/InventorySystem.cs` | 786 |
| `RemoveModifier` | `GameplayAttributeFull` | `bool RemoveModifier(long modifierId)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 576 |
| `RemoveModifiersBySource` | `GameplayAttributeFull` | `int RemoveModifiersBySource(string sourceTag)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 594 |
| `RemoveModifiersBySource` | `GameplayAttributeSet` | `int RemoveModifiersBySource(string sourceName, string sourceKey)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1324 |
| `RemoveModifiersBySource` | `GameplayAttributeSetFull` | `int RemoveModifiersBySource(string name, string sourceTag)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1037 |
| `RemoveModifiersFrom` | `AttributeSet` | `void RemoveModifiersFrom(int sourceHandle)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 313 |
| `RemovePart` | `CharacterCustomizer` | `void RemovePart(CharacterPartSlot slot)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 753 |
| `RemovePlayerLog` | `QuestSystem` | `void RemovePlayerLog(long playerId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1078 |
| `RemoveStack` | `GameplayEffectInstance` | `bool RemoveStack()` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 573 |
| `RemoveTag` | `GameplayTagContainer` | `bool RemoveTag(string tagName)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 268 |
| `RemoveTag` | `GameplayTagContainerFull` | `bool RemoveTag(string tagPath)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 697 |
| `RemoveTag` | `GameplayTagContainerFull` | `bool RemoveTag(GameplayTag tag)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 740 |
| `RemoveTags` | `GameplayEffectSpec` | `List<string> RemoveTags` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 243 |
| `RemoveTags` | `GameplayTagContainer` | `void RemoveTags(GameplayTagContainer other)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 269 |
| `RemoveTags` | `GameplayTagContainerFull` | `int RemoveTags(IEnumerable<string> tagPaths)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 725 |
| `Repair` | `ItemInstance` | `void Repair(int amount = -1)` | `YamaEngine/Gameplay/InventorySystem.cs` | 454 |
| `RepairAll` | `EquipmentManager` | `void RepairAll()` | `YamaEngine/Gameplay/InventorySystem.cs` | 1427 |
| `RepeatCooldownHours` | `QuestDefinition` | `float RepeatCooldownHours` | `YamaEngine/Gameplay/QuestSystem.cs` | 316 |
| `RequireAllPrerequisites` | `QuestDefinition` | `bool RequireAllPrerequisites` | `YamaEngine/Gameplay/QuestSystem.cs` | 289 |
| `RequireLineOfSight` | `TargetingConfig` | `bool RequireLineOfSight` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 255 |
| `RequiredClasses` | `ItemSpec` | `List<string> RequiredClasses` | `YamaEngine/Gameplay/InventorySystem.cs` | 196 |
| `RequiredClasses` | `QuestDefinition` | `List<string> RequiredClasses` | `YamaEngine/Gameplay/QuestSystem.cs` | 283 |
| `RequiredCount` | `DialogCondition_HasItem` | `int RequiredCount` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 189 |
| `RequiredCount` | `ObjectiveUIData` | `int RequiredCount` | `YamaEngine/Gameplay/QuestSystem.cs` | 1376 |
| `RequiredCount` | `QuestObjective` | `int RequiredCount` | `YamaEngine/Gameplay/QuestSystem.cs` | 128 |
| `RequiredLevel` | `ItemSpec` | `int RequiredLevel` | `YamaEngine/Gameplay/InventorySystem.cs` | 193 |
| `RequiredLevel` | `ItemUIData` | `int RequiredLevel` | `YamaEngine/Gameplay/InventorySystem.cs` | 1814 |
| `RequiredTags` | `GameplayCueSpec` | `List<string> RequiredTags` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 258 |
| `RequiredTags` | `GameplayEffectSpec` | `List<string> RequiredTags` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 237 |
| `RequiredTags` | `TargetingConfig` | `List<string> RequiredTags` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 261 |
| `Reset` | `AchievementSystem` | `bool Reset(string id)` | `YamaEngine/Gameplay/AchievementSystem.cs` | 164 |
| `Reset` | `CueAnalyzer` | `void Reset()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1593 |
| `Reset` | `QuestObjectiveProgress` | `void Reset()` | `YamaEngine/Gameplay/QuestSystem.cs` | 199 |
| `Reset` | `SpringArmComponent` | `void Reset()` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 340 |
| `ResetAll` | `AchievementSystem` | `void ResetAll()` | `YamaEngine/Gameplay/AchievementSystem.cs` | 173 |
| `ResetAll` | `CooldownGroupManager` | `void ResetAll()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2585 |
| `ResetCooldown` | `GameplayAbilityComponent` | `void ResetCooldown(int abilityId)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1204 |
| `ResetGroup` | `CooldownGroupManager` | `void ResetGroup(string groupName)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2574 |
| `ResetStats` | `AbilitySystemDebugger` | `void ResetStats()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2173 |
| `ResetToBase` | `GameplayAttributeFull` | `void ResetToBase()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 820 |
| `ResolveAsset` | `SaveLoadContext` | `Func<string, object?>? ResolveAsset` | `YamaEngine/Gameplay/SaveSystem.cs` | 208 |
| `ResolvePenetration` | `CameraCollision` | `static Vector3 ResolvePenetration(PhysicsWorld physics, Vector3 target,` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 895 |
| `RestoreFromSnapshot` | `AttributeSetSnapshotTool` | `static void RestoreFromSnapshot(GameplayAttributeSetFull set, AttributeSetSnapshot snapshot)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1804 |
| `RestoreToECS` | `SaveSystem` | `void RestoreToECS(SaveData data, EntityComponentSystem ecs, bool clearExisting = true)` | `YamaEngine/Gameplay/SaveSystem.cs` | 849 |
| `Result` | `AbilityActivationRecord` | `AbilityActivationResult Result` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3190 |
| `ResultFlags` | `DialogueChoice` | `List<KeyValuePair<string, string>> ResultFlags` | `YamaEngine/Gameplay/DialogueSystem.cs` | 267 |
| `Resume` | `DialogEngine` | `void Resume()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 1092 |
| `RewardExperience` | `QuestDefinition` | `int RewardExperience` | `YamaEngine/Gameplay/QuestSystem.cs` | 334 |
| `RewardExperience` | `QuestUIData` | `int RewardExperience` | `YamaEngine/Gameplay/QuestSystem.cs` | 1361 |
| `RewardGold` | `QuestDefinition` | `int RewardGold` | `YamaEngine/Gameplay/QuestSystem.cs` | 337 |
| `RewardGold` | `QuestUIData` | `int RewardGold` | `YamaEngine/Gameplay/QuestSystem.cs` | 1362 |
| `RewardId` | `QuestReward` | `int RewardId` | `YamaEngine/Gameplay/QuestSystem.cs` | 247 |
| `RewardItems` | `QuestUIData` | `List<string> RewardItems` | `YamaEngine/Gameplay/QuestSystem.cs` | 1363 |
| `Rig` | `CinematicCameraSystem` | `CameraRig Rig` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 935 |
| `RigActor` | `CameraRig` | `Actor? RigActor` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 818 |
| `Right` | `CameraComponent` | `Vector3 Right` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 127 |
| `Rotation` | `Actor` | `Quaternion Rotation` | `YamaEngine/Gameplay/GameplayFramework.cs` | 36 |
| `Rotation` | `CueParameters` | `Quaternion Rotation` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 103 |
| `Rotation` | `EntitySnapshot` | `Quaternion Rotation = Quaternion.Identity` | `YamaEngine/Gameplay/SaveSystem.cs` | 136 |
| `RotationLag` | `SpringArmComponent` | `float RotationLag` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 245 |
| `RotationOffset` | `GameplayCueSpec` | `Quaternion RotationOffset` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 236 |
| `RunSmokeTest` | `AbilitySystemBootstrap` | `static string RunSmokeTest()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3134 |
| `RunSmokeTest` | `AttributeSystemBootstrap` | `static string RunSmokeTest()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1853 |
| `RunSmokeTest` | `CueSystemBootstrap` | `static string RunSmokeTest()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1619 |
| `RunSmokeTest` | `EffectSystemBootstrap` | `static string RunSmokeTest()` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1893 |
| `RunSmokeTest` | `InventorySystemBootstrap` | `static string RunSmokeTest()` | `YamaEngine/Gameplay/InventorySystem.cs` | 2001 |
| `RunSmokeTest` | `QuestSystemBootstrap` | `static string RunSmokeTest()` | `YamaEngine/Gameplay/QuestSystem.cs` | 1597 |
| `RunSmokeTest` | `TagSystemBootstrap` | `static string RunSmokeTest()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1741 |
| `RunSmokeTest` | `TargetingSystemBootstrap` | `static string RunSmokeTest()` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1528 |
| `Save` | `AchievementSystem` | `void Save()` | `YamaEngine/Gameplay/AchievementSystem.cs` | 198 |
| `Save` | `CharacterPreset` | `void Save(string path)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 360 |
| `Save` | `SaveSystem` | `void Save(SaveData data, string filePath)` | `YamaEngine/Gameplay/SaveSystem.cs` | 962 |
| `SaveAsync` | `SaveSystem` | `Task SaveAsync(string filePath, SaveData data)` | `YamaEngine/Gameplay/SaveSystem.cs` | 1207 |
| `SaveDirectory` | `SaveSystem` | `string SaveDirectory` | `YamaEngine/Gameplay/SaveSystem.cs` | 707 |
| `SaveGameSystem` | `SaveGameSystem` | `SaveGameSystem(string gameName, string? customPath = null)` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 25 |
| `SaveLoadContext` | `SaveLoadContext` | `SaveLoadContext()` | `YamaEngine/Gameplay/SaveSystem.cs` | 213 |
| `SaveLoadContext` | `SaveLoadContext` | `SaveLoadContext(EntityComponentSystem? ecs)` | `YamaEngine/Gameplay/SaveSystem.cs` | 215 |
| `SaveLoadContext` | `SaveLoadContext` | `SaveLoadContext(EntityComponentSystem? ecs, Func<string, object?>? resolveAsset)` | `YamaEngine/Gameplay/SaveSystem.cs` | 217 |
| `SaveMigrator` | `ISaveableObject` | `delegate SaveData? SaveMigrator(SaveData data, SaveLoadContext context)` | `YamaEngine/Gameplay/SaveSystem.cs` | 195 |
| `SavePreset` | `CharacterCustomizer` | `void SavePreset(string path)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 828 |
| `SaveSerializer` | `SaveSerializer` | `SaveSerializer()` | `YamaEngine/Gameplay/SaveSystem.cs` | 290 |
| `SaveSerializer` | `SaveSerializer` | `SaveSerializer(SaveFormat format, SaveCompression compression)` | `YamaEngine/Gameplay/SaveSystem.cs` | 292 |
| `SaveSystem` | `SaveSystem` | `SaveSystem(string saveDirectory)` | `YamaEngine/Gameplay/SaveSystem.cs` | 748 |
| `SaveSystem` | `SaveSystem` | `SaveSystem(string saveDirectory, SaveFormat format, SaveCompression compression)` | `YamaEngine/Gameplay/SaveSystem.cs` | 754 |
| `SaveToFile` | `DialogGraph` | `bool SaveToFile(string filePath)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 840 |
| `SaveToSlot` | `SaveSystem` | `void SaveToSlot(int slotIndex, SaveData data, string? thumbnailPath = null, string? displayName = null)` | `YamaEngine/Gameplay/SaveSystem.cs` | 1004 |
| `SaveToSlotAsync` | `SaveSystem` | `Task SaveToSlotAsync(int slotIndex, SaveData data, string? thumbnailPath = null, string? displayName = null)` | `YamaEngine/Gameplay/SaveSystem.cs` | 1215 |
| `SaveVersion` | `SaveMetadata` | `int SaveVersion` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 289 |
| `SaveVersion` | `SaveSlotInfo` | `int SaveVersion` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 303 |
| `SavedAt` | `SaveData` | `DateTime SavedAt = DateTime.UtcNow` | `YamaEngine/Gameplay/SaveSystem.cs` | 164 |
| `ScalableFloat` | `ScalableFloat` | `ScalableFloat(float baseValue)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 359 |
| `ScalableFloat` | `ScalableFloat` | `ScalableFloat(float baseValue, Func<float, float> curve)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 360 |
| `Scale` | `Actor` | `Vector3 Scale` | `YamaEngine/Gameplay/GameplayFramework.cs` | 37 |
| `Scale` | `CueParameters` | `float Scale` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 106 |
| `Scale` | `PlayerInputCommand` | `float Scale` | `YamaEngine/Gameplay/GameplayFramework.cs` | 288 |
| `ScarIntensity` | `CharacterAppearance` | `float ScarIntensity` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 264 |
| `ScarMaskPath` | `CharacterAppearance` | `string ScarMaskPath` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 262 |
| `Scene` | `SceneObjectComponent` | `SceneObject? Scene` | `YamaEngine/Gameplay/GameplayFramework.cs` | 172 |
| `SceneName` | `SaveData` | `string SceneName = string.Empty` | `YamaEngine/Gameplay/SaveSystem.cs` | 155 |
| `Scope` | `DialogueVariable` | `DialogueVariableScope Scope` | `YamaEngine/Gameplay/DialogueSystem.cs` | 112 |
| `ScreenshotPath` | `SaveMetadata` | `string? ScreenshotPath` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 293 |
| `Script` | `DialogChoice` | `string Script` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 108 |
| `Script` | `DialogNode` | `string Script` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 67 |
| `ScriptCode` | `DialogConsequence_Script` | `string ScriptCode` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 607 |
| `SelectChoice` | `DialogueSystem` | `void SelectChoice(int index)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 840 |
| `SelectTargets` | `GameplayTargetSelector` | `TargetingResult SelectTargets(TargetingConfig config, ITargetable? source, Vector3? cursorLocation = null)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 435 |
| `SelectTargets` | `GameplayTargetingSystem` | `TargetingResult SelectTargets(string configName, ITargetable? source, Vector3? cursorLocation = null)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1169 |
| `SelectTargets` | `GameplayTargetingSystem` | `TargetingResult SelectTargets(TargetingConfig config, ITargetable? source, Vector3? cursorLocation = null)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1183 |
| `SelectedChoiceText` | `DialogueHistoryEntry` | `string? SelectedChoiceText` | `YamaEngine/Gameplay/DialogueSystem.cs` | 438 |
| `SelectedOptionalRewardId` | `QuestInstance` | `int? SelectedOptionalRewardId` | `YamaEngine/Gameplay/QuestSystem.cs` | 444 |
| `Selector` | `GameplayTargetingSystem` | `GameplayTargetSelector Selector` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1153 |
| `Sell` | `ItemTrade` | `ItemOperationResult Sell(int fromSlot, int count, long sellerPlayerId)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1958 |
| `SellPrice` | `ItemSpec` | `int SellPrice` | `YamaEngine/Gameplay/InventorySystem.cs` | 184 |
| `SellPrice` | `ItemUIData` | `int SellPrice` | `YamaEngine/Gameplay/InventorySystem.cs` | 1815 |
| `Serialize` | `DialogCondition_Composite` | `Dictionary<string, object> Serialize()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 348 |
| `Serialize` | `DialogCondition_Flag` | `Dictionary<string, object> Serialize()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 261 |
| `Serialize` | `DialogCondition_HasItem` | `Dictionary<string, object> Serialize()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 196 |
| `Serialize` | `DialogCondition_QuestState` | `Dictionary<string, object> Serialize()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 228 |
| `Serialize` | `DialogCondition_StatCheck` | `Dictionary<string, object> Serialize()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 306 |
| `Serialize` | `DialogConsequence_CompleteQuest` | `Dictionary<string, object> Serialize()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 591 |
| `Serialize` | `DialogConsequence_GiveItem` | `Dictionary<string, object> Serialize()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 469 |
| `Serialize` | `DialogConsequence_ModifyStat` | `Dictionary<string, object> Serialize()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 544 |
| `Serialize` | `DialogConsequence_RemoveItem` | `Dictionary<string, object> Serialize()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 494 |
| `Serialize` | `DialogConsequence_Script` | `Dictionary<string, object> Serialize()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 614 |
| `Serialize` | `DialogConsequence_SetFlag` | `Dictionary<string, object> Serialize()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 519 |
| `Serialize` | `DialogConsequence_StartQuest` | `Dictionary<string, object> Serialize()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 568 |
| `Serialize` | `DialogGraph` | `string Serialize()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 811 |
| `Serialize` | `SaveSerializer` | `byte[] Serialize(SaveData data)` | `YamaEngine/Gameplay/SaveSystem.cs` | 301 |
| `Serialize` | `SaveSerializer` | `static byte[] Serialize(SaveData data, SaveFormat format, SaveCompression compression)` | `YamaEngine/Gameplay/SaveSystem.cs` | 309 |
| `SerializeComponent` | `AbilitySystemSerializer` | `string SerializeComponent(GameplayAbilityComponent component)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3293 |
| `SerializeSpec` | `AbilitySystemSerializer` | `string SerializeSpec(AbilitySpec spec)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3335 |
| `SetAppearance` | `CharacterCustomizer` | `void SetAppearance(string param, float value)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 781 |
| `SetAppearance` | `CharacterCustomizer` | `void SetAppearance(string param, Vector3 value)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 801 |
| `SetAttribute` | `GameplayAttributeSet` | `void SetAttribute(string name, float baseValue)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1267 |
| `SetAttribute` | `GameplayAttributeSetFull` | `void SetAttribute(string name, float baseValue)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 961 |
| `SetAttributeValue` | `GameplayAttributeSetFull` | `bool SetAttributeValue(string name, float value)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 997 |
| `SetBaseValue` | `AttributeSet` | `void SetBaseValue(string name, float value)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 251 |
| `SetBaseValue` | `GameplayAttributeFull` | `void SetBaseValue(float value)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 622 |
| `SetCameraPosition` | `CharacterCustomizationSystem` | `void SetCameraPosition(Vector3 position)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 470 |
| `SetClassAbilities` | `AbilityPermissionManager` | `void SetClassAbilities(string className, IEnumerable<int> abilityIds)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2272 |
| `SetCompleted` | `QuestObjectiveProgress` | `void SetCompleted()` | `YamaEngine/Gameplay/QuestSystem.cs` | 190 |
| `SetCurrentValue` | `AttributeSet` | `void SetCurrentValue(string name, float value, int entityId = 0)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 262 |
| `SetCurrentValue` | `GameplayAttributeFull` | `void SetCurrentValue(float value)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 658 |
| `SetCustomData` | `CueParameters` | `void SetCustomData(string key, object? value)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 141 |
| `SetFlag` | `DialogueSystem` | `void SetFlag(string flagName, bool value = true)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 612 |
| `SetFlags` | `DialogueNode` | `List<KeyValuePair<string, string>> SetFlags` | `YamaEngine/Gameplay/DialogueSystem.cs` | 320 |
| `SetId` | `ItemSpec` | `int SetId` | `YamaEngine/Gameplay/InventorySystem.cs` | 229 |
| `SetItem` | `InventorySlot` | `void SetItem(ItemInstance? item)` | `YamaEngine/Gameplay/InventorySystem.cs` | 514 |
| `SetLevelRequirement` | `AbilityPermissionManager` | `void SetLevelRequirement(int abilityId, int minLevel)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2285 |
| `SetMakeupEnabled` | `CharacterCustomizer` | `void SetMakeupEnabled(bool enabled)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 819 |
| `SetMorph` | `CharacterCustomizer` | `void SetMorph(string morphName, float weight)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 761 |
| `SetMutuallyExclusive` | `GameplayTagRelationManager` | `void SetMutuallyExclusive(string tagA, string tagB)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1152 |
| `SetMutuallyExclusive` | `GameplayTagSystem` | `void SetMutuallyExclusive(string tagA, string tagB)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1434 |
| `SetObjectiveCompleted` | `PlayerQuestLog` | `bool SetObjectiveCompleted(QuestObjectiveType type, int targetId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 817 |
| `SetObjectiveCompleted` | `QuestInstance` | `bool SetObjectiveCompleted(QuestObjectiveType type, int targetId)` | `YamaEngine/Gameplay/QuestSystem.cs` | 511 |
| `SetParameter` | `AbilityActivationContext` | `void SetParameter(string key, object? value)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2000 |
| `SetPart` | `CharacterCustomizer` | `void SetPart(CharacterPartSlot slot, Guid partId)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 717 |
| `SetPartVariant` | `CharacterCustomizer` | `void SetPartVariant(CharacterPartSlot slot, int variantIndex)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 742 |
| `SetPayload` | `AbilityEvent` | `void SetPayload(string key, object? value)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1855 |
| `SetProgress` | `AchievementSystem` | `bool SetProgress(string id, double progress)` | `YamaEngine/Gameplay/AchievementSystem.cs` | 101 |
| `SetSpatialHash` | `GameplayTargetSelector` | `void SetSpatialHash(TargetSpatialHash hash)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 415 |
| `SetVariable` | `DialogueSystem` | `void SetVariable(DialogueVariable variable)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 577 |
| `SetWeight` | `CharacterMorph` | `void SetWeight(float w)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 202 |
| `SetWorldTransform` | `CameraComponent` | `virtual void SetWorldTransform(Vector3 position, Quaternion rotation)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 102 |
| `SetWorldTransform` | `CinematicCamera` | `override void SetWorldTransform(Vector3 position, Quaternion rotation)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 436 |
| `ShakeOffset` | `CinematicCamera` | `Vector3 ShakeOffset` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 430 |
| `ShakeRotation` | `CinematicCamera` | `Quaternion ShakeRotation` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 433 |
| `ShiftHeld` | `AbilityActivationContext` | `bool ShiftHeld` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1979 |
| `ShouldAutoEnd` | `GameplayCueInstance` | `bool ShouldAutoEnd` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 409 |
| `Show` | `DialogueUIController` | `void Show()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 1107 |
| `Shutdown` | `GameplayAbilitySystem` | `void Shutdown()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1540 |
| `Shutdown` | `GameplayAttributeSystem` | `void Shutdown()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1254 |
| `Shutdown` | `GameplayCueManager` | `void Shutdown()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1032 |
| `Shutdown` | `GameplayEffectSystem` | `void Shutdown()` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1259 |
| `Shutdown` | `GameplayTagSystem` | `void Shutdown()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1456 |
| `Shutdown` | `GameplayTargetingSystem` | `void Shutdown()` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1223 |
| `Shutdown` | `GameplayWorld` | `void Shutdown()` | `YamaEngine/Gameplay/GameplayFramework.cs` | 420 |
| `Shutdown` | `InventorySystem` | `void Shutdown()` | `YamaEngine/Gameplay/InventorySystem.cs` | 1556 |
| `Shutdown` | `QuestSystem` | `void Shutdown()` | `YamaEngine/Gameplay/QuestSystem.cs` | 1123 |
| `ShutterSpeed` | `CinematicCameraSettings` | `float ShutterSpeed` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 362 |
| `Skeleton` | `CharacterConfig` | `Skeleton? Skeleton` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 389 |
| `SkinBrightness` | `CharacterAppearance` | `float SkinBrightness` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 228 |
| `SkinColor` | `CharacterAppearance` | `Vector3 SkinColor` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 222 |
| `SkinHueShift` | `CharacterAppearance` | `float SkinHueShift` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 224 |
| `SkinSaturation` | `CharacterAppearance` | `float SkinSaturation` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 226 |
| `SkinTone` | `CharacterPreset` | `Vector3 SkinTone` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 320 |
| `SkipTypewriter` | `DialogueUIController` | `void SkipTypewriter()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 1050 |
| `Slot` | `CharacterPart` | `CharacterPartSlot Slot` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 113 |
| `SlotChanged` | `Inventory` | `event Action<Inventory, int, ItemInstance?>? SlotChanged` | `YamaEngine/Gameplay/InventorySystem.cs` | 570 |
| `SlotCount` | `Inventory` | `int SlotCount` | `YamaEngine/Gameplay/InventorySystem.cs` | 549 |
| `SlotCount` | `InventoryUIData` | `int SlotCount` | `YamaEngine/Gameplay/InventorySystem.cs` | 1825 |
| `SlotExists` | `SaveGameSystem` | `bool SlotExists(string slotName)` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 58 |
| `SlotName` | `SaveMetadata` | `string SlotName` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 287 |
| `SlotName` | `SaveSlotInfo` | `string SlotName` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 301 |
| `Slots` | `InventoryUIData` | `List<ItemUIData?> Slots` | `YamaEngine/Gameplay/InventorySystem.cs` | 1827 |
| `Socket` | `CharacterPart` | `PartSocket? Socket` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 115 |
| `SocketOffset` | `SpringArmComponent` | `Vector3 SocketOffset` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 239 |
| `SocketWorldPosition` | `SpringArmComponent` | `Vector3 SocketWorldPosition` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 265 |
| `SocketWorldRotation` | `SpringArmComponent` | `Quaternion SocketWorldRotation` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 268 |
| `Sort` | `Inventory` | `void Sort()` | `YamaEngine/Gameplay/InventorySystem.cs` | 1093 |
| `SortType` | `TargetingConfig` | `TargetSortType SortType` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 225 |
| `Source` | `AbilityActivationContext` | `GameplayAbilityComponent? Source` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1964 |
| `Source` | `AbilityEvent` | `GameplayAbilityComponent? Source` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1846 |
| `Source` | `EffectCalculationContext` | `GameplayAbilityComponent? Source` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1506 |
| `Source` | `EffectContext` | `AbilitySystemComponent? Source` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 394 |
| `Source` | `GameplayEventData` | `AbilitySystemComponent? Source` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1606 |
| `Source` | `TargetingResult` | `ITargetable? Source` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 150 |
| `SourceAbility` | `EffectContext` | `GameplayAbility? SourceAbility` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 396 |
| `SourceComponent` | `CueParameters` | `GameplayAbilityComponent? SourceComponent` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 109 |
| `SourceComponent` | `GameplayEffectInstance` | `GameplayAbilityComponent? SourceComponent` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 499 |
| `SourceEffectHandle` | `AttributeModifier` | `int SourceEffectHandle` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 128 |
| `SourceLevel` | `EffectCalculationContext` | `float SourceLevel` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1512 |
| `SourceTag` | `AttributeModifier` | `string SourceTag` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 97 |
| `SourceTag` | `ModifierSnapshot` | `string SourceTag` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1760 |
| `SourceType` | `GameplayEffectSpec` | `EffectSourceType SourceType` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 249 |
| `SpatialHash` | `GameplayTargetingSystem` | `TargetSpatialHash SpatialHash` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1159 |
| `SpawnDefaultPawnFor` | `GameMode` | `virtual void SpawnDefaultPawnFor(PlayerController controller, GameplayWorld world)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 340 |
| `SpawnPlayerController` | `GameMode` | `virtual PlayerController SpawnPlayerController(GameplayWorld world)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 334 |
| `SpeakerId` | `DialogueComponent` | `string SpeakerId` | `YamaEngine/Gameplay/DialogueSystem.cs` | 498 |
| `SpeakerId` | `DialogueNode` | `string SpeakerId` | `YamaEngine/Gameplay/DialogueSystem.cs` | 296 |
| `SpeakerName` | `DialogNode` | `string SpeakerName` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 40 |
| `SpeakerName` | `DialogueHistoryEntry` | `string SpeakerName` | `YamaEngine/Gameplay/DialogueSystem.cs` | 432 |
| `SpeakerPortrait` | `DialogNode` | `string SpeakerPortrait` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 43 |
| `Speakers` | `DialogueGraph` | `Dictionary<string, DialogueSpeaker> Speakers` | `YamaEngine/Gameplay/DialogueSystem.cs` | 358 |
| `Spec` | `AbilityInstance` | `AbilitySpec Spec` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 564 |
| `Spec` | `GameplayCueInstance` | `GameplayCueSpec Spec` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 379 |
| `Spec` | `GameplayEffectInstance` | `GameplayEffectSpec Spec` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 478 |
| `Spec` | `ItemInstance` | `ItemSpec Spec` | `YamaEngine/Gameplay/InventorySystem.cs` | 334 |
| `Specs` | `GameplayAbilitySystem` | `AbilitySpecRepository Specs` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1426 |
| `Specs` | `GameplayCueManager` | `GameplayCueSpecRepository Specs` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 654 |
| `Specs` | `GameplayEffectSystem` | `GameplayEffectSpecRepository Specs` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1182 |
| `Speed` | `CameraRig` | `float Speed` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 839 |
| `SplitStack` | `Inventory` | `ItemOperationResult SplitStack(int fromSlot, int toSlot, int count)` | `YamaEngine/Gameplay/InventorySystem.cs` | 902 |
| `SpringArm` | `CinematicCamera` | `SpringArmComponent? SpringArm` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 414 |
| `StackCount` | `EffectCalculationContext` | `int StackCount` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1509 |
| `StackCount` | `EffectSpec` | `int StackCount = 1` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 504 |
| `StackCount` | `EffectUIData` | `int StackCount` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1823 |
| `StackCount` | `GameplayEffectInstance` | `int StackCount` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 481 |
| `StackCount` | `GameplayEffectSpec` | `int StackCount` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 300 |
| `StackCount` | `ItemInstance` | `int StackCount` | `YamaEngine/Gameplay/InventorySystem.cs` | 340 |
| `StackCount` | `ItemUIData` | `int StackCount` | `YamaEngine/Gameplay/InventorySystem.cs` | 1806 |
| `Stackable` | `GameplayEffectSpec` | `bool Stackable` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 279 |
| `StackingMode` | `GameplayEffectSpec` | `EffectStackingMode StackingMode` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 225 |
| `StackingPolicy` | `GameplayEffect` | `EStackingPolicy StackingPolicy = EStackingPolicy.NoStack` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 452 |
| `StackingTag` | `GameplayEffect` | `GameplayTag StackingTag = GameplayTag.None` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 456 |
| `Start` | `DialogEngine` | `bool Start(DialogGraph graph, IDialogContext? context = null, string? startNodeId = null)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 962 |
| `Start` | `GameplayWorld` | `void Start()` | `YamaEngine/Gameplay/GameplayFramework.cs` | 399 |
| `StartDialogue` | `DialogueSystem` | `bool StartDialogue(string graphId, List<DialogueSpeaker>? participants = null)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 705 |
| `StartNodeID` | `DialogGraph` | `string StartNodeID` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 666 |
| `StartRecording` | `AbilityRecorder` | `void StartRecording()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3205 |
| `StartTime` | `EffectSpec` | `float StartTime` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 498 |
| `StartTime` | `GameplayCueInstance` | `float StartTime` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 385 |
| `StatName` | `DialogCondition_StatCheck` | `string StatName` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 283 |
| `StatName` | `DialogConsequence_ModifyStat` | `string StatName` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 536 |
| `State` | `AbilityInstance` | `AbilityInstanceState State` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 588 |
| `State` | `AbilitySpec` | `EAbilityState State` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 226 |
| `State` | `GameplayTagCatalog` | `const string State = "State"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1234 |
| `State` | `QuestInstance` | `QuestState State` | `YamaEngine/Gameplay/QuestSystem.cs` | 429 |
| `State` | `QuestUIData` | `QuestState State` | `YamaEngine/Gameplay/QuestSystem.cs` | 1358 |
| `StateSnapshot` | `AbilityPredictionData` | `Dictionary<string, object?> StateSnapshot` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2609 |
| `State_Burning` | `GameplayTagCatalog` | `const string State_Burning = "State.Burning"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1241 |
| `State_Dead` | `GameplayTagCatalog` | `const string State_Dead = "State.Dead"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1245 |
| `State_Frozen` | `GameplayTagCatalog` | `const string State_Frozen = "State.Frozen"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1242 |
| `State_Hasted` | `GameplayTagCatalog` | `const string State_Hasted = "State.Hasted"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1239 |
| `State_Immune` | `GameplayTagCatalog` | `const string State_Immune = "State.Immune"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1247 |
| `State_Immune_Poison` | `GameplayTagCatalog` | `const string State_Immune_Poison = "State.Immune.Poison"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1249 |
| `State_Immune_Stun` | `GameplayTagCatalog` | `const string State_Immune_Stun = "State.Immune.Stun"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1248 |
| `State_Invulnerable` | `GameplayTagCatalog` | `const string State_Invulnerable = "State.Invulnerable"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1250 |
| `State_Poisoned` | `GameplayTagCatalog` | `const string State_Poisoned = "State.Poisoned"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1240 |
| `State_Rooted` | `GameplayTagCatalog` | `const string State_Rooted = "State.Rooted"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1237 |
| `State_Shielded` | `GameplayTagCatalog` | `const string State_Shielded = "State.Shielded"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1243 |
| `State_Silenced` | `GameplayTagCatalog` | `const string State_Silenced = "State.Silenced"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1236 |
| `State_Slowed` | `GameplayTagCatalog` | `const string State_Slowed = "State.Slowed"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1238 |
| `State_Stealthed` | `GameplayTagCatalog` | `const string State_Stealthed = "State.Stealthed"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1244 |
| `State_Stunned` | `GameplayTagCatalog` | `const string State_Stunned = "State.Stunned"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1235 |
| `State_Stunned_Hard` | `GameplayTagCatalog` | `const string State_Stunned_Hard = "State.Stunned.Hard"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1246 |
| `States` | `AchievementSaveData` | `List<AchievementState> States` | `YamaEngine/Gameplay/AchievementSystem.cs` | 264 |
| `Status` | `SaveSlot` | `SaveSlotStatus Status = SaveSlotStatus.Empty` | `YamaEngine/Gameplay/SaveSystem.cs` | 104 |
| `Stop` | `GameplayCueInstance` | `void Stop()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 432 |
| `StopAll` | `GameplayCueManager` | `void StopAll()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 923 |
| `StopAllBySpecId` | `GameplayCueManager` | `int StopAllBySpecId(int cueId)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 870 |
| `StopCue` | `GameplayCueManager` | `bool StopCue(long instanceId)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 855 |
| `StopMontage` | `AnimatorAbilityBridge` | `void StopMontage(float blendOut = 0.2f)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 885 |
| `StopRecording` | `AbilityRecorder` | `void StopRecording()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3217 |
| `StopVoice` | `DialogueSystem` | `void StopVoice()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 913 |
| `String` | `DialogueVariable` | `static DialogueVariable String(string name, string value, DialogueVariableScope scope = DialogueVariableScope.Local)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 164 |
| `SubConditions` | `DialogCondition_Composite` | `IDialogCondition[] SubConditions` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 333 |
| `Subscribe` | `AbilityEventDispatcher` | `void Subscribe(string eventName, Action<AbilityEvent> callback)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1879 |
| `Subscribe` | `TagEventBus` | `void Subscribe(string tagPath, EventHandler<TagChangedEventArgs> handler)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1512 |
| `Success` | `TargetingResult` | `bool Success` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 165 |
| `SwapSlots` | `Inventory` | `ItemOperationResult SwapSlots(int slotA, int slotB)` | `YamaEngine/Gameplay/InventorySystem.cs` | 894 |
| `SyncFromOwner` | `SceneObjectComponent` | `void SyncFromOwner()` | `YamaEngine/Gameplay/GameplayFramework.cs` | 174 |
| `System` | `DialogueComponent` | `DialogueSystem? System` | `YamaEngine/Gameplay/DialogueSystem.cs` | 496 |
| `Tag` | `TagChangedEventArgs` | `GameplayTag Tag` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1490 |
| `TagA` | `GameplayTagRelation` | `string TagA` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1119 |
| `TagAdded` | `GameplayTagContainerFull` | `event Action<GameplayTagContainerFull, GameplayTag>? TagAdded` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 607 |
| `TagAnalyzer` | `TagAnalyzer` | `TagAnalyzer(GameplayTagSystem system)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1662 |
| `TagB` | `GameplayTagRelation` | `string TagB` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1120 |
| `TagChangedEventArgs` | `TagChangedEventArgs` | `TagChangedEventArgs(GameplayTagContainerFull container, GameplayTag tag, bool wasAdded)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1493 |
| `TagCondition` | `TagCondition` | `TagCondition(IEnumerable<string>? required = null, IEnumerable<string>? blocked = null)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1652 |
| `TagRemoved` | `GameplayTagContainerFull` | `event Action<GameplayTagContainerFull, GameplayTag>? TagRemoved` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 608 |
| `TagUsageCount` | `TagStatistics` | `Dictionary<string, int> TagUsageCount` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1651 |
| `Tags` | `AttributeModifier` | `List<string> Tags` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 112 |
| `Tags` | `CueParameters` | `List<string> Tags` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 136 |
| `Tags` | `GameplayAbilityComponent` | `GameplayTagContainer Tags` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 719 |
| `Tags` | `GameplayModifier` | `List<string> Tags` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 146 |
| `Tags` | `ItemSpec` | `List<string> Tags` | `YamaEngine/Gameplay/InventorySystem.cs` | 217 |
| `Tags` | `TestTarget` | `GameplayTagContainerFull? Tags` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1495 |
| `Target` | `AbilityEvent` | `GameplayAbilityComponent? Target` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1847 |
| `Target` | `CameraComponent` | `Actor? Target` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 111 |
| `Target` | `EffectCalculationContext` | `GameplayAbilityComponent? Target` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1507 |
| `Target` | `GameplayEventData` | `AbilitySystemComponent? Target` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1602 |
| `Target` | `MeleeAttackAbility` | `AbilitySystemComponent? Target` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1723 |
| `Target` | `TargetInfo` | `ITargetable Target` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 132 |
| `TargetArmLength` | `SpringArmComponent` | `float TargetArmLength` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 236 |
| `TargetComponent` | `CueParameters` | `GameplayAbilityComponent? TargetComponent` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 112 |
| `TargetComponent` | `GameplayEffectInstance` | `GameplayAbilityComponent? TargetComponent` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 502 |
| `TargetCount` | `TargetSpatialHash` | `int TargetCount` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1112 |
| `TargetData` | `WaitTargetDataTask` | `object? TargetData` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 584 |
| `TargetDirection` | `AbilityActivationContext` | `System.Numerics.Vector3 TargetDirection` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1973 |
| `TargetId` | `QuestObjective` | `int TargetId` | `YamaEngine/Gameplay/QuestSystem.cs` | 122 |
| `TargetId` | `QuestReward` | `int TargetId` | `YamaEngine/Gameplay/QuestSystem.cs` | 249 |
| `TargetId` | `TestTarget` | `long TargetId` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1488 |
| `TargetInfo` | `TargetInfo` | `TargetInfo(ITargetable target)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 138 |
| `TargetLevel` | `EffectCalculationContext` | `float TargetLevel` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1513 |
| `TargetLocation` | `AbilityActivationContext` | `System.Numerics.Vector3 TargetLocation` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1970 |
| `TargetLocation` | `QuestObjective` | `System.Numerics.Vector3? TargetLocation` | `YamaEngine/Gameplay/QuestSystem.cs` | 131 |
| `TargetMeshPath` | `BlendShape` | `string TargetMeshPath` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 148 |
| `TargetName` | `QuestObjective` | `string TargetName` | `YamaEngine/Gameplay/QuestSystem.cs` | 125 |
| `TargetNodeID` | `DialogChoice` | `string TargetNodeID` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 93 |
| `TargetNodeId` | `DialogueChoice` | `string TargetNodeId` | `YamaEngine/Gameplay/DialogueSystem.cs` | 265 |
| `TargetSpatialHash` | `TargetSpatialHash` | `TargetSpatialHash(float cellSize = 10f)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 961 |
| `TargetValue` | `DialogCondition_StatCheck` | `float TargetValue` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 289 |
| `TargetValue` | `DialogueCondition` | `string TargetValue` | `YamaEngine/Gameplay/DialogueSystem.cs` | 186 |
| `TargetingConfigName` | `AbilitySpec` | `string TargetingConfigName` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 182 |
| `TargetingType` | `TargetingResult` | `TargetingType TargetingType` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 162 |
| `Targets` | `AbilityActivationContext` | `List<GameplayAbilityComponent> Targets` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1967 |
| `Targets` | `TargetingResult` | `List<TargetInfo> Targets` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 153 |
| `TaskCount` | `AbilityTaskManager` | `int TaskCount` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1823 |
| `TattooIntensity` | `CharacterAppearance` | `float TattooIntensity` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 260 |
| `TattooMaskPath` | `CharacterAppearance` | `string TattooMaskPath` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 258 |
| `Team` | `GameplayTagCatalog` | `const string Team = "Team"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1292 |
| `TeamId` | `TestTarget` | `int TeamId` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1493 |
| `Team_Enemy` | `GameplayTagCatalog` | `const string Team_Enemy = "Team.Enemy"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1294 |
| `Team_Neutral` | `GameplayTagCatalog` | `const string Team_Neutral = "Team.Neutral"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1295 |
| `Team_Player` | `GameplayTagCatalog` | `const string Team_Player = "Team.Player"` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1293 |
| `TestTarget` | `TestTarget` | `TestTarget()` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1500 |
| `TestTarget` | `TestTarget` | `TestTarget(Vector3 position, int teamId) : this()` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1505 |
| `Text` | `CueParameters` | `string? Text` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 118 |
| `Text` | `DialogChoice` | `string Text` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 90 |
| `Text` | `DialogueChoice` | `string Text` | `YamaEngine/Gameplay/DialogueSystem.cs` | 261 |
| `Text` | `DialogueHistoryEntry` | `string Text` | `YamaEngine/Gameplay/DialogueSystem.cs` | 434 |
| `Text` | `DialogueNode` | `string Text` | `YamaEngine/Gameplay/DialogueSystem.cs` | 298 |
| `Threshold` | `DialogueCondition` | `float Threshold` | `YamaEngine/Gameplay/DialogueSystem.cs` | 189 |
| `ThumbnailPath` | `SaveSlot` | `string ThumbnailPath = string.Empty` | `YamaEngine/Gameplay/SaveSystem.cs` | 92 |
| `Tick` | `AbilitySystemComponent` | `void Tick(float dt)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1438 |
| `Tick` | `AbilityTask` | `void Tick(float deltaTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1602 |
| `Tick` | `AbilityTaskManager` | `void Tick(float deltaTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1786 |
| `Tick` | `ComboSystem` | `void Tick(float currentTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2460 |
| `Tick` | `GameplayAbilityComponent` | `void Tick(float deltaTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1060 |
| `Tick` | `GameplayAbilitySystem` | `void Tick(float deltaTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1502 |
| `Tick` | `GameplayAttributeFull` | `void Tick(float deltaTime)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 766 |
| `Tick` | `GameplayAttributeSetFull` | `void Tick(float deltaTime)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1082 |
| `Tick` | `GameplayAttributeSystem` | `void Tick(float deltaTime)` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1229 |
| `Tick` | `GameplayCueManager` | `void Tick(float deltaTime)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 965 |
| `Tick` | `GameplayEffectContainerFull` | `void Tick(float deltaTime)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1045 |
| `Tick` | `GameplayEffectManager` | `void Tick(float dt, GameplayTagContainer tags, ref Dictionary<string, float> stats)` | `YamaEngine/Gameplay/AbilitySystem.cs` | 46 |
| `Tick` | `GameplayEffectSystem` | `void Tick(float deltaTime)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 1230 |
| `Tick` | `GameplayWorld` | `void Tick(float deltaTime)` | `YamaEngine/Gameplay/GameplayFramework.cs` | 410 |
| `Tick` | `MoveToTargetTask` | `new void Tick(float dt)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 701 |
| `Tick` | `PlayMontageTask` | `new void Tick(float dt)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 669 |
| `Tick` | `PlayerQuestLog` | `void Tick(float deltaTime)` | `YamaEngine/Gameplay/QuestSystem.cs` | 976 |
| `Tick` | `QuestInstance` | `void Tick(float deltaTime)` | `YamaEngine/Gameplay/QuestSystem.cs` | 569 |
| `Tick` | `QuestSystem` | `void Tick(float deltaTime)` | `YamaEngine/Gameplay/QuestSystem.cs` | 1106 |
| `Tick` | `WaitInputReleaseTask` | `new void Tick(float dt)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 633 |
| `Tick` | `WaitTargetDataTask` | `new void Tick(float dt)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 599 |
| `TickEnabled` | `Actor` | `bool TickEnabled` | `YamaEngine/Gameplay/GameplayFramework.cs` | 39 |
| `TickEnabled` | `ActorComponent` | `bool TickEnabled` | `YamaEngine/Gameplay/GameplayFramework.cs` | 142 |
| `TickTasks` | `AbilitySpec` | `void TickTasks(float dt)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 271 |
| `TimeAgo` | `SaveSlotInfo` | `string TimeAgo` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 316 |
| `TimeLimit` | `QuestDefinition` | `float TimeLimit` | `YamaEngine/Gameplay/QuestSystem.cs` | 319 |
| `TimeOfDay` | `SaveData` | `float TimeOfDay` | `YamaEngine/Gameplay/SaveSystem.cs` | 158 |
| `TimeSeconds` | `GameplayWorld` | `float TimeSeconds` | `YamaEngine/Gameplay/GameplayFramework.cs` | 367 |
| `Timestamp` | `AbilityActivationRecord` | `float Timestamp` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 3187 |
| `Timestamp` | `DialogueHistoryEntry` | `DateTime Timestamp` | `YamaEngine/Gameplay/DialogueSystem.cs` | 436 |
| `Timestamp` | `GameplayEventData` | `float Timestamp` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1614 |
| `Timestamp` | `SaveMetadata` | `DateTime Timestamp` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 290 |
| `Timestamp` | `SaveSlot` | `DateTime Timestamp = DateTime.UtcNow` | `YamaEngine/Gameplay/SaveSystem.cs` | 89 |
| `Timestamp` | `SaveSlotInfo` | `DateTime Timestamp` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 304 |
| `To` | `CameraBlendState` | `CinematicCamera To` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 717 |
| `ToInventory` | `ItemTrade` | `Inventory ToInventory` | `YamaEngine/Gameplay/InventorySystem.cs` | 1892 |
| `ToMaterialParameters` | `CharacterAppearance` | `Dictionary<string, Vector4> ToMaterialParameters()` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 269 |
| `ToString` | `AbilityInstance` | `override string ToString()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 669 |
| `ToString` | `AbilitySpec` | `override string ToString()` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 340 |
| `ToString` | `AttributeDefinition` | `override string ToString()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 438 |
| `ToString` | `AttributeModifier` | `override string ToString()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 189 |
| `ToString` | `DialogGraphValidationResult` | `override string ToString()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 869 |
| `ToString` | `GameplayAttributeFull` | `override string ToString()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 843 |
| `ToString` | `GameplayAttributeSetFull` | `override string ToString()` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1127 |
| `ToString` | `GameplayCueInstance` | `override string ToString()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 439 |
| `ToString` | `GameplayCueSpec` | `override string ToString()` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 266 |
| `ToString` | `GameplayEffectInstance` | `override string ToString()` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 580 |
| `ToString` | `GameplayEffectSpec` | `override string ToString()` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 358 |
| `ToString` | `GameplayTag` | `override string ToString()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 243 |
| `ToString` | `GameplayTagContainerFull` | `override string ToString()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 985 |
| `ToString` | `GameplayTagNode` | `override string ToString()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 153 |
| `ToString` | `GameplayTagQuery` | `override string ToString()` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1050 |
| `ToString` | `Inventory` | `override string ToString()` | `YamaEngine/Gameplay/InventorySystem.cs` | 1171 |
| `ToString` | `ItemInstance` | `override string ToString()` | `YamaEngine/Gameplay/InventorySystem.cs` | 460 |
| `ToString` | `ItemSpec` | `override string ToString()` | `YamaEngine/Gameplay/InventorySystem.cs` | 234 |
| `ToString` | `QuestDefinition` | `override string ToString()` | `YamaEngine/Gameplay/QuestSystem.cs` | 342 |
| `ToString` | `QuestInstance` | `override string ToString()` | `YamaEngine/Gameplay/QuestSystem.cs` | 604 |
| `ToString` | `QuestObjectiveProgress` | `override string ToString()` | `YamaEngine/Gameplay/QuestSystem.cs` | 205 |
| `ToString` | `TargetingConfig` | `override string ToString()` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 287 |
| `TopPlayedCues` | `CueStatistics` | `List<string> TopPlayedCues` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1497 |
| `TotalContainers` | `TagStatistics` | `int TotalContainers` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1650 |
| `TotalCount` | `AchievementSystem` | `int TotalCount` | `YamaEngine/Gameplay/AchievementSystem.cs` | 32 |
| `TotalHoldTime` | `WaitInputReleaseTask` | `float TotalHoldTime` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 620 |
| `TotalSpecs` | `CueStatistics` | `int TotalSpecs` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 1493 |
| `TotalTags` | `TagStatistics` | `int TotalTags` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1649 |
| `TotalValue` | `InventoryUIData` | `long TotalValue` | `YamaEngine/Gameplay/InventorySystem.cs` | 1829 |
| `TotalWeight` | `InventoryUIData` | `float TotalWeight` | `YamaEngine/Gameplay/InventorySystem.cs` | 1828 |
| `TrackEnd` | `CameraRig` | `Vector3 TrackEnd` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 824 |
| `TrackStart` | `CameraRig` | `Vector3 TrackStart` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 821 |
| `Trade` | `ItemTrade` | `ItemOperationResult Trade(int fromSlot, int count = -1)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1903 |
| `Tree` | `GameplayTagSystem` | `GameplayTagTree Tree` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1355 |
| `TriggerCooldown` | `CooldownGroupManager` | `void TriggerCooldown(string groupName, float currentTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2522 |
| `TriggerMoment` | `GameplayCueSpec` | `CueTriggerMoment TriggerMoment` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 203 |
| `TriggerType` | `AbilitySpec` | `AbilityTriggerType TriggerType` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 134 |
| `TryActivate` | `AbilitySpec` | `bool TryActivate(AbilitySystemComponent asc, EffectContext? context = null)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 242 |
| `TryActivateAbility` | `AbilitySystemComponent` | `bool TryActivateAbility(int handle, EffectContext? context = null)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1328 |
| `TryActivateAbility` | `GameplayAbilityComponent` | `AbilityActivationResult TryActivateAbility(int abilityId)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 851 |
| `TryActivateAbilityByInput` | `AbilitySystemComponent` | `bool TryActivateAbilityByInput(int inputId, EffectContext? context = null)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1343 |
| `TryActivateByInput` | `GameplayAbilityComponent` | `List<AbilityActivationResult> TryActivateByInput(AbilityInputId inputId, AbilityTriggerType triggerType)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 866 |
| `TryAdvanceCombo` | `ComboSystem` | `bool TryAdvanceCombo(GameplayAbilityComponent component, AbilityInputId input, float currentTime)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2396 |
| `TurnInNPCId` | `QuestDefinition` | `int TurnInNPCId` | `YamaEngine/Gameplay/QuestSystem.cs` | 307 |
| `TurnInQuest` | `PlayerQuestLog` | `QuestOperationResult TurnInQuest(int questId, int? selectedOptionalRewardId = null)` | `YamaEngine/Gameplay/QuestSystem.cs` | 855 |
| `TurnInTime` | `QuestInstance` | `DateTime? TurnInTime` | `YamaEngine/Gameplay/QuestSystem.cs` | 441 |
| `Type` | `CameraRig` | `RigType Type` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 815 |
| `Type` | `DialogueCondition` | `DialogueConditionType Type` | `YamaEngine/Gameplay/DialogueSystem.cs` | 179 |
| `Type` | `DialogueNode` | `DialogueNodeType Type` | `YamaEngine/Gameplay/DialogueSystem.cs` | 293 |
| `Type` | `DialogueVariable` | `DialogueVariableType Type` | `YamaEngine/Gameplay/DialogueSystem.cs` | 114 |
| `Type` | `GameplayCueSpec` | `CueType Type` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 200 |
| `Type` | `GameplayEffectSpec` | `EffectType Type` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 281 |
| `Type` | `ItemSpec` | `ItemType Type` | `YamaEngine/Gameplay/InventorySystem.cs` | 157 |
| `Type` | `ItemUIData` | `ItemType Type` | `YamaEngine/Gameplay/InventorySystem.cs` | 1804 |
| `Type` | `QuestDefinition` | `QuestType Type` | `YamaEngine/Gameplay/QuestSystem.cs` | 274 |
| `Type` | `QuestObjective` | `QuestObjectiveType Type` | `YamaEngine/Gameplay/QuestSystem.cs` | 119 |
| `Type` | `QuestReward` | `QuestRewardType Type` | `YamaEngine/Gameplay/QuestSystem.cs` | 248 |
| `Type` | `QuestUIData` | `QuestType Type` | `YamaEngine/Gameplay/QuestSystem.cs` | 1357 |
| `Type` | `TargetingConfig` | `TargetingType Type` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 219 |
| `TypeName` | `ComponentSnapshot` | `string TypeName = string.Empty` | `YamaEngine/Gameplay/SaveSystem.cs` | 114 |
| `TypewriterSpeed` | `DialogueUIController` | `float TypewriterSpeed` | `YamaEngine/Gameplay/DialogueSystem.cs` | 952 |
| `UnPossess` | `Controller` | `void UnPossess()` | `YamaEngine/Gameplay/GameplayFramework.cs` | 235 |
| `Unequip` | `EquipmentManager` | `ItemOperationResult Unequip(EquipSlot slot)` | `YamaEngine/Gameplay/InventorySystem.cs` | 1292 |
| `UnequipAll` | `EquipmentManager` | `void UnequipAll()` | `YamaEngine/Gameplay/InventorySystem.cs` | 1441 |
| `Unit` | `AttributeDefinition` | `string Unit` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 430 |
| `Unit` | `AttributeUIData` | `string Unit` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1655 |
| `Unlock` | `AchievementSystem` | `bool Unlock(string id)` | `YamaEngine/Gameplay/AchievementSystem.cs` | 80 |
| `UnlockAll` | `AchievementSystem` | `int UnlockAll(params string[] ids)` | `YamaEngine/Gameplay/AchievementSystem.cs` | 155 |
| `UnlockTime` | `AchievementState` | `DateTime UnlockTime` | `YamaEngine/Gameplay/AchievementSystem.cs` | 258 |
| `Unlocked` | `AchievementState` | `bool Unlocked` | `YamaEngine/Gameplay/AchievementSystem.cs` | 257 |
| `UnlockedCount` | `AchievementSystem` | `int UnlockedCount` | `YamaEngine/Gameplay/AchievementSystem.cs` | 29 |
| `Unregister` | `AbilitySpecRepository` | `bool Unregister(int abilityId)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 409 |
| `Unregister` | `CinematicCameraSystem` | `bool Unregister(CinematicCamera camera)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 941 |
| `Unregister` | `GameplayCueSpecRepository` | `bool Unregister(int cueId)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 295 |
| `Unregister` | `GameplayEffectSpecRepository` | `bool Unregister(int effectId)` | `YamaEngine/Gameplay/GameplayEffectSystem.cs` | 405 |
| `Unregister` | `GameplayEventRouter` | `static void Unregister(string eventTag, Action<GameplayEventData> handler)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1638 |
| `UnregisterComponent` | `GameplayAbilitySystem` | `void UnregisterComponent(GameplayAbilityComponent component)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1464 |
| `UnregisterSaveable` | `SaveSystem` | `bool UnregisterSaveable(ISaveableObject saveable)` | `YamaEngine/Gameplay/SaveSystem.cs` | 771 |
| `UnregisterTarget` | `GameplayTargetSelector` | `void UnregisterTarget(ITargetable target)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 386 |
| `UnregisterTarget` | `GameplayTargetingSystem` | `void UnregisterTarget(ITargetable target)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1199 |
| `Unsubscribe` | `AbilityEventDispatcher` | `void Unsubscribe(string eventName, Action<AbilityEvent> callback)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1897 |
| `Unsubscribe` | `TagEventBus` | `void Unsubscribe(string tagPath, EventHandler<TagChangedEventArgs> handler)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1530 |
| `Up` | `CameraComponent` | `Vector3 Up` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 130 |
| `Update` | `AbilitySystemUpdateSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 1553 |
| `Update` | `CameraBlending` | `CinematicCamera? Update(float dt)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 764 |
| `Update` | `CameraRig` | `void Update(float dt)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 844 |
| `Update` | `CharacterCustomizationSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 480 |
| `Update` | `CinematicCameraSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 969 |
| `Update` | `DialogueSystem` | `void Update(float dt)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 921 |
| `Update` | `DialogueUIController` | `void Update(float dt)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 1034 |
| `Update` | `DialogueUpdateSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 1178 |
| `Update` | `SaveSystem` | `void Update(float dt)` | `YamaEngine/Gameplay/SaveSystem.cs` | 1189 |
| `Update` | `TargetSpatialHash` | `void Update(ITargetable target)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1012 |
| `UpdateObjectiveProgress` | `PlayerQuestLog` | `bool UpdateObjectiveProgress(QuestObjectiveType type, int targetId, int count)` | `YamaEngine/Gameplay/QuestSystem.cs` | 777 |
| `UpdateTargetPosition` | `GameplayTargetSelector` | `void UpdateTargetPosition(ITargetable target)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 403 |
| `UpdateTargetPosition` | `GameplayTargetingSystem` | `void UpdateTargetPosition(ITargetable target)` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 1207 |
| `UpdateTransform` | `CameraComponent` | `virtual void UpdateTransform(float deltaTime)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 161 |
| `UpdateTransform` | `CinematicCamera` | `override void UpdateTransform(float deltaTime)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 456 |
| `UseCooldown` | `ItemSpec` | `float UseCooldown` | `YamaEngine/Gameplay/InventorySystem.cs` | 208 |
| `UseCursorLocation` | `TargetingConfig` | `bool UseCursorLocation` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 285 |
| `UseEffectIds` | `ItemSpec` | `List<int> UseEffectIds` | `YamaEngine/Gameplay/InventorySystem.cs` | 205 |
| `UseItem` | `Inventory` | `ItemOperationResult UseItem(int slotIndex, GameplayAbilityComponent? user)` | `YamaEngine/Gameplay/InventorySystem.cs` | 946 |
| `UsedSlotCount` | `Inventory` | `int UsedSlotCount` | `YamaEngine/Gameplay/InventorySystem.cs` | 552 |
| `UsedSlotCount` | `InventoryUIData` | `int UsedSlotCount` | `YamaEngine/Gameplay/InventorySystem.cs` | 1826 |
| `UserData` | `DialogNode` | `Dictionary<string, object> UserData` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 76 |
| `UserData` | `SaveLoadContext` | `Dictionary<string, object?> UserData` | `YamaEngine/Gameplay/SaveSystem.cs` | 211 |
| `Validate` | `DialogGraph` | `DialogGraphValidationResult Validate()` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 688 |
| `Validate` | `DialogueGraph` | `List<string> Validate()` | `YamaEngine/Gameplay/DialogueSystem.cs` | 397 |
| `ValidateSlot` | `SaveSystem` | `SaveSlot ValidateSlot(int slotIndex)` | `YamaEngine/Gameplay/SaveSystem.cs` | 1108 |
| `Value` | `DialogConsequence_SetFlag` | `bool Value` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 512 |
| `Value` | `DialogueVariable` | `object? Value` | `YamaEngine/Gameplay/DialogueSystem.cs` | 119 |
| `Value` | `GameplayTag` | `object? Value` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 220 |
| `ValueChanged` | `GameplayAttributeFull` | `event Action<GameplayAttributeFull, float, float>? ValueChanged` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 534 |
| `ValueType` | `AttributeDefinition` | `AttributeValueType ValueType` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 397 |
| `ValueType` | `AttributeUIData` | `AttributeValueType ValueType` | `YamaEngine/Gameplay/GameplayAttributeSystem.cs` | 1654 |
| `Variants` | `CharacterPart` | `List<CharacterPartVariant> Variants` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 117 |
| `Version` | `DialogGraph` | `int Version` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 678 |
| `Version` | `SaveData` | `int Version` | `YamaEngine/Gameplay/SaveSystem.cs` | 152 |
| `Version` | `SaveSlot` | `int Version` | `YamaEngine/Gameplay/SaveSystem.cs` | 98 |
| `ViewMatrix` | `CameraComponent` | `Matrix4x4 ViewMatrix` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 133 |
| `ViewMode` | `CameraComponent` | `CameraViewMode ViewMode` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 108 |
| `ViewProjection` | `CameraComponent` | `Matrix4x4 ViewProjection` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 156 |
| `VoiceClip` | `DialogueNode` | `string VoiceClip` | `YamaEngine/Gameplay/DialogueSystem.cs` | 300 |
| `VoiceClipName` | `DialogueSpeaker` | `string VoiceClipName` | `YamaEngine/Gameplay/DialogueSystem.cs` | 225 |
| `VoicePitch` | `DialogueSpeaker` | `float VoicePitch` | `YamaEngine/Gameplay/DialogueSystem.cs` | 229 |
| `VoiceVolume` | `DialogueSpeaker` | `float VoiceVolume` | `YamaEngine/Gameplay/DialogueSystem.cs` | 227 |
| `Volume` | `GameplayCueSpec` | `float Volume` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 221 |
| `WaitAnimNotify` | `AbilitySpec` | `bool WaitAnimNotify` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 197 |
| `WaitForInputTask` | `WaitForInputTask` | `WaitForInputTask(AbilityInputId inputId)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1698 |
| `WaitInputReleaseTask` | `WaitInputReleaseTask` | `WaitInputReleaseTask(int inputId)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 622 |
| `WaitTargetDataTask` | `WaitTargetDataTask` | `WaitTargetDataTask(float timeoutSeconds = 5f)` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 588 |
| `WaitTask` | `WaitTask` | `WaitTask(float duration)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1673 |
| `Warnings` | `DialogGraphValidationResult` | `List<string> Warnings` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 862 |
| `WasAdded` | `TagChangedEventArgs` | `bool WasAdded` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 1491 |
| `Weight` | `CharacterMorph` | `float Weight` | `YamaEngine/Gameplay/CharacterCustomization.cs` | 193 |
| `Weight` | `ItemSpec` | `float Weight` | `YamaEngine/Gameplay/InventorySystem.cs` | 190 |
| `Width` | `TargetingConfig` | `float Width` | `YamaEngine/Gameplay/GameplayTargetingSystem.cs` | 237 |
| `WindowEnd` | `ComboNode` | `float WindowEnd` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2347 |
| `WindowStart` | `ComboNode` | `float WindowStart` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2346 |
| `WindowStartTime` | `ComboState` | `float WindowStartTime` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2368 |
| `World` | `Actor` | `GameplayWorld? World` | `YamaEngine/Gameplay/GameplayFramework.cs` | 41 |
| `WorldPosition` | `CameraComponent` | `Vector3 WorldPosition` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 118 |
| `WorldPosition` | `DialogueSpeaker` | `Vector3 WorldPosition` | `YamaEngine/Gameplay/DialogueSystem.cs` | 237 |
| `WorldRotation` | `CameraComponent` | `Quaternion WorldRotation` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 121 |
| `Write` | `SaveSerializer` | `override void Write(Utf8JsonWriter writer, Vector3 value, JsonSerializerOptions options)` | `YamaEngine/Gameplay/SaveSystem.cs` | 645 |
| `Write` | `SaveSerializer` | `override void Write(Utf8JsonWriter writer, Quaternion value, JsonSerializerOptions options)` | `YamaEngine/Gameplay/SaveSystem.cs` | 678 |
| `abstract` | `CameraModifier` | `abstract (Vector3 position, Quaternion rotation) Modify(` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 657 |
| `abstract` | `CameraShake` | `abstract (Vector3 offset, Quaternion rotation) Sample(float dt)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 577 |
| `class` | `SaveGameSystem` | `T? Load<T>(string slotName) where T : class` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 131 |
| `class` | `SaveGameSystem` | `System.Threading.Tasks.Task<T?> LoadAsync<T>(string slotName) where T : class` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 174 |
| `defaultValue` | `DialogueSystem` | `T GetVariable<T>(string name, T defaultValue = default!)` | `YamaEngine/Gameplay/DialogueSystem.cs` | 593 |
| `key` | `AbilityActivationContext` | `T? GetParameter<T>(string key)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 2008 |
| `key` | `AbilityEvent` | `T? GetPayload<T>(string key)` | `YamaEngine/Gameplay/GameplayAbilitySystemV2.cs` | 1860 |
| `key` | `CueParameters` | `T? GetCustomData<T>(string key)` | `YamaEngine/Gameplay/GameplayCueSystem.cs` | 149 |
| `metadata` | `SaveGameSystem` | `bool Save<T>(string slotName, T data, SaveMetadata? metadata = null) where T : class` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 97 |
| `metadata` | `SaveGameSystem` | `System.Threading.Tasks.Task<bool> SaveAsync<T>(string slotName, T data, SaveMetadata? metadata = null) where T : class` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 168 |
| `minIntervalSeconds` | `SaveGameSystem` | `bool AutoSave<T>(T data, double minIntervalSeconds = 120) where T : class` | `YamaEngine/Gameplay/SaveGameSystem.cs` | 187 |
| `new` | `AbilityTags` | `GameplayTagContainer Ability = new()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 560 |
| `new` | `AbilityTags` | `GameplayTagContainer ActivationOwned = new()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 562 |
| `new` | `AbilityTags` | `GameplayTagContainer ActivationRequired = new()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 564 |
| `new` | `AbilityTags` | `GameplayTagContainer ActivationBlocked = new()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 566 |
| `new` | `AbilityTags` | `GameplayTagContainer BlockAbilitiesWithTag = new()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 568 |
| `new` | `AbilityTags` | `GameplayTagContainer CancelAbilitiesWithTag = new()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 570 |
| `new` | `Actor` | `T AddComponent<T>() where T : ActorComponent, new()` | `YamaEngine/Gameplay/GameplayFramework.cs` | 51 |
| `new` | `CameraShake` | `Vector3 RotationAmplitude = new(1f, 1f, 1f)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 544 |
| `new` | `ComponentSnapshot` | `Dictionary<string, string> Fields = new()` | `YamaEngine/Gameplay/SaveSystem.cs` | 117 |
| `new` | `EntitySnapshot` | `Vector3 Scale = new(1f, 1f, 1f)` | `YamaEngine/Gameplay/SaveSystem.cs` | 139 |
| `new` | `EntitySnapshot` | `List<ComponentSnapshot> Components = new()` | `YamaEngine/Gameplay/SaveSystem.cs` | 142 |
| `new` | `GameplayAbility` | `AbilityTags Tags = new()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 733 |
| `new` | `GameplayAbility` | `T StartTask<T>(AbilitySystemComponent asc) where T : AbilityTask, new()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 821 |
| `new` | `GameplayEffect` | `List<EffectModifier> Modifiers = new()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 448 |
| `new` | `GameplayEffect` | `GameplayEffectTags Tags = new()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 450 |
| `new` | `GameplayEffectTags` | `GameplayTagContainer Granted = new()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 422 |
| `new` | `GameplayEffectTags` | `GameplayTagContainer ApplicationRequired = new()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 424 |
| `new` | `GameplayEffectTags` | `GameplayTagContainer ApplicationBlocked = new()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 426 |
| `new` | `GameplayEffectTags` | `GameplayTagContainer OngoingRequired = new()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 428 |
| `new` | `GameplayEffectTags` | `GameplayTagContainer Immunity = new()` | `YamaEngine/Gameplay/GameplayAbilitySystem.cs` | 430 |
| `new` | `SaveData` | `List<EntitySnapshot> Entities = new()` | `YamaEngine/Gameplay/SaveSystem.cs` | 167 |
| `new` | `SaveData` | `Dictionary<string, string> GlobalVariables = new()` | `YamaEngine/Gameplay/SaveSystem.cs` | 170 |
| `new` | `SaveData` | `Dictionary<string, string> PlayerState = new()` | `YamaEngine/Gameplay/SaveSystem.cs` | 173 |
| `new` | `SaveData` | `List<ComponentSnapshot> SaveableObjects = new()` | `YamaEngine/Gameplay/SaveSystem.cs` | 176 |
| `new` | `SaveSerializer` | `static readonly JsonSerializerOptions JsonOpts = new()` | `YamaEngine/Gameplay/SaveSystem.cs` | 281 |
| `new` | `SaveSlot` | `Dictionary<string, string> Metadata = new()` | `YamaEngine/Gameplay/SaveSystem.cs` | 101 |
| `operator` | `GameplayTag` | `static bool operator ==(GameplayTag a, GameplayTag b)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 244 |
| `operator` | `GameplayTag` | `static bool operator !=(GameplayTag a, GameplayTag b)` | `YamaEngine/Gameplay/GameplayTagSystem.cs` | 245 |
| `override` | `CurveCameraShake` | `override (Vector3, Quaternion) Sample(float dt)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 616 |
| `override` | `FixedOffsetModifier` | `override (Vector3, Quaternion) Modify(Vector3 inPosition, Quaternion inRotation, float dt)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 669 |
| `override` | `NoiseCameraShake` | `override (Vector3, Quaternion) Sample(float dt)` | `YamaEngine/Gameplay/CinematicCameraSystem.cs` | 593 |
| `portrait` | `DialogEngine` | `event Action<string, string, string>? OnShowLine; // (speakerName, line, portrait)` | `YamaEngine/Gameplay/NPCDialogSystem.cs` | 941 |
