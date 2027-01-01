# Yama Console：与命令契约同源的真实 UI 操作界面

`YamaEditor/Console/` 把契约层的命令体系搬进自研 YamaUI，
做成可交互的操作台，并把每个 token 接到 Yama 已有的底层引擎上。
入口：`dotnet run --project YamaEditor -- console`（三平台 CI 门禁步骤）。

## 设计要点

- **token 同源**：`TuanTokenLexer.Subcommands` 与 `subcommand.py` 的 `SUBCOMMANDS`
  逐项一致（13 个）；`--frames` / `--tick` / `--action` / `--params` 的词法与
  `build_parser()` 同口径，缺值、未知选项、非法数值一律 fail-closed 并回可用清单。
  `TuanContract.Verify()` 在启动时读 `contract.json` 与 `yama_actions.json` 做运行时同源校验，
  不一致则拒绝启动，不靠文档口头声明。
- **界面是真实控件树**：`UIPanel(UIDockLayout)` + `UIMenuBar` + 13 个 `UIButton`（`UIWrapLayout`）
  + `UITextBox` + 两个 `UIListBox` + `UISlider` + `UI3DViewport` + 状态栏，全部来自 YamaUI，
  零 NuGet / 零 XAML / 零原生窗口库。
- **事件走真实路由**：点击与键盘输入都通过 `UIInputRouter.PointerDown/Up`、
  `TextInput`、`KeyDown` 进入 `UIGestureRecognizer` → `Click` → `UICommandRegistry`
  → `ConsoleDispatcher`，不是直接调方法。Enter 由 `UITextBox` 消费后经新增的
  `Submitted` 事件提交（框架原有 Enter 会阻断冒泡），Escape 清空输入走根元素路由。
- **动作真跑引擎**：`ConsoleDispatcher` 与 `yama_bridge.invoke` 同构
  （`ok / action / result / source / read_only / elapsed_ms`），但不返回意图字符串，
  而是落到 `YrPhysicsPipeline`、`YMPipeWorkspace`、`UIModelDocument`、
  `UIFrameReplay` 与契约锁文件。
- **可观察面**：每次交互录制一帧 UI 命令流并做 `UIFrameReplay.Diff`，
  证明界面状态确实随引擎动作变化；帧 JSON 可离线回放成 PPM。

## 13 个 token 的接线

| token | 真实落点 |
|---|---|
| `build` | `YMPipeWorkspace.Eval` + `UIModelDocument.Validate` + 视口 Fit |
| `test` | 水密断言 + 帧录制/回放字节保真 + 帧自差分 |
| `smoke --frames N` | `YrPhysicsPipeline.StepFixed` × N，返回 `LastStats` |
| `snapshot` | `SaveFrame` + `Snapshot()`，返回 float 数与 FNV-1a 校验和 |
| `rollback --tick N` | `RewindTo(N)`，目标不存在时 fail-closed |
| `ledger` | `ConservationLedger` 的 mass/energy/momentum/residual |
| `sota` | 引擎内部能力探针，明确不宣称 SOTA |
| `coupled` | `UseCoupledMassMatrix` + `LastCoupledTrace` |
| `globalblocks` | `UseGlobalBlockSolve` + `LastGlobalBlockTrace` |
| `solver-spectrum` | 遍历 4 种 `YrBlockSolveMode`，读 `LastBlockLinearTrace` |
| `codeoss-minimal` | `ide/codeoss/MINIMAL.lock.json` 真实解析 |
| `invoke --action A` | 通用委派，未知 action / 非法 JSON fail-closed |
| `capabilities` | `contract.json` 的 13 tools / 13 subcommands / skills |

`UISlider` 直接控制 `smoke` 的帧数，左侧 token 列表选中即填入输入框，
Enter 执行 —— 界面上的每个可见操作都有对应的引擎调用链。

## 深度接线（r24）

- **`invoke` 的 7 个 action 全部有真实实现**，不再默认兜底 `capabilities`：
  `verify_codeoss_minimal` / `capabilities` / `read_contract` / `codeoss_manifest` /
  `sota_status` / `hook_gate` / `command_intent` 分别解析契约、锁文件、
  `product.json`、`yama_hooks.yaml` + `yama_gate.py` 与同源 INTENTS 表。
  `hook_gate` 在纯 C# 里复刻 `yama_gate.checks()` 的关键锚点核查，
  返回 `decision/checked/missing` 结构化结果，不启动外部 Python 进程。
- **`--params` 真参与求值**：`TuanIntents.Map` 与 `yama_bridge.py` 的 `INTENTS`
  逐项同源（13 项），`TuanContract.Verify()` 把键集合与 `contract.json` 的
  `mcp_tools` 排序比对，漂移即拒绝启动。`command_intent` 用
  `arguments.frames` 替换 `{frames}` 占位符，与 `_command_intent()` 同口径。
- **rollback 按钮闭环**：`ConsoleDispatcher.LastSnapshotTick` 暴露最近快照 tick，
  按钮命令自动组装成 `rollback --tick N`，点一下即 `RewindTo` 成功回退；
  不再需要用户手抄 tick 或吃预期的 fail-closed。
