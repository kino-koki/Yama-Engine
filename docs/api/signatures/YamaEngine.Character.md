# 签名倒排索引 · `YamaEngine.Character`

> 359 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 359 |
| 不同成员名 | 314 |
| 涉及类型 | 36 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `ARKitBlendShapeRig` | `ARKitBlendShapeRig` | `ARKitBlendShapeRig()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 637 |
| `AbdominalDefinition` | `BodyDNA` | `float AbdominalDefinition` | `YamaEngine/Character/DigitalHumanCreator.cs` | 427 |
| `AccentColor` | `ClothingColorScheme` | `Vector3 AccentColor` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1248 |
| `AccessoryMaterial` | `CharacterMaterialSet` | `MaterialInstance AccessoryMaterial` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1458 |
| `ActiveBlendShapes` | `LODManager` | `int ActiveBlendShapes` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1574 |
| `AgeGroup` | `CharacterDNA` | `AgeGroup AgeGroup` | `YamaEngine/Character/DigitalHumanCreator.cs` | 117 |
| `Anisotropy` | `HairDNA` | `float Anisotropy` | `YamaEngine/Character/DigitalHumanCreator.cs` | 551 |
| `AnkleGirth` | `BodyDNA` | `float AnkleGirth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 444 |
| `ApplyAllGenes` | `CharacterDNA` | `void ApplyAllGenes(Dictionary<string, float> genes)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 139 |
| `ApplyBodyProportions` | `BodyRig` | `void ApplyBodyProportions(BodyDNA body)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 821 |
| `ApplyParameters` | `BodyDNA` | `void ApplyParameters(IEnumerable<(string Name, float Value)> parameters)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 477 |
| `ApplyParameters` | `FaceDNA` | `void ApplyParameters(IEnumerable<(string Name, float Value)> parameters)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 330 |
| `ApplyPreset` | `DnaPresetLibrary` | `static bool ApplyPreset(CharacterDNA dna, string presetName)` | `YamaEngine/Character/CharacterDNA.cs` | 406 |
| `ApplyTo` | `ExpressionPreset` | `void ApplyTo(ARKitBlendShapeRig rig, float weight = 1f)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1030 |
| `ArmLength` | `BodyDNA` | `float ArmLength` | `YamaEngine/Character/DigitalHumanCreator.cs` | 414 |
| `Assemble` | `DigitalHumanAssembly` | `DigitalHumanInstance Assemble(CharacterDNA dna)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1646 |
| `Assembly` | `DigitalHumanCreator` | `DigitalHumanAssembly Assembly` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1761 |
| `AssemblyProgressCallback` | `AssemblyStage` | `delegate void AssemblyProgressCallback(AssemblyStage stage, float progress, string message)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1598 |
| `BeardDensity` | `HairDNA` | `float BeardDensity` | `YamaEngine/Character/DigitalHumanCreator.cs` | 554 |
| `BendingStiffness` | `ClothSimulationParams` | `float BendingStiffness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1273 |
| `BicepSize` | `BodyDNA` | `float BicepSize` | `YamaEngine/Character/DigitalHumanCreator.cs` | 423 |
| `Blend` | `ARKitBlendShapeRig` | `void Blend(ARKitBlendShapeRig a, ARKitBlendShapeRig b, float t)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 671 |
| `BlendShapeName` | `DnaMorphMapping` | `string BlendShapeName` | `YamaEngine/Character/CharacterDNA.cs` | 36 |
| `BlendShapeWeights` | `DigitalHumanCreator` | `Dictionary<string, float> BlendShapeWeights` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1767 |
| `BlendShapes` | `FacialRig` | `ARKitBlendShapeRig BlendShapes` | `YamaEngine/Character/DigitalHumanCreator.cs` | 856 |
| `Body` | `CharacterDNA` | `BodyDNA Body` | `YamaEngine/Character/DigitalHumanCreator.cs` | 121 |
| `BodyColliders` | `ClothingSystem` | `List<(Vector3 Center, float Radius)> BodyColliders` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1299 |
| `BodyFat` | `BodyDNA` | `float BodyFat` | `YamaEngine/Character/DigitalHumanCreator.cs` | 422 |
| `BodyRig` | `BodyRig` | `BodyRig()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 726 |
| `BodyRig` | `DigitalHumanCreator` | `BodyRig BodyRig` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1743 |
| `BodyRig` | `DigitalHumanInstance` | `BodyRig BodyRig` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1605 |
| `BoneCount` | `BodyRig` | `int BoneCount` | `YamaEngine/Character/DigitalHumanCreator.cs` | 845 |
| `Bones` | `BodyRig` | `List<BoneData> Bones` | `YamaEngine/Character/DigitalHumanCreator.cs` | 717 |
| `Breed` | `CharacterDNA` | `static CharacterDNA Breed(CharacterDNA parentA, CharacterDNA parentB, float mutationRate = 0.05f)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 170 |
| `BreedAdvanced` | `CharacterDNAExtensions` | `static CharacterDNA BreedAdvanced(CharacterDNA parentA, CharacterDNA parentB,` | `YamaEngine/Character/CharacterDNA.cs` | 159 |
| `BrowAngle` | `FaceDNA` | `float BrowAngle` | `YamaEngine/Character/DigitalHumanCreator.cs` | 237 |
| `BrowHeight` | `FaceDNA` | `float BrowHeight` | `YamaEngine/Character/DigitalHumanCreator.cs` | 236 |
| `BrowLength` | `FaceDNA` | `float BrowLength` | `YamaEngine/Character/DigitalHumanCreator.cs` | 239 |
| `BrowRidgeProminence` | `FaceDNA` | `float BrowRidgeProminence` | `YamaEngine/Character/DigitalHumanCreator.cs` | 240 |
| `BrowSpacing` | `FaceDNA` | `float BrowSpacing` | `YamaEngine/Character/DigitalHumanCreator.cs` | 238 |
| `BrowThickness` | `FaceDNA` | `float BrowThickness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 235 |
| `Build` | `DigitalHumanCreator` | `DigitalHumanInstance Build()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1890 |
| `CalfGirth` | `BodyDNA` | `float CalfGirth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 441 |
| `CalfSize` | `BodyDNA` | `float CalfSize` | `YamaEngine/Character/DigitalHumanCreator.cs` | 430 |
| `ChainLength` | `IKTarget` | `int ChainLength` | `YamaEngine/Character/DigitalHumanCreator.cs` | 704 |
| `ChainRootBone` | `IKTarget` | `string ChainRootBone` | `YamaEngine/Character/DigitalHumanCreator.cs` | 702 |
| `CharacterMaterialSet` | `CharacterMaterialSet` | `CharacterMaterialSet(CharacterDNA dna)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1460 |
| `CheekFullness` | `FaceDNA` | `float CheekFullness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 271 |
| `CheekboneHeight` | `FaceDNA` | `float CheekboneHeight` | `YamaEngine/Character/DigitalHumanCreator.cs` | 269 |
| `CheekboneProminence` | `FaceDNA` | `float CheekboneProminence` | `YamaEngine/Character/DigitalHumanCreator.cs` | 272 |
| `CheekboneWidth` | `FaceDNA` | `float CheekboneWidth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 270 |
| `ChestGirth` | `BodyDNA` | `float ChestGirth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 435 |
| `ChinLength` | `FaceDNA` | `float ChinLength` | `YamaEngine/Character/DigitalHumanCreator.cs` | 262 |
| `ChinProtrusion` | `FaceDNA` | `float ChinProtrusion` | `YamaEngine/Character/DigitalHumanCreator.cs` | 264 |
| `ChinWidth` | `FaceDNA` | `float ChinWidth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 263 |
| `Clone` | `ARKitBlendShapeRig` | `ARKitBlendShapeRig Clone()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 664 |
| `Clone` | `BodyDNA` | `BodyDNA Clone()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 518 |
| `Clone` | `FaceDNA` | `FaceDNA Clone()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 400 |
| `Clone` | `HairDNA` | `HairDNA Clone()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 557 |
| `Clone` | `SkinDNA` | `SkinDNA Clone()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 537 |
| `ClothingMaterials` | `CharacterMaterialSet` | `Dictionary<string, MaterialInstance> ClothingMaterials` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1457 |
| `ClothingSystem` | `DigitalHumanCreator` | `ClothingSystem ClothingSystem` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1752 |
| `ClothingSystem` | `DigitalHumanInstance` | `ClothingSystem ClothingSystem` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1608 |
| `CollectAllGenes` | `CharacterDNA` | `Dictionary<string, float> CollectAllGenes()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 130 |
| `CollectParameters` | `BodyDNA` | `List<(string Name, float Value)> CollectParameters()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 451 |
| `CollectParameters` | `FaceDNA` | `List<(string Name, float Value)> CollectParameters()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 292 |
| `CollisionCapsules` | `HairGroomingSystem` | `List<(Vector3 Center, float Radius)> CollisionCapsules` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1123 |
| `CollisionThickness` | `ClothSimulationParams` | `float CollisionThickness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1277 |
| `Colors` | `ClothingAsset` | `ClothingColorScheme Colors` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1259 |
| `ComputeDifference` | `CharacterDNAExtensions` | `static float ComputeDifference(CharacterDNA a, CharacterDNA b)` | `YamaEngine/Character/CharacterDNA.cs` | 326 |
| `ConstraintType` | `BoneData` | `BoneConstraintType ConstraintType` | `YamaEngine/Character/DigitalHumanCreator.cs` | 691 |
| `ControlPoints` | `HairStrand` | `List<Vector3> ControlPoints` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1047 |
| `Count` | `ARKitBlendShapes` | `const int Count = 52` | `YamaEngine/Character/DigitalHumanCreator.cs` | 592 |
| `CreateDefault` | `LODConfig` | `static LODConfig CreateDefault(CharacterLOD level)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1487 |
| `Curliness` | `HairDNA` | `float Curliness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 548 |
| `Curliness` | `HairStrand` | `float Curliness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1057 |
| `CurrentEmotion` | `FacialRig` | `EmotionType CurrentEmotion` | `YamaEngine/Character/DigitalHumanCreator.cs` | 862 |
| `CurrentLOD` | `LODManager` | `CharacterLOD CurrentLOD` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1527 |
| `CurrentStage` | `DigitalHumanAssembly` | `AssemblyStage CurrentStage` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1643 |
| `DNA` | `DigitalHumanCreator` | `CharacterDNA DNA` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1740 |
| `DNA` | `DigitalHumanInstance` | `CharacterDNA DNA` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1604 |
| `DNA` | `DnaPreset` | `CharacterDNA DNA` | `YamaEngine/Character/CharacterDNA.cs` | 382 |
| `Damping` | `ClothSimulationParams` | `float Damping` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1274 |
| `Damping` | `HairGroomingSystem` | `float Damping` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1117 |
| `DeepClone` | `CharacterDNAExtensions` | `static CharacterDNA DeepClone(this CharacterDNA dna)` | `YamaEngine/Character/CharacterDNA.cs` | 357 |
| `DeltoidSize` | `BodyDNA` | `float DeltoidSize` | `YamaEngine/Character/DigitalHumanCreator.cs` | 424 |
| `Density` | `HairDNA` | `float Density` | `YamaEngine/Character/DigitalHumanCreator.cs` | 546 |
| `DensityFactor` | `ScalpRegion` | `float DensityFactor` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1074 |
| `Description` | `DnaPreset` | `string Description` | `YamaEngine/Character/CharacterDNA.cs` | 381 |
| `DigitalHumanCreator` | `DigitalHumanCreator` | `DigitalHumanCreator()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1771 |
| `DigitalHumanInstance` | `DigitalHumanInstance` | `DigitalHumanInstance(CharacterDNA dna)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1616 |
| `DnaParameter` | `DnaMorphMapping` | `string DnaParameter` | `YamaEngine/Character/CharacterDNA.cs` | 34 |
| `EarAngle` | `FaceDNA` | `float EarAngle` | `YamaEngine/Character/DigitalHumanCreator.cs` | 282 |
| `EarHeight` | `FaceDNA` | `float EarHeight` | `YamaEngine/Character/DigitalHumanCreator.cs` | 284 |
| `EarSize` | `FaceDNA` | `float EarSize` | `YamaEngine/Character/DigitalHumanCreator.cs` | 281 |
| `EarlobeSize` | `FaceDNA` | `float EarlobeSize` | `YamaEngine/Character/DigitalHumanCreator.cs` | 283 |
| `Emotion` | `ExpressionPreset` | `EmotionType Emotion` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1026 |
| `EmotionWeight` | `FacialRig` | `float EmotionWeight` | `YamaEngine/Character/DigitalHumanCreator.cs` | 865 |
| `EnableClothPhysics` | `LODConfig` | `bool EnableClothPhysics` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1480 |
| `EnableFacialRig` | `LODConfig` | `bool EnableFacialRig` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1481 |
| `EnableHairPhysics` | `LODConfig` | `bool EnableHairPhysics` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1479 |
| `Enabled` | `IKTarget` | `bool Enabled` | `YamaEngine/Character/DigitalHumanCreator.cs` | 710 |
| `EndEffectorBone` | `IKTarget` | `string EndEffectorBone` | `YamaEngine/Character/DigitalHumanCreator.cs` | 703 |
| `Equip` | `ClothingSystem` | `bool Equip(ClothingAsset asset)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1302 |
| `EquipClothing` | `DigitalHumanCreator` | `bool EquipClothing(ClothingAsset asset)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1857 |
| `EquippedItems` | `ClothingSystem` | `Dictionary<ClothingSlot, ClothingAsset> EquippedItems` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1287 |
| `Ethnicity` | `CharacterDNA` | `Ethnicity Ethnicity` | `YamaEngine/Character/DigitalHumanCreator.cs` | 115 |
| `EyeBagIntensity` | `FaceDNA` | `float EyeBagIntensity` | `YamaEngine/Character/DigitalHumanCreator.cs` | 232 |
| `EyeColor` | `SkinDNA` | `Vector3 EyeColor` | `YamaEngine/Character/DigitalHumanCreator.cs` | 535 |
| `EyeDepth` | `FaceDNA` | `float EyeDepth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 229 |
| `EyeHeight` | `FaceDNA` | `float EyeHeight` | `YamaEngine/Character/DigitalHumanCreator.cs` | 227 |
| `EyeMaterial` | `CharacterMaterialSet` | `MaterialInstance EyeMaterial` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1455 |
| `EyeSize` | `FaceDNA` | `float EyeSize` | `YamaEngine/Character/DigitalHumanCreator.cs` | 226 |
| `EyeSpacing` | `FaceDNA` | `float EyeSpacing` | `YamaEngine/Character/DigitalHumanCreator.cs` | 225 |
| `EyeTilt` | `FaceDNA` | `float EyeTilt` | `YamaEngine/Character/DigitalHumanCreator.cs` | 228 |
| `EyebrowDensity` | `HairDNA` | `float EyebrowDensity` | `YamaEngine/Character/DigitalHumanCreator.cs` | 555 |
| `EyelidCrease` | `FaceDNA` | `float EyelidCrease` | `YamaEngine/Character/DigitalHumanCreator.cs` | 233 |
| `Face` | `CharacterDNA` | `FaceDNA Face` | `YamaEngine/Character/DigitalHumanCreator.cs` | 119 |
| `FaceDepth` | `FaceDNA` | `float FaceDepth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 288 |
| `FaceHeight` | `FaceDNA` | `float FaceHeight` | `YamaEngine/Character/DigitalHumanCreator.cs` | 287 |
| `FaceWidth` | `FaceDNA` | `float FaceWidth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 286 |
| `FacialBlendShapes` | `LODConfig` | `int FacialBlendShapes` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1483 |
| `FacialRig` | `DigitalHumanCreator` | `FacialRig FacialRig` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1746 |
| `FacialRig` | `DigitalHumanInstance` | `FacialRig FacialRig` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1606 |
| `FacialRig` | `FacialRig` | `FacialRig()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 877 |
| `Find` | `DnaPresetLibrary` | `static DnaPreset? Find(string name)` | `YamaEngine/Character/CharacterDNA.cs` | 402 |
| `FindBone` | `BodyRig` | `BoneData? FindBone(string name)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 814 |
| `FindBoneIndex` | `BodyRig` | `int FindBoneIndex(string name)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 810 |
| `FitToBody` | `ClothingSystem` | `void FitToBody(BodyDNA body, BodyRig bodyRig)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1326 |
| `FootSize` | `BodyDNA` | `float FootSize` | `YamaEngine/Character/DigitalHumanCreator.cs` | 419 |
| `ForceLOD` | `LODManager` | `void ForceLOD(CharacterLOD lod)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1553 |
| `ForearmGirth` | `BodyDNA` | `float ForearmGirth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 439 |
| `ForearmMuscle` | `BodyDNA` | `float ForearmMuscle` | `YamaEngine/Character/DigitalHumanCreator.cs` | 425 |
| `ForeheadHeight` | `FaceDNA` | `float ForeheadHeight` | `YamaEngine/Character/DigitalHumanCreator.cs` | 274 |
| `ForeheadTilt` | `FaceDNA` | `float ForeheadTilt` | `YamaEngine/Character/DigitalHumanCreator.cs` | 276 |
| `ForeheadWidth` | `FaceDNA` | `float ForeheadWidth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 275 |
| `Freckles` | `SkinDNA` | `float Freckles` | `YamaEngine/Character/DigitalHumanCreator.cs` | 533 |
| `Friction` | `ClothSimulationParams` | `float Friction` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1275 |
| `GazeDirection` | `FacialRig` | `Vector2 GazeDirection` | `YamaEngine/Character/DigitalHumanCreator.cs` | 871 |
| `Gender` | `CharacterDNA` | `Gender Gender` | `YamaEngine/Character/DigitalHumanCreator.cs` | 113 |
| `GenerateStrands` | `HairGroomingSystem` | `void GenerateStrands(HairDNA hairDna, Vector3 headCenter, float headRadius)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1135 |
| `GetAllPresets` | `DnaPresetLibrary` | `static IReadOnlyList<DnaPreset> GetAllPresets()` | `YamaEngine/Character/CharacterDNA.cs` | 399 |
| `GetConfig` | `LODManager` | `LODConfig GetConfig(CharacterLOD lod)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1559 |
| `GetCurrentConfig` | `LODManager` | `LODConfig GetCurrentConfig()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1556 |
| `GetDefaultMappings` | `DnaMorphMap` | `static IReadOnlyList<DnaMorphMapping> GetDefaultMappings()` | `YamaEngine/Character/CharacterDNA.cs` | 121 |
| `GetGroup` | `ARKitBlendShapes` | `static string[] GetGroup(string group)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 619 |
| `GetStats` | `DigitalHumanCreator` | `string GetStats()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1953 |
| `GetSymmetricName` | `ARKitBlendShapes` | `static string GetSymmetricName(string name)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 616 |
| `GetTotalTriangleCount` | `ClothingSystem` | `int GetTotalTriangleCount()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1442 |
| `GetTotalVertexCount` | `ClothingSystem` | `int GetTotalVertexCount()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1440 |
| `GetWeight` | `ARKitBlendShapeRig` | `float GetWeight(string name)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 648 |
| `GluteSize` | `BodyDNA` | `float GluteSize` | `YamaEngine/Character/DigitalHumanCreator.cs` | 431 |
| `Gravity` | `ClothSimulationParams` | `Vector3 Gravity` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1279 |
| `Gravity` | `HairGroomingSystem` | `Vector3 Gravity` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1120 |
| `GrowthDirectionBias` | `ScalpRegion` | `Vector3 GrowthDirectionBias` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1076 |
| `GuideHairCount` | `HairGroomingSystem` | `int GuideHairCount` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1105 |
| `GustAmplitude` | `WindParameters` | `float GustAmplitude` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1086 |
| `GustFrequency` | `WindParameters` | `float GustFrequency` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1085 |
| `Hair` | `CharacterDNA` | `HairDNA Hair` | `YamaEngine/Character/DigitalHumanCreator.cs` | 125 |
| `HairGroomingSystem` | `HairGroomingSystem` | `HairGroomingSystem()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1125 |
| `HairMaterial` | `CharacterMaterialSet` | `MaterialInstance HairMaterial` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1456 |
| `HairStrandCount` | `LODConfig` | `int HairStrandCount` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1482 |
| `HairStylePreset` | `HairDNA` | `int HairStylePreset` | `YamaEngine/Character/DigitalHumanCreator.cs` | 553 |
| `HairSystem` | `DigitalHumanCreator` | `HairGroomingSystem HairSystem` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1749 |
| `HairSystem` | `DigitalHumanInstance` | `HairGroomingSystem HairSystem` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1607 |
| `HandSize` | `BodyDNA` | `float HandSize` | `YamaEngine/Character/DigitalHumanCreator.cs` | 418 |
| `HeadToBodyRatio` | `BodyDNA` | `float HeadToBodyRatio` | `YamaEngine/Character/DigitalHumanCreator.cs` | 413 |
| `Height` | `BodyDNA` | `float Height` | `YamaEngine/Character/DigitalHumanCreator.cs` | 411 |
| `Hemoglobin` | `SkinDNA` | `float Hemoglobin` | `YamaEngine/Character/DigitalHumanCreator.cs` | 528 |
| `HipGirth` | `BodyDNA` | `float HipGirth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 437 |
| `IKTargets` | `BodyRig` | `List<IKTarget> IKTargets` | `YamaEngine/Character/DigitalHumanCreator.cs` | 720 |
| `IOR` | `HairDNA` | `float IOR` | `YamaEngine/Character/DigitalHumanCreator.cs` | 552 |
| `Indices` | `ClothingAsset` | `List<int> Indices` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1263 |
| `Instantiate` | `DnaPreset` | `CharacterDNA Instantiate()` | `YamaEngine/Character/CharacterDNA.cs` | 385 |
| `Intensity` | `ExpressionPreset` | `float Intensity` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1028 |
| `InterpolationMultiplier` | `HairGroomingSystem` | `int InterpolationMultiplier` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1108 |
| `Invert` | `DnaMorphMapping` | `bool Invert` | `YamaEngine/Character/CharacterDNA.cs` | 38 |
| `JawAngle` | `FaceDNA` | `float JawAngle` | `YamaEngine/Character/DigitalHumanCreator.cs` | 266 |
| `JawWidth` | `FaceDNA` | `float JawWidth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 265 |
| `JawlineDefinition` | `FaceDNA` | `float JawlineDefinition` | `YamaEngine/Character/DigitalHumanCreator.cs` | 267 |
| `LODManager` | `DigitalHumanCreator` | `LODManager LODManager` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1758 |
| `LODManager` | `DigitalHumanInstance` | `LODManager LODManager` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1610 |
| `LODManager` | `LODManager` | `LODManager()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1529 |
| `LODTriangleCounts` | `DigitalHumanInstance` | `Dictionary<CharacterLOD, int> LODTriangleCounts` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1614 |
| `LatWidth` | `BodyDNA` | `float LatWidth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 428 |
| `Layer` | `ClothingAsset` | `ClothingLayer Layer` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1256 |
| `LegLength` | `BodyDNA` | `float LegLength` | `YamaEngine/Character/DigitalHumanCreator.cs` | 415 |
| `Length` | `HairDNA` | `float Length` | `YamaEngine/Character/DigitalHumanCreator.cs` | 547 |
| `Length` | `HairStrand` | `float Length` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1053 |
| `LengthFactor` | `ScalpRegion` | `float LengthFactor` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1075 |
| `Level` | `LODConfig` | `CharacterLOD Level` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1475 |
| `LipCupidBow` | `FaceDNA` | `float LipCupidBow` | `YamaEngine/Character/DigitalHumanCreator.cs` | 257 |
| `LipThickness` | `FaceDNA` | `float LipThickness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 252 |
| `Load` | `CharacterDNA` | `static CharacterDNA Load(string path)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 162 |
| `LoadPreset` | `DigitalHumanCreator` | `void LoadPreset(string path)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1944 |
| `LoadedAssets` | `ClothingSystem` | `List<ClothingAsset> LoadedAssets` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1290 |
| `LocalPosition` | `BoneData` | `Vector3 LocalPosition` | `YamaEngine/Character/DigitalHumanCreator.cs` | 688 |
| `LocalRotation` | `BoneData` | `Quaternion LocalRotation` | `YamaEngine/Character/DigitalHumanCreator.cs` | 689 |
| `LocalScale` | `BoneData` | `Vector3 LocalScale` | `YamaEngine/Character/DigitalHumanCreator.cs` | 690 |
| `LowerEyelidPosition` | `FaceDNA` | `float LowerEyelidPosition` | `YamaEngine/Character/DigitalHumanCreator.cs` | 231 |
| `LowerLipThickness` | `FaceDNA` | `float LowerLipThickness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 254 |
| `Materials` | `DigitalHumanCreator` | `CharacterMaterialSet Materials` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1755 |
| `Materials` | `DigitalHumanInstance` | `CharacterMaterialSet Materials` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1609 |
| `MaxHairStrands` | `LODManager` | `int MaxHairStrands` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1571 |
| `MaxRotation` | `BoneData` | `Vector3 MaxRotation` | `YamaEngine/Character/DigitalHumanCreator.cs` | 693 |
| `MaxTranslation` | `BoneData` | `Vector3 MaxTranslation` | `YamaEngine/Character/DigitalHumanCreator.cs` | 695 |
| `MaxTriangles` | `LODConfig` | `int MaxTriangles` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1476 |
| `MaxVertices` | `LODConfig` | `int MaxVertices` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1477 |
| `Melanin` | `SkinDNA` | `float Melanin` | `YamaEngine/Character/DigitalHumanCreator.cs` | 527 |
| `MeshSimplificationFactor` | `LODConfig` | `float MeshSimplificationFactor` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1484 |
| `Method` | `ClothSimulationParams` | `ClothIntegrationMethod Method` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1271 |
| `MicroExpressionNoise` | `FacialRig` | `float MicroExpressionNoise` | `YamaEngine/Character/DigitalHumanCreator.cs` | 868 |
| `MidfaceProtrusion` | `FaceDNA` | `float MidfaceProtrusion` | `YamaEngine/Character/DigitalHumanCreator.cs` | 289 |
| `MigrationNote` | `BodyRigSystem` | `static readonly string MigrationNote =` | `YamaEngine/Character/BodyRigSystem.cs` | 20 |
| `MigrationNote` | `ClothingSystemLegacy` | `static readonly string MigrationNote =` | `YamaEngine/Character/ClothingSystem.cs` | 24 |
| `MigrationNote` | `FacialRigSystem` | `static readonly string MigrationNote =` | `YamaEngine/Character/FacialRigSystem.cs` | 20 |
| `MigrationNote` | `HairGroomingSystemLegacy` | `static readonly string MigrationNote =` | `YamaEngine/Character/HairGroomingSystem.cs` | 20 |
| `MinRotation` | `BoneData` | `Vector3 MinRotation` | `YamaEngine/Character/DigitalHumanCreator.cs` | 692 |
| `MinTranslation` | `BoneData` | `Vector3 MinTranslation` | `YamaEngine/Character/DigitalHumanCreator.cs` | 694 |
| `MouthCornerHeight` | `FaceDNA` | `float MouthCornerHeight` | `YamaEngine/Character/DigitalHumanCreator.cs` | 256 |
| `MouthProtrusion` | `FaceDNA` | `float MouthProtrusion` | `YamaEngine/Character/DigitalHumanCreator.cs` | 258 |
| `MouthWidth` | `FaceDNA` | `float MouthWidth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 255 |
| `MuscleMass` | `BodyDNA` | `float MuscleMass` | `YamaEngine/Character/DigitalHumanCreator.cs` | 421 |
| `Name` | `BoneData` | `string Name` | `YamaEngine/Character/DigitalHumanCreator.cs` | 686 |
| `Name` | `CharacterDNA` | `string Name` | `YamaEngine/Character/DigitalHumanCreator.cs` | 111 |
| `Name` | `ClothingAsset` | `string Name` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1254 |
| `Name` | `DigitalHumanInstance` | `string Name` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1603 |
| `Name` | `DnaPreset` | `string Name` | `YamaEngine/Character/CharacterDNA.cs` | 380 |
| `Name` | `ExpressionPreset` | `string Name` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1025 |
| `Name` | `IKTarget` | `string Name` | `YamaEngine/Character/DigitalHumanCreator.cs` | 701 |
| `Name` | `ScalpRegion` | `string Name` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1071 |
| `Names` | `ARKitBlendShapes` | `static readonly string[] Names = new[]` | `YamaEngine/Character/DigitalHumanCreator.cs` | 567 |
| `NeckGirth` | `BodyDNA` | `float NeckGirth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 442 |
| `NeckLength` | `BodyDNA` | `float NeckLength` | `YamaEngine/Character/DigitalHumanCreator.cs` | 417 |
| `NeedsClothPhysics` | `LODManager` | `bool NeedsClothPhysics` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1565 |
| `NeedsFacialRig` | `LODManager` | `bool NeedsFacialRig` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1568 |
| `NeedsHairPhysics` | `LODManager` | `bool NeedsHairPhysics` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1562 |
| `NoseBridgeCurve` | `FaceDNA` | `float NoseBridgeCurve` | `YamaEngine/Character/DigitalHumanCreator.cs` | 249 |
| `NoseBridgeHeight` | `FaceDNA` | `float NoseBridgeHeight` | `YamaEngine/Character/DigitalHumanCreator.cs` | 242 |
| `NoseBridgeWidth` | `FaceDNA` | `float NoseBridgeWidth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 243 |
| `NoseLength` | `FaceDNA` | `float NoseLength` | `YamaEngine/Character/DigitalHumanCreator.cs` | 250 |
| `NoseTipAngle` | `FaceDNA` | `float NoseTipAngle` | `YamaEngine/Character/DigitalHumanCreator.cs` | 245 |
| `NoseTipLength` | `FaceDNA` | `float NoseTipLength` | `YamaEngine/Character/DigitalHumanCreator.cs` | 244 |
| `NoseTipSize` | `FaceDNA` | `float NoseTipSize` | `YamaEngine/Character/DigitalHumanCreator.cs` | 247 |
| `NostrilVisibility` | `FaceDNA` | `float NostrilVisibility` | `YamaEngine/Character/DigitalHumanCreator.cs` | 248 |
| `NostrilWidth` | `FaceDNA` | `float NostrilWidth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 246 |
| `Offset` | `DnaMorphMapping` | `float Offset` | `YamaEngine/Character/CharacterDNA.cs` | 42 |
| `Oiliness` | `SkinDNA` | `float Oiliness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 531 |
| `OnComplete` | `DigitalHumanAssembly` | `event Action<DigitalHumanInstance>? OnComplete` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1635 |
| `OnFailed` | `DigitalHumanAssembly` | `event Action<Exception>? OnFailed` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1638 |
| `OnProgress` | `DigitalHumanAssembly` | `event AssemblyProgressCallback? OnProgress` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1632 |
| `Opacity` | `HairStrand` | `float Opacity` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1065 |
| `ParameterCount` | `BodyDNA` | `int ParameterCount` | `YamaEngine/Character/DigitalHumanCreator.cs` | 520 |
| `ParameterCount` | `FaceDNA` | `int ParameterCount` | `YamaEngine/Character/DigitalHumanCreator.cs` | 402 |
| `ParentIndex` | `BoneData` | `int ParentIndex` | `YamaEngine/Character/DigitalHumanCreator.cs` | 687 |
| `PectoralSize` | `BodyDNA` | `float PectoralSize` | `YamaEngine/Character/DigitalHumanCreator.cs` | 426 |
| `PelvisWidth` | `BodyDNA` | `float PelvisWidth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 446 |
| `PhiltrumLength` | `FaceDNA` | `float PhiltrumLength` | `YamaEngine/Character/DigitalHumanCreator.cs` | 259 |
| `PhiltrumWidth` | `FaceDNA` | `float PhiltrumWidth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 260 |
| `PhysicsMode` | `HairGroomingSystem` | `HairPhysicsMode PhysicsMode` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1099 |
| `PinConstraints` | `ClothingAsset` | `Dictionary<int, float> PinConstraints` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1265 |
| `PoleVectorAngle` | `IKTarget` | `float PoleVectorAngle` | `YamaEngine/Character/DigitalHumanCreator.cs` | 707 |
| `PoleVectorDirection` | `IKTarget` | `Vector3 PoleVectorDirection` | `YamaEngine/Character/DigitalHumanCreator.cs` | 708 |
| `PoreVisibility` | `SkinDNA` | `float PoreVisibility` | `YamaEngine/Character/DigitalHumanCreator.cs` | 534 |
| `PrimaryColor` | `ClothingColorScheme` | `Vector3 PrimaryColor` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1246 |
| `QuadricepSize` | `BodyDNA` | `float QuadricepSize` | `YamaEngine/Character/DigitalHumanCreator.cs` | 429 |
| `Randomize` | `DigitalHumanCreator` | `void Randomize()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1898 |
| `RandomizeAdvanced` | `CharacterDNAExtensions` | `static void RandomizeAdvanced(CharacterDNA dna, int seed = -1)` | `YamaEngine/Character/CharacterDNA.cs` | 273 |
| `RegenerateHair` | `DigitalHumanCreator` | `void RegenerateHair()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1870 |
| `Reset` | `ARKitBlendShapeRig` | `void Reset()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 658 |
| `RootColor` | `HairDNA` | `Vector3 RootColor` | `YamaEngine/Character/DigitalHumanCreator.cs` | 543 |
| `RootColor` | `HairStrand` | `Vector3 RootColor` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1061 |
| `RootNormal` | `HairStrand` | `Vector3 RootNormal` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1051 |
| `RootPosition` | `HairStrand` | `Vector3 RootPosition` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1049 |
| `Roughness` | `HairDNA` | `float Roughness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 549 |
| `Roughness` | `HairStrand` | `float Roughness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1059 |
| `Roughness` | `SkinDNA` | `float Roughness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 532 |
| `Save` | `CharacterDNA` | `void Save(string path)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 155 |
| `SavePreset` | `DigitalHumanCreator` | `void SavePreset(string path)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1941 |
| `Scale` | `DnaMorphMapping` | `float Scale` | `YamaEngine/Character/CharacterDNA.cs` | 40 |
| `ScalpRegions` | `HairGroomingSystem` | `List<ScalpRegion> ScalpRegions` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1096 |
| `ScreenSize` | `LODConfig` | `float ScreenSize` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1478 |
| `SecondaryColor` | `ClothingColorScheme` | `Vector3 SecondaryColor` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1247 |
| `SelectLOD` | `LODManager` | `CharacterLOD SelectLOD(float screenSizeRatio)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1536 |
| `SelfCollisionDistance` | `ClothSimulationParams` | `float SelfCollisionDistance` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1278 |
| `SetBodyGene` | `DigitalHumanCreator` | `void SetBodyGene(string paramName, float value)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1787 |
| `SetEmotion` | `DigitalHumanCreator` | `void SetEmotion(EmotionType emotion, float weight = 1f)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1837 |
| `SetEmotion` | `FacialRig` | `void SetEmotion(EmotionType emotion, float weight = 1f)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 891 |
| `SetEyeColor` | `DigitalHumanCreator` | `void SetEyeColor(Vector3 color)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1802 |
| `SetFaceGene` | `DigitalHumanCreator` | `void SetFaceGene(string paramName, float value)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1779 |
| `SetGaze` | `DigitalHumanCreator` | `void SetGaze(float horizontal, float vertical)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1849 |
| `SetGaze` | `FacialRig` | `void SetGaze(float horizontal, float vertical)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 912 |
| `SetHairColor` | `DigitalHumanCreator` | `void SetHairColor(Vector3 rootColor, Vector3 tipColor)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1809 |
| `SetHeight` | `DigitalHumanCreator` | `void SetHeight(float heightCm)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1817 |
| `SetSkinColor` | `DigitalHumanCreator` | `void SetSkinColor(Vector3 color)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1795 |
| `SetWeight` | `ARKitBlendShapeRig` | `void SetWeight(string name, float weight)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 642 |
| `SetWeight` | `DigitalHumanCreator` | `void SetWeight(float weightKg)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1824 |
| `SetWeightSymmetric` | `ARKitBlendShapeRig` | `void SetWeightSymmetric(string name, float weight)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 651 |
| `ShoulderRoll` | `BodyDNA` | `float ShoulderRoll` | `YamaEngine/Character/DigitalHumanCreator.cs` | 448 |
| `ShoulderWidth` | `BodyDNA` | `float ShoulderWidth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 434 |
| `SimParams` | `ClothingSystem` | `ClothSimulationParams SimParams` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1293 |
| `Simulate` | `ClothingSystem` | `void Simulate(float deltaTime)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1358 |
| `Simulate` | `HairGroomingSystem` | `void Simulate(float deltaTime)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1194 |
| `SimulationEnabled` | `ClothingSystem` | `bool SimulationEnabled` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1296 |
| `Skin` | `CharacterDNA` | `SkinDNA Skin` | `YamaEngine/Character/DigitalHumanCreator.cs` | 123 |
| `SkinColor` | `SkinDNA` | `Vector3 SkinColor` | `YamaEngine/Character/DigitalHumanCreator.cs` | 526 |
| `SkinMaterial` | `CharacterMaterialSet` | `MaterialInstance SkinMaterial` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1454 |
| `SkullLength` | `FaceDNA` | `float SkullLength` | `YamaEngine/Character/DigitalHumanCreator.cs` | 279 |
| `SkullWidth` | `FaceDNA` | `float SkullWidth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 278 |
| `Slot` | `ClothingAsset` | `ClothingSlot Slot` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1255 |
| `SolverIterations` | `ClothSimulationParams` | `int SolverIterations` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1276 |
| `SpecularColor` | `HairDNA` | `Vector3 SpecularColor` | `YamaEngine/Character/DigitalHumanCreator.cs` | 545 |
| `SpineCurvature` | `BodyDNA` | `float SpineCurvature` | `YamaEngine/Character/DigitalHumanCreator.cs` | 447 |
| `SpringStiffness` | `HairGroomingSystem` | `float SpringStiffness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1114 |
| `SssColor` | `SkinDNA` | `Vector3 SssColor` | `YamaEngine/Character/DigitalHumanCreator.cs` | 530 |
| `SssRadius` | `SkinDNA` | `float SssRadius` | `YamaEngine/Character/DigitalHumanCreator.cs` | 529 |
| `Status` | `DigitalHumanInstance` | `AssemblyStage Status` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1611 |
| `Stiffness` | `ClothSimulationParams` | `float Stiffness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1272 |
| `Strands` | `HairGroomingSystem` | `List<HairStrand> Strands` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1093 |
| `SymmetricEditing` | `DigitalHumanCreator` | `bool SymmetricEditing` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1764 |
| `TargetPosition` | `IKTarget` | `Vector3 TargetPosition` | `YamaEngine/Character/DigitalHumanCreator.cs` | 705 |
| `TargetRotation` | `IKTarget` | `Quaternion TargetRotation` | `YamaEngine/Character/DigitalHumanCreator.cs` | 706 |
| `TempleWidth` | `FaceDNA` | `float TempleWidth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 277 |
| `Thickness` | `HairDNA` | `float Thickness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 550 |
| `ThighGirth` | `BodyDNA` | `float ThighGirth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 440 |
| `TimeStep` | `HairGroomingSystem` | `float TimeStep` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1111 |
| `TipColor` | `HairDNA` | `Vector3 TipColor` | `YamaEngine/Character/DigitalHumanCreator.cs` | 544 |
| `TipColor` | `HairStrand` | `Vector3 TipColor` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1063 |
| `ToBlendShapeWeights` | `DnaMorphMap` | `static Dictionary<string, float> ToBlendShapeWeights(CharacterDNA dna)` | `YamaEngine/Character/CharacterDNA.cs` | 126 |
| `TorsoLength` | `BodyDNA` | `float TorsoLength` | `YamaEngine/Character/DigitalHumanCreator.cs` | 416 |
| `TransitionEmotion` | `DigitalHumanCreator` | `void TransitionEmotion(EmotionType from, EmotionType to, float t)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1843 |
| `TransitionEmotion` | `FacialRig` | `void TransitionEmotion(EmotionType from, EmotionType to, float t)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 901 |
| `TrapeziusSize` | `BodyDNA` | `float TrapeziusSize` | `YamaEngine/Character/DigitalHumanCreator.cs` | 432 |
| `TriangleCount` | `ClothingAsset` | `int TriangleCount` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1258 |
| `Turbulence` | `WindParameters` | `float Turbulence` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1084 |
| `UVMax` | `ScalpRegion` | `Vector2 UVMax` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1073 |
| `UVMin` | `ScalpRegion` | `Vector2 UVMin` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1072 |
| `Unequip` | `ClothingSystem` | `bool Unequip(ClothingSlot slot)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1320 |
| `UnequipClothing` | `DigitalHumanCreator` | `bool UnequipClothing(ClothingSlot slot)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1865 |
| `Update` | `DigitalHumanCreator` | `void Update(float deltaTime)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1880 |
| `Update` | `FacialRig` | `void Update(float deltaTime)` | `YamaEngine/Character/DigitalHumanCreator.cs` | 920 |
| `UpperArmGirth` | `BodyDNA` | `float UpperArmGirth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 438 |
| `UpperEyelidPosition` | `FaceDNA` | `float UpperEyelidPosition` | `YamaEngine/Character/DigitalHumanCreator.cs` | 230 |
| `UpperLipThickness` | `FaceDNA` | `float UpperLipThickness` | `YamaEngine/Character/DigitalHumanCreator.cs` | 253 |
| `Version` | `CharacterDNA` | `int Version` | `YamaEngine/Character/DigitalHumanCreator.cs` | 127 |
| `VertexCount` | `ClothingAsset` | `int VertexCount` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1257 |
| `Vertices` | `ClothingAsset` | `List<Vector3> Vertices` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1261 |
| `WaistGirth` | `BodyDNA` | `float WaistGirth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 436 |
| `Weight` | `BodyDNA` | `float Weight` | `YamaEngine/Character/DigitalHumanCreator.cs` | 412 |
| `Weight` | `IKTarget` | `float Weight` | `YamaEngine/Character/DigitalHumanCreator.cs` | 709 |
| `Weights` | `ARKitBlendShapeRig` | `Dictionary<string, float> Weights` | `YamaEngine/Character/DigitalHumanCreator.cs` | 635 |
| `Weights` | `ExpressionPreset` | `Dictionary<string, float> Weights` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1027 |
| `Width` | `HairStrand` | `float Width` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1055 |
| `Wind` | `ClothSimulationParams` | `WindParameters? Wind` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1280 |
| `Wind` | `HairGroomingSystem` | `WindParameters Wind` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1102 |
| `WindDirection` | `WindParameters` | `Vector3 WindDirection` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1082 |
| `WindStrength` | `WindParameters` | `float WindStrength` | `YamaEngine/Character/DigitalHumanCreator.cs` | 1083 |
| `WristGirth` | `BodyDNA` | `float WristGirth` | `YamaEngine/Character/DigitalHumanCreator.cs` | 443 |
| `new` | `ARKitBlendShapes` | `static readonly Dictionary<string, string> SymmetryPairs = new()` | `YamaEngine/Character/DigitalHumanCreator.cs` | 594 |
