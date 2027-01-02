// WorldDefaultPassBindings.cs — 世界渲染管线默认 Pass 执行器的真实状态接线层
//
// 背景：WorldRenderPipeline.RegisterDefaultExecutors 注册的 9 个默认执行器全是
// 注释（"设置 RT/DS"/"绑定 ZPrepass PSO"/"遍历场景不透明物体"）+ stats 归零，
// SSAO / LightResolve 硬编码 stats.DispatchCount = 1 却没有任何 Dispatch，
// PostProcess 硬编码 stats.DrawCallCount = 5 并注明"大约5个全屏 Pass"。
// 上一轮已把 _psoCache / _rootSignatureCache / _renderTargets / 四个描述符字典
// 做成真实 RHI 分配，但这些资源从未被任何 Pass 消费——"独立 RT/DS 分配与
// 生命周期管理"只完成了一半。
//
// 本模块把分配与消费接成闭环：
//   * WorldPassBindingTable：9 个 Pass 的真实绑定声明（PSO 链、RTV/DSV/SRV/UAV
//     纹理名、图形或 compute 口径），全部指向 WorldPipelineResourceLayout 中
//     真实存在的 PSO 与纹理；并构造与描述符表索引严格一致的根签名 desc。
//   * WorldPassResourceView：7 个资源字典的只读查询门面（与管线字典同实例，
//     Resize 后仍有效），缺失一律显式返回 false，不伪造。
//   * WorldDefaultPassExecutor：真实提交资源状态转换、清除、OM 绑定、根签名、
//     PSO 链、描述符表与 compute Dispatch，并把真实发生的状态切换/纹理绑定/
//     线程组写进 RenderPassStats；不伪造 DrawCall、三角形或 GPU 时间。
//   * WorldDefaultPassExecutorDiagnostics：逐 Pass 执行次数与全部接线/守卫计数。
//
// 口径：这是 CPU 侧命令编排与状态管理，不是 GPU 出图。绘制调用由
// SetPassExecutor 覆盖或场景渲染器提供，默认执行器只负责状态接线；
// compute Dispatch 是真实命令提交，但其执行结果不由本层伪造。
using System;
using System.Collections.Generic;
using System.Globalization;
using YamaEngine.RHI;

namespace YamaEngine.Rendering
{
    /// <summary>Pass 执行口径（图形状态 vs compute Dispatch）。</summary>
    public enum WorldPassExecutionKind
    {
        Graphics,
        Compute
    }

    /// <summary>一个默认 Pass 的真实资源绑定声明。</summary>
    public sealed class WorldPassBindingSlot
    {
        public RenderPass Pass;
        public string Name = "";
        public WorldPassExecutionKind Kind = WorldPassExecutionKind.Graphics;
        /// <summary>依次绑定的 PSO 名（WorldPipelineResourceLayout.Psos）。</summary>
        public string[] PsoNames = Array.Empty<string>();
        /// <summary>依次绑定的 RTV 纹理名（颜色纹理）。</summary>
        public string[] RtvNames = Array.Empty<string>();
        /// <summary>DSV 纹理名（深度纹理），空表示不绑定。</summary>
        public string? DsvName;
        /// <summary>SRV 纹理名（最多 5 个，与根签名 SRV 表对齐）。</summary>
        public string[] SrvNames = Array.Empty<string>();
        /// <summary>UAV 纹理名（颜色纹理），空表示不绑定。</summary>
        public string? UavName;
        public int GroupSize = 8;

        public bool IsCompute => Kind == WorldPassExecutionKind.Compute;

        /// <summary>按渲染分辨率解析 compute Dispatch 组数（向上取整，最小 1）。</summary>
        public (uint X, uint Y, uint Z) ResolveGroups(int width, int height)
        {
            int w = Math.Max(1, width), h = Math.Max(1, height);
            return ((uint)((w + GroupSize - 1) / GroupSize),
                    (uint)((h + GroupSize - 1) / GroupSize), 1u);
        }

        public string Describe()
        {
            return Name + "(kind=" + Kind + " pso=" + PsoNames.Length +
                   " rtv=" + RtvNames.Length + " dsv=" + (DsvName == null ? 0 : 1) +
                   " srv=" + SrvNames.Length + " uav=" + (UavName == null ? 0 : 1) + ")";
        }
    }

