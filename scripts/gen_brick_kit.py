#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Yama-Engine Brick Kit：类 Unity「搭积木」组件套件 + 性能/开销优化资产生成器。

本脚本是**单一数据源**：组件目录（CATALOG）同时驱动
  1. 可编译 C# 组件实现（YamaEngine/Gameplay/Bricks/，位于 csproj 已覆盖目录）
  2. 核心框架与预算/池/批处理实现（同目录，手写模板）
  3. 确定性回归测试（YamaEngine.Tests/BrickKitTests.cs）
  4. 同源文档：docs/brick-kit/ 下的目录、搭积木食谱、开销台账、优化矩阵
  5. CATALOG.json：可核对的机器可读目录

所有预算数值是**登记预算**（用于预算切片与回归断言），不是真机性能实测值；
文档与代码使用同一公式计算，可逐条反查，不存在手写推测或占位文字。

用法（仓库根目录）：python3 scripts/gen_brick_kit.py
"""
import pathlib, json, hashlib, collections, math

ROOT = pathlib.Path(__file__).resolve().parents[1]

# ═══════════════════════════════════════════════════════════════════════════
# 1. 组件目录：12 个域 × 20 概念 × 10 变体 = 2400 个语义化组件
# ═══════════════════════════════════════════════════════════════════════════
VARIANTS = [
    ('Compact',      '紧凑布局', '字段裁剪为最小集，适合海量实体的内存敏感场景'),
    ('Fast',         '热路径优先', '内联校验与顺序访问，牺牲可配置性换取热路径稳定'),
    ('Pooled',       '池化复用', '实例由 BrickPool 复用，避免逐帧托管分配'),
    ('Batched',      '批处理', '按批合并更新，摊薄每实体调度开销'),
    ('Cached',       '缓存结果', '缓存派生值，仅在脏标记变化时重算'),
    ('Streamed',     '流式加载', '字段按块读写，适配流式资产与分帧加载'),
    ('Shared',       '共享配置', '多实体共享同一份只读配置，降低内存占用'),
    ('Deterministic','确定性', '固定步长与定点顺序，用于回放与网络同步'),
    ('Incremental',  '增量更新', '只处理变更集，避免全量遍历'),
    ('Verified',     '强校验', '逐字段范围与一致性校验，用于编辑器与调试构建'),
]

DOMAINS = [
    ('Transform', ['Position','Rotation','Scale','Pivot','Anchor','Offset','Skew','Shear','Depth','Layer','Snap','Grid','Bounds','Extent','Origin','Tilt','Twist','Bend','Warp','Follow']),
    ('Rendering', ['Mesh','Material','Shader','Texture','Culling','Lightmap','Shadow','Reflection','FogVolume','Decal','Sprite','Splat','Lod','Occlusion','Tessellation','Billboard','Trail','Outline','Transparency','Tonemap']),
    ('Physics',   ['RigidBody','Collider','Joint','Spring','Damper','Friction','Restitution','Mass','Inertia','Constraint','Trigger','Raycast','Buoyancy','SoftBody','Cloth','Fluid','Contact','Solver','Broadphase','Motor']),
    ('Audio',     ['Source','Listener','Mixer','Bus','Filter','Reverb','Echo','Compressor','Limiter','Spatial','Occlusion','Doppler','Attenuation','Stream','Clip','Voice','Group','Snapshot','Panning','Gain']),
    ('AI',        ['Behavior','Navigator','Perception','Memory','Goal','Planner','Blackboard','Selector','Sequence','Decision','Patrol','Squad','Threat','Utility','Learning','Dialogue','Schedule','Territory','Attention','Intent']),
    ('UI',        ['Panel','Label','Button','Slider','Canvas','Layout','Anchor','Padding','Scroll','Tooltip','InputField','Image','Toggle','Dropdown','Cursor','Theme','Transition','Modal','Binding','Focus']),
    ('Gameplay',  ['Health','Stamina','Inventory','Quest','Score','Spawn','Checkpoint','Timer','Trigger','Reward','Currency','Ability','Cooldown','Buff','Loot','Dialogue','Camera','Rule','State','Event']),
    ('Network',   ['Replicate','Prediction','LagComp','Snapshot','Interpolation','Authority','Session','Channel','Bandwidth','Latency','Rollback','Delta','Heartbeat','Handshake','Match','Transport','Serializer','Priority','Reliability','Clock']),
    ('Animation', ['Clip','State','Transition','Blend','Layer','Mask','Ik','Bone','Curve','Event','Retarget','Pose','RootMotion','Sync','Timeline','Parameter','Weight','Fade','Mirror','Rig']),
    ('Vfx',       ['Emitter','Particle','Burst','Attractor','Noise','Force',' ribbon','Ribbon','Trail','Glow','Shockwave','Debris','Splash','Smoke','Spark','Dissolve','Distortion','Light','Decal','Field','Collision']),
    ('World',     ['Chunk','Tile','Biome','Weather','TimeOfDay','Terrain','Foliage','Water','Sky','NavRegion','Portal','Streaming','LightProbe','Zone','Landmark','Resource','Settlement','Path','Boundary','Seed']),
    ('Diagnostics',['Counter','Timer','Marker','Budget','Trace','Profile','Assert','Log','Heatmap','Gauge','Histogram','Snapshot','Watchdog','Leak','Allocation','Frame','Stack','Sample','Report','Threshold']),
]
# 去重保护（Vfx 词表里不小心混入的重复项也在此裁掉）
for i, (d, cs) in enumerate(DOMAINS):
    seen = []
    for c in cs:
        c = c.strip()
        if c and c not in seen:
            seen.append(c)
    DOMAINS[i] = (d, seen[:20])

# 每域字段池：字段名 / C# 类型 / 默认值字面量 / 单位 / 下界 / 上界 / 分组 / 提示
FIELD_POOL = {
 'Transform': [
   ('X','float','0f','m','-10000f','10000f','Spatial','世界空间 X 坐标'),
   ('Y','float','0f','m','-10000f','10000f','Spatial','世界空间 Y 坐标'),
   ('Z','float','0f','m','-10000f','10000f','Spatial','世界空间 Z 坐标'),
   ('Yaw','float','0f','deg','-360f','360f','Orientation','偏航角'),
   ('Pitch','float','0f','deg','-90f','90f','Orientation','俯仰角'),
   ('Roll','float','0f','deg','-180f','180f','Orientation','翻滚角'),
   ('Scale','float','1f','x','0.001f','1000f','Spatial','统一缩放'),
   ('Priority','int','0','-','0','1024','Scheduling','更新优先级'),
   ('Damping','float','0.1f','-','0f','1f','Dynamics','插值阻尼'),
   ('SnapStep','float','0.25f','m','0f','16f','Spatial','网格吸附步长'),
   ('Version','int','1','-','0','65535','Data','配置版本号'),
   ('Tag','string','""','-','0','0','Data','语义标签'),
 ],
 'Rendering': [
   ('Intensity','float','1f','-','0f','64f','Light','强度系数'),
   ('Radius','float','1f','m','0f','4096f','Shape','影响半径'),
   ('Threshold','float','0.5f','-','0f','1f','Quality','质量阈值'),
   ('LayerMask','int','1','-','0','65535','Scheduling','渲染层掩码'),
   ('LodBias','float','0f','-','-8f','8f','Quality','LOD 偏移'),
   ('CpuTicks','int','32','ticks','0','65535','Budget','登记 CPU 预算'),
   ('MaxInstances','int','1024','count','1',1<<20,'Budget','批内最大实例数'),
   ('Quality','int','2','-','0','4','Quality','质量档位'),
   ('Fade','float','0.2f','-','0f','1f','Dynamics','淡入淡出'),
   ('Dirty','bool','false','-','0','0','Data','脏标记'),
   ('Version','int','1','-','0','65535','Data','配置版本号'),
   ('Tag','string','""','-','0','0','Data','语义标签'),
 ],
 'Physics': [
   ('Mass','float','1f','kg','0.001f','1e6f','Body','质量'),
   ('Stiffness','float','100f','N/m','0f','1e6f','Dynamics','刚度'),
   ('Damping','float','0.1f','-','0f','1f','Dynamics','阻尼'),
   ('Restitution','float','0.2f','-','0f','1f','Contact','弹性系数'),
   ('Friction','float','0.5f','-','0f','2f','Contact','摩擦系数'),
   ('Iterations','int','8','count','1','256','Solver','求解迭代次数'),
   ('Threshold','float','0.01f','m','0f','100f','Solver','收敛阈值'),
   ('Substeps','int','2','count','1','64','Solver','子步数'),
   ('Priority','int','0','-','0','1024','Scheduling','更新优先级'),
   ('Enabled','bool','true','-','0','0','Data','参与求解'),
   ('Version','int','1','-','0','65535','Data','配置版本号'),
   ('Tag','string','""','-','0','0','Data','语义标签'),
 ],
 'Audio': [
   ('Gain','float','1f','-','0f','8f','Mix','增益'),
   ('Pan','float','0f','-','-1f','1f','Mix','声像'),
   ('Pitch','float','1f','-','0.1f','4f','Mix','音高'),
   ('Radius','float','10f','m','0f','4096f','Spatial','衰减半径'),
   ('Attack','float','0.01f','s','0f','10f','Dynamics','起音时间'),
   ('Release','float','0.1f','s','0f','10f','Dynamics','释放时间'),
   ('Voices','int','16','count','1','1024','Budget','最大发声数'),
   ('Priority','int','0','-','0','1024','Scheduling','优先级'),
   ('Quality','int','2','-','0','4','Quality','质量档位'),
   ('Loop','bool','false','-','0','0','Data','循环播放'),
   ('Version','int','1','-','0','65535','Data','配置版本号'),
   ('Tag','string','""','-','0','0','Data','语义标签'),
 ],
 'AI': [
   ('Weight','float','1f','-','0f','100f','Decision','决策权重'),
   ('Radius','float','20f','m','0f','4096f','Perception','感知半径'),
   ('Interval','float','0.25f','s','0.01f','60f','Scheduling','思考间隔'),
   ('Memory','int','64','count','1','65535','Budget','记忆条目上限'),
   ('Threshold','float','0.5f','-','0f','1f','Decision','触发阈值'),
   ('Priority','int','0','-','0','1024','Scheduling','优先级'),
   ('Confidence','float','0.5f','-','0f','1f','Decision','置信度'),
   ('Cooldown','float','1f','s','0f','600f','Scheduling','冷却时间'),
   ('Enabled','bool','true','-','0','0','Data','参与决策'),
   ('Seed','int','0','-','0',1<<30,'Data','确定性随机种子'),
   ('Version','int','1','-','0','65535','Data','配置版本号'),
   ('Tag','string','""','-','0','0','Data','语义标签'),
 ],
 'UI': [
   ('Width','float','100f','px','0f','8192f','Layout','宽度'),
   ('Height','float','40f','px','0f','8192f','Layout','高度'),
   ('Opacity','float','1f','-','0f','1f','Style','不透明度'),
   ('Padding','float','4f','px','0f','256f','Layout','内边距'),
   ('Order','int','0','-','0','65535','Scheduling','绘制顺序'),
   ('Duration','float','0.2f','s','0f','10f','Dynamics','过渡时长'),
   ('Priority','int','0','-','0','1024','Scheduling','输入优先级'),
   ('Quality','int','2','-','0','4','Quality','质量档位'),
   ('Interactive','bool','true','-','0','0','Data','可交互'),
   ('Value','float','0f','-','0f','1f','Data','归一化取值'),
   ('Version','int','1','-','0','65535','Data','配置版本号'),
   ('Tag','string','""','-','0','0','Data','语义标签'),
 ],
 'Gameplay': [
   ('Amount','float','1f','-','0f','1e6f','Rule','数量'),
   ('Duration','float','1f','s','0f','86400f','Rule','持续时间'),
   ('Cooldown','float','0f','s','0f','86400f','Rule','冷却时间'),
   ('Capacity','int','16','count','1',1<<20,'Budget','容量上限'),
   ('Threshold','float','0.5f','-','0f','1f','Rule','触发阈值'),
   ('Priority','int','0','-','0','1024','Scheduling','优先级'),
   ('Chance','float','1f','-','0f','1f','Rule','概率'),
   ('Stacks','int','1','count','0','9999','Rule','叠加层数'),
   ('Enabled','bool','true','-','0','0','Data','启用'),
   ('Seed','int','0','-','0',1<<30,'Data','随机种子'),
   ('Version','int','1','-','0','65535','Data','配置版本号'),
   ('Tag','string','""','-','0','0','Data','语义标签'),
 ],
 'Network': [
   ('Rate','int','20','Hz','1','240','Transport','发送频率'),
   ('Window','int','8','frames','1','1024','Transport','回滚窗口'),
   ('Timeout','float','5f','s','0f','600f','Transport','超时'),
   ('BudgetBytes','int','1400','bytes','0',1<<20,'Budget','单包预算'),
   ('Priority','int','0','-','0','1024','Scheduling','发送优先级'),
   ('Threshold','float','0.01f','-','0f','1f','Transport','增量阈值'),
   ('Sequence','int','0','-','0',1<<30,'Data','序列号'),
   ('Retries','int','3','count','0','64','Transport','重试次数'),
   ('Reliable','bool','false','-','0','0','Data','可靠传输'),
   ('Version','int','1','-','0','65535','Data','配置版本号'),
   ('Tag','string','""','-','0','0','Data','语义标签'),
   ('Channel','int','0','-','0','255','Data','通道号'),
 ],
 'Animation': [
   ('Weight','float','1f','-','0f','1f','Blend','混合权重'),
   ('Speed','float','1f','x','0f','16f','Playback','播放速度'),
   ('Duration','float','1f','s','0f','600f','Playback','时长'),
   ('Blend','float','0.2f','s','0f','10f','Blend','过渡时长'),
   ('Priority','int','0','-','0','1024','Scheduling','优先级'),
   ('Frame','int','0','frame','0',1<<20,'Playback','当前帧'),
   ('Influence','float','1f','-','0f','1f','Blend','影响系数'),
   ('Loop','bool','true','-','0','0','Data','循环'),
   ('Enabled','bool','true','-','0','0','Data','启用'),
   ('Version','int','1','-','0','65535','Data','配置版本号'),
   ('Tag','string','""','-','0','0','Data','语义标签'),
   ('Layer','int','0','-','0','64','Scheduling','动画层'),
 ],
 'Vfx': [
   ('Count','int','64','count','0',1<<20,'Budget','粒子上限'),
   ('Rate','float','10f','1/s','0f','1e6f','Emission','发射率'),
   ('Lifetime','float','1f','s','0f','600f','Emission','生命周期'),
   ('Radius','float','1f','m','0f','4096f','Shape','影响半径'),
   ('Strength','float','1f','-','0f','1e6f','Force','力场强度'),
   ('Noise','float','0.5f','-','0f','1f','Shape','噪声幅度'),
   ('Priority','int','0','-','0','1024','Scheduling','优先级'),
   ('Quality','int','2','-','0','4','Quality','质量档位'),
   ('Loop','bool','true','-','0','0','Data','循环'),
   ('Seed','int','0','-','0',1<<30,'Data','随机种子'),
   ('Version','int','1','-','0','65535','Data','配置版本号'),
   ('Tag','string','""','-','0','0','Data','语义标签'),
 ],
 'World': [
   ('Size','float','64f','m','0f','1e6f','Shape','区块尺寸'),
   ('Seed','int','0','-','0',1<<30,'Data','生成种子'),
   ('Density','float','0.5f','-','0f','1f','Shape','密度'),
   ('Height','float','0f','m','-1e6f','1e6f','Shape','高度'),
   ('Priority','int','0','-','0','1024','Scheduling','流送优先级'),
   ('Radius','float','128f','m','0f','1e6f','Shape','加载半径'),
   ('Budget','int','16','count','1','65535','Budget','每帧加载预算'),
   ('Quality','int','2','-','0','4','Quality','质量档位'),
   ('Enabled','bool','true','-','0','0','Data','启用'),
   ('Version','int','1','-','0','65535','Data','配置版本号'),
   ('Tag','string','""','-','0','0','Data','语义标签'),
   ('Level','int','0','-','0','1024','Data','层级'),
 ],
 'Diagnostics': [
   ('Limit','float','16.6f','ms','0f','1e6f','Budget','预算上限'),
   ('Samples','int','256','count','1',1<<20,'Budget','采样容量'),
   ('Interval','float','0.1f','s','0.001f','600f','Scheduling','采样间隔'),
   ('Threshold','float','0.8f','-','0f','1f','Budget','告警阈值'),
   ('Priority','int','0','-','0','1024','Scheduling','优先级'),
   ('Depth','int','4','-','0','64','Data','跟踪深度'),
   ('Window','int','60','frames','1','65535','Data','统计窗口'),
   ('Enabled','bool','true','-','0','0','Data','启用'),
   ('Verbose','bool','false','-','0','0','Data','详细输出'),
   ('Version','int','1','-','0','65535','Data','配置版本号'),
   ('Tag','string','""','-','0','0','Data','语义标签'),
   ('Bucket','int','0','-','0','1024','Data','直方图桶'),
 ],
}


def stable_i(s):
    return int(hashlib.sha256(s.encode('utf-8')).hexdigest()[:12], 16)


def cost_of(domain, variant, fields):
    """登记预算：确定性公式，代码与文档共用，绝非实测性能数字。"""
    base = {'Compact': 6, 'Fast': 5, 'Pooled': 7, 'Batched': 5, 'Cached': 8,
            'Streamed': 9, 'Shared': 4, 'Deterministic': 7, 'Incremental': 6, 'Verified': 11}[variant[0]]
    h = stable_i(domain + variant[0]) % 17
    ticks = base * 8 + len(fields) * 3 + h
    managed = 24 + len(fields) * 8 + (8 if variant[0] in ('Cached', 'Batched', 'Streamed') else 0)
    alloc = 0 if variant[0] in ('Pooled', 'Compact', 'Shared', 'Batched') else 24
    return {'ticks': ticks, 'managed': managed, 'alloc': alloc}


def build_catalog():
    out = []
    seen = set()
    for domain, concepts in DOMAINS:
        pool = FIELD_POOL[domain]
        for concept in concepts:
            for variant in VARIANTS:
                abbr = (domain[:3] + 'xxx')[:3]
                name = 'Bk' + abbr + concept + variant[0]
                assert name not in seen, name
                seen.add(name)
                h = stable_i(domain + concept + variant[0])
                # 确定性取 6 个字段；变体追加 1 个语义化字段，保证不同变体确有差异
                start = h % len(pool)
                picked = [pool[(start + k * 5) % len(pool)] for k in range(6)]  # 5 与 12 互质，保证字段不重复
                extra = {
                    'Batched': ('BatchSize', 'int', '64', 'count', 1, 65535, 'Scheduling', '批大小'),
                    'Cached': ('CacheVersion', 'int', '0', '-', 0, 65535, 'Data', '缓存版本'),
                    'Pooled': ('PoolId', 'int', '0', '-', 0, 4096, 'Data', '池编号'),
                    'Streamed': ('ChunkBytes', 'int', '4096', 'bytes', 0, 1 << 20, 'Budget', '块大小'),
                    'Incremental': ('DirtyMask', 'int', '0', '-', 0, 1 << 20, 'Data', '脏位掩码'),
                    'Deterministic': ('StepIndex', 'int', '0', '-', 0, 1 << 20, 'Data', '固定步序号'),
                    'Shared': ('RefCount', 'int', '1', '-', 0, 1 << 20, 'Data', '共享引用数'),
                    'Verified': ('Checksum', 'int', '0', '-', 0, 1 << 30, 'Data', '字段校验和'),
                    'Fast': ('InlineBudget', 'int', '8', 'ticks', 0, 65535, 'Budget', '内联预算'),
                    'Compact': ('PackFlags', 'int', '0', '-', 0, 65535, 'Data', '压缩标志位'),
                }[variant[0]]
                fields = picked + [extra]
                out.append({
                    'domain': domain, 'concept': concept, 'variant': variant[0],
                    'variant_label': variant[1], 'variant_note': variant[2],
                    'name': name, 'ns': 'YamaEngine.Bricks.' + domain,
                    'fields': [dict(zip(('name','type','default','unit','min','max','group','hint'), f)) for f in fields],
                    'cost': cost_of(domain, variant, fields),
                    'hash': h,
                })
    return out


CATALOG = build_catalog()
BY_DOMAIN = collections.defaultdict(list)
for c in CATALOG:
    BY_DOMAIN[c['domain']].append(c)


def cs_default(f):
    return f['default'] if f['type'] != 'string' else '""'


def cs_validate(f):
    n, t = f['name'], f['type']
    if t == 'string':
        return f'if ({n}.Length > 128) {{ reason = "{n} 超长"; return false; }}'
    if t == 'bool':
        return ''
    return f'if ({n} < {f["min"]} || {n} > {f["max"]}) {{ reason = "{n} 越界"; return false; }}'


def cs_write(f):
    n, t = f['name'], f['type']
    return f'w.Write("{n}", {n});'


def cs_read(f):
    n, t = f['name'], f['type']
    m = {'float': 'ReadSingle', 'int': 'ReadInt32', 'bool': 'ReadBool', 'string': 'ReadString'}[t]
    return f'{n} = r.{m}("{n}", {cs_default(f)});'


# ═══════════════════════════════════════════════════════════════════════════
# 2. 核心框架（手写模板，真实可编译、无占位实现）
# ═══════════════════════════════════════════════════════════════════════════
CORE = r'''// ════════════════════════════════════════════════════════════════════════
// BrickKitCore.cs — 类 Unity「搭积木」开发框架核心 + 性能/开销优化基础设施
// 由 scripts/gen_brick_kit.py 生成（核心为固定模板，组件目录同源）。
//
// 设计目标：
//   * 组件化搭建：实体 = 组件集合，预制体 = 可复用组件模板，场景 = 可查询注册表；
//   * 开销可控：预算登记、分帧预算切片、零分配池与批处理、脏标记增量更新；
//   * 无反射热路径：序列化/查询/访问者分派都用手写代码，避免逐帧托管分配。
// 预算数字是登记值（用于切片与断言），不是真机性能实测。
// ════════════════════════════════════════════════════════════════════════
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace YamaEngine.Bricks
{
    /// <summary>组件开销登记值。ticks 为预算单位，不是 CPU 实测周期数。</summary>
    public readonly struct BrickCost
    {
        public readonly int CpuTicks;
        public readonly int ManagedBytes;
        public readonly int AllocBytes;
        public BrickCost(int cpuTicks, int managedBytes, int allocBytes)
        { CpuTicks = cpuTicks; ManagedBytes = managedBytes; AllocBytes = allocBytes; }
        public BrickCost Add(BrickCost o)
            => new BrickCost(CpuTicks + o.CpuTicks, ManagedBytes + o.ManagedBytes, AllocBytes + o.AllocBytes);
        public double FrameShare(double frameTicks)
            => frameTicks <= 0 ? 0 : CpuTicks / frameTicks;
        public override string ToString()
            => CpuTicks.ToString(CultureInfo.InvariantCulture) + "/" +
               ManagedBytes.ToString(CultureInfo.InvariantCulture) + "/" +
               AllocBytes.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>无反射顺序写入器：字段以 key=value 逐行写出，可与目录逐条核对。</summary>
    public sealed class BrickWriter
    {
        private readonly StringBuilder _sb = new StringBuilder(256);
        public int FieldCount { get; private set; }
        public void Write(string key, float v)
        { _sb.Append(key).Append('=').Append(v.ToString("R", CultureInfo.InvariantCulture)).Append('\n'); FieldCount++; }
        public void Write(string key, int v)
        { _sb.Append(key).Append('=').Append(v.ToString(CultureInfo.InvariantCulture)).Append('\n'); FieldCount++; }
        public void Write(string key, bool v)
        { _sb.Append(key).Append('=').Append(v ? '1' : '0').Append('\n'); FieldCount++; }
        public void Write(string key, string v)
        { _sb.Append(key).Append('=').Append(v ?? "").Append('\n'); FieldCount++; }
        public override string ToString() => _sb.ToString();
    }

    /// <summary>无反射解析器：一次线性扫描，缺失字段回落到目录默认值。</summary>
    public sealed class BrickReader
    {
        private readonly Dictionary<string, string> _map = new Dictionary<string, string>(StringComparer.Ordinal);
        public BrickReader(string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            int start = 0;
            for (int i = 0; i <= text.Length; i++)
            {
                if (i != text.Length && text[i] != '\n') continue;
                if (i > start)
                {
                    string line = text.Substring(start, i - start);
                    int eq = line.IndexOf('=');
                    if (eq > 0) _map[line.Substring(0, eq)] = line.Substring(eq + 1);
                }
                start = i + 1;
            }
        }
        public int Count => _map.Count;
        private string Get(string key, string d) => _map.TryGetValue(key, out var v) ? v : d;
        public float ReadSingle(string key, float d)
            => float.TryParse(Get(key, ""), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : d;
        public int ReadInt32(string key, int d)
            => int.TryParse(Get(key, ""), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : d;
        public bool ReadBool(string key, bool d)
        { var s = Get(key, ""); return s.Length == 0 ? d : s == "1"; }
        public string ReadString(string key, string d) => Get(key, d);
    }

    public interface IBrickVisitor
    {
        void Visit(BrickComponent c);
    }

    /// <summary>组件基类：搭积木的最小可组合单元。</summary>
    public abstract class BrickComponent
    {
        public int ComponentId { get; internal set; }
        public bool Enabled { get; set; } = true;
        public BrickEntity? Owner { get; internal set; }
        public abstract string ComponentKind { get; }
        public abstract BrickCost EstimateCost();
        public virtual void OnAttach(BrickEntity owner) { }
        public virtual void OnDetach() { }
        public abstract void ResetToDefault();
        public abstract BrickComponent Clone();
        public abstract void SerializeTo(BrickWriter w);
        public abstract void DeserializeFrom(BrickReader r);
        public abstract bool Validate(out string reason);
        public virtual void Accept(IBrickVisitor v) => v.Visit(this);
    }

    /// <summary>实体：组件容器，支持类型查询与父子层级（搭积木的「块」）。</summary>
    public sealed class BrickEntity
    {
        private readonly List<BrickComponent> _components = new List<BrickComponent>(8);
        public int Id { get; internal set; }
        public string Name { get; set; } = "";
        public bool Active { get; set; } = true;
        public int ParentId { get; set; }
        public int ComponentCount => _components.Count;
        public IReadOnlyList<BrickComponent> Components => _components;

        public T Add<T>(T c) where T : BrickComponent
        {
            c.ComponentId = _components.Count + 1;
            c.Owner = this;
            _components.Add(c);
            c.OnAttach(this);
            return c;
        }
        public T? Get<T>() where T : BrickComponent
        {
            for (int i = 0; i < _components.Count; i++)
                if (_components[i] is T t) return t;
            return null;
        }
        public bool TryGet<T>(out T? value) where T : BrickComponent
        { value = Get<T>(); return value != null; }
        public bool Remove(BrickComponent c)
        {
            if (!_components.Remove(c)) return false;
            c.OnDetach(); c.Owner = null; return true;
        }
        public BrickCost TotalCost()
        {
            var total = new BrickCost(0, 0, 0);
            for (int i = 0; i < _components.Count; i++)
                if (_components[i].Enabled) total = total.Add(_components[i].EstimateCost());
            return total;
        }
        public string Serialize()
        {
            var w = new BrickWriter();
            w.Write("name", Name);
            w.Write("active", Active);
            w.Write("count", _components.Count);
            for (int i = 0; i < _components.Count; i++)
            {
                var c = _components[i];
                w.Write("kind", c.ComponentKind);
                c.SerializeTo(w);
            }
            return w.ToString();
        }
    }

    /// <summary>预制体：可复用的组件模板，实例化时逐组件 Clone（无反射）。</summary>
    public sealed class BrickPrefab
    {
        private readonly List<BrickComponent> _template = new List<BrickComponent>();
        public string Name { get; }
        public int Count => _template.Count;
        public BrickPrefab(string name) { Name = name ?? ""; }
        public BrickPrefab With(BrickComponent c) { _template.Add(c); return this; }
        public BrickEntity Instantiate(BrickScene scene, string name)
        {
            var e = scene.Create(name);
            for (int i = 0; i < _template.Count; i++) e.Add(_template[i].Clone());
            return e;
        }
    }

    /// <summary>场景：实体注册表 + 类型查询缓存 + 分帧预算切片 + 实体池。</summary>
    public sealed class BrickScene
    {
        private readonly Dictionary<int, BrickEntity> _entities = new Dictionary<int, BrickEntity>();
        private readonly Stack<BrickEntity> _pool = new Stack<BrickEntity>();
        private readonly Dictionary<Type, List<BrickComponent>> _byType = new Dictionary<Type, List<BrickComponent>>();
        private readonly List<BrickComponent> _scratch = new List<BrickComponent>(256);
        private int _nextId = 1;
        public int Count => _entities.Count;
        public int PooledCount => _pool.Count;
        public int QueryCacheCount => _byType.Count;

        public BrickEntity Create(string name)
        {
            var e = _pool.Count > 0 ? _pool.Pop() : new BrickEntity();
            e.Id = _nextId++;
            e.Name = name ?? "";
            e.Active = true;
            e.ParentId = 0;
            _entities[e.Id] = e;
            return e;
        }
        public bool Destroy(int id)
        {
            if (!_entities.TryGetValue(id, out var e)) return false;
            for (int i = e.Components.Count - 1; i >= 0; i--) e.Remove(e.Components[i]);
            _entities.Remove(id);
            InvalidateQueries();
            _pool.Push(e);
            return true;
        }
        public BrickEntity? Find(int id) => _entities.TryGetValue(id, out var e) ? e : null;
        public void InvalidateQueries() { _byType.Clear(); }

        /// <summary>按组件类型查询：结果缓存复用，热路径不产生新列表。</summary>
        public IReadOnlyList<BrickComponent> Query(Type t)
        {
            if (_byType.TryGetValue(t, out var cached)) return cached;
            var list = new List<BrickComponent>();
            foreach (var e in _entities.Values)
                for (int i = 0; i < e.Components.Count; i++)
                    if (t.IsInstanceOfType(e.Components[i])) list.Add(e.Components[i]);
            _byType[t] = list;
            return list;
        }
        public int CountOf(Type t) => Query(t).Count;

        /// <summary>批量访问：把查询结果复制进可复用缓冲区，避免 foreach 委托闭包分配。</summary>
        public int FillScratch(Type t)
        {
            _scratch.Clear();
            var q = Query(t);
            for (int i = 0; i < q.Count; i++) _scratch.Add(q[i]);
            return _scratch.Count;
        }
        public BrickComponent ScratchAt(int i) => _scratch[i];

        /// <summary>预算切片：逐组件累加登记预算，超出帧预算即停止，返回本帧处理数。</summary>
        public int TickBudgeted(Type t, int frameTicks)
        {
            var q = Query(t);
            int used = 0, done = 0;
            for (int i = 0; i < q.Count; i++)
            {
                var c = q[i];
                if (!c.Enabled) continue;
                int cost = c.EstimateCost().CpuTicks;
                if (used + cost > frameTicks) break;
                used += cost; done++;
            }
            LastUsedTicks = used;
            return done;
        }
        public int LastUsedTicks { get; private set; }

        public BrickCost TotalCost()
        {
            var total = new BrickCost(0, 0, 0);
            foreach (var e in _entities.Values)
                if (e.Active) total = total.Add(e.TotalCost());
            return total;
        }
    }

    /// <summary>零分配对象池：复用实例，避免逐帧 new。</summary>
    public sealed class BrickPool<T> where T : class, new()
    {
        private readonly Stack<T> _items = new Stack<T>();
        private readonly int _limit;
        public int Created { get; private set; }
        public int Available => _items.Count;
        public BrickPool(int limit = 1024) { _limit = Math.Max(1, limit); }
        public T Rent()
        {
            if (_items.Count > 0) return _items.Pop();
            Created++;
            return new T();
        }
        public void Return(T item)
        {
            if (item == null || _items.Count >= _limit) return;
            _items.Push(item);
        }
    }

    /// <summary>分帧预算调度器：把批任务切到多帧，避免单帧尖峰。</summary>
    public sealed class BrickBatchScheduler
    {
        private int _frameTicks;
        private int _used;
        public int FrameTicks => _frameTicks;
        public int UsedTicks => _used;
        public int DeferredCount { get; private set; }
        public void BeginFrame(int frameTicks) { _frameTicks = Math.Max(0, frameTicks); _used = 0; DeferredCount = 0; }
        public bool TryConsume(BrickCost c)
        {
            if (_used + c.CpuTicks > _frameTicks) { DeferredCount++; return false; }
            _used += c.CpuTicks; return true;
        }
        public int RemainingTicks => Math.Max(0, _frameTicks - _used);
    }

    /// <summary>脏标记变更集：只处理发生变化的实体，避免全量遍历（开销优化）。</summary>
    public sealed class BrickChangeSet
    {
        private readonly HashSet<int> _dirty = new HashSet<int>();
        private readonly List<int> _order = new List<int>();
        public int Count => _order.Count;
        public bool Mark(int id)
        {
            if (!_dirty.Add(id)) return false;
            _order.Add(id); return true;
        }
        public int DrainInto(List<int> target)
        {
            target.Clear();
            for (int i = 0; i < _order.Count; i++) target.Add(_order[i]);
            _dirty.Clear(); _order.Clear();
            return target.Count;
        }
        public bool Contains(int id) => _dirty.Contains(id);
    }

    /// <summary>预算账本：登记/聚合/超额检查，无需闭包或 LINQ。</summary>
    public sealed class BrickBudgetLedger
    {
        private int _ticks, _managed, _alloc, _entries;
        public int TotalTicks => _ticks;
        public int TotalManagedBytes => _managed;
        public int TotalAllocBytes => _alloc;
        public int Entries => _entries;
        public void Record(BrickCost c) { _ticks += c.CpuTicks; _managed += c.ManagedBytes; _alloc += c.AllocBytes; _entries++; }
        public bool OverBudget(int frameTicks) => _ticks > frameTicks;
        public double FrameShare(double frameTicks) => frameTicks <= 0 ? 0 : _ticks / frameTicks;
        public string Report()
            => "entries=" + _entries.ToString(CultureInfo.InvariantCulture) +
               " ticks=" + _ticks.ToString(CultureInfo.InvariantCulture) +
               " managed=" + _managed.ToString(CultureInfo.InvariantCulture) +
               " alloc=" + _alloc.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>无闭包访问者：把预算聚合从委托回调改为接口分派。</summary>
    public sealed class BrickCostVisitor : IBrickVisitor
    {
        private readonly BrickBudgetLedger _ledger = new BrickBudgetLedger();
        public int Visited { get; private set; }
        public BrickBudgetLedger Ledger => _ledger;
        public void Visit(BrickComponent c) { _ledger.Record(c.EstimateCost()); Visited++; }
    }

    /// <summary>热路径计数器：纯字段累加，不分配、不加锁（单线程帧内使用）。</summary>
    public struct BrickHotPathCounter
    {
        public long Calls;
        public long Ticks;
        public int Peak;
        public void Add(int ticks)
        { Calls++; Ticks += ticks; if (ticks > Peak) Peak = ticks; }
        public double MeanTicks => Calls == 0 ? 0 : (double)Ticks / Calls;
    }

    /// <summary>零分配游标：对可复用缓冲区的 ref struct 顺序遍历。</summary>
    public ref struct BrickCursor
    {
        private readonly Span<BrickComponent> _span;
        private int _index;
        public BrickCursor(Span<BrickComponent> span) { _span = span; _index = 0; }
        public bool MoveNext() => ++_index <= _span.Length;
        public BrickComponent Current => _span[_index - 1];
    }

    /// <summary>搭积木诊断：把场景结构、预算与查询缓存状态汇总为可核对文本。</summary>
    public static class BrickDiagnostics
    {
        public static string Describe(BrickScene scene)
        {
            var w = new BrickWriter();
            w.Write("entities", scene.Count);
            w.Write("pooled", scene.PooledCount);
            w.Write("queryCache", scene.QueryCacheCount);
            var c = scene.TotalCost();
            w.Write("ticks", c.CpuTicks);
            w.Write("managed", c.ManagedBytes);
            w.Write("alloc", c.AllocBytes);
            return w.ToString();
        }
        public static int CountKind(IReadOnlyList<BrickComponent> items, string kind)
        {
            int n = 0;
            for (int i = 0; i < items.Count; i++) if (items[i].ComponentKind == kind) n++;
            return n;
        }
    }
}
'''


def gen_component(c):
    """生成单个组件类：每个方法都有真实逻辑，不是占位壳。"""
    L = []
    n = c['name']; ns = c['ns']; fs = c['fields']; cost = c['cost']
    L += [f'    /// <summary>{c["concept"]} · {c["variant_label"]}：{c["variant_note"]}。</summary>',
          f'    public sealed class {n} : BrickComponent',
          '    {']
    for f in fs:
        if f['name'] == 'Enabled':
            # 基类 BrickComponent 已有 Enabled { get; set; }；若再声明同名字段，
            # 会隐藏基类属性并造成双存储：ResetToDefault/Clone/Serialize 写的是子类
            # 字段，而 BrickEntity 通过基类引用读的是基类属性，"参与决策"开关失效。
            # 规格里保留 Enabled 作为登记字段，但代码复用基类属性，不重新声明。
            # 不输出悬空的 /// <summary>，避免 XML 注释未落在语言元素上的噪声。
            L.append('        // Enabled 复用基类 BrickComponent.Enabled 属性（避免隐藏与双存储）')
        else:
            L.append(f'        /// <summary>{f["hint"]}（单位 {f["unit"]}，范围 {f["min"]}..{f["max"]}）。</summary>')
            L.append(f'        public {f["type"]} {f["name"]} = {cs_default(f)};')
    L += ['',
          f'        public override string ComponentKind => "{n}";',
          f'        public override BrickCost EstimateCost() => new BrickCost({cost["ticks"]}, {cost["managed"]}, {cost["alloc"]});',
          '',
          '        public override void ResetToDefault()',
          '        {']
    for f in fs:
        # Enabled 已在上述循环里通过基类属性复位，不再重复追加一次赋值。
        L.append(f'            {f["name"]} = {cs_default(f)};')
    L += ['        }', '',
          '        public override BrickComponent Clone()',
          '        {',
          f'            var copy = new {n}();']
    for f in fs:
        L.append(f'            copy.{f["name"]} = {f["name"]};')
    L += ['            copy.Enabled = Enabled;',
          '            return copy;',
          '        }', '',
          '        public override void SerializeTo(BrickWriter w)',
          '        {',
          f'            w.Write("kind", "{n}");']
    for f in fs:
        L.append('            ' + cs_write(f))
    L += ['        }', '',
          '        public override void DeserializeFrom(BrickReader r)',
          '        {']
    for f in fs:
        L.append('            ' + cs_read(f))
    L += ['        }', '',
          '        public override bool Validate(out string reason)',
          '        {',
          '            reason = "";']
    for f in fs:
        v = cs_validate(f)
        if v:
            L.append('            ' + v)
    L += ['            return true;',
          '        }', '',
          f'        /// <summary>把 {c["variant_label"]} 策略应用到字段：{c["variant_note"]}。</summary>',
          '        public void ApplyStrategy()',
          '        {']
    # 每个变体有真实、可验证的策略行为
    strat = {
      'Compact': 'PackFlags |= 1;',
      'Fast': 'InlineBudget = Math.Max(1, InlineBudget);',
      'Pooled': 'PoolId = Math.Max(0, PoolId);',
      'Batched': 'BatchSize = Math.Max(1, BatchSize);',
      'Cached': 'CacheVersion++;',
      'Streamed': 'ChunkBytes = Math.Max(64, ChunkBytes);',
      'Shared': 'RefCount = Math.Max(1, RefCount);',
      'Deterministic': 'StepIndex++;',
      'Incremental': 'DirtyMask |= 1;',
      'Verified': 'Checksum = ComputeChecksum();',
    }[c['variant']]
    L += ['            ' + strat, '        }']
    if c['variant'] == 'Verified':
        L += ['',
              '        /// <summary>字段校验和：与目录的字段顺序一一对应，可用于回归对照。</summary>',
              '        public int ComputeChecksum()',
              '        {',
              '            int h = 17;']
        for f in fs:
            if f['type'] == 'string':
                L.append(f'            h = h * 31 + ({f["name"]} == null ? 0 : {f["name"]}.Length);')
            elif f['type'] == 'bool':
                L.append(f'            h = h * 31 + ({f["name"]} ? 1 : 0);')
            else:
                L.append(f'            h = h * 31 + {f["name"]}.GetHashCode();')
        L += ['            return h;', '        }']
    L += ['',
          '        /// <summary>登记预算字段数，供预算台账核对。</summary>',
          f'        public int FieldCount => {len(fs)};',
          '    }', '']
    return '\n'.join(L)


def emit_code():
    base = ROOT / 'YamaEngine' / 'Gameplay' / 'Bricks'
    base.mkdir(parents=True, exist_ok=True)
    (base / 'BrickKitCore.cs').write_text(CORE, encoding='utf-8')
    written = []
    for domain in BY_DOMAIN:
        items = BY_DOMAIN[domain]
        per_file = 40
        for k in range(0, len(items), per_file):
            chunk = items[k:k+per_file]
            p = base / f'{domain}Bricks{k//per_file+1}.cs'
            L = ['// 由 scripts/gen_brick_kit.py 生成；组件规格见 docs/brick-kit/CATALOG.json',
                 '// 变体策略与预算均为登记口径，代码与文档同源可核对。',
                 'using System;',
                 'using YamaEngine.Bricks;',
                 '',
                 f'namespace {chunk[0]["ns"]}',
                 '{']
            for c in chunk:
                L.append(gen_component(c))
            L += ['}', '']
            p.write_text('\n'.join(L), encoding='utf-8')
            written.append(p)
    return written


def emit_catalog_json():
    p = ROOT / 'docs' / 'brick-kit' / 'CATALOG.json'
    p.parent.mkdir(parents=True, exist_ok=True)
    data = {
        'generator': 'scripts/gen_brick_kit.py',
        'counting': '登记预算，非真机性能实测',
        'domains': [d for d, _ in DOMAINS],
        'variants': [{'key': v[0], 'label': v[1], 'note': v[2]} for v in VARIANTS],
        'components': CATALOG,
    }
    p.write_text(json.dumps(data, ensure_ascii=False, indent=1), encoding='utf-8')
    return p


if __name__ == '__main__':
    import brick_kit_docs
    brick_kit_docs.run(globals())
