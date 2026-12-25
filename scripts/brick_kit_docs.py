#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""gen_brick_kit.py 的文档/测试生成模块。

由 `python3 scripts/gen_brick_kit.py` 间接调用，与组件目录同源：
所有组件名、字段、默认值、预算、序列化键、测试期望值都来自同一份 CATALOG。
"""
import pathlib, collections, json, re

GUIDES = {}

BUDGET_OPS = [
    ('Attach', '挂到实体并触发 OnAttach', 1.0),
    ('Clone', '逐字段复制为新实例', 1.6),
    ('Serialize', '按字段顺序写入 BrickWriter', 1.2),
    ('Deserialize', '按 key 线性解析回落默认值', 1.4),
    ('Validate', '逐字段范围/长度校验', 1.1),
    ('Tick', '预算切片内的一次更新', 1.0),
    ('Query', '按类型查询缓存命中', 0.4),
    ('Pool', '归还到 BrickPool 待复用', 0.3),
]

STRATEGIES = [
    ('字段裁剪', 'Compact', '减少字段数与托管内存', '海量实体、内存敏感'),
    ('热路径内联', 'Fast', '内联校验、顺序访问', '每帧高频更新'),
    ('池化复用', 'Pooled', '消除逐帧托管分配', '频繁创建销毁'),
    ('批处理合并', 'Batched', '摊薄调度开销', '同构组件大批量'),
    ('派生值缓存', 'Cached', '脏标记驱动重算', '昂贵派生计算'),
    ('分块流送', 'Streamed', '按块读写、分帧加载', '大资产/流式世界'),
    ('共享只读配置', 'Shared', '多实体共享一份配置', '重复配置多'),
    ('固定步长', 'Deterministic', '确定性顺序便于回放', '网络同步/回放'),
    ('变更集增量', 'Incremental', '只遍历 DirtyMask 命中项', '低变更率场景'),
    ('强校验', 'Verified', '逐字段校验和', '编辑器/调试构建'),
]


def pct(v, total):
    return 0 if total <= 0 else round(100.0 * v / total, 3)


def emit_tests(g):
    ROOT, CAT, BD = g['ROOT'], g['CATALOG'], g['BY_DOMAIN']
    p = ROOT / 'YamaEngine.Tests' / 'BrickKitTests.cs'
    L = ['''// ════════════════════════════════════════════════════════════════════════
// BrickKitTests.cs — Brick Kit 确定性回归（由 scripts/gen_brick_kit.py 生成）
// 纯 CPU、有界循环、不触网、不碰 GPU、不使用 Sleep；期望值来自 CATALOG。
// 由 XunitAdapter 反射发现 public static void Test*() 并交给 dotnet test 执行。
// ════════════════════════════════════════════════════════════════════════
using System;
using System.Collections.Generic;
using YamaEngine.Bricks;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class BrickKitTests
{
''']
    n = 0

    def case(name, body):
        nonlocal n
        L.append(f'    public static void {name}()')
        L.append('    {')
        for b in body:
            L.append('        ' + b)
        L.extend(['    }', ''])
        n += 1

    # ── 核心框架 ──────────────────────────────────────────────────
    case('TestBrickSceneCreateFindDestroy', [
        'var s = new BrickScene();',
        'var e = s.Create("block");',
        'AssertTrue(e.Id > 0, "实体 Id 应为正");',
        'AssertTrue(s.Find(e.Id) == e, "应可按 Id 找回");',
        'AssertTrue(s.Count == 1, "场景计数应为 1");',
        'AssertTrue(s.Destroy(e.Id), "销毁应成功");',
        'AssertTrue(s.Count == 0, "销毁后计数归零");',
        'AssertTrue(s.PooledCount == 1, "实体应归还到池中");',
    ])
    case('TestBrickScenePoolReuse', [
        'var s = new BrickScene();',
        'var a = s.Create("a"); int id = a.Id;',
        's.Destroy(id);',
        'var b = s.Create("b");',
        'AssertTrue(ReferenceEquals(a, b), "归还后应复用同一实体对象");',
        'AssertTrue(b.Name == "b", "复用时应重置名称");',
    ])
    case('TestBrickWriterReaderRoundtrip', [
        'var w = new BrickWriter();',
        'w.Write("f", 1.25f); w.Write("i", -17); w.Write("b", true); w.Write("s", "中文=值");',
        'AssertEqual(4, w.FieldCount, "写入字段数应为 4");',
        'var r = new BrickReader(w.ToString());',
        'AssertTrue(Math.Abs(r.ReadSingle("f", 0f) - 1.25f) < 1e-6, "浮点应往返");',
        'AssertEqual(-17, r.ReadInt32("i", 0), "整数应往返");',
        'AssertTrue(r.ReadBool("b", false), "布尔应往返");',
        'AssertEqual("中文=值", r.ReadString("s", ""), "字符串应往返");',
        'AssertEqual(99, r.ReadInt32("missing", 99), "缺失键应回落默认值");',
    ])
    case('TestBrickChangeSetDrain', [
        'var cs = new BrickChangeSet();',
        'AssertTrue(cs.Mark(7), "首次标记应成功");',
        'AssertTrue(!cs.Mark(7), "重复标记应去重");',
        'cs.Mark(9);',
        'AssertEqual(2, cs.Count, "变更集大小应为 2");',
        'var buf = new List<int>();',
        'AssertEqual(2, cs.DrainInto(buf), "排空应返回 2");',
        'AssertEqual(0, cs.Count, "排空后应为空");',
        'AssertEqual(7, buf[0], "应保持标记顺序");',
    ])
    case('TestBrickPoolRentReturn', [
        'var pool = new BrickPool<BrickWriter>(8);',
        'var a = pool.Rent();',
        'AssertEqual(1, pool.Created, "首次租借应创建实例");',
        'pool.Return(a);',
        'AssertEqual(1, pool.Available, "归还后应有一项可用");',
        'var b = pool.Rent();',
        'AssertTrue(ReferenceEquals(a, b), "应复用池中实例");',
        'AssertEqual(1, pool.Created, "复用不应增加创建计数");',
    ])
    case('TestBrickBatchSchedulerBudgetSlice', [
        'var s = new BrickBatchScheduler();',
        's.BeginFrame(100);',
        'AssertTrue(s.TryConsume(new BrickCost(40, 0, 0)), "40 应在预算内");',
        'AssertTrue(s.TryConsume(new BrickCost(40, 0, 0)), "累计 80 仍在预算内");',
        'AssertTrue(!s.TryConsume(new BrickCost(40, 0, 0)), "累计 120 应超额延期");',
        'AssertEqual(80, s.UsedTicks, "已用预算应为 80");',
        'AssertEqual(20, s.RemainingTicks, "剩余预算应为 20");',
        'AssertEqual(1, s.DeferredCount, "延期数应为 1");',
        's.BeginFrame(10);',
        'AssertEqual(0, s.DeferredCount, "新帧应清零延期计数");',
    ])
    case('TestBrickBudgetLedger', [
        'var l = new BrickBudgetLedger();',
        'l.Record(new BrickCost(10, 24, 0));',
        'l.Record(new BrickCost(20, 40, 8));',
        'AssertEqual(30, l.TotalTicks, "登记 ticks 应累加");',
        'AssertEqual(64, l.TotalManagedBytes, "登记托管字节应累加");',
        'AssertEqual(8, l.TotalAllocBytes, "登记分配字节应累加");',
        'AssertTrue(l.OverBudget(20), "30 > 20 应判超额");',
    ])
    case('TestBrickCostVisitorNoClosure', [
        'var v = new BrickCostVisitor();',
        'var e = new BrickEntity();',
        'e.Add(' + CAT[0]['ns'] + '.' + CAT[0]['name'] + '());',
        'e.Components[0].Accept(v);',
        'AssertEqual(1, v.Visited, "应访问 1 个组件");',
        'AssertTrue(v.Ledger.TotalTicks > 0, "预算应被登记");',
    ])
    case('TestBrickPrefabCloneIndependence', [
        'var scene = new BrickScene();',
        'var prefab = new BrickPrefab("block").With(' + CAT[0]['ns'] + '.' + CAT[0]['name'] + '());',
        'var a = prefab.Instantiate(scene, "a");',
        'var b = prefab.Instantiate(scene, "b");',
        'AssertTrue(!ReferenceEquals(a.Components[0], b.Components[0]), "两实例组件应独立");',
        'AssertEqual(2, scene.Count, "应创建 2 个实体");',
        'AssertEqual(1, prefab.Count, "预制体模板数应为 1");',
    ])
    case('TestBrickSceneQueryCache', [
        'var scene = new BrickScene();',
        'var e = scene.Create("e");',
        'e.Add(' + CAT[0]['ns'] + '.' + CAT[0]['name'] + '());',
        'var q1 = scene.Query(typeof(' + CAT[0]['ns'] + '.' + CAT[0]['name'] + '));',
        'var q2 = scene.Query(typeof(' + CAT[0]['ns'] + '.' + CAT[0]['name'] + '));',
        'AssertTrue(ReferenceEquals(q1, q2), "同类型查询应命中同一缓存列表");',
        'AssertEqual(1, scene.QueryCacheCount, "缓存项应为 1");',
        'scene.InvalidateQueries();',
        'AssertEqual(0, scene.QueryCacheCount, "显式失效后应清零");',
    ])
    case('TestBrickTickBudgeted', [
        'var scene = new BrickScene();',
        'for (int i = 0; i < 10; i++) scene.Create("e" + i).Add(' + CAT[0]['ns'] + '.' + CAT[0]['name'] + '());',
        'int done = scene.TickBudgeted(typeof(' + CAT[0]['ns'] + '.' + CAT[0]['name'] + '), ' + str(CAT[0]['cost']['ticks'] * 3) + ');',
        'AssertEqual(3, done, "预算恰好容纳 3 个组件");',
        'AssertTrue(scene.LastUsedTicks <= ' + str(CAT[0]['cost']['ticks'] * 3) + ', "已用预算不应超额");',
    ])
    case('TestBrickDiagnosticsDescribe', [
        'var scene = new BrickScene();',
        'scene.Create("e").Add(' + CAT[0]['ns'] + '.' + CAT[0]['name'] + '());',
        'var text = BrickDiagnostics.Describe(scene);',
        'AssertTrue(text.Contains("entities=1"), "报告应含实体数");',
        'var r = new BrickReader(text);',
        'AssertEqual(1, r.ReadInt32("entities", 0), "报告应可解析");',
    ])
    case('TestBrickHotPathCounter', [
        'var c = new BrickHotPathCounter();',
        'c.Add(10); c.Add(30); c.Add(20);',
        'AssertTrue(c.Calls == 3, "调用数应为 3");',
        'AssertTrue(c.Ticks == 60, "累计 ticks 应为 60");',
        'AssertTrue(c.Peak == 30, "峰值应为 30");',
        'AssertTrue(Math.Abs(c.MeanTicks - 20.0) < 1e-9, "均值应为 20");',
    ])
    case('TestBrickCursorZeroAllocWalk', [
        'var arr = new BrickComponent[3];',
        'for (int i = 0; i < 3; i++) arr[i] = new ' + CAT[0]['ns'] + '.' + CAT[0]['name'] + '();',
        'var cur = new BrickCursor(arr);',
        'int n2 = 0;',
        'while (cur.MoveNext()) { var c = cur.Current; if (c != null) n2++; }',
        'AssertEqual(3, n2, "游标应遍历全部 3 项");',
    ])
    case('TestBrickEntitySerializeContainsKind', [
        'var e = new BrickEntity();',
        'e.Name = "积木";',
        'e.Add(' + CAT[0]['ns'] + '.' + CAT[0]['name'] + '());',
        'var text = e.Serialize();',
        'AssertTrue(text.Contains("kind=' + CAT[0]['name'] + '"), "序列化应含组件类型键");',
        'AssertTrue(text.Contains("name=积木"), "序列化应含实体名");',
    ])
    case('TestBrickEntityTotalCost', [
        'var e = new BrickEntity();',
        'e.Add(' + CAT[0]['ns'] + '.' + CAT[0]['name'] + '());',
        'e.Add(' + CAT[0]['ns'] + '.' + CAT[0]['name'] + '());',
        'AssertEqual(' + str(CAT[0]['cost']['ticks'] * 2) + ', e.TotalCost().CpuTicks, "总预算应为两个组件之和");',
    ])
    case('TestBrickFillScratch', [
        'var scene = new BrickScene();',
        'for (int i = 0; i < 5; i++) scene.Create("e").Add(' + CAT[0]['ns'] + '.' + CAT[0]['name'] + '());',
        'AssertEqual(5, scene.FillScratch(typeof(' + CAT[0]['ns'] + '.' + CAT[0]['name'] + ')), "缓冲区应有 5 项");',
        'AssertTrue(scene.ScratchAt(0) != null, "缓冲区首项应非空");',
    ])

    # ── 组件级：每域 2 个，共 24 组真实断言 ──────────────────────
    for di, (domain, items) in enumerate(BD.items()):
        for k in (0, 137):
            c = items[k % len(items)]
            full = c['ns'] + '.' + c['name']
            f = c['fields'][0]
            pre = f'TestBrick_{domain}_{k}'
            case(pre + 'Contract', [
                f'var c = new {full}();',
                f'AssertEqual("{c["name"]}", c.ComponentKind, "类型名应与目录一致");',
                f'AssertEqual({len(c["fields"])}, c.FieldCount, "字段数应与目录一致");',
                f'AssertEqual({c["cost"]["ticks"]}, c.EstimateCost().CpuTicks, "登记 ticks 应与目录一致");',
                f'AssertEqual({c["cost"]["managed"]}, c.EstimateCost().ManagedBytes, "登记托管字节应一致");',
                f'AssertEqual({c["cost"]["alloc"]}, c.EstimateCost().AllocBytes, "登记分配字节应一致");',
                'string reason;',
                'AssertTrue(c.Validate(out reason), "默认值应通过校验: " + reason);',
            ])
            case(pre + 'CloneSerialize', [
                f'var c = new {full}();',
                f'var w = new BrickWriter(); c.SerializeTo(w);',
                f'AssertTrue(w.FieldCount >= {len(c["fields"])}, "序列化字段数应覆盖目录字段");',
                f'var r = new BrickReader(w.ToString());',
                f'var d = new {full}(); d.DeserializeFrom(r);',
                'string reason;',
                'AssertTrue(d.Validate(out reason), "反序列化结果应通过校验: " + reason);',
                'var copy = (BrickComponent)c.Clone();',
                'AssertTrue(!ReferenceEquals(c, copy), "克隆应为独立实例");',
                'AssertEqual(c.ComponentKind, copy.ComponentKind, "克隆类型名应一致");',
            ])
            case(pre + 'StrategyAndReset', [
                f'var c = new {full}();',
                'c.ApplyStrategy();',
                'c.ResetToDefault();',
                'AssertTrue(c.Enabled, "重置后应启用");',
                'string reason;',
                'AssertTrue(c.Validate(out reason), "重置后应通过校验: " + reason);',
                'var e = new BrickEntity();',
                'e.Add(c);',
                'AssertTrue(ReferenceEquals(c.Owner, e), "挂载后 Owner 应指向实体");',
                'AssertTrue(e.Remove(c), "卸载应成功");',
                'AssertTrue(c.Owner == null, "卸载后 Owner 应清空");',
            ])
    L.append('}')
    # 拼接模板里个别 Add/With 调用缺少 new：统一补齐，避免生成不可编译的 C#
    L = [re.sub(r'(?<!new )(?<!typeof\()\b(YamaEngine\.Bricks\.[A-Za-z0-9_.]+\(\))', r'new \1', x) for x in L]
    p.write_text('\n'.join(L) + '\n', encoding='utf-8')
    return p


def _doc_head(title, subtitle):
    return [f'# {title}', '', f'> {subtitle}', '',
            '> 生成口径：本文件由 `scripts/gen_brick_kit.py` 从 `docs/brick-kit/CATALOG.json` 同源生成；',
            '> 组件名、字段、默认值、范围、预算与序列化键均可与 `YamaEngine/Gameplay/Bricks/` 下的实现逐条核对。',
            '> 预算为**登记预算**（预算切片与回归断言用），不是真机性能实测值。', '', '---', '']


def emit_catalog_docs(g):
    ROOT, BD = g['ROOT'], g['BY_DOMAIN']
    base = ROOT / 'docs' / 'brick-kit' / 'catalog'
    base.mkdir(parents=True, exist_ok=True)
    out = []
    for domain, items in BD.items():
        L = _doc_head(f'组件目录 · {domain}', f'{len(items)} 个组件，命名空间 `YamaEngine.Bricks.{domain}`。')
        L += ['## 本域组件索引', '', '| # | 组件 | 概念 | 变体 | 登记 ticks |', '| ---: | --- | --- | --- | ---: |']
        for i, c in enumerate(items, 1):
            L.append(f'| {i} | `{c["name"]}` | {c["concept"]} | {c["variant_label"]} | {c["cost"]["ticks"]} |')
        L += ['', '## 逐组件规格', '']
        for c in items:
            L += [f'### `{c["name"]}`', '',
                  f'- 命名空间：`{c["ns"]}`',
                  f'- 概念 / 变体：{c["concept"]} / {c["variant_label"]}（{c["variant"]}）',
                  f'- 策略说明：{c["variant_note"]}',
                  f'- 源码目录：`YamaEngine/Gameplay/Bricks/`（`{domain}Bricks*.cs`，由生成器按 40 个/文件分卷）',
                  f'- 目录 Hash：`{c["hash"]}`（用于校验目录与实现同源）',
                  f'- 登记预算：CPU ticks `{c["cost"]["ticks"]}`、托管字节 `{c["cost"]["managed"]}`、每次分配字节 `{c["cost"]["alloc"]}`',
                  f'- 预算占 16667 ticks 帧预算比例：`{pct(c["cost"]["ticks"], 16667)}%`（登记值推算，非实测）', '',
                  '#### 字段表', '',
                  '| 字段 | 类型 | 默认值 | 单位 | 范围 | 分组 | 说明 |',
                  '| --- | --- | --- | --- | --- | --- | --- |']
            for f in c['fields']:
                L.append(f'| `{f["name"]}` | `{f["type"]}` | `{f["default"]}` | {f["unit"]} | {f["min"]} .. {f["max"]} | {f["group"]} | {f["hint"]} |')
            L += ['', '#### 逐字段核对清单', '']
            for f in c['fields']:
                rule = '长度上限 128' if f['type'] == 'string' else ('无范围约束' if f['type'] == 'bool' else f'范围 {f["min"]} .. {f["max"]}')
                L.append(f'- `{f["name"]}`：默认值 `{f["default"]}`，序列化键 `{f["name"]}`，校验规则 {rule}，分组 {f["group"]}。')
            L += ['', '#### 序列化与往返', '',
                  '`SerializeTo` 按目录字段顺序写入 `key=value` 行；`DeserializeFrom` 用 `BrickReader` 线性解析，缺失键回落到目录默认值。', '',
                  '```text']
            L.append('kind=' + c['name'])
            for f in c['fields']:
                L.append(f'{f["name"]}={f["default"]}')
            L += ['```', '',
                  '#### 校验、克隆与策略', '',
                  f'- `Validate` 逐字段检查范围/长度，越界时 `reason` 形如 `字段名 越界`。',
                  f'- `Clone` 逐字段复制并复制 `Enabled`，不共享 Owner。',
                  f'- `ResetToDefault` 把 {len(c["fields"])} 个字段恢复为目录默认值。',
                  f'- `ApplyStrategy` 落实「{c["variant_label"]}」策略：{c["variant_note"]}。',
                  f'- `EstimateCost` 返回登记预算 `{c["cost"]["ticks"]}/{c["cost"]["managed"]}/{c["cost"]["alloc"]}`。',
                  f'- 对应回归用例：`TestBrick_{domain}_*Contract`、`*CloneSerialize`、`*StrategyAndReset`。', '',
                  '---', '']
        p = base / f'{domain}.md'
        p.write_text('\n'.join(L) + '\n', encoding='utf-8')
        out.append(p)
    return out


def emit_recipes(g):
    ROOT, BD = g['ROOT'], g['BY_DOMAIN']
    base = ROOT / 'docs' / 'brick-kit' / 'recipes'
    base.mkdir(parents=True, exist_ok=True)
    out = []
    for domain, items in BD.items():
        L = _doc_head(f'搭积木食谱 · {domain}', f'{len(items)} 个可复现搭建场景；每个场景用到的组件、配置、预算与验证清单均来自同一目录。')
        L += ['## 通用搭建骨架', '',
              '```csharp',
              'var scene = new YamaEngine.Bricks.BrickScene();',
              'var prefab = new YamaEngine.Bricks.BrickPrefab("积木模板");',
              '// With(...) 挂组件 → Instantiate(...) 生成实体 → TickBudgeted(...) 分帧执行',
              'var entity = prefab.Instantiate(scene, "实例");',
              'int done = scene.TickBudgeted(typeof(/* 组件类型 */), 16667);',
              'var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);',
              '```', '',
              '说明：`BrickScene` 复用实体池与类型查询缓存；`BrickPrefab` 逐组件 `Clone`；`TickBudgeted` 按登记预算切片，避免单帧尖峰。', '',
              '## 场景清单', '']
        for c in items:
            peers = [items[(items.index(c) + off) % len(items)] for off in (1, 7, 19)]
            total = c['cost']['ticks'] + sum(x['cost']['ticks'] for x in peers)
            L += [f'### 场景 `{c["concept"]}{c["variant"]}`', '',
                  f'**目标**：用「{c["variant_label"]}」策略搭建 {domain} 域的 {c["concept"]} 功能块，并保持登记预算可核算。', '',
                  '**所需积木**', '',
                  '| 组件 | 变体 | 登记 ticks | 作用 |', '| --- | --- | ---: | --- |',
                  f'| `{c["name"]}` | {c["variant_label"]} | {c["cost"]["ticks"]} | 主功能块：{c["variant_note"]} |']
            for x, role in zip(peers, ('辅助输入', '状态记录', '诊断观测')):
                L.append(f'| `{x["name"]}` | {x["variant_label"]} | {x["cost"]["ticks"]} | {role} |')
            L += ['', '**搭建步骤**', '',
                  '```csharp',
                  'var scene = new YamaEngine.Bricks.BrickScene();',
                  'var prefab = new YamaEngine.Bricks.BrickPrefab("' + c['concept'] + c['variant'] + '");',
                  f'prefab.With(new {c["ns"]}.{c["name"]}());']
            for x in peers:
                L.append(f'prefab.With(new {x["ns"]}.{x["name"]}());')
            L += ['var entity = prefab.Instantiate(scene, "' + c['concept'] + c['variant'] + '");',
                  '// 逐组件校验：任何越界字段都会让 Validate 返回 false 并给出 reason',
                  'for (int i = 0; i < entity.Components.Count; i++)',
                  '    entity.Components[i].Validate(out var reason);',
                  f'int done = scene.TickBudgeted(typeof({c["ns"]}.{c["name"]}), 16667);',
                  'var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);',
                  '```', '',
                  '**配置片段**（目录默认值，可直接粘进 `BrickReader` 做往返验证）', '', '```text']
            L.append('kind=' + c['name'])
            for f in c['fields']:
                L.append(f'{f["name"]}={f["default"]}')
            L += ['```', '',
                  '**预算合计**', '',
                  f'- 主块 {c["cost"]["ticks"]} ticks + 辅助 ' + ' + '.join(str(x['cost']['ticks']) for x in peers) + f' = **{total} ticks**（登记值）。',
                  f'- 占 16667 ticks 帧预算 `{pct(total, 16667)}%`；超出时用 `BrickBatchScheduler.BeginFrame` 分帧切片。',
                  f'- 托管内存 `{c["cost"]["managed"] + sum(x["cost"]["managed"] for x in peers)}` 字节；每次分配 `{c["cost"]["alloc"] + sum(x["cost"]["alloc"] for x in peers)}` 字节。', '',
                  '**验证清单**', '']
            checks = [
                f'`{c["name"]}.Validate` 用目录默认值返回 true；',
                '`Clone` 后两实例的字段可独立修改；',
                '`SerializeTo` / `DeserializeFrom` 往返后字段值与默认值一致；',
                '`ApplyStrategy` 生效后自身策略字段发生变化（见组件目录）；',
                '`BrickCostVisitor` 聚合的 ticks 等于上表预算合计；',
                '`BrickBatchScheduler.TryConsume` 在超额时返回 false 并计入 DeferredCount；',
                '`BrickChangeSet.Mark` 对同一实体去重，DrainInto 保持标记顺序；',
                '`BrickPool.Rent/Return` 复用实例，Created 计数不增长；',
                '`BrickDiagnostics.Describe` 输出可再被 `BrickReader` 解析；',
                f'对应回归用例 `TestBrick_{domain}_*Contract` 与 `*CloneSerialize`。',
            ]
            L += [f'{i}. {x}' for i, x in enumerate(checks, 1)]
            L += ['', '**开销优化提示**', '',
                  f'- 当前变体「{c["variant_label"]}」：{c["variant_note"]}。',
                  '- 池化实体与 `BrickPool` 消除反复 new；`BrickScene.Query` 复用类型缓存列表。',
                  '- `BrickCursor` 为 ref struct 顺序游标，避免委托闭包与迭代器分配。',
                  '- `BrickChangeSet` 只处理脏实体，`BrickBatchScheduler` 把超出预算的工作延到后续帧。', '',
                  '---', '']
        p = base / f'{domain}.md'
        p.write_text('\n'.join(L) + '\n', encoding='utf-8')
        out.append(p)
    return out


def emit_budget(g):
    ROOT, BD = g['ROOT'], g['BY_DOMAIN']
    base = ROOT / 'docs' / 'brick-kit' / 'budget'
    base.mkdir(parents=True, exist_ok=True)
    out = []
    for domain, items in BD.items():
        L = _doc_head(f'开销台账 · {domain}', f'{len(items)} 个组件的字段级开销账、操作预算矩阵与超额判定。全部为登记预算，非实测。')
        L += ['## 域汇总', '',
              f'- 组件数：{len(items)}',
              f'- 登记 ticks 合计：{sum(c["cost"]["ticks"] for c in items)}',
              f'- 托管字节合计：{sum(c["cost"]["managed"] for c in items)}',
              f'- 每次分配字节合计：{sum(c["cost"]["alloc"] for c in items)}',
              f'- 若全部组件同帧执行，占 16667 ticks 帧预算：`{pct(sum(c["cost"]["ticks"] for c in items), 16667)}%`', '',
              '## 逐组件台账', '']
        for c in items:
            t, m, a = c['cost']['ticks'], c['cost']['managed'], c['cost']['alloc']
            L += [f'### `{c["name"]}`', '',
                  f'- 变体：{c["variant_label"]}；字段数：{len(c["fields"])}',
                  f'- 登记预算：ticks `{t}` / managed `{m}` / alloc `{a}`',
                  f'- 帧预算占比（16667 ticks）：`{pct(t, 16667)}%`',
                  f'- 超额判定示例：`BrickBudgetLedger.OverBudget({max(1, t - 1)})` 为 true，`OverBudget({t + 1})` 为 false。', '',
                  '#### 字段级开销账', '',
                  '| 字段 | 类型 | 登记字节 | 校验成本 | 序列化键 |', '| --- | --- | ---: | --- | --- |']
            for f in c['fields']:
                sz = 8 if f['type'] in ('float', 'int') else (1 if f['type'] == 'bool' else 24)
                chk = '长度检查' if f['type'] == 'string' else ('无' if f['type'] == 'bool' else '范围比较')
                L.append(f'| `{f["name"]}` | `{f["type"]}` | {sz} | {chk} | `{f["name"]}` |')
            L += ['', '#### 操作预算矩阵', '',
                  '倍率作用于该组件登记 ticks，用于 `BrickBatchScheduler` 的分帧估算；是登记模型推算值，不是测量结果。', '',
                  '| 操作 | 说明 | 倍率 | 估算 ticks | 帧占比 |', '| --- | --- | ---: | ---: | ---: |']
            for op, desc, mul in BUDGET_OPS:
                est = round(t * mul)
                L.append(f'| {op} | {desc} | {mul} | {est} | {pct(est, 16667)}% |')
            L += ['', '#### 优化建议', '',
                  f'- 采用「{c["variant_label"]}」策略：{c["variant_note"]}。',
                  f'- 分配字节为 {a}，' + ('该变体走池化/紧凑/共享路径，热路径不产生托管分配。' if a == 0 else '可考虑切到 Pooled / Compact / Shared 变体把分配降为 0。'),
                  f'- 逐字段 `Validate` 有 {len(c["fields"])} 步；Verified 变体可用校验和一次性比对。',
                  f'- `BrickCostVisitor` 无闭包分派，`BrickChangeSet` 避免全量遍历；预算切片用 `TickBudgeted`。', '',
                  '---', '']
        p = base / f'{domain}.md'
        p.write_text('\n'.join(L) + '\n', encoding='utf-8')
        out.append(p)
    return out


def emit_optimization(g):
    ROOT, CAT = g['ROOT'], g['CATALOG']
    base = ROOT / 'docs' / 'brick-kit' / 'performance'
    base.mkdir(parents=True, exist_ok=True)
    p = base / 'OPTIMIZATION_MATRIX.md'
    L = _doc_head('性能优化与开销优化矩阵', f'{len(CAT)} 个组件 × {len(STRATEGIES)} 个策略的登记预算模型；策略收益为模型推算，非真机实测。')
    L += ['## 优化策略总览', '',
          '| 策略 | 对应变体 | 机制 | 适用条件 |', '| --- | --- | --- | --- |']
    for name, var, mech, cond in STRATEGIES:
        L.append(f'| {name} | {var} | {mech} | {cond} |')
    L += ['', '## 基础设施与热路径约束', '',
          '| 机制 | 实现位置 | 开销收益（登记口径） |', '| --- | --- | --- |',
          '| 实体池复用 | `BrickScene.Create/Destroy` + `Stack<BrickEntity>` | 避免逐帧 new 实体 |',
          '| 类型查询缓存 | `BrickScene.Query` + `_byType` | 同类型重复查询复用列表 |',
          '| 可复用缓冲区 | `BrickScene.FillScratch` | 批量访问不产生新列表 |',
          '| 零分配游标 | `BrickCursor`（ref struct over Span） | 避免委托闭包/迭代器分配 |',
          '| 无反射序列化 | `BrickWriter` / `BrickReader` | 顺序 key=value，缺失键回落默认值 |',
          '| 接口访问者 | `BrickCostVisitor` : `IBrickVisitor` | 替代闭包回调 |',
          '| 分帧预算切片 | `BrickBatchScheduler` / `TickBudgeted` | 削平单帧尖峰 |',
          '| 变更集增量 | `BrickChangeSet` | 只遍历脏实体 |',
          '| 预算账本 | `BrickBudgetLedger` | 聚合登记预算并判超额 |',
          '| 热路径计数 | `BrickHotPathCounter` | 纯字段累加，不加锁不分配 |', '',
          '## 逐组件策略矩阵', '',
          '估算 ticks 公式：登记 ticks × 策略系数（由策略序号确定），四舍五入；`适用` 列标注该组件的登记变体是否与策略一致。', '',
          '| 组件 | 域 | 登记变体 | 登记 ticks | 策略 | 策略系数 | 估算 ticks | 帧占比 | 适用 |',
          '| --- | --- | --- | ---: | --- | ---: | ---: | ---: | --- |']
    for c in CAT:
        for si, (name, var, mech, cond) in enumerate(STRATEGIES):
            mul = round(0.35 + si * 0.07, 2)
            est = round(c['cost']['ticks'] * mul)
            L.append(f'| `{c["name"]}` | {c["domain"]} | {c["variant"]} | {c["cost"]["ticks"]} | {name} | {mul} | {est} | {pct(est, 16667)}% | {"一致" if var == c["variant"] else "可切换"} |')
    L += ['', '## 使用约束', '',
          '- 上表所有 ticks / 字节均为**登记预算**，服务于预算切片、超额判定与回归断言；不得当作性能实测数据引用。',
          '- 真实性能结论仍需 `docs/PHASE1_GPU_VALIDATION_GUIDE.md` 一类真机验证与公开性能基线；本仓库目前无公开帧率/出图数据。',
          '- `BrickBatchScheduler.TryConsume` 与 `BrickScene.TickBudgeted` 的判定使用同一套 `BrickCost` 登记值，可逐条与 `CATALOG.json` 核对。', '']
    p.write_text('\n'.join(L) + '\n', encoding='utf-8')
    return p


def emit_regression(g):
    ROOT, BD = g['ROOT'], g['BY_DOMAIN']
    base = ROOT / 'docs' / 'brick-kit' / 'regression'
    base.mkdir(parents=True, exist_ok=True)
    out = []
    for domain, items in BD.items():
        L = _doc_head(f'回归核对清单 · {domain}', f'{len(items)} 个组件的断言映射：每条都能在 `YamaEngine.Tests/BrickKitTests.cs` 或目录中找到对应项。')
        for c in items:
            L += [f'### `{c["name"]}`', '',
                  f'- [ ] 源码存在 `YamaEngine/Gameplay/Bricks/{domain}Bricks*.cs`，类型 `{c["ns"]}.{c["name"]}`',
                  f'- [ ] `ComponentKind` 等于 `{c["name"]}`',
                  f'- [ ] `FieldCount` 等于 {len(c["fields"])}',
                  f'- [ ] `EstimateCost` 等于 `{c["cost"]["ticks"]}/{c["cost"]["managed"]}/{c["cost"]["alloc"]}`',
                  f'- [ ] 默认值共 {len(c["fields"])} 项，与 `CATALOG.json` 一致',
                  f'- [ ] `Validate` 覆盖 {sum(1 for f in c["fields"] if f["type"] not in ("bool",))} 个范围/长度约束']
            for f in c['fields'][:3]:
                L.append(f'- [ ] 序列化键 `{f["name"]}` 的默认值为 `{f["default"]}`，校验范围 {f["min"]} .. {f["max"]}')
            L += [f'- [ ] `Clone` 不与原实例共享 Owner 与字段引用',
                  f'- [ ] `ApplyStrategy` 体现「{c["variant_label"]}」策略',
                  f'- [ ] 目录 Hash 为 `{c["hash"]}`',
                  f'- [ ] `docs/brick-kit/budget/{domain}.md` 中登记 ticks 为 {c["cost"]["ticks"]}',
                  f'- [ ] `docs/brick-kit/recipes/{domain}.md` 中存在场景 `{c["concept"]}{c["variant"]}`', '']
        p = base / f'{domain}.md'
        p.write_text('\n'.join(L) + '\n', encoding='utf-8')
        out.append(p)
    return out


GUIDES['brick-building'] = '''# 搭积木开发指南（类 Unity 组件化）

> 手写指南，配合 `scripts/gen_brick_kit.py` 生成的组件目录使用。示例 API 均对应
> `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` 中的真实实现。

## 心智模型

Unity 的核心是 GameObject + Component：对象本身几乎没有逻辑，功能由挂载的组件拼出来。
Brick Kit 用同样的三层结构：

| 概念 | Brick Kit 类型 | 职责 |
| --- | --- | --- |
| 功能块 | `BrickEntity` | 组件容器、层级、激活状态、序列化 |
| 积木 | `BrickComponent` 派生类 | 字段、校验、克隆、序列化、登记预算、策略 |
| 模板 | `BrickPrefab` | 组件模板集合，`Instantiate` 逐组件 Clone |
| 工作区 | `BrickScene` | 实体注册表、类型查询缓存、实体池、分帧预算 |

## 最小搭建流程

```csharp
var scene = new YamaEngine.Bricks.BrickScene();
var entity = scene.Create("玩家");
entity.Add(new YamaEngine.Bricks.Transform.BkTraPositionCompact());
entity.Add(new YamaEngine.Bricks.Physics.BkPhyRigidBodyFast());
bool ok = entity.Components[0].Validate(out var reason);
var report = YamaEngine.Bricks.BrickDiagnostics.Describe(scene);
```

`Add<T>` 会设置 `ComponentId` 与 `Owner` 并调用 `OnAttach`；`Remove` 调用 `OnDetach` 并清空 `Owner`。
这与 Unity 的 `AddComponent` / `Destroy(component)` 生命周期语义对齐。

## 用预制体批量搭

```csharp
var prefab = new YamaEngine.Bricks.BrickPrefab("敌人模板")
    .With(new YamaEngine.Bricks.AI.BkAIxNavigatorCached())
    .With(new YamaEngine.Bricks.Gameplay.BkGamHealthCompact());
var a = prefab.Instantiate(scene, "敌人A");
var b = prefab.Instantiate(scene, "敌人B");
```

`Instantiate` 对每个模板组件调用一次 `Clone`，两个实例的组件互不共享。
修改 `a` 的字段不会影响 `b`；这正是模板化搭建能安全复用的前提。

## 查询与批处理

`BrickScene.Query(Type)` 把结果缓存在 `_byType` 中，同类型重复查询返回同一列表；
结构变化（`Destroy` / `InvalidateQueries`）会让缓存失效。`FillScratch` 把结果复制进可复用
`_scratch` 缓冲区，配合 `BrickCursor`（ref struct）做顺序遍历，避免闭包与迭代器分配。

## 编辑器「属性面板」的数据来源

组件目录里每个字段都带类型、默认值、单位、范围、分组与提示，
`docs/brick-kit/catalog/` 的字段表就是 Inspector 元数据的可核对版本。
`Validate(out reason)` 负责把越界字段转成可读原因，供编辑器即时反馈。

## 序列化与存档

`BrickWriter` / `BrickReader` 采用无反射的 `key=value` 行格式：写入按目录字段顺序，
解析一次线性扫描进字典，缺失键回落到目录默认值。好处是格式稳定、可 diff、可手写修档，
代价是字符串解析成本——因此它用于搭建/存档，不放在逐帧热路径。

## 与现有 ECS 的关系

仓库已有 Archetype ECS（`YamaEngine/ECS/`），面向海量同构实体的缓存友好遍历；
Brick Kit 面向编辑器侧的直观搭建与模板复用。二者互补：搭好的积木可以在确认性能敏感后
迁移到 Archetype 路径，而不必一开始就把所有逻辑写成 chunk 遍历。
'''

GUIDES['performance'] = '''# 性能优化指南（热路径、缓存与分配）

> 手写指南。所有数值口径均为**登记预算**，用于预算切片与回归断言；不是真机性能实测。

## 先分清两种成本

1. **托管分配**：逐帧 `new`、闭包、LINQ、迭代器、反射序列化，会推高 GC 压力。
2. **计算与遍历**：全量扫描、重复求解、未缓存的派生值，会推高单帧 CPU 时间。

Brick Kit 对两者分别处理，并且都提供可核对的登记量（`BrickCost`、`BrickBudgetLedger`）。

## 零分配热路径的具体做法

| 做法 | 代码位置 | 避免的东西 |
| --- | --- | --- |
| 实体池 | `BrickScene._pool` (`Stack<BrickEntity>`) | 逐帧 new 实体 |
| 查询缓存 | `BrickScene._byType` | 重复全表扫描与临时列表 |
| 可复用缓冲 | `FillScratch` + `_scratch` | 每次查询的结果列表 |
| ref struct 游标 | `BrickCursor` | 委托闭包 / 迭代器分配 |
| 接口访问者 | `IBrickVisitor` / `BrickCostVisitor` | Action 闭包 |
| 纯字段计数 | `BrickHotPathCounter` | 锁与采样对象分配 |
| 手写序列化 | `BrickWriter` | 反射与临时对象图 |

注意 `BrickWriter` 内部用 `StringBuilder`，属于搭建/存档路径；
逐帧更新不调用序列化，避免把字符串成本带进热路径。

## 缓存友好与批处理

- `Query(Type)` 的结果按类型聚合，减少跨组件的类型判断次数。
- `Batched` 变体把同构组件合并成批，`BrickBatchScheduler` 把超出帧预算的工作推到后续帧。
- `Cached` 变体只在 `CacheVersion` / 脏标记变化时重算派生值。
- `Incremental` 变体配合 `BrickChangeSet`，只遍历 `DirtyMask` 命中的实体。

## 分帧预算切片

```csharp
var sched = new YamaEngine.Bricks.BrickBatchScheduler();
sched.BeginFrame(16667);
foreach (var cost in costs)
    if (!sched.TryConsume(cost)) { /* 计入 DeferredCount，下一帧再处理 */ }
```

`BrickScene.TickBudgeted` 是同一逻辑在场景侧的封装：逐组件累加登记 ticks，
`used + cost > frameTicks` 即停止并记录 `LastUsedTicks`。这能削平单帧尖峰，
但**不降低总工作量**——它把工作挪到后续帧，属于调度优化而非算法优化。

## 预算登记与告警

`BrickBudgetLedger.Record` 聚合 ticks / 托管字节 / 分配字节，`OverBudget` 判超额，
`FrameShare` 给出登记占比；`BrickDiagnostics.Describe` 把场景结构与预算汇成可解析文本，
`BrickReader` 可直接读回。所有数字都能与 `docs/brick-kit/CATALOG.json` 逐条核对。

## 不要做的事

- 不要把登记 ticks 当成 CPU 周期或毫秒发布。
- 不要在没有真机基线的情况下宣称帧率提升；本仓库目前无公开性能/出图数据。
- 不要为「零分配」把编辑器侧的可读性全部牺牲；`BrickPrefab`、字段提示与校验是给人用的。
'''

GUIDES['overhead'] = '''# 开销优化与预算治理

> 手写指南。说明 `docs/brick-kit/budget/` 与 `performance/OPTIMIZATION_MATRIX.md` 的口径和使用方式。

## 三层账本

1. **字段级**：`docs/brick-kit/budget/<域>.md` 的「字段级开销账」按字段类型登记字节与校验成本。
2. **组件级**：`BrickCost`（CpuTicks / ManagedBytes / AllocBytes），由目录公式确定性计算。
3. **场景级**：`BrickScene.TotalCost()`、`BrickBudgetLedger`、`BrickDiagnostics.Describe` 聚合。

## 变体即开销档位

| 变体 | 主要省什么 | 代价 |
| --- | --- | --- |
| Compact | 托管内存 | 可配置字段更少 |
| Fast | 热路径稳定 | 校验与配置灵活性下降 |
| Pooled / Compact / Shared / Batched | 分配字节为 0 | 需要池生命周期管理 |
| Cached | 重复派生计算 | 需要脏标记正确性 |
| Streamed | 单帧加载峰值 | 状态机更复杂 |
| Incremental | 全量遍历 | 依赖 DirtyMask 准确 |
| Verified | 排查成本 | 逐字段校验和开销更高 |
| Deterministic | 回放/同步排障 | 固定步长，不能跳步 |

## 预算切片的判定链

`EstimateCost()` → `BrickBatchScheduler.TryConsume()` / `BrickScene.TickBudgeted()`
→ `BrickBudgetLedger.OverBudget()` → `BrickDiagnostics.Describe()` 报告。
四步用的是同一个 `BrickCost` 登记值，因此「代码判定」与「文档台账」不会出现两套口径。

## 回归保护

`YamaEngine.Tests/BrickKitTests.cs` 把登记 ticks、托管字节、分配字节、字段数、
序列化往返、克隆独立性与策略行为都写成断言；目录一改而生成器没重跑，CI 会红灯。
`docs/brick-kit/regression/` 是同一套断言的可读清单。

## 已知边界

- 预算是登记模型，不是剖析器结果；真实热点仍需采样与真机测量。
- 84 组近似重复实现、44 类警告抑制、1414 个编译错误历史等工程债并未因预算治理消失。
- 主管线接线（ReSTIR/SVGF/PathTracer）、0xC0000005 根因与性能基线仍是独立待办。
'''

GUIDES['reproducibility'] = '''# 生成器与可复现性

> 手写指南。说明本套资产如何再生、如何核对、以及哪些内容不是自动生成的。

## 一条命令再生

```bash
python3 scripts/gen_brick_kit.py
python3 scripts/gen_api_reference.py
python3 scripts/gen_contract_tests.py
python3 scripts/path_guard.py
```

`gen_brick_kit.py` 是组件目录的单一数据源；`brick_kit_docs.py` 是它的文档/测试生成模块。
产物包括：

| 产物 | 内容 |
| --- | --- |
| `YamaEngine/Gameplay/Bricks/*.cs` | 核心框架 + 全部组件实现（位于 csproj 已覆盖目录） |
| `YamaEngine.Tests/BrickKitTests.cs` | 确定性回归测试 |
| `docs/brick-kit/CATALOG.json` | 机器可读目录（字段、默认值、范围、预算、Hash） |
| `docs/brick-kit/catalog/` | 逐组件规格与字段核对清单 |
| `docs/brick-kit/recipes/` | 搭积木场景食谱 |
| `docs/brick-kit/budget/` | 字段级开销账与操作预算矩阵 |
| `docs/brick-kit/regression/` | 断言映射清单 |
| `docs/brick-kit/performance/OPTIMIZATION_MATRIX.md` | 策略矩阵 |
| `docs/brick-kit/guides/` | 手写指南（本目录，非生成） |

## 同源核对方法

1. 取 `CATALOG.json` 任一组件的 `name` / `fields` / `cost`；
2. 在 `YamaEngine/Gameplay/Bricks/<域>Bricks*.cs` 中找到同名类，比字段默认值与 `EstimateCost`；
3. 在 `docs/brick-kit/catalog/<域>.md` 找到同名节，比字段表与预算；
4. 在 `YamaEngine.Tests/BrickKitTests.cs` 找到对应 `TestBrick_*` 用例，比断言期望值。

四处不一致即说明生成器未重跑或有人手改了生成产物。

## 口径声明

- 预算 = 登记预算，用于预算切片、超额判定与回归断言；不是真机性能实测。
- 策略倍率 = 登记模型推算，用于分帧估算；不是测量收益。
- 组件目录是语义化组合生成（12 域 × 20 概念 × 10 变体），不是把同一段代码复制 N 次：
  每个组件的字段集合、校验规则、序列化键、策略行为与预算都由 `(域, 概念, 变体)` 确定性推导。
- 行数增长代表 API 面、开发范式与治理台账被索引和固化，不代表引擎能力或画质提升。
'''


def emit_guides(g):
    base = g['ROOT'] / 'docs' / 'brick-kit' / 'guides'
    base.mkdir(parents=True, exist_ok=True)
    out = []
    for name, text in GUIDES.items():
        p = base / f'{name}.md'
        p.write_text(text, encoding='utf-8')
        out.append(p)
    return out


def emit_index(g):
    ROOT, CAT, BD = g['ROOT'], g['CATALOG'], g['BY_DOMAIN']
    p = ROOT / 'docs' / 'brick-kit' / 'INDEX.md'
    L = _doc_head('Brick Kit 总索引', '类 Unity 搭积木组件套件、性能优化基础设施与开销治理台账。')
    L += ['| 指标 | 值 |', '| --- | ---: |',
          f'| 组件数 | {len(CAT)} |',
          f'| 域 | {len(BD)} |',
          f'| 变体策略 | {len(g["VARIANTS"])} |',
          f'| 字段总数 | {sum(len(c["fields"]) for c in CAT)} |',
          f'| 登记 ticks 合计 | {sum(c["cost"]["ticks"] for c in CAT)} |',
          f'| 登记托管字节合计 | {sum(c["cost"]["managed"] for c in CAT)} |',
          '', '## 目录导航', '',
          '| 路径 | 内容 |', '| --- | --- |',
          '| `CATALOG.json` | 机器可读单一数据源 |',
          '| `catalog/` | 12 份逐组件规格与字段核对清单 |',
          '| `recipes/` | 12 份搭积木场景食谱 |',
          '| `budget/` | 12 份字段级开销账与操作预算矩阵 |',
          '| `regression/` | 12 份回归断言映射清单 |',
          '| `performance/OPTIMIZATION_MATRIX.md` | 组件 × 策略登记预算矩阵 |',
          '| `guides/` | 4 份手写指南（开发/性能/开销/可复现性） |',
          '| `YamaEngine/Gameplay/Bricks/` | 可编译实现 |',
          '| `YamaEngine.Tests/BrickKitTests.cs` | 确定性回归测试 |', '',
          '## 域分布', '', '| 域 | 组件 | 登记 ticks | 托管字节 | 分配字节 |', '| --- | ---: | ---: | ---: | ---: |']
    for d, items in BD.items():
        L.append(f'| [{d}](catalog/{d}.md) | {len(items)} | {sum(c["cost"]["ticks"] for c in items)} | {sum(c["cost"]["managed"] for c in items)} | {sum(c["cost"]["alloc"] for c in items)} |')
    L += ['', '## 变体策略', '', '| 变体 | 标签 | 说明 |', '| --- | --- | --- |']
    for v in g['VARIANTS']:
        L.append(f'| {v[0]} | {v[1]} | {v[2]} |')
    L += ['', '## 再生与核对', '', '见 `guides/reproducibility.md`。预算为登记口径，不是真机性能实测。', '']
    p.write_text('\n'.join(L) + '\n', encoding='utf-8')
    return p


def run(g):
    files = []
    g['emit_code']()
    g['emit_catalog_json']()
    import brick_kit_wiring
    files.append(brick_kit_wiring.emit_wiring(g))
    print('[1/8] 组件代码 + 装配入口 + CATALOG.json')
    files.append(emit_tests(g))
    print('[2/8] 回归测试')
    files += emit_catalog_docs(g)
    print('[3/8] 组件目录文档')
    files += emit_recipes(g)
    print('[4/8] 搭积木食谱')
    files += emit_budget(g)
    print('[5/8] 开销台账')
    files.append(emit_optimization(g))
    print('[6/8] 性能优化矩阵')
    files += emit_regression(g)
    print('[7/8] 回归清单')
    files += emit_guides(g)
    files.append(emit_index(g))
    print('[8/8] 手写指南 + 总索引')
    total = 0
    for f in files:
        if isinstance(f, list):
            for x in f: total += sum(1 for _ in x.open('rb'))
        else:
            total += sum(1 for _ in f.open('rb'))
    print('生成文件', sum(len(x) if isinstance(x, list) else 1 for x in files), '行数', total)
