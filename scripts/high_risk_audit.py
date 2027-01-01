#!/usr/bin/env python3
"""高危防护静态守卫：确认 r12 挖掘出的 6 类高危 bug 的修复没有被回退。

规则分两类：
  - forbid：危险模式不得重现（旧实现特征）
  - require：关键防护代码必须存在
纯标准库，输出 high_risk_audit.json；--gate 时任一失败返回非 0。
三平台 CI 门禁调用：python3 scripts/high_risk_audit.py --gate
"""
import json
import os
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

# (kind, 相对路径, 模式, 说明)
RULES = [
    ("forbid", "YamaUI/Rendering/UIRenderBatcher.cs", "_hasClip = false; _clip = new UIRect(0f, 0f, 0f, 0f);",
     "PopClip 不得直接清空裁剪域（HR-B）"),
    ("forbid", "YamaUI/Rendering/UIRenderBatcher.cs", "_opacity = 1f; break;",
     "PopOpacity 不得重置为 1（HR-C）"),
    ("forbid", "YamaUI/Rendering/UIRenderBatcher.cs", "size / font.NominalSize",
     "字体标称字号不得裸除（HR-D）"),
    ("require", "YamaUI/Rendering/UIRenderBatcher.cs", "_clipStack",
     "合批器必须有裁剪栈（HR-B 修复）"),
    ("require", "YamaUI/Rendering/UIRenderBatcher.cs", "_opacityStack",
     "合批器必须有透明度栈（HR-C 修复）"),
    ("require", "YamaUI/Rendering/UIRenderBatcher.cs", "nominal > 1e-6f",
     "字体标称字号有限性防护（HR-D 修复）"),
    ("require", "YamaUI/Modeling/YM3DCamera.cs", "3.1241393",
     "相机 Fov 上限钳制（HR-E 修复）"),
    ("require", "YamaUI/Modeling/YM3DCamera.cs", "double.IsNaN(sx)",
     "投影结果有限性终检（HR-E 修复）"),
    ("require", "YamaModel/Boolean/YMBsp.cs", "Normal.LengthSquared > 1e-24",
     "BSP 分割平面零法线防护（HR-A 修复）"),
    ("require", "YamaModel/Boolean/YMBoolean.cs", "LengthSquared < 1e-20",
     "布尔输入侧退化三角形过滤（HR-A 修复）"),
    ("require", "YamaModel/Core/YMValidator.cs", "YMValidator.Validate(welded, eps).IsWatertight",
     "YMRepair.Clean 幂等短路（避免重复 T-junction 过剖分）"),
    ("require", "YamaModel/Core/YMAnalysis.cs", "2.0 * r.Components - r.EulerCharacteristic",
     "多连通壳 genus 公式"),
    ("require", "YamaModel/Export/YMGlb.cs", "catch (Exception)",
     "GLB 回读异常兜底（HR-7 对照项）"),
    ("require", "YamaModel/Export/YM3mf.cs", "catch (Exception)",
     "3MF 回读异常兜底（HR-8 对照项）"),
    ("require", "YamaUI.Demo/IterChecks.cs", "HR-1 nested clip pop",
     "红队断言必须留在自检里"),
    ("require", "YamaModel.Demo/Program.cs", "HR-6 Batch sequential union",
     "红队断言必须留在自检里"),
    ("require", ".github/workflows/build.yml", "@('3mf', $pipe",
     "CLI 门禁必须覆盖 yama model 3mf 子命令"),
    ("require", ".github/workflows/build.yml", "'yama_cli_part.3mf'",
     "CLI 产物检查必须覆盖 3MF"),
    ("require", "YamaModel.Demo/Program.cs", "HR-10 rolled-back workspace",
     "事务边界回归断言必须留在自检里"),
    # GPU 口径守卫：已真机验证的 Vulkan 三角形不得再被写成"从未实测"
    ("forbid", "README.md", "GPU 从未实测",
     "禁止把 L4 证据归档缺口写成 GPU 从未实测"),
    ("forbid", "docs/YAMA_UI_MODEL.md", "GPU 真机路径未验证",
     "禁止把已验证闭环写成未验证"),
    ("forbid", "docs/PLATFORM_MATRIX.md", "仅编译通过，尚需真机验证",
     "禁止把已验证闭环写成仅编译通过"),
    ("require", "docs/GPU_RENDERING_STATUS.md", "VulkanTriangleRenderer.cs",
     "GPU 真机证据台账必须引用三角形渲染器"),
    ("require", "docs/GPU_RENDERING_STATUS.md", "应看到一个彩色三角形",
     "GPU 真机证据台账必须引用出图证据字符串"),
    ("require", "README.md", "docs/GPU_RENDERING_STATUS.md",
     "README 必须指向 GPU 真机证据台账"),
    ("require", ".github/workflows/build.yml", "@('import', 'yama_cli_part.glb'",
     "CLI 门禁必须覆盖 GLB 导入转出"),
    ("require", ".github/workflows/build.yml", "yama_cli_analysis.json",
     "CLI 门禁必须覆盖结构化分析产物"),
    ("require", "YamaCLI/ModelCommand.cs", "kind = \"yama-model-analysis\"",
     "analyze 必须输出 AI 友好 JSON"),
    ("require", "YamaEngine.Tests/YamaModelIntegrationTests.cs", "ImportRoundTrip",
     "导入往返必须纳入 xUnit 聚合检查"),
    ("require", "YamaModel/Export/YMGlb.cs", "Weld(1e-5, false).EnsureOutward()",
     "GLB 回读焊点修复不得回退（HR-F）"),
    ("require", "YamaUI/Rendering/UIFrameReplay.cs", "list.Commands.Add(c)",
     "帧回放必须直接追加定稿命令（HR-G）"),
    ("require", "YamaUI.Demo/IterChecks.cs", "capture-replay-capture is byte-identical",
     "帧回放保真断言必须留在自检里"),
    ("require", "YamaEngine.Tests/YamaModelIntegrationTests.cs", "UIFrameReplay",
     "帧回放必须纳入 xUnit 聚合检查"),
    ("require", "docs/HIGH_RISK_BUG_AUDIT.md", "HR-F | GLB 导入展开顶点未焊点",
     "高危台账必须收录 HR-F"),
    ("require", "YamaCLI/UICommand.cs", "UIFrameReplay.Capture(back) != json",
     "ui frame 必须做录制-回放保真校验"),
    ("require", ".github/workflows/build.yml", "ui frame --out yama_cli_ui_frame.json",
     "CLI 门禁必须覆盖 UI 帧出口"),
    ("require", ".github/workflows/build.yml", "'yama_cli_ui_frame.json'",
     "UI 帧产物必须纳入存在性检查"),
    ("require", "YamaUI/Rendering/UIFrameReplay.cs", "RenderToPpm",
     "帧回放必须具备像素出图能力"),
    ("require", "YamaUI/Rendering/UIFrameReplay.cs", "UIFrameDiff Diff",
     "帧差分能力不得回退"),
    ("require", ".github/workflows/build.yml", "ui replay yama_cli_ui_frame.json",
     "CLI 门禁必须覆盖帧回放出图"),
    ("require", ".github/workflows/build.yml", "ui diff yama_cli_ui_frame.json",
     "CLI 门禁必须覆盖帧差分"),
    ("require", "YamaUI.Demo/IterChecks.cs", "HR-15 replay renders",
     "像素出图红队断言必须留在自检里"),
    ("require", "YamaModel/Core/YMFingerprint.cs", "SHA256.Create()",
     "网格内容指纹必须基于 SHA256"),
    ("require", "YamaModel/Pipe/YMPipeLog.cs", "TryReplay(out YMMesh mesh",
     "管道日志重放能力不得回退"),
    ("require", ".github/workflows/build.yml", "@('log', 'box(2,2,2)'",
     "CLI 门禁必须覆盖管道日志编排"),
    ("require", ".github/workflows/build.yml", "@('replay', 'yama_cli_pipe_log.json'",
     "CLI 门禁必须覆盖日志重放"),
    ("require", ".github/workflows/build.yml", "$lg.entries[1].Fingerprint -ne $fp.fingerprint",
     "门禁必须校验重放指纹与直接求值一致"),
    ("require", "YamaModel.Demo/Program.cs", "HR-19 replay reproduces",
     "操作日志重放红队断言必须留在自检里"),
    ("require", "YamaModel/Core/YMMeshOps.cs", "ConvexHull(YMMesh mesh)",
     "凸包算子不得回退"),
    ("require", "YamaModel/Core/YMMeshOps.cs", "double.IsNaN(v.X)",
     "凸包必须过滤非有限坐标"),
    ("require", "YamaModel/Pipe/YMPipe.cs", "case \"hull\"",
     "管道必须接入 hull 算子"),
    ("require", ".github/workflows/build.yml", "sphere(1) | hull()",
     "CLI 门禁必须覆盖凸包算子"),
    ("require", "YamaModel.Demo/Program.cs", "HR-24 NaN/Infinity vertices filtered",
     "畸形坐标红队断言必须留在自检里"),
    ("require", "YamaEngine.Tests/YamaModelIntegrationTests.cs", "MeshOps",
     "建模算子必须纳入 xUnit 聚合检查"),
    ("require", "YamaModel/Core/YMMeshOps.cs", "(p[a] + p[b] + p[c] + p[d]) * 0.25",
     "凸包初始四面体必须用重心作内部参考（HR-H 修复不得回退）"),
    ("require", "YamaModel.Demo/Program.cs", "HR-27 sphere-point convex hull",
     "球面点集凸包回归断言必须留在自检里"),
    ("require", "YamaModel/Core/YMMeshOps2.cs", "Chamfer(YMMesh mesh, double amount)",
     "凸体边倒角算子不得回退"),
    ("require", "YamaModel/Core/YMMeshOps2.cs", "Shell(YMMesh mesh, double thickness",
     "SDF 抽壳算子不得回退"),
    ("require", "YamaModel/Pipe/YMPipe.cs", "case \"chamfer\"",
     "管道必须接入 chamfer 算子"),
    ("require", ".github/workflows/build.yml", "box(2,2,2) | chamfer(0.25)",
     "CLI 门禁必须覆盖倒角算子"),
    ("require", "YamaUI.Demo/IterChecks.cs", "HR-33 120 fuzz frames",
     "确定性 fuzz 红队断言必须留在自检里"),
    ("require", "YamaUI/Rendering/UIFrameReplay.cs", "private static float Fin(float v)",
     "帧录制非有限值净化不得回退（HR-K）"),
    ("require", "YamaModel/Core/YMMeshOps2.cs", "b < 0) continue",
     "倒角边平面 -1 越界防护不得回退（HR-I）"),
    ("require", "YamaModel/Core/YMMeshOps2.cs", "outerField = sd",
     "抽壳双界面/向内语义不得回退（HR-J）"),
    ("require", "YamaModel/Implicit/YMSdfExpr.cs", "public static YMSdf.Field Eval(string text)",
     "SDF 表达式前端不得回退"),
    ("require", "YamaModel/Implicit/YMSdfExpr.cs", "expression too long",
     "表达式长度/递归深度守卫不得回退"),
    ("require", "YamaModel/Pipe/YMPipe.cs", "case \"sdf\"",
     "管道必须接入 sdf 表达式命令"),
    ("require", ".github/workflows/build.yml", "@('sdf', 'sphere(1) & box",
     "CLI 门禁必须覆盖 SDF 表达式前端"),
    ("require", "YamaModel.Demo/Program.cs", "HR-37 malformed expressions rejected",
     "表达式畸形输入红队断言必须留在自检里"),
    ("require", "YamaUI.Demo/IterChecks.cs", "HR-39 240 input-router fuzz steps",
     "输入路由 fuzz 红队断言必须留在自检里"),
    ("require", "YamaModel/Core/YMOrientation.cs", "for (int start = 0; start < n; start++)",
     "多连通分量绕向传播不得回退（HR-M）"),
    ("require", "YamaModel.Demo/Program.cs", "return _fails == 0 ? 0 : 1;",
     "自检入口必须保留退出码（防诊断代码误删破坏 Main 结构）"),
    ("require", "YamaUI/Input/UIInputRouter.cs", "HR-L：落空 PointerDown",
     "落空 PointerDown 清旧捕获不得回退（HR-L）"),
    ("require", "YamaModel/Implicit/YMSdfReport.cs", "public static bool TryLoad(string json, out Model m)",
     "SDF 结构化观察报告不得回退"),
    ("require", "YamaModel/Implicit/YMSurfaceNets.cs", "double.IsNaN(fv) || double.IsPositiveInfinity(fv)",
     "非有限场采样净化不得回退（HR-N）"),
    ("require", "YamaCLI/ModelCommand.cs", "--report",
     "yama model sdf 报告出口不得回退"),
    ("require", ".github/workflows/build.yml", "yama_cli_sdf_report.json",
     "CLI 门禁必须覆盖 SDF 报告产物"),
    ("require", "YamaModel.Demo/Program.cs", "HR-43 NaN/Inf field samples sanitized",
     "非有限场红队断言必须留在自检里"),
    ("require", "YamaEngine.Tests/YamaModelIntegrationTests.cs", "SdfReportAndField",
     "SDF 报告与场净化必须纳入 xUnit 聚合检查"),
]


