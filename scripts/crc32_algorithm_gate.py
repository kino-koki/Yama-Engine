#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""CRC32 算法单一来源防回退门禁（纯 Python，无需 .NET SDK / Windows / GPU）。

PR #204 把全仓 8 份重复 CRC32 实现（4 份逐位 O(8n) + 2 份 [ThreadStatic]
查表 + 3 份各自 static 表）收敛到 `YamaEngine/Core/Crc32.cs`。本门禁在
**仅剔注释、保留字符串**的 C# 视图上（复用 `csharp_lex.comments_only`，
注释里的多项式说明不冒充真实算法代码）扫描：

  A. `0xEDB88320` 多项式常量：只允许出现在共享核心文件内，总数为 1。
  B. `BuildCrcTable` / `BuildCrc32Table` / `GenerateTable` 三类表生成函数：
     全仓应为 0（表由共享核心进程级唯一一份 static readonly 提供）。

注意 `[ThreadStatic]` 在 MathUtils / ProfilingSystem / MemoryAllocator 等
**非 CRC 算法**处也有合法用途，故不纳入本门禁，只针对 CRC 表符号。

--gate：断言多项式只允许在登记文件、表生成函数不得回升。
--self-test：构造临时仓库验证放行与各类拦截（含注释冒充反例）。
退出码：有 ERROR 则 1。报告写 artifacts/crc32_algorithm.json。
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
REPORT = ROOT / "artifacts" / "crc32_algorithm.json"

PAT_POLY = re.compile(r'0xEDB88320')
PAT_BUILDER = re.compile(r'\b(?:BuildCrcTable|BuildCrc32Table|GenerateTable)\b')
ALLOWED_POLY = ("YamaEngine/Core/Crc32.cs",)
BASELINE = {"polynomial": 1, "table_builder": 0}


def scan(root):
    counts = {"polynomial": 0, "table_builder": 0}
    detail = {}
    base = pathlib.Path(root) / "YamaEngine"
    if not base.is_dir():
        return counts, detail
    for p in sorted(base.rglob("*.cs")):
        s = csharp_lex.comments_only(p.read_text(encoding="utf-8-sig", errors="replace"))
        v = {"polynomial": len(PAT_POLY.findall(s)), "table_builder": len(PAT_BUILDER.findall(s))}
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
                          f"不得回升（新代码请委托 YamaEngine.Core.Crc32）")
    for rel, v in detail.items():
        if v["polynomial"] and rel not in ALLOWED_POLY:
            errors.append(f"[unregistered-polynomial] {rel} 出现独立 CRC32 多项式常量；"
                          f"多项式/表只能由共享核心提供")
    return errors, counts, detail


def gate():
    errors, counts, detail = evaluate(ROOT)
    REPORT.parent.mkdir(exist_ok=True)
    REPORT.write_text(json.dumps({
        "formatVersion": 1, "kind": "yama-crc32-algorithm",
        "baseline": BASELINE, "counts": counts, "detail": detail,
        "allowedPolynomial": list(ALLOWED_POLY), "errors": errors,
    }, ensure_ascii=False, indent=2), encoding="utf-8")
    for e in errors:
        print(f"  [ERROR] {e}")
    print(f"crc32_algorithm_gate: {'PASS' if not errors else 'FAIL'} "
          f"(counts={counts}, report: artifacts/crc32_algorithm.json)")
    return 1 if errors else 0


def self_test():
    cases = []

    def build(files):
        td = tempfile.TemporaryDirectory(prefix="yama-crc32-gate-")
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

    core = ("using System;\nnamespace YamaEngine.Core;\npublic static class Crc32 {\n"
            "    public const uint Polynomial = 0xEDB88320u;\n"
            "    static readonly uint[] Table = Build();\n}\n")
    consumer = "class A { uint F(byte[] d) => YamaEngine.Core.Crc32.Compute(d); }\n"

    case("收敛后的干净仓库（共享核心 + 委托方）→ 放行",
         {"YamaEngine/Core/Crc32.cs": core, "YamaEngine/Build/A.cs": consumer}, True)
    case("共享核心内 1 处多项式 → 放行", {"YamaEngine/Core/Crc32.cs": core}, True)
    case("新增独立逐位实现（多项式 + 表生成）→ 拦截",
         {"YamaEngine/Core/Crc32.cs": core,
          "YamaEngine/Build/B.cs": "class B { uint C(byte[] d){ uint c=0xFFFFFFFF; "
                                  "for(int j=0;j<8;j++) c=(c>>1)^0xEDB88320; return c; } }\n"
                                  "class B2 { uint[] GenerateTable() => new uint[256]; }\n"}, False)
    case("只在非共享文件出现多项式常量 → 拦截",
         {"YamaEngine/Build/B.cs": "class B { const uint P = 0xEDB88320u; }\n"}, False)
    case("表生成函数回升 → 拦截",
         {"YamaEngine/Core/Crc32.cs": core,
          "YamaEngine/Network/N.cs": "class N { uint[] BuildCrcTable() => new uint[256]; }\n"}, False)
    case("注释里的多项式与生成函数不冒充 → 放行",
         {"YamaEngine/Core/Crc32.cs": core,
          "YamaEngine/Build/A.cs": consumer +
          '// 多项式 0xEDB88320，旧实现 BuildCrcTable / GenerateTable 已移除\n'}, True)
    case("块注释里的假多项式不冒充 → 放行",
         {"YamaEngine/Core/Crc32.cs": core,
          "YamaEngine/Build/A.cs": consumer + '/* 0xEDB88320  BuildCrc32Table */\n'}, True)
    case("非 CRC 用途的 [ThreadStatic] 不受影响 → 放行",
         {"YamaEngine/Core/Crc32.cs": core,
          "YamaEngine/Diagnostics/P.cs": "using System;\nclass P { [ThreadStatic] static int x; }\n"}, True)

    good, total = sum(cases), len(cases)
    print(f"crc32_algorithm_gate --self-test: {'PASS' if good == total else 'FAIL'} ({good}/{total} cases)")
    return 0 if good == total else 1


def main():
    ap = argparse.ArgumentParser(description="CRC32 算法单一来源防回退门禁")
    ap.add_argument("--gate", action="store_true", help="叠加基线收敛门禁")
    ap.add_argument("--self-test", action="store_true", help="反例回归（8 例）")
    a = ap.parse_args()
    if a.self_test:
        return self_test()
    return gate()


if __name__ == "__main__":
    sys.exit(main())
