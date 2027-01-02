// TSRComputePassPipeline.cs — 时序超分辨率 compute pass 链的真实接线编排层
//
// 背景：TemporalSuperResolutionEnhanced.cs / TSRMotionVectorCalculator 里一共
// 9 个 Dispatch 全是"裸调用"：只有 cmdList.Dispatch(groupsX, groupsY, 1)，
// SetComputeRootSignature / SetComputeRoot32BitConstants / 描述符绑定全被注释，
// PSO 从未创建、着色器从未编译；FixDisocclusion 的 Pass 1 被整段注释掉，
// _varianceBuffer 创建了却从未进入管线。
//
// 本模块把整条链做成真实、可回归的接线闭环：
//   * TSRComputePassTable：9 个 pass 声明（真实 HLSL 源码、入口、SRV/UAV 槽数、
//     [numthreads(8,8,1)] 调度粒度），与根签名参数布局严格对齐；
//   * TSRComputeRootConstants：与 HLSL cbuffer 逐字段对应的 60 个 32-bit 常量；
//   * TSRComputeBindingCache：为每个纹理真实创建 SRV/UAV 句柄并缓存，
//     后端未实现便捷重载时返回 invalid 而不伪造；
//   * TSRComputePassPipeline：Initialize 真实建根签名 / 编译 9 个 shader /
//     建 9 个 compute PSO；Execute 真实设置根签名、PSO、根常量、描述符表并
//     提交 Dispatch，全部带守卫与可观察诊断。
//
// 口径：这是 CPU 侧 compute 命令编排与状态管理，不是 GPU 出图、不是帧时间基线；
// 是否真编译成字节码由 RHI 后端 CompileShader 决定，替身设备下只验证编排。
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Runtime.InteropServices;
using YamaEngine.RHI;

namespace YamaEngine.Rendering
{
    /// <summary>TSR compute pass 标识（与声明表顺序一致）。</summary>
    public enum TSRComputePassId
    {
        MotionReproject = 0,
        MotionDilate = 1,
        SpatialUpscale = 2,
        ReprojectHistory = 3,
        TemporalAccumulate = 4,
        DisocclusionDetect = 5,
        DisocclusionBilateralFix = 6,
        Sharpen = 7,
        OutputFinal = 8,
        Count = 9
    }

    /// <summary>
    /// 与 TSRComputePassSources.CommonHeader 中 cbuffer 逐字段对应的根常量。
    /// 3 个 Matrix4x4 (48) + 12 个标量 = 60 个 32-bit 值 = 240 字节。
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct TSRComputeRootConstants
    {
        public Matrix4x4 ViewProjMatrix;
        public Matrix4x4 PrevViewProjMatrix;
        public Matrix4x4 InvViewProjMatrix;
        public int Width;
        public int Height;
        public float InvWidth;
        public float InvHeight;
        public int FrameIndex;
        public float BaseHistoryWeight;
        public float MinHistoryWeight;
        public float VelocityWeightScale;
        public float SharpeningAmount;
        public float DepthDisocclusionThreshold;
        public float VelocityDisocclusionThreshold;
        public float DisocclusionRadius;

        /// <summary>32-bit 常量个数（与 HLSL cbuffer 布局一致）。</summary>
        public const int Num32BitValues = 60;

        /// <summary>按分辨率与配置填充根常量。</summary>
        public static TSRComputeRootConstants Create(int width, int height, int frameIndex,
            in Matrix4x4 viewProj, in Matrix4x4 prevViewProj, in Matrix4x4 invViewProj,
            TSREnhancedConfig config, int disocclusionRadius)
        {
            return new TSRComputeRootConstants
            {
                ViewProjMatrix = viewProj,
                PrevViewProjMatrix = prevViewProj,
                InvViewProjMatrix = invViewProj,
                Width = width,
                Height = height,
                InvWidth = width > 0 ? 1f / width : 0f,
                InvHeight = height > 0 ? 1f / height : 0f,
                FrameIndex = frameIndex,
                BaseHistoryWeight = config.BaseHistoryWeight,
                MinHistoryWeight = config.MinHistoryWeight,
                VelocityWeightScale = config.VelocityWeightScale,
                SharpeningAmount = config.SharpeningAmount,
                DepthDisocclusionThreshold = config.DepthDisocclusionThreshold,
                VelocityDisocclusionThreshold = config.VelocityDisocclusionThreshold,
                DisocclusionRadius = disocclusionRadius
            };
        }
    }

