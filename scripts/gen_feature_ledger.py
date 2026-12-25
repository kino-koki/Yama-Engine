#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""功能点级能力台账：把 18 组 Godot 官方功能面拆到可核对的功能点。

基准：Godot 官方 features / list_of_features / 官网首页 / 发布策略（4.x 功能面）。
Godot 5.0 官方无具体时间表，本台账不宣称与 5.0 打平，只把「广度」从组级下沉到功能点级。

每个功能点给出：
    group / feature / domains / registry / execution / sample
其中 registry、execution、sample 全部由可复现清单派生，不手工填数。

产出：
    YamaEngine/Diagnostics/CapabilityFeatureLedger.cs
    YamaEngine.Tests/CapabilityFeatureLedgerTests.cs
    docs/CAPABILITY_FEATURE_LEDGER.md
    docs/capability_feature_ledger.json
"""
import json, pathlib, collections, sys

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import gen_subsystem_runtime as R1
import gen_parity_matrix as PM

ROOT = R1.ROOT
OUT = ROOT / 'docs' / 'capability_feature_ledger.json'

# (组, 功能点, Yama 域列表) —— 功能点名取自 Godot 官方功能列表/官网首页措辞
FEATURES = [
    ('NodeSceneSystem', 'NodeAndSceneTree', ['Gameplay', 'GameFramework']),
    ('NodeSceneSystem', 'SceneInstancing', ['Gameplay', 'Runtime']),
    ('NodeSceneSystem', 'Signals', ['Core', 'GameFramework']),
    ('NodeSceneSystem', 'NodePathReference', ['Core', 'Gameplay']),
    ('NodeSceneSystem', 'RunScriptsInEditor', ['Scripting', 'Editor']),
    ('NodeSceneSystem', 'LiveScriptReload', ['Scripting', 'Editor']),
    ('NodeSceneSystem', 'LiveSceneEditing', ['Editor', 'Runtime']),
    ('NodeSceneSystem', 'MultipleRunningInstances', ['Runtime', 'Network']),
    ('NodeSceneSystem', 'EmbeddedGameWindow', ['Editor', 'UI']),
    ('ScriptingLanguages', 'GDScriptLikeLanguage', ['Scripting']),
    ('ScriptingLanguages', 'CSharpDotNet', ['Scripting', 'Core']),
    ('ScriptingLanguages', 'VisualScripting', ['VisualScript']),
    ('ScriptingLanguages', 'CodeEditingIntegration', ['CodeEditing', 'Editor']),
    ('NativeExtension', 'GDExtensionCppRustZig', ['PluginSystem', 'DCC']),
    ('NativeExtension', 'PluginExtensionPoints', ['PluginSystem']),
    ('NativeExtension', 'ProjectTemplates', ['Projects']),
    ('Dedicated2D', 'Dedicated2DPixelCoordinates', ['Cel2D']),
    ('Dedicated2D', '2DNodes', ['Cel2D', 'UI']),
    ('Dedicated2D', '2DPhysics', ['Physics', 'Cel2D']),
    ('Dedicated2D', 'ScenePaint', ['Cel2D', 'Editor']),
    ('Dedicated2D', '9SliceAndControls', ['Cel2D', 'UI']),
    ('3DRendering', '3DNodes', ['Rendering', 'Gameplay']),
    ('RendererVariants', 'ForwardPlusRenderer', ['Rendering', 'Vulkan']),
    ('RendererVariants', 'MobileRenderer', ['Rendering', 'Platform']),
    ('RendererVariants', 'CompatibilityRenderer', ['Rendering', 'RHI']),
    ('3DRendering', 'RenderingDeviceAbstraction', ['RHI', 'Vulkan']),
    ('3DRendering', 'VolumetricFogAndGI', ['Rendering']),
    ('3DRendering', 'SSAOAndSSR', ['Rendering']),
    ('3DRendering', 'GlowAndHDR', ['Rendering']),
    ('3DRendering', 'RectAreaLights', ['Rendering']),
    ('3DRendering', 'HardwareRayTracingFoundation', ['Vulkan', 'RHI']),
    ('3DRendering', 'MeshAndClusterGeometry', ['MicroCluster', 'Rendering']),
    ('ShaderAuthoring', 'ShaderLanguage', ['Rendering', 'Scripting']),
    ('ShaderAuthoring', '2D3DComputeShaders', ['Rendering', 'RHI']),
    ('ShaderAuthoring', 'VisualShaderPreview', ['Rendering', 'Editor']),
    ('ShaderAuthoring', 'ShaderBakeForLoadTime', ['Build', 'Rendering']),
    ('AnimationEditor', 'AnimateAnyProperty', ['Animation']),
    ('AnimationEditor', 'SkeletalAnimation', ['Animation', 'Skinning']),
    ('AnimationEditor', 'AnimationTreeStateMachine', ['Animation', 'Character']),
    ('AnimationEditor', 'BlendAndRootMotion', ['Animation']),
    ('AnimationEditor', '3DVertexSnap', ['Editor', 'Modeling']),
    ('Physics3D2D', 'Bullet3DPhysics', ['Physics', 'Reality']),
    ('Physics3D2D', 'RigidBodiesJointsVehicles', ['Physics']),
    ('Physics3D2D', 'RagdollAndCharacter', ['Physics', 'Character']),
    ('Physics3D2D', 'ContinuousCollisionAndFluid', ['Physics', 'Reality']),
    ('NavigationPathfinding', 'NavigationServerAStar', ['AI', 'NPC']),
    ('NavigationPathfinding', 'DynamicObstaclesAndCrowd', ['AI', 'NPC']),
    ('NavigationPathfinding', '3DNavmeshGeneration', ['AI', 'NPC']),
    ('AudioBusEffects', '2D3DAudioPlayback', ['Audio']),
    ('AudioBusEffects', 'BusEffectChain', ['Audio']),
    ('AudioBusEffects', 'ReverbCompressorLimiter', ['Audio']),
    ('AudioBusEffects', 'RealtimeSpectrum', ['Audio', 'Diagnostics']),
    ('Internationalization', 'CsvTranslationTables', ['Localization']),
    ('Internationalization', 'POFilesAndStringExtraction', ['Localization']),
    ('Internationalization', 'RTLAndLineBreaking', ['Localization', 'UI']),
    ('Internationalization', 'EmojiFontFallback', ['Localization', 'UI']),
    ('ProfilerDebugger', 'CPUAndGPUFrameProfiler', ['Diagnostics']),
    ('ProfilerDebugger', 'MemoryAndNodeMonitors', ['Diagnostics']),
    ('ProfilerDebugger', 'CustomPerformanceMonitors', ['Diagnostics']),
    ('ProfilerDebugger', 'TracyAndPerfettoTracing', ['Diagnostics', 'Testing']),
    ('ProfilerDebugger', 'VisualDebugger', ['Diagnostics', 'Editor']),
    ('MultiplayerNetworking', 'MultiplayerAPIAndRPC', ['Network']),
    ('MultiplayerNetworking', 'StateSyncAndPrediction', ['Network']),
    ('MultiplayerNetworking', 'ServerAuthority', ['Network']),
    ('MultiplayerNetworking', 'ENetWebSocketWebRTC', ['Network']),
    ('CrossPlatformEditor', 'WindowsMacLinuxBSD', ['Platform', 'Editor']),
    ('CrossPlatformEditor', 'AndroidTabletEditing', ['Platform', 'Editor']),
    ('CrossPlatformEditor', 'OfflineReferenceDocs', ['Editor', 'Scripting']),
    ('CrossPlatformEditor', 'CommunityTranslations', ['Localization', 'Editor']),
    ('CrossPlatformEditor', 'EditorPluginsAndAssetStore', ['PluginSystem', 'Editor']),
    ('XRTools', 'OpenXRAndWebXR', ['Platform', 'RHI']),
    ('XRTools', 'XRExport', ['Build', 'Platform']),
    ('ExportAndPackaging', 'DesktopMobileWebExport', ['Build', 'Platform']),
    ('ExportAndPackaging', 'ConsoleViaPublishers', ['Build']),
    ('ExportAndPackaging', 'ProjectManager', ['Projects', 'Build']),
    ('ExportAndPackaging', 'AccessibilityKit', ['Editor', 'UI']),
    ('AssetAndContentTools', 'ImportPipeline', ['Assets']),
    ('AssetAndContentTools', 'TSCNSceneFormat', ['DataSystem', 'Assets']),
    ('AssetAndContentTools', 'NodeIdsForRefactoring', ['DataSystem', 'Editor']),
    ('AssetAndContentTools', 'ModelingAndBooleanOps', ['Modeling']),
    ('AssetAndContentTools', 'ParticlesAndVFX', ['Particles']),
    ('AssetAndContentTools', 'MemoryPoolsAndBudgets', ['Memory', 'Diagnostics']),
]


def load():
    reg = json.loads((ROOT / 'docs' / 'subsystem_registry_manifest.json').read_text(encoding='utf-8'))['entries']
    p1 = json.loads(R1.MANIFEST.read_text(encoding='utf-8'))['entries']
    p2 = json.loads((ROOT / 'docs' / 'subsystem_execution_deep_manifest.json').read_text(encoding='utf-8'))['entries']
    regc = collections.Counter(e['domain'] for e in reg)
    execc = collections.Counter(e['domain'] for e in p1 + p2)
    samples = collections.defaultdict(list)
    for e in p1 + p2:
        if len(samples[e['domain']]) < 2:
            samples[e['domain']].append(e['name'].split('#')[0])
    # 无执行证据的域（如 Projects）：给出该域首个 typeof 登记类型，
    # 使每个功能点的样例都能反查到真实类型定义，同时如实反映「只有登记面」。
    registered = collections.defaultdict(list)
    for e in reg:
        if len(registered[e['domain']]) < 1:
            registered[e['domain']].append(e['clr_name'])
    return regc, execc, samples, registered


def build():
    regc, execc, samples, registered = load()
    rows = []
    for group, feat, domains in FEATURES:
        r = sum(regc[d] for d in domains)
        e = sum(execc[d] for d in domains)
        sm = []
        for d in domains:
            sm.extend(samples[d][:1])
        if not sm:
            for d in domains:
                sm.extend(registered[d][:1])
        rows.append({
            'group': group, 'feature': feat, 'domains': domains,
            'registry': r, 'execution': e,
            'sample': '; '.join(dict.fromkeys(sm))[:150],
            'state': 'executed' if e > 0 else ('registered' if r > 0 else 'gap'),
        })
    return rows


def emit_cs(rows):
    p = ROOT / 'YamaEngine' / 'Diagnostics' / 'CapabilityFeatureLedger.cs'
    n = len(rows)
    ex = sum(1 for r in rows if r['state'] == 'executed')
    groups = len(set(r['group'] for r in rows))
    L = [
        '// 由 scripts/gen_feature_ledger.py 生成；数据快照 docs/capability_feature_ledger.json',
        '// Godot 4.x 官方功能面拆到功能点级；基准说明见 docs/CAPABILITY_PARITY_MATRIX.md。',
        '// registry/execution/sample 全部由可复现清单派生，不是手工填数，也不是能力等价宣称。',
        'using System;',
        'using System.Collections.Generic;',
        '',
        'namespace YamaEngine.Diagnostics',
        '{',
        '    /// <summary>单个功能点的可核对证据。</summary>',
        '    public readonly struct FeatureEvidence',
        '    {',
        '        public readonly string Group;',
        '        public readonly string Feature;',
        '        public readonly string Domains;',
        '        public readonly int Registry;',
        '        public readonly int Execution;',
        '        public readonly string Sample;',
        '        public readonly string State;',
        '        public FeatureEvidence(string group, string feature, string domains,',
        '                              int registry, int execution, string sample, string state)',
        '        { Group = group; Feature = feature; Domains = domains; Registry = registry;',
        '          Execution = execution; Sample = sample; State = state; }',
        '        public override string ToString()',
        '            => Feature + " [" + Group + "] reg=" + Registry.ToString() +',
        '               " exec=" + Execution.ToString() + " state=" + State;',
        '    }',
        '',
        '    /// <summary>功能点级能力台账：' + str(groups) + ' 组拆成 ' + str(n) + ' 个可核对功能点。</summary>',
        '    public static class CapabilityFeatureLedger',
        '    {',
        f'        public const int Count = {n};',
        f'        public const int GroupCount = {groups};',
        f'        public const int ExecutedCount = {ex};',
        '',
        '        private static readonly FeatureEvidence[] _items = new FeatureEvidence[]',
        '        {',
    ]
    for r in rows:
        L.append(f'            new FeatureEvidence("{r["group"]}", "{r["feature"]}", '
                 f'"{",".join(r["domains"])}", {r["registry"]}, {r["execution"]}, '
                 f'"{r["sample"]}", "{r["state"]}"),')
    L += [
        '        };',
        '',
        '        public static IReadOnlyList<FeatureEvidence> Items() => _items;',
        '',
        '        public static bool TryGet(string feature, out FeatureEvidence evidence)',
        '        {',
        '            for (int i = 0; i < _items.Length; i++)',
        '                if (string.Equals(_items[i].Feature, feature, StringComparison.Ordinal))',
        '                { evidence = _items[i]; return true; }',
        '            evidence = default;',
        '            return false;',
        '        }',
        '',
        '        /// <summary>取指定组下的全部功能点。</summary>',
        '        public static FeatureEvidence[] ForGroup(string group)',
        '        {',
        '            var acc = new List<FeatureEvidence>();',
        '            if (group == null) return acc.ToArray();',
        '            for (int i = 0; i < _items.Length; i++)',
        '                if (string.Equals(_items[i].Group, group, StringComparison.Ordinal))',
        '                    acc.Add(_items[i]);',
        '            return acc.ToArray();',
        '        }',
        '',
        '        /// <summary>没有真实执行证据的功能点，如实列出。</summary>',
        '        public static string[] Gaps()',
        '        {',
        '            var acc = new List<string>();',
        '            for (int i = 0; i < _items.Length; i++)',
        '                if (_items[i].State != "executed") acc.Add(_items[i].Feature);',
        '            return acc.ToArray();',
        '        }',
        '',
        '        /// <summary>组级覆盖率（有执行证据的功能点 / 全部功能点）。</summary>',
        '        public static double Coverage() => Count == 0 ? 0 : (double)ExecutedCount / Count;',
        '',
        '        public static bool Verify(out string reason)',
        '        {',
        '            reason = "";',
        '            if (_items.Length != Count) { reason = "功能点数不一致"; return false; }',
        '            int ex = 0;',
        '            var seen = new HashSet<string>(StringComparer.Ordinal);',
        '            var groups = new HashSet<string>(StringComparer.Ordinal);',
        '            for (int i = 0; i < _items.Length; i++)',
        '            {',
        '                var e = _items[i];',
        '                if (!seen.Add(e.Feature)) { reason = "功能点重复: " + e.Feature; return false; }',
        '                groups.Add(e.Group);',
        '                if (e.State != "executed" && e.State != "registered" && e.State != "gap")',
        '                { reason = "状态非法: " + e.Feature; return false; }',
        '                if (e.State == "executed" && e.Execution <= 0)',
        '                { reason = "执行态无证据: " + e.Feature; return false; }',
        '                if (e.State == "executed") ex++;',
        '            }',
        '            if (ex != ExecutedCount) { reason = "执行态计数不一致"; return false; }',
        '            if (groups.Count != GroupCount) { reason = "组数不一致"; return false; }',
        '            return true;',
        '        }',
        '',
        '        public static string Diagnostics()',
        '        {',
        '            return "features=" + Count.ToString() + " groups=" + GroupCount.ToString() +',
        '                   " executed=" + ExecutedCount.ToString() + " gaps=" + Gaps().Length.ToString();',
        '        }',
        '    }',
        '}',
        '',
    ]
    p.write_text('\n'.join(L) + '\n', encoding='utf-8')
    return p


def emit_tests(rows):
    p = ROOT / 'YamaEngine.Tests' / 'CapabilityFeatureLedgerTests.cs'
    n = len(rows)
    ex = sum(1 for r in rows if r['state'] == 'executed')
    groups = len(set(r['group'] for r in rows))
    B = [
        '// 由 scripts/gen_feature_ledger.py 生成；功能点台账门禁回归。',
        'using System;',
        'using System.Collections.Generic;',
        'using YamaEngine.Diagnostics;',
        'using static YamaEngine.Tests.TestHelpers;',
        '',
        'namespace YamaEngine.Tests;',
        '',
        'public static class CapabilityFeatureLedgerTests',
        '{',
        '    public static void TestFeatureLedgerShape()',
        '    {',
        f'        AssertEqual({n}, CapabilityFeatureLedger.Count, "功能点数");',
        f'        AssertEqual({groups}, CapabilityFeatureLedger.GroupCount, "组数");',
        f'        AssertEqual({ex}, CapabilityFeatureLedger.ExecutedCount, "有执行证据功能点数");',
        f'        AssertEqual({len(rows) - ex}, CapabilityFeatureLedger.Gaps().Length, "缺口数");',
        f'        AssertEqual({n}, CapabilityFeatureLedger.Items().Count, "条目数");',
        '        AssertTrue(CapabilityFeatureLedger.Verify(out string reason), "自校验: " + reason);',
        '        AssertTrue(CapabilityFeatureLedger.Coverage() > 0.0 &&',
        '                   CapabilityFeatureLedger.Coverage() <= 1.0, "覆盖率范围");',
        '    }',
        '',
        '    public static void TestFeatureLedgerUniqueAndLegal()',
        '    {',
        '        var seen = new HashSet<string>(StringComparer.Ordinal);',
        '        foreach (var e in CapabilityFeatureLedger.Items())',
        '        {',
        '            AssertTrue(seen.Add(e.Feature), "功能点不应重复: " + e.Feature);',
        '            AssertTrue(e.Group.Length > 0 && e.Domains.Length > 0, "组/域不应为空");',
        '            AssertTrue(e.Registry >= 0 && e.Execution >= 0, "计数不应为负");',
        '            AssertTrue(CapabilityFeatureLedger.TryGet(e.Feature, out var got), "可查: " + e.Feature);',
        '            AssertEqual(e.Execution, got.Execution, "查询一致: " + e.Feature);',
        '        }',
        '        AssertTrue(!CapabilityFeatureLedger.TryGet("__bad__", out _), "未知功能点应查不到");',
        '        AssertEqual(0, CapabilityFeatureLedger.ForGroup("__bad__").Length, "未知组应为空");',
        '    }',
        '',
        '    public static void TestFeatureLedgerGroupCoverage()',
        '    {',
        '        var groups = new HashSet<string>(StringComparer.Ordinal);',
        '        foreach (var e in CapabilityFeatureLedger.Items()) groups.Add(e.Group);',
        f'        AssertEqual({groups}, groups.Count, "组数");',
        '        int total = 0;',
        '        foreach (var g in groups)',
        '        {',
        '            var arr = CapabilityFeatureLedger.ForGroup(g);',
        '            AssertTrue(arr.Length > 0, "每组应有功能点: " + g);',
        '            total += arr.Length;',
        '        }',
        f'        AssertEqual({n}, total, "各组功能点合计");',
        '        var t = CapabilityFeatureLedger.Diagnostics();',
        f'        AssertTrue(t.Contains("features={n}"), "诊断应含功能点数");',
        '        AssertTrue(t.Contains("gaps="), "诊断应含缺口数");',
        '    }',
        '',
        '    public static void TestFeatureLedgerGapsAreHonest()',
        '    {',
        '        foreach (var g in CapabilityFeatureLedger.Gaps())',
        '        {',
        '            AssertTrue(CapabilityFeatureLedger.TryGet(g, out var ev), "缺口功能点应存在: " + g);',
        '            AssertEqual(0, ev.Execution, "缺口功能点执行证据应为 0: " + g);',
        '        }',
        '    }',
        '}',
        '',
    ]
    p.write_text('\n'.join(B) + '\n', encoding='utf-8')
    return p


def emit_doc(rows):
    p = ROOT / 'docs' / 'CAPABILITY_FEATURE_LEDGER.md'
    n = len(rows)
    ex = sum(1 for r in rows if r['state'] == 'executed')
    groups = collections.Counter(r['group'] for r in rows)
    L = [
        '# 功能点级能力台账（Godot 4.x 官方功能面 ↔ Yama 证据）', '',
        '> 由 `scripts/gen_feature_ledger.py` 生成；数据快照 `docs/capability_feature_ledger.json`。',
        '> 把 `docs/CAPABILITY_PARITY_MATRIX.md` 的 18 组下沉到 **' + str(n) + ' 个功能点**，',
        '> 每个点的登记数、真实执行数、类型样例全部由可复现清单派生。', '',
        '## 基准边界（同组级矩阵）', '',
        '- Godot 5.0 官方**无具体时间表**（发布策略原文），最新稳定 4.8（2026-12-10）、4.9-dev1 开发中；',
        '  功能点取自官方 features / list_of_features / 官网首页的 4.x 功能面，**不宣称与 5.0 打平**。',
        '- `registry` = typeof 登记条目数，`execution` = 两层执行清单的真实执行条目数（域可重叠，故不同功能点会共享证据）；',
        '  `sample` 来自执行清单的具体类型名，便于反查。',
        '- **静态证据 ≠ 运行时等价**：没有出图、帧率、生产编辑器、导出矩阵或主机适配的实测数据。', '',
        f'## 汇总：{len(groups)} 组 / {n} 功能点，{ex} 个有真实执行证据，{n - ex} 个缺口', '',
        '| 组 | 功能点 | Yama 域 | 登记 | 真实执行 | 类型样例 | 状态 |',
        '| --- | --- | --- | ---: | ---: | --- | --- |',
    ]
    for r in rows:
        L.append(f'| `{r["group"]}` | `{r["feature"]}` | {", ".join("`"+d+"`" for d in r["domains"])} | '
                 f'{r["registry"]} | {r["execution"]} | {r["sample"] or "—"} | `{r["state"]}` |')
    gaps = [r['feature'] for r in rows if r['state'] != 'executed']
    L += ['', '## 缺口', '']
    L += [f'- `{g}`' for g in gaps] if gaps else ['- 无（仍不等于能力等价，见上文边界）。']
    L += ['', '## 提供的入口', '',
          '| API | 作用 |', '| --- | --- |',
          '| `Items()` / `TryGet(feature, out)` / `ForGroup(group)` | 逐点/逐组证据 |',
          '| `Gaps()` / `Coverage()` | 缺口与功能点级覆盖率 |',
          '| `Verify(out reason)` / `Diagnostics()` | 自校验与诊断串 |', '',
          '## 再生', '',
          '```bash',
          'python3 scripts/gen_feature_ledger.py',
          'python3 scripts/gen_parity_matrix.py',
          'python3 scripts/effective_code_audit.py',
          '```', '']
    p.write_text('\n'.join(L), encoding='utf-8')
    return p


def main():
    rows = build()
    OUT.write_text(json.dumps({
        'generator': 'scripts/gen_feature_ledger.py',
        'note': 'Godot 4.x 官方功能面功能点级台账；Godot 5.0 无官方时间表，不宣称打平',
        'features': rows,
        'gaps': [r['feature'] for r in rows if r['state'] != 'executed'],
    }, ensure_ascii=False, indent=1), encoding='utf-8')
    ex = sum(1 for r in rows if r['state'] == 'executed')
    print('功能点', len(rows), '组', len(set(r['group'] for r in rows)),
          '有执行证据', ex, '缺口', len(rows) - ex)
    for f in (emit_cs(rows), emit_tests(rows), emit_doc(rows), OUT):
        print('生成', f.relative_to(ROOT), sum(1 for _ in f.open('rb')), '行')


if __name__ == '__main__':
    main()
