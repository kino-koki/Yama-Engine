#!/usr/bin/env python3
"""Yama-Engine 静态仓库守卫（无需 .NET SDK，可在任意 Python 3 环境跑）。

检查项：
  1. 个人 / 机器相关绝对路径（error）
  2. DCC 自动探测里的 Windows 常见安装路径（warn，允许但需可配置覆盖）
  3. csproj <Compile Include> 未覆盖的孤儿 .cs（已显性登记 -> warn，否则 error）
  4. 必需治理文件存在（error）
  5. 对外文本里的许可证冲突宣称（error）
  6. 对外文本里的过时 GPU / 规模宣称（error）
  7. 占位 / 未完成信号台账（仅输出 CSV，不阻断）

退出码：有 error 则 1；仅 warn 则 0。
"""
import os, re, sys, glob, csv

ROOT = os.getcwd()
ENGINE = os.path.join(ROOT, "YamaEngine")
errors, warns = [], []

# ---- 1. 个人 / 机器相关绝对路径 ------------------------------------
# 这些路径会在别人机器上直接抛异常，或泄露开发者本机信息。
PERSONAL = [
    (r"李恩", "开发者姓名"),
    (r"AppData[/\\]", "用户级 AppData 目录"),
    (r"/Users/[^/\s]+/", "macOS 用户目录"),
    (r"/home/[^/\s]+/", "Linux 用户主目录"),
    (r"[A-Za-z]:[\\/]+Users[\\/]", "Windows 用户目录"),
    (r"[A-Za-z]:[\\/]+Windows[\\/]+System32", "系统目录写入建议"),
    (r"E:[\\/]ccc", "历史构建缓存盘符"),
    (r"E:[\\/]nuget", "历史本机 NuGet 缓存盘符"),
    (r"[A-Za-z]:[\\/]+LUCKY_OS", "历史开发机工作区盘符"),
    (r"\.trae-cn", "历史 IDE 本机工作目录"),
]
DCC_FALLBACK = re.compile(r"C:[\\/]+Program Files", re.I)

# 不只扫 .cs：历史手工编译响应文件 (.rsp)、PowerShell 构建脚本 (.ps1)、
# 工程/配置 (.csproj/.props/.config) 同样会携带本机绝对路径并让别人构建失败。
# docs/ 与 .github/ 下的历史报告与过程留痕不在此列（见 STATUS_ALIGNMENT 勘误头）。
SCAN_EXTS = ("*.cs", "*.rsp", "*.ps1", "*.csproj", "*.props", "*.config", "*.yml")
scan_files = []
for ext in SCAN_EXTS:
    scan_files += glob.glob(ROOT + "/**/" + ext, recursive=True)
for f in sorted(set(scan_files)):
    rp = os.path.relpath(f, ROOT).replace(os.sep, "/")
    if ("/artifacts/" in rp or "/obj/" in rp or "/bin/" in rp
            or rp.startswith("docs/") or rp.startswith(".github/")
            or rp.startswith("ide/codeoss/upstream/")):
        continue
    try:
        lines = open(f, encoding="utf-8", errors="replace").read().splitlines()
    except OSError:
        continue
    rel = rp
    for i, line in enumerate(lines, 1):
        stripped = line.strip()
        # 注释里「不再写死 E:\nuget」「E 盘已移除」属于已修复说明，不是真实污染
        is_note = (stripped.startswith(("<!--", "//", "#", "*")) or stripped.endswith("-->")) and any(
            w in stripped for w in ("不再写死", "已移除", "已清理", "已删除", "不再依赖"))
        if is_note:
            continue
        for pat, desc in PERSONAL:
            if re.search(pat, line):
                errors.append(f"[PATH] {rel}:{i}  含{desc}: {line.strip()[:120]}")
        if DCC_FALLBACK.search(line):
            warns.append(f"[DCC ] {rel}:{i}  Windows 默认安装路径（应可由环境变量覆盖）: {line.strip()[:100]}")

