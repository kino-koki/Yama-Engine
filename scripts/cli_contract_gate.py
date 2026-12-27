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
    s = (ROOT / "YamaCLI/CliSupport.cs").read_text(encoding="utf-8-sig", errors="replace")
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
    s = (ROOT / "YamaEngine/Assets/AssetCooker.cs").read_text(encoding="utf-8-sig", errors="replace")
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


class Gate:
    def __init__(self):
        self.errors, self.checks = [], []

    def check(self, ok, name, detail=""):
        self.checks.append({"name": name, "pass": bool(ok), "detail": detail})
        if not ok:
            self.errors.append(f"[{name}] {detail}")

    def text(self, rel):
        p = ROOT / rel
        return p.read_text(encoding="utf-8-sig", errors="replace") if p.is_file() else ""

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


def main():
    g = Gate()
    try:
        g.a_contracts()
        g.b_cli_contract()
        configs, pmap, fallback = g.d_platform_consistency()
        g.c_real_data(configs, pmap, fallback)
    except Exception as ex:
        g.check(False, "fatal", f"{type(ex).__name__}: {ex}")
    return g.report()


if __name__ == "__main__":
    sys.exit(main())
