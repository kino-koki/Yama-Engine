# 三表一致性台账

由 `scripts/pass_consistency_gate.py` 静态复算，与 `YamaEngine/Rendering/WorldPassConsistency.cs` 的运行时审计同口径。

- 布局表纹理 / 图声明资源 / 绑定引用：**14 / 13 / 14**
- 同名共享 11，布局侧专有 3，图声明侧专有 2
- Pass 配对 9/9，实际差异 **23** 条，契约登记 23 条
- 未登记 0 / 陈旧 0 / 格式漂移 0 / 孤儿 0 / 分区漂移 0

## 按类别

- ReadOnlyInBinding: 8
- ReadOnlyInGraph: 7
- WriteOnlyInBinding: 4
- WriteOnlyInGraph: 2
- AccessMismatch: 2

## 差异收敛清单（每条均已在契约中登记原因）

| Pass | 类别 | 资源 | 原因 |
| --- | --- | --- | --- |
| Z-Prepass | ReadOnlyInBinding | DepthBuffer_ZPre | 纯深度 Pass 把 DSV 同时登记为读集合；图声明只写不读，属 DSV 双角色口径差异。 |
| Shadow Map | WriteOnlyInBinding | DepthBuffer_ZPre | 级联阴影复用 ZPrepass 的深度 PSO 与 DSV，命令侧写回同一深度纹理；图声明走独立 ShadowAtlas。 |
| Shadow Map | WriteOnlyInGraph | ShadowAtlas | ShadowAtlas 是图侧逻辑阴影图集（2048² 固定尺寸），布局表未分配，命令侧以 DepthBuffer_ZPre 复用替代。 |
| GeometryBuffer | ReadOnlyInBinding | DepthBuffer | GBuffer 把主深度 DSV 计入读集合；图声明读的是 ZPrepass 深度，两者是不同深度资源口径。 |
| GeometryBuffer | ReadOnlyInGraph | DepthBuffer_ZPre | 图声明 GBuffer 读 ZPrepass 深度做早期深度复用；命令侧只绑定主深度 DSV，未绑定该 SRV。 |
| SSAO | ReadOnlyInBinding | DepthBuffer_ZPre | SSAO compute 输入取 ZPrepass 深度（高精度 D32）；图声明取主深度 DepthBuffer。 |
| SSAO | ReadOnlyInGraph | DepthBuffer | 图声明 SSAO 读取主深度；命令侧实际绑定 DepthBuffer_ZPre 作为 SRV。 |
| SSAO | AccessMismatch | SSAO_Output | 图声明按默认 RenderTarget 写 SSAO_Output；命令侧是 compute UAV 写（应为 ShaderWrite），图编译屏障状态按 RT 处理。 |
| Deferred Lighting | ReadOnlyInBinding | DepthBuffer | 延迟光照把主深度作为第 4 个 SRV；图声明未列该输入。 |
| Deferred Lighting | ReadOnlyInGraph | GeometryBuffer_MotionVectors | 图声明为运动模糊/时序累积预留运动矢量输入；绑定表 5 个 SRV 已用满根签名表，暂未绑定。 |
| Deferred Lighting | ReadOnlyInGraph | ShadowAtlas | 图声明光照读取阴影图集；绑定表当前 5 个 SRV 中无阴影输入，属未收敛的逻辑依赖。 |
| Deferred Lighting | AccessMismatch | Lighting_Output | 图声明按默认 RenderTarget 写 Lighting_Output；命令侧是 compute UAV 写（应为 ShaderWrite），图编译屏障状态按 RT 处理。 |
| Forward Pass | WriteOnlyInBinding | DepthBuffer | 前向 Pass 的 DSV 被计入写集合（OM 绑定口径）；图声明只把深度列为读，不写。 |
| Translucency | WriteOnlyInBinding | DepthBuffer | 半透明 Pass 同样把只读 DSV 计入写集合；图声明不写深度。 |
| Post Process | ReadOnlyInBinding | PostProcess_Bloom | 后处理链绑定 Bloom 中间纹理；这是布局表专有的瞬态资源，图声明表未收录。 |
| Post Process | ReadOnlyInBinding | PostProcess_HalfRes | 后处理链绑定半分辨率中间纹理；布局表专有，图声明表未收录。 |
| Post Process | ReadOnlyInBinding | PostProcess_Temp | 后处理链绑定临时中转纹理；布局表专有，图声明表未收录。 |
| Post Process | ReadOnlyInGraph | GeometryBuffer_MotionVectors | 图声明为运动模糊读取运动矢量；绑定表的 4 个 SRV 是 HDR + 三张后处理中间纹理。 |
| Post Process | ReadOnlyInGraph | Translucency_Output | 图声明后处理合成读取半透明输出；绑定表未列该 SRV。 |
| UI Composite | ReadOnlyInBinding | Translucency_Output | UI 合成命令侧把半透明输出作为 SRV；图声明读的是最终 LDR。 |
| UI Composite | ReadOnlyInGraph | SceneColor_LDR | 图声明 UI 读 LDR 后写后台缓冲；命令侧把 LDR 作为 RTV 写入。 |
| UI Composite | WriteOnlyInBinding | SceneColor_LDR | UI 命令侧写 LDR 作为最终颜色目标；图声明把 BackBuffer 作为写目标。 |
| UI Composite | WriteOnlyInGraph | BackBuffer | BackBuffer 是图侧导入的外部呈现目标，布局表不分配；命令侧写到 SceneColor_LDR。 |

## 判定

门禁：`PASS`
