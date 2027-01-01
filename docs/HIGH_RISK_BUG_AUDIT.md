# 高危 Bug 深度挖掘台账（r12，2026-12-31）

> 方法：先加**红队回归断言**（只加断言、不改实现），用三平台 CI 把失败项逼出来作为证据，
> 再逐个修根因、断言转为长期回归保护，最后用 `scripts/high_risk_audit.py --gate`
> 把「防护是否被回退」变成持续门禁。本文所有红灯均有 CI 注解可查。

## 一、被挖掘并修复的高危项

| ID | 高危点 | 影响 | 根因 | 修复 | 回归断言 |
|---|---|---|---|---|---|
| HR-A | BSP 退化平面（最严重） | 迭代布尔 / `Batch` / 管道多步 diff 产出非流形实体，严格模式静默拒绝或污染下游 | 内核刻意保留的零面积扇形面进入 BSP 输入；`YMPlane.FromPoints` 对共线三点得 `Normal=Zero`，`SignedDistance` 恒 0 → 全部顶点判 Coplanar → 树塌成一层 → `ClipTo/Invert` 语义崩坏 | `YMBspNode.Build` 跳过零法线多边形并选首个有效分割面；`YMBoolean.ToPolygons` **仅在布尔输入侧**过滤退化三角形（网格本体/导出链不变，输出仍由 `YMRepair.Clean` 收敛） | `HR-6 Batch sequential union stays watertight` |
| HR-B | GPU 合批器嵌套裁剪 | 与软件光栅后端行为不一致，GPU 路径内容越出裁剪域 | `UIRenderBatcher.PopClip` 直接 `_hasClip=false`，不恢复父裁剪域（软件光栅用 `_clips` 栈正确恢复） | `_clipStack` 栈式恢复，`Compile` 每帧清空 | `HR-1 nested clip pop restores parent clip` |
| HR-C | GPU 合批器嵌套透明度 | 层叠半透明控件透明度丢失 | `PopOpacity` 直接 `_opacity=1f` | `_opacityStack` 栈式恢复 | `HR-2 nested opacity pop restores parent opacity` |
| HR-D | 字体标称字号除零 | 自定义 `IUIFontProvider.NominalSize=0` → `scale=Infinity` → GPU 顶点缓冲被非有限值污染 | `scale = size / font.NominalSize` 无有限性检查 | `nominal > 1e-6f` 判定、`scale` 有限性终检，退化 1:1 | `HR-3 zero nominal-size font provider yields finite GPU vertices` |
| HR-F | GLB 导入展开顶点未焊点 | `yama model import *.glb` 得到 boundary=1434 的非水密网格，严格模式拒绝 | GLB 导出按三角形展开顶点（flat normal），`YMGlb.Inspect` 直接按索引重建 `YMMesh`，共享顶点边配对全部失效 | 回读时 `rm.Weld(1e-5, false).EnsureOutward()` 合并位置重合顶点、保留零面积扇形面；float 量化容差 1e-5 | xUnit `ImportRoundTrip` + CLI `import *.glb` 门禁 |
| HR-G | 帧回放二次 shade | UI 帧录制-回放-再录制不保真，半透明层颜色逐次衰减 | 回放若经 `UIRenderList` 公共绘制方法追加，会再次 `Shade` 应用当前透明度栈 | `UIFrameReplay.Emit` 直接 `Commands.Add(c)` 追加已定稿命令；裁剪/透明度栈由后端执行时自维护 | `HR-13 capture-replay-capture is byte-identical` |
| HR-H | 增量凸包初始四面体绕向不一致 | `sphere(1) \| hull()` 产出 flipped=3 的非水密壳，管道严格模式直接回滚 | `AddTetra` 用四面体**顶点 d** 作内部参考点，而 d 落在含 d 的三个面上（`Dot=0`），这三面朝向无法判定，导致 3 条边绕向不一致 | 改用四面体**重心** `(a+b+c+d)/4` 作内部参考点统一朝外 | `HR-27 sphere-point convex hull is watertight with consistent winding` + CLI `sphere(1) \| hull()` 门禁 |
| HR-I | 倒角边平面索引 -1 越界 | `box(2,2,2) \| chamfer(0.25)` 抛 `IndexOutOfRange`，管道回滚 | `edgePlanes` 中仅被单三角形引用或同平面共享的边 `Item2` 保持 -1，消费端未过滤就 `planes[-1]` | `if (a == b \|\| b < 0) continue` | CLI `chamfer` 门禁 + `HR-29` 退化断言 |
| HR-J | 抽壳壳层场绕向不一致 | `sphere(1) \| shell(0.4)` 被水密检查拒绝 | 对 `\|SDF\|-t/2` 的"正-负-正"壳层场直接取等值面，SurfaceNets 的 `Quad` 绕向判定基于 `v000` 符号，只适用于单界面内负外正场；Python 复现实测 `flipped=1136` | 改为两次单界面提取（外壁 `sd=0`、内壁 `sd=-t` 翻转绕向）后合并；广义绕数符号订正为 `+4π` 判内部 | `HR-30/32` + CLI `shell` 门禁 |
| HR-K | 帧 JSON 录制未净化非有限值 | 命令流含 NaN/Infinity 时 `UIFrameReplay.Capture` 抛异常或污染 JSON/GPU 顶点缓冲 | System.Text.Json 不允许非有限数，而 `UIRenderList` 允许任意 float 坐标 | 序列化边界 `Fin(float)` 归零非有限值，回放端 `Num/GetRect/GetPoint` 同步净化 | `HR-34 non-finite command fields sanitized` |
| HR-L | 落空 PointerDown 残留旧指针捕获 | 同一 pointerId 先被捕获，再在控件树外按下后移动指针，`Hovered` 仍是旧捕获元素（"粘住"），输入状态泄漏 | `UIInputRouter.PointerDown` 只在命中时写 `_captures`，落空分支不清理；`PointerMove` 的 `Target` 优先返回捕获元素 | 落空分支 `_captures.Remove(e.PointerId)` | `HR-41 missed PointerDown clears stale capture` + 240 步输入 fuzz |
| HR-M | 多连通分量绕向传播缺口 | `-sphere(0.6) & box(1.2,1.2,1.2)`（盒减球，外表面 + 内腔表面两个不连通分量）产出 `flipped=152` 的非水密壳 | `YMOrientation.Orient` 只从三角形 0 起一次 BFS，其余连通分量完全没被传播绕向 | 外层 `for (start=0..n-1)` 对每个未访问分量各起一轮 BFS | `HR-36` 十组组合表达式 + CLI `sdf` 门禁 |
| HR-N | 非有限 SDF 采样污染网格 | 场委托返回 NaN/Inf 时符号判定与零交点插值 `t=v[a]/(v[a]-v[b])` 产出 NaN 顶点，污染 Weld 哈希键与 GPU 顶点缓冲 | `YMSurfaceNets.Generate` 直接把 `field(p)` 存入采样数组，无净化 | 采样边界净化：NaN/+Inf → `+1e6`（外部），-Inf → `-1e6`（内部），保证有限值与确定符号 | `HR-43 NaN/Inf field samples sanitized` + xUnit 顶点有限性 |
| HR-E | 相机 Fov 非法值 | `Fov=0/π` → `Tan→0`、`fl→Infinity` → Infinity 屏幕坐标进入绘制命令 | `Fov` 是 public 字段，`Project` 未钳制 | 钳制到 [1°,179°]，`tan` 近零返回 false，投影结果有限性终检 | `HR-4 camera Fov=0 does not emit infinite screen coordinates` |

