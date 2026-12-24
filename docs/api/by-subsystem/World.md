# API 参考 · World

> 源码目录 `World` 下 8 个 C# 文件、146 个类型声明、1098 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 8 |
| 类型声明 | 146 |
| 公开/受保护成员 | 1098 |
| 带 XML/行注释的类型 | 119 |
| 源码行数（含注释与空行） | 10793 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.World` — 146 个类型

## 类型与成员

### 源文件 `YamaEngine/World/LandscapeGrassSystem.cs`

该文件 1499 行；下列 23 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.ECS`, `YamaEngine.RHI`

#### `YamaEngine.World.GrassConstants`

- 类别：`public static class`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>景观草系统全局常量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float ChunkSize = 32.0f` | 49 | summary>单个 Chunk 的世界边长(米)。Chunk 越大, 单次 DrawCall 覆盖越广, 但更新粒度越粗。</summary> |
| `const int MaxClustersPerChunk = 4096` | 52 | summary>单个 Chunk 内最大草簇(实例)数, 需为 64 的倍数以便 Compute 分组。</summary> |
| `const float PlacementJitter = 0.45f` | 55 | summary>草簇放置时使用的伪随机抖动半径(米), 避免草叶呈网格状排列。</summary> |
| `const float DefaultLod0Distance = 35.0f` | 58 | summary>近距完整 Mesh 切换到公告板的默认距离(米)。</summary> |
| `const float DefaultLod1Distance = 120.0f` | 61 | summary>公告板切换到隐藏的默认距离(米)。</summary> |
| `const int ChunkViewRadius = 6` | 64 | summary>Chunk 可视半径(以 Chunk 数计), 超出半径的 Chunk 不放置草簇。</summary> |
| `const int CullThreadGroupSize = 64` | 67 | summary>Compute 剔除着色器每线程组线程数。</summary> |
| `const int InteractionMapSize = 512` | 70 | summary>草交互贴图分辨率(每边像素), 覆盖相机周围一定范围。</summary> |
| `const float InteractionWorldRadius = 64.0f` | 73 | summary>草交互贴图覆盖的世界半径(米)。</summary> |
| `const float InteractionRecoverTau = 2.5f` | 76 | summary>草交互压弯回弹时间常数(秒), 越大回弹越慢。</summary> |

#### `YamaEngine.World.GrassLODLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>草簇 LOD 层级。</summary>

#### `YamaEngine.World.GrassWindQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:91`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>风力动画质量档位。</summary>

#### `YamaEngine.World.GrassInstanceData`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:109`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 112 | summary>草叶根部世界位置。</summary> |
| `float Scale` | 114 | summary>草叶均匀缩放(由尺寸范围随机得到)。</summary> |
| `Vector3 Normal` | 116 | summary>所处地形法线(用于草叶随坡度对齐)。</summary> |
| `float ColorVariation` | 118 | summary>颜色变化因子[0,1], 在着色器中插值基色与变体色。</summary> |
| `Vector3 Rotation` | 120 | summary>草叶旋转(弧度, 仅绕 Up 轴有意义)。</summary> |
| `float WindPhase` | 122 | summary>风力相位偏移, 使同片草叶摆动略有差异。</summary> |
| `const int Stride = 48` | 125 | summary>结构体字节数(HLSL 端 sizeof)。</summary> |

#### `YamaEngine.World.GrassIndirectArgs`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:130`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint IndexCountPerInstance` | 133 | summary>每个实例的索引数(草叶几何的三角形索引数)。</summary> |
| `uint InstanceCount` | 135 | summary>实例数(由剔除 CS 写入可见实例数)。</summary> |
| `uint StartIndexLocation` | 137 | summary>起始索引位置。</summary> |
| `int BaseVertexLocation` | 139 | summary>基准顶点偏移。</summary> |
| `uint StartInstanceLocation` | 141 | summary>起始实例位置。</summary> |

#### `YamaEngine.World.GrassCullCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:146`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint InstanceCount` | 149 | summary>本 Chunk 待剔除实例总数。</summary> |
| `uint MaxVisible` | 151 | summary>可见实例缓冲最大容量。</summary> |
| `uint IndexCountPerInstance` | 153 | summary>草叶几何索引数(写入间接参数 IndexCountPerInstance)。</summary> |
| `uint UseHzbCull` | 155 | summary>HZB 遮蔽剔除开关(0=关, 1=开)。</summary> |
| `Matrix4x4 ViewProjection` | 157 | summary>视投影矩阵(用于视锥剔除)。</summary> |
| `Vector4 FrustumPlane0` | 159 | summary>视锥 6 个平面方程(用于球剔除), xyz=法线, w=距离。</summary> |
| `Vector4 FrustumPlane1` | 161 | summary>视锥平面 1。</summary> |
| `Vector4 FrustumPlane2` | 163 | summary>视锥平面 2。</summary> |
| `Vector4 FrustumPlane3` | 165 | summary>视锥平面 3。</summary> |
| `Vector4 FrustumPlane4` | 167 | summary>视锥平面 4。</summary> |
| `Vector4 FrustumPlane5` | 169 | summary>视锥平面 5。</summary> |
| `float BoundsRadius` | 171 | summary>草叶包围球半径(用于球-平面剔除)。</summary> |
| `float _pad0` | 173 | summary>对齐填充。</summary> |
| `float _pad1` | 175 | summary>对齐填充。</summary> |
| `float _pad2` | 177 | summary>对齐填充。</summary> |

#### `YamaEngine.World.GrassRenderCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:182`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProjection` | 185 | summary>视投影矩阵。</summary> |
| `Matrix4x4 PrevViewProjection` | 187 | summary>上一帧视投影矩阵(用于运动矢量, 可选)。</summary> |
| `Vector3 CameraPosition` | 189 | summary>相机世界位置。</summary> |
| `float Time` | 191 | summary>当前时间(秒)。</summary> |
| `Vector3 WindDirection` | 193 | summary>风向(世界空间, 归一化)。</summary> |
| `float WindStrength` | 195 | summary>风力强度[0,1]。</summary> |
| `float GustStrength` | 197 | summary>阵风强度[0,1]。</summary> |
| `float GustFrequency` | 199 | summary>阵风频率(赫兹)。</summary> |
| `uint WindQuality` | 201 | summary>风力质量档位(见 GrassWindQuality)。</summary> |
| `float InteractionRadius` | 203 | summary>交互贴图世界半径。</summary> |
| `float _pad0` | 205 | summary>对齐填充。</summary> |
| `float _pad1` | 207 | summary>对齐填充。</summary> |

#### `YamaEngine.World.GrassInteractionCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:212`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 CenterWorld` | 215 | summary>交互中心世界位置(XZ)。</summary> |
| `float WorldRadius` | 217 | summary>交互贴图世界半径。</summary> |
| `uint InteractorCount` | 219 | summary>本帧交互体数量。</summary> |
| `float RecoverFactor` | 221 | summary>回弹衰减系数(= 1 - exp(-dt/tau))。</summary> |
| `uint MapSize` | 223 | summary>贴图分辨率。</summary> |
| `uint _pad0` | 225 | summary>对齐填充。</summary> |
| `float _pad1` | 227 | summary>对齐填充。</summary> |
| `Vector4 Interactors0` | 229 | summary>交互体数据(位置 XYZ + 压弯强度), 最多 4 个进 CB, 其余可分批。</summary> |
| `Vector4 Interactors1` | 230 |  |
| `Vector4 Interactors2` | 231 |  |
| `Vector4 Interactors3` | 232 |  |

#### `YamaEngine.World.GrassType`

- 类别：`public class`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:243`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 草类型配置。描述一"种"草的全部外观与分布参数, 多个 <see cref="GrassLayer"/> / 可引用同一类型但在不同地形图层上分布。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Grass"` | 246 | summary>类型名称(便于编辑器与序列化识别)。</summary> |
| `Guid MeshId = Guid.Empty` | 249 | summary>草叶网格资源 ID(近距 LOD0 使用的完整网格, 由资产系统解析)。</summary> |
| `Guid BillboardTextureId = Guid.Empty` | 251 | summary>公告板贴图资源 ID(中距 LOD1 使用)。</summary> |
| `Guid MaterialId = Guid.Empty` | 253 | summary>草叶材质资源 ID。</summary> |
| `float Density = 4.0f` | 256 | summary>每平方米目标密度(草簇数)。</summary> |
| `float MinScale = 0.8f` | 258 | summary>草叶最小缩放。</summary> |
| `float MaxScale = 1.4f` | 260 | summary>草叶最大缩放。</summary> |
| `float BladeHeight = 0.4f` | 262 | summary>草叶高度(米, 用于风力摆幅与 AO 估算)。</summary> |
| `float BladeWidth = 0.05f` | 264 | summary>草叶宽度(米)。</summary> |
| `float MinSlope = 0.0f` | 267 | summary>允许生长的最小坡度(度)。0=平地也允许。</summary> |
| `float MaxSlope = 55.0f` | 269 | summary>允许生长的最大坡度(度)。超过则不放置(避免悬崖长草)。</summary> |
| `float MinHeight = float.MinValue` | 271 | summary>允许生长的高度下限(世界 Y, 米)。</summary> |
| `float MaxHeight = float.MaxValue` | 273 | summary>允许生长的高度上限(世界 Y, 米)。</summary> |
| `float ColorVariation = 0.25f` | 276 | summary>颜色变化幅度[0,1], 0=无变化, 1=在基色与变体色间完全随机。</summary> |
| `Vector3 BaseColor = new(0.18f, 0.45f, 0.12f)` | 278 | summary>基色(健康草色)。</summary> |
| `Vector3 VariantColor = new(0.35f, 0.55f, 0.18f)` | 280 | summary>变体色(枯黄/深绿等)。</summary> |
| `float WindResponse = 0.8f` | 283 | summary>风力响应强度[0,1], 0=不受风影响, 1=完全随风摆动。</summary> |
| `float WindFrequencyScale = 1.0f` | 285 | summary>风力摆动频率倍率。</summary> |
| `float Lod0Distance = GrassConstants.DefaultLod0Distance` | 288 | summary>LOD0(完整网格)切换到 LOD1(公告板)的距离(米)。</summary> |
| `float Lod1Distance = GrassConstants.DefaultLod1Distance` | 290 | summary>LOD1(公告板)切换到隐藏的距离(米)。</summary> |
| `bool EnableContactAO = true` | 293 | summary>是否参与草间接触阴影(AO)计算。</summary> |
| `static GrassType CreateDefault()` | 296 | summary>构造一份默认草类型配置。</summary> |

#### `YamaEngine.World.GrassLayer`

- 类别：`public class`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:309`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 草层。将一个 <see cref="GrassType"/> 绑定到地形 Splat 图的某个通道, / 决定该草类型"在哪些地表材质上生长", 并提供局部分布参数。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GrassType Type = new()` | 312 | summary>引用的草类型(允许同类型被多图层复用)。</summary> |
| `int SplatChannel = 0` | 314 | summary>绑定的地形 Splat 通道索引(0..3, 对应 RGBA)。仅在权重 &gt; 阈值处生长。</summary> |
| `float SplatThreshold = 0.25f` | 316 | summary>Splat 通道权重阈值[0,1], 低于此值的地表不生长该草。</summary> |
| `float DensityScale = 1.0f` | 318 | summary>密度倍率(与 GrassType.Density 相乘), 用于图层级整体稀疏/浓密调节。</summary> |
| `bool Enabled = true` | 320 | summary>本层是否启用。</summary> |
| `uint SeedOffset = 0` | 322 | summary>本层放置时的随机种子偏移(使不同图层草簇错开)。</summary> |

#### `YamaEngine.World.GrassCluster`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:333`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 草簇。一个 GPU 实例的逻辑描述(CPU 端用于放置决策), 渲染前转换为 / see cref="GrassInstanceData"/> 上传 GPU。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 336 | summary>根部世界位置。</summary> |
| `Vector3 Normal` | 338 | summary>地形法线。</summary> |
| `float Scale` | 340 | summary>缩放。</summary> |
| `float ColorVariation` | 342 | summary>颜色变化因子。</summary> |
| `float RotationY` | 344 | summary>绕 Up 轴旋转角度(弧度)。</summary> |
| `float WindPhase` | 346 | summary>风力相位。</summary> |
| `GrassLODLevel LOD` | 348 | summary>当前 LOD。</summary> |
| `int TypeIndex` | 350 | summary>所属草类型索引。</summary> |

#### `YamaEngine.World.LandscapeGrassComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:357`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 景观草 ECS 组件。挂载到代表一片草地的实体上, 持有草层配置与渲染引用。 / 实现 <see cref="IComponent"/> 以纳入 ECS 查询。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<GrassLayer> Layers` | 360 | summary>草层列表。</summary> |
| `string SystemId` | 362 | summary>草系统实例名称(用于关联到 LandscapeGrassSystem)。</summary> |
| `bool Enabled` | 364 | summary>是否启用。</summary> |
| `uint Seed` | 366 | summary>放置随机种子。</summary> |
| `float GlobalDensityScale` | 368 | summary>整体密度倍率。</summary> |
| `static LandscapeGrassComponent Create()` | 371 | summary>创建默认组件。</summary> |

#### `YamaEngine.World.GrassChunk`

- 类别：`public class`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:389`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 草 Chunk。覆盖世界中一块 <see cref="GrassConstants.ChunkSize"/> 见方的区域, / 持有该区域内的全部草簇。Chunk 是流式加载/回收与单次 Indirect Draw 的基本单元。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridX` | 392 | summary>Chunk 在 Chunk 网格中的 X 坐标。</summary> |
| `int GridZ` | 394 | summary>Chunk 在 Chunk 网格中的 Z 坐标。</summary> |
| `Vector3 WorldOrigin` | 396 | summary>Chunk 原点世界坐标。</summary> |
| `readonly List<GrassCluster> Clusters = new(GrassConstants.MaxClustersPerChunk)` | 398 | summary>本 Chunk 内的草簇列表(放置阶段填充)。</summary> |
| `GrassLODLevel LOD = GrassLODLevel.Culled` | 400 | summary>当前 LOD(整 Chunk 的代表 LOD, 由距离决定)。</summary> |
| `bool Dirty = true` | 402 | summary>是否在本次帧放置中 dirty(需要重新上传 GPU)。</summary> |
| `bool GpuAllocated` | 404 | summary>是否已分配 GPU 资源。</summary> |
| `RHIBuffer InstanceBuffer` | 406 | summary>实例 StructuredBuffer(本 Chunk 专属, 剔除输入)。</summary> |
| `RHIBuffer VisibleBuffer` | 408 | summary>可见实例缓冲(剔除 CS 输出)。</summary> |
| `RHIBuffer IndirectArgsBuffer` | 410 | summary>间接绘制参数缓冲(剔除 CS 写入 InstanceCount)。</summary> |
| `RHIDescriptorHandle InstanceSRV` | 412 | summary>实例 SRV 句柄(t0)。</summary> |
| `RHIDescriptorHandle VisibleSRV` | 414 | summary>可见实例 SRV 句柄(渲染时 t0)。</summary> |
| `RHIDescriptorHandle VisibleUAV` | 416 | summary>可见实例 UAV 句柄(剔除输出 u0)。</summary> |
| `RHIDescriptorHandle ArgsUAV` | 418 | summary>间接参数 UAV 句柄(剔除输出 u1)。</summary> |
| `int UploadedCount` | 420 | summary>实际草簇数(上传到 GPU 的有效数量)。</summary> |
| `Vector3 Center` | 423 | summary>Chunk 中心世界坐标。</summary> |
| `void Reset(int gridX, int gridZ, Vector3 origin)` | 426 | summary>清空草簇数据(回收到池前调用)。</summary> |

#### `YamaEngine.World.GrassChunkPool`

- 类别：`public class`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:442`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / Chunk 对象池。复用已分配 GPU 资源的 Chunk, 避免相机移动时频繁创建/销毁 / StructuredBuffer 导致的显存抖动与驱动开销。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GrassChunkPool(RHIDevice device)` | 451 | summary>构造池。</summary> |
| `GrassChunk Acquire(int gridX, int gridZ, Vector3 origin)` | 457 | summary>获取(或创建)指定网格坐标的 Chunk。</summary> |
| `void MarkForRelease(int gridX, int gridZ)` | 520 | summary>标记远离相机的 Chunk 为待释放(下一帧真正回收)。</summary> |
| `void FlushReleases()` | 531 | summary>执行延迟回收: 将待释放 Chunk 归还到空闲队列。</summary> |
| `int ActiveCount` | 543 | summary>当前激活 Chunk 数量。</summary> |
| `IEnumerable<GrassChunk> ActiveChunks` | 546 | summary>枚举所有激活的 Chunk(只读)。</summary> |
| `void Dispose()` | 549 | summary>释放所有 GPU 资源。</summary> |

