#!/usr/bin/env python3
"""Tuan hook：Yama 门禁的 stdin-JSON / stdout-JSON 决策脚本（纯 stdlib）。

不在 Tuan 进程里跑 .NET（避免硬依赖）；只做可判定的静态契约核查，
把「哪些门禁需要在真机/CI 复核」作为结构化上下文回给 Agent。
"""
from __future__ import annotations
import argparse, json, os, sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ROOT = os.path.dirname(ROOT)  # integrations/tuan_cli -> repo root


def checks():
    out = []
    def has(rel, key=None):
        p = os.path.join(ROOT, rel)
        ok = os.path.isfile(p)
        if ok and key:
            try:
                ok = key in open(p, "r", encoding="utf-8").read()
            except OSError:
                ok = False
        out.append({"file": rel, "present": ok})
        return ok
    has("docs/SELF_RESEARCH_BOUNDARY.md", "不借鉴")
    has("docs/THIRD_PARTY_SPX.md", "MIT")
    # 关键词用 ASCII "G0"：en dash 关键词漂移会把「文件存在」误报成「契约缺失」
    has("docs/SOTA_GAP_ANALYSIS.md", "G0")
    has("ide/codeoss/UPSTREAM.lock.json", "1.148.0")
    has("ide/codeoss/product.json", "MIT")
    has(".gitmodules", "microsoft/vscode")
    has("YamaEngine.Tests/RepoContractTests.cs", "TestSelfResearchBoundarySpdx")
    has("YamaEngine/Reality/YrContactSolver.cs", "UseCoupledMassMatrix")
    has("YamaEngine/Reality/YrNarrowPhase.cs", "UseCoupledMassReduction")
    has("docs/THIRD_PARTY_INVENTORY.json", "package_references")
    has("docs/THIRD_PARTY_INVENTORY.json", "optional_physics_backends")
    has("YamaEngine.Tests/RealityPhysicsFifteenthTests.cs", "TestR15")
    has("YamaEngine/Reality/YrContactBlockMatrix.cs", "BuildGlobalK")
    has("YamaEngine/Reality/YrContactSolver.cs", "UseGlobalBlockSolve")
    has("YamaEngine.Tests/RealityPhysicsSeventeenthTests.cs", "TestR17")
    has("YamaEngine/Reality/YrBlockLinearSolvers.cs", "YrBlockSolveMode")
    has("YamaEngine/Reality/YrContactSolver.cs", "GlobalBlockSolveMode")
    has("YamaEngine.Tests/RealityPhysicsEighteenthTests.cs", "TestR18")
    # 第十九轮：Code - OSS 最轻量构建面 + Tuan 真实被调用能力
    has("ide/codeoss/MINIMAL.lock.json", "web-only-minimal")
    has("ide/codeoss/product.json", "yamaMinimal")
    has("scripts/build_codeoss_minimal.py", "--emit-manifest")
    has("ci/codeoss-gate.yml", "codeoss-minimal")
    has("integrations/tuan_cli/yama_bridge.py", "def invoke")
    has("integrations/tuan_cli/yama_actions.json", "callable-actions")
    has("integrations/tuan_cli/yama_cli.py", "subcommand.handle")
    has("YamaEngine.Tests/CodeOssMinimalTests.cs", "TestR19")
    # 第二十轮：Python 门禁进真实 CI + 引擎侧桥接接线 + fetch 口径不回漂
    has("YamaEngine.Tests/CodeOssMinimalBridgeTests.cs", "TestR20")
    has("scripts/fetch_codeoss.py", "本仓库不编译")
    # 第二十一轮：YAMA 主语言面收口 + 项目契约门禁
    has("ide/codeoss/language-profile.json", "strictYamaProject")
    has("scripts/check_yama_project.py", "primaryLanguage")
    # 第二十二轮：YAMA 行为层声明 + L2 ABI 真接线 + 规格文档口径更正
    has("schemas/yama-script.schema.json", "yama.script-binding.v1")
    has("YamaEngine/Scripting/Abi/YamaScriptDeclaration.cs", "CreateBinding")
    # 第二十三轮：运行时加载器 + .yscript 扩展名分离
    has("YamaEngine/Scripting/Abi/YamaScriptBindingLoader.cs", "LoadProject")
    has("Templates/Basic2D/Content/Scripts/PlayerController.yscript", "objectName")
    # 第二十四轮：帧循环接线 + 帧级断点钩子
    has("YamaEngine/Scripting/Abi/YamaScriptHost.cs", "DispatchProcess")
    has("YamaEngine/Core/EngineSystems.cs", "ScriptHost.Tick")
    # 第二十五轮：确定性固定步长时钟 + 唯一入口契约
    has("YamaEngine/Scripting/Abi/FixedStepClock.cs", "Advance")
    has("ide/codeoss/language-profile.json", "fixedStepEntry")
    # 第二十六轮：E3 断点 UI 订阅 + DAP 消息层闭环
    has("YamaEngine/CodeEditing/CodeEditorView.cs", "BreakpointHit")
    has("YamaEngine/Editor/CodeOss/YamaDebugTransport.cs", "YamaDebugSessionAdapter")
    # 第二十七轮：E8 远程检查器 + 真实命名管道
    has("YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs", "YamaRemoteInspectorServer")
    has("YamaEngine/Editor/CodeOss/YamaRemoteInspector.cs", "NamedPipeServerStream")
    # 第二十八轮：E7 相机双向同步状态层 + 真引用编辑器相机控制器
    has("YamaEngine/Editor/CodeOss/YamaCameraSync.cs", "YamaCameraSyncLink")
    has("YamaEngine/Editor/CodeOss/YamaCameraSync.cs", "CreateSnapshot")
    # 第二十九轮：单一宿主会话编排器 + 纯 C# 统一调试绑定源
    has("YamaEngine/Editor/CodeOss/YamaHostSession.cs", "YamaHostSessionCoordinator")
    has("YamaEngine/CodeEditing/YamaDebugViewModel.cs", "INotifyPropertyChanged")
    return out


def main():
    # Windows runner 默认 stdout 编码非 UTF-8，中文 reason/note 会 UnicodeEncodeError
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8", newline="\n")
    ap = argparse.ArgumentParser()
    ap.add_argument("--event", default="PostToolUse")
    a = ap.parse_args()
    try:
        payload = json.load(sys.stdin)
    except Exception:
        payload = {}
    c = checks()
    missing = [x["file"] for x in c if not x["present"]]
    result = {
        "event": a.event,
        "decision": "warn" if missing else "allow",
        "reason": ("Yama 契约文件缺失: " + ", ".join(missing)) if missing
                  else "Yama 静态契约完整；真机 GPU / 规模 / 平台门禁仍需 CI 与实机复核",
        "checked": len(c),
        "missing": missing,
        "tool": payload.get("tool_name") or payload.get("tool") or "",
        "note": "绝不宣称已达 SOTA；G4–G8 见 docs/SOTA_GAP_ANALYSIS.md",
    }
    print(json.dumps(result, ensure_ascii=False))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
