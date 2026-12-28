#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""C# 词法近似屏蔽：把注释（及可选的字符串/字符字面量）替换为等长空格。

被 `pipeline_wiring_gate` 与 `cli_contract_gate` 共用，避免两份正则/扫描口径漂移。

- `mask(text, strings=True)`：注释 + 字符串 + 字符字面量全屏蔽，留「纯代码」。
  用于判定**调用点/接线**（块注释里的假 `hook.Render(` 不得冒充 L3）。
- `mask(text, strings=False)`：只屏蔽注释，**保留字符串内容**但用同样的词法
  扫描跳过字符串边界，保证 `"http://x"` 里的 `//` 不触发注释剔除。
  用于判定**契约文案/标记**（错误文案与帮助文本本就合法地存在于字符串里）。

等长空格替换、保留换行与字符位置，可在结果上正则匹配后回切原文取行号/行文本。
"""
import re


def mask(text: str, *, strings: bool = True) -> str:
    out = list(text)
    n = len(text)

    def blank(a, b):
        for k in range(a, b):
            if out[k] not in "\r\n":
                out[k] = " "

    def string_end(i, verbatim=False):
        """返回字符串/字符字面量的结束位置（含右引号）。"""
        quote = text[i]
        j = i + 1
        while j < n:
            c = text[j]
            if verbatim:
                if c == quote:
                    if j + 1 < n and text[j + 1] == quote:
                        j += 2
                        continue
                    return j + 1
            else:
                if c == "\\":
                    j += 2
                    continue
                if c == quote:
                    return j + 1
                if c == "\n":
                    return j
            j += 1
        return n

    i = 0
    while i < n:
        c = text[i]
        if c == "/" and i + 1 < n and text[i + 1] == "/":
            j = text.find("\n", i)
            j = n if j < 0 else j
            blank(i, j)
            i = j
        elif c == "/" and i + 1 < n and text[i + 1] == "*":
            j = text.find("*/", i + 2)
            j = n if j < 0 else j + 2
            blank(i, j)
            i = j
        elif c == "@" and i + 1 < n and text[i + 1] == '"':
            j = string_end(i + 1, verbatim=True)
            if strings:
                blank(i, j)
            i = j
        elif c == '"' or c == "'":
            j = string_end(i)
            if strings:
                blank(i, j)
            i = j
        else:
            i += 1
    return "".join(out)


def code_only(text: str) -> str:
    """纯代码视图（注释与字符串/字符字面量均屏蔽）。"""
    return mask(text, strings=True)


def comments_only(text: str) -> str:
    """只剔注释、保留字符串内容的视图。"""
    return mask(text, strings=False)


# 供 --self-test 使用的关键形态样本：(文本, strings 参数, 期望是否含 probe)
PROBE = r"hook\.Render\s*\("


def self_test():
    """词法口径回归：验证两种视图各自放行/拦截，不读仓库文件。"""
    cases = []

    def case(name, text, strings, want):
        got = bool(re.search(PROBE, mask(text, strings=strings)))
        ok = got == want
        cases.append(ok)
        print(f"  [{'PASS' if ok else 'FAIL'}] {name} (命中={got}, 期望={want})")

    case("纯代码视图/真实调用", "            hook.Render(cmd);\n", True, True)
    case("纯代码视图/// 注释掉", "            // hook.Render(cmd);\n", True, False)
    case("纯代码视图/块注释", "            /* hook.Render(cmd); */\n", True, False)
    case("纯代码视图/跨行块注释", "            /*\n hook.Render(cmd);\n */\n", True, False)
    case("纯代码视图/字符串假调用", '            var s = "hook.Render(cmd);";\n', True, False)
    case("纯代码视图/字符串里的 // 不误截", '            var s = "http://x"; hook.Render(cmd);\n', True, True)
    case("纯代码视图/逐字字符串假调用", '            var s = @"hook.Render(cmd);";\n', True, False)
    case("纯代码视图/逐字字符串里的 // 不误截", '            var s = @"http://x"; hook.Render(cmd);\n', True, True)

    case("注释视图/真实调用", "            hook.Render(cmd);\n", False, True)
    case("注释视图/行注释里的文案", "            // hook.Render(cmd);\n", False, False)
    case("注释视图/块注释里的文案", "            /* hook.Render(cmd); */\n", False, False)
    case("注释视图/错误文案字符串保留", '            error = "hook.Render(cmd) 缺参数";\n', False, True)
    case("注释视图/字符串里的 // 不误截", '            var s = "http://x"; hook.Render(cmd);\n', False, True)
    case("注释视图/逐字字符串里的 // 不误截", '            var s = @"http://x"; hook.Render(cmd);\n', False, True)
    case("注释视图/字符串内引号不破坏后续", '            var s = @"a""b"; hook.Render(cmd);\n', False, True)

    # 位置保持：等长、换行不变
    src = "/* 注释 */\nvar s = \"http://x\";\nhook.Render(cmd);\n"
    for flag in (True, False):
        m = mask(src, strings=flag)
        ok = len(m) == len(src) and m.count("\n") == src.count("\n") and m.splitlines()[2].strip() == "hook.Render(cmd);"
        cases.append(ok)
        print(f"  [{'PASS' if ok else 'FAIL'}] 位置保持 strings={flag}")

    good, total = sum(cases), len(cases)
    print(f"csharp_lex --self-test: {'PASS' if good == total else 'FAIL'} ({good}/{total} cases)")
    return 0 if good == total else 1


if __name__ == "__main__":
    import argparse
    import sys
    ap = argparse.ArgumentParser(description="C# 词法屏蔽共享模块")
    ap.add_argument("--self-test", action="store_true", help="词法口径回归（17 例）")
    a = ap.parse_args()
    if a.self_test:
        sys.exit(self_test())
    ap.print_help()