- **交互证据面**：状态栏显示 `frame_changed / ui_commands / dispatch / tick`；
  `Copy JSON` 按钮把结构化结果写入剪贴板宿主；左侧新增 7 个 action 列表，
  选中即填入 `invoke --action X`。

## 验证

`ConsoleSmoke.Run()` 由 `build.yml` 的
`Tuan Console UI interaction smoke` 步骤在 windows/ubuntu/macos 三平台执行：

1. 契约同源校验（13/13 subcommands、13/13 tools、7/7 actions、13/13 intents）；
2. 经 `UIPlatformEventAdapter` 的真实指针点击 `smoke` 按钮 → 物理管线前进 60 tick；
3. 平台键码映射 + 文本输入 + Enter(`Submitted`) → `Snapshot()` 产出校验和；
4. 13 个 token 逐一执行 **13/13 全 ok**，rollback 接上一次快照的真实 tick；
5. `snapshot → 步进 5 tick → 点 rollback 按钮` 闭环，`RewindTo` 真成功；
6. 7/7 action 逐一落到各自实现；`--params` 驱动 `command_intent`（frames=17）；
7. `Copy JSON` 写入剪贴板宿主、Tab 走焦点链、交互证据标签反映帧差分；
8. 交互前后 UI 帧差分 `Changed=true`、帧回放字节一致；
9. 产出 4 个文件，并由 CI 门禁逐项断言存在。

## 平台宿主接线（r25）

r23/r24 的交互证据仍来自无头自检与 PPM 离屏出图。r25 把 `IUIWindowHost`
那句「平台层各自实现即可」补成可复用的一半：

- **`PipeWindowHost`**：实现 `IUIWindowHost` 的平台桥接宿主。外部窗口层
  （SDL / GLFW / Win32 / macOS / 浏览器）把原始事件写成 `PipeEvent` 喂进来，
  由 `UIPlatformEventAdapter` 翻译成 `UIPointerEventArgs` / `UIKeyEventArgs` /
  `UITextEventArgs` / `UIWheelEventArgs`，再进 `UIInputRouter`。每帧 `UIApp.Tick`
  之后从 `UISoftwareBackend.Pixels` 取 RGBA8，用纯托管 `PngCodec` 出标准 PNG，
  并计算 FNV-1a 采样像素哈希。框架仍零 NuGet、零 P/Invoke、零窗口库引用。
- **事件协议（JSONL，一行一个）**：
  `{"type":"pointer","phase":"down|up|move","x":..,"y":..}`、
  `{"type":"key","char":"\r"}`、`{"type":"text","text":"snapshot"}`、
  `{"type":"wheel","x":..,"y":..,"dy":1}`、`{"type":"idle","dt":0.5}`。
  未识别类型 fail-closed 计数，不吞异常。
- **`console-live`**：`dotnet run --project YamaEditor -- console-live --demo`
  先生成一份事件脚本再按同一份 JSONL 读回执行（自测 Parse 往返）；
  `--events <file>` 可由外部窗口层实时喂入。逐事件渲染一帧、导出一帧 PNG，
  汇总成 `yama_console_live.json`（帧号 / 事件 / dispatch / tick / 像素哈希 /
  PNG 字节 / 剪贴板长度）。
- **验收**：三平台 CI 门禁断言事件全部被适配器接受、dispatch 增长、
  物理 tick 变化、**像素哈希出现 ≥2 种**（界面真的随交互变）、每一帧 PNG
  都能读回校验签名与 IHDR 尺寸、剪贴板收到结果、最终帧命令流回放字节一致。

平台层接法：把 stdout/文件里的 PNG 或 RGBA8 贴到窗口纹理，把窗口原始事件
按上述协议写回即可 —— 这一步不需要改 YamaUI 框架本身。

## 操作手感与录像确定性（r26）

**控制台手感**（全部走 `UIInputRouter.KeyDown` 冒泡 → 根元素 handler →
`UICommandRegistry`，不改 YamaUI 框架）：

- `Enter` 提交（`UITextBox.Submitted`）、`Up`/`Down` 回溯命令历史（到头保持边界不循环）
- `F1` 补全：以最后一个 token 为前缀，在 13 个子命令 + 7 个 bridge action +
  4 个长选项里找候选，取最长公共前缀；候选为空原样返回，不猜意图
- `Escape` 清空；点击输出日志里的 `$ yama ...` 行回填输入框，不触发执行
- 事件协议新增显式键名：`{"type":"key","key":"F1"}` / `"Up"` / `"Down"`，
  由 `Enum.TryParse<UIKey>` 解析，未知键 fail-closed；`char` 路径仍走
  `UIPlatformEventAdapter.MapKey`，两条路并存

**录像确定性契约**（`ConsolePixelGate`）：

- 同一份事件脚本重放两次，逐帧 `FNV-1a` 像素哈希序列必须**完全相同**，
  同时比对 dispatch 数、物理 tick、命令历史与补全状态；失配时 `FirstMismatch`
  直接报出第几帧两个哈希值。硬编码基线不跨机器，与
  `YrPhysicsPipeline.Snapshot` 的「位级确定性」口径一致。
- 首末帧做 RGBA8 逐像素差分，给出 `changed_pixels` 与变化包围盒 `bbox`，
  并断言包围盒宽度小于屏宽 —— 证明变化是局部界面重绘而非整屏噪声。
