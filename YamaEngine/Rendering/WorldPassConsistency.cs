// WorldPassConsistency.cs — 三张资源/接线表的交叉一致性审计与差异契约
//
// 背景：仓库里同时存在三张各自演进的"真相表"：
//   * WorldPipelineResourceLayout.Textures       —— 14 张真实分配的纹理规格
//   * WorldPassBindingTable.Passes               —— 9 个 Pass 的真实命令状态接线
//   * WorldRenderGraphResourceTable.Resources/Passes —— 13 个图资源与 9 组 Read/Write 声明
// 此前只在文档里以"两套口径"一句带过：11 个同名资源格式一致，但逐 Pass 的
// 读/写集合、访问类型从未交叉校验。结果是"分配 → 消费 → 图依赖"三方存在
// 隐性漂移：例如 SSAO 命令侧读 DepthBuffer_ZPre，图声明却读 DepthBuffer；
// UI 命令侧写 SceneColor_LDR，图声明却写 BackBuffer；两个 compute Pass 的 UAV
// 写在图声明里被记成 RenderTarget。图编译出的屏障与生命周期因此与真实命令不符。
//
// 本模块不擅自改动任何一张已稳定的表，而是把隐性漂移升级为**可验证的单一契约**：
//   * 审计器真实读取三张表，计算同名资源格式、绑定引用合法性、9 组 Pass 的
//     读/写集合差异与访问类型差异；
//   * WorldPassConsistencyContract 逐条登记全部已知差异（每条带原因），并附带
//     资源集合的期望分区；
//   * 任何未登记的新差异、已消失的旧条目、格式漂移、孤儿引用或集合分区变化
//     都会让 IsConsistent 变 false，从而被门禁与回归拦截。
//
// 口径：纯 CPU 静态分析，不改 RenderGraph 编译结果，不等于 GPU 出图或帧时间基线。
using System;
using System.Collections.Generic;
using System.Globalization;
using YamaEngine.RHI;

namespace YamaEngine.Rendering
{
    /// <summary>三方比对产生的差异类别。</summary>
    public enum WorldPassConsistencyCategory
    {
        /// <summary>绑定表计入读集合，图声明未读。</summary>
        ReadOnlyInBinding = 0,
        /// <summary>图声明读，绑定表未计入读集合。</summary>
        ReadOnlyInGraph = 1,
        /// <summary>绑定表计入写集合，图声明未写。</summary>
        WriteOnlyInBinding = 2,
        /// <summary>图声明写，绑定表未计入写集合。</summary>
        WriteOnlyInGraph = 3,
        /// <summary>共同声明的访问类型与命令侧推导口径不一致。</summary>
        AccessMismatch = 4,
        Count = 5
    }

    /// <summary>一条差异的唯一键（Pass + 类别 + 资源名）。</summary>
    public readonly struct WorldPassConsistencyKey : IEquatable<WorldPassConsistencyKey>
    {
        public readonly string Pass;
        public readonly WorldPassConsistencyCategory Category;
        public readonly string Resource;

        public WorldPassConsistencyKey(string pass, WorldPassConsistencyCategory category, string resource)
        {
            Pass = pass;
            Category = category;
            Resource = resource;
        }

        public bool Equals(WorldPassConsistencyKey other)
            => Category == other.Category &&
               string.Equals(Pass, other.Pass, StringComparison.Ordinal) &&
               string.Equals(Resource, other.Resource, StringComparison.Ordinal);
        public override bool Equals(object? obj) => obj is WorldPassConsistencyKey k && Equals(k);
        public override int GetHashCode()
            => HashCode.Combine(StringComparer.Ordinal.GetHashCode(Pass ?? ""),
                               (int)Category, StringComparer.Ordinal.GetHashCode(Resource ?? ""));
        public string Describe() => Pass + "|" + Category + "|" + Resource;
        public override string ToString() => Describe();
    }

    /// <summary>契约条目：差异键 + 为什么这是已知的、可接受的口径差异。</summary>
    public sealed class WorldPassConsistencyContractEntry
    {
        public WorldPassConsistencyKey Key;
        public string Reason = "";
        public string Describe() => Key.Describe() + " :: " + Reason;
    }

