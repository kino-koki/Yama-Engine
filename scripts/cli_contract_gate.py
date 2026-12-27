#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Yama CLI 契约门禁（纯 Python，无需 .NET SDK / Windows / GPU）。

把「契约、清单、命令入口」的一致性做成可机器判定的检查，并用**仓库真实模板数据**
代替玩具样例跑一遍导出/烘焙包的验收链路：

  A. 6 个平台导出契约与 3 个项目清单的字段/引用完整性
  B. Program.cs 分派与帮助、CliSupport 基建、三份命令的清单字段齐备性
  C. 按 export/cook 的真实清单规则从 Templates/Basic3D 造包，调用
     verify_package.Verifier 断言 PASS；篡改 / 加未登记文件后断言拦截；恢复再 PASS

口径：这是对**契约与验收脚本**的真实数据核对，不是 C# 命令的运行实测；
后者需 .NET 10 环境（落地副本 ci/cli-e2e.yml 待 workflow scope 启用）。
退出码：有 ERROR 则 1；仅 WARN 则 0。报告写 artifacts/cli_contract_gate.json。
"""
import hashlib
import json
import pathlib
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
    "YamaCLI/Program.cs": ('"export" => ExportCommand.Run(args),', '"cook" => CookCommand.Run(args),',
                           '"scene" => SceneCommand.Run(args),', "  export ", "  cook ", "  scene "),
    "YamaCLI/CliSupport.cs": ("MarkRuntimeNotReady", "PrepareOutput", "CollectFiles", "CopyHash",
                              "HashFile", "CheckPlatform", "WriteManifest", "MapCookPlatform"),
    "YamaCLI/ExportCommand.cs": ("yama-export-contract-package", "yama-export-manifest.json",
                                 "generatedAtUtc", "fileCount", "totalBytes", "sha256", "template.json"),
    "YamaCLI/CookCommand.cs": ("yama-cook-manifest", "cook-manifest.json", "deterministicGuids",
                               "guidDerivation", "graphNodes", "cook-report.json", "AssetCooker",
                               "CookAll", "CookReport"),
    "YamaCLI/SceneCommand.cs": ("yama-scene-roundtrip", "scene-roundtrip.json", "objectsChecked",
                                "checkedFields", "mismatchCount", "verdict", "Materialize", "TryLoad"),
}


class Gate:
    def __init__(self):
        self.errors, self.checks = [], []

    def check(self, ok, name, detail=""):
        self.checks.append({"name": name, "pass": bool(ok), "detail": detail})
        if not ok:
            self.errors.append(f"[{name}] {detail}")

    def text(self, rel):
        p = ROOT / rel
        return p.read_text(encoding="utf-8") if p.is_file() else ""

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

    def make_cook_package(self, pkg, project, platform="windows"):
        entries, total = [], 0
        for full, rel in self.source_files(project):
            target = pkg / rel.replace("/", pathlib.os.sep)
            target.parent.mkdir(parents=True, exist_ok=True)
            digest, size = vp.sha256_size(full)
            shutil.copyfile(full, target)
            total += size
            entries.append({"path": rel, "bytes": size, "sha256": digest,
                            "assetType": "Config", "guid": str(uuid.UUID(bytes=hashlib.md5(
                                ("yama-cook:" + rel).encode("utf-8")).digest()))})
        m = {
            "formatVersion": 1, "kind": vp.COOK_KIND, "engine": "Yama Engine",
            "project": "Basic3D", "platform": platform, "targetPlatform": "Windows",
            "deterministicGuids": True,
            "guidDerivation": 'MD5(UTF8("yama-cook:" + relativePath)) -> Guid',
            "graphNodes": len(entries) + 1, "graphEdges": len(entries),
            "missingReferences": 0, "cookSuccessCount": len(entries), "cookFailureCount": 0,
            "runtimeReady": False, "runtimeReadyReason": "契约清单，非运行时包。",
            "fileCount": len(entries), "totalBytes": total, "files": entries,
        }
        (pkg / vp.COOK_MANIFEST).write_text(json.dumps(m, ensure_ascii=False, indent=2), encoding="utf-8")
        return m

    def c_real_data(self):
        project = ROOT / "Templates" / "Basic3D"
        if not project.is_dir():
            self.check(False, "real-data", "Templates/Basic3D 不存在")
            return
        with tempfile.TemporaryDirectory(prefix="yama-cli-gate-") as td:
            root = pathlib.Path(td)
            ep, cp = root / "export", root / "cook"
            ep.mkdir(); cp.mkdir()
            self.make_export_package(ep, project)
            self.make_cook_package(cp, project)

            def run(kind, pkg, proj=None):
                v = vp.Verifier()
                if kind == "export": v.verify_export(pkg)
                else: v.verify_cook(pkg, proj)
                return v

            v = run("export", ep)
            self.check(not v.errors, "real-data",
                       "真实 Basic3D 导出包验收应 PASS: " + "; ".join(v.errors[:3]))
            v = run("cook", cp, project)
            self.check(not v.errors, "real-data",
                       "真实 Basic3D cook 包 + --project 实地核对应 PASS: " + "; ".join(v.errors[:3]))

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

            cv = run("cook", cp, project)
            self.check(cv.report() == 0, "real-data", "cook 包最终复核应 PASS")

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
        g.c_real_data()
    except Exception as ex:
        g.check(False, "fatal", f"{type(ex).__name__}: {ex}")
    return g.report()


if __name__ == "__main__":
    sys.exit(main())