- `Build()` 每次重置全部静态面（历史/补全/帧/结果），这是双跑一致的前提。

**CI**：`build.yml` 的 console-live 门禁读 `yama_console_live.json`，断言
`replay_hash_match` / `replay_dispatch_match` / `replay_tick_match`、
`pixel_diff.changed_pixels > 0`、`command_history > 0`、
`distinct_pixel_hashes >= 2`。`ConsoleSmoke` 另用真实 KeyDown 事件验证
F1 补全、Up/Down 历史与输出行回填。

## 3D 视口进交互链（r27）

此前 `UI3DViewport` 占 Fill 最大面积，却只是 `Fit()` 后的一张静态投影图。r27 把它接进完整事件链，并顺手修掉一个框架级真缺口：

- **框架修复**：`UIGestureRecognizer` 生成 `DragStart` / `Drag` / `DragEnd` 时**没有把修饰键带上**，导致 `UI3DViewport.OnDrag` 里的 `if (p.Shift) Camera.Pan(...)` 永远不成立。现在 `Alt/Control/Shift/Meta/PointerId/Button` 随手势一起冒泡；`UIInputRouter` 的 `PointerMove` 已负责计算 `Delta`，无需改动。
- **事件协议**：`pointer` 事件新增 `shift` / `control` / `alt` / `meta`，`PipeWindowHost.Apply` 交给 `UIPlatformEventAdapter.ToPointer`；新增 `tag` 字段用于录像定位关键帧（不参与路由）。
- **交互链**：点击视口取焦点 → 拖拽 `Orbit` → `Shift`+拖拽 `Pan` → 滚轮 `Zoom` → `F` 键复位；另有 `Reset view` 按钮走 `UICommandRegistry` 的 `Console.ResetView`，与 `F` 键同一组常量，结果一致。全部经 `UIInputRouter` → 手势 → 控件 handler，自检不直接碰 `Camera`。
- **相机可观察面**：`CameraSnapshot` 逐帧记录 `Yaw/Pitch/Distance/Target/TriangleCount`，双精度精确比对，格式化一律 `InvariantCulture`（避免三平台区域设置差异破坏确定性）。状态栏证据条也带相机摘要。
- **区域像素取证**：`ConsolePixelGate.DiffRegion` 按视口 `Bounds` 只统计区域内/外的变化像素。Orbit 前后断言**区域内有重绘、区域外变化不足区域内的 1/10** —— 证明是视口自己的局部重绘，而不是整屏噪声；同时 `TriangleCount > 0` 证明真投影了三角面。

**CI**：`build.yml` 门禁读 `yama_console_live.json` 新增断言 `replay_camera_match` / `camera_orbit` / `camera_pan` / `camera_zoom` / `camera_reset` / `camera_triangles` / `viewport_diff.localized`；`ConsoleSmoke` 另用真实 `Drag`/`Wheel`/`KeyDown` 事件验证整条链。双跑逐帧像素哈希序列与相机快照序列都必须一致。

## 菜单浮层与建模内核接线（r29）

前几轮把按钮、输入框、列表、3D 视口都接活了，但**菜单栏三个菜单项只有标题、没有下拉项**，是最后一块明显的死控件；同时仓库里已有 `UIModelCommands` + `UIModelDocument` 建模内核，界面却完全没有入口。

- **框架缺口**：`UIMenuBar` 的下拉是自绘在 `Bounds` 之外的浮层，而 `UIElement.HitTest` 只按 `Bounds.Contains` 判定，且树序是"后添加的子级优先" —— 下拉区域的点击会被 `toolbar` 等下方控件吃掉，`OnClick` 的下拉分支永远收不到 `Click`。现在给 `UIElement` 加 `virtual UIRect? OverlayBounds`，`HitTest` 先扫直接子级的浮层区并优先返回宿主；`UIMenuBar` override 它，并暴露 `OpenIndex` / `HeaderPoint` / `ChildPoint` / `OverlayRect`，让平台层与自检用**控件自己的几何**生成点击坐标，而不是硬编码像素。
- **三个真实下拉**：`Console`（run capabilities / snapshot / copy JSON / clear output）、`Engine`（Add Box / Add Cylinder / Cut Cylinder / Run Pipe / Validate / Export STL / Fit view / Reset view）、`Contracts`（read_contract / hook_gate / codeoss_manifest / capabilities）。全部经 `UIModelCommands.Register` 进同一个 `UICommandRegistry`，再由统一的 `Run(cmd)` 包装执行，之后 `RefreshEvidence()` 刷新证据条。
- **建模可观察面**：`ModelSnapshot` 逐帧记录 `Revision / Parts / ActiveIndex / ActiveName / TriangleCount / ViewportTriangles / Volume / Watertight / Message`，双精度精确比对、格式化走 `InvariantCulture`。证据条同步显示 `model=` 摘要。
- **验收链**：菜单头点击 → `OpenIndex` 变化 → 浮层区域像素差异 > 0；子项点击 → `doc.Parts` 增加、布尔/管道命令改变文档、`doc` 仍 watertight；`parity → read_contract` 的结果经 `Copy JSON` 进剪贴板，形成端到端证据。双跑的像素哈希 / 相机 / 模型三条序列都必须一致。

