#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""SHA-256 热路径防回退门禁（纯 Python，无需 .NET SDK / Windows / GPU）。

PR #203 把全仓「一次性 SHA256.Create()」与三段式 hex 格式化收敛到
`YamaEngine/Core/HashUtil.cs`。本门禁在**仅剔注释、保留字符串**的 C# 视图上
（复用 `csharp_lex.comments_only`，保证注释里的示例模式不冒充真实代码）
扫描以下三类分配热点，与基线比较：

  A. `(System.Security.Cryptography.)SHA256.Create()`  每次分配并初始化
     HashAlgorithm 实例，一次性 ComputeHash 场景应改用 SHA256.HashData。
     **唯一例外**：`Packages/PackageManager.cs` 的 TransformBlock 增量哈希
     确实需要 HashAlgorithm 接口，显式登记在 ALLOWED_CREATE。
  B. `BitConverter.ToString(x).Replace("-", "").ToLowerInvariant()`
     3 次字符串分配（95 字符带连字符中间串 + Replace 新串 + ToLower 新串）。
  C. `Convert.ToHexString(x).ToLowerInvariant()`  2 次分配。

B/C 应改用 `Convert.ToHexStringLower` 一次分配。**三类结果/格式逐字节不变**，
因此清点是纯粹的内存与对象分配收敛，不改变任何缓存键或签名口径。

--gate：断言三类计数只减不增、create 仅出现在登记例外内。
--self-test：构造临时仓库验证放行与各类拦截（含注释冒充反例）。
退出码：有 ERROR 则 1。报告写 artifacts/hash_hotspot.json。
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
import csharp_lex  # noqa: E402  复用 C# 词法屏蔽，避免口径漂移

ENGINE = ROOT / "YamaEngine"
REPORT = ROOT / "artifacts" / "hash_hotspot.json"

PATTERNS = {
    "create": re.compile(r'(?:System\.Security\.Cryptography\.)?SHA256\.Create\(\)'),
    # 注意：不能用 [^)]* 限定参数，真实代码里会出现嵌套括号，例如
    #   BitConverter.ToString(SHA256.HashData(File.ReadAllBytes(path)))
    # 旧正则会在第一个 ')' 处截断从而漏报（反例实测抓到过）。
    # 直接数特征尾部：`.Replace("-","")` 就是「带连字符 hex 中间串」的标志，
    # 任何正常的业务字符串处理都不会这么写；它同时覆盖大小写两种 hex 口径。
    "hex3": re.compile(r'\.Replace\("-", ""\)'),
    "hex2": re.compile(r'Convert\.ToHexString\(.*?\)\.ToLowerInvariant\(\)'),
}
# 真正需要 HashAlgorithm 接口的增量哈希，唯一允许保留 SHA256.Create() 的位置。
ALLOWED_CREATE = ("YamaEngine/Packages/PackageManager.cs",)
# 收敛后的基线：全仓仅剩 1 处必要的增量哈希实例，两段/三段式 hex 全部清零。
BASELINE = {"create": 1, "hex3": 0, "hex2": 0}


def scan(root):
    """返回 (计数 dict, 逐文件明细 dict)；仅在仅剔注释的 C# 视图上判定。"""
    counts = {k: 0 for k in PATTERNS}
    detail = {}
    base = pathlib.Path(root) / "YamaEngine"
    if not base.is_dir():
        return counts, detail
    for p in sorted(base.rglob("*.cs")):
        s = csharp_lex.comments_only(p.read_text(encoding="utf-8-sig", errors="replace"))
        v = {k: len(rx.findall(s)) for k, rx in PATTERNS.items()}
        for k in counts:
            counts[k] += v[k]
        if any(v.values()):
            detail[p.relative_to(pathlib.Path(root)).as_posix()] = v
    return counts, detail


def evaluate(root):
    """返回 (errors, counts, detail)。"""
    counts, detail = scan(root)
    errors = []
    for k, base in BASELINE.items():
        if counts[k] > base:
            errors.append(f"[hotspot-growth] {k} 热点数 {base} → {counts[k]}，"
                          f"不得回升（新代码请用 HashUtil / SHA256.HashData / ToHexStringLower）")
    for rel, v in detail.items():
        if v["create"] and rel not in ALLOWED_CREATE:
            errors.append(f"[unregistered-create] {rel} 出现未登记的 SHA256.Create()；"
                          f"TransformBlock 之外的场景须收敛到 HashUtil")
    for rel in ALLOWED_CREATE:
        v = detail.get(rel, {})
        if v.get("hex3") or v.get("hex2"):
            errors.append(f"[exception-dirty] 登记例外 {rel} 仍含多段式 hex 格式化")
    return errors, counts, detail