#### `YamaEngine.World.GrassPlacementSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:583`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 草放置系统。实现 <see cref="ISystem"/> 由 ECS 主循环驱动, 负责: / list type="bullet">

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 586 | summary>系统名称。</summary> |
| `GrassPlacementSystem(TerrainSystem terrain, GrassChunkPool chunkPool)` | 596 | summary>构造放置系统。</summary> |
| `Vector3 CameraPosition` | 603 | summary>当前相机位置(由外部门面每帧设置)。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 606 | summary>ECS 主循环驱动入口(轻量 LOD 刷新; 完整放置在 UpdatePlacement 中显式调用)。</summary> |
| `void UpdatePlacement(LandscapeGrassComponent component, Vector3 cameraPos)` | 617 | summary> |
| `static int WorldToGrid(float world)` | 789 | summary>世界 X/Z -> Chunk 网格坐标。</summary> |
| `static Vector3 GridToWorld(int gx, int gz)` | 792 | summary>Chunk 网格坐标 -> 世界原点。</summary> |
| `static long EncodeKey(int gx, int gz)` | 796 | summary>网格坐标编码为键。</summary> |
| `static (int, int) DecodeKey(long key)` | 799 | summary>键解码为网格坐标。</summary> |

#### `YamaEngine.World.GrassRenderer`

- 类别：`public class`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:811`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 草渲染器。负责将 CPU 放置的草簇上传 GPU, 经 Compute Shader 执行视锥剔除 + / HZB 遮挡剔除后, 用单次 <c>DrawIndexedInstancedIndirect</c> 渲染整 Chunk。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GrassRenderer(RHIDevice device)` | 829 | summary>构造渲染器并编译管线。</summary> |
| `GrassRenderer(RHIDevice device, YamaEngine.Rendering.FoliageRenderConfig config) : this(device)` | 841 | summary> |
| `RHIBuffer? BillboardInstanceBuffer` | 846 | summary>公告板实例缓冲（供植被系统上传实例数据）。</summary> |
| `void RenderMeshGrass(RHICommandList cmd, RHIBuffer billboardInstanceBuffer,` | 849 | summary>渲染网格草地（植被系统调用）。</summary> |
| `void RenderBillboardGrass(RHICommandList cmd,` | 856 | summary>渲染公告板草地（植被系统调用）。</summary> |

#### `YamaEngine.World.GrassInstance`

- 类别：`internal struct`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:914`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`

#### `YamaEngine.World.GrassInstance`

- 类别：`internal struct`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:967`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`

#### `YamaEngine.World.VSIn`

- 类别：`internal struct`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:977`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`

#### `YamaEngine.World.VSOut`

- 类别：`internal struct`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:978`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void SetHzbTexture(RHIDescriptorHandle hzbSRV)` | 1042 | summary>设置 HZB 遮挡贴图 SRV(由渲染器每帧提供, 0 表示不使用 HZB)。</summary> |
| `void Render(RHICommandList cmd, IEnumerable<GrassChunk> chunks, GrassRenderCB renderCB,` | 1048 | summary> |
| `void Initialize()` | 1076 | summary>初始化渲染器（FoliageRenderPipeline 简化接口入口；Chunk 流式数据由外部管理）。</summary> |
| `void GenerateInstances(` | 1084 | summary> |
| `void Render(RHICommandList cmd, Matrix4x4 viewProj, Vector3 cameraPos, RHITexture depth,` | 1098 | summary> |
| `void Dispose()` | 1185 | summary>释放 GPU 资源。</summary> |

#### `YamaEngine.World.GrassInteractor`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:1207`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 单个交互体(角色/物体)的踩踏信息, 写入交互贴图使草叶被压弯。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 1210 | summary>交互体世界位置(XZ 决定贴图采样, Y 用于高度判定)。</summary> |
| `float BendStrength` | 1212 | summary>压弯强度[0,1]。</summary> |
| `float Radius` | 1214 | summary>影响半径(米)。</summary> |

#### `YamaEngine.World.GrassInteractionSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:1222`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 草交互系统。维护一张以相机为中心的交互贴图(R8 压弯量), 每帧由 Compute Shader / 将各交互体的压弯量写入贴图并叠加时间回弹衰减; 渲染时草叶 VS 采样该贴图实现踩踏压弯。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDescriptorHandle InteractionSRV` | 1235 | summary>交互贴图 SRV(供渲染器采样)。</summary> |
| `GrassInteractionSystem(RHIDevice device)` | 1238 | summary>构造交互系统并创建交互贴图与管线。</summary> |
| `void AddInteractor(GrassInteractor interactor)` | 1311 | summary>添加一个交互体(角色踩踏)。</summary> |
| `void ClearInteractors()` | 1314 | summary>清空交互体列表。</summary> |
| `void Update(RHICommandList cmd, Vector3 cameraPos, float dt)` | 1320 | summary>每帧更新交互贴图。</summary> |
| `void Dispose()` | 1359 | summary>释放资源。</summary> |

#### `YamaEngine.World.LandscapeGrassSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/LandscapeGrassSystem.cs:1379`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 景观草系统门面。组合 <see cref="GrassPlacementSystem"/> / <see cref="GrassRenderer"/> / see cref="GrassInteractionSystem"/>, 对外提供统一的初始化、每帧更新与渲染入口,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDevice Device` | 1391 | summary>RHI 设备。</summary> |
| `GrassPlacementSystem Placement` | 1393 | summary>草放置系统(实现 ISystem, 可注册到 ECS)。</summary> |
| `GrassRenderer Renderer` | 1395 | summary>草渲染器。</summary> |
| `GrassInteractionSystem Interaction` | 1397 | summary>草交互系统。</summary> |
| `GrassChunkPool ChunkPool` | 1399 | summary>Chunk 对象池。</summary> |
| `Vector3 WindDirection = new(1, 0, 0.3f)` | 1402 | summary>当前帧风力方向(世界空间)。</summary> |
| `float WindStrength = 0.4f` | 1404 | summary>当前帧风力强度[0,1]。</summary> |
| `float GustStrength = 0.2f` | 1406 | summary>阵风强度[0,1]。</summary> |
| `float GustFrequency = 1.5f` | 1408 | summary>阵风频率(赫兹)。</summary> |
| `GrassWindQuality WindQuality = GrassWindQuality.High` | 1410 | summary>风力质量。</summary> |
| `LandscapeGrassSystem(RHIDevice device, TerrainSystem terrain, EntityComponentSystem ecs)` | 1418 | summary> |
| `void Update(RHICommandList cmd, Vector3 cameraPos, float dt)` | 1436 | summary>每帧更新: 放置刷新 + 交互贴图更新。</summary> |
| `void Render(RHICommandList cmd, Vector3 cameraPos, Matrix4x4 viewProj, float time,` | 1458 | summary>渲染草(由渲染器在适当 Pass 调用)。</summary> |
| `void SetHzbTexture(RHIDescriptorHandle hzbSRV)` | 1480 | summary>设置 HZB 遮挡贴图(由渲染器每帧提供)。</summary> |
| `void AddInteractor(GrassInteractor interactor)` | 1483 | summary>添加一个交互体(角色踩踏), 在下次 Update 时生效。</summary> |
| `void ClearInteractors()` | 1486 | summary>清空交互体。</summary> |
| `void Dispose()` | 1489 | summary>释放全部资源。</summary> |

### 源文件 `YamaEngine/World/ProceduralGenerationSystem.cs`

该文件 2222 行；下列 51 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.ECS`, `YamaEngine.Modeling`

#### `YamaEngine.World.PCGDataType`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / PCG 引脚数据类型: 决定引脚之间是否可连接, 也决定节点期望的数据形态。 / 不同类型的引脚承载不同形态的程序化数据, 图执行器据此校验连线合法性。

#### `YamaEngine.World.PCGBounds`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:68`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 轴对齐包围盒(AABB), 用于点集的空间裁剪、散布范围限制与视锥剔除。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Min` | 71 | summary>包围盒最小角。</summary> |
| `Vector3 Max` | 73 | summary>包围盒最大角。</summary> |
| `readonly bool IsValid` | 76 | summary>是否为有效包围盒(Min 各分量均小于等于 Max)。</summary> |
| `static PCGBounds Empty` | 79 | summary>构造一个空(无效)包围盒, 等待 Encapsulate 扩张。</summary> |
| `PCGBounds(Vector3 min, Vector3 max)` | 85 |  |
| `readonly Vector3 Center` | 92 | summary>中心点。</summary> |
| `readonly Vector3 Size` | 94 | summary>尺寸(各轴边长)。</summary> |
| `void Encapsulate(Vector3 p)` | 97 | summary>将一个点纳入包围盒(扩张边界)。</summary> |
| `void Encapsulate(PCGBounds b)` | 105 | summary>将另一个包围盒纳入。</summary> |
| `readonly bool Contains(Vector3 p)` | 113 | summary>点是否在包围盒内(含边界)。</summary> |
| `PCGBounds Expand(Vector3 amount)` | 121 | summary>按各轴范围扩展包围盒。</summary> |

#### `YamaEngine.World.PCGPoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:131`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / PCG 点数据: 程序化生成的最小单元。每个点携带完整变换信息(位置/旋转/缩放)、 / 颜色与一个属性字典, 可在地形/网格表面散布, 并最终转换为场景实体。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 134 | summary>世界空间位置。</summary> |
| `Quaternion Rotation` | 136 | summary>旋转(四元数, 便于与 ECS TransformComponent 直接对接)。</summary> |
| `Vector3 Scale` | 138 | summary>缩放(各轴独立)。</summary> |
| `Vector4 Color` | 140 | summary>颜色属性(可用于实例着色变化或权重编码)。</summary> |
| `float Density` | 142 | summary>密度值(0~1), 影响是否被过滤节点保留。</summary> |
| `uint Seed` | 144 | summary>随机种子(用于该点关联物体的程序化变化, 如树干弯曲)。</summary> |
| `float Steepness` | 146 | summary>地形坡度(度, 由 TerrainSamplerNode 写入, 供 FilterNode 使用)。</summary> |
| `int CategoryIndex` | 148 | summary>所属类别索引(供实例化器分配不同网格变体)。</summary> |
| `Dictionary<string, object>? Attributes` | 150 | summary>属性字典: 任意命名属性(float/int/Vector3/string 等)。</summary> |
| `static PCGPoint CreateDefault(Vector3 position)` | 153 | summary>构造一个默认点(单位缩放/旋转, 满密度, 白色)。</summary> |
| `readonly Matrix4x4 ToMatrix()` | 170 | summary>构建该点的世界变换矩阵(缩放 -> 旋转 -> 平移)。</summary> |
| `Dictionary<string, object> GetAttributes()` | 178 | summary>获取或新建该点的属性字典(懒初始化)。</summary> |
| `void SetAttribute(string key, object value)` | 185 | summary>写入一个属性(自动创建字典)。</summary> |
| `T GetAttribute<T>(string key, T defaultValue)` | 188 | summary>尝试读取属性, 失败返回默认值。</summary> |
| `readonly bool HasAttribute(string key)` | 195 | summary>是否包含某属性。</summary> |
| `PCGPoint Clone()` | 198 | summary>浅拷贝(属性字典共享引用, 适合只读下游)。</summary> |

#### `YamaEngine.World.PCGAttributeMetadata`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:216`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>属性元数据: 记录点集中出现的命名属性及其类型。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 219 | summary>属性名。</summary> |
| `Type DataType = typeof(float)` | 221 | summary>属性运行时类型。</summary> |

#### `YamaEngine.World.PCGPointData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:228`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / PCG 点集合: 程序化生成的核心数据载体。持有点列表、轴对齐包围盒与属性元数据。 / 几乎所有节点都以 PCGPointData 作为输入/输出。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<PCGPoint> Points = new()` | 231 | summary>点列表。</summary> |
| `PCGBounds Bounds = PCGBounds.Empty` | 233 | summary>点集的轴对齐包围盒(由 Add/RecomputeBounds 维护)。</summary> |
| `Dictionary<string, PCGAttributeMetadata> AttributeMetadata = new()` | 235 | summary>属性元数据(描述点集中可用的命名属性)。</summary> |
| `int Count` | 238 | summary>点数量。</summary> |
| `void Add(PCGPoint p)` | 241 | summary>添加一个点并自动扩张包围盒。</summary> |
| `void AddRange(IEnumerable<PCGPoint> pts)` | 248 | summary>添加一批点。</summary> |
| `void RecomputeBounds()` | 254 | summary>重新计算包围盒(外部直接修改 Points 后调用)。</summary> |
| `void RegisterAttribute(string name, Type type)` | 261 | summary>登记一个属性元数据。</summary> |
| `PCGPointData Clone()` | 268 | summary>浅拷贝(点列表深拷贝, 属性字典共享)。</summary> |
| `void TrimTo(int max)` | 280 | summary>按数量上限截断点集。</summary> |

#### `YamaEngine.World.PCGPrimitiveData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:290`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / PCG 图元数据: 引用一个可采样网格与材质, 供 MeshSamplerNode/ScatterNode / 在其表面采样点。直接复用建模系统的 EditableMesh。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EditableMesh? Mesh` | 293 | summary>可采样网格(可为 null, 表示使用占位)。</summary> |
| `Guid MeshId` | 295 | summary>网格资产 GUID(供实例化时引用)。</summary> |
| `Guid MaterialId` | 297 | summary>材质 GUID。</summary> |
| `Matrix4x4 Transform = Matrix4x4.Identity` | 299 | summary>图元的世界变换(将局部顶点变换到世界空间)。</summary> |
| `List<Vector3> GetWorldVertices()` | 302 | summary>获取世界空间顶点(应用 Transform)。</summary> |

#### `YamaEngine.World.PCGSplineType`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:312`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>样条线类型。</summary>

#### `YamaEngine.World.PCGSplineData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:326`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / PCG 样条线数据: 由控制点与切线组成, 支持沿线均匀采样为点集。 / 供 SplineNode 生成、Spline 沿线散布使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> ControlPoints = new()` | 329 | summary>控制点(世界空间)。</summary> |
| `List<Vector3> Tangents = new()` | 331 | summary>各控制点处的切线(贝塞尔模式使用)。</summary> |
| `PCGSplineType Type = PCGSplineType.CatmullRom` | 333 | summary>样条类型。</summary> |
| `bool Closed` | 335 | summary>是否闭合(首尾相连)。</summary> |
| `Vector3 Sample(float t)` | 338 | summary>在参数 t∈[0,1] 处采样一个点(沿整条样条均匀参数化)。</summary> |
| `List<PCGPoint> SamplePoints(int count)` | 382 | summary>沿样条均匀采样 count 个点, 返回 PCGPoint 列表。</summary> |

#### `YamaEngine.World.PCGPinDirection`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:403`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>引脚方向。</summary>

#### `YamaEngine.World.PCGPin`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:415`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / PCG 引脚: 节点上的数据端口。输入引脚接收上游节点输出, 输出引脚持有本节点 / 计算结果。图执行器在调度节点前, 会把上游输出引脚的 Value 拷贝到对应输入引脚。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 418 | summary>引脚唯一 ID。</summary> |
| `string Name` | 420 | summary>引脚显示名(在同一节点内应唯一)。</summary> |
| `PCGDataType DataType` | 422 | summary>引脚数据类型。</summary> |
| `PCGPinDirection Direction` | 424 | summary>引脚方向。</summary> |
| `PCGGraphNode Owner` | 426 | summary>所属节点。</summary> |
| `object? Value` | 428 | summary>引脚当前持有的数据(执行期由执行器/节点写入)。</summary> |
| `bool Optional` | 430 | summary>是否为可选输入(无连接时节点仍可执行)。</summary> |
| `PCGPin(string name, PCGDataType type, PCGPinDirection dir, PCGGraphNode owner)` | 432 |  |

#### `YamaEngine.World.PCGEdge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:445`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / PCG 边: 从一个输出引脚连接到一个输入引脚的有向连线, 表示数据流向。 / 类型必须匹配(或目标为 Transform 兼容类型), 否则构造抛异常。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 448 | summary>边唯一 ID。</summary> |
| `PCGPin FromPin` | 450 | summary>源输出引脚。</summary> |
| `PCGPin ToPin` | 452 | summary>目标输入引脚。</summary> |
| `PCGGraphNode FromNode` | 454 | summary>源节点。</summary> |
| `PCGGraphNode ToNode` | 456 | summary>目标节点。</summary> |
| `PCGEdge(PCGPin from, PCGPin to)` | 458 |  |

#### `YamaEngine.World.IPCGNode`