## UE 风格工作流 / TUI / Agent 生态（r30）

**工作流口径**：借鉴 UE 编辑器的操作逻辑，把模式、面板、事务、布局、PIE 与显示标志统一成一张映射表（`agent_ecosystem.WORKFLOW_GUIDE` 与 `YamaTui/TuiWorkflow.cs` 同源）：

- 模式键 `W/E/R` → Select / Move / Rotate；`Tab` 切焦点面板；`1/2/3` 切布局预设 Default / Modeling / Console
- 事务栈 `Ctrl+Z` / `Ctrl+Y`：快照 = 零件表克隆 + 激活索引，`redo` 分支按编辑器惯例清空；**Revision 不回退**（诚实口径，不假称文档修订号可逆）
- `F` 视口聚焦、`Space` PIE 播放/暂停（调度层，不是物理求解器）、`Delete` 删除激活件、`Ctrl+S` 导出（`ExportStl` 只报字节数、不落盘）
- 面板：Outliner / Viewport / Details / Output Log / Status Bar；显示标志 Grid / Axes / Shaded / Wireframe（`F2/F3/F4`）

**YamaTui**（`dotnet run --project YamaTui -- selftest`）：纯 BCL 的 ANSI/VT 字符网格，零 NuGet、零终端库、零 P/Invoke。Viewport 用 `YM3DCamera.Project` 把 `YMMesh` 三角形真投影成 Bresenham 字符线；Details 显示真三角数/体积/水密；Outliner 接 `UIModelDocument.Parts`；命令模式用共享源文件 `TuanToken.cs` + `TuanIntents.cs` 的同一个 `TuanTokenParser` 解析，并跑 `TuanContract.Verify()` 做 13/13 同源校验。命令真跑内存里的 `YMPipeWorkspace` / `UIModelDocument` / 契约校验，**不起外部进程**；未接线 token 明确标注，不用意图字符串冒充执行。

`selftest` 生成事件 tape 后双跑，逐帧 VT 串哈希序列必须完全相同；帧录像 `yama_tui_frames.jsonl` 用 base64 存 ANSI 文本，`yama_tui.json` 存哈希序列与工作流状态。`--tape <file>` 可由外部终端层实时喂事件。CI 门禁断言 `replay_hash_match` / `ansi_valid` / `first_frame_changed` / `parity_ok` / 13 tools。

**Agent 生态（不含 Claude Code）**：`mcp_server.py` 保持 13 个 tools 的契约锁不增不减，新增 MCP 标准 `resources/list` + `resources/read` + `prompts/list` + `prompts/get`：5 个资源（contract / actions / workflow / agent-clients / console-doc，内容来自仓库真实文件）、3 个提示词（triage / verify / workflow），`initialize` 同时声明三项 capabilities。`integrations/agents/` 提供 Cursor / Cline / Codex CLI / Gemini CLI / VS Code / OpenHands / Aider 七份 stdio 配置；`AGENTS.md` 固化只读、fail-closed、不谎报能力、署名等约定。不提供 Claude Code 接入配置 —— 许可证 MITNC-1.0 定向排除 Anthropic 系用途。CI 用 `unittest discover` 跑完整集成 + Agent 生态测试。

凭证口径与命令契约一致：`read_only` + fail-closed，状态栏只显示环境变量是否
存在，绝不显示 token 明文。

## Web 工作台设计令牌重新设计（r31）

**真源**：上游工作台前端 `_frontend_preview.py` 的 `PREVIEW_FRONTEND_HTML`，即上游真正服务的横屏工作台前端。从 `:root` / `html[data-scheme="dark"]` / `TUAN-3PX-CSS` 三层逐值抽取，本地快照 `design/web_design_tokens.json`（66 个浅色 token、41 个深色 token），复现脚本 `tools/sync_web_tokens.py`。**只读抽取，本轮未向上游写入任何文件**。

> 口径说明：`docs/preview/工作台_优化设计.html` 是较早的设计稿副本（`--muted:#7C7861`、`--danger:#A8513F`），与部署版工作台（`#5E5A48` / `#C8161D`）不同；以部署版为准。上游令牌模块的 `WEB_ROOT_CSS` 与部署版一致，是同源抽取的旁证。

**设计语言**：暖纸 `--canvas:#F4F0E4` / `--surface:#FBF8F0` / `--sunken:#E9E3D3`，墨色 `--ink:#23241B`，橄榄 `--olive:#5F6B43`，苔绿 `--moss:#7E8C56`，柠檬绿主操作 `--send:#B8D640`，危险 `--danger:#C8161D`。低对比发丝线、4px 主间距刻度、圆角 `--r-sm:8px`（3px 语言可切）、三套字体骨架、液态玻璃与新拟物阴影层。

**映射层**：`YamaUI/Core/WebDesignTokens.cs` 是唯一映射面，`Light`/`Dark` 字典里每一项都与快照逐值一致（CI 用 `sync_web_tokens.py --check` 比对，零近似色板）。`Theme()` 产出 `UITheme`，字段对应关系：Background←`--canvas`、Surface←`--surface`、SurfaceRaised←`--elev`、Border←`--line`、BorderStrong←`--line-2`、Text←`--ink`、TextMuted←`--muted`、Accent←`--olive`、AccentHover←`--moss`、Error←`--danger`、Send←`--send`、SendInk←`--send-ink`；仅 `AccentPressed` 是 olive→ink 的派生暗化（工作台没有该状态令牌），已显式标注。

