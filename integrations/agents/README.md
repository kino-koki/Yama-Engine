# Yama MCP Agent 生态接入

`integrations/tuan_cli/mcp_server.py` 是纯 stdlib 的 MCP server（JSON-RPC 2.0 over stdio），
零第三方依赖、零网络端口。任何支持 MCP stdio 的客户端把下面任一配置片段拷进自己的
MCP 配置即可接入；工作目录设为仓库根。

## 客户端清单

| 客户端 | 配置片段 |
|---|---|
| Cursor | `cursor.mcp.json` |
| Cline | `cline.mcp_settings.json` |
| Codex CLI | `codex.config.toml` |
| Gemini CLI | `gemini.settings.json` |
| VS Code (agent mode) | `vscode.mcp.json` |
| OpenHands | `openhands.mcp.json` |
| Aider | `aider.mcp.json` |

不提供 Claude Code 接入配置：许可证 MITNC-1.0 定向排除 Anthropic 系用途，
仓库也不维护该客户端的目录或规则文件。

## 能力面

- **tools（13，契约锁，不增不减）**：`yama_build` … `yama_capabilities`，
  `tools/call` 真委派到 `yama_bridge.invoke()`，只读 + fail-closed。
- **resources（5）**：`yama://contract`、`yama://actions`、`yama://workflow`、
  `yama://agent-clients`、`yama://console-doc`。内容来自仓库真实文件，不是生成式摘要。
- **prompts（3）**：`yama-triage` / `yama-verify` / `yama-workflow`，
  把「读契约 → 只读核验 → 不宣称 SOTA」的口径固化成可复用提示词。
- **initialize** 声明 `tools` / `resources` / `prompts` 三项 capabilities。

## 自检

```bash
python3 integrations/tuan_cli/agent_ecosystem.py
python3 -m unittest discover -s integrations/tuan_cli/tests -p 'test_*.py' -v
```

CI 的 `build.yml` 在 build 之后跑同一组 unittest 作为 Agent 生态回归门禁。
