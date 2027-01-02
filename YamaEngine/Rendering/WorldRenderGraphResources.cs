// WorldRenderGraphResources.cs — 世界渲染管线 → RenderGraph 的真实资源读写声明模块
//
// 背景：WorldRenderPipeline.RegisterPassResources 为每个 RenderPass 写了大段
// 「读取 XXX / 写入 XXX」的注释，但 switch 的每个 case 都是空的（只有 UI 的
// SetHasSideEffects 例外）；ExecuteViaRenderGraph 里还留着
// `// TODO: 根据实际 Pass 读写资源，添加 Read/Write 声明`。于是 RenderGraph
// 编译出的图没有资源句柄、没有依赖关系、没有资源生命周期，拓扑排序退化为
// 注册顺序，屏障与瞬态资源分配也拿不到任何真实信息。
//
// 本模块把注释变成数据 + 真实声明：
//   * RenderGraphResourceSlot：资源规格（名称 / 格式 / 尺寸策略 / 标志），
//     尺寸与 WorldRenderContext 的渲染分辨率或固定尺寸绑定；
//   * WorldPassResourceDeclaration：每个 Pass 的 Read/Write 列表（含 access 类型）
//     与副作用标记，逐条对应原注释；
//   * WorldRenderGraphResourceTable：完整声明表，与 CreateRenderTargets 的
//     资源名/格式一一对应；
//   * WorldRenderGraphResourceBinder.Bind：在 RenderGraph 上真实 CreateResource /
//     ImportResource，产生按名索引的 RenderGraphResourceHandle；
//   * DeclarePassResources：真实调用 RenderGraphPass.Read / Write / SetHasSideEffects；
//   * WorldRenderGraphResourceStats：可观察诊断。
//
// 口径：这是声明/编译层的真实接线，纯 CPU 可回归（RenderGraph 编译专用构造无需
// 物理设备）；不等于 GPU 屏障已插入或真机出图。RHI 手动执行路径完整保留。
using System;
using System.Collections.Generic;
using System.Globalization;
using YamaEngine.RHI;

namespace YamaEngine.Rendering
{
    /// <summary>一个 RenderGraph 资源的声明规格。</summary>
    public sealed class RenderGraphResourceSlot
    {
        /// <summary>资源名，与 WorldRenderPipeline.CreateRenderTargets 一致。</summary>
        public string Name = "";
        /// <summary>纹理格式。</summary>
        public RHIFormat Format = RHIFormat.Unknown;
        /// <summary>资源标志。</summary>
        public RenderGraphResourceFlags Flags = RenderGraphResourceFlags.RenderTarget |
                                                RenderGraphResourceFlags.ShaderResource;
        /// <summary>true = 使用 FixedWidth/FixedHeight；false = 按渲染分辨率与比例缩放。</summary>
        public bool FixedSize;
        public int FixedWidth = 2048;
        public int FixedHeight = 2048;
        /// <summary>相对渲染分辨率的比例（例如 1/2 半分辨率）。</summary>
        public int ScaleNumerator = 1;
        public int ScaleDenominator = 1;
        /// <summary>是否标记为由外部导入（后台缓冲，RenderGraph 不负责分配）。</summary>
        public bool Imported;

        /// <summary>按渲染上下文解析真实宽高（最小 1）。</summary>
        public (int Width, int Height) ResolveSize(int renderWidth, int renderHeight)
        {
            if (FixedSize) return (Math.Max(1, FixedWidth), Math.Max(1, FixedHeight));
            int den = Math.Max(1, ScaleDenominator);
            return (Math.Max(1, renderWidth * ScaleNumerator / den),
                    Math.Max(1, renderHeight * ScaleNumerator / den));
        }

        /// <summary>构造 RenderGraph 的资源描述。</summary>
        public RenderGraphResourceDesc ToDesc(int renderWidth, int renderHeight)
        {
            var (w, h) = ResolveSize(renderWidth, renderHeight);
            return new RenderGraphResourceDesc
            {
                Name = Name,
                Type = RenderGraphResourceType.Texture2D,
                Format = Format,
                Width = w,
                Height = h,
                DepthOrArraySize = 1,
                MipLevels = 1,
                SampleCount = 1,
                Flags = Flags
            };
        }
    }