def main():
    gate = "--gate" in sys.argv
    results = []
    ok = True
    for kind, rel, pattern, why in RULES:
        path = os.path.join(ROOT, rel)
        try:
            with open(path, "r", encoding="utf-8") as f:
                text = f.read()
        except OSError:
            results.append({"rule": kind, "file": rel, "pattern": pattern,
                            "ok": False, "why": why, "detail": "file missing"})
            ok = False
            continue
        found = pattern in text
        passed = (not found) if kind == "forbid" else found
        if not passed:
            ok = False
        results.append({"rule": kind, "file": rel, "pattern": pattern,
                        "ok": passed, "why": why})
    report = {"rules": len(results), "passed": sum(1 for r in results if r["ok"]),
              "failed": sum(1 for r in results if not r["ok"]), "ok": ok,
              "results": results}
    out = os.path.join(ROOT, "high_risk_audit.json")
    with open(out, "w", encoding="utf-8") as f:
        json.dump(report, f, ensure_ascii=False, indent=2)
    print("high-risk-audit rules=%d passed=%d failed=%d ok=%s -> %s" %
          (report["rules"], report["passed"], report["failed"], ok, out))
    for r in results:
        if not r["ok"]:
            print("  FAIL [%s] %s :: %s (%s)" % (r["rule"], r["file"], r["why"], r.get("pattern")))
    return 0 if (ok or not gate) else 1


if __name__ == "__main__":
    sys.exit(main())