    /// <summary>一次 Dispatch 需要的描述符表绑定。</summary>
    public sealed class TSRComputeBindings
    {
        public RHIDescriptorHandle[] Srv = Array.Empty<RHIDescriptorHandle>();
        public RHIDescriptorHandle[] Uav = Array.Empty<RHIDescriptorHandle>();
        public int SrvCount => Srv.Length;
        public int UavCount => Uav.Length;
    }

    /// <summary>一个 compute pass 的声明。</summary>
    public sealed class TSRComputePassSlot
    {
        public TSRComputePassId Id;
        public string Name = "";
        public string ShaderSource = "";
        public string EntryPoint = "";
        /// <summary>SRV 描述符表槽数（t0..tN-1）。</summary>
        public int SrvCount;
        /// <summary>UAV 描述符表槽数（u0..uN-1）。</summary>
        public int UavCount;
        public int GroupSize = 8;

        /// <summary>按分辨率解析 Dispatch 组数（向上取整，最小 1）。</summary>
        public (uint X, uint Y, uint Z) ResolveGroups(int width, int height)
        {
            int w = Math.Max(1, width), h = Math.Max(1, height);
            return ((uint)((w + GroupSize - 1) / GroupSize),
                    (uint)((h + GroupSize - 1) / GroupSize), 1u);
        }

        public string Describe()
        {
            return Name + "(entry=" + EntryPoint + " srv=" +
                   SrvCount.ToString(CultureInfo.InvariantCulture) + " uav=" +
                   UavCount.ToString(CultureInfo.InvariantCulture) + " group=" +
                   GroupSize.ToString(CultureInfo.InvariantCulture) + ")";
        }
    }

    /// <summary>TSR compute pass 完整声明表与根签名布局。</summary>
    public static class TSRComputePassTable
    {
        /// <summary>根签名参数: 0=Constants, 1..5=SRV 表, 6=UAV 表。</summary>
        public const int MaxSrvCount = 5;
        public const int MaxUavCount = 1;
        public const int RootConstantParameterIndex = 0;
        public const int SrvTableBaseIndex = 1;
        public const int UavTableBaseIndex = SrvTableBaseIndex + MaxSrvCount;
        public const int RootParameterCount = UavTableBaseIndex + MaxUavCount;

        public static readonly TSRComputePassSlot[] Passes =
        {
            new() { Id = TSRComputePassId.MotionReproject,
                Name = "TSR_MotionReproject", ShaderSource = TSRComputePassSources.MotionReproject,
                EntryPoint = "CS_MotionReproject", SrvCount = 2, UavCount = 1 },
            new() { Id = TSRComputePassId.MotionDilate,
                Name = "TSR_MotionDilate", ShaderSource = TSRComputePassSources.MotionDilate,
                EntryPoint = "CS_MotionDilate", SrvCount = 1, UavCount = 1 },
            new() { Id = TSRComputePassId.SpatialUpscale,
                Name = "TSR_SpatialUpscale", ShaderSource = TSRComputePassSources.SpatialUpscale,
                EntryPoint = "CS_SpatialUpscale", SrvCount = 1, UavCount = 1 },
            new() { Id = TSRComputePassId.ReprojectHistory,
                Name = "TSR_ReprojectHistory", ShaderSource = TSRComputePassSources.ReprojectHistory,
                EntryPoint = "CS_ReprojectHistory", SrvCount = 2, UavCount = 1 },
            new() { Id = TSRComputePassId.TemporalAccumulate,
                Name = "TSR_TemporalAccumulate", ShaderSource = TSRComputePassSources.TemporalAccumulate,
                EntryPoint = "CS_TemporalAccumulate", SrvCount = 5, UavCount = 1 },
            new() { Id = TSRComputePassId.DisocclusionDetect,
                Name = "TSR_DisocclusionDetect", ShaderSource = TSRComputePassSources.DisocclusionDetect,
                EntryPoint = "CS_DisocclusionDetect", SrvCount = 3, UavCount = 1 },
            new() { Id = TSRComputePassId.DisocclusionBilateralFix,
                Name = "TSR_DisocclusionBilateralFix", ShaderSource = TSRComputePassSources.DisocclusionBilateralFix,
                EntryPoint = "CS_BilateralFix", SrvCount = 4, UavCount = 1 },
            new() { Id = TSRComputePassId.Sharpen,
                Name = "TSR_Sharpen", ShaderSource = TSRComputePassSources.Sharpen,
                EntryPoint = "CS_Sharpen", SrvCount = 1, UavCount = 1 },
            new() { Id = TSRComputePassId.OutputFinal,
                Name = "TSR_OutputFinal", ShaderSource = TSRComputePassSources.OutputFinal,
                EntryPoint = "CS_OutputFinal", SrvCount = 1, UavCount = 1 }
        };