**GUI**：`TuanConsoleShell.Build` 默认主题从 `UITheme.Dark()` 换成 `WebDesignTokens.Theme()`。布局尺寸同步令牌化：菜单/状态栏 `--sp-7`(32)、工具栏 96、输入栏 `--sp-8`(40)、左栏 `--sidebar-w`(264)、右栏 `--dock-w`(340)、内边距 `--sp-2`/`--sp-tight`；`EditorWorkflow.LayoutLeftWidths` 的 Default/Console 直接取 `--sidebar-w`/`--dock-w`。`UIButton.IsDefault` 改走 `--send`（柠檬绿 CTA + `--send-ink` 文字）。`YMViewportRenderer` 的视口底色、网格、线框、Lambert 暗部与三色坐标轴全部改由 token 派生，不再硬编码冷蓝。

**TUI**：`TuiPalette` 把 11 个 token 直接转成 truecolor `38;2;R;G;B` SGR（不查 256 色近似表），`TuiBuffer` 每 cell 带调色板索引、`Render()` 按连续同色段输出，保证 `tris_projected=` 等文本子串不被转义打断、双跑帧哈希仍确定。背景用 `--canvas` 的 `48;2` 落在暖纸底上；框线 `--line-2`、标题 `--olive`、正文 `--ink`、静音 `--muted`、投影 `--olive`、命令态 `--send`、水密 `--moss`、危险 `--danger`。`--dark` 切深色层。顺手修了状态栏方框压字、视口标题与 `cam=` 行相撞、Outliner 与视口统计行重叠三处字符网格缺陷。

**Agent 生态**：`mcp_server.py` 新增 `yama://design-tokens` 资源；`agent_ecosystem.validate_design_tokens()` 锁 18 个关键 token 与上游一致，`yama://workflow` 仍与共享 `EditorWorkflow.cs` 同源。

**门禁**：`sync_web_tokens.py --check`（快照/C#）、TUI `token_parity_ok` + `token_scheme` + truecolor SGR 断言、GUI `ConsoleSmoke` 的 `--send`/`--canvas` 色值断言、`console-live` 报告的 `token_scheme`/`token_send` 断言、MCP unittest 的令牌资源用例。任何一处把颜色改回近似值都会红。

## 操作手感续：证据详情面板与布局记忆（r35）

**问题**：r31 之后状态栏被 `frame_changed / ui_commands / cam / model / wf` 的长证据串挤爆，读起来像一坨调试日志；UE 编辑器里这类可观察面应落在 Details / Output Log 一类的面板里，而不是状态条。

**证据详情面板**：右栏新增 `Evidence details` 面板，`UIListBox` 每个可观察面一行（`frame_changed` / `ui_commands` / `dispatch` / `tick` / `cam` / `model` / `wf` / `layout_slot` 共 8 行），显示层按面板宽度裁字避免越界绘制；完整单行摘要保留在 `LastEvidenceLine` 数据面，供自检、报告与录像取证使用——显示与数据分开，不牺牲可验证性。`F5` 走 `UICommandRegistry` 折叠/展开（`UIVisibility.Collapsed` 会让 `UIStackLayout` 真正回收占位），按钮文字在 `Hide evidence` / `Show evidence` 间切换。

**布局记忆槽**：`EditorWorkflow.SaveLayout()` / `RestoreLayout()` 把模式、布局预设、焦点面板与四项显示标志存进**内存槽**，对应 `F6` / `F7` 与 Workflow 菜单项。无槽时恢复命令 fail-closed 返回 false，不猜默认布局。刻意不落盘、不碰事务栈与 PIE：每次 `Build()` 都是干净会话，录像双跑不受外部状态污染，这与 r26「实测耗时不进界面显示」是同一条确定性原则。恢复后 `applyLayout()` / `applyFlags()` 会把状态真正推到左栏宽度和视口渲染器，不是只改状态字段。

**状态栏**：只留三段紧凑摘要（`workflow.Describe()` / `layout slot: saved|none` / 凭证与 read_only 口径），长串全部移出。

**三端同源**：`EditorWorkflow.ShortcutKeys` 扩到 11 项（新增 F5/F6/F7），MCP `WORKFLOW_GUIDE["shortcuts"]` 同步登记三条真实命令名，`validate_workflow()` 继续逐项比对；Agent 侧因此能读到新工作流，不只是 UI 上多了几个按钮。

**门禁**：`ConsoleSmoke` 断言 8 行证据、干净会话无槽、F6 保存→D3/F3 改动→F7 恢复到真实面板与渲染器、F5 折叠/展开且行不丢；`console-live` 报告新增 `evidence_rows` / `evidence_visible` / `layout_slot`，CI 断言 8 行 / 可见 / 无槽。品牌守卫与令牌守卫继续覆盖新增报告字段。

## 编辑器视图：CPU 材质着色与显示档位（r36）

**起点**：视口此前是「12 个三角的单色线框 + 点阵网格 + 三色轴」的调试视图——`YMViewportRenderer` 只有 `Abs(Dot(n, Light))` 一个 Lambert 项，整屏统一 tint，没有材质、没有视角相关高光。这不叫编辑器视图，叫占位图。

