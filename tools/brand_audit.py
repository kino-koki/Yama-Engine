#!/usr/bin/env python3
"""Yama 自有产品面不得出现上游 CLI 的品牌字样（UI 文案 / 文档 / MCP 资源 / 报告）。

边界（不是"全仓禁词"）：机器契约面保留不变——
  * integrations/tuan_cli/ 路径、契约 JSON 的 repo / target_repo 溯源字段
  * `tuan yama ...` 命令语法、TUAN.md、TUAN-3PX-CSS、上游模块路径
  * 内部类名 / 命名空间（TuanConsoleShell / TuanTokenParser 等）
只审计「用户会读到的文字」与「C# 字符串字面量」；命中即失败并打印位置。
"""
from __future__ import annotations
import json
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

# 品牌露出字样（大小写不敏感）
BANNED = re.compile(r"tuan[- ]cli|tuan\s+web|tuanweb|tuan_console|tuany?\s*workbench", re.I)
# 契约/溯源/路径/命令语法白名单：这些行整行跳过
WHITELIST = re.compile(
    r"kino-koki/Tuan-CLI|TUAN\.md|TUAN-3PX-CSS|integrations/tuan_cli|"
    r"tuan_cli/|tuan_web_tokens|web_design_tokens|tuan yama|tuan_action|"
    r"TuanConsole|TuanToken|TuanIntents|TuanContract|test_tuan_integration|"
    r"CODEOSS_MINIMAL_TUAN_PLAN|THIRD_PARTY_INVENTORY|THIRD_PARTY_SPX", re.I)

TEXT_EXT = (".md", ".cs", ".py", ".yml", ".yaml", ".json", ".toml")
SELF = "tools/brand_audit.py"  # rel 已统一成正斜杠，Windows 上不能用 os.path.join
SKIP_DIRS = (".git", "__pycache__", "TestResults")


def audit_narrative():
    """扫描阅读面文本行，跳过契约/溯源白名单行。"""
    bad = []
    for dp, dn, fn in os.walk(ROOT):
        dn[:] = [x for x in dn if x not in SKIP_DIRS]
        for f in fn:
            if not f.endswith(TEXT_EXT):
                continue
            p = os.path.join(dp, f)
            rel = os.path.relpath(p, ROOT).replace(os.sep, "/")
            if rel == SELF: continue
            try:
                lines = open(p, "r", encoding="utf-8").read().splitlines()
            except Exception:
                continue
            for i, line in enumerate(lines, 1):
                if WHITELIST.search(line):
                    continue
                if BANNED.search(line):
                    bad.append(rel + ":" + str(i) + ": " + line.strip()[:160])
    return bad


def audit_ui_strings():
    """C# 字符串字面量不得含上游 CLI 字样（契约路径字面量除外）。"""
    bad = []
    pat = re.compile(r'"((?:[^"\\]|\\.)*)"')
    for dp, dn, fn in os.walk(ROOT):
        dn[:] = [x for x in dn if x not in SKIP_DIRS]
        for f in fn:
            if not f.endswith(".cs"):
                continue
            p = os.path.join(dp, f)
            rel = os.path.relpath(p, ROOT).replace(os.sep, "/")
            if rel == SELF: continue
            for i, line in enumerate(open(p, "r", encoding="utf-8").read().splitlines(), 1):
                if line.lstrip().startswith("//") or line.lstrip().startswith("///"):
                    continue
                for s in pat.findall(line):
                    if not BANNED.search(s):
                        continue
                    if WHITELIST.search(s):
                        continue
                    bad.append(rel + ":" + str(i) + ": UI string " + repr(s[:120]))
    return bad


def audit_scheme():
    """主题方案名必须是 Yama 自有名。"""
    p = os.path.join(ROOT, "YamaUI", "Core", "WebDesignTokens.cs")
    s = open(p, "r", encoding="utf-8").read()
    bad = []
    if 'YamaPaper' not in s or 'YamaPaperDark' not in s:
        bad.append("WebDesignTokens.cs: YamaPaper scheme missing")
    if re.search(r'"TuanWeb', s):
        bad.append("WebDesignTokens.cs: legacy scheme name present")
    return bad


REPORTS = ("yama_console_live.json", "yama_tui.json")


def strings_of(node, where, out):
    """递归收集 JSON 里的字符串值，带路径便于定位。"""
    if isinstance(node, str):
        out.append((where, node))
    elif isinstance(node, dict):
        for k, v in node.items():
            strings_of(v, where + "." + str(k), out)
    elif isinstance(node, list):
        for i, v in enumerate(node):
            strings_of(v, where + "[" + str(i) + "]", out)


def audit_reports(base="."):
    """CI 运行时产物也是产品面：报告里的字符串值不得露出品牌字样。"""
    bad = []
    for name in REPORTS:
        p = os.path.join(base, name)
        if not os.path.isfile(p):
            continue
        try:
            data = json.load(open(p, "r", encoding="utf-8"))
        except Exception as e:
            bad.append(name + ": unreadable " + str(e))
            continue
        vals = []
        strings_of(data, name, vals)
        for where, s in vals:
            if WHITELIST.search(s):
                continue
            if BANNED.search(s):
                bad.append(where + ": " + repr(s[:160]))
    return bad


def main():
    import argparse
    ap = argparse.ArgumentParser()
    ap.add_argument("--reports", action="store_true",
                    help="额外扫描 CI 运行时报告 " + "/".join(REPORTS))
    ap.add_argument("--reports-dir", default=".")
    a = ap.parse_args()
    bad = audit_narrative() + audit_ui_strings() + audit_scheme()
    scope = "narrative + C# UI string literals + token scheme"
    if a.reports:
        bad += audit_reports(a.reports_dir)
        scope += " + runtime reports"
    print(json.dumps({"ok": not bad, "findings": len(bad),
                      "scope": scope, "detail": bad[:40]}, ensure_ascii=False))
    return 0 if not bad else 1


if __name__ == "__main__":
    raise SystemExit(main())
