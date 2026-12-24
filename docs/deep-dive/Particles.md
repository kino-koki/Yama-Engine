# 深度说明 · Particles

> 由源码静态抽取的结构画像：文件构成、类型分布、依赖面、复杂度与接线线索。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 16 |
| 类型声明 | 274 |
| 公开/受保护成员 | 1824 |
| 源码行数 | 15671 |
| 命名空间 | 1 |
| 外部 using 命名空间 | 8 |
| 平均成员/类型 | 6.66 |

---

## 结构画像

本组共 274 个类型声明，类型形态分布：`class` 186、`enum` 44、`struct` 42、`interface` 2。
公开/受保护成员 1824 个，平均每个类型 6.66 个。
命名空间分布：`YamaEngine.Particles` 274。

## 文件清单（按行数降序）

| 源文件 | 行数 | 类型数 | 成员数 |
| --- | ---: | ---: | ---: |
| `YamaEngine/Particles/FlowVFXSystem.cs` | 2019 | 17 | 186 |
| `YamaEngine/Particles/GPUParticleCompute.cs` | 1957 | 16 | 128 |
| `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1327 | 27 | 232 |
| `YamaEngine/Particles/GPUParticleSystem.cs` | 1232 | 16 | 126 |
| `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1190 | 39 | 202 |
| `YamaEngine/Particles/ParticleModules.cs` | 1023 | 22 | 164 |
| `YamaEngine/Particles/FlowVFXDataChannel.cs` | 970 | 17 | 100 |
| `YamaEngine/Particles/FlowVFXScript.cs` | 967 | 36 | 122 |
| `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 937 | 18 | 96 |
| `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 923 | 18 | 92 |
| `YamaEngine/Particles/ParticleBeamSystem.cs` | 858 | 13 | 100 |
| `YamaEngine/Particles/FlowVFXScriptReal.cs` | 615 | 7 | 49 |
| `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 526 | 4 | 51 |
| `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 469 | 6 | 48 |
| `YamaEngine/Particles/ParticleSystem.cs` | 468 | 17 | 116 |
| `YamaEngine/Particles/EcsParticleBridge.cs` | 190 | 1 | 12 |

## 行数最高的十个文件

- `YamaEngine/Particles/FlowVFXSystem.cs` — 2019 行
- `YamaEngine/Particles/GPUParticleCompute.cs` — 1957 行
- `YamaEngine/Particles/FlowVFXParticleSystem.cs` — 1327 行
- `YamaEngine/Particles/GPUParticleSystem.cs` — 1232 行
- `YamaEngine/Particles/FlowVFXModulesReal.cs` — 1190 行
- `YamaEngine/Particles/ParticleModules.cs` — 1023 行
- `YamaEngine/Particles/FlowVFXDataChannel.cs` — 970 行
- `YamaEngine/Particles/FlowVFXScript.cs` — 967 行
- `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` — 937 行
- `YamaEngine/Particles/FlowVFXEmitterReal.cs` — 923 行

## 外部依赖面（using 命名空间，按出现次数）

| 命名空间 | 出现次数 |
| --- | ---: |
| `System.Collections.Generic` | 274 |
| `System.Numerics` | 274 |
| `System.Runtime.InteropServices` | 151 |
| `YamaEngine.RHI` | 151 |
| `System.Globalization` | 36 |
| `System.Text` | 36 |
| `YamaEngine.ECS` | 18 |
| `YamaEngine.VFX` | 17 |

## 关键符号引用计数

下表为源码文本中关键符号的出现次数（含声明、注释与字符串），只作接线线索，不等于运行时已调用。

| 符号 | 出现次数 |
| --- | ---: |
| `EntityComponentSystem` | 5 |

## 类型清单（按源文件顺序）

完整成员签名见 `../api/by-subsystem/Particles.md`。

