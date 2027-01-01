# AGENTS.md — Yama-Engine 协作约定

面向所有接入本仓库的 AI Agent / 编码助手（MCP 客户端画像见
`integrations/agents/README.md`）。**不提供 Claude Code 接入配置**：
许可证 MITNC-1.0 定向排除 Anthropic 系用途，仓库也不维护该客户端的规则目录。

## 硬约束

1. **只读优先 / fail-closed**：MCP 的 13 个 tools 与 7 个 callable actions 全部只读。
   未知 action、未知 resource、未知 prompt 一律显式报错，不兜底、不猜测。
2. **契约锁**：`integrations/tuan_cli/contract.json` 的 13 tools / 13 subcommands /
   7 actions 是跨 CLI、编辑器、MCP 三端的同源口径，改动必须三端同步并跑
   `integrations/tuan_cli/tests/` 下的 unittest。
3. **不谎报能力**：`SOTA` 差距、`L4 GPU 集成`、`真机性能基线` 均按文档现状陈述；
   「门禁全绿」不等于「能力达成」，行数增长不等于引擎能力增长。
4. **署名**：本会话内所有 git 提交署名恒为 `kino-koki`。
5. **凭据**：token 不落盘、不写入 `.git/config` 明文；状态栏只显示凭证是否存在。

## 入口

- MCP server：`python3 integrations/tuan_cli/mcp_server.py`（stdio JSON-RPC）
- CLI 委派：`python3 integrations/tuan_cli/yama_cli.py capabilities`
- 编辑器控制台：`dotnet run --project YamaEditor -- console`
- 事件录像：`dotnet run --project YamaEditor -- console-live --demo`
- 终端 UI：`dotnet run --project YamaTui -- selftest`
- UE 风格工作流口径：`yama://workflow` 资源与 `docs/CONSOLE_DESIGN.md`

## 验证顺序

`scripts/high_risk_audit.py --gate` → 三平台 `build.yml` 门禁 →
editor/console/console-live 自检 → TUI 录像确定性 → MCP unittest。
任何一步失败即停止，不用后续绿灯掩盖前面的红灯。
