# API 参考 · Particles

> 源码目录 `Particles` 下 16 个 C# 文件、274 个类型声明、1824 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 16 |
| 类型声明 | 274 |
| 公开/受保护成员 | 1824 |
| 带 XML/行注释的类型 | 235 |
| 源码行数（含注释与空行） | 15671 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.Particles` — 274 个类型

## 类型与成员

### 源文件 `YamaEngine/Particles/EcsParticleBridge.cs`

该文件 190 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`

#### `YamaEngine.Particles.EcsParticleBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/EcsParticleBridge.cs:25`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / ECS 粒子系统桥接器。将 ECS 实体上的 <see cref="ParticleEmitterComponent"/> 驱动为实际粒子模拟。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<int, string>? OnParticleError` | 30 |  |
| `EcsParticleBridge(EntityComponentSystem ecs)` | 32 |  |
| `void Dispose()` | 37 |  |
| `void Update(float deltaTime, Vector3 cameraPosition)` | 43 | summary>更新所有 ECS 粒子实体。应在每帧渲染前调用。</summary> |
| `ParticleSystemCore? GetSystem(int entityId)` | 128 | summary>获取指定实体的粒子系统（如果存在）。</summary> |
| `IReadOnlyList<Particle> GetParticles(int entityId)` | 135 | summary>获取所有粒子的活跃索引（用于渲染）。</summary> |
| `void Play(int entityId)` | 143 | summary>播放指定实体的粒子系统。</summary> |
| `void Stop(int entityId, bool clear = false)` | 150 | summary>停止指定实体的粒子系统。</summary> |
| `void Pause(int entityId)` | 157 | summary>暂停指定实体的粒子系统。</summary> |
| `void Clear(int entityId)` | 164 | summary>清除指定实体的所有粒子。</summary> |
| `void Emit(int entityId, int count)` | 171 | summary>强制发射 N 个粒子。</summary> |
| `void Cleanup()` | 178 | summary>清理已销毁实体的粒子系统。</summary> |

### 源文件 `YamaEngine/Particles/FlowVFXDataChannel.cs`

该文件 970 行；下列 17 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.ECS`, `YamaEngine.RHI`

#### `YamaEngine.Particles.DataChannelType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>数据通道类型。决定通道的语义与默认属性布局。</summary>

#### `YamaEngine.Particles.DataChannelElement`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 Value0` | 67 | summary>Value0: 位置(XYZ) + 标量0(W, 如 Lifetime/Damage)。</summary> |
| `Vector4 Value1` | 69 | summary>Value1: 速度(XYZ) + 标量1(W, 如 Age/Radius)。</summary> |
| `Vector4 Value2` | 71 | summary>Value2: 颜色 RGBA。</summary> |
| `Vector4 Value3` | 73 | summary>Value3: 自定义0(如碰撞法线/命中点)。</summary> |
| `Vector4 Value4` | 75 | summary>Value4: 自定义1(如冲击强度/事件 ID)。</summary> |
| `Vector4 Value5` | 77 | summary>Value5: 元信息: X=源 ID, Y=帧号, Z=标志位, W=通道类型。</summary> |
| `const int Stride = 96` | 80 | summary>结构体字节数(HLSL 端 sizeof)。</summary> |
| `static DataChannelElement Create(Vector3 position, Vector3 velocity, Vector4 color,` | 83 | summary>从通用属性构造一个元素。</summary> |

#### `YamaEngine.Particles.DataChannelCounter`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Count` | 103 | summary>当前已写入元素数。</summary> |
| `uint Capacity` | 105 | summary>缓冲容量(最大元素数)。</summary> |
| `uint Frame` | 107 | summary>当前帧号。</summary> |
| `uint Pad` | 109 | summary>对齐填充。</summary> |
| `const int Stride = 16` | 112 | summary>结构体字节数。</summary> |

#### `YamaEngine.Particles.IDataChannel`

- 类别：`public interface`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:123`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 数据通道接口。定义写入/读取数据帧、帧同步与 GPU 直接访问的契约。 / 一个通道是一个命名、类型化、帧同步的数据管道, 支持一对多广播。

#### `YamaEngine.Particles.DataChannelBuffer`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:163`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 通道缓冲区。封装单个缓冲槽的 GPU 资源(RWStructuredBuffer + SRV/UAV)与计数器。 / 通道使用两个缓冲槽构成双缓冲: 写入槽与读取槽, 每帧互换。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly RHIBuffer ElementBuffer` | 166 | summary>元素缓冲(RWStructuredBuffer)。</summary> |
| `readonly RHIDescriptorHandle SRV` | 168 | summary>元素 SRV。</summary> |
| `readonly RHIDescriptorHandle UAV` | 170 | summary>元素 UAV。</summary> |
| `readonly RHIBuffer CounterBuffer` | 172 | summary>计数器缓冲(RWStructuredBuffer&lt;uint&gt;)。</summary> |
| `readonly RHIDescriptorHandle CounterUAV` | 174 | summary>计数器 UAV。</summary> |
| `readonly int Capacity` | 176 | summary>容量。</summary> |
| `DataChannelBuffer(RHIDevice device, int capacity, string name)` | 181 | summary>构造并分配 GPU 资源。</summary> |
| `void Dispose()` | 212 | summary>释放 GPU 资源。</summary> |

#### `YamaEngine.Particles.DataChannelReader`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:229`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 数据通道读取器。从通道的读取缓冲消费上一帧数据, 支持按索引/按类型读取。 / 多个读取器可订阅同一通道(一对多广播), 互不影响。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 233 | summary>读取者名称(便于调试)。</summary> |
| `DataChannelReader(FlowVFXDataChannel channel, string name)` | 236 | summary>构造读取器。</summary> |
| `int Count` | 243 | summary>当前可读元素数。</summary> |
| `RHIDescriptorHandle SRV` | 246 | summary>读取缓冲 SRV(供 GPU 端绑定)。</summary> |
| `RHIBuffer Buffer` | 249 | summary>读取缓冲 RHIBuffer(供 CopyResource / 屏障)。</summary> |
| `DataChannelElement Read(int index)` | 254 | summary> |
| `IEnumerable<DataChannelElement> ReadAll()` | 262 | summary>遍历读取所有 CPU 影子副本元素(需已回读)。</summary> |
| `Vector3 GetPosition(int index)` | 269 | summary>按通道类型语义提取位置(对所有 Position/Custom 通道有效)。</summary> |

#### `YamaEngine.Particles.DataChannelWriter`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:276`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 数据通道写入器。向通道的写入缓冲发布当前帧数据, 支持 CPU 累积批量上传 / 与 GPU 端原子追加。每个通道可有多个写入器(多生产者)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 281 | summary>写入者名称。</summary> |
| `DataChannelWriter(FlowVFXDataChannel channel, string name)` | 284 | summary>构造写入器。</summary> |
| `RHIDescriptorHandle UAV` | 291 | summary>写入缓冲 UAV(供 GPU 端 Compute 直接追加)。</summary> |
| `RHIDescriptorHandle CounterUAV` | 293 | summary>计数器 UAV(InterlockedAdd 累加写入索引)。</summary> |
| `void Write(in DataChannelElement element)` | 296 | summary>CPU 端追加单个元素(暂存, 待 Flush 上传)。</summary> |
| `void WriteRange(ReadOnlySpan<DataChannelElement> elements)` | 299 | summary>CPU 端批量追加。</summary> |
| `void Flush(RHICommandList cmd)` | 310 | summary> |
| `void Discard()` | 328 | summary>清空暂存(放弃本批未上传数据)。</summary> |

#### `YamaEngine.Particles.FlowVFXDataChannel`

- 类别：`public partial class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:341`
- 继承/泛型尾缀：`: IDataChannel`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX 数据通道。实现 <see cref="IDataChannel"/>, 提供写入/读取接口、 / 一对多广播、帧同步双缓冲与 GPU 直接访问。生产者通过 <see cref="CreateWriter"/>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 365 | summary>通道名称。</summary> |
| `DataChannelType ChannelType` | 367 | summary>通道类型。</summary> |
| `int Capacity` | 369 | summary>容量。</summary> |
| `int ReadCount` | 372 | summary>当前帧可读元素数。</summary> |
| `int WriteCount` | 374 | summary>当前帧已写入元素数。</summary> |
| `RHIDescriptorHandle ReadSRV` | 377 | summary>读取缓冲 SRV。</summary> |
| `RHIDescriptorHandle WriteUAV` | 379 | summary>写入缓冲 UAV。</summary> |
| `RHIDescriptorHandle CounterUAV` | 381 | summary>写入计数器 UAV。</summary> |
| `RHIBuffer ReadBuffer` | 383 | summary>读取缓冲。</summary> |
| `RHIBuffer WriteBuffer` | 385 | summary>写入缓冲。</summary> |
| `FlowVFXDataChannel(RHIDevice device, string name, DataChannelType type, int capacity)` | 388 | summary>构造数据通道并分配双缓冲 GPU 资源。</summary> |
| `DataChannelReader CreateReader(string name = "Reader")` | 414 | summary>创建一个读取者(订阅广播)。</summary> |
| `DataChannelWriter CreateWriter(string name = "Writer")` | 422 | summary>创建一个写入者。</summary> |
| `int ReaderCount` | 430 | summary>当前读取者数量(广播订阅数)。</summary> |
| `int WriterCount` | 432 | summary>当前写入者数量。</summary> |
| `void SyncWriteCountFromGpu(RHICommandList cmd)` | 470 | summary> |
| `void Readback(RHICommandList cmd)` | 484 | summary> |
| `void AdvanceFrame(uint frameNumber)` | 493 | summary>推进一帧: 互换读写槽, 读取数=上一帧写入数, 重置写入数。</summary> |
| `void Reset()` | 506 | summary>重置通道(清空计数)。</summary> |
| `void Dispose()` | 520 | summary>释放 GPU 资源。</summary> |

#### `YamaEngine.Particles.ParticleDataChannelBridge`

