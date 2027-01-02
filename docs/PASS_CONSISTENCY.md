# 三表一致性台账

由 `scripts/pass_consistency_gate.py` 静态复算，与 `YamaEngine/Rendering/WorldPassConsistency.cs` 的运行时审计同口径。

- 布局表纹理 / 图声明资源 / 绑定引用：**14 / 16 / 14**
- 同名共享 14，布局侧专有 0，图声明侧专有 2
- Pass 配对 9/9，实际差异 **8** 条，契约登记 8 条
- 未登记 0 / 陈旧 0 / 格式漂移 0 / 孤儿 0 / 分区漂移 0

## 按类别

- ReadOnlyInBinding: 1
- ReadOnlyInGraph: 4
- WriteOnlyInBinding: 1
- WriteOnlyInGraph: 2
- AccessMismatch: 0

## 差异收敛清单（每条均已在契约中登记原因）

| Pass | 类别 | 资源 | 原因 |
| --- | --- | --- | --- |
| Shadow Map | WriteOnlyInGraph | ShadowAtlas | ShadowAtlas 是图侧逻辑阴影图集（2048² 固定尺寸），布局表未分配，命令侧以 DepthBuffer_ZPre 复用替代。 |
| GeometryBuffer | ReadOnlyInGraph | DepthBuffer_ZPre | 图声明 GBuffer 读 ZPrepass 深度做早期深度复用；命令侧只绑定主深度 DSV，未绑定该 SRV。 |
| Deferred Lighting | ReadOnlyInBinding | DepthBuffer | 延迟光照把主深度作为第 4 个 SRV；图声明未列该输入。 |
| Deferred Lighting | ReadOnlyInGraph | GeometryBuffer_MotionVectors | 图声明为运动模糊/时序累积预留运动矢量输入；绑定表 5 个 SRV 已用满根签名表，暂未绑定。 |
| Deferred Lighting | ReadOnlyInGraph | ShadowAtlas | 图声明光照读取阴影图集；绑定表当前 5 个 SRV 中无阴影输入，属未收敛的逻辑依赖。 |
| UI Composite | ReadOnlyInGraph | SceneColor_LDR | 图声明 UI 读 LDR 后写后台缓冲；命令侧把 LDR 作为 RTV 写入。 |
| UI Composite | WriteOnlyInBinding | SceneColor_LDR | UI 命令侧写 LDR 作为最终颜色目标；图声明把 BackBuffer 作为写目标。 |
| UI Composite | WriteOnlyInGraph | BackBuffer | BackBuffer 是图侧导入的外部呈现目标，布局表不分配；命令侧写到 SceneColor_LDR。 |

## 判定

门禁：`PASS`
