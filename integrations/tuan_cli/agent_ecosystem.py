#!/usr/bin/env python3
"""Yama 的 Agent 生态接入面（纯 stdlib，零第三方依赖）。

设计口径：
  * MCP 的 13 个 tools 是契约锁，不增不减；Agent 生态的扩展走
    resources/list + resources/read + prompts/list + prompts/get 这三个
    MCP 标准能力面，任何遵循 MCP 的客户端都能发现并使用。
  * 只暴露只读、fail-closed 的仓库真实能力面；不执行写操作、不启动子进程。
  * 客户端画像只覆盖通用 MCP 客户端；不提供 Claude Code 接入配置。

UE 风格编辑器工作流映射（WORKFLOW_GUIDE）与
YamaEditor/Workflow/EditorWorkflow.cs 逐项同源，改一处必须同步另一处。
"""
from __future__ import annotations
import json, os, re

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
        {"key": "Tab", "action": "Focus.Next", "note": "焦点面板轮转"},
        {"key": "F5", "action": "Workflow.ToggleEvidence", "note": "证据详情面板展开/收起"},
        {"key": "F6", "action": "Workflow.SaveLayout", "note": "保存当前视图状态到内存布局槽"},
        {"key": "F7", "action": "Workflow.RestoreLayout", "note": "从内存布局槽恢复视图状态"},
        {"key": "F8", "action": "Workflow.CycleShading", "note": "视口显示档位循环：Lit/Unlit/Normals/Wireframe"},
        {"key": "F9", "action": "Workflow.CycleMaterial", "note": "材质预设循环：Clay/Satin/Metal/Paper"},
        {"key": "F10", "action": "Workflow.ToggleTheme", "note": "亮/暗令牌层切换：YamaPaper/YamaPaperDark"},
        {"key": "G", "action": "Transform.Apply", "note": "按 W/E/R 当前工具正向变换激活件"},
        {"key": "H", "action": "Transform.ApplyBack", "note": "按 W/E/R 当前工具反向变换激活件"},
        {"key": "J", "action": "Transform.ScaleUp", "note": "等比放大激活件（1.25x）"},
        {"key": "K", "action": "Transform.ScaleDown", "note": "等比缩小激活件（1/1.25x）"},
    ],
    "shading_modes": ["Lit", "Unlit", "Normals", "Wireframe"],
    "materials": ["Clay", "Satin", "Metal", "Paper"],
    "theme_schemes": ["YamaPaper", "YamaPaperDark"],
    "inspect": {"pick": "Click", "clear": "Viewport.ClearPick",
                "faces": ["normal", "area", "center"]},
    "outliner": {"select": "Outliner.SetActive", "delete": "Outliner.DeleteSelected",
                 "multi_select": "Control+Click", "source": "UIModelDocument.Parts"},
    "transform": {"apply": "Transform.Apply", "apply_back": "Transform.ApplyBack",
                  "scale_up": "Transform.ScaleUp", "scale_down": "Transform.ScaleDown",
                  "tools": ["Select", "Move", "Rotate"], "step": 0.5,
                  "angle_deg": 15, "scale_factor": 1.25,
                  "transaction": "Ctrl+Z / Ctrl+Y",
                  "source": "YMMesh.Translate / RotateY / Scale"},
    "panels": ["Outliner", "Details", "Viewport", "Output Log", "Content/Commands", "Status Bar"],
    "layouts": ["Default", "Modeling", "Console"],
    "show_flags": ["Grid", "Axes", "Shaded", "Wireframe"],
}

