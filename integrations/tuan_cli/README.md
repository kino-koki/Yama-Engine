# Yama-Engine ↔ Tuan-CLI 深度融合（Yama 侧适配层）

> 目标：把 Yama 的构建 / 回归 / 物理守恒 / SOTA 审计挂进 Tuan-CLI 的
> **Agent 工作流**（skills / hooks / MCP / 子命令 / CI 状态回读）。
> 本轮**只改 Yama-Engine 仓库**，不向 Tuan-CLI 写入任何文件。

## 为什么先只改这一侧

`kino-koki/Tuan-CLI` 的 `TUAN.md`（用户自定项目法）规定：
「commit / push / reset / rebase 必须用户明确要求才做，且每次都要确认」
「历史同意不代表授权」。因此跨仓库写入需要逐次授权；本轮采用零授权风险的
**Yama 侧适配层**，后续若要合并进 Tuan-CLI 仓库，再按该规则逐次确认。

## 五层融合

| 层 | 文件 | 挂接方式 |
|---|---|---|
| Skills | `skills/*/SKILL.md` ×5 | Tuan 内置技能格式（YAML frontmatter + ≥3 步正文），auto 激活；`yama-build` / `yama-test` / `yama-physics-gate` / `yama-sota-audit` / `yama-coupled-mass` |
| Hooks | `hooks/yama_hooks.yaml` + `yama_gate.py` | `PostToolUse` / `Stop`（Tuan `CORE_HOOK_EVENTS` 实名），stdin/stdout JSON 决策，纯 stdlib、不依赖 .NET |
| MCP Server | `mcp_server.py` | 自研 JSON-RPC 2.0 over stdio（对齐 Tuan 零依赖客户端）：`initialize` / `tools/list` / `tools/call`，13 个工具（真实委派，只读/fail-closed） |
| 子命令 | `subcommand.py` | `tuan yama build\|...\|codeoss-minimal\|invoke\|capabilities`，三入口统一委派到 `yama_bridge.invoke()`，不执行写操作 |
| 被调用能力 | `yama_bridge.py` + `yama_actions.json` + `yama_cli.py` | 7 个真实只读动作（真跑离线校验 / 真读契约 / 真跑 hook / 真读差距文档）；MCP `tools/call`、插件 `handle()`、独立 CLI 三入口统一委派，fail-closed |
| CI 状态回读 | `contract.json` + `RepoContractTests` | Yama 每次 CI 都校验适配层文件完整、skill frontmatter 合法、Code - OSS lock 精确 |

## 协议来源（署名）

- Tuan-CLI skill / hook / MCP 格式参考：https://github.com/kino-koki/Tuan-CLI （MIT）
  仅参考**协议格式与事件名**，代码全部本项目自研重写，未拷贝其实现。
- LSP 3.17 / DAP 1.x / JSON-RPC 2.0 为公开协议规范。

## 真实 CI 验证（第二十轮）

本环境 token 无 `workflow` scope，写 `.github/workflows/` 实测 404，
故 `ci/codeoss-gate.yml` 仍是待网页端启用的模板（契约
`ci_gate_enabled=false` 如实标记）。但下面这些本地命令的**语义**已由
`YamaEngine.Tests/CodeOssMinimalTests.cs` 与 `CodeOssMinimalBridgeTests.cs`
双实现进 C# xUnit，由现有 `build.yml` 的 Test step 每次真实执行——
MCP 真委派、CLI 直调、SHA-256、口径不回漂都在真实门禁里被校验。

## 本地验证（无需 .NET / 无需 Tuan 安装）

```bash
python -m unittest discover -s integrations/tuan_cli/tests -v
python integrations/tuan_cli/yama_cli.py capabilities       # 独立 CLI 真调用
python integrations/tuan_cli/yama_cli.py codeoss-minimal    # 真实离线轻量校验
python integrations/tuan_cli/yama_cli.py invoke --action sota_status
python integrations/tuan_cli/hooks/yama_gate.py --event Stop </dev/null
echo '{"jsonrpc":"2.0","id":1,"method":"tools/list","params":{}}' \
  | python integrations/tuan_cli/mcp_server.py
echo '{"jsonrpc":"2.0","id":2,"method":"tools/call","params":{"name":"yama_codeoss_minimal","arguments":{}}}' \
  | python integrations/tuan_cli/mcp_server.py   # 返回真实 clean_mit_build，不是意图字符串
```

## 约束

