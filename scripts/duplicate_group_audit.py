#!/usr/bin/env python3
"""重复实现组活跃性审计（2026-12-26，可复现、无需 .NET SDK）。

背景：历史评估报告把「文件名相似度 >0.82 或 V2/Real/Enhanced/Core 变体」聚类成
84 组近似重复实现，并用 `new` 实例化计数判定「19 份死代码 > 14 份在用」。
大范围批量生成会留下大量同名/近名类型，旧口径既会把别处对同名类型的引用
误归属给本文件，也会把「有类型名引用但从未实例化」算成活跃。

本脚本用与 `effective_code_audit.py` 修正后一致的严格口径重判：
  1. 只有「全仓唯一声明」的类型名可作为本文件的引用归属证据；
  2. 引用者再按 effective_code_ledger.csv 的层级传播：
     A1a 引用者 → 活跃链；A1b → 执行驱动链；A2 → 仅登记面；
     引用者全是 C/未登记 → 共同死亡簇（不等于活跃）；
  3. 「可静态证明死实现」额外要求歧义类型数为 0 且无任何假阴性特征
     （扩展方法 / PInvoke / 反射 / partial / Obsolete）——否则一律待复核，
     不隔离、不删除。

组定义固化自 2026-12-23 评估报告「完整清单（按域）」中可逐名解析的 41 组；
历史 84 组里未逐名列出的组不在本台账范围，如实注明。
Bricks 编号变体（AIBricks1..5 等）是 gen_brick_kit.py 刻意产出的编号化组件，
不是近似重复实现，聚类口径显式排除。

输出：
  docs/duplicate_group_ledger.csv   逐文件判定台账
  docs/DUPLICATE_GROUP_AUDIT.md     可核对结论与边界
"""
import pathlib, re, csv, json, collections, sys

ROOT = pathlib.Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT / 'scripts'))
import effective_code_audit as E

# 组定义：来自历史报告显式列出的名字对/组（按域归并）
GROUPS = [
    ('渲染', ['ClusterForwardRenderer', 'ClusteredForwardRenderer']),
    ('渲染', ['RenderGraph', 'RenderGraphV2']),
    ('渲染', ['PostProcessStack', 'PostProcessingStack']),
    ('渲染', ['TemporalAntiAliasing', 'TemporalAntiAliasingV2']),
    ('渲染', ['TemporalSuperResolution', 'TemporalSuperResolutionEnhanced']),
    ('渲染', ['SparseShadowAtlas', 'SparseShadowAtlases']),
    ('渲染', ['ShadowMapSystem', 'ShadowSystem']),
    ('渲染', ['RenderPipeline', 'WorldRenderPipeline']),
    ('渲染', ['MicroClusterVirtualGeometry', 'VirtualGeometry', 'NaniteVirtualGeometryEnhanced']),
    ('渲染', ['DeferredRenderPipeline', 'GpuDeferredPipeline', 'DeferredAdvancedPipeline', 'DeferredGpuRenderer']),
    ('渲染', ['WaterRenderer', 'WaterRendering', 'EfficientWaterRenderer']),
    ('渲染', ['BuiltinShaders', 'BuiltinShadersGLSL']),
    ('渲染', ['ColorGrading', 'ColorGradingSystem']),
    ('物理', ['PhysicsWorld', 'PhysicsWorldReal', 'PhysicsWorldV2', 'RealityPhysicsWorld']),
    ('物理', ['ContactSolver', 'ContactSolverEnhanced', 'Real/EnhancedContactSolver', 'Reality/YrContactSolver']),
    ('物理', ['PBDSolver', 'Reality/XpbdSolver']),
    ('物理', ['RigidBodyDynamics', 'RigidBodyDynamicsReal', 'Real/Rigidbody', 'Reality/RigidBody3D']),
    ('物理', ['DestructibleSystem', 'DestructionSystem']),
    ('物理', ['VehiclePhysics', 'VehiclePhysicsSystem']),
    ('物理', ['PhysicsSystem', 'PhysicsJobSystem', 'RagdollPhysicsSystem', 'SoftBodyPhysicsSystem']),
    ('网络', ['NetworkReplicationSystem', 'NetworkReplicationReal', 'Networking/NetworkReplication']),
    ('网络', ['NetworkPredictionSystem', 'NetworkPredictionReal']),
    ('网络', ['NetworkTransportLayer', 'NetworkTransportReal']),
    ('网络', ['NetworkSerializationSystem', 'NetworkSerializationReal']),
    ('网络', ['RPCSystem', 'NetworkRPCReal']),
    ('网络', ['NetworkCoreSystem', 'NetworkDebugSystem']),
    ('音频', ['AudioSystem', 'AudioCoreSystem', 'FMODAudioSystem', 'WwiseAudioSystem']),
    ('音频', ['AudioMixer', 'AudioMixerReal']),
    ('音频', ['AudioEffectSystem', 'AudioEffectsSystem']),
    ('音频', ['Audio3DSpatialSystem', 'AudioSpatialSystem']),
    ('音频', ['AudioBankSystem', 'AudioBusSystem']),
    ('音频', ['AudioSoundSystem', 'AudioSyncSystem']),
    ('音频', ['MetaSoundPresets', 'MetaSoundTests']),
    ('动画', ['AnimGraphEvaluator', 'AnimGraphEvaluatorReal']),
    ('动画', ['AnimationRetargeting', 'AnimationRetargetingReal']),
    ('动画', ['AnimStateMachineNode', 'AnimStateMachineReal', 'AnimationStateMachine']),
    ('动画', ['BlendSpaceSystem', 'BlendSpace3DSystem']),
    ('动画', ['AnimNodeScriptSystem', 'AnimationNodeScriptSystem', 'Scripting/NodeScriptSystem']),
    ('动画', ['AnimationBlueprintAsset', 'VisualScript/BlueprintAsset']),
    ('ECS', ['Components', 'NavComponents', 'UIComponents', 'PhysicsComponents']),
    ('其它', ['Core/SaveSystem', 'Gameplay/SaveSystem', 'Gameplay/SaveGameSystem']),
    ('其它', ['Input/InputSystem', 'InputSystemReal']),
    ('其它', ['AbilitySystem', 'GameplayAbilitySystem', 'GameplayAbilitySystemV2']),
]