- 类别：`public interface`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:473`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / PCG 节点基接口: 任何可被图执行器调度的节点都应实现该接口。 / 通常通过继承 PCGGraphNode 实现, 以获得引脚/参数管理样板。

#### `YamaEngine.World.PCGGraphNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:493`
- 继承/泛型尾缀：`: IPCGNode`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / PCG 节点抽象基类: 提供引脚管理、参数字典与输入读取/输出写入样板。 / 用户自定义节点只需继承本类并实现 Execute。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 496 | summary>节点唯一 ID。</summary> |
| `string Name` | 498 | summary>节点显示名。</summary> |
| `bool IsDirty` | 500 | summary>脏标记。</summary> |
| `Dictionary<string, object> Parameters` | 506 | summary>命名参数字典(供编辑器反射配置, 节点用 Param 读取)。</summary> |
| `IReadOnlyList<PCGPin> InputPins` | 509 | summary>输入引脚只读视图。</summary> |
| `IReadOnlyList<PCGPin> OutputPins` | 511 | summary>输出引脚只读视图。</summary> |
| `PCGGraphNode(string name)` | 513 |  |
| `IReadOnlyList<PCGPin> GetInputPins()` | 516 | summary>获取所有输入引脚。</summary> |
| `IReadOnlyList<PCGPin> GetOutputPins()` | 518 | summary>获取所有输出引脚。</summary> |
| `PCGPin AddInput(string name, PCGDataType type, bool optional = false)` | 521 | summary>注册一个输入引脚。</summary> |
| `PCGPin AddOutput(string name, PCGDataType type)` | 529 | summary>注册一个输出引脚。</summary> |
| `T? GetInput<T>(string name)` | 537 | summary>读取输入引脚数据(执行器已将上游输出拷贝到输入引脚 Value)。</summary> |
| `void SetOutput<T>(string name, T data)` | 545 | summary>写入输出引脚数据。</summary> |
| `T Param<T>(string key, T def)` | 552 | summary>读取命名参数, 缺省时返回默认值。</summary> |
| `void MarkDirty()` | 558 | summary>标记节点为脏(参数/连接变更后调用)。</summary> |
| `abstract void Execute(PCGExecutionContext ctx)` | 561 | summary>子类实现节点执行逻辑。</summary> |

#### `YamaEngine.World.PCGGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:568`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / PCG 图: 持有节点列表与边列表, 提供拓扑排序与分层调度, 供执行器使用。 / 图本身也带脏标记, 连接/节点变更后置脏以触发重算。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 571 | summary>图名称。</summary> |
| `List<IPCGNode> Nodes` | 573 | summary>节点列表。</summary> |
| `List<PCGEdge> Edges` | 575 | summary>边列表。</summary> |
| `bool IsDirty` | 577 | summary>图脏标记。</summary> |
| `T AddNode<T>(T node) where T : IPCGNode` | 580 | summary>添加节点。</summary> |
| `void RemoveNode(IPCGNode node)` | 588 | summary>移除节点(同时移除关联的边)。</summary> |
| `PCGEdge Connect(PCGPin from, PCGPin to)` | 596 | summary>连接两个引脚(输出 -> 输入)。返回新建的边。</summary> |
| `void Disconnect(PCGEdge edge)` | 607 | summary>断开一条边。</summary> |
| `List<IPCGNode> TopologicalSort()` | 614 | summary>拓扑排序(Kahn 算法)。存在环则抛异常。</summary> |
| `List<List<IPCGNode>> GetExecutionLevels()` | 624 | summary> |
| `T? GetOutput<T>(PCGDataType type)` | 655 | summary> |
| `PCGGraphNode? FindNode(string name)` | 669 | summary>查找指定名称的节点。</summary> |

#### `YamaEngine.World.PCGNodeRegistry`

- 类别：`public static class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:676`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / PCG 节点注册表: 以类型 ID 字符串注册节点工厂, 供编辑器反射创建与序列化。 / 内置节点在静态构造时自动注册; 用户可注册自定义节点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Register(string typeId, Func<PCGGraphNode> factory)` | 681 | summary>注册一个节点工厂。</summary> |
| `static PCGGraphNode? Create(string typeId)` | 684 | summary>按类型 ID 创建节点实例。</summary> |
| `static IEnumerable<string> RegisteredTypes` | 688 | summary>所有已注册类型 ID。</summary> |

#### `YamaEngine.World.PCGExecutionStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:713`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>执行统计信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double ElapsedMs` | 716 | summary>本次执行耗时(毫秒)。</summary> |
| `int NodesExecuted` | 718 | summary>执行节点数。</summary> |
| `int OutputPointCount` | 720 | summary>输出点数。</summary> |
| `bool ParallelUsed` | 722 | summary>是否启用了并行。</summary> |

#### `YamaEngine.World.PCGExecutionContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:729`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / PCG 执行上下文: 在一次图执行期内为所有节点提供共享服务与状态, 包括 / 地形采样器、ECS、实例化器、确定性随机数、时间与缓存。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EntityComponentSystem? ECS` | 732 | summary>ECS 实例(SpawnInstanceNode 创建实体时使用)。</summary> |
| `IPCGTerrainSampler? Terrain` | 734 | summary>地形采样器(可为 null)。</summary> |
| `IPCGSpawner? Spawner` | 736 | summary>实例化器(SpawnInstanceNode 调用)。</summary> |
| `PCGRng Random` | 738 | summary>确定性随机数发生器。</summary> |
| `int Seed` | 740 | summary>全局种子。</summary> |
| `float Time` | 742 | summary>当前时间(用于动画化生成)。</summary> |
| `bool Parallel` | 744 | summary>是否并行执行同层节点。</summary> |
| `int MaxPoints = int.MaxValue` | 746 | summary>生成点数上限(节点据此裁剪)。</summary> |
| `bool AlignToTerrain = true` | 748 | summary>是否默认对齐地形(TerrainSamplerNode 缺省值)。</summary> |
| `PCGExecutionStats Stats = new()` | 750 | summary>执行统计。</summary> |
| `List<int> SpawnedEntities = new()` | 752 | summary>本次执行实例化的实体 ID 列表(并行执行下通过 AddSpawnedEntity 写入)。</summary> |
| `PCGExecutionContext(int seed = 0)` | 756 |  |
| `void AddSpawnedEntity(int entityId)` | 763 | summary>线程安全地向 SpawnedEntities 追加一个实体 ID(供 SpawnInstanceNode 在并行模式下调用)。</summary> |

#### `YamaEngine.World.PCGGraphExecutor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:773`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / PCG 图执行器: 对图做分层拓扑排序, 按层顺序执行节点(同层可并行), / 执行前将上游输出引脚数据拷贝到下游输入引脚, 执行后输出落在各节点输出引脚上。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PCGExecutionStats Execute(PCGGraph graph, PCGExecutionContext ctx)` | 776 | summary>执行整张图。</summary> |

#### `YamaEngine.World.PCGRng`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:857`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 确定性随机数发生器(基于固定种子的 System.Random, 保证同种子可复现)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PCGRng(int seed)` | 860 |  |
| `float NextFloat()` | 863 | summary>[0,1) 浮点。</summary> |
| `float NextRange(float a, float b)` | 865 | summary>[a,b) 浮点。</summary> |
| `int NextInt(int n)` | 867 | summary>[0,n) 整数。</summary> |
| `int NextInt(int a, int b)` | 869 | summary>[a,b] 整数(含端点)。</summary> |
| `Vector3 NextInsideUnitSphere()` | 872 | summary>单位球内随机方向(用于朝向抖动)。</summary> |

#### `YamaEngine.World.PCGNoise`

- 类别：`internal static class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:880`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>简易值噪声/fBm, 供生成器做高度变化与团块分布。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float ValueNoise(float x, float y)` | 892 | summary>二维值噪声 [0,1]。</summary> |
| `static float Fbm(float x, float y, int octaves = 4, float persistence = 0.5f, float lacunarity = 2.0f)` | 907 | summary>分形布朗运动(fBm), 叠加多倍频值噪声。</summary> |

#### `YamaEngine.World.IPCGTerrainSampler`

- 类别：`public interface`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:929`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 地形采样器接口: 解耦 PCG 与具体地形实现。TerrainSamplerNode 通过本接口 / 获取高度/法线/坡度, 从而可对接 TerrainSystem 或自定义高度场。

#### `YamaEngine.World.TerrainHeightmapSampler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:942`
- 继承/泛型尾缀：`: IPCGTerrainSampler`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 基于 TerrainHeightmap 的地形采样器适配器。通过有限差分计算法线与坡度。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TerrainHeightmapSampler(TerrainHeightmap heightmap)` | 946 |  |
| `float SampleHeight(Vector3 worldPos)` | 952 | summary>采样高度。</summary> |
| `Vector3 SampleNormal(Vector3 worldPos)` | 955 | summary>用中心差分计算法线(step 取两个像元间距)。</summary> |
| `float SampleSlope(Vector3 worldPos)` | 967 | summary>坡度 = 法线与 +Y 的夹角(度)。</summary> |

#### `YamaEngine.World.PCGAssetVariant`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:976`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>资产变体: 实例化时按权重/属性匹配选择网格与材质。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 979 | summary>变体名。</summary> |
| `Guid MeshId` | 981 | summary>网格资产 GUID。</summary> |
| `Guid MaterialId` | 983 | summary>材质 GUID。</summary> |
| `float Weight = 1f` | 985 | summary>权重(越大被选中概率越高)。</summary> |
| `string? AttributeKey` | 987 | summary>属性匹配键(为 null 则不按属性过滤)。</summary> |
| `string? AttributeValue` | 989 | summary>属性匹配值(AttributeKey 对应的期望值字符串)。</summary> |

#### `YamaEngine.World.IPCGSpawner`

- 类别：`public interface`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:995`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 实例化器接口: 将 PCG 点转为 ECS 实体或其它实例化物体。 / /summary>

#### `YamaEngine.World.ECSInstanceSpawner`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1009`
- 继承/泛型尾缀：`: IPCGSpawner`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 基于 ECS 的实例化器: 按变体权重/属性匹配选择网格, 创建带 TransformComponent / 与 MeshComponent 的实体。维护已生成实体列表, 支持整体销毁。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ECSInstanceSpawner(EntityComponentSystem ecs, IEnumerable<PCGAssetVariant>? variants = null, int seed = 0)` | 1016 |  |
| `void AddVariant(PCGAssetVariant v)` | 1024 | summary>添加变体。</summary> |
| `int Spawn(PCGPoint point, PCGExecutionContext ctx)` | 1027 | summary>生成实例。</summary> |
| `void Despawn(int entityId)` | 1075 | summary>销毁实例。</summary> |
| `void DespawnAll()` | 1082 | summary>销毁所有实例。</summary> |

#### `YamaEngine.World.PointGeneratorNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1098`
- 继承/泛型尾缀：`: PCGGraphNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 点生成器节点: 在指定范围内生成点集。支持四种采样模式: / Grid(网格)、Random(随机均匀)、Spiral(螺旋)、PoissonDisk(泊松盘蓝噪声)。

#### `YamaEngine.World.Mode`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1101`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>采样模式。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PointGeneratorNode() : base("PointGenerator")` | 1103 |  |
| `override void Execute(PCGExecutionContext ctx)` | 1108 |  |

#### `YamaEngine.World.TransformPointsNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1253`
- 继承/泛型尾缀：`: PCGGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 点变换节点: 对输入点集做旋转/缩放/偏移(可绕 Pivot)。输出变换后的点集。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TransformPointsNode() : base("TransformPoints")` | 1255 |  |
| `override void Execute(PCGExecutionContext ctx)` | 1261 |  |

#### `YamaEngine.World.BoundsModifierNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1291`
- 继承/泛型尾缀：`: PCGGraphNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 边界修改节点: 重算/扩展/收缩/直接设置点集包围盒, 并输出 Bounds。 / 主要供下游 Scatter/Filter 作为区域参考。

#### `YamaEngine.World.ModifyMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1293`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BoundsModifierNode() : base("BoundsModifier")` | 1295 |  |
| `override void Execute(PCGExecutionContext ctx)` | 1302 |  |

#### `YamaEngine.World.ScatterNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1335`
- 继承/泛型尾缀：`: PCGGraphNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 散布节点: 在表面(图元网格)或体积(AABB)内散布点。 / Surface 模式采样输入图元的三角面; Volume 模式在 Bounds/Extent 体积内随机散布。

#### `YamaEngine.World.ScatterMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1337`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScatterNode() : base("Scatter")` | 1339 |  |
| `override void Execute(PCGExecutionContext ctx)` | 1346 |  |

#### `YamaEngine.World.FilterNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1447`
- 继承/泛型尾缀：`: PCGGraphNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 过滤节点: 按属性/位置/法线/坡度过滤点集, 输出保留点与剔除点。 / /summary>

#### `YamaEngine.World.FilterMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1449`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FilterNode() : base("Filter")` | 1451 |  |
| `override void Execute(PCGExecutionContext ctx)` | 1458 |  |

#### `YamaEngine.World.MergeNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1495`
- 继承/泛型尾缀：`: PCGGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>合并节点: 将最多 4 路输入点集合并为一个点集。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MergeNode() : base("Merge")` | 1497 |  |
| `override void Execute(PCGExecutionContext ctx)` | 1506 |  |

#### `YamaEngine.World.DifferenceNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1520`
- 继承/泛型尾缀：`: PCGGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>差集节点: 输出 A 中与 B 任一点距离大于 Tolerance 的点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DifferenceNode() : base("Difference")` | 1522 |  |
| `override void Execute(PCGExecutionContext ctx)` | 1529 |  |

#### `YamaEngine.World.IntersectionNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1553`
- 继承/泛型尾缀：`: PCGGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>交集节点: 输出 A 中与 B 任一点距离小于 Tolerance 的点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IntersectionNode() : base("Intersection")` | 1555 |  |
| `override void Execute(PCGExecutionContext ctx)` | 1562 |  |

#### `YamaEngine.World.AttributeNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1583`
- 继承/泛型尾缀：`: PCGGraphNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 属性节点: 对点集设置/累加/乘以/钳制一个命名属性。可用于密度、类别、缩放等。 / /summary>

#### `YamaEngine.World.AttrOp`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1585`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AttributeNode() : base("Attribute")` | 1587 |  |
| `override void Execute(PCGExecutionContext ctx)` | 1593 |  |

#### `YamaEngine.World.SplineNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1631`
- 继承/泛型尾缀：`: PCGGraphNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 样条线生成节点: 生成折线/圆/波形样条, 并沿样条采样为点集。 / 输出 Spline(样条数据) 与 Out(沿线采样点)。

#### `YamaEngine.World.SplineShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1633`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SplineNode() : base("Spline")` | 1635 |  |
| `override void Execute(PCGExecutionContext ctx)` | 1642 |  |

#### `YamaEngine.World.MeshSamplerNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1684`
- 继承/泛型尾缀：`: PCGGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 网格采样节点: 在输入图元网格表面按面积加权采样点, 可对齐法线与随机缩放。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MeshSamplerNode() : base("MeshSampler")` | 1686 |  |
| `override void Execute(PCGExecutionContext ctx)` | 1692 |  |

#### `YamaEngine.World.TerrainSamplerNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1753`
- 继承/泛型尾缀：`: PCGGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 地形采样节点: 读取每点处的地形高度/法线/坡度, 可对齐点到地表并写入属性。 / 这是 PCG 与 TerrainSystem 对接的核心节点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TerrainSamplerNode() : base("TerrainSampler")` | 1755 |  |
| `override void Execute(PCGExecutionContext ctx)` | 1761 |  |

#### `YamaEngine.World.SpawnInstanceNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1817`
- 继承/泛型尾缀：`: PCGGraphNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 实例生成节点: 将输入点通过 Spawner 实例化为 ECS 实体, 并透传点集。 / 生成的实体 ID 收集到 ctx.SpawnedEntities。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SpawnInstanceNode() : base("SpawnInstance")` | 1819 |  |
| `override void Execute(PCGExecutionContext ctx)` | 1825 |  |

#### `YamaEngine.World.PCGExecutionParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1849`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>PCG 执行参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Seed` | 1852 | summary>随机种子。</summary> |
| `bool AlignToTerrain` | 1854 | summary>是否对齐地形(供节点缺省)。</summary> |
| `bool Parallel` | 1856 | summary>是否并行执行同层节点。</summary> |
| `float Time` | 1858 | summary>当前时间。</summary> |
| `int MaxPoints` | 1860 | summary>点数上限。</summary> |
| `static PCGExecutionParams Default` | 1862 |  |

#### `YamaEngine.World.PCGComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1877`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / PCG 组件: 挂在 ECS 实体上, 持有节点图引用、执行参数与缓存结果。 / 作为 struct IComponent 以符合 ECS 约束; 重量级状态(Graph/CachedResult

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PCGGraph? Graph` | 1880 | summary>节点图引用。</summary> |
| `PCGExecutionParams Params` | 1882 | summary>执行参数。</summary> |
| `bool IsDirty` | 1884 | summary>脏标记: 为 true 时系统将重算图。</summary> |
| `PCGPointData? CachedResult` | 1886 | summary>缓存的上一次执行结果(点云)。</summary> |
| `List<int>? SpawnedEntities` | 1888 | summary>已生成的实体 ID 列表。</summary> |

#### `YamaEngine.World.PCGExecutionSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1896`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / PCG 执行系统: 每帧查询所有带 PCGComponent 的实体, 若脏标记为真则驱动 / PCGGraphExecutor 重算图, 缓存结果并(经 SpawnInstanceNode)实例化实体。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1899 | summary>系统名。</summary> |
| `IPCGTerrainSampler? Terrain` | 1902 | summary>共享地形采样器(所有 PCG 实体共用)。</summary> |
| `IPCGSpawner? Spawner` | 1905 | summary>共享实例化器。</summary> |
| `PCGExecutionSystem()` | 1909 |  |
| `PCGExecutionSystem(TerrainSystem terrainSystem, IPCGSpawner? spawner = null)` | 1912 | summary>用地形系统构造(自动包装 Heightmap 为采样器)。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 1919 | summary>每帧更新。</summary> |
| `void MarkDirty(EntityComponentSystem ecs, int entityId)` | 1967 | summary>手动标记某实体的 PCG 为脏, 下一帧重算。</summary> |

#### `YamaEngine.World.ForestGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:1986`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 森林生成器: 泊松盘生成树位 -> 地形对齐并写坡度 -> 坡度过滤(只留缓坡) / -> 密度衰减 -> 实例化。可对接 ECSInstanceSpawner 按权重选择树种变体。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ForestGenerator(IPCGTerrainSampler terrain, Vector2 extent, float maxSlopeDeg = 30f)` | 1995 | param name="terrain">地形采样器。</param> |
| `PCGGraph Build()` | 2001 | summary>构建森林生成节点图。</summary> |
| `PCGPointData Generate(int seed, IPCGSpawner? spawner = null, int maxPoints = 5000)` | 2035 | summary>一键生成并返回点云(可选实例化)。</summary> |