- 不宣称「已达 SOTA」：所有 skill / hook 输出都带 G4–G8 未闭合提示。
- Hook 不在 Agent 进程里偷偷跑 `dotnet`（避免硬依赖），只做静态契约核查；
  真机 GPU / 规模 / 平台门禁仍由 CI 与实机复核。
- 自研边界见 `docs/SELF_RESEARCH_BOUNDARY.md`：适配层代码 100% 自研，
  不借鉴其他开源引擎实现。


## YAMA 语言面（第二十一轮）

契约 `language_profile` 字段指向 `ide/codeoss/language-profile.json`：
主语言 `yama` 强制、7 个可插拔语言模块默认零内置、项目契约门禁
`scripts/check_yama_project.py`。引擎侧命令表由 10 扩到 12，
新增 `yama.languageProfile` / `yama.newGameProject`。


## YAMA 行为层（第二十二轮）

契约新增 `script_binding` 字段：`schemas/yama-script.schema.json` +
`YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs`，`vm_implemented=false`
如实标注**不是 VM**。引擎侧命令表由 12 扩到 14，新增
`yama.scriptBinding` / `yama.newScript`。


## 声明运行时加载（第二十三轮）

契约 `script_binding` 新增 `declaration_extension=".yscript"`、
`runtime_loader="YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs"`、
`binds_to_scene_object=true`。hook 静态核查 32→34。
**不是 VM、不自动接入帧循环**，失败显式进 `Errors`。


## 脚本宿主与帧级断点（第二十四轮）

契约新增 `script_host`：`frame_loop_wired=true`、
`breakpoint_kind="frame-level"`、`source_level_breakpoints=false`、
`physics_fixed_step=false`、`vm_implemented=false`。
hook 静态核查 34→36。**不是源码级调试、不是 VM**，
详见 `docs/ROUND24_DELIVERY.md`。


## 固定步长时钟与唯一入口（第二十五轮）

契约 `script_host` 新增：`physics_fixed_step=true`、
`fixed_step_entry="YamaEngine/Scripting/Abi/FixedStepClock.cs"`、
`max_fixed_steps_per_tick=8`、`physics_solver_precision_claimed=false`。
hook 静态核查 36→38。

**调度层固定步长 ≠ 物理求解器精度**；断点仍是帧级、不是 VM；
E3 断点 UI 订阅与跨进程 DAP 传输仍未核验。详见 `docs/ROUND25_DELIVERY.md`。


## E3 断点 UI 与 DAP 闭环（第二十六轮）

契约 `script_host` 新增 `breakpoint_ui_subscribed=true`、
`dap_session_adapter`、`dap_framing=Content-Length`、
`dap_cross_process_launched=false`。hook 静态核查 38→40。

**调度层固定步长 ≠ 物理求解器精度**；真实跨进程（起子进程 / 管道监听 /
TCP 端口）仍未接线；断点仍是帧级、不是 VM。详见 `docs/ROUND26_DELIVERY.md`。


## E8 远程检查器（第二十七轮）

契约 `script_host` 新增 `remote_inspector_wired=true`、
`dap_pipe_listener_wired=true`、`dap_child_process_launched=false`；
`dap_cross_process_launched` 保持 false。hook 静态核查 40→42。

**命名管道监听已接线 ≠ 整体跨进程会话已启动**：未起子进程、
CI 未跑端到端连接；断点仍是帧级、不是 PDB、不是 VM。
详见 `docs/ROUND27_DELIVERY.md`。


## E7 相机同步（第二十八轮）

契约 `script_host` 新增 `e7_camera_sync_wired=true`、
`e7_editor_ui_loop_wired=false`、`e7_cross_process_sync=false`；
hook 静态核查 42→44。`debug-protocol.schema.json` 新增
`camera_pose` / `camera_ack` 两类消息。

**同步状态层已接线 ≠ 已接 WinUI 帧循环 / 已跨进程**；
断点仍是帧级、不是 PDB、不是 VM。详见 `docs/ROUND28_DELIVERY.md`。


## 单一宿主会话编排器（第二十九轮）

契约 `script_host` 新增 `host_session_wired=true`、
`host_real_process_launched=false`、`debug_view_model_wired=true`、
`xaml_binding_applied=false`；hook 静态核查 44→46。
`debug-protocol.schema.json` 只更新 description，不新增消息类型。

**编排状态层已接线 ≠ 已起真实子进程 / 已改 XAML / 已跨进程**；
断点仍是帧级、不是 PDB、不是 VM。详见 `docs/ROUND29_DELIVERY.md`。