    /// <summary>一条资源访问声明。</summary>
    public readonly struct RenderGraphAccessDeclaration
    {
        public readonly string Resource;
        public readonly RenderGraphResourceAccess Access;
        public RenderGraphAccessDeclaration(string resource, RenderGraphResourceAccess access)
        {
            Resource = resource;
            Access = access;
        }
    }

    /// <summary>一个渲染 Pass 的完整资源读写声明。</summary>
    public sealed class WorldPassResourceDeclaration
    {
        public RenderPass Pass;
        public string Name = "";
        public RenderGraphAccessDeclaration[] Reads = Array.Empty<RenderGraphAccessDeclaration>();
        public RenderGraphAccessDeclaration[] Writes = Array.Empty<RenderGraphAccessDeclaration>();
        public bool HasSideEffects;
    }

    /// <summary>
    /// 完整资源/依赖声明表。逐条对应 RegisterPassResources 原注释，并与
    /// CreateRenderTargets 中的资源名、格式、尺寸对齐（半分辨率后处理缓冲按 1/2 声明）。
    /// </summary>
    public static class WorldRenderGraphResourceTable
    {
        // ── 资源名常量（避免字符串拼写漂移） ──
        public const string GeometryBufferAlbedo = "GeometryBuffer_Albedo";
        public const string GeometryBufferNormal = "GeometryBuffer_Normal";
        public const string GeometryBufferSpecular = "GeometryBuffer_Specular";
        public const string GeometryBufferMotion = "GeometryBuffer_MotionVectors";
        public const string DepthBuffer = "DepthBuffer";
        public const string DepthBufferZPre = "DepthBuffer_ZPre";
        public const string LightingOutput = "Lighting_Output";
        public const string SsaoOutput = "SSAO_Output";
        // 后处理链内部瞬态资源（与 WorldPipelineResourceLayout.Textures 同名同格式）。
        public const string PostProcessHalfRes = "PostProcess_HalfRes";
        public const string PostProcessBloom = "PostProcess_Bloom";
        public const string PostProcessTemp = "PostProcess_Temp";
        public const string TranslucencyOutput = "Translucency_Output";
        public const string SceneColorHdr = "SceneColor_HDR";
        public const string SceneColorLdr = "SceneColor_LDR";
        public const string ShadowAtlas = "ShadowAtlas";
        public const string BackBuffer = "BackBuffer";

        private const RenderGraphResourceFlags ColorRT =
            RenderGraphResourceFlags.RenderTarget | RenderGraphResourceFlags.ShaderResource;
        /// <summary>compute Pass 的 UAV 输出：既可作 UAV 写，也可在后续 Pass 作 SRV 读。</summary>
        private const RenderGraphResourceFlags ColorRTUAV =
            ColorRT | RenderGraphResourceFlags.UnorderedAccess;
        private const RenderGraphResourceFlags DepthRT =
            RenderGraphResourceFlags.DepthStencil | RenderGraphResourceFlags.ShaderResource |
            RenderGraphResourceFlags.RenderTarget;
        private const RenderGraphResourceFlags BackBufferFlags =
            RenderGraphResourceFlags.Imported | RenderGraphResourceFlags.RenderTarget |
            RenderGraphResourceFlags.ShaderResource;

