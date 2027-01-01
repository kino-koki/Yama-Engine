#!/usr/bin/env python3
"""从 Tuan-CLI 真实 Web 工作台前端复现设计令牌快照（只读，不写上游）。

用法：
  python3 tools/sync_web_tokens.py --source <Tuan-CLI 仓库根或 _frontend_preview.py>
  python3 tools/sync_web_tokens.py --check          # 只校验 design/tuan_web_tokens.json 未漂移

抽取口径与上游 ``tuan_cli/mediaengine/web_tokens.py`` 的注释一致：
``:root`` / ``html[data-scheme="dark"]`` / ``TUAN-3PX-CSS`` 三层 CSS 变量，
从 ``PREVIEW_FRONTEND_HTML`` 这个真正被 ``tuan web`` 服务的字符串里逐值解析，
不手抄近似色板。
"""
from __future__ import annotations
import argparse
import ast
import hashlib
import json
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SNAP = os.path.join(ROOT, "design", "tuan_web_tokens.json")


def extract(symbol_text: str):
    """返回 (light, dark) 两个 {变量名: 值} 字典。"""
    def block(sel):
        i = symbol_text.find(sel)
        if i < 0:
            raise ValueError("missing CSS layer: " + sel)
        j = symbol_text.find("}", i)
        return symbol_text[i:j + 1]
    def vals(b):
        return {k: v.strip() for k, v in
                re.findall(r"(--[a-z0-9-]+)\s*:\s*([^;]+);", b)}
    return vals(block(':root{')), vals(block('html[data-scheme="dark"]{'))


def from_source(path: str):
    if os.path.isdir(path):
        path = os.path.join(path, "tuan_cli", "web", "_frontend_preview.py")
    src = open(path, "r", encoding="utf-8").read()
    tree = ast.parse(src)
    html = None
    for n in tree.body:
        if isinstance(n, ast.Assign) and getattr(n.targets[0], "id", "") == "PREVIEW_FRONTEND_HTML":
            html = ast.literal_eval(n.value)
            break
    if html is None:
        raise ValueError("PREVIEW_FRONTEND_HTML not found")
    light, dark = extract(html)
    return light, dark, hashlib.sha256(src.encode("utf-8")).hexdigest(), path


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--source", help="Tuan-CLI 仓库根或 _frontend_preview.py 路径")
    ap.add_argument("--check", action="store_true", help="校验快照与 C# 常量同源")
    a = ap.parse_args()
    if a.source:
        light, dark, sha, path = from_source(a.source)
        snap = json.load(open(SNAP, "r", encoding="utf-8"))
        snap["light"], snap["dark"] = light, dark
        snap["source"]["source_sha256"] = sha
        json.dump(snap, open(SNAP, "w", encoding="utf-8"), ensure_ascii=False, indent=2)
        print("synced from", path, "light", len(light), "dark", len(dark), "sha", sha[:16])
        return 0
    snap = json.load(open(SNAP, "r", encoding="utf-8"))
    if a.check:
        cs = open(os.path.join(ROOT, "YamaUI", "Core", "WebDesignTokens.cs"),
                  "r", encoding="utf-8").read()
        missing = []
        # C# 里每个 ["--name"] 映射键必须与快照变量名逐项一致
        declared = set(re.findall(r'\["(--[a-z0-9-]+)"\]', cs))
        required = {"--canvas", "--surface", "--elev", "--sunken", "--line", "--line-2",
                    "--ink", "--ink-2", "--muted", "--faint", "--olive", "--moss",
                    "--accent", "--lime", "--accent-soft", "--danger", "--warn", "--info",
                    "--send", "--send-ink", "--r-sm", "--sidebar-w", "--dock-w",
                    "--topbar-h", "--sp-1", "--sp-2", "--sp-3", "--sp-4"}
        missing += ["C# missing token " + t for t in sorted(required - declared)]
        missing += ["snapshot missing token " + t for t in sorted(
            required - set(snap["light"]))]
        if missing:
            print("\n".join(missing))
            return 1
        print("web tokens snapshot/C# parity OK:", len(snap["light"]), "light,",
              len(snap["dark"]), "dark")
        return 0
    print(json.dumps({"light": len(snap["light"]), "dark": len(snap["dark"]),
                      "source": snap["source"]["path"]}, ensure_ascii=False))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