**证据链**（三平台一致）：
- 红队轮 `94c3e643`：`YamaModel.Demo` 报 `HR-6 Batch sequential union stays watertight` 失败
  （同时暴露 `analysis topology invariants` 断言把「带空腔实体的 2 个连通壳」误设成单连通）。
- 修复 HR-A 后 `1ecaaf6f`：`YamaModel.Demo` 通过，`YamaUI.Demo` 暴露
  `HR-1 / HR-2 / HR-3 / HR-4` 四项全红。
- 修复 HR-B..E 后 `98d4f651`：三平台门禁全绿，9 项红队断言转为长期回归保护。
- r15 `04166276`：CLI 门禁新增 `import *.glb` 后三平台一致报 boundary=1434（HR-F）；
  `d5edcda6` 焊点修复后全绿。r16 新增帧回放能力时按同样方法先加保真断言，
  直接追加命令避免 HR-G 的二次 shade。

## 二、同时修正的口径/公式问题

- `YMAnalysis.Genus` 由 `2-χ)/2`（仅单连通）改为 `2C-χ)/2`（多连通壳）。
  带空腔实体 `box - inner box` 是 2 个不连通壳、Euler=4、genus=0；原公式会得负值。
- `YamaModel.Demo` 的拓扑断言按真实拓扑订正为 `Components==2 && EulerCharacteristic==4 && Genus==0`。
- `YMRepair.Clean` 幂等化（r12b）：焊点不删面，已闭合网格不再跑 T-junction 消除。