    /// <summary>
    /// 已知差异契约与资源集合分区期望。条目按 (Pass 顺序, 类别, 资源名) 排序，
    /// 便于与审计结果做确定性集合比对。
    /// </summary>
    public static class WorldPassConsistencyContract
    {
        private static WorldPassConsistencyContractEntry E(string pass,
            WorldPassConsistencyCategory category, string resource, string reason)
            => new()
            {
                Key = new WorldPassConsistencyKey(pass, category, resource),
                Reason = reason
            };

        /// <summary>布局表与图声明表的同名资源（格式必须逐项一致）。</summary>
        public static readonly string[] ExpectedSharedResources =
        {
            "DepthBuffer", "DepthBuffer_ZPre", "GeometryBuffer_Albedo",
            "GeometryBuffer_MotionVectors", "GeometryBuffer_Normal",
            "GeometryBuffer_Specular", "Lighting_Output", "SSAO_Output",
            "SceneColor_HDR", "SceneColor_LDR", "Translucency_Output"
        };
        /// <summary>仅布局表/绑定侧存在的瞬态后处理资源。</summary>
        public static readonly string[] ExpectedLayoutOnlyResources =
        {
            "PostProcess_Bloom", "PostProcess_HalfRes", "PostProcess_Temp"
        };
        /// <summary>仅图声明侧存在的逻辑/外部资源。</summary>
        public static readonly string[] ExpectedGraphOnlyResources =
        {
            "BackBuffer", "ShadowAtlas"
        };

