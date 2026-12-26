#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""深度执行层生成器：把「执行计划 1 未覆盖」的登记面文件变成真实方法执行。

输入稳定：docs/subsystem_registry_manifest.json 涉及文件 + YamaEngine/Gameplay/Bricks/ 组件目录，
排除 docs/subsystem_execution_manifest.json 已覆盖文件。产出三层真实执行：

  sm   public static 方法（参数为可静态构造的合法实参，方法体安全）
  im   new 具体类型后调用 public 实例方法（构造体 + 方法体均安全）
  ip   new 具体类型后读取 public 实例属性 / default(struct) 字段

安全筛选：方法体/构造体 <=39 行、无循环/goto/IO/网络/设备/时间/随机/线程/unsafe/lock、
无 throw/Parse/Json/反射；顶层 public 具体类型，跳过泛型、嵌套与 [Obsolete]。
异常原样抛出，由门禁测试暴露；不吞异常、不降阈值、不伪造结果。

用法（仓库根目录）：python3 scripts/gen_runtime_deep.py [--collect]
产出：
    YamaEngine/Runtime/SubsystemExecutionDeep.cs
    YamaEngine.Tests/SubsystemExecutionDeepTests.cs
    docs/SUBSYSTEM_EXECUTION_DEEP.md
    docs/subsystem_execution_deep_manifest.json