**显示档位**（`YMShadingMode`，对标 UE 的视图模式）：

| 档位 | 行为 |
|---|---|
| `Lit` | Lambert 漫反射 + Blinn-Phong 高光 + 环境项 + 固定尺度深度雾 |
| `Unlit` | 纯材质基色，仅保留深度雾 |
| `Normals` | 法线 `[-1,1] → [0,255]` 的 Buffer Visualization 风格调试档 |
| `Wireframe` | 只画边线，等同旧调试视图 |

`F8` 循环切档、`F9` 循环切材质（`Clay / Satin / Metal / Paper`），两者都经 `UICommandRegistry` → 共享 `EditorWorkflow` → `applyFlags()` → 真实 `YMViewportRenderer`，Workflow 菜单有同名入口，左栏有快捷键提示。

**真光照而非假 tint**：每个三角面独立计算 `viewDir = (camera.Eye - TriangleCenter).Normalized`，背面剔除后把法线翻向观察者再求光照；高光用 `half = (light + viewDir).Normalized`，`shininess = 2 + (1-Roughness)²·96`，所以转动相机时高光位置会变。`Roughness / Specular / Ambient / ThemeTint` 四组材质参数进纯函数 `YMViewportMaterial.Shade()`，`ThemeTint` 让主题强调色（`ModelColor`）按材质比例参与基色混合——不是死字段。

**确定性**：`Shade()` 是纯函数，不读时钟、不用随机数、不碰平台 API；`UIColor.Lerp` 是 byte 运算，`Fog` 只用 `depth` 与常量。档位与材质是视图状态，纳入 `EditorWorkflow` 的内存布局槽，`F6`/`F7` 保存/恢复会一起带到渲染器。

**三端同源**：`ShadingModeNames` / `MaterialNames` 在共享工作流层定义，`WORKFLOW_GUIDE` 登记 F8/F9 两条真实命令；`validate_workflow()` 继续逐项比对，新增 `validate_shading_presets()` 再锁一层——直接读 `YMShading.cs` 的枚举与 `Presets` 表比对，防止 Agent 读到的档位名与界面实际渲染的档位漂移。

**证据链**：`Evidence details` 面板加 `shading=` 行（共 9 行），完整摘要仍在 `LastEvidenceLine` 数据面；`console-live` 的 Session 逐帧记录 `ShadingMode/Material/三角形数` 并做双跑序列比对，用 `DiffRegion` 断言 `Wireframe` 档 → `Lit` 档在视口区域内真实重绘了像素；`ConsoleSmoke` 验证 F8/F9 到达渲染器、改变 UI 命令流、循环回绕以及证据行同步。CI 新增 `shading_replay_match` / `shading_viewport_pixels` / `shading_final` 门禁。

**口径**：这仍是 CPU 软件光栅里的材质求值，不是 GPU 着色器、不等于 L4 GPU command-list 集成；档位切换改变的是离屏 RGBA8 像素与录制命令流，验证方式是同机双跑哈希一致 + 区域内像素差分，不是画质基准。

## 亮 / 暗令牌层：整套界面可切换（r37）

**起点**：`design/web_design_tokens.json` 里躺着 41 个深色 token，`WebDesignTokens.Theme(dark: true)` 也能构造 `YamaPaperDark`，但界面只用浅色 `Theme()`——典型的"登记了却没生效"。r31 令牌化时留了这个切换入口的缺口，本轮补上。

**切换入口**：`F10` + Workflow 菜单 `Toggle Theme (F10)`，经 `UICommandRegistry` → 共享 `EditorWorkflow.ToggleTheme()` → `TuanConsoleShell.ApplyTheme()`。左栏快捷键提示、`Describe()` 状态串、日志行同步。

**不重建控件树**：所有控件共享同一个 `UITheme` 引用，`WebDesignTokens.Apply(theme, dark)` 原地重套一套令牌字段，下一帧 `UIApp.Tick` 无条件重录命令流即整树生效。显式设过的 `root.Background` 与视口渲染器色板在 `ApplyTheme` 里一并同步——否则会出现"界面暗了、视口还是亮色板"的半套切换。`Build()` 末尾也走一次 `ApplyTheme(false)`，初始浅色不再靠隐式默认值。

**视口跟着切**：`YMViewportRenderer.TokenLayer` 指向 `WebDesignTokens.Light` / `Dark`，网格、坐标轴、视口底色、线色、雾色全按层取；`YMViewportMaterial.Presets` 把基色从固定 `UIColor` 改成**令牌名**（`Clay→--moss` 等），`Shade()` 增加 layer 参数，材质身份固定而色值随层求值，`ThemeTint` 再与主题 `Accent` 混合。仍是纯函数，不读时钟、不用随机数。

**状态化**：`EditorWorkflow.Dark` 纳入内存布局槽，`F6`/`F7` 保存恢复会连令牌层一起带进真实渲染器；`Describe()` 与 `State()` 增加 `theme=`。证据面板加 `theme=` 行（共 10 行），`LastEvidenceLine` 数据面同步；`ShortcutKeys` 扩到 14 项，新增 `ThemeSchemeNames` 与 MCP `WORKFLOW_GUIDE["theme_schemes"]` 逐项比对，`validate_workflow()` 自动覆盖。

