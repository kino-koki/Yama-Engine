#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Adler-32 算法迭代 + zlib 结构单一来源防回退门禁（纯 Python，无需 .NET）。

PR #205 把 4 份「每字节 2 次取模」的 Adler-32 实现收敛到
`YamaEngine/Core/Adler32.cs` 的**延迟取模**（zlib NMAX=5552 分块，
每 5552 字节才取模 2 次，结果逐位等价），并把 2 份重复的 zlib 压缩壳
收敛到 `YamaEngine/Core/ZlibUtil.cs`。

在**仅剔注释、保留字符串**的 C# 视图上（复用 `csharp_lex.comments_only`，
注释里的常量说明不冒充真实算法代码）扫描：

  A. `65521` 模数常量：只允许出现在共享算法核心，总数 1。
  B. `WriteByte(0x78)`（zlib CMF 头）：只允许出现在共享容器，总数 1。
     注意 `new DeflateStream(` 在 `Core/PngCodec.cs` 有**非 zlib 容器**的
     合法用途，故不纳入本门禁。
  C. `(b + a) %` 与 `% 65521`：旧逐字节取模实现的特征，全仓应为 0。
     Mp3Decoder / Parallax2D 里 `% mod` 属其它算法，不在本门禁范围内。

--gate：断言三类计数不回升、常量与 zlib 头只允许登记文件。
--self-test：构造临时仓库验证放行与各类拦截（含注释冒充反例）。
退出码：有 ERROR 则 1。报告写 artifacts/adler32_algorithm.json。
"""
import argparse
import json
import pathlib
import re
import sys
import tempfile

HERE = pathlib.Path(__file__).resolve().parent
ROOT = HERE.parent
sys.path.insert(0, str(HERE))
import csharp_lex  # noqa: E402

ENGINE = ROOT / "YamaEngine"
REPORT = ROOT / "artifacts" / "adler32_algorithm.json"

PAT_MOD = re.compile(r'\b65521\b')
PAT_ZLIB_HEADER = re.compile(r'WriteByte\(0x78\)')
PAT_LEGACY_LOOP = re.compile(r'\(b\s*\+\s*a\)\s*%')
PAT_LEGACY_MOD = re.compile(r'%\s*65521')
ALLOWED_MOD = ("YamaEngine/Core/Adler32.cs",)
ALLOWED_HEADER = ("YamaEngine/Core/ZlibUtil.cs",)
BASELINE = {"mod_constant": 1, "zlib_header": 1, "legacy_loop": 0, "legacy_mod": 0}


def scan(root):
    counts = {k: 0 for k in BASELINE}
    detail = {}
    base = pathlib.Path(root) / "YamaEngine"
    if not base.is_dir():
        return counts, detail
    for p in sorted(base.rglob("*.cs")):
        s = csharp_lex.comments_only(p.read_text(encoding="utf-8-sig", errors="replace"))
        v = {
            "mod_constant": len(PAT_MOD.findall(s)),
            "zlib_header": len(PAT_ZLIB_HEADER.findall(s)),
            "legacy_loop": len(PAT_LEGACY_LOOP.findall(s)),
            "legacy_mod": len(PAT_LEGACY_MOD.findall(s)),
        }
        for k in counts:
            counts[k] += v[k]
        if any(v.values()):
            detail[p.relative_to(pathlib.Path(root)).as_posix()] = v
    return counts, detail


def evaluate(root):
    counts, detail = scan(root)
    errors = []
    for k, base in BASELINE.items():
        if counts[k] > base:
            errors.append(f"[hotspot-growth] {k} 数量 {base} → {counts[k]}，"
                          f"不得回升（请委托 YamaEngine.Core.Adler32 / ZlibUtil）")
    for rel, v in detail.items():
        if v["mod_constant"] and rel not in ALLOWED_MOD:
            errors.append(f"[unregistered-mod] {rel} 出现独立 Adler-32 模数常量；"
                          f"模数与分块边界只能由共享核心提供")
        if v["zlib_header"] and rel not in ALLOWED_HEADER:
            errors.append(f"[unregistered-zlib-header] {rel} 出现独立 zlib CMF 头写入；"
                          f"容器格式只能由 ZlibUtil 提供")
    return errors, counts, detail


def gate():
    errors, counts, detail = evaluate(ROOT)
    REPORT.parent.mkdir(exist_ok=True)
    REPORT.write_text(json.dumps({
        "formatVersion": 1, "kind": "yama-adler32-algorithm",
        "baseline": BASELINE, "counts": counts, "detail": detail,
        "allowedMod": list(ALLOWED_MOD), "allowedZlibHeader": list(ALLOWED_HEADER),
        "errors": errors,
    }, ensure_ascii=False, indent=2), encoding="utf-8")
    for e in errors:
        print(f"  [ERROR] {e}")
    print(f"adler32_algorithm_gate: {'PASS' if not errors else 'FAIL'} "
          f"(counts={counts}, report: artifacts/adler32_algorithm.json)")
    return 1 if errors else 0


def self_test():
    cases = []

    def build(files):
        td = tempfile.TemporaryDirectory(prefix="yama-adler-gate-")
        root = pathlib.Path(td.name)
        (root / "YamaEngine").mkdir()
        for rel, content in files.items():
            p = root / rel
            p.parent.mkdir(parents=True, exist_ok=True)
            p.write_text(content, encoding="utf-8")
        return td, root

    def case(name, files, want):
        td, root = build(files)
        try:
            errs, _, _ = evaluate(root)
            ok = (not errs) == want
        finally:
            td.cleanup()
        cases.append(ok)
        print(f"  [{'PASS' if ok else 'FAIL'}] {name} (放行={not errs}, 期望={want})")

    core = ("using System;\nnamespace YamaEngine.Core;\npublic static class Adler32 {\n"
            "    public const uint ModAdler = 65521;\n"
            "    public const int Nmax = 5552;\n}\n")
    zlib = ("using System;\nnamespace YamaEngine.Core;\npublic static class ZlibUtil {\n"
            "    static void C() { var ms = new System.IO.MemoryStream(); ms.WriteByte(0x78); }\n}\n")
    consumer = "class A { uint F(byte[] d) => YamaEngine.Core.Adler32.Compute(d); }\n"

    case("收敛后的干净仓库（共享核心 + 容器 + 委托方）→ 放行",
         {"YamaEngine/Core/Adler32.cs": core, "YamaEngine/Core/ZlibUtil.cs": zlib,
          "YamaEngine/Build/A.cs": consumer}, True)
    case("新增独立逐字节取模实现 → 拦截",
         {"YamaEngine/Core/Adler32.cs": core, "YamaEngine/Core/ZlibUtil.cs": zlib,
          "YamaEngine/Build/B.cs": "class B { uint F(byte[] d){ uint a=1,b=0;\n"
                                   " foreach(byte v in d){ a=(a+v)%65521; b=(b+a)%65521; }\n"
                                   " return (b<<16)|a; } }\n"}, False)
    case("新增第二份 zlib 压缩壳 → 拦截",
         {"YamaEngine/Core/Adler32.cs": core, "YamaEngine/Core/ZlibUtil.cs": zlib,
          "YamaEngine/Animation/P.cs": "class P { void W(){ var m=new System.IO.MemoryStream(); m.WriteByte(0x78); } }\n"}, False)
    case("只在非共享文件出现模数常量 → 拦截",
         {"YamaEngine/Build/B.cs": "class B { const uint M = 65521; }\n"}, False)
    case("旧逐位循环特征回升 → 拦截",
         {"YamaEngine/Core/Adler32.cs": core, "YamaEngine/Core/ZlibUtil.cs": zlib,
          "YamaEngine/Build/C.cs": "class C { uint F(uint b,uint a,uint m) => (b + a) % m; }\n"}, False)
    case("注释里的常量与 zlib 头不冒充 → 放行",
         {"YamaEngine/Core/Adler32.cs": core, "YamaEngine/Core/ZlibUtil.cs": zlib,
          "YamaEngine/Build/A.cs": consumer +
          '// 旧实现 65521 / (b + a) % mod / WriteByte(0x78) 已移除\n'}, True)
    case("块注释里的假常量不冒充 → 放行",
         {"YamaEngine/Core/Adler32.cs": core, "YamaEngine/Core/ZlibUtil.cs": zlib,
          "YamaEngine/Build/A.cs": consumer + '/* 65521  WriteByte(0x78)  % 65521 */\n'}, True)
    case("非 zlib 容器用途的 DeflateStream 不受影响 → 放行",
         {"YamaEngine/Core/Adler32.cs": core, "YamaEngine/Core/ZlibUtil.cs": zlib,
          "YamaEngine/Core/PngCodec.cs": "using System.IO.Compression;\n"
          "class P { void R(){ var d = new DeflateStream(null, CompressionMode.Decompress); } }\n"}, True)

    good, total = sum(cases), len(cases)
    print(f"adler32_algorithm_gate --self-test: {'PASS' if good == total else 'FAIL'} ({good}/{total} cases)")
    return 0 if good == total else 1


def main():
    ap = argparse.ArgumentParser(description="Adler-32 算法与 zlib 结构单一来源门禁")
    ap.add_argument("--gate", action="store_true", help="叠加基线收敛门禁")
    ap.add_argument("--self-test", action="store_true", help="反例回归（8 例）")
    a = ap.parse_args()
    if a.self_test:
        return self_test()
    return gate()


if __name__ == "__main__":
    sys.exit(main())
