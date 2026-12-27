#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Yama 契约包静态验收（无需 .NET SDK / Windows / GPU）。

校验 `yama export` 产出的 yama-export-manifest.json 与 `yama cook` 产出的
cook-manifest.json：结构字段、逐文件 SHA256/字节数、包内文件登记完整性、
平台契约一致性，以及 runtimeReady 的诚实标注。

用法：
    python3 scripts/verify_package.py --package <目录> [--kind auto|export|cook]
                                      [--project <源项目目录>]
    python3 scripts/verify_package.py --self-test

退出码：0 = 通过；1 = 有 ERROR；仅 WARN 不阻断。
`--self-test` 会造最小包并故意破坏，验证「好包放行、坏包拦截」确实生效。
"""
import argparse
import hashlib
import json
import pathlib
import shutil
import sys
import tempfile
import uuid

PLATFORMS = {"windows", "linux", "macos", "web", "android", "ios"}
EXPORT_MANIFEST = "yama-export-manifest.json"
COOK_MANIFEST = "cook-manifest.json"
EXPORT_KIND = "yama-export-contract-package"
COOK_KIND = "yama-cook-manifest"


def sha256(path: pathlib.Path) -> str:
    h = hashlib.sha256()
    with path.open("rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


class Verifier:
    def __init__(self):
        self.errors = []
        self.warns = []
        self.infos = []

    def err(self, msg):
        self.errors.append(msg)

    def warn(self, msg):
        self.warns.append(msg)

    @staticmethod
    def load_json(path):
        try:
            return json.loads(path.read_text(encoding="utf-8"))
        except Exception as e:
            raise ValueError(f"不是合法 JSON: {path.name}: {e}")

    def check_files(self, pkg: pathlib.Path, manifest, extras: set):
        files = manifest.get("files")
        if not isinstance(files, list):
            self.err("[FILES] files 不是数组")
            return []
        seen = {}
        ok = []
        for i, e in enumerate(files):
            if not isinstance(e, dict):
                self.err(f"[FILES] 第 {i} 项不是对象")
                continue
            rel = e.get("path")
            size = e.get("bytes")
            digest = e.get("sha256")
            if not isinstance(rel, str) or not rel or rel.startswith("/") or ".." in rel.replace("\\", "/").split("/"):
                self.err(f"[FILES] 第 {i} 项 path 非法: {rel!r}")
                continue
            if rel in seen:
                self.err(f"[FILES] 重复 path: {rel}")
                continue
            seen[rel] = e
            if not isinstance(size, int) or size < 0:
                self.err(f"[FILES] {rel} bytes 非法")
            if not isinstance(digest, str) or len(digest) != 64 or any(c not in "0123456789abcdef" for c in digest):
                self.err(f"[FILES] {rel} sha256 非法（须 64 位小写 hex）")
            p = pkg / rel.replace("/", pathlib.os.sep)
            if not p.is_file():
                self.err(f"[FILES] 清单登记但磁盘缺失: {rel}")
                continue
            actual = sha256(p)
            if isinstance(digest, str) and actual != digest:
                self.err(f"[FILES] SHA256 不符: {rel} (期望 {digest[:12]}… 实际 {actual[:12]}…)")
            if isinstance(size, int) and p.stat().st_size != size:
                self.err(f"[FILES] 字节数不符: {rel}")
            ok.append(rel)
        if manifest.get("fileCount") != len(files):
            self.err(f"[COUNT] fileCount={manifest.get('fileCount')} 与 files 长度 {len(files)} 不符")
        total = sum(e.get("bytes", 0) for e in files if isinstance(e, dict) and isinstance(e.get("bytes"), int))
        if manifest.get("totalBytes") != total:
            self.err(f"[COUNT] totalBytes={manifest.get('totalBytes')} 与合计 {total} 不符")
        # 包内除清单/契约/报告外，所有文件都必须登记
        listed = set(ok)
        for p in sorted(x for x in pkg.rglob("*") if x.is_file()):
            rel = p.relative_to(pkg).as_posix()
            if rel in extras or rel.startswith("reports/"):
                continue
            if rel not in listed:
                self.err(f"[EXTRA] 包内存在未登记文件: {rel}")
        return ok

    @staticmethod
    def check_runtime_honesty(manifest, v):
        if manifest.get("runtimeReady") is not False:
            v.err("[HONESTY] runtimeReady 必须为 false（契约包不是可运行发行包）")
        reason = manifest.get("runtimeReadyReason")
        if not isinstance(reason, str) or not reason.strip():
            v.err("[HONESTY] runtimeReadyReason 缺失或为空")

    def verify_export(self, pkg: pathlib.Path):
        mp = pkg / EXPORT_MANIFEST
        if not mp.is_file():
            self.err(f"[EXPORT] 缺少 {EXPORT_MANIFEST}")
            return
        m = self.load_json(mp)
        if m.get("kind") != EXPORT_KIND or m.get("formatVersion") != 1:
            self.err("[EXPORT] kind/formatVersion 不符")
        if m.get("platform") not in PLATFORMS:
            self.err(f"[EXPORT] 非法平台: {m.get('platform')}")
        self.check_runtime_honesty(m, self)
        tp = pkg / "template.json"
        if not tp.is_file():
            self.err("[EXPORT] 缺少随包留存的 template.json")
        else:
            t = self.load_json(tp)
            if t.get("formatVersion") != 1:
                self.err("[EXPORT] template.json formatVersion != 1")
            if t.get("platform") != m.get("platform"):
                self.err(f"[EXPORT] 平台不一致: manifest={m.get('platform')} template={t.get('platform')}")
            for k in ("displayName", "renderer", "runtimeBinary", "resourceRoot", "startupScene"):
                if not isinstance(t.get(k), str) or not t[k]:
                    self.err(f"[EXPORT] template.json 缺字段 {k}")
        self.check_files(pkg, m, {EXPORT_MANIFEST, "template.json"})
        self.infos.append(f"export 包: {m.get('platform')} / {m.get('fileCount')} 文件")

    def verify_cook(self, pkg: pathlib.Path, project):
        mp = pkg / COOK_MANIFEST
        if not mp.is_file():
            self.err(f"[COOK] 缺少 {COOK_MANIFEST}")
            return
        m = self.load_json(mp)
        if m.get("kind") != COOK_KIND or m.get("formatVersion") != 1:
            self.err("[COOK] kind/formatVersion 不符")
        if m.get("platform") not in PLATFORMS:
            self.err(f"[COOK] 非法平台: {m.get('platform')}")
        if m.get("deterministicGuids") is not True:
            self.err("[COOK] deterministicGuids 必须为 true")
        if not isinstance(m.get("guidDerivation"), str) or "relativePath" not in m["guidDerivation"]:
            self.err("[COOK] 缺少 guidDerivation 说明")
        self.check_runtime_honesty(m, self)
        for key in ("graphNodes", "graphEdges", "missingReferences", "cookSuccessCount", "cookFailureCount"):
            if not isinstance(m.get(key), int) or m[key] < 0:
                self.err(f"[COOK] {key} 缺失或非法")
        if m.get("cookFailureCount", 0) > 0:
            self.err(f"[COOK] 引擎烘焙存在 {m['cookFailureCount']} 个失败资产")
        listed = self.check_files(pkg, m, {COOK_MANIFEST, "template.json"})
        # guid 合法性
        for e in m.get("files", []):
            if not isinstance(e, dict):
                continue
            try:
                uuid.UUID(str(e.get("guid")))
            except Exception:
                self.err(f"[COOK] 非法 guid: {e.get('path')} -> {e.get('guid')}")
        # 与源项目逐文件核对（可选）
        if project is not None:
            root = pathlib.Path(project)
            if not root.is_dir():
                self.err(f"[COOK] --project 目录不存在: {root}")
            else:
                for e in m.get("files", []):
                    if not isinstance(e, dict) or not isinstance(e.get("path"), str):
                        continue
                    p = root / e["path"].replace("/", pathlib.os.sep)
                    if not p.is_file():
                        self.err(f"[COOK] 源文件缺失: {e['path']}")
                    elif sha256(p) != e.get("sha256"):
                        self.err(f"[COOK] 源文件已变更: {e['path']}")
        else:
            self.warn("[COOK] 未给 --project，跳过源文件哈希实地核对（仅结构自洽）")
        self.infos.append(f"cook 包: {m.get('platform')} / {len(listed)} 文件 / "
                          f"图 {m.get('graphNodes')} 节点 {m.get('graphEdges')} 边")

    def report(self):
        for s in self.infos:
            print(f"  [info] {s}")
        for s in self.warns:
            print(f"  [warn] {s}")
        for s in self.errors:
            print(f"  [ERROR] {s}")
        return 1 if self.errors else 0


def self_test():
    """造最小契约包，验证好包放行 / 坏包拦截。"""
    cases = []
    with tempfile.TemporaryDirectory(prefix="yama-verify-") as td:
        root = pathlib.Path(td)
        pkg = root / "pkg"
        pkg.mkdir()
        (pkg / "Content").mkdir()
        asset = pkg / "Content" / "a.txt"
        asset.write_bytes(b"yama deterministic asset\n")
        digest = sha256(asset)
        manifest = {
            "formatVersion": 1, "kind": EXPORT_KIND, "engine": "Yama Engine",
            "platform": "linux", "displayName": "Linux x64",
            "runtimeReady": False, "runtimeReadyReason": "测试契约包，非可运行发行包。",
            "fileCount": 1, "totalBytes": asset.stat().st_size,
            "files": [{"path": "Content/a.txt", "bytes": asset.stat().st_size, "sha256": digest}],
        }
        template = {
            "formatVersion": 1, "platform": "linux", "displayName": "Linux x64",
            "renderer": "Vulkan 1.4", "runtimeBinary": "YamaRuntime",
            "resourceRoot": "Content", "startupScene": "Content/Scenes/Main.yama",
        }
        def write_all():
            (pkg / EXPORT_MANIFEST).write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")
            (pkg / "template.json").write_text(json.dumps(template, ensure_ascii=False, indent=2), encoding="utf-8")

        write_all()
        v = Verifier(); v.verify_export(pkg)
        cases.append(("good package", v.report() == 0, v.errors))

        asset.write_bytes(b"tampered\n"); v = Verifier(); v.verify_export(pkg)
        detected = v.report() != 0 and any("SHA256 不符" in e for e in v.errors)
        cases.append(("tampered file detected", detected, v.errors))
        asset.write_bytes(b"yama deterministic asset\n")

        (pkg / "Content" / "unlisted.txt").write_bytes(b"orphan\n")
        v = Verifier(); v.verify_export(pkg)
        detected = v.report() != 0 and any("[EXTRA]" in e for e in v.errors)
        cases.append(("unlisted file detected", detected, v.errors))
        (pkg / "Content" / "unlisted.txt").unlink()

        manifest["runtimeReady"] = True; write_all()
        v = Verifier(); v.verify_export(pkg)
        detected = v.report() != 0 and any("[HONESTY]" in e for e in v.errors)
        cases.append(("false runtimeReady claim detected", detected, v.errors))
        manifest["runtimeReady"] = False

        template["platform"] = "windows"; write_all()
        v = Verifier(); v.verify_export(pkg)
        detected = v.report() != 0 and any("平台不一致" in e for e in v.errors)
        cases.append(("platform mismatch detected", detected, v.errors))
        template["platform"] = "linux"

        # cook 包：结构与 guid
        cp = root / "cook"
        cp.mkdir()
        cm = {
            "formatVersion": 1, "kind": COOK_KIND, "engine": "Yama Engine",
            "project": "Demo", "platform": "windows", "targetPlatform": "Windows",
            "deterministicGuids": True, "guidDerivation": "MD5(UTF8(\"yama-cook:\" + relativePath)) -> Guid",
            "fileCount": 1, "totalBytes": 3,
            "graphNodes": 2, "graphEdges": 1, "missingReferences": 0,
            "cookSuccessCount": 1, "cookFailureCount": 0,
            "runtimeReady": False, "runtimeReadyReason": "契约清单，非运行时包。",
            "files": [{"path": "Content/a.txt", "bytes": 3,
                       "sha256": hashlib.sha256(b"abc").hexdigest(),
                       "assetType": "Config", "guid": str(uuid.uuid4())}],
        }
        (cp / COOK_MANIFEST).write_text(json.dumps(cm, ensure_ascii=False, indent=2), encoding="utf-8")
        # cook 清单的 files 指向源项目，不与包内文件集合比对，单独造结构用例
        cm["files"] = [{"path": "Content/a.txt", "bytes": 3,
                        "sha256": hashlib.sha256(b"abc").hexdigest(),
                        "assetType": "Config", "guid": "not-a-guid"}]
        (cp / COOK_MANIFEST).write_text(json.dumps(cm, ensure_ascii=False, indent=2), encoding="utf-8")
        v = Verifier()
        v.verify_cook(cp, None)
        detected = v.report() != 0 and any("非法 guid" in e for e in v.errors)
        cases.append(("invalid guid detected", detected, v.errors))

    print("\n=== self-test ===")
    ok = True
    for name, passed, errs in cases:
        print(f"  [{'PASS' if passed else 'FAIL'}] {name}")
        if not passed:
            ok = False
            for e in errs[:5]:
                print(f"         {e}")
    print(f"self-test: {'PASS' if ok else 'FAIL'} ({len(cases)} cases)")
    return 0 if ok else 1


def main():
    ap = argparse.ArgumentParser(description="Yama 契约包静态验收")
    ap.add_argument("--package", help="待验收的导出包 / cook 包目录")
    ap.add_argument("--kind", choices=["auto", "export", "cook"], default="auto")
    ap.add_argument("--project", help="cook 清单对应的源项目目录（用于逐文件核对）")
    ap.add_argument("--self-test", action="store_true", help="运行自测后退出")
    a = ap.parse_args()
    if a.self_test:
        return self_test()
    if not a.package:
        ap.error("需 --package 或 --self-test")
    pkg = pathlib.Path(a.package)
    if not pkg.is_dir():
        print(f"[ERROR] 包目录不存在: {pkg}")
        return 1
    kind = a.kind
    if kind == "auto":
        if (pkg / EXPORT_MANIFEST).is_file():
            kind = "export"
        elif (pkg / COOK_MANIFEST).is_file():
            kind = "cook"
        else:
            print(f"[ERROR] 未找到 {EXPORT_MANIFEST} 或 {COOK_MANIFEST}")
            return 1
    v = Verifier()
    try:
        if kind == "export":
            v.verify_export(pkg)
        else:
            v.verify_cook(pkg, a.project)
    except ValueError as e:
        v.err(str(e))
    rc = v.report()
    print(f"verdict: {'PASS' if rc == 0 else 'FAIL'} ({kind})")
    return rc


if __name__ == "__main__":
    sys.exit(main())