    /// <summary>9 个默认 Pass 的完整绑定声明表与根签名布局。</summary>
    public static class WorldPassBindingTable
    {
        /// <summary>根签名参数: 0=Constants, 1..5=SRV 表, 6=UAV 表。</summary>
        public const int MaxSrvCount = 5;
        public const int MaxRtvCount = 8;
        public const int RootConstantParameterIndex = 0;
        public const int SrvTableBaseIndex = 1;
        public const int UavTableBaseIndex = SrvTableBaseIndex + MaxSrvCount;
        public const int RootParameterCount = UavTableBaseIndex + 1;
        public const string RootSignatureName = "WorldPipelineRoot";

        /// <summary>
        /// 9 个声明，逐条对齐原 RegisterDefaultExecutors 的注释语义与
        /// WorldPipelineResourceLayout 的真实资源/PSO 名。
        /// 阴影级联复用深度预通道 PSO（同为纯深度图形状态）；前向/半透明/UI
        /// 复用后处理图形 PSO（同为全屏/单 RT 状态），口径见各 Describe 注释。
        /// </summary>
        public static readonly WorldPassBindingSlot[] Passes =
        {
            new()
            {
                Pass = RenderPass.ZPrepass, Name = "Z-Prepass",
                PsoNames = new[] { "ZPrepass" },
                DsvName = "DepthBuffer_ZPre"
            },
            new()
            {
                Pass = RenderPass.ShadowMap, Name = "Shadow Map",
                PsoNames = new[] { "ZPrepass" }, // 级联阴影复用纯深度 PSO
                DsvName = "DepthBuffer_ZPre"
            },
            new()
            {
                Pass = RenderPass.GeometryBuffer, Name = "GeometryBuffer",
                PsoNames = new[] { "GeometryBuffer" },
                RtvNames = new[] { "GeometryBuffer_Albedo", "GeometryBuffer_Normal",
                                   "GeometryBuffer_Specular", "GeometryBuffer_MotionVectors" },
                DsvName = "DepthBuffer"
            },
            new()
            {
                Pass = RenderPass.SSAO, Name = "SSAO",
                Kind = WorldPassExecutionKind.Compute,
                PsoNames = new[] { "SSAO" },
                SrvNames = new[] { "DepthBuffer_ZPre", "GeometryBuffer_Normal" },
                UavName = "SSAO_Output"
            },
            new()
            {
                Pass = RenderPass.LightResolve, Name = "Deferred Lighting",
                Kind = WorldPassExecutionKind.Compute,
                PsoNames = new[] { "LightResolve_Fullscreen" },
                SrvNames = new[] { "GeometryBuffer_Albedo", "GeometryBuffer_Normal",
                                   "GeometryBuffer_Specular", "DepthBuffer", "SSAO_Output" },
                UavName = "Lighting_Output"
            },
            new()
            {
                Pass = RenderPass.ForwardPass, Name = "Forward Pass",
                PsoNames = new[] { "ToneMapping" }, // 复用单 RT 图形状态
                RtvNames = new[] { "SceneColor_HDR" },
                DsvName = "DepthBuffer",
                SrvNames = new[] { "Lighting_Output" }
            },
            new()
            {
                Pass = RenderPass.Translucency, Name = "Translucency",
                PsoNames = new[] { "Bloom" }, // 复用单 RT 图形状态
                RtvNames = new[] { "Translucency_Output" },
                DsvName = "DepthBuffer",
                SrvNames = new[] { "SceneColor_HDR" }
            },
            new()
            {
                Pass = RenderPass.PostProcess, Name = "Post Process",
                // 原注释里的"大约5个全屏 Pass"落到真实存在的 5 个后处理 PSO。
                PsoNames = new[] { "ToneMapping", "FXAA", "TAAResolve", "Bloom", "MotionBlur" },
                RtvNames = new[] { "SceneColor_LDR" },
                SrvNames = new[] { "SceneColor_HDR", "PostProcess_Temp",
                                   "PostProcess_HalfRes", "PostProcess_Bloom" }
            },
            new()
            {
                Pass = RenderPass.UI, Name = "UI Composite",
                PsoNames = new[] { "FXAA" }, // 复用单 RT 图形状态
                RtvNames = new[] { "SceneColor_LDR" },
                SrvNames = new[] { "Translucency_Output" }
            }
        };

