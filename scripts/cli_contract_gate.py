#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Yama CLI 契约门禁（纯 Python，无需 .NET SDK / Windows / GPU）。

把「契约、清单、命令入口、多平台一致性」做成可机器判定的检查，并用**仓库真实
模板数据**代替玩具样例跑一遍导出/烘焙/矩阵包的验收链路：

  A. 6 个平台导出契约与 3 个项目清单的字段/引用完整性
  B. Program.cs 分派与帮助、CliSupport 基建、四份命令的清单字段齐备性
  C. 按 export/cook 的真实清单规则从 Templates/Basic3D 对**全部 6 平台**造包，
     调用 verify_package.Verifier 断言 PASS；篡改 / 加未登记文件后断言拦截；恢复再 PASS
  D. 多平台一致性交叉核对：Cli.Platforms ↔ MapCookPlatform ↔
     CookPlatformConfig.ForPlatform ↔ Templates/Export ↔ ci/cli-e2e.yml，
     防止「加平台时漏一处」
  G. 清单文件名常量跨语言/跨脚本一致性：C# KnownMarkers ↔ verify_package.GENERATED ↔ 命令 marker 表
F. CLI 健壮性契约：输出目录按命令区分清单标记、参数解析边界的源码断言 + 等价语义回归
E. platform-matrix.json 报告校验器：用真实模板 + 真实引擎配置构造报告，
     断言放行、篡改配置列被拦截；若 ci/cli-e2e 产出的报告存在则实地核对