        /// <summary>自检: 数量/顺序/名称唯一/入口真实存在/资源槽不超根签名布局。</summary>
        public static bool Validate(out string error)
        {
            if (Passes.Length != (int)TSRComputePassId.Count)
            { error = "pass 数与枚举 Count 不一致。"; return false; }
            var names = new HashSet<string>(StringComparer.Ordinal);
            var entries = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < Passes.Length; i++)
            {
                var p = Passes[i];
                if ((int)p.Id != i) { error = "pass 顺序与 Id 不一致: " + p.Name; return false; }
                if (string.IsNullOrEmpty(p.Name) || !names.Add(p.Name))
                { error = "空或重复 pass 名。"; return false; }
                if (string.IsNullOrEmpty(p.EntryPoint) || !entries.Add(p.EntryPoint))
                { error = "空或重复入口名: " + p.Name; return false; }
                if (string.IsNullOrEmpty(p.ShaderSource) ||
                    !p.ShaderSource.Contains(p.EntryPoint, StringComparison.Ordinal))
                { error = p.Name + " 的入口未出现在源码中。"; return false; }
                if (!p.ShaderSource.Contains("[numthreads(8, 8, 1)]", StringComparison.Ordinal))
                { error = p.Name + " 的 numthreads 与 GroupSize 不一致。"; return false; }
                if (p.GroupSize != 8) { error = p.Name + " GroupSize 应为 8。"; return false; }
                if (p.SrvCount < 1 || p.SrvCount > MaxSrvCount || p.UavCount != MaxUavCount)
                { error = p.Name + " 的资源槽数超出根签名布局。"; return false; }
                // 源码中必须声明对应数量的寄存器绑定。
                for (int t = 0; t < p.SrvCount; t++)
                {
                    string reg = "register(t" + t.ToString(CultureInfo.InvariantCulture) + ")";
                    if (!p.ShaderSource.Contains(reg, StringComparison.Ordinal))
                    { error = p.Name + " 源码缺少 " + reg + "。"; return false; }
                }
                if (!p.ShaderSource.Contains("register(u0)", StringComparison.Ordinal))
                { error = p.Name + " 源码缺少 register(u0)。"; return false; }
            }
            if (Marshal.SizeOf<TSRComputeRootConstants>() != TSRComputeRootConstants.Num32BitValues * 4)
            { error = "根常量结构与声明的 32-bit 值数不一致。"; return false; }
            error = "";
            return true;
        }

        public static TSRComputePassSlot? Find(TSRComputePassId id)
        {
            int i = (int)id;
            return i >= 0 && i < Passes.Length ? Passes[i] : null;
        }

        public static TSRComputePassSlot? FindByName(string name)
        {
            foreach (var p in Passes) if (p.Name == name) return p;
            return null;
        }