        /// <summary>全部已知差异（23 条），每条带原因。</summary>
        public static readonly WorldPassConsistencyContractEntry[] Entries =
        {
            E("Z-Prepass", WorldPassConsistencyCategory.ReadOnlyInBinding, "DepthBuffer_ZPre",
              "纯深度 Pass 把 DSV 同时登记为读集合；图声明只写不读，属 DSV 双角色口径差异。"),
            E("Shadow Map", WorldPassConsistencyCategory.WriteOnlyInBinding, "DepthBuffer_ZPre",
              "级联阴影复用 ZPrepass 的深度 PSO 与 DSV，命令侧写回同一深度纹理；图声明走独立 ShadowAtlas。"),
            E("Shadow Map", WorldPassConsistencyCategory.WriteOnlyInGraph, "ShadowAtlas",
              "ShadowAtlas 是图侧逻辑阴影图集（2048² 固定尺寸），布局表未分配，命令侧以 DepthBuffer_ZPre 复用替代。"),
            E("GeometryBuffer", WorldPassConsistencyCategory.ReadOnlyInBinding, "DepthBuffer",
              "GBuffer 把主深度 DSV 计入读集合；图声明读的是 ZPrepass 深度，两者是不同深度资源口径。"),
            E("GeometryBuffer", WorldPassConsistencyCategory.ReadOnlyInGraph, "DepthBuffer_ZPre",
              "图声明 GBuffer 读 ZPrepass 深度做早期深度复用；命令侧只绑定主深度 DSV，未绑定该 SRV。"),
            E("SSAO", WorldPassConsistencyCategory.ReadOnlyInBinding, "DepthBuffer_ZPre",
              "SSAO compute 输入取 ZPrepass 深度（高精度 D32）；图声明取主深度 DepthBuffer。"),
            E("SSAO", WorldPassConsistencyCategory.ReadOnlyInGraph, "DepthBuffer",
              "图声明 SSAO 读取主深度；命令侧实际绑定 DepthBuffer_ZPre 作为 SRV。"),
            E("SSAO", WorldPassConsistencyCategory.AccessMismatch, "SSAO_Output",
              "图声明按默认 RenderTarget 写 SSAO_Output；命令侧是 compute UAV 写（应为 ShaderWrite），图编译屏障状态按 RT 处理。"),
            E("Deferred Lighting", WorldPassConsistencyCategory.ReadOnlyInBinding, "DepthBuffer",
              "延迟光照把主深度作为第 4 个 SRV；图声明未列该输入。"),
            E("Deferred Lighting", WorldPassConsistencyCategory.ReadOnlyInGraph, "GeometryBuffer_MotionVectors",
              "图声明为运动模糊/时序累积预留运动矢量输入；绑定表 5 个 SRV 已用满根签名表，暂未绑定。"),
            E("Deferred Lighting", WorldPassConsistencyCategory.ReadOnlyInGraph, "ShadowAtlas",
              "图声明光照读取阴影图集；绑定表当前 5 个 SRV 中无阴影输入，属未收敛的逻辑依赖。"),
            E("Deferred Lighting", WorldPassConsistencyCategory.AccessMismatch, "Lighting_Output",
              "图声明按默认 RenderTarget 写 Lighting_Output；命令侧是 compute UAV 写（应为 ShaderWrite），图编译屏障状态按 RT 处理。"),
            E("Forward Pass", WorldPassConsistencyCategory.WriteOnlyInBinding, "DepthBuffer",
              "前向 Pass 的 DSV 被计入写集合（OM 绑定口径）；图声明只把深度列为读，不写。"),
            E("Translucency", WorldPassConsistencyCategory.WriteOnlyInBinding, "DepthBuffer",
              "半透明 Pass 同样把只读 DSV 计入写集合；图声明不写深度。"),
            E("Post Process", WorldPassConsistencyCategory.ReadOnlyInBinding, "PostProcess_Bloom",
              "后处理链绑定 Bloom 中间纹理；这是布局表专有的瞬态资源，图声明表未收录。"),
            E("Post Process", WorldPassConsistencyCategory.ReadOnlyInBinding, "PostProcess_HalfRes",
              "后处理链绑定半分辨率中间纹理；布局表专有，图声明表未收录。"),
            E("Post Process", WorldPassConsistencyCategory.ReadOnlyInBinding, "PostProcess_Temp",
              "后处理链绑定临时中转纹理；布局表专有，图声明表未收录。"),
            E("Post Process", WorldPassConsistencyCategory.ReadOnlyInGraph, "GeometryBuffer_MotionVectors",
              "图声明为运动模糊读取运动矢量；绑定表的 4 个 SRV 是 HDR + 三张后处理中间纹理。"),
            E("Post Process", WorldPassConsistencyCategory.ReadOnlyInGraph, "Translucency_Output",
              "图声明后处理合成读取半透明输出；绑定表未列该 SRV。"),
            E("UI Composite", WorldPassConsistencyCategory.ReadOnlyInBinding, "Translucency_Output",
              "UI 合成命令侧把半透明输出作为 SRV；图声明读的是最终 LDR。"),
            E("UI Composite", WorldPassConsistencyCategory.ReadOnlyInGraph, "SceneColor_LDR",
              "图声明 UI 读 LDR 后写后台缓冲；命令侧把 LDR 作为 RTV 写入。"),
            E("UI Composite", WorldPassConsistencyCategory.WriteOnlyInBinding, "SceneColor_LDR",
              "UI 命令侧写 LDR 作为最终颜色目标；图声明把 BackBuffer 作为写目标。"),
            E("UI Composite", WorldPassConsistencyCategory.WriteOnlyInGraph, "BackBuffer",
              "BackBuffer 是图侧导入的外部呈现目标，布局表不分配；命令侧写到 SceneColor_LDR。"),
        };

        /// <summary>自检：键唯一、类别合法、原因非空。</summary>
        public static bool Validate(out string error)
        {
            var seen = new HashSet<WorldPassConsistencyKey>();
            foreach (var e in Entries)
            {
                if (!seen.Add(e.Key)) { error = "重复契约键: " + e.Key.Describe(); return false; }
                if ((int)e.Key.Category < 0 || (int)e.Key.Category >= (int)WorldPassConsistencyCategory.Count)
                { error = "非法类别: " + e.Key.Describe(); return false; }
                if (string.IsNullOrEmpty(e.Key.Pass) || string.IsNullOrEmpty(e.Key.Resource))
                { error = "契约键含空字段: " + e.Key.Describe(); return false; }
                if (string.IsNullOrWhiteSpace(e.Reason))
                { error = "契约条目缺少原因: " + e.Key.Describe(); return false; }
            }
            foreach (var arr in new[] { ExpectedSharedResources, ExpectedLayoutOnlyResources,
                                        ExpectedGraphOnlyResources })
            {
                var set = new HashSet<string>(StringComparer.Ordinal);
                foreach (var n in arr)
                    if (!set.Add(n)) { error = "期望集合内有重复资源名: " + n; return false; }
            }
            error = "";
            return true;
        }

