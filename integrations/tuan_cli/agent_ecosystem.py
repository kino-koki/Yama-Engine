#!/usr/bin/env python3
"""Yama 的 Agent 生态接入面（纯 stdlib，零第三方依赖）。

设计口径：
  * MCP 的 13 个 tools 是 Tuan-CLI 契约锁，不增不减；Agent 生态的扩展走
    resources/list + resources/read + prompts/list + prompts/get 这三个
    MCP 标准能力面，任何遵循 MCP 的客户端都能发现并使用。
  * 只暴露只读、fail-closed 的仓库真实能力面；不执行写操作、不启动子进程。
  * 客户端画像只覆盖通用 MCP 客户端；不提供 Claude Code 接入配置。

UE 风格编辑器工作流映射（WORKFLOW_GUIDE）与
YamaEditor/Workflow/EditorWorkflow.cs 逐项同源，改一处必须同步另一处。
"""
from __future__ import annotations
import json, os

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(os.path.dirname(HERE))

# 通用 MCP 客户端画像；配置文件均在 integrations/agents/ 下
CLIENT_PROFILES = {
    "cursor": {"config": "integrations/agents/cursor.mcp.json", "transport": "stdio"},
    "cline": {"config": "integrations/agents/cline.mcp_settings.json", "transport": "stdio"},
    "codex-cli": {"config": "integrations/agents/codex.config.toml", "transport": "stdio"},
    "gemini-cli": {"config": "integrations/agents/gemini.settings.json", "transport": "stdio"},
    "vscode": {"config": "integrations/agents/vscode.mcp.json", "transport": "stdio"},
    "openhands": {"config": "integrations/agents/openhands.mcp.json", "transport": "stdio"},
    "aider": {"config": "integrations/agents/aider.mcp.json", "transport": "stdio"},
}

# UE 编辑器惯例 → Yama Console 的真实接线（键名与 UIKey 枚举一致）
WORKFLOW_GUIDE = {
    "modes": [
        {"key": "W", "mode": "Select", "action": "Console.SelectMode"},
        {"key": "E", "mode": "Move", "action": "Console.MoveMode"},
        {"key": "R", "mode": "Rotate", "action": "Console.RotateMode"},
    ],
    "shortcuts": [
        {"key": "Ctrl+Z", "action": "Edit.Undo", "note": "事务栈回退"},
        {"key": "Ctrl+Y", "action": "Edit.Redo", "note": "事务栈重做"},
        {"key": "Ctrl+S", "action": "Model.ExportStl", "note": "保存/导出激活件"},
        {"key": "F", "action": "Viewport.Fit", "note": "聚焦选中对象"},
        {"key": "Space", "action": "Play.Toggle", "note": "PIE 播放/暂停"},
        {"key": "Delete", "action": "Edit.DeleteSelected", "note": "删除激活件"},
        {"key": "F1", "action": "Console.Complete", "note": "命令补全"},
    ],
    "panels": ["Outliner", "Details", "Viewport", "Output Log", "Content/Commands", "Status Bar"],
    "layouts": ["Default", "Modeling", "Console"],
    "show_flags": ["Grid", "Axes", "Shaded", "Wireframe"],
}

RESOURCES = [
    {"uri": "yama://contract", "name": "Tuan-CLI 契约锁", "mimeType": "application/json",
     "description": "13 tools / 13 subcommands / 7 actions 的真实契约"},
    {"uri": "yama://actions", "name": "可调用动作注册表", "mimeType": "application/json",
     "description": "yama_bridge.invoke 的 7 个只读动作"},
    {"uri": "yama://workflow", "name": "UE 风格编辑器工作流", "mimeType": "application/json",
     "description": "模式/快捷键/面板/布局/显示标志 → 真实命令名"},
    {"uri": "yama://agent-clients", "name": "MCP 客户端画像", "mimeType": "application/json",
     "description": "通用 MCP 客户端的配置入口清单"},
    {"uri": "yama://console-doc", "name": "Yama Console 设计口径", "mimeType": "text/markdown",
     "description": "交互链、确定性门禁与平台宿主协议的完整说明"},
]