        /// <summary>构造与声明表严格对应的真实根签名描述。</summary>
        public static RHIRootSignatureDesc BuildRootSignatureDesc()
        {
            var parameters = new RHIRootParameter[RootParameterCount];
            parameters[RootConstantParameterIndex] = new RHIRootParameter
            {
                ParameterType = RHIRootParameterType.Constants,
                ShaderVisibility = RHIShaderVisibility.All,
                Constants = new RHIRootConstants
                {
                    Num32BitValues = TSRComputeRootConstants.Num32BitValues,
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
                        NumDescriptors = MaxUavCount,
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
                AllowInputAssembler = false
            };
        }
    }

    /// <summary>compute 接线编排的可观察诊断（不是性能测量）。</summary>
    public sealed class TSRComputePassDiagnostics
    {
        private readonly Dictionary<TSRComputePassId, int> _perPass = new();
        public int ShadersCompiled { get; internal set; }
        public int ShaderCompilationFailures { get; internal set; }
        public int PsosCreated { get; internal set; }
        public int RootSignaturesCreated { get; internal set; }
        public int Dispatches { get; internal set; }
        public int RootSignatureBindings { get; internal set; }
        public int PsoBindings { get; internal set; }
        public int RootConstantsWrites { get; internal set; }
        public int SrvBindings { get; internal set; }
        public int UavBindings { get; internal set; }
        public int GuardRejections { get; internal set; }
        public int UnknownPasses { get; internal set; }
        public int MissingPso { get; internal set; }
        public int MissingBindings { get; internal set; }
        public int InvalidBindings { get; internal set; }

        internal void RecordDispatch(TSRComputePassId id)
        {
            _perPass.TryGetValue(id, out int n);
            _perPass[id] = n + 1;
        }
        public int GetDispatchCount(TSRComputePassId id)
            => _perPass.TryGetValue(id, out int n) ? n : 0;