        public static WorldPassConsistencyContractEntry? Find(WorldPassConsistencyKey key)
        {
            foreach (var e in Entries) if (e.Key.Equals(key)) return e;
            return null;
        }

        public static int CountByCategory(WorldPassConsistencyCategory category)
        {
            int n = 0;
            foreach (var e in Entries) if (e.Key.Category == category) n++;
            return n;
        }

        public static int CountByPass(string pass)
        {
            int n = 0;
            foreach (var e in Entries)
                if (string.Equals(e.Key.Pass, pass, StringComparison.Ordinal)) n++;
            return n;
        }
    }

    /// <summary>审计结果（不是性能测量，全部可复现、可序列化为文本）。</summary>
    public sealed class WorldPassConsistencyReport
    {
        public IReadOnlyList<WorldPassConsistencyKey> Divergences { get; internal set; } = Array.Empty<WorldPassConsistencyKey>();
        public IReadOnlyList<WorldPassConsistencyKey> UndeclaredDivergences { get; internal set; } = Array.Empty<WorldPassConsistencyKey>();
        public IReadOnlyList<WorldPassConsistencyKey> StaleContractEntries { get; internal set; } = Array.Empty<WorldPassConsistencyKey>();
        public IReadOnlyList<string> FormatMismatches { get; internal set; } = Array.Empty<string>();
        public IReadOnlyList<string> OrphanBindingResources { get; internal set; } = Array.Empty<string>();
        public IReadOnlyList<string> ResourceSetMismatches { get; internal set; } = Array.Empty<string>();
        public IReadOnlyList<string> SharedResources { get; internal set; } = Array.Empty<string>();
        public IReadOnlyList<string> LayoutOnlyResources { get; internal set; } = Array.Empty<string>();
        public IReadOnlyList<string> GraphOnlyResources { get; internal set; } = Array.Empty<string>();
        public int LayoutResourceCount { get; internal set; }
        public int GraphResourceCount { get; internal set; }
        public int BindingResourceCount { get; internal set; }
        public int MatchedPasses { get; internal set; }
        public int ExpectedPasses { get; internal set; }
        public int ContractCount { get; internal set; }
        public bool ContractValid { get; internal set; }

        /// <summary>门禁通过条件：契约完全匹配且所有结构性校验为零漂移。</summary>
        public bool IsConsistent => ContractValid &&
            UndeclaredDivergences.Count == 0 && StaleContractEntries.Count == 0 &&
            FormatMismatches.Count == 0 && OrphanBindingResources.Count == 0 &&
            ResourceSetMismatches.Count == 0 &&
            MatchedPasses == ExpectedPasses && ExpectedPasses > 0;

        public int GetCount(WorldPassConsistencyCategory category)
        {
            int n = 0;
            foreach (var k in Divergences) if (k.Category == category) n++;
            return n;
        }
        public int GetCountByPass(string pass)
        {
            int n = 0;
            foreach (var k in Divergences)
                if (string.Equals(k.Pass, pass, StringComparison.Ordinal)) n++;
            return n;
        }
        public bool Contains(WorldPassConsistencyKey key)
        {
            foreach (var k in Divergences) if (k.Equals(key)) return true;
            return false;
        }