PROMPTS = [
    {"name": "yama-triage", "description": "基于契约与差距文档判断一个改动是否越界",
     "arguments": [{"name": "change", "description": "待评估的改动描述", "required": True}]},
    {"name": "yama-verify", "description": "用只读动作核验一次构建/契约/门禁结论",
     "arguments": []},
    {"name": "yama-workflow", "description": "按编辑器工作流把目标拆成真实命令序列",
     "arguments": [{"name": "goal", "description": "用户想完成的操作", "required": True}]},
]


def _read(rel):
    path = os.path.join(ROOT, rel)
    if not os.path.isfile(path):
        return ""
    with open(path, "r", encoding="utf-8") as f:
        return f.read()


def read_resource(uri):
    """返回 MCP resources/read 的 contents 数组；未知 uri 返回 None（fail-closed）。"""
    if uri == "yama://contract":
        text = _read("integrations/tuan_cli/contract.json")
    elif uri == "yama://actions":
        text = _read("integrations/tuan_cli/yama_actions.json")
    elif uri == "yama://workflow":
        text = json.dumps(WORKFLOW_GUIDE, ensure_ascii=False, indent=2)
    elif uri == "yama://agent-clients":
        text = json.dumps(CLIENT_PROFILES, ensure_ascii=False, indent=2)
    elif uri == "yama://console-doc":
        text = _read("docs/TUAN_CONSOLE.md")
    else:
        return None
    mime = next((r["mimeType"] for r in RESOURCES if r["uri"] == uri), "text/plain")
    return [{"uri": uri, "mimeType": mime, "text": text}]


def get_prompt(name, arguments=None):
    """返回 MCP prompts/get 的 messages；未知 prompt 返回 None。"""
    args = arguments or {}
    known = {p["name"] for p in PROMPTS}
    if name not in known:
        return None
    if name == "yama-triage":
        text = (
            "你是 Yama 引擎仓库的只读协作 Agent。\n"
            "先读资源 yama://contract 与 yama://workflow，再用 tools/call 的只读动作核验。\n"
            "严禁宣称 SOTA 达标、严禁把「门禁全绿」等同于「能力达成」、严禁写操作。\n"
            "待评估改动：" + str(args.get("change", "")) + "\n"
            "请按 证据 / 口径 / 风险 三段输出，缺失证据时明确写「未验证」。")
    elif name == "yama-verify":
        text = ("用 yama_capabilities、yama_codeoss_minimal、yama_invoke 三个只读工具依次核验：\n"
                "1) 契约 13/13；2) 离线校验 clean_mit_build；3) read_contract / hook_gate 的真实结果。\n"
                "任何一项 ok=false 即判定失败并停止，不得补全或猜测结论。")
    else:
        text = ("目标：" + str(args.get("goal", "")) + "\n"
                "先读 yama://workflow 拿到模式/快捷键/面板对应的真实命令名，"
                "再把目标拆成有序命令序列；只输出仓库里真实存在的命令，"
                "不存在的操作明确标注「未接线」。")
    return {"description": name, "messages": [
        {"role": "user", "content": {"type": "text", "text": text}}]}


def validate_profiles():
    """每个客户端画像都必须有真实配置文件，且不含被排除的客户端。"""
    bad = []
    for key, p in CLIENT_PROFILES.items():
        if "claude" in key.lower() or "anthropic" in key.lower():
            bad.append("excluded client: " + key)
        if p["transport"] != "stdio":
            bad.append("transport: " + key)
        if not os.path.isfile(os.path.join(ROOT, p["config"])):
            bad.append("missing config: " + p["config"])
    return bad


def main():
    print(json.dumps({"resources": len(RESOURCES), "prompts": len(PROMPTS),
                      "clients": len(CLIENT_PROFILES), "profile_errors": validate_profiles()},
                     ensure_ascii=False))
    return 0 if not validate_profiles() else 1


if __name__ == "__main__":
    raise SystemExit(main())