        public string Describe()
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("tsrCompute(compiled=").Append(ShadersCompiled.ToString(CultureInfo.InvariantCulture));
            sb.Append(" compileFails=").Append(ShaderCompilationFailures.ToString(CultureInfo.InvariantCulture));
            sb.Append(" pso=").Append(PsosCreated.ToString(CultureInfo.InvariantCulture));
            sb.Append(" rootsig=").Append(RootSignaturesCreated.ToString(CultureInfo.InvariantCulture));
            sb.Append(" dispatch=").Append(Dispatches.ToString(CultureInfo.InvariantCulture));
            sb.Append(" bind(rootsig/pso/const/srv/uav)=")
              .Append(RootSignatureBindings.ToString(CultureInfo.InvariantCulture)).Append('/')
              .Append(PsoBindings.ToString(CultureInfo.InvariantCulture)).Append('/')
              .Append(RootConstantsWrites.ToString(CultureInfo.InvariantCulture)).Append('/')
              .Append(SrvBindings.ToString(CultureInfo.InvariantCulture)).Append('/')
              .Append(UavBindings.ToString(CultureInfo.InvariantCulture));
            sb.Append(" guard(unknown/missingPso/missingBind/invalidBind/other)=")
              .Append(UnknownPasses.ToString(CultureInfo.InvariantCulture)).Append('/')
              .Append(MissingPso.ToString(CultureInfo.InvariantCulture)).Append('/')
              .Append(MissingBindings.ToString(CultureInfo.InvariantCulture)).Append('/')
              .Append(InvalidBindings.ToString(CultureInfo.InvariantCulture)).Append('/')
              .Append(GuardRejections.ToString(CultureInfo.InvariantCulture));
            sb.Append(" perPass=[");
            for (int i = 0; i < (int)TSRComputePassId.Count; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(GetDispatchCount((TSRComputePassId)i).ToString(CultureInfo.InvariantCulture));
            }
            sb.Append("])");
            return sb.ToString();
        }
    }

    /// <summary>
    /// 纹理 → SRV/UAV 句柄缓存：Initialize 时真实创建描述符并复用，
    /// 后端未实现纹理便捷重载时登记 invalid，不伪造句柄。
    /// </summary>
    public sealed class TSRComputeBindingCache
    {
        private readonly Dictionary<RHITexture, (RHIDescriptorHandle Srv, RHIDescriptorHandle Uav)> _handles = new();
        public int Count => _handles.Count;
        public int SrvValidCount { get; private set; }
        public int UavValidCount { get; private set; }
        public int InvalidCount { get; private set; }
        public int DuplicateRegistrations { get; private set; }
        public int MissingLookups { get; private set; }

        /// <summary>为纹理创建并缓存 SRV/UAV 句柄。</summary>
        public bool Register(RHIDevice device, RHITexture texture)
        {
            if (device == null || texture == null) return false;
            if (_handles.ContainsKey(texture))
            {
                DuplicateRegistrations++;
                return false;
            }
            var srv = device.CreateSRV(texture);
            var uav = device.CreateUAV(texture);
            _handles[texture] = (srv, uav);
            if (srv.IsValid) SrvValidCount++; else InvalidCount++;
            if (uav.IsValid) UavValidCount++; else InvalidCount++;
            return true;
        }

        /// <summary>幂等注册（每帧对外部纹理调用，不产生重复登记）。</summary>
        public bool EnsureRegistered(RHIDevice device, RHITexture texture)
        {
            if (device == null || texture == null) return false;
            return _handles.ContainsKey(texture) || Register(device, texture);
        }

        public bool TryGet(RHITexture texture, out RHIDescriptorHandle srv, out RHIDescriptorHandle uav)
        {
            if (texture != null && _handles.TryGetValue(texture, out var pair))
            {
                srv = pair.Srv; uav = pair.Uav;
                return true;
            }
            srv = default; uav = default;
            MissingLookups++;
            return false;
        }

        /// <summary>
        /// 按 pass 需要的顺序组装绑定。未注册的纹理返回 default 句柄
        /// （编排器守卫会拒绝并计数），不伪造句柄。
        /// </summary>
        public TSRComputeBindings Build(RHITexture[] srvTextures, RHITexture uavTexture)
        {
            var b = new TSRComputeBindings
            {
                Srv = new RHIDescriptorHandle[srvTextures?.Length ?? 0],
                Uav = new RHIDescriptorHandle[1]
            };
            if (srvTextures != null)
            {
                for (int i = 0; i < srvTextures.Length; i++)
                {
                    TryGet(srvTextures[i], out b.Srv[i], out _);
                }
            }
            TryGet(uavTexture, out _, out b.Uav[0]);
            return b;
        }

        public string Describe()
        {
            return "bindingCache(count=" + Count.ToString(CultureInfo.InvariantCulture) +
                   " srvValid=" + SrvValidCount.ToString(CultureInfo.InvariantCulture) +
                   " uavValid=" + UavValidCount.ToString(CultureInfo.InvariantCulture) +
                   " invalid=" + InvalidCount.ToString(CultureInfo.InvariantCulture) +
                   " dup=" + DuplicateRegistrations.ToString(CultureInfo.InvariantCulture) +
                   " missing=" + MissingLookups.ToString(CultureInfo.InvariantCulture) + ")";
        }
    }

    /// <summary>
    /// TSR compute pass 编排器：Initialize 真实编译/创建，Execute 真实绑定并提交
    /// Dispatch。纯 CPU 确定性，不持有命令队列、不伪造 GPU 执行结果。
    /// </summary>
    public sealed class TSRComputePassPipeline : IDisposable
    {
        private readonly RHIDevice _device;
        private readonly Dictionary<TSRComputePassId, RHIPipelineState> _psos = new();
        private RHIRootSignature? _rootSignature;
        private readonly TSRComputePassDiagnostics _diagnostics = new();
        private bool _initialized;
        private bool _disposed;

        public bool IsInitialized => _initialized;
        public TSRComputePassDiagnostics Diagnostics => _diagnostics;
        public RHIRootSignature? RootSignature => _rootSignature;
        public int PsoCount => _psos.Count;

        public TSRComputePassPipeline(RHIDevice device)
        {
            _device = device;
        }

        /// <summary>
        /// 真实创建共享根签名、逐个编译 HLSL 并创建 compute PSO。
        /// 编译失败或 PSO 未创建时如实登记，不放行后续 Execute 的对应 pass。
        /// </summary>
        public bool Initialize()
        {
            if (_initialized) return false;
            if (_device == null)
            {
                _diagnostics.GuardRejections++;
                return false;
            }
            if (!TSRComputePassTable.Validate(out string err))
                throw new InvalidOperationException("TSR compute pass 声明表不自洽: " + err);

            var rootDesc = TSRComputePassTable.BuildRootSignatureDesc();
            _rootSignature = _device.CreateRootSignature(rootDesc, "TSRComputeRoot");
            if (_rootSignature != null) _diagnostics.RootSignaturesCreated++;

            foreach (var slot in TSRComputePassTable.Passes)
            {
                var bc = _device.CompileShader(slot.ShaderSource, slot.EntryPoint,
                    RHIShaderStage.Compute, _device.MaxShaderModel, slot.Name);
                _diagnostics.ShadersCompiled++;
                if (!bc.IsValid) _diagnostics.ShaderCompilationFailures++;

                var desc = new RHIComputePipelineDesc
                {
                    Name = slot.Name,
                    CS = bc,
                    RootSignature = _rootSignature
                };
                var pso = _device.CreateComputePipelineState(desc, slot.Name);
                if (pso != null)
                {
                    _psos[slot.Id] = pso;
                    _diagnostics.PsosCreated++;
                }
            }
            _initialized = true;
            return true;
        }

        /// <summary>
        /// 真实接线并提交一次 Dispatch：根签名 → PSO → 60 个根常量 →
        /// SRV/UAV 描述符表 → Dispatch。任一守卫不通过则不提交任何命令。
        /// </summary>
        public bool Execute(RHICommandList cmd, TSRComputePassId pass, int width, int height,
            in TSRComputeRootConstants constants, TSRComputeBindings? bindings)
        {
            if (cmd == null) throw new ArgumentNullException(nameof(cmd));
            if (_disposed || !_initialized || _rootSignature == null)
            {
                _diagnostics.GuardRejections++;
                return false;
            }
            var slot = TSRComputePassTable.Find(pass);
            if (slot == null)
            {
                _diagnostics.UnknownPasses++;
                return false;
            }
            if (!_psos.TryGetValue(pass, out var pso) || pso == null)
            {
                _diagnostics.MissingPso++;
                return false;
            }
            if (width <= 0 || height <= 0)
            {
                _diagnostics.GuardRejections++;
                return false;
            }
            if (bindings == null || bindings.SrvCount < slot.SrvCount || bindings.UavCount < slot.UavCount)
            {
                _diagnostics.MissingBindings++;
                return false;
            }
            for (int i = 0; i < slot.SrvCount; i++)
                if (!bindings.Srv[i].IsValid) { _diagnostics.InvalidBindings++; return false; }
            for (int j = 0; j < slot.UavCount; j++)
                if (!bindings.Uav[j].IsValid) { _diagnostics.InvalidBindings++; return false; }

            cmd.SetComputeRootSignature(_rootSignature);
            cmd.SetPipelineState(pso);
            var c = constants;
            cmd.SetComputeRoot32BitConstants(TSRComputePassTable.RootConstantParameterIndex,
                TSRComputeRootConstants.Num32BitValues, in c, 0);
            for (int i = 0; i < slot.SrvCount; i++)
                cmd.SetComputeRootDescriptorTable((uint)(TSRComputePassTable.SrvTableBaseIndex + i),
                    bindings.Srv[i]);
            for (int j = 0; j < slot.UavCount; j++)
                cmd.SetComputeRootDescriptorTable((uint)(TSRComputePassTable.UavTableBaseIndex + j),
                    bindings.Uav[j]);
            var (gx, gy, gz) = slot.ResolveGroups(width, height);
            cmd.Dispatch(gx, gy, gz);

            _diagnostics.RootSignatureBindings++;
            _diagnostics.PsoBindings++;
            _diagnostics.RootConstantsWrites++;
            _diagnostics.SrvBindings += slot.SrvCount;
            _diagnostics.UavBindings += slot.UavCount;
            _diagnostics.Dispatches++;
            _diagnostics.RecordDispatch(pass);
            return true;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            foreach (var pso in _psos.Values) pso?.Dispose();
            _psos.Clear();
            _rootSignature?.Dispose();
            _rootSignature = null;
            _initialized = false;
        }
    }
}