**取证**：`console-live` 的 Session 逐帧记录 `方案名/背景色`，做双跑序列比对；断言 F10 前后方案名与背景色不同，并用整屏差分证明切换重绘了大面积像素（>1000，实测远大于此）。`ConsoleSmoke` 验证共享主题实例、`root.Background`、`Renderer.TokenLayer`、`ModelColor`、`FillTriangle` 颜色序列、证据行，以及布局槽恢复连令牌层一起恢复。CI 新增 `theme_replay_match` / `theme_pixels` / `theme_final` 门禁。

**口径**：亮暗是同一套令牌的两层，不是两套近似色板；尺寸、圆角、字体仍只由 `:root` 提供，深色层只覆盖颜色。切换不改变任何业务状态、不落盘、不读系统外观，录像双跑仍是同一份事件脚本下的确定性命令流。

## 几何检视：点选三角面与真实属性面（r38）

**起点**：前几轮把视口做成了有光照/材质/档位的编辑器视图，但点它只会 orbit/pan/zoom，选不中任何东西；右栏只有输出日志与证据行，缺 UE 里"选中对象 → Details 看属性"这条最基本的链路。

**拾取与渲染同源**：`YMViewportRenderer.BuildTriangles()` 抽出为唯一的投影 + 背面剔除 + 着色 + 画家算法排序入口，`Render()` 与 `Pick()` 共用。`Pick()` 不另写射线求交，而是在同一份屏幕三角形上按近到远做重心坐标（Edge 函数，与 `UISoftwareBackend.FillTriangle` 同口径）判定，返回**原始 `mesh.Triangles` 索引**；空白处点击返回 -1，fail-closed 不猜"差不多"的面。这条同源约束保证"点得到的一定看得见"。

**接线**：`UI3DViewport` 注册 `Click` 手势 → `Renderer.Pick` → `SelectedTriangle` → `SelectionChanged` 回调；外壳把索引交给 `DescribePick()`，用 `YMMesh.TriangleNormal / TriangleArea / TriangleCenter` 格式化法线、面积、中心（`InvariantCulture`，三平台与录像双跑字节一致）。右栏新增 `Geometry inspector` 一行，状态栏与输出日志同步，证据面板加 `pick=` 行（共 11 行，行距压到 16px 让 11 行都能显示，不再靠滚动条藏证据）。空白处点击或 `Inspect → Clear pick` 清空，命令走 `UICommandRegistry`。

**高亮反馈**：选中面用 `--send` 柠檬绿填充、`--send-ink` 描边，且在 `Wireframe` 档也强制填充——任何显示档位下都有明确反馈。索引随网格变化越界时 `Render()` 自动清空选择。

**生态**：`WORKFLOW_GUIDE["inspect"]` 登记点选/清空动作与三类属性面；`validate_workflow()` 加锚点校验，确认 `Viewport.ClearPick` 真注册、`SelectionChanged` 真接线、证据面真有 `pick=`。

**取证**：`ConsoleSmoke` 用真实指针事件在视口候选点上点选，断言命中索引、检视器文本取自几何内核、`FillTriangle` 颜色序列变化、证据行同步、空白处清空与菜单命令清空；`console-live` 的 Session 逐帧记录选中索引做双跑序列比对，用 `DiffRegion` 断言点选前后重绘只发生在视口内，并把 `pick_index / pick_viewport_pixels / pick_inspector` 写进报告，CI 新增门禁。

**口径**：这是屏幕空间三角面拾取与属性只读，不是 GPU picking、也不是零件级 Outliner 多选；选中状态是视口临时选择，不进内存布局槽、不改文档 Revision。

## World Outliner：零件级大纲与多选事务（r39）

**起点**：r38 明确留了"不是零件级 Outliner 多选"的口径。文档 `UIModelDocument.Parts` 一直有真实零件表，但界面只有 13 个 token 按钮与右栏证据，看不到零件、切不了激活件；`Workflow.DeleteSelected` 也只能删当前激活件。

**框架侧补了两处真缺口**：

1. `UIListBox` 只暴露 `SelectedIndex`，多选集合 `_selected` 是私有的——加了 `SelectedIndices` / `SelectedCount` 只读面，以及 `SetSelectedIndices()` 静默恢复（不触发 `SelectionChanged`，避免"同步 UI → 又触发命令 → 再同步"的递归）。
2. `UIGestureRecognizer.OnUp` 生成 `Click` / `DoubleClick` / `PointerUp` 时**不带修饰键**，而 `UIListBox.OnClick` 用 `p.Control || p.Meta` 判断 additive——所以 Ctrl+点击多选写了却永远不成立。这与 r27 给 `Drag` 补修饰键是同一类（HR-手势保真）缺口，本轮补齐。

**零件表接线**：右栏新增 `World Outliner`（`AllowMultiSelect=true`），行文本 `[i] Name  tris=N` 直接来自 `doc.Parts[i]` 的 `Name` 与 `TriangleCount`；`SyncOutliner()` 用 `i:name:tris;` 结构签名判断是否重建，签名不变时**不动用户的多选状态**——否则每次 `RefreshEvidence()` 都会把 Ctrl+click 选中的第二行冲掉。首帧 Build 末尾就同步，不等第一次交互。

