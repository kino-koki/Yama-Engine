# 签名倒排索引 · `YamaEngine.Physics.Advanced`

> 145 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 145 |
| 不同成员名 | 102 |
| 涉及类型 | 17 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Acceleration` | `SoftBodyParticle` | `Vector3 Acceleration` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 545 |
| `AirResistance` | `ClothPhysicsSettings` | `float AirResistance` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 704 |
| `AirResistance` | `SoftBodyPhysicsSettings` | `float AirResistance` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 618 |
| `AngularVelocity` | `Debris` | `Vector3 AngularVelocity` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 372 |
| `AngularVelocity` | `Fragment` | `Vector3 AngularVelocity` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 344 |
| `ApplyForce` | `ClothSimulator` | `void ApplyForce(Vector3 force, Vector3 center, float radius)` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 577 |
| `ApplyImpact` | `DestructionSimulator` | `void ApplyImpact(Vector3 point, Vector3 force)` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 88 |
| `ApplyImpulse` | `SoftBodySimulator` | `void ApplyImpulse(Vector3 impulse, Vector3 point)` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 525 |
| `BendDamping` | `ClothPhysicsSettings` | `float BendDamping` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 701 |
| `BendStiffness` | `ClothPhysicsSettings` | `float BendStiffness` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 688 |
| `Center` | `CollisionSphere` | `Vector3 Center` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 587 |
| `Center` | `DestructibleBody` | `Vector3 Center` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 331 |
| `ClothSimulator` | `ClothSimulator` | `ClothSimulator(int width, int height, float spacing, ClothPhysicsSettings? settings = null)` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 35 |
| `CollisionMargin` | `ClothPhysicsSettings` | `float CollisionMargin` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 731 |
| `CollisionPlane` | `ClothPhysicsSettings` | `Vector4? CollisionPlane` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 728 |
| `CollisionPlane` | `SoftBodyPhysicsSettings` | `Vector4? CollisionPlane` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 625 |
| `CollisionSphere` | `SoftBodyPhysicsSettings` | `CollisionSphere? CollisionSphere` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 628 |
| `Concrete` | `DestructionMaterial` | `static DestructionMaterial Concrete` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 422 |
| `ConstraintIterations` | `ClothPhysicsSettings` | `int ConstraintIterations` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 724 |
| `ConstraintIterations` | `SoftBodyPhysicsSettings` | `int ConstraintIterations` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 641 |
| `Cotton` | `ClothPhysicsSettings` | `static ClothPhysicsSettings Cotton` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 765 |
| `CrossSectionArea` | `DestructionMaterial` | `float CrossSectionArea` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 402 |
| `CurrentVolume` | `SoftBodySimulator` | `float CurrentVolume` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 31 |
| `Damping` | `ClothPhysicsSettings` | `float Damping` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 692 |
| `Damping` | `SoftBodyPhysicsSettings` | `float Damping` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 621 |
| `Damping` | `SpringConstraint` | `float Damping` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 635 |
| `DebrisCount` | `DestructionSimulator` | `int DebrisCount` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 24 |
| `DebrisPerStress` | `DestructionPhysicsSettings` | `float DebrisPerStress` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 471 |
| `Density` | `DestructionMaterial` | `float Density` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 396 |
| `DespawnHeight` | `DestructionPhysicsSettings` | `float DespawnHeight` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 480 |
| `DestructionSimulator` | `DestructionSimulator` | `DestructionSimulator(DestructibleBody body, DestructionPhysicsSettings? settings = null)` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 26 |
| `DistanceStiffness` | `SoftBodyPhysicsSettings` | `float DistanceStiffness` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 602 |
| `ElasticModulus` | `DestructionMaterial` | `float ElasticModulus` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 399 |
| `EnableFragmentCollisions` | `DestructionPhysicsSettings` | `bool EnableFragmentCollisions` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 483 |
| `EnableSelfCollision` | `ClothPhysicsSettings` | `bool EnableSelfCollision` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 737 |
| `EnableVelocityDamping` | `ClothPhysicsSettings` | `bool EnableVelocityDamping` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 740 |
| `FixTopEdge` | `ClothPhysicsSettings` | `bool FixTopEdge` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 744 |
| `Flesh` | `SoftBodyPhysicsSettings` | `static SoftBodyPhysicsSettings Flesh` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 677 |
| `FragmentCount` | `DestructionSimulator` | `int FragmentCount` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 23 |
| `GetCentroid` | `SoftBodySimulator` | `Vector3 GetCentroid()` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 486 |
| `GetDebris` | `DestructionSimulator` | `Debris GetDebris(int index)` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 320 |
| `GetDeformationRatio` | `SoftBodySimulator` | `float GetDeformationRatio()` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 517 |
| `GetFragment` | `DestructionSimulator` | `Fragment GetFragment(int index)` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 312 |
| `GetParticle` | `ClothSimulator` | `ClothParticle GetParticle(int x, int y)` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 561 |
| `GetParticle` | `ClothSimulator` | `ClothParticle GetParticle(int index)` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 569 |
| `GetParticle` | `SoftBodySimulator` | `SoftBodyParticle GetParticle(int index)` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 478 |
| `GetTotalKineticEnergy` | `ClothSimulator` | `float GetTotalKineticEnergy()` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 597 |
| `GetTotalKineticEnergy` | `SoftBodySimulator` | `float GetTotalKineticEnergy()` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 501 |
| `Glass` | `DestructionMaterial` | `static DestructionMaterial Glass` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 434 |
| `GroundFriction` | `DestructionPhysicsSettings` | `float GroundFriction` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 468 |
| `Height` | `ClothSimulator` | `int Height` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 32 |
| `ImpulseResponse` | `SoftBodyPhysicsSettings` | `float ImpulseResponse` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 634 |
| `InitialPressure` | `SoftBodyPhysicsSettings` | `float InitialPressure` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 611 |
| `InitialTemperature` | `ClothPhysicsSettings` | `float InitialTemperature` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 747 |
| `InitializeAsSphere` | `SoftBodySimulator` | `void InitializeAsSphere(Vector3 center, float radius)` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 55 |
| `IsPinned` | `ClothParticle` | `bool IsPinned` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 621 |
| `Jelly` | `SoftBodyPhysicsSettings` | `static SoftBodyPhysicsSettings Jelly` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 649 |
| `Leather` | `ClothPhysicsSettings` | `static ClothPhysicsSettings Leather` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 778 |
| `Mass` | `ClothParticle` | `float Mass` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 620 |
| `Mass` | `DestructibleBody` | `float Mass` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 333 |
| `Mass` | `Fragment` | `float Mass` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 345 |
| `Mass` | `SoftBodyParticle` | `float Mass` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 546 |
| `MassPerParticle` | `ClothPhysicsSettings` | `float MassPerParticle` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 678 |
| `MassPerParticle` | `SoftBodyPhysicsSettings` | `float MassPerParticle` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 598 |
| `Material` | `DestructibleBody` | `DestructionMaterial Material` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 334 |
| `Material` | `Fragment` | `DestructionMaterial Material` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 347 |
| `MaxDebrisSize` | `DestructionPhysicsSettings` | `float MaxDebrisSize` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 477 |
| `MaxTimeStep` | `ClothPhysicsSettings` | `float MaxTimeStep` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 721 |
| `MaxTimeStep` | `DestructionPhysicsSettings` | `float MaxTimeStep` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 462 |
| `MaxTimeStep` | `SoftBodyPhysicsSettings` | `float MaxTimeStep` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 638 |
| `MinDebrisSize` | `DestructionPhysicsSettings` | `float MinDebrisSize` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 474 |
| `Normal` | `ClothParticle` | `Vector3 Normal` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 618 |
| `OnDestruction` | `DestructionPhysicsSettings` | `Action<DestructibleBody, System.Collections.Generic.List<Fragment>, System.Collections.Generic.List<Debris>>? OnDestruction` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 489 |
| `ParticleA` | `DistanceConstraint` | `int ParticleA` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 555 |
| `ParticleA` | `SpringConstraint` | `int ParticleA` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 631 |
| `ParticleB` | `DistanceConstraint` | `int ParticleB` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 556 |
| `ParticleB` | `SpringConstraint` | `int ParticleB` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 632 |
| `ParticleCount` | `ClothSimulator` | `int ParticleCount` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 29 |
| `ParticleCount` | `SoftBodySimulator` | `int ParticleCount` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 30 |
| `Particles` | `PressureConstraint` | `int[] Particles` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 576 |
| `Particles` | `VolumeConstraint` | `int[] Particles` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 566 |
| `PinCorner` | `ClothSimulator` | `void PinCorner(ClothCorner corner, bool pin)` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 244 |
| `PinEdge` | `ClothSimulator` | `void PinEdge(int x, int y, bool pin)` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 211 |
| `PinEdge` | `ClothSimulator` | `void PinEdge(ClothEdge edge, bool pin)` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 222 |
| `Position` | `ClothParticle` | `Vector3 Position` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 616 |
| `Position` | `Debris` | `Vector3 Position` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 368 |
| `Position` | `Fragment` | `Vector3 Position` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 342 |
| `Position` | `SoftBodyParticle` | `Vector3 Position` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 542 |
| `Pressure` | `PressureConstraint` | `float Pressure` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 578 |
| `Pressure` | `SoftBodySimulator` | `float Pressure` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 33 |
| `PressureResponse` | `SoftBodyPhysicsSettings` | `float PressureResponse` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 644 |
| `PressureStiffness` | `SoftBodyPhysicsSettings` | `float PressureStiffness` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 608 |
| `PreviousPosition` | `ClothParticle` | `Vector3 PreviousPosition` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 617 |
| `PreviousPosition` | `SoftBodyParticle` | `Vector3 PreviousPosition` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 543 |
| `Radius` | `CollisionSphere` | `float Radius` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 588 |
| `Radius` | `DestructibleBody` | `float Radius` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 332 |
| `Radius` | `Fragment` | `float Radius` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 346 |
| `Radius` | `SoftBodyParticle` | `float Radius` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 547 |
| `Random` | `DestructionPhysicsSettings` | `Random Random` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 486 |
| `RestLength` | `DistanceConstraint` | `float RestLength` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 557 |
| `RestLength` | `SpringConstraint` | `float RestLength` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 633 |
| `RestVolume` | `PressureConstraint` | `float RestVolume` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 577 |
| `RestVolume` | `SoftBodySimulator` | `float RestVolume` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 32 |
| `RestVolume` | `VolumeConstraint` | `float RestVolume` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 567 |
| `Restitution` | `DestructionMaterial` | `float Restitution` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 405 |
| `Restitution` | `DestructionPhysicsSettings` | `float Restitution` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 465 |
| `Restitution` | `SoftBodyPhysicsSettings` | `float Restitution` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 631 |
| `Rotation` | `Debris` | `Vector3 Rotation` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 371 |
| `Rubber` | `SoftBodyPhysicsSettings` | `static SoftBodyPhysicsSettings Rubber` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 663 |
| `SelfCollisionMargin` | `ClothPhysicsSettings` | `float SelfCollisionMargin` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 734 |
| `ShearDamping` | `ClothPhysicsSettings` | `float ShearDamping` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 698 |
| `ShearStiffness` | `ClothPhysicsSettings` | `float ShearStiffness` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 685 |
| `Silk` | `ClothPhysicsSettings` | `static ClothPhysicsSettings Silk` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 752 |
| `Size` | `Debris` | `float Size` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 370 |
| `SoftBodySimulator` | `SoftBodySimulator` | `SoftBodySimulator(int particleCount, float radius, SoftBodyPhysicsSettings? settings = null)` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 35 |
| `Spacing` | `ClothSimulator` | `float Spacing` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 33 |
| `SpringCount` | `ClothSimulator` | `int SpringCount` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 30 |
| `Steel` | `DestructionMaterial` | `static DestructionMaterial Steel` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 446 |
| `Step` | `ClothSimulator` | `void Step(float deltaTime)` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 266 |
| `Step` | `DestructionSimulator` | `void Step(float deltaTime)` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 37 |
| `Step` | `SoftBodySimulator` | `void Step(float deltaTime)` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 237 |
| `Stiffness` | `DistanceConstraint` | `float Stiffness` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 558 |
| `Stiffness` | `PressureConstraint` | `float Stiffness` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 579 |
| `Stiffness` | `SpringConstraint` | `float Stiffness` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 634 |
| `Stiffness` | `VolumeConstraint` | `float Stiffness` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 568 |
| `Strength` | `DestructionMaterial` | `float Strength` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 393 |
| `StructuralDamping` | `ClothPhysicsSettings` | `float StructuralDamping` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 695 |
| `StructuralStiffness` | `ClothPhysicsSettings` | `float StructuralStiffness` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 682 |
| `SurfaceTension` | `SoftBodyPhysicsSettings` | `float SurfaceTension` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 615 |
| `Temperature` | `ClothParticle` | `float Temperature` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 623 |
| `TurbulenceFrequency` | `ClothPhysicsSettings` | `float TurbulenceFrequency` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 714 |
| `TurbulenceIntensity` | `ClothPhysicsSettings` | `float TurbulenceIntensity` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 717 |
| `Type` | `SpringConstraint` | `SpringType Type` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 636 |
| `UV` | `ClothParticle` | `Vector2 UV` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 619 |
| `Update` | `Debris` | `void Update(float deltaTime, Vector3 gravity)` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 374 |
| `Update` | `Fragment` | `void Update(float deltaTime, Vector3 gravity)` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 349 |
| `Velocity` | `Debris` | `Vector3 Velocity` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 369 |
| `Velocity` | `Fragment` | `Vector3 Velocity` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 343 |
| `Velocity` | `SoftBodyParticle` | `Vector3 Velocity` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 544 |
| `VolumeStiffness` | `SoftBodyPhysicsSettings` | `float VolumeStiffness` | `YamaEngine/Physics/Advanced/SoftBodySimulator.cs` | 605 |
| `Width` | `ClothSimulator` | `int Width` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 31 |
| `WindDirection` | `ClothPhysicsSettings` | `Vector3 WindDirection` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 708 |
| `WindStrength` | `ClothPhysicsSettings` | `float WindStrength` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 711 |
| `Wood` | `DestructionMaterial` | `static DestructionMaterial Wood` | `YamaEngine/Physics/Advanced/DestructionSimulator.cs` | 410 |
| `存储加速度用于Verlet积分` | `ClothParticle` | `Vector3 Acceleration; // 存储加速度用于Verlet积分` | `YamaEngine/Physics/Advanced/ClothSimulator.cs` | 622 |