- 类别：`public static class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:538`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 粒子数据通道桥接扩展。提供从 <see cref="ParticleSystemCore"/>(CPU 粒子)与 / GPU 粒子缓冲向 <see cref="FlowVFXDataChannel"/> 写入数据的便捷方法。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void WriteFromParticles(this DataChannelWriter writer, ParticleSystemCore system,` | 548 | summary> |
| `static void CopyFromGpuParticles(this FlowVFXDataChannel channel, RHICommandList cmd,` | 583 | summary> |

#### `YamaEngine.Particles.FlowVFXDataChannel`

- 类别：`public partial class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:594`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / GPU 粒子 -> 通道 拷贝的内部实现(内联 Compute Shader)。 / 拆分为分部逻辑以便 <see cref="ParticleDataChannelBridge"/> 调用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint SrcCount` | 604 |  |
| `uint Capacity` | 605 |  |
| `uint ChannelType` | 606 |  |
| `uint Pad` | 607 |  |

#### `YamaEngine.Particles.GPUParticle`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:616`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`

#### `YamaEngine.Particles.DataChannelElement`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:618`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`

#### `YamaEngine.Particles.DataChannelComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:708`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 数据通道 ECS 组件。挂载到需要发布/订阅数据通道的实体上, 持有通道名称与类型。 / 由 <see cref="FlowVFXDataChannelManager"/> 解析为实际通道。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ChannelName` | 711 | summary>通道名称。</summary> |
| `DataChannelType ChannelType` | 713 | summary>通道类型。</summary> |
| `int Capacity` | 715 | summary>容量。</summary> |
| `bool IsWriter` | 717 | summary>角色: true=写入者, false=读取者。</summary> |
| `bool Enabled` | 719 | summary>是否启用。</summary> |
| `static DataChannelComponent Create(string name, DataChannelType type, int capacity, bool isWriter)` | 722 | summary>创建默认组件。</summary> |

#### `YamaEngine.Particles.DataChannelPumpSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:736`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 数据通道帧推进系统。实现 <see cref="ISystem"/> 由 ECS 主循环驱动, / 每帧推进所有通道的帧同步(写入第 N 帧, 读取第 N+1 帧)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 739 | summary>系统名称。</summary> |
| `DataChannelPumpSystem(FlowVFXDataChannelManager manager)` | 744 | summary>构造帧推进系统。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 747 | summary>ECS 主循环驱动入口: 推进所有通道一帧。</summary> |

#### `YamaEngine.Particles.FlowVFXDataChannelManager`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:762`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX 数据通道管理器。负责通道的注册/查找/销毁、帧同步推进, / 以及跨系统数据传递(粒子->AI / 粒子->音频 / 粒子->物理 / 粒子->GAS)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Frame` | 771 | summary>当前帧号。</summary> |
| `int ChannelCount` | 773 | summary>已注册通道数。</summary> |
| `FlowVFXDataChannelManager(RHIDevice device, EntityComponentSystem ecs)` | 778 | summary>构造管理器。</summary> |
| `FlowVFXDataChannel RegisterChannel(string name, DataChannelType type, int capacity)` | 787 | summary>注册(创建)一个数据通道。若同名已存在则返回已有通道。</summary> |
| `FlowVFXDataChannel FindChannel(string name)` | 798 | summary>按名称查找通道(不存在返回 null)。</summary> |
| `bool DestroyChannel(string name)` | 802 | summary>销毁指定通道(释放 GPU 资源)。</summary> |
| `void AdvanceFrame()` | 811 | summary>推进所有通道一帧(帧同步: 写入 N -> 读取 N+1)。</summary> |
| `void ResetAll()` | 819 | summary>重置所有通道。</summary> |
| `RHIDescriptorHandle GetReadSRV(string channelName)` | 830 | summary> |
| `RHIDescriptorHandle GetWriteUAV(string channelName)` | 836 | summary> |
| `DataChannelReader CreateReader(string channelName, string readerName = "Reader")` | 840 | summary>为指定通道创建读取者(订阅)。</summary> |
| `DataChannelWriter CreateWriter(string channelName, string writerName = "Writer")` | 844 | summary>为指定通道创建写入者。</summary> |
| `void SyncFromEcs()` | 851 | summary> |
| `void Dispose()` | 864 | summary>释放所有通道与管理器资源。</summary> |

#### `YamaEngine.Particles.PresetDataChannels`

- 类别：`public static class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:882`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 预设数据通道。提供引擎内常用的四类跨系统数据通道的名称、类型、容量与语义定义, / 供 <see cref="FlowVFXDataChannelManager"/> 一键注册。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string Collision = "DC_Collision"` | 885 | summary>碰撞通道: 粒子碰撞数据 -> 物理系统。</summary> |
| `const string Damage = "DC_Damage"` | 887 | summary>伤害通道: 伤害数据 -> GAS(游戏技能系统)/游戏逻辑。</summary> |
| `const string Audio = "DC_Audio"` | 889 | summary>音频通道: 音频事件数据 -> 音频系统。</summary> |
| `const string Trail = "DC_Trail"` | 891 | summary>拖尾通道: 拖尾数据 -> 渲染系统。</summary> |
| `const int CollisionCapacity = 4096` | 894 | summary>碰撞通道默认容量。</summary> |
| `const int DamageCapacity = 1024` | 896 | summary>伤害通道默认容量。</summary> |
| `const int AudioCapacity = 256` | 898 | summary>音频通道默认容量。</summary> |
| `const int TrailCapacity = 8192` | 900 | summary>拖尾通道默认容量。</summary> |
| `static void RegisterAll(FlowVFXDataChannelManager manager)` | 903 | summary>向管理器注册全部预设通道。</summary> |
| `static DataChannelElement MakeCollisionElement(Vector3 hitPoint, Vector3 normal, float impulse, uint sourceId, uint frame)` | 914 | summary>碰撞通道元素语义: Value0=碰撞点(XYZ)+冲击强度(W), Value3=法线(XYZ)。</summary> |
| `static DataChannelElement MakeDamageElement(Vector3 hitPoint, float damage, Vector3 hitDirection, uint sourceId, uint frame)` | 926 | summary>伤害通道元素语义: Value0=命中点(XYZ)+伤害量(W), Value3=命中方向(XYZ)。</summary> |
| `static DataChannelElement MakeAudioElement(Vector3 position, float volume, uint eventId, uint sourceId, uint frame)` | 938 | summary>音频通道元素语义: Value0=事件位置(XYZ)+音量(W), Value3.X=事件 ID。</summary> |
| `static DataChannelElement MakeTrailElement(Vector3 position, Vector3 velocity, float width, float age, uint sourceId, uint frame)` | 950 | summary>拖尾通道元素语义: Value0=当前位置(XYZ)+宽度(W), Value1=速度(XYZ)+年龄(W)。</summary> |

#### `YamaEngine.Particles.DataChannelVectorExt`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataChannel.cs:965`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / Vector3 扩展: 从 Vector4 取 XYZ(供 <see cref="DataChannelReader"/> 使用)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 XYZ(this Vector4 v)` | 968 | summary>取 Vector4 的 XYZ 分量为 Vector3。</summary> |

### 源文件 `YamaEngine/Particles/FlowVFXDataInterfaceReal.cs`

该文件 937 行；下列 18 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Particles.DIDataInterfaceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>数据接口类型。</summary>

#### `YamaEngine.Particles.FlowVFXDataInterfaceReal`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 数据接口基类。数据接口是粒子脚本可在运行时采样外部数据的抽象， / 对应 UE FlowVFX 的 DataInterface（DI）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 40 |  |
| `DIDataInterfaceType Type` | 41 |  |
| `abstract void Reset()` | 42 |  |

#### `YamaEngine.Particles.DICurveKey`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>曲线关键帧（时间/值/入切线/出切线）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 52 |  |
| `float Value` | 53 |  |
| `float InTangent` | 54 |  |
| `float OutTangent` | 55 |  |
| `DICurveKey(float time, float value, float inT = 0f, float outT = 0f)` | 57 |  |

#### `YamaEngine.Particles.DIDataInterfaceCurve`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:65`
- 继承/泛型尾缀：`: FlowVFXDataInterfaceReal`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 曲线接口：基于 Hermite 三次样条评估。给定归一化时间 t∈[0,1] 返回值。 / H(t) = (2t³-3t²+1)p0 + (t³-2t²+t)m0 + (-2t³+3t²)p1 + (t³-t²)m1

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<DICurveKey> Keys = new()` | 67 |  |
| `DIDataInterfaceCurve()` | 69 |  |
| `override void Reset()` | 71 |  |
| `void AddKey(float time, float value, float inT = 0f, float outT = 0f)` | 74 | summary>添加关键帧。</summary> |
| `float Sample(float t)` | 78 | summary>Hermite 三次样条求值。</summary> |
| `float SampleGradient(float t, float eps = 0.001f)` | 109 | summary>梯度（导数）查找：有限差分。</summary> |
| `float[] BakeSamples(int count)` | 113 | summary>等距采样 N 个点。</summary> |

#### `YamaEngine.Particles.DIGradientStop`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:135`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>渐变停止点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time;   // [0,1]` | 137 |  |
| `Vector4 Color` | 138 |  |
| `DIGradientStop(float t, Vector4 c)` | 139 |  |

#### `YamaEngine.Particles.GradientInterpMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:143`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>渐变插值模式。</summary>

#### `YamaEngine.Particles.DIDataInterfaceGradient`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:148`
- 继承/泛型尾缀：`: FlowVFXDataInterfaceReal`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 渐变接口：多色停止点颜色渐变。支持线性/平滑/常量插值。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<DIGradientStop> Stops = new()` | 150 |  |
| `GradientInterpMode Mode = GradientInterpMode.Linear` | 151 |  |
| `DIDataInterfaceGradient()` | 153 |  |
| `override void Reset()` | 155 |  |
| `void AddStop(float time, Vector4 color)` | 157 |  |
| `Vector4 Sample(float t)` | 160 | summary>采样渐变。</summary> |

#### `YamaEngine.Particles.DIDataInterfaceRamp`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:203`
- 继承/泛型尾缀：`: FlowVFXDataInterfaceReal`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 斜坡接口：将输入值 [0,1] 通过分段线性映射为输出值。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<(float In, float Output)> Points = new()` | 205 |  |
| `DIDataInterfaceRamp()` | 207 |  |
| `override void Reset()` | 209 |  |
| `void AddPoint(float input, float output)` | 211 |  |
| `float Sample(float x)` | 214 | summary>分段线性采样。</summary> |

#### `YamaEngine.Particles.NoiseType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:248`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>噪声类型。</summary>

#### `YamaEngine.Particles.DIDataInterfaceNoise`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:254`
- 继承/泛型尾缀：`: FlowVFXDataInterfaceReal`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 噪声接口：集成 Perlin / Simplex / Worley / Curl 四类 3D 噪声， / 并支持 fBm（分形布朗运动，多倍频叠加）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NoiseType NoiseType = NoiseType.Perlin` | 256 |  |
| `int Octaves = 3` | 257 |  |
| `float Frequency = 1f` | 258 |  |
| `float Amplitude = 1f` | 259 |  |
| `float Lacunarity = 2f` | 260 |  |
| `float Gain = 0.5f` | 261 |  |
| `DIDataInterfaceNoise() : this(2024)` | 267 |  |
| `DIDataInterfaceNoise(int seed)` | 269 |  |
| `override void Reset()` | 277 |  |
| `float Sample(Vector3 p)` | 280 | summary>采样单倍频噪声。</summary> |
| `float SampleFbm(Vector3 p)` | 294 | summary>采样 fBm（分形布朗运动）。</summary> |
| `Vector3 SampleCurl(Vector3 p, float eps = 0.01f)` | 316 | summary>采样 Curl 噪声（向量场，无散度）。</summary> |

#### `YamaEngine.Particles.SimplexNoise3D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:337`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 3D Simplex 噪声（Stefan Gustavson 实现）。比 Perlin 更快且无方向伪影。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SimplexNoise3D(int seed)` | 350 |  |
| `float Noise(Vector3 pos)` | 368 | summary>采样 Simplex 噪声，返回 [-1,1]。</summary> |

#### `YamaEngine.Particles.WorleyNoise3D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:423`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 3D Worley（细胞）噪声：返回到最近特征点的距离。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WorleyNoise3D(int seed)` | 428 |  |
| `float Noise(Vector3 p)` | 446 | summary>采样 Worley 噪声（F1），返回 [0,1]。</summary> |

#### `YamaEngine.Particles.DIDataInterfaceVectorField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:482`
- 继承/泛型尾缀：`: FlowVFXDataInterfaceReal`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 向量场接口：3D 纹理采样，三线性插值，世界空间映射。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[] Data;        // 三维纹理数据` | 484 |  |
| `int Width, Height, Depth` | 485 |  |
| `Vector3 BoundsMin = new(-5, -5, -5)` | 486 |  |
| `Vector3 BoundsMax = new(5, 5, 5)` | 487 |  |
| `bool WorldSpace = true` | 488 |  |
| `DIDataInterfaceVectorField()` | 490 |  |
| `void Initialize(int w, int h, int d)` | 492 |  |
| `override void Reset()` | 498 |  |
| `void SetVoxel(int x, int y, int z, Vector3 v)` | 504 | summary>设置体素值。</summary> |
| `Vector3 SampleWorld(Vector3 worldPos)` | 514 | summary>世界坐标采样（三线性插值）。</summary> |

#### `YamaEngine.Particles.DIDataInterfaceTriangleLookup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:575`
- 继承/泛型尾缀：`: FlowVFXDataInterfaceReal`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 三角网格查找接口：在网格表面采样属性（位置/法线/UV）。 / 通过最近点投影到最近三角形。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[] Vertices = Array.Empty<Vector3>()` | 577 |  |
| `Vector3[] Normals = Array.Empty<Vector3>()` | 578 |  |
| `Vector2[] UVs = Array.Empty<Vector2>()` | 579 |  |
| `int[] Indices = Array.Empty<int>()` | 580 |  |
| `DIDataInterfaceTriangleLookup()` | 582 |  |
| `override void Reset()` | 584 |  |
| `int FindClosestTriangle(Vector3 query)` | 587 | summary>查找离 query 最近的三角形索引（暴力最近）。</summary> |
| `Vector3 SampleNormal(Vector3 query)` | 604 | summary>采样最近三角形的属性。</summary> |
| `static Vector3 ClosestPointOnTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c)` | 615 | summary>点 P 到三角形 ABC 的最近点（基于 Ericson Real-Time Collision Detection）。</summary> |

#### `YamaEngine.Particles.DIDataInterfaceGrid2D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:663`
- 继承/泛型尾缀：`: FlowVFXDataInterfaceReal`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 2D 网格接口：将粒子栅格化为密度场，支持网格→粒子的反馈力。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridW = 64, GridH = 64` | 665 |  |
| `Vector2 BoundsMin = new(-10, -10)` | 666 |  |
| `Vector2 BoundsMax = new(10, 10)` | 667 |  |
| `float[] Density` | 668 |  |
| `float[] VelocityX` | 669 |  |
| `float[] VelocityY` | 670 |  |
| `DIDataInterfaceGrid2D()` | 672 |  |
| `void Initialize()` | 674 |  |
| `override void Reset()` | 681 |  |
| `(int gx, int gy) WorldToGrid(Vector2 world)` | 689 | summary>世界坐标→网格索引。</summary> |
| `void RasterizeFromParticles(FlowVFXParticleDataReal particles)` | 699 | summary>从粒子列表累积密度场（双线性散布）。</summary> |
| `Vector2 SampleGridVelocity(Vector2 world)` | 742 | summary>网格→粒子反馈：返回网格速度（双线性采样）。</summary> |

#### `YamaEngine.Particles.DIDataInterfaceSparseGrid`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:774`
- 继承/泛型尾缀：`: FlowVFXDataInterfaceReal`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 稀疏网格接口：只存储被占据的体素，使用字典哈希查找，节省内存。 / 键 = 体素坐标三元组打包的 long。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float VoxelSize = 0.5f` | 776 |  |
| `Dictionary<long, VoxelData> Voxels = new()` | 777 |  |
| `DIDataInterfaceSparseGrid()` | 779 |  |
| `override void Reset()` | 781 |  |
| `(int x, int y, int z) WorldToVoxel(Vector3 world)` | 784 | summary>世界坐标→体素坐标。</summary> |
| `static long PackVoxel(int x, int y, int z)` | 794 | summary>打包体素坐标为 long 键。</summary> |
| `void SetVoxel(Vector3 world, Vector3 value)` | 804 | summary>向体素写入数据。</summary> |
| `VoxelData? GetVoxel(int x, int y, int z)` | 821 | summary>哈希查找体素。</summary> |
| `Vector3 SampleWorld(Vector3 world)` | 828 | summary>采样世界坐标处的体素（无插值）。</summary> |
| `void RasterizeFromParticles(FlowVFXParticleDataReal particles)` | 836 | summary>从粒子列表栅格化。</summary> |

#### `YamaEngine.Particles.VoxelData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:848`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>体素数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Value;  // 累积值` | 850 |  |
| `int Count;      // 占据粒子数` | 851 |  |
| `Vector3 Average` | 852 |  |

#### `YamaEngine.Particles.DIDataInterfaceNeighborGrid`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXDataInterfaceReal.cs:863`
- 继承/泛型尾缀：`: FlowVFXDataInterfaceReal`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 邻居网格接口：使用空间哈希加速粒子间邻居查询。 / 每个哈希桶存储该体素内的粒子索引列表。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CellSize = 0.5f` | 865 |  |
| `float QueryRadius = 1f` | 866 |  |
| `DIDataInterfaceNeighborGrid()` | 870 |  |
| `override void Reset()` | 872 |  |
| `void Build(FlowVFXParticleDataReal particles)` | 875 | summary>从粒子列表构建空间哈希。</summary> |
| `List<int> QueryNeighbors(FlowVFXParticleDataReal particles, Vector3 center)` | 897 | summary>查询半径内的邻居粒子索引。</summary> |
| `List<int> QueryKNearest(FlowVFXParticleDataReal particles, int particleIndex, int k)` | 924 | summary>查询某粒子周围最近 K 个邻居（按距离排序）。</summary> |

### 源文件 `YamaEngine/Particles/FlowVFXEmitterReal.cs`

该文件 923 行；下列 18 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Particles.SpawnState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>发射器生命周期状态。</summary>

#### `YamaEngine.Particles.RealSpawnMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>发射模式：决定如何根据时间/位移生成粒子。</summary>

#### `YamaEngine.Particles.RealSimSpace`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>模拟空间：粒子坐标相对于哪一坐标系积分。</summary>

#### `YamaEngine.Particles.EmitterSpawnState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 发射器状态机。管理 Inactive→Spawning→Updating→CompleteLoop→End 的迁移， / 处理延迟启动、循环计数与持续时间。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SpawnState State` | 67 | summary>当前状态。</summary> |
| `float EmitterTime` | 70 | summary>发射器累计运行时间（秒）。</summary> |
| `float LoopTime` | 73 | summary>当前循环内已运行时间（秒）。</summary> |
| `int LoopsCompleted` | 76 | summary>已完成循环次数。</summary> |
| `bool InDelay` | 79 | summary>是否处于延迟启动阶段。</summary> |
| `void Configure(float delayDuration, float loopDuration, int maxLoops)` | 87 | summary>配置状态机参数。</summary> |
| `void Start()` | 95 | summary>启动发射器。</summary> |
| `void Stop()` | 105 | summary>停止发射器（不再生成新粒子，已存活粒子继续更新）。</summary> |
| `SpawnState Advance(float dt)` | 110 | summary> |
| `float LoopNormalized` | 146 | summary>归一化循环进度 [0,1)。</summary> |

#### `YamaEngine.Particles.EmitterShapeBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:157`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 发射形状基类。每个派生类实现 <see cref="SamplePosition"/> 返回形状内/表面 / 的一个随机点，以及 <see cref="SampleNormal"/> 返回该点处法线（用于沿法线发射）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract Vector3 SamplePosition(ref RealRng rng)` | 160 | summary>采样一个发射位置（发射器局部坐标）。</summary> |
| `virtual Vector3 SampleNormal(ref RealRng rng)` | 163 | summary>采样指定位置处的法线（默认 +Z）。</summary> |

#### `YamaEngine.Particles.PointShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:167`
- 继承/泛型尾缀：`: EmitterShapeBase`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>点形状：无偏移，所有粒子从原点发射。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override Vector3 SamplePosition(ref RealRng rng)` | 169 |  |
| `override Vector3 SampleNormal(ref RealRng rng)` | 170 |  |

#### `YamaEngine.Particles.BoxShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:174`
- 继承/泛型尾缀：`: EmitterShapeBase`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>盒形：在 AABB 内均匀采样，位置 = 中心 + Random*halfExtents。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Center = Vector3.Zero` | 176 |  |
| `Vector3 HalfExtents = Vector3.One` | 177 |  |
| `bool SurfaceOnly` | 178 |  |
| `override Vector3 SamplePosition(ref RealRng rng)` | 180 |  |
| `override Vector3 SampleNormal(ref RealRng rng)` | 206 |  |

#### `YamaEngine.Particles.SphereShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:226`
- 继承/泛型尾缀：`: EmitterShapeBase`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 球形：球面均匀采样（acos(2u-1) → 球坐标 → 笛卡尔）。 / 使用逆变换采样保证球面面积均匀分布。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Center = Vector3.Zero` | 228 |  |
| `float Radius = 1f` | 229 |  |
| `bool SurfaceOnly = true` | 230 |  |
| `float HemisphereSign; // 0=完整球, >0=上半球, <0=下半球` | 231 |  |
| `override Vector3 SamplePosition(ref RealRng rng)` | 233 |  |
| `override Vector3 SampleNormal(ref RealRng rng)` | 260 |  |

#### `YamaEngine.Particles.CylinderShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:275`
- 继承/泛型尾缀：`: EmitterShapeBase`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>圆柱形：圆面随机角度 + 随机高度。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Center = Vector3.Zero` | 277 |  |
| `float Radius = 1f` | 278 |  |
| `float Height = 2f` | 279 |  |
| `bool SurfaceOnly` | 280 |  |
| `override Vector3 SamplePosition(ref RealRng rng)` | 282 |  |
| `override Vector3 SampleNormal(ref RealRng rng)` | 312 |  |

#### `YamaEngine.Particles.ConeShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:321`
- 继承/泛型尾缀：`: EmitterShapeBase`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>锥形：圆面角度 + 高度 → 半径线性插值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Apex = Vector3.Zero` | 323 |  |
| `Vector3 Axis = Vector3.UnitZ` | 324 |  |
| `float HalfAngle = MathF.PI / 6f; // 半锥角（弧度）` | 325 |  |
| `float Height = 2f` | 326 |  |
| `bool FromBase; // true=从底面圆盘发射, false=从锥体内发射` | 327 |  |
| `override Vector3 SamplePosition(ref RealRng rng)` | 329 |  |
| `override Vector3 SampleNormal(ref RealRng rng)` | 356 |  |

#### `YamaEngine.Particles.MeshShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:379`
- 继承/泛型尾缀：`: EmitterShapeBase`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 网格表面：三角形面积加权随机 → 重心坐标随机点 → 变换。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[] Vertices = Array.Empty<Vector3>()` | 382 | summary>网格顶点（局部坐标）。</summary> |
| `int[] Indices = Array.Empty<int>()` | 384 | summary>三角形索引（每 3 个为一个三角形）。</summary> |
| `Matrix4x4 Transform = Matrix4x4.Identity` | 385 |  |
| `void BuildAreaCdf()` | 391 | summary>预计算累积面积分布（CDF），用于面积加权采样。</summary> |
| `override Vector3 SamplePosition(ref RealRng rng)` | 410 |  |
| `override Vector3 SampleNormal(ref RealRng rng)` | 437 |  |

#### `YamaEngine.Particles.DiscShape`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:462`
- 继承/泛型尾缀：`: EmitterShapeBase`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>圆盘形状：圆面均匀采样（半径 sqrt(r) 保证均匀）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Center = Vector3.Zero` | 464 |  |
| `Vector3 Normal = Vector3.UnitZ` | 465 |  |
| `float Radius = 1f` | 466 |  |
| `bool SurfaceOnly = true; // true=圆周, false=圆面` | 467 |  |
| `override Vector3 SamplePosition(ref RealRng rng)` | 469 |  |
| `override Vector3 SampleNormal(ref RealRng rng)` | 478 |  |

#### `YamaEngine.Particles.SpawnDirectionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:487`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>发射方向模式。</summary>

#### `YamaEngine.Particles.SpawnDirectionCalculator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:504`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 发射方向计算器。根据模式与形状法线/位置生成归一化发射方向。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 Compute(` | 507 | summary>计算发射方向。</summary> |

#### `YamaEngine.Particles.SpawnBurst`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:576`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>单次爆发描述：在指定发射器时间爆发 count 个粒子。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time;       // 触发时间（秒，相对发射器启动）` | 578 |  |
| `int Count;        // 爆发数量` | 579 |  |
| `bool Fired;       // 是否已触发` | 580 |  |
| `float TimeLo;     // 随机时间抖动下界` | 581 |  |
| `float TimeHi;     // 随机时间抖动上界` | 582 |  |
| `SpawnBurst(float time, int count, float timeLo = 0f, float timeHi = 0f)` | 584 |  |

#### `YamaEngine.Particles.SpawnRequest`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:595`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>单帧发射请求（发射器输出，模拟器消费）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 598 | summary>本帧要发射的粒子数。</summary> |
| `float LoopNormalized` | 600 | summary>本帧归一化循环进度（用于模块按生命采样曲线）。</summary> |

#### `YamaEngine.Particles.RealRng`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:611`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 确定性 xorshift128 随机数生成器。可播种以保证粒子行为可复现。 / 提供 [0,1) 浮点与 [lo,hi) 整数区间。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RealRng(uint seed)` | 615 |  |
| `uint NextUInt()` | 635 | summary>下一个 32 位无符号整数。</summary> |
| `float NextFloat()` | 644 | summary>[0,1) 浮点。</summary> |
| `int Range(int lo, int hi)` | 647 | summary>[lo,hi) 整数。</summary> |
| `float Range(float min, float max)` | 654 | summary>[min,max] 浮点。</summary> |

#### `YamaEngine.Particles.FlowVFXEmitterReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXEmitterReal.cs:665`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 真实 FlowVFX 粒子发射器。封装发射率/发射模式/Burst/生命周期/循环/延迟 / 发射器位置/旋转/缩放。每帧调用 <see cref="Tick"/> 产出 <see cref="SpawnRequest"/>。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RealSpawnMode SpawnMode = RealSpawnMode.Rate` | 669 | summary>发射模式。</summary> |
| `float SpawnRate = 64f` | 672 | summary>每秒发射数（Rate 模式）。</summary> |
| `List<SpawnBurst> Bursts = new()` | 675 | summary>Burst 列表（Burst 模式）。</summary> |
| `float DistancePerParticle = 0.5f` | 678 | summary>每发射一个粒子所需移动的距离（Distance 模式）。</summary> |
| `float DelayDuration` | 682 | summary>延迟启动时间（秒）。</summary> |
| `float LoopDuration = 5f` | 684 | summary>单次循环持续时间（秒）。</summary> |
| `int MaxLoops = -1` | 686 | summary>最大循环次数（-1 = 无限）。</summary> |
| `Vector3 Position = Vector3.Zero` | 690 | summary>发射器位置（世界）。</summary> |
| `Vector3 RotationEuler = Vector3.Zero` | 692 | summary>发射器旋转（欧拉角，弧度）。</summary> |
| `Vector3 Scale = Vector3.One` | 694 | summary>发射器缩放。</summary> |
| `RealSimSpace SimulationSpace = RealSimSpace.World` | 697 | summary>模拟空间。</summary> |
| `EmitterShapeBase? Shape` | 700 | summary>发射形状。</summary> |
| `SpawnDirectionMode DirectionMode = SpawnDirectionMode.Normal` | 703 | summary>发射方向模式。</summary> |
| `Vector3 BaseDirection = Vector3.UnitZ` | 705 | summary>基准方向（Cone/Tangent 模式用）。</summary> |
| `Vector3 Target = Vector3.Zero` | 707 | summary>目标点（TowardTarget 模式用）。</summary> |
| `float DirectionConeHalfAngle = MathF.PI / 8f` | 709 | summary>锥形方向半角（弧度）。</summary> |
| `uint Seed = 0x12345678` | 712 | summary>随机种子。</summary> |
| `EmitterSpawnState StateMachine` | 716 | summary>状态机。</summary> |
| `Matrix4x4 EmitterTransform` | 726 | summary>发射器本地→世界变换矩阵。</summary> |
| `FlowVFXEmitterReal()` | 738 |  |
| `void Reset()` | 744 | summary>重置发射器到初始状态。</summary> |
| `void SetTransform(Vector3 position, Vector3 rotationEuler, Vector3 scale)` | 762 | summary>设置发射器变换（位置/旋转/缩放）。</summary> |
| `bool Tick(float dt, out SpawnRequest request)` | 775 | summary> |
| `Vector3 SampleSpawnPosition()` | 885 | summary> |
| `Vector3 SampleSpawnDirection(Vector3 worldPos)` | 897 | summary> |
| `float SampleRandom()` | 913 | summary>采样一个 [0,1) 随机数（供初始化模块使用，保证确定性）。</summary> |
| `float SampleRange(float min, float max)` | 916 | summary>采样 [min,max] 随机数。</summary> |
| `RealRng GetRng()` | 921 | summary>获取一个随机数（外部模块使用）。</summary> |

### 源文件 `YamaEngine/Particles/FlowVFXModulesReal.cs`

该文件 1190 行；下列 39 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Particles.FlowVFXModuleStageReal`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>模块阶段（决定在模拟管线的哪个阶段执行）。</summary>

#### `YamaEngine.Particles.FlowVFXModuleReal`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 粒子模块基类。每个模块实现 <see cref="Execute"/>，对 SoA 粒子数据中 / [startIndex, startIndex+count) 区间的粒子执行特定行为。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 44 | summary>模块名称。</summary> |
| `FlowVFXModuleStageReal Stage` | 47 | summary>执行阶段。</summary> |
| `int Priority` | 50 | summary>优先级（数值越小越先执行）。</summary> |
| `bool Enabled = true` | 53 | summary>是否启用。</summary> |
| `FlowVFXParticleSimulationReal? Simulation` | 56 | summary>关联的模拟器（碰撞/事件模块需要回写事件）。</summary> |
| `abstract void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 59 | summary>执行模块。对粒子区间 [startIndex, startIndex+count) 操作。</summary> |
| `void ForEachActive(FlowVFXParticleDataReal particles, int startIndex, int count, Action<int, float> body)` | 62 | summary>遍历活跃粒子的辅助（spawn 模块传入 count=1 单粒子）。</summary> |
| `void ForSingle(FlowVFXParticleDataReal particles, int startIndex, int count, Action<int, float> body)` | 74 | summary>单粒子执行辅助（spawn 模块：startIndex 是槽位索引，count=1）。</summary> |

#### `YamaEngine.Particles.InitializePositionModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:88`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>初始化位置模块：将粒子位置设为发射器采样位置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Offset = Vector3.Zero` | 90 |  |
| `InitializePositionModule()` | 91 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 93 |  |

#### `YamaEngine.Particles.InitializeVelocityModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:103`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>初始化速度模块：速度 = 发射方向 × 速率（带随机范围）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SpeedMin = 1f` | 105 |  |
| `float SpeedMax = 2f` | 106 |  |
| `InitializeVelocityModule()` | 107 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 109 |  |

#### `YamaEngine.Particles.InitializeColorModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:123`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>初始化颜色模块：渐变采样 / 随机色调。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 ColorMin = new(1, 1, 1, 1)` | 125 |  |
| `Vector4 ColorMax = new(1, 1, 1, 1)` | 126 |  |
| `bool RandomHue` | 127 |  |
| `float Saturation = 1f` | 128 |  |
| `float Value = 1f` | 129 |  |
| `InitializeColorModule()` | 130 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 132 |  |
| `static Vector4 HsvToRgb(float h, float s, float v)` | 150 | summary>HSV→RGB（线性空间）。</summary> |

#### `YamaEngine.Particles.InitializeSizeModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:168`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>初始化大小模块：曲线采样 / 随机范围。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 SizeMin = new(0.1f, 0.1f)` | 170 |  |
| `Vector2 SizeMax = new(0.3f, 0.3f)` | 171 |  |
| `float UniformScaleMin = 0f` | 172 |  |
| `float UniformScaleMax = 0f` | 173 |  |
| `InitializeSizeModule()` | 174 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 176 |  |

#### `YamaEngine.Particles.InitializeLifeModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:190`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>初始化生命模块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float LifeMin = 1f` | 192 |  |
| `float LifeMax = 3f` | 193 |  |
| `InitializeLifeModule()` | 194 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 196 |  |

#### `YamaEngine.Particles.InitializeRotationModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:209`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>初始化旋转模块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float RotationMin` | 211 |  |
| `float RotationMax = MathF.PI * 2f` | 212 |  |
| `float RotationRateMin = -1f` | 213 |  |
| `float RotationRateMax = 1f` | 214 |  |
| `InitializeRotationModule()` | 215 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 217 |  |

#### `YamaEngine.Particles.InitializeMassModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:230`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>初始化质量模块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MassMin = 0.5f` | 232 |  |
| `float MassMax = 2f` | 233 |  |
| `InitializeMassModule()` | 234 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 236 |  |

#### `YamaEngine.Particles.GravityModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:251`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>重力模块：v += g*dt，g = 9.81 × direction。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Direction = new(0, -1, 0)` | 253 |  |
| `float Strength = 9.81f` | 254 |  |
| `bool UseMass; // true: a = F/m, 此处 F=g*m ⇒ 与质量无关；保留开关用于教学` | 255 |  |
| `GravityModule()` | 256 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 258 |  |

#### `YamaEngine.Particles.DragModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:269`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>阻力模块：线性阻力 v *= (1-drag*dt)；二次阻力 v *= (1-drag*\|v\|*dt)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Drag = 0.5f` | 271 |  |
| `bool Quadratic` | 272 |  |
| `DragModule()` | 273 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 275 |  |

#### `YamaEngine.Particles.WindForceModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:296`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>风力模块：v += windDir × windStrength × dt。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 WindDirection = new(1, 0, 0)` | 298 |  |
| `float WindStrength = 2f` | 299 |  |
| `WindForceModule()` | 300 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 302 |  |

#### `YamaEngine.Particles.AttractionForceModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:315`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>吸引力模块：朝目标点的力，距离衰减，强度可调。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Target = Vector3.Zero` | 317 |  |
| `float Strength = 5f` | 318 |  |
| `float Falloff = 2f` | 320 | summary>衰减：0=恒定, 1=线性, 2=平方反比。</summary> |
| `float MinDistance = 0.1f` | 321 |  |
| `bool UseMass = true; // true: a=F/m` | 322 |  |
| `AttractionForceModule()` | 323 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 325 |  |

#### `YamaEngine.Particles.RepulsionForceModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:348`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>排斥力模块：远离目标点（与吸引力相反）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Source = Vector3.Zero` | 350 |  |
| `float Strength = 5f` | 351 |  |
| `float Radius = 5f` | 352 |  |
| `bool UseMass = true` | 353 |  |
| `RepulsionForceModule()` | 354 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 356 |  |

#### `YamaEngine.Particles.VortexModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:376`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>涡旋力模块：围绕轴旋转 + 轴向力 + 径向力。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 AxisOrigin = Vector3.Zero` | 378 |  |
| `Vector3 AxisDirection = new(0, 1, 0)` | 379 |  |
| `float AngularSpeed = 3f;   // 切向角速度` | 380 |  |
| `float AxialForce = 1f;     // 沿轴方向力` | 381 |  |
| `float RadialForce;         // 径向力（正=向外, 负=向内）` | 382 |  |
| `VortexModule()` | 383 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 385 |  |

#### `YamaEngine.Particles.CurlNoiseForceModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:410`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / Curl 噪声力模块：3D Perlin 噪声梯度 → 速度势场 → 旋度(叉积) → 无散度力场。 / 真实实现：对 Perlin 噪声 N(x) 求三维梯度，取梯度的旋度作为力。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Strength = 3f` | 412 |  |
| `float Frequency = 0.5f` | 413 |  |
| `float TimeScale = 0.2f` | 414 |  |
| `int Octaves = 2` | 415 |  |
| `float Lacunarity = 2f` | 416 |  |
| `float Gain = 0.5f` | 417 |  |
| `CurlNoiseForceModule()` | 420 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 422 |  |

#### `YamaEngine.Particles.TurbulenceModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:476`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>湍流模块：Perlin 噪声 + 时间偏移 → 力场。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Strength = 2f` | 478 |  |
| `float Frequency = 0.3f` | 479 |  |
| `float TimeScale = 0.5f` | 480 |  |
| `TurbulenceModule()` | 484 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 486 |  |

#### `YamaEngine.Particles.OrbitModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:503`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>轨道运动模块：围绕中心点旋转，角速度 + 半径衰减。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Center = Vector3.Zero` | 505 |  |
| `Vector3 Axis = new(0, 1, 0)` | 506 |  |
| `float AngularSpeed = 3f;   // 轨道角速度（rad/s）` | 507 |  |
| `float RadiusDecay = 0f;    // 半径衰减率（正=向中心收缩）` | 508 |  |
| `OrbitModule()` | 510 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 512 |  |

#### `YamaEngine.Particles.VelocityConstrainModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:537`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>速度约束模块：X/Y/Z 轴锁定 + 速度范围钳制。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool LockX, LockY, LockZ` | 539 |  |
| `float MinSpeed` | 540 |  |
| `float MaxSpeed = float.MaxValue` | 541 |  |
| `VelocityConstrainModule()` | 542 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 544 |  |

#### `YamaEngine.Particles.LifetimeUpdateModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:565`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>生命更新模块：life -= dt。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LifetimeUpdateModule()` | 567 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 569 |  |

#### `YamaEngine.Particles.ColorUpdateModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:580`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>颜色更新模块：按生命渐变采样。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 StartColor = new(1, 1, 1, 1)` | 582 |  |
| `Vector4 EndColor = new(1, 1, 1, 0)` | 583 |  |
| `bool FadeAlphaOnly` | 584 |  |
| `ColorUpdateModule()` | 585 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 587 |  |

#### `YamaEngine.Particles.SizeUpdateModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:608`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>大小更新模块：按生命曲线采样。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 StartSize = new(0.2f, 0.2f)` | 610 |  |
| `Vector2 EndSize = new(0.05f, 0.05f)` | 611 |  |
| `SizeUpdateModule()` | 612 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 614 |  |

#### `YamaEngine.Particles.RotationUpdateModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:625`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>旋转更新模块：rotation += rotationRate*dt。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RotationUpdateModule()` | 627 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 629 |  |

#### `YamaEngine.Particles.CollisionResponseReal`

- 类别：`public static class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:645`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 碰撞响应辅助：反射向量 = v - 2*(v·n)*n，再乘以弹性系数与摩擦衰减。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 Reflect(Vector3 velocity, Vector3 normal, float restitution, float friction)` | 652 | summary>计算碰撞后的反射速度。</summary> |

#### `YamaEngine.Particles.CollisionPlaneModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:665`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>平面碰撞模块：距离平面 &lt; 0 → 反弹。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 PlanePoint = Vector3.Zero` | 667 |  |
| `Vector3 PlaneNormal = new(0, 1, 0)` | 668 |  |
| `float Restitution = 0.5f` | 669 |  |
| `float Friction = 0.1f` | 670 |  |
| `float Radius = 0.05f` | 671 |  |
| `bool KillOnCollision` | 672 |  |
| `CollisionPlaneModule()` | 673 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 675 |  |

#### `YamaEngine.Particles.CollisionBoxModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:697`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>盒碰撞模块：AABB 检测 → 反弹。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 BoxMin = new(-5, -5, -5)` | 699 |  |
| `Vector3 BoxMax = new(5, 5, 5)` | 700 |  |
| `float Restitution = 0.5f` | 701 |  |
| `float Friction = 0.1f` | 702 |  |
| `float Radius = 0.05f` | 703 |  |
| `bool KillOnCollision` | 704 |  |
| `CollisionBoxModule()` | 705 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 707 |  |

#### `YamaEngine.Particles.CollisionSphereModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:740`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>球碰撞模块：距离 &lt; 半径 → 反弹。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Center = Vector3.Zero` | 742 |  |
| `float Radius = 1f` | 743 |  |
| `float Restitution = 0.5f` | 744 |  |
| `float Friction = 0.1f` | 745 |  |
| `bool KillOnCollision` | 746 |  |
| `CollisionSphereModule()` | 747 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 749 |  |

#### `YamaEngine.Particles.CollisionDepthBufferModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:770`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>深度缓冲碰撞模块：采样场景深度 → 比较 → 反弹。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Func<Vector3, float>? SampleSceneDepth` | 773 | summary>场景深度采样回调（世界坐标 → 线性深度）。</summary> |
| `float Restitution = 0.4f` | 774 |  |
| `float Friction = 0.2f` | 775 |  |
| `float Bias = 0.01f` | 776 |  |
| `bool KillOnCollision` | 777 |  |
| `CollisionDepthBufferModule()` | 778 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 780 |  |

#### `YamaEngine.Particles.ParticleRenderVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:810`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>渲染顶点（精灵/丝带通用）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 812 |  |
| `Vector2 UV` | 813 |  |
| `Vector4 Color` | 814 |  |

#### `YamaEngine.Particles.ParticleRenderBatch`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:818`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>渲染批次。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string MaterialName = "DefaultParticle"` | 820 |  |
| `BlendModeReal BlendMode = BlendModeReal.AlphaBlend` | 821 |  |
| `List<ParticleRenderVertex> Vertices = new()` | 822 |  |
| `List<int> Indices = new()` | 823 |  |
| `string TextureName = ""` | 824 |  |
| `void Clear()` | 825 |  |

#### `YamaEngine.Particles.BlendModeReal`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:829`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>混合模式。</summary>

#### `YamaEngine.Particles.SpriteRendererModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:838`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>精灵渲染模块：面朝相机/双面/排序/混合/纹理。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 CameraPosition = new(0, 0, -10)` | 840 |  |
| `Vector3 CameraUp = new(0, 1, 0)` | 841 |  |
| `bool DoubleSided = true` | 842 |  |
| `BlendModeReal BlendMode = BlendModeReal.AlphaBlend` | 843 |  |
| `string TextureName = ""` | 844 |  |
| `string MaterialName = "ParticleSprite"` | 845 |  |
| `ParticleRenderBatch Batch = new()` | 846 |  |
| `SpriteRendererModule()` | 848 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 850 |  |

#### `YamaEngine.Particles.RibbonRendererModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:898`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>丝带渲染模块：粒子连线，UV 沿丝带，宽度曲线。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Width = 0.2f` | 900 |  |
| `BlendModeReal BlendMode = BlendModeReal.Additive` | 901 |  |
| `string TextureName = ""` | 902 |  |
| `string MaterialName = "ParticleRibbon"` | 903 |  |
| `ParticleRenderBatch Batch = new()` | 904 |  |
| `RibbonRendererModule()` | 906 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 908 |  |

#### `YamaEngine.Particles.MeshRendererModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:948`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>网格渲染模块：每个粒子渲染一个网格实例。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string MeshName = "ParticleMesh"` | 950 |  |
| `BlendModeReal BlendMode = BlendModeReal.Opaque` | 951 |  |
| `string MaterialName = "ParticleMeshMat"` | 952 |  |
| `List<ParticleRenderVertex> InstanceVertices = new()` | 953 |  |
| `List<Matrix4x4> InstanceTransforms = new()` | 954 |  |
| `MeshRendererModule()` | 956 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 958 |  |

#### `YamaEngine.Particles.BeamRendererModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:975`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>光束渲染模块：起点→终点，噪音/扰动，UV。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 BeamStart = Vector3.Zero` | 977 |  |
| `Vector3 BeamEnd = new(0, 5, 0)` | 978 |  |
| `int Segments = 16` | 979 |  |
| `float Width = 0.1f` | 980 |  |
| `float NoiseStrength = 0.3f` | 981 |  |
| `float NoiseFrequency = 1f` | 982 |  |
| `BlendModeReal BlendMode = BlendModeReal.Additive` | 983 |  |
| `string TextureName = "Beam"` | 984 |  |
| `string MaterialName = "ParticleBeam"` | 985 |  |
| `ParticleRenderBatch Batch = new()` | 986 |  |
| `BeamRendererModule()` | 989 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 991 |  |

#### `YamaEngine.Particles.DeathEventModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:1033`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>死亡事件模块：粒子死亡时触发（生成子粒子/播放声音）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SpawnCount;          // 死亡时生成子粒子数` | 1035 |  |
| `string SoundEvent = "";  // 死亡时播放的声音` | 1036 |  |
| `Action<Vector3, Vector3>? OnDeath` | 1037 |  |
| `DeathEventModule()` | 1038 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 1040 |  |

#### `YamaEngine.Particles.CollisionEventModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:1057`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>碰撞事件模块：碰撞时触发（生成火花）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SparkCount = 4` | 1059 |  |
| `Action<Vector3, Vector3, Vector3>? OnCollision` | 1060 |  |
| `CollisionEventModule()` | 1061 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 1063 |  |

#### `YamaEngine.Particles.SpawnEventModule`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:1078`
- 继承/泛型尾缀：`: FlowVFXModuleReal`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>生成事件模块：粒子生成时触发。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Action<Vector3, Vector3>? OnSpawn` | 1080 |  |
| `SpawnEventModule()` | 1081 |  |
| `override void Execute(FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 1083 |  |

#### `YamaEngine.Particles.RealPerlinNoise3D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXModulesReal.cs:1105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 经典 3D Perlin 噪声（Ken Perlin 改进版）。使用 256 位置换表与梯度表， / 支持多通道（不同种子偏移）以避免退化为同一方向。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RealPerlinNoise3D(int seed)` | 1110 |  |
| `float Noise(Vector3 p, int channel = 1)` | 1147 | summary>采样 3D Perlin 噪声，返回 [-1,1]。</summary> |

### 源文件 `YamaEngine/Particles/FlowVFXParticleSimulationReal.cs`

该文件 469 行；下列 6 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Particles.FlowVFXParticleDataReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSimulationReal.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 粒子数据（Structure of Arrays 布局）。每个属性独占一段连续内存， / 利于缓存预取与向量化。容量固定，通过活跃/空闲索引表管理分配。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Capacity` | 29 | summary>最大容量。</summary> |
| `Vector3[] Position` | 32 |  |
| `Vector3[] Velocity` | 33 |  |
| `Vector4[] Color;        // RGBA 线性` | 34 |  |
| `Vector2[] Size;         // 宽高` | 35 |  |
| `float[] Life;           // 剩余生命` | 36 |  |
| `float[] MaxLife;        // 初始生命` | 37 |  |
| `float[] Rotation;       // 旋转角（弧度）` | 38 |  |
| `float[] RotationRate;   // 角速度` | 39 |  |
| `float[] Mass` | 40 |  |
| `float[] DistanceTraveled` | 41 |  |
| `float[] RandomSeed;     // 每粒子随机种子（用于确定性曲线采样）` | 42 |  |
| `Vector4[] CustomData;   // 自定义数据（子发射器 ID 等）` | 43 |  |
| `bool[] Alive` | 44 |  |
| `readonly List<int> ActiveIndices = new()` | 47 | summary>当前活跃粒子索引列表（紧凑，无空洞）。</summary> |
| `FlowVFXParticleDataReal(int capacity)` | 52 |  |
| `int ActiveCount` | 74 | summary>当前活跃粒子数。</summary> |
| `int Allocate()` | 77 | summary>分配一个粒子槽位。返回 -1 表示池满。</summary> |
| `void InitDefaults(int idx)` | 89 | summary> |
| `void Release(int idx)` | 109 | summary> |
| `void Reset()` | 125 | summary>重置所有数据（清空活跃列表，回收所有槽位）。</summary> |
| `float GetNormalizedLife(int idx)` | 134 | summary>获取第 i 个活跃粒子的归一化生命 [0,1]（1=刚出生, 0=即将死亡）。</summary> |

#### `YamaEngine.Particles.RealParticleSortMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSimulationReal.cs:146`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>粒子排序模式。</summary>

#### `YamaEngine.Particles.ParticleSorter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSimulationReal.cs:160`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 粒子排序器。使用快速排序对活跃索引按指定模式排序。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Sort(FlowVFXParticleDataReal data, RealParticleSortMode mode, Vector3 cameraPos)` | 163 | summary>对活跃索引列表原地排序。</summary> |

#### `YamaEngine.Particles.RealParticleEventType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSimulationReal.cs:196`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>粒子事件类型。</summary>

#### `YamaEngine.Particles.ParticleEventReal`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSimulationReal.cs:204`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>粒子事件描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RealParticleEventType Type` | 206 |  |
| `int ParticleIndex` | 207 |  |
| `Vector3 Position` | 208 |  |
| `Vector3 Velocity` | 209 |  |
| `Vector3 CollisionNormal` | 210 |  |
| `float LifeAtEvent` | 211 |  |

#### `YamaEngine.Particles.FlowVFXParticleSimulationReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSimulationReal.cs:227`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 真实粒子模拟器。完整模拟一步： / 1. 发射新粒子（调用 Emitter）

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FlowVFXParticleDataReal Data` | 230 | summary>粒子数据（SoA）。</summary> |
| `int MaxParticles` | 233 | summary>最大粒子容量（可在对象初始化器/运行期配置并重建 SoA 缓冲）。</summary> |
| `FlowVFXEmitterReal? Emitter` | 244 | summary>发射器。</summary> |
| `List<FlowVFXModuleReal> SpawnModules` | 247 | summary>初始化模块堆栈（新生粒子按顺序执行）。</summary> |
| `List<FlowVFXModuleReal> UpdateModules` | 250 | summary>更新模块堆栈（每帧对存活粒子执行）。</summary> |
| `List<FlowVFXModuleReal> RenderModules` | 253 | summary>渲染模块（输出绘制数据）。</summary> |
| `ParticleEventQueue Events` | 256 | summary>事件队列。</summary> |
| `RealParticleSortMode SortMode = RealParticleSortMode.DistanceToCameraDescending` | 259 | summary>排序模式（渲染前应用）。</summary> |
| `Vector3 CameraPosition = -Vector3.UnitZ * 10f` | 262 | summary>渲染排序用的相机位置。</summary> |
| `long TotalSpawned` | 265 | summary>已发射粒子总数（统计）。</summary> |
| `float SimulationTime` | 268 | summary>累计模拟时间（秒）。</summary> |
| `int MaxSubSteps = 4` | 271 | summary>是否固定步长子步模拟。</summary> |
| `float FixedDt = 1f / 60f` | 272 |  |
| `FlowVFXParticleSimulationReal() : this(1024)` | 276 |  |
| `FlowVFXParticleSimulationReal(int maxParticles)` | 278 |  |
| `void Reset()` | 284 | summary>重置模拟器。</summary> |
| `void Simulate(float dt)` | 296 | summary> |
| `void ReportCollision(int particleIndex, Vector3 normal)` | 449 | summary>报告碰撞事件（供碰撞模块调用）。</summary> |
| `string GetStats()` | 464 | summary>获取统计信息字符串。</summary> |

### 源文件 `YamaEngine/Particles/FlowVFXParticleSystem.cs`

该文件 1327 行；下列 27 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`

#### `YamaEngine.Particles.FlowVFXParameterType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX 参数类型。 / /summary>

#### `YamaEngine.Particles.FlowVFXParameter`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX 参数。类型化参数，可序列化为 GPU 常量缓冲或结构化缓冲。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 49 |  |
| `FlowVFXParameterType Type = FlowVFXParameterType.Float` | 50 |  |
| `float FloatValue` | 51 |  |
| `Vector2 Vector2Value` | 52 |  |
| `Vector3 Vector3Value` | 53 |  |
| `Vector4 ColorValue = new(1, 1, 1, 1)` | 54 |  |
| `ParticleCurve CurveValue` | 55 |  |
| `Matrix4x4 MatrixValue = Matrix4x4.Identity` | 56 |  |
| `string TextureName = ""` | 57 |  |
| `bool BoolValue` | 58 |  |
| `int IntValue` | 59 |  |
| `static FlowVFXParameter CreateFloat(string name, float value)` | 62 | summary>创建浮点参数。</summary> |
| `static FlowVFXParameter CreateVec3(string name, Vector3 value)` | 66 | summary>创建向量3参数。</summary> |
| `static FlowVFXParameter CreateColor(string name, Vector4 color)` | 70 | summary>创建颜色参数。</summary> |
| `static FlowVFXParameter CreateCurve(string name, ParticleCurve curve)` | 74 | summary>创建曲线参数。</summary> |
| `float EvaluateFloat(float t, float random = 0f)` | 78 | summary>求值参数（标量路径）。</summary> |
| `Vector3 EvaluateVector3(float t, float random = 0f)` | 93 | summary>求值参数（向量3路径）。</summary> |
| `Vector4 EvaluateColor(float t, float random = 0f)` | 105 | summary>求值参数（颜色路径）。</summary> |

#### `YamaEngine.Particles.FlowVFXEmissionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX 发射模式。决定粒子如何从发射器中产生。 / /summary>

#### `YamaEngine.Particles.FlowVFXDataInterfaceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:148`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX 数据接口类型。定义可被模块访问的外部数据源。 / /summary>

#### `YamaEngine.Particles.FlowVFXDataInterface`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:161`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX 数据接口抽象基类。为模块提供外部数据访问能力。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "DataInterface"` | 163 |  |
| `FlowVFXDataInterfaceType InterfaceType` | 164 |  |
| `bool IsBound` | 165 |  |
| `abstract bool Bind(RHIDevice device)` | 168 | summary>绑定到具体资源。</summary> |
| `abstract RHIDescriptorHandle GetSRV()` | 171 | summary>获取 SRV 句柄（供 Compute Shader 读取）。</summary> |
| `abstract RHIDescriptorHandle GetUAV()` | 174 | summary>获取 UAV 句柄（供 Compute Shader 写入）。</summary> |
| `abstract RHIBuffer? GetBuffer()` | 177 | summary>获取缓冲描述（供资源绑定布局）。</summary> |
| `virtual void Unbind()` | 180 | summary>解绑释放资源。</summary> |

#### `YamaEngine.Particles.FlowVFXCurveDataInterface`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:186`
- 继承/泛型尾缀：`: FlowVFXDataInterface`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 曲线数据接口。将 ParticleCurve 烘焙为 GPU 缓冲供着色器采样。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ParticleCurve Curve = new(1f)` | 188 |  |
| `FlowVFXCurveDataInterface()` | 193 |  |
| `void SetCurve(ParticleCurve curve)` | 195 |  |
| `override bool Bind(RHIDevice device)` | 197 |  |
| `override RHIDescriptorHandle GetSRV()` | 206 |  |
| `override RHIDescriptorHandle GetUAV()` | 207 |  |
| `override RHIBuffer? GetBuffer()` | 208 |  |
| `override void Unbind()` | 210 |  |

#### `YamaEngine.Particles.FlowVFXNoiseDataInterface`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:221`
- 继承/泛型尾缀：`: FlowVFXDataInterface`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 噪声数据接口。3D/4D 噪声纹理供湍流/力场模块使用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Frequency = 1f` | 223 |  |
| `int Octaves = 4` | 224 |  |
| `float Strength = 1f` | 225 |  |
| `FlowVFXNoiseDataInterface()` | 230 |  |
| `override bool Bind(RHIDevice device)` | 232 |  |
| `override RHIDescriptorHandle GetSRV()` | 241 |  |
| `override RHIDescriptorHandle GetUAV()` | 242 |  |
| `override RHIBuffer? GetBuffer()` | 243 |  |
| `override void Unbind()` | 245 |  |

#### `YamaEngine.Particles.FlowVFXMeshDataInterface`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:256`
- 继承/泛型尾缀：`: FlowVFXDataInterface`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 网格数据接口。提供网格的顶点/索引缓冲，供表面发射使用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer? VertexBuffer` | 258 |  |
| `RHIBuffer? IndexBuffer` | 259 |  |
| `int VertexCount` | 260 |  |
| `int IndexCount` | 261 |  |
| `float AreaScale = 1f` | 262 |  |
| `FlowVFXMeshDataInterface()` | 264 |  |
| `override bool Bind(RHIDevice device)` | 266 |  |
| `override RHIDescriptorHandle GetSRV()` | 272 |  |
| `override RHIDescriptorHandle GetUAV()` | 273 |  |
| `override RHIBuffer? GetBuffer()` | 274 |  |

#### `YamaEngine.Particles.FlowVFXTextureDataInterface`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:280`
- 继承/泛型尾缀：`: FlowVFXDataInterface`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 纹理数据接口。2D/3D/Cube 纹理供渲染模块或采样模块使用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? Texture` | 282 |  |
| `FlowVFXTextureDataInterface()` | 285 |  |
| `override bool Bind(RHIDevice device)` | 287 |  |
| `override RHIDescriptorHandle GetSRV()` | 299 |  |
| `override RHIDescriptorHandle GetUAV()` | 300 |  |
| `override RHIBuffer? GetBuffer()` | 301 |  |

#### `YamaEngine.Particles.FlowVFXModuleStage`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:311`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 模块执行阶段。 / /summary>

#### `YamaEngine.Particles.FlowVFXModule`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:323`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：/summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Module"` | 325 |  |
| `bool Enabled = true` | 326 |  |
| `int ExecutionOrder = 100` | 327 |  |
| `abstract FlowVFXModuleStage Stage` | 328 |  |
| `readonly Dictionary<string, FlowVFXParameter> Inputs = new()` | 331 | summary>模块输入参数（从外部或上一级模块获取）。</summary> |
| `readonly Dictionary<string, FlowVFXParameter> Outputs = new()` | 333 | summary>模块输出参数（供下游模块使用）。</summary> |
| `readonly Dictionary<string, float> OldValues = new()` | 335 | summary>上一帧数值（Old 输入，用于差值计算）。</summary> |
| `readonly List<FlowVFXDataInterface> DataInterfaces = new()` | 337 | summary>数据接口引用。</summary> |
| `FlowVFXParameter AddInput(string name, FlowVFXParameterType type)` | 340 | summary>添加输入参数。</summary> |
| `FlowVFXParameter AddOutput(string name, FlowVFXParameterType type)` | 348 | summary>添加输出参数。</summary> |
| `void BindDataInterface(FlowVFXDataInterface di)` | 356 | summary>绑定数据接口。</summary> |
| `float GetInputFloat(string name, float t = 0f, float rand = 0f)` | 362 | summary>获取输入参数值。</summary> |
| `abstract void Execute(FlowVFXSimulationContext ctx)` | 370 | summary>在 FlowVFXInstance 模拟中执行该模块。</summary> |

#### `YamaEngine.Particles.FlowVFXEmitModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:380`
- 继承/泛型尾缀：`: FlowVFXModule`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 发射控制模块。控制粒子生成数量、生命周期、初始速度、加速度。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override FlowVFXModuleStage Stage` | 382 |  |
| `ParticleCurve SpawnRate = new(100f)` | 385 | summary>每秒发射数量。</summary> |
| `float BurstCount` | 387 | summary>脉冲数量。</summary> |
| `float BurstInterval` | 389 | summary>脉冲间隔。</summary> |
| `ParticleCurve Lifetime = new(3f, 6f)` | 391 | summary>生命周期曲线。</summary> |
| `ParticleCurve InitialSpeed = new(2f, 5f)` | 393 | summary>初始速度。</summary> |
| `Vector3 InitialAcceleration = Vector3.Zero` | 395 | summary>初始加速度。</summary> |
| `ParticleCurve InitialSize = new(0.1f, 0.2f)` | 397 | summary>初始大小。</summary> |
| `Vector4 InitialColor = new(1, 1, 1, 1)` | 399 | summary>初始颜色。</summary> |
| `FlowVFXEmitModule()` | 401 |  |
| `override void Execute(FlowVFXSimulationContext ctx)` | 407 |  |
| `int ComputeSpawnCount(float dt, float elapsedTime, ref float timeAccum, ref float burstTimer)` | 425 | summary>计算本帧应发射数量。</summary> |

#### `YamaEngine.Particles.FlowVFXUpdateModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:453`
- 继承/泛型尾缀：`: FlowVFXModule`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 更新模块。每帧更新粒子属性（位置/速度/旋转/颜色/大小/不透明度）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override FlowVFXModuleStage Stage` | 455 |  |
| `ParticleCurve VelocityX = new(0f)` | 458 | summary>速度覆盖曲线（每轴）。</summary> |
| `ParticleCurve VelocityY = new(0f)` | 459 |  |
| `ParticleCurve VelocityZ = new(0f)` | 460 |  |
| `ColorCurve ColorOverLife = new()` | 462 | summary>颜色随生命周期曲线。</summary> |
| `ParticleCurve SizeXOverLife = new(1f)` | 464 | summary>大小随生命周期曲线。</summary> |
| `ParticleCurve SizeYOverLife = new(1f)` | 465 |  |
| `ParticleCurve OpacityOverLife = new(1f)` | 467 | summary>不透明度曲线。</summary> |
| `ParticleCurve RotationOverLife = new(0f)` | 469 | summary>旋转曲线。</summary> |
| `FlowVFXUpdateModule()` | 471 |  |
| `override void Execute(FlowVFXSimulationContext ctx)` | 477 |  |

#### `YamaEngine.Particles.FlowVFXRenderType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:514`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 渲染体类型。 / /summary>

#### `YamaEngine.Particles.FlowVFXRenderModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:526`
- 继承/泛型尾缀：`: FlowVFXModule`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 渲染模块。控制粒子如何渲染到屏幕。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override FlowVFXModuleStage Stage` | 528 |  |
| `FlowVFXRenderType RenderType = FlowVFXRenderType.Sprite` | 530 |  |
| `string MaterialName = "DefaultFlowVFXSprite"` | 531 |  |
| `Vector4 TintColor = new(1, 1, 1, 1)` | 532 |  |
| `bool CastsShadows` | 533 |  |
| `bool ReceiveDecals` | 534 |  |
| `float SoftParticleFadeDistance = 0.5f` | 535 |  |
| `int SortPriority` | 536 |  |
| `float BeamWidth = 0.1f` | 539 | summary>Beam 参数（RenderType=Beam 时有效）。</summary> |
| `int BeamSegments = 8` | 540 |  |
| `float BeamNoiseStrength` | 541 |  |
| `float BeamNoiseFrequency = 5f` | 542 |  |
| `float RibbonWidth = 0.1f` | 545 | summary>Ribbon 参数。</summary> |
| `int RibbonVerticesPerSegment = 2` | 546 |  |
| `float LightRadius = 1f` | 549 | summary>Light 参数（RenderType=Light 时有效）。</summary> |
| `Vector3 LightColor = Vector3.One` | 550 |  |
| `float LightIntensity = 1f` | 551 |  |
| `FlowVFXRenderModule()` | 553 |  |
| `override void Execute(FlowVFXSimulationContext ctx)` | 559 |  |

#### `YamaEngine.Particles.FlowVFXEventType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:575`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 事件类型。 / /summary>

#### `YamaEngine.Particles.FlowVFXEventModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:585`
- 继承/泛型尾缀：`: FlowVFXModule`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 事件模块。在粒子碰撞/死亡/生成时触发动作。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override FlowVFXModuleStage Stage` | 587 |  |
| `FlowVFXEventType EventType = FlowVFXEventType.Collision` | 589 |  |
| `float Bounce = 0.5f` | 591 | summary>碰撞弹性系数。</summary> |
| `float Friction = 0.1f` | 593 | summary>碰撞摩擦力。</summary> |
| `float KillSpeedThreshold = 0.05f` | 595 | summary>速度低于此阈值时杀死粒子。</summary> |
| `string SpawnSubEmitterName = ""` | 597 | summary>生成事件触发子发射器名称。</summary> |
| `int SubSpawnCount = 5` | 599 | summary>每次事件生成子粒子数。</summary> |
| `FlowVFXEventModule()` | 601 |  |
| `override void Execute(FlowVFXSimulationContext ctx)` | 607 |  |

#### `YamaEngine.Particles.FlowVFXForceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:620`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 力场类型。 / /summary>

#### `YamaEngine.Particles.FlowVFXForceField`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:634`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 单个力场描述。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FlowVFXForceType Type` | 636 |  |
| `Vector3 Direction` | 637 |  |
| `float Strength` | 638 |  |
| `float Frequency` | 639 |  |
| `float Radius` | 640 |  |
| `float Falloff` | 641 |  |
| `Vector3 Center` | 642 |  |

#### `YamaEngine.Particles.FlowVFXForceModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:648`
- 继承/泛型尾缀：`: FlowVFXModule`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 力模块。累加各种力场到粒子加速度。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override FlowVFXModuleStage Stage` | 650 |  |
| `readonly List<FlowVFXForceField> Forces = new()` | 652 |  |
| `FlowVFXForceModule()` | 654 |  |
| `FlowVFXForceField AddForce(FlowVFXForceType type, float strength, Vector3? direction = null, Vector3? center = null)` | 669 | summary>添加力场。</summary> |
| `override void Execute(FlowVFXSimulationContext ctx)` | 684 |  |

#### `YamaEngine.Particles.FlowVFXSimulationContext`

- 类别：`public ref struct`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:767`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX 模拟上下文。在模块执行期间传递粒子数据引用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DeltaTime` | 769 |  |
| `float ElapsedTime` | 770 |  |
| `float Random` | 771 |  |
| `Vector3 EmitterPosition` | 772 |  |
| `Vector3 CameraPosition` | 773 |  |
| `int ParticleCount` | 774 |  |
| `Span<Vector3> Positions` | 777 |  |
| `Span<Vector3> Velocities` | 778 |  |
| `Span<Vector4> Colors` | 779 |  |
| `Span<Vector2> Sizes` | 780 |  |
| `Span<float> Ages` | 781 |  |
| `Span<float> Lifetimes` | 782 |  |
| `Span<float> Rotations` | 783 |  |
| `Span<float> Masses` | 784 |  |
| `Span<float> Seeds` | 785 |  |
| `Span<uint> Flags` | 786 |  |
| `float GetNormalizedAge(int i)` | 789 | summary>获取归一化年龄 [0,1]。</summary> |
| `bool IsAlive(int i)` | 796 | summary>粒子是否存活。</summary> |
| `float GetSeed(int i)` | 799 | summary>获取随机种子。</summary> |
| `Vector3 GetPosition(int i)` | 802 | summary>数据访问器。</summary> |
| `Vector3 GetVelocity(int i)` | 803 |  |
| `Vector4 GetColor(int i)` | 804 |  |
| `Vector2 GetSize(int i)` | 805 |  |
| `float GetRotation(int i)` | 806 |  |
| `void SetPosition(int i, Vector3 v)` | 809 | summary>数据修改器。</summary> |
| `void SetVelocity(int i, Vector3 v)` | 810 |  |
| `void AddVelocity(int i, Vector3 dv)` | 811 |  |
| `void SetColor(int i, Vector4 c)` | 812 |  |
| `void SetSize(int i, Vector2 s)` | 813 |  |
| `void SetRotation(int i, float r)` | 814 |  |

#### `YamaEngine.Particles.FlowVFXEmitter`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:824`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX 发射器。封装完整的粒子发射与模拟配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Emitter"` | 826 |  |
| `Guid Id = Guid.NewGuid()` | 827 |  |
| `bool Enabled = true` | 828 |  |
| `FlowVFXEmissionMode EmissionMode = FlowVFXEmissionMode.Continuous` | 831 |  |
| `GPUEmissionShape Shape = GPUEmissionShape.Cone` | 832 |  |
| `float ShapeRadius = 1f` | 833 |  |
| `float ShapeAngle = 25f` | 834 |  |
| `Vector3 BoxExtents = Vector3.One` | 835 |  |
| `readonly List<FlowVFXModule> Modules = new()` | 838 |  |
| `readonly Dictionary<string, FlowVFXParameter> Parameters = new()` | 839 |  |
| `readonly Dictionary<string, FlowVFXDataInterface> DataInterfaces = new()` | 842 |  |
| `int MaxParticles = 10000` | 845 |  |
| `bool Loops = true` | 846 |  |
| `float Duration = 5f` | 847 |  |
| `T AddModule<T>(T module) where T : FlowVFXModule` | 850 | summary>添加模块。</summary> |
| `T GetOrCreateModule<T>() where T : FlowVFXModule, new()` | 858 | summary>获取或创建指定类型的模块。</summary> |
| `void SetParameter(string name, float value)` | 868 | summary>设置参数。</summary> |
| `float GetParameter(string name, float defaultValue = 0f)` | 877 | summary>获取参数。</summary> |
| `void SetDataInterface(string name, FlowVFXDataInterface di)` | 883 | summary>绑定数据接口。</summary> |
| `List<FlowVFXModule> GetModulesByStage(FlowVFXModuleStage stage)` | 889 | summary>获取指定阶段的模块列表。</summary> |

#### `YamaEngine.Particles.FlowVFXSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:905`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX 系统。由多个发射器组成，支持发射器间依赖关系。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "FlowVFXSystem"` | 907 |  |
| `Guid Id = Guid.NewGuid()` | 908 |  |
| `bool Enabled = true` | 909 |  |
| `readonly List<FlowVFXEmitter> Emitters = new()` | 912 | summary>发射器列表。</summary> |
| `readonly Dictionary<string, string> Dependencies = new()` | 915 | summary>发射器依赖关系：key 依赖 value（value 先于 key 模拟）。</summary> |
| `readonly Dictionary<string, FlowVFXParameter> SystemParameters = new()` | 918 | summary>系统级参数（所有发射器共享）。</summary> |
| `FlowVFXEmitter AddEmitter(FlowVFXEmitter emitter)` | 921 | summary>添加发射器。</summary> |
| `void AddDependency(string emitterName, string dependsOn)` | 928 | summary>添加发射器依赖。</summary> |
| `List<FlowVFXEmitter> GetSortedEmitters()` | 934 | summary>拓扑排序发射器（处理依赖关系）。</summary> |

#### `YamaEngine.Particles.FlowVFXSimMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:971`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 模拟模式。 / /summary>

#### `YamaEngine.Particles.FlowVFXGPUSimDispatch`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:982`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / GPU Compute 模拟调度描述。描述如何将 FlowVFX 发射器的模拟调度到 GPU。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ThreadGroupSize` | 985 | summary>线程组大小。</summary> |
| `int GroupCountX` | 987 | summary>线程组 X 维度。</summary> |
| `int GroupCountY` | 989 | summary>线程组 Y 维度。</summary> |
| `int GroupCountZ` | 991 | summary>线程组 Z 维度。</summary> |
| `RHIPipelineState? SimPSO` | 993 | summary>计算管线状态。</summary> |
| `RHIPipelineState? EmitPSO` | 995 | summary>发射计算管线状态。</summary> |
| `RHIPipelineState? ReclaimPSO` | 997 | summary>回收计算管线状态。</summary> |
| `RHIRootSignature? RootSignature` | 999 | summary>根签名。</summary> |
| `int TotalThreads` | 1002 | summary>计算总线程数。</summary> |

#### `YamaEngine.Particles.FlowVFXInstance`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:1009`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX 运行时实例。管理单个 FlowVFXSystem 的运行时状态， / 支持 CPU 模拟和 GPU Compute 模拟两种模式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1015 | summary>系统名称。</summary> |
| `bool IsPlaying` | 1017 | summary>是否正在播放。</summary> |
| `bool Looping` | 1019 | summary>是否循环。</summary> |
| `FlowVFXSimMode SimMode` | 1021 | summary>模拟模式。</summary> |
| `Vector3 Position` | 1023 | summary>世界位置。</summary> |
| `Quaternion Rotation = Quaternion.Identity` | 1025 | summary>世界旋转。</summary> |
| `FlowVFXGPUSimDispatch GPUDispatch` | 1027 | summary>模拟模式为 GPU 时的调度描述。</summary> |
| `FlowVFXInstance(FlowVFXSystem system)` | 1029 |  |
| `void Play()` | 1037 | summary>开始播放。</summary> |
| `void Stop()` | 1045 | summary>停止播放。</summary> |
| `void Pause()` | 1053 | summary>暂停。</summary> |
| `void Resume()` | 1056 | summary>恢复。</summary> |
| `void Tick(float dt, Vector3 cameraPos)` | 1059 | summary>CPU 模拟一帧。</summary> |
| `EmitterInstanceState? GetEmitterState(string emitterName)` | 1252 | summary>获取发射器状态（供渲染使用）。</summary> |
| `IReadOnlyList<EmitterInstanceState> EmitterStates` | 1258 | summary>获取全部发射器状态。</summary> |
| `int TotalAlive` | 1261 | summary>总存活粒子数。</summary> |
| `void Dispose()` | 1271 |  |

#### `YamaEngine.Particles.EmitterInstanceState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXParticleSystem.cs:1285`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 发射器实例状态。持有单个发射器的运行时粒子数据（SOA 布局）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly FlowVFXEmitter Emitter` | 1287 |  |
| `ParticleSOA Data` | 1288 |  |
| `float ElapsedTime` | 1289 |  |
| `float TimeAccumulator` | 1290 |  |
| `float BurstTimer` | 1291 |  |
| `bool IsFinished` | 1292 |  |
| `readonly ParticleEventQueue EventQueue = new()` | 1293 |  |
| `EmitterInstanceState(FlowVFXEmitter emitter)` | 1295 |  |
| `int AllocateSlot()` | 1302 | summary>分配一个空槽位，返回索引；无空位返回 -1。</summary> |
| `void Reset()` | 1310 | summary>重置状态。</summary> |
| `void Clear()` | 1320 | summary>清空。</summary> |
| `void Dispose()` | 1322 |  |

### 源文件 `YamaEngine/Particles/FlowVFXScript.cs`

该文件 967 行；下列 36 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.Numerics`, `System.Runtime.InteropServices`, `System.Text`, `YamaEngine.RHI`

#### `YamaEngine.Particles.ScriptPinType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 脚本引脚数据类型。对应 HLSL 中的标量/向量类型。 / /summary>

#### `YamaEngine.Particles.ScriptPinTypeUtils`

- 类别：`public static class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 将引脚类型转换为 HLSL 类型字符串。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string ToHLSL(this ScriptPinType t)` | 44 |  |
| `static bool IsCompatible(ScriptPinType from, ScriptPinType to)` | 55 | summary>两引脚类型是否可隐式转换（窄化允许）。</summary> |

#### `YamaEngine.Particles.ScriptPin`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:68`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 脚本引脚。一个节点拥有若干输入/输出引脚，引脚之间通过连接传递数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 70 |  |
| `ScriptPinType Type` | 71 |  |
| `bool IsInput` | 72 |  |
| `ScriptNode? Owner` | 73 |  |
| `ScriptPin? ConnectedFrom` | 75 | summary>输入引脚连接的源输出引脚（单输入单连接）。</summary> |
| `readonly List<ScriptPin> ConnectedTo = new()` | 77 | summary>输出引脚连接的目标输入引脚列表（一对多）。</summary> |
| `ScriptPin(string name, ScriptPinType type, bool isInput, ScriptNode owner)` | 79 |  |

#### `YamaEngine.Particles.ScriptNodeCategory`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:92`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 脚本节点类别。用于编辑器分类与编译器调度。 / /summary>

#### `YamaEngine.Particles.ScriptNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:109`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 脚本节点抽象基类。每个节点声明输入/输出引脚，并提供 HLSL 表达式生成方法。 / 编译器对每个输出引脚调用 <see cref="EmitExpression"/> 生成对应的 HLSL 代码。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Id` | 111 |  |
| `string Name` | 112 |  |
| `ScriptNodeCategory Category` | 113 |  |
| `readonly List<ScriptPin> Inputs = new()` | 114 |  |
| `readonly List<ScriptPin> Outputs = new()` | 115 |  |
| `ScriptNode(uint id, string name, ScriptNodeCategory cat)` | 117 |  |
| `ScriptPin AddInput(string n, ScriptPinType t)` | 122 |  |
| `ScriptPin AddOutput(string n, ScriptPinType t)` | 124 |  |
| `abstract string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 140 | summary> |
| `virtual bool HasSideEffect` | 143 | summary>节点是否有副作用（写入粒子属性/施加力）。副作用节点作为编译入口。</summary> |

#### `YamaEngine.Particles.OnUpdateNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:154`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>更新事件入口。每帧对每个存活粒子触发。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OnUpdateNode(uint id) : base(id, "OnUpdate", ScriptNodeCategory.Event)` | 156 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 160 |  |

#### `YamaEngine.Particles.OnSpawnNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:164`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>生成事件入口。粒子生成时触发。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OnSpawnNode(uint id) : base(id, "OnSpawn", ScriptNodeCategory.Event)` | 166 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 170 |  |

#### `YamaEngine.Particles.OnCollideNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:174`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>碰撞事件入口。粒子发生碰撞时触发。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `OnCollideNode(uint id) : base(id, "OnCollide", ScriptNodeCategory.Event)` | 176 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 182 |  |

#### `YamaEngine.Particles.GetPositionNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:193`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>读取粒子位置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GetPositionNode(uint id) : base(id, "GetPosition", ScriptNodeCategory.Input)` | 195 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 197 |  |

#### `YamaEngine.Particles.GetVelocityNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:201`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>读取粒子速度。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GetVelocityNode(uint id) : base(id, "GetVelocity", ScriptNodeCategory.Input)` | 203 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 205 |  |

#### `YamaEngine.Particles.GetAgeNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:209`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>读取粒子归一化年龄 [0,1]。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GetAgeNode(uint id) : base(id, "GetNormalizedAge", ScriptNodeCategory.Input)` | 211 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 213 |  |

#### `YamaEngine.Particles.GetColorNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:218`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>读取粒子颜色。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GetColorNode(uint id) : base(id, "GetColor", ScriptNodeCategory.Input)` | 220 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 222 |  |

#### `YamaEngine.Particles.GetRandomNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:226`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>读取粒子随机种子。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GetRandomNode(uint id) : base(id, "GetRandomSeed", ScriptNodeCategory.Input)` | 228 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 230 |  |

#### `YamaEngine.Particles.SetPositionNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:236`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>写入粒子位置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SetPositionNode(uint id) : base(id, "SetPosition", ScriptNodeCategory.Output)` | 238 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 243 |  |
| `override bool HasSideEffect` | 248 |  |

#### `YamaEngine.Particles.SetVelocityNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:252`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>写入粒子速度。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SetVelocityNode(uint id) : base(id, "SetVelocity", ScriptNodeCategory.Output)` | 254 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 259 |  |
| `override bool HasSideEffect` | 264 |  |

#### `YamaEngine.Particles.SetColorNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:268`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>写入粒子颜色。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SetColorNode(uint id) : base(id, "SetColor", ScriptNodeCategory.Output)` | 270 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 275 |  |
| `override bool HasSideEffect` | 280 |  |

#### `YamaEngine.Particles.MathBinaryNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:286`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>二元数学运算（Add/Sub/Multiply/Divide）。</summary>

#### `YamaEngine.Particles.Op`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:288`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Op Operation = Op.Add` | 289 |  |
| `MathBinaryNode(uint id, Op op) : base(id, $"Math` | 291 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 299 |  |

#### `YamaEngine.Particles.LerpNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:315`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>线性插值节点 Lerp(A, B, Alpha)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LerpNode(uint id) : base(id, "Lerp", ScriptNodeCategory.Math)` | 317 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 324 |  |

#### `YamaEngine.Particles.MathUnaryNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:334`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>标量数学节点（Sine/Cosine/Abs/Saturate/Length/Normalize）。</summary>

#### `YamaEngine.Particles.Op`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:336`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Op Operation` | 337 |  |
| `MathUnaryNode(uint id, Op op) : base(id, $"Math` | 339 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 346 |  |

#### `YamaEngine.Particles.FloatConstantNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:365`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>浮点常量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Value = 1f` | 367 |  |
| `FloatConstantNode(uint id, float v = 1f) : base(id, "FloatConst", ScriptNodeCategory.Constant)` | 368 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 373 |  |

#### `YamaEngine.Particles.Vector3ConstantNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:378`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>Vector3 常量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Value = Vector3.One` | 380 |  |
| `Vector3ConstantNode(uint id) : base(id, "Vector3Const", ScriptNodeCategory.Constant)` | 381 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 383 |  |

#### `YamaEngine.Particles.Vector4ConstantNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:391`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>Vector4 常量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 Value = new(1, 1, 1, 1)` | 393 |  |
| `Vector4ConstantNode(uint id) : base(id, "Vector4Const", ScriptNodeCategory.Constant)` | 394 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 396 |  |

#### `YamaEngine.Particles.ParameterNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:409`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 参数节点。其值在运行时从常量缓冲读取，可在编辑器中实时调整。 / 编译器为每个参数分配一个常量缓冲槽位。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ParameterName` | 411 |  |
| `ScriptPinType ParameterType` | 412 |  |
| `Vector4 DefaultValue = Vector4.One` | 413 |  |
| `ParameterNode(uint id, string paramName, ScriptPinType type)` | 415 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 423 |  |

#### `YamaEngine.Particles.CurveSampleNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:444`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>曲线采样节点。采样烘焙在缓冲中的参数曲线。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CurveIndex` | 446 |  |
| `CurveSampleNode(uint id, int curveIdx = 0) : base(id, "CurveSample", ScriptNodeCategory.Sampling)` | 447 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 453 |  |

#### `YamaEngine.Particles.RandomRangeNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:461`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>随机范围节点。在 [Min, Max] 之间取基于种子的随机值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RandomRangeNode(uint id) : base(id, "RandomRange", ScriptNodeCategory.Utility)` | 463 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 470 |  |

#### `YamaEngine.Particles.ApplyForceNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:482`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>施加力节点。将力累加到粒子加速度。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ApplyForceNode(uint id) : base(id, "ApplyForce", ScriptNodeCategory.Force)` | 484 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 489 |  |
| `override bool HasSideEffect` | 494 |  |

#### `YamaEngine.Particles.ApplyGravityNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:498`
- 继承/泛型尾缀：`: ScriptNode`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>施加重力节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ApplyGravityNode(uint id) : base(id, "ApplyGravity", ScriptNodeCategory.Force)` | 500 |  |
| `override string EmitExpression(ScriptPin outputPin, ScriptCompileContext ctx)` | 505 |  |
| `override bool HasSideEffect` | 510 |  |

#### `YamaEngine.Particles.ScriptParameter`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:521`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 523 |  |
| `ScriptPinType Type` | 524 |  |
| `Vector4 DefaultValue` | 525 |  |
| `int BufferSlot;   // 在 gParameters[] 数组中的索引` | 526 |  |
| `int ByteOffset;   // 在常量缓冲中的字节偏移` | 527 |  |

#### `YamaEngine.Particles.ScriptCompileContext`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:533`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 编译上下文。在编译过程中缓存已生成的表达式与参数布局。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<ScriptParameter> Parameters = new()` | 538 | summary>已注册参数列表。</summary> |
| `int RegisterParameter(string name, ScriptPinType type, Vector4 def)` | 542 | summary>注册一个参数，返回其在常量缓冲数组中的槽位。</summary> |
| `void SetExpression(ScriptPin pin, string expr)` | 559 | summary>缓存输出引脚表达式。</summary> |
| `string GetExpression(ScriptPin pin)` | 562 | summary>获取输出引脚的已缓存表达式。</summary> |
| `string GetInputExpression(ScriptPin input)` | 568 | summary> |

#### `YamaEngine.Particles.ScriptParameterBinding`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:587`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 运行时参数绑定。将脚本参数与 CPU 端值绑定，并上传到 GPU 常量缓冲。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4[] Values` | 593 | summary>参数值存储（每个参数一个 Vector4）。</summary> |
| `string ExternalName = ""` | 596 | summary>外部参数名（BindExternal 绑定目标）。</summary> |
| `string ScriptParamName = ""` | 598 | summary>脚本参数名（绑定目标）。</summary> |
| `int ScriptParamIndex = -1` | 600 | summary>脚本参数索引（-1 表示未找到）。</summary> |
| `float Scale = 1f` | 602 | summary>外部值缩放。</summary> |
| `float Offset = 0f` | 604 | summary>外部值偏移。</summary> |
| `ScriptParameterBinding(RHIDevice? device = null, List<ScriptParameter>? parameters = null)` | 606 |  |
| `bool Set(string name, Vector4 value)` | 628 | summary>按名称设置参数值。</summary> |
| `bool Set(string name, float x)` | 635 |  |
| `bool Set(string name, Vector3 v)` | 636 |  |
| `void Upload()` | 639 | summary>上传参数到 GPU 常量缓冲。</summary> |
| `ulong GetGpuVirtualAddress()` | 645 |  |
| `void Resolve(IReadOnlyDictionary<string, float> externalScalars, ScriptParameterReal target)` | 648 | summary>从外部参数解析外部值并写入目标脚本参数（Scale/Offset 变换）。</summary> |
| `void Dispose()` | 663 |  |

#### `YamaEngine.Particles.ParticleScriptGraph`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:673`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 粒子脚本图。由节点与引脚连接构成的有向无环图(DAG)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "ParticleScript"` | 675 |  |
| `readonly List<ScriptNode> Nodes = new()` | 676 |  |
| `T AddNode<T>(T node) where T : ScriptNode` | 680 | summary>添加节点并自动分配 Id。</summary> |
| `void Connect(ScriptPin fromOutput, ScriptPin toInput)` | 688 | summary>连接输出引脚到输入引脚。</summary> |
| `List<ScriptNode> GetSinkNodes()` | 701 | summary>获取所有副作用节点（编译入口）。</summary> |

#### `YamaEngine.Particles.ParticleScriptCompiler`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:714`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 脚本编译器。将粒子脚本图编译为 HLSL 计算着色器，并创建 RHI 计算管线。 / 编译采用反向拓扑序：从副作用（输出/力）节点出发，递归求值每个输入引脚的依赖表达式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScriptCompileContext Context` | 717 |  |
| `ParticleScriptCompiler(RHIDevice device)` | 719 |  |
| `CompiledParticleScript Compile(ParticleScriptGraph graph)` | 724 | summary> |

#### `YamaEngine.Particles.CompiledParticleScript`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:850`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 编译后的粒子脚本。持有着色器管线与参数绑定，可在 GPU 上调度执行。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 852 |  |
| `RHIPipelineState? PipelineState` | 854 | summary>计算管线状态对象。</summary> |
| `ScriptParameterBinding? ParameterBinding` | 856 | summary>运行时参数绑定。</summary> |
| `string GeneratedHLSL = ""` | 858 | summary>生成的 HLSL 源码（调试用）。</summary> |
| `int ParameterCount` | 860 | summary>参数数量。</summary> |
| `int ThreadGroupSize = 64` | 862 | summary>每帧粒子组数（由粒子总数计算）。</summary> |
| `void Dispatch(RHICommandList cmd, RHIRootSignature rootSig, int aliveCount)` | 870 | summary> |
| `void SetParameter(string name, Vector4 value)` | 890 | summary>设置参数值（便捷方法）。</summary> |
| `void SetParameter(string name, float x)` | 891 |  |
| `void SetParameter(string name, Vector3 v)` | 892 |  |
| `void Dispose()` | 894 |  |

#### `YamaEngine.Particles.ScriptGraphBuilder`

- 类别：`public static class`
- 声明位置：`YamaEngine/Particles/FlowVFXScript.cs:908`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 脚本图构建器。提供链式 API 快速搭建常见粒子行为脚本。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ParticleScriptGraph BuildFireScript()` | 913 | summary> |
| `static ParticleScriptGraph BuildGravityScript()` | 955 | summary>构建一个简单重力下落 + 死亡时爆裂子粒子的脚本。</summary> |

### 源文件 `YamaEngine/Particles/FlowVFXScriptReal.cs`

该文件 615 行；下列 7 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Particles.ScriptOpCode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXScriptReal.cs:28`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>虚拟机操作码。</summary>

#### `YamaEngine.Particles.ScriptInstruction`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXScriptReal.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>单条字节码指令。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScriptOpCode Op` | 65 |  |
| `short A;  // 目标寄存器 / 参数索引` | 66 |  |
| `short B;  // 源寄存器 / 常量池索引 / DI 槽位` | 67 |  |
| `short C;  // 源寄存器 / 额外操作数` | 68 |  |
| `short Extra` | 69 |  |
| `ScriptInstruction(ScriptOpCode op, short a = 0, short b = 0, short c = 0, short extra = 0)` | 71 |  |
| `override string ToString()` | 74 |  |

#### `YamaEngine.Particles.ScriptParamType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXScriptReal.cs:82`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>脚本参数类型。</summary>

#### `YamaEngine.Particles.ScriptParameterReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXScriptReal.cs:85`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>脚本参数（外部可绑定）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 87 |  |
| `ScriptParamType Type` | 88 |  |
| `float FloatValue` | 89 |  |
| `Vector3 Vec3Value` | 90 |  |
| `Vector4 Vec4Value` | 91 |  |
| `int IntValue` | 92 |  |
| `bool BoolValue` | 93 |  |
| `ScriptParameterReal(string name, ScriptParamType type)` | 95 |  |

#### `YamaEngine.Particles.FlowVFXScriptReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXScriptReal.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 真实 FlowVFX 脚本。包含模块列表、参数绑定与编译后的字节码。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Script"` | 111 | summary>脚本名称。</summary> |
| `List<FlowVFXModuleReal> Modules = new()` | 114 | summary>模块列表（按执行顺序）。</summary> |
| `List<ScriptParameterReal> Parameters = new()` | 117 | summary>脚本参数。</summary> |
| `List<ScriptParameterBinding> Bindings = new()` | 120 | summary>参数绑定。</summary> |
| `List<float> ConstPoolF = new()` | 123 | summary>常量池（编译期常量）。</summary> |
| `List<Vector3> ConstPoolV3 = new()` | 124 |  |
| `List<Vector4> ConstPoolV4 = new()` | 125 |  |
| `List<FlowVFXDataInterfaceReal> DataInterfaces = new()` | 128 | summary>数据接口槽位（曲线/渐变/噪声/向量场）。</summary> |
| `List<ScriptInstruction> Bytecode = new()` | 131 | summary>编译产物字节码。</summary> |
| `bool Compiled` | 134 | summary>是否已编译。</summary> |
| `int RegisterCount` | 137 | summary>寄存器数量。</summary> |
| `int AddParameter(string name, ScriptParamType type)` | 140 | summary>添加参数并返回索引。</summary> |
| `int AddDataInterface(FlowVFXDataInterfaceReal di)` | 147 | summary>添加数据接口并返回槽位。</summary> |
| `int AddConst(float value)` | 154 | summary>添加常量并返回索引。</summary> |
| `int AddConst(Vector3 value)` | 155 |  |
| `int AddConst(Vector4 value)` | 156 |  |
| `void BindExternal(string externalName, string scriptParamName, float scale = 1f, float offset = 0f)` | 159 | summary>绑定外部参数到脚本参数。</summary> |
| `void RefreshParameters(IReadOnlyDictionary<string, float> externalScalars)` | 173 | summary>从外部参数刷新脚本参数。</summary> |
| `bool Compile(out string error)` | 184 | summary>编译脚本（委托给编译器）。</summary> |

#### `YamaEngine.Particles.FlowVFXScriptVM`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXScriptReal.cs:199`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 脚本虚拟机。执行真实 Fetch→Decode→Execute→写回 循环。 / 寄存器文件 R0..R31，每寄存器可存 float 或 Vector3/Vector4（统一用 Vector4 存储）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int MaxRegisters = 32` | 202 | summary>寄存器数量上限。</summary> |
| `readonly Vector4[] Registers = new Vector4[MaxRegisters]` | 205 | summary>寄存器文件（统一 Vector4）。</summary> |
| `readonly Stack<Vector4> ParamStack = new()` | 208 | summary>参数栈（用于跨调用传参）。</summary> |
| `int PC` | 211 | summary>PC（程序计数器）。</summary> |
| `FlowVFXScriptReal? Script` | 214 | summary>当前执行的脚本。</summary> |
| `FlowVFXParticleDataReal? Particles` | 217 | summary>关联的粒子数据（CallModule 时传入）。</summary> |
| `float Dt` | 220 | summary>当前帧 dt。</summary> |
| `int MaxInstructions = 100000` | 223 | summary>最大指令数（防止死循环）。</summary> |
| `bool Execute(FlowVFXScriptReal script, FlowVFXParticleDataReal particles, int startIndex, int count, float dt)` | 226 | summary>执行脚本。返回是否正常结束。</summary> |

#### `YamaEngine.Particles.FlowVFXScriptCompiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXScriptReal.cs:458`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 脚本编译器。将模块列表编译为字节码，执行寄存器分配、常量折叠与死代码消除。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Compile(FlowVFXScriptReal script, out string error)` | 465 | summary>编译脚本。</summary> |
| `int AllocRegister()` | 501 | summary>分配一个寄存器。</summary> |
| `int AllocVariable(string name)` | 509 | summary>分配变量到寄存器。</summary> |
| `static void ConstantFoldingPass(List<ScriptInstruction> code)` | 524 | summary> |
| `static void DeadCodeEliminationPass(List<ScriptInstruction> code)` | 590 | summary> |
| `static string Disassemble(FlowVFXScriptReal script)` | 606 | summary>反汇编字节码为可读字符串（调试用）。</summary> |

### 源文件 `YamaEngine/Particles/FlowVFXSimulationReal.cs`

该文件 526 行；下列 4 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Particles.FrameBudgetManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXSimulationReal.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 帧预算管理器。控制每帧粒子系统允许的最大开销： / - 最大活跃粒子数

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxActiveParticles = 10000` | 37 | summary>最大活跃粒子数（超出时停止发射）。</summary> |
| `int MaxSpawnPerFrame = 500` | 40 | summary>每帧最大发射数。</summary> |
| `float TimeBudgetMs` | 43 | summary>时间预算（毫秒，0=不限）。</summary> |
| `int SpawnedThisFrame` | 46 | summary>当前帧已发射粒子数。</summary> |
| `bool IsOverParticleBudget` | 52 | summary>是否已超出粒子数预算。</summary> |
| `bool IsOverTimeBudget` | 55 | summary>是否已超出时间预算。</summary> |
| `void BeginFrame()` | 58 | summary>开始帧预算计时。</summary> |
| `int TrySpawn(int requested, int currentActive)` | 68 | summary>记录发射 N 个粒子，检查预算。</summary> |
| `void CheckTimeBudget()` | 80 | summary>检查时间预算。</summary> |
| `bool HasBudget` | 88 | summary>是否还有剩余预算。</summary> |
| `void Reset()` | 91 | summary>重置。</summary> |

#### `YamaEngine.Particles.SpawnAccumulator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXSimulationReal.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 发射累积器。管理三种发射模式： / 1. SpawnRate（持续发射）：accumulatedFraction += rate * dt; count = floor(fraction)

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SpawnRate = 10f` | 113 | summary>持续发射速率（粒子/秒）。</summary> |
| `List<SpawnBurstEntry> Bursts = new()` | 119 | summary>脉冲发射列表。</summary> |
| `float SpawnDistanceInterval = 1f; // 每移动 N 单位发射` | 122 | summary>距离发射参数。</summary> |
| `float DistanceTraveled; // 已移动距离` | 123 |  |
| `Vector3 LastPosition` | 126 | summary>上次位置（用于距离计算）。</summary> |
| `bool EnableRate = true` | 129 | summary>是否启用持续发射。</summary> |
| `bool EnableBursts = true` | 132 | summary>是否启用脉冲发射。</summary> |
| `bool EnableDistanceSpawn` | 135 | summary>是否启用距离发射。</summary> |
| `long TotalSpawned` | 138 | summary>累计已发射粒子数。</summary> |
| `int Tick(float dt, Vector3 emitterPosition, float simulationTime)` | 147 | summary> |
| `void AddBurst(float time, int count, bool loop = false, int loopCount = 0, float loopInterval = 1f)` | 210 | summary>添加脉冲发射。</summary> |
| `void Reset()` | 223 | summary>重置。</summary> |

#### `YamaEngine.Particles.SpawnBurstEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXSimulationReal.cs:237`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>脉冲发射条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 240 | summary>触发时间（秒）。</summary> |
| `int Count` | 243 | summary>发射数量。</summary> |
| `bool Loop` | 246 | summary>是否循环。</summary> |
| `int LoopCount` | 249 | summary>循环次数（0=无限）。</summary> |
| `float LoopInterval = 1f` | 252 | summary>循环间隔。</summary> |
| `bool HasTriggered` | 255 | summary>是否已触发。</summary> |
| `int TriggeredCount` | 258 | summary>已触发次数。</summary> |

#### `YamaEngine.Particles.FlowVFXSimulationReal`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXSimulationReal.cs:281`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 真实粒子模拟器（公共入口）。封装发射逻辑、帧预算管理、 / 粒子池管理、排序和统计。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FrameBudgetManager Budget` | 287 | summary>帧预算管理器。</summary> |
| `SpawnAccumulator Spawner` | 290 | summary>发射累积器。</summary> |
| `Vector3 EmitterPosition = Vector3.Zero` | 293 | summary>发射器位置（世界空间）。</summary> |
| `Quaternion EmitterRotation = Quaternion.Identity` | 296 | summary>发射器旋转（四元数）。</summary> |
| `FlowVFXParticleDataReal Data` | 299 | summary>粒子数据（只读访问）。</summary> |
| `ParticleEventQueue Events` | 302 | summary>事件队列。</summary> |
| `int ActiveParticleCount` | 305 | summary>当前活跃粒子数。</summary> |
| `int MaxParticles` | 308 | summary>最大粒子容量。</summary> |
| `float SimulationTime` | 311 | summary>累计模拟时间。</summary> |
| `long TotalSpawned` | 314 | summary>已发射粒子总数。</summary> |
| `bool IsRunning = true` | 317 | summary>是否正在运行。</summary> |
| `bool IsPaused` | 320 | summary>是否暂停（暂停时不更新物理）。</summary> |
| `RealParticleSortMode SortMode` | 323 | summary>排序模式。</summary> |
| `Vector3 CameraPosition` | 330 | summary>渲染排序用相机位置。</summary> |
| `FlowVFXSimulationReal(int maxParticles)` | 337 | summary>创建模拟器。</summary> |
| `void Reset()` | 343 | summary>重置模拟器。</summary> |
| `void Simulate(float dt)` | 354 | summary> |
| `void AddSpawnModule(FlowVFXModuleReal module)` | 508 | summary>添加 spawn 模块。</summary> |
| `void AddUpdateModule(FlowVFXModuleReal module)` | 511 | summary>添加 update 模块。</summary> |
| `void AddRenderModule(FlowVFXModuleReal module)` | 514 | summary>添加 render 模块。</summary> |
| `string GetStats()` | 517 | summary>获取统计信息。</summary> |

### 源文件 `YamaEngine/Particles/FlowVFXSystem.cs`

该文件 2019 行；下列 17 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`

#### `YamaEngine.Particles.FlowVFXEmitterMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX 发射器运行模式。决定发射器如何在整个生命周期内生成粒子。 / 与已有的 <see cref="FlowVFXEmissionMode"/>（描述发射形状语义）不同，

#### `YamaEngine.Particles.FlowVFXParameterBinding`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 59 | summary>参数名。</summary> |
| `FlowVFXParameterType Type` | 61 | summary>参数类型。</summary> |
| `int HierarchyLevel` | 63 | summary>绑定层级：0=系统级, 1=发射器级, 2=模块级。</summary> |
| `string? ModuleName` | 65 | summary>所属模块名（模块级参数用）。</summary> |
| `uint ConstantBufferRegister` | 67 | summary>HLSL 常量缓冲寄存器（b0/b1/...）。</summary> |
| `uint ByteOffset` | 69 | summary>在常量缓冲中的字节偏移。</summary> |
| `uint ByteSize` | 71 | summary>数据字节大小。</summary> |
| `bool IsDirty` | 73 | summary>是否已脏（需要重新上传 GPU）。</summary> |

#### `YamaEngine.Particles.FlowVFXParameterStore`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:80`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX 参数存储与绑定系统。提供分层参数管理（系统→发射器→模块）， / 支持 GPU 常量缓冲自动布局、热更新、参数覆盖。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SystemParameterCount` | 98 | summary>系统级参数数量。</summary> |
| `int BindingCount` | 100 | summary>总绑定数。</summary> |
| `bool HasDirtyBindings` | 102 | summary>是否存在脏参数（需重新上传）。</summary> |
| `FlowVFXParameter RegisterSystemParameter(string name, FlowVFXParameterType type)` | 117 | summary>注册系统级参数。</summary> |
| `FlowVFXParameter RegisterEmitterParameter(string emitterName, string name, FlowVFXParameterType type)` | 125 | summary>注册发射器级参数。</summary> |
| `FlowVFXParameter RegisterModuleParameter(string emitterName, string moduleName, string name, FlowVFXParameterType type)` | 138 | summary>注册模块级参数。</summary> |
| `FlowVFXParameter? Resolve(string emitterName, string? moduleName, string name)` | 156 | summary>按层级查找参数（先查模块级，再查发射器级，最后查系统级）。</summary> |
| `FlowVFXParameter? GetSystemParameter(string name)` | 172 | summary>获取系统级参数。</summary> |
| `void SetFloat(string name, float value)` | 178 | summary>设置系统级浮点参数。</summary> |
| `void SetVector3(string name, Vector3 value)` | 192 | summary>设置系统级 Vec3 参数。</summary> |
| `void SetColor(string name, Vector4 value)` | 206 | summary>设置系统级颜色参数。</summary> |
| `void MarkDirty(string name)` | 220 | summary>标记参数为脏。</summary> |
| `void MarkAllDirty()` | 231 | summary>标记所有参数为脏。</summary> |
| `void AddBinding(string name, FlowVFXParameterType type, uint cbRegister, uint byteOffset)` | 246 | summary>添加参数绑定到 GPU 常量缓冲。</summary> |
| `void InitializeGPU(RHIDevice device)` | 286 | summary>初始化 GPU 常量缓冲。</summary> |
| `void UploadDirty(RHICommandList cmd)` | 304 | summary>将脏参数上传到 GPU 常量缓冲。</summary> |
| `RHIBuffer? GetConstantBuffer(uint register)` | 380 | summary>获取指定寄存器的常量缓冲。</summary> |
| `IEnumerable<uint> GetConstantBufferRegisters()` | 386 | summary>获取所有已分配的常量缓冲寄存器。</summary> |
| `void Dispose()` | 388 |  |

#### `YamaEngine.Particles.FlowVFXAttributeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:407`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 粒子属性类型。定义可通过属性接口访问的粒子数据通道。 / 与已有的 <see cref="FlowVFXDataInterface"/>（外部资源数据接口：曲线/噪声/网格/纹理）

#### `YamaEngine.Particles.FlowVFXAttributeInterface`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:439`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 粒子属性数据接口。提供对 SOA 粒子数据的类型化读写访问， / 供模块通过统一接口读写粒子属性，同时支持 CPU/GPU 双路径。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "AttributeInterface"` | 442 | summary>接口名称。</summary> |
| `int Capacity` | 444 | summary>绑定的粒子数据容量。</summary> |
| `bool UseGPU` | 446 | summary>是否使用 GPU 路径。</summary> |
| `void BindCPU(ParticleSOA data)` | 470 | summary>绑定到 CPU SOA 数据。</summary> |
| `void BindGPU(RHIDevice device, ParticleSOA data)` | 488 | summary>绑定到 GPU 缓冲。</summary> |
| `Vector3 GetVector3(FlowVFXAttributeType attr, int index)` | 513 | summary>读取 float3 属性。</summary> |
| `Vector4 GetVector4(FlowVFXAttributeType attr, int index)` | 526 | summary>读取 float4 属性。</summary> |
| `Vector2 GetVector2(FlowVFXAttributeType attr, int index)` | 537 | summary>读取 float2 属性。</summary> |
| `float GetFloat(FlowVFXAttributeType attr, int index)` | 548 | summary>读取 float 属性。</summary> |
| `bool GetBool(FlowVFXAttributeType attr, int index)` | 564 | summary>读取 bool 属性。</summary> |
| `void SetVector3(FlowVFXAttributeType attr, int index, Vector3 value)` | 579 | summary>写入 float3 属性。</summary> |
| `void SetVector4(FlowVFXAttributeType attr, int index, Vector4 value)` | 591 | summary>写入 float4 属性。</summary> |
| `void SetVector2(FlowVFXAttributeType attr, int index, Vector2 value)` | 599 | summary>写入 float2 属性。</summary> |
| `void SetFloat(FlowVFXAttributeType attr, int index, float value)` | 607 | summary>写入 float 属性。</summary> |
| `void AddVector3(FlowVFXAttributeType attr, int index, Vector3 delta)` | 620 | summary>累加 float3 属性（用于速度累加）。</summary> |
| `void SetAlive(int index, bool alive)` | 632 | summary>标记粒子存活/死亡。</summary> |
| `float GetNormalizedAge(int index)` | 644 | summary>获取归一化年龄 [0,1]。</summary> |
| `RHIBuffer? GetGPUBuffer(FlowVFXAttributeType attr)` | 652 | summary>获取 GPU 缓冲（供 Compute Shader 绑定）。</summary> |
| `void SyncToGPU(RHICommandList cmd)` | 658 | summary>同步 CPU 数据到 GPU 缓冲。</summary> |
| `void Dispose()` | 664 |  |

#### `YamaEngine.Particles.FlowVFXEventRecord`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:678`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 增强粒子事件记录。包含完整的碰撞/死亡/生成信息， / 支持子发射器派生和事件链。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ParticleEventType Type` | 681 | summary>事件类型。</summary> |
| `string SourceEmitter` | 683 | summary>事件来源发射器名。</summary> |
| `int ParticleIndex` | 685 | summary>粒子索引。</summary> |
| `Vector3 Position` | 687 | summary>事件发生位置。</summary> |
| `Vector3 Normal` | 689 | summary>碰撞法线（碰撞事件用）。</summary> |
| `Vector3 Velocity` | 691 | summary>粒子速度。</summary> |
| `Vector4 Color` | 693 | summary>粒子颜色（用于子粒子继承）。</summary> |
| `float Speed` | 695 | summary>粒子速度大小。</summary> |
| `float NormalizedAge` | 697 | summary>粒子归一化年龄。</summary> |
| `uint UserData` | 699 | summary>用户自定义数据。</summary> |
| `float Timestamp` | 701 | summary>事件时间戳。</summary> |
| `bool Handled` | 703 | summary>是否已被处理。</summary> |
| `delegate void FlowVFXEventRecordHandler(ref FlowVFXEventRecord evt)` | 708 | summary> |

#### `YamaEngine.Particles.FlowVFXEventDispatcher`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:715`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX 事件分发器。管理粒子事件队列，支持事件优先级、 / 过滤、子发射器触发、事件统计。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PendingCount` | 726 | summary>待处理事件数。</summary> |
| `int TotalDispatched` | 728 | summary>总派发事件数（自创建以来）。</summary> |
| `void Subscribe(ParticleEventType type, FlowVFXEventRecordHandler handler)` | 735 | summary>订阅指定类型的事件。</summary> |
| `void Unsubscribe(ParticleEventType type, FlowVFXEventRecordHandler handler)` | 746 | summary>取消订阅。</summary> |
| `void Enqueue(in FlowVFXEventRecord evt)` | 757 | summary>入队一个事件。</summary> |
| `void EnqueueSpawn(string emitter, int index, Vector3 pos, float timestamp)` | 763 | summary>入队生成事件。</summary> |
| `void EnqueueDeath(string emitter, int index, Vector3 pos, Vector3 vel, Vector4 color, float normalizedAge, float timestamp)` | 776 | summary>入队死亡事件。</summary> |
| `void EnqueueCollision(string emitter, int index, Vector3 pos, Vector3 normal, Vector3 vel, float timestamp)` | 792 | summary>入队碰撞事件。</summary> |
| `void EnqueueDeferred(in FlowVFXEventRecord evt)` | 808 | summary>入队延迟事件（下一帧派发）。</summary> |
| `void Dispatch()` | 818 | summary>派发所有待处理事件给订阅者。</summary> |
| `void Clear()` | 844 | summary>清空所有事件。</summary> |
| `int GetEventCount(ParticleEventType type)` | 851 | summary>获取指定类型的事件统计。</summary> |
| `void ResetStats()` | 857 | summary>重置统计。</summary> |
| `IReadOnlyList<FlowVFXEventRecord> GetPendingEvents()` | 864 | summary>获取本帧所有待处理事件（只读，供子发射器消费）。</summary> |

#### `YamaEngine.Particles.FlowVFXSubEmitterConfig`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:875`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 子发射器配置。描述在特定事件发生时如何派生子粒子。 / 比 <see cref="SubEmitterDesc"/> 提供更完整的继承与深度控制。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "SubEmitter"` | 878 | summary>配置名称。</summary> |
| `SubEmitterTrigger Trigger = SubEmitterTrigger.OnDeath` | 880 | summary>触发时机。</summary> |
| `int SpawnCount = 5` | 882 | summary>每次触发生成的子粒子数。</summary> |
| `int MaxSpawnCount = -1` | 884 | summary>最大生成次数（-1=无限）。</summary> |
| `int MaxDepth = 3` | 886 | summary>子发射器深度（防止无限递归）。</summary> |
| `bool InheritPosition = true` | 889 |  |
| `bool InheritVelocity = true` | 890 |  |
| `float InheritedVelocityScale = 0.5f` | 891 |  |
| `bool InheritColor = false` | 892 |  |
| `bool InheritRotation = false` | 893 |  |
| `GPUEmissionShape Shape = GPUEmissionShape.Sphere` | 896 |  |
| `float ShapeRadius = 0.2f` | 897 |  |
| `ParticleCurve Speed = new(1f, 3f)` | 898 |  |
| `ParticleCurve Lifetime = new(1f, 2f)` | 899 |  |
| `ParticleCurve Size = new(0.05f, 0.1f)` | 900 |  |
| `Vector4 Color = new(1, 1, 1, 1)` | 901 |  |
| `Vector3 EmissionDirection = Vector3.UnitY` | 902 |  |
| `float RateLimit = 0f; // 每秒最大触发次数（0=不限）` | 905 |  |
| `bool CanTrigger(float dt)` | 909 | summary>是否可以触发（速率限制检查）。</summary> |
| `void Reset()` | 922 | summary>重置速率计时器。</summary> |

#### `YamaEngine.Particles.FlowVFXSubEmitterHandler`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:929`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 子发射器运行时处理器。监听事件分发器， / 在配置的触发时机从父粒子状态派生子粒子。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<FlowVFXSubEmitterConfig> Configs` | 937 | summary>子发射器配置列表。</summary> |
| `int CurrentDepth` | 940 | summary>当前递归深度。</summary> |
| `void AddConfig(FlowVFXSubEmitterConfig config)` | 943 | summary>添加子发射器配置。</summary> |
| `int ProcessEvent(in FlowVFXEventRecord evt, ParticleSOA data, float dt)` | 954 | summary>处理事件，在匹配时生成子粒子。</summary> |
| `void PushDepth()` | 1072 | summary>进入子发射器深度。</summary> |
| `void PopDepth()` | 1074 | summary>退出子发射器深度。</summary> |
| `void ResetCounters()` | 1077 | summary>重置生成计数器。</summary> |

#### `YamaEngine.Particles.FlowVFXEmitterLifecycleState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:1093`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 发射器生命周期状态。 / /summary>

#### `YamaEngine.Particles.FlowVFXEmitterLifecycle`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:1108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 发射器生命周期管理。控制延迟启动、循环次数、持续时间、自动停止。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DelayStart = 0f` | 1111 | summary>延迟启动时间（秒）。系统启动后等待此时间再开始发射。</summary> |
| `float Duration = 5f` | 1113 | summary>单次循环持续时间（秒）。</summary> |
| `int LoopCount = -1` | 1115 | summary>循环次数（-1=无限循环, 0=不循环, N=循环 N 次）。</summary> |
| `float LoopInterval = 0f` | 1117 | summary>循环间隔（两次循环之间的暂停时间）。</summary> |
| `FlowVFXEmitterMode Mode = FlowVFXEmitterMode.Continuous` | 1119 | summary>发射器模式。</summary> |
| `int OneShotCount = 100` | 1121 | summary>单次模式发射数量。</summary> |
| `float BurstInterval = 1f` | 1123 | summary>脉冲模式间隔。</summary> |
| `int BurstCount = 50` | 1125 | summary>脉冲模式每次爆发数量。</summary> |
| `FlowVFXEmitterLifecycleState State` | 1137 | summary>当前生命周期状态。</summary> |
| `float ElapsedTime` | 1139 | summary>已运行时间（不含延迟）。</summary> |
| `int CompletedLoops` | 1141 | summary>已完成循环次数。</summary> |
| `bool IsEmitting` | 1143 | summary>是否正在发射。</summary> |
| `bool IsFinished` | 1145 | summary>是否已结束。</summary> |
| `float LoopProgress` | 1147 | summary>当前循环进度 [0,1]。</summary> |
| `void Reset()` | 1150 | summary>重置生命周期。</summary> |
| `int Update(float dt, float rateOverTime)` | 1167 | summary> |
| `void StopEmitting()` | 1230 | summary>标记进入 Finishing 状态（停止发射）。</summary> |
| `void CheckFinished(int aliveCount)` | 1237 | summary>检查是否可以标记为完成（无存活粒子时调用）。</summary> |

#### `YamaEngine.Particles.FlowVFXCPUSimulator`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:1284`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX CPU 模拟器。提供完整的 CPU 粒子模拟路径， / 作为 GPU Compute 的调试 fallback。支持子步进、碰撞、力场、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 1293 | summary>系统世界位置。</summary> |
| `Quaternion Rotation = Quaternion.Identity` | 1295 | summary>系统世界旋转。</summary> |
| `bool IsPlaying` | 1297 | summary>是否正在播放。</summary> |
| `float ElapsedTime` | 1299 | summary>累计模拟时间。</summary> |
| `int SubSteps = 2` | 1301 | summary>子步数（提高碰撞精度）。</summary> |
| `FlowVFXEventDispatcher EventDispatcher` | 1303 | summary>事件分发器。</summary> |
| `FlowVFXSubEmitterHandler SubEmitterHandler` | 1305 | summary>子发射器处理器。</summary> |
| `FlowVFXParameterStore ParameterStore` | 1307 | summary>参数存储。</summary> |
| `int TotalAlive` | 1309 | summary>总存活粒子数。</summary> |
| `FlowVFXCPUSimulator(FlowVFXSystem system, FlowVFXParameterStore? parameterStore = null)` | 1319 |  |
| `void Play()` | 1328 | summary>开始播放。</summary> |
| `void Stop()` | 1341 | summary>停止播放。</summary> |
| `void Pause()` | 1349 | summary>暂停。</summary> |
| `void Resume()` | 1352 | summary>恢复。</summary> |
| `void Tick(float dt, Vector3 cameraPos)` | 1357 | summary>模拟一帧。</summary> |
| `EmitterRuntimeState? GetEmitterState(string emitterName)` | 1599 | summary>获取发射器运行时状态（供渲染使用）。</summary> |
| `IReadOnlyList<EmitterRuntimeState> EmitterStates` | 1605 | summary>获取全部发射器状态。</summary> |
| `void Dispose()` | 1607 |  |

#### `YamaEngine.Particles.EmitterRuntimeState`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:1618`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 发射器运行时状态（扩展版本）。持有粒子 SOA 数据、生命周期、事件队列。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly FlowVFXEmitter Emitter` | 1621 | summary>关联的发射器配置。</summary> |
| `ParticleSOA Data` | 1623 | summary>粒子 SOA 数据。</summary> |
| `readonly FlowVFXEmitterLifecycle Lifecycle = new()` | 1625 | summary>生命周期管理器。</summary> |
| `float ElapsedTime` | 1627 | summary>已运行时间。</summary> |
| `readonly FlowVFXAttributeInterface AttributeInterface = new()` | 1629 | summary>属性数据接口。</summary> |
| `EmitterRuntimeState(FlowVFXEmitter emitter)` | 1632 | summary>构造。</summary> |
| `void Reset()` | 1643 | summary>重置。</summary> |
| `void Dispose()` | 1651 |  |

#### `YamaEngine.Particles.FlowVFXGPUDispatchDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:1665`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / GPU Compute 调度描述。描述如何将一个发射器的模拟调度到 GPU。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ThreadGroupSize` | 1668 | summary>线程组大小（通常 64）。</summary> |
| `int GroupCount` | 1670 | summary>线程组数量。</summary> |
| `RHIPipelineState? SimulatePSO` | 1672 | summary>模拟着色器 PSO。</summary> |
| `RHIPipelineState? EmitPSO` | 1674 | summary>发射着色器 PSO。</summary> |
| `RHIPipelineState? CullPSO` | 1676 | summary>剔除着色器 PSO。</summary> |
| `RHIRootSignature? RootSignature` | 1678 | summary>根签名。</summary> |
| `RHIBuffer? ParticleBuffer` | 1680 | summary>粒子数据 UAV 缓冲。</summary> |
| `RHIBuffer? AliveListBuffer` | 1682 | summary>存活索引 UAV 缓冲。</summary> |
| `RHIBuffer? DeadListBuffer` | 1684 | summary>死亡索引 UAV 缓冲。</summary> |
| `RHIBuffer? CounterBuffer` | 1686 | summary>计数器 UAV 缓冲。</summary> |
| `RHIBuffer? IndirectArgsBuffer` | 1688 | summary>间接绘制参数 UAV 缓冲。</summary> |
| `int TotalThreads` | 1691 | summary>计算总线程数。</summary> |

#### `YamaEngine.Particles.FlowVFXGPUComputeDispatcher`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:1698`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX GPU Compute 调度器。管理 GPU 粒子模拟的着色器调度、 / 资源绑定和 CPU/GPU 同步。作为 <see cref="FlowVFXCPUSimulator"/> 的 GPU 对应路径。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsInitialized` | 1708 | summary>是否已初始化。</summary> |
| `FlowVFXParameterStore ParameterStore` | 1710 | summary>参数存储。</summary> |
| `FlowVFXGPUComputeDispatcher(RHIDevice device, FlowVFXParameterStore? parameterStore = null)` | 1713 | summary>构造。</summary> |
| `void Initialize()` | 1720 | summary>初始化 GPU 调度器。</summary> |
| `void RegisterEmitter(string emitterName, FlowVFXGPUDispatchDesc desc)` | 1729 | summary>注册发射器的 GPU 调度描述。</summary> |
| `void Tick(float dt, Vector3 cameraPos, Matrix4x4 view, Matrix4x4 proj)` | 1739 | summary>GPU 模拟一帧。</summary> |
| `FlowVFXGPUDispatchDesc? GetDispatchDesc(string emitterName)` | 1820 | summary>获取调度描述。</summary> |
| `void Dispose()` | 1825 |  |

#### `YamaEngine.Particles.FlowVFXSimulationPath`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:1841`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 模拟路径选择。 / /summary>

#### `YamaEngine.Particles.FlowVFXSystemRuntime`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/FlowVFXSystem.cs:1856`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / FlowVFX 系统运行时控制器。统一管理 CPU/GPU 双路径切换、 / 生命周期、事件、子发射器、参数存储。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1867 | summary>系统名称。</summary> |
| `FlowVFXSimulationPath SimulationPath` | 1869 | summary>模拟路径。</summary> |
| `FlowVFXSimulationPath ActivePath` | 1879 | summary>实际使用的模拟路径（Auto 解析后）。</summary> |
| `FlowVFXParameterStore ParameterStore` | 1881 | summary>参数存储。</summary> |
| `FlowVFXCPUSimulator? CPUSimulator` | 1883 | summary>CPU 模拟器（可能为 null）。</summary> |
| `FlowVFXGPUComputeDispatcher? GPUDispatcher` | 1885 | summary>GPU 调度器（可能为 null）。</summary> |
| `bool IsPlaying` | 1887 | summary>是否正在播放。</summary> |
| `Vector3 Position` | 1889 | summary>系统世界位置。</summary> |
| `int TotalAlive` | 1895 | summary>总存活粒子数。</summary> |
| `FlowVFXSystemRuntime(FlowVFXSystem system, RHIDevice? device = null)` | 1900 | summary>构造。</summary> |
| `void InitializeGPU()` | 1935 | summary>初始化 GPU 资源（如果使用 GPU 路径）。</summary> |
| `void Play()` | 1942 | summary>开始播放。</summary> |
| `void Stop()` | 1948 | summary>停止播放。</summary> |
| `void Pause()` | 1954 | summary>暂停。</summary> |
| `void Resume()` | 1957 | summary>恢复。</summary> |
| `void Tick(float dt, Vector3 cameraPos, Matrix4x4 view = default, Matrix4x4 proj = default)` | 1964 | summary>模拟一帧。</summary> |
| `void SwitchToCPU()` | 1981 | summary>切换到 CPU 路径（调试用）。</summary> |
| `void SwitchToGPU()` | 1988 | summary>切换到 GPU 路径。</summary> |
| `EmitterRuntimeState? GetEmitterState(string name)` | 1995 | summary>获取发射器运行时状态。</summary> |
| `IReadOnlyList<EmitterRuntimeState> EmitterStates` | 2001 | summary>获取全部发射器状态。</summary> |
| `void Dispose()` | 2010 |  |

### 源文件 `YamaEngine/Particles/GPUParticleCompute.cs`

该文件 1957 行；下列 16 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`

#### `YamaEngine.Particles.GPUComputeShaderStage`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / GPU 粒子计算着色器阶段。描述粒子模拟管线的各阶段。 / /summary>

#### `YamaEngine.Particles.IGPUComputeKernel`

- 类别：`public interface`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:52`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / GPU 计算着色器内核接口。封装一个计算着色器入口点及其资源绑定描述。 / 实现类负责编译 HLSL、创建 PSO、绑定根签名和资源。

#### `YamaEngine.Particles.GPUComputeResourceSet`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 计算着色器资源绑定集合。描述一次 dispatch 所需的全部 GPU 资源。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Dictionary<uint, RHIBuffer> ConstantBuffers = new()` | 86 | summary>常量缓冲绑定（slot → buffer）。</summary> |
| `readonly Dictionary<uint, RHIBuffer> UAVs = new()` | 88 | summary>UAV 绑定（slot → buffer）。</summary> |
| `readonly Dictionary<uint, RHIBuffer> SRVs = new()` | 90 | summary>SRV 绑定（slot → buffer）。</summary> |
| `readonly Dictionary<uint, RHIDescriptorHandle> SRVTables = new()` | 92 | summary>SRV 描述符表（slot → handle）。</summary> |
| `readonly Dictionary<uint, uint[]> RootConstants = new()` | 94 | summary>根常量（slot → uint[] 数据）。</summary> |
| `void SetCBV(uint slot, RHIBuffer buf)` | 97 | summary>设置常量缓冲。</summary> |
| `void SetUAV(uint slot, RHIBuffer buf)` | 99 | summary>设置 UAV。</summary> |
| `void SetSRV(uint slot, RHIBuffer buf)` | 101 | summary>设置 SRV。</summary> |
| `void SetSRVTable(uint slot, RHIDescriptorHandle handle)` | 103 | summary>设置 SRV 描述符表。</summary> |
| `void SetRootConstants(uint slot, params uint[] data)` | 105 | summary>设置根常量。</summary> |
| `void Clear()` | 108 | summary>清空所有绑定。</summary> |

#### `YamaEngine.Particles.GPUComputeKernel`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:121`
- 继承/泛型尾缀：`: IGPUComputeKernel`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 通用计算内核实现。封装 HLSL 编译、PSO 创建和资源绑定。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 124 | inheritdoc/> |
| `GPUComputeShaderStage Stage` | 126 | inheritdoc/> |
| `RHIPipelineState? PipelineState` | 128 | inheritdoc/> |
| `RHIRootSignature? RootSignature` | 130 | inheritdoc/> |
| `int ThreadGroupSize` | 132 | inheritdoc/> |
| `GPUComputeKernel(string name, GPUComputeShaderStage stage)` | 139 | summary>构造。</summary> |
| `void Compile(RHIDevice device, string hlslSource, string entryPoint)` | 146 | inheritdoc/> |
| `void SetRootSignature(RHIRootSignature rootSig)` | 158 | summary>设置根签名。</summary> |
| `void Dispatch(RHICommandList cmd, int threadCount)` | 161 | inheritdoc/> |
| `void BindResources(RHICommandList cmd, GPUComputeResourceSet resources)` | 171 | inheritdoc/> |
| `void Dispose()` | 191 |  |

#### `YamaEngine.Particles.ParticlePoolCounters`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:206`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint AliveCount` | 209 | summary>当前存活粒子数。</summary> |
| `uint DeadCount` | 211 | summary>可分配（死亡）粒子数。</summary> |
| `uint EmittedThisFrame` | 213 | summary>本帧发射的粒子数。</summary> |
| `uint ReclaimedThisFrame` | 215 | summary>本帧回收的粒子数。</summary> |
| `uint SortedCount` | 217 | summary>排序后的有效粒子数。</summary> |
| `uint VisibleCount` | 219 | summary>剔除后的可见粒子数。</summary> |
| `uint MaxParticles` | 221 | summary>总粒子容量。</summary> |
| `uint FrameIndex` | 223 | summary>帧序号。</summary> |

#### `YamaEngine.Particles.GPUParticlePool`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:230`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / GPU 粒子环形缓冲池。管理粒子数据的双缓冲（乒乓）、存活索引列表、 / 死亡索引栈和原子计数器。支持 lock-free 的粒子分配/回收。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer? ParticleBufferA` | 234 | summary>粒子数据缓冲 A（当前帧读）。</summary> |
| `RHIBuffer? ParticleBufferB` | 236 | summary>粒子数据缓冲 B（下一帧写，乒乓）。</summary> |
| `RHIBuffer? AliveListBuffer` | 238 | summary>存活粒子索引列表。</summary> |
| `RHIBuffer? DeadListBuffer` | 240 | summary>死亡粒子索引栈（环形回收）。</summary> |
| `RHIBuffer? CounterBuffer` | 242 | summary>原子计数器缓冲。</summary> |
| `RHIBuffer? SortedIndexBuffer` | 244 | summary>排序后的索引缓冲。</summary> |
| `RHIBuffer? SortKeyBuffer` | 246 | summary>排序键缓冲（距离/年龄）。</summary> |
| `int MaxParticles` | 255 | summary>最大粒子容量。</summary> |
| `RHIBuffer? CurrentReadBuffer` | 257 | summary>当前读取缓冲（模拟阶段输入）。</summary> |
| `RHIBuffer? CurrentWriteBuffer` | 259 | summary>当前写入缓冲（模拟阶段输出）。</summary> |
| `bool UseBufferA` | 261 | summary>是否使用缓冲 A。</summary> |
| `GPUParticlePool(RHIDevice device)` | 264 | summary>构造。</summary> |
| `void Initialize(int maxParticles)` | 273 | summary> |
| `void SwapBuffers()` | 348 | summary>切换乒乓缓冲（帧末调用）。</summary> |
| `void Reset()` | 354 | summary>重置粒子池（清空所有粒子）。</summary> |
| `ParticlePoolCounters ReadBackCounters()` | 366 | summary>将计数器缓冲回读到 CPU（调试用，生产环境应避免）。</summary> |
| `void BindUAVs(RHICommandList cmd, uint baseSlot, bool bindParticle = true)` | 388 | summary>绑定粒子池 UAV 到命令列表。</summary> |
| `void TransitionToUAV(RHICommandList cmd)` | 401 | summary>转换粒子池缓冲到 UAV 状态。</summary> |
| `void TransitionToCommon(RHICommandList cmd)` | 414 | summary>转换粒子池缓冲到通用读状态（供渲染读取）。</summary> |
| `void Dispose()` | 424 |  |

#### `YamaEngine.Particles.IndirectDrawArgsData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:447`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint IndexCountPerInstance` | 450 | summary>每个实例的索引数（四边形=6）。</summary> |
| `uint InstanceCount` | 452 | summary>实例数（=可见粒子数）。</summary> |
| `uint StartIndexLocation` | 454 | summary>起始索引位置。</summary> |
| `int BaseVertexLocation` | 456 | summary>基础顶点偏移。</summary> |
| `uint StartInstanceLocation` | 458 | summary>起始实例位置。</summary> |

#### `YamaEngine.Particles.IndirectDrawGenerator`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:465`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 间接绘制参数生成器。在 GPU 计算阶段生成 IndirectDrawArgs， / 供后续 ExecuteIndirect 调用直接使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer? ArgsBuffer` | 474 | summary>间接绘制参数缓冲。</summary> |
| `uint IndexCountPerInstance` | 476 | summary>每实例索引数（四边形=6, 网格=mesh index count）。</summary> |
| `bool IsInitialized` | 478 | summary>是否已初始化。</summary> |
| `IndirectDrawGenerator(RHIDevice device)` | 481 | summary>构造。</summary> |
| `void Initialize()` | 487 | summary>初始化间接绘制参数生成器。</summary> |
| `void Generate(RHICommandList cmd, RHIBuffer counterBuffer)` | 562 | summary>在 GPU 端生成间接绘制参数。</summary> |
| `void Dispose()` | 584 |  |

#### `YamaEngine.Particles.ParticleFrustumCuller`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:602`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 粒子视锥剔除器。在 GPU 计算阶段剔除视锥外和超出距离的粒子， / 只将可见粒子写入紧凑的索引列表。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer? VisibleListBuffer` | 612 | summary>可见粒子索引列表缓冲。</summary> |
| `RHIBuffer? VisibleCountBuffer` | 614 | summary>可见粒子计数缓冲。</summary> |
| `bool IsInitialized` | 616 | summary>是否已初始化。</summary> |
| `float MaxCullDistance = 500f` | 619 | summary>最大剔除距离（世界单位）。超出此距离的粒子被剔除。</summary> |
| `bool EnableFrustumCulling = true` | 621 | summary>是否启用视锥剔除。</summary> |
| `bool EnableDistanceCulling = true` | 623 | summary>是否启用距离剔除。</summary> |
| `ParticleFrustumCuller(RHIDevice device)` | 626 | summary>构造。</summary> |
| `void Initialize(int maxParticles)` | 633 | summary>初始化剔除器。</summary> |

#### `YamaEngine.Particles.Particle`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:717`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Cull(RHICommandList cmd, RHIBuffer particleBuffer, RHIBuffer aliveListBuffer,` | 771 | summary>执行视锥剔除。</summary> |
| `void Dispose()` | 798 |  |

#### `YamaEngine.Particles.GPUCurveSampler`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:817`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / GPU 曲线采样器。将 CPU 端的 ParticleCurve / ColorCurve 烘焙为 GPU 缓冲， / 供计算着色器在模拟阶段采样（大小/颜色/速度随生命周期变化）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SampleCount` | 826 | summary>采样精度（烘焙采样数）。</summary> |
| `GPUCurveSampler(RHIDevice device)` | 829 | summary>构造。</summary> |
| `void RegisterScalarCurve(string name, ParticleCurve curve)` | 837 | summary>注册标量曲线并上传到 GPU。</summary> |
| `void RegisterColorCurve(string name, ColorCurve curve)` | 863 | summary>注册颜色曲线并上传到 GPU。</summary> |
| `void RegisterVector2Curve(string name, ParticleCurve curveX, ParticleCurve curveY)` | 887 | summary>注册双分量曲线（如 Size XY）并上传到 GPU。</summary> |
| `RHIDescriptorHandle GetSRV(string name)` | 913 | summary>获取曲线的 SRV 句柄（供着色器绑定）。</summary> |
| `RHIBuffer? GetBuffer(string name)` | 919 | summary>获取曲线的 GPU 缓冲。</summary> |
| `static string GenerateSamplerHLSL()` | 925 | summary>生成着色器端的曲线采样 HLSL 代码片段。</summary> |
| `void Dispose()` | 962 |  |

#### `YamaEngine.Particles.GPUForceFieldIntegrator`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:981`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / GPU 力场集成器。管理力场数据缓冲，提供力场计算着色器代码， / 在模拟阶段将重力/风力/湍流/吸引/排斥/涡旋/阻力集成到粒子速度。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer? ForceFieldBuffer` | 990 | summary>力场缓冲。</summary> |
| `int Count` | 992 | summary>力场数量。</summary> |
| `int MaxCount` | 994 | summary>最大力场数。</summary> |
| `GPUForceFieldIntegrator(RHIDevice device)` | 997 | summary>构造。</summary> |
| `void Initialize()` | 1003 | summary>初始化力场缓冲。</summary> |
| `void AddGravity(Vector3 direction, float strength = 1f)` | 1019 | summary>添加重力场。</summary> |
| `void AddWind(Vector3 direction, float strength, float gustFrequency = 0.5f)` | 1037 | summary>添加风力场。</summary> |
| `void AddCurlNoise(float strength, float frequency, float speed)` | 1055 | summary>添加 Curl Noise 湍流场。</summary> |
| `void AddAttractor(Vector3 center, float strength, float radius, float falloff = 2f)` | 1074 | summary>添加吸引力场。</summary> |
| `void AddRepeller(Vector3 center, float strength, float radius, float falloff = 2f)` | 1093 | summary>添加排斥力场。</summary> |
| `void AddVortex(Vector3 center, Vector3 axis, float strength, float radius)` | 1112 | summary>添加涡旋力场。</summary> |
| `void AddDrag(float strength)` | 1128 | summary>添加阻力场。</summary> |
| `void AddRadial(Vector3 center, float strength, float radius)` | 1146 | summary>添加径向力场（从中心向外或向内）。</summary> |
| `void AddForce(GPUForceFieldData ff)` | 1161 | summary>添加力场并上传到 GPU。</summary> |
| `void RemoveAt(int index)` | 1169 | summary>移除指定索引的力场。</summary> |
| `void Clear()` | 1177 | summary>清空所有力场。</summary> |
| `static string GenerateIntegrationHLSL()` | 1191 | summary>生成力场集成的 HLSL 代码片段。</summary> |

#### `YamaEngine.Particles.ForceField`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:1196`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<GPUForceFieldData> ForceFields` | 1272 | summary>获取力场列表（只读）。</summary> |
| `void Dispose()` | 1274 |  |

#### `YamaEngine.Particles.ParticleDistanceSorter`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:1291`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / GPU 粒子距离排序器。对存活粒子按相机距离排序，支持升序/降序。 / 采用 Bitonic Sort 网络，完全 GPU 并行，无 CPU 回读。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Capacity` | 1302 | summary>排序容量（2 的幂）。</summary> |
| `bool IsInitialized` | 1304 | summary>是否已初始化。</summary> |
| `ParticleDistanceSorter(RHIDevice device)` | 1307 | summary>构造。</summary> |
| `void Initialize(int maxParticles)` | 1314 | summary>初始化排序器。</summary> |
| `void Sort(RHICommandList cmd, RHIBuffer keyBuffer, RHIBuffer indexBuffer,` | 1417 | summary>执行距离排序。</summary> |
| `void Dispose()` | 1471 |  |

#### `YamaEngine.Particles.GPUParticleComputePipeline`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:1491`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / GPU 粒子计算管线主控。将粒子池、发射/模拟/剔除内核、排序器、 / 曲线采样器、力场集成器、间接绘制生成器组合为完整的 GPU 计算管线。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GPUParticlePool? Pool` | 1517 | summary>粒子池。</summary> |
| `ParticleFrustumCuller? Culler` | 1519 | summary>视锥剔除器。</summary> |
| `ParticleDistanceSorter? Sorter` | 1521 | summary>距离排序器。</summary> |
| `GPUCurveSampler? CurveSampler` | 1523 | summary>曲线采样器。</summary> |
| `GPUForceFieldIntegrator? ForceIntegrator` | 1525 | summary>力场集成器。</summary> |
| `IndirectDrawGenerator? IndirectDrawGen` | 1527 | summary>间接绘制生成器。</summary> |
| `GPUComputeKernel? EmitKernel` | 1529 | summary>发射内核。</summary> |
| `GPUComputeKernel? SimulateKernel` | 1531 | summary>模拟内核。</summary> |
| `GPUComputeKernel? CullKernel` | 1533 | summary>剔除内核。</summary> |
| `bool IsInitialized` | 1535 | summary>是否已初始化。</summary> |
| `GPUParticleComputePipeline(RHIDevice device)` | 1538 | summary>构造。</summary> |
| `void Initialize(int maxParticles, bool compileShaders = true)` | 1548 | summary> |

#### `YamaEngine.Particles.Particle`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Particles/GPUParticleCompute.cs:1765`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Update(float dt, Vector3 cameraPos, Matrix4x4 viewProj, GPUEmitterParams emitterParams)` | 1780 | summary> |
| `void RegisterCurve(string name, ParticleCurve curve)` | 1892 | summary>注册曲线到曲线采样器。</summary> |
| `void RegisterColorCurve(string name, ColorCurve curve)` | 1898 | summary>注册颜色曲线到曲线采样器。</summary> |
| `void AddForceField(GPUForceFieldData ff)` | 1904 | summary>添加力场。</summary> |
| `void AddGravity(Vector3 direction, float strength = 1f)` | 1910 | summary>添加重力。</summary> |
| `void AddCurlNoise(float strength, float frequency, float speed)` | 1916 | summary>添加 Curl Noise 湍流。</summary> |
| `void AddAttractor(Vector3 center, float strength, float radius, float falloff = 2f)` | 1922 | summary>添加吸引力。</summary> |
| `void AddRepeller(Vector3 center, float strength, float radius, float falloff = 2f)` | 1928 | summary>添加排斥力。</summary> |
| `void AddWind(Vector3 direction, float strength, float gustFrequency = 0.5f)` | 1934 | summary>添加风力。</summary> |
| `void Dispose()` | 1939 |  |

### 源文件 `YamaEngine/Particles/GPUParticleSystem.cs`

该文件 1232 行；下列 16 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`

#### `YamaEngine.Particles.GPUParticleRenderType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / GPU 粒子渲染体的类型。决定如何把模拟后的粒子数据绘制到屏幕。 / /summary>

#### `YamaEngine.Particles.GPUEmissionShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:42`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 发射形状类型。决定粒子初始位置与初始速度方向的采样空间。 / /summary>

#### `YamaEngine.Particles.GPUForceFieldType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:58`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 力场类型。多个力场可叠加作用于同一批粒子。 / /summary>

#### `YamaEngine.Particles.GPUCollisionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:74`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 碰撞类型。决定粒子与场景如何交互碰撞。 / /summary>

#### `YamaEngine.Particles.GPUParticleSortMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:88`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 粒子排序模式。透明粒子需要按深度排序以保证正确的混合顺序。 / /summary>

#### `YamaEngine.Particles.GPUEmitterParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:106`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 EmitterPosition;   // 发射器世界位置` | 108 |  |
| `float EmitRate;             // 每秒发射速率` | 109 |  |
| `Vector3 EmitterRotation;    // 发射器欧拉旋转（弧度）` | 110 |  |
| `float BurstCount;           // 单次脉冲数量` | 111 |  |
| `Vector3 EmitterScale;       // 发射器缩放` | 112 |  |
| `float LifetimeMin;          // 最小生命周期` | 113 |  |
| `Vector3 ShapeExtents;       // 形状尺寸（半径/半 extents）` | 114 |  |
| `float LifetimeMax;          // 最大生命周期` | 115 |  |
| `Vector3 InitialVelocityMin; // 初始速度下限` | 116 |  |
| `float SpeedMin;             // 初速度大小下限` | 117 |  |
| `Vector3 InitialVelocityMax; // 初始速度上限` | 118 |  |
| `float SpeedMax;             // 初速度大小上限` | 119 |  |
| `Vector3 Gravity;            // 重力加速度` | 120 |  |
| `float Mass;                 // 粒子质量` | 121 |  |
| `Vector4 ColorStart;         // 起始颜色 RGBA` | 122 |  |
| `Vector4 ColorEnd;           // 结束颜色 RGBA` | 123 |  |
| `Vector2 SizeStart;          // 起始尺寸 XY` | 124 |  |
| `Vector2 SizeEnd;            // 结束尺寸 XY` | 125 |  |
| `float Drag;                 // 阻力系数` | 126 |  |
| `float CurlNoiseStrength;    // Curl Noise 强度` | 127 |  |
| `float CurlNoiseFrequency;   // Curl Noise 频率` | 128 |  |
| `float CurlNoiseSpeed;       // Curl Noise 时间演化速度` | 129 |  |
| `uint MaxParticles;          // 该发射器最大粒子数` | 130 |  |
| `uint EmitShape;             // 发射形状枚举值` | 131 |  |
| `uint SortMode;              // 排序模式枚举值` | 132 |  |
| `uint RenderType;            // 渲染类型枚举值` | 133 |  |
| `float SystemAge;            // 系统累计时间` | 134 |  |
| `float DeltaTime;            // 本帧步长` | 135 |  |
| `uint RandomSeed;            // 随机种子` | 136 |  |
| `uint Pad0;                  // 对齐填充` | 137 |  |

#### `YamaEngine.Particles.GPUSimParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:144`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewMatrix;          // 视图矩阵` | 146 |  |
| `Matrix4x4 ProjMatrix;          // 投影矩阵` | 147 |  |
| `Matrix4x4 InvViewProjMatrix;   // 反向视图投影（用于深度反投影）` | 148 |  |
| `Vector3 CameraPosition;        // 相机世界位置` | 149 |  |
| `float DeltaTime;               // 帧步长` | 150 |  |
| `Vector3 CameraRight;           // 相机右向（Billboard 用）` | 151 |  |
| `float ElapsedTime;             // 引擎累计时间` | 152 |  |
| `Vector3 CameraUp;              // 相机上向（Billboard 用）` | 153 |  |
| `uint FrameIndex;               // 帧序号（用于随机抖动）` | 154 |  |
| `Vector2 DepthTextureSize;      // 深度图尺寸` | 155 |  |
| `Vector2 InvDepthTextureSize;   // 深度图尺寸倒数` | 156 |  |
| `float NearZ;                   // 近裁剪面` | 157 |  |
| `float FarZ;                    // 远裁剪面` | 158 |  |
| `uint MaxParticles;             // 全局最大粒子数` | 159 |  |
| `uint AliveCount;               // 当前存活数（GPU 回读填充）` | 160 |  |
| `uint SortPassCount;            // Bitonic 排序总趟数` | 161 |  |
| `uint SortSubPassCount;         // Bitonic 排序子趟数` | 162 |  |
| `uint NumForceFields;           // 活动力场数量` | 163 |  |
| `uint NumColliders;             // 活动碰撞体数量` | 164 |  |
| `uint Pad0` | 165 |  |
| `uint Pad1` | 166 |  |

#### `YamaEngine.Particles.GPUForceFieldData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:173`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position;       // 力场中心位置` | 175 |  |
| `float Strength;         // 力强度` | 176 |  |
| `Vector3 Direction;      // 力方向（重力/风/涡旋轴）` | 177 |  |
| `float Radius;           // 影响半径` | 178 |  |
| `uint FieldType;         // GPUForceFieldType 枚举值` | 179 |  |
| `float Falloff;          // 衰减指数（1=线性,2=平方反比）` | 180 |  |
| `float Tightness;        // 涡旋紧度 / 噪声频率` | 181 |  |
| `float Pad0` | 182 |  |

#### `YamaEngine.Particles.GPUColliderData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:189`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position;   // 碰撞体位置` | 191 |  |
| `float Radius;       // 球半径 / SDF 采样半径` | 192 |  |
| `Vector3 Extents;    // 盒 extents / 平面法线` | 193 |  |
| `float Bounce;       // 弹性系数 (0=完全不弹,1=完全弹)` | 194 |  |
| `Vector3 Normal;     // 平面法线 / 涡旋轴` | 195 |  |
| `float Friction;     // 摩擦系数` | 196 |  |
| `uint ColliderType;  // GPUCollisionType 枚举值` | 197 |  |
| `float KillThreshold;// 速度低于此值则杀死粒子` | 198 |  |
| `float SDFTextureIdx;// SDF 纹理索引` | 199 |  |
| `uint Pad0` | 200 |  |

#### `YamaEngine.Particles.GPUParticle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:213`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position;    // 世界位置` | 215 |  |
| `float Age;           // 当前年龄（秒）` | 216 |  |
| `Vector3 Velocity;    // 速度向量` | 217 |  |
| `float Lifetime;      // 总生命周期（秒）` | 218 |  |
| `Vector4 Color;       // 颜色 RGBA（含透明度）` | 219 |  |
| `Vector3 Aux;         // 辅助数据：X=尺寸宽,Y=尺寸高,Z=旋转角` | 220 |  |
| `float CameraDist;    // 到相机距离平方（排序用）` | 221 |  |

#### `YamaEngine.Particles.GPUEmitterDesc`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:231`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：32
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / GPU 发射器描述。描述一个发射器的全部静态配置，用于生成 GPUEmitterParams 并驱动着色器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "GPUEmitter"` | 233 |  |
| `GPUEmissionShape Shape = GPUEmissionShape.Cone` | 234 |  |
| `GPUParticleRenderType RenderType = GPUParticleRenderType.Billboard` | 235 |  |
| `GPUParticleSortMode SortMode = GPUParticleSortMode.DistanceBackToFront` | 236 |  |
| `float Rate = 500f;                 // 每秒发射数` | 239 |  |
| `float BurstCount = 0;              // 脉冲数量（0=连续发射）` | 240 |  |
| `float BurstInterval = 0f;          // 脉冲间隔` | 241 |  |
| `uint MaxParticles = 200_000;       // 最大粒子数` | 242 |  |
| `float Radius = 1f` | 245 |  |
| `float Height = 1f` | 246 |  |
| `float Angle = 25f;                 // 锥角度（度）` | 247 |  |
| `Vector3 BoxExtents = Vector3.One;  // 盒半尺寸` | 248 |  |
| `float LifetimeMin = 2f` | 251 |  |
| `float LifetimeMax = 5f` | 252 |  |
| `float SpeedMin = 1f` | 255 |  |
| `float SpeedMax = 5f` | 256 |  |
| `Vector3 VelocityDir = Vector3.UnitY` | 257 |  |
| `Vector4 ColorStart = new(1, 1, 1, 1)` | 260 |  |
| `Vector4 ColorEnd = new(1, 1, 1, 0)` | 261 |  |
| `Vector2 SizeStart = new(0.2f, 0.2f)` | 262 |  |
| `Vector2 SizeEnd = new(0.05f, 0.05f)` | 263 |  |
| `Vector3 Gravity = new(0, -9.81f, 0)` | 266 |  |
| `float Mass = 1f` | 267 |  |
| `float Drag = 0.1f` | 268 |  |
| `float CurlNoiseStrength = 0f` | 271 |  |
| `float CurlNoiseFrequency = 0.5f` | 272 |  |
| `float CurlNoiseSpeed = 0.2f` | 273 |  |
| `RHIBuffer? MeshVertexBuffer` | 276 |  |
| `RHIBuffer? MeshIndexBuffer` | 277 |  |
| `int MeshVertexCount` | 278 |  |
| `int MeshIndexCount` | 279 |  |
| `GPUEmitterParams ToParams(in Vector3 worldPos)` | 282 | summary>转换为可上传 GPU 的参数结构体。</summary> |

#### `YamaEngine.Particles.BitonicSorter`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:330`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / GPU Bitonic 排序器。对粒子索引按相机距离排序，输出有序索引缓冲供渲染使用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Capacity` | 340 | summary>排序所需容量（必须为 2 的幂）。</summary> |
| `BitonicSorter(RHIDevice device)` | 342 |  |
| `void Initialize(int maxParticles)` | 347 | summary> |
| `void Sort(RHICommandList cmd, int particleCount)` | 448 | summary> |
| `RHIBuffer? GetSortedIndexBuffer()` | 487 |  |

#### `YamaEngine.Particles.GPUParticleSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:506`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / GPU 粒子系统核心。管理粒子池、发射器、力场、碰撞、排序与渲染的全部 GPU 资源。 / 该系统采用环形缓冲 + 原子计数器实现 lock-free 的粒子分配/回收，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsInitialized` | 560 | summary>系统是否已初始化。</summary> |
| `int MaxParticles` | 562 | summary>最大粒子容量。</summary> |
| `IReadOnlyList<GPUForceFieldData> ForceFields` | 564 | summary>力场列表（可运行时增删）。</summary> |
| `IReadOnlyList<GPUColliderData> Colliders` | 566 | summary>碰撞体列表。</summary> |
| `GPUParticleSystem(RHIDevice device)` | 568 |  |
| `void Initialize(int maxParticles)` | 582 | summary> |

#### `YamaEngine.Particles.VSOut`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:874`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`

#### `YamaEngine.Particles.VSOut`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:909`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`

#### `YamaEngine.Particles.VSOut`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Particles/GPUParticleSystem.cs:940`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void AddEmitter(GPUEmitterDesc desc)` | 990 | summary>添加一个发射器描述。</summary> |
| `void AddForceField(GPUForceFieldData ff)` | 993 | summary>添加力场并上传到 GPU。</summary> |
| `void AddCollider(GPUColliderData col)` | 1001 | summary>添加碰撞体并上传到 GPU。</summary> |
| `void SetDepthTexture(RHITexture depth)` | 1009 | summary>绑定场景深度图（用于深度缓冲碰撞）。</summary> |
| `void Update(float dt, Vector3 cameraPos, Matrix4x4 view, Matrix4x4 proj)` | 1026 | summary> |
| `void Render(RHICommandList cmd, RHIDescriptorHandle rtv, RHIDescriptorHandle? dsv, RHIViewport viewport)` | 1140 | summary> |
| `void Dispose()` | 1185 |  |

### 源文件 `YamaEngine/Particles/ParticleBeamSystem.cs`

该文件 858 行；下列 13 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Particles.BeamEmissionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/ParticleBeamSystem.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 光束发射模式。 / /summary>

#### `YamaEngine.Particles.BeamSource`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/ParticleBeamSystem.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 光束源描述。定义光束的起点位置、初始方向和发射速度。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 50 | summary>起点位置（世界空间）。</summary> |
| `Vector3 Direction` | 52 | summary>初始方向（归一化）。</summary> |
| `float Speed` | 54 | summary>发射速度（影响光束延伸速度）。</summary> |
| `float PositionSpread` | 56 | summary>位置偏移随机范围。</summary> |
| `float DirectionSpread` | 58 | summary>方向偏移随机角度（弧度）。</summary> |
| `static BeamSource Default` | 60 |  |

#### `YamaEngine.Particles.BeamTargetType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/ParticleBeamSystem.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 光束目标类型。 / /summary>

#### `YamaEngine.Particles.BeamTarget`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleBeamSystem.cs:86`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 光束目标描述。定义光束的终点。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BeamTargetType TargetType = BeamTargetType.Fixed` | 89 | summary>目标类型。</summary> |
| `Vector3 FixedPosition = new(0, 5, 0)` | 91 | summary>固定位置。</summary> |
| `int TrackingEntityId = -1` | 93 | summary>追踪目标实体ID（预留）。</summary> |
| `float TrackingSpeed = 5f` | 95 | summary>追踪速度（多快靠近目标）。</summary> |
| `string AttachedBoneName = ""` | 97 | summary>附加骨骼名称。</summary> |
| `bool LockOnTarget = true` | 99 | summary>目标到达后是否保持。</summary> |
| `Vector3 GetCurrentPosition(float deltaTime)` | 102 | summary>获取当前目标位置。</summary> |

#### `YamaEngine.Particles.BeamParam`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleBeamSystem.cs:116`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 光束参数。控制光束的外观和物理行为。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Width = 0.05f` | 119 | summary>光束基础宽度。</summary> |
| `float WidthTaper = 0.5f` | 121 | summary>宽度随长度的衰减曲线（0=无衰减，1=线性）。</summary> |
| `Vector4 Color = new(0.6f, 0.8f, 1f, 1f)` | 123 | summary>光束颜色。</summary> |
| `float Opacity = 1f` | 125 | summary>不透明度。</summary> |
| `float NoiseStrength = 0.3f` | 127 | summary>噪声强度（控制光束抖动）。</summary> |
| `float NoiseFrequency = 5f` | 129 | summary>噪声频率。</summary> |
| `float NoiseSpeed = 2f` | 131 | summary>噪声速度（噪声沿光束流动的速度）。</summary> |
| `float DistortionStrength` | 133 | summary>扭曲强度。</summary> |
| `float DistortionFrequency = 3f` | 135 | summary>扭曲频率。</summary> |
| `float Lifetime = 0.5f` | 137 | summary>光束存活时间（0=无限）。</summary> |
| `int Segments = 16` | 139 | summary>光束分段数。</summary> |
| `bool CollisionEnabled` | 141 | summary>是否启用碰撞。</summary> |
| `float CollisionBounce = 0.3f` | 143 | summary>碰撞弹性。</summary> |
| `string MaterialName = "DefaultBeam"` | 145 | summary>光束材质。</summary> |

#### `YamaEngine.Particles.BeamBranch`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleBeamSystem.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 光束分支规则。控制光束在何处、如何分叉为子光束。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 158 | summary>是否启用分支。</summary> |
| `float AngleRange = 0.5f` | 160 | summary>分支角度范围（弧度）。</summary> |
| `float Probability = 0.3f` | 162 | summary>每个分段产生分支的概率 [0,1]。</summary> |
| `int MaxDepth = 2` | 164 | summary>最大分支深度（0=仅一层分支）。</summary> |
| `int BranchesPerSplit = 2` | 166 | summary>每次分支产生的子束数量。</summary> |
| `float WidthDecay = 0.6f` | 168 | summary>子束宽度衰减。</summary> |
| `float OpacityDecay = 0.7f` | 170 | summary>子束不透明度衰减。</summary> |
| `float LengthDecay = 0.5f` | 172 | summary>子束长度衰减。</summary> |

#### `YamaEngine.Particles.BeamTrail`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleBeamSystem.cs:182`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 光束拖尾数据。保存光束历史点，用于渲染渐变拖尾效果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<BeamTrailPoint> Points = new()` | 185 | summary>历史点数组。</summary> |
| `int MaxPoints = 32` | 187 | summary>最大历史点数。</summary> |
| `float ColorDecayRate = 2f` | 189 | summary>颜色随年龄衰减速率。</summary> |
| `float WidthDecayRate = 1.5f` | 191 | summary>宽度随年龄衰减速率。</summary> |
| `float PointSpacing = 0.1f` | 193 | summary>点间距（世界单位）。</summary> |
| `void AddPoint(Vector3 position, Vector4 color, float width)` | 196 | summary>添加拖尾点。</summary> |
| `void Update(float dt)` | 210 | summary>更新拖尾年龄。</summary> |
| `void Clear()` | 231 | summary>清空拖尾。</summary> |

#### `YamaEngine.Particles.BeamTrailPoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/ParticleBeamSystem.cs:237`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 光束拖尾点。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 239 |  |
| `Vector4 Color` | 240 |  |
| `float Width` | 241 |  |
| `float Age` | 242 |  |

#### `YamaEngine.Particles.LightningParams`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleBeamSystem.cs:252`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 闪电参数。控制分叉闪电的视觉效果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 255 | summary>是否启用闪电模式。</summary> |
| `int BranchCount = 5` | 257 | summary>分支数量。</summary> |
| `float Jaggedness = 0.5f` | 259 | summary>随机偏移强度（控制闪电锯齿程度）。</summary> |
| `float Detail = 4f` | 261 | summary>随机偏移频率。</summary> |
| `float FlickerSpeed = 10f` | 263 | summary>亮度闪烁速度。</summary> |
| `float FlickerIntensity = 0.3f` | 265 | summary>亮度闪烁强度。</summary> |
| `Vector4 Color = new(0.7f, 0.8f, 1f, 1f)` | 267 | summary>闪电颜色。</summary> |
| `float Width = 0.03f` | 269 | summary>闪电宽度。</summary> |
| `int Seed` | 271 | summary>随机种子。</summary> |
| `int ForkDepth = 2` | 273 | summary>分叉深度。</summary> |

#### `YamaEngine.Particles.ChainLightningParams`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleBeamSystem.cs:279`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 链状闪电参数。多目标链接的闪电效果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 282 | summary>是否启用链状闪电。</summary> |
| `readonly List<Vector3> Targets = new()` | 284 | summary>目标点列表。</summary> |
| `float MaxLinkDistance = 10f` | 286 | summary>链接最大距离。</summary> |
| `float DistanceFalloff = 0.5f` | 288 | summary>链接衰减（距离越远越暗）。</summary> |
| `float AnimationSpeed = 3f` | 290 | summary>链接动画速度。</summary> |
| `float LinkWidth = 0.02f` | 292 | summary>链接宽度。</summary> |
| `Vector4 LinkColor = new(0.5f, 0.6f, 1f, 0.8f)` | 294 | summary>链接颜色。</summary> |
| `int LinksPerTarget = 2` | 296 | summary>每个链接的分支数。</summary> |
| `float PropagationDelay = 0.05f` | 298 | summary>链传播延迟（秒，每个链接的延迟）。</summary> |
| `void AddTarget(Vector3 position)` | 301 | summary>添加目标。</summary> |
| `void ClearTargets()` | 303 | summary>清空目标。</summary> |

#### `YamaEngine.Particles.BeamSegment`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/ParticleBeamSystem.cs:313`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 光束段。渲染管线使用的数据结构。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Start` | 316 | summary>起点位置。</summary> |
| `Vector3 End` | 318 | summary>终点位置。</summary> |
| `float StartWidth` | 320 | summary>起点宽度。</summary> |
| `float EndWidth` | 322 | summary>终点宽度。</summary> |
| `Vector4 StartColor` | 324 | summary>起点颜色。</summary> |
| `Vector4 EndColor` | 326 | summary>终点颜色。</summary> |
| `float UVStart` | 328 | summary>纹理U坐标起点。</summary> |
| `float UVEnd` | 330 | summary>纹理U坐标终点。</summary> |

#### `YamaEngine.Particles.BeamEmitter`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleBeamSystem.cs:340`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 粒子光束发射器。生成和管理光束效果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "BeamEmitter"` | 343 | summary>发射器名称。</summary> |
| `bool Enabled = true` | 345 | summary>是否启用。</summary> |
| `bool IsPlaying` | 347 | summary>是否正在播放。</summary> |
| `BeamEmissionMode EmissionMode = BeamEmissionMode.Target` | 350 | summary>发射模式。</summary> |
| `BeamSource Source = BeamSource.Default` | 353 | summary>光束源。</summary> |
| `BeamTarget Target = new()` | 356 | summary>光束目标。</summary> |
| `readonly BeamParam Param = new()` | 359 | summary>光束参数。</summary> |
| `readonly BeamBranch Branch = new()` | 362 | summary>分支规则。</summary> |
| `readonly BeamTrail Trail = new()` | 365 | summary>拖尾。</summary> |
| `readonly LightningParams Lightning = new()` | 368 | summary>闪电参数。</summary> |
| `readonly ChainLightningParams ChainLightning = new()` | 371 | summary>链状闪电参数。</summary> |
| `readonly List<BeamSegment> Segments = new()` | 374 | summary>当前生成的光束段（供渲染使用）。</summary> |
| `float BeamAge` | 381 | summary>光束当前年龄。</summary> |
| `void Play()` | 384 | summary>开始播放。</summary> |
| `void Stop()` | 394 | summary>停止播放。</summary> |
| `void Pause()` | 402 | summary>暂停。</summary> |
| `void Resume()` | 405 | summary>恢复。</summary> |
| `void Update(float dt)` | 408 | summary>每帧更新光束。</summary> |

#### `YamaEngine.Particles.BeamSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleBeamSystem.cs:809`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 光束系统管理器。管理多个光束发射器的生命周期。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly List<BeamEmitter> Emitters = new()` | 812 | summary>所有活跃的光束发射器。</summary> |
| `BeamEmitter AddEmitter(BeamEmitter emitter)` | 815 | summary>添加光束发射器。</summary> |
| `bool RemoveEmitter(BeamEmitter emitter)` | 822 | summary>移除光束发射器。</summary> |
| `void Update(float dt)` | 825 | summary>每帧更新所有光束。</summary> |
| `List<BeamSegment> GetAllSegments()` | 839 | summary>获取全部光束段（合并所有发射器的段）。</summary> |
| `int TotalSegments` | 848 | summary>总段数。</summary> |

### 源文件 `YamaEngine/Particles/ParticleModules.cs`

该文件 1023 行；下列 22 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`

#### `YamaEngine.Particles.ParticleCurveMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 曲线求值模式。决定 MinMaxCurve 如何在给定归一化时间 t∈[0,1] 处取值。 / /summary>

#### `YamaEngine.Particles.CurveKey`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 49 | summary>归一化时间 [0,1]。</summary> |
| `float Value` | 51 | summary>该时刻的值。</summary> |
| `float InTangent` | 53 | summary>入切线（贝塞尔模式用）。</summary> |
| `float OutTangent` | 55 | summary>出切线（贝塞尔模式用）。</summary> |
| `CurveKey(float time, float value, float inT = 0f, float outT = 0f)` | 57 |  |

#### `YamaEngine.Particles.ParticleCurve`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 粒子参数曲线。支持常量/线性/贝塞尔/双值随机求值，覆盖 FlowVFX 全部曲线模式。 / 该结构可平铺为 GPU 端曲线纹理或结构化缓冲供着色器采样。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ParticleCurveMode Mode = ParticleCurveMode.Constant` | 72 |  |
| `float ConstantValue = 1f` | 73 |  |
| `float MinValue` | 74 |  |
| `float MaxValue = 1f` | 75 |  |
| `List<CurveKey> Keys = new()` | 76 |  |
| `List<CurveKey> KeysMax = new()` | 78 | summary>贝塞尔模式下的第二条曲线（TwoCurves 模式用）。</summary> |
| `ParticleCurve()` | 80 |  |
| `ParticleCurve(float constant)` | 81 |  |
| `ParticleCurve(float min, float max)` | 82 |  |
| `float Evaluate(float t, float randomFactor = 0f)` | 87 | summary> |
| `float[] Bake(int samples = 64)` | 167 | summary> |
| `RHIBuffer UploadToGPU(RHIDevice device, string name)` | 179 | summary>上传烘焙数据到 GPU 结构化缓冲（供着色器采样）。</summary> |

#### `YamaEngine.Particles.ColorCurve`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:199`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / RGBA 四分量曲线（颜色曲线）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ParticleCurve R = new(1f)` | 201 |  |
| `ParticleCurve G = new(1f)` | 202 |  |
| `ParticleCurve B = new(1f)` | 203 |  |
| `ParticleCurve A = new(1f)` | 204 |  |
| `Vector4 Evaluate(float t, float rand = 0f)` | 206 |  |
| `RHIBuffer UploadToGPU(RHIDevice device, string name)` | 210 | summary>烘焙为 RGBA 纹理上传 GPU。</summary> |

#### `YamaEngine.Particles.ParticleSOA`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:245`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：35
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 粒子数据的 SOA（Structure of Arrays）布局。 / 每个属性独立连续存储，相比 AoS（Array of Structures）具有：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Capacity` | 247 |  |
| `Vector3[] Position` | 249 |  |
| `Vector3[] Velocity` | 250 |  |
| `Vector3[] Acceleration` | 251 |  |
| `Vector4[] Color` | 252 |  |
| `Vector4[] BaseColor;   // 起始色（曲线基准）` | 253 |  |
| `Vector2[] Size` | 254 |  |
| `float[] Rotation` | 255 |  |
| `float[] AngularVelocity` | 256 |  |
| `float[] Age` | 257 |  |
| `float[] Lifetime` | 258 |  |
| `float[] Mass` | 259 |  |
| `float[] RandomSeed` | 260 |  |
| `uint[] Flags;          // 位标志：bit0=alive bit1=collided bit2=child` | 261 |  |
| `float[] CameraDistSq` | 262 |  |
| `Vector3[] Positions` | 265 |  |
| `Vector3[] Velocities` | 266 |  |
| `Vector4[] Colors` | 267 |  |
| `Vector2[] Sizes` | 268 |  |
| `float[] Rotations` | 269 |  |
| `float[] Ages` | 270 |  |
| `float[] Lifetimes` | 271 |  |
| `float[] Masses` | 272 |  |
| `float[] Seeds` | 273 |  |
| `int AliveCount` | 279 |  |
| `int AllocateSlot()` | 282 | summary>分配一个空闲槽位（未存活位）。无空闲返回 -1。</summary> |
| `ParticleSOA(int capacity, RHIDevice? device = null)` | 289 |  |
| `void MarkAlive(int i)` | 310 | summary>标记某槽位为存活。</summary> |
| `void MarkDead(int i)` | 311 |  |
| `bool IsAlive(int i)` | 312 |  |
| `void Clear()` | 315 | summary>重置全部数据。</summary> |
| `int RecountAlive()` | 322 | summary>更新存活计数（扫描 Flags）。</summary> |
| `RHIBuffer GetOrCreateGPUBuffer<T>(string name, RHIBufferFlags extraFlags = RHIBufferFlags.None) where T : struct` | 332 | summary>将指定属性数组上传到 GPU 结构化缓冲（按名称缓存）。</summary> |
| `void SyncToGPU(RHICommandList cmd)` | 350 | summary>同步全部 SOA 数据到 GPU 缓冲。</summary> |
| `void Dispose()` | 362 |  |

#### `YamaEngine.Particles.ModuleContext`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:376`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 模块执行上下文。在单次模拟步进中传递给所有模块，包含时间、相机、SOA 数据等。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float DeltaTime` | 378 |  |
| `float ElapsedTime` | 379 |  |
| `Vector3 CameraPosition` | 380 |  |
| `Vector3 EmitterPosition` | 381 |  |
| `Matrix4x4 ViewMatrix` | 382 |  |
| `Matrix4x4 ProjMatrix` | 383 |  |
| `ParticleSOA Data` | 384 |  |
| `ParticleEventQueue Events` | 385 |  |

#### `YamaEngine.Particles.ParticleModuleBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:392`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 粒子模块抽象基类。每个模块负责粒子行为的某个方面。 / 模块按顺序执行（Emitter → Lifetime → Force → Velocity → Color → Size → Collision → SubEmitter）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled = true` | 395 | summary>模块是否启用。</summary> |
| `int ExecutionOrder = 100` | 397 | summary>模块执行优先级（数值小的先执行）。</summary> |
| `abstract string ModuleName` | 399 | summary>模块显示名。</summary> |
| `abstract void Execute(ref ModuleContext ctx)` | 402 | summary>每帧执行模块逻辑。</summary> |
| `virtual void Initialize(RHIDevice device)` | 405 | summary>模块初始化（系统启动时调用一次，可创建 GPU 资源）。</summary> |
| `static void ForEachAlive(ParticleSOA data, Action<int> body)` | 408 | summary>批量遍历存活粒子并执行回调（SIMD 友好写法）。</summary> |

#### `YamaEngine.Particles.EmitterModuleV2`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:422`
- 继承/泛型尾缀：`: ParticleModuleBase`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 发射模块。按速率/脉冲生成粒子，支持多种发射形状。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string ModuleName` | 424 |  |
| `ParticleCurve Rate = new(500f);          // 每秒发射数曲线` | 425 |  |
| `float BurstCount;                        // 脉冲数量` | 426 |  |
| `float BurstInterval;                     // 脉冲间隔` | 427 |  |
| `GPUEmissionShape Shape = GPUEmissionShape.Cone` | 428 |  |
| `float Radius = 1f` | 429 |  |
| `float Angle = 25f` | 430 |  |
| `Vector3 BoxExtents = Vector3.One` | 431 |  |
| `ParticleCurve Speed = new(2f, 5f);        // 初速度（双值随机）` | 432 |  |
| `Vector3 EmissionDirection = Vector3.UnitY` | 433 |  |
| `override void Execute(ref ModuleContext ctx)` | 439 |  |

#### `YamaEngine.Particles.LifetimeModuleV2`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:523`
- 继承/泛型尾缀：`: ParticleModuleBase`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 生命周期模块。管理粒子年龄增长与死亡回收。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string ModuleName` | 525 |  |
| `ParticleCurve Lifetime = new(5f)` | 526 |  |
| `ParticleCurve LifetimeMax = new(8f)` | 527 |  |
| `bool KillOnLifetimeEnd = true` | 528 |  |
| `override void Execute(ref ModuleContext ctx)` | 530 |  |

#### `YamaEngine.Particles.ForceModuleV2`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:553`
- 继承/泛型尾缀：`: ParticleModuleBase`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 力模块。对粒子施加加速度（重力/风/自定义力曲线）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string ModuleName` | 555 |  |
| `ParticleCurve ForceX = new(0f)` | 556 |  |
| `ParticleCurve ForceY = new(-9.81f)` | 557 |  |
| `ParticleCurve ForceZ = new(0f)` | 558 |  |
| `bool UseLocalSpace` | 559 |  |
| `float CurlNoiseStrength` | 560 |  |
| `float CurlNoiseFrequency = 0.5f` | 561 |  |
| `float CurlNoiseSpeed = 0.2f` | 562 |  |
| `override void Execute(ref ModuleContext ctx)` | 564 |  |

#### `YamaEngine.Particles.VelocityModuleV2`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:594`
- 继承/泛型尾缀：`: ParticleModuleBase`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 速度模块。直接设置/缩放速度（覆盖或叠加速度曲线）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string ModuleName` | 596 |  |
| `ParticleCurve VelX = new(0f)` | 597 |  |
| `ParticleCurve VelY = new(0f)` | 598 |  |
| `ParticleCurve VelZ = new(0f)` | 599 |  |
| `float SpeedScale = 1f` | 600 |  |
| `bool Additive; // true=叠加到现有速度，false=直接设置` | 601 |  |
| `override void Execute(ref ModuleContext ctx)` | 603 |  |

#### `YamaEngine.Particles.ColorModuleV2`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:624`
- 继承/泛型尾缀：`: ParticleModuleBase`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 颜色模块。按生命周期曲线插值颜色。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string ModuleName` | 626 |  |
| `ColorCurve ColorOverLifetime = new()` | 627 |  |
| `Vector4 StartColor = new(1, 1, 1, 1)` | 628 |  |
| `Vector4 EndColor = new(1, 1, 1, 0)` | 629 |  |
| `ColorModuleV2()` | 631 |  |
| `override void Execute(ref ModuleContext ctx)` | 641 |  |

#### `YamaEngine.Particles.SizeModuleV2`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:656`
- 继承/泛型尾缀：`: ParticleModuleBase`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 尺寸模块。按生命周期曲线插值粒子尺寸。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string ModuleName` | 658 |  |
| `ParticleCurve SizeX = new(0.2f)` | 659 |  |
| `ParticleCurve SizeY = new(0.2f)` | 660 |  |
| `bool AspectRatioLocked = true` | 661 |  |
| `override void Execute(ref ModuleContext ctx)` | 663 |  |

#### `YamaEngine.Particles.RotationModuleV2`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:680`
- 继承/泛型尾缀：`: ParticleModuleBase`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 旋转模块。管理粒子角速度与朝向。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string ModuleName` | 682 |  |
| `ParticleCurve AngularVelocity = new(0f)` | 683 |  |
| `override void Execute(ref ModuleContext ctx)` | 685 |  |

#### `YamaEngine.Particles.CollisionModuleV2`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:703`
- 继承/泛型尾缀：`: ParticleModuleBase`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 碰撞模块。CPU 端平面/球碰撞检测（GPU 端碰撞见 GPUParticleSystem）。 / 碰撞时生成碰撞事件，可供子发射器消费。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string ModuleName` | 705 |  |
| `float Bounce = 0.5f` | 706 |  |
| `float Friction = 0.1f` | 707 |  |
| `float KillThreshold = 0.05f` | 708 |  |
| `List<GPUColliderData> Colliders = new()` | 709 |  |
| `override void Execute(ref ModuleContext ctx)` | 711 |  |

#### `YamaEngine.Particles.ParticleEventType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:762`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>粒子事件类型。</summary>

#### `YamaEngine.Particles.ParticleEvent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:777`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>单个粒子事件记录。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ParticleEventType Type` | 779 |  |
| `int ParticleIndex` | 780 |  |
| `Vector3 Position` | 781 |  |
| `Vector3 Velocity` | 782 |  |
| `Vector3 CollisionNormal` | 783 |  |
| `Vector3 Normal` | 784 |  |
| `float Speed` | 785 |  |
| `uint UserData` | 786 |  |
| `delegate void ParticleEventHandler(in ParticleEvent evt)` | 790 | summary>事件处理器委托。</summary> |

#### `YamaEngine.Particles.ParticleEventQueue`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:795`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 粒子事件队列。模块执行期间产生的事件入队，帧末统一派发给订阅者。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Enqueue(ParticleEventType type, int index, Vector3 pos)` | 801 | summary>入队一个事件。</summary> |
| `void Enqueue(ParticleEventReal evt)` | 807 | summary>入队一个完整事件记录（来自 Real 模拟器的事件结构）。</summary> |
| `int Count` | 827 | summary>当前帧已排队事件数量。</summary> |
| `void Clear()` | 830 | summary>清空所有排队事件。</summary> |
| `void Subscribe(ParticleEventType type, ParticleEventHandler handler)` | 833 | summary>订阅某类事件。</summary> |
| `void Dispatch()` | 844 | summary>派发所有排队事件给订阅者。</summary> |
| `IReadOnlyList<ParticleEvent> Events` | 855 | summary>获取本帧全部事件（供子发射器消费）。</summary> |

#### `YamaEngine.Particles.SubEmitterTrigger`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:863`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary>子发射器触发时机。</summary>

#### `YamaEngine.Particles.SubEmitterDesc`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:876`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 子发射器描述。在特定事件发生时派生新粒子，可继承父粒子状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "SubEmitter"` | 878 |  |
| `SubEmitterTrigger Trigger = SubEmitterTrigger.OnDeath` | 879 |  |
| `int SpawnCount = 5` | 880 |  |
| `bool InheritVelocity = true` | 881 |  |
| `float InheritedVelocityScale = 0.5f` | 882 |  |
| `bool InheritPosition = true` | 883 |  |
| `bool InheritColor = false` | 884 |  |
| `GPUEmissionShape Shape = GPUEmissionShape.Sphere` | 885 |  |
| `float Radius = 0.2f` | 886 |  |
| `ParticleCurve Speed = new(1f, 3f)` | 887 |  |
| `ParticleCurve Lifetime = new(1f, 2f)` | 888 |  |
| `Vector4 Color = new(1, 1, 1, 1)` | 889 |  |
| `Vector3 EmissionDirection = Vector3.UnitY` | 890 |  |

#### `YamaEngine.Particles.SubEmitterModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:896`
- 继承/泛型尾缀：`: ParticleModuleBase`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 子发射器模块。监听事件队列，在触发时机生成子粒子。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string ModuleName` | 898 |  |
| `readonly List<SubEmitterDesc> SubEmitters = new()` | 899 |  |
| `override void Execute(ref ModuleContext ctx)` | 902 |  |

#### `YamaEngine.Particles.ParticleModulePipeline`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleModules.cs:966`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`
- 源码注释摘要：summary> / 粒子模块管线。管理一组模块的注册、排序与顺序执行。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ParticleSOA? Data` | 971 |  |
| `IReadOnlyList<ParticleModuleBase> Modules` | 972 |  |
| `ParticleEventQueue Events` | 973 |  |
| `void AddModule(ParticleModuleBase module)` | 976 | summary>添加模块。</summary> |
| `T GetOrAdd<T>() where T : ParticleModuleBase, new()` | 983 | summary>获取或添加指定类型的模块（单例）。</summary> |
| `void Initialize(RHIDevice device, int maxParticles)` | 993 | summary>初始化管线与 SOA 数据。</summary> |
| `void Update(float dt, Vector3 cameraPos, Vector3 emitterPos, Matrix4x4 view, Matrix4x4 proj)` | 1000 | summary>每帧执行全部模块。</summary> |
| `void Clear()` | 1021 | summary>清空全部粒子。</summary> |

### 源文件 `YamaEngine/Particles/ParticleSystem.cs`

该文件 468 行；下列 17 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.VFX`

#### `YamaEngine.Particles.ParticleSimulationSpace`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:8`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`

#### `YamaEngine.Particles.ParticleSortMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`

#### `YamaEngine.Particles.MinMaxCurve`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Constant` | 23 |  |
| `float Min` | 24 |  |
| `float Max` | 25 |  |
| `bool IsTwoValues` | 26 |  |
| `bool IsCurve` | 27 |  |
| `MinMaxCurve(float value)` | 29 |  |
| `MinMaxCurve(float min, float max)` | 38 |  |
| `float Evaluate(float t, float random)` | 47 |  |
| `static implicit operator MinMaxCurve(float v)` | 53 |  |

#### `YamaEngine.Particles.Particle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 58 |  |
| `Vector3 Velocity` | 59 |  |
| `Vector3 Acceleration` | 60 |  |
| `Quaternion Rotation` | 61 |  |
| `float AngularVelocity` | 62 |  |
| `Vector2 Size` | 63 |  |
| `Vector4 Color` | 64 |  |
| `float Age` | 65 |  |
| `float Lifetime` | 66 |  |
| `float RandomSeed` | 67 |  |
| `bool IsAlive` | 68 |  |
| `float CameraDistance` | 69 |  |

#### `YamaEngine.Particles.EmissionModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled = true` | 74 |  |
| `float RateOverTime = 10f` | 75 |  |
| `float RateOverDistance = 0f` | 76 |  |
| `int BurstCount` | 77 |  |
| `List<ParticleBurst> Bursts = new()` | 78 |  |
| `float TimeAccumulator` | 79 |  |
| `float DistanceAccumulator` | 80 |  |

#### `YamaEngine.Particles.ParticleBurst`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 85 |  |
| `int MinCount = 10` | 86 |  |
| `int MaxCount = 30` | 87 |  |
| `int Cycles = 1` | 88 |  |
| `float Interval = 1f` | 89 |  |
| `float Probability = 1f` | 90 |  |
| `bool ShouldFire(float systemAge)` | 93 |  |
| `int GetCount()` | 104 |  |

#### `YamaEngine.Particles.ShapeModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Particles`

#### `YamaEngine.Particles.ShapeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShapeType Shape = ShapeType.Cone` | 113 |  |
| `float Radius = 1f` | 114 |  |
| `float Angle = 25f` | 115 |  |
| `Vector3 Position = Vector3.Zero` | 116 |  |
| `Quaternion Rotation = Quaternion.Identity` | 117 |  |
| `Vector3 Scale = Vector3.One` | 118 |  |
| `bool RandomDirection` | 119 |  |
| `float SpherifyDirection` | 120 |  |
| `float RandomPositionAmount` | 121 |  |
| `float BoxThickness = 0f` | 122 |  |
| `void Emit(out Vector3 pos, out Vector3 dir)` | 124 |  |

#### `YamaEngine.Particles.ForceModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:173`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 175 |  |
| `MinMaxCurve X = new(0)` | 176 |  |
| `MinMaxCurve Y = new(-9.81f)` | 177 |  |
| `MinMaxCurve Z = new(0)` | 178 |  |
| `float Randomness` | 179 |  |

#### `YamaEngine.Particles.VelocityModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:185`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled = true` | 187 |  |
| `MinMaxCurve Y = new(0f)` | 188 |  |

#### `YamaEngine.Particles.RotationModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:192`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 194 |  |
| `MinMaxCurve AngularVelocity = new(0f)` | 195 |  |

#### `YamaEngine.Particles.SizeModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:199`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 201 |  |
| `MinMaxCurve SizeX = new(1f)` | 202 |  |
| `MinMaxCurve SizeY = new(1f)` | 203 |  |

#### `YamaEngine.Particles.ColorModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:207`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 209 |  |
| `Vector4 StartColor = new(1, 1, 1, 1)` | 210 |  |

#### `YamaEngine.Particles.LifetimeModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:214`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MinMaxCurve Lifetime = new(5f)` | 216 |  |

#### `YamaEngine.Particles.RendererModule`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:220`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string MaterialName = "DefaultParticle"` | 222 |  |
| `Vector4 TintColor = new(1, 1, 1, 1)` | 223 |  |
| `ParticleSortMode SortMode = ParticleSortMode.Distance` | 224 |  |
| `float SoftParticlesDistance = 1f` | 225 |  |
| `bool CastsShadows` | 226 |  |

#### `YamaEngine.Particles.ParticleSystemCore`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:229`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：35
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "ParticleSystem"` | 231 |  |
| `Guid Id = Guid.NewGuid()` | 232 |  |
| `bool Enabled = true` | 233 |  |
| `bool IsPlaying` | 234 |  |
| `bool Looping = true` | 235 |  |
| `float Duration = 5f` | 236 |  |
| `float Age` | 237 |  |
| `int MaxParticles = 1000` | 238 |  |
| `ParticleSimulationSpace SimulationSpace = ParticleSimulationSpace.World` | 239 |  |
| `bool UseUnscaledTime` | 240 |  |
| `bool AutoDestroy` | 241 |  |
| `readonly EmissionModule Emission = new()` | 243 |  |
| `readonly ShapeModule Shape = new()` | 244 |  |
| `readonly VelocityModule VelocityOverLifetime = new()` | 245 |  |
| `readonly ForceModule ForceModule = new()` | 246 |  |
| `readonly SizeModule SizeModule = new()` | 247 |  |
| `readonly ColorModule ColorModule = new()` | 248 |  |
| `readonly RotationModule RotationModule = new()` | 249 |  |
| `readonly LifetimeModule LifetimeModule = new()` | 250 |  |
| `readonly CollisionModule Collision = new()` | 251 |  |
| `readonly RendererModule Renderer = new()` | 252 |  |
| `int AliveCount` | 258 |  |
| `int ParticleCapacity` | 259 |  |
| `bool IsEmitting` | 260 |  |
| `ParticleSystemCore()` | 262 |  |
| `void Play()` | 269 |  |
| `void Stop(bool clear = true)` | 275 |  |
| `void Pause()` | 281 |  |
| `void Resume()` | 282 |  |
| `void Clear()` | 284 |  |
| `void Emit(int count, Vector3? position = null)` | 292 |  |
| `void Update(float dt, Vector3 cameraPos)` | 329 |  |
| `Particle[] GetParticles()` | 408 |  |
| `int GetAliveParticleIndices(List<int> indices)` | 410 |  |
| `void SetPosition(Vector3 position)` | 418 |  |

#### `YamaEngine.Particles.ParticleEffect`

- 类别：`public class`
- 声明位置：`YamaEngine/Particles/ParticleSystem.cs:421`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Particles`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "ParticleEffect"` | 423 |  |
| `Guid Id = Guid.NewGuid()` | 424 |  |
| `Vector3 Position` | 425 |  |
| `Quaternion Rotation = Quaternion.Identity` | 426 |  |
| `Vector3 Scale = Vector3.One` | 427 |  |
| `readonly List<ParticleSystemCore> Systems = new()` | 428 |  |
| `float Duration = 5f` | 429 |  |
| `float Age` | 430 |  |
| `bool IsPlaying` | 431 |  |
| `bool Looping = true` | 432 |  |
| `void Play()` | 434 |  |
| `void Stop()` | 441 |  |
| `void Update(float dt, Vector3 cameraPos)` | 447 |  |
| `int TotalAlive` | 458 |  |