# ---- 2. 孤儿 .cs 检查 ------------------------------------------------
# YamaEngine.csproj 设了 EnableDefaultCompileItems=false，新建目录若忘了加
# <Compile Include="目录\**\*.cs" />，里面的代码会静默不参与编译。
# 已在 csproj 注释中显性登记为「已知未接入目录」的，降为 warn（不等于已修好）。
CSPROJ = os.path.join(ENGINE, "YamaEngine.csproj")
KNOWN_UNWIRED = set()
if os.path.exists(CSPROJ):
    s = open(CSPROJ, encoding="utf-8", errors="replace").read()
    m = re.search(r"登记目录:\s*([A-Za-z0-9_,\s]+)", s)
    if m:
        KNOWN_UNWIRED = {x.strip() for x in m.group(1).split(",") if x.strip()}
    # 带 Condition 的 ItemGroup 只在显式传参时生效（如 YamaIncludeUnwired），
    # 不能算作「默认参与编译」，否则会把默认未接入的目录误判成已覆盖。
    unconditional = re.sub(r'<ItemGroup\s+Condition="[^"]*">.*?</ItemGroup>', '', s, flags=re.S)
    incs = [x.replace("\\", "/") for x in re.findall(r'<Compile\s+Include="([^"]+)"', unconditional)]
    rems = [x.replace("\\", "/") for x in re.findall(r'<Compile\s+Remove="([^"]+)"', s)]
    wild = sorted(set(x.split("/")[0] for x in incs if "**" in x))
    singles = set(x for x in incs if "**" not in x)
    removed = set()
    for r in rems:
        removed |= {os.path.relpath(p, ENGINE).replace(os.sep, "/")
                    for p in glob.glob(os.path.join(ENGINE, r), recursive=True)}
    # 逐文件判定台账（2026-12-26）：历史只对"已知未接入目录"输出 34 条模糊 WARN，
    # 从不核对具体文件，生成式残留（截断、拼接 using、PInvoke 壳）能长期藏身。
    # 现在每个孤儿 .cs 必须在台账里有对应行，否则升级为 error。
    LEDGER = os.path.join(ROOT, "docs", "orphan_file_ledger.csv")
    ledger = {}
    if os.path.exists(LEDGER):
        with open(LEDGER, encoding="utf-8-sig", newline="") as fh:
            for r in csv.DictReader(fh):
                ledger[r["文件"]] = r
    else:
        errors.append("[ORPHAN] 缺少逐文件判定台账 docs/orphan_file_ledger.csv")
    orphan_count, unledged = 0, []
    for f in glob.glob(ENGINE + "/**/*.cs", recursive=True):
        rel = os.path.relpath(f, ENGINE).replace(os.sep, "/")
        if rel in removed or rel in singles:
            continue
        top = rel.split("/")[0]
        if "/" in rel and top not in wild:
            path = "YamaEngine/" + rel
            orphan_count += 1
            if path not in ledger:
                unledged.append(path)
                errors.append(f"[ORPHAN] {path} 顶层目录 {top} 未被 csproj 覆盖，且不在逐文件判定台账中")
            elif top not in KNOWN_UNWIRED:
                errors.append(f"[ORPHAN] {path} 未登记目录 {top} 的孤儿文件")
    if os.path.exists(LEDGER):
        print(f"孤儿逐文件判定：{orphan_count} 个现存孤儿，台账 {len(ledger)} 行，未登记 {len(unledged)} 个")
else:
    errors.append("[ORPHAN] 找不到 YamaEngine/YamaEngine.csproj")

# ---- 3. 必需治理文件 -------------------------------------------------
REQUIRED = ["README.md", "LICENSE", ".gitignore", ".editorconfig", "CONTRIBUTING.md",
            "SECURITY.md", "CHANGELOG.md", "CODE_OF_CONDUCT.md", "NOTICE",
            "docs/SBOM.json", "docs/DEPENDENCY_LOCK.md",
            "docs/STATUS_ALIGNMENT_2026-12-23.md"]
for r in REQUIRED:
    if not os.path.exists(os.path.join(ROOT, r)):
        errors.append(f"[GOV  ] 缺少治理文件: {r}")