#### `YamaEngine.World.CityGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:2052`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 城市生成器: 网格生成建筑地块 -> 地形对齐 -> 坡度过滤(只留平缓地段) / -> 标记地块密度属性 -> 实例化。楼层高度变化可由自定义 Spawner 读取

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CityGenerator(IPCGTerrainSampler terrain, Vector2 extent, float blockSize = 12f)` | 2058 |  |
| `PCGGraph Build()` | 2063 |  |
| `PCGPointData Generate(int seed, IPCGSpawner? spawner = null, int maxPoints = 2000)` | 2097 |  |

#### `YamaEngine.World.RockDistributionGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:2113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 岩石分布生成器: 随机散布 -> 地形对齐 -> 坡度过滤(只留陡坡, 岩石多在山壁) / -> 实例化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RockDistributionGenerator(IPCGTerrainSampler terrain, Vector2 extent, float minSlopeDeg = 35f)` | 2119 |  |
| `PCGGraph Build()` | 2124 |  |
| `PCGPointData Generate(int seed, IPCGSpawner? spawner = null, int maxPoints = 3000)` | 2151 |  |

#### `YamaEngine.World.GrassFieldGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/ProceduralGenerationSystem.cs:2167`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 草场生成器: 高密度泊松盘 -> 地形对齐 -> 坡度过滤(只留平缓草地) / -> 密度衰减 -> 实例化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GrassFieldGenerator(IPCGTerrainSampler terrain, Vector2 extent, float maxSlopeDeg = 25f)` | 2173 |  |
| `PCGGraph Build()` | 2178 |  |
| `PCGPointData Generate(int seed, IPCGSpawner? spawner = null, int maxPoints = 20000)` | 2211 |  |

### 源文件 `YamaEngine/World/SceneStreamingSystem.cs`

该文件 1085 行；下列 9 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.Rendering`

#### `YamaEngine.World.StreamingLevel`

- 类别：`public class`
- 声明位置：`YamaEngine/World/SceneStreamingSystem.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：52
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 流送关卡。表示一个可以独立加载/卸载的世界区域。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string LevelName` | 48 | summary>关卡名称。</summary> |
| `string AssetPath` | 51 | summary>资产路径。</summary> |
| `Guid LevelId` | 54 | summary>关卡唯一ID。</summary> |
| `float LoadRadius` | 57 | summary>加载半径（米）。相机在此距离内时开始加载。</summary> |
| `float UnloadRadius` | 60 | summary>卸载半径（米）。相机超出此距离时开始卸载。必须大于 LoadRadius。</summary> |
| `StreamingLevelState LoadedState` | 63 | summary>当前加载状态。</summary> |
| `List<string> LoadedActors` | 66 | summary>加载后生成的Actor列表。</summary> |
| `BoundingBox Bounds` | 69 | summary>世界空间AABB包围盒。</summary> |
| `Vector3 BoundsCenter` | 72 | summary>AABB中心点。</summary> |
| `long EstimatedMemoryUsage` | 75 | summary>预估内存占用（字节）。</summary> |
| `bool RequiredByGameplay` | 78 | summary>是否被游戏逻辑强制加载（忽略距离）。</summary> |
| `int GameplayRefCount` | 81 | summary>游戏逻辑强制加载的引用计数。</summary> |
| `float Priority` | 84 | summary>优先级（越低越优先，0=最高）。</summary> |
| `float DistanceToCamera` | 87 | summary>到相机的距离（每帧更新）。</summary> |
| `bool InViewDirection` | 90 | summary>是否在相机面向的方向上。</summary> |
| `float HysteresisTimer` | 93 | summary>滞后计时器（进入LoadRadius后不立即卸载）。</summary> |
| `float HysteresisDelay` | 96 | summary>滞后卸载延迟（秒）。</summary> |
| `float LoadProgress` | 99 | summary>加载进度（0~1，异步加载时有效）。</summary> |
| `Task LoadTask` | 102 | summary>异步加载任务。</summary> |
| `StreamingLayer Layer` | 105 | summary>流送层级（HLOD/Far/Mid/Near/Closeup）。</summary> |
| `string HLODAssetPath` | 108 | summary>HLOD替代资产路径（远距离使用）。</summary> |
| `bool UsingHLOD` | 111 | summary>是否正在使用HLOD显示。</summary> |
| `StreamingLevel(string name, string assetPath, Guid id)` | 114 | summary>创建流送关卡。</summary> |
| `void SetBounds(Vector3 center, Vector3 halfExtents)` | 124 | summary>设置AABB包围盒。</summary> |
| `void AddGameplayReference()` | 131 | summary>请求游戏逻辑强制加载。</summary> |
| `void RemoveGameplayReference()` | 138 | summary>释放游戏逻辑强制加载引用。</summary> |
| `StreamingLevelState State` | 145 |  |
| `Guid Id` | 146 |  |
| `bool IsFrustumVisible` | 147 |  |
| `string Name` | 151 | summary>关卡名称别名。</summary> |
| `StreamingPolicy Policy` | 153 | summary>流送策略。</summary> |
| `bool IsVisible` | 155 | summary>是否可见。</summary> |
| `bool IsPersistent` | 157 | summary>是否常驻（永不卸载）。</summary> |
| `float PredictiveBoost` | 159 | summary>预测加载加成。</summary> |
| `float ImportanceWeight` | 161 | summary>重要性权重。</summary> |
| `int InvisibleFrames` | 163 | summary>连续不可见帧计数。</summary> |
| `bool WasFrustumVisible` | 165 | summary>上一帧是否在视锥内。</summary> |
| `StreamingLodQuality CurrentLod` | 167 | summary>当前 LOD。</summary> |
| `StreamingLodQuality TargetLod` | 169 | summary>目标 LOD。</summary> |
| `CancellationTokenSource? LoadCts` | 171 | summary>加载取消令牌。</summary> |
| `long LoadStartMs` | 173 | summary>加载起始时间戳。</summary> |
| `float LastLoadDurationMs` | 175 | summary>上一次加载耗时（毫秒）。</summary> |
| `long MemoryFootprintBytes` | 177 | summary>已加载内存占用（字节）。</summary> |
| `List<Guid> AssetGuids` | 179 | summary>关联资产 GUID 列表。</summary> |
| `List<int> EntityIds` | 181 | summary>加载成功后生成的实体 ID 列表。</summary> |
| `StreamingLevel()` | 184 | summary>默认构造（供对象初始化器使用）。</summary> |
| `float ComputePriority(Vector3 viewer)` | 191 | summary>计算关卡优先级（越低越优先）。</summary> |
| `StreamingLodQuality SelectLod(Vector3 viewer)` | 198 | summary>根据观察者位置选择目标 LOD。</summary> |
| `bool ShouldBeVisible(Vector3 viewer)` | 208 | summary>是否应可见。</summary> |
| `bool ShouldLoadByDistance(Vector3 viewer)` | 211 | summary>是否应基于距离开始加载。</summary> |
| `bool ShouldUnloadByDistance(Vector3 viewer)` | 214 | summary>是否应基于距离卸载。</summary> |
| `List<string> GetAssetPaths(StreamingLodQuality lod)` | 217 | summary>获取指定 LOD 的资产路径列表。</summary> |

#### `YamaEngine.World.StreamingPriority`

- 类别：`public static class`
- 声明位置：`YamaEngine/World/SceneStreamingSystem.cs:238`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 流送优先级计算器。 / 综合考虑距离、方向、滞后、游戏逻辑强制和大小因素。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Calculate(` | 249 | summary> |
| `static bool IsInViewDirection(Vector3 cameraPos, Vector3 cameraForward, Vector3 levelCenter, float fovHalfAngle = 1.0f)` | 278 | summary> |

#### `YamaEngine.World.LoadStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/SceneStreamingSystem.cs:294`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 流送加载策略。 / /summary>

#### `YamaEngine.World.LoadRequest`

- 类别：`internal struct`
- 声明位置：`YamaEngine/World/SceneStreamingSystem.cs:307`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 加载请求 —— 内部数据结构。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `StreamingLevel Level` | 309 |  |
| `float Priority` | 310 |  |
| `bool IsLoad; // true=加载, false=卸载` | 311 |  |
| `LoadRequest(StreamingLevel level, float priority, bool isLoad)` | 313 |  |

#### `YamaEngine.World.SceneStreamingManager`

- 类别：`public class`
- 声明位置：`YamaEngine/World/SceneStreamingSystem.cs:335`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 场景流送管理器。负责流送世界的分区加载/卸载、优先级排序、内存预算管理。 / 每帧更新流程：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<StreamingLevel> Levels` | 338 | summary>所有流送关卡。</summary> |
| `LoadStrategy Strategy` | 341 | summary>加载策略。</summary> |
| `long SyncLoadThreshold` | 344 | summary>同步加载阈值（小于此内存占用时同步加载）。</summary> |
| `long MemoryBudget` | 347 | summary>内存预算（同时加载的关卡总内存上限）。</summary> |
| `long CurrentMemoryUsage` | 350 | summary>当前已加载关卡总内存。</summary> |
| `Vector3 CameraPosition` | 353 | summary>相机位置。</summary> |
| `Vector3 CameraForward` | 356 | summary>相机朝向。</summary> |
| `float CameraFovHalfAngle` | 359 | summary>相机FOV半角。</summary> |
| `float GlobalHysteresisDelay` | 362 | summary>滞后卸载延迟（秒）。</summary> |
| `int MaxLoadsPerFrame` | 365 | summary>每帧最大加载数量。</summary> |
| `int MaxUnloadsPerFrame` | 368 | summary>每帧最大卸载数量。</summary> |
| `bool StreamingEnabled` | 371 | summary>是否启用流送。</summary> |
| `Action<string, float> OnLoadProgress` | 374 | summary>加载进度回调。</summary> |
| `Action<StreamingLevel> OnLevelLoaded` | 377 | summary>关卡加载完成回调。</summary> |
| `Action<StreamingLevel> OnLevelUnloaded` | 380 | summary>关卡卸载完成回调。</summary> |
| `Action<StreamingLevel> OnLevelLoadStart` | 383 | summary>加载开始回调。</summary> |
| `int MaxAsyncLoads` | 392 | summary>最大同时异步加载数。</summary> |
| `bool LoadingScreenActive` | 395 | summary>加载屏幕状态。</summary> |
| `string LoadingScreenLevelName` | 398 | summary>加载屏幕显示的关卡名称。</summary> |
| `float OverallLoadProgress` | 401 | summary>上次加载进度。</summary> |
| `int LoadedLevelCount` | 404 | summary>统计信息。</summary> |
| `int LoadingLevelCount` | 405 |  |
| `int UnloadedLevelCount` | 406 |  |
| `void RegisterLevel(StreamingLevel level)` | 411 | summary> |
| `void UnregisterLevel(Guid levelId)` | 419 | summary> |
| `void Update(float deltaTime)` | 427 | summary> |
| `void ForceLoadLevel(Guid levelId)` | 658 | summary>强制加载指定关卡（用于过场动画/剧情触发）。</summary> |
| `void ReleaseForceLoad(Guid levelId)` | 670 | summary>释放强制加载引用。</summary> |
| `List<StreamingLevel> GetLoadedLevelsNear(Vector3 position, float radius)` | 677 | summary>获取指定位置附近的已加载关卡列表。</summary> |
| `void SetMemoryBudget(long bytes)` | 692 | summary>设置内存预算。</summary> |

#### `YamaEngine.World.WorldStreamingGridCell`

- 类别：`public class`
- 声明位置：`YamaEngine/World/SceneStreamingSystem.cs:726`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 世界分区Cell —— 一个网格单元，包含该区域内的所有Actor。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CellX` | 729 | summary>Cell 索引（X, Y）。</summary> |
| `int CellY` | 732 | summary>Cell 索引（X, Y）。</summary> |
| `BoundingBox CellBounds` | 735 | summary>Cell 世界空间AABB。</summary> |
| `Vector3 CellCenter` | 738 | summary>Cell 中心点。</summary> |
| `List<string> Actors` | 741 | summary>Cell 内的Actor列表（Actor名称或ID）。</summary> |
| `StreamingLevelState CellState` | 744 | summary>加载状态。</summary> |
| `long MemoryUsage` | 747 | summary>Cell 内存占用。</summary> |
| `float CellPriority` | 750 | summary>Cell 加载优先级。</summary> |
| `StreamingLayer DataLayer` | 753 | summary>数据层（不同距离加载不同层的数据）。</summary> |
| `WorldStreamingGridCell(int x, int y, Vector3 center, Vector3 halfExtents)` | 756 | summary>创建Cell。</summary> |

#### `YamaEngine.World.WorldStreamingGrid`

- 类别：`public class`
- 声明位置：`YamaEngine/World/SceneStreamingSystem.cs:769`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 世界分区系统。将大世界划分为可配置的Grid（网格单元）， / 仅加载相机附近的Cell，实现超大世界的内存管理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CellSize` | 772 | summary>网格单元大小（米）。</summary> |
| `float WorldWidth` | 775 | summary>世界总宽度（米）。</summary> |
| `float WorldDepth` | 778 | summary>世界总深度（米）。</summary> |
| `int GridColumns` | 781 | summary>网格列数。</summary> |
| `int GridRows` | 784 | summary>网格行数。</summary> |
| `WorldStreamingGridCell[,] Cells` | 787 | summary>所有Cell的二维数组。</summary> |
| `List<WorldStreamingGridCell> LoadedCells` | 790 | summary>已加载的Cell列表。</summary> |
| `int LoadCellRadius` | 793 | summary>加载半径（Cell数）。</summary> |
| `int UnloadCellRadius` | 796 | summary>卸载半径（Cell数）。</summary> |
| `(int x, int y) CameraCell` | 799 | summary>相机所在Cell。</summary> |
| `Vector3 WorldOrigin` | 802 | summary>世界原点偏移。</summary> |
| `Action<WorldStreamingGridCell, StreamingLevelState> OnCellStateChanged` | 805 | summary>Cell 状态变化回调。</summary> |
| `WorldStreamingGrid(float cellSize, float worldWidth, float worldDepth)` | 808 | summary>创建世界分区。</summary> |
| `(int x, int y) WorldToCell(Vector3 worldPosition)` | 841 | summary> |
| `Vector3 CellToWorld(int cellX, int cellY)` | 852 | summary> |
| `void Update(Vector3 cameraPosition)` | 862 | summary> |
| `void AddActorToCell(Vector3 position, string actorId)` | 927 | summary>向Cell添加Actor。</summary> |
| `List<WorldStreamingGridCell> GetCellsInRange(Vector3 center, float radius)` | 935 | summary>获取指定范围内的Cell列表。</summary> |

#### `YamaEngine.World.HLODLevel`

- 类别：`public class`
- 声明位置：`YamaEngine/World/SceneStreamingSystem.cs:965`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / HLOD 层级配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Level` | 968 | summary>HLOD 层级编号（0=最远，层级越高越近）。</summary> |
| `float MinDistance` | 971 | summary>该层级的生效距离范围（最小距离）。</summary> |
| `float MaxDistance` | 974 | summary>该层级的生效距离范围（最大距离）。</summary> |
| `float SimplificationRatio` | 977 | summary>该层级的网格简化比例。</summary> |
| `int MaxCellsPerHLOD` | 980 | summary>该层级合并的最大Cell数量。</summary> |
| `string MergedMeshAsset` | 983 | summary>合并后的网格资产路径。</summary> |

#### `YamaEngine.World.HLODManager`