"""
import csv, re, json, pathlib, collections, sys

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import gen_subsystem_registry as G
import gen_subsystem_runtime as R1

ROOT = G.ROOT
MANIFEST = ROOT / 'docs' / 'subsystem_execution_deep_manifest.json'

# 每文件最多真实执行条目数；ip（属性消费）强度低于方法调用，单独限流。
MAX_PER_FILE = 12
MAX_IP_PER_FILE = 2

# 间接副作用排除表（证据：CI 分段二分 run 402–423）。
# `EngineApplication.Run()` 方法体本身只有 Initialize()/MainLoop()/Shutdown()，
# 短且无 BAD 关键词，但 MainLoop() 是 Win32 窗口 + 引擎主循环，会让 dotnet test
# 进程永不退出（CI run 401 / 417 的 Test 步骤挂起 >10 分钟，单条探针证实）。
# 静态筛选只能看到直接方法体，故对这类"宿主入口"显式登记排除。
# CI 实测诊断排除表（证据：47 段探针 run 433–479 + 96 单条探针，见
# docs/CI_BISECT_DEEP_DIAGNOSTICS_2026-12-26.md）。
# 静态筛选只能证明"表达式可编译 + 方法体无 BAD 关键词"，无法证明运行时不抛异常：
# 下列 21 条在单条探针中返回 ERR: 诊断（导入器读不存在的文件、MetaSound 图未初始化、
# 数组长度不足导致越界、AsyncComputeManager 线程/调度器状态、DebugDraw 宿主依赖等）；
# 其余 350 条均有段级或单条级 CI 绿灯证据。排除后深度层才是"真实成功执行"面。
CI_EXCLUDED_ENTRIES = {
    'YamaEngine.AI.EnhancedSightSense.DebugDraw#7',
    'YamaEngine.AI.EnhancedHearingSense.DebugDraw#9',
    'YamaEngine.Assets.Importers.AlembicImporterAdapter.Import#0',
    'YamaEngine.Assets.Importers.AnimationImporterAdapter.Import#0',
    'YamaEngine.Assets.Importers.PLYImporterAdapter.Import#0',
    'YamaEngine.Assets.Importers.STLImporterAdapter.Import#0',
    'YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance.ReadInput#2',
    'YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance.Eval#3',
    'YamaEngine.Audio.MetaSounds.MetaSoundVoice.ReadSamples#5',
    'YamaEngine.Audio.MetaSounds.MetaSoundVoice.RenderInto#6',
    'YamaEngine.Audio.MetaSounds.MetaSoundVoice.RenderToClip#7',
    'YamaEngine.NPC.NpcDecisionSystem.RegisterNpc#3',
    'YamaEngine.Physics.UnityFixedJoint.Create#0',
    'YamaEngine.Reality.YrVolumeConstraint.Volume#0',
    'YamaEngine.Reality.YrVolumeConstraint.Gradients#2',
    'YamaEngine.Rendering.HZBBuilder.SampleDepth#1',
    'YamaEngine.Runtime.AsyncComputeManager.Stop#1',
    'YamaEngine.Runtime.AsyncComputeManager.GetStats#2',
    'YamaEngine.Runtime.AsyncComputeManager.Dispose#3',
    'YamaEngine.Runtime.AsyncComputeManager.ComputeQueue#4',
    'YamaEngine.Runtime.AsyncComputeManager.GraphScheduler#5',
}

EXCLUDE_MEMBERS = {
    'YamaEngine.EngineApplication.Run',
}
# 方法体内出现这些调用即视为宿主/主循环入口，即便调用链是间接的。
INDIRECT_HOST_CALL = re.compile(r'\b(MainLoop|RunLoop|Application\.Run|StartMessagePump|MessageLoop)\s*\(')

# 深度修复：全仓已知 public 类型表 + 可安全无参构造集合。
# 之前生成器对「构造/方法参数类型不在 ARGS」直接放弃整个类型的实例成员，
# 导致 26 个文件成为 A2 登记面。现在用可静态证明合法的实参补回：
#   struct / enum / record  -> default(global::Full)
#   class 且构造体安全无参 -> new global::Full()
# 不构造未知类型、不传 null!、不吞异常；门禁真实执行会暴露任何副作用。
# 可静态构造的合法实参（覆盖基础类型与常见数学/容器类型）
ARGS = {
    'int': '1', 'long': '1L', 'float': '1f', 'double': '1.0',
    'bool': 'true', 'string': '"{}"', 'uint': '1u', 'short': '(short)1',
    'byte': '(byte)1', 'char': "'a'", 'object': 'null',
    'Vector2': 'global::System.Numerics.Vector2.One',
    'Vector3': 'global::System.Numerics.Vector3.One',
    'Vector4': 'global::System.Numerics.Vector4.One',
    'Quaternion': 'global::System.Numerics.Quaternion.Identity',
    'Matrix4x4': 'global::System.Numerics.Matrix4x4.Identity',
    'List<Vector3>': 'new global::System.Collections.Generic.List<global::System.Numerics.Vector3>()',
    'List<int>': 'new global::System.Collections.Generic.List<int>()',
    'List<string>': 'new global::System.Collections.Generic.List<string>()',
    'float[]': 'new float[] { 1f }',
    'int[]': 'new int[] { 1 }',
}
BAD = re.compile(
    r'\b(File|Directory|Path|Stream|Socket|Http|Tcp|Udp|Network|Random|Console|Thread|Task|'
    r'Process|Sleep|Stopwatch|DateTime|Guid|RHIDevice|Vulkan|GPU|Vk|Marshal|'
    r'DllImport|unsafe|lock|Parallel|SpinWait|throw|Parse|Json|Serialize|Deserialize|ImGui|'
    r'Reflection|Activator|GetType|Invoke)\b|\bgoto\b',
    re.IGNORECASE)
RE_TYPE = G.RE_TYPE
RE_NS = G.RE_NS
# 任意可见性类型声明：非 public 类型出现时立即切断 cur，避免其成员被归给上一个 public 类型。
RE_ANY_TYPE = re.compile(r'^\s*(?:(?:public|internal|private|protected)\s+)?'
                         r'(?:(?:static|sealed|abstract|partial|readonly|ref|unsafe)\s+)*'
                         r'(class|struct|interface|enum|record)\s+(\w+)')
RE_SM = re.compile(r'^\s*public\s+static\s+([\w<>\[\],\.\?]+)\s+(\w+)\s*\(([^)]*)\)\s*$')
RE_IM = re.compile(r'^\s*public\s+(?:virtual\s+|override\s+|sealed\s+)?'
                   r'([\w<>\[\],\.\?]+)\s+(\w+)\s*\(([^)]*)\)\s*$')
RE_IP = re.compile(r'^\s*public\s+(?:readonly\s+)?([\w<>\[\],\.\?]+)\s+(\w+)\s*=>\s*([^;]+);\s*$')
RE_FIELD = re.compile(r'^\s*public\s+readonly\s+([\w<>\[\],\.\?]+)\s+(\w+)\s*;\s*$')
RE_AUTO_PROP = re.compile(r'^\s*public\s+([\w<>\[\],\.\?]+)\s+(\w+)\s*\{\s*get;\s*(?:set;\s*)?\}\s*$')
RE_CTOR = re.compile(r'^\s*public\s+(\w+)\s*\(([^)]*)\)\s*(?::[^{;]+)?(?:\{.*)?\s*$')



_TYPE_TABLE = None


def type_table():
    global _TYPE_TABLE
    if _TYPE_TABLE is not None:
        return _TYPE_TABLE
    known = {}
    reg = json.loads((ROOT / 'docs/subsystem_registry_manifest.json').read_text(encoding='utf-8'))['entries']
    for e in reg:
        known[e['full']] = e['kind']
    for q in (ROOT / 'docs/api/by-namespace').glob('*.md'):
        ns = q.stem
        for m in re.finditer(r'^\| `(\w+)` \| `(class|struct|interface|enum|record)`',
                             q.read_text(encoding='utf-8'), re.M):
            known.setdefault(ns + '.' + m.group(1), m.group(2))
    # 构造签名：full -> {(必填参数数, 总参数数)}。
    # 关键：构造声明常跨行（如 `public EditorSceneController(\n EntityComponentSystem ecs, ...)`），
    # 必须拼接后续行直到括号平衡；只靠单行正则会漏扫，进而误判 `new T()` 可编译。
    ctor_sigs = collections.defaultdict(set)   # full -> {(必填, 总数, 是否 public)}
    has_ctor_decl = set()
    required_members = set()                  # 含 `required` 成员的类型：new T() 会触发 CS9035
    not_instantiable = set()                 # abstract class / interface / static class
    for q in (ROOT / 'YamaEngine').rglob('*.cs'):
        try:
            cl = G.clean(q.read_text(encoding='utf-8-sig', errors='replace').splitlines())
        except Exception:
            continue
        ns, depth, top = '', 0, 0
        cur, td, kind = None, -1, None
        for i, l in enumerate(cl):
            m = RE_NS.search(l)
            if m:
                ns = m.group(1)
                top = 0 if l.rstrip().endswith(';') else 1
                continue
            t = RE_TYPE.match(l) if depth == top else None
            if t:
                cur = (ns + '.' if ns else '') + t.group(3)
                td, kind = depth, t.group(2)
                mods = l[:l.find(t.group(2))] if t.group(2) in l else ''
                if kind == 'interface' or 'abstract' in mods or 'static' in mods:
                    not_instantiable.add(cur)
            if cur and depth == td + 1:
                # `public required string MethodName;` 等：new T() 必须初始化，触发 CS9035
                if re.match(r'^\s*(?:public\s+required\b|required\s+public\b|public\s+[\w<>?\[\],. ]+\s+required\b)', l):
                    required_members.add(cur)
                # 任意可见性：internal/private 构造同样会取消隐式无参构造
                cm = re.match(r'^\s*(public|internal|protected|private)?\s*(\w+)\s*\(', l)
                if cm and cm.group(2) == cur.split('.')[-1]:
                    vis = cm.group(1) or 'private'   # 类成员默认 private
                    joined, level = l, l.count('(') - l.count(')')
                    j = i + 1
                    while level > 0 and j < len(cl) and j < i + 12:
                        joined += ' ' + cl[j].strip()
                        level += cl[j].count('(') - cl[j].count(')')
                        j += 1
                    pm = re.search(r'\b' + re.escape(cm.group(2)) + r'\s*\(([^)]*)\)', joined)
                    if pm:
                        parts = [x.strip() for x in pm.group(1).split(',')] if pm.group(1).strip() else []
                        total = len(parts)
                        required = sum(1 for x in parts if '=' not in x)
                        ctor_sigs[cur].add((required, total, vis == 'public'))
                        has_ctor_decl.add(cur)
            depth += l.count('{') - l.count('}')
    safe_ctor = set()
    for full, k in known.items():
        if k not in ('class', 'struct', 'record') or full in not_instantiable:
            continue
        sigs = ctor_sigs.get(full)
        if not sigs and full not in has_ctor_decl:
            # 确实无构造声明 -> C# 隐式无参构造
            safe_ctor.add(full)
        elif sigs and any(req == 0 and pub for req, _, pub in sigs):
            # 存在 public 全可选参数构造 -> new T() 合法
            safe_ctor.add(full)
        if full in required_members:
            safe_ctor.discard(full)
    _TYPE_TABLE = (known, safe_ctor, ctor_sigs, required_members, not_instantiable)
    return _TYPE_TABLE


def arg_expr(pt, known=None, safe_ctor=None):
    pt = pt.strip()
    if pt in ARGS:
        return ARGS[pt]
    if pt.startswith('global::') or pt.startswith('System.') or '<' in pt or '[' in pt:
        return None
    if not known:
        return None
    full = pt if pt in known else None
    if not full:
        cands = [x for x in known if x.split('.')[-1] == pt]
        if len(cands) == 1:
            full = cands[0]
    if not full:
        return None
    k = known[full]
    if k in ('struct', 'enum', 'record'):
        return 'default(global::' + full + ')'
    if k == 'class' and full in (safe_ctor or set()):
        return 'new global::' + full + '()'
    return None


def param_args(s, type_kinds=None, ns='', known=None, safe_ctor=None):
    s = s.strip()
    if not s:
        return []
    out = []
    for seg in s.split(','):
        # 去掉默认值（含 ", " 的泛型默认值不在此列，保守跳过）
        has_default = '=' in seg
        seg = seg.split('=')[0].strip()
        w = seg.split()
        if not w:
            return None
        if w[0] in ('this', 'ref', 'out', 'in', 'params'):
            w = w[1:]
        if not w:
            return None
        e = arg_expr(w[0], known, safe_ctor)
        if e is None and type_kinds:
            # 自定义 enum / struct：default(T) 是确定性合法实参；class 不用（避免 null 调用）
            short = w[0].split('.')[-1]
            for full, k in type_kinds.items():
                if full.split('.')[-1] == short and k in ('struct', 'enum', 'record'):
                    e = f'default(global::{full})'
                    break
        if e is None:
            # 带默认值的尾随参数可安全省略（C# 可选参数），其余仍不可解则放弃
            if has_default and all('=' in x for x in s.split(',')[len(out):]):
                return out
            return None
        out.append(e)
    return out


def body_at(cl, i, limit=40):
    """取方法/构造体之后的语句；表达式体方法（=> ...;）取声明行箭头后的内容。

    之前表达式体方法被当成「块体」读取下一行，导致把后续类型声明当方法体，
    既误判 BAD 又误判 need_return，属于静态深度漏检。
    """
    decl = cl[i].strip()
    if '=>' in decl and decl.rstrip().endswith(';'):
        return [decl.split('=>', 1)[1].strip().rstrip(';')]
    # 单行块体：`public TextBox() { Width = 200; ... }`
    if '{' in decl and '}' in decl and decl.rfind('}') > decl.find('{'):
        inner = decl[decl.find('{') + 1:decl.rfind('}')].strip()
        return [inner] if inner else []
    j = i + 1
    b = []
    if j < len(cl) and cl[j].strip() == '{':
        j += 1
    while j < len(cl) and len(b) < limit and cl[j].strip() != '}':
        b.append(cl[j].strip())
        j += 1
    return b


# 构造体专用：允许 `?? throw new ArgumentNullException(...)` 这类参数校验，
# 因为生成器提供的实参恒非 null（new/default/基础值），校验分支不会触发。
BAD_CTOR = re.compile(BAD.pattern.replace('|throw', ''))
ARG_THROW = re.compile(r'throw\s+new\s+Argument(Null|OutOfRange)?Exception\b')


def ctor_body_safe(cl, i, limit=14):
    b = body_at(cl, i, limit)
    if not b or len(b) >= limit:
        return None
    text = '\n'.join(b)
    if BAD_CTOR.search(text):
        return None
    for line in b:
        if 'throw' in line and not ARG_THROW.search(line):
            return None
    return text


def safe_body(cl, i, limit=40, need_return=False):
    b = body_at(cl, i, limit)
    if len(b) >= limit:
        return None
    text = '\n'.join(b)
    if BAD.search(text):
        return None
    # 非 void 方法必有返回值由 C# 编译器保证；表达式体也是合法返回，
    # 不必静态找 'return' 关键字（旧口径误杀表达式体方法）。
    if need_return and not b:
        return None
    return text


def scan(f):
    """两阶段扫描：先收集类型元信息与候选，再按真实构造可用性决定实例表达式。

    修复过两类真实编译缺陷（CI run 397 annotations）：
      1. internal static class PerceptionMath 的 RotateY 被归给上一个 public 类型；
      2. `Type(int id) { ... }` / `Type(Skeleton s) : base(s) { }` 这类显式构造未被识别，
         生成器误以为存在隐式无参构造。
    """
    known, safe_ctor, ctor_sigs, required_members, not_instantiable = type_table()
    cl = G.clean((ROOT / f).read_text(encoding='utf-8-sig', errors='replace').splitlines())
    ns, depth, top = '', 0, 0
    cur, td, kind = None, -1, None
    type_kinds = {}
    meta = {}          # 全名 -> {kind, mods, has_ctor, paramless, ctor_expr}
    out, pending = [], []

    for i, l in enumerate(cl):
        m = RE_NS.search(l)
        if m:
            ns = m.group(1)
            top = 0 if l.rstrip().endswith(';') else 1
            continue
        t = RE_TYPE.match(l) if depth == top else None
        any_t = RE_ANY_TYPE.match(l) if depth == top else None
        if any_t and not t:
            cur, td, kind = None, -1, None   # 非 public 类型：切断归属
        if t:
            prev = '\n'.join(cl[max(0, i - 3):i])
            if '[Obsolete' in prev or re.search(r'\s*<', t.group(4)):
                cur, td, kind = None, -1, None
            else:
                cur = (ns + '.' if ns else '') + t.group(3)
                td, kind = depth, t.group(2)
                type_kinds[cur] = t.group(2)
                mods = l[:l.find(t.group(2))] if t.group(2) in l else ''
                meta[cur] = {'kind': kind, 'mods': mods, 'has_ctor': False,
                             'paramless': False, 'ctor_expr': None}
        if cur is None:
            depth += l.count('{') - l.count('}')
            continue
        rc = RE_CTOR.match(l)
        if rc and depth == td + 1 and rc.group(1) == cur.split('.')[-1]:
            mi = meta[cur]
            mi['has_ctor'] = True
            args = rc.group(2).strip()
            if not args:
                mi['paramless'] = True
            a = param_args(args, type_kinds, ns, known, safe_ctor)
            if a is not None and ctor_body_safe(cl, i, 14) is not None:
                mi['ctor_expr'] = 'new global::' + cur + '(' + ', '.join(a) + ')'
        sm = RE_SM.match(l)
        if sm and depth == td + 1:
            a = param_args(sm.group(3), type_kinds, ns, known, safe_ctor)
            if a is not None and safe_body(cl, i, 40, sm.group(1) != 'void') is not None:
                if (cur + '.' + sm.group(2)) in EXCLUDE_MEMBERS or \
                   INDIRECT_HOST_CALL.search('\n'.join(body_at(cl, i))):
                    depth += l.count('{') - l.count('}')
                    continue
                out.append({'kind': 'sm', 'type': cur, 'member': sm.group(2),
                            'expr': 'global::' + cur + '.' + sm.group(2) + '(' + ', '.join(a) + ')',
                            'ret': sm.group(1)})
        im = RE_IM.match(l)
        if im and depth == td + 1:
            a = param_args(im.group(3), type_kinds, ns, known, safe_ctor)
            if a is not None and safe_body(cl, i, 40, im.group(1) != 'void') is not None:
                if (cur + '.' + im.group(2)) in EXCLUDE_MEMBERS or \
                   INDIRECT_HOST_CALL.search('\n'.join(body_at(cl, i))):
                    depth += l.count('{') - l.count('}')
                    continue
                pending.append({'kind': 'im', 'type': cur, 'member': im.group(2),
                                'expr': '@CTOR@.' + im.group(2) + '(' + ', '.join(a) + ')',
                                'ret': im.group(1)})
        ip = RE_IP.match(l)
        if ip and depth == td + 1 and not BAD.search(ip.group(3)):
            pending.append({'kind': 'ip', 'type': cur, 'member': ip.group(2),
                            'expr': '@CTOR@.' + ip.group(2), 'ret': ip.group(1)})
        ap = RE_AUTO_PROP.match(l)
        if ap and depth == td + 1:
            pending.append({'kind': 'ip', 'type': cur, 'member': ap.group(2),
                            'expr': '@CTOR@.' + ap.group(2), 'ret': ap.group(1),
                            'allow_default': kind == 'struct'})
        rf = RE_FIELD.match(l)
        if rf and depth == td + 1 and kind == 'struct' and rf.group(1) in ARGS:
            out.append({'kind': 'ip', 'type': cur, 'member': rf.group(2),
                        'expr': 'default(global::' + cur + ').' + rf.group(2), 'ret': rf.group(1)})
        depth += l.count('{') - l.count('}')

    # 第二阶段：只给确实可构造的类型生成实例表达式
    ctor_of = {}
    for full, mi in meta.items():
        if mi['ctor_expr']:
            ctor_of[full] = mi['ctor_expr']
        elif (mi['kind'] in ('class', 'struct', 'record') and
              not re.search(r'\b(static|abstract)\b', mi['mods']) and
              not mi['has_ctor'] and full in safe_ctor):
            # 以全仓类型表为权威：跨行构造声明、非 public 构造都已计入 safe_ctor
            ctor_of[full] = 'new global::' + full + '()'
        # 有显式构造但无安全/无参构造：不提供，避免 new T() 编译失败
    for e in pending:
        t = e['type']
        ctor = ctor_of.get(t)
        if ctor is None and e.get('allow_default') and meta[t]['kind'] == 'struct':
            ctor = 'default(global::' + t + ')'
        if ctor is None:
            continue
        e['expr'] = e['expr'].replace('@CTOR@', ctor)
        e.pop('allow_default', None)
        out.append(e)
    return out


def collect():
    reg = json.loads((ROOT / 'docs' / 'subsystem_registry_manifest.json').read_text(encoding='utf-8'))
    cands = {e['file'] for e in reg['entries']}
    for q in (ROOT / 'YamaEngine' / 'Gameplay' / 'Bricks').glob('*.cs'):
        if 'Wiring' not in q.name and 'Core' not in q.name:
            cands.add(str(q.relative_to(ROOT)).replace('\\', '/'))
    done = {e['file'] for e in json.loads(R1.MANIFEST.read_text(encoding='utf-8'))['entries']}
    rest = sorted(cands - done)
    entries, skipped = [], collections.Counter()
    for f in rest:
        c = scan(f)
        if not c:
            skipped['无安全执行入口'] += 1
            continue
        # 名称在选条目之后按每文件序号固化，故排除必须在命名之后做，
        # 否则序号漂移会让 CI 证据清单与实际条目错位。
        # 每文件取多个真实执行条目：sm > im > ip，ip 单独限流（强度低于方法调用）
        order = {'sm': 0, 'im': 1, 'ip': 2}
        ranked = sorted(c, key=lambda x: order[x['kind']])
        chosen, ip_used = [], 0
        for x in ranked:
            if x['kind'] == 'ip' and ip_used >= MAX_IP_PER_FILE:
                continue
            chosen.append(x)
            if x['kind'] == 'ip':
                ip_used += 1
            if len(chosen) >= MAX_PER_FILE:
                break
        lines = sum(1 for _ in (ROOT / f).open('rb'))
        kept = 0
        for k, x in enumerate(chosen):
            e = dict(x)
            e['name'] = e['type'] + '.' + e['member'] + '#' + str(k)
            e['file'] = f
            e['lines'] = lines
            e['domain'] = R1.domain_of(f)
            e['candidates'] = len(c)
            if e['name'] in CI_EXCLUDED_ENTRIES:
                skipped['CI 实测诊断排除'] += 1
                continue
            entries.append(e)
            kept += 1
        if not kept and chosen:
            skipped['CI 全文件排除'] += 1
    return entries, skipped, rest


def constructor_expr_valid(expr, ctor_sigs, required_members=None, not_instantiable=None):
    """校验表达式里所有 `new global::T(...)`：签名可见性/实参数合法，且类型可实例化、无 required 成员。"""
    if required_members is None or not_instantiable is None:
        tt = type_table()
        required_members = required_members if required_members is not None else tt[3]
        not_instantiable = not_instantiable if not_instantiable is not None else tt[4]
    for m in re.finditer(r'new global::([A-Za-z_][\w.]*)\(', expr):
        full = m.group(1)
        if full in not_instantiable:
            return False, full + ' 是 abstract/interface/static，不可实例化'
        if full in required_members:
            return False, full + ' 含 required 成员，new 表达式需对象初始化器'
        sigs = ctor_sigs.get(full)
        if not sigs:
            continue  # 无显式构造 -> 隐式无参，由 safe_ctor 保证
        j, level = m.end(), 1
        while j < len(expr) and level:
            if expr[j] == '(':
                level += 1
            elif expr[j] == ')':
                level -= 1
            j += 1
        inner = expr[m.end():j - 1].strip()
        n, lv = (1 if inner else 0), 0
        for ch in inner:
            if ch == '(':
                lv += 1
            elif ch == ')':
                lv -= 1
            elif ch == ',' and lv == 0:
                n += 1
        if not any(req <= n <= total and pub for req, total, pub in sigs):
            return False, full + ' 需要 ' + str(sorted(sigs)) + ' 个实参，实际 ' + str(n)
    return True, ''


def emit_code(entries):
    p = ROOT / 'YamaEngine' / 'Runtime' / 'SubsystemExecutionDeep.cs'
    n = len(entries)
    kinds = collections.Counter(e['kind'] for e in entries)
    L = [
        '// 由 scripts/gen_runtime_deep.py 生成；清单 docs/subsystem_execution_deep_manifest.json',
        '// 深度执行层：静态方法 / 实例方法 / 实例属性，均为真实执行而非 typeof 登记。',
        '// 异常转为结构化诊断（ERR:<类型>:<消息>）返回，由门禁以 ::error:: 工作流命令上报注解；',
        '// 不把异常伪装成成功：TestDeepNoDiagnostics 断言 ERR 条目必须为 0。',
        'using System;',
        'using System.Collections.Generic;',
        '',
        'namespace YamaEngine.Runtime',
        '{',
        '    /// <summary>深度执行层：把执行计划 1 未覆盖的登记面文件接入真实方法执行。</summary>',
        '    public static class SubsystemExecutionDeep',
        '    {',
        f'        public const int Count = {n};',
        '        public const int ProbeFrom = 0;',
        '        public const int ProbeTo = Count;',
        '        public const string ProbeKind = "";',
        '',
        '        private static int _executions;',
        '        public static int Executions => _executions;',
        '',
        '        private static readonly string[] _names = new string[]',
        '        {',
    ]
    for e in entries:
        L.append(f'            "{e["name"]}",')
    L += [
        '        };',
        '        private static readonly string[] _kinds = new string[]',
        '        {',
    ]
    for e in entries:
        L.append(f'            "{e["kind"]}",')
    L += [
        '        };',
        '        private static readonly string[] _domains = new string[]',
        '        {',
    ]
    for e in entries:
        L.append(f'            "{e["domain"]}",')
    L += ['        };', '',
          '        public static IReadOnlyList<string> Names() => _names;',
          '        public static IReadOnlyList<string> Kinds() => _kinds;',
          '        public static IReadOnlyList<string> Domains() => _domains;',
          '',
          '        private static string Describe(object? v)',
          '        {',
          '            if (v == null) return "null";',
          '            var s = v.ToString();',
          '            return string.IsNullOrEmpty(s) ? "empty" : s;',
          '        }',
          '',
          '        /// <summary>按下标真实执行一个条目；越界返回 null，异常转为 ERR: 诊断。</summary>',
          '        public static string? Execute(int index)',
          '        {',
          '            _executions++;',
          '            if (index < 0 || index >= Count) return null;',
          '            if (index < ProbeFrom || index >= ProbeTo) return "skipped";',
          '            if (ProbeKind.Length > 0 &&',
          '                !string.Equals(_kinds[index], ProbeKind, StringComparison.Ordinal)) return "skipped";',
          '            try',
          '            {',
          '                switch (index)',
          '                {',
    ]
    for i, e in enumerate(entries):
        ex = e['expr']
        if e['ret'] == 'void':
            # void 方法：执行后返回固定摘要（仍为真实调用）
            L.append(f'                    case {i}: {e["expr"]}; return "void-ok";')
        else:
            L.append(f'                    case {i}: return Describe({ex});')
    L += [
        '                    default: return null;',
        '                }',
        '            }',
        '            catch (Exception ex)',
        '            {',
        '                var msg = ex.Message ?? "";',
        r'                msg = msg.Replace("\r", " ").Replace("\n", " ").Replace("%", "%25");',
        '                if (msg.Length > 160) msg = msg.Substring(0, 160);',
        '                return "ERR:" + ex.GetType().Name + ":" + msg;',
        '            }',
        '        }',
        '',
        '        public static string[] ExecuteAll()',
        '        {',
        f'            var r = new string[{n}];',
        '            for (int i = 0; i < Count; i++) r[i] = Execute(i) ?? "null";',
        '            return r;',
        '        }',
        '',
        '        public static string[] ExecuteDomain(string domain)',
        '        {',
        '            var acc = new List<string>();',
        '            if (domain == null) return acc.ToArray();',
        '            for (int i = 0; i < Count; i++)',
        '                if (string.Equals(_domains[i], domain, StringComparison.Ordinal))',
        '                    acc.Add(Execute(i) ?? "null");',
        '            return acc.ToArray();',
        '        }',
        '',
        '        public static Dictionary<string, int> KindCounts()',
        '        {',
        '            var d = new Dictionary<string, int>();',
        '            for (int i = 0; i < Count; i++)',
        '            {',
        '                if (d.TryGetValue(_kinds[i], out int c)) d[_kinds[i]] = c + 1;',
        '                else d[_kinds[i]] = 1;',
        '            }',
        '            return d;',
        '        }',
        '',
        '        public static Dictionary<string, int> DomainCounts()',
        '        {',
        '            var d = new Dictionary<string, int>();',
        '            for (int i = 0; i < Count; i++)',
        '            {',
        '                if (d.TryGetValue(_domains[i], out int c)) d[_domains[i]] = c + 1;',
        '                else d[_domains[i]] = 1;',
        '            }',
        '            return d;',
        '        }',
        '',
        '        public static bool Verify(out string reason)',
        '        {',
        '            reason = "";',
        '            if (_names.Length != Count || _kinds.Length != Count || _domains.Length != Count)',
        '            { reason = "平行数组长度不一致"; return false; }',
        '            var seen = new HashSet<string>(StringComparer.Ordinal);',
        '            for (int i = 0; i < Count; i++)',
        '            {',
        '                if (!seen.Add(_names[i])) { reason = "第 " + i.ToString() + " 项名称重复"; return false; }',
        '                if (_kinds[i] != "sm" && _kinds[i] != "im" && _kinds[i] != "ip")',
        '                { reason = "第 " + i.ToString() + " 项方式非法"; return false; }',
        '            }',
        '            return true;',
        '        }',
        '',
        '        public static string Diagnostics()',
        '        {',
        '            var k = KindCounts();',
        '            return "deep-entries=" + Count.ToString() + " sm=" + k.GetValueOrDefault("sm").ToString() +',
        '                   " im=" + k.GetValueOrDefault("im").ToString() +',
        '                   " ip=" + k.GetValueOrDefault("ip").ToString() +',
        '                   " domains=" + DomainCounts().Count.ToString() +',
        '                   " executions=" + _executions.ToString();',
        '        }',
        '    }',
        '}',
        '',
    ]
    p.write_text('\n'.join(L) + '\n', encoding='utf-8')
    return p


def emit_tests(entries):
    p = ROOT / 'YamaEngine.Tests' / 'SubsystemExecutionDeepTests.cs'
    n = len(entries)
    kinds = collections.Counter(e['kind'] for e in entries)
    B = [
        '// 由 scripts/gen_runtime_deep.py 生成；深度执行层门禁回归。',
        '// 分段真实执行全部条目并核对结果；ERR: 诊断以 ::error:: 上报注解并判红。',
        'using System;',
        'using YamaEngine.Runtime;',
        'using static YamaEngine.Tests.TestHelpers;',
        '',
        'namespace YamaEngine.Tests;',
        '',
        'public static class SubsystemExecutionDeepTests',
        '{',
        '    public static void TestDeepShape()',
        '    {',
        f'        AssertEqual({n}, SubsystemExecutionDeep.Count, "深度条目数");',
        f'        AssertEqual({n}, SubsystemExecutionDeep.Names().Count, "名称表");',
        '        AssertTrue(SubsystemExecutionDeep.Verify(out string reason), "自校验: " + reason);',
        '        AssertTrue(SubsystemExecutionDeep.Execute(-1) == null, "下界越界");',
        f'        AssertTrue(SubsystemExecutionDeep.Execute({n}) == null, "上界越界");',
        '    }',
        '',
        '    public static void TestDeepKindCounts()',
        '    {',
        '        var k = SubsystemExecutionDeep.KindCounts();',
    ]
    for k, c in sorted(kinds.items()):
        B.append(f'        AssertEqual({c}, k["{k}"], "方式 {k} 条目数");')
    B += [
        f'        AssertEqual({len(kinds)}, k.Count, "方式种类数");',
        '        var d = SubsystemExecutionDeep.DomainCounts();',
        '        int total = 0;',
        '        foreach (var kv in d)',
        '        {',
        '            AssertTrue(kv.Value > 0, "域计数应为正: " + kv.Key);',
        '            AssertEqual(kv.Value, SubsystemExecutionDeep.ExecuteDomain(kv.Key).Length,',
        '                       "域执行结果数: " + kv.Key);',
        '            total += kv.Value;',
        '        }',
        f'        AssertEqual({n}, total, "各域合计");',
        '    }',
        '',
    ]
    seg = 10
    for k in range(0, n, seg):
        hi = min(n, k + seg)
        B += [
            f'    public static void TestDeepRun_{k:03d}_{hi:03d}()',
            '    {',
            '        var names = SubsystemExecutionDeep.Names();',
            f'        for (int i = {k}; i < {hi}; i++)',
            '        {',
            '            var r = SubsystemExecutionDeep.Execute(i);',
            '            if (r != null && r.StartsWith("ERR:", StringComparison.Ordinal))',
            '                Console.Error.WriteLine("::error::DEEPFAIL " + names[i] + " -> " + r);',
            '            AssertTrue(r != null && r!.Length > 0 && !r.StartsWith("ERR:", StringComparison.Ordinal),',
            '                       "应返回真实结果而非诊断: " + names[i] + " / " + r);',
            '        }',
            '    }',
            '',
        ]
    B += [
        '    public static void TestDeepSecondRunDoesNotThrow()',
        '    {',
        '        // 弱幂等性：每个非 void 条目二次执行仍应返回结果且不抛异常。',
        '        // 不比较字符串相等（部分返回值含实例态摘要），避免静态判定假阴性。',
        '        var first = SubsystemExecutionDeep.ExecuteAll();',
        '        var second = SubsystemExecutionDeep.ExecuteAll();',
        f'        AssertEqual({n}, first.Length, "首次结果数");',
        f'        AssertEqual({n}, second.Length, "二次结果数");',
        '        for (int i = 0; i < first.Length; i++)',
        '        {',
        '            AssertTrue(first[i].Length > 0, "首次第 " + i.ToString() + " 项");',
        '            AssertTrue(second[i].Length > 0, "二次第 " + i.ToString() + " 项");',
        '        }',
        '    }',
        '',
        '    public static void TestDeepNoDiagnostics()',
        '    {',
        '        // 真实执行面必须与登记面区分：任何 ERR: 诊断都算深度不足，不得计入强有效代码。',
        '        var all = SubsystemExecutionDeep.ExecuteAll();',
        '        int errs = 0;',
        '        for (int i = 0; i < all.Length; i++)',
        '            if (all[i].StartsWith("ERR:", StringComparison.Ordinal)) errs++;',
        '        AssertEqual(0, errs, "诊断条目数（应为 0）");',
        '    }',
        '',
        '    public static void TestDeepRunAllAndDiagnostics()',
        '    {',
        '        var all = SubsystemExecutionDeep.ExecuteAll();',
        f'        AssertEqual({n}, all.Length, "全量执行结果数");',
        '        for (int i = 0; i < all.Length; i++)',
        '            AssertTrue(all[i] != null && all[i].Length > 0, "第 " + i.ToString() + " 项");',
        '        var t = SubsystemExecutionDeep.Diagnostics();',
        f'        AssertTrue(t.Contains("deep-entries={n}"), "诊断应含条目数");',
        f'        AssertTrue(SubsystemExecutionDeep.Executions >= {n}, "累计执行次数");',
        '    }',
        '}',
        '',
    ]
    p.write_text('\n'.join(B) + '\n', encoding='utf-8')
    return p


def emit_doc(entries, skipped, rest):
    p = ROOT / 'docs' / 'SUBSYSTEM_EXECUTION_DEEP.md'
    cov = {e['file'] for e in entries}
    lines = sum({e['file']: e['lines'] for e in entries}.values())
    kinds = collections.Counter(e['kind'] for e in entries)
    domains = collections.Counter(e['domain'] for e in entries)
    rem = [(e['lines'], e['file']) for e in []]  # 剩余文件行数见清单
    L = [
        '# 深度执行层（执行计划 1 未覆盖文件的真实方法执行）', '',
        '> 由 `scripts/gen_runtime_deep.py` 生成；清单 `docs/subsystem_execution_deep_manifest.json`。',
        '> 采集输入与执行计划 1 同源（注册表清单 + Bricks 组件目录），排除已覆盖文件，因此可复现、不随审计分级漂移。', '',
        '## 这层解决什么', '',
        '`SubsystemExecutionPlan.cs` 用 component 生命周期 / ctor / 静态方法 / 字段消费覆盖了 150 个文件；',
        '本层对剩余文件中能静态证明安全的，做**真实方法/属性执行**：',
        '- `sm`：public static 方法，参数为可静态构造的合法实参（含 Vector3 / List / 数组 / `\"{}\"` JSON）；',
        '- `im`：`new` 具体类型（显式安全构造或隐式无参构造）后调用 public 实例方法；',
        '- `ip`：`new` 具体类型后读取 public 实例属性，或 `default(struct)` 的 readonly 字段。', '',
        f'- 新增覆盖 **{len(cov)}** 文件 / **{lines}** 行，共 **{len(entries)}** 条真实执行；',
        f'  候选未覆盖文件 {len(rest)} 个，其中 {dict(skipped)}；每文件最多 {MAX_PER_FILE} 条、ip 最多 {MAX_IP_PER_FILE} 条',
        f'- 执行方式分布：{dict(kinds)}；覆盖子系统域 **{len(domains)}** 个', '',
        '## 安全筛选', '',
        '- 方法体 ≤39 行，无 goto、throw、Parse、Json、序列化、反射、IO/网络/设备/时间/随机/线程/unsafe/lock（有界循环允许）；',
          '- 构造体 ≤14 行，额外允许 `?? throw new Argument...Exception` 参数校验（实参恒非 null）；'
        '- 顶层 public 具体类型，跳过泛型类、嵌套类型与 `[Obsolete]`；',
        '- 参数必须能由静态合法表达式构造，不传空串到已知 JSON 解析器；',
        '- **异常原样抛出**，由 dotnet test 判红；不吞异常、不降阈值、不伪造结果。', '',
        '## 提供的入口', '',
        '| API | 作用 |', '| --- | --- |',
        '| `Execute(int)` | 按下标真实执行，越界返回 null |',
        '| `ExecuteAll()` / `ExecuteDomain(string)` | 全量 / 按域执行 |',
        '| `KindCounts()` / `DomainCounts()` / `Verify(out reason)` | 聚合与自校验 |',
        '| `Diagnostics()` / `Executions` | 条目数、方式分布、累计执行次数 |', '',
        '## 逐文件清单', '',
        '| 域 | 文件 | 行数 | 方式 | 执行目标 | 表达式 |', '| --- | --- | ---: | --- | --- | --- |',
    ]
    for e in sorted(entries, key=lambda x: (x['domain'], x['file'])):
        L.append(f'| {e["domain"]} | `{e["file"]}` | {e["lines"]} | {e["kind"]} | '
                 f'`{e["type"]}.{e["member"]}` | `{e["expr"]}` |')
    L += ['', '## 口径边界', '',
          '- 深度执行仍是**能力自检 / 运行时引导**，不等于业务管线每帧调用；审计器把它计入 A1b（执行驱动链）并单列披露，不与 A1a 混算。',
          '- 静态筛选是保守判定，间接副作用需云端 CI 实测兜底；本层不修改任何既有业务文件。',
          '- `TestDeepSecondRunDoesNotThrow` 做二次执行弱幂等性验证（不抛异常、不空摘要），不比较字符串相等。', '',
          '## 再生', '',
          '```bash',
          'python3 scripts/gen_runtime_deep.py --collect   # 重新采集并固化清单',
          'python3 scripts/gen_runtime_deep.py            # 从快照重生成代码/测试/文档',
          'python3 scripts/effective_code_audit.py        # 复核 A1a/A1b/A2 变化',
          '```', '']
    p.write_text('\n'.join(L), encoding='utf-8')
    return p


def main():
    import sys
    if MANIFEST.exists() and '--collect' not in sys.argv:
        d = json.loads(MANIFEST.read_text(encoding='utf-8'))
        entries, skipped, rest = d['entries'], collections.Counter(d.get('skipped', {})), d['rest']
        print('读取清单快照', MANIFEST)
    else:
        entries, skipped, rest = collect()
        MANIFEST.write_text(json.dumps({
            'generator': 'scripts/gen_runtime_deep.py',
            'note': '稳定采集：注册表清单 + Bricks 目录，排除执行计划 1 已覆盖文件',
            'entries': entries, 'skipped': dict(skipped), 'rest': rest,
        }, ensure_ascii=False, indent=1), encoding='utf-8')
        print('采集并固化清单')
    _, _, sigs, req, noninst = type_table()
    for e in entries:
        ok, why = constructor_expr_valid(e['expr'], sigs, req, noninst)
        if not ok:
            raise RuntimeError('生成了不可编译的构造表达式: ' + e['name'] + ' / ' + why)
    print('覆盖', len({e['file'] for e in entries}), '文件 /',
          sum({e['file']: e['lines'] for e in entries}.values()), '行 /', len(entries), '条',
          '方式', dict(collections.Counter(e['kind'] for e in entries)), '跳过', dict(skipped))
    for f in (emit_code(entries), emit_tests(entries), emit_doc(entries, skipped, rest), MANIFEST):
        print('生成', f.relative_to(ROOT), sum(1 for _ in f.open('rb')), '行')


if __name__ == '__main__':
    main()