RESOURCES = [
    {"uri": "yama://contract", "name": "Yama Console 契约锁", "mimeType": "application/json",
     "description": "13 tools / 13 subcommands / 7 actions 的真实契约"},
    {"uri": "yama://actions", "name": "可调用动作注册表", "mimeType": "application/json",
     "description": "yama_bridge.invoke 的 7 个只读动作"},
    {"uri": "yama://workflow", "name": "UE 风格编辑器工作流", "mimeType": "application/json",
     "description": "模式/快捷键/面板/布局/显示标志 → 真实命令名"},
    {"uri": "yama://agent-clients", "name": "MCP 客户端画像", "mimeType": "application/json",
     "description": "通用 MCP 客户端的配置入口清单"},
    {"uri": "yama://console-doc", "name": "Yama Console 设计口径", "mimeType": "text/markdown",
     "description": "交互链、确定性门禁与平台宿主协议的完整说明"},
    {"uri": "yama://design-tokens", "name": "Yama Console 设计令牌", "mimeType": "application/json",
     "description": "从上游工作台前端抽取的 :root / dark 令牌快照，YamaUI/TUI/GUI 共用"},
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
        text = _read("docs/CONSOLE_DESIGN.md")
    elif uri == "yama://design-tokens":
        text = _read("design/web_design_tokens.json")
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


def _cs_array(src, name):
    """从共享 C# 文件里取 public static readonly string[] 数组的字面量。"""
    m = re.search(r"public static readonly string\[\]\s+" + re.escape(name) +
                  r"\s*=\s*\{([^}]*)\}", src, re.S)
    return re.findall(r'"([^"]+)"', m.group(1)) if m else None


def validate_workflow():
    """MCP 的 yama://workflow 必须与 GUI/TUI 共享的 EditorWorkflow.cs 逐项同源。

    三端只要有一处改了模式键 / 快捷键 / 布局 / 面板名而没同步另外两处，
    这里返回非空错误列表，CI 与 unittest 都会红。
    """
    path = os.path.join(ROOT, "YamaEditor", "Workflow", "EditorWorkflow.cs")
    if not os.path.isfile(path):
        return ["missing shared workflow: " + path]
    with open(path, "r", encoding="utf-8") as fh:
        src = fh.read()
    bad = []
    checks = (
        ("ModeKeys", [m["key"] for m in WORKFLOW_GUIDE["modes"]]),
        ("ShortcutKeys", [s["key"] for s in WORKFLOW_GUIDE["shortcuts"]]),
        ("LayoutNames", WORKFLOW_GUIDE["layouts"]),
        ("ShadingModeNames", WORKFLOW_GUIDE["shading_modes"]),
        ("MaterialNames", WORKFLOW_GUIDE["materials"]),
        ("ThemeSchemeNames", WORKFLOW_GUIDE["theme_schemes"]),
    )
    for name, expected in checks:
        got = _cs_array(src, name)
        if got is None:
            bad.append("C# missing array " + name)
        elif got != expected:
            bad.append(name + " drift: C#=" + str(got) + " MCP=" + str(expected))
    # ModeNames 是模式显示名，与 modes[i].mode 同序比对
    names = _cs_array(src, "ModeNames")
    if names != [m["mode"] for m in WORKFLOW_GUIDE["modes"]]:
        bad.append("ModeNames drift")
    panels = _cs_array(src, "PanelNames")
    if panels is None or any(p not in WORKFLOW_GUIDE["panels"] for p in panels):
        bad.append("PanelNames not covered by workflow guide")
    # 检视动作：指南里登记的清空命令必须真存在于命令注册表，
    # 且视口点选确实接线到 SelectionChanged，否则 Agent 读到的是空动作。
    shell = os.path.join(ROOT, "YamaEditor", "Console", "TuanConsoleShell.cs")
    if not os.path.isfile(shell):
        bad.append("missing TuanConsoleShell.cs")
    else:
        with open(shell, "r", encoding="utf-8") as fh:
            sh = fh.read()
        for anchor in ('commands.Register("' + WORKFLOW_GUIDE["inspect"]["clear"] + '"',
                       "viewport.SelectionChanged =", "pick="):
            if anchor not in sh:
                bad.append("inspect anchor missing: " + anchor)
        for anchor in ('commands.Register("' + WORKFLOW_GUIDE["outliner"]["select"] + '"',
                       'commands.Register("' + WORKFLOW_GUIDE["outliner"]["delete"] + '"',
                       "outliner.SelectionChanged +=", "SyncOutliner()", "outliner="):
            if anchor not in sh:
                bad.append("outliner anchor missing: " + anchor)
        # r40：变换工具必须真接线到几何内核，不是只改模式状态串
        for anchor in ('commands.Register("' + WORKFLOW_GUIDE["transform"]["apply"] + '"',
                       'commands.Register("' + WORKFLOW_GUIDE["transform"]["scale_up"] + '"',
                       "TransformActive(doc, dir)", "SyncDetails()", "transform="):
            if anchor not in sh:
                bad.append("transform anchor missing: " + anchor)
        for anchor in ("TransformActive(UIModelDocument", "ScaleActive(UIModelDocument",
                       "TransformStep = " + str(WORKFLOW_GUIDE["transform"]["step"]),
                       "TransformScaleFactor = " + str(WORKFLOW_GUIDE["transform"]["scale_factor"])):
            if anchor not in src:
                bad.append("shared workflow transform anchor missing: " + anchor)
        # Ctrl+click 多选要真能到达 UIListBox：Click 事件必须带修饰键冒泡
        gesture = os.path.join(ROOT, "YamaUI", "Input", "UIGestureRecognizer.cs")
        if not os.path.isfile(gesture):
            bad.append("missing UIGestureRecognizer.cs")
        else:
            with open(gesture, "r", encoding="utf-8") as fh:
                g = fh.read()
            block = g[g.find('EventName = _clicks >= 2'):]
            if "Control = e.Control" not in block[:400]:
                bad.append("Click gesture does not bubble modifier keys")
    return bad


def validate_shading_presets():
    """MCP 档位/材质清单必须与 YamaUI 渲染层的枚举与预设表逐项同源。

    validate_workflow() 锁的是共享工作流层（EditorWorkflow.cs），这里再锁一层：
    渲染器里真正在用的 YMShadingMode / YMViewportMaterial.Presets 也不能漂移，
    否则 Agent 读到的档位名与界面实际渲染的档位会对不上。
    """
    path = os.path.join(ROOT, "YamaUI", "Modeling", "YMShading.cs")
    if not os.path.isfile(path):
        return ["missing YMShading.cs"]
    with open(path, "r", encoding="utf-8") as fh:
        src = fh.read()
    bad = []
    m = re.search(r"enum\s+YMShadingMode\s*\{([^}]*)\}", src, re.S)
    if not m:
        bad.append("YMShadingMode enum missing")
    else:
        names = [x.split("=")[0].strip() for x in m.group(1).split(",") if x.strip()]
        if names != WORKFLOW_GUIDE["shading_modes"]:
            bad.append("shading enum drift: " + str(names))
    presets = re.findall(r"new\s+YMViewportMaterial\(\s*\"([^\"]+)\"", src)
    if presets != WORKFLOW_GUIDE["materials"]:
        bad.append("material presets drift: " + str(presets))
    return bad


def validate_design_tokens():
    """令牌快照必须与上游部署版工作台的关键值逐项一致。

    权威值来自上游设计令牌模块的 token_values()；这里只锁
    Yama 侧真正用到的色板/尺寸，防止"抄一份近似色板"。
    """
    path = os.path.join(ROOT, "design", "web_design_tokens.json")
    if not os.path.isfile(path):
        return ["missing design/web_design_tokens.json"]
    with open(path, "r", encoding="utf-8") as fh:
        snap = json.load(fh)
    upstream = {
        "--canvas": "#F4F0E4", "--surface": "#FBF8F0", "--sunken": "#E9E3D3",
        "--ink": "#23241B", "--ink-2": "#4E4C3B", "--muted": "#5E5A48",
        "--olive": "#5F6B43", "--moss": "#7E8C56", "--send": "#B8D640",
        "--danger": "#C8161D", "--warn": "#A87A2C", "--info": "#5A7A8C",
        "--r-sm": "8px", "--sidebar-w": "264px", "--dock-w": "340px",
        "--topbar-h": "58px", "--sp-1": "4px", "--sp-2": "8px",
    }
    bad = []
    for k, v in upstream.items():
        if snap.get("light", {}).get(k) != v:
            bad.append("light " + k + " drift: " + str(snap.get("light", {}).get(k)))
    if snap.get("dark", {}).get("--canvas") != "#141610":
        bad.append("dark --canvas drift")
    if snap.get("source", {}).get("repo") != "kino-koki/Tuan-CLI":
        bad.append("token source is not the upstream Web Workbench")
    return bad


def main():
    perr = validate_profiles()
    werr = validate_workflow()
    serr = validate_shading_presets()
    terr = validate_design_tokens()
    print(json.dumps({"resources": len(RESOURCES), "prompts": len(PROMPTS),
                      "clients": len(CLIENT_PROFILES), "profile_errors": perr,
                      "workflow_errors": werr, "shading_errors": serr,
                      "token_errors": terr}, ensure_ascii=False))
    return 0 if not perr and not werr and not serr and not terr else 1


if __name__ == "__main__":
    raise SystemExit(main())
