// 由 scripts/gen_parity_matrix.py 生成；能力对照矩阵门禁回归。
using System;
using System.Collections.Generic;
using YamaEngine.Diagnostics;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class CapabilityParityMatrixTests
{
    public static void TestParityShape()
    {
        AssertEqual(18, CapabilityParityMatrix.GroupCount, "功能面组数");
        AssertEqual(18, CapabilityParityMatrix.Items().Count, "条目数");
        AssertEqual(18, CapabilityParityMatrix.ExecutedGroupCount, "有执行证据组数");
        AssertEqual(0, CapabilityParityMatrix.Gaps().Length, "缺口数");
        AssertTrue(CapabilityParityMatrix.Verify(out string reason), "自校验: " + reason);
        AssertTrue(CapabilityParityMatrix.Coverage() > 0.0, "覆盖率应为正");
        AssertTrue(CapabilityParityMatrix.Coverage() <= 1.0, "覆盖率不应超过 1");
    }

    public static void TestParityGroupsUniqueAndLegal()
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var e in CapabilityParityMatrix.Items())
        {
            AssertTrue(seen.Add(e.Group), "组名不应重复: " + e.Group);
            AssertTrue(e.Group.Length > 0, "组名不应为空");
            AssertTrue(e.Domains.Length > 0, "域映射不应为空: " + e.Group);
            AssertTrue(e.Registry >= 0 && e.Execution >= 0, "计数不应为负: " + e.Group);
            AssertTrue(e.StrongLines == e.A1a + e.A1b, "强链行合计: " + e.Group);
            AssertTrue(e.State == "executed" || e.State == "registered" || e.State == "gap",
                       "状态合法: " + e.Group);
            AssertTrue(CapabilityParityMatrix.TryGet(e.Group, out var got), "可查: " + e.Group);
            AssertEqual(e.Execution, got.Execution, "查询一致: " + e.Group);
        }
        AssertTrue(!CapabilityParityMatrix.TryGet("__bad__", out _), "未知组应查不到");
    }

    public static void TestParityExecutionEvidence()
    {
        int sum = 0;
        foreach (var e in CapabilityParityMatrix.Items()) sum += e.Execution;
        AssertEqual(631, sum, "执行条目合计");
        AssertEqual(631, CapabilityParityMatrix.TotalExecutionEntries,
                   "常量与逐组求和一致");
        AssertTrue(CapabilityParityMatrix.TryGet("NodeSceneSystem", out var ev_NodeSceneSystem) && ev_NodeSceneSystem.Execution > 0, "NodeSceneSystem 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("ScriptingLanguages", out var ev_ScriptingLanguages) && ev_ScriptingLanguages.Execution > 0, "ScriptingLanguages 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("NativeExtension", out var ev_NativeExtension) && ev_NativeExtension.Execution > 0, "NativeExtension 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("Dedicated2D", out var ev_Dedicated2D) && ev_Dedicated2D.Execution > 0, "Dedicated2D 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("3DRendering", out var ev_3DRendering) && ev_3DRendering.Execution > 0, "3DRendering 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("RendererVariants", out var ev_RendererVariants) && ev_RendererVariants.Execution > 0, "RendererVariants 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("ShaderAuthoring", out var ev_ShaderAuthoring) && ev_ShaderAuthoring.Execution > 0, "ShaderAuthoring 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("AnimationEditor", out var ev_AnimationEditor) && ev_AnimationEditor.Execution > 0, "AnimationEditor 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("Physics3D2D", out var ev_Physics3D2D) && ev_Physics3D2D.Execution > 0, "Physics3D2D 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("NavigationPathfinding", out var ev_NavigationPathfinding) && ev_NavigationPathfinding.Execution > 0, "NavigationPathfinding 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("AudioBusEffects", out var ev_AudioBusEffects) && ev_AudioBusEffects.Execution > 0, "AudioBusEffects 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("Internationalization", out var ev_Internationalization) && ev_Internationalization.Execution > 0, "Internationalization 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("ProfilerDebugger", out var ev_ProfilerDebugger) && ev_ProfilerDebugger.Execution > 0, "ProfilerDebugger 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("MultiplayerNetworking", out var ev_MultiplayerNetworking) && ev_MultiplayerNetworking.Execution > 0, "MultiplayerNetworking 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("CrossPlatformEditor", out var ev_CrossPlatformEditor) && ev_CrossPlatformEditor.Execution > 0, "CrossPlatformEditor 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("XRTools", out var ev_XRTools) && ev_XRTools.Execution > 0, "XRTools 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("ExportAndPackaging", out var ev_ExportAndPackaging) && ev_ExportAndPackaging.Execution > 0, "ExportAndPackaging 应有执行证据");
        AssertTrue(CapabilityParityMatrix.TryGet("AssetAndContentTools", out var ev_AssetAndContentTools) && ev_AssetAndContentTools.Execution > 0, "AssetAndContentTools 应有执行证据");
    }

    public static void TestParityGapsAreHonest()
    {
        var gaps = CapabilityParityMatrix.Gaps();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var g in gaps)
        {
            AssertTrue(seen.Add(g), "缺口不应重复");
            AssertTrue(CapabilityParityMatrix.TryGet(g, out var ev), "缺口组应存在: " + g);
            AssertEqual(0, ev.Execution, "缺口组执行证据应为 0: " + g);
        }
        var text = CapabilityParityMatrix.Diagnostics();
        AssertTrue(text.Contains("groups=18"), "诊断应含组数");
        AssertTrue(text.Contains("gaps="), "诊断应含缺口数");
        AssertTrue(text.Contains("strongLines="), "诊断应含强链行数");
        AssertTrue(CapabilityParityMatrix.StrongLinesTotal() > 0, "强链行合计应为正");
    }
}