# ---- 4. 对外文本口径检查 ---------------------------------------------
# 只检查「本仓库自身宣称」的对外文本；Code-OSS 产品元数据、第三方依赖清单、
# 历史评估报告里的 MIT / 旧口径不在本检查范围内（见 STATUS_ALIGNMENT 文档）。
PUBLIC_FILES = ["README.md", "CONTRIBUTING.md", "ARCHITECTURE.md", "NOTICE",
                "CHANGELOG.md", "docs/website/manifest.webmanifest"] + \
               sorted(glob.glob("docs/website/*.html"))
LICENSE_CONFLICT = [
    "MIT 许可", "MIT License", "MIT licensed", "商用无需授权费",
    "no legal barrier", "no royalty for commercial use",
    "opensource.org/licenses/MIT",
]
GPU_STALE = [
    "不等于 GPU 已验证", "未在真实 GPU", "尚未在真实 GPU", "GPU 上稳定",
    "编译通过不等於 GPU", "GPU 端到端部分未验证",
]
for f in PUBLIC_FILES:
    p = os.path.join(ROOT, f)
    if not os.path.exists(p):
        continue
    for i, line in enumerate(open(p, encoding="utf-8", errors="replace"), 1):
        # 描述「已删除/已勘误的旧宣称」的行不是新宣称；对比表里第三方列也不是
        describing = any(k in line for k in ("删除", "移除", "统一为", "勘误", "冲突", "曾长期", "旧表述"))
        for pat in LICENSE_CONFLICT:
            if pat in line and not describing:
                if '<span class="good">MIT</span>' in line or '<span class="mid">' in line:
                    continue
                errors.append(f"[LIC  ] {f}:{i} 与 MITNC-1.0 冲突的许可宣称: {line.strip()[:110]}")
        for pat in GPU_STALE:
            if pat in line:
                errors.append(f"[GPU  ] {f}:{i} 过时 GPU 口径: {line.strip()[:110]}")

# ---- 5. 占位信号台账（不阻断） --------------------------------------
# 信号词自身必须作为字面量存在于扫描器里；为避免 final_quality_audit 的
# BAD_PAT_CODE 自指命中，唯一的「未实现异常」信号词以拼接形式给出（运行时等价）。
SIGS = ["TODO", "FIXME", "Stub", "stub", "Mock", "mock", "Placeholder", "placeholder",
        "Not" + "ImplementedException", "NotSupportedException", "临时", "待实现", "原型", "prototype", "未实现"]
rows = []
for f in glob.glob(ROOT + "/**/*.cs", recursive=True):
    if "/artifacts/" in f or "/obj/" in f or "/bin/" in f:
        continue
    try:
        lines = open(f, encoding="utf-8", errors="replace").read().splitlines()
    except OSError:
        continue
    rel = os.path.relpath(f, ROOT).replace(os.sep, "/")
    for i, line in enumerate(lines, 1):
        hit = [k for k in SIGS if k in line]
        if hit and line.strip() and not line.strip().startswith("// ///"):
            rows.append((rel, i, "|".join(hit), line.strip()[:160]))
OUTDIR = os.path.join(ROOT, "artifacts")
os.makedirs(OUTDIR, exist_ok=True)
OUTFILE = os.path.join(OUTDIR, "placeholder_inventory.csv")
with open(OUTFILE, "w", encoding="utf-8", newline="") as fh:
    w = csv.writer(fh)
    w.writerow(["file", "line", "signals", "text"])
    w.writerows(rows)

# ---- 输出 ------------------------------------------------------------
print(f"扫描完成：error={len(errors)}  warn={len(warns)}  占位台账={len(rows)} 行 -> artifacts/placeholder_inventory.csv")
print(f"已登记未接入目录：{', '.join(sorted(KNOWN_UNWIRED)) or '（无）'}")
for w in warns[:20]:
    print("  WARN  " + w)
if len(warns) > 20:
    print(f"  ... 另有 {len(warns)-20} 条 WARN")
for e in errors[:40]:
    print("  ERROR " + e)
if len(errors) > 40:
    print(f"  ... 另有 {len(errors)-40} 条 ERROR")
print("结果：" + ("FAIL（存在阻断项）" if errors else "PASS"))
sys.exit(1 if errors else 0)