口径：这是对**契约与验收脚本**的真实数据核对，不是 C# 命令的运行实测；
后者需 .NET 10 环境（落地副本 ci/cli-e2e.yml 待 workflow scope 启用）。
退出码：有 ERROR 则 1；仅 WARN 则 0。报告写 artifacts/cli_contract_gate.json。
"""
import hashlib
import json
import pathlib
import re
import shutil
import sys
import tempfile
import uuid

HERE = pathlib.Path(__file__).resolve().parent
ROOT = HERE.parent
sys.path.insert(0, str(HERE))
import csharp_lex  # noqa: E402  与 pipeline_wiring_gate 共用 C# 词法屏蔽，避免口径漂移
import verify_package as vp  # noqa: E402  复用同一套验收实现，避免两份规则漂移

PLATFORMS = ("windows", "linux", "macos", "web", "android", "ios")
PROJECTS = ("Basic3D", "Basic2D", "NpcRealityDemo")
EXPORT_FIELDS = ("formatVersion", "platform", "displayName", "status", "renderer",
                 "runtimeBinary", "resourceRoot", "startupScene", "projectManifest",
                 "entryArgs", "requiredNative", "notes")
PROJECT_FIELDS = ("name", "engine", "formatVersion", "startupScene", "folders")
CLI_CONTRACT = {
    "YamaCLI/Program.cs": ('"export" => ExportCommand.Run(args),', '"matrix" => MatrixCommand.Run(args),',
                           '"cook" => CookCommand.Run(args),', '"scene" => SceneCommand.Run(args),',
                           "  export ", "  matrix ", "  cook ", "  scene "),
    "YamaCLI/CliSupport.cs": ("MarkRuntimeNotReady", "PrepareOutput", "CollectFiles", "CopyHash",
                              "HashFile", "CheckPlatform", "WriteManifest", "MapCookPlatform",
                              '"platform-matrix.json"'),
    "YamaCLI/ExportCommand.cs": ("yama-export-contract-package", "yama-export-manifest.json",
                                 "generatedAtUtc", "fileCount", "totalBytes", "sha256",
                                 "template.json", "ExportProject"),
    "YamaCLI/MatrixCommand.cs": ("yama-platform-matrix", "platform-matrix.json", "platformCount",
                                 "requestedPlatformCount", "failedCount", "totalFiles",
                                 "CookPlatformConfig.ForPlatform", "runtimeReady"),
    "YamaCLI/CookCommand.cs": ("yama-cook-manifest", "cook-manifest.json", "deterministicGuids",
                               "guidDerivation", "graphNodes", "cook-report.json", "AssetCooker",
                               "CookAll", "CookReport"),
    "YamaCLI/SceneCommand.cs": ("yama-scene-roundtrip", "scene-roundtrip.json", "objectsChecked",
                                "checkedFields", "mismatchCount", "verdict", "Materialize", "TryLoad"),
}

COOK_CONFIG_FIELDS = ("DefaultTextureFormat", "NormalMapFormat", "HdrFormat",
                      "DefaultAudioCodec", "DefaultSampleRate", "SupportsMicroCluster",
                      "SupportsMeshShaders", "MaxTextureResolution")


def parse_platform_map():
    """从 CliSupport.cs 的 MapCookPlatform switch 解析 平台名 -> 枚举名。"""
    s = source_view("YamaCLI/CliSupport.cs")
    m = re.search(r"MapCookPlatform\(string p\).*?=> p switch\s*\{(.*?)\};", s, re.S)
    if not m:
        return {}, ""
    body = m.group(1)
    result = {}
    fallback = ""
    for key, enum in re.findall(r'"(\w+)"\s*=>\s*CookTargetPlatform\.(\w+)\s*,', body):
        result[key] = enum
    f = re.search(r"_\s*=>\s*CookTargetPlatform\.(\w+)", body)
    if f:
        fallback = f.group(1)
    return result, fallback


def parse_cook_configs():
    """从 AssetCooker.cs 的 ForPlatform 块解析 {枚举名: {引擎字段: 值}}。"""
    s = source_view("YamaEngine/Assets/AssetCooker.cs")
    i = s.find("public static CookPlatformConfig ForPlatform")
    if i < 0:
        return {}
    body = s[i:i + 6000]
    out = {}
    for enum, block in re.findall(
            r"CookTargetPlatform\.(\w+)\s*=>\s*new CookPlatformConfig\s*\{(.*?)\}", body, re.S):
        cfg = {}
        for field in COOK_CONFIG_FIELDS:
            # C# 允许对象初始化器最后一项不带逗号（ForPlatform 中 SupportsMeshShaders 即如此）
            m = re.search(rf"\b{field}\s*=\s*(?:[\w.]+\.)?([\w]+)\s*,?", block)
            if not m:
                continue
            raw = m.group(1)
            cfg[field] = {"true": True, "false": False}.get(raw, int(raw) if raw.isdigit() else raw)
        out[enum] = cfg
    return out


def source_view(rel):
    """读取源码的**可判定视图**：剔除注释，但保留字符串内容。

    反例复现过：把所有真实修复代码删掉、只在注释里写回同样的 token，
    旧版 `text()` 仍让 F/G 组与 CLI_CONTRACT 断言全部 PASS —— 注释冒充修复。
    `.cs` 走 csharp_lex.comments_only（词法级，能正确处理 `"http://x"` 里的 `//`）；
    `.py` / `.yml` 用行首 `#` 注释剔除；其余文件（JSON 等）原样返回。
    """
    p = ROOT / rel
    if not p.is_file():
        return ""
    s = p.read_text(encoding="utf-8-sig", errors="replace")
    if rel.endswith(".cs"):
        return csharp_lex.comments_only(s)
    if rel.endswith((".py", ".yml", ".yaml")):
        return "\n".join("" if l.lstrip().startswith("#") else l for l in s.splitlines())
    return s


class Gate:
    def __init__(self):
        self.errors, self.checks = [], []

    def check(self, ok, name, detail=""):
        self.checks.append({"name": name, "pass": bool(ok), "detail": detail})
        if not ok:
            self.errors.append(f"[{name}] {detail}")

    def text(self, rel):
        return source_view(rel)

    def a_contracts(self):
        for platform in PLATFORMS:
            rel = f"Templates/Export/{platform}/template.json"
            p = ROOT / rel
            if not p.is_file():
                self.check(False, "export-contract", f"缺失 {rel}")
                continue
            try:
                t = json.loads(p.read_text(encoding="utf-8"))
            except Exception as e:
                self.check(False, "export-contract", f"{rel} JSON 非法: {e}")
                continue
            missing = [k for k in EXPORT_FIELDS if k not in t]
            self.check(not missing, "export-contract",
                       f"{rel} 缺字段 {missing}" if missing else f"{platform} OK")
            self.check(t.get("formatVersion") == 1 and t.get("platform") == platform,
                       "export-contract", f"{rel} formatVersion/platform 不符")
            self.check(isinstance(t.get("entryArgs"), list) and
                       isinstance(t.get("requiredNative"), list) and
                       isinstance(t.get("notes"), str) and bool(t["notes"].strip()),
                       "export-contract", f"{rel} entryArgs/requiredNative/notes 非法")

        for name in PROJECTS:
            rel = f"Templates/{name}/yama.project.json"
            p = ROOT / rel
            if not p.is_file():
                self.check(False, "project-manifest", f"缺失 {rel}")
                continue
            j = json.loads(p.read_text(encoding="utf-8"))
            missing = [k for k in PROJECT_FIELDS if k not in j]
            self.check(not missing, "project-manifest",
                       f"{rel} 缺字段 {missing}" if missing else f"{name} OK")
            scene = ROOT / "Templates" / name / j.get("startupScene", "").replace("/", pathlib.os.sep)
            self.check(scene.is_file(), "project-manifest", f"{rel} startupScene 不存在: {scene}")
            self.check(j.get("engine") == "Yama Engine" and j.get("formatVersion") == 1,
                       "project-manifest", f"{rel} engine/formatVersion 不符")

    def b_cli_contract(self):
        for rel, tokens in CLI_CONTRACT.items():
            s = self.text(rel)
            missing = [t for t in tokens if t not in s]
            self.check(not missing, "cli-contract",
                       f"{rel} 缺契约 token {missing}" if missing else f"{rel} OK")
        support = self.text("YamaCLI/CliSupport.cs")
        self.check("runtimeReady" in support and "runtimeReadyReason" in support,
                   "cli-contract", "CliSupport 缺 runtimeReady 诚实标注")

    def d_platform_consistency(self):
        """多平台一致性：5 个数据源必须覆盖同一组平台，防止漏接。"""
        support = self.text("YamaCLI/CliSupport.cs")
        m = re.search(r"Platforms\s*=\s*\{([^}]*)\}", support)
        cli_platforms = set(re.findall(r'"(\w+)"', m.group(1))) if m else set()
        self.check(cli_platforms == set(PLATFORMS), "platform-consistency",
                   f"Cli.Platforms 覆盖 {len(cli_platforms)} 平台，与门禁常量一致"
                   if cli_platforms == set(PLATFORMS) else
                   f"Cli.Platforms={sorted(cli_platforms)} 应为 {sorted(PLATFORMS)}")

        pmap, fallback = parse_platform_map()
        covered = set(pmap) | ({"web"} if fallback else set())
        missing_map = sorted(set(PLATFORMS) - covered)
        self.check(not missing_map, "platform-consistency",
                   "MapCookPlatform 覆盖全部 6 平台" if not missing_map else
                   f"MapCookPlatform 未覆盖 {missing_map}")
        self.check(bool(fallback), "platform-consistency",
                   "MapCookPlatform 有 _ => WebAssembly 兜底分支" if fallback else
                   "MapCookPlatform 缺 _ => 兜底分支（web 走 WebAssembly）")

        configs = parse_cook_configs()
        missing_cfg = [p for p in PLATFORMS
                       if pmap.get(p, fallback) not in configs
                       or any(f not in configs[pmap.get(p, fallback)] for f in COOK_CONFIG_FIELDS)]
        self.check(not missing_cfg, "platform-consistency",
                   f"CookPlatformConfig.ForPlatform 提供 {len(configs)} 组完整配置" if not missing_cfg else
                   f"CookPlatformConfig.ForPlatform 缺配置或字段: {missing_cfg}")

        template_dirs = {p.name for p in (ROOT / "Templates/Export").iterdir() if p.is_dir()}
        missing_tpl = sorted(set(PLATFORMS) - template_dirs)
        self.check(not missing_tpl, "platform-consistency",
                   "Templates/Export 提供全部 6 平台契约" if not missing_tpl else
                   f"Templates/Export 缺平台目录: {missing_tpl}")

        e2e = self.text("ci/cli-e2e.yml")
        e2e_platforms = set(re.findall(r"'(windows|linux|macos|web|android|ios)'", e2e))
        missing_e2e = sorted(set(PLATFORMS) - e2e_platforms)
        self.check(not missing_e2e, "platform-consistency",
                   "ci/cli-e2e.yml 平台循环覆盖全部 6 平台" if not missing_e2e else
                   f"ci/cli-e2e.yml 平台循环缺: {missing_e2e}")
        self.check("matrix Templates/Basic3D" in e2e, "platform-consistency",
                   "ci/cli-e2e.yml 含 yama matrix 全平台调用" if "matrix Templates/Basic3D" in e2e else
                   "ci/cli-e2e.yml 缺 yama matrix 全平台调用")
        return configs, pmap, fallback

    @staticmethod
    def source_files(project):
        files = []
        for full in sorted(project.rglob("*")):
            if not full.is_file():
                continue
            rel = full.relative_to(project).as_posix()
            if rel.startswith(("Library/", "Builds/", ".git/")):
                continue
            files.append((full, rel))
        files.sort(key=lambda x: x[1])
        return files

    def make_export_package(self, pkg, project, platform="windows"):
        t = json.loads((ROOT / f"Templates/Export/{platform}/template.json").read_text(encoding="utf-8"))
        entries, total = [], 0
        for full, rel in self.source_files(project):
            target = pkg / rel.replace("/", pathlib.os.sep)
            target.parent.mkdir(parents=True, exist_ok=True)
            digest, size = vp.sha256_size(full)
            shutil.copyfile(full, target)
            total += size
            entries.append({"path": rel, "bytes": size, "sha256": digest})
        m = {
            "formatVersion": 1, "kind": vp.EXPORT_KIND, "engine": "Yama Engine",
            "generatedAtUtc": "2026-01-01T00:00:00Z", "projectManifest": "yama.project.json",
            "platform": platform, "displayName": t["displayName"], "templateStatus": t["status"],
            "renderer": t["renderer"], "runtimeBinary": t["runtimeBinary"],
            "resourceRoot": t["resourceRoot"], "startupScene": t["startupScene"],
            "entryArgs": t["entryArgs"], "requiredNative": t["requiredNative"],
            "runtimeReady": False, "runtimeReadyReason": t["notes"],
            "fileCount": len(entries), "totalBytes": total, "files": entries,
        }
        (pkg / vp.EXPORT_MANIFEST).write_text(json.dumps(m, ensure_ascii=False, indent=2), encoding="utf-8")
        shutil.copyfile(ROOT / f"Templates/Export/{platform}/template.json", pkg / "template.json")
        return m

    def make_cook_package(self, pkg, project, platform="windows", target="Windows"):
        entries, total = [], 0
        for full, rel in self.source_files(project):
            target_path = pkg / rel.replace("/", pathlib.os.sep)
            target_path.parent.mkdir(parents=True, exist_ok=True)
            digest, size = vp.sha256_size(full)
            shutil.copyfile(full, target_path)
            total += size
            entries.append({"path": rel, "bytes": size, "sha256": digest,
                            "assetType": "Config", "guid": str(uuid.UUID(bytes=hashlib.md5(
                                ("yama-cook:" + rel).encode("utf-8")).digest()))})
        m = {
            "formatVersion": 1, "kind": vp.COOK_KIND, "engine": "Yama Engine",
            "project": "Basic3D", "platform": platform, "targetPlatform": target,
            "deterministicGuids": True,
            "guidDerivation": 'MD5(UTF8("yama-cook:" + relativePath)) -> Guid',
            "graphNodes": len(entries) + 1, "graphEdges": len(entries),
            "missingReferences": 0, "cookSuccessCount": len(entries), "cookFailureCount": 0,
            "runtimeReady": False, "runtimeReadyReason": "契约清单，非运行时包。",
            "fileCount": len(entries), "totalBytes": total, "files": entries,
        }
        (pkg / vp.COOK_MANIFEST).write_text(json.dumps(m, ensure_ascii=False, indent=2), encoding="utf-8")
        return m

    @staticmethod
    def matrix_row(platform, target, cfg, template, file_count, total_bytes):
        row = {
            "platform": platform, "targetPlatform": target,
            "displayName": template["displayName"], "templateStatus": template["status"],
            "renderer": template["renderer"], "runtimeBinary": template["runtimeBinary"],
            "resourceRoot": template["resourceRoot"], "startupScene": template["startupScene"],
            "manifestPath": f"export-{platform}/yama-export-manifest.json",
            "fileCount": file_count, "totalBytes": total_bytes, "runtimeReady": False,
        }
        for col, engine_key in vp.MATRIX_CONFIG_FIELDS.items():
            row[col] = cfg[engine_key]
        return row

    def make_matrix(self, pkg, rows, project="Basic3D"):
        m = {
            "formatVersion": 1, "kind": vp.MATRIX_KIND, "engine": "Yama Engine",
            "project": project, "startupScene": "Content/Scenes/Main.yama",
            "platformCount": len(rows), "requestedPlatformCount": len(PLATFORMS),
            "failedCount": 0,
            "totalFiles": sum(r["fileCount"] for r in rows),
            "totalBytes": sum(r["totalBytes"] for r in rows),
            "runtimeReady": False,
            "runtimeReadyReason": "契约/配置矩阵，非可运行发行包。",
            "platforms": rows,
        }
        (pkg / vp.MATRIX_MANIFEST).write_text(json.dumps(m, ensure_ascii=False, indent=2), encoding="utf-8")
        return m

    def c_real_data(self, configs, pmap, fallback):
        project = ROOT / "Templates" / "Basic3D"
        if not project.is_dir():
            self.check(False, "real-data", "Templates/Basic3D 不存在")
            return
        with tempfile.TemporaryDirectory(prefix="yama-cli-gate-") as td:
            root = pathlib.Path(td)

            def run(kind, pkg, proj=None, cfg=None):
                v = vp.Verifier()
                if kind == "export": v.verify_export(pkg)
                elif kind == "matrix": v.verify_matrix(pkg, cfg)
                else: v.verify_cook(pkg, proj)
                return v

            # ── 6 平台 export / cook 包：真实模板数据逐平台验收 ──
            matrix_root = root / "matrix"
            matrix_root.mkdir()
            rows = []
            for platform in PLATFORMS:
                ep = matrix_root / f"export-{platform}"
                ep.mkdir()
                em = self.make_export_package(ep, project, platform)
                v = run("export", ep)
                self.check(not v.errors, "real-data",
                           f"{platform} 导出包应 PASS: " + "; ".join(v.errors[:3]))

                cp = root / f"cook-{platform}"
                cp.mkdir()
                target = pmap.get(platform, fallback)
                cm = self.make_cook_package(cp, project, platform, target)
                v = run("cook", cp, project)
                self.check(not v.errors, "real-data",
                           f"{platform} cook 包 + --project 实地核对应 PASS: " + "; ".join(v.errors[:3]))
                self.check(cm["targetPlatform"] == target, "real-data",
                           f"{platform} cook targetPlatform 应为 {target}")

                t = json.loads((ROOT / f"Templates/Export/{platform}/template.json").read_text(encoding="utf-8"))
                rows.append(self.matrix_row(platform, target, configs[target], t,
                                            em["fileCount"], em["totalBytes"]))

            # ── 篡改与未登记文件拦截（以 windows 子包做真实数据样本）──
            ep = matrix_root / "export-windows"
            victim = ep / "Content" / "Scenes" / "Main.yama"
            original = victim.read_bytes()
            victim.write_bytes(original + b"\n")
            v = run("export", ep)
            self.check(any("SHA256 不符" in e for e in v.errors), "real-data",
                       "篡改真实场景文件应被 SHA256 拦截")
            victim.write_bytes(original)
            self.check(not run("export", ep).errors, "real-data", "恢复后应重新 PASS")
            orphan = ep / "Content" / "unlisted.txt"
            orphan.write_bytes(b"orphan\n")
            v = run("export", ep)
            self.check(any("[EXTRA]" in e for e in v.errors), "real-data",
                       "未登记文件应被 [EXTRA] 拦截")
            orphan.unlink()

            # ── E：矩阵报告校验器（真实模板 + 真实引擎配置）──
            self.make_matrix(matrix_root, rows)
            v = run("matrix", matrix_root, cfg=configs)
            self.check(not v.errors, "matrix-report",
                       "6 平台矩阵报告应 PASS: " + "; ".join(v.errors[:3]))
            saved = rows[0]["defaultTextureFormat"]
            rows[0]["defaultTextureFormat"] = "TAMPERED"
            self.make_matrix(matrix_root, rows)
            v = run("matrix", matrix_root, cfg=configs)
            self.check(any("[MATRIX]" in e and "defaultTextureFormat" in e for e in v.errors),
                       "matrix-report", "篡改配置列应被引擎配置比对拦截")
            rows[0]["defaultTextureFormat"] = saved
            self.make_matrix(matrix_root, rows)
            self.check(not run("matrix", matrix_root, cfg=configs).errors,
                       "matrix-report", "恢复后矩阵报告应重新 PASS")

            # 若 ci/cli-e2e 已产出报告，做实地核对（本环境通常不存在，信息项）
            live = ROOT / "artifacts/cli-e2e/matrix/platform-matrix.json"
            if live.parent.is_dir():
                v = run("matrix", live.parent, cfg=configs)
                self.check(not v.errors, "matrix-report",
                           "cli-e2e 产出的矩阵报告应 PASS: " + "; ".join(v.errors[:3]))

    def f_cli_hardening(self):
        """F. CLI 健壮性契约 + 等价语义回归。

        口径：下面的 Python 模拟**不是 C# 运行实测**，只用于锁定修复后的语义；
        C# 侧由云端 `-warnaserror` 编译背书，源码 token 断言防止模拟与实现漂移。
        """
        support = self.text("YamaCLI/CliSupport.cs")
        for token, why in (
            ("expectedMarker", "PrepareOutput 须按命令区分清单标记"),
            ("参数 {key} 缺少值", "缺值须有明确文案"),
            ("参数 {key} 重复", "重复参数须有明确文案"),
            ("allowed.Contains(args[i + 1])", "不得把参数名当作值吞掉"),
            ("EnumerateFileSystemEntries", "空目录须允许复用"),
            ("KnownMarkers", "已知清单集合须保留供文案/契约核对"),
            ("EnsureReportOutput", "报告型命令须有不删目录的输出守卫"),
            ("拒绝写入", "报告守卫须明确区分「拒绝写入」而非「拒绝覆盖」"),
        ):
            self.check(token in support, "cli-hardening",
                       f"CliSupport 含 {why}" if token in support else
                       f"CliSupport 缺修复 token: {token}")

        # 报告守卫必须保持「不删除任何目录」：这是 PR #196 有意保留 SceneCommand 差异的原因。
        body = re.search(r"EnsureReportOutput\(.*?\n\s*\{(.*?)\n\s*\}", support, re.S)
        self.check(body is not None and "Directory.Delete" not in body.group(1), "cli-hardening",
                   "EnsureReportOutput 不删除目录（保持无数据丢失风险）"
                   if body and "Directory.Delete" not in body.group(1) else
                   "EnsureReportOutput 缺失或意外含 Directory.Delete")

        # 每个命令必须把自己的清单名传给输出守卫
        own = {
            "YamaCLI/ExportCommand.cs": ("PrepareOutput", "yama-export-manifest.json"),
            "YamaCLI/CookCommand.cs": ("PrepareOutput", "cook-manifest.json"),
            "YamaCLI/MatrixCommand.cs": ("PrepareOutput", "platform-matrix.json"),
            "YamaCLI/SceneCommand.cs": ("EnsureReportOutput", "scene-roundtrip.json"),
        }
        for rel, (fn, marker) in own.items():
            s = self.text(rel)
            m = re.search(rf'{fn}\(destination,\s*"([^"]+)"\)', s)
            self.check(m is not None and m.group(1) == marker, "cli-hardening",
                       f"{rel} {fn} 标记正确 ({marker})" if m and m.group(1) == marker else
                       f"{rel} {fn} 应传 {marker}，实际 {m.group(1) if m else '缺失'}")

        def parse(args, start, allowed):
            """等价模拟修复后的 TryParseOptions 语义。"""
            opts = {}
            i = start
            while i < len(args):
                key = args[i]
                if key not in allowed:
                    return None, f"无法识别的参数: {key}"
                if i + 1 >= len(args) or args[i + 1] in allowed:
                    return None, f"参数 {key} 缺少值"
                if key in opts:
                    return None, f"参数 {key} 重复"
                opts[key] = args[i + 1]
                i += 2
            return opts, None

        def prepare(entries, marker):
            """等价模拟修复后的 PrepareOutput 语义：返回 (allowed, reason)。"""
            if not entries:
                return True, "空目录复用"
            if marker not in entries:
                return False, "非本命令生成，拒绝覆盖"
            return True, "本命令生成，重建"

        cases = [
            ("合法 export 参数", ("export", "Templates/Basic3D", "--platform", "windows",
                                  "--out", "artifacts/x"), 2, ("--platform", "--out"), True, None),
            ("未知参数", ("export", "Templates/Basic3D", "--bogus", "v"), 2,
             ("--platform", "--out"), False, "无法识别的参数"),
            ("末尾缺值", ("export", "Templates/Basic3D", "--platform"), 2,
             ("--platform", "--out"), False, "参数 --platform 缺少值"),
            ("参数名被当值", ("export", "Templates/Basic3D", "--platform", "--out", "x"), 2,
             ("--platform", "--out"), False, "参数 --platform 缺少值"),
            ("重复参数", ("export", "Templates/Basic3D", "--out", "a", "--out", "b"), 2,
             ("--platform", "--out"), False, "参数 --out 重复"),
            ("matrix 仅 --out 合法", ("matrix", "Templates/Basic3D", "--out", "m"), 2,
             ("--out",), True, None),
            ("matrix 不接受 --platform", ("matrix", "Templates/Basic3D", "--platform", "windows"), 2,
             ("--out",), False, "无法识别的参数"),
        ]
        for name, args, start, allowed, ok, err_kw in cases:
            opts, err = parse(list(args), start, list(allowed))
            good = (opts is not None) == ok and (err_kw is None or (err or "").startswith(err_kw))
            self.check(good, "cli-hardening", f"{name}: {'PASS' if good else f'FAIL err={err}'}")

        # 输出目录语义：空目录复用 / 跨命令误删被拦 / 本命令重建放行
        for name, entries, marker, want in (
            ("空目录直接复用", set(), "yama-export-manifest.json", True),
            ("export 拒绝含 matrix 标记的目录", {"platform-matrix.json", "export-windows"},
             "yama-export-manifest.json", False),
            ("export 接受自己的标记", {"yama-export-manifest.json", "Assets"},
             "yama-export-manifest.json", True),
            ("cook 拒绝含 export 标记的目录", {"yama-export-manifest.json"},
             "cook-manifest.json", False),
            ("matrix 接受自己的标记", {"platform-matrix.json", "export-windows"},
             "platform-matrix.json", True),
        ):
            got, reason = prepare(entries, marker)
            self.check(got == want, "cli-hardening",
                       f"{name}: {'PASS' if got == want else f'FAIL reason={reason}'}")

        def ensure_report(entries, marker):
            """等价模拟 EnsureReportOutput：返回 (allowed, deleted, reason)。deleted 恒为 False。"""
            if entries and marker not in entries:
                return False, False, "非本命令生成，拒绝写入"
            return True, False, "空目录或本命令生成，允许覆盖写报告"

        for name, entries, marker, want in (
            ("scene 空目录允许写入", set(), "scene-roundtrip.json", True),
            ("scene 拒绝向无关非空目录塞报告", {"yama.project.json", "Scenes"},
             "scene-roundtrip.json", False),
            ("scene 允许覆盖自己上次的报告", {"scene-roundtrip.json"},
             "scene-roundtrip.json", True),
            ("scene 拒绝把其他命令清单当自己的", {"yama-export-manifest.json"},
             "scene-roundtrip.json", False),
            ("scene 含自己标记与其他文件也允许", {"scene-roundtrip.json", "keep.txt"},
             "scene-roundtrip.json", True),
        ):
            got, deleted, reason = ensure_report(entries, marker)
            good = got == want and not deleted
            self.check(good, "cli-hardening",
                       f"{name}: {'PASS' if good else f'FAIL reason={reason}, deleted={deleted}'}（不删目录）")

    def g_manifest_consistency(self):
        """G. 清单文件名常量跨语言/跨脚本一致性（像 D 组锁平台一样锁清单名）。

        当前四处各自维护一份名单：C# `Cli.KnownMarkers`、`verify_package.py` 的
        `GENERATED`、本文件 F 组的 `own` 命令→marker 表、`CLI_CONTRACT` 里的 token。
        加第 5 个命令却漏改其中一处就会静默漂移，故交叉核对。
        """
        support = self.text("YamaCLI/CliSupport.cs")
        m = re.search(r"KnownMarkers\s*=\s*\{([^}]*)\}", support, re.S)
        cs = set(re.findall(r'"([\w.-]+\.json)"', m.group(1))) if m else set()

        vp = self.text("scripts/verify_package.py")
        consts = {}
        cm = re.search(r'(\w+),\s*(\w+),\s*(\w+)\s*=\s*\(\s*"([^"]+)",\s*"([^"]+)",\s*"([^"]+)"\s*\)', vp)
        if cm:
            consts = {cm.group(1): cm.group(4), cm.group(2): cm.group(5), cm.group(3): cm.group(6)}
        gm = re.search(r"GENERATED\s*=\s*\{([^}]*)\}", vp, re.S)
        # 按 token 还原：字符串字面量直接取，常量名走映射
        vp_set = set()
        if gm:
            body_txt = gm.group(1)
            for lit in re.findall(r'"([\w.-]+\.json)"', body_txt):
                vp_set.add(lit)
            for name in consts:
                if re.search(r"\b" + re.escape(name) + r"\b", body_txt):
                    vp_set.add(consts[name])

        # F 组 own 表：从本文件源码的 `own = { ... }` 字典块内解析，避免与手写
        # 常量表二次漂移；限定块内也避免把 `--self-test` 夹具里的样例字符串误当记录。
        gate_src = self.text("scripts/cli_contract_gate.py")
        own_block = re.search(r"\bown\s*=\s*\{(.*?)\n\s*\}", gate_src, re.S)
        own = re.findall(r'"YamaCLI/\w+\.cs":\s*\("(?:PrepareOutput|EnsureReportOutput)",\s*"([\w.-]+\.json)"\)',
                         own_block.group(1)) if own_block else []
        own_set = set(own)

        contract_jsons = set()
        for tok in CLI_CONTRACT.values():
            for t in tok:
                if isinstance(t, str) and t.endswith(".json"):
                    contract_jsons.add(t)

        self.check(bool(cs), "manifest-consistency",
                   f"Cli.KnownMarkers 解析到 {len(cs)} 个清单名" if cs else "Cli.KnownMarkers 解析失败")
        self.check(cs == vp_set, "manifest-consistency",
                   f"KnownMarkers 与 verify_package.GENERATED 一致 ({len(cs)})"
                   if cs == vp_set else
                   f"清单名漂移: C#={sorted(cs)} vs verify_package={sorted(vp_set)}")
        self.check(own_set == cs, "manifest-consistency",
                   f"{len(own)} 个命令的 marker 恰好覆盖 KnownMarkers"
                   if own_set == cs else
                   f"命令 marker 与 KnownMarkers 不一致: own={sorted(own_set)} vs C#={sorted(cs)}")
        # 方向是「契约须覆盖全部已知清单名」，而非「契约里不能有别的 .json」：
        # CLI_CONTRACT 还含 cook-report.json / template.json 等产物名，本就不属于标记集合。
        uncovered = cs - contract_jsons
        self.check(not uncovered, "manifest-consistency",
                   f"CLI_CONTRACT 覆盖全部 {len(cs)} 个 KnownMarkers"
                   if not uncovered else
                   f"CLI_CONTRACT 未覆盖清单名: {sorted(uncovered)}（加命令须同步登记）")

    def report(self):
        passed = sum(1 for c in self.checks if c["pass"])
        out = {"total": len(self.checks), "passed": passed,
               "failed": len(self.errors), "checks": self.checks}
        dest = ROOT / "artifacts"
        dest.mkdir(exist_ok=True)
        (dest / "cli_contract_gate.json").write_text(
            json.dumps(out, ensure_ascii=False, indent=2), encoding="utf-8")
        for e in self.errors: print(f"  [ERROR] {e}")
        print(f"cli_contract_gate: {'PASS' if not self.errors else 'FAIL'} "
              f"({passed}/{len(self.checks)} checks, report: artifacts/cli_contract_gate.json)")
        return 1 if self.errors else 0


def self_test():
    """source_view 反例回归：注释不得冒充契约/修复 token，字符串文案须保留。"""
    global ROOT
    cases = []
    with tempfile.TemporaryDirectory(prefix="yama-cli-contract-") as td:
        old = ROOT
        ROOT = pathlib.Path(td)
        try:
            def case(name, rel, content, token, want):
                p = ROOT / rel
                p.parent.mkdir(parents=True, exist_ok=True)
                p.write_text(content, encoding="utf-8")
                got = token in source_view(rel)
                ok = got == want
                cases.append(ok)
                print(f"  [{'PASS' if ok else 'FAIL'}] {name} (命中={got}, 期望={want})")

            cs = "YamaCLI/CliSupport.cs"
            case("C# // 注释里写修复 token → 不命中", cs,
                 'class X {\n    // 参数 {key} 重复\n    void F() { }\n}\n', "参数 {key} 重复", False)
            case("C# 块注释里写修复 token → 不命中", cs,
                 'class X {\n    /* 参数 {key} 缺少值 */\n    void F() { }\n}\n', "参数 {key} 缺少值", False)
            case("C# 跨行块注释里写修复 token → 不命中", cs,
                 'class X {\n    /*\n     * EnsureReportOutput\n     */\n    void F() { }\n}\n', "EnsureReportOutput", False)
            case("C# 字符串里的错误文案 → 命中", cs,
                 'class X { void F() { error = "参数 {key} 重复"; } }\n', "参数 {key} 重复", True)
            case("C# 字符串里的 // 不误截同行代码 → 命中", cs,
                 'class X { void F() { var s = "http://x"; EnsureReportOutput(d, m); } }\n',
                 "EnsureReportOutput", True)
            case("C# 注释里的假平台映射 → 不命中", cs,
                 'class X {\n    // "windows" => CookTargetPlatform.Windows,\n}\n',
                 '"windows" => CookTargetPlatform.Windows', False)
            case("py 行首 # 注释里的 own 表行 → 不命中", "scripts/gate.py",
                 '# "YamaCLI/Extra.cs": ("PrepareOutput", "extra-manifest.json"),\nx = 1\n',
                 '"extra-manifest.json"', False)
            case("py 真实 own 表行 → 命中", "scripts/gate.py",
                 'own = {\n  "YamaCLI/Extra.cs": ("PrepareOutput", "extra-manifest.json"),\n}\n',
                 '"extra-manifest.json"', True)
            case("yml 行首 # 注释里的平台 → 不命中", "ci/e2e.yml",
                 "# - 'windows'\nsteps: []\n", "'windows'", False)
            case("yml 真实平台循环 → 命中", "ci/e2e.yml",
                 "steps:\n  - run: loop 'windows'\n", "'windows'", True)
        finally:
            ROOT = old

    good, total = sum(cases), len(cases)
    print(f"cli_contract_gate --self-test: {'PASS' if good == total else 'FAIL'} ({good}/{total} cases)")
    return 0 if good == total else 1


def main():
    import argparse
    ap = argparse.ArgumentParser(description="Yama CLI 契约门禁")
    ap.add_argument("--self-test", action="store_true", help="源码视图反例回归（10 例）")
    a = ap.parse_args()
    if a.self_test:
        return self_test()

    g = Gate()
    try:
        g.a_contracts()
        g.b_cli_contract()
        configs, pmap, fallback = g.d_platform_consistency()
        g.c_real_data(configs, pmap, fallback)
        g.f_cli_hardening()
        g.g_manifest_consistency()
    except Exception as ex:
        g.check(False, "fatal", f"{type(ex).__name__}: {ex}")
    return g.report()


if __name__ == "__main__":
    sys.exit(main())
