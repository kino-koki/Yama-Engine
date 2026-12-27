#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Yama 契约包静态验收（无需 .NET SDK / Windows / GPU）。

校验 `yama export` 的 yama-export-manifest.json 与 `yama cook` 的
cook-manifest.json：结构字段、逐文件 SHA256/字节数、包内文件登记完整性、
平台契约一致性、runtimeReady 诚实标注，以及可选的源项目逐文件核对。

用法：
    python3 scripts/verify_package.py --package <目录> [--kind auto|export|cook]
                                      [--project <源项目目录>]
    python3 scripts/verify_package.py --self-test

退出码：0 = 通过；1 = 有 ERROR；仅 WARN 不阻断。
`--self-test` 造最小包并故意破坏，验证「好包放行、坏包拦截」确实生效。
"""
import argparse
import hashlib
import json
import pathlib
import sys
import tempfile
import uuid

PLATFORMS = {"windows", "linux", "macos", "web", "android", "ios"}
EXPORT_MANIFEST, COOK_MANIFEST, MATRIX_MANIFEST = (
    "yama-export-manifest.json", "cook-manifest.json", "platform-matrix.json")
EXPORT_KIND, COOK_KIND, MATRIX_KIND = (
    "yama-export-contract-package", "yama-cook-manifest", "yama-platform-matrix")
GENERATED = {EXPORT_MANIFEST, COOK_MANIFEST, MATRIX_MANIFEST, "scene-roundtrip.json"}
MATRIX_ROW_FIELDS = (
    "platform", "targetPlatform", "displayName", "templateStatus", "renderer",
    "runtimeBinary", "resourceRoot", "startupScene", "manifestPath", "fileCount", "totalBytes",
    "defaultTextureFormat", "normalMapFormat", "hdrFormat", "defaultAudioCodec",
    "defaultSampleRate", "supportsMicroCluster", "supportsMeshShaders",
    "maxTextureResolution", "runtimeReady",
)
# 与 CookPlatformConfig 字段的对应关系（targetPlatform -> 引擎枚举名）
MATRIX_CONFIG_FIELDS = {
    "defaultTextureFormat": "DefaultTextureFormat",
    "normalMapFormat": "NormalMapFormat",
    "hdrFormat": "HdrFormat",
    "defaultAudioCodec": "DefaultAudioCodec",
    "defaultSampleRate": "DefaultSampleRate",
    "supportsMicroCluster": "SupportsMicroCluster",
    "supportsMeshShaders": "SupportsMeshShaders",
    "maxTextureResolution": "MaxTextureResolution",
}


def sha256_size(path):
    """单遍流式读取，同时返回 (sha256 hex, 字节数)，不整文件入内存。"""
    h, total = hashlib.sha256(), 0
    with path.open("rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
            total += len(chunk)
    return h.hexdigest(), total


def sha256(path):
    return sha256_size(path)[0]


def load_json(path):
    try:
        return json.loads(path.read_text(encoding="utf-8"))
    except Exception as e:
        raise ValueError(f"不是合法 JSON: {path.name}: {e}")


class Verifier:
    def __init__(self):
        self.errors, self.warns, self.infos = [], [], []

    def err(self, msg): self.errors.append(msg)
    def warn(self, msg): self.warns.append(msg)
    def info(self, msg): self.infos.append(msg)

    @staticmethod
    def check_common(m, kind, v):
        if m.get("kind") != kind or m.get("formatVersion") != 1:
            v.err(f"[{kind.upper()}] kind/formatVersion 不符")
        if m.get("platform") not in PLATFORMS:
            v.err(f"[{kind.upper()}] 非法平台: {m.get('platform')}")

    @staticmethod
    def check_honesty(m, v):
        if m.get("runtimeReady") is not False:
            v.err("[HONESTY] runtimeReady 必须为 false（契约包不是可运行发行包）")
        if not isinstance(m.get("runtimeReadyReason"), str) or not m["runtimeReadyReason"].strip():
            v.err("[HONESTY] runtimeReadyReason 缺失或为空")

    def check_files(self, pkg, m, extras):
        files = m.get("files")
        if not isinstance(files, list):
            self.err("[FILES] files 不是数组")
            return []
        seen, ok = set(), []
        for i, e in enumerate(files):
            if not isinstance(e, dict):
                self.err(f"[FILES] 第 {i} 项不是对象")
                continue
            rel, size, digest = e.get("path"), e.get("bytes"), e.get("sha256")
            if not isinstance(rel, str) or not rel or rel.startswith("/") or ".." in rel.replace("\\", "/").split("/"):
                self.err(f"[FILES] 第 {i} 项 path 非法: {rel!r}")
                continue
            if rel in seen:
                self.err(f"[FILES] 重复 path: {rel}")
                continue
            seen.add(rel)
            if not isinstance(size, int) or size < 0:
                self.err(f"[FILES] {rel} bytes 非法")
            if not isinstance(digest, str) or len(digest) != 64 or any(c not in "0123456789abcdef" for c in digest):
                self.err(f"[FILES] {rel} sha256 非法（须 64 位小写 hex）")
            p = pkg / rel.replace("/", pathlib.os.sep)
            if not p.is_file():
                self.err(f"[FILES] 清单登记但磁盘缺失: {rel}")
                continue
            actual, actual_size = sha256_size(p)
            if isinstance(digest, str) and actual != digest:
                self.err(f"[FILES] SHA256 不符: {rel} (期望 {digest[:12]}… 实际 {actual[:12]}…)")
            if isinstance(size, int) and actual_size != size:
                self.err(f"[FILES] 字节数不符: {rel}")
            ok.append(rel)
        if m.get("fileCount") != len(files):
            self.err(f"[COUNT] fileCount={m.get('fileCount')} 与 files 长度 {len(files)} 不符")
        total = sum(e.get("bytes", 0) for e in files if isinstance(e, dict) and isinstance(e.get("bytes"), int))
        if m.get("totalBytes") != total:
            self.err(f"[COUNT] totalBytes={m.get('totalBytes')} 与合计 {total} 不符")
        # 包内除清单/契约/报告外，所有文件都必须登记
        for path in sorted(x for x in pkg.rglob("*") if x.is_file()):
            rel = path.relative_to(pkg).as_posix()
            if rel not in extras and rel not in seen and not rel.startswith("reports/"):
                self.err(f"[EXTRA] 包内存在未登记文件: {rel}")
        return ok

    def verify_export(self, pkg):
        mp = pkg / EXPORT_MANIFEST
        if not mp.is_file():
            self.err(f"[EXPORT] 缺少 {EXPORT_MANIFEST}")
            return
        m = load_json(mp)
        self.check_common(m, EXPORT_KIND, self)
        self.check_honesty(m, self)
        tp = pkg / "template.json"
        if not tp.is_file():
            self.err("[EXPORT] 缺少随包留存的 template.json")
        else:
            t = load_json(tp)
            if t.get("formatVersion") != 1:
                self.err("[EXPORT] template.json formatVersion != 1")
            if t.get("platform") != m.get("platform"):
                self.err(f"[EXPORT] 平台不一致: manifest={m.get('platform')} template={t.get('platform')}")
            for k in ("displayName", "renderer", "runtimeBinary", "resourceRoot", "startupScene"):
                if not isinstance(t.get(k), str) or not t[k]:
                    self.err(f"[EXPORT] template.json 缺字段 {k}")
        self.check_files(pkg, m, {EXPORT_MANIFEST, "template.json"})
        self.info(f"export 包: {m.get('platform')} / {m.get('fileCount')} 文件")

    def verify_cook(self, pkg, project):
        mp = pkg / COOK_MANIFEST
        if not mp.is_file():
            self.err(f"[COOK] 缺少 {COOK_MANIFEST}")
            return
        m = load_json(mp)
        self.check_common(m, COOK_KIND, self)
        self.check_honesty(m, self)
        if m.get("deterministicGuids") is not True:
            self.err("[COOK] deterministicGuids 必须为 true")
        if not isinstance(m.get("guidDerivation"), str) or "relativePath" not in m["guidDerivation"]:
            self.err("[COOK] 缺少 guidDerivation 说明")
        for key in ("graphNodes", "graphEdges", "missingReferences", "cookSuccessCount", "cookFailureCount"):
            if not isinstance(m.get(key), int) or m[key] < 0:
                self.err(f"[COOK] {key} 缺失或非法")
        if m.get("cookFailureCount", 0) > 0:
            self.err(f"[COOK] 引擎烘焙存在 {m['cookFailureCount']} 个失败资产")
        listed = self.check_files(pkg, m, {COOK_MANIFEST, "template.json"})
        for e in m.get("files", []):
            if not isinstance(e, dict):
                continue
            try:
                uuid.UUID(str(e.get("guid")))
            except Exception:
                self.err(f"[COOK] 非法 guid: {e.get('path')} -> {e.get('guid')}")
        if project is None:
            self.warn("[COOK] 未给 --project，跳过源文件哈希实地核对（仅结构自洽）")
        else:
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
        self.info(f"cook 包: {m.get('platform')} / {len(listed)} 文件 / "
                  f"图 {m.get('graphNodes')} 节点 {m.get('graphEdges')} 边")

    def verify_matrix(self, pkg, expected_configs=None):
        """`yama matrix` 的 platform-matrix.json 校验。

        expected_configs 为 {CookTargetPlatform 枚举名: {引擎字段名: 值}}，由
        cli_contract_gate 从 AssetCooker.cs 静态解析；传入时逐行核对每列配置值，
        不传时只做结构与字段完整性校验（仍阻断，不降级为信息项）。
        """
        mp = pkg / MATRIX_MANIFEST
        if not mp.is_file():
            self.err(f"[MATRIX] 缺少 {MATRIX_MANIFEST}")
            return
        m = load_json(mp)
        if m.get("kind") != MATRIX_KIND or m.get("formatVersion") != 1:
            self.err("[MATRIX] kind/formatVersion 不符")
        self.check_honesty(m, self)
        rows = m.get("platforms")
        if not isinstance(rows, list) or not rows:
            self.err("[MATRIX] platforms 不是非空数组")
            return
        seen = set()
        for i, row in enumerate(rows):
            if not isinstance(row, dict):
                self.err(f"[MATRIX] 第 {i} 行不是对象")
                continue
            missing = [k for k in MATRIX_ROW_FIELDS if k not in row]
            if missing:
                self.err(f"[MATRIX] 第 {i} 行缺字段 {missing}")
            p = row.get("platform")
            if p not in PLATFORMS:
                self.err(f"[MATRIX] 第 {i} 行非法平台: {p}")
            if p in seen:
                self.err(f"[MATRIX] 重复平台: {p}")
            seen.add(p)
            if row.get("runtimeReady") is not False:
                self.err(f"[MATRIX] {p} runtimeReady 必须为 false")
            rel = row.get("manifestPath")
            if isinstance(rel, str) and not (pkg / rel.replace("/", pathlib.os.sep)).is_file():
                self.err(f"[MATRIX] {p} manifestPath 指向的子包清单不存在: {rel}")
            if expected_configs is not None:
                cfg = expected_configs.get(row.get("targetPlatform"))
                if cfg is None:
                    self.err(f"[MATRIX] {p} 的 targetPlatform 无对应引擎配置: {row.get('targetPlatform')}")
                else:
                    for col, engine_key in MATRIX_CONFIG_FIELDS.items():
                        if engine_key in cfg and row.get(col) != cfg[engine_key]:
                            self.err(f"[MATRIX] {p}.{col}={row.get(col)!r} 与引擎配置 "
                                     f"{engine_key}={cfg[engine_key]!r} 不符")
        if m.get("platformCount") != len(rows):
            self.err(f"[MATRIX] platformCount={m.get('platformCount')} 与行数 {len(rows)} 不符")
        if m.get("requestedPlatformCount") != len(PLATFORMS):
            self.err(f"[MATRIX] requestedPlatformCount 应为 {len(PLATFORMS)}")
        if m.get("failedCount") != 0:
            self.err(f"[MATRIX] failedCount={m.get('failedCount')}（有平台导出失败）")
        if m.get("totalFiles") != sum(r.get("fileCount", 0) for r in rows if isinstance(r, dict)):
            self.err("[MATRIX] totalFiles 与逐行合计不符")
        if m.get("totalBytes") != sum(r.get("totalBytes", 0) for r in rows if isinstance(r, dict)):
            self.err("[MATRIX] totalBytes 与逐行合计不符")
        # 总账目录下的每个 export-* 子包都应有对应行，且子包自身清单可验收
        for sub in sorted(x for x in pkg.iterdir() if x.is_dir() and x.name.startswith("export-")):
            if not any(isinstance(r, dict) and r.get("manifestPath", "").startswith(sub.name + "/") for r in rows):
                self.err(f"[MATRIX] 存在未登记子包目录: {sub.name}")
        self.info(f"matrix 报告: {len(rows)} 平台 / {m.get('totalFiles')} 文件登记")

    def report(self):
        for s in self.infos: print(f"  [info] {s}")
        for s in self.warns: print(f"  [warn] {s}")
        for s in self.errors: print(f"  [ERROR] {s}")
        return 1 if self.errors else 0


def self_test():
    """造最小契约包，验证好包放行 / 坏包拦截。"""
    cases = []
    with tempfile.TemporaryDirectory(prefix="yama-verify-") as td:
        root = pathlib.Path(td)
        pkg = root / "pkg"
        (pkg / "Content").mkdir(parents=True)
        asset = pkg / "Content" / "a.txt"
        asset.write_bytes(b"yama deterministic asset\n")
        digest, size = sha256_size(asset)
        manifest = {
            "formatVersion": 1, "kind": EXPORT_KIND, "engine": "Yama Engine",
            "platform": "linux", "displayName": "Linux x64",
            "runtimeReady": False, "runtimeReadyReason": "测试契约包，非可运行发行包。",
            "fileCount": 1, "totalBytes": size,
            "files": [{"path": "Content/a.txt", "bytes": size, "sha256": digest}],
        }
        template = {
            "formatVersion": 1, "platform": "linux", "displayName": "Linux x64",
            "renderer": "Vulkan 1.4", "runtimeBinary": "YamaRuntime",
            "resourceRoot": "Content", "startupScene": "Content/Scenes/Main.yama",
        }
        def write_all():
            (pkg / EXPORT_MANIFEST).write_text(json.dumps(manifest, ensure_ascii=False, indent=2), encoding="utf-8")
            (pkg / "template.json").write_text(json.dumps(template, ensure_ascii=False, indent=2), encoding="utf-8")

        def check(name, predicate, v, needle):
            rc = v.report()
            cases.append((name, rc == 0 if needle is None else (rc != 0 and any(needle in e for e in v.errors)), v.errors))

        write_all()
        v = Verifier(); v.verify_export(pkg); check("good package", None, v, None)

        asset.write_bytes(b"tampered\n")
        v = Verifier(); v.verify_export(pkg); check("tampered file detected", None, v, "SHA256 不符")
        asset.write_bytes(b"yama deterministic asset\n")

        (pkg / "Content" / "unlisted.txt").write_bytes(b"orphan\n")
        v = Verifier(); v.verify_export(pkg); check("unlisted file detected", None, v, "[EXTRA]")
        (pkg / "Content" / "unlisted.txt").unlink()

        manifest["runtimeReady"] = True; write_all()
        v = Verifier(); v.verify_export(pkg); check("false runtimeReady claim detected", None, v, "[HONESTY]")
        manifest["runtimeReady"] = False

        template["platform"] = "windows"; write_all()
        v = Verifier(); v.verify_export(pkg); check("platform mismatch detected", None, v, "平台不一致")
        template["platform"] = "linux"

        # cook 包：结构与 guid 合法性（files 指向源项目，不做包内文件集合比对）
        cp = root / "cook"; cp.mkdir()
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
                       "assetType": "Config", "guid": "not-a-guid"}],
        }
        (cp / COOK_MANIFEST).write_text(json.dumps(cm, ensure_ascii=False, indent=2), encoding="utf-8")
        v = Verifier(); v.verify_cook(cp, None); check("invalid guid detected", None, v, "非法 guid")

    print("\n=== self-test ===")
    ok = True
    for name, passed, errs in cases:
        print(f"  [{'PASS' if passed else 'FAIL'}] {name}")
        if not passed:
            ok = False
            for e in errs[:5]: print(f"         {e}")
    print(f"self-test: {'PASS' if ok else 'FAIL'} ({len(cases)} cases)")
    return 0 if ok else 1


def main():
    ap = argparse.ArgumentParser(description="Yama 契约包静态验收")
    ap.add_argument("--package", help="待验收的导出包 / cook 包目录")
    ap.add_argument("--kind", choices=["auto", "export", "cook", "matrix"], default="auto")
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
        for name, marker in (("export", EXPORT_MANIFEST), ("cook", COOK_MANIFEST),
                             ("matrix", MATRIX_MANIFEST)):
            if (pkg / marker).is_file():
                kind = name
                break
        else:
            print(f"[ERROR] 未找到 {EXPORT_MANIFEST} / {COOK_MANIFEST} / {MATRIX_MANIFEST}")
            return 1
    v = Verifier()
    try:
        if kind == "export": v.verify_export(pkg)
        elif kind == "matrix": v.verify_matrix(pkg)
        else: v.verify_cook(pkg, a.project)
    except ValueError as e:
        v.err(str(e))
    rc = v.report()
    print(f"verdict: {'PASS' if rc == 0 else 'FAIL'} ({kind})")
    return rc


if __name__ == "__main__":
    sys.exit(main())