        /// <summary>全部资源规格（声明顺序即 CreateResource 顺序，确定性）。</summary>
        public static readonly RenderGraphResourceSlot[] Resources =
        {
            new() { Name = GeometryBufferAlbedo,       Format = RHIFormat.R16G16B16A16_Float, Flags = ColorRT },
            new() { Name = GeometryBufferNormal,       Format = RHIFormat.R16G16B16A16_SNorm, Flags = ColorRT },
            new() { Name = GeometryBufferSpecular,     Format = RHIFormat.R8G8B8A8_UNorm,    Flags = ColorRT },
            new() { Name = GeometryBufferMotion,       Format = RHIFormat.R16G16_Float,       Flags = ColorRT },
            new() { Name = DepthBuffer,                Format = RHIFormat.D24_UNorm_S8_UInt,  Flags = DepthRT },
            new() { Name = DepthBufferZPre,            Format = RHIFormat.D32_Float,          Flags = DepthRT },
            new() { Name = LightingOutput,             Format = RHIFormat.R16G16B16A16_Float, Flags = ColorRTUAV },
            new() { Name = SsaoOutput,                 Format = RHIFormat.R8_UNorm,           Flags = ColorRTUAV },
            // 后处理链中间缓冲：布局表为 Half/Full 尺寸档位，这里用同一比例策略，
            // 命令侧 WorldPassBindingTable.PostProcess 把它们作 4 个 SRV 中的 3 个绑定。
            new() { Name = PostProcessHalfRes,         Format = RHIFormat.R16G16B16A16_Float, Flags = ColorRT,
                    ScaleNumerator = 1, ScaleDenominator = 2 },
            new() { Name = PostProcessBloom,           Format = RHIFormat.R16G16B16A16_Float, Flags = ColorRT,
                    ScaleNumerator = 1, ScaleDenominator = 2 },
            new() { Name = PostProcessTemp,            Format = RHIFormat.R16G16B16A16_Float, Flags = ColorRT },
            new() { Name = TranslucencyOutput,         Format = RHIFormat.R16G16B16A16_Float, Flags = ColorRT },
            new() { Name = SceneColorHdr,              Format = RHIFormat.R16G16B16A16_Float, Flags = ColorRT },
            new() { Name = SceneColorLdr,              Format = RHIFormat.R8G8B8A8_UNorm,    Flags = ColorRT },
            new() { Name = ShadowAtlas,                Format = RHIFormat.D32_Float,          Flags = DepthRT,
                    FixedSize = true, FixedWidth = 2048, FixedHeight = 2048 },
            new() { Name = BackBuffer,                 Format = RHIFormat.B8G8R8A8_UNorm_SRGB,
                    Flags = BackBufferFlags, Imported = true }
        };

        private static RenderGraphAccessDeclaration R(string name,
            RenderGraphResourceAccess access = RenderGraphResourceAccess.ShaderRead)
            => new(name, access);

        private static RenderGraphAccessDeclaration W(string name,
            RenderGraphResourceAccess access = RenderGraphResourceAccess.RenderTarget)
            => new(name, access);

