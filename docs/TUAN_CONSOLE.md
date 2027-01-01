# Yama Console：与 Tuan CLI 同源 token 的真实 UI 操作界面

`YamaEditor/Console/` 把 `integrations/tuan_cli/` 的命令体系搬进自研 YamaUI，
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

凭证口径与 Tuan CLI 一致：`read_only` + fail-closed，状态栏只显示环境变量是否
存在，绝不显示 token 明文。