- 类别：`public class`
- 声明位置：`YamaEngine/World/SceneStreamingSystem.cs:990`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / HLOD 管理器。远处的流送关卡使用低细节合并网格替代， / 减少Draw Call和GPU开销。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<HLODLevel> HLODLevels` | 993 | summary>HLOD 层级列表（从远到近排列）。</summary> |
| `bool Enabled` | 999 | summary>是否启用HLOD。</summary> |
| `int AutoGenTriangleThreshold` | 1002 | summary>自动生成HLOD时的网格合并阈值（三角形数）。</summary> |
| `int AutoGenTargetTriangles` | 1005 | summary>自动生成HLOD时的目标三角形数。</summary> |
| `int GetHLODLevelForDistance(float distance)` | 1010 | summary> |
| `string GetHLODAsset(string regionKey, int hlodLevel)` | 1031 | summary> |
| `void RegisterHLODAsset(string regionKey, int hlodLevel, string assetPath)` | 1041 | summary> |
| `void GenerateDefaultHLODLevels(float farDistance = 2000f)` | 1050 | summary> |

### 源文件 `YamaEngine/World/StreamingSystem.cs`

该文件 1422 行；下列 14 个类型声明。
文件级 using（10）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.ECS`, `YamaEngine.Modeling`

#### `YamaEngine.World.StreamingLevelState`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/StreamingSystem.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>流送级别加载状态机。</summary>

#### `YamaEngine.World.StreamingPolicy`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/StreamingSystem.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>流送策略。</summary>

#### `YamaEngine.World.StreamingVolumeShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/StreamingSystem.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>流送体积形状（VolumeBased 策略用）。</summary>

#### `YamaEngine.World.StreamingLodQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/StreamingSystem.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>级别 LOD 质量档位（远距用低精度）。</summary>

#### `YamaEngine.World.WorldBounds`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/StreamingSystem.cs:92`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>世界空间轴对齐包围盒（自包含，避免与其它命名空间的 BoundingBox 冲突）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Center` | 94 |  |
| `Vector3 Extents` | 95 |  |
| `Vector3 Min` | 97 |  |
| `Vector3 Max` | 98 |  |
| `Vector3 Size` | 99 |  |
| `bool Contains(Vector3 p)` | 101 |  |
| `float DistanceToPoint(Vector3 p)` | 108 |  |
| `Vector3 ClosestPoint(Vector3 p)` | 114 |  |
| `static WorldBounds FromMinMax(Vector3 min, Vector3 max)` | 119 |  |
| `static WorldBounds FromCenterSize(Vector3 center, Vector3 size)` | 124 |  |

#### `YamaEngine.World.StreamingVolumeComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/StreamingSystem.cs:138`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 流送体积组件（ECS）。挂载到实体上构成一个触发器体积，玩家进入时触发 / 关联级别（LevelId）的加载，离开时触发卸载。用于 VolumeBased 策略。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid LevelId` | 141 | summary>关联的流送级别 Id。</summary> |
| `StreamingVolumeShape Shape` | 144 | summary>体积形状。</summary> |
| `Vector3 Center` | 147 | summary>世界中心（可由实体 TransformComponent 同步）。</summary> |
| `Vector3 HalfExtents` | 150 | summary>盒体半尺寸。</summary> |
| `float Radius` | 153 | summary>球体半径。</summary> |
| `bool Enabled` | 156 | summary>是否启用。</summary> |
| `bool LoadOnEnter` | 159 | summary>进入时加载。</summary> |
| `bool UnloadOnExit` | 162 | summary>离开时卸载。</summary> |
| `bool SyncFromTransform` | 165 | summary>是否从实体变换同步中心。</summary> |
| `float PriorityBoost` | 168 | summary>进入时的优先级加成。</summary> |
| `bool Contains(Vector3 p)` | 171 | summary>点是否在体积内。</summary> |

#### `YamaEngine.World.StreamingMetrics`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/StreamingSystem.cs:194`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>流送性能指标。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalLoads` | 196 |  |
| `int TotalUnloads` | 197 |  |
| `double TotalLoadTimeMs` | 198 |  |
| `double AvgLoadTimeMs` | 199 |  |
| `float MaxLoadTimeMs` | 200 |  |
| `long CurrentMemoryBytes` | 201 |  |
| `long PeakMemoryBytes` | 202 |  |
| `int QueueLength` | 203 |  |
| `int ActiveJobs` | 204 |  |
| `int LevelsLoaded` | 205 |  |
| `int LevelsVisible` | 206 |  |
| `long MemoryBudgetBytes` | 211 | summary>内存预算上限（字节）。</summary> |
| `int PredictiveHits` | 214 | summary>预测加载命中次数。</summary> |
| `int PredictiveTotal` | 217 | summary>预测加载总请求数。</summary> |
| `float PredictiveHitRate` | 220 | summary>预测命中率。</summary> |
| `float FrameLoadBudgetUsedMs` | 224 | summary>每帧平均加载耗时（毫秒）。</summary> |
| `float MemoryUsageRatio` | 227 | summary>内存使用率。</summary> |
| `void RecordLoad(float durationMs, long memoryBytes)` | 232 |  |
| `void RecordUnload(long memoryBytes)` | 244 |  |
| `void RecordPredictiveHit()` | 253 |  |
| `void RecordPredictiveRequest()` | 258 |  |
| `string Snapshot()` | 263 |  |

#### `YamaEngine.World.PredictiveStreamingLoader`

- 类别：`public class`
- 声明位置：`YamaEngine/World/StreamingSystem.cs:295`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 预测加载器。基于视点移动速度和方向，预测玩家即将到达的区域， / 提前对这些区域的级别发出预加载请求（给较低优先级）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float LookAheadSeconds` | 304 | summary>前瞻时间（秒）。</summary> |
| `float MinSpeedThreshold` | 307 | summary>最小预测速度阈值（低于此速度不预测）。</summary> |
| `bool HasPrediction` | 313 | summary>是否有有效预测。</summary> |
| `Vector3 PredictedPosition` | 316 | summary>预测的未来视点位置。</summary> |
| `Vector3 CurrentVelocity` | 319 | summary>当前速度。</summary> |
| `void Update(Vector3 currentPos, float dt)` | 324 | summary> |
| `void Reset()` | 365 | summary>重置预测状态。</summary> |

#### `YamaEngine.World.StreamingThreadPool`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/World/StreamingSystem.cs:381`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 流送后台加载线程池。使用 SemaphoreSlim 控制最大并发数， / 所有磁盘 I/O 操作通过此线程池执行，避免阻塞主线程。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxConcurrency` | 389 | summary>最大并发数。</summary> |
| `int ActiveCount` | 392 | summary>当前活跃任务数。</summary> |
| `bool HasAvailableSlot` | 398 | summary>是否有可用槽位。</summary> |
| `StreamingThreadPool(int maxConcurrency)` | 403 |  |
| `async Task<T> Submit<T>(Func<CancellationToken, Task<T>> work)` | 412 | summary> |
| `async Task Submit(Action<CancellationToken> work)` | 429 | summary>提交无返回值的后台任务。</summary> |
| `void Shutdown()` | 446 | summary>关闭线程池，取消所有等待中的任务。</summary> |
| `void Dispose()` | 451 |  |

#### `YamaEngine.World.ResourcePriorityScheduler`

- 类别：`public class`
- 声明位置：`YamaEngine/World/StreamingSystem.cs:467`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 资源优先级调度器。对所有待加载资源进行综合优先级计算和调度， / 确保最重要的资源（近距/可见/高重要性）优先加载。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 473 | summary>请求总数。</summary> |
| `float DistanceWeight` | 479 | summary>权重配置。</summary> |
| `float VisibilityWeight` | 480 |  |
| `float ImportanceWeight` | 481 |  |
| `float PredictiveWeight` | 482 |  |
| `void Remove(Guid resourceId)` | 503 | summary>移除指定资源的请求。</summary> |
| `void Clear()` | 544 | summary>清空所有请求。</summary> |

#### `YamaEngine.World.PriorityRequest`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/World/StreamingSystem.cs:551`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>优先级请求。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid ResourceId` | 553 |  |
| `float ComputedPriority` | 554 |  |
| `float DistanceScore` | 555 |  |
| `float VisibilityScore` | 556 |  |
| `float ImportanceScore` | 557 |  |
| `float PredictiveScore` | 558 |  |
| `DateTime RequestTime` | 559 |  |
| `int TargetLod` | 560 |  |

#### `YamaEngine.World.WorldComposition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/StreamingSystem.cs:570`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 世界组合：管理一个世界中所有流送级别的注册、查询与优先级更新。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<StreamingLevel> Levels` | 575 |  |
| `int Count` | 576 |  |
| `StreamingLevel AddLevel(StreamingLevel level)` | 578 |  |
| `StreamingLevel CreateLevel(string name, WorldBounds bounds, StreamingPolicy policy = StreamingPolicy.DistanceBased)` | 589 |  |
| `bool RemoveLevel(Guid id)` | 595 |  |
| `StreamingLevel? GetLevel(Guid id)` | 606 |  |
| `StreamingLevel? GetLevelByName(string name)` | 608 |  |
| `void UpdatePriorities(Vector3 viewer)` | 614 |  |
| `List<StreamingLevel> GetLevelsInState(StreamingLevelState state)` | 623 |  |
| `List<StreamingLevel> GetLevelsNear(Vector3 position, float maxDistance)` | 631 | summary>获取在指定位置附近的级别（按距离排序）。</summary> |
| `void Clear()` | 639 |  |

#### `YamaEngine.World.VisibilityManager`

- 类别：`public class`
- 声明位置：`YamaEngine/World/StreamingSystem.cs:654`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 可见性管理器。基于视锥剔除 + 距离剔除 + 迟滞判定， / 确定哪些级别应在当前帧可见。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EnableFrustumCulling` | 657 | summary>是否启用视锥剔除。</summary> |
| `int HysteresisFrames` | 660 | summary>可见性迟滞帧数（连续 N 帧不可见才判定为不可见）。</summary> |
| `float MaxVisibilityDistance` | 663 | summary>最大可见距离（超出此距离即使视锥内也不可见）。</summary> |
| `void SetViewProjection(Matrix4x4 viewProj)` | 675 | summary>设置视锥矩阵。</summary> |
| `bool UpdateVisibility(StreamingLevel level, Vector3 viewer)` | 685 | summary> |

#### `YamaEngine.World.StreamingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/StreamingSystem.cs:770`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：40
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 流送系统：每帧检查流送体积/距离与玩家位置，异步加载/卸载级别。 / 后台线程负责资产 IO（EditableMesh.Read），主线程负责创建 ECS 实体（受预算限制）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<StreamingLevel>? OnLevelLoaded` | 775 | summary>流送级别加载完成事件。</summary> |
| `event Action<StreamingLevel>? OnLevelUnloaded` | 777 | summary>流送级别卸载完成事件。</summary> |
| `event Action<StreamingLevel>? OnLevelVisible` | 779 | summary>流送级别变为可见事件。</summary> |
| `event Action<StreamingLevel>? OnLevelHidden` | 781 | summary>流送级别变为不可见事件。</summary> |
| `event Action<StreamingLevel, string>? OnLevelLoadFailed` | 783 | summary>流送级别加载失败事件。</summary> |
| `event Action<float>? OnMemoryPressure` | 785 | summary>内存压力事件。</summary> |
| `float MaxLoadTimePerFrameMs` | 814 | summary>每帧主线程实例化预算（毫秒）。</summary> |
| `int MaxConcurrentLoads` | 817 | summary>最大并发后台加载作业数。</summary> |
| `bool EnablePredictiveLoading` | 820 | summary>是否启用预测加载。</summary> |
| `float PredictiveLookAheadSeconds` | 823 | summary>预测加载前瞻时间（秒）。</summary> |
| `long MemoryBudgetBytes` | 830 | summary>内存预算上限（字节）。</summary> |
| `string Name` | 841 | summary>系统名称。</summary> |
| `WorldComposition Composition` | 844 | summary>世界组合。</summary> |
| `StreamingMetrics Metrics` | 847 | summary>性能指标。</summary> |
| `MemoryBudgetManager MemoryManager` | 850 | summary>内存预算管理器。</summary> |
| `VisibilityManager Visibility` | 853 | summary>可见性管理器。</summary> |
| `PredictiveStreamingLoader Predictor` | 856 | summary>预测加载器。</summary> |
| `ResourcePriorityScheduler Scheduler` | 859 | summary>资源优先级调度器。</summary> |
| `StreamingSystem(WorldComposition composition, YamaEngine.Assets.AssetDatabase? assetDb = null)` | 865 |  |
| `void Update(float dt, YamaEngine.ECS.World world)` | 881 | summary>ISystem.Update — 通过 World 获取 ECS 并委托到内部更新。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 895 | summary> |
| `void SetViewerPosition(Vector3 position)` | 944 |  |
| `void ClearViewerPosition()` | 950 |  |
| `void SetViewProjection(Matrix4x4 viewProj)` | 953 | summary>设置视锥矩阵（用于可见性剔除）。</summary> |
| `void RequestLoad(Guid levelId)` | 960 |  |
| `void RequestUnload(Guid levelId)` | 961 |  |
| `Guid LevelId` | 1402 |  |
| `float Priority` | 1403 |  |
| `StreamingLodQuality Lod` | 1404 |  |
| `Guid LevelId` | 1409 |  |
| `StreamingLodQuality Lod` | 1410 |  |
| `long StartMs` | 1411 |  |
| `CancellationTokenSource Cts = new()` | 1412 |  |
| `Task Task = Task.CompletedTask` | 1413 |  |
| `List<string> AssetPaths = new()` | 1414 |  |
| `List<EditableMesh> LoadedMeshes = new()` | 1415 |  |
| `long LoadedBytes` | 1416 |  |
| `Exception? Error` | 1417 |  |
| `bool IsCancelled` | 1418 |  |
| `string? ErrorMessage` | 1419 |  |

### 源文件 `YamaEngine/World/TerrainSystem.cs`

该文件 245 行；下列 11 个类型声明。

#### `YamaEngine.World.TerrainConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/TerrainSystem.cs:3`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Resolution = 513; public float Size = 2000, MaxHeight = 500` | 5 |  |
| `int SplatmapRes = 256; public int ControlTexCount = 4` | 6 |  |
| `int DetailRes = 1024; public float DetailDist = 200, GrassDist = 120, TreeDist = 2000` | 7 |  |
| `int MaxTrees = 5000, MaxGrass = 10000` | 8 |  |
| `float LOD0 = 100, LOD1 = 200, LOD2 = 500, LOD3 = 1000` | 9 |  |
| `bool EnablePhysics = true, EnableGrass = true, EnableTrees = true` | 10 |  |
| `TerrainConfig()` | 11 |  |

#### `YamaEngine.World.TerrainHeightmap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/TerrainSystem.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Res` | 17 |  |
| `float QuadSize` | 20 | summary>小区块世界尺寸（米），用于按世界坐标采样。</summary> |
| `Vector2 WorldOrigin` | 23 | summary>地形世界原点（XZ 平面）。</summary> |
| `float HeightRange` | 26 | summary>高度范围（米），最大高度减最小高度。</summary> |
| `float MinHeight` | 28 | summary>最小高度（米）。</summary> |
| `float MaxHeight` | 30 | summary>最大高度（米）。</summary> |
| `RHITexture HeightTexture` | 33 | summary>高度纹理（GPU 资源，可选，配合作物分布渲染使用）。</summary> |
| `RHITexture NormalTexture` | 35 | summary>法线纹理（GPU 资源，可选）。</summary> |
| `TerrainHeightmap(int r, float s, float mh)` | 37 |  |
| `float SampleWorldHeight(Vector3 w)` | 40 | summary>按世界坐标采样地形高度。</summary> |
| `float GetH(int x, int y)` | 41 |  |
| `void SetH(int x, int y, float v)` | 42 |  |
| `float Sample(Vector3 w)` | 44 |  |
| `Vector3 Normal(Vector3 w)` | 53 |  |
| `void GenerateFlat()` | 59 |  |
| `void GeneratePerlin(float amp=50, float freq=0.005f, int octs=4)` | 61 |  |
| `void AddHill(int cx,int cy,float r,float h)` | 71 |  |
| `void Erode(int iters=500, float rain=0.01f)` | 78 |  |

#### `YamaEngine.World.TerrainSplatmap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/TerrainSystem.cs:114`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TerrainSplatmap(int r,int l)` | 117 |  |
| `float Get(int x,int y,int l)` | 118 |  |
| `void Set(int x,int y,int l,float w)` | 119 |  |
| `float[] Sample(Vector3 w,float size)` | 121 |  |
| `void Paint(int cx,int cy,float r,int l,float s)` | 131 |  |

#### `YamaEngine.World.TerrainGrass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/TerrainSystem.cs:142`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`

#### `YamaEngine.World.Patch`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/TerrainSystem.cs:144`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 146 |  |
| `void Gen(TerrainHeightmap hm,float sp=2f,float j=0.5f,int max=10000)` | 148 |  |
| `Patch[] Visible(Vector3 cam,float md)` | 155 |  |

#### `YamaEngine.World.TerrainTrees`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/TerrainSystem.cs:159`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`

#### `YamaEngine.World.T`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/TerrainSystem.cs:161`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 163 |  |
| `void Gen(TerrainHeightmap hm,int c,float mn=1,float mx=450,int max=5000)` | 165 |  |
| `T[] Visible(Vector3 cam,float md)` | 172 |  |