        /// <summary>
        /// 自检：9 个 Pass 唯一且顺序合法；所有 PSO / 纹理名都真实存在且用途一致；
        /// SRV/UAV/RTV 数量不超根签名与 OM 布局；compute 必须有 UAV 与 compute PSO。
        /// </summary>
        public static bool Validate(out string error)
        {
            if (Passes.Length != 9) { error = "默认 Pass 声明数应为 9。"; return false; }
            var seen = new HashSet<RenderPass>();
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var p in Passes)
            {
                if ((int)p.Pass < 0 || (int)p.Pass >= (int)RenderPass.Count)
                { error = p.Name + " 的 Pass 越出数组范围。"; return false; }
                if (!seen.Add(p.Pass)) { error = "重复 Pass: " + p.Pass; return false; }
                if (string.IsNullOrEmpty(p.Name) || !names.Add(p.Name))
                { error = "空或重复名称。"; return false; }
                if (p.PsoNames.Length == 0) { error = p.Name + " 必须声明 PSO。"; return false; }
                foreach (var pso in p.PsoNames)
                {
                    var slot = WorldPipelineResourceLayout.FindPso(pso);
                    if (slot == null) { error = p.Name + " 引用了不存在的 PSO: " + pso; return false; }
                    if (p.IsCompute != slot.IsCompute)
                    { error = p.Name + " 的执行口径与 PSO " + pso + " 不一致。"; return false; }
                }
                if (p.RtvNames.Length > MaxRtvCount)
                { error = p.Name + " 的 RTV 数超出 OM 上限。"; return false; }
                if (p.SrvNames.Length > MaxSrvCount)
                { error = p.Name + " 的 SRV 数超出根签名表数。"; return false; }
                foreach (var rtv in p.RtvNames)
                    if (!CheckTexture(p.Name, rtv, WorldPipelineTextureUsage.Color, out error)) return false;
                foreach (var srv in p.SrvNames)
                    if (!CheckTexture(p.Name, srv, null, out error)) return false;
                if (p.DsvName != null &&
                    !CheckTexture(p.Name, p.DsvName, WorldPipelineTextureUsage.DepthStencil, out error)) return false;
                if (p.UavName != null)
                {
                    if (!CheckTexture(p.Name, p.UavName, WorldPipelineTextureUsage.Color, out error)) return false;
                    if (WorldPipelineResourceLayout.FindTexture(p.UavName)!.AllowUav == false)
                    { error = p.Name + " 的 UAV 纹理不允许 UAV。"; return false; }
                }
                if (p.IsCompute && (p.UavName == null || p.SrvNames.Length == 0))
                { error = p.Name + " 是 compute Pass 但缺少输入/输出。"; return false; }
                if (p.IsCompute && (p.RtvNames.Length != 0 || p.DsvName != null))
                { error = p.Name + " 是 compute Pass 不应声明 RTV/DSV。"; return false; }
                if (p.GroupSize != 8) { error = p.Name + " 的 GroupSize 应为 8。"; return false; }
            }
            error = "";
            return true;
        }

        private static bool CheckTexture(string pass, string name,
            WorldPipelineTextureUsage? requiredUsage, out string error)
        {
            var t = WorldPipelineResourceLayout.FindTexture(name);
            if (t == null) { error = pass + " 引用了不存在的纹理: " + name; return false; }
            if (requiredUsage.HasValue && t.Usage != requiredUsage.Value)
            { error = pass + " 的 " + name + " 用途不符。"; return false; }
            error = "";
            return true;
        }

        public static WorldPassBindingSlot? Find(RenderPass pass)
        {
            foreach (var p in Passes) if (p.Pass == pass) return p;
            return null;
        }

