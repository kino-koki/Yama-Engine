# 签名倒排索引 · `YamaEngine.Particles`

> 1824 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 1824 |
| 不同成员名 | 993 |
| 涉及类型 | 218 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `0` | `SphereShape` | `float HemisphereSign; // 0=完整球, >0=上半球, <0=下半球` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 231 |
| `1` | `DIGradientStop` | `float Time;   // [0,1]` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 137 |
| `1` | `GPUForceFieldData` | `float Falloff;          // 衰减指数（1=线性,2=平方反比）` | `YamaEngine/Particles/GPUParticleSystem.cs` | 180 |
| `Acceleration` | `Particle` | `Vector3 Acceleration` | `YamaEngine/Particles/ParticleSystem.cs` | 60 |
| `Acceleration` | `ParticleSOA` | `Vector3[] Acceleration` | `YamaEngine/Particles/ParticleModules.cs` | 251 |
| `ActiveCount` | `FlowVFXParticleDataReal` | `int ActiveCount` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 74 |
| `ActiveParticleCount` | `FlowVFXSimulationReal` | `int ActiveParticleCount` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 305 |
| `ActivePath` | `FlowVFXSystemRuntime` | `FlowVFXSimulationPath ActivePath` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1879 |
| `AddAttractor` | `GPUForceFieldIntegrator` | `void AddAttractor(Vector3 center, float strength, float radius, float falloff = 2f)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1074 |
| `AddAttractor` | `GPUParticleComputePipeline` | `void AddAttractor(Vector3 center, float strength, float radius, float falloff = 2f)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1922 |
| `AddBinding` | `FlowVFXParameterStore` | `void AddBinding(string name, FlowVFXParameterType type, uint cbRegister, uint byteOffset)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 246 |
| `AddBurst` | `SpawnAccumulator` | `void AddBurst(float time, int count, bool loop = false, int loopCount = 0, float loopInterval = 1f)` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 210 |
| `AddCollider` | `GPUParticleSystem` | `void AddCollider(GPUColliderData col)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 1000 |
| `AddConfig` | `FlowVFXSubEmitterHandler` | `void AddConfig(FlowVFXSubEmitterConfig config)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 943 |
| `AddConst` | `FlowVFXScriptReal` | `int AddConst(float value)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 154 |
| `AddConst` | `FlowVFXScriptReal` | `int AddConst(Vector3 value)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 155 |
| `AddConst` | `FlowVFXScriptReal` | `int AddConst(Vector4 value)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 156 |
| `AddCurlNoise` | `GPUForceFieldIntegrator` | `void AddCurlNoise(float strength, float frequency, float speed)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1055 |
| `AddCurlNoise` | `GPUParticleComputePipeline` | `void AddCurlNoise(float strength, float frequency, float speed)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1916 |
| `AddDataInterface` | `FlowVFXScriptReal` | `int AddDataInterface(FlowVFXDataInterfaceReal di)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 147 |
| `AddDependency` | `FlowVFXSystem` | `void AddDependency(string emitterName, string dependsOn)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 928 |
| `AddDrag` | `GPUForceFieldIntegrator` | `void AddDrag(float strength)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1128 |
| `AddEmitter` | `BeamSystem` | `BeamEmitter AddEmitter(BeamEmitter emitter)` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 815 |
| `AddEmitter` | `FlowVFXSystem` | `FlowVFXEmitter AddEmitter(FlowVFXEmitter emitter)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 921 |
| `AddEmitter` | `GPUParticleSystem` | `void AddEmitter(GPUEmitterDesc desc)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 989 |
| `AddForce` | `FlowVFXForceModule` | `FlowVFXForceField AddForce(FlowVFXForceType type, float strength, Vector3? direction = null, Vector3? center = null)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 669 |
| `AddForce` | `GPUForceFieldIntegrator` | `void AddForce(GPUForceFieldData ff)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1161 |
| `AddForceField` | `GPUParticleComputePipeline` | `void AddForceField(GPUForceFieldData ff)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1904 |
| `AddForceField` | `GPUParticleSystem` | `void AddForceField(GPUForceFieldData ff)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 992 |
| `AddGravity` | `GPUForceFieldIntegrator` | `void AddGravity(Vector3 direction, float strength = 1f)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1019 |
| `AddGravity` | `GPUParticleComputePipeline` | `void AddGravity(Vector3 direction, float strength = 1f)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1910 |
| `AddInput` | `FlowVFXModule` | `FlowVFXParameter AddInput(string name, FlowVFXParameterType type)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 340 |
| `AddInput` | `ScriptNode` | `ScriptPin AddInput(string n, ScriptPinType t)` | `YamaEngine/Particles/FlowVFXScript.cs` | 122 |
| `AddKey` | `DIDataInterfaceCurve` | `void AddKey(float time, float value, float inT = 0f, float outT = 0f)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 74 |
| `AddModule` | `ParticleModulePipeline` | `void AddModule(ParticleModuleBase module)` | `YamaEngine/Particles/ParticleModules.cs` | 976 |
| `AddOutput` | `FlowVFXModule` | `FlowVFXParameter AddOutput(string name, FlowVFXParameterType type)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 348 |
| `AddOutput` | `ScriptNode` | `ScriptPin AddOutput(string n, ScriptPinType t)` | `YamaEngine/Particles/FlowVFXScript.cs` | 124 |
| `AddParameter` | `FlowVFXScriptReal` | `int AddParameter(string name, ScriptParamType type)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 140 |
| `AddPoint` | `BeamTrail` | `void AddPoint(Vector3 position, Vector4 color, float width)` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 196 |
| `AddPoint` | `DIDataInterfaceRamp` | `void AddPoint(float input, float output)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 211 |
| `AddRadial` | `GPUForceFieldIntegrator` | `void AddRadial(Vector3 center, float strength, float radius)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1146 |
| `AddRenderModule` | `FlowVFXSimulationReal` | `void AddRenderModule(FlowVFXModuleReal module)` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 514 |
| `AddRepeller` | `GPUForceFieldIntegrator` | `void AddRepeller(Vector3 center, float strength, float radius, float falloff = 2f)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1093 |
| `AddRepeller` | `GPUParticleComputePipeline` | `void AddRepeller(Vector3 center, float strength, float radius, float falloff = 2f)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1928 |
| `AddSpawnModule` | `FlowVFXSimulationReal` | `void AddSpawnModule(FlowVFXModuleReal module)` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 508 |
| `AddStop` | `DIDataInterfaceGradient` | `void AddStop(float time, Vector4 color)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 157 |
| `AddTarget` | `ChainLightningParams` | `void AddTarget(Vector3 position)` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 301 |
| `AddUpdateModule` | `FlowVFXSimulationReal` | `void AddUpdateModule(FlowVFXModuleReal module)` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 511 |
| `AddVector3` | `FlowVFXAttributeInterface` | `void AddVector3(FlowVFXAttributeType attr, int index, Vector3 delta)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 620 |
| `AddVelocity` | `FlowVFXSimulationContext` | `void AddVelocity(int i, Vector3 dv)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 811 |
| `AddVortex` | `GPUForceFieldIntegrator` | `void AddVortex(Vector3 center, Vector3 axis, float strength, float radius)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1112 |
| `AddWind` | `GPUForceFieldIntegrator` | `void AddWind(Vector3 direction, float strength, float gustFrequency = 0.5f)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1037 |
| `AddWind` | `GPUParticleComputePipeline` | `void AddWind(Vector3 direction, float strength, float gustFrequency = 0.5f)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1934 |
| `Advance` | `EmitterSpawnState` | `SpawnState Advance(float dt)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 110 |
| `AdvanceFrame` | `FlowVFXDataChannel` | `void AdvanceFrame(uint frameNumber)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 493 |
| `AdvanceFrame` | `FlowVFXDataChannelManager` | `void AdvanceFrame()` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 811 |
| `Age` | `BeamTrailPoint` | `float Age` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 242 |
| `Age` | `Particle` | `float Age` | `YamaEngine/Particles/ParticleSystem.cs` | 65 |
| `Age` | `ParticleEffect` | `float Age` | `YamaEngine/Particles/ParticleSystem.cs` | 430 |
| `Age` | `ParticleSOA` | `float[] Age` | `YamaEngine/Particles/ParticleModules.cs` | 257 |
| `Age` | `ParticleSystemCore` | `float Age` | `YamaEngine/Particles/ParticleSystem.cs` | 237 |
| `Ages` | `FlowVFXSimulationContext` | `Span<float> Ages` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 781 |
| `Ages` | `ParticleSOA` | `float[] Ages` | `YamaEngine/Particles/ParticleModules.cs` | 270 |
| `Alive` | `FlowVFXParticleDataReal` | `bool[] Alive` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 44 |
| `AliveCount` | `ParticlePoolCounters` | `uint AliveCount` | `YamaEngine/Particles/GPUParticleCompute.cs` | 209 |
| `AliveCount` | `ParticleSOA` | `int AliveCount` | `YamaEngine/Particles/ParticleModules.cs` | 279 |
| `AliveCount` | `ParticleSystemCore` | `int AliveCount` | `YamaEngine/Particles/ParticleSystem.cs` | 258 |
| `AliveListBuffer` | `FlowVFXGPUDispatchDesc` | `RHIBuffer? AliveListBuffer` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1682 |
| `AliveListBuffer` | `GPUParticlePool` | `RHIBuffer? AliveListBuffer` | `YamaEngine/Particles/GPUParticleCompute.cs` | 238 |
| `AllocRegister` | `FlowVFXScriptCompiler` | `int AllocRegister()` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 501 |
| `AllocVariable` | `FlowVFXScriptCompiler` | `int AllocVariable(string name)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 509 |
| `Allocate` | `FlowVFXParticleDataReal` | `int Allocate()` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 77 |
| `AllocateSlot` | `EmitterInstanceState` | `int AllocateSlot()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1302 |
| `AllocateSlot` | `ParticleSOA` | `int AllocateSlot()` | `YamaEngine/Particles/ParticleModules.cs` | 282 |
| `Amplitude` | `DIDataInterfaceNoise` | `float Amplitude = 1f` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 259 |
| `Angle` | `EmitterModuleV2` | `float Angle = 25f` | `YamaEngine/Particles/ParticleModules.cs` | 430 |
| `Angle` | `GPUEmitterDesc` | `float Angle = 25f;                 // 锥角度（度）` | `YamaEngine/Particles/GPUParticleSystem.cs` | 247 |
| `Angle` | `ShapeType` | `float Angle = 25f` | `YamaEngine/Particles/ParticleSystem.cs` | 115 |
| `AngleRange` | `BeamBranch` | `float AngleRange = 0.5f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 160 |
| `AngularSpeed` | `OrbitModule` | `float AngularSpeed = 3f;   // 轨道角速度（rad/s）` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 507 |
| `AngularSpeed` | `VortexModule` | `float AngularSpeed = 3f;   // 切向角速度` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 380 |
| `AngularVelocity` | `Particle` | `float AngularVelocity` | `YamaEngine/Particles/ParticleSystem.cs` | 62 |
| `AngularVelocity` | `ParticleSOA` | `float[] AngularVelocity` | `YamaEngine/Particles/ParticleModules.cs` | 256 |
| `AnimationSpeed` | `ChainLightningParams` | `float AnimationSpeed = 3f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 290 |
| `Apex` | `ConeShape` | `Vector3 Apex = Vector3.Zero` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 323 |
| `ApplyForceNode` | `ApplyForceNode` | `ApplyForceNode(uint id) : base(id, "ApplyForce", ScriptNodeCategory.Force)` | `YamaEngine/Particles/FlowVFXScript.cs` | 484 |
| `ApplyGravityNode` | `ApplyGravityNode` | `ApplyGravityNode(uint id) : base(id, "ApplyGravity", ScriptNodeCategory.Force)` | `YamaEngine/Particles/FlowVFXScript.cs` | 500 |
| `AreaScale` | `FlowVFXMeshDataInterface` | `float AreaScale = 1f` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 262 |
| `ArgsBuffer` | `IndirectDrawGenerator` | `RHIBuffer? ArgsBuffer` | `YamaEngine/Particles/GPUParticleCompute.cs` | 474 |
| `AspectRatioLocked` | `SizeModuleV2` | `bool AspectRatioLocked = true` | `YamaEngine/Particles/ParticleModules.cs` | 661 |
| `AttachedBoneName` | `BeamTarget` | `string AttachedBoneName = ""` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 97 |
| `AttractionForceModule` | `AttractionForceModule` | `AttractionForceModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 323 |
| `Audio` | `PresetDataChannels` | `const string Audio = "DC_Audio"` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 889 |
| `AudioCapacity` | `PresetDataChannels` | `const int AudioCapacity = 256` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 898 |
| `AutoDestroy` | `ParticleSystemCore` | `bool AutoDestroy` | `YamaEngine/Particles/ParticleSystem.cs` | 241 |
| `Average` | `VoxelData` | `Vector3 Average` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 852 |
| `AxialForce` | `VortexModule` | `float AxialForce = 1f;     // 沿轴方向力` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 381 |
| `Axis` | `ConeShape` | `Vector3 Axis = Vector3.UnitZ` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 324 |
| `AxisOrigin` | `VortexModule` | `Vector3 AxisOrigin = Vector3.Zero` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 378 |
| `Bake` | `ParticleCurve` | `float[] Bake(int samples = 64)` | `YamaEngine/Particles/ParticleModules.cs` | 167 |
| `BakeSamples` | `DIDataInterfaceCurve` | `float[] BakeSamples(int count)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 113 |
| `BaseDirection` | `FlowVFXEmitterReal` | `Vector3 BaseDirection = Vector3.UnitZ` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 705 |
| `BaseVertexLocation` | `IndirectDrawArgsData` | `int BaseVertexLocation` | `YamaEngine/Particles/GPUParticleCompute.cs` | 456 |
| `BeamAge` | `BeamEmitter` | `float BeamAge` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 381 |
| `BeamNoiseFrequency` | `FlowVFXRenderModule` | `float BeamNoiseFrequency = 5f` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 542 |
| `BeamNoiseStrength` | `FlowVFXRenderModule` | `float BeamNoiseStrength` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 541 |
| `BeamRendererModule` | `BeamRendererModule` | `BeamRendererModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 989 |
| `BeamSegments` | `FlowVFXRenderModule` | `int BeamSegments = 8` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 540 |
| `BeamStart` | `BeamRendererModule` | `Vector3 BeamStart = Vector3.Zero` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 977 |
| `BeamWidth` | `FlowVFXRenderModule` | `float BeamWidth = 0.1f` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 539 |
| `BeginFrame` | `FrameBudgetManager` | `void BeginFrame()` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 58 |
| `Bias` | `CollisionDepthBufferModule` | `float Bias = 0.01f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 776 |
| `Bind` | `FlowVFXCurveDataInterface` | `override bool Bind(RHIDevice device)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 197 |
| `Bind` | `FlowVFXDataInterface` | `abstract bool Bind(RHIDevice device)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 168 |
| `Bind` | `FlowVFXMeshDataInterface` | `override bool Bind(RHIDevice device)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 266 |
| `Bind` | `FlowVFXNoiseDataInterface` | `override bool Bind(RHIDevice device)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 232 |
| `Bind` | `FlowVFXTextureDataInterface` | `override bool Bind(RHIDevice device)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 287 |
| `BindCPU` | `FlowVFXAttributeInterface` | `void BindCPU(ParticleSOA data)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 470 |
| `BindDataInterface` | `FlowVFXModule` | `void BindDataInterface(FlowVFXDataInterface di)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 356 |
| `BindExternal` | `FlowVFXScriptReal` | `void BindExternal(string externalName, string scriptParamName, float scale = 1f, float offset = 0f)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 159 |
| `BindGPU` | `FlowVFXAttributeInterface` | `void BindGPU(RHIDevice device, ParticleSOA data)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 488 |
| `BindResources` | `GPUComputeKernel` | `void BindResources(RHICommandList cmd, GPUComputeResourceSet resources)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 171 |
| `BindUAVs` | `GPUParticlePool` | `void BindUAVs(RHICommandList cmd, uint baseSlot, bool bindParticle = true)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 388 |
| `BindingCount` | `FlowVFXParameterStore` | `int BindingCount` | `YamaEngine/Particles/FlowVFXSystem.cs` | 100 |
| `BitonicSorter` | `BitonicSorter` | `BitonicSorter(RHIDevice device)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 342 |
| `BlendMode` | `BeamRendererModule` | `BlendModeReal BlendMode = BlendModeReal.Additive` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 983 |
| `BlendMode` | `MeshRendererModule` | `BlendModeReal BlendMode = BlendModeReal.Opaque` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 951 |
| `BlendMode` | `ParticleRenderBatch` | `BlendModeReal BlendMode = BlendModeReal.AlphaBlend` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 821 |
| `BlendMode` | `RibbonRendererModule` | `BlendModeReal BlendMode = BlendModeReal.Additive` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 901 |
| `BlendMode` | `SpriteRendererModule` | `BlendModeReal BlendMode = BlendModeReal.AlphaBlend` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 843 |
| `BoolValue` | `FlowVFXParameter` | `bool BoolValue` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 58 |
| `BoolValue` | `ScriptParameterReal` | `bool BoolValue` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 93 |
| `Bounce` | `CollisionModuleV2` | `float Bounce = 0.5f` | `YamaEngine/Particles/ParticleModules.cs` | 706 |
| `Bounce` | `FlowVFXEventModule` | `float Bounce = 0.5f` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 591 |
| `BoxExtents` | `EmitterModuleV2` | `Vector3 BoxExtents = Vector3.One` | `YamaEngine/Particles/ParticleModules.cs` | 431 |
| `BoxExtents` | `FlowVFXEmitter` | `Vector3 BoxExtents = Vector3.One` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 835 |
| `BoxExtents` | `GPUEmitterDesc` | `Vector3 BoxExtents = Vector3.One;  // 盒半尺寸` | `YamaEngine/Particles/GPUParticleSystem.cs` | 248 |
| `BoxThickness` | `ShapeType` | `float BoxThickness = 0f` | `YamaEngine/Particles/ParticleSystem.cs` | 122 |
| `BranchCount` | `LightningParams` | `int BranchCount = 5` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 257 |
| `BranchesPerSplit` | `BeamBranch` | `int BranchesPerSplit = 2` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 166 |
| `Budget` | `FlowVFXSimulationReal` | `FrameBudgetManager Budget` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 287 |
| `Buffer` | `DataChannelReader` | `RHIBuffer Buffer` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 249 |
| `Build` | `DIDataInterfaceNeighborGrid` | `void Build(FlowVFXParticleDataReal particles)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 875 |
| `BuildAreaCdf` | `MeshShape` | `void BuildAreaCdf()` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 391 |
| `BuildFireScript` | `ScriptGraphBuilder` | `static ParticleScriptGraph BuildFireScript()` | `YamaEngine/Particles/FlowVFXScript.cs` | 913 |
| `BuildGravityScript` | `ScriptGraphBuilder` | `static ParticleScriptGraph BuildGravityScript()` | `YamaEngine/Particles/FlowVFXScript.cs` | 955 |
| `BurstCount` | `EmissionModule` | `int BurstCount` | `YamaEngine/Particles/ParticleSystem.cs` | 77 |
| `BurstCount` | `FlowVFXEmitModule` | `float BurstCount` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 387 |
| `BurstCount` | `FlowVFXEmitterLifecycle` | `int BurstCount = 50` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1125 |
| `BurstCount` | `GPUEmitterDesc` | `float BurstCount = 0;              // 脉冲数量（0=连续发射）` | `YamaEngine/Particles/GPUParticleSystem.cs` | 240 |
| `BurstInterval` | `FlowVFXEmitModule` | `float BurstInterval` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 389 |
| `BurstInterval` | `FlowVFXEmitterLifecycle` | `float BurstInterval = 1f` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1123 |
| `BurstInterval` | `GPUEmitterDesc` | `float BurstInterval = 0f;          // 脉冲间隔` | `YamaEngine/Particles/GPUParticleSystem.cs` | 241 |
| `BurstTimer` | `EmitterInstanceState` | `float BurstTimer` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1291 |
| `ByteOffset` | `FlowVFXParameterBinding` | `uint ByteOffset` | `YamaEngine/Particles/FlowVFXSystem.cs` | 69 |
| `ByteSize` | `FlowVFXParameterBinding` | `uint ByteSize` | `YamaEngine/Particles/FlowVFXSystem.cs` | 71 |
| `CPUSimulator` | `FlowVFXSystemRuntime` | `FlowVFXCPUSimulator? CPUSimulator` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1883 |
| `CameraDistSq` | `ParticleSOA` | `float[] CameraDistSq` | `YamaEngine/Particles/ParticleModules.cs` | 262 |
| `CameraDistance` | `Particle` | `float CameraDistance` | `YamaEngine/Particles/ParticleSystem.cs` | 69 |
| `CameraPosition` | `FlowVFXParticleSimulationReal` | `Vector3 CameraPosition = -Vector3.UnitZ * 10f` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 262 |
| `CameraPosition` | `FlowVFXSimulationContext` | `Vector3 CameraPosition` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 773 |
| `CameraPosition` | `FlowVFXSimulationReal` | `Vector3 CameraPosition` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 330 |
| `CameraPosition` | `ModuleContext` | `Vector3 CameraPosition` | `YamaEngine/Particles/ParticleModules.cs` | 380 |
| `CanTrigger` | `FlowVFXSubEmitterConfig` | `bool CanTrigger(float dt)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 909 |
| `Capacity` | `BitonicSorter` | `int Capacity` | `YamaEngine/Particles/GPUParticleSystem.cs` | 340 |
| `Capacity` | `DataChannelBuffer` | `readonly int Capacity` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 176 |
| `Capacity` | `DataChannelComponent` | `int Capacity` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 715 |
| `Capacity` | `DataChannelCounter` | `uint Capacity` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 105 |
| `Capacity` | `FlowVFXAttributeInterface` | `int Capacity` | `YamaEngine/Particles/FlowVFXSystem.cs` | 444 |
| `Capacity` | `FlowVFXDataChannel` | `int Capacity` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 369 |
| `Capacity` | `FlowVFXDataChannel` | `uint Capacity` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 605 |
| `Capacity` | `FlowVFXParticleDataReal` | `int Capacity` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 29 |
| `Capacity` | `ParticleDistanceSorter` | `int Capacity` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1302 |
| `Capacity` | `ParticleSOA` | `int Capacity` | `YamaEngine/Particles/ParticleModules.cs` | 247 |
| `CastsShadows` | `FlowVFXRenderModule` | `bool CastsShadows` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 533 |
| `CastsShadows` | `RendererModule` | `bool CastsShadows` | `YamaEngine/Particles/ParticleSystem.cs` | 226 |
| `Category` | `ScriptNode` | `ScriptNodeCategory Category` | `YamaEngine/Particles/FlowVFXScript.cs` | 113 |
| `CellSize` | `DIDataInterfaceNeighborGrid` | `float CellSize = 0.5f` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 865 |
| `Center` | `BoxShape` | `Vector3 Center = Vector3.Zero` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 176 |
| `Center` | `CollisionSphereModule` | `Vector3 Center = Vector3.Zero` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 742 |
| `Center` | `CylinderShape` | `Vector3 Center = Vector3.Zero` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 277 |
| `Center` | `DiscShape` | `Vector3 Center = Vector3.Zero` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 464 |
| `Center` | `FlowVFXForceField` | `Vector3 Center` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 642 |
| `Center` | `OrbitModule` | `Vector3 Center = Vector3.Zero` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 505 |
| `Center` | `SphereShape` | `Vector3 Center = Vector3.Zero` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 228 |
| `ChannelCount` | `FlowVFXDataChannelManager` | `int ChannelCount` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 773 |
| `ChannelName` | `DataChannelComponent` | `string ChannelName` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 711 |
| `ChannelType` | `DataChannelComponent` | `DataChannelType ChannelType` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 713 |
| `ChannelType` | `FlowVFXDataChannel` | `DataChannelType ChannelType` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 367 |
| `ChannelType` | `FlowVFXDataChannel` | `uint ChannelType` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 606 |
| `CheckFinished` | `FlowVFXEmitterLifecycle` | `void CheckFinished(int aliveCount)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1237 |
| `CheckTimeBudget` | `FrameBudgetManager` | `void CheckTimeBudget()` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 80 |
| `Cleanup` | `EcsParticleBridge` | `void Cleanup()` | `YamaEngine/Particles/EcsParticleBridge.cs` | 178 |
| `Clear` | `BeamTrail` | `void Clear()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 231 |
| `Clear` | `EcsParticleBridge` | `void Clear(int entityId)` | `YamaEngine/Particles/EcsParticleBridge.cs` | 164 |
| `Clear` | `EmitterInstanceState` | `void Clear()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1320 |
| `Clear` | `FlowVFXEventDispatcher` | `void Clear()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 844 |
| `Clear` | `GPUComputeResourceSet` | `void Clear()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 108 |
| `Clear` | `GPUForceFieldIntegrator` | `void Clear()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1177 |
| `Clear` | `ParticleEventQueue` | `void Clear()` | `YamaEngine/Particles/ParticleModules.cs` | 830 |
| `Clear` | `ParticleModulePipeline` | `void Clear()` | `YamaEngine/Particles/ParticleModules.cs` | 1021 |
| `Clear` | `ParticleRenderBatch` | `void Clear()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 825 |
| `Clear` | `ParticleSOA` | `void Clear()` | `YamaEngine/Particles/ParticleModules.cs` | 315 |
| `Clear` | `ParticleSystemCore` | `void Clear()` | `YamaEngine/Particles/ParticleSystem.cs` | 284 |
| `ClearTargets` | `ChainLightningParams` | `void ClearTargets()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 303 |
| `ClosestPointOnTriangle` | `DIDataInterfaceTriangleLookup` | `static Vector3 ClosestPointOnTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 615 |
| `Colliders` | `GPUParticleSystem` | `IReadOnlyList<GPUColliderData> Colliders` | `YamaEngine/Particles/GPUParticleSystem.cs` | 565 |
| `Collision` | `PresetDataChannels` | `const string Collision = "DC_Collision"` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 885 |
| `CollisionBounce` | `BeamParam` | `float CollisionBounce = 0.3f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 143 |
| `CollisionBoxModule` | `CollisionBoxModule` | `CollisionBoxModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 705 |
| `CollisionCapacity` | `PresetDataChannels` | `const int CollisionCapacity = 4096` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 894 |
| `CollisionDepthBufferModule` | `CollisionDepthBufferModule` | `CollisionDepthBufferModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 778 |
| `CollisionEnabled` | `BeamParam` | `bool CollisionEnabled` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 141 |
| `CollisionEventModule` | `CollisionEventModule` | `CollisionEventModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1061 |
| `CollisionNormal` | `ParticleEvent` | `Vector3 CollisionNormal` | `YamaEngine/Particles/ParticleModules.cs` | 783 |
| `CollisionNormal` | `ParticleEventReal` | `Vector3 CollisionNormal` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 210 |
| `CollisionPlaneModule` | `CollisionPlaneModule` | `CollisionPlaneModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 673 |
| `CollisionSphereModule` | `CollisionSphereModule` | `CollisionSphereModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 747 |
| `Color` | `BeamTrailPoint` | `Vector4 Color` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 240 |
| `Color` | `DIGradientStop` | `Vector4 Color` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 138 |
| `Color` | `FlowVFXEventRecord` | `Vector4 Color` | `YamaEngine/Particles/FlowVFXSystem.cs` | 693 |
| `Color` | `Particle` | `Vector4 Color` | `YamaEngine/Particles/ParticleSystem.cs` | 64 |
| `Color` | `ParticleRenderVertex` | `Vector4 Color` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 814 |
| `Color` | `ParticleSOA` | `Vector4[] Color` | `YamaEngine/Particles/ParticleModules.cs` | 252 |
| `ColorDecayRate` | `BeamTrail` | `float ColorDecayRate = 2f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 189 |
| `ColorModuleV2` | `ColorModuleV2` | `ColorModuleV2()` | `YamaEngine/Particles/ParticleModules.cs` | 631 |
| `ColorUpdateModule` | `ColorUpdateModule` | `ColorUpdateModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 585 |
| `Colors` | `FlowVFXSimulationContext` | `Span<Vector4> Colors` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 779 |
| `Colors` | `ParticleSOA` | `Vector4[] Colors` | `YamaEngine/Particles/ParticleModules.cs` | 267 |
| `Compile` | `FlowVFXScriptCompiler` | `bool Compile(FlowVFXScriptReal script, out string error)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 465 |
| `Compile` | `FlowVFXScriptReal` | `bool Compile(out string error)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 184 |
| `Compile` | `GPUComputeKernel` | `void Compile(RHIDevice device, string hlslSource, string entryPoint)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 146 |
| `Compile` | `ParticleScriptCompiler` | `CompiledParticleScript Compile(ParticleScriptGraph graph)` | `YamaEngine/Particles/FlowVFXScript.cs` | 724 |
| `Compiled` | `FlowVFXScriptReal` | `bool Compiled` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 134 |
| `CompletedLoops` | `FlowVFXEmitterLifecycle` | `int CompletedLoops` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1141 |
| `Compute` | `SpawnDirectionCalculator` | `static Vector3 Compute(` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 507 |
| `ComputeSpawnCount` | `FlowVFXEmitModule` | `int ComputeSpawnCount(float dt, float elapsedTime, ref float timeAccum, ref float burstTimer)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 425 |
| `Configs` | `FlowVFXSubEmitterHandler` | `IReadOnlyList<FlowVFXSubEmitterConfig> Configs` | `YamaEngine/Particles/FlowVFXSystem.cs` | 937 |
| `Configure` | `EmitterSpawnState` | `void Configure(float delayDuration, float loopDuration, int maxLoops)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 87 |
| `Connect` | `ParticleScriptGraph` | `void Connect(ScriptPin fromOutput, ScriptPin toInput)` | `YamaEngine/Particles/FlowVFXScript.cs` | 688 |
| `ConnectedFrom` | `ScriptPin` | `ScriptPin? ConnectedFrom` | `YamaEngine/Particles/FlowVFXScript.cs` | 75 |
| `Constant` | `MinMaxCurve` | `float Constant` | `YamaEngine/Particles/ParticleSystem.cs` | 23 |
| `ConstantBufferRegister` | `FlowVFXParameterBinding` | `uint ConstantBufferRegister` | `YamaEngine/Particles/FlowVFXSystem.cs` | 67 |
| `ConstantFoldingPass` | `FlowVFXScriptCompiler` | `static void ConstantFoldingPass(List<ScriptInstruction> code)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 524 |
| `ConstantValue` | `ParticleCurve` | `float ConstantValue = 1f` | `YamaEngine/Particles/ParticleModules.cs` | 73 |
| `Context` | `ParticleScriptCompiler` | `ScriptCompileContext Context` | `YamaEngine/Particles/FlowVFXScript.cs` | 717 |
| `CopyFromGpuParticles` | `ParticleDataChannelBridge` | `static void CopyFromGpuParticles(this FlowVFXDataChannel channel, RHICommandList cmd,` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 583 |
| `Count` | `DataChannelCounter` | `uint Count` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 103 |
| `Count` | `DataChannelReader` | `int Count` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 243 |
| `Count` | `GPUForceFieldIntegrator` | `int Count` | `YamaEngine/Particles/GPUParticleCompute.cs` | 992 |
| `Count` | `ParticleEventQueue` | `int Count` | `YamaEngine/Particles/ParticleModules.cs` | 827 |
| `Count` | `SpawnBurstEntry` | `int Count` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 243 |
| `Count` | `SpawnRequest` | `int Count` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 598 |
| `CounterBuffer` | `DataChannelBuffer` | `readonly RHIBuffer CounterBuffer` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 172 |
| `CounterBuffer` | `FlowVFXGPUDispatchDesc` | `RHIBuffer? CounterBuffer` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1686 |
| `CounterBuffer` | `GPUParticlePool` | `RHIBuffer? CounterBuffer` | `YamaEngine/Particles/GPUParticleCompute.cs` | 242 |
| `CounterUAV` | `DataChannelBuffer` | `readonly RHIDescriptorHandle CounterUAV` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 174 |
| `CounterUAV` | `DataChannelWriter` | `RHIDescriptorHandle CounterUAV` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 293 |
| `CounterUAV` | `FlowVFXDataChannel` | `RHIDescriptorHandle CounterUAV` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 381 |
| `Create` | `DataChannelComponent` | `static DataChannelComponent Create(string name, DataChannelType type, int capacity, bool isWriter)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 722 |
| `Create` | `DataChannelElement` | `static DataChannelElement Create(Vector3 position, Vector3 velocity, Vector4 color,` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 83 |
| `CreateColor` | `FlowVFXParameter` | `static FlowVFXParameter CreateColor(string name, Vector4 color)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 70 |
| `CreateCurve` | `FlowVFXParameter` | `static FlowVFXParameter CreateCurve(string name, ParticleCurve curve)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 74 |
| `CreateFloat` | `FlowVFXParameter` | `static FlowVFXParameter CreateFloat(string name, float value)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 62 |
| `CreateReader` | `FlowVFXDataChannel` | `DataChannelReader CreateReader(string name = "Reader")` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 414 |
| `CreateReader` | `FlowVFXDataChannelManager` | `DataChannelReader CreateReader(string channelName, string readerName = "Reader")` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 840 |
| `CreateVec3` | `FlowVFXParameter` | `static FlowVFXParameter CreateVec3(string name, Vector3 value)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 66 |
| `CreateWriter` | `FlowVFXDataChannel` | `DataChannelWriter CreateWriter(string name = "Writer")` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 422 |
| `CreateWriter` | `FlowVFXDataChannelManager` | `DataChannelWriter CreateWriter(string channelName, string writerName = "Writer")` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 844 |
| `Cull` | `ParticleFrustumCuller` | `void Cull(RHICommandList cmd, RHIBuffer particleBuffer, RHIBuffer aliveListBuffer,` | `YamaEngine/Particles/GPUParticleCompute.cs` | 771 |
| `CullKernel` | `GPUParticleComputePipeline` | `GPUComputeKernel? CullKernel` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1533 |
| `CullPSO` | `FlowVFXGPUDispatchDesc` | `RHIPipelineState? CullPSO` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1676 |
| `Culler` | `GPUParticleComputePipeline` | `ParticleFrustumCuller? Culler` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1519 |
| `CurlNoiseForceModule` | `CurlNoiseForceModule` | `CurlNoiseForceModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 420 |
| `CurlNoiseFrequency` | `ForceModuleV2` | `float CurlNoiseFrequency = 0.5f` | `YamaEngine/Particles/ParticleModules.cs` | 561 |
| `CurlNoiseFrequency` | `GPUEmitterDesc` | `float CurlNoiseFrequency = 0.5f` | `YamaEngine/Particles/GPUParticleSystem.cs` | 272 |
| `CurlNoiseSpeed` | `ForceModuleV2` | `float CurlNoiseSpeed = 0.2f` | `YamaEngine/Particles/ParticleModules.cs` | 562 |
| `CurlNoiseSpeed` | `GPUEmitterDesc` | `float CurlNoiseSpeed = 0.2f` | `YamaEngine/Particles/GPUParticleSystem.cs` | 273 |
| `CurlNoiseStrength` | `ForceModuleV2` | `float CurlNoiseStrength` | `YamaEngine/Particles/ParticleModules.cs` | 560 |
| `CurlNoiseStrength` | `GPUEmitterDesc` | `float CurlNoiseStrength = 0f` | `YamaEngine/Particles/GPUParticleSystem.cs` | 271 |
| `CurrentDepth` | `FlowVFXSubEmitterHandler` | `int CurrentDepth` | `YamaEngine/Particles/FlowVFXSystem.cs` | 940 |
| `CurrentReadBuffer` | `GPUParticlePool` | `RHIBuffer? CurrentReadBuffer` | `YamaEngine/Particles/GPUParticleCompute.cs` | 257 |
| `CurrentWriteBuffer` | `GPUParticlePool` | `RHIBuffer? CurrentWriteBuffer` | `YamaEngine/Particles/GPUParticleCompute.cs` | 259 |
| `CurveIndex` | `CurveSampleNode` | `int CurveIndex` | `YamaEngine/Particles/FlowVFXScript.cs` | 446 |
| `CurveKey` | `CurveKey` | `CurveKey(float time, float value, float inT = 0f, float outT = 0f)` | `YamaEngine/Particles/ParticleModules.cs` | 57 |
| `CurveSampleNode` | `CurveSampleNode` | `CurveSampleNode(uint id, int curveIdx = 0) : base(id, "CurveSample", ScriptNodeCategory.Sampling)` | `YamaEngine/Particles/FlowVFXScript.cs` | 447 |
| `CurveSampler` | `GPUParticleComputePipeline` | `GPUCurveSampler? CurveSampler` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1523 |
| `CurveValue` | `FlowVFXParameter` | `ParticleCurve CurveValue` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 55 |
| `Cycles` | `ParticleBurst` | `int Cycles = 1` | `YamaEngine/Particles/ParticleSystem.cs` | 88 |
| `DICurveKey` | `DICurveKey` | `DICurveKey(float time, float value, float inT = 0f, float outT = 0f)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 57 |
| `DIDataInterfaceCurve` | `DIDataInterfaceCurve` | `DIDataInterfaceCurve()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 69 |
| `DIDataInterfaceGradient` | `DIDataInterfaceGradient` | `DIDataInterfaceGradient()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 153 |
| `DIDataInterfaceGrid2D` | `DIDataInterfaceGrid2D` | `DIDataInterfaceGrid2D()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 672 |
| `DIDataInterfaceNeighborGrid` | `DIDataInterfaceNeighborGrid` | `DIDataInterfaceNeighborGrid()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 870 |
| `DIDataInterfaceNoise` | `DIDataInterfaceNoise` | `DIDataInterfaceNoise() : this(2024)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 267 |
| `DIDataInterfaceNoise` | `DIDataInterfaceNoise` | `DIDataInterfaceNoise(int seed)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 269 |
| `DIDataInterfaceRamp` | `DIDataInterfaceRamp` | `DIDataInterfaceRamp()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 207 |
| `DIDataInterfaceSparseGrid` | `DIDataInterfaceSparseGrid` | `DIDataInterfaceSparseGrid()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 779 |
| `DIDataInterfaceTriangleLookup` | `DIDataInterfaceTriangleLookup` | `DIDataInterfaceTriangleLookup()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 582 |
| `DIDataInterfaceVectorField` | `DIDataInterfaceVectorField` | `DIDataInterfaceVectorField()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 490 |
| `DIGradientStop` | `DIGradientStop` | `DIGradientStop(float t, Vector4 c)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 139 |
| `Damage` | `PresetDataChannels` | `const string Damage = "DC_Damage"` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 887 |
| `DamageCapacity` | `PresetDataChannels` | `const int DamageCapacity = 1024` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 896 |
| `Data` | `EmitterInstanceState` | `ParticleSOA Data` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1288 |
| `Data` | `EmitterRuntimeState` | `ParticleSOA Data` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1623 |
| `Data` | `FlowVFXParticleSimulationReal` | `FlowVFXParticleDataReal Data` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 230 |
| `Data` | `FlowVFXSimulationReal` | `FlowVFXParticleDataReal Data` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 299 |
| `Data` | `ModuleContext` | `ParticleSOA Data` | `YamaEngine/Particles/ParticleModules.cs` | 384 |
| `Data` | `ParticleModulePipeline` | `ParticleSOA? Data` | `YamaEngine/Particles/ParticleModules.cs` | 971 |
| `DataChannelBuffer` | `DataChannelBuffer` | `DataChannelBuffer(RHIDevice device, int capacity, string name)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 181 |
| `DataChannelPumpSystem` | `DataChannelPumpSystem` | `DataChannelPumpSystem(FlowVFXDataChannelManager manager)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 744 |
| `DataChannelReader` | `DataChannelReader` | `DataChannelReader(FlowVFXDataChannel channel, string name)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 236 |
| `DataChannelWriter` | `DataChannelWriter` | `DataChannelWriter(FlowVFXDataChannel channel, string name)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 284 |
| `DeadCodeEliminationPass` | `FlowVFXScriptCompiler` | `static void DeadCodeEliminationPass(List<ScriptInstruction> code)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 590 |
| `DeadCount` | `ParticlePoolCounters` | `uint DeadCount` | `YamaEngine/Particles/GPUParticleCompute.cs` | 211 |
| `DeadListBuffer` | `FlowVFXGPUDispatchDesc` | `RHIBuffer? DeadListBuffer` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1684 |
| `DeadListBuffer` | `GPUParticlePool` | `RHIBuffer? DeadListBuffer` | `YamaEngine/Particles/GPUParticleCompute.cs` | 240 |
| `DeathEventModule` | `DeathEventModule` | `DeathEventModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1038 |
| `Default` | `BeamSource` | `static BeamSource Default` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 60 |
| `DefaultValue` | `ParameterNode` | `Vector4 DefaultValue = Vector4.One` | `YamaEngine/Particles/FlowVFXScript.cs` | 413 |
| `DefaultValue` | `ScriptParameter` | `Vector4 DefaultValue` | `YamaEngine/Particles/FlowVFXScript.cs` | 525 |
| `DelayDuration` | `FlowVFXEmitterReal` | `float DelayDuration` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 682 |
| `DelayStart` | `FlowVFXEmitterLifecycle` | `float DelayStart = 0f` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1111 |
| `DeltaTime` | `FlowVFXSimulationContext` | `float DeltaTime` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 769 |
| `DeltaTime` | `ModuleContext` | `float DeltaTime` | `YamaEngine/Particles/ParticleModules.cs` | 378 |
| `Density` | `DIDataInterfaceGrid2D` | `float[] Density` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 668 |
| `Depth` | `DIDataInterfaceVectorField` | `int Width, Height, Depth` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 485 |
| `DestroyChannel` | `FlowVFXDataChannelManager` | `bool DestroyChannel(string name)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 802 |
| `Detail` | `LightningParams` | `float Detail = 4f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 261 |
| `Direction` | `BeamSource` | `Vector3 Direction` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 52 |
| `Direction` | `FlowVFXForceField` | `Vector3 Direction` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 637 |
| `DirectionConeHalfAngle` | `FlowVFXEmitterReal` | `float DirectionConeHalfAngle = MathF.PI / 8f` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 709 |
| `DirectionMode` | `FlowVFXEmitterReal` | `SpawnDirectionMode DirectionMode = SpawnDirectionMode.Normal` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 703 |
| `DirectionSpread` | `BeamSource` | `float DirectionSpread` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 58 |
| `Disassemble` | `FlowVFXScriptCompiler` | `static string Disassemble(FlowVFXScriptReal script)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 606 |
| `Discard` | `DataChannelWriter` | `void Discard()` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 328 |
| `Dispatch` | `CompiledParticleScript` | `void Dispatch(RHICommandList cmd, RHIRootSignature rootSig, int aliveCount)` | `YamaEngine/Particles/FlowVFXScript.cs` | 870 |
| `Dispatch` | `FlowVFXEventDispatcher` | `void Dispatch()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 818 |
| `Dispatch` | `GPUComputeKernel` | `void Dispatch(RHICommandList cmd, int threadCount)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 161 |
| `Dispatch` | `ParticleEventQueue` | `void Dispatch()` | `YamaEngine/Particles/ParticleModules.cs` | 844 |
| `Dispose` | `CompiledParticleScript` | `void Dispose()` | `YamaEngine/Particles/FlowVFXScript.cs` | 894 |
| `Dispose` | `DataChannelBuffer` | `void Dispose()` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 212 |
| `Dispose` | `EcsParticleBridge` | `void Dispose()` | `YamaEngine/Particles/EcsParticleBridge.cs` | 37 |
| `Dispose` | `EmitterInstanceState` | `void Dispose()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1322 |
| `Dispose` | `EmitterRuntimeState` | `void Dispose()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1651 |
| `Dispose` | `FlowVFXAttributeInterface` | `void Dispose()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 664 |
| `Dispose` | `FlowVFXCPUSimulator` | `void Dispose()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1607 |
| `Dispose` | `FlowVFXDataChannel` | `void Dispose()` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 520 |
| `Dispose` | `FlowVFXDataChannelManager` | `void Dispose()` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 864 |
| `Dispose` | `FlowVFXGPUComputeDispatcher` | `void Dispose()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1825 |
| `Dispose` | `FlowVFXInstance` | `void Dispose()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1271 |
| `Dispose` | `FlowVFXParameterStore` | `void Dispose()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 388 |
| `Dispose` | `FlowVFXSystemRuntime` | `void Dispose()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 2010 |
| `Dispose` | `GPUComputeKernel` | `void Dispose()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 191 |
| `Dispose` | `GPUCurveSampler` | `void Dispose()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 962 |
| `Dispose` | `GPUForceFieldIntegrator` | `void Dispose()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1274 |
| `Dispose` | `GPUParticleComputePipeline` | `void Dispose()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1939 |
| `Dispose` | `GPUParticlePool` | `void Dispose()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 424 |
| `Dispose` | `GPUParticleSystem` | `void Dispose()` | `YamaEngine/Particles/GPUParticleSystem.cs` | 1184 |
| `Dispose` | `IndirectDrawGenerator` | `void Dispose()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 584 |
| `Dispose` | `ParticleDistanceSorter` | `void Dispose()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1471 |
| `Dispose` | `ParticleFrustumCuller` | `void Dispose()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 798 |
| `Dispose` | `ParticleSOA` | `void Dispose()` | `YamaEngine/Particles/ParticleModules.cs` | 362 |
| `Dispose` | `ScriptParameterBinding` | `void Dispose()` | `YamaEngine/Particles/FlowVFXScript.cs` | 663 |
| `DistanceAccumulator` | `EmissionModule` | `float DistanceAccumulator` | `YamaEngine/Particles/ParticleSystem.cs` | 80 |
| `DistanceFalloff` | `ChainLightningParams` | `float DistanceFalloff = 0.5f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 288 |
| `DistancePerParticle` | `FlowVFXEmitterReal` | `float DistancePerParticle = 0.5f` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 678 |
| `DistanceTraveled` | `FlowVFXParticleDataReal` | `float[] DistanceTraveled` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 41 |
| `DistortionFrequency` | `BeamParam` | `float DistortionFrequency = 3f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 135 |
| `DistortionStrength` | `BeamParam` | `float DistortionStrength` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 133 |
| `DoubleSided` | `SpriteRendererModule` | `bool DoubleSided = true` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 842 |
| `Drag` | `DragModule` | `float Drag = 0.5f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 271 |
| `Drag` | `GPUEmitterDesc` | `float Drag = 0.1f` | `YamaEngine/Particles/GPUParticleSystem.cs` | 268 |
| `DragModule` | `DragModule` | `DragModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 273 |
| `Dt` | `FlowVFXScriptVM` | `float Dt` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 220 |
| `Duration` | `FlowVFXEmitter` | `float Duration = 5f` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 847 |
| `Duration` | `FlowVFXEmitterLifecycle` | `float Duration = 5f` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1113 |
| `Duration` | `ParticleEffect` | `float Duration = 5f` | `YamaEngine/Particles/ParticleSystem.cs` | 429 |
| `Duration` | `ParticleSystemCore` | `float Duration = 5f` | `YamaEngine/Particles/ParticleSystem.cs` | 236 |
| `EcsParticleBridge` | `EcsParticleBridge` | `EcsParticleBridge(EntityComponentSystem ecs)` | `YamaEngine/Particles/EcsParticleBridge.cs` | 32 |
| `ElapsedTime` | `EmitterInstanceState` | `float ElapsedTime` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1289 |
| `ElapsedTime` | `EmitterRuntimeState` | `float ElapsedTime` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1627 |
| `ElapsedTime` | `FlowVFXCPUSimulator` | `float ElapsedTime` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1299 |
| `ElapsedTime` | `FlowVFXEmitterLifecycle` | `float ElapsedTime` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1139 |
| `ElapsedTime` | `FlowVFXSimulationContext` | `float ElapsedTime` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 770 |
| `ElapsedTime` | `ModuleContext` | `float ElapsedTime` | `YamaEngine/Particles/ParticleModules.cs` | 379 |
| `ElementBuffer` | `DataChannelBuffer` | `readonly RHIBuffer ElementBuffer` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 166 |
| `EmissionDirection` | `EmitterModuleV2` | `Vector3 EmissionDirection = Vector3.UnitY` | `YamaEngine/Particles/ParticleModules.cs` | 433 |
| `EmissionDirection` | `FlowVFXSubEmitterConfig` | `Vector3 EmissionDirection = Vector3.UnitY` | `YamaEngine/Particles/FlowVFXSystem.cs` | 902 |
| `EmissionDirection` | `SubEmitterDesc` | `Vector3 EmissionDirection = Vector3.UnitY` | `YamaEngine/Particles/ParticleModules.cs` | 890 |
| `EmissionMode` | `BeamEmitter` | `BeamEmissionMode EmissionMode = BeamEmissionMode.Target` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 350 |
| `EmissionMode` | `FlowVFXEmitter` | `FlowVFXEmissionMode EmissionMode = FlowVFXEmissionMode.Continuous` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 831 |
| `Emit` | `EcsParticleBridge` | `void Emit(int entityId, int count)` | `YamaEngine/Particles/EcsParticleBridge.cs` | 171 |
| `Emit` | `ParticleSystemCore` | `void Emit(int count, Vector3? position = null)` | `YamaEngine/Particles/ParticleSystem.cs` | 292 |
| `Emit` | `ShapeType` | `void Emit(out Vector3 pos, out Vector3 dir)` | `YamaEngine/Particles/ParticleSystem.cs` | 124 |
| `EmitExpression` | `ApplyForceNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 489 |
| `EmitExpression` | `ApplyGravityNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 505 |
| `EmitExpression` | `CurveSampleNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 453 |
| `EmitExpression` | `FloatConstantNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 373 |
| `EmitExpression` | `GetAgeNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 213 |
| `EmitExpression` | `GetColorNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 222 |
| `EmitExpression` | `GetPositionNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 197 |
| `EmitExpression` | `GetRandomNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 230 |
| `EmitExpression` | `GetVelocityNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 205 |
| `EmitExpression` | `LerpNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 324 |
| `EmitExpression` | `OnCollideNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 182 |
| `EmitExpression` | `OnSpawnNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 170 |
| `EmitExpression` | `OnUpdateNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 160 |
| `EmitExpression` | `Op` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 299 |
| `EmitExpression` | `Op` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 346 |
| `EmitExpression` | `ParameterNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 423 |
| `EmitExpression` | `RandomRangeNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 470 |
| `EmitExpression` | `ScriptNode` | `abstract string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 140 |
| `EmitExpression` | `SetColorNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 275 |
| `EmitExpression` | `SetPositionNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 243 |
| `EmitExpression` | `SetVelocityNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 259 |
| `EmitExpression` | `Vector3ConstantNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 383 |
| `EmitExpression` | `Vector4ConstantNode` | `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | `YamaEngine/Particles/FlowVFXScript.cs` | 396 |
| `EmitKernel` | `GPUParticleComputePipeline` | `GPUComputeKernel? EmitKernel` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1529 |
| `EmitPSO` | `FlowVFXGPUDispatchDesc` | `RHIPipelineState? EmitPSO` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1674 |
| `EmitPSO` | `FlowVFXGPUSimDispatch` | `RHIPipelineState? EmitPSO` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 995 |
| `EmittedThisFrame` | `ParticlePoolCounters` | `uint EmittedThisFrame` | `YamaEngine/Particles/GPUParticleCompute.cs` | 213 |
| `Emitter` | `EmitterInstanceState` | `readonly FlowVFXEmitter Emitter` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1287 |
| `Emitter` | `EmitterRuntimeState` | `readonly FlowVFXEmitter Emitter` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1621 |
| `Emitter` | `FlowVFXParticleSimulationReal` | `FlowVFXEmitterReal? Emitter` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 244 |
| `EmitterInstanceState` | `EmitterInstanceState` | `EmitterInstanceState(FlowVFXEmitter emitter)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1295 |
| `EmitterPosition` | `FlowVFXSimulationContext` | `Vector3 EmitterPosition` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 772 |
| `EmitterPosition` | `FlowVFXSimulationReal` | `Vector3 EmitterPosition = Vector3.Zero` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 293 |
| `EmitterPosition` | `ModuleContext` | `Vector3 EmitterPosition` | `YamaEngine/Particles/ParticleModules.cs` | 381 |
| `EmitterRotation` | `FlowVFXSimulationReal` | `Quaternion EmitterRotation = Quaternion.Identity` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 296 |
| `EmitterRuntimeState` | `EmitterRuntimeState` | `EmitterRuntimeState(FlowVFXEmitter emitter)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1632 |
| `EmitterStates` | `FlowVFXCPUSimulator` | `IReadOnlyList<EmitterRuntimeState> EmitterStates` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1605 |
| `EmitterStates` | `FlowVFXInstance` | `IReadOnlyList<EmitterInstanceState> EmitterStates` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1258 |
| `EmitterStates` | `FlowVFXSystemRuntime` | `IReadOnlyList<EmitterRuntimeState> EmitterStates` | `YamaEngine/Particles/FlowVFXSystem.cs` | 2001 |
| `EmitterTime` | `EmitterSpawnState` | `float EmitterTime` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 70 |
| `EmitterTransform` | `FlowVFXEmitterReal` | `Matrix4x4 EmitterTransform` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 726 |
| `EnableBursts` | `SpawnAccumulator` | `bool EnableBursts = true` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 132 |
| `EnableDistanceCulling` | `ParticleFrustumCuller` | `bool EnableDistanceCulling = true` | `YamaEngine/Particles/GPUParticleCompute.cs` | 623 |
| `EnableDistanceSpawn` | `SpawnAccumulator` | `bool EnableDistanceSpawn` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 135 |
| `EnableFrustumCulling` | `ParticleFrustumCuller` | `bool EnableFrustumCulling = true` | `YamaEngine/Particles/GPUParticleCompute.cs` | 621 |
| `EnableRate` | `SpawnAccumulator` | `bool EnableRate = true` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 129 |
| `Enabled` | `BeamBranch` | `bool Enabled` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 158 |
| `Enabled` | `BeamEmitter` | `bool Enabled = true` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 345 |
| `Enabled` | `ChainLightningParams` | `bool Enabled` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 282 |
| `Enabled` | `ColorModule` | `bool Enabled` | `YamaEngine/Particles/ParticleSystem.cs` | 209 |
| `Enabled` | `DataChannelComponent` | `bool Enabled` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 719 |
| `Enabled` | `EmissionModule` | `bool Enabled = true` | `YamaEngine/Particles/ParticleSystem.cs` | 74 |
| `Enabled` | `FlowVFXEmitter` | `bool Enabled = true` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 828 |
| `Enabled` | `FlowVFXModule` | `bool Enabled = true` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 326 |
| `Enabled` | `FlowVFXModuleReal` | `bool Enabled = true` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 53 |
| `Enabled` | `FlowVFXSystem` | `bool Enabled = true` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 909 |
| `Enabled` | `ForceModule` | `bool Enabled` | `YamaEngine/Particles/ParticleSystem.cs` | 175 |
| `Enabled` | `LightningParams` | `bool Enabled` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 255 |
| `Enabled` | `ParticleModuleBase` | `bool Enabled = true` | `YamaEngine/Particles/ParticleModules.cs` | 395 |
| `Enabled` | `ParticleSystemCore` | `bool Enabled = true` | `YamaEngine/Particles/ParticleSystem.cs` | 233 |
| `Enabled` | `RotationModule` | `bool Enabled` | `YamaEngine/Particles/ParticleSystem.cs` | 194 |
| `Enabled` | `SizeModule` | `bool Enabled` | `YamaEngine/Particles/ParticleSystem.cs` | 201 |
| `Enabled` | `VelocityModule` | `bool Enabled = true` | `YamaEngine/Particles/ParticleSystem.cs` | 187 |
| `End` | `BeamSegment` | `Vector3 End` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 318 |
| `EndColor` | `BeamSegment` | `Vector4 EndColor` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 326 |
| `EndWidth` | `BeamSegment` | `float EndWidth` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 322 |
| `Enqueue` | `FlowVFXEventDispatcher` | `void Enqueue(in FlowVFXEventRecord evt)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 757 |
| `Enqueue` | `ParticleEventQueue` | `void Enqueue(ParticleEventType type, int index, Vector3 pos)` | `YamaEngine/Particles/ParticleModules.cs` | 801 |
| `Enqueue` | `ParticleEventQueue` | `void Enqueue(ParticleEventReal evt)` | `YamaEngine/Particles/ParticleModules.cs` | 807 |
| `EnqueueCollision` | `FlowVFXEventDispatcher` | `void EnqueueCollision(string emitter, int index, Vector3 pos, Vector3 normal, Vector3 vel, float timestamp)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 792 |
| `EnqueueDeath` | `FlowVFXEventDispatcher` | `void EnqueueDeath(string emitter, int index, Vector3 pos, Vector3 vel, Vector4 color, float normalizedAge, float timestamp)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 776 |
| `EnqueueDeferred` | `FlowVFXEventDispatcher` | `void EnqueueDeferred(in FlowVFXEventRecord evt)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 808 |
| `EnqueueSpawn` | `FlowVFXEventDispatcher` | `void EnqueueSpawn(string emitter, int index, Vector3 pos, float timestamp)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 763 |
| `Evaluate` | `ColorCurve` | `Vector4 Evaluate(float t, float rand = 0f)` | `YamaEngine/Particles/ParticleModules.cs` | 206 |
| `Evaluate` | `MinMaxCurve` | `float Evaluate(float t, float random)` | `YamaEngine/Particles/ParticleSystem.cs` | 47 |
| `Evaluate` | `ParticleCurve` | `float Evaluate(float t, float randomFactor = 0f)` | `YamaEngine/Particles/ParticleModules.cs` | 87 |
| `EvaluateColor` | `FlowVFXParameter` | `Vector4 EvaluateColor(float t, float random = 0f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 105 |
| `EvaluateFloat` | `FlowVFXParameter` | `float EvaluateFloat(float t, float random = 0f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 78 |
| `EvaluateVector3` | `FlowVFXParameter` | `Vector3 EvaluateVector3(float t, float random = 0f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 93 |
| `EventDispatcher` | `FlowVFXCPUSimulator` | `FlowVFXEventDispatcher EventDispatcher` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1303 |
| `EventType` | `FlowVFXEventModule` | `FlowVFXEventType EventType = FlowVFXEventType.Collision` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 589 |
| `Events` | `FlowVFXParticleSimulationReal` | `ParticleEventQueue Events` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 256 |
| `Events` | `FlowVFXSimulationReal` | `ParticleEventQueue Events` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 302 |
| `Events` | `ModuleContext` | `ParticleEventQueue Events` | `YamaEngine/Particles/ParticleModules.cs` | 385 |
| `Events` | `ParticleEventQueue` | `IReadOnlyList<ParticleEvent> Events` | `YamaEngine/Particles/ParticleModules.cs` | 855 |
| `Events` | `ParticleModulePipeline` | `ParticleEventQueue Events` | `YamaEngine/Particles/ParticleModules.cs` | 973 |
| `Execute` | `AttractionForceModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 325 |
| `Execute` | `BeamRendererModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 991 |
| `Execute` | `CollisionBoxModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 707 |
| `Execute` | `CollisionDepthBufferModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 780 |
| `Execute` | `CollisionEventModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1063 |
| `Execute` | `CollisionModuleV2` | `override void Execute(ref ModuleContext ctx)` | `YamaEngine/Particles/ParticleModules.cs` | 711 |
| `Execute` | `CollisionPlaneModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 675 |
| `Execute` | `CollisionSphereModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 749 |
| `Execute` | `ColorModuleV2` | `override void Execute(ref ModuleContext ctx)` | `YamaEngine/Particles/ParticleModules.cs` | 641 |
| `Execute` | `ColorUpdateModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 587 |
| `Execute` | `CurlNoiseForceModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 422 |
| `Execute` | `DeathEventModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1040 |
| `Execute` | `DragModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 275 |
| `Execute` | `EmitterModuleV2` | `override void Execute(ref ModuleContext ctx)` | `YamaEngine/Particles/ParticleModules.cs` | 439 |
| `Execute` | `FlowVFXEmitModule` | `override void Execute(FlowVFXSimulationContext ctx)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 407 |
| `Execute` | `FlowVFXEventModule` | `override void Execute(FlowVFXSimulationContext ctx)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 607 |
| `Execute` | `FlowVFXForceModule` | `override void Execute(FlowVFXSimulationContext ctx)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 684 |
| `Execute` | `FlowVFXModule` | `abstract void Execute(FlowVFXSimulationContext ctx)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 370 |
| `Execute` | `FlowVFXModuleReal` | `abstract void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 59 |
| `Execute` | `FlowVFXRenderModule` | `override void Execute(FlowVFXSimulationContext ctx)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 559 |
| `Execute` | `FlowVFXScriptVM` | `bool Execute(FlowVFXScriptReal script, FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 226 |
| `Execute` | `FlowVFXUpdateModule` | `override void Execute(FlowVFXSimulationContext ctx)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 477 |
| `Execute` | `ForceModuleV2` | `override void Execute(ref ModuleContext ctx)` | `YamaEngine/Particles/ParticleModules.cs` | 564 |
| `Execute` | `GravityModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 258 |
| `Execute` | `InitializeColorModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 132 |
| `Execute` | `InitializeLifeModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 196 |
| `Execute` | `InitializeMassModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 236 |
| `Execute` | `InitializePositionModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 93 |
| `Execute` | `InitializeRotationModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 217 |
| `Execute` | `InitializeSizeModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 176 |
| `Execute` | `InitializeVelocityModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 109 |
| `Execute` | `LifetimeModuleV2` | `override void Execute(ref ModuleContext ctx)` | `YamaEngine/Particles/ParticleModules.cs` | 530 |
| `Execute` | `LifetimeUpdateModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 569 |
| `Execute` | `MeshRendererModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 958 |
| `Execute` | `OrbitModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 512 |
| `Execute` | `ParticleModuleBase` | `abstract void Execute(ref ModuleContext ctx)` | `YamaEngine/Particles/ParticleModules.cs` | 402 |
| `Execute` | `RepulsionForceModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 356 |
| `Execute` | `RibbonRendererModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 908 |
| `Execute` | `RotationModuleV2` | `override void Execute(ref ModuleContext ctx)` | `YamaEngine/Particles/ParticleModules.cs` | 685 |
| `Execute` | `RotationUpdateModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 629 |
| `Execute` | `SizeModuleV2` | `override void Execute(ref ModuleContext ctx)` | `YamaEngine/Particles/ParticleModules.cs` | 663 |
| `Execute` | `SizeUpdateModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 614 |
| `Execute` | `SpawnEventModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1083 |
| `Execute` | `SpriteRendererModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 850 |
| `Execute` | `SubEmitterModule` | `override void Execute(ref ModuleContext ctx)` | `YamaEngine/Particles/ParticleModules.cs` | 902 |
| `Execute` | `TurbulenceModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 486 |
| `Execute` | `VelocityConstrainModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 544 |
| `Execute` | `VelocityModuleV2` | `override void Execute(ref ModuleContext ctx)` | `YamaEngine/Particles/ParticleModules.cs` | 603 |
| `Execute` | `VortexModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 385 |
| `Execute` | `WindForceModule` | `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 302 |
| `ExecutionOrder` | `FlowVFXModule` | `int ExecutionOrder = 100` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 327 |
| `ExecutionOrder` | `ParticleModuleBase` | `int ExecutionOrder = 100` | `YamaEngine/Particles/ParticleModules.cs` | 397 |
| `ExternalName` | `ScriptParameterBinding` | `string ExternalName = ""` | `YamaEngine/Particles/FlowVFXScript.cs` | 596 |
| `Extra` | `ScriptInstruction` | `short Extra` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 69 |
| `FadeAlphaOnly` | `ColorUpdateModule` | `bool FadeAlphaOnly` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 584 |
| `Falloff` | `AttractionForceModule` | `float Falloff = 2f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 320 |
| `Falloff` | `FlowVFXForceField` | `float Falloff` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 641 |
| `FindChannel` | `FlowVFXDataChannelManager` | `FlowVFXDataChannel FindChannel(string name)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 798 |
| `FindClosestTriangle` | `DIDataInterfaceTriangleLookup` | `int FindClosestTriangle(Vector3 query)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 587 |
| `FixedDt` | `FlowVFXParticleSimulationReal` | `float FixedDt = 1f / 60f` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 272 |
| `Flags` | `FlowVFXSimulationContext` | `Span<uint> Flags` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 786 |
| `FlickerIntensity` | `LightningParams` | `float FlickerIntensity = 0.3f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 265 |
| `FlickerSpeed` | `LightningParams` | `float FlickerSpeed = 10f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 263 |
| `FloatConstantNode` | `FloatConstantNode` | `FloatConstantNode(uint id, float v = 1f) : base(id, "FloatConst", ScriptNodeCategory.Constant)` | `YamaEngine/Particles/FlowVFXScript.cs` | 368 |
| `FloatValue` | `FlowVFXParameter` | `float FloatValue` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 51 |
| `FloatValue` | `ScriptParameterReal` | `float FloatValue` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 89 |
| `FlowVFXCPUSimulator` | `FlowVFXCPUSimulator` | `FlowVFXCPUSimulator(FlowVFXSystem system, FlowVFXParameterStore? parameterStore = null)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1319 |
| `FlowVFXCurveDataInterface` | `FlowVFXCurveDataInterface` | `FlowVFXCurveDataInterface()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 193 |
| `FlowVFXDataChannel` | `FlowVFXDataChannel` | `FlowVFXDataChannel(RHIDevice device, string name, DataChannelType type, int capacity)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 388 |
| `FlowVFXDataChannelManager` | `FlowVFXDataChannelManager` | `FlowVFXDataChannelManager(RHIDevice device, EntityComponentSystem ecs)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 778 |
| `FlowVFXEmitModule` | `FlowVFXEmitModule` | `FlowVFXEmitModule()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 401 |
| `FlowVFXEmitterReal` | `FlowVFXEmitterReal` | `FlowVFXEmitterReal()` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 738 |
| `FlowVFXEventModule` | `FlowVFXEventModule` | `FlowVFXEventModule()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 601 |
| `FlowVFXEventRecordHandler` | `FlowVFXEventRecord` | `delegate void FlowVFXEventRecordHandler(ref FlowVFXEventRecord evt)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 708 |
| `FlowVFXForceModule` | `FlowVFXForceModule` | `FlowVFXForceModule()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 654 |
| `FlowVFXGPUComputeDispatcher` | `FlowVFXGPUComputeDispatcher` | `FlowVFXGPUComputeDispatcher(RHIDevice device, FlowVFXParameterStore? parameterStore = null)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1713 |
| `FlowVFXInstance` | `FlowVFXInstance` | `FlowVFXInstance(FlowVFXSystem system)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1029 |
| `FlowVFXMeshDataInterface` | `FlowVFXMeshDataInterface` | `FlowVFXMeshDataInterface()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 264 |
| `FlowVFXModule` | `FlowVFXEmitter` | `T AddModule<T>(T module) where T : FlowVFXModule` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 850 |
| `FlowVFXNoiseDataInterface` | `FlowVFXNoiseDataInterface` | `FlowVFXNoiseDataInterface()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 230 |
| `FlowVFXParticleDataReal` | `FlowVFXParticleDataReal` | `FlowVFXParticleDataReal(int capacity)` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 52 |
| `FlowVFXParticleSimulationReal` | `FlowVFXParticleSimulationReal` | `FlowVFXParticleSimulationReal() : this(1024)` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 276 |
| `FlowVFXParticleSimulationReal` | `FlowVFXParticleSimulationReal` | `FlowVFXParticleSimulationReal(int maxParticles)` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 278 |
| `FlowVFXRenderModule` | `FlowVFXRenderModule` | `FlowVFXRenderModule()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 553 |
| `FlowVFXSimulationReal` | `FlowVFXSimulationReal` | `FlowVFXSimulationReal(int maxParticles)` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 337 |
| `FlowVFXSystemRuntime` | `FlowVFXSystemRuntime` | `FlowVFXSystemRuntime(FlowVFXSystem system, RHIDevice? device = null)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1900 |
| `FlowVFXTextureDataInterface` | `FlowVFXTextureDataInterface` | `FlowVFXTextureDataInterface()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 285 |
| `FlowVFXUpdateModule` | `FlowVFXUpdateModule` | `FlowVFXUpdateModule()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 471 |
| `Flush` | `DataChannelWriter` | `void Flush(RHICommandList cmd)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 310 |
| `ForEachActive` | `FlowVFXModuleReal` | `void ForEachActive(FlowVFXParticleDataReal particles, int startIndex, int count, Action<int, float> body)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 62 |
| `ForEachAlive` | `ParticleModuleBase` | `static void ForEachAlive(ParticleSOA data, Action<int> body)` | `YamaEngine/Particles/ParticleModules.cs` | 408 |
| `ForSingle` | `FlowVFXModuleReal` | `void ForSingle(FlowVFXParticleDataReal particles, int startIndex, int count, Action<int, float> body)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 74 |
| `ForceFieldBuffer` | `GPUForceFieldIntegrator` | `RHIBuffer? ForceFieldBuffer` | `YamaEngine/Particles/GPUParticleCompute.cs` | 990 |
| `ForceFields` | `GPUForceFieldIntegrator` | `IReadOnlyList<GPUForceFieldData> ForceFields` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1272 |
| `ForceFields` | `GPUParticleSystem` | `IReadOnlyList<GPUForceFieldData> ForceFields` | `YamaEngine/Particles/GPUParticleSystem.cs` | 563 |
| `ForceIntegrator` | `GPUParticleComputePipeline` | `GPUForceFieldIntegrator? ForceIntegrator` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1525 |
| `ForkDepth` | `LightningParams` | `int ForkDepth = 2` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 273 |
| `Frame` | `DataChannelCounter` | `uint Frame` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 107 |
| `Frame` | `FlowVFXDataChannelManager` | `uint Frame` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 771 |
| `FrameIndex` | `ParticlePoolCounters` | `uint FrameIndex` | `YamaEngine/Particles/GPUParticleCompute.cs` | 223 |
| `Frequency` | `CurlNoiseForceModule` | `float Frequency = 0.5f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 413 |
| `Frequency` | `DIDataInterfaceNoise` | `float Frequency = 1f` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 258 |
| `Frequency` | `FlowVFXForceField` | `float Frequency` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 639 |
| `Frequency` | `FlowVFXNoiseDataInterface` | `float Frequency = 1f` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 223 |
| `Frequency` | `TurbulenceModule` | `float Frequency = 0.3f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 479 |
| `Friction` | `CollisionBoxModule` | `float Friction = 0.1f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 702 |
| `Friction` | `CollisionDepthBufferModule` | `float Friction = 0.2f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 775 |
| `Friction` | `CollisionModuleV2` | `float Friction = 0.1f` | `YamaEngine/Particles/ParticleModules.cs` | 707 |
| `Friction` | `CollisionPlaneModule` | `float Friction = 0.1f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 670 |
| `Friction` | `CollisionSphereModule` | `float Friction = 0.1f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 745 |
| `Friction` | `FlowVFXEventModule` | `float Friction = 0.1f` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 593 |
| `GPUComputeKernel` | `GPUComputeKernel` | `GPUComputeKernel(string name, GPUComputeShaderStage stage)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 139 |
| `GPUCurveSampler` | `GPUCurveSampler` | `GPUCurveSampler(RHIDevice device)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 829 |
| `GPUDispatch` | `FlowVFXInstance` | `FlowVFXGPUSimDispatch GPUDispatch` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1027 |
| `GPUDispatcher` | `FlowVFXSystemRuntime` | `FlowVFXGPUComputeDispatcher? GPUDispatcher` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1885 |
| `GPUForceFieldIntegrator` | `GPUForceFieldIntegrator` | `GPUForceFieldIntegrator(RHIDevice device)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 997 |
| `GPUParticleComputePipeline` | `GPUParticleComputePipeline` | `GPUParticleComputePipeline(RHIDevice device)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1538 |
| `GPUParticlePool` | `GPUParticlePool` | `GPUParticlePool(RHIDevice device)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 264 |
| `GPUParticleSystem` | `GPUParticleSystem` | `GPUParticleSystem(RHIDevice device)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 567 |
| `Gain` | `CurlNoiseForceModule` | `float Gain = 0.5f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 417 |
| `Gain` | `DIDataInterfaceNoise` | `float Gain = 0.5f` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 261 |
| `Generate` | `IndirectDrawGenerator` | `void Generate(RHICommandList cmd, RHIBuffer counterBuffer)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 562 |
| `GenerateIntegrationHLSL` | `GPUForceFieldIntegrator` | `static string GenerateIntegrationHLSL()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1191 |
| `GenerateSamplerHLSL` | `GPUCurveSampler` | `static string GenerateSamplerHLSL()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 925 |
| `GeneratedHLSL` | `CompiledParticleScript` | `string GeneratedHLSL = ""` | `YamaEngine/Particles/FlowVFXScript.cs` | 858 |
| `GetAgeNode` | `GetAgeNode` | `GetAgeNode(uint id) : base(id, "GetNormalizedAge", ScriptNodeCategory.Input)` | `YamaEngine/Particles/FlowVFXScript.cs` | 211 |
| `GetAliveParticleIndices` | `ParticleSystemCore` | `int GetAliveParticleIndices(List<int> indices)` | `YamaEngine/Particles/ParticleSystem.cs` | 410 |
| `GetAllSegments` | `BeamSystem` | `List<BeamSegment> GetAllSegments()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 839 |
| `GetBool` | `FlowVFXAttributeInterface` | `bool GetBool(FlowVFXAttributeType attr, int index)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 564 |
| `GetBuffer` | `FlowVFXCurveDataInterface` | `override RHIBuffer? GetBuffer()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 208 |
| `GetBuffer` | `FlowVFXDataInterface` | `abstract RHIBuffer? GetBuffer()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 177 |
| `GetBuffer` | `FlowVFXMeshDataInterface` | `override RHIBuffer? GetBuffer()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 274 |
| `GetBuffer` | `FlowVFXNoiseDataInterface` | `override RHIBuffer? GetBuffer()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 243 |
| `GetBuffer` | `FlowVFXTextureDataInterface` | `override RHIBuffer? GetBuffer()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 301 |
| `GetBuffer` | `GPUCurveSampler` | `RHIBuffer? GetBuffer(string name)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 919 |
| `GetColor` | `FlowVFXSimulationContext` | `Vector4 GetColor(int i)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 804 |
| `GetColorNode` | `GetColorNode` | `GetColorNode(uint id) : base(id, "GetColor", ScriptNodeCategory.Input)` | `YamaEngine/Particles/FlowVFXScript.cs` | 220 |
| `GetConstantBuffer` | `FlowVFXParameterStore` | `RHIBuffer? GetConstantBuffer(uint register)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 380 |
| `GetConstantBufferRegisters` | `FlowVFXParameterStore` | `IEnumerable<uint> GetConstantBufferRegisters()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 386 |
| `GetCount` | `ParticleBurst` | `int GetCount()` | `YamaEngine/Particles/ParticleSystem.cs` | 104 |
| `GetCurrentPosition` | `BeamTarget` | `Vector3 GetCurrentPosition(float deltaTime)` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 102 |
| `GetDispatchDesc` | `FlowVFXGPUComputeDispatcher` | `FlowVFXGPUDispatchDesc? GetDispatchDesc(string emitterName)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1820 |
| `GetEmitterState` | `FlowVFXCPUSimulator` | `EmitterRuntimeState? GetEmitterState(string emitterName)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1599 |
| `GetEmitterState` | `FlowVFXInstance` | `EmitterInstanceState? GetEmitterState(string emitterName)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1252 |
| `GetEmitterState` | `FlowVFXSystemRuntime` | `EmitterRuntimeState? GetEmitterState(string name)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1995 |
| `GetEventCount` | `FlowVFXEventDispatcher` | `int GetEventCount(ParticleEventType type)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 851 |
| `GetExpression` | `ScriptCompileContext` | `string GetExpression(ScriptPin pin)` | `YamaEngine/Particles/FlowVFXScript.cs` | 562 |
| `GetFloat` | `FlowVFXAttributeInterface` | `float GetFloat(FlowVFXAttributeType attr, int index)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 548 |
| `GetGPUBuffer` | `FlowVFXAttributeInterface` | `RHIBuffer? GetGPUBuffer(FlowVFXAttributeType attr)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 652 |
| `GetGpuVirtualAddress` | `ScriptParameterBinding` | `ulong GetGpuVirtualAddress()` | `YamaEngine/Particles/FlowVFXScript.cs` | 645 |
| `GetInputExpression` | `ScriptCompileContext` | `string GetInputExpression(ScriptPin input)` | `YamaEngine/Particles/FlowVFXScript.cs` | 568 |
| `GetInputFloat` | `FlowVFXModule` | `float GetInputFloat(string name, float t = 0f, float rand = 0f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 362 |
| `GetModulesByStage` | `FlowVFXEmitter` | `List<FlowVFXModule> GetModulesByStage(FlowVFXModuleStage stage)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 889 |
| `GetNormalizedAge` | `FlowVFXAttributeInterface` | `float GetNormalizedAge(int index)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 644 |
| `GetNormalizedAge` | `FlowVFXSimulationContext` | `float GetNormalizedAge(int i)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 789 |
| `GetNormalizedLife` | `FlowVFXParticleDataReal` | `float GetNormalizedLife(int idx)` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 134 |
| `GetParameter` | `FlowVFXEmitter` | `float GetParameter(string name, float defaultValue = 0f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 877 |
| `GetParticles` | `EcsParticleBridge` | `IReadOnlyList<Particle> GetParticles(int entityId)` | `YamaEngine/Particles/EcsParticleBridge.cs` | 135 |
| `GetParticles` | `ParticleSystemCore` | `Particle[] GetParticles()` | `YamaEngine/Particles/ParticleSystem.cs` | 408 |
| `GetPendingEvents` | `FlowVFXEventDispatcher` | `IReadOnlyList<FlowVFXEventRecord> GetPendingEvents()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 864 |
| `GetPosition` | `DataChannelReader` | `Vector3 GetPosition(int index)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 269 |
| `GetPosition` | `FlowVFXSimulationContext` | `Vector3 GetPosition(int i)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 802 |
| `GetPositionNode` | `GetPositionNode` | `GetPositionNode(uint id) : base(id, "GetPosition", ScriptNodeCategory.Input)` | `YamaEngine/Particles/FlowVFXScript.cs` | 195 |
| `GetRandomNode` | `GetRandomNode` | `GetRandomNode(uint id) : base(id, "GetRandomSeed", ScriptNodeCategory.Input)` | `YamaEngine/Particles/FlowVFXScript.cs` | 228 |
| `GetReadSRV` | `FlowVFXDataChannelManager` | `RHIDescriptorHandle GetReadSRV(string channelName)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 830 |
| `GetRng` | `FlowVFXEmitterReal` | `RealRng GetRng()` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 921 |
| `GetRotation` | `FlowVFXSimulationContext` | `float GetRotation(int i)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 806 |
| `GetSRV` | `FlowVFXCurveDataInterface` | `override RHIDescriptorHandle GetSRV()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 206 |
| `GetSRV` | `FlowVFXDataInterface` | `abstract RHIDescriptorHandle GetSRV()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 171 |
| `GetSRV` | `FlowVFXMeshDataInterface` | `override RHIDescriptorHandle GetSRV()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 272 |
| `GetSRV` | `FlowVFXNoiseDataInterface` | `override RHIDescriptorHandle GetSRV()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 241 |
| `GetSRV` | `FlowVFXTextureDataInterface` | `override RHIDescriptorHandle GetSRV()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 299 |
| `GetSRV` | `GPUCurveSampler` | `RHIDescriptorHandle GetSRV(string name)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 913 |
| `GetSeed` | `FlowVFXSimulationContext` | `float GetSeed(int i)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 799 |
| `GetSinkNodes` | `ParticleScriptGraph` | `List<ScriptNode> GetSinkNodes()` | `YamaEngine/Particles/FlowVFXScript.cs` | 701 |
| `GetSize` | `FlowVFXSimulationContext` | `Vector2 GetSize(int i)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 805 |
| `GetSortedEmitters` | `FlowVFXSystem` | `List<FlowVFXEmitter> GetSortedEmitters()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 934 |
| `GetSortedIndexBuffer` | `BitonicSorter` | `RHIBuffer? GetSortedIndexBuffer()` | `YamaEngine/Particles/GPUParticleSystem.cs` | 487 |
| `GetStats` | `FlowVFXParticleSimulationReal` | `string GetStats()` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 464 |
| `GetStats` | `FlowVFXSimulationReal` | `string GetStats()` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 517 |
| `GetSystem` | `EcsParticleBridge` | `ParticleSystemCore? GetSystem(int entityId)` | `YamaEngine/Particles/EcsParticleBridge.cs` | 128 |
| `GetSystemParameter` | `FlowVFXParameterStore` | `FlowVFXParameter? GetSystemParameter(string name)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 172 |
| `GetUAV` | `FlowVFXCurveDataInterface` | `override RHIDescriptorHandle GetUAV()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 207 |
| `GetUAV` | `FlowVFXDataInterface` | `abstract RHIDescriptorHandle GetUAV()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 174 |
| `GetUAV` | `FlowVFXMeshDataInterface` | `override RHIDescriptorHandle GetUAV()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 273 |
| `GetUAV` | `FlowVFXNoiseDataInterface` | `override RHIDescriptorHandle GetUAV()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 242 |
| `GetUAV` | `FlowVFXTextureDataInterface` | `override RHIDescriptorHandle GetUAV()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 300 |
| `GetVector2` | `FlowVFXAttributeInterface` | `Vector2 GetVector2(FlowVFXAttributeType attr, int index)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 537 |
| `GetVector3` | `FlowVFXAttributeInterface` | `Vector3 GetVector3(FlowVFXAttributeType attr, int index)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 513 |
| `GetVector4` | `FlowVFXAttributeInterface` | `Vector4 GetVector4(FlowVFXAttributeType attr, int index)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 526 |
| `GetVelocity` | `FlowVFXSimulationContext` | `Vector3 GetVelocity(int i)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 803 |
| `GetVelocityNode` | `GetVelocityNode` | `GetVelocityNode(uint id) : base(id, "GetVelocity", ScriptNodeCategory.Input)` | `YamaEngine/Particles/FlowVFXScript.cs` | 203 |
| `GetVoxel` | `DIDataInterfaceSparseGrid` | `VoxelData? GetVoxel(int x, int y, int z)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 821 |
| `GetWriteUAV` | `FlowVFXDataChannelManager` | `RHIDescriptorHandle GetWriteUAV(string channelName)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 836 |
| `GravityModule` | `GravityModule` | `GravityModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 256 |
| `GridW` | `DIDataInterfaceGrid2D` | `int GridW = 64, GridH = 64` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 665 |
| `GroupCount` | `FlowVFXGPUDispatchDesc` | `int GroupCount` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1670 |
| `GroupCountX` | `FlowVFXGPUSimDispatch` | `int GroupCountX` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 987 |
| `GroupCountY` | `FlowVFXGPUSimDispatch` | `int GroupCountY` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 989 |
| `GroupCountZ` | `FlowVFXGPUSimDispatch` | `int GroupCountZ` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 991 |
| `HalfAngle` | `ConeShape` | `float HalfAngle = MathF.PI / 6f; // 半锥角（弧度）` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 325 |
| `HalfExtents` | `BoxShape` | `Vector3 HalfExtents = Vector3.One` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 177 |
| `Handled` | `FlowVFXEventRecord` | `bool Handled` | `YamaEngine/Particles/FlowVFXSystem.cs` | 703 |
| `HasBudget` | `FrameBudgetManager` | `bool HasBudget` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 88 |
| `HasDirtyBindings` | `FlowVFXParameterStore` | `bool HasDirtyBindings` | `YamaEngine/Particles/FlowVFXSystem.cs` | 102 |
| `HasSideEffect` | `ApplyForceNode` | `override bool HasSideEffect` | `YamaEngine/Particles/FlowVFXScript.cs` | 494 |
| `HasSideEffect` | `ApplyGravityNode` | `override bool HasSideEffect` | `YamaEngine/Particles/FlowVFXScript.cs` | 510 |
| `HasSideEffect` | `ScriptNode` | `virtual bool HasSideEffect` | `YamaEngine/Particles/FlowVFXScript.cs` | 143 |
| `HasSideEffect` | `SetColorNode` | `override bool HasSideEffect` | `YamaEngine/Particles/FlowVFXScript.cs` | 280 |
| `HasSideEffect` | `SetPositionNode` | `override bool HasSideEffect` | `YamaEngine/Particles/FlowVFXScript.cs` | 248 |
| `HasSideEffect` | `SetVelocityNode` | `override bool HasSideEffect` | `YamaEngine/Particles/FlowVFXScript.cs` | 264 |
| `HasTriggered` | `SpawnBurstEntry` | `bool HasTriggered` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 255 |
| `Height` | `ConeShape` | `float Height = 2f` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 326 |
| `Height` | `CylinderShape` | `float Height = 2f` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 279 |
| `Height` | `GPUEmitterDesc` | `float Height = 1f` | `YamaEngine/Particles/GPUParticleSystem.cs` | 246 |
| `HierarchyLevel` | `FlowVFXParameterBinding` | `int HierarchyLevel` | `YamaEngine/Particles/FlowVFXSystem.cs` | 63 |
| `HsvToRgb` | `InitializeColorModule` | `static Vector4 HsvToRgb(float h, float s, float v)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 150 |
| `Id` | `ScriptNode` | `uint Id` | `YamaEngine/Particles/FlowVFXScript.cs` | 111 |
| `InDelay` | `EmitterSpawnState` | `bool InDelay` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 79 |
| `InTangent` | `CurveKey` | `float InTangent` | `YamaEngine/Particles/ParticleModules.cs` | 53 |
| `InTangent` | `DICurveKey` | `float InTangent` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 54 |
| `IndexBuffer` | `FlowVFXMeshDataInterface` | `RHIBuffer? IndexBuffer` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 259 |
| `IndexCount` | `FlowVFXMeshDataInterface` | `int IndexCount` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 261 |
| `IndexCountPerInstance` | `IndirectDrawArgsData` | `uint IndexCountPerInstance` | `YamaEngine/Particles/GPUParticleCompute.cs` | 450 |
| `IndexCountPerInstance` | `IndirectDrawGenerator` | `uint IndexCountPerInstance` | `YamaEngine/Particles/GPUParticleCompute.cs` | 476 |
| `Indices` | `DIDataInterfaceTriangleLookup` | `int[] Indices = Array.Empty<int>()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 580 |
| `Indices` | `MeshShape` | `int[] Indices = Array.Empty<int>()` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 384 |
| `IndirectArgsBuffer` | `FlowVFXGPUDispatchDesc` | `RHIBuffer? IndirectArgsBuffer` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1688 |
| `IndirectDrawGen` | `GPUParticleComputePipeline` | `IndirectDrawGenerator? IndirectDrawGen` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1527 |
| `IndirectDrawGenerator` | `IndirectDrawGenerator` | `IndirectDrawGenerator(RHIDevice device)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 481 |
| `InheritColor` | `FlowVFXSubEmitterConfig` | `bool InheritColor = false` | `YamaEngine/Particles/FlowVFXSystem.cs` | 892 |
| `InheritColor` | `SubEmitterDesc` | `bool InheritColor = false` | `YamaEngine/Particles/ParticleModules.cs` | 884 |
| `InheritPosition` | `FlowVFXSubEmitterConfig` | `bool InheritPosition = true` | `YamaEngine/Particles/FlowVFXSystem.cs` | 889 |
| `InheritPosition` | `SubEmitterDesc` | `bool InheritPosition = true` | `YamaEngine/Particles/ParticleModules.cs` | 883 |
| `InheritRotation` | `FlowVFXSubEmitterConfig` | `bool InheritRotation = false` | `YamaEngine/Particles/FlowVFXSystem.cs` | 893 |
| `InheritVelocity` | `FlowVFXSubEmitterConfig` | `bool InheritVelocity = true` | `YamaEngine/Particles/FlowVFXSystem.cs` | 890 |
| `InheritVelocity` | `SubEmitterDesc` | `bool InheritVelocity = true` | `YamaEngine/Particles/ParticleModules.cs` | 881 |
| `InheritedVelocityScale` | `FlowVFXSubEmitterConfig` | `float InheritedVelocityScale = 0.5f` | `YamaEngine/Particles/FlowVFXSystem.cs` | 891 |
| `InheritedVelocityScale` | `SubEmitterDesc` | `float InheritedVelocityScale = 0.5f` | `YamaEngine/Particles/ParticleModules.cs` | 882 |
| `InitDefaults` | `FlowVFXParticleDataReal` | `void InitDefaults(int idx)` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 89 |
| `InitialAcceleration` | `FlowVFXEmitModule` | `Vector3 InitialAcceleration = Vector3.Zero` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 395 |
| `Initialize` | `BitonicSorter` | `void Initialize(int maxParticles)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 347 |
| `Initialize` | `DIDataInterfaceGrid2D` | `void Initialize()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 674 |
| `Initialize` | `DIDataInterfaceVectorField` | `void Initialize(int w, int h, int d)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 492 |
| `Initialize` | `FlowVFXGPUComputeDispatcher` | `void Initialize()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1720 |
| `Initialize` | `GPUForceFieldIntegrator` | `void Initialize()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1003 |
| `Initialize` | `GPUParticleComputePipeline` | `void Initialize(int maxParticles, bool compileShaders = true)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1548 |
| `Initialize` | `GPUParticlePool` | `void Initialize(int maxParticles)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 273 |
| `Initialize` | `GPUParticleSystem` | `void Initialize(int maxParticles)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 581 |
| `Initialize` | `IndirectDrawGenerator` | `void Initialize()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 487 |
| `Initialize` | `ParticleDistanceSorter` | `void Initialize(int maxParticles)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1314 |
| `Initialize` | `ParticleFrustumCuller` | `void Initialize(int maxParticles)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 633 |
| `Initialize` | `ParticleModuleBase` | `virtual void Initialize(RHIDevice device)` | `YamaEngine/Particles/ParticleModules.cs` | 405 |
| `Initialize` | `ParticleModulePipeline` | `void Initialize(RHIDevice device, int maxParticles)` | `YamaEngine/Particles/ParticleModules.cs` | 993 |
| `InitializeColorModule` | `InitializeColorModule` | `InitializeColorModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 130 |
| `InitializeGPU` | `FlowVFXParameterStore` | `void InitializeGPU(RHIDevice device)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 286 |
| `InitializeGPU` | `FlowVFXSystemRuntime` | `void InitializeGPU()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1935 |
| `InitializeLifeModule` | `InitializeLifeModule` | `InitializeLifeModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 194 |
| `InitializeMassModule` | `InitializeMassModule` | `InitializeMassModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 234 |
| `InitializePositionModule` | `InitializePositionModule` | `InitializePositionModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 91 |
| `InitializeRotationModule` | `InitializeRotationModule` | `InitializeRotationModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 215 |
| `InitializeSizeModule` | `InitializeSizeModule` | `InitializeSizeModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 174 |
| `InitializeVelocityModule` | `InitializeVelocityModule` | `InitializeVelocityModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 107 |
| `InstanceCount` | `IndirectDrawArgsData` | `uint InstanceCount` | `YamaEngine/Particles/GPUParticleCompute.cs` | 452 |
| `IntValue` | `FlowVFXParameter` | `int IntValue` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 59 |
| `IntValue` | `ScriptParameterReal` | `int IntValue` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 92 |
| `InterfaceType` | `FlowVFXDataInterface` | `FlowVFXDataInterfaceType InterfaceType` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 164 |
| `Interval` | `ParticleBurst` | `float Interval = 1f` | `YamaEngine/Particles/ParticleSystem.cs` | 89 |
| `IsAlive` | `FlowVFXSimulationContext` | `bool IsAlive(int i)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 796 |
| `IsAlive` | `Particle` | `bool IsAlive` | `YamaEngine/Particles/ParticleSystem.cs` | 68 |
| `IsAlive` | `ParticleSOA` | `bool IsAlive(int i)` | `YamaEngine/Particles/ParticleModules.cs` | 312 |
| `IsBound` | `FlowVFXDataInterface` | `bool IsBound` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 165 |
| `IsCompatible` | `ScriptPinTypeUtils` | `static bool IsCompatible(ScriptPinType from, ScriptPinType to)` | `YamaEngine/Particles/FlowVFXScript.cs` | 55 |
| `IsCurve` | `MinMaxCurve` | `bool IsCurve` | `YamaEngine/Particles/ParticleSystem.cs` | 27 |
| `IsDirty` | `FlowVFXParameterBinding` | `bool IsDirty` | `YamaEngine/Particles/FlowVFXSystem.cs` | 73 |
| `IsEmitting` | `FlowVFXEmitterLifecycle` | `bool IsEmitting` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1143 |
| `IsEmitting` | `ParticleSystemCore` | `bool IsEmitting` | `YamaEngine/Particles/ParticleSystem.cs` | 260 |
| `IsFinished` | `EmitterInstanceState` | `bool IsFinished` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1292 |
| `IsFinished` | `FlowVFXEmitterLifecycle` | `bool IsFinished` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1145 |
| `IsInitialized` | `FlowVFXGPUComputeDispatcher` | `bool IsInitialized` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1708 |
| `IsInitialized` | `GPUParticleComputePipeline` | `bool IsInitialized` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1535 |
| `IsInitialized` | `GPUParticleSystem` | `bool IsInitialized` | `YamaEngine/Particles/GPUParticleSystem.cs` | 559 |
| `IsInitialized` | `IndirectDrawGenerator` | `bool IsInitialized` | `YamaEngine/Particles/GPUParticleCompute.cs` | 478 |
| `IsInitialized` | `ParticleDistanceSorter` | `bool IsInitialized` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1304 |
| `IsInitialized` | `ParticleFrustumCuller` | `bool IsInitialized` | `YamaEngine/Particles/GPUParticleCompute.cs` | 616 |
| `IsInput` | `ScriptPin` | `bool IsInput` | `YamaEngine/Particles/FlowVFXScript.cs` | 72 |
| `IsOverParticleBudget` | `FrameBudgetManager` | `bool IsOverParticleBudget` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 52 |
| `IsOverTimeBudget` | `FrameBudgetManager` | `bool IsOverTimeBudget` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 55 |
| `IsPaused` | `FlowVFXSimulationReal` | `bool IsPaused` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 320 |
| `IsPlaying` | `BeamEmitter` | `bool IsPlaying` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 347 |
| `IsPlaying` | `FlowVFXCPUSimulator` | `bool IsPlaying` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1297 |
| `IsPlaying` | `FlowVFXInstance` | `bool IsPlaying` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1017 |
| `IsPlaying` | `FlowVFXSystemRuntime` | `bool IsPlaying` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1887 |
| `IsPlaying` | `ParticleEffect` | `bool IsPlaying` | `YamaEngine/Particles/ParticleSystem.cs` | 431 |
| `IsPlaying` | `ParticleSystemCore` | `bool IsPlaying` | `YamaEngine/Particles/ParticleSystem.cs` | 234 |
| `IsRunning` | `FlowVFXSimulationReal` | `bool IsRunning = true` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 317 |
| `IsTwoValues` | `MinMaxCurve` | `bool IsTwoValues` | `YamaEngine/Particles/ParticleSystem.cs` | 26 |
| `IsWriter` | `DataChannelComponent` | `bool IsWriter` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 717 |
| `Jaggedness` | `LightningParams` | `float Jaggedness = 0.5f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 259 |
| `KillOnCollision` | `CollisionBoxModule` | `bool KillOnCollision` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 704 |
| `KillOnCollision` | `CollisionDepthBufferModule` | `bool KillOnCollision` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 777 |
| `KillOnCollision` | `CollisionPlaneModule` | `bool KillOnCollision` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 672 |
| `KillOnCollision` | `CollisionSphereModule` | `bool KillOnCollision` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 746 |
| `KillOnLifetimeEnd` | `LifetimeModuleV2` | `bool KillOnLifetimeEnd = true` | `YamaEngine/Particles/ParticleModules.cs` | 528 |
| `KillSpeedThreshold` | `FlowVFXEventModule` | `float KillSpeedThreshold = 0.05f` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 595 |
| `KillThreshold` | `CollisionModuleV2` | `float KillThreshold = 0.05f` | `YamaEngine/Particles/ParticleModules.cs` | 708 |
| `Lacunarity` | `CurlNoiseForceModule` | `float Lacunarity = 2f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 416 |
| `Lacunarity` | `DIDataInterfaceNoise` | `float Lacunarity = 2f` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 260 |
| `LastPosition` | `SpawnAccumulator` | `Vector3 LastPosition` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 126 |
| `LengthDecay` | `BeamBranch` | `float LengthDecay = 0.5f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 172 |
| `LerpNode` | `LerpNode` | `LerpNode(uint id) : base(id, "Lerp", ScriptNodeCategory.Math)` | `YamaEngine/Particles/FlowVFXScript.cs` | 317 |
| `LifeAtEvent` | `ParticleEventReal` | `float LifeAtEvent` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 211 |
| `LifeMax` | `InitializeLifeModule` | `float LifeMax = 3f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 193 |
| `LifeMin` | `InitializeLifeModule` | `float LifeMin = 1f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 192 |
| `Lifetime` | `BeamParam` | `float Lifetime = 0.5f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 137 |
| `Lifetime` | `Particle` | `float Lifetime` | `YamaEngine/Particles/ParticleSystem.cs` | 66 |
| `Lifetime` | `ParticleSOA` | `float[] Lifetime` | `YamaEngine/Particles/ParticleModules.cs` | 258 |
| `LifetimeMax` | `GPUEmitterDesc` | `float LifetimeMax = 5f` | `YamaEngine/Particles/GPUParticleSystem.cs` | 252 |
| `LifetimeMin` | `GPUEmitterDesc` | `float LifetimeMin = 2f` | `YamaEngine/Particles/GPUParticleSystem.cs` | 251 |
| `LifetimeUpdateModule` | `LifetimeUpdateModule` | `LifetimeUpdateModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 567 |
| `Lifetimes` | `FlowVFXSimulationContext` | `Span<float> Lifetimes` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 782 |
| `Lifetimes` | `ParticleSOA` | `float[] Lifetimes` | `YamaEngine/Particles/ParticleModules.cs` | 271 |
| `LightColor` | `FlowVFXRenderModule` | `Vector3 LightColor = Vector3.One` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 550 |
| `LightIntensity` | `FlowVFXRenderModule` | `float LightIntensity = 1f` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 551 |
| `LightRadius` | `FlowVFXRenderModule` | `float LightRadius = 1f` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 549 |
| `LinkWidth` | `ChainLightningParams` | `float LinkWidth = 0.02f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 292 |
| `LinksPerTarget` | `ChainLightningParams` | `int LinksPerTarget = 2` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 296 |
| `LockOnTarget` | `BeamTarget` | `bool LockOnTarget = true` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 99 |
| `LockZ` | `VelocityConstrainModule` | `bool LockX, LockY, LockZ` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 539 |
| `Loop` | `SpawnBurstEntry` | `bool Loop` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 246 |
| `LoopCount` | `FlowVFXEmitterLifecycle` | `int LoopCount = -1` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1115 |
| `LoopCount` | `SpawnBurstEntry` | `int LoopCount` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 249 |
| `LoopDuration` | `FlowVFXEmitterReal` | `float LoopDuration = 5f` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 684 |
| `LoopInterval` | `FlowVFXEmitterLifecycle` | `float LoopInterval = 0f` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1117 |
| `LoopInterval` | `SpawnBurstEntry` | `float LoopInterval = 1f` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 252 |
| `LoopNormalized` | `EmitterSpawnState` | `float LoopNormalized` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 146 |
| `LoopNormalized` | `SpawnRequest` | `float LoopNormalized` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 600 |
| `LoopProgress` | `FlowVFXEmitterLifecycle` | `float LoopProgress` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1147 |
| `LoopTime` | `EmitterSpawnState` | `float LoopTime` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 73 |
| `Looping` | `FlowVFXInstance` | `bool Looping` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1019 |
| `Looping` | `ParticleEffect` | `bool Looping = true` | `YamaEngine/Particles/ParticleSystem.cs` | 432 |
| `Looping` | `ParticleSystemCore` | `bool Looping = true` | `YamaEngine/Particles/ParticleSystem.cs` | 235 |
| `Loops` | `FlowVFXEmitter` | `bool Loops = true` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 846 |
| `LoopsCompleted` | `EmitterSpawnState` | `int LoopsCompleted` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 76 |
| `MakeAudioElement` | `PresetDataChannels` | `static DataChannelElement MakeAudioElement(Vector3 position, float volume, uint eventId, uint sourceId, uint frame)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 938 |
| `MakeCollisionElement` | `PresetDataChannels` | `static DataChannelElement MakeCollisionElement(Vector3 hitPoint, Vector3 normal, float impulse, uint sourceId, uint frame)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 914 |
| `MakeDamageElement` | `PresetDataChannels` | `static DataChannelElement MakeDamageElement(Vector3 hitPoint, float damage, Vector3 hitDirection, uint sourceId, uint frame)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 926 |
| `MakeTrailElement` | `PresetDataChannels` | `static DataChannelElement MakeTrailElement(Vector3 position, Vector3 velocity, float width, float age, uint sourceId, uint frame)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 950 |
| `MarkAlive` | `ParticleSOA` | `void MarkAlive(int i)` | `YamaEngine/Particles/ParticleModules.cs` | 310 |
| `MarkAllDirty` | `FlowVFXParameterStore` | `void MarkAllDirty()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 231 |
| `MarkDead` | `ParticleSOA` | `void MarkDead(int i)` | `YamaEngine/Particles/ParticleModules.cs` | 311 |
| `MarkDirty` | `FlowVFXParameterStore` | `void MarkDirty(string name)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 220 |
| `Mass` | `FlowVFXParticleDataReal` | `float[] Mass` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 40 |
| `Mass` | `GPUEmitterDesc` | `float Mass = 1f` | `YamaEngine/Particles/GPUParticleSystem.cs` | 267 |
| `Mass` | `ParticleSOA` | `float[] Mass` | `YamaEngine/Particles/ParticleModules.cs` | 259 |
| `MassMax` | `InitializeMassModule` | `float MassMax = 2f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 233 |
| `MassMin` | `InitializeMassModule` | `float MassMin = 0.5f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 232 |
| `Masses` | `FlowVFXSimulationContext` | `Span<float> Masses` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 784 |
| `Masses` | `ParticleSOA` | `float[] Masses` | `YamaEngine/Particles/ParticleModules.cs` | 272 |
| `MaterialName` | `BeamParam` | `string MaterialName = "DefaultBeam"` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 145 |
| `MaterialName` | `BeamRendererModule` | `string MaterialName = "ParticleBeam"` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 985 |
| `MaterialName` | `FlowVFXRenderModule` | `string MaterialName = "DefaultFlowVFXSprite"` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 531 |
| `MaterialName` | `MeshRendererModule` | `string MaterialName = "ParticleMeshMat"` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 952 |
| `MaterialName` | `ParticleRenderBatch` | `string MaterialName = "DefaultParticle"` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 820 |
| `MaterialName` | `RendererModule` | `string MaterialName = "DefaultParticle"` | `YamaEngine/Particles/ParticleSystem.cs` | 222 |
| `MaterialName` | `RibbonRendererModule` | `string MaterialName = "ParticleRibbon"` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 903 |
| `MaterialName` | `SpriteRendererModule` | `string MaterialName = "ParticleSprite"` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 845 |
| `MathBinaryNode` | `Op` | `MathBinaryNode(uint id, Op op) : base(id, $"Math` | `YamaEngine/Particles/FlowVFXScript.cs` | 291 |
| `MathUnaryNode` | `Op` | `MathUnaryNode(uint id, Op op) : base(id, $"Math` | `YamaEngine/Particles/FlowVFXScript.cs` | 339 |
| `MatrixValue` | `FlowVFXParameter` | `Matrix4x4 MatrixValue = Matrix4x4.Identity` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 56 |
| `Max` | `MinMaxCurve` | `float Max` | `YamaEngine/Particles/ParticleSystem.cs` | 25 |
| `MaxActiveParticles` | `FrameBudgetManager` | `int MaxActiveParticles = 10000` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 37 |
| `MaxCount` | `GPUForceFieldIntegrator` | `int MaxCount` | `YamaEngine/Particles/GPUParticleCompute.cs` | 994 |
| `MaxCount` | `ParticleBurst` | `int MaxCount = 30` | `YamaEngine/Particles/ParticleSystem.cs` | 87 |
| `MaxCullDistance` | `ParticleFrustumCuller` | `float MaxCullDistance = 500f` | `YamaEngine/Particles/GPUParticleCompute.cs` | 619 |
| `MaxDepth` | `BeamBranch` | `int MaxDepth = 2` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 164 |
| `MaxDepth` | `FlowVFXSubEmitterConfig` | `int MaxDepth = 3` | `YamaEngine/Particles/FlowVFXSystem.cs` | 886 |
| `MaxInstructions` | `FlowVFXScriptVM` | `int MaxInstructions = 100000` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 223 |
| `MaxLinkDistance` | `ChainLightningParams` | `float MaxLinkDistance = 10f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 286 |
| `MaxLoops` | `FlowVFXEmitterReal` | `int MaxLoops = -1` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 686 |
| `MaxParticles` | `FlowVFXEmitter` | `int MaxParticles = 10000` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 845 |
| `MaxParticles` | `FlowVFXParticleSimulationReal` | `int MaxParticles` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 233 |
| `MaxParticles` | `FlowVFXSimulationReal` | `int MaxParticles` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 308 |
| `MaxParticles` | `GPUEmitterDesc` | `uint MaxParticles = 200_000;       // 最大粒子数` | `YamaEngine/Particles/GPUParticleSystem.cs` | 242 |
| `MaxParticles` | `GPUParticlePool` | `int MaxParticles` | `YamaEngine/Particles/GPUParticleCompute.cs` | 255 |
| `MaxParticles` | `GPUParticleSystem` | `int MaxParticles` | `YamaEngine/Particles/GPUParticleSystem.cs` | 561 |
| `MaxParticles` | `ParticlePoolCounters` | `uint MaxParticles` | `YamaEngine/Particles/GPUParticleCompute.cs` | 221 |
| `MaxParticles` | `ParticleSystemCore` | `int MaxParticles = 1000` | `YamaEngine/Particles/ParticleSystem.cs` | 238 |
| `MaxPoints` | `BeamTrail` | `int MaxPoints = 32` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 187 |
| `MaxRegisters` | `FlowVFXScriptVM` | `const int MaxRegisters = 32` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 202 |
| `MaxSpawnCount` | `FlowVFXSubEmitterConfig` | `int MaxSpawnCount = -1` | `YamaEngine/Particles/FlowVFXSystem.cs` | 884 |
| `MaxSpawnPerFrame` | `FrameBudgetManager` | `int MaxSpawnPerFrame = 500` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 40 |
| `MaxSpeed` | `VelocityConstrainModule` | `float MaxSpeed = float.MaxValue` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 541 |
| `MaxSubSteps` | `FlowVFXParticleSimulationReal` | `int MaxSubSteps = 4` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 271 |
| `MaxValue` | `ParticleCurve` | `float MaxValue = 1f` | `YamaEngine/Particles/ParticleModules.cs` | 75 |
| `MeshIndexBuffer` | `GPUEmitterDesc` | `RHIBuffer? MeshIndexBuffer` | `YamaEngine/Particles/GPUParticleSystem.cs` | 277 |
| `MeshIndexCount` | `GPUEmitterDesc` | `int MeshIndexCount` | `YamaEngine/Particles/GPUParticleSystem.cs` | 279 |
| `MeshName` | `MeshRendererModule` | `string MeshName = "ParticleMesh"` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 950 |
| `MeshRendererModule` | `MeshRendererModule` | `MeshRendererModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 956 |
| `MeshVertexBuffer` | `GPUEmitterDesc` | `RHIBuffer? MeshVertexBuffer` | `YamaEngine/Particles/GPUParticleSystem.cs` | 276 |
| `MeshVertexCount` | `GPUEmitterDesc` | `int MeshVertexCount` | `YamaEngine/Particles/GPUParticleSystem.cs` | 278 |
| `Min` | `MinMaxCurve` | `float Min` | `YamaEngine/Particles/ParticleSystem.cs` | 24 |
| `MinCount` | `ParticleBurst` | `int MinCount = 10` | `YamaEngine/Particles/ParticleSystem.cs` | 86 |
| `MinDistance` | `AttractionForceModule` | `float MinDistance = 0.1f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 321 |
| `MinMaxCurve` | `MinMaxCurve` | `MinMaxCurve(float value)` | `YamaEngine/Particles/ParticleSystem.cs` | 29 |
| `MinMaxCurve` | `MinMaxCurve` | `MinMaxCurve(float min, float max)` | `YamaEngine/Particles/ParticleSystem.cs` | 38 |
| `MinMaxCurve` | `MinMaxCurve` | `static implicit operator MinMaxCurve(float v)` | `YamaEngine/Particles/ParticleSystem.cs` | 53 |
| `MinSpeed` | `VelocityConstrainModule` | `float MinSpeed` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 540 |
| `MinValue` | `ParticleCurve` | `float MinValue` | `YamaEngine/Particles/ParticleModules.cs` | 74 |
| `Mode` | `DIDataInterfaceGradient` | `GradientInterpMode Mode = GradientInterpMode.Linear` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 151 |
| `Mode` | `FlowVFXEmitterLifecycle` | `FlowVFXEmitterMode Mode = FlowVFXEmitterMode.Continuous` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1119 |
| `Mode` | `ParticleCurve` | `ParticleCurveMode Mode = ParticleCurveMode.Constant` | `YamaEngine/Particles/ParticleModules.cs` | 72 |
| `ModuleName` | `CollisionModuleV2` | `override string ModuleName` | `YamaEngine/Particles/ParticleModules.cs` | 705 |
| `ModuleName` | `ColorModuleV2` | `override string ModuleName` | `YamaEngine/Particles/ParticleModules.cs` | 626 |
| `ModuleName` | `EmitterModuleV2` | `override string ModuleName` | `YamaEngine/Particles/ParticleModules.cs` | 424 |
| `ModuleName` | `FlowVFXParameterBinding` | `string? ModuleName` | `YamaEngine/Particles/FlowVFXSystem.cs` | 65 |
| `ModuleName` | `ForceModuleV2` | `override string ModuleName` | `YamaEngine/Particles/ParticleModules.cs` | 555 |
| `ModuleName` | `LifetimeModuleV2` | `override string ModuleName` | `YamaEngine/Particles/ParticleModules.cs` | 525 |
| `ModuleName` | `ParticleModuleBase` | `abstract string ModuleName` | `YamaEngine/Particles/ParticleModules.cs` | 399 |
| `ModuleName` | `RotationModuleV2` | `override string ModuleName` | `YamaEngine/Particles/ParticleModules.cs` | 682 |
| `ModuleName` | `SizeModuleV2` | `override string ModuleName` | `YamaEngine/Particles/ParticleModules.cs` | 658 |
| `ModuleName` | `SubEmitterModule` | `override string ModuleName` | `YamaEngine/Particles/ParticleModules.cs` | 898 |
| `ModuleName` | `VelocityModuleV2` | `override string ModuleName` | `YamaEngine/Particles/ParticleModules.cs` | 596 |
| `Modules` | `ParticleModulePipeline` | `IReadOnlyList<ParticleModuleBase> Modules` | `YamaEngine/Particles/ParticleModules.cs` | 972 |
| `Name` | `BeamEmitter` | `string Name = "BeamEmitter"` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 343 |
| `Name` | `CompiledParticleScript` | `string Name = ""` | `YamaEngine/Particles/FlowVFXScript.cs` | 852 |
| `Name` | `DataChannelPumpSystem` | `string Name` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 739 |
| `Name` | `DataChannelReader` | `string Name` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 233 |
| `Name` | `DataChannelWriter` | `string Name` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 281 |
| `Name` | `FlowVFXAttributeInterface` | `string Name = "AttributeInterface"` | `YamaEngine/Particles/FlowVFXSystem.cs` | 442 |
| `Name` | `FlowVFXDataChannel` | `string Name` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 365 |
| `Name` | `FlowVFXDataInterface` | `string Name = "DataInterface"` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 163 |
| `Name` | `FlowVFXDataInterfaceReal` | `string Name = ""` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 40 |
| `Name` | `FlowVFXEmitter` | `string Name = "Emitter"` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 826 |
| `Name` | `FlowVFXInstance` | `string Name` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1015 |
| `Name` | `FlowVFXModule` | `string Name = "Module"` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 325 |
| `Name` | `FlowVFXModuleReal` | `string Name` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 44 |
| `Name` | `FlowVFXParameter` | `string Name = ""` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 49 |
| `Name` | `FlowVFXParameterBinding` | `string Name` | `YamaEngine/Particles/FlowVFXSystem.cs` | 59 |
| `Name` | `FlowVFXScriptReal` | `string Name = "Script"` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 111 |
| `Name` | `FlowVFXSubEmitterConfig` | `string Name = "SubEmitter"` | `YamaEngine/Particles/FlowVFXSystem.cs` | 878 |
| `Name` | `FlowVFXSystem` | `string Name = "FlowVFXSystem"` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 907 |
| `Name` | `FlowVFXSystemRuntime` | `string Name` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1867 |
| `Name` | `GPUComputeKernel` | `string Name` | `YamaEngine/Particles/GPUParticleCompute.cs` | 124 |
| `Name` | `GPUEmitterDesc` | `string Name = "GPUEmitter"` | `YamaEngine/Particles/GPUParticleSystem.cs` | 233 |
| `Name` | `ParticleEffect` | `string Name = "ParticleEffect"` | `YamaEngine/Particles/ParticleSystem.cs` | 423 |
| `Name` | `ParticleScriptGraph` | `string Name = "ParticleScript"` | `YamaEngine/Particles/FlowVFXScript.cs` | 675 |
| `Name` | `ParticleSystemCore` | `string Name = "ParticleSystem"` | `YamaEngine/Particles/ParticleSystem.cs` | 231 |
| `Name` | `ScriptNode` | `string Name` | `YamaEngine/Particles/FlowVFXScript.cs` | 112 |
| `Name` | `ScriptParameter` | `string Name` | `YamaEngine/Particles/FlowVFXScript.cs` | 523 |
| `Name` | `ScriptParameterReal` | `string Name` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 87 |
| `Name` | `ScriptPin` | `string Name` | `YamaEngine/Particles/FlowVFXScript.cs` | 70 |
| `Name` | `SubEmitterDesc` | `string Name = "SubEmitter"` | `YamaEngine/Particles/ParticleModules.cs` | 878 |
| `NewGuid` | `FlowVFXEmitter` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 827 |
| `NewGuid` | `FlowVFXSystem` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 908 |
| `NewGuid` | `ParticleEffect` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Particles/ParticleSystem.cs` | 424 |
| `NewGuid` | `ParticleSystemCore` | `Guid Id = Guid.NewGuid()` | `YamaEngine/Particles/ParticleSystem.cs` | 232 |
| `NextFloat` | `RealRng` | `float NextFloat()` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 644 |
| `NextUInt` | `RealRng` | `uint NextUInt()` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 635 |
| `Noise` | `RealPerlinNoise3D` | `float Noise(Vector3 p, int channel = 1)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1147 |
| `Noise` | `SimplexNoise3D` | `float Noise(Vector3 pos)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 368 |
| `Noise` | `WorleyNoise3D` | `float Noise(Vector3 p)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 446 |
| `NoiseFrequency` | `BeamParam` | `float NoiseFrequency = 5f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 129 |
| `NoiseFrequency` | `BeamRendererModule` | `float NoiseFrequency = 1f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 982 |
| `NoiseSpeed` | `BeamParam` | `float NoiseSpeed = 2f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 131 |
| `NoiseStrength` | `BeamParam` | `float NoiseStrength = 0.3f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 127 |
| `NoiseStrength` | `BeamRendererModule` | `float NoiseStrength = 0.3f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 981 |
| `NoiseType` | `DIDataInterfaceNoise` | `NoiseType NoiseType = NoiseType.Perlin` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 256 |
| `Normal` | `DiscShape` | `Vector3 Normal = Vector3.UnitZ` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 465 |
| `Normal` | `FlowVFXEventRecord` | `Vector3 Normal` | `YamaEngine/Particles/FlowVFXSystem.cs` | 689 |
| `Normal` | `ParticleEvent` | `Vector3 Normal` | `YamaEngine/Particles/ParticleModules.cs` | 784 |
| `NormalizedAge` | `FlowVFXEventRecord` | `float NormalizedAge` | `YamaEngine/Particles/FlowVFXSystem.cs` | 697 |
| `Normals` | `DIDataInterfaceTriangleLookup` | `Vector3[] Normals = Array.Empty<Vector3>()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 578 |
| `Octaves` | `CurlNoiseForceModule` | `int Octaves = 2` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 415 |
| `Octaves` | `DIDataInterfaceNoise` | `int Octaves = 3` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 257 |
| `Octaves` | `FlowVFXNoiseDataInterface` | `int Octaves = 4` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 224 |
| `Offset` | `InitializePositionModule` | `Vector3 Offset = Vector3.Zero` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 90 |
| `Offset` | `ScriptParameterBinding` | `float Offset = 0f` | `YamaEngine/Particles/FlowVFXScript.cs` | 604 |
| `OnCollideNode` | `OnCollideNode` | `OnCollideNode(uint id) : base(id, "OnCollide", ScriptNodeCategory.Event)` | `YamaEngine/Particles/FlowVFXScript.cs` | 176 |
| `OnCollision` | `CollisionEventModule` | `Action<Vector3, Vector3, Vector3>? OnCollision` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1060 |
| `OnDeath` | `DeathEventModule` | `Action<Vector3, Vector3>? OnDeath` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1037 |
| `OnParticleError` | `EcsParticleBridge` | `event Action<int, string>? OnParticleError` | `YamaEngine/Particles/EcsParticleBridge.cs` | 30 |
| `OnSpawn` | `SpawnEventModule` | `Action<Vector3, Vector3>? OnSpawn` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1080 |
| `OnSpawnNode` | `OnSpawnNode` | `OnSpawnNode(uint id) : base(id, "OnSpawn", ScriptNodeCategory.Event)` | `YamaEngine/Particles/FlowVFXScript.cs` | 166 |
| `OnUpdateNode` | `OnUpdateNode` | `OnUpdateNode(uint id) : base(id, "OnUpdate", ScriptNodeCategory.Event)` | `YamaEngine/Particles/FlowVFXScript.cs` | 156 |
| `OneShotCount` | `FlowVFXEmitterLifecycle` | `int OneShotCount = 100` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1121 |
| `Op` | `ScriptInstruction` | `ScriptOpCode Op` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 65 |
| `Opacity` | `BeamParam` | `float Opacity = 1f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 125 |
| `OpacityDecay` | `BeamBranch` | `float OpacityDecay = 0.7f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 170 |
| `Operation` | `Op` | `Op Operation = Op.Add` | `YamaEngine/Particles/FlowVFXScript.cs` | 289 |
| `Operation` | `Op` | `Op Operation` | `YamaEngine/Particles/FlowVFXScript.cs` | 337 |
| `OrbitModule` | `OrbitModule` | `OrbitModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 510 |
| `OutTangent` | `CurveKey` | `float OutTangent` | `YamaEngine/Particles/ParticleModules.cs` | 55 |
| `OutTangent` | `DICurveKey` | `float OutTangent` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 55 |
| `Owner` | `ScriptPin` | `ScriptNode? Owner` | `YamaEngine/Particles/FlowVFXScript.cs` | 73 |
| `PC` | `FlowVFXScriptVM` | `int PC` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 211 |
| `PackVoxel` | `DIDataInterfaceSparseGrid` | `static long PackVoxel(int x, int y, int z)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 794 |
| `Pad` | `DataChannelCounter` | `uint Pad` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 109 |
| `Pad` | `FlowVFXDataChannel` | `uint Pad` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 607 |
| `Pad0` | `GPUColliderData` | `uint Pad0` | `YamaEngine/Particles/GPUParticleSystem.cs` | 200 |
| `Pad0` | `GPUForceFieldData` | `float Pad0` | `YamaEngine/Particles/GPUParticleSystem.cs` | 182 |
| `Pad0` | `GPUSimParams` | `uint Pad0` | `YamaEngine/Particles/GPUParticleSystem.cs` | 165 |
| `Pad1` | `GPUSimParams` | `uint Pad1` | `YamaEngine/Particles/GPUParticleSystem.cs` | 166 |
| `ParameterBinding` | `CompiledParticleScript` | `ScriptParameterBinding? ParameterBinding` | `YamaEngine/Particles/FlowVFXScript.cs` | 856 |
| `ParameterCount` | `CompiledParticleScript` | `int ParameterCount` | `YamaEngine/Particles/FlowVFXScript.cs` | 860 |
| `ParameterName` | `ParameterNode` | `string ParameterName` | `YamaEngine/Particles/FlowVFXScript.cs` | 411 |
| `ParameterNode` | `ParameterNode` | `ParameterNode(uint id, string paramName, ScriptPinType type)` | `YamaEngine/Particles/FlowVFXScript.cs` | 415 |
| `ParameterStore` | `FlowVFXCPUSimulator` | `FlowVFXParameterStore ParameterStore` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1307 |
| `ParameterStore` | `FlowVFXGPUComputeDispatcher` | `FlowVFXParameterStore ParameterStore` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1710 |
| `ParameterStore` | `FlowVFXSystemRuntime` | `FlowVFXParameterStore ParameterStore` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1881 |
| `ParameterType` | `ParameterNode` | `ScriptPinType ParameterType` | `YamaEngine/Particles/FlowVFXScript.cs` | 412 |
| `ParticleBuffer` | `FlowVFXGPUDispatchDesc` | `RHIBuffer? ParticleBuffer` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1680 |
| `ParticleBufferA` | `GPUParticlePool` | `RHIBuffer? ParticleBufferA` | `YamaEngine/Particles/GPUParticleCompute.cs` | 234 |
| `ParticleBufferB` | `GPUParticlePool` | `RHIBuffer? ParticleBufferB` | `YamaEngine/Particles/GPUParticleCompute.cs` | 236 |
| `ParticleCapacity` | `ParticleSystemCore` | `int ParticleCapacity` | `YamaEngine/Particles/ParticleSystem.cs` | 259 |
| `ParticleCount` | `FlowVFXSimulationContext` | `int ParticleCount` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 774 |
| `ParticleCurve` | `ParticleCurve` | `ParticleCurve()` | `YamaEngine/Particles/ParticleModules.cs` | 80 |
| `ParticleCurve` | `ParticleCurve` | `ParticleCurve(float constant)` | `YamaEngine/Particles/ParticleModules.cs` | 81 |
| `ParticleCurve` | `ParticleCurve` | `ParticleCurve(float min, float max)` | `YamaEngine/Particles/ParticleModules.cs` | 82 |
| `ParticleDistanceSorter` | `ParticleDistanceSorter` | `ParticleDistanceSorter(RHIDevice device)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1307 |
| `ParticleEventHandler` | `ParticleEvent` | `delegate void ParticleEventHandler(in ParticleEvent evt)` | `YamaEngine/Particles/ParticleModules.cs` | 790 |
| `ParticleFrustumCuller` | `ParticleFrustumCuller` | `ParticleFrustumCuller(RHIDevice device)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 626 |
| `ParticleIndex` | `FlowVFXEventRecord` | `int ParticleIndex` | `YamaEngine/Particles/FlowVFXSystem.cs` | 685 |
| `ParticleIndex` | `ParticleEvent` | `int ParticleIndex` | `YamaEngine/Particles/ParticleModules.cs` | 780 |
| `ParticleIndex` | `ParticleEventReal` | `int ParticleIndex` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 207 |
| `ParticleSOA` | `ParticleSOA` | `ParticleSOA(int capacity, RHIDevice? device = null)` | `YamaEngine/Particles/ParticleModules.cs` | 289 |
| `ParticleScriptCompiler` | `ParticleScriptCompiler` | `ParticleScriptCompiler(RHIDevice device)` | `YamaEngine/Particles/FlowVFXScript.cs` | 719 |
| `ParticleSystemCore` | `ParticleSystemCore` | `ParticleSystemCore()` | `YamaEngine/Particles/ParticleSystem.cs` | 262 |
| `Particles` | `FlowVFXScriptVM` | `FlowVFXParticleDataReal? Particles` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 217 |
| `Pause` | `BeamEmitter` | `void Pause()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 402 |
| `Pause` | `EcsParticleBridge` | `void Pause(int entityId)` | `YamaEngine/Particles/EcsParticleBridge.cs` | 157 |
| `Pause` | `FlowVFXCPUSimulator` | `void Pause()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1349 |
| `Pause` | `FlowVFXInstance` | `void Pause()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1053 |
| `Pause` | `FlowVFXSystemRuntime` | `void Pause()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1954 |
| `Pause` | `ParticleSystemCore` | `void Pause()` | `YamaEngine/Particles/ParticleSystem.cs` | 281 |
| `PendingCount` | `FlowVFXEventDispatcher` | `int PendingCount` | `YamaEngine/Particles/FlowVFXSystem.cs` | 726 |
| `PipelineState` | `CompiledParticleScript` | `RHIPipelineState? PipelineState` | `YamaEngine/Particles/FlowVFXScript.cs` | 854 |
| `PipelineState` | `GPUComputeKernel` | `RHIPipelineState? PipelineState` | `YamaEngine/Particles/GPUParticleCompute.cs` | 128 |
| `PlanePoint` | `CollisionPlaneModule` | `Vector3 PlanePoint = Vector3.Zero` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 667 |
| `Play` | `BeamEmitter` | `void Play()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 384 |
| `Play` | `EcsParticleBridge` | `void Play(int entityId)` | `YamaEngine/Particles/EcsParticleBridge.cs` | 143 |
| `Play` | `FlowVFXCPUSimulator` | `void Play()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1328 |
| `Play` | `FlowVFXInstance` | `void Play()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1037 |
| `Play` | `FlowVFXSystemRuntime` | `void Play()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1942 |
| `Play` | `ParticleEffect` | `void Play()` | `YamaEngine/Particles/ParticleSystem.cs` | 434 |
| `Play` | `ParticleSystemCore` | `void Play()` | `YamaEngine/Particles/ParticleSystem.cs` | 269 |
| `PointSpacing` | `BeamTrail` | `float PointSpacing = 0.1f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 193 |
| `Pool` | `GPUParticleComputePipeline` | `GPUParticlePool? Pool` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1517 |
| `PopDepth` | `FlowVFXSubEmitterHandler` | `void PopDepth()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1074 |
| `Position` | `BeamSource` | `Vector3 Position` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 50 |
| `Position` | `BeamTrailPoint` | `Vector3 Position` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 239 |
| `Position` | `FlowVFXCPUSimulator` | `Vector3 Position` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1293 |
| `Position` | `FlowVFXEmitterReal` | `Vector3 Position = Vector3.Zero` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 690 |
| `Position` | `FlowVFXEventRecord` | `Vector3 Position` | `YamaEngine/Particles/FlowVFXSystem.cs` | 687 |
| `Position` | `FlowVFXInstance` | `Vector3 Position` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1023 |
| `Position` | `FlowVFXParticleDataReal` | `Vector3[] Position` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 32 |
| `Position` | `FlowVFXSystemRuntime` | `Vector3 Position` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1889 |
| `Position` | `Particle` | `Vector3 Position` | `YamaEngine/Particles/ParticleSystem.cs` | 58 |
| `Position` | `ParticleEffect` | `Vector3 Position` | `YamaEngine/Particles/ParticleSystem.cs` | 425 |
| `Position` | `ParticleEvent` | `Vector3 Position` | `YamaEngine/Particles/ParticleModules.cs` | 781 |
| `Position` | `ParticleEventReal` | `Vector3 Position` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 208 |
| `Position` | `ParticleRenderVertex` | `Vector3 Position` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 812 |
| `Position` | `ParticleSOA` | `Vector3[] Position` | `YamaEngine/Particles/ParticleModules.cs` | 249 |
| `Position` | `ShapeType` | `Vector3 Position = Vector3.Zero` | `YamaEngine/Particles/ParticleSystem.cs` | 116 |
| `PositionSpread` | `BeamSource` | `float PositionSpread` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 56 |
| `Positions` | `FlowVFXSimulationContext` | `Span<Vector3> Positions` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 777 |
| `Positions` | `ParticleSOA` | `Vector3[] Positions` | `YamaEngine/Particles/ParticleModules.cs` | 265 |
| `Priority` | `FlowVFXModuleReal` | `int Priority` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 50 |
| `Probability` | `BeamBranch` | `float Probability = 0.3f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 162 |
| `Probability` | `ParticleBurst` | `float Probability = 1f` | `YamaEngine/Particles/ParticleSystem.cs` | 90 |
| `ProcessEvent` | `FlowVFXSubEmitterHandler` | `int ProcessEvent(in FlowVFXEventRecord evt, ParticleSOA data, float dt)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 954 |
| `ProjMatrix` | `ModuleContext` | `Matrix4x4 ProjMatrix` | `YamaEngine/Particles/ParticleModules.cs` | 383 |
| `PropagationDelay` | `ChainLightningParams` | `float PropagationDelay = 0.05f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 298 |
| `PushDepth` | `FlowVFXSubEmitterHandler` | `void PushDepth()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1072 |
| `Quadratic` | `DragModule` | `bool Quadratic` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 272 |
| `QueryKNearest` | `DIDataInterfaceNeighborGrid` | `List<int> QueryKNearest(FlowVFXParticleDataReal particles, int particleIndex, int k)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 924 |
| `QueryNeighbors` | `DIDataInterfaceNeighborGrid` | `List<int> QueryNeighbors(FlowVFXParticleDataReal particles, Vector3 center)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 897 |
| `QueryRadius` | `DIDataInterfaceNeighborGrid` | `float QueryRadius = 1f` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 866 |
| `RGBA` | `GPUEmitterParams` | `Vector4 ColorStart;         // 起始颜色 RGBA` | `YamaEngine/Particles/GPUParticleSystem.cs` | 122 |
| `RGBA` | `GPUEmitterParams` | `Vector4 ColorEnd;           // 结束颜色 RGBA` | `YamaEngine/Particles/GPUParticleSystem.cs` | 123 |
| `Radius` | `CollisionBoxModule` | `float Radius = 0.05f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 703 |
| `Radius` | `CollisionPlaneModule` | `float Radius = 0.05f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 671 |
| `Radius` | `CollisionSphereModule` | `float Radius = 1f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 743 |
| `Radius` | `CylinderShape` | `float Radius = 1f` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 278 |
| `Radius` | `DiscShape` | `float Radius = 1f` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 466 |
| `Radius` | `EmitterModuleV2` | `float Radius = 1f` | `YamaEngine/Particles/ParticleModules.cs` | 429 |
| `Radius` | `FlowVFXForceField` | `float Radius` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 640 |
| `Radius` | `GPUEmitterDesc` | `float Radius = 1f` | `YamaEngine/Particles/GPUParticleSystem.cs` | 245 |
| `Radius` | `RepulsionForceModule` | `float Radius = 5f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 352 |
| `Radius` | `ShapeType` | `float Radius = 1f` | `YamaEngine/Particles/ParticleSystem.cs` | 114 |
| `Radius` | `SphereShape` | `float Radius = 1f` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 229 |
| `Radius` | `SubEmitterDesc` | `float Radius = 0.2f` | `YamaEngine/Particles/ParticleModules.cs` | 886 |
| `RadiusDecay` | `OrbitModule` | `float RadiusDecay = 0f;    // 半径衰减率（正=向中心收缩）` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 508 |
| `Random` | `FlowVFXSimulationContext` | `float Random` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 771 |
| `RandomDirection` | `ShapeType` | `bool RandomDirection` | `YamaEngine/Particles/ParticleSystem.cs` | 119 |
| `RandomHue` | `InitializeColorModule` | `bool RandomHue` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 127 |
| `RandomPositionAmount` | `ShapeType` | `float RandomPositionAmount` | `YamaEngine/Particles/ParticleSystem.cs` | 121 |
| `RandomRangeNode` | `RandomRangeNode` | `RandomRangeNode(uint id) : base(id, "RandomRange", ScriptNodeCategory.Utility)` | `YamaEngine/Particles/FlowVFXScript.cs` | 463 |
| `RandomSeed` | `Particle` | `float RandomSeed` | `YamaEngine/Particles/ParticleSystem.cs` | 67 |
| `RandomSeed` | `ParticleSOA` | `float[] RandomSeed` | `YamaEngine/Particles/ParticleModules.cs` | 260 |
| `Randomness` | `ForceModule` | `float Randomness` | `YamaEngine/Particles/ParticleSystem.cs` | 179 |
| `Range` | `RealRng` | `int Range(int lo, int hi)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 647 |
| `Range` | `RealRng` | `float Range(float min, float max)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 654 |
| `RasterizeFromParticles` | `DIDataInterfaceGrid2D` | `void RasterizeFromParticles(FlowVFXParticleDataReal particles)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 699 |
| `RasterizeFromParticles` | `DIDataInterfaceSparseGrid` | `void RasterizeFromParticles(FlowVFXParticleDataReal particles)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 836 |
| `Rate` | `GPUEmitterDesc` | `float Rate = 500f;                 // 每秒发射数` | `YamaEngine/Particles/GPUParticleSystem.cs` | 239 |
| `RateLimit` | `FlowVFXSubEmitterConfig` | `float RateLimit = 0f; // 每秒最大触发次数（0=不限）` | `YamaEngine/Particles/FlowVFXSystem.cs` | 905 |
| `RateOverDistance` | `EmissionModule` | `float RateOverDistance = 0f` | `YamaEngine/Particles/ParticleSystem.cs` | 76 |
| `RateOverTime` | `EmissionModule` | `float RateOverTime = 10f` | `YamaEngine/Particles/ParticleSystem.cs` | 75 |
| `Read` | `DataChannelReader` | `DataChannelElement Read(int index)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 254 |
| `ReadAll` | `DataChannelReader` | `IEnumerable<DataChannelElement> ReadAll()` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 262 |
| `ReadBackCounters` | `GPUParticlePool` | `ParticlePoolCounters ReadBackCounters()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 366 |
| `ReadBuffer` | `FlowVFXDataChannel` | `RHIBuffer ReadBuffer` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 383 |
| `ReadCount` | `FlowVFXDataChannel` | `int ReadCount` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 372 |
| `ReadSRV` | `FlowVFXDataChannel` | `RHIDescriptorHandle ReadSRV` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 377 |
| `Readback` | `FlowVFXDataChannel` | `void Readback(RHICommandList cmd)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 484 |
| `ReaderCount` | `FlowVFXDataChannel` | `int ReaderCount` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 430 |
| `RealPerlinNoise3D` | `RealPerlinNoise3D` | `RealPerlinNoise3D(int seed)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1110 |
| `RealRng` | `RealRng` | `RealRng(uint seed)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 615 |
| `ReceiveDecals` | `FlowVFXRenderModule` | `bool ReceiveDecals` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 534 |
| `ReclaimPSO` | `FlowVFXGPUSimDispatch` | `RHIPipelineState? ReclaimPSO` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 997 |
| `ReclaimedThisFrame` | `ParticlePoolCounters` | `uint ReclaimedThisFrame` | `YamaEngine/Particles/GPUParticleCompute.cs` | 215 |
| `RecountAlive` | `ParticleSOA` | `int RecountAlive()` | `YamaEngine/Particles/ParticleModules.cs` | 322 |
| `Reflect` | `CollisionResponseReal` | `static Vector3 Reflect(Vector3 velocity, Vector3 normal, float restitution, float friction)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 652 |
| `RefreshParameters` | `FlowVFXScriptReal` | `void RefreshParameters(IReadOnlyDictionary<string, float> externalScalars)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 173 |
| `RegisterAll` | `PresetDataChannels` | `static void RegisterAll(FlowVFXDataChannelManager manager)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 903 |
| `RegisterChannel` | `FlowVFXDataChannelManager` | `FlowVFXDataChannel RegisterChannel(string name, DataChannelType type, int capacity)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 787 |
| `RegisterColorCurve` | `GPUCurveSampler` | `void RegisterColorCurve(string name, ColorCurve curve)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 863 |
| `RegisterColorCurve` | `GPUParticleComputePipeline` | `void RegisterColorCurve(string name, ColorCurve curve)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1898 |
| `RegisterCount` | `FlowVFXScriptReal` | `int RegisterCount` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 137 |
| `RegisterCurve` | `GPUParticleComputePipeline` | `void RegisterCurve(string name, ParticleCurve curve)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1892 |
| `RegisterEmitter` | `FlowVFXGPUComputeDispatcher` | `void RegisterEmitter(string emitterName, FlowVFXGPUDispatchDesc desc)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1729 |
| `RegisterEmitterParameter` | `FlowVFXParameterStore` | `FlowVFXParameter RegisterEmitterParameter(string emitterName, string name, FlowVFXParameterType type)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 125 |
| `RegisterModuleParameter` | `FlowVFXParameterStore` | `FlowVFXParameter RegisterModuleParameter(string emitterName, string moduleName, string name, FlowVFXParameterType type)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 138 |
| `RegisterParameter` | `ScriptCompileContext` | `int RegisterParameter(string name, ScriptPinType type, Vector4 def)` | `YamaEngine/Particles/FlowVFXScript.cs` | 542 |
| `RegisterScalarCurve` | `GPUCurveSampler` | `void RegisterScalarCurve(string name, ParticleCurve curve)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 837 |
| `RegisterSystemParameter` | `FlowVFXParameterStore` | `FlowVFXParameter RegisterSystemParameter(string name, FlowVFXParameterType type)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 117 |
| `RegisterVector2Curve` | `GPUCurveSampler` | `void RegisterVector2Curve(string name, ParticleCurve curveX, ParticleCurve curveY)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 887 |
| `Registers` | `FlowVFXScriptVM` | `readonly Vector4[] Registers = new Vector4[MaxRegisters]` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 205 |
| `Release` | `FlowVFXParticleDataReal` | `void Release(int idx)` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 109 |
| `RemoveAt` | `GPUForceFieldIntegrator` | `void RemoveAt(int index)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1169 |
| `RemoveEmitter` | `BeamSystem` | `bool RemoveEmitter(BeamEmitter emitter)` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 822 |
| `Render` | `GPUParticleSystem` | `void Render(RHICommandList cmd, RHIDescriptorHandle rtv, RHIDescriptorHandle? dsv, RHIViewport viewport)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 1139 |
| `RenderModules` | `FlowVFXParticleSimulationReal` | `List<FlowVFXModuleReal> RenderModules` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 253 |
| `RenderType` | `FlowVFXRenderModule` | `FlowVFXRenderType RenderType = FlowVFXRenderType.Sprite` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 530 |
| `RenderType` | `GPUEmitterDesc` | `GPUParticleRenderType RenderType = GPUParticleRenderType.Billboard` | `YamaEngine/Particles/GPUParticleSystem.cs` | 235 |
| `ReportCollision` | `FlowVFXParticleSimulationReal` | `void ReportCollision(int particleIndex, Vector3 normal)` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 449 |
| `RepulsionForceModule` | `RepulsionForceModule` | `RepulsionForceModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 354 |
| `Reset` | `DIDataInterfaceCurve` | `override void Reset()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 71 |
| `Reset` | `DIDataInterfaceGradient` | `override void Reset()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 155 |
| `Reset` | `DIDataInterfaceGrid2D` | `override void Reset()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 681 |
| `Reset` | `DIDataInterfaceNeighborGrid` | `override void Reset()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 872 |
| `Reset` | `DIDataInterfaceNoise` | `override void Reset()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 277 |
| `Reset` | `DIDataInterfaceRamp` | `override void Reset()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 209 |
| `Reset` | `DIDataInterfaceSparseGrid` | `override void Reset()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 781 |
| `Reset` | `DIDataInterfaceTriangleLookup` | `override void Reset()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 584 |
| `Reset` | `DIDataInterfaceVectorField` | `override void Reset()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 498 |
| `Reset` | `EmitterInstanceState` | `void Reset()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1310 |
| `Reset` | `EmitterRuntimeState` | `void Reset()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1643 |
| `Reset` | `FlowVFXDataChannel` | `void Reset()` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 506 |
| `Reset` | `FlowVFXDataInterfaceReal` | `abstract void Reset()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 42 |
| `Reset` | `FlowVFXEmitterLifecycle` | `void Reset()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1150 |
| `Reset` | `FlowVFXEmitterReal` | `void Reset()` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 744 |
| `Reset` | `FlowVFXParticleDataReal` | `void Reset()` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 125 |
| `Reset` | `FlowVFXParticleSimulationReal` | `void Reset()` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 284 |
| `Reset` | `FlowVFXSimulationReal` | `void Reset()` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 343 |
| `Reset` | `FlowVFXSubEmitterConfig` | `void Reset()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 922 |
| `Reset` | `FrameBudgetManager` | `void Reset()` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 91 |
| `Reset` | `GPUParticlePool` | `void Reset()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 354 |
| `Reset` | `SpawnAccumulator` | `void Reset()` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 223 |
| `ResetAll` | `FlowVFXDataChannelManager` | `void ResetAll()` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 819 |
| `ResetCounters` | `FlowVFXSubEmitterHandler` | `void ResetCounters()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1077 |
| `ResetStats` | `FlowVFXEventDispatcher` | `void ResetStats()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 857 |
| `Resolve` | `FlowVFXParameterStore` | `FlowVFXParameter? Resolve(string emitterName, string? moduleName, string name)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 156 |
| `Resolve` | `ScriptParameterBinding` | `void Resolve(IReadOnlyDictionary<string, float> externalScalars, ScriptParameterReal target)` | `YamaEngine/Particles/FlowVFXScript.cs` | 648 |
| `Restitution` | `CollisionBoxModule` | `float Restitution = 0.5f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 701 |
| `Restitution` | `CollisionDepthBufferModule` | `float Restitution = 0.4f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 774 |
| `Restitution` | `CollisionPlaneModule` | `float Restitution = 0.5f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 669 |
| `Restitution` | `CollisionSphereModule` | `float Restitution = 0.5f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 744 |
| `Resume` | `BeamEmitter` | `void Resume()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 405 |
| `Resume` | `FlowVFXCPUSimulator` | `void Resume()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1352 |
| `Resume` | `FlowVFXInstance` | `void Resume()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1056 |
| `Resume` | `FlowVFXSystemRuntime` | `void Resume()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1957 |
| `Resume` | `ParticleSystemCore` | `void Resume()` | `YamaEngine/Particles/ParticleSystem.cs` | 282 |
| `RibbonRendererModule` | `RibbonRendererModule` | `RibbonRendererModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 906 |
| `RibbonVerticesPerSegment` | `FlowVFXRenderModule` | `int RibbonVerticesPerSegment = 2` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 546 |
| `RibbonWidth` | `FlowVFXRenderModule` | `float RibbonWidth = 0.1f` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 545 |
| `RootSignature` | `FlowVFXGPUDispatchDesc` | `RHIRootSignature? RootSignature` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1678 |
| `RootSignature` | `FlowVFXGPUSimDispatch` | `RHIRootSignature? RootSignature` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 999 |
| `RootSignature` | `GPUComputeKernel` | `RHIRootSignature? RootSignature` | `YamaEngine/Particles/GPUParticleCompute.cs` | 130 |
| `Rotation` | `FlowVFXCPUSimulator` | `Quaternion Rotation = Quaternion.Identity` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1295 |
| `Rotation` | `FlowVFXInstance` | `Quaternion Rotation = Quaternion.Identity` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1025 |
| `Rotation` | `Particle` | `Quaternion Rotation` | `YamaEngine/Particles/ParticleSystem.cs` | 61 |
| `Rotation` | `ParticleEffect` | `Quaternion Rotation = Quaternion.Identity` | `YamaEngine/Particles/ParticleSystem.cs` | 426 |
| `Rotation` | `ParticleSOA` | `float[] Rotation` | `YamaEngine/Particles/ParticleModules.cs` | 255 |
| `Rotation` | `ShapeType` | `Quaternion Rotation = Quaternion.Identity` | `YamaEngine/Particles/ParticleSystem.cs` | 117 |
| `RotationEuler` | `FlowVFXEmitterReal` | `Vector3 RotationEuler = Vector3.Zero` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 692 |
| `RotationMax` | `InitializeRotationModule` | `float RotationMax = MathF.PI * 2f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 212 |
| `RotationMin` | `InitializeRotationModule` | `float RotationMin` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 211 |
| `RotationRateMax` | `InitializeRotationModule` | `float RotationRateMax = 1f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 214 |
| `RotationRateMin` | `InitializeRotationModule` | `float RotationRateMin = -1f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 213 |
| `RotationUpdateModule` | `RotationUpdateModule` | `RotationUpdateModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 627 |
| `Rotations` | `FlowVFXSimulationContext` | `Span<float> Rotations` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 783 |
| `Rotations` | `ParticleSOA` | `float[] Rotations` | `YamaEngine/Particles/ParticleModules.cs` | 269 |
| `SRV` | `DataChannelBuffer` | `readonly RHIDescriptorHandle SRV` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 168 |
| `SRV` | `DataChannelReader` | `RHIDescriptorHandle SRV` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 246 |
| `Sample` | `DIDataInterfaceCurve` | `float Sample(float t)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 78 |
| `Sample` | `DIDataInterfaceGradient` | `Vector4 Sample(float t)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 160 |
| `Sample` | `DIDataInterfaceNoise` | `float Sample(Vector3 p)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 280 |
| `Sample` | `DIDataInterfaceRamp` | `float Sample(float x)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 214 |
| `SampleCount` | `GPUCurveSampler` | `int SampleCount` | `YamaEngine/Particles/GPUParticleCompute.cs` | 826 |
| `SampleCurl` | `DIDataInterfaceNoise` | `Vector3 SampleCurl(Vector3 p, float eps = 0.01f)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 316 |
| `SampleFbm` | `DIDataInterfaceNoise` | `float SampleFbm(Vector3 p)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 294 |
| `SampleGradient` | `DIDataInterfaceCurve` | `float SampleGradient(float t, float eps = 0.001f)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 109 |
| `SampleGridVelocity` | `DIDataInterfaceGrid2D` | `Vector2 SampleGridVelocity(Vector2 world)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 742 |
| `SampleNormal` | `BoxShape` | `override Vector3 SampleNormal(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 206 |
| `SampleNormal` | `ConeShape` | `override Vector3 SampleNormal(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 356 |
| `SampleNormal` | `CylinderShape` | `override Vector3 SampleNormal(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 312 |
| `SampleNormal` | `DIDataInterfaceTriangleLookup` | `Vector3 SampleNormal(Vector3 query)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 604 |
| `SampleNormal` | `DiscShape` | `override Vector3 SampleNormal(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 478 |
| `SampleNormal` | `EmitterShapeBase` | `virtual Vector3 SampleNormal(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 163 |
| `SampleNormal` | `MeshShape` | `override Vector3 SampleNormal(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 437 |
| `SampleNormal` | `PointShape` | `override Vector3 SampleNormal(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 170 |
| `SampleNormal` | `SphereShape` | `override Vector3 SampleNormal(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 260 |
| `SamplePosition` | `BoxShape` | `override Vector3 SamplePosition(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 180 |
| `SamplePosition` | `ConeShape` | `override Vector3 SamplePosition(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 329 |
| `SamplePosition` | `CylinderShape` | `override Vector3 SamplePosition(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 282 |
| `SamplePosition` | `DiscShape` | `override Vector3 SamplePosition(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 469 |
| `SamplePosition` | `EmitterShapeBase` | `abstract Vector3 SamplePosition(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 160 |
| `SamplePosition` | `MeshShape` | `override Vector3 SamplePosition(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 410 |
| `SamplePosition` | `PointShape` | `override Vector3 SamplePosition(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 169 |
| `SamplePosition` | `SphereShape` | `override Vector3 SamplePosition(ref RealRng rng)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 233 |
| `SampleRandom` | `FlowVFXEmitterReal` | `float SampleRandom()` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 913 |
| `SampleRange` | `FlowVFXEmitterReal` | `float SampleRange(float min, float max)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 916 |
| `SampleSceneDepth` | `CollisionDepthBufferModule` | `Func<Vector3, float>? SampleSceneDepth` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 773 |
| `SampleSpawnDirection` | `FlowVFXEmitterReal` | `Vector3 SampleSpawnDirection(Vector3 worldPos)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 897 |
| `SampleSpawnPosition` | `FlowVFXEmitterReal` | `Vector3 SampleSpawnPosition()` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 885 |
| `SampleWorld` | `DIDataInterfaceSparseGrid` | `Vector3 SampleWorld(Vector3 world)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 828 |
| `SampleWorld` | `DIDataInterfaceVectorField` | `Vector3 SampleWorld(Vector3 worldPos)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 514 |
| `Saturation` | `InitializeColorModule` | `float Saturation = 1f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 128 |
| `Scale` | `FlowVFXEmitterReal` | `Vector3 Scale = Vector3.One` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 694 |
| `Scale` | `ParticleEffect` | `Vector3 Scale = Vector3.One` | `YamaEngine/Particles/ParticleSystem.cs` | 427 |
| `Scale` | `ScriptParameterBinding` | `float Scale = 1f` | `YamaEngine/Particles/FlowVFXScript.cs` | 602 |
| `Scale` | `ShapeType` | `Vector3 Scale = Vector3.One` | `YamaEngine/Particles/ParticleSystem.cs` | 118 |
| `Script` | `FlowVFXScriptVM` | `FlowVFXScriptReal? Script` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 214 |
| `ScriptInstruction` | `ScriptInstruction` | `ScriptInstruction(ScriptOpCode op, short a = 0, short b = 0, short c = 0, short extra = 0)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 71 |
| `ScriptNode` | `ParticleScriptGraph` | `T AddNode<T>(T node) where T : ScriptNode` | `YamaEngine/Particles/FlowVFXScript.cs` | 680 |
| `ScriptNode` | `ScriptNode` | `ScriptNode(uint id, string name, ScriptNodeCategory cat)` | `YamaEngine/Particles/FlowVFXScript.cs` | 117 |
| `ScriptParamIndex` | `ScriptParameterBinding` | `int ScriptParamIndex = -1` | `YamaEngine/Particles/FlowVFXScript.cs` | 600 |
| `ScriptParamName` | `ScriptParameterBinding` | `string ScriptParamName = ""` | `YamaEngine/Particles/FlowVFXScript.cs` | 598 |
| `ScriptParameterBinding` | `ScriptParameterBinding` | `ScriptParameterBinding(RHIDevice? device = null, List<ScriptParameter>? parameters = null)` | `YamaEngine/Particles/FlowVFXScript.cs` | 606 |
| `ScriptParameterReal` | `ScriptParameterReal` | `ScriptParameterReal(string name, ScriptParamType type)` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 95 |
| `ScriptPin` | `ScriptPin` | `ScriptPin(string name, ScriptPinType type, bool isInput, ScriptNode owner)` | `YamaEngine/Particles/FlowVFXScript.cs` | 79 |
| `Seed` | `FlowVFXEmitterReal` | `uint Seed = 0x12345678` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 712 |
| `Seed` | `LightningParams` | `int Seed` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 271 |
| `Seeds` | `FlowVFXSimulationContext` | `Span<float> Seeds` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 785 |
| `Seeds` | `ParticleSOA` | `float[] Seeds` | `YamaEngine/Particles/ParticleModules.cs` | 273 |
| `Segments` | `BeamParam` | `int Segments = 16` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 139 |
| `Segments` | `BeamRendererModule` | `int Segments = 16` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 979 |
| `Set` | `ScriptParameterBinding` | `bool Set(string name, Vector4 value)` | `YamaEngine/Particles/FlowVFXScript.cs` | 628 |
| `Set` | `ScriptParameterBinding` | `bool Set(string name, float x)` | `YamaEngine/Particles/FlowVFXScript.cs` | 635 |
| `Set` | `ScriptParameterBinding` | `bool Set(string name, Vector3 v)` | `YamaEngine/Particles/FlowVFXScript.cs` | 636 |
| `SetAlive` | `FlowVFXAttributeInterface` | `void SetAlive(int index, bool alive)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 632 |
| `SetCBV` | `GPUComputeResourceSet` | `void SetCBV(uint slot, RHIBuffer buf)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 97 |
| `SetColor` | `FlowVFXParameterStore` | `void SetColor(string name, Vector4 value)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 206 |
| `SetColor` | `FlowVFXSimulationContext` | `void SetColor(int i, Vector4 c)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 812 |
| `SetColorNode` | `SetColorNode` | `SetColorNode(uint id) : base(id, "SetColor", ScriptNodeCategory.Output)` | `YamaEngine/Particles/FlowVFXScript.cs` | 270 |
| `SetCurve` | `FlowVFXCurveDataInterface` | `void SetCurve(ParticleCurve curve)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 195 |
| `SetDataInterface` | `FlowVFXEmitter` | `void SetDataInterface(string name, FlowVFXDataInterface di)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 883 |
| `SetDepthTexture` | `GPUParticleSystem` | `void SetDepthTexture(RHITexture depth)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 1008 |
| `SetExpression` | `ScriptCompileContext` | `void SetExpression(ScriptPin pin, string expr)` | `YamaEngine/Particles/FlowVFXScript.cs` | 559 |
| `SetFloat` | `FlowVFXAttributeInterface` | `void SetFloat(FlowVFXAttributeType attr, int index, float value)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 607 |
| `SetFloat` | `FlowVFXParameterStore` | `void SetFloat(string name, float value)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 178 |
| `SetParameter` | `CompiledParticleScript` | `void SetParameter(string name, Vector4 value)` | `YamaEngine/Particles/FlowVFXScript.cs` | 890 |
| `SetParameter` | `CompiledParticleScript` | `void SetParameter(string name, float x)` | `YamaEngine/Particles/FlowVFXScript.cs` | 891 |
| `SetParameter` | `CompiledParticleScript` | `void SetParameter(string name, Vector3 v)` | `YamaEngine/Particles/FlowVFXScript.cs` | 892 |
| `SetParameter` | `FlowVFXEmitter` | `void SetParameter(string name, float value)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 868 |
| `SetPosition` | `FlowVFXSimulationContext` | `void SetPosition(int i, Vector3 v)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 809 |
| `SetPosition` | `ParticleSystemCore` | `void SetPosition(Vector3 position)` | `YamaEngine/Particles/ParticleSystem.cs` | 418 |
| `SetPositionNode` | `SetPositionNode` | `SetPositionNode(uint id) : base(id, "SetPosition", ScriptNodeCategory.Output)` | `YamaEngine/Particles/FlowVFXScript.cs` | 238 |
| `SetRootConstants` | `GPUComputeResourceSet` | `void SetRootConstants(uint slot, params uint[] data)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 105 |
| `SetRootSignature` | `GPUComputeKernel` | `void SetRootSignature(RHIRootSignature rootSig)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 158 |
| `SetRotation` | `FlowVFXSimulationContext` | `void SetRotation(int i, float r)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 814 |
| `SetSRV` | `GPUComputeResourceSet` | `void SetSRV(uint slot, RHIBuffer buf)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 101 |
| `SetSRVTable` | `GPUComputeResourceSet` | `void SetSRVTable(uint slot, RHIDescriptorHandle handle)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 103 |
| `SetSize` | `FlowVFXSimulationContext` | `void SetSize(int i, Vector2 s)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 813 |
| `SetTransform` | `FlowVFXEmitterReal` | `void SetTransform(Vector3 position, Vector3 rotationEuler, Vector3 scale)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 762 |
| `SetUAV` | `GPUComputeResourceSet` | `void SetUAV(uint slot, RHIBuffer buf)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 99 |
| `SetVector2` | `FlowVFXAttributeInterface` | `void SetVector2(FlowVFXAttributeType attr, int index, Vector2 value)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 599 |
| `SetVector3` | `FlowVFXAttributeInterface` | `void SetVector3(FlowVFXAttributeType attr, int index, Vector3 value)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 579 |
| `SetVector3` | `FlowVFXParameterStore` | `void SetVector3(string name, Vector3 value)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 192 |
| `SetVector4` | `FlowVFXAttributeInterface` | `void SetVector4(FlowVFXAttributeType attr, int index, Vector4 value)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 591 |
| `SetVelocity` | `FlowVFXSimulationContext` | `void SetVelocity(int i, Vector3 v)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 810 |
| `SetVelocityNode` | `SetVelocityNode` | `SetVelocityNode(uint id) : base(id, "SetVelocity", ScriptNodeCategory.Output)` | `YamaEngine/Particles/FlowVFXScript.cs` | 254 |
| `SetVoxel` | `DIDataInterfaceSparseGrid` | `void SetVoxel(Vector3 world, Vector3 value)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 804 |
| `SetVoxel` | `DIDataInterfaceVectorField` | `void SetVoxel(int x, int y, int z, Vector3 v)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 504 |
| `Shape` | `EmitterModuleV2` | `GPUEmissionShape Shape = GPUEmissionShape.Cone` | `YamaEngine/Particles/ParticleModules.cs` | 428 |
| `Shape` | `FlowVFXEmitter` | `GPUEmissionShape Shape = GPUEmissionShape.Cone` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 832 |
| `Shape` | `FlowVFXEmitterReal` | `EmitterShapeBase? Shape` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 700 |
| `Shape` | `FlowVFXSubEmitterConfig` | `GPUEmissionShape Shape = GPUEmissionShape.Sphere` | `YamaEngine/Particles/FlowVFXSystem.cs` | 896 |
| `Shape` | `GPUEmitterDesc` | `GPUEmissionShape Shape = GPUEmissionShape.Cone` | `YamaEngine/Particles/GPUParticleSystem.cs` | 234 |
| `Shape` | `ShapeType` | `ShapeType Shape = ShapeType.Cone` | `YamaEngine/Particles/ParticleSystem.cs` | 113 |
| `Shape` | `SubEmitterDesc` | `GPUEmissionShape Shape = GPUEmissionShape.Sphere` | `YamaEngine/Particles/ParticleModules.cs` | 885 |
| `ShapeAngle` | `FlowVFXEmitter` | `float ShapeAngle = 25f` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 834 |
| `ShapeRadius` | `FlowVFXEmitter` | `float ShapeRadius = 1f` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 833 |
| `ShapeRadius` | `FlowVFXSubEmitterConfig` | `float ShapeRadius = 0.2f` | `YamaEngine/Particles/FlowVFXSystem.cs` | 897 |
| `ShouldFire` | `ParticleBurst` | `bool ShouldFire(float systemAge)` | `YamaEngine/Particles/ParticleSystem.cs` | 93 |
| `SimMode` | `FlowVFXInstance` | `FlowVFXSimMode SimMode` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1021 |
| `SimPSO` | `FlowVFXGPUSimDispatch` | `RHIPipelineState? SimPSO` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 993 |
| `SimplexNoise3D` | `SimplexNoise3D` | `SimplexNoise3D(int seed)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 350 |
| `Simulate` | `FlowVFXParticleSimulationReal` | `void Simulate(float dt)` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 296 |
| `Simulate` | `FlowVFXSimulationReal` | `void Simulate(float dt)` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 354 |
| `SimulateKernel` | `GPUParticleComputePipeline` | `GPUComputeKernel? SimulateKernel` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1531 |
| `SimulatePSO` | `FlowVFXGPUDispatchDesc` | `RHIPipelineState? SimulatePSO` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1672 |
| `Simulation` | `FlowVFXModuleReal` | `FlowVFXParticleSimulationReal? Simulation` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 56 |
| `SimulationPath` | `FlowVFXSystemRuntime` | `FlowVFXSimulationPath SimulationPath` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1869 |
| `SimulationSpace` | `FlowVFXEmitterReal` | `RealSimSpace SimulationSpace = RealSimSpace.World` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 697 |
| `SimulationSpace` | `ParticleSystemCore` | `ParticleSimulationSpace SimulationSpace = ParticleSimulationSpace.World` | `YamaEngine/Particles/ParticleSystem.cs` | 239 |
| `SimulationTime` | `FlowVFXParticleSimulationReal` | `float SimulationTime` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 268 |
| `SimulationTime` | `FlowVFXSimulationReal` | `float SimulationTime` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 311 |
| `Size` | `Particle` | `Vector2 Size` | `YamaEngine/Particles/ParticleSystem.cs` | 63 |
| `Size` | `ParticleSOA` | `Vector2[] Size` | `YamaEngine/Particles/ParticleModules.cs` | 254 |
| `SizeUpdateModule` | `SizeUpdateModule` | `SizeUpdateModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 612 |
| `Sizes` | `FlowVFXSimulationContext` | `Span<Vector2> Sizes` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 780 |
| `Sizes` | `ParticleSOA` | `Vector2[] Sizes` | `YamaEngine/Particles/ParticleModules.cs` | 268 |
| `SoftParticleFadeDistance` | `FlowVFXRenderModule` | `float SoftParticleFadeDistance = 0.5f` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 535 |
| `SoftParticlesDistance` | `RendererModule` | `float SoftParticlesDistance = 1f` | `YamaEngine/Particles/ParticleSystem.cs` | 225 |
| `Sort` | `BitonicSorter` | `void Sort(RHICommandList cmd, int particleCount)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 448 |
| `Sort` | `ParticleDistanceSorter` | `void Sort(RHICommandList cmd, RHIBuffer keyBuffer, RHIBuffer indexBuffer,` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1417 |
| `Sort` | `ParticleSorter` | `static void Sort(FlowVFXParticleDataReal data, RealParticleSortMode mode, Vector3 cameraPos)` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 163 |
| `SortKeyBuffer` | `GPUParticlePool` | `RHIBuffer? SortKeyBuffer` | `YamaEngine/Particles/GPUParticleCompute.cs` | 246 |
| `SortMode` | `FlowVFXParticleSimulationReal` | `RealParticleSortMode SortMode = RealParticleSortMode.DistanceToCameraDescending` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 259 |
| `SortMode` | `FlowVFXSimulationReal` | `RealParticleSortMode SortMode` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 323 |
| `SortMode` | `GPUEmitterDesc` | `GPUParticleSortMode SortMode = GPUParticleSortMode.DistanceBackToFront` | `YamaEngine/Particles/GPUParticleSystem.cs` | 236 |
| `SortMode` | `RendererModule` | `ParticleSortMode SortMode = ParticleSortMode.Distance` | `YamaEngine/Particles/ParticleSystem.cs` | 224 |
| `SortPriority` | `FlowVFXRenderModule` | `int SortPriority` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 536 |
| `SortedCount` | `ParticlePoolCounters` | `uint SortedCount` | `YamaEngine/Particles/GPUParticleCompute.cs` | 217 |
| `SortedIndexBuffer` | `GPUParticlePool` | `RHIBuffer? SortedIndexBuffer` | `YamaEngine/Particles/GPUParticleCompute.cs` | 244 |
| `Sorter` | `GPUParticleComputePipeline` | `ParticleDistanceSorter? Sorter` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1521 |
| `SoundEvent` | `DeathEventModule` | `string SoundEvent = "";  // 死亡时播放的声音` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1036 |
| `Source` | `BeamEmitter` | `BeamSource Source = BeamSource.Default` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 353 |
| `Source` | `RepulsionForceModule` | `Vector3 Source = Vector3.Zero` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 350 |
| `SourceEmitter` | `FlowVFXEventRecord` | `string SourceEmitter` | `YamaEngine/Particles/FlowVFXSystem.cs` | 683 |
| `SparkCount` | `CollisionEventModule` | `int SparkCount = 4` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1059 |
| `SpawnBurst` | `SpawnBurst` | `SpawnBurst(float time, int count, float timeLo = 0f, float timeHi = 0f)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 584 |
| `SpawnCount` | `FlowVFXSubEmitterConfig` | `int SpawnCount = 5` | `YamaEngine/Particles/FlowVFXSystem.cs` | 882 |
| `SpawnCount` | `SubEmitterDesc` | `int SpawnCount = 5` | `YamaEngine/Particles/ParticleModules.cs` | 880 |
| `SpawnDistanceInterval` | `SpawnAccumulator` | `float SpawnDistanceInterval = 1f; // 每移动 N 单位发射` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 122 |
| `SpawnEventModule` | `SpawnEventModule` | `SpawnEventModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1081 |
| `SpawnMode` | `FlowVFXEmitterReal` | `RealSpawnMode SpawnMode = RealSpawnMode.Rate` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 669 |
| `SpawnModules` | `FlowVFXParticleSimulationReal` | `List<FlowVFXModuleReal> SpawnModules` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 247 |
| `SpawnRate` | `FlowVFXEmitterReal` | `float SpawnRate = 64f` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 672 |
| `SpawnRate` | `SpawnAccumulator` | `float SpawnRate = 10f` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 113 |
| `SpawnSubEmitterName` | `FlowVFXEventModule` | `string SpawnSubEmitterName = ""` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 597 |
| `SpawnedThisFrame` | `FrameBudgetManager` | `int SpawnedThisFrame` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 46 |
| `Spawner` | `FlowVFXSimulationReal` | `SpawnAccumulator Spawner` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 290 |
| `Speed` | `BeamSource` | `float Speed` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 54 |
| `Speed` | `FlowVFXEventRecord` | `float Speed` | `YamaEngine/Particles/FlowVFXSystem.cs` | 695 |
| `Speed` | `ParticleEvent` | `float Speed` | `YamaEngine/Particles/ParticleModules.cs` | 785 |
| `SpeedMax` | `GPUEmitterDesc` | `float SpeedMax = 5f` | `YamaEngine/Particles/GPUParticleSystem.cs` | 256 |
| `SpeedMax` | `InitializeVelocityModule` | `float SpeedMax = 2f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 106 |
| `SpeedMin` | `GPUEmitterDesc` | `float SpeedMin = 1f` | `YamaEngine/Particles/GPUParticleSystem.cs` | 255 |
| `SpeedMin` | `InitializeVelocityModule` | `float SpeedMin = 1f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 105 |
| `SpeedScale` | `VelocityModuleV2` | `float SpeedScale = 1f` | `YamaEngine/Particles/ParticleModules.cs` | 600 |
| `SpherifyDirection` | `ShapeType` | `float SpherifyDirection` | `YamaEngine/Particles/ParticleSystem.cs` | 120 |
| `SpriteRendererModule` | `SpriteRendererModule` | `SpriteRendererModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 848 |
| `SrcCount` | `FlowVFXDataChannel` | `uint SrcCount` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 604 |
| `Stage` | `FlowVFXEmitModule` | `override FlowVFXModuleStage Stage` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 382 |
| `Stage` | `FlowVFXEventModule` | `override FlowVFXModuleStage Stage` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 587 |
| `Stage` | `FlowVFXForceModule` | `override FlowVFXModuleStage Stage` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 650 |
| `Stage` | `FlowVFXModule` | `abstract FlowVFXModuleStage Stage` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 328 |
| `Stage` | `FlowVFXModuleReal` | `FlowVFXModuleStageReal Stage` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 47 |
| `Stage` | `FlowVFXRenderModule` | `override FlowVFXModuleStage Stage` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 528 |
| `Stage` | `FlowVFXUpdateModule` | `override FlowVFXModuleStage Stage` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 455 |
| `Stage` | `GPUComputeKernel` | `GPUComputeShaderStage Stage` | `YamaEngine/Particles/GPUParticleCompute.cs` | 126 |
| `Start` | `BeamSegment` | `Vector3 Start` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 316 |
| `Start` | `EmitterSpawnState` | `void Start()` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 95 |
| `StartColor` | `BeamSegment` | `Vector4 StartColor` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 324 |
| `StartIndexLocation` | `IndirectDrawArgsData` | `uint StartIndexLocation` | `YamaEngine/Particles/GPUParticleCompute.cs` | 454 |
| `StartInstanceLocation` | `IndirectDrawArgsData` | `uint StartInstanceLocation` | `YamaEngine/Particles/GPUParticleCompute.cs` | 458 |
| `StartWidth` | `BeamSegment` | `float StartWidth` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 320 |
| `State` | `EmitterSpawnState` | `SpawnState State` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 67 |
| `State` | `FlowVFXEmitterLifecycle` | `FlowVFXEmitterLifecycleState State` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1137 |
| `StateMachine` | `FlowVFXEmitterReal` | `EmitterSpawnState StateMachine` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 716 |
| `Stop` | `BeamEmitter` | `void Stop()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 394 |
| `Stop` | `EcsParticleBridge` | `void Stop(int entityId, bool clear = false)` | `YamaEngine/Particles/EcsParticleBridge.cs` | 150 |
| `Stop` | `EmitterSpawnState` | `void Stop()` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 105 |
| `Stop` | `FlowVFXCPUSimulator` | `void Stop()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1341 |
| `Stop` | `FlowVFXInstance` | `void Stop()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1045 |
| `Stop` | `FlowVFXSystemRuntime` | `void Stop()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1948 |
| `Stop` | `ParticleEffect` | `void Stop()` | `YamaEngine/Particles/ParticleSystem.cs` | 441 |
| `Stop` | `ParticleSystemCore` | `void Stop(bool clear = true)` | `YamaEngine/Particles/ParticleSystem.cs` | 275 |
| `StopEmitting` | `FlowVFXEmitterLifecycle` | `void StopEmitting()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1230 |
| `Strength` | `AttractionForceModule` | `float Strength = 5f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 318 |
| `Strength` | `CurlNoiseForceModule` | `float Strength = 3f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 412 |
| `Strength` | `FlowVFXForceField` | `float Strength` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 638 |
| `Strength` | `FlowVFXNoiseDataInterface` | `float Strength = 1f` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 225 |
| `Strength` | `GravityModule` | `float Strength = 9.81f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 254 |
| `Strength` | `RepulsionForceModule` | `float Strength = 5f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 351 |
| `Strength` | `TurbulenceModule` | `float Strength = 2f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 478 |
| `Stride` | `DataChannelCounter` | `const int Stride = 16` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 112 |
| `Stride` | `DataChannelElement` | `const int Stride = 96` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 80 |
| `SubEmitterHandler` | `FlowVFXCPUSimulator` | `FlowVFXSubEmitterHandler SubEmitterHandler` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1305 |
| `SubSpawnCount` | `FlowVFXEventModule` | `int SubSpawnCount = 5` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 599 |
| `SubSteps` | `FlowVFXCPUSimulator` | `int SubSteps = 2` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1301 |
| `Subscribe` | `FlowVFXEventDispatcher` | `void Subscribe(ParticleEventType type, FlowVFXEventRecordHandler handler)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 735 |
| `Subscribe` | `ParticleEventQueue` | `void Subscribe(ParticleEventType type, ParticleEventHandler handler)` | `YamaEngine/Particles/ParticleModules.cs` | 833 |
| `SurfaceOnly` | `BoxShape` | `bool SurfaceOnly` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 178 |
| `SurfaceOnly` | `CylinderShape` | `bool SurfaceOnly` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 280 |
| `SurfaceOnly` | `DiscShape` | `bool SurfaceOnly = true; // true=圆周, false=圆面` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 467 |
| `SurfaceOnly` | `SphereShape` | `bool SurfaceOnly = true` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 230 |
| `SwapBuffers` | `GPUParticlePool` | `void SwapBuffers()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 348 |
| `SwitchToCPU` | `FlowVFXSystemRuntime` | `void SwitchToCPU()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1981 |
| `SwitchToGPU` | `FlowVFXSystemRuntime` | `void SwitchToGPU()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1988 |
| `SyncFromEcs` | `FlowVFXDataChannelManager` | `void SyncFromEcs()` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 851 |
| `SyncToGPU` | `FlowVFXAttributeInterface` | `void SyncToGPU(RHICommandList cmd)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 658 |
| `SyncToGPU` | `ParticleSOA` | `void SyncToGPU(RHICommandList cmd)` | `YamaEngine/Particles/ParticleModules.cs` | 350 |
| `SyncWriteCountFromGpu` | `FlowVFXDataChannel` | `void SyncWriteCountFromGpu(RHICommandList cmd)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 470 |
| `SystemParameterCount` | `FlowVFXParameterStore` | `int SystemParameterCount` | `YamaEngine/Particles/FlowVFXSystem.cs` | 98 |
| `Target` | `AttractionForceModule` | `Vector3 Target = Vector3.Zero` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 317 |
| `Target` | `FlowVFXEmitterReal` | `Vector3 Target = Vector3.Zero` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 707 |
| `TargetType` | `BeamTarget` | `BeamTargetType TargetType = BeamTargetType.Fixed` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 89 |
| `Texture` | `FlowVFXTextureDataInterface` | `RHITexture? Texture` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 282 |
| `TextureName` | `BeamRendererModule` | `string TextureName = "Beam"` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 984 |
| `TextureName` | `FlowVFXParameter` | `string TextureName = ""` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 57 |
| `TextureName` | `ParticleRenderBatch` | `string TextureName = ""` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 824 |
| `TextureName` | `RibbonRendererModule` | `string TextureName = ""` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 902 |
| `TextureName` | `SpriteRendererModule` | `string TextureName = ""` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 844 |
| `ThreadGroupSize` | `CompiledParticleScript` | `int ThreadGroupSize = 64` | `YamaEngine/Particles/FlowVFXScript.cs` | 862 |
| `ThreadGroupSize` | `FlowVFXGPUDispatchDesc` | `int ThreadGroupSize` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1668 |
| `ThreadGroupSize` | `FlowVFXGPUSimDispatch` | `int ThreadGroupSize` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 985 |
| `ThreadGroupSize` | `GPUComputeKernel` | `int ThreadGroupSize` | `YamaEngine/Particles/GPUParticleCompute.cs` | 132 |
| `Tick` | `FlowVFXCPUSimulator` | `void Tick(float dt, Vector3 cameraPos)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1357 |
| `Tick` | `FlowVFXEmitterReal` | `bool Tick(float dt, out SpawnRequest request)` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 775 |
| `Tick` | `FlowVFXGPUComputeDispatcher` | `void Tick(float dt, Vector3 cameraPos, Matrix4x4 view, Matrix4x4 proj)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1739 |
| `Tick` | `FlowVFXInstance` | `void Tick(float dt, Vector3 cameraPos)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1059 |
| `Tick` | `FlowVFXSystemRuntime` | `void Tick(float dt, Vector3 cameraPos, Matrix4x4 view = default, Matrix4x4 proj = default)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1964 |
| `Tick` | `SpawnAccumulator` | `int Tick(float dt, Vector3 emitterPosition, float simulationTime)` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 147 |
| `Time` | `CurveKey` | `float Time` | `YamaEngine/Particles/ParticleModules.cs` | 49 |
| `Time` | `DICurveKey` | `float Time` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 52 |
| `Time` | `ParticleBurst` | `float Time` | `YamaEngine/Particles/ParticleSystem.cs` | 85 |
| `Time` | `SpawnBurstEntry` | `float Time` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 240 |
| `TimeAccumulator` | `EmissionModule` | `float TimeAccumulator` | `YamaEngine/Particles/ParticleSystem.cs` | 79 |
| `TimeAccumulator` | `EmitterInstanceState` | `float TimeAccumulator` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1290 |
| `TimeBudgetMs` | `FrameBudgetManager` | `float TimeBudgetMs` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 43 |
| `TimeScale` | `CurlNoiseForceModule` | `float TimeScale = 0.2f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 414 |
| `TimeScale` | `TurbulenceModule` | `float TimeScale = 0.5f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 480 |
| `Timestamp` | `FlowVFXEventRecord` | `float Timestamp` | `YamaEngine/Particles/FlowVFXSystem.cs` | 701 |
| `ToHLSL` | `ScriptPinTypeUtils` | `static string ToHLSL(this ScriptPinType t)` | `YamaEngine/Particles/FlowVFXScript.cs` | 44 |
| `ToParams` | `GPUEmitterDesc` | `GPUEmitterParams ToParams(in Vector3 worldPos)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 282 |
| `ToString` | `ScriptInstruction` | `override string ToString()` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 74 |
| `TotalAlive` | `FlowVFXCPUSimulator` | `int TotalAlive` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1309 |
| `TotalAlive` | `FlowVFXInstance` | `int TotalAlive` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1261 |
| `TotalAlive` | `FlowVFXSystemRuntime` | `int TotalAlive` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1895 |
| `TotalAlive` | `ParticleEffect` | `int TotalAlive` | `YamaEngine/Particles/ParticleSystem.cs` | 458 |
| `TotalDispatched` | `FlowVFXEventDispatcher` | `int TotalDispatched` | `YamaEngine/Particles/FlowVFXSystem.cs` | 728 |
| `TotalSegments` | `BeamSystem` | `int TotalSegments` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 848 |
| `TotalSpawned` | `FlowVFXParticleSimulationReal` | `long TotalSpawned` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 265 |
| `TotalSpawned` | `FlowVFXSimulationReal` | `long TotalSpawned` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 314 |
| `TotalSpawned` | `SpawnAccumulator` | `long TotalSpawned` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 138 |
| `TotalThreads` | `FlowVFXGPUDispatchDesc` | `int TotalThreads` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1691 |
| `TotalThreads` | `FlowVFXGPUSimDispatch` | `int TotalThreads` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1002 |
| `TrackingEntityId` | `BeamTarget` | `int TrackingEntityId = -1` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 93 |
| `TrackingSpeed` | `BeamTarget` | `float TrackingSpeed = 5f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 95 |
| `Trail` | `PresetDataChannels` | `const string Trail = "DC_Trail"` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 891 |
| `TrailCapacity` | `PresetDataChannels` | `const int TrailCapacity = 8192` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 900 |
| `Transform` | `MeshShape` | `Matrix4x4 Transform = Matrix4x4.Identity` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 385 |
| `TransitionToCommon` | `GPUParticlePool` | `void TransitionToCommon(RHICommandList cmd)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 414 |
| `TransitionToUAV` | `GPUParticlePool` | `void TransitionToUAV(RHICommandList cmd)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 401 |
| `Trigger` | `FlowVFXSubEmitterConfig` | `SubEmitterTrigger Trigger = SubEmitterTrigger.OnDeath` | `YamaEngine/Particles/FlowVFXSystem.cs` | 880 |
| `Trigger` | `SubEmitterDesc` | `SubEmitterTrigger Trigger = SubEmitterTrigger.OnDeath` | `YamaEngine/Particles/ParticleModules.cs` | 879 |
| `TriggeredCount` | `SpawnBurstEntry` | `int TriggeredCount` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 258 |
| `TrySpawn` | `FrameBudgetManager` | `int TrySpawn(int requested, int currentActive)` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 68 |
| `TurbulenceModule` | `TurbulenceModule` | `TurbulenceModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 484 |
| `Type` | `FlowVFXDataInterfaceReal` | `DIDataInterfaceType Type` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 41 |
| `Type` | `FlowVFXEventRecord` | `ParticleEventType Type` | `YamaEngine/Particles/FlowVFXSystem.cs` | 681 |
| `Type` | `FlowVFXForceField` | `FlowVFXForceType Type` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 636 |
| `Type` | `FlowVFXParameter` | `FlowVFXParameterType Type = FlowVFXParameterType.Float` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 50 |
| `Type` | `FlowVFXParameterBinding` | `FlowVFXParameterType Type` | `YamaEngine/Particles/FlowVFXSystem.cs` | 61 |
| `Type` | `ParticleEvent` | `ParticleEventType Type` | `YamaEngine/Particles/ParticleModules.cs` | 779 |
| `Type` | `ParticleEventReal` | `RealParticleEventType Type` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 206 |
| `Type` | `ScriptParameter` | `ScriptPinType Type` | `YamaEngine/Particles/FlowVFXScript.cs` | 524 |
| `Type` | `ScriptParameterReal` | `ScriptParamType Type` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 88 |
| `Type` | `ScriptPin` | `ScriptPinType Type` | `YamaEngine/Particles/FlowVFXScript.cs` | 71 |
| `UAV` | `DataChannelBuffer` | `readonly RHIDescriptorHandle UAV` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 170 |
| `UAV` | `DataChannelWriter` | `RHIDescriptorHandle UAV` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 291 |
| `UV` | `ParticleRenderVertex` | `Vector2 UV` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 813 |
| `UVEnd` | `BeamSegment` | `float UVEnd` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 330 |
| `UVStart` | `BeamSegment` | `float UVStart` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 328 |
| `UVs` | `DIDataInterfaceTriangleLookup` | `Vector2[] UVs = Array.Empty<Vector2>()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 579 |
| `Unbind` | `FlowVFXCurveDataInterface` | `override void Unbind()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 210 |
| `Unbind` | `FlowVFXDataInterface` | `virtual void Unbind()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 180 |
| `Unbind` | `FlowVFXNoiseDataInterface` | `override void Unbind()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 245 |
| `UniformScaleMax` | `InitializeSizeModule` | `float UniformScaleMax = 0f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 173 |
| `UniformScaleMin` | `InitializeSizeModule` | `float UniformScaleMin = 0f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 172 |
| `Unsubscribe` | `FlowVFXEventDispatcher` | `void Unsubscribe(ParticleEventType type, FlowVFXEventRecordHandler handler)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 746 |
| `Update` | `BeamEmitter` | `void Update(float dt)` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 408 |
| `Update` | `BeamSystem` | `void Update(float dt)` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 825 |
| `Update` | `BeamTrail` | `void Update(float dt)` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 210 |
| `Update` | `DataChannelPumpSystem` | `void Update(float dt, EntityComponentSystem ecs)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 747 |
| `Update` | `EcsParticleBridge` | `void Update(float deltaTime, Vector3 cameraPosition)` | `YamaEngine/Particles/EcsParticleBridge.cs` | 43 |
| `Update` | `FlowVFXEmitterLifecycle` | `int Update(float dt, float rateOverTime)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1167 |
| `Update` | `GPUParticleComputePipeline` | `void Update(float dt, Vector3 cameraPos, Matrix4x4 viewProj, GPUEmitterParams emitterParams)` | `YamaEngine/Particles/GPUParticleCompute.cs` | 1780 |
| `Update` | `GPUParticleSystem` | `void Update(float dt, Vector3 cameraPos, Matrix4x4 view, Matrix4x4 proj)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 1025 |
| `Update` | `ParticleEffect` | `void Update(float dt, Vector3 cameraPos)` | `YamaEngine/Particles/ParticleSystem.cs` | 447 |
| `Update` | `ParticleModulePipeline` | `void Update(float dt, Vector3 cameraPos, Vector3 emitterPos, Matrix4x4 view, Matrix4x4 proj)` | `YamaEngine/Particles/ParticleModules.cs` | 1000 |
| `Update` | `ParticleSystemCore` | `void Update(float dt, Vector3 cameraPos)` | `YamaEngine/Particles/ParticleSystem.cs` | 329 |
| `UpdateModules` | `FlowVFXParticleSimulationReal` | `List<FlowVFXModuleReal> UpdateModules` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 250 |
| `Upload` | `ScriptParameterBinding` | `void Upload()` | `YamaEngine/Particles/FlowVFXScript.cs` | 639 |
| `UploadDirty` | `FlowVFXParameterStore` | `void UploadDirty(RHICommandList cmd)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 304 |
| `UploadToGPU` | `ColorCurve` | `RHIBuffer UploadToGPU(RHIDevice device, string name)` | `YamaEngine/Particles/ParticleModules.cs` | 210 |
| `UploadToGPU` | `ParticleCurve` | `RHIBuffer UploadToGPU(RHIDevice device, string name)` | `YamaEngine/Particles/ParticleModules.cs` | 179 |
| `UseBufferA` | `GPUParticlePool` | `bool UseBufferA` | `YamaEngine/Particles/GPUParticleCompute.cs` | 261 |
| `UseGPU` | `FlowVFXAttributeInterface` | `bool UseGPU` | `YamaEngine/Particles/FlowVFXSystem.cs` | 446 |
| `UseLocalSpace` | `ForceModuleV2` | `bool UseLocalSpace` | `YamaEngine/Particles/ParticleModules.cs` | 559 |
| `UseMass` | `AttractionForceModule` | `bool UseMass = true; // true: a=F/m` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 322 |
| `UseMass` | `RepulsionForceModule` | `bool UseMass = true` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 353 |
| `UseUnscaledTime` | `ParticleSystemCore` | `bool UseUnscaledTime` | `YamaEngine/Particles/ParticleSystem.cs` | 240 |
| `UserData` | `FlowVFXEventRecord` | `uint UserData` | `YamaEngine/Particles/FlowVFXSystem.cs` | 699 |
| `UserData` | `ParticleEvent` | `uint UserData` | `YamaEngine/Particles/ParticleModules.cs` | 786 |
| `Value` | `CurveKey` | `float Value` | `YamaEngine/Particles/ParticleModules.cs` | 51 |
| `Value` | `DICurveKey` | `float Value` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 53 |
| `Value` | `FloatConstantNode` | `float Value = 1f` | `YamaEngine/Particles/FlowVFXScript.cs` | 367 |
| `Value` | `InitializeColorModule` | `float Value = 1f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 129 |
| `Value` | `Vector3ConstantNode` | `Vector3 Value = Vector3.One` | `YamaEngine/Particles/FlowVFXScript.cs` | 380 |
| `Value0` | `DataChannelElement` | `Vector4 Value0` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 67 |
| `Value1` | `DataChannelElement` | `Vector4 Value1` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 69 |
| `Value2` | `DataChannelElement` | `Vector4 Value2` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 71 |
| `Value3` | `DataChannelElement` | `Vector4 Value3` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 73 |
| `Value4` | `DataChannelElement` | `Vector4 Value4` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 75 |
| `Value5` | `DataChannelElement` | `Vector4 Value5` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 77 |
| `Values` | `ScriptParameterBinding` | `Vector4[] Values` | `YamaEngine/Particles/FlowVFXScript.cs` | 593 |
| `Vec3Value` | `ScriptParameterReal` | `Vector3 Vec3Value` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 90 |
| `Vec4Value` | `ScriptParameterReal` | `Vector4 Vec4Value` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 91 |
| `Vector2Value` | `FlowVFXParameter` | `Vector2 Vector2Value` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 52 |
| `Vector3ConstantNode` | `Vector3ConstantNode` | `Vector3ConstantNode(uint id) : base(id, "Vector3Const", ScriptNodeCategory.Constant)` | `YamaEngine/Particles/FlowVFXScript.cs` | 381 |
| `Vector3Value` | `FlowVFXParameter` | `Vector3 Vector3Value` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 53 |
| `Vector4ConstantNode` | `Vector4ConstantNode` | `Vector4ConstantNode(uint id) : base(id, "Vector4Const", ScriptNodeCategory.Constant)` | `YamaEngine/Particles/FlowVFXScript.cs` | 394 |
| `Velocities` | `FlowVFXSimulationContext` | `Span<Vector3> Velocities` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 778 |
| `Velocities` | `ParticleSOA` | `Vector3[] Velocities` | `YamaEngine/Particles/ParticleModules.cs` | 266 |
| `Velocity` | `FlowVFXEventRecord` | `Vector3 Velocity` | `YamaEngine/Particles/FlowVFXSystem.cs` | 691 |
| `Velocity` | `FlowVFXParticleDataReal` | `Vector3[] Velocity` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 33 |
| `Velocity` | `Particle` | `Vector3 Velocity` | `YamaEngine/Particles/ParticleSystem.cs` | 59 |
| `Velocity` | `ParticleEvent` | `Vector3 Velocity` | `YamaEngine/Particles/ParticleModules.cs` | 782 |
| `Velocity` | `ParticleEventReal` | `Vector3 Velocity` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 209 |
| `Velocity` | `ParticleSOA` | `Vector3[] Velocity` | `YamaEngine/Particles/ParticleModules.cs` | 250 |
| `VelocityConstrainModule` | `VelocityConstrainModule` | `VelocityConstrainModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 542 |
| `VelocityDir` | `GPUEmitterDesc` | `Vector3 VelocityDir = Vector3.UnitY` | `YamaEngine/Particles/GPUParticleSystem.cs` | 257 |
| `VelocityX` | `DIDataInterfaceGrid2D` | `float[] VelocityX` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 669 |
| `VelocityY` | `DIDataInterfaceGrid2D` | `float[] VelocityY` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 670 |
| `VertexBuffer` | `FlowVFXMeshDataInterface` | `RHIBuffer? VertexBuffer` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 258 |
| `VertexCount` | `FlowVFXMeshDataInterface` | `int VertexCount` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 260 |
| `Vertices` | `DIDataInterfaceTriangleLookup` | `Vector3[] Vertices = Array.Empty<Vector3>()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 577 |
| `Vertices` | `MeshShape` | `Vector3[] Vertices = Array.Empty<Vector3>()` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 382 |
| `ViewMatrix` | `ModuleContext` | `Matrix4x4 ViewMatrix` | `YamaEngine/Particles/ParticleModules.cs` | 382 |
| `VisibleCount` | `ParticlePoolCounters` | `uint VisibleCount` | `YamaEngine/Particles/GPUParticleCompute.cs` | 219 |
| `VisibleCountBuffer` | `ParticleFrustumCuller` | `RHIBuffer? VisibleCountBuffer` | `YamaEngine/Particles/GPUParticleCompute.cs` | 614 |
| `VisibleListBuffer` | `ParticleFrustumCuller` | `RHIBuffer? VisibleListBuffer` | `YamaEngine/Particles/GPUParticleCompute.cs` | 612 |
| `VortexModule` | `VortexModule` | `VortexModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 383 |
| `VoxelSize` | `DIDataInterfaceSparseGrid` | `float VoxelSize = 0.5f` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 776 |
| `Width` | `BeamParam` | `float Width = 0.05f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 119 |
| `Width` | `BeamRendererModule` | `float Width = 0.1f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 980 |
| `Width` | `BeamTrailPoint` | `float Width` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 241 |
| `Width` | `LightningParams` | `float Width = 0.03f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 269 |
| `Width` | `RibbonRendererModule` | `float Width = 0.2f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 900 |
| `WidthDecay` | `BeamBranch` | `float WidthDecay = 0.6f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 168 |
| `WidthDecayRate` | `BeamTrail` | `float WidthDecayRate = 1.5f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 191 |
| `WidthTaper` | `BeamParam` | `float WidthTaper = 0.5f` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 121 |
| `WindForceModule` | `WindForceModule` | `WindForceModule()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 300 |
| `WindStrength` | `WindForceModule` | `float WindStrength = 2f` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 299 |
| `WorldSpace` | `DIDataInterfaceVectorField` | `bool WorldSpace = true` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 488 |
| `WorldToGrid` | `DIDataInterfaceGrid2D` | `(int gx, int gy) WorldToGrid(Vector2 world)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 689 |
| `WorldToVoxel` | `DIDataInterfaceSparseGrid` | `(int x, int y, int z) WorldToVoxel(Vector3 world)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 784 |
| `WorleyNoise3D` | `WorleyNoise3D` | `WorleyNoise3D(int seed)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 428 |
| `Write` | `DataChannelWriter` | `void Write(in DataChannelElement element)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 296 |
| `WriteBuffer` | `FlowVFXDataChannel` | `RHIBuffer WriteBuffer` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 385 |
| `WriteCount` | `FlowVFXDataChannel` | `int WriteCount` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 374 |
| `WriteFromParticles` | `ParticleDataChannelBridge` | `static void WriteFromParticles(this DataChannelWriter writer, ParticleSystemCore system,` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 548 |
| `WriteRange` | `DataChannelWriter` | `void WriteRange(ReadOnlySpan<DataChannelElement> elements)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 299 |
| `WriteUAV` | `FlowVFXDataChannel` | `RHIDescriptorHandle WriteUAV` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 379 |
| `WriterCount` | `FlowVFXDataChannel` | `int WriterCount` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 432 |
| `X` | `GPUParticle` | `Vector3 Aux;         // 辅助数据：X=尺寸宽,Y=尺寸高,Z=旋转角` | `YamaEngine/Particles/GPUParticleSystem.cs` | 220 |
| `XY` | `GPUEmitterParams` | `Vector2 SizeStart;          // 起始尺寸 XY` | `YamaEngine/Particles/GPUParticleSystem.cs` | 124 |
| `XY` | `GPUEmitterParams` | `Vector2 SizeEnd;            // 结束尺寸 XY` | `YamaEngine/Particles/GPUParticleSystem.cs` | 125 |
| `XYZ` | `DataChannelVectorExt` | `static Vector3 XYZ(this Vector4 v)` | `YamaEngine/Particles/FlowVFXDataChannel.cs` | 968 |
| `a` | `GravityModule` | `bool UseMass; // true: a = F/m, 此处 F=g*m ⇒ 与质量无关；保留开关用于教学` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 255 |
| `bit0` | `ParticleSOA` | `uint[] Flags;          // 位标志：bit0=alive bit1=collided bit2=child` | `YamaEngine/Particles/ParticleModules.cs` | 261 |
| `extents` | `GPUEmitterParams` | `Vector3 ShapeExtents;       // 形状尺寸（半径/半 extents）` | `YamaEngine/Particles/GPUParticleSystem.cs` | 114 |
| `extraFlags` | `ParticleSOA` | `RHIBuffer GetOrCreateGPUBuffer<T>(string name, RHIBufferFlags extraFlags = RHIBufferFlags.None) where T : struct` | `YamaEngine/Particles/ParticleModules.cs` | 332 |
| `new` | `BeamEmitter` | `BeamTarget Target = new()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 356 |
| `new` | `BeamEmitter` | `readonly BeamParam Param = new()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 359 |
| `new` | `BeamEmitter` | `readonly BeamBranch Branch = new()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 362 |
| `new` | `BeamEmitter` | `readonly BeamTrail Trail = new()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 365 |
| `new` | `BeamEmitter` | `readonly LightningParams Lightning = new()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 368 |
| `new` | `BeamEmitter` | `readonly ChainLightningParams ChainLightning = new()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 371 |
| `new` | `BeamEmitter` | `readonly List<BeamSegment> Segments = new()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 374 |
| `new` | `BeamParam` | `Vector4 Color = new(0.6f, 0.8f, 1f, 1f)` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 123 |
| `new` | `BeamRendererModule` | `Vector3 BeamEnd = new(0, 5, 0)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 978 |
| `new` | `BeamRendererModule` | `ParticleRenderBatch Batch = new()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 986 |
| `new` | `BeamSystem` | `readonly List<BeamEmitter> Emitters = new()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 812 |
| `new` | `BeamTarget` | `Vector3 FixedPosition = new(0, 5, 0)` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 91 |
| `new` | `BeamTrail` | `readonly List<BeamTrailPoint> Points = new()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 185 |
| `new` | `ChainLightningParams` | `readonly List<Vector3> Targets = new()` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 284 |
| `new` | `ChainLightningParams` | `Vector4 LinkColor = new(0.5f, 0.6f, 1f, 0.8f)` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 294 |
| `new` | `CollisionBoxModule` | `Vector3 BoxMin = new(-5, -5, -5)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 699 |
| `new` | `CollisionBoxModule` | `Vector3 BoxMax = new(5, 5, 5)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 700 |
| `new` | `CollisionModuleV2` | `List<GPUColliderData> Colliders = new()` | `YamaEngine/Particles/ParticleModules.cs` | 709 |
| `new` | `CollisionPlaneModule` | `Vector3 PlaneNormal = new(0, 1, 0)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 668 |
| `new` | `ColorCurve` | `ParticleCurve R = new(1f)` | `YamaEngine/Particles/ParticleModules.cs` | 201 |
| `new` | `ColorCurve` | `ParticleCurve G = new(1f)` | `YamaEngine/Particles/ParticleModules.cs` | 202 |
| `new` | `ColorCurve` | `ParticleCurve B = new(1f)` | `YamaEngine/Particles/ParticleModules.cs` | 203 |
| `new` | `ColorCurve` | `ParticleCurve A = new(1f)` | `YamaEngine/Particles/ParticleModules.cs` | 204 |
| `new` | `ColorModule` | `Vector4 StartColor = new(1, 1, 1, 1)` | `YamaEngine/Particles/ParticleSystem.cs` | 210 |
| `new` | `ColorModuleV2` | `ColorCurve ColorOverLifetime = new()` | `YamaEngine/Particles/ParticleModules.cs` | 627 |
| `new` | `ColorModuleV2` | `Vector4 StartColor = new(1, 1, 1, 1)` | `YamaEngine/Particles/ParticleModules.cs` | 628 |
| `new` | `ColorModuleV2` | `Vector4 EndColor = new(1, 1, 1, 0)` | `YamaEngine/Particles/ParticleModules.cs` | 629 |
| `new` | `ColorUpdateModule` | `Vector4 StartColor = new(1, 1, 1, 1)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 582 |
| `new` | `ColorUpdateModule` | `Vector4 EndColor = new(1, 1, 1, 0)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 583 |
| `new` | `DIDataInterfaceCurve` | `List<DICurveKey> Keys = new()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 67 |
| `new` | `DIDataInterfaceGradient` | `List<DIGradientStop> Stops = new()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 150 |
| `new` | `DIDataInterfaceGrid2D` | `Vector2 BoundsMin = new(-10, -10)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 666 |
| `new` | `DIDataInterfaceGrid2D` | `Vector2 BoundsMax = new(10, 10)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 667 |
| `new` | `DIDataInterfaceRamp` | `List<(float In, float Output)> Points = new()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 205 |
| `new` | `DIDataInterfaceSparseGrid` | `Dictionary<long, VoxelData> Voxels = new()` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 777 |
| `new` | `DIDataInterfaceVectorField` | `Vector3 BoundsMin = new(-5, -5, -5)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 486 |
| `new` | `DIDataInterfaceVectorField` | `Vector3 BoundsMax = new(5, 5, 5)` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 487 |
| `new` | `EmissionModule` | `List<ParticleBurst> Bursts = new()` | `YamaEngine/Particles/ParticleSystem.cs` | 78 |
| `new` | `EmitterInstanceState` | `readonly ParticleEventQueue EventQueue = new()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 1293 |
| `new` | `EmitterModuleV2` | `ParticleCurve Rate = new(500f);          // 每秒发射数曲线` | `YamaEngine/Particles/ParticleModules.cs` | 425 |
| `new` | `EmitterModuleV2` | `ParticleCurve Speed = new(2f, 5f);        // 初速度（双值随机）` | `YamaEngine/Particles/ParticleModules.cs` | 432 |
| `new` | `EmitterRuntimeState` | `readonly FlowVFXEmitterLifecycle Lifecycle = new()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1625 |
| `new` | `EmitterRuntimeState` | `readonly FlowVFXAttributeInterface AttributeInterface = new()` | `YamaEngine/Particles/FlowVFXSystem.cs` | 1629 |
| `new` | `FlowVFXCurveDataInterface` | `ParticleCurve Curve = new(1f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 188 |
| `new` | `FlowVFXEmitModule` | `ParticleCurve SpawnRate = new(100f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 385 |
| `new` | `FlowVFXEmitModule` | `ParticleCurve Lifetime = new(3f, 6f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 391 |
| `new` | `FlowVFXEmitModule` | `ParticleCurve InitialSpeed = new(2f, 5f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 393 |
| `new` | `FlowVFXEmitModule` | `ParticleCurve InitialSize = new(0.1f, 0.2f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 397 |
| `new` | `FlowVFXEmitModule` | `Vector4 InitialColor = new(1, 1, 1, 1)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 399 |
| `new` | `FlowVFXEmitter` | `readonly List<FlowVFXModule> Modules = new()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 838 |
| `new` | `FlowVFXEmitter` | `readonly Dictionary<string, FlowVFXParameter> Parameters = new()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 839 |
| `new` | `FlowVFXEmitter` | `readonly Dictionary<string, FlowVFXDataInterface> DataInterfaces = new()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 842 |
| `new` | `FlowVFXEmitter` | `T GetOrCreateModule<T>() where T : FlowVFXModule, new()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 858 |
| `new` | `FlowVFXEmitterReal` | `List<SpawnBurst> Bursts = new()` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 675 |
| `new` | `FlowVFXForceModule` | `readonly List<FlowVFXForceField> Forces = new()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 652 |
| `new` | `FlowVFXModule` | `readonly Dictionary<string, FlowVFXParameter> Inputs = new()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 331 |
| `new` | `FlowVFXModule` | `readonly Dictionary<string, FlowVFXParameter> Outputs = new()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 333 |
| `new` | `FlowVFXModule` | `readonly Dictionary<string, float> OldValues = new()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 335 |
| `new` | `FlowVFXModule` | `readonly List<FlowVFXDataInterface> DataInterfaces = new()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 337 |
| `new` | `FlowVFXParameter` | `Vector4 ColorValue = new(1, 1, 1, 1)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 54 |
| `new` | `FlowVFXParticleDataReal` | `readonly List<int> ActiveIndices = new()` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 47 |
| `new` | `FlowVFXRenderModule` | `Vector4 TintColor = new(1, 1, 1, 1)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 532 |
| `new` | `FlowVFXScriptReal` | `List<FlowVFXModuleReal> Modules = new()` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 114 |
| `new` | `FlowVFXScriptReal` | `List<ScriptParameterReal> Parameters = new()` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 117 |
| `new` | `FlowVFXScriptReal` | `List<ScriptParameterBinding> Bindings = new()` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 120 |
| `new` | `FlowVFXScriptReal` | `List<float> ConstPoolF = new()` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 123 |
| `new` | `FlowVFXScriptReal` | `List<Vector3> ConstPoolV3 = new()` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 124 |
| `new` | `FlowVFXScriptReal` | `List<Vector4> ConstPoolV4 = new()` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 125 |
| `new` | `FlowVFXScriptReal` | `List<FlowVFXDataInterfaceReal> DataInterfaces = new()` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 128 |
| `new` | `FlowVFXScriptReal` | `List<ScriptInstruction> Bytecode = new()` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 131 |
| `new` | `FlowVFXScriptVM` | `readonly Stack<Vector4> ParamStack = new()` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 208 |
| `new` | `FlowVFXSubEmitterConfig` | `ParticleCurve Speed = new(1f, 3f)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 898 |
| `new` | `FlowVFXSubEmitterConfig` | `ParticleCurve Lifetime = new(1f, 2f)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 899 |
| `new` | `FlowVFXSubEmitterConfig` | `ParticleCurve Size = new(0.05f, 0.1f)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 900 |
| `new` | `FlowVFXSubEmitterConfig` | `Vector4 Color = new(1, 1, 1, 1)` | `YamaEngine/Particles/FlowVFXSystem.cs` | 901 |
| `new` | `FlowVFXSystem` | `readonly List<FlowVFXEmitter> Emitters = new()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 912 |
| `new` | `FlowVFXSystem` | `readonly Dictionary<string, string> Dependencies = new()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 915 |
| `new` | `FlowVFXSystem` | `readonly Dictionary<string, FlowVFXParameter> SystemParameters = new()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 918 |
| `new` | `FlowVFXUpdateModule` | `ParticleCurve VelocityX = new(0f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 458 |
| `new` | `FlowVFXUpdateModule` | `ParticleCurve VelocityY = new(0f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 459 |
| `new` | `FlowVFXUpdateModule` | `ParticleCurve VelocityZ = new(0f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 460 |
| `new` | `FlowVFXUpdateModule` | `ColorCurve ColorOverLife = new()` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 462 |
| `new` | `FlowVFXUpdateModule` | `ParticleCurve SizeXOverLife = new(1f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 464 |
| `new` | `FlowVFXUpdateModule` | `ParticleCurve SizeYOverLife = new(1f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 465 |
| `new` | `FlowVFXUpdateModule` | `ParticleCurve OpacityOverLife = new(1f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 467 |
| `new` | `FlowVFXUpdateModule` | `ParticleCurve RotationOverLife = new(0f)` | `YamaEngine/Particles/FlowVFXParticleSystem.cs` | 469 |
| `new` | `ForceModule` | `MinMaxCurve X = new(0)` | `YamaEngine/Particles/ParticleSystem.cs` | 176 |
| `new` | `ForceModule` | `MinMaxCurve Y = new(-9.81f)` | `YamaEngine/Particles/ParticleSystem.cs` | 177 |
| `new` | `ForceModule` | `MinMaxCurve Z = new(0)` | `YamaEngine/Particles/ParticleSystem.cs` | 178 |
| `new` | `ForceModuleV2` | `ParticleCurve ForceX = new(0f)` | `YamaEngine/Particles/ParticleModules.cs` | 556 |
| `new` | `ForceModuleV2` | `ParticleCurve ForceY = new(-9.81f)` | `YamaEngine/Particles/ParticleModules.cs` | 557 |
| `new` | `ForceModuleV2` | `ParticleCurve ForceZ = new(0f)` | `YamaEngine/Particles/ParticleModules.cs` | 558 |
| `new` | `GPUComputeResourceSet` | `readonly Dictionary<uint, RHIBuffer> ConstantBuffers = new()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 86 |
| `new` | `GPUComputeResourceSet` | `readonly Dictionary<uint, RHIBuffer> UAVs = new()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 88 |
| `new` | `GPUComputeResourceSet` | `readonly Dictionary<uint, RHIBuffer> SRVs = new()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 90 |
| `new` | `GPUComputeResourceSet` | `readonly Dictionary<uint, RHIDescriptorHandle> SRVTables = new()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 92 |
| `new` | `GPUComputeResourceSet` | `readonly Dictionary<uint, uint[]> RootConstants = new()` | `YamaEngine/Particles/GPUParticleCompute.cs` | 94 |
| `new` | `GPUEmitterDesc` | `Vector4 ColorStart = new(1, 1, 1, 1)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 260 |
| `new` | `GPUEmitterDesc` | `Vector4 ColorEnd = new(1, 1, 1, 0)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 261 |
| `new` | `GPUEmitterDesc` | `Vector2 SizeStart = new(0.2f, 0.2f)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 262 |
| `new` | `GPUEmitterDesc` | `Vector2 SizeEnd = new(0.05f, 0.05f)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 263 |
| `new` | `GPUEmitterDesc` | `Vector3 Gravity = new(0, -9.81f, 0)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 266 |
| `new` | `GravityModule` | `Vector3 Direction = new(0, -1, 0)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 253 |
| `new` | `InitializeColorModule` | `Vector4 ColorMin = new(1, 1, 1, 1)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 125 |
| `new` | `InitializeColorModule` | `Vector4 ColorMax = new(1, 1, 1, 1)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 126 |
| `new` | `InitializeSizeModule` | `Vector2 SizeMin = new(0.1f, 0.1f)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 170 |
| `new` | `InitializeSizeModule` | `Vector2 SizeMax = new(0.3f, 0.3f)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 171 |
| `new` | `LifetimeModule` | `MinMaxCurve Lifetime = new(5f)` | `YamaEngine/Particles/ParticleSystem.cs` | 216 |
| `new` | `LifetimeModuleV2` | `ParticleCurve Lifetime = new(5f)` | `YamaEngine/Particles/ParticleModules.cs` | 526 |
| `new` | `LifetimeModuleV2` | `ParticleCurve LifetimeMax = new(8f)` | `YamaEngine/Particles/ParticleModules.cs` | 527 |
| `new` | `LightningParams` | `Vector4 Color = new(0.7f, 0.8f, 1f, 1f)` | `YamaEngine/Particles/ParticleBeamSystem.cs` | 267 |
| `new` | `MeshRendererModule` | `List<ParticleRenderVertex> InstanceVertices = new()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 953 |
| `new` | `MeshRendererModule` | `List<Matrix4x4> InstanceTransforms = new()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 954 |
| `new` | `OrbitModule` | `Vector3 Axis = new(0, 1, 0)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 506 |
| `new` | `ParticleCurve` | `List<CurveKey> Keys = new()` | `YamaEngine/Particles/ParticleModules.cs` | 76 |
| `new` | `ParticleCurve` | `List<CurveKey> KeysMax = new()` | `YamaEngine/Particles/ParticleModules.cs` | 78 |
| `new` | `ParticleEffect` | `readonly List<ParticleSystemCore> Systems = new()` | `YamaEngine/Particles/ParticleSystem.cs` | 428 |
| `new` | `ParticleModulePipeline` | `T GetOrAdd<T>() where T : ParticleModuleBase, new()` | `YamaEngine/Particles/ParticleModules.cs` | 983 |
| `new` | `ParticleRenderBatch` | `List<ParticleRenderVertex> Vertices = new()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 822 |
| `new` | `ParticleRenderBatch` | `List<int> Indices = new()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 823 |
| `new` | `ParticleScriptGraph` | `readonly List<ScriptNode> Nodes = new()` | `YamaEngine/Particles/FlowVFXScript.cs` | 676 |
| `new` | `ParticleSystemCore` | `readonly EmissionModule Emission = new()` | `YamaEngine/Particles/ParticleSystem.cs` | 243 |
| `new` | `ParticleSystemCore` | `readonly ShapeModule Shape = new()` | `YamaEngine/Particles/ParticleSystem.cs` | 244 |
| `new` | `ParticleSystemCore` | `readonly VelocityModule VelocityOverLifetime = new()` | `YamaEngine/Particles/ParticleSystem.cs` | 245 |
| `new` | `ParticleSystemCore` | `readonly ForceModule ForceModule = new()` | `YamaEngine/Particles/ParticleSystem.cs` | 246 |
| `new` | `ParticleSystemCore` | `readonly SizeModule SizeModule = new()` | `YamaEngine/Particles/ParticleSystem.cs` | 247 |
| `new` | `ParticleSystemCore` | `readonly ColorModule ColorModule = new()` | `YamaEngine/Particles/ParticleSystem.cs` | 248 |
| `new` | `ParticleSystemCore` | `readonly RotationModule RotationModule = new()` | `YamaEngine/Particles/ParticleSystem.cs` | 249 |
| `new` | `ParticleSystemCore` | `readonly LifetimeModule LifetimeModule = new()` | `YamaEngine/Particles/ParticleSystem.cs` | 250 |
| `new` | `ParticleSystemCore` | `readonly CollisionModule Collision = new()` | `YamaEngine/Particles/ParticleSystem.cs` | 251 |
| `new` | `ParticleSystemCore` | `readonly RendererModule Renderer = new()` | `YamaEngine/Particles/ParticleSystem.cs` | 252 |
| `new` | `RendererModule` | `Vector4 TintColor = new(1, 1, 1, 1)` | `YamaEngine/Particles/ParticleSystem.cs` | 223 |
| `new` | `RibbonRendererModule` | `ParticleRenderBatch Batch = new()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 904 |
| `new` | `RotationModule` | `MinMaxCurve AngularVelocity = new(0f)` | `YamaEngine/Particles/ParticleSystem.cs` | 195 |
| `new` | `RotationModuleV2` | `ParticleCurve AngularVelocity = new(0f)` | `YamaEngine/Particles/ParticleModules.cs` | 683 |
| `new` | `ScriptCompileContext` | `readonly List<ScriptParameter> Parameters = new()` | `YamaEngine/Particles/FlowVFXScript.cs` | 538 |
| `new` | `ScriptNode` | `readonly List<ScriptPin> Inputs = new()` | `YamaEngine/Particles/FlowVFXScript.cs` | 114 |
| `new` | `ScriptNode` | `readonly List<ScriptPin> Outputs = new()` | `YamaEngine/Particles/FlowVFXScript.cs` | 115 |
| `new` | `ScriptPin` | `readonly List<ScriptPin> ConnectedTo = new()` | `YamaEngine/Particles/FlowVFXScript.cs` | 77 |
| `new` | `SizeModule` | `MinMaxCurve SizeX = new(1f)` | `YamaEngine/Particles/ParticleSystem.cs` | 202 |
| `new` | `SizeModule` | `MinMaxCurve SizeY = new(1f)` | `YamaEngine/Particles/ParticleSystem.cs` | 203 |
| `new` | `SizeModuleV2` | `ParticleCurve SizeX = new(0.2f)` | `YamaEngine/Particles/ParticleModules.cs` | 659 |
| `new` | `SizeModuleV2` | `ParticleCurve SizeY = new(0.2f)` | `YamaEngine/Particles/ParticleModules.cs` | 660 |
| `new` | `SizeUpdateModule` | `Vector2 StartSize = new(0.2f, 0.2f)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 610 |
| `new` | `SizeUpdateModule` | `Vector2 EndSize = new(0.05f, 0.05f)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 611 |
| `new` | `SpawnAccumulator` | `List<SpawnBurstEntry> Bursts = new()` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 119 |
| `new` | `SpriteRendererModule` | `Vector3 CameraPosition = new(0, 0, -10)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 840 |
| `new` | `SpriteRendererModule` | `Vector3 CameraUp = new(0, 1, 0)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 841 |
| `new` | `SpriteRendererModule` | `ParticleRenderBatch Batch = new()` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 846 |
| `new` | `SubEmitterDesc` | `ParticleCurve Speed = new(1f, 3f)` | `YamaEngine/Particles/ParticleModules.cs` | 887 |
| `new` | `SubEmitterDesc` | `ParticleCurve Lifetime = new(1f, 2f)` | `YamaEngine/Particles/ParticleModules.cs` | 888 |
| `new` | `SubEmitterDesc` | `Vector4 Color = new(1, 1, 1, 1)` | `YamaEngine/Particles/ParticleModules.cs` | 889 |
| `new` | `SubEmitterModule` | `readonly List<SubEmitterDesc> SubEmitters = new()` | `YamaEngine/Particles/ParticleModules.cs` | 899 |
| `new` | `Vector4ConstantNode` | `Vector4 Value = new(1, 1, 1, 1)` | `YamaEngine/Particles/FlowVFXScript.cs` | 393 |
| `new` | `VelocityModule` | `MinMaxCurve Y = new(0f)` | `YamaEngine/Particles/ParticleSystem.cs` | 188 |
| `new` | `VelocityModuleV2` | `ParticleCurve VelX = new(0f)` | `YamaEngine/Particles/ParticleModules.cs` | 597 |
| `new` | `VelocityModuleV2` | `ParticleCurve VelY = new(0f)` | `YamaEngine/Particles/ParticleModules.cs` | 598 |
| `new` | `VelocityModuleV2` | `ParticleCurve VelZ = new(0f)` | `YamaEngine/Particles/ParticleModules.cs` | 599 |
| `new` | `VortexModule` | `Vector3 AxisDirection = new(0, 1, 0)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 379 |
| `new` | `WindForceModule` | `Vector3 WindDirection = new(1, 0, 0)` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 298 |
| `true` | `ConeShape` | `bool FromBase; // true=从底面圆盘发射, false=从锥体内发射` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 327 |
| `true` | `VelocityModuleV2` | `bool Additive; // true=叠加到现有速度，false=直接设置` | `YamaEngine/Particles/ParticleModules.cs` | 601 |
| `三维纹理数据` | `DIDataInterfaceVectorField` | `Vector3[] Data;        // 三维纹理数据` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 484 |
| `世界位置` | `GPUParticle` | `Vector3 Position;    // 世界位置` | `YamaEngine/Particles/GPUParticleSystem.cs` | 215 |
| `全局最大粒子数` | `GPUSimParams` | `uint MaxParticles;             // 全局最大粒子数` | `YamaEngine/Particles/GPUParticleSystem.cs` | 159 |
| `初始生命` | `FlowVFXParticleDataReal` | `float[] MaxLife;        // 初始生命` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 37 |
| `初始速度上限` | `GPUEmitterParams` | `Vector3 InitialVelocityMax; // 初始速度上限` | `YamaEngine/Particles/GPUParticleSystem.cs` | 118 |
| `初始速度下限` | `GPUEmitterParams` | `Vector3 InitialVelocityMin; // 初始速度下限` | `YamaEngine/Particles/GPUParticleSystem.cs` | 116 |
| `初速度大小上限` | `GPUEmitterParams` | `float SpeedMax;             // 初速度大小上限` | `YamaEngine/Particles/GPUParticleSystem.cs` | 119 |
| `初速度大小下限` | `GPUEmitterParams` | `float SpeedMin;             // 初速度大小下限` | `YamaEngine/Particles/GPUParticleSystem.cs` | 117 |
| `剩余生命` | `FlowVFXParticleDataReal` | `float[] Life;           // 剩余生命` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 36 |
| `力场中心位置` | `GPUForceFieldData` | `Vector3 Position;       // 力场中心位置` | `YamaEngine/Particles/GPUParticleSystem.cs` | 175 |
| `力强度` | `GPUForceFieldData` | `float Strength;         // 力强度` | `YamaEngine/Particles/GPUParticleSystem.cs` | 176 |
| `单次脉冲数量` | `GPUEmitterParams` | `float BurstCount;           // 单次脉冲数量` | `YamaEngine/Particles/GPUParticleSystem.cs` | 111 |
| `占据粒子数` | `VoxelData` | `int Count;      // 占据粒子数` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 851 |
| `参数索引` | `ScriptInstruction` | `short A;  // 目标寄存器 / 参数索引` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 66 |
| `发射器世界位置` | `GPUEmitterParams` | `Vector3 EmitterPosition;   // 发射器世界位置` | `YamaEngine/Particles/GPUParticleSystem.cs` | 108 |
| `发射器缩放` | `GPUEmitterParams` | `Vector3 EmitterScale;       // 发射器缩放` | `YamaEngine/Particles/GPUParticleSystem.cs` | 112 |
| `发射形状枚举值` | `GPUEmitterParams` | `uint EmitShape;             // 发射形状枚举值` | `YamaEngine/Particles/GPUParticleSystem.cs` | 131 |
| `含透明度` | `GPUParticle` | `Vector4 Color;       // 颜色 RGBA（含透明度）` | `YamaEngine/Particles/GPUParticleSystem.cs` | 219 |
| `噪声频率` | `GPUForceFieldData` | `float Tightness;        // 涡旋紧度 / 噪声频率` | `YamaEngine/Particles/GPUParticleSystem.cs` | 181 |
| `回读填充` | `GPUSimParams` | `uint AliveCount;               // 当前存活数（GPU 回读填充）` | `YamaEngine/Particles/GPUParticleSystem.cs` | 160 |
| `在常量缓冲中的字节偏移` | `ScriptParameter` | `int ByteOffset;   // 在常量缓冲中的字节偏移` | `YamaEngine/Particles/FlowVFXScript.cs` | 527 |
| `宽高` | `FlowVFXParticleDataReal` | `Vector2[] Size;         // 宽高` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 35 |
| `对齐填充` | `GPUEmitterParams` | `uint Pad0;                  // 对齐填充` | `YamaEngine/Particles/GPUParticleSystem.cs` | 137 |
| `已移动距离` | `SpawnAccumulator` | `float DistanceTraveled; // 已移动距离` | `YamaEngine/Particles/FlowVFXSimulationReal.cs` | 123 |
| `帧步长` | `GPUSimParams` | `float DeltaTime;               // 帧步长` | `YamaEngine/Particles/GPUParticleSystem.cs` | 150 |
| `平面法线` | `GPUColliderData` | `Vector3 Extents;    // 盒 extents / 平面法线` | `YamaEngine/Particles/GPUParticleSystem.cs` | 193 |
| `引擎累计时间` | `GPUSimParams` | `float ElapsedTime;             // 引擎累计时间` | `YamaEngine/Particles/GPUParticleSystem.cs` | 152 |
| `弧度` | `FlowVFXParticleDataReal` | `float[] Rotation;       // 旋转角（弧度）` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 38 |
| `弧度` | `GPUEmitterParams` | `Vector3 EmitterRotation;    // 发射器欧拉旋转（弧度）` | `YamaEngine/Particles/GPUParticleSystem.cs` | 110 |
| `弹性系数` | `GPUColliderData` | `float Bounce;       // 弹性系数 (0=完全不弹,1=完全弹)` | `YamaEngine/Particles/GPUParticleSystem.cs` | 194 |
| `强度` | `GPUEmitterParams` | `float CurlNoiseStrength;    // Curl Noise 强度` | `YamaEngine/Particles/GPUParticleSystem.cs` | 127 |
| `影响半径` | `GPUForceFieldData` | `float Radius;           // 影响半径` | `YamaEngine/Particles/GPUParticleSystem.cs` | 178 |
| `投影矩阵` | `GPUSimParams` | `Matrix4x4 ProjMatrix;          // 投影矩阵` | `YamaEngine/Particles/GPUParticleSystem.cs` | 147 |
| `排序子趟数` | `GPUSimParams` | `uint SortSubPassCount;         // Bitonic 排序子趟数` | `YamaEngine/Particles/GPUParticleSystem.cs` | 162 |
| `排序总趟数` | `GPUSimParams` | `uint SortPassCount;            // Bitonic 排序总趟数` | `YamaEngine/Particles/GPUParticleSystem.cs` | 161 |
| `排序模式枚举值` | `GPUEmitterParams` | `uint SortMode;              // 排序模式枚举值` | `YamaEngine/Particles/GPUParticleSystem.cs` | 132 |
| `排序用` | `GPUParticle` | `float CameraDist;    // 到相机距离平方（排序用）` | `YamaEngine/Particles/GPUParticleSystem.cs` | 221 |
| `摩擦系数` | `GPUColliderData` | `float Friction;     // 摩擦系数` | `YamaEngine/Particles/GPUParticleSystem.cs` | 196 |
| `数组中的索引` | `ScriptParameter` | `int BufferSlot;   // 在 gParameters[] 数组中的索引` | `YamaEngine/Particles/FlowVFXScript.cs` | 526 |
| `时间演化速度` | `GPUEmitterParams` | `float CurlNoiseSpeed;       // Curl Noise 时间演化速度` | `YamaEngine/Particles/GPUParticleSystem.cs` | 129 |
| `是否已触发` | `SpawnBurst` | `bool Fired;       // 是否已触发` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 580 |
| `曲线基准` | `ParticleSOA` | `Vector4[] BaseColor;   // 起始色（曲线基准）` | `YamaEngine/Particles/ParticleModules.cs` | 253 |
| `最大生命周期` | `GPUEmitterParams` | `float LifetimeMax;          // 最大生命周期` | `YamaEngine/Particles/GPUParticleSystem.cs` | 115 |
| `最小生命周期` | `GPUEmitterParams` | `float LifetimeMin;          // 最小生命周期` | `YamaEngine/Particles/GPUParticleSystem.cs` | 113 |
| `本帧步长` | `GPUEmitterParams` | `float DeltaTime;            // 本帧步长` | `YamaEngine/Particles/GPUParticleSystem.cs` | 135 |
| `枚举值` | `GPUColliderData` | `uint ColliderType;  // GPUCollisionType 枚举值` | `YamaEngine/Particles/GPUParticleSystem.cs` | 197 |
| `枚举值` | `GPUForceFieldData` | `uint FieldType;         // GPUForceFieldType 枚举值` | `YamaEngine/Particles/GPUParticleSystem.cs` | 179 |
| `槽位` | `ScriptInstruction` | `short B;  // 源寄存器 / 常量池索引 / DI 槽位` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 67 |
| `正` | `VortexModule` | `float RadialForce;         // 径向力（正=向外, 负=向内）` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 382 |
| `死亡时生成子粒子数` | `DeathEventModule` | `int SpawnCount;          // 死亡时生成子粒子数` | `YamaEngine/Particles/FlowVFXModulesReal.cs` | 1035 |
| `每秒发射速率` | `GPUEmitterParams` | `float EmitRate;             // 每秒发射速率` | `YamaEngine/Particles/GPUParticleSystem.cs` | 109 |
| `活动力场数量` | `GPUSimParams` | `uint NumForceFields;           // 活动力场数量` | `YamaEngine/Particles/GPUParticleSystem.cs` | 163 |
| `活动碰撞体数量` | `GPUSimParams` | `uint NumColliders;             // 活动碰撞体数量` | `YamaEngine/Particles/GPUParticleSystem.cs` | 164 |
| `涡旋轴` | `GPUColliderData` | `Vector3 Normal;     // 平面法线 / 涡旋轴` | `YamaEngine/Particles/GPUParticleSystem.cs` | 195 |
| `涡旋轴` | `GPUForceFieldData` | `Vector3 Direction;      // 力方向（重力/风/涡旋轴）` | `YamaEngine/Particles/GPUParticleSystem.cs` | 177 |
| `深度图尺寸` | `GPUSimParams` | `Vector2 DepthTextureSize;      // 深度图尺寸` | `YamaEngine/Particles/GPUParticleSystem.cs` | 155 |
| `深度图尺寸倒数` | `GPUSimParams` | `Vector2 InvDepthTextureSize;   // 深度图尺寸倒数` | `YamaEngine/Particles/GPUParticleSystem.cs` | 156 |
| `渲染类型枚举值` | `GPUEmitterParams` | `uint RenderType;            // 渲染类型枚举值` | `YamaEngine/Particles/GPUParticleSystem.cs` | 133 |
| `爆发数量` | `SpawnBurst` | `int Count;        // 爆发数量` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 579 |
| `用` | `GPUSimParams` | `Vector3 CameraRight;           // 相机右向（Billboard 用）` | `YamaEngine/Particles/GPUParticleSystem.cs` | 151 |
| `用` | `GPUSimParams` | `Vector3 CameraUp;              // 相机上向（Billboard 用）` | `YamaEngine/Particles/GPUParticleSystem.cs` | 153 |
| `用于深度反投影` | `GPUSimParams` | `Matrix4x4 InvViewProjMatrix;   // 反向视图投影（用于深度反投影）` | `YamaEngine/Particles/GPUParticleSystem.cs` | 148 |
| `用于确定性曲线采样` | `FlowVFXParticleDataReal` | `float[] RandomSeed;     // 每粒子随机种子（用于确定性曲线采样）` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 42 |
| `用于随机抖动` | `GPUSimParams` | `uint FrameIndex;               // 帧序号（用于随机抖动）` | `YamaEngine/Particles/GPUParticleSystem.cs` | 154 |
| `相对发射器启动` | `SpawnBurst` | `float Time;       // 触发时间（秒，相对发射器启动）` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 578 |
| `相机世界位置` | `GPUSimParams` | `Vector3 CameraPosition;        // 相机世界位置` | `YamaEngine/Particles/GPUParticleSystem.cs` | 149 |
| `碰撞体位置` | `GPUColliderData` | `Vector3 Position;   // 碰撞体位置` | `YamaEngine/Particles/GPUParticleSystem.cs` | 191 |
| `秒` | `GPUParticle` | `float Age;           // 当前年龄（秒）` | `YamaEngine/Particles/GPUParticleSystem.cs` | 216 |
| `秒` | `GPUParticle` | `float Lifetime;      // 总生命周期（秒）` | `YamaEngine/Particles/GPUParticleSystem.cs` | 218 |
| `等` | `FlowVFXParticleDataReal` | `Vector4[] CustomData;   // 自定义数据（子发射器 ID 等）` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 43 |
| `粒子质量` | `GPUEmitterParams` | `float Mass;                 // 粒子质量` | `YamaEngine/Particles/GPUParticleSystem.cs` | 121 |
| `系统累计时间` | `GPUEmitterParams` | `float SystemAge;            // 系统累计时间` | `YamaEngine/Particles/GPUParticleSystem.cs` | 134 |
| `累积值` | `VoxelData` | `Vector3 Value;  // 累积值` | `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs` | 850 |
| `纹理索引` | `GPUColliderData` | `float SDFTextureIdx;// SDF 纹理索引` | `YamaEngine/Particles/GPUParticleSystem.cs` | 199 |
| `线性` | `FlowVFXParticleDataReal` | `Vector4[] Color;        // RGBA 线性` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 34 |
| `脉冲数量` | `EmitterModuleV2` | `float BurstCount;                        // 脉冲数量` | `YamaEngine/Particles/ParticleModules.cs` | 426 |
| `脉冲间隔` | `EmitterModuleV2` | `float BurstInterval;                     // 脉冲间隔` | `YamaEngine/Particles/ParticleModules.cs` | 427 |
| `视图矩阵` | `GPUSimParams` | `Matrix4x4 ViewMatrix;          // 视图矩阵` | `YamaEngine/Particles/GPUParticleSystem.cs` | 146 |
| `角速度` | `FlowVFXParticleDataReal` | `float[] RotationRate;   // 角速度` | `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs` | 39 |
| `该发射器最大粒子数` | `GPUEmitterParams` | `uint MaxParticles;          // 该发射器最大粒子数` | `YamaEngine/Particles/GPUParticleSystem.cs` | 130 |
| `近裁剪面` | `GPUSimParams` | `float NearZ;                   // 近裁剪面` | `YamaEngine/Particles/GPUParticleSystem.cs` | 157 |
| `远裁剪面` | `GPUSimParams` | `float FarZ;                    // 远裁剪面` | `YamaEngine/Particles/GPUParticleSystem.cs` | 158 |
| `速度低于此值则杀死粒子` | `GPUColliderData` | `float KillThreshold;// 速度低于此值则杀死粒子` | `YamaEngine/Particles/GPUParticleSystem.cs` | 198 |
| `速度向量` | `GPUParticle` | `Vector3 Velocity;    // 速度向量` | `YamaEngine/Particles/GPUParticleSystem.cs` | 217 |
| `采样半径` | `GPUColliderData` | `float Radius;       // 球半径 / SDF 采样半径` | `YamaEngine/Particles/GPUParticleSystem.cs` | 192 |
| `重力加速度` | `GPUEmitterParams` | `Vector3 Gravity;            // 重力加速度` | `YamaEngine/Particles/GPUParticleSystem.cs` | 120 |
| `阻力系数` | `GPUEmitterParams` | `float Drag;                 // 阻力系数` | `YamaEngine/Particles/GPUParticleSystem.cs` | 126 |
| `随机时间抖动上界` | `SpawnBurst` | `float TimeHi;     // 随机时间抖动上界` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 582 |
| `随机时间抖动下界` | `SpawnBurst` | `float TimeLo;     // 随机时间抖动下界` | `YamaEngine/Particles/FlowVFXEmitterReal.cs` | 581 |
| `随机种子` | `GPUEmitterParams` | `uint RandomSeed;            // 随机种子` | `YamaEngine/Particles/GPUParticleSystem.cs` | 136 |
| `频率` | `GPUEmitterParams` | `float CurlNoiseFrequency;   // Curl Noise 频率` | `YamaEngine/Particles/GPUParticleSystem.cs` | 128 |
| `额外操作数` | `ScriptInstruction` | `short C;  // 源寄存器 / 额外操作数` | `YamaEngine/Particles/FlowVFXScriptReal.cs` | 68 |