## 三、审计确认「无 bug」的对照项（保留为回归保护）

| ID | 检查 | 结论 |
|---|---|---|
| HR-5 | `YMBoolean.Xor` 交叠 box | 水密性通过 |
| HR-7 | 截断 GLB（12 字节头、声称 length=12） | `Inspect` 返回 `Valid=false` 且不抛异常 |
| HR-8 | 畸形 3MF（64 字节零填充） | `Inspect` 返回 `Valid=false` 且不抛异常 |
| HR-9 | 零累积顶点法线 | `Normalized` 对 `l<1e-15` 返回 `Zero`，不向 GPU 缓冲注入 NaN |

## 四、持续化：静态守卫

`python3 scripts/high_risk_audit.py --gate` 扫描源码，检查两类规则（当前 79 条）：

- **危险模式黑名单**：已修复实现不得回退（如 Pop 分支重新出现 `_hasClip = false` / `_opacity = 1f`、
  合批器重新出现无保护的 `size / font.NominalSize`、BSP 输入失去退化面过滤）。
- **防护白名单**：关键防护代码必须存在（`_clipStack`、`_opacityStack`、Fov 钳制常量、
  `YMBspNode.Build` 的 `Normal.LengthSquared` 判定、`Inspect` 的异常兜底）。

输出 `high_risk_audit.json`（规则名 + 结论），任一规则失败即非 0 退出；
已接入 `.github/workflows/build.yml` 三平台门禁。

## 五、审计边界

- 本轮是「红队断言 + 静态模式守卫」，不是形式化验证；未覆盖的是
  **自交实体的 BSP 行为**与 **L4 证据包归档**（不是 GPU 渲染本身——Vulkan 三角形早已真机出图，
  见 `docs/GPU_RENDERING_STATUS.md`）。
- r23 已知边界（如实标注，非缺陷）：`3e751046` 前置 D43 显示病态阶跃场净化后
  `finite=True wt=False flip=17 bnd=40 nonman=1 vol=1.764 tris=1330`。HR-N 净化只承诺
  "采样值有限化、顶点缓冲不被 NaN 污染"；带极值阶跃/符号突变的病态场仍可产出
  开放/非流形等值面，这是 SurfaceNets 的既有边界。良态场（表达式前端 / Shell）
  的水密性由 HR-36 / HR-44 与 CLI 门禁保证，二者不互相替代。
- r23 诊断证据：`7d0731d9` 编译修复后 `YamaModel.Demo` 报 HR-43 失败，
  `d739467c` 前置 DIAG 显示 `finite=True wt=False flipped=0 boundary=72 vol=0.425`。
  根因不是净化 bug：红队脏场让 -Inf 区域贴到采样盒边界，等值面被**采样域截断**
  必然开放（SurfaceNets 的 Quad 需要 4 个相邻 cell，边界外 cell 为 -1 被丢弃）。
  修为"非有限值只出现在盒内部、场在边界全为正"的红队输入，并把该前提登记为
  `YMSurfaceNets.Generate` 的调用契约（与 `YMMeshOps2.Shell` 的 pad 设计一致）。