        /// <summary>全部 Pass 声明；顺序与 RenderPass 枚举的管线顺序一致。</summary>
        public static readonly WorldPassResourceDeclaration[] Passes =
        {
            // 写入 DepthBuffer_ZPre；DSV 同时登记深度测试读（读-修改-写双角色），
            // 与命令侧 Z-Prepass 的 DsvName 口径一致。
            new()
            {
                Pass = RenderPass.ZPrepass, Name = "ZPrepass",
                Reads = new[] { R(DepthBufferZPre, RenderGraphResourceAccess.DepthStencilRead) },
                Writes = new[] { W(DepthBufferZPre, RenderGraphResourceAccess.DepthStencilWrite) }
            },
            // 写入 Shadow Atlas；读取并复用场景深度（级联阴影复用 ZPrepass 深度 PSO/DSV）。
            new()
            {
                Pass = RenderPass.ShadowMap, Name = "ShadowMap",
                Reads = new[] { R(DepthBufferZPre, RenderGraphResourceAccess.DepthStencilRead) },
                Writes = new[]
                {
                    W(ShadowAtlas, RenderGraphResourceAccess.DepthStencilWrite),
                    W(DepthBufferZPre, RenderGraphResourceAccess.DepthStencilWrite)
                }
            },
            // 读取 DepthBuffer_ZPre（可选）与主深度 DSV；写入 4 张 GBuffer + DepthBuffer
            new()
            {
                Pass = RenderPass.GeometryBuffer, Name = "GeometryBuffer",
                Reads = new[]
                {
                    R(DepthBufferZPre, RenderGraphResourceAccess.DepthStencilRead),
                    R(DepthBuffer, RenderGraphResourceAccess.DepthStencilRead)
                },
                Writes = new[]
                {
                    W(GeometryBufferAlbedo), W(GeometryBufferNormal),
                    W(GeometryBufferSpecular), W(GeometryBufferMotion),
                    W(DepthBuffer, RenderGraphResourceAccess.DepthStencilWrite)
                }
            },
            // 读取 DepthBuffer_ZPre, GeometryBuffer_Normal；compute UAV 写入 SSAO_Output
            // 命令侧 WorldDefaultPassExecutor 的 SSAO SRV 是高精度 D32 ZPre 深度
            // （WorldPassBindingTable.SSAO.SrvNames[0]），图声明必须反映真实依赖，
            // 否则图编译的读取屏障与生命周期落在一张根本没被绑定的主深度纹理上。
            new()
            {
                Pass = RenderPass.SSAO, Name = "SSAO",
                Reads = new[] { R(DepthBufferZPre), R(GeometryBufferNormal) },
                // 命令侧是 ComputeRootDescriptorTable(UAV) + Dispatch，屏障须按
                // UnorderedAccess 而非 RenderTarget 推导（与 RenderGraphPass.Write 默认值一致）。
                Writes = new[] { W(SsaoOutput, RenderGraphResourceAccess.ShaderWrite) }
            },
            // 读取 GeometryBuffer_*, SSAO_Output, Shadow Maps；写入 Lighting_Output
            new()
            {
                Pass = RenderPass.LightResolve, Name = "LightResolve",
                Reads = new[]
                {
                    R(GeometryBufferAlbedo), R(GeometryBufferNormal),
                    R(GeometryBufferSpecular), R(GeometryBufferMotion),
                    R(SsaoOutput), R(ShadowAtlas)
                },
                // 同样是 compute UAV 写，确保图编译屏障与命令侧 UnorderedAccess 一致。
                Writes = new[] { W(LightingOutput, RenderGraphResourceAccess.ShaderWrite) }
            },
            // 读取 DepthBuffer, Lighting_Output（作为背景）；写入 SceneColor_HDR
            new()
            {
                Pass = RenderPass.ForwardPass, Name = "ForwardPass",
                Reads = new[]
                {
                    R(DepthBuffer, RenderGraphResourceAccess.DepthStencilRead),
                    R(LightingOutput)
                },
                // 命令侧 Forward Pass 绑定主深度 DSV，深度测试读 + 深度写双角色。
                Writes = new[]
                {
                    W(SceneColorHdr),
                    W(DepthBuffer, RenderGraphResourceAccess.DepthStencilWrite)
                }
            },
            // 读取 SceneColor_HDR, DepthBuffer；写入 Translucency_Output 与主深度 DSV
            new()
            {
                Pass = RenderPass.Translucency, Name = "Translucency",
                Reads = new[] { R(SceneColorHdr), R(DepthBuffer, RenderGraphResourceAccess.DepthStencilRead) },
                Writes = new[]
                {
                    W(TranslucencyOutput),
                    W(DepthBuffer, RenderGraphResourceAccess.DepthStencilWrite)
                }
            },
            // 读取 4 个真实 SRV（SceneColor_HDR + 3 张后处理中间缓冲）；写入 SceneColor_LDR。
            // 命令侧 WorldDefaultPassExecutor.PostProcess 的 SrvNames 逐字对应，
            // 5 个 PSO 链复用同一组描述符表；图声明不再虚列 MotionVectors / Translucency_Output。
            new()
            {
                Pass = RenderPass.PostProcess, Name = "PostProcess",
                Reads = new[]
                {
                    R(SceneColorHdr), R(PostProcessTemp),
                    R(PostProcessHalfRes), R(PostProcessBloom)
                },
                Writes = new[] { W(SceneColorLdr) }
            },
            // 读取 SceneColor_LDR 与 Translucency_Output；写入 BackBuffer（副作用）。
            // Translucency_Output 是命令侧 UI Composite 的真实 SRV（SrvNames[0]），
            // 必须在此登记为读者，否则后处理声明收敛后 Translucency Pass 的输出
            // 无人消费、会被 RenderGraph 剔除，9 Pass 拓扑退化成 8 Pass。
            new()
            {
                Pass = RenderPass.UI, Name = "UI",
                Reads = new[] { R(SceneColorLdr), R(TranslucencyOutput) },
                Writes = new[] { W(BackBuffer) },
                HasSideEffects = true
            }
        };