        /// <summary>声明表规模（供诊断与回归）。</summary>
        public static (int Passes, int Graphics, int Compute, int PsoBindings,
            int RtvBindings, int SrvBindings, int UavBindings, int DsvBindings) Count()
        {
            int graphics = 0, compute = 0, pso = 0, rtv = 0, srv = 0, uav = 0, dsv = 0;
            foreach (var p in Passes)
            {
                if (p.IsCompute) compute++; else graphics++;
                pso += p.PsoNames.Length;
                rtv += p.RtvNames.Length;
                srv += p.SrvNames.Length;
                if (p.UavName != null) uav++;
                if (p.DsvName != null) dsv++;
            }
            return (Passes.Length, graphics, compute, pso, rtv, srv, uav, dsv);
        }

        /// <summary>构造与描述符表索引严格对应的真实根签名描述。</summary>
        public static RHIRootSignatureDesc BuildRootSignatureDesc()
        {
            var parameters = new RHIRootParameter[RootParameterCount];
            parameters[RootConstantParameterIndex] = new RHIRootParameter
            {
                ParameterType = RHIRootParameterType.Constants,
                ShaderVisibility = RHIShaderVisibility.All,
                Constants = new RHIRootConstants
                {
                    Num32BitValues = 1,
                    ShaderRegister = 0,
                    RegisterSpace = 0
                }
            };
            for (int i = 0; i < MaxSrvCount; i++)
            {
                parameters[SrvTableBaseIndex + i] = new RHIRootParameter
                {
                    ParameterType = RHIRootParameterType.DescriptorTable,
                    ShaderVisibility = RHIShaderVisibility.All,
                    DescriptorTable = new RHIRootDescriptorTable
                    {
                        Ranges = new[] { new RHIRootDescriptorRange
                        {
                            RangeType = RHIDescriptorRangeType.SRV,
                            NumDescriptors = 1,
                            BaseShaderRegister = (uint)i,
                            RegisterSpace = 0,
                            OffsetInDescriptorsFromTableStart = 0
                        } }
                    }
                };
            }
            parameters[UavTableBaseIndex] = new RHIRootParameter
            {
                ParameterType = RHIRootParameterType.DescriptorTable,
                ShaderVisibility = RHIShaderVisibility.All,
                DescriptorTable = new RHIRootDescriptorTable
                {
                    Ranges = new[] { new RHIRootDescriptorRange
                    {
                        RangeType = RHIDescriptorRangeType.UAV,
                        NumDescriptors = 1,
                        BaseShaderRegister = 0,
                        RegisterSpace = 0,
                        OffsetInDescriptorsFromTableStart = 0
                    } }
                }
            };
            return new RHIRootSignatureDesc
            {
                Parameters = parameters,
                StaticSamplers = new[] { RHISamplerDesc.LinearWrap, RHISamplerDesc.PointClamp },
                AllowInputAssembler = true
            };
        }
    }

    /// <summary>管线 7 个资源字典的只读查询门面（与字典同实例，Resize 后仍有效）。</summary>
    public sealed class WorldPassResourceView
    {
        private readonly IReadOnlyDictionary<string, RHIPipelineState> _psos;
        private readonly IReadOnlyDictionary<string, RHIRootSignature> _roots;
        private readonly IReadOnlyDictionary<string, RHITexture> _textures;
        private readonly IReadOnlyDictionary<string, RHIDescriptorHandle> _rtv, _dsv, _srv, _uav;

        public int PsoCount => _psos.Count;
        public int RootSignatureCount => _roots.Count;
        public int TextureCount => _textures.Count;
        public int RtvCount => _rtv.Count;
        public int DsvCount => _dsv.Count;
        public int SrvCount => _srv.Count;
        public int UavCount => _uav.Count;

        public WorldPassResourceView(
            IReadOnlyDictionary<string, RHIPipelineState> psos,
            IReadOnlyDictionary<string, RHIRootSignature> roots,
            IReadOnlyDictionary<string, RHITexture> textures,
            IReadOnlyDictionary<string, RHIDescriptorHandle> rtv,
            IReadOnlyDictionary<string, RHIDescriptorHandle> dsv,
            IReadOnlyDictionary<string, RHIDescriptorHandle> srv,
            IReadOnlyDictionary<string, RHIDescriptorHandle> uav)
        {
            _psos = psos; _roots = roots; _textures = textures;
            _rtv = rtv; _dsv = dsv; _srv = srv; _uav = uav;
        }

        public bool TryGetPso(string name, out RHIPipelineState pso)
        {
            if (_psos.TryGetValue(name, out var found)) { pso = found!; return true; }
            pso = null!;
            return false;
        }
        public bool TryGetRootSignature(string name, out RHIRootSignature root)
        {
            if (_roots.TryGetValue(name, out var found)) { root = found!; return true; }
            root = null!;
            return false;
        }
        public bool TryGetTexture(string name, out RHITexture tex)
        {
            if (_textures.TryGetValue(name, out var found)) { tex = found!; return true; }
            tex = null!;
            return false;
        }
        public bool TryGetRtv(string name, out RHIDescriptorHandle h) => _rtv.TryGetValue(name, out h);
        public bool TryGetDsv(string name, out RHIDescriptorHandle h) => _dsv.TryGetValue(name, out h);
        public bool TryGetSrv(string name, out RHIDescriptorHandle h) => _srv.TryGetValue(name, out h);
        public bool TryGetUav(string name, out RHIDescriptorHandle h) => _uav.TryGetValue(name, out h);

        /// <summary>空视图（守卫/回归用）。</summary>
        public static WorldPassResourceView Empty => new(
            new Dictionary<string, RHIPipelineState>(),
            new Dictionary<string, RHIRootSignature>(),
            new Dictionary<string, RHITexture>(),
            new Dictionary<string, RHIDescriptorHandle>(),
            new Dictionary<string, RHIDescriptorHandle>(),
            new Dictionary<string, RHIDescriptorHandle>(),
            new Dictionary<string, RHIDescriptorHandle>());
    }

    /// <summary>默认 Pass 执行器接线的可观察诊断（不是性能测量）。</summary>
    public sealed class WorldDefaultPassExecutorDiagnostics
    {
        private readonly Dictionary<RenderPass, int> _executions = new();
        public int Executions { get; internal set; }
        public int UnknownPasses { get; internal set; }
        public int GraphicsPasses { get; internal set; }
        public int ComputePasses { get; internal set; }
        public int Transitions { get; internal set; }
        public int ClearRtv { get; internal set; }
        public int ClearDsv { get; internal set; }
        public int OmBindings { get; internal set; }
        public int RootSignatureBindings { get; internal set; }
        public int PsoBindings { get; internal set; }
        public int SrvTableBindings { get; internal set; }
        public int UavTableBindings { get; internal set; }
        public int Dispatches { get; internal set; }
        public long ThreadGroups { get; internal set; }
        public int StateChanges { get; internal set; }
        public int TextureBinds { get; internal set; }
        public int MissingPso { get; internal set; }
        public int MissingRootSignature { get; internal set; }
        public int MissingTexture { get; internal set; }
        public int MissingHandle { get; internal set; }
        public int InvalidHandle { get; internal set; }

        internal void RecordExecution(RenderPass pass)
        {
            _executions.TryGetValue(pass, out int n);
            _executions[pass] = n + 1;
        }
        public int GetExecutionCount(RenderPass pass)
            => _executions.TryGetValue(pass, out int n) ? n : 0;

        public string Describe()
        {
            return "passBindings(exec=" + Executions.ToString(CultureInfo.InvariantCulture) +
                   " g/c=" + GraphicsPasses.ToString(CultureInfo.InvariantCulture) + "/" +
                   ComputePasses.ToString(CultureInfo.InvariantCulture) +
                   " transitions=" + Transitions.ToString(CultureInfo.InvariantCulture) +
                   " clears(rtv/dsv)=" + ClearRtv.ToString(CultureInfo.InvariantCulture) + "/" +
                   ClearDsv.ToString(CultureInfo.InvariantCulture) +
                   " om=" + OmBindings.ToString(CultureInfo.InvariantCulture) +
                   " rootsig=" + RootSignatureBindings.ToString(CultureInfo.InvariantCulture) +
                   " pso=" + PsoBindings.ToString(CultureInfo.InvariantCulture) +
                   " tables(srv/uav)=" + SrvTableBindings.ToString(CultureInfo.InvariantCulture) + "/" +
                   UavTableBindings.ToString(CultureInfo.InvariantCulture) +
                   " dispatch=" + Dispatches.ToString(CultureInfo.InvariantCulture) +
                   " groups=" + ThreadGroups.ToString(CultureInfo.InvariantCulture) +
                   " stats(state/tex)=" + StateChanges.ToString(CultureInfo.InvariantCulture) + "/" +
                   TextureBinds.ToString(CultureInfo.InvariantCulture) +
                   " missing(pso/root/tex/handle)=" + MissingPso.ToString(CultureInfo.InvariantCulture) + "/" +
                   MissingRootSignature.ToString(CultureInfo.InvariantCulture) + "/" +
                   MissingTexture.ToString(CultureInfo.InvariantCulture) + "/" +
                   MissingHandle.ToString(CultureInfo.InvariantCulture) +
                   " invalid=" + InvalidHandle.ToString(CultureInfo.InvariantCulture) +
                   " unknown=" + UnknownPasses.ToString(CultureInfo.InvariantCulture) + ")";
        }
    }

    /// <summary>
    /// 默认 Pass 执行器工厂与状态接线实现。每个 Create(pass) 返回一个真实的
    /// RenderPassExecuteDelegate；同一实例共享诊断与资源视图。
    /// </summary>
    public sealed class WorldDefaultPassExecutor
    {
        private readonly WorldPassResourceView _view;
        private readonly WorldDefaultPassExecutorDiagnostics _diagnostics = new();

        public WorldDefaultPassExecutorDiagnostics Diagnostics => _diagnostics;
        public WorldPassResourceView View => _view;

        public WorldDefaultPassExecutor(WorldPassResourceView view)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
        }

        /// <summary>为指定 Pass 创建真实接线委托；声明表之外的 Pass 返回拒绝委托。</summary>
        public RenderPassExecuteDelegate Create(RenderPass pass)
        {
            var slot = WorldPassBindingTable.Find(pass);
            return (RHICommandList cmd, WorldRenderContext ctx, RenderPassConfig config,
                ref RenderPassStats stats) =>
            {
                if (slot == null)
                {
                    _diagnostics.UnknownPasses++;
                    return;
                }
                ExecutePass(slot, cmd, ctx, config, ref stats);
            };
        }

        private void ExecutePass(WorldPassBindingSlot slot, RHICommandList cmd,
            WorldRenderContext ctx, RenderPassConfig config, ref RenderPassStats stats)
        {
            var d = _diagnostics;
            d.Executions++;
            d.RecordExecution(slot.Pass);
            if (slot.IsCompute) d.ComputePasses++; else d.GraphicsPasses++;

            int stateChanges = 0;
            int textureBinds = 0;

            // ── 1. 资源状态转换（真实屏障；缺纹理如实登记，不伪造）──
            foreach (var name in slot.RtvNames)
                if (_view.TryGetTexture(name, out var t))
                { cmd.TransitionTo(t, RHIResourceState.RenderTarget); d.Transitions++; }
                else d.MissingTexture++;
            if (slot.DsvName != null)
            {
                if (_view.TryGetTexture(slot.DsvName, out var t))
                { cmd.TransitionTo(t, RHIResourceState.DepthWrite); d.Transitions++; }
                else d.MissingTexture++;
            }
            foreach (var name in slot.SrvNames)
                if (_view.TryGetTexture(name, out var t))
                {
                    cmd.TransitionTo(t, slot.IsCompute
                        ? RHIResourceState.NonPixelShaderResource
                        : RHIResourceState.PixelShaderResource);
                    d.Transitions++;
                }
                else d.MissingTexture++;
            if (slot.UavName != null)
            {
                if (_view.TryGetTexture(slot.UavName, out var t))
                { cmd.TransitionTo(t, RHIResourceState.UnorderedAccess); d.Transitions++; }
                else d.MissingTexture++;
            }

            // ── 2. 图形 Pass: 清除与 OM 绑定（compute Pass 不做清屏，口径明确）──
            var rtvHandles = new List<RHIDescriptorHandle>();
            if (!slot.IsCompute)
            {
                foreach (var name in slot.RtvNames)
                {
                    if (!_view.TryGetRtv(name, out var h)) { d.MissingHandle++; continue; }
                    if (!h.IsValid) { d.InvalidHandle++; continue; }
                    rtvHandles.Add(h);
                    if ((config.ClearFlags & RenderPassClearFlags.Color) != 0)
                    {
                        cmd.ClearRenderTargetView(h, config.ClearColor);
                        d.ClearRtv++;
                    }
                }
                RHIDescriptorHandle? dsv = null;
                if (slot.DsvName != null)
                {
                    if (!_view.TryGetDsv(slot.DsvName, out var h)) d.MissingHandle++;
                    else if (!h.IsValid) d.InvalidHandle++;
                    else
                    {
                        dsv = h;
                        bool clearDepth = (config.ClearFlags & RenderPassClearFlags.Depth) != 0;
                        bool clearStencil = (config.ClearFlags & RenderPassClearFlags.Stencil) != 0;
                        if (clearDepth || clearStencil)
                        {
                            cmd.ClearDepthStencilView(h, clearDepth, clearStencil,
                                config.ClearDepth, config.ClearStencil);
                            d.ClearDsv++;
                        }
                    }
                }
                cmd.OMSetRenderTargets(rtvHandles.ToArray(), dsv);
                d.OmBindings++;
            }

            // ── 3. 根签名 ──
            if (_view.TryGetRootSignature(WorldPassBindingTable.RootSignatureName, out var root))
            {
                if (slot.IsCompute) cmd.SetComputeRootSignature(root);
                else cmd.SetGraphicsRootSignature(root);
                d.RootSignatureBindings++;
                stateChanges++;
            }
            else d.MissingRootSignature++;

            // ── 4. PSO 链（PostProcess 为真实的 5 个后处理 PSO）──
            foreach (var psoName in slot.PsoNames)
            {
                if (!_view.TryGetPso(psoName, out var pso)) { d.MissingPso++; continue; }
                cmd.SetPipelineState(pso);
                d.PsoBindings++;
                stateChanges++;
            }

            // ── 5. 描述符表（索引与根签名布局严格一致）──
            for (int i = 0; i < slot.SrvNames.Length; i++)
            {
                if (!_view.TryGetSrv(slot.SrvNames[i], out var h)) { d.MissingHandle++; continue; }
                if (!h.IsValid) { d.InvalidHandle++; continue; }
                uint index = (uint)(WorldPassBindingTable.SrvTableBaseIndex + i);
                if (slot.IsCompute) cmd.SetComputeRootDescriptorTable(index, h);
                else cmd.SetGraphicsRootDescriptorTable(index, h);
                d.SrvTableBindings++;
                textureBinds++;
                stateChanges++;
            }
            if (slot.UavName != null)
            {
                if (!_view.TryGetUav(slot.UavName, out var h)) d.MissingHandle++;
                else if (!h.IsValid) d.InvalidHandle++;
                else
                {
                    uint index = WorldPassBindingTable.UavTableBaseIndex;
                    if (slot.IsCompute) cmd.SetComputeRootDescriptorTable(index, h);
                    else cmd.SetGraphicsRootDescriptorTable(index, h);
                    d.UavTableBindings++;
                    textureBinds++;
                    stateChanges++;
                }
            }

            // ── 6. compute Dispatch（真实命令；组数按 ctx 渲染分辨率）──
            if (slot.IsCompute)
            {
                int w = ctx?.RenderWidth > 0 ? ctx.RenderWidth : 1;
                int h = ctx?.RenderHeight > 0 ? ctx.RenderHeight : 1;
                var (gx, gy, gz) = slot.ResolveGroups(w, h);
                cmd.Dispatch(gx, gy, gz);
                d.Dispatches++;
                d.ThreadGroups += (long)gx * gy * gz;
                stats.DispatchCount = 1;
                stats.TotalThreadGroups = (long)gx * gy * gz;
            }
            // 图形 Pass 不伪造 DrawCall / 三角形：绘制由 SetPassExecutor 或场景渲染器提供。

            stats.StateChangeCount = stateChanges;
            stats.TextureBindCount = textureBinds;
            d.StateChanges += stateChanges;
            d.TextureBinds += textureBinds;
            // GPUTimeMs 由 GPU Timer 编排层负责，此处保持 0，不伪造。
        }
    }
}