- r23 能力：`YMSdfReport`（表达式指纹 + 网格内容指纹 + 校验结论的结构化 JSON，
  `--report` CLI 出口与门禁字段校验），`YamaModel.Demo` Round13 / xUnit 26 组，
  门禁 24 命令 / 23 产物，守卫 79 条。红队挖出 HR-N（非有限场采样污染）并修复。
- r22 输入路由 fuzz 证据：`4d2c1a23` 三平台一致报 HR-41 失败（前一轮
  `4a4db9c2` 先修了 HR-M 才让 UI 自检跑到该断言），由此定位 HR-L。
- r22 诊断链：`190c0ff2` 报 HR-36 失败 → `9d8179d0` 加逐项输出但被注解
  600 字符截断 → `f4252bdb` 前置 DIAGFAIL 定位到唯一失败项
  `-sphere(0.6) & box(1.2,1.2,1.2)`（`flipped=152`，boundary/nonmanifold=0），
  由此挖出 HR-M（Orient 只覆盖首个连通分量）；修复后该断言转为长期回归保护。
- r22 新增 `YMSdfExpr`（SDF 表达式前端：递归下降 + 长度/深度/数值守卫）与
  `YamaUI.Demo` 输入路由确定性 fuzz（240 步随机指针/键盘/滚轮/捕获事件，HR-39/40/41）；
  门禁 23 命令 / 21 产物，守卫 79 条。表达式求值结果仍是**采样等值面近似**，
  不是精确 B-rep；畸形表达式由 `YMSdfExprException` 回滚，不伪造网格。
- r21 红队证据链（每次红灯都由三平台 CI 一致复现）：
  `69d19b3d` 暴露 HR-I / HR-J → `78a01f5f` 修复后 CLI 全绿但 `YamaModel.Demo`
  报 HR-30 体积契约失败（抽壳语义为两侧对称偏移，外壁反而变大）→
  `d8cc8f81` 改为标准"向内抽壳"后 `YamaModel.Demo` 全绿，`YamaUI.Demo` 暴露 HR-K
  （fuzz 注入 NaN 的 HR-34 红灯）→ 序列化边界净化后收口。
- r21 新增 `YMMeshOps2`（凸体边倒角 / SDF 抽壳）与管道 `chamfer/shell`，
  并引入 `YamaUI.Demo` 确定性 fuzz 红队（120 帧随机命令流 + 非有限数值注入，HR-33/34）；
  门禁 20 命令 / 18 产物，守卫 79 条。倒角仅适用于凸闭合网格，抽壳是等值面近似
  （不保留原拓扑），这两条精度边界是设计而非缺陷，不得被文档夸大成精确 B-rep。
- r20 `1392b57f` 三平台一致红灯：`model eval "sphere(1) | hull()"` 报
  "rejected by watertight check after hull"（HR-H）。Python 复现算法定位到
  初始四面体用顶点 d 作内部参考点时 flipped=3，改用重心后 flipped=0、体积
  与原球网格吻合；`YamaModel.Demo` 加 HR-27 专项回归。
- r20 新增 `YMMeshOps`（镜像 / 阵列 / 居中 / 增量凸包）与管道 `mirror/array/hull/center`；
  红队断言 HR-21..26 覆盖双镜像还原、阵列多壳、凸包幂等与包络、NaN/Infinity 过滤、
  共面/空/null 退化、管道端到端；门禁 18 命令 / 16 产物，守卫 54 条。
- r19 起几何侧新增 `YMFingerprint`（顶点集/三角环规范化后 SHA256）与 `YMPipeLog`
  （完整管道脚本序列 + 逐步重放指纹比对）；门禁直接断言"日志最终指纹 == 直接求值指纹"，
  防止重放路径与求值路径漂移。
- r18 起帧回放已能经 `UIFrameReplay.RenderToPpm` 离线渲染出像素帧（HR-15/16 断言守护），
  并新增 `UIFrameDiff` 命令流差分（HR-17）；二者与「命令流字节保真」是互补的三层观察面，
  像素出图不替代命令流保真，命令流保真也不声称像素级等价。
- 零面积扇形面是刻意保留的设计契约（承载 T-junction 子边配对）；
  HR-A 的修复**只在布尔输入侧**过滤，导出/渲染/往返链一条都没动。