**两条命令走同一个 `UICommandRegistry`**：`Outliner.SetActive`（单选时设 `doc.ActiveIndex`、`syncMesh()` 切视口网格、清空已失效的三角面拾取并同步检视器；多选状态只记选中数，不偷偷改激活件）、`Outliner.DeleteSelected`（读多选集合倒序删除，先 `workflow.Commit(doc)` 记事务快照，Ctrl+Z 可整体恢复；无选中时退化到激活件）。Inspect 菜单加同名入口，MCP 工作流指南登记动作与锚点校验。

**可观察面**：证据面板加 `outliner=选中数/零件数 active=索引` 行（共 12 行，行距 16px，面板 200 完整显示）。`ConsoleSmoke` 用真实指针点行验证激活件/网格切换/拾取清空，用 Ctrl+click 验证多选不误改激活件、批量删除与撤销；`console-live` 的 Session 逐帧记录 `选中数/零件数/激活索引` 做双跑序列比对，demo 末尾加平台事件路径的 Ctrl+click 多选，报告写 `outliner_replay_match / outliner_multi / outliner_pixels`，CI 新增门禁。

**口径**：单选/多选是零件级视图选择，事务删除走 `EditorTransaction` 快照（不改 `Revision` 的严格布尔语义）；仍不是 GPU picking、不是跨文档层级树，Outliner 选择态也不进内存布局槽。

## Details 面板与真实变换工具：W/E/R 从状态变成几何（r40）

**起点**：`EditorWorkflow.Mode`（W/E/R）从 r30 起就是纯状态串，`SetMode()` 只改枚举；界面显示 `mode=Move`，但点视口或按任何键都不会对模型做平移/旋转。`ShortcutKeys` 里也没有变换动作。这是"登记了却没生效"最典型的一处，而 `YMMesh` 早就有 `Translate / RotateY / Scale`（纯函数，返回新网格）。

**共享工作流层补真工具**：`EditorWorkflow` 新增固定常量 `TransformStep=0.5` / `TransformAngle=15°` / `TransformScaleFactor=1.25`（不读时钟不用随机，三平台与录像双跑字节一致），以及 `TransformActive(doc, dir)` 与 `ScaleActive(doc, dir)`。前者按 `Mode` 分派：`Move → mesh.Translate(0.5*dir, 0, 0)`、`Rotate → mesh.RotateY(15°*dir)`、`Select → 返回 false 且一个顶点都不碰`（fail-closed）。后者等比缩放，保持拓扑与水密性。`ToolName` 供三端同源读取。

**GUI 接线**：`Transform` 菜单组 + G/H/J/K 四个快捷键，经 `UICommandRegistry` → `doTransform` → `workflow.Commit(doc)` 记事务快照 → 共享工作流层的真实几何操作 → 换 `viewport.Mesh` 引用并重录命令流（**不调用 Fit()**，保住相机取证基线，让平移在视口里真的看得见）。状态栏、输出日志、`LastEvidenceLine` 与 `LastTransformMessage` 同步。右栏 `Geometry inspector` 下方新增 `Details` UIListBox（4 行：`part= / tris+vol / center= / tool+transform`），直读 `Name / TriangleCount / Volume / Bounds.Center`，`InvariantCulture` 格式化。

**TUI 同源**：`YamaTui` 本来 Link 同一份 `EditorWorkflow.cs`，加 G/H/J/K 四个 case 直接复用 `TransformActive/ScaleActive`，不做第二套实现。`ShortcutKeys` 扩到 18 项，MCP `WORKFLOW_GUIDE["shortcuts"]` 与 `"transform"` 节同步登记动作、工具集、步长/角度/缩放系数与事务键，`validate_workflow()` 增加命令注册、共享层函数、常量与 `SyncDetails()` 锚点校验。

**取证升级**：新增 `ConsoleTransformGate` / `TransformSnapshot`，签名是**全部顶点量化到 1e-3 后的 FNV-1a**——能抓到"平移不改体积"这类 `ModelSnapshot` 看不见的真实几何变化；量化吸收跨平台 `Math.Sin/Cos` 末位差异。`ConsoleSmoke` 验证 Select 模式 fail-closed 且不压空事务、Move 位移恰为固定步长且体积/拓扑不变、Rotate 保体积、Scale 体积按 factor³ 变化、Ctrl+Z 逐次恢复到**完全相同的顶点签名**。`console-live` 的 Session 逐帧记录快照做双跑序列比对，demo 末尾加完整变换/撤销链，报告写 `transform_replay_match / transform_fail_closed / transform_move_delta / transform_scale_volume / transform_undo_restored / transform_pixels`，CI 新增门禁。证据面板加 `transform=` 行（共 13 行）。

**口径**：这是 CPU 网格顶点的离线变换，不是 GPU transform gizmo，也不是拖拽视口直接操纵；W/E/R 决定 G/H 的语义，J/K 独立于模式。每次变换都是一次可撤销事务（`EditorTransaction` 深克隆零件表），文档 `Revision` 不回退。视口拖拽仍为 orbit/pan/zoom，与 r27 口径一致。