        public string Describe()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("passConsistency(consistent=").Append(IsConsistent ? "True" : "False");
            sb.Append(" shared=").Append(SharedResources.Count.ToString(CultureInfo.InvariantCulture));
            sb.Append(" layoutOnly=").Append(LayoutOnlyResources.Count.ToString(CultureInfo.InvariantCulture));
            sb.Append(" graphOnly=").Append(GraphOnlyResources.Count.ToString(CultureInfo.InvariantCulture));
            sb.Append(" layout/graph/binding=")
              .Append(LayoutResourceCount.ToString(CultureInfo.InvariantCulture)).Append('/')
              .Append(GraphResourceCount.ToString(CultureInfo.InvariantCulture)).Append('/')
              .Append(BindingResourceCount.ToString(CultureInfo.InvariantCulture));
            sb.Append(" matched=").Append(MatchedPasses.ToString(CultureInfo.InvariantCulture))
              .Append('/').Append(ExpectedPasses.ToString(CultureInfo.InvariantCulture));
            sb.Append(" divergences=").Append(Divergences.Count.ToString(CultureInfo.InvariantCulture));
            sb.Append(" byCat=[");
            for (int i = 0; i < (int)WorldPassConsistencyCategory.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(GetCount((WorldPassConsistencyCategory)i).ToString(CultureInfo.InvariantCulture));
            }
            sb.Append("] contract=").Append(ContractCount.ToString(CultureInfo.InvariantCulture));
            sb.Append(" undeclared=").Append(UndeclaredDivergences.Count.ToString(CultureInfo.InvariantCulture));
            sb.Append(" stale=").Append(StaleContractEntries.Count.ToString(CultureInfo.InvariantCulture));
            sb.Append(" fmtMismatch=").Append(FormatMismatches.Count.ToString(CultureInfo.InvariantCulture));
            sb.Append(" orphan=").Append(OrphanBindingResources.Count.ToString(CultureInfo.InvariantCulture));
            sb.Append(" setMismatch=").Append(ResourceSetMismatches.Count.ToString(CultureInfo.InvariantCulture));
            sb.Append(")");
            return sb.ToString();
        }
    }

    /// <summary>
    /// 三方一致性审计器：真实读取三张声明表并交叉比对。纯 CPU 确定性，
    /// 不创建设备、不执行 RenderGraph、不改任何表。
    /// </summary>
    public static class WorldPassConsistencyAuditor
    {
        private static readonly StringComparer Ord = StringComparer.Ordinal;

        /// <summary>用内置契约审计。</summary>
        public static WorldPassConsistencyReport Audit()
            => Audit(WorldPassConsistencyContract.Entries);

        /// <summary>
        /// 用自定义契约审计（负向回归用：空契约会暴露全部未登记差异，
        /// 追加虚构条目会暴露陈旧条目）。
        /// </summary>
        public static WorldPassConsistencyReport Audit(
            IReadOnlyList<WorldPassConsistencyContractEntry> contract)
        {
            var report = new WorldPassConsistencyReport();
            if (contract == null) throw new ArgumentNullException(nameof(contract));
            report.ContractCount = contract.Count;
            report.ContractValid = ValidateContract(contract);

            var layout = WorldPipelineResourceLayout.Textures;
            var graph = WorldRenderGraphResourceTable.Resources;
            var bindings = WorldPassBindingTable.Passes;
            var declarations = WorldRenderGraphResourceTable.Passes;

            // ── 1. 三方资源名集合 ──
            var layoutNames = new SortedSet<string>(Ord);
            var layoutFormat = new Dictionary<string, RHIFormat>(Ord);
            foreach (var t in layout) { layoutNames.Add(t.Name); layoutFormat[t.Name] = t.Format; }
            var graphNames = new SortedSet<string>(Ord);
            var graphFormat = new Dictionary<string, RHIFormat>(Ord);
            foreach (var r in graph) { graphNames.Add(r.Name); graphFormat[r.Name] = r.Format; }
            var bindingNames = new SortedSet<string>(Ord);
            foreach (var b in bindings)
            {
                foreach (var n in b.RtvNames) bindingNames.Add(n);
                foreach (var n in b.SrvNames) bindingNames.Add(n);
                if (b.DsvName != null) bindingNames.Add(b.DsvName);
                if (b.UavName != null) bindingNames.Add(b.UavName);
            }
            report.LayoutResourceCount = layoutNames.Count;
            report.GraphResourceCount = graphNames.Count;
            report.BindingResourceCount = bindingNames.Count;

            var shared = new List<string>();
            foreach (var n in layoutNames) if (graphNames.Contains(n)) shared.Add(n);
            var layoutOnly = new List<string>();
            foreach (var n in layoutNames) if (!graphNames.Contains(n)) layoutOnly.Add(n);
            var graphOnly = new List<string>();
            foreach (var n in graphNames) if (!layoutNames.Contains(n)) graphOnly.Add(n);
            // layoutNames / graphNames 都是 SortedSet，以上三份天然有序，无需再排序。
            report.SharedResources = shared.ToArray();
            report.LayoutOnlyResources = layoutOnly.ToArray();
            report.GraphOnlyResources = graphOnly.ToArray();

            var setMismatches = new List<string>();
            CompareSet("Shared", shared, WorldPassConsistencyContract.ExpectedSharedResources, setMismatches);
            CompareSet("LayoutOnly", layoutOnly, WorldPassConsistencyContract.ExpectedLayoutOnlyResources, setMismatches);
            CompareSet("GraphOnly", graphOnly, WorldPassConsistencyContract.ExpectedGraphOnlyResources, setMismatches);
            report.ResourceSetMismatches = setMismatches.ToArray();

            // ── 2. 同名资源格式一致性与绑定引用合法性 ──
            var fmtMismatches = new List<string>();
            foreach (var n in shared)
                if (layoutFormat[n] != graphFormat[n])
                    fmtMismatches.Add(n + ": layout=" + layoutFormat[n] + " graph=" + graphFormat[n]);
            fmtMismatches.Sort(Ord);
            report.FormatMismatches = fmtMismatches.ToArray();

            var orphans = new List<string>();
            foreach (var n in bindingNames) if (!layoutNames.Contains(n)) orphans.Add(n);
            report.OrphanBindingResources = orphans.ToArray();

            // ── 3. 逐 Pass 读/写集合与访问类型比对 ──
            var passOrder = new Dictionary<string, int>(Ord);
            for (int i = 0; i < bindings.Length; i++) passOrder[bindings[i].Name] = i;
            var divergences = new List<WorldPassConsistencyKey>();
            report.ExpectedPasses = bindings.Length;
            foreach (var b in bindings)
            {
                var d = FindDeclaration(declarations, b.Pass);
                if (d == null) continue;
                report.MatchedPasses++;

                var bread = new SortedSet<string>(Ord);
                foreach (var n in b.SrvNames) bread.Add(n);
                if (b.DsvName != null) bread.Add(b.DsvName); // DSV 在命令侧同时是读绑定
                var bwrite = new SortedSet<string>(Ord);
                foreach (var n in b.RtvNames) bwrite.Add(n);
                if (b.UavName != null) bwrite.Add(b.UavName);
                if (b.DsvName != null) bwrite.Add(b.DsvName); // OM 绑定口径下 DSV 也计入写集合

                var rread = new Dictionary<string, RenderGraphResourceAccess>(Ord);
                foreach (var a in d.Reads) rread[a.Resource] = a.Access;
                var rwrite = new Dictionary<string, RenderGraphResourceAccess>(Ord);
                foreach (var a in d.Writes) rwrite[a.Resource] = a.Access;

                AddDiff(divergences, b.Name, WorldPassConsistencyCategory.ReadOnlyInBinding,
                    Difference(bread, rread.Keys));
                AddDiff(divergences, b.Name, WorldPassConsistencyCategory.ReadOnlyInGraph,
                    Difference(rread.Keys, bread));
                AddDiff(divergences, b.Name, WorldPassConsistencyCategory.WriteOnlyInBinding,
                    Difference(bwrite, rwrite.Keys));
                AddDiff(divergences, b.Name, WorldPassConsistencyCategory.WriteOnlyInGraph,
                    Difference(rwrite.Keys, bwrite));

                // 共同声明部分：访问类型必须与命令侧推导口径一致。
                var accessBad = new SortedSet<string>(Ord);
                foreach (var n in bread)
                    if (rread.TryGetValue(n, out var access) && !ExpectedReadAccess(b, n).Contains(access))
                        accessBad.Add(n);
                foreach (var n in bwrite)
                    if (rwrite.TryGetValue(n, out var access) && !ExpectedWriteAccess(b, n).Contains(access))
                        accessBad.Add(n);
                AddDiff(divergences, b.Name, WorldPassConsistencyCategory.AccessMismatch, accessBad);
            }
            divergences.Sort((a, b) =>
            {
                passOrder.TryGetValue(a.Pass, out int ai);
                passOrder.TryGetValue(b.Pass, out int bi);
                int c = ai.CompareTo(bi);
                if (c != 0) return c;
                c = ((int)a.Category).CompareTo((int)b.Category);
                return c != 0 ? c : Ord.Compare(a.Resource, b.Resource);
            });
            report.Divergences = divergences.ToArray();

            // ── 4. 契约集合比对 ──
            var declared = new HashSet<WorldPassConsistencyKey>();
            foreach (var e in contract) declared.Add(e.Key);
            var undeclared = new List<WorldPassConsistencyKey>();
            foreach (var k in divergences) if (!declared.Contains(k)) undeclared.Add(k);
            var stale = new List<WorldPassConsistencyKey>();
            var actual = new HashSet<WorldPassConsistencyKey>(divergences);
            foreach (var e in contract) if (!actual.Contains(e.Key)) stale.Add(e.Key);
            report.UndeclaredDivergences = undeclared.ToArray();
            report.StaleContractEntries = stale.ToArray();
            return report;
        }

        /// <summary>校验传入契约自身的自洽性（键唯一、类别合法、字段与原因非空）。</summary>
        private static bool ValidateContract(IReadOnlyList<WorldPassConsistencyContractEntry> contract)
        {
            var seen = new HashSet<WorldPassConsistencyKey>();
            foreach (var e in contract)
            {
                if (e == null) return false;
                if (!seen.Add(e.Key)) return false;
                if ((int)e.Key.Category < 0 ||
                    (int)e.Key.Category >= (int)WorldPassConsistencyCategory.Count) return false;
                if (string.IsNullOrEmpty(e.Key.Pass) || string.IsNullOrEmpty(e.Key.Resource)) return false;
                if (string.IsNullOrWhiteSpace(e.Reason)) return false;
            }
            return true;
        }

        private static void CompareSet(string label, IReadOnlyList<string> actual,
            IReadOnlyList<string> expected, List<string> mismatches)
        {
            var a = new HashSet<string>(actual, Ord);
            var e = new HashSet<string>(expected, Ord);
            foreach (var n in a) if (!e.Contains(n)) mismatches.Add(label + ":+" + n);
            foreach (var n in e) if (!a.Contains(n)) mismatches.Add(label + ":-" + n);
            mismatches.Sort(Ord);
        }

        private static WorldPassResourceDeclaration? FindDeclaration(
            WorldPassResourceDeclaration[] declarations, RenderPass pass)
        {
            foreach (var d in declarations) if (d.Pass == pass) return d;
            return null;
        }

        private static IEnumerable<string> Difference(IEnumerable<string> from, IEnumerable<string> remove)
        {
            var except = new HashSet<string>(remove, Ord);
            var result = new SortedSet<string>(Ord);
            foreach (var n in from) if (!except.Contains(n)) result.Add(n);
            return result;
        }

        private static void AddDiff(List<WorldPassConsistencyKey> into, string pass,
            WorldPassConsistencyCategory category, IEnumerable<string> names)
        {
            foreach (var n in names) into.Add(new WorldPassConsistencyKey(pass, category, n));
        }

        private static HashSet<RenderGraphResourceAccess> ExpectedReadAccess(
            WorldPassBindingSlot b, string name)
        {
            if (b.DsvName != null && string.Equals(b.DsvName, name, StringComparison.Ordinal))
                return new HashSet<RenderGraphResourceAccess>
                {
                    RenderGraphResourceAccess.DepthStencilRead,
                    RenderGraphResourceAccess.DepthStencilWrite
                };
            return new HashSet<RenderGraphResourceAccess> { RenderGraphResourceAccess.ShaderRead };
        }

        private static HashSet<RenderGraphResourceAccess> ExpectedWriteAccess(
            WorldPassBindingSlot b, string name)
        {
            if (b.UavName != null && string.Equals(b.UavName, name, StringComparison.Ordinal))
                return new HashSet<RenderGraphResourceAccess> { RenderGraphResourceAccess.ShaderWrite };
            if (b.DsvName != null && string.Equals(b.DsvName, name, StringComparison.Ordinal))
                return new HashSet<RenderGraphResourceAccess> { RenderGraphResourceAccess.DepthStencilWrite };
            return new HashSet<RenderGraphResourceAccess> { RenderGraphResourceAccess.RenderTarget };
        }
    }
}