def gate():
    errors, counts, detail = evaluate(ROOT)
    REPORT.parent.mkdir(exist_ok=True)
    REPORT.write_text(json.dumps({
        "formatVersion": 1, "kind": "yama-hash-hotspot",
        "baseline": BASELINE, "counts": counts, "detail": detail,
        "allowedCreate": list(ALLOWED_CREATE), "errors": errors,
    }, ensure_ascii=False, indent=2), encoding="utf-8")
    for e in errors:
        print(f"  [ERROR] {e}")
    print(f"hash_hotspot_gate: {'PASS' if not errors else 'FAIL'} "
          f"(counts={counts}, report: artifacts/hash_hotspot.json)")
    return 1 if errors else 0


def self_test():
    cases = []

    def build(files):
        td = tempfile.TemporaryDirectory(prefix="yama-hash-hotspot-")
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
            errs, counts, _ = evaluate(root)
            ok = (not errs) == want
        finally:
            td.cleanup()
        cases.append(ok)
        print(f"  [{'PASS' if ok else 'FAIL'}] {name} (放行={not errs}, 期望={want})")

    clean = "using System;\nclass A { void F() { var x = HashUtil.Sha256HexLower(\"a\"); } }\n"
    case("收敛后的干净仓库 → 放行", {"YamaEngine/Core/A.cs": clean}, True)
    case("唯一登记例外（增量哈希）→ 放行",
         {"YamaEngine/Packages/PackageManager.cs":
          "using System;\nclass A { void F() { using var sha = SHA256.Create(); sha.TransformBlock(b,0,1,null,0); } }\n"},
         True)
    case("新增一次性 SHA256.Create() → 拦截",
         {"YamaEngine/Core/A.cs": clean,
          "YamaEngine/Build/B.cs": "class B { void F() { using var s = SHA256.Create(); } }\n"}, False)
    case("登记例外之外的 create → 拦截",
         {"YamaEngine/Packages/PackageManager.cs":
          "using System;\nclass A { void F() { using var sha = SHA256.Create(); sha.TransformBlock(b,0,1,null,0); } }\n",
          "YamaEngine/Build/B.cs": "class B { void F() { using var s = SHA256.Create(); } }\n"}, False)
    case("三段式 hex 回升 → 拦截",
         {"YamaEngine/Core/A.cs": clean,
          "YamaEngine/Build/B.cs":
          'class B { string F(byte[] h) => BitConverter.ToString(h).Replace("-", "").ToLowerInvariant(); }\n'}, False)
    case("两段式 hex 回升 → 拦截",
         {"YamaEngine/Core/A.cs": clean,
          "YamaEngine/Build/B.cs":
          'class B { string F(byte[] h) => Convert.ToHexString(h).ToLowerInvariant(); }\n'}, False)
    case("注释里的假热点不冒充 → 放行",
         {"YamaEngine/Core/A.cs": clean +
          '// using var s = SHA256.Create();\n'
          '// return BitConverter.ToString(h).Replace("-", "").ToLowerInvariant();\n'
          '// return Convert.ToHexString(h).ToLowerInvariant();\n'}, True)
    case("块注释里的假热点不冒充 → 放行",
         {"YamaEngine/Core/A.cs": clean +
          '/* SHA256.Create();\n BitConverter.ToString(h).Replace("-", "").ToLowerInvariant(); */\n'}, True)
    case("登记例外自身带多段式 hex → 拦截",
         {"YamaEngine/Packages/PackageManager.cs":
          "using System;\nclass A { void F() { using var sha = SHA256.Create(); }\n"
          ' string G(byte[] h) => BitConverter.ToString(h).Replace("-", "").ToLowerInvariant(); }\n'}, False)

    good, total = sum(cases), len(cases)
    print(f"hash_hotspot_gate --self-test: {'PASS' if good == total else 'FAIL'} ({good}/{total} cases)")
    return 0 if good == total else 1


def main():
    ap = argparse.ArgumentParser(description="SHA-256 热路径防回退门禁")
    ap.add_argument("--gate", action="store_true", help="叠加基线收敛门禁（热点只减不增）")
    ap.add_argument("--self-test", action="store_true", help="反例回归（9 例）")
    a = ap.parse_args()
    if a.self_test:
        return self_test()
    return gate()


if __name__ == "__main__":
    sys.exit(main())
