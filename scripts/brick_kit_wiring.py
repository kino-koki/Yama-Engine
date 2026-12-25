#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Brick Kit 真实装配入口生成器（gen_brick_kit.py 的模块）。

把 2400 个组件从「生成但零引用」变成「编译集内被 new、且被门禁测试逐个执行」：
- BrickCatalogWiring.cs：按语义名 switch 工厂 + 实体装配 + 登记预算诊断；
- BrickCatalogWiringTests.cs：全目录逐组件实例化、校验、序列化往返、预算核算。

不使用反射创建组件、不吞异常、不降阈值；纯 CPU、有界循环、无 GPU/网络/Sleep。
"""
import pathlib


def emit_wiring(g):
    ROOT, CAT, BD = g['ROOT'], g['CATALOG'], g['BY_DOMAIN']
    out = []

    p = ROOT / 'YamaEngine' / 'Gameplay' / 'Bricks' / 'BrickCatalogWiring.cs'
    L = [
        '// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json',
        '// 真实装配入口：把目录里的每个组件类型接入编译集内的可调用链，而非仅存在于契约字符串里。',
        'using System;',
        'using System.Collections.Generic;',
        'using YamaEngine.Bricks;',
        'using YamaEngine.Diagnostics;',
        '',
        'namespace YamaEngine.Bricks',
        '{',
        '    /// <summary>组件目录装配器：按语义名创建并登记预算，供场景/编辑器侧显式调用。</summary>',
        '    public static class BrickCatalogWiring',
        '    {',
        f'        public const int ComponentCount = {len(CAT)};',
        f'        public const int DomainCount = {len(BD)};',
        f'        public const int VariantCount = {len(g["VARIANTS"])};',
        '',
        '        /// <summary>按目录语义名创建组件；未知名返回 null（不抛异常、不反射）。</summary>',
        '        public static BrickComponent? Create(string kind)',
        '        {',
        '            if (kind == null) return null;',
        '            switch (kind)',
        '            {',
    ]
    for c in CAT:
        L.append(f'                case "{c["name"]}": return new global::{c["ns"]}.{c["name"]}();')
    L += [
        '                default: return null;',
        '            }',
        '        }',
        '',
        '        /// <summary>目录全量语义名，顺序与 CATALOG.json 一致。</summary>',
        '        public static string[] AllKinds()',
        '        {',
        '            return new string[]',
        '            {',
    ]
    for c in CAT:
        L.append(f'                "{c["name"]}",')
    L += [
        '            };',
        '        }',
        '',
        '        /// <summary>统计每个域的组件数，用于装配前的容量核对。</summary>',
        '        public static Dictionary<string, int> DomainCounts()',
        '        {',
        '            var d = new Dictionary<string, int>();',
    ]
    for d, items in BD.items():
        L.append(f'            d["{d}"] = {len(items)};')
    L += [
        '            return d;',
        '        }',
        '',
        '        /// <summary>把一批语义名装配到实体；返回成功挂载数，跳过未知名。</summary>',
        '        public static int AttachTo(BrickEntity entity, params string[] kinds)',
        '        {',
        '            if (entity == null || kinds == null) return 0;',
        '            int n = 0;',
        '            for (int i = 0; i < kinds.Length; i++)',
        '            {',
        '                var c = Create(kinds[i]);',
        '                if (c == null) continue;',
        '                entity.Add(c); n++;',
        '            }',
        '            return n;',
        '        }',
        '',
        '        /// <summary>目录登记预算合计（登记口径，非实测性能）。</summary>',
        '        public static BrickCost RegisteredBudget()',
        '        {',
        f'            return new BrickCost({sum(c["cost"]["ticks"] for c in CAT)}, '
        f'{sum(c["cost"]["managed"] for c in CAT)}, '
        f'{sum(c["cost"]["alloc"] for c in CAT)});',
        '        }',
        '',
        '        /// <summary>装配器可核对诊断：数量、域数、登记预算。</summary>',
        '        public static string Diagnostics()',
        '        {',
        '            var b = RegisteredBudget();',
        '            return "components=" + ComponentCount.ToString() +',
        '                   " domains=" + DomainCount.ToString() +',
        '                   " ticks=" + b.CpuTicks.ToString() +',
        '                   " managed=" + b.ManagedBytes.ToString() +',
        '                   " alloc=" + b.AllocBytes.ToString() +',
        '                   " registry=" + SubsystemRegistry.RegisteredCount.ToString() +',
        '                   " probes=" + SubsystemCapabilityProbe.Count.ToString();',
        '        }',
        '    }',
        '}',
        '',
    ]
    p.write_text('\n'.join(L) + '\n', encoding='utf-8')
    out.append(p)

    q = ROOT / 'YamaEngine.Tests' / 'BrickCatalogWiringTests.cs'
    total_ticks = sum(c['cost']['ticks'] for c in CAT)
    total_managed = sum(c['cost']['managed'] for c in CAT)
    total_alloc = sum(c['cost']['alloc'] for c in CAT)
    B = [
        '// 由 scripts/gen_brick_kit.py 生成；全目录装配链回归（纯 CPU、有界、无 GPU/网络/Sleep）。',
        'using System;',
        'using System.Collections.Generic;',
        'using YamaEngine.Bricks;',
        'using static YamaEngine.Tests.TestHelpers;',
        '',
        'namespace YamaEngine.Tests;',
        '',
        'public static class BrickCatalogWiringTests',
        '{',
        '',
    ]

    def case(name, body):
        B.append(f'    public static void {name}()')
        B.append('    {')
        for b in body:
            B.append('        ' + b)
        B.extend(['    }', ''])

    case('TestWiringCatalogShape', [
        f'AssertEqual({len(CAT)}, BrickCatalogWiring.ComponentCount, "目录组件数");',
        f'AssertEqual({len(BD)}, BrickCatalogWiring.DomainCount, "域数");',
        f'AssertEqual({len(g["VARIANTS"])}, BrickCatalogWiring.VariantCount, "变体数");',
        'var kinds = BrickCatalogWiring.AllKinds();',
        f'AssertEqual({len(CAT)}, kinds.Length, "语义名数组长度");',
        'var seen = new HashSet<string>(StringComparer.Ordinal);',
        'for (int i = 0; i < kinds.Length; i++) AssertTrue(seen.Add(kinds[i]), "语义名不应重复");',
        'AssertTrue(BrickCatalogWiring.Create("__unknown__") == null, "未知名应返回 null");',
        'AssertTrue(BrickCatalogWiring.Create(null!) == null, "null 应返回 null");',
    ])
    case('TestWiringEveryComponentExecutable', [
        'var kinds = BrickCatalogWiring.AllKinds();',
        'var ledger = new BrickBudgetLedger();',
        'string reason;',
        'for (int i = 0; i < kinds.Length; i++)',
        '{',
        '    var c = BrickCatalogWiring.Create(kinds[i]);',
        '    AssertTrue(c != null, "应可创建: " + kinds[i]);',
        '    AssertEqual(kinds[i], c!.ComponentKind, "类型名应与目录一致: " + kinds[i]);',
        '    AssertTrue(c.Validate(out reason), "默认字段应通过校验: " + kinds[i] + " / " + reason);',
        '    var w = new BrickWriter();',
        '    c.SerializeTo(w);',
        '    AssertTrue(w.FieldCount >= 7, "序列化字段数应覆盖目录字段: " + kinds[i]);',
        '    var r = new BrickReader(w.ToString());',
        '    var d = BrickCatalogWiring.Create(kinds[i])!;',
        '    d.DeserializeFrom(r);',
        '    AssertTrue(d.Validate(out reason), "往返后应通过校验: " + kinds[i] + " / " + reason);',
        '    ledger.Record(c.EstimateCost());',
        '}',
        f'AssertEqual({len(CAT)}, ledger.Entries, "预算账本应登记全部组件");',
        f'AssertEqual({total_ticks}, ledger.TotalTicks, "登记 ticks 合计应与目录一致");',
        f'AssertEqual({total_managed}, ledger.TotalManagedBytes, "登记托管字节合计应一致");',
        f'AssertEqual({total_alloc}, ledger.TotalAllocBytes, "登记分配字节合计应一致");',
    ])
    case('TestWiringRegisteredBudgetAndDiagnostics', [
        'var b = BrickCatalogWiring.RegisteredBudget();',
        f'AssertEqual({total_ticks}, b.CpuTicks, "登记 ticks");',
        f'AssertEqual({total_managed}, b.ManagedBytes, "登记托管字节");',
        f'AssertEqual({total_alloc}, b.AllocBytes, "登记分配字节");',
        'var text = BrickCatalogWiring.Diagnostics();',
        f'AssertTrue(text.Contains("components={len(CAT)}"), "诊断应含组件数");',
        'var d = BrickCatalogWiring.DomainCounts();',
        f'AssertEqual({len(BD)}, d.Count, "域计数表大小");',
    ])
    for d, items in BD.items():
        c = items[0]
        case('TestWiringAttach_' + d, [
            'var scene = new BrickScene();',
            'var e = scene.Create("' + d + '");',
            f'AssertEqual(1, BrickCatalogWiring.AttachTo(e, "{c["name"]}"), "应挂载 1 个组件");',
            f'AssertEqual({c["cost"]["ticks"]}, e.TotalCost().CpuTicks, "实体预算应等于登记值");',
            f'AssertEqual(1, scene.CountOf(typeof(global::{c["ns"]}.{c["name"]})), "场景查询应命中");',
            'AssertTrue(BrickDiagnostics.Describe(scene).Contains("entities=1"), "诊断可解析");',
        ])
    case('TestWiringAttachBatchAndUnknown', [
        'var scene = new BrickScene();',
        'var e = scene.Create("batch");',
        'AssertEqual(0, BrickCatalogWiring.AttachTo(e, "__bad__"), "未知名不应挂载");',
        'AssertEqual(0, e.ComponentCount, "实体应为空");',
        'AssertEqual(0, BrickCatalogWiring.AttachTo(null!, "x"), "空实体应安全返回");',
        'AssertEqual(0, BrickCatalogWiring.AttachTo(e, (string[])null!), "空数组应安全返回");',
    ])
    B.append('}')
    q.write_text('\n'.join(B) + '\n', encoding='utf-8')
    out.append(q)
    return out