| 类型 | 类别 | 成员数 | 源文件 | 行 |
| --- | --- | ---: | --- | ---: |
| `EcsParticleBridge` | `class` | 12 | `YamaEngine/Particles/EcsParticleBridge.cs` | 25 |
| `DataChannelType` | `enum` | 0 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 45 |
| `DataChannelElement` | `struct` | 8 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 64 |
| `DataChannelCounter` | `struct` | 5 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 100 |
| `IDataChannel` | `interface` | 0 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 123 |
| `DataChannelBuffer` | `class` | 8 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 163 |
| `DataChannelReader` | `class` | 8 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 229 |
| `DataChannelWriter` | `class` | 8 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 276 |
| `FlowVFXDataChannel` | `class` | 20 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 341 |
| `ParticleDataChannelBridge` | `class` | 2 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 538 |
| `FlowVFXDataChannel` | `class` | 4 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 594 |
| `GPUParticle` | `struct` | 0 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 616 |
| `DataChannelElement` | `struct` | 0 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 618 |
| `DataChannelComponent` | `struct` | 6 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 708 |
| `DataChannelPumpSystem` | `class` | 3 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 736 |
| `FlowVFXDataChannelManager` | `class` | 14 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 762 |
| `PresetDataChannels` | `class` | 13 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 882 |
| `DataChannelVectorExt` | `class` | 1 | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 965 |
| `DIDataInterfaceType` | `enum` | 0 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 28 |
| `FlowVFXDataInterfaceReal` | `class` | 3 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 38 |
| `DICurveKey` | `struct` | 5 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 50 |
| `DIDataInterfaceCurve` | `class` | 7 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 65 |
| `DIGradientStop` | `struct` | 3 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 135 |
| `GradientInterpMode` | `enum` | 0 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 143 |
| `DIDataInterfaceGradient` | `class` | 6 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 148 |
| `DIDataInterfaceRamp` | `class` | 5 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 203 |
| `NoiseType` | `enum` | 0 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 248 |
| `DIDataInterfaceNoise` | `class` | 12 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 254 |
| `SimplexNoise3D` | `class` | 2 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 337 |
| `WorleyNoise3D` | `class` | 2 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 423 |
| `DIDataInterfaceVectorField` | `class` | 10 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 482 |
| `DIDataInterfaceTriangleLookup` | `class` | 9 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 575 |
| `DIDataInterfaceGrid2D` | `class` | 12 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 663 |
| `DIDataInterfaceSparseGrid` | `class` | 10 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 774 |
| `VoxelData` | `struct` | 3 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 848 |
| `DIDataInterfaceNeighborGrid` | `class` | 7 | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 863 |
| `SpawnState` | `enum` | 0 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 26 |
| `RealSpawnMode` | `enum` | 0 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 41 |
| `RealSimSpace` | `enum` | 0 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 52 |
| `EmitterSpawnState` | `class` | 10 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 64 |
| `EmitterShapeBase` | `class` | 2 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 157 |
| `PointShape` | `class` | 2 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 167 |
| `BoxShape` | `class` | 5 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 174 |
| `SphereShape` | `class` | 6 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 226 |
| `CylinderShape` | `class` | 6 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 275 |
| `ConeShape` | `class` | 7 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 321 |
| `MeshShape` | `class` | 6 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 379 |
| `DiscShape` | `class` | 6 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 462 |
| `SpawnDirectionMode` | `enum` | 0 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 487 |
| `SpawnDirectionCalculator` | `class` | 1 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 504 |
| `SpawnBurst` | `struct` | 6 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 576 |
| `SpawnRequest` | `struct` | 2 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 595 |
| `RealRng` | `struct` | 5 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 611 |
| `FlowVFXEmitterReal` | `class` | 28 | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 665 |
| `FlowVFXModuleStageReal` | `enum` | 0 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 28 |
| `FlowVFXModuleReal` | `class` | 8 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 41 |
| `InitializePositionModule` | `class` | 3 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 88 |
| `InitializeVelocityModule` | `class` | 4 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 103 |
| `InitializeColorModule` | `class` | 8 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 123 |
| `InitializeSizeModule` | `class` | 6 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 168 |
| `InitializeLifeModule` | `class` | 4 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 190 |
| `InitializeRotationModule` | `class` | 6 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 209 |
| `InitializeMassModule` | `class` | 4 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 230 |
| `GravityModule` | `class` | 5 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 251 |
| `DragModule` | `class` | 4 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 269 |
| `WindForceModule` | `class` | 4 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 296 |
| `AttractionForceModule` | `class` | 7 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 315 |
| `RepulsionForceModule` | `class` | 6 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 348 |
| `VortexModule` | `class` | 7 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 376 |
| `CurlNoiseForceModule` | `class` | 8 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 410 |
| `TurbulenceModule` | `class` | 5 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 476 |
| `OrbitModule` | `class` | 6 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 503 |
| `VelocityConstrainModule` | `class` | 5 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 537 |
| `LifetimeUpdateModule` | `class` | 2 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 565 |
| `ColorUpdateModule` | `class` | 5 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 580 |
| `SizeUpdateModule` | `class` | 4 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 608 |
| `RotationUpdateModule` | `class` | 2 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 625 |
| `CollisionResponseReal` | `class` | 1 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 645 |
| `CollisionPlaneModule` | `class` | 8 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 665 |
| `CollisionBoxModule` | `class` | 8 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 697 |
| `CollisionSphereModule` | `class` | 7 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 740 |
| `CollisionDepthBufferModule` | `class` | 7 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 770 |
| `ParticleRenderVertex` | `struct` | 3 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 810 |
| `ParticleRenderBatch` | `class` | 6 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 818 |
| `BlendModeReal` | `enum` | 0 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 829 |
| `SpriteRendererModule` | `class` | 9 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 838 |
| `RibbonRendererModule` | `class` | 7 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 898 |
| `MeshRendererModule` | `class` | 7 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 948 |
| `BeamRendererModule` | `class` | 12 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 975 |
| `DeathEventModule` | `class` | 5 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1033 |
| `CollisionEventModule` | `class` | 4 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1057 |
| `SpawnEventModule` | `class` | 3 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1078 |
| `RealPerlinNoise3D` | `class` | 2 | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1105 |
| `FlowVFXParticleDataReal` | `class` | 22 | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 26 |
| `RealParticleSortMode` | `enum` | 0 | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 146 |
| `ParticleSorter` | `class` | 1 | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 160 |
| `RealParticleEventType` | `enum` | 0 | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 196 |
| `ParticleEventReal` | `struct` | 6 | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 204 |
| `FlowVFXParticleSimulationReal` | `class` | 19 | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 227 |
| `FlowVFXParameterType` | `enum` | 0 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 31 |
| `FlowVFXParameter` | `class` | 18 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 47 |
| `FlowVFXEmissionMode` | `enum` | 0 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 123 |
| `FlowVFXDataInterfaceType` | `enum` | 0 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 148 |
| `FlowVFXDataInterface` | `class` | 8 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 161 |
| `FlowVFXCurveDataInterface` | `class` | 8 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 186 |
| `FlowVFXNoiseDataInterface` | `class` | 9 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 221 |
| `FlowVFXMeshDataInterface` | `class` | 10 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 256 |
| `FlowVFXTextureDataInterface` | `class` | 6 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 280 |
| `FlowVFXModuleStage` | `enum` | 0 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 311 |
| `FlowVFXModule` | `class` | 13 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 323 |
| `FlowVFXEmitModule` | `class` | 12 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 380 |
| `FlowVFXUpdateModule` | `class` | 11 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 453 |
| `FlowVFXRenderType` | `enum` | 0 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 514 |
| `FlowVFXRenderModule` | `class` | 19 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 526 |
| `FlowVFXEventType` | `enum` | 0 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 575 |
| `FlowVFXEventModule` | `class` | 9 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 585 |
| `FlowVFXForceType` | `enum` | 0 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 620 |
| `FlowVFXForceField` | `struct` | 7 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 634 |
| `FlowVFXForceModule` | `class` | 5 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 648 |
| `FlowVFXSimulationContext` | `struct` | 30 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 767 |
| `FlowVFXEmitter` | `class` | 20 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 824 |
| `FlowVFXSystem` | `class` | 9 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 905 |
| `FlowVFXSimMode` | `enum` | 0 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 971 |
| `FlowVFXGPUSimDispatch` | `struct` | 9 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 982 |
| `FlowVFXInstance` | `class` | 17 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1009 |
| `EmitterInstanceState` | `class` | 12 | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1285 |
| `ScriptPinType` | `enum` | 0 | `YamaEngine/Particles/FlowVFXScript.cs` | 29 |
| `ScriptPinTypeUtils` | `class` | 2 | `YamaEngine/Particles/FlowVFXScript.cs` | 42 |
| `ScriptPin` | `class` | 7 | `YamaEngine/Particles/FlowVFXScript.cs` | 68 |
| `ScriptNodeCategory` | `enum` | 0 | `YamaEngine/Particles/FlowVFXScript.cs` | 92 |
| `ScriptNode` | `class` | 10 | `YamaEngine/Particles/FlowVFXScript.cs` | 109 |
| `OnUpdateNode` | `class` | 2 | `YamaEngine/Particles/FlowVFXScript.cs` | 154 |
| `OnSpawnNode` | `class` | 2 | `YamaEngine/Particles/FlowVFXScript.cs` | 164 |
| `OnCollideNode` | `class` | 2 | `YamaEngine/Particles/FlowVFXScript.cs` | 174 |
| `GetPositionNode` | `class` | 2 | `YamaEngine/Particles/FlowVFXScript.cs` | 193 |
| `GetVelocityNode` | `class` | 2 | `YamaEngine/Particles/FlowVFXScript.cs` | 201 |
| `GetAgeNode` | `class` | 2 | `YamaEngine/Particles/FlowVFXScript.cs` | 209 |
| `GetColorNode` | `class` | 2 | `YamaEngine/Particles/FlowVFXScript.cs` | 218 |
| `GetRandomNode` | `class` | 2 | `YamaEngine/Particles/FlowVFXScript.cs` | 226 |
| `SetPositionNode` | `class` | 3 | `YamaEngine/Particles/FlowVFXScript.cs` | 236 |
| `SetVelocityNode` | `class` | 3 | `YamaEngine/Particles/FlowVFXScript.cs` | 252 |
| `SetColorNode` | `class` | 3 | `YamaEngine/Particles/FlowVFXScript.cs` | 268 |
| `MathBinaryNode` | `class` | 0 | `YamaEngine/Particles/FlowVFXScript.cs` | 286 |
| `Op` | `enum` | 3 | `YamaEngine/Particles/FlowVFXScript.cs` | 288 |
| `LerpNode` | `class` | 2 | `YamaEngine/Particles/FlowVFXScript.cs` | 315 |
| `MathUnaryNode` | `class` | 0 | `YamaEngine/Particles/FlowVFXScript.cs` | 334 |
| `Op` | `enum` | 3 | `YamaEngine/Particles/FlowVFXScript.cs` | 336 |
| `FloatConstantNode` | `class` | 3 | `YamaEngine/Particles/FlowVFXScript.cs` | 365 |
| `Vector3ConstantNode` | `class` | 3 | `YamaEngine/Particles/FlowVFXScript.cs` | 378 |
| `Vector4ConstantNode` | `class` | 3 | `YamaEngine/Particles/FlowVFXScript.cs` | 391 |
| `ParameterNode` | `class` | 5 | `YamaEngine/Particles/FlowVFXScript.cs` | 409 |
| `CurveSampleNode` | `class` | 3 | `YamaEngine/Particles/FlowVFXScript.cs` | 444 |
| `RandomRangeNode` | `class` | 2 | `YamaEngine/Particles/FlowVFXScript.cs` | 461 |
| `ApplyForceNode` | `class` | 3 | `YamaEngine/Particles/FlowVFXScript.cs` | 482 |
| `ApplyGravityNode` | `class` | 3 | `YamaEngine/Particles/FlowVFXScript.cs` | 498 |
| `ScriptParameter` | `struct` | 5 | `YamaEngine/Particles/FlowVFXScript.cs` | 521 |
| `ScriptCompileContext` | `class` | 5 | `YamaEngine/Particles/FlowVFXScript.cs` | 533 |
| `ScriptParameterBinding` | `class` | 14 | `YamaEngine/Particles/FlowVFXScript.cs` | 587 |
| `ParticleScriptGraph` | `class` | 5 | `YamaEngine/Particles/FlowVFXScript.cs` | 673 |
| `ParticleScriptCompiler` | `class` | 3 | `YamaEngine/Particles/FlowVFXScript.cs` | 714 |
| `CompiledParticleScript` | `class` | 11 | `YamaEngine/Particles/FlowVFXScript.cs` | 850 |
| `ScriptGraphBuilder` | `class` | 2 | `YamaEngine/Particles/FlowVFXScript.cs` | 908 |
| `ScriptOpCode` | `enum` | 0 | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 28 |
| `ScriptInstruction` | `struct` | 7 | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 63 |
| `ScriptParamType` | `enum` | 0 | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 82 |
| `ScriptParameterReal` | `class` | 8 | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 85 |
| `FlowVFXScriptReal` | `class` | 19 | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 108 |
| `FlowVFXScriptVM` | `class` | 9 | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 199 |
| `FlowVFXScriptCompiler` | `class` | 6 | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 458 |
| `FrameBudgetManager` | `class` | 11 | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 34 |
| `SpawnAccumulator` | `class` | 12 | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 110 |
| `SpawnBurstEntry` | `class` | 7 | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 237 |
| `FlowVFXSimulationReal` | `class` | 21 | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 281 |
| `FlowVFXEmitterMode` | `enum` | 0 | `YamaEngine/Particles/FlowVFXSystem.cs` | 38 |
| `FlowVFXParameterBinding` | `struct` | 8 | `YamaEngine/Particles/FlowVFXSystem.cs` | 56 |
| `FlowVFXParameterStore` | `class` | 19 | `YamaEngine/Particles/FlowVFXSystem.cs` | 80 |
| `FlowVFXAttributeType` | `enum` | 0 | `YamaEngine/Particles/FlowVFXSystem.cs` | 407 |
| `FlowVFXAttributeInterface` | `class` | 20 | `YamaEngine/Particles/FlowVFXSystem.cs` | 439 |
| `FlowVFXEventRecord` | `struct` | 13 | `YamaEngine/Particles/FlowVFXSystem.cs` | 678 |
| `FlowVFXEventDispatcher` | `class` | 14 | `YamaEngine/Particles/FlowVFXSystem.cs` | 715 |
| `FlowVFXSubEmitterConfig` | `class` | 20 | `YamaEngine/Particles/FlowVFXSystem.cs` | 875 |
| `FlowVFXSubEmitterHandler` | `class` | 7 | `YamaEngine/Particles/FlowVFXSystem.cs` | 929 |
| `FlowVFXEmitterLifecycleState` | `enum` | 0 | `YamaEngine/Particles/FlowVFXSystem.cs` | 1093 |
| `FlowVFXEmitterLifecycle` | `class` | 18 | `YamaEngine/Particles/FlowVFXSystem.cs` | 1108 |
| `FlowVFXCPUSimulator` | `class` | 18 | `YamaEngine/Particles/FlowVFXSystem.cs` | 1284 |
| `EmitterRuntimeState` | `class` | 8 | `YamaEngine/Particles/FlowVFXSystem.cs` | 1618 |
| `FlowVFXGPUDispatchDesc` | `struct` | 12 | `YamaEngine/Particles/FlowVFXSystem.cs` | 1665 |
| `FlowVFXGPUComputeDispatcher` | `class` | 8 | `YamaEngine/Particles/FlowVFXSystem.cs` | 1698 |
| `FlowVFXSimulationPath` | `enum` | 0 | `YamaEngine/Particles/FlowVFXSystem.cs` | 1841 |
| `FlowVFXSystemRuntime` | `class` | 21 | `YamaEngine/Particles/FlowVFXSystem.cs` | 1856 |
| `GPUComputeShaderStage` | `enum` | 0 | `YamaEngine/Particles/GPUParticleCompute.cs` | 34 |
| `IGPUComputeKernel` | `interface` | 0 | `YamaEngine/Particles/GPUParticleCompute.cs` | 52 |
| `GPUComputeResourceSet` | `class` | 11 | `YamaEngine/Particles/GPUParticleCompute.cs` | 83 |
| `GPUComputeKernel` | `class` | 11 | `YamaEngine/Particles/GPUParticleCompute.cs` | 121 |
| `ParticlePoolCounters` | `struct` | 8 | `YamaEngine/Particles/GPUParticleCompute.cs` | 206 |
| `GPUParticlePool` | `class` | 20 | `YamaEngine/Particles/GPUParticleCompute.cs` | 230 |
| `IndirectDrawArgsData` | `struct` | 5 | `YamaEngine/Particles/GPUParticleCompute.cs` | 447 |
| `IndirectDrawGenerator` | `class` | 7 | `YamaEngine/Particles/GPUParticleCompute.cs` | 465 |
| `ParticleFrustumCuller` | `class` | 8 | `YamaEngine/Particles/GPUParticleCompute.cs` | 602 |
| `Particle` | `struct` | 2 | `YamaEngine/Particles/GPUParticleCompute.cs` | 717 |
| `GPUCurveSampler` | `class` | 9 | `YamaEngine/Particles/GPUParticleCompute.cs` | 817 |
| `GPUForceFieldIntegrator` | `class` | 17 | `YamaEngine/Particles/GPUParticleCompute.cs` | 981 |
| `ForceField` | `struct` | 2 | `YamaEngine/Particles/GPUParticleCompute.cs` | 1196 |
| `ParticleDistanceSorter` | `class` | 6 | `YamaEngine/Particles/GPUParticleCompute.cs` | 1291 |
| `GPUParticleComputePipeline` | `class` | 12 | `YamaEngine/Particles/GPUParticleCompute.cs` | 1491 |
| `Particle` | `struct` | 10 | `YamaEngine/Particles/GPUParticleCompute.cs` | 1765 |
| `GPUParticleRenderType` | `enum` | 0 | `YamaEngine/Particles/GPUParticleSystem.cs` | 27 |
| `GPUEmissionShape` | `enum` | 0 | `YamaEngine/Particles/GPUParticleSystem.cs` | 42 |
| `GPUForceFieldType` | `enum` | 0 | `YamaEngine/Particles/GPUParticleSystem.cs` | 58 |
| `GPUCollisionType` | `enum` | 0 | `YamaEngine/Particles/GPUParticleSystem.cs` | 74 |
| `GPUParticleSortMode` | `enum` | 0 | `YamaEngine/Particles/GPUParticleSystem.cs` | 88 |
| `GPUEmitterParams` | `struct` | 30 | `YamaEngine/Particles/GPUParticleSystem.cs` | 106 |
| `GPUSimParams` | `struct` | 21 | `YamaEngine/Particles/GPUParticleSystem.cs` | 144 |
| `GPUForceFieldData` | `struct` | 8 | `YamaEngine/Particles/GPUParticleSystem.cs` | 173 |
| `GPUColliderData` | `struct` | 10 | `YamaEngine/Particles/GPUParticleSystem.cs` | 189 |
| `GPUParticle` | `struct` | 7 | `YamaEngine/Particles/GPUParticleSystem.cs` | 213 |
| `GPUEmitterDesc` | `class` | 32 | `YamaEngine/Particles/GPUParticleSystem.cs` | 231 |
| `BitonicSorter` | `class` | 5 | `YamaEngine/Particles/GPUParticleSystem.cs` | 330 |
| `GPUParticleSystem` | `class` | 6 | `YamaEngine/Particles/GPUParticleSystem.cs` | 506 |
| `VSOut` | `struct` | 0 | `YamaEngine/Particles/GPUParticleSystem.cs` | 874 |
| `VSOut` | `struct` | 0 | `YamaEngine/Particles/GPUParticleSystem.cs` | 909 |
| `VSOut` | `struct` | 7 | `YamaEngine/Particles/GPUParticleSystem.cs` | 940 |
| `BeamEmissionMode` | `enum` | 0 | `YamaEngine/Particles/ParticleBeamSystem.cs` | 28 |
| `BeamSource` | `struct` | 6 | `YamaEngine/Particles/ParticleBeamSystem.cs` | 47 |
| `BeamTargetType` | `enum` | 0 | `YamaEngine/Particles/ParticleBeamSystem.cs` | 73 |
| `BeamTarget` | `class` | 7 | `YamaEngine/Particles/ParticleBeamSystem.cs` | 86 |
| `BeamParam` | `class` | 14 | `YamaEngine/Particles/ParticleBeamSystem.cs` | 116 |
| `BeamBranch` | `class` | 8 | `YamaEngine/Particles/ParticleBeamSystem.cs` | 155 |
| `BeamTrail` | `class` | 8 | `YamaEngine/Particles/ParticleBeamSystem.cs` | 182 |
| `BeamTrailPoint` | `struct` | 4 | `YamaEngine/Particles/ParticleBeamSystem.cs` | 237 |
| `LightningParams` | `class` | 10 | `YamaEngine/Particles/ParticleBeamSystem.cs` | 252 |
| `ChainLightningParams` | `class` | 11 | `YamaEngine/Particles/ParticleBeamSystem.cs` | 279 |
| `BeamSegment` | `struct` | 8 | `YamaEngine/Particles/ParticleBeamSystem.cs` | 313 |
| `BeamEmitter` | `class` | 18 | `YamaEngine/Particles/ParticleBeamSystem.cs` | 340 |
| `BeamSystem` | `class` | 6 | `YamaEngine/Particles/ParticleBeamSystem.cs` | 809 |
| `ParticleCurveMode` | `enum` | 0 | `YamaEngine/Particles/ParticleModules.cs` | 28 |
| `CurveKey` | `struct` | 5 | `YamaEngine/Particles/ParticleModules.cs` | 46 |
| `ParticleCurve` | `class` | 12 | `YamaEngine/Particles/ParticleModules.cs` | 70 |
| `ColorCurve` | `class` | 6 | `YamaEngine/Particles/ParticleModules.cs` | 199 |
| `ParticleSOA` | `class` | 35 | `YamaEngine/Particles/ParticleModules.cs` | 245 |
| `ModuleContext` | `struct` | 8 | `YamaEngine/Particles/ParticleModules.cs` | 376 |
| `ParticleModuleBase` | `class` | 6 | `YamaEngine/Particles/ParticleModules.cs` | 392 |
| `EmitterModuleV2` | `class` | 11 | `YamaEngine/Particles/ParticleModules.cs` | 422 |
| `LifetimeModuleV2` | `class` | 5 | `YamaEngine/Particles/ParticleModules.cs` | 523 |
| `ForceModuleV2` | `class` | 9 | `YamaEngine/Particles/ParticleModules.cs` | 553 |
| `VelocityModuleV2` | `class` | 7 | `YamaEngine/Particles/ParticleModules.cs` | 594 |
| `ColorModuleV2` | `class` | 6 | `YamaEngine/Particles/ParticleModules.cs` | 624 |
| `SizeModuleV2` | `class` | 5 | `YamaEngine/Particles/ParticleModules.cs` | 656 |
| `RotationModuleV2` | `class` | 3 | `YamaEngine/Particles/ParticleModules.cs` | 680 |
| `CollisionModuleV2` | `class` | 6 | `YamaEngine/Particles/ParticleModules.cs` | 703 |
| `ParticleEventType` | `enum` | 0 | `YamaEngine/Particles/ParticleModules.cs` | 762 |
| `ParticleEvent` | `struct` | 9 | `YamaEngine/Particles/ParticleModules.cs` | 777 |
| `ParticleEventQueue` | `class` | 7 | `YamaEngine/Particles/ParticleModules.cs` | 795 |
| `SubEmitterTrigger` | `enum` | 0 | `YamaEngine/Particles/ParticleModules.cs` | 863 |
| `SubEmitterDesc` | `class` | 13 | `YamaEngine/Particles/ParticleModules.cs` | 876 |
| `SubEmitterModule` | `class` | 3 | `YamaEngine/Particles/ParticleModules.cs` | 896 |
| `ParticleModulePipeline` | `class` | 8 | `YamaEngine/Particles/ParticleModules.cs` | 966 |
| `ParticleSimulationSpace` | `enum` | 0 | `YamaEngine/Particles/ParticleSystem.cs` | 8 |
| `ParticleSortMode` | `enum` | 0 | `YamaEngine/Particles/ParticleSystem.cs` | 14 |
| `MinMaxCurve` | `struct` | 9 | `YamaEngine/Particles/ParticleSystem.cs` | 21 |
| `Particle` | `struct` | 12 | `YamaEngine/Particles/ParticleSystem.cs` | 56 |
| `EmissionModule` | `class` | 7 | `YamaEngine/Particles/ParticleSystem.cs` | 72 |
| `ParticleBurst` | `class` | 8 | `YamaEngine/Particles/ParticleSystem.cs` | 83 |
| `ShapeModule` | `class` | 0 | `YamaEngine/Particles/ParticleSystem.cs` | 110 |
| `ShapeType` | `enum` | 11 | `YamaEngine/Particles/ParticleSystem.cs` | 112 |
| `ForceModule` | `class` | 5 | `YamaEngine/Particles/ParticleSystem.cs` | 173 |
| `VelocityModule` | `class` | 2 | `YamaEngine/Particles/ParticleSystem.cs` | 185 |
| `RotationModule` | `class` | 2 | `YamaEngine/Particles/ParticleSystem.cs` | 192 |
| `SizeModule` | `class` | 3 | `YamaEngine/Particles/ParticleSystem.cs` | 199 |
| `ColorModule` | `class` | 2 | `YamaEngine/Particles/ParticleSystem.cs` | 207 |
| `LifetimeModule` | `class` | 1 | `YamaEngine/Particles/ParticleSystem.cs` | 214 |
| `RendererModule` | `class` | 5 | `YamaEngine/Particles/ParticleSystem.cs` | 220 |
| `ParticleSystemCore` | `class` | 35 | `YamaEngine/Particles/ParticleSystem.cs` | 229 |
| `ParticleEffect` | `class` | 14 | `YamaEngine/Particles/ParticleSystem.cs` | 421 |