#### `YamaEngine.World.TerrainWater`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/TerrainSystem.cs:175`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Level=0;public Vector2 FlowDir=new(1,0);public float FlowSpeed=1` | 177 |  |
| `float WaveAmplitude=0.5f,WaveFrequency=0.02f,WaveSpeed=0.5f` | 178 |  |
| `Vector4 ShallowColor=new(0.2f,0.5f,0.7f,1),DeepColor=new(0,0.1f,0.2f,1)` | 179 |  |
| `float Clarity=5f,ReflectionIntensity=0.3f` | 180 |  |
| `float WaveHeight(Vector3 pos,float time)` | 182 |  |
| `Vector3 WaveNormal(Vector3 pos,float time,float eps=0.5f)` | 191 |  |

#### `YamaEngine.World.TerrainDebugger`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/TerrainSystem.cs:199`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`

#### `YamaEngine.World.DebugInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/TerrainSystem.cs:201`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Pos;public float Height,NormalX,NormalY,NormalZ,Slope` | 203 |  |
| `float[] SplatWeights;public bool Underwater` | 204 |  |
| `DebugInfo SampleAt(TerrainHeightmap hm,TerrainSplatmap? sm,TerrainWater? w,Vector3 pos)` | 207 |  |
| `string GetProfile(TerrainHeightmap hm)` | 214 |  |

#### `YamaEngine.World.TerrainCollider`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/TerrainSystem.cs:223`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TerrainCollider(TerrainHeightmap hm)` | 226 |  |
| `bool Raycast(Vector3 origin,Vector3 dir,out float t,out Vector3 hitPoint)` | 228 |  |
| `bool Sample(Vector3 pos,out float h,out Vector3 normal)` | 240 |  |

### 源文件 `YamaEngine/World/WeatherSystem.cs`

该文件 1099 行；下列 16 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Audio`, `YamaEngine.Particles`, `YamaEngine.RHI`, `YamaEngine.Rendering`

#### `YamaEngine.World.WeatherType`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>天气类型。每种类型对应一组完整的视觉/物理参数配置。</summary>

#### `YamaEngine.World.FogType`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>雾的类型。</summary>

#### `YamaEngine.World.PrecipitationType`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>降水粒子类型。</summary>

#### `YamaEngine.World.WeatherTransitionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>天气过渡方式。</summary>

#### `YamaEngine.World.CelestialBody`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:95`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 天体（太阳或月亮）的运行状态。基于简化天文模型由"当日时间"与"纬度" / 计算高度角/方位角，进而得到世界空间方向向量。太阳用于驱动大气散射；

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Elevation` | 98 | summary>高度角（弧度，0=地平线，π/2=正上方）。</summary> |
| `float Azimuth` | 100 | summary>方位角（弧度，正北=0，顺时针）。</summary> |
| `Vector3 Direction` | 102 | summary>世界空间方向（指向天体，已归一化）。</summary> |
| `float Intensity` | 104 | summary>照明强度 (0~1)，随高度角变化（地平线下为 0）。</summary> |
| `static CelestialBody ComputeSun(float hour, float latitude, float declination)` | 112 | summary> |
| `static CelestialBody ComputeMoon(float hour, float latitude, float phase)` | 154 | summary> |

#### `YamaEngine.World.DayNightCycle`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:176`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 昼夜循环控制器。维护"当日时间"并按真实/缩放速率推进，计算太阳与月亮 / 位置，插值天空颜色，控制星光强度。把太阳方向/照度写入共享的

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TimeOfDay = 8f` | 179 | summary>当日时间（小时，0~24）。12=正午，0/24=午夜。</summary> |
| `float DayLengthSeconds = 1200f` | 181 | summary>一天对应的现实秒数（默认 1200 秒=20 分钟一个昼夜）。</summary> |
| `float Latitude = 35f * MathF.PI / 180f` | 183 | summary>场景纬度（弧度，北半球为正）。</summary> |
| `int DayOfYear = 172` | 185 | summary>一年中的天数 [1,365]，用于计算太阳赤纬。</summary> |
| `float MoonPhase = 0.5f` | 187 | summary>月相 [0,1]。</summary> |
| `CelestialBody Sun` | 190 | summary>当前太阳。</summary> |
| `CelestialBody Moon` | 192 | summary>当前月亮。</summary> |
| `Vector3 DayZenithColor = new(0.25f, 0.45f, 0.85f)` | 196 | summary>正午天顶颜色。</summary> |
| `Vector3 DayHorizonColor = new(0.65f, 0.78f, 0.92f)` | 198 | summary>正午地平线颜色。</summary> |
| `Vector3 SunsetColor = new(0.95f, 0.45f, 0.20f)` | 200 | summary>日出/日落地平线颜色。</summary> |
| `Vector3 NightZenithColor = new(0.02f, 0.03f, 0.08f)` | 202 | summary>夜间天顶颜色。</summary> |
| `Vector3 NightHorizonColor = new(0.05f, 0.06f, 0.12f)` | 204 | summary>夜间地平线颜色。</summary> |
| `Vector3 CurrentZenithColor` | 207 | summary>当前天顶颜色（插值后）。</summary> |
| `Vector3 CurrentHorizonColor` | 209 | summary>当前地平线颜色（插值后）。</summary> |
| `float StarIntensity` | 211 | summary>当前星光强度 [0,1]。</summary> |
| `float SunIlluminanceScale = 100000f` | 213 | summary>太阳照度倍率（写入 AtmosphereSettings.SunIlluminance）。</summary> |
| `float MoonIlluminanceScale = 0.3f` | 215 | summary>月光照度倍率。</summary> |
| `AtmosphereSettings? Atmosphere` | 218 | summary>共享的大气设置（由 WeatherSystem 注入，与 AtmosphereRenderer 共用同一实例）。</summary> |
| `void Update(float dt)` | 221 | summary>推进时间并重算所有派生量。</summary> |
| `void SetTime(float hour)` | 285 | summary>设置到指定时间（小时）。</summary> |

#### `YamaEngine.World.WeatherProfile`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:296`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 单种天气的完整参数配置。包含云、降水、雾、风、闪电、环境效果等参数。 / 天气过渡即在两个 Profile 之间按权重混合这些数值。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WeatherType Type` | 298 |  |
| `float CloudCoverage = 0.3f` | 300 | summary>云覆盖率 [0,1]。</summary> |
| `float CloudDensity = 1f` | 302 | summary>云密度倍率。</summary> |
| `PrecipitationType Precipitation = PrecipitationType.None` | 304 | summary>降水类型。</summary> |
| `float PrecipitationIntensity = 1f` | 306 | summary>降水强度（粒子发射速率倍率）。</summary> |
| `FogType Fog = FogType.None` | 308 | summary>雾类型。</summary> |
| `float FogDensity = 0.02f` | 310 | summary>雾密度。</summary> |
| `float FogStartHeight = 0f` | 312 | summary>雾起始高度（高度雾用）。</summary> |
| `float FogHeightFalloff = 0.5f` | 314 | summary>雾衰减高度（高度雾用，越高越稀薄）。</summary> |
| `Vector2 WindDirection = new(1f, 0f)` | 316 | summary>风向（水平，归一化）。</summary> |
| `float WindSpeed = 5f` | 318 | summary>风速 (m/s)。</summary> |
| `float WindTurbulence = 0.2f` | 320 | summary>风湍流强度（Curl Noise 幅度）。</summary> |
| `bool EnableLightning` | 322 | summary>是否启用闪电。</summary> |
| `float LightningFrequency = 6f` | 324 | summary>闪电频率（每分钟次数）。</summary> |
| `float AmbientScale = 1f` | 326 | summary>环境光倍率（影响整体明暗）。</summary> |
| `Vector3 SkyTint = new(1f, 1f, 1f)` | 328 | summary>天顶颜色染色。</summary> |
| `Vector3 FogColor = new(0.7f, 0.75f, 0.8f)` | 330 | summary>雾颜色。</summary> |
| `WeatherProfile(WeatherType type)` | 333 | summary>构造默认 Profile。</summary> |
| `static WeatherProfile Lerp(WeatherProfile a, WeatherProfile b, float t)` | 386 | summary>在两个 Profile 间按权重 t [0,1] 线性混合，返回新 Profile。</summary> |

#### `YamaEngine.World.FogSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:419`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 雾效系统。把当前雾参数写入大气设置，支持指数雾/高度雾/体积雾三种模型。 / 体积雾额外提供一个参与介质密度场接口（由渲染管线采样）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FogType Type = FogType.None` | 422 | summary>雾类型。</summary> |
| `float Density = 0.02f` | 424 | summary>雾密度。</summary> |
| `float StartHeight` | 426 | summary>雾起始高度。</summary> |
| `float HeightFalloff = 0.5f` | 428 | summary>高度衰减。</summary> |
| `Vector3 Color = new(0.7f, 0.75f, 0.8f)` | 430 | summary>雾颜色。</summary> |
| `float VolumetricMaxDistance = 2000f` | 432 | summary>体积雾参与介质最大距离。</summary> |
| `AtmosphereSettings? Atmosphere` | 435 | summary>共享大气设置。</summary> |
| `void Apply()` | 438 | summary>按当前参数更新大气雾设置。</summary> |
| `float SampleHeightFog(float worldHeight)` | 466 | summary> |

#### `YamaEngine.World.WindField`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:482`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 全局风力场。提供方向/风速，并叠加 Curl Noise 扰动，供植被摆动、 / 粒子漂移、体积云运动、水面波纹共同采样。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Direction = new(1f, 0f)` | 485 | summary>全局风向（水平，归一化）。</summary> |
| `float Speed = 5f` | 487 | summary>全局风速 (m/s)。</summary> |
| `float Turbulence = 0.2f` | 489 | summary>湍流强度（噪声幅度占比）。</summary> |
| `float GustFrequency = 0.3f` | 491 | summary>阵风频率 (Hz)。</summary> |
| `void Update(float dt)` | 496 | summary>推进风力场时间，更新阵风相位。</summary> |
| `Vector3 Sample(Vector3 worldPos)` | 502 | summary> |
| `float CurrentSpeed` | 521 | summary>瞬时风速标量（含阵风）。</summary> |

#### `YamaEngine.World.PrecipitationSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:532`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 降水系统。基于 GPU 粒子系统发射雨滴/雪花。雨滴高速竖直下落、细长拉伸； / 雪花低速飘落、随风摆动。降水强度控制发射速率。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GPUParticleSystem? Particles` | 535 | summary>GPU 粒子系统引用。</summary> |
| `PrecipitationType Type = PrecipitationType.None` | 537 | summary>降水类型。</summary> |
| `float Intensity = 1f` | 539 | summary>降水强度（发射速率倍率）。</summary> |
| `float CoverageRadius = 500f` | 541 | summary>降水覆盖范围半径（粒子发射盒半边长）。</summary> |
| `float Height = 300f` | 543 | summary>降水高度（发射盒顶部相对相机的高度）。</summary> |
| `Vector3 CameraPosition` | 545 | summary>当前相机位置（发射盒跟随相机）。</summary> |
| `void Update(float dt, Vector3 cameraPos, in WindField wind)` | 550 | summary>按当前参数更新降水发射状态。</summary> |
| `void SetType(PrecipitationType type)` | 598 | summary>切换降水类型。</summary> |

#### `YamaEngine.World.LightningSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:616`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 闪电系统。在暴风雨天气下按频率随机触发闪电，触发后产生一次"延迟照明 / 天花板"：环境光强度瞬时提升，随后按指数衰减，模拟闪电照亮整个天空。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 619 | summary>是否启用。</summary> |
| `float FrequencyPerMinute = 6f` | 621 | summary>闪电频率（每分钟次数）。</summary> |
| `float PeakIntensity = 3f` | 623 | summary>闪光强度峰值。</summary> |
| `float DecayTau = 0.25f` | 625 | summary>闪光衰减时间常数（秒，指数衰减）。</summary> |
| `float ThunderDelay = 2f` | 627 | summary>闪光到雷声的延迟（秒，按距离近似，约 3s/km）。</summary> |
| `string ThunderClipName = "Thunder"` | 629 | summary>雷声音频片段名。</summary> |
| `float FlashIntensity` | 632 | summary>当前闪光强度（衰减中）。</summary> |
| `AudioSystem? Audio` | 634 | summary>音频系统引用（播放雷声）。</summary> |
| `void Update(float dt, Vector3 listenerPos, float coverageRadius)` | 642 | summary>每帧更新：倒计时触发、衰减闪光、延迟播放雷声。</summary> |
| `void Reset()` | 686 | summary>立即停止所有闪光。</summary> |

#### `YamaEngine.World.WeatherEnvironmentEffects`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:698`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 天气对环境的累积影响。维护地表湿润度、积水深度、积雪厚度三项标量场， / 它们随天气状态缓慢累积或蒸发，并供材质/着色器采样以表现湿润反光、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Wetness` | 701 | summary>地表湿润度 [0,1]。</summary> |
| `float PuddleDepth` | 703 | summary>积水深度 (m)。</summary> |
| `float SnowAccumulation` | 705 | summary>积雪厚度 (m)。</summary> |
| `float WetnessAccumulateRate = 0.05f` | 708 | summary>湿润累积速率（每秒，雨天为正）。</summary> |
| `float WetnessEvaporateRate = 0.02f` | 710 | summary>湿润蒸发速率（每秒，晴天为正）。</summary> |
| `float SnowAccumulateRate = 0.01f` | 712 | summary>积雪累积速率。</summary> |
| `float SnowMeltRate = 0.005f` | 714 | summary>积雪融化速率。</summary> |
| `void Update(float dt, WeatherType current, float precipitationIntensity)` | 719 | summary> |
| `void Reset()` | 745 | summary>重置所有效果（场景切换时）。</summary> |

#### `YamaEngine.World.VolumetricCloudInterface`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:758`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 体积云渲染接口。把天气系统的云参数（覆盖率/密度/风向/风速）下发到 / see cref="AtmosphereRenderer"/> 共享的 <see cref="AtmosphereSettings"/>，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AtmosphereSettings? Atmosphere` | 761 | summary>共享大气设置。</summary> |
| `float Coverage = 0.5f` | 763 | summary>当前云覆盖率。</summary> |
| `float Density = 1f` | 765 | summary>当前云密度。</summary> |
| `Vector2 WindDirection = new(1f, 0f)` | 767 | summary>云层风向。</summary> |
| `float WindSpeed = 15f` | 769 | summary>云层风速。</summary> |
| `bool Enabled = true` | 771 | summary>是否启用体积云。</summary> |
| `void Apply()` | 774 | summary>把云参数写入大气设置。</summary> |
| `void SyncFromWind(in WindField wind)` | 785 | summary>由风力场驱动云层移动方向与速度。</summary> |

#### `YamaEngine.World.WeatherStateMachine`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:800`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 天气状态机。维护当前天气与目标天气，并在两者间按过渡时长与模式平滑 / 混合，输出一个实时 <see cref="WeatherProfile"/>。过渡完成即切换状态。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WeatherType CurrentType` | 803 | summary>当前天气类型（过渡完成后更新）。</summary> |
| `WeatherType TargetType` | 805 | summary>目标天气类型。</summary> |
| `WeatherTransitionMode TransitionMode = WeatherTransitionMode.EaseInOut` | 807 | summary>过渡模式。</summary> |
| `float TransitionDuration = 10f` | 809 | summary>过渡时长（秒）。</summary> |
| `float TransitionProgress = 1f` | 811 | summary>过渡进度 [0,1]。</summary> |
| `WeatherProfile CurrentProfile` | 815 | summary>当前混合后的实时 Profile。</summary> |
| `WeatherStateMachine()` | 817 |  |
| `void SetWeather(WeatherType target, float transitionDuration = -1f,` | 825 | summary>请求切换到目标天气，启动过渡。</summary> |
| `void SetWeatherInstant(WeatherType target)` | 842 | summary>立即切换（无过渡）。</summary> |
| `void Update(float dt)` | 851 | summary>每帧推进过渡，更新 CurrentProfile。</summary> |
| `WeatherProfile GetProfile(WeatherType t)` | 878 | summary>获取某天气类型的原始 Profile（可外部修改后生效）。</summary> |

#### `YamaEngine.World.WeatherMathHelper`

- 类别：`public static class`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:886`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary>少量数学辅助函数，避免依赖外部库。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Lerp(float a, float b, float t)` | 889 | summary>线性插值。</summary> |
| `static float Clamp(float v, float min, float max)` | 891 | summary>钳制。</summary> |
| `static float Smoothstep(float edge0, float edge1, float x)` | 894 | summary>平滑阶跃。</summary> |