        /// <summary>按 Pass 查声明（别名会命中同一条声明）。</summary>
        public static WorldPassResourceDeclaration? Find(RenderPass pass)
        {
            foreach (var d in Passes)
                if (d.Pass == pass) return d;
            return null;
        }

        /// <summary>自检：所有 Read/Write 引用的资源名都必须在 Resources 表中。</summary>
        public static bool Validate(out string error)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var r in Resources)
            {
                if (!names.Add(r.Name)) { error = "重复资源名: " + r.Name; return false; }
            }
            foreach (var d in Passes)
            {
                foreach (var a in d.Reads)
                    if (!names.Contains(a.Resource)) { error = d.Name + " 读取未声明资源 " + a.Resource; return false; }
                foreach (var a in d.Writes)
                    if (!names.Contains(a.Resource)) { error = d.Name + " 写入未声明资源 " + a.Resource; return false; }
            }
            error = "";
            return true;
        }

        /// <summary>声明表规模（供诊断与回归）。</summary>
        public static (int Resources, int Passes, int Reads, int Writes) Count()
        {
            int reads = 0, writes = 0;
            foreach (var d in Passes) { reads += d.Reads.Length; writes += d.Writes.Length; }
            return (Resources.Length, Passes.Length, reads, writes);
        }
    }

    /// <summary>资源绑定与声明的可观察诊断（不是性能测量）。</summary>
    public sealed class WorldRenderGraphResourceStats
    {
        public int CreatedResources { get; internal set; }
        public int ImportedResources { get; internal set; }
        public int DeclaredPasses { get; internal set; }
        public int DeclaredReads { get; internal set; }
        public int DeclaredWrites { get; internal set; }
        public int SkippedUnresolved { get; internal set; }
        public int SideEffectPasses { get; internal set; }
        public int RenderWidth { get; internal set; }
        public int RenderHeight { get; internal set; }

        public string Describe()
        {
            return "resources=" + CreatedResources.ToString(CultureInfo.InvariantCulture) +
                   " imported=" + ImportedResources.ToString(CultureInfo.InvariantCulture) +
                   " passes=" + DeclaredPasses.ToString(CultureInfo.InvariantCulture) +
                   " reads=" + DeclaredReads.ToString(CultureInfo.InvariantCulture) +
                   " writes=" + DeclaredWrites.ToString(CultureInfo.InvariantCulture) +
                   " sideEffects=" + SideEffectPasses.ToString(CultureInfo.InvariantCulture) +
                   " skipped=" + SkippedUnresolved.ToString(CultureInfo.InvariantCulture) +
                   " size=" + RenderWidth.ToString(CultureInfo.InvariantCulture) + "x" +
                   RenderHeight.ToString(CultureInfo.InvariantCulture);
        }
    }

    /// <summary>
    /// 把静态声明表绑定到某个 RenderGraph 实例，并为每个 RenderGraphPass 做真实
    /// Read/Write 声明。典型用法（每帧 Reset 之后）：
    ///   var binder = WorldRenderGraphResourceBinder.Bind(graph, ctx);
    ///   binder.DeclarePassResources(rgPass, pass);
    /// </summary>
    public sealed class WorldRenderGraphResourceBinder
    {
        private readonly Dictionary<string, RenderGraphResourceHandle> _handles;
        private readonly WorldRenderGraphResourceStats _stats = new();

        /// <summary>按名索引的真实句柄。</summary>
        public IReadOnlyDictionary<string, RenderGraphResourceHandle> Handles => _handles;
        /// <summary>诊断统计。</summary>
        public WorldRenderGraphResourceStats Stats => _stats;

        private WorldRenderGraphResourceBinder(Dictionary<string, RenderGraphResourceHandle> handles)
        {
            _handles = handles;
        }

        /// <summary>
        /// 在 graph 上真实创建/导入声明表中的资源。externalTextures 可选：提供时
        /// 对同名资源调用 ImportResource（外部管理生命周期），否则按规格 CreateResource。
        /// </summary>
        public static WorldRenderGraphResourceBinder Bind(RenderGraph graph, WorldRenderContext ctx,
            IReadOnlyDictionary<string, RHITexture>? externalTextures = null)
        {
            if (graph == null) throw new ArgumentNullException(nameof(graph));
            if (ctx == null) throw new ArgumentNullException(nameof(ctx));
            if (!WorldRenderGraphResourceTable.Validate(out string err))
                throw new InvalidOperationException("资源声明表不自洽: " + err);

            int w = ctx.RenderWidth > 0 ? ctx.RenderWidth :
                    (ctx.ScreenWidth > 0 ? ctx.ScreenWidth : 1);
            int h = ctx.RenderHeight > 0 ? ctx.RenderHeight :
                    (ctx.ScreenHeight > 0 ? ctx.ScreenHeight : 1);

            var handles = new Dictionary<string, RenderGraphResourceHandle>(StringComparer.Ordinal);
            var binder = new WorldRenderGraphResourceBinder(handles);
            binder._stats.RenderWidth = w;
            binder._stats.RenderHeight = h;

            foreach (var slot in WorldRenderGraphResourceTable.Resources)
            {
                RHITexture? external = null;
                externalTextures?.TryGetValue(slot.Name, out external);
                RenderGraphResourceHandle handle = external != null
                    ? graph.ImportResource(slot.Name, external)
                    : graph.CreateResource(slot.ToDesc(w, h));
                handles[slot.Name] = handle;
                if (external != null) binder._stats.ImportedResources++;
                else binder._stats.CreatedResources++;
            }
            return binder;
        }

        /// <summary>
        /// 对某个 RenderGraphPass 做真实资源读写声明，返回本 Pass 实际声明的
        /// (reads, writes) 数量。未命中声明表时返回 (0,0)，不伪造依赖。
        /// </summary>
        public (int Reads, int Writes) DeclarePassResources(RenderGraphPass rgPass, RenderPass pass)
        {
            if (rgPass == null) throw new ArgumentNullException(nameof(rgPass));
            var decl = WorldRenderGraphResourceTable.Find(pass);
            if (decl == null) return (0, 0);

            int reads = 0, writes = 0;
            foreach (var a in decl.Reads)
            {
                if (_handles.TryGetValue(a.Resource, out var handle))
                {
                    rgPass.Read(handle, a.Access);
                    reads++;
                }
                else _stats.SkippedUnresolved++;
            }
            foreach (var a in decl.Writes)
            {
                if (_handles.TryGetValue(a.Resource, out var handle))
                {
                    rgPass.Write(handle, a.Access);
                    writes++;
                }
                else _stats.SkippedUnresolved++;
            }
            if (decl.HasSideEffects)
            {
                rgPass.SetHasSideEffects();
                _stats.SideEffectPasses++;
            }

            _stats.DeclaredPasses++;
            _stats.DeclaredReads += reads;
            _stats.DeclaredWrites += writes;
            return (reads, writes);
        }

        /// <summary>
        /// 便捷入口：构建整张图（编译专用图也可），用于静态分析/回归/诊断。
        /// 注意不绑定物理设备，返回的 graph 不可 Execute，只能 Compile。
        /// </summary>
        public static (RenderGraph Graph, WorldRenderGraphResourceBinder Binder) BuildGraph(
            WorldRenderContext ctx, string graphName = "WorldPipelineGraph",
            IReadOnlyDictionary<string, RHITexture>? externalTextures = null)
        {
            var graph = new RenderGraph(graphName);
            var binder = Bind(graph, ctx, externalTextures);
            foreach (var decl in WorldRenderGraphResourceTable.Passes)
            {
                var p = graph.AddPass(decl.Name, RenderGraphPassType.Render);
                binder.DeclarePassResources(p, decl.Pass);
                p.SetExecute((cmd, gctx) => { });
            }
            return (graph, binder);
        }
    }
}