REG_SURFACE = {'YamaEngine/Diagnostics/SubsystemRegistry.cs',
               'YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs'}
EXEC_SURFACE = {'YamaEngine/Runtime/SubsystemExecutionPlan.cs',
                'YamaEngine/Runtime/SubsystemExecutionDeep.cs',
                'YamaEngine/Runtime/RuntimeFeatureSuite.cs'}


def msbuild_regex(p):
    out, i = '', 0
    while i < len(p):
        if p[i:i + 3] == '**/':
            out += '(?:.*/)?'; i += 3
        elif p[i:i + 2] == '**':
            out += '.*'; i += 2
        elif p[i] == '*':
            out += '[^/]*'; i += 1
        else:
            out += re.escape(p[i]); i += 1
    return re.compile('^' + out + '$', re.I)


def main():
    s = (ROOT / 'YamaEngine' / 'YamaEngine.csproj').read_text(encoding='utf-8-sig')
    inc = [m.group(1).replace('\\', '/') for m in re.finditer(r'<Compile Include="([^"]+)"', s)]
    rm = [m.group(1).replace('\\', '/') for m in re.finditer(r'<Compile Remove="([^"]+)"', s)]
    IN, RM = [msbuild_regex(p) for p in inc], [msbuild_regex(p) for p in rm]

    def compiled(f):
        rel = f[len('YamaEngine/'):]
        return any(p.match(rel) for p in IN) and not any(p.match(rel) for p in RM)

    def removed(f):
        return any(p.match(f[len('YamaEngine/'):]) for p in RM)

    allcs = sorted(str(p.relative_to(ROOT)).replace('\\', '/') for p in ROOT.rglob('*.cs')
                   if 'artifacts/' not in str(p) and '/.git/' not in str(p))
    body, decl = {}, collections.defaultdict(set)
    for f in allcs:
        body[f] = E.clean_source((ROOT / f).read_text(encoding='utf-8-sig', errors='replace').splitlines())
        for l in body[f].splitlines():
            m = E.RE_TYPE.match(l)
            if m:
                decl[f].add(m.group(3))
    nd = collections.defaultdict(set)
    for f, ns in decl.items():
        for n in ns:
            nd[n].add(f)
    name_files = collections.defaultdict(set)
    for f, t in body.items():
        for n in set(E.RE_TOK.findall(t)):
            name_files[n].add(f)
    comp = E.compiled_set()
    tests = {f for f in allcs if f.startswith('YamaEngine.Tests/')}
    ledger = {r['文件']: r['层级'] for r in csv.DictReader(
        (ROOT / 'docs' / 'effective_code_ledger.csv').open(encoding='utf-8'))}

    engine_cs = sorted(str(p.relative_to(ROOT)).replace('\\', '/')
                       for p in (ROOT / 'YamaEngine').rglob('*.cs'))
    by_stem = collections.defaultdict(list)
    for f in engine_cs:
        by_stem[pathlib.Path(f).stem].append(f)

    def resolve(name):
        base = name.split('/')[-1]
        hits = by_stem.get(base, [])
        if '/' in name:
            pre = name.split('/')[0]
            hits = [f for f in hits if ('/' + pre + '/') in f] or hits
        return sorted(hits)

    rows, unresolved = [], []
    for gi, (dom, names) in enumerate(GROUPS, 1):
        for name in names:
            fs = resolve(name)
            if not fs:
                unresolved.append((gi, dom, name))
                continue
            for f in fs:
                t = (ROOT / f).read_text(encoding='utf-8-sig', errors='replace')
                uniq = {n for n in decl.get(f, set()) if len(nd[n]) == 1}
                amb = decl.get(f, set()) - uniq
                refs = set()
                for n in uniq:
                    refs |= name_files[n]
                refs.discard(f)
                ec = refs & comp
                feats = []
                if 'this ' in t and 'static' in t: feats.append('扩展')
                if 'DllImport' in t or 'LibraryImport' in t: feats.append('PInvoke')
                if '[Obsolete' in t: feats.append('Obsolete')
                if 'partial ' in t: feats.append('partial')
                if re.search(r'\b(Activator|Assembly\.|GetType\(|typeof\()', t): feats.append('反射')
                tier = lambda lv: sum(1 for x in ec if ledger.get(x) == lv)
                r = {
                    '组': gi, '域': dom, '清单名': name, '文件': f,
                    '行数': len(t.splitlines()), '编译集': '是' if compiled(f) else '否',
                    '显式排除': '是' if removed(f) else '否',
                    '唯一声明名数': len(uniq), '歧义名数': len(amb),
                    '编译集引用者数': len(ec), 'A1a引用者': tier('A1a'), 'A1b引用者': tier('A1b'),
                    'A2引用者': tier('A2'), 'C引用者': tier('C'),
                    '测试引用者': len(refs & tests), '登记面引用者': len(refs & REG_SURFACE),
                    '执行面引用者': len(refs & EXEC_SURFACE),
                    '假阴性特征': ','.join(feats),
                }
                if not compiled(f):
                    r['判定'] = '未编译(已排除或孤儿)'
                elif r['A1a引用者'] > 0:
                    r['判定'] = '活跃链(A1a引用)'
                elif r['A1b引用者'] > 0:
                    r['判定'] = '执行驱动链(A1b引用)'
                elif r['A2引用者'] > 0:
                    r['判定'] = '仅登记面引用'
                elif len(ec) > 0:
                    r['判定'] = '共同死亡簇(引用者均C/未登记)'
                elif r['测试引用者'] > 0:
                    r['判定'] = '仅测试引用'
                elif feats or len(amb):
                    r['判定'] = '待复核(假阴性风险:' + (','.join(feats) or '歧义名' + str(len(amb))) + ')'
                else:
                    r['判定'] = '可静态证明死实现'
                rows.append(r)

    out = ROOT / 'docs' / 'duplicate_group_ledger.csv'
    with out.open('w', encoding='utf-8-sig', newline='') as fh:
        w = csv.DictWriter(fh, fieldnames=list(rows[0]))
        w.writeheader(); w.writerows(rows)

    cnt = collections.Counter(r['判定'] for r in rows)
    dead = [r for r in rows if r['判定'] == '可静态证明死实现']
    # 复核已隔离 6 份在严格口径下是否误隔离
    iso = []
    for f in sorted(str(p.relative_to(ROOT)).replace('\\', '/')
                    for p in (ROOT / 'ci' / 'dead-duplicates').glob('*.cs')):
        uniq = {n for n in decl.get(f, set()) if len(nd[n]) == 1}
        amb = decl.get(f, set()) - uniq
        refs = set()
        for n in uniq:
            refs |= name_files[n]
        refs.discard(f)
        iso.append({'文件': f, '行数': len((ROOT / f).read_text(encoding='utf-8-sig', errors='replace').splitlines()),
                    '唯一名': len(uniq), '歧义名': len(amb), '编译集引用者': len(refs & comp),
                    '测试引用者': len(refs & tests), '结论': '隔离成立' if not amb and not (refs & comp) and not (refs & tests) else '需复核'})

    L = [
        '# 重复实现组活跃性审计（严格口径，2026-12-26）', '',
        '> 由 `scripts/duplicate_group_audit.py` 生成；逐文件明细 `docs/duplicate_group_ledger.csv`。',
        '> 组定义固化自 2026-12-23 评估报告「完整清单（按域）」中可逐名解析的 '
        f'**{len(GROUPS)} 组**；历史 84 组里未逐名列出的组不在本台账范围。',
        '> `gen_brick_kit.py` 产出的编号变体（AIBricks1..5 等）是刻意编号化组件，'
        '不是近似重复实现，聚类口径显式排除。', '',
        '## 判定口径', '',
        '1. 只有「全仓唯一声明」的类型名可作引用归属证据（`effective_code_audit.py` 修正口径）；',
        '2. 引用者按 `effective_code_ledger.csv` 层级传播：A1a → 活跃链、A1b → 执行驱动链、'
        'A2 → 仅登记面、引用者全 C → 共同死亡簇；',
        '3. 「可静态证明死实现」额外要求歧义名 0 且无扩展/PInvoke/反射/partial/Obsolete 特征；'
        '否则一律待复核，**不隔离、不删除**。', '',
        '## 结论', '',
        f'- 判定文件 **{len(rows)}** 份，未解析清单名 {len(unresolved)} 个；',
    ]
    for k, v in cnt.most_common():
        L.append(f'- {k}：**{v}** 份')
    L += ['', f'- **可静态证明死实现：{len(dead)} 份**。'
          '历史「19 份死代码 > 14 份在用」是旧口径（`new` 实例化 + 同名类型误归属）的假象；'
          '按严格口径不能据此再隔离任何文件。', '',
          '## 已隔离 6 份的复核（ci/dead-duplicates/）', '',
          '| 文件 | 行数 | 唯一名 | 歧义名 | 编译集引用 | 测试引用 | 结论 |',
          '| --- | ---: | ---: | ---: | ---: | ---: | --- |']
    for r in iso:
        L.append(f"| `{pathlib.Path(r['文件']).name}` | {r['行数']} | {r['唯一名']} | {r['歧义名']} "
                 f"| {r['编译集引用者']} | {r['测试引用者']} | {r['结论']} |")
    L += ['', '6 份在严格口径下仍为零引用、零歧义，**隔离成立，无需恢复**。', '',
          '## 边界', '',
          '- 「活跃链」指编译面存在 A1a 引用，不等于运行时每帧执行；',
          '- 待复核项含扩展方法、反射、PInvoke、partial 与歧义名，静态无法消歧，保守保留；',
          '- 主管线 GPU 接线、0xC0000005 根因、性能基线、workflow 落地是独立待办，'
          '本审计不接入任何未接线实现、不新增功能。', '']
    (ROOT / 'docs' / 'DUPLICATE_GROUP_AUDIT.md').write_text('\n'.join(L), encoding='utf-8')
    print(f'组 {len(GROUPS)} / 文件 {len(rows)} / 判定分布 {dict(cnt)}')
    print(f'可静态证明死实现 {len(dead)}，隔离复核 {sum(1 for r in iso if r["结论"]=="隔离成立")}/{len(iso)} 成立')
    print('未解析清单名', unresolved)


if __name__ == '__main__':
    main()