#### `YamaEngine.World.WeatherSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WeatherSystem.cs:912`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 天气系统顶层编排器。聚合昼夜循环、天气状态机、雾、风、降水、闪电、 / 体积云接口、环境效果等子系统，统一每帧推进，并把结果写入共享的

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AtmosphereSettings Atmosphere` | 915 | summary>共享大气设置（与 AtmosphereRenderer 共用同一实例）。</summary> |
| `AtmosphereRenderer? AtmosphereRenderer` | 917 | summary>大气渲染器引用（可选，用于访问子渲染器）。</summary> |
| `GPUParticleSystem? Particles` | 919 | summary>GPU 粒子系统（降水）。</summary> |
| `AudioSystem? Audio` | 921 | summary>音频系统（雷声）。</summary> |
| `RHIDevice? Device` | 923 | summary>RHI 设备（可选，用于体积雾/闪电纹理）。</summary> |
| `readonly DayNightCycle DayNight = new()` | 927 | summary>昼夜循环。</summary> |
| `readonly WeatherStateMachine StateMachine = new()` | 929 | summary>天气状态机。</summary> |
| `readonly FogSystem Fog = new()` | 931 | summary>雾效系统。</summary> |
| `readonly WindField Wind = new()` | 933 | summary>风力场。</summary> |
| `readonly PrecipitationSystem Precipitation = new()` | 935 | summary>降水系统。</summary> |
| `readonly LightningSystem Lightning = new()` | 937 | summary>闪电系统。</summary> |
| `readonly VolumetricCloudInterface Clouds = new()` | 939 | summary>体积云接口。</summary> |
| `readonly WeatherEnvironmentEffects Environment = new()` | 941 | summary>环境效果。</summary> |
| `bool PauseDayNight` | 944 | summary>是否暂停昼夜推进（仍推进天气）。</summary> |
| `float PrecipitationRadius = 500f` | 946 | summary>降水覆盖半径。</summary> |
| `WeatherSystem(AtmosphereSettings atmosphere)` | 951 | summary> |
| `void BindSystems(AtmosphereRenderer? renderer, GPUParticleSystem? particles,` | 963 | summary>绑定引擎子系统引用（在引擎启动后调用）。</summary> |
| `void SetWeather(WeatherType target, float transitionDuration = 10f,` | 975 | summary>请求切换天气（带过渡）。</summary> |
| `void SetWeatherInstant(WeatherType target)` | 980 | summary>立即切换天气。</summary> |
| `void SetTimeOfDay(float hour)` | 983 | summary>设置当日时间（小时）。</summary> |
| `void Update(float dt, Vector3 cameraPos)` | 993 | summary> |
| `(Vector3 zenith, Vector3 horizon) GetSkyColors()` | 1064 | summary>获取当前天空颜色（含天气染色）。</summary> |
| `float GetStarIntensity()` | 1079 | summary>获取当前星光强度（夜间 + 无厚重云层时显现）。</summary> |
| `Vector3 GetMoonDirection()` | 1087 | summary>获取当前月光方向（用于海面高光/夜间阴影）。</summary> |
| `void Reset()` | 1090 | summary>重置天气系统（场景切换）。</summary> |

### 源文件 `YamaEngine/World/WorldStreamingGrid.cs`

该文件 1826 行；下列 13 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.Rendering`

#### `YamaEngine.World.CellState`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/WorldStreamingGrid.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 分区单元状态机。 / Unloaded → Loading → Loaded → Active → Unloading → Unloaded

#### `YamaEngine.World.DataLayerLoadingStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/WorldStreamingGrid.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 数据层加载策略：决定数据层在运行时如何加载。 / /summary>

#### `YamaEngine.World.HlodSourceMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/WorldStreamingGrid.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / HLOD 模型来源类型。 / /summary>

#### `YamaEngine.World.SubLevelState`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/WorldStreamingGrid.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 子关卡加载状态。 / /summary>

#### `YamaEngine.World.WorldCell`

- 类别：`public partial class`
- 声明位置：`YamaEngine/World/WorldStreamingGrid.cs:99`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：32
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 世界分区单元。代表空间哈希网格中一个单元格的全部数据。 / 标记为 partial: 在 WorldStreamingGridSystem.cs 中扩展 Hash 标识与数据包字段。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridX` | 101 |  |
| `int GridY` | 102 |  |
| `int GridZ` | 103 |  |
| `Guid Id` | 104 |  |
| `string Name` | 105 |  |
| `Vector3 Center` | 106 |  |
| `float Size` | 107 |  |
| `CellState State` | 108 |  |
| `float LoadProgress` | 109 |  |
| `readonly List<int> EntityIds = new()` | 110 |  |
| `readonly List<Guid> AssetIds = new()` | 111 |  |
| `DateTime LastAccessTime` | 112 |  |
| `float PriorityScore` | 113 |  |
| `bool IsPersistent` | 114 |  |
| `bool IsAlwaysLoaded` | 115 |  |
| `int ReferenceCount` | 116 |  |
| `float LastStreamedLod` | 117 |  |
| `long MemoryFootprintKB` | 118 |  |
| `readonly HashSet<Guid> DataLayerIds = new()` | 123 | summary>所属数据层 Id 集合（一个 Cell 可属于多个数据层）。</summary> |
| `Guid? SubLevelId` | 126 | summary>所属子关卡 Id（null 表示属于主关卡）。</summary> |
| `Guid? HlodAssetId` | 129 | summary>HLOD 资产 ID（null 表示无 HLOD）。</summary> |
| `float HlodSwitchDistance = 512f` | 132 | summary>HLOD 切换距离（超过此距离时使用 HLOD 替代原始网格）。</summary> |
| `bool IsUsingHlod` | 135 | summary>当前是否正在使用 HLOD 渲染。</summary> |
| `float ImportanceWeight = 1f` | 138 | summary>重要性权重（由关卡设计师手动设置，影响优先级）。</summary> |
| `bool IsFrustumVisible` | 141 | summary>视锥可见性标记（每帧由可见性系统更新）。</summary> |
| `bool WasFrustumVisible` | 144 | summary>上一帧是否可见（用于 hysteresis 可见性判定）。</summary> |
| `CancellationTokenSource? LoadCts` | 147 | summary>加载取消令牌。</summary> |
| `Task? LoadTask` | 150 | summary>异步加载任务句柄。</summary> |
| `float[] LodDistances =` | 153 | summary>LOD 0~3 的加载距离阈值。</summary> |
| `int CurrentLodLevel` | 156 | summary>当前 LOD 等级（0=最高，3=最低）。</summary> |
| `int TargetLodLevel` | 159 | summary>目标 LOD 等级。</summary> |
| `BoundingBox Bounds` | 161 |  |

#### `YamaEngine.World.StreamingOptions`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/WorldStreamingGrid.cs:180`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CellSize` | 182 |  |
| `int LoadRadius` | 183 |  |
| `int UnloadRadius` | 184 |  |
| `int MaxConcurrentLoads` | 185 |  |
| `int MaxActiveCells` | 186 |  |
| `bool AsyncLoading` | 187 |  |
| `bool PersistentEditorCells` | 188 |  |
| `float LODDistanceFactor` | 189 |  |
| `bool EnableDataLayers` | 194 | summary>是否启用数据层系统。</summary> |
| `bool EnableHlod` | 197 | summary>是否启用 HLOD 系统。</summary> |
| `float HlodDefaultSwitchDistance` | 200 | summary>HLOD 默认切换距离（世界单位）。</summary> |
| `int WorkerThreadCount` | 203 | summary>后台加载线程数。</summary> |
| `float LoadBudgetMsPerFrame` | 206 | summary>每帧主线程加载预算（毫秒）。</summary> |
| `long MemoryBudgetKB` | 209 | summary>内存预算上限（KB）。</summary> |
| `bool EnablePredictiveLoading` | 212 | summary>是否启用预测加载。</summary> |
| `float PredictiveLookAheadSeconds` | 215 | summary>预测加载前瞻时间（秒）。</summary> |
| `float VisibilityWeight` | 218 | summary>优先级计算中可见性权重。</summary> |
| `float DistanceWeight` | 221 | summary>优先级计算中距离权重。</summary> |
| `float ImportanceWeight` | 224 | summary>优先级计算中重要性权重。</summary> |
| `int VisibilityHysteresisFrames` | 227 | summary>可见性迟滞帧数（连续 N 帧不可见才判定为不可见）。</summary> |
| `int UnloadHysteresis` | 230 | summary>卸载迟滞距离（额外保留的网格数，防止卸载闪烁）。</summary> |
| `static StreamingOptions Default` | 232 |  |

#### `YamaEngine.World.LevelData`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WorldStreamingGrid.cs:263`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.World`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 265 |  |
| `string Path` | 266 |  |
| `Guid Id = Guid.NewGuid()` | 267 |  |
| `readonly List<WorldCell> Cells = new()` | 268 |  |
| `Vector3 WorldOrigin` | 269 |  |
| `Vector3 WorldSize = new(4096, 1024, 4096)` | 270 |  |
| `string Description` | 271 |  |
| `bool IsStreaming` | 272 |  |
| `int Version = 1` | 273 |  |
| `DateTime ModifiedTime` | 274 |  |
| `readonly List<Guid> DataLayerIds = new()` | 279 | summary>此关卡关联的数据层。</summary> |
| `readonly List<SubLevelData> SubLevels = new()` | 282 | summary>此关卡的子关卡列表。</summary> |
| `WorldCell? GetCellAt(Vector3 worldPos)` | 284 |  |

#### `YamaEngine.World.DataLayer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/WorldStreamingGrid.cs:300`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 数据层。对标 UE5/UE6 Data Layer，实现世界数据的逻辑分层， / 允许按层独立加载/卸载/设置可见性。用于大规模开放世界的分层构建。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 303 | summary>层 ID。</summary> |
| `string Name` | 306 | summary>层名称。</summary> |
| `DataLayerLoadingStrategy Strategy` | 309 | summary>层加载策略。</summary> |
| `bool IsLoaded` | 312 | summary>是否当前已加载。</summary> |
| `bool IsVisible` | 315 | summary>是否当前可见（加载但不可见时仍占用内存但不参与渲染）。</summary> |
| `float PriorityWeight` | 318 | summary>加载优先级权重（0~1，影响该层内 Cell 的优先级加成）。</summary> |
| `float LoadRadius` | 321 | summary>距离策略：加载半径（世界单位）。</summary> |
| `float UnloadRadius` | 324 | summary>距离策略：卸载半径（大于此距离卸载）。</summary> |
| `string LayerGroup` | 327 | summary>所属层组名称（用于批量操作）。</summary> |
| `readonly HashSet<Guid> CellIds = new()` | 330 | summary>该层包含的所有 Cell ID。</summary> |
| `readonly HashSet<Guid> VolumeIds = new()` | 333 | summary>该层内关联的流送体积 ID。</summary> |
| `long MemoryFootprintKB` | 336 | summary>内存占用（KB）。</summary> |
| `event Action<DataLayer, bool>? OnLoadStateChanged` | 339 | summary>数据层状态变更事件。</summary> |
| `DataLayer(string name)` | 341 |  |
| `void SetLoaded(bool loaded)` | 347 | summary>设置加载状态并触发事件。</summary> |
| `void AddCell(Guid cellId)` | 355 | summary>添加 Cell 到此数据层。</summary> |
| `void RemoveCell(Guid cellId)` | 361 | summary>从数据层移除 Cell。</summary> |

#### `YamaEngine.World.SubLevelData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/WorldStreamingGrid.cs:375`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 子关卡数据。一个世界可包含多个子关卡，每个子关卡是一组 WorldCell 的集合， / 可独立加载/卸载，实现大型世界的模块化流送。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 378 | summary>子关卡 ID。</summary> |
| `string Name` | 381 | summary>子关卡名称。</summary> |
| `string FilePath` | 384 | summary>子关卡文件路径。</summary> |
| `SubLevelState State` | 387 | summary>当前加载状态。</summary> |
| `float LoadProgress` | 390 | summary>加载进度 [0, 1]。</summary> |
| `BoundingBox Bounds` | 393 | summary>世界空间边界。</summary> |
| `bool IsPersistent` | 396 | summary>是否常驻（不自动卸载）。</summary> |
| `float Priority` | 399 | summary>加载优先级。</summary> |
| `readonly List<Guid> CellIds = new()` | 402 | summary>此子关卡包含的 Cell ID 列表。</summary> |
| `long MemoryFootprintKB` | 405 | summary>内存占用（KB）。</summary> |
| `event Action<SubLevelData>? OnLoaded` | 408 | summary>加载完成事件。</summary> |
| `event Action<SubLevelData>? OnUnloaded` | 411 | summary>卸载完成事件。</summary> |

#### `YamaEngine.World.HlodCluster`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/World/WorldStreamingGrid.cs:436`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / HLOD 集群。将多个相邻 Cell 的网格合并为一个低精度网格， / 在远距离时替代原始网格渲染，大幅降低 Draw Call。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 439 | summary>集群 ID。</summary> |
| `readonly List<Guid> SourceCellIds = new()` | 442 | summary>集群包含的 Cell ID 列表。</summary> |
| `Guid HlodMeshAssetId` | 445 | summary>合并后的 HLOD 网格资产 ID。</summary> |
| `BoundingBox Bounds` | 448 | summary>集群的世界空间包围盒。</summary> |
| `int HlodLodLevel = 3` | 451 | summary>HLOD 的 LOD 等级（通常为最低 LOD）。</summary> |
| `float SwitchDistance = 512f` | 454 | summary>切换距离（超过此距离使用 HLOD 替代原始网格）。</summary> |
| `HlodSourceMode SourceMode = HlodSourceMode.AutoGenerated` | 457 | summary>HLOD 来源模式。</summary> |
| `int TriangleCount` | 460 | summary>三角形数量。</summary> |
| `int VertexCount` | 463 | summary>顶点数量。</summary> |
| `long MemoryKB` | 466 | summary>内存占用（KB）。</summary> |
| `bool IsGenerated` | 469 | summary>是否已生成。</summary> |
| `float SimplificationRatio = 0.25f` | 472 | summary>网格简化比例（0~1）。</summary> |

#### `YamaEngine.World.PartitionLoadRequest`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/World/WorldStreamingGrid.cs:482`
- 继承/泛型尾缀：`: IComparable<PartitionLoadRequest>`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 分区异步加载请求。实现了 IComparable 接口以支持优先级排序。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid CellId` | 485 | summary>目标 Cell ID。</summary> |
| `float Priority` | 488 | summary>优先级得分（越高越优先）。</summary> |
| `DateTime RequestTime` | 491 | summary>请求时间。</summary> |
| `bool IsUnload` | 494 | summary>是否为卸载请求。</summary> |
| `int TargetLod` | 497 | summary>目标 LOD 等级。</summary> |
| `int CompareTo(PartitionLoadRequest? other)` | 499 |  |

#### `YamaEngine.World.PartitionLoadJob`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/World/WorldStreamingGrid.cs:518`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 后台加载作业。每个作业在后台线程中执行 Cell 数据的磁盘读取。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid CellId` | 521 | summary>目标 Cell ID。</summary> |
| `int TargetLod` | 524 | summary>目标 LOD 等级。</summary> |
| `Task Task = Task.CompletedTask` | 527 | summary>异步任务。</summary> |
| `float DurationMs` | 530 | summary>加载耗时（毫秒）。</summary> |
| `long LoadedBytes` | 533 | summary>加载的字节数。</summary> |
| `Exception? Error` | 536 | summary>加载错误（null 表示成功）。</summary> |
| `bool IsCancelled` | 539 | summary>是否已取消。</summary> |
| `string? ErrorMessage` | 541 |  |

#### `YamaEngine.World.WorldStreamingGridSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WorldStreamingGrid.cs:559`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：63
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / UE6 级世界分区系统。核心职责： / 1. 数据图层 (DataLayer) 管理：按需加载/卸载逻辑数据分层

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalCellCount` | 646 |  |
| `int ActiveCellCount` | 647 |  |
| `int LoadingCellCount` | 648 |  |
| `int LevelCount` | 649 |  |
| `float CellSize` | 650 |  |
| `StreamingOptions Options` | 651 |  |
| `LevelData? CurrentLevel` | 652 |  |
| `Vector3 Viewpoint` | 653 |  |
| `long CurrentMemoryKB` | 658 | summary>当前内存使用量（KB）。</summary> |
| `float MemoryUsageRatio` | 661 | summary>内存使用率。</summary> |
| `int DataLayerCount` | 665 | summary>数据层数量。</summary> |
| `int SubLevelCount` | 668 | summary>子关卡数量。</summary> |
| `int HlodClusterCount` | 671 | summary>HLOD 集群数量。</summary> |
| `int PendingLoadRequests` | 674 | summary>待处理加载请求数。</summary> |
| `int ActiveLoadJobs` | 680 | summary>活跃后台加载数。</summary> |
| `event Action<WorldCell>? OnCellLoaded` | 687 |  |
| `event Action<WorldCell>? OnCellUnloaded` | 688 |  |
| `event Action<LevelData>? OnLevelLoaded` | 689 |  |
| `event Action<string>? OnLogMessage` | 690 |  |
| `event Action<WorldCell>? OnCellActivated` | 695 | summary>Cell 变为 Active 事件。</summary> |
| `event Action<WorldCell>? OnCellDeactivated` | 698 | summary>Cell 从 Active 降级为 Loaded 事件。</summary> |
| `event Action<DataLayer, bool>? OnDataLayerStateChanged` | 701 | summary>数据层状态变更事件。</summary> |
| `event Action<SubLevelData>? OnSubLevelLoaded` | 704 | summary>子关卡加载完成事件。</summary> |
| `event Action<SubLevelData>? OnSubLevelUnloaded` | 707 | summary>子关卡卸载完成事件。</summary> |
| `event Action<float>? OnMemoryPressure` | 710 | summary>内存压力事件。</summary> |
| `event Action<WorldCell, bool>? OnHlodSwitch` | 713 | summary>HLOD 切换事件。</summary> |
| `WorldStreamingGridSystem()` | 719 |  |
| `void SetOptions(StreamingOptions options)` | 731 |  |
| `LevelData CreateLevel(string name)` | 746 |  |
| `bool SetCurrentLevel(Guid levelId)` | 759 |  |
| `List<LevelData> GetAllLevels()` | 771 |  |
| `WorldCell GetOrCreateCell(int x, int y, int z)` | 783 | summary> |
| `WorldCell? GetCellAt(Vector3 worldPos)` | 814 | summary> |
| `(int x, int y, int z) WorldToGrid(Vector3 worldPos)` | 826 | summary> |
| `List<WorldCell> GetCellsInRadius(Vector3 center, int radiusInCells)` | 838 | summary> |
| `void RegisterEntity(int entityId, Vector3 position)` | 856 |  |
| `void UnregisterEntity(int entityId)` | 868 |  |
| `void UpdateEntityPosition(int entityId, Vector3 newPosition)` | 875 |  |
| `void SetViewpoint(Vector3 position)` | 893 |  |
| `void SetViewProjection(Matrix4x4 viewProj)` | 899 | summary>设置视锥投影矩阵（用于可见性剔除）。</summary> |
| `void Update(float dt, Vector3 viewpoint)` | 911 | summary> |
| `List<WorldCell> GetCellsInFrustum(Matrix4x4 viewProj)` | 1532 |  |
| `List<WorldCell> GetActiveCells()` | 1575 |  |
| `List<int> GetEntitiesInView(Vector3 viewpoint, float radius)` | 1580 |  |
| `int GetEntityCountInActiveCells()` | 1592 |  |
| `void ForceLoadCell(int x, int y, int z)` | 1603 |  |
| `void MarkCellPersistent(Guid cellId)` | 1615 |  |
| `void UnmarkCellPersistent(Guid cellId)` | 1620 |  |
| `DataLayer CreateDataLayer(string name, DataLayerLoadingStrategy strategy = DataLayerLoadingStrategy.AlwaysLoaded)` | 1630 | summary>创建并注册一个数据层。</summary> |
| `DataLayer? GetDataLayer(Guid id)` | 1640 | summary>获取数据层。</summary> |
| `List<DataLayer> GetAllDataLayers()` | 1644 | summary>获取所有数据层。</summary> |
| `void AddCellToDataLayer(Guid cellId, Guid layerId)` | 1648 | summary>将 Cell 添加到数据层。</summary> |
| `void RemoveCellFromDataLayer(Guid cellId, Guid layerId)` | 1659 | summary>从数据层移除 Cell。</summary> |
| `void SetDataLayerLoaded(Guid layerId, bool loaded)` | 1670 | summary>手动设置数据层加载状态。</summary> |
| `SubLevelData CreateSubLevel(string name, string filePath, BoundingBox bounds)` | 1681 | summary>创建并注册一个子关卡。</summary> |
| `SubLevelData? GetSubLevel(Guid id)` | 1696 | summary>获取子关卡。</summary> |
| `List<SubLevelData> GetAllSubLevels()` | 1700 | summary>获取所有子关卡。</summary> |
| `void AddCellToSubLevel(Guid cellId, Guid subLevelId)` | 1704 | summary>将 Cell 关联到子关卡。</summary> |
| `HlodCluster CreateHlodCluster(List<Guid> sourceCellIds, float switchDistance,` | 1719 | summary>创建 HLOD 集群。</summary> |
| `HlodCluster? GetHlodClusterForCell(Guid cellId)` | 1761 | summary>获取 Cell 关联的 HLOD 集群。</summary> |
| `List<HlodCluster> GetAllHlodClusters()` | 1766 | summary>获取所有 HLOD 集群。</summary> |
| `void ClearAll()` | 1773 |  |
| `string GetStatsString()` | 1810 | summary> |

### 源文件 `YamaEngine/World/WorldStreamingSystem.cs`

该文件 1395 行；下列 9 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.ECS`, `YamaEngine.RHI`, `YamaEngine.Rendering`

#### `YamaEngine.World.StreamingLayer`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/WorldStreamingSystem.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 流式数据层级。参考 UE5 World Partition 的数据分层设计， / 根据距离视点的远近使用不同精度的数据，以平衡视觉质量与性能。

#### `YamaEngine.World.StreamingChunkState`

- 类别：`public enum`
- 声明位置：`YamaEngine/World/WorldStreamingSystem.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 流式单元状态机。每个流式块在整个生命周期中处于以下状态之一： / Unloaded → Loading → Loaded → Unloading → Unloaded

#### `YamaEngine.World.StreamingChunk`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WorldStreamingSystem.cs:61`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 流式块。代表世界分区网格中一个单元格内、特定层级的全部数据。 / 一个 Grid 单元格可以包含多个层级的 Chunk（HLOD/Far/Mid/Near）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id = Guid.NewGuid()` | 64 | summary>全局唯一标识符</summary> |
| `int GridX` | 67 | summary>所属网格坐标 X</summary> |
| `int GridY` | 69 | summary>所属网格坐标 Y</summary> |
| `int GridZ` | 71 | summary>所属网格坐标 Z</summary> |
| `StreamingLayer Layer` | 74 | summary>数据层级</summary> |
| `StreamingChunkState State = StreamingChunkState.Unloaded` | 77 | summary>当前状态</summary> |
| `float LoadProgress` | 80 | summary>加载进度 [0, 1]</summary> |
| `BoundingBox Bounds` | 83 | summary>该块在世界空间的包围盒</summary> |
| `Vector3 Center` | 86 | summary>该块中心位置</summary> |
| `readonly List<Guid> AssetIds = new()` | 89 | summary>该块包含的资产 GUID 列表</summary> |
| `readonly List<int> EntityIds = new()` | 92 | summary>该块包含的实体 ID 列表（与 ECS 集成）</summary> |
| `DateTime LastAccessTime = DateTime.Now` | 95 | summary>最近访问时间（用于 LRU 淘汰）</summary> |
| `float PriorityScore` | 98 | summary>优先级得分（距离越近、可见性越高则分值越高）</summary> |
| `long MemoryKB` | 101 | summary>该块占用的内存大小（KB）</summary> |
| `bool IsPersistent` | 104 | summary>是否为持久块（不会被自动卸载）</summary> |
| `bool IsAlwaysLoaded` | 107 | summary>是否为始终加载块（编辑器中使用）</summary> |
| `int ReferenceCount` | 110 | summary>引用计数</summary> |
| `CancellationTokenSource? LoadCancellationToken` | 113 | summary>加载取消令牌</summary> |
| `RHIBuffer? VertexBuffer` | 116 | summary>已上传到 GPU 的顶点缓冲（如果适用）</summary> |
| `RHIBuffer? IndexBuffer` | 118 | summary>已上传到 GPU 的索引缓冲（如果适用）</summary> |
| `float SwitchDistance` | 121 | summary>该层级的切换距离阈值</summary> |
| `float DistanceTo(Vector3 point)` | 126 | summary> |

#### `YamaEngine.World.StreamingVolume`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WorldStreamingSystem.cs:138`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 流式体积触发器。当玩家/摄像机进入或离开此体积时， / 自动触发相关流式块的加载或卸载。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id = Guid.NewGuid()` | 141 | summary>唯一标识符</summary> |
| `string Name = ""` | 144 | summary>体积名称</summary> |
| `BoundingBox Bounds` | 147 | summary>触发体积的包围盒</summary> |
| `readonly List<Guid> LoadOnEnter = new()` | 150 | summary>进入此体积时应加载的块列表</summary> |
| `readonly List<Guid> UnloadOnExit = new()` | 153 | summary>离开此体积时应卸载的块列表</summary> |
| `readonly List<Guid> UnloadOnEnter = new()` | 156 | summary>进入此体积时应卸载的块列表（用于卸载后方区域）</summary> |
| `readonly List<Guid> LoadOnExit = new()` | 159 | summary>离开此体积时应加载的块列表</summary> |
| `bool IsEnabled = true` | 162 | summary>是否启用</summary> |
| `bool ContainsViewpoint` | 165 | summary>当前是否有视点在此体积内</summary> |
| `Action<StreamingVolume>? OnEnter` | 168 | summary>进入时的回调</summary> |
| `Action<StreamingVolume>? OnExit` | 171 | summary>离开时的回调</summary> |

#### `YamaEngine.World.StreamingRequest`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/WorldStreamingSystem.cs:181`
- 继承/泛型尾缀：`: IComparable<StreamingRequest>`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 流式加载请求。每个请求包含目标块、优先级和请求类型。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid ChunkId` | 184 | summary>目标块 ID</summary> |
| `float Priority` | 187 | summary>优先级得分（越高越优先）</summary> |
| `bool IsUnload` | 190 | summary>请求类型：加载或卸载</summary> |
| `DateTime RequestTime` | 193 | summary>请求创建时间</summary> |
| `int CompareTo(StreamingRequest other)` | 195 |  |

#### `YamaEngine.World.StreamingConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WorldStreamingSystem.cs:211`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 流式加载系统配置参数。控制网格大小、加载半径、并发数、内存预算等。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CellSize = 512f` | 214 | summary>网格单元大小（世界单位）</summary> |
| `readonly Dictionary<StreamingLayer, int> LayerLoadRadius = new()` | 217 | summary>各层级的加载半径（以网格单元为单位）</summary> |
| `readonly Dictionary<StreamingLayer, int> LayerUnloadRadius = new()` | 227 | summary>各层级的卸载半径（超出此距离后卸载）</summary> |
| `int MaxConcurrentLoads = 4` | 237 | summary>最大并发加载数</summary> |
| `int MaxConcurrentUploads = 2` | 240 | summary>最大并发 GPU 上传数</summary> |
| `long MemoryBudgetKB = 2 * 1024 * 1024; // 2 GB` | 243 | summary>内存预算上限（KB），超出后启动 LRU 淘汰</summary> |
| `float EvictionRatio = 0.15f` | 246 | summary>LRU 淘汰时释放的内存比例</summary> |
| `float UpdateInterval = 0.1f` | 249 | summary>更新间隔（秒），避免每帧扫描</summary> |
| `bool EnableFrustumCulling = true` | 252 | summary>是否启用视锥体剔除（不可见的块降低优先级）</summary> |
| `bool EnableStreamingVolumes = true` | 255 | summary>是否启用流式体积触发器</summary> |
| `int WorkerThreadCount = 2` | 258 | summary>后台加载线程数</summary> |

#### `YamaEngine.World.MemoryBudgetManager`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WorldStreamingSystem.cs:269`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 内存预算管理器。跟踪所有已加载块的内存占用， / 当超出预算时按照 LRU（最近最少使用）策略淘汰最不活跃的块。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long CurrentUsageKB` | 276 | summary>当前内存使用量（KB）</summary> |
| `long BudgetKB` | 278 | summary>内存预算上限（KB）</summary> |
| `long BudgetBytes` | 280 | summary>内存预算上限（字节，StreamingSystem 兼容）</summary> |
| `float UsageRatio` | 282 | summary>内存使用率 [0, 1]</summary> |
| `event Action<float>? OnMemoryPressure` | 285 | summary>内存超出预算事件</summary> |
| `MemoryBudgetManager(long budgetKB, float evictionRatio)` | 289 | param name="budgetKB">预算上限（KB）</param> |
| `void OnChunkLoaded(StreamingChunk chunk)` | 296 | summary>记录块加载后的内存增加</summary> |
| `void OnChunkUnloaded(StreamingChunk chunk)` | 304 | summary>记录块卸载后的内存减少</summary> |
| `void OnLevelLoaded(StreamingLevel level)` | 310 | summary>记录关卡加载后的内存增加（StreamingSystem 兼容）</summary> |
| `void OnLevelUnloaded(StreamingLevel level)` | 318 | summary>记录关卡卸载后的内存减少（StreamingSystem 兼容）</summary> |
| `void SetBudget(long budgetKB)` | 324 | summary>设置新的预算上限</summary> |
| `long CheckEvictionNeeded()` | 329 | summary> |
| `List<StreamingChunk> SelectEvictionTargets(List<StreamingChunk> candidates, long targetEvictKB)` | 342 | summary> |
| `List<StreamingLevel> SelectEvictionTargets(List<StreamingLevel> candidates, long targetEvictKB)` | 364 | summary> |

#### `YamaEngine.World.StreamingProxyComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/World/WorldStreamingSystem.cs:391`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 流式代理组件。附加到实体上，标识该实体属于哪个流式块。 / 当块被卸载时，实体也会被隐藏或销毁。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid ChunkId` | 394 | summary>所属流式块 ID</summary> |
| `bool DestroyOnUnload` | 396 | summary>块被卸载时是否销毁实体（否则仅隐藏）</summary> |
| `bool IsHiddenByStreaming` | 398 | summary>实体当前是否因为块卸载而处于隐藏状态</summary> |

#### `YamaEngine.World.WorldStreamingSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/World/WorldStreamingSystem.cs:417`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：40
- 命名空间：`YamaEngine.World`
- 源码注释摘要：summary> / 世界流式加载系统。 / 核心设计理念（参考 UE5 World Partition）：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 420 |  |
| `int TotalChunkCount` | 472 | summary>总块数</summary> |
| `int LoadedChunkCount` | 474 | summary>已加载块数</summary> |
| `int LoadingChunkCount` | 476 | summary>正在加载块数</summary> |
| `int VolumeCount` | 478 | summary>流式体积数量</summary> |
| `int PendingLoadRequests` | 480 | summary>待处理加载请求数</summary> |
| `int PendingUnloadRequests` | 482 | summary>待处理卸载请求数</summary> |
| `long MemoryUsageKB` | 484 | summary>当前内存使用（KB）</summary> |
| `float MemoryUsageRatio` | 486 | summary>内存使用率</summary> |
| `event Action<StreamingChunk>? OnChunkLoaded` | 491 | summary>块加载完成事件</summary> |
| `event Action<StreamingChunk>? OnChunkUnloaded` | 493 | summary>块卸载完成事件</summary> |
| `event Action<float>? OnMemoryPressure` | 495 | summary>内存压力事件</summary> |
| `event Action<string>? OnLogMessage` | 497 | summary>日志事件</summary> |
| `WorldStreamingSystem(StreamingConfig? config = null)` | 507 | summary> |
| `void BindRHI(RHIDevice device)` | 520 | summary>绑定 RHI 设备，用于 GPU 资源上传</summary> |
| `void BindECS(EntityComponentSystem ecs)` | 527 | summary>绑定 ECS 系统</summary> |
| `StreamingChunk RegisterChunk(int gridX, int gridY, int gridZ, StreamingLayer layer, BoundingBox bounds)` | 540 | summary> |
| `StreamingChunk? GetChunk(int gridX, int gridY, int gridZ, StreamingLayer layer)` | 568 | summary> |
| `List<StreamingChunk> GetChunksAt(int gridX, int gridY, int gridZ)` | 579 | summary> |
| `(int x, int y, int z) WorldToGrid(Vector3 worldPos)` | 589 | summary> |
| `Vector3 GridToWorldCenter(int gridX, int gridY, int gridZ)` | 602 | summary> |
| `StreamingVolume RegisterVolume(string name, BoundingBox bounds)` | 619 | summary> |
| `bool RemoveVolume(Guid volumeId)` | 634 | summary> |
| `void SetViewpoint(Vector3 position)` | 652 | summary>设置当前视点位置</summary> |
| `void SetViewProjection(Matrix4x4 viewProj)` | 655 | summary>设置视锥体矩阵（用于可见性剔除）</summary> |
| `bool IsChunkVisible(StreamingChunk chunk)` | 661 | summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 770 | summary> |
| `void Update(float dt)` | 784 | summary> |
| `void ForceLoadChunk(Guid chunkId)` | 1273 | summary> |
| `void ForceUnloadChunk(Guid chunkId)` | 1285 | summary> |
| `void MarkChunkPersistent(Guid chunkId, bool persistent = true)` | 1293 | summary> |
| `void AddChunkReference(Guid chunkId)` | 1302 | summary> |
| `void ReleaseChunkReference(Guid chunkId)` | 1311 | summary> |
| `List<StreamingChunk> GetLoadedChunks()` | 1320 | summary> |
| `List<StreamingChunk> GetLoadingChunks()` | 1325 | summary> |
| `List<StreamingVolume> GetVolumes()` | 1330 | summary> |
| `int GetLoadRadius(StreamingLayer layer)` | 1335 | summary> |
| `void SetMemoryBudget(long budgetKB)` | 1341 | summary> |
| `void Shutdown()` | 1350 | summary> |
| `string GetStatsString()` | 1380 | summary> |

