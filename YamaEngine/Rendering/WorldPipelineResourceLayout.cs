// WorldPipelineResourceLayout.cs — 世界渲染管线的真实资源/PSO 规格表与可观察诊断
//
// 背景：WorldRenderPipeline.CreatePSO 与 CreateTexture 一直是框架占位
// （"当前为框架占位，实际创建逻辑由 RHI Backend 完成" / "在真实实现中，调用
// RHI 设备创建纹理和描述符"）。于是 _psoCache / _rootSignatureCache /
// _renderTargets / _rtvHandles / _srvHandles / _dsvHandles / _uavHandles 七个
// 字典永远是空的，GetRenderTarget / GetRTV / GetDSV / GetSRV / GetUAV 恒返回
// null/default，GetDiagnosticsString 的 "Render Targets: 0" / "PSO Cache: 0"
// 也永远是 0——管线自称"独立 RT/DS 分配与生命周期管理"，实际没有任何分配。
//
// 本模块把占位变成数据 + 真实 RHI 接线：
//   * WorldPipelineTextureSlot：纹理规格（名称 / 格式 / 全/半分辨率 / 用途）、
//     ResolveSize / ResolveFlags / ToDesc，逐条对齐原 CreateRenderTargets；
//   * WorldPipelinePsoSlot：PSO 规格（着色器源码常量 / 入口 / RT-DS 格式 /
//     深度开关 / MRT 数 / compute），逐条对齐原 CreatePipelineStates，
//     编译入口取自 WorldShaders 中真实定义的 HLSL 函数名；
//   * WorldPipelineResourceLayout：完整声明表 + Validate + Count +
//     EstimateTextureBytes（与 RenderGraph.EstimateResourceBytes 同口径）；
//   * WorldPipelineResourceDiagnostics：创建/释放/编译/描述符有效性的可观察统计。
//
// 口径：这是 WorldRenderPipeline 自身 RT 池与 PSO 缓存的声明与 RHI 分配接线，
// 与 WorldRenderGraphResourceTable（RenderGraph 瞬态资源声明）是两套不同口径；
// 纯 CPU 回归用 RHI 替身设备验证规格与调用，不等于真机 GPU 出图。
using System;
using System.Collections.Generic;
using System.Globalization;
using YamaEngine.RHI;

namespace YamaEngine.Rendering
{
    /// <summary>纹理相对渲染分辨率的档位。</summary>
    public enum WorldPipelineTextureSizeClass
    {
        Full,
        Half
    }

    /// <summary>纹理用途（决定 DSV 还是 RTV / 纹理标志）。</summary>
    public enum WorldPipelineTextureUsage
    {
        Color,
        DepthStencil
    }

    /// <summary>一个渲染目标纹理的规格。</summary>
    public sealed class WorldPipelineTextureSlot
    {
        public string Name = "";
        public RHIFormat Format = RHIFormat.Unknown;
        public WorldPipelineTextureSizeClass SizeClass = WorldPipelineTextureSizeClass.Full;
        public WorldPipelineTextureUsage Usage = WorldPipelineTextureUsage.Color;
        /// <summary>是否额外允许 UAV 绑定（非深度纹理）。</summary>
        public bool AllowUav = true;

        /// <summary>按渲染分辨率解析真实尺寸（最小 1）。</summary>
        public (int Width, int Height) ResolveSize(int renderWidth, int renderHeight)
        {
            int w = Math.Max(1, renderWidth), h = Math.Max(1, renderHeight);
            return SizeClass == WorldPipelineTextureSizeClass.Half
                ? (Math.Max(1, w / 2), Math.Max(1, h / 2))
                : (w, h);
        }

        /// <summary>按用途推导真实纹理标志。</summary>
        public RHITextureFlags ResolveFlags()
        {
            RHITextureFlags flags = RHITextureFlags.ShaderResource;
            if (Usage == WorldPipelineTextureUsage.DepthStencil)
                flags |= RHITextureFlags.DepthStencil;
            else
                flags |= RHITextureFlags.RenderTarget;
            if (AllowUav && Usage != WorldPipelineTextureUsage.DepthStencil)
                flags |= RHITextureFlags.UnorderedAccess;
            return flags;
        }

        /// <summary>构造真实 RHITextureDesc。</summary>
        public RHITextureDesc ToDesc(int renderWidth, int renderHeight)
        {
            var (w, h) = ResolveSize(renderWidth, renderHeight);
            return new RHITextureDesc
            {
                Dimension = RHIResourceDimension.Texture2D,
                Format = Format,
                Width = w,
                Height = h,
                DepthOrArraySize = 1,
                MipLevels = 1,
                SampleCount = 1,
                Flags = ResolveFlags(),
                Name = Name
            };
        }
    }

    /// <summary>一个 PSO 的规格（含真实 HLSL 源码与入口）。</summary>
    public sealed class WorldPipelinePsoSlot
    {
        public string Name = "";
        /// <summary>顶点/像素/计算着色器源码（WorldShaders 常量）。</summary>
        public string? VsSource, PsSource, CsSource;
        /// <summary>对应源码中真实定义的入口函数名。</summary>
        public string? VsEntry, PsEntry, CsEntry;
        public RHIFormat RtFormat = RHIFormat.Unknown;
        public RHIFormat DsFormat = RHIFormat.Unknown;
        public bool DepthEnable = true;
        public bool DepthWrite = true;
        public int RenderTargetCount = 1;
        public bool IsCompute;

        /// <summary>
        /// 解析 RTVFormats：无颜色目标（RtFormat=Unknown）返回空数组，
        /// 否则按 MRT 数重复同一格式。
        /// </summary>
        public RHIFormat[] ResolveRtvFormats()
        {
            if (IsCompute || RtFormat == RHIFormat.Unknown || RenderTargetCount <= 0)
                return Array.Empty<RHIFormat>();
            var formats = new RHIFormat[RenderTargetCount];
            for (int i = 0; i < formats.Length; i++) formats[i] = RtFormat;
            return formats;
        }

        /// <summary>是否有真实可编译的着色器源码。</summary>
        public bool HasShaderSource =>
            (!string.IsNullOrEmpty(VsSource) && !string.IsNullOrEmpty(VsEntry)) ||
            (!string.IsNullOrEmpty(PsSource) && !string.IsNullOrEmpty(PsEntry)) ||
            (!string.IsNullOrEmpty(CsSource) && !string.IsNullOrEmpty(CsEntry));
    }

    /// <summary>管线资源/PSO 完整声明表。</summary>
    public static class WorldPipelineResourceLayout
    {
        /// <summary>纹理规格（逐条对齐原 CreateRenderTargets 的 14 次调用）。</summary>
        public static readonly WorldPipelineTextureSlot[] Textures =
        {
            // GeometryBuffer 纹理（4 个 MRT）
            new() { Name = "GeometryBuffer_Albedo",       Format = RHIFormat.R16G16B16A16_Float },
            new() { Name = "GeometryBuffer_Normal",       Format = RHIFormat.R16G16B16A16_SNorm },
            new() { Name = "GeometryBuffer_Specular",     Format = RHIFormat.R8G8B8A8_UNorm },
            new() { Name = "GeometryBuffer_MotionVectors",Format = RHIFormat.R16G16_Float },
            // 深度缓冲（Z-Prepass / GeometryBuffer 共享）
            new() { Name = "DepthBuffer",     Format = RHIFormat.D24_UNorm_S8_UInt,
                    Usage = WorldPipelineTextureUsage.DepthStencil, AllowUav = false },
            new() { Name = "DepthBuffer_ZPre",Format = RHIFormat.D32_Float,
                    Usage = WorldPipelineTextureUsage.DepthStencil, AllowUav = false },
            // 光照 / SSAO 输出
            new() { Name = "Lighting_Output", Format = RHIFormat.R16G16B16A16_Float },
            new() { Name = "SSAO_Output",     Format = RHIFormat.R8_UNorm },
            // 后处理中间缓冲（半分辨率 2 个 + 全分辨率 1 个）
            new() { Name = "PostProcess_HalfRes", Format = RHIFormat.R16G16B16A16_Float,
                    SizeClass = WorldPipelineTextureSizeClass.Half },
            new() { Name = "PostProcess_Bloom",   Format = RHIFormat.R16G16B16A16_Float,
                    SizeClass = WorldPipelineTextureSizeClass.Half },
            new() { Name = "PostProcess_Temp",    Format = RHIFormat.R16G16B16A16_Float },
            // 半透明合成与最终输出
            new() { Name = "Translucency_Output", Format = RHIFormat.R16G16B16A16_Float },
            new() { Name = "SceneColor_HDR",      Format = RHIFormat.R16G16B16A16_Float },
            new() { Name = "SceneColor_LDR",      Format = RHIFormat.R8G8B8A8_UNorm }
        };

        /// <summary>PSO 规格（逐条对齐原 CreatePipelineStates 的 9 次调用）。</summary>
        public static readonly WorldPipelinePsoSlot[] Psos =
        {
            new()
            {
                Name = "ZPrepass",
                VsSource = WorldShaders.ZPrepassVS, VsEntry = "VS_ZPrepass",
                PsSource = WorldShaders.ZPrepassPS, PsEntry = "PS_ZPrepass",
                RtFormat = RHIFormat.Unknown, DsFormat = RHIFormat.D32_Float,
                DepthEnable = true, DepthWrite = true
            },
            new()
            {
                Name = "GeometryBuffer",
                VsSource = WorldShaders.GeometryBufferVS, VsEntry = "VS_GeometryBuffer",
                PsSource = WorldShaders.GeometryBufferPS, PsEntry = "PS_GeometryBuffer",
                RtFormat = RHIFormat.R16G16B16A16_Float, DsFormat = RHIFormat.D24_UNorm_S8_UInt,
                DepthEnable = true, DepthWrite = true, RenderTargetCount = 4
            },
            new()
            {
                Name = "LightResolve_Fullscreen",
                CsSource = WorldShaders.LightResolveCS, CsEntry = "CS_LightResolve",
                RtFormat = RHIFormat.R16G16B16A16_Float, DsFormat = RHIFormat.Unknown,
                DepthEnable = false, DepthWrite = false, IsCompute = true
            },
            new()
            {
                Name = "SSAO",
                CsSource = WorldShaders.SSAOCS, CsEntry = "CS_SSAO",
                RtFormat = RHIFormat.R8_UNorm, DsFormat = RHIFormat.Unknown,
                DepthEnable = false, DepthWrite = false, IsCompute = true
            },
            new()
            {
                Name = "ToneMapping",
                PsSource = WorldShaders.ToneMappingPS, PsEntry = "PS_ToneMapping",
                RtFormat = RHIFormat.R16G16B16A16_Float, DsFormat = RHIFormat.Unknown,
                DepthEnable = false, DepthWrite = false
            },
            new()
            {
                Name = "FXAA",
                PsSource = WorldShaders.FXAAPS, PsEntry = "PS_FXAA",
                RtFormat = RHIFormat.R8G8B8A8_UNorm, DsFormat = RHIFormat.Unknown,
                DepthEnable = false, DepthWrite = false
            },
            new()
            {
                Name = "TAAResolve",
                PsSource = WorldShaders.TAAResolvePS, PsEntry = "PS_TAAResolve",
                RtFormat = RHIFormat.R16G16B16A16_Float, DsFormat = RHIFormat.Unknown,
                DepthEnable = false, DepthWrite = false
            },
            new()
            {
                Name = "Bloom",
                PsSource = WorldShaders.BloomPS, PsEntry = "PS_BloomExtract",
                RtFormat = RHIFormat.R16G16B16A16_Float, DsFormat = RHIFormat.Unknown,
                DepthEnable = false, DepthWrite = false
            },
            new()
            {
                Name = "MotionBlur",
                PsSource = WorldShaders.MotionBlurPS, PsEntry = "PS_MotionBlur",
                RtFormat = RHIFormat.R16G16B16A16_Float, DsFormat = RHIFormat.Unknown,
                DepthEnable = false, DepthWrite = false
            }
        };

        /// <summary>自检：名称唯一、源码/入口成对、MRT 数与格式合理。</summary>
        public static bool Validate(out string error)
        {
            var texNames = new HashSet<string>(StringComparer.Ordinal);
            foreach (var t in Textures)
            {
                if (string.IsNullOrEmpty(t.Name)) { error = "存在空纹理名。"; return false; }
                if (!texNames.Add(t.Name)) { error = "重复纹理名: " + t.Name; return false; }
                if (t.Format == RHIFormat.Unknown) { error = t.Name + " 格式不应为 Unknown。"; return false; }
            }
            var psoNames = new HashSet<string>(StringComparer.Ordinal);
            foreach (var p in Psos)
            {
                if (string.IsNullOrEmpty(p.Name)) { error = "存在空 PSO 名。"; return false; }
                if (!psoNames.Add(p.Name)) { error = "重复 PSO 名: " + p.Name; return false; }
                if (p.RenderTargetCount < 1 || p.RenderTargetCount > 8)
                { error = p.Name + " 的 MRT 数超出 [1,8]。"; return false; }
                if (!string.IsNullOrEmpty(p.VsSource) != !string.IsNullOrEmpty(p.VsEntry) ||
                    !string.IsNullOrEmpty(p.PsSource) != !string.IsNullOrEmpty(p.PsEntry) ||
                    !string.IsNullOrEmpty(p.CsSource) != !string.IsNullOrEmpty(p.CsEntry))
                { error = p.Name + " 的着色器源码与入口名必须成对。"; return false; }
                if (!p.HasShaderSource) { error = p.Name + " 没有任何可编译着色器。"; return false; }
                if (p.IsCompute && (p.CsSource == null || p.CsEntry == null))
                { error = p.Name + " 是 compute PSO 但缺少 CS。"; return false; }
                if (!p.IsCompute && p.VsSource == null && p.PsSource == null)
                { error = p.Name + " 是图形 PSO 但缺少 VS/PS。"; return false; }
            }
            error = "";
            return true;
        }

        /// <summary>声明表规模（供诊断与回归）。</summary>
        public static (int Textures, int Psos, int HalfResTextures, int ComputePsos,
            int DepthTextures, int ColorTextures) Count()
        {
            int half = 0, compute = 0, depth = 0, color = 0;
            foreach (var t in Textures)
            {
                if (t.SizeClass == WorldPipelineTextureSizeClass.Half) half++;
                if (t.Usage == WorldPipelineTextureUsage.DepthStencil) depth++;
                else color++;
            }
            foreach (var p in Psos) if (p.IsCompute) compute++;
            return (Textures.Length, Psos.Length, half, compute, depth, color);
        }

        /// <summary>
        /// 按声明表估算纹理字节数，口径与 RenderGraph.EstimateResourceBytes 一致
        /// （width × height × BytesPerPixel，mip=1 不加系数）。
        /// </summary>
        public static long EstimateTextureBytes(int renderWidth, int renderHeight)
        {
            long bytes = 0;
            foreach (var t in Textures)
            {
                var (w, h) = t.ResolveSize(renderWidth, renderHeight);
                bytes += (long)w * h * RHIFormatUtils.BytesPerPixel(t.Format);
            }
            return bytes;
        }

        /// <summary>按名查纹理规格。</summary>
        public static WorldPipelineTextureSlot? FindTexture(string name)
        {
            foreach (var t in Textures) if (t.Name == name) return t;
            return null;
        }

        /// <summary>按名查 PSO 规格。</summary>
        public static WorldPipelinePsoSlot? FindPso(string name)
        {
            foreach (var p in Psos) if (p.Name == name) return p;
            return null;
        }
    }

    /// <summary>管线资源分配的可观察诊断（不是性能测量）。</summary>
    public sealed class WorldPipelineResourceDiagnostics
    {
        public int TexturesCreated { get; internal set; }
        public int TexturesReleased { get; internal set; }
        public int PsoCreated { get; internal set; }
        public int GraphicsPsoCreated { get; internal set; }
        public int ComputePsoCreated { get; internal set; }
        public int RootSignaturesCreated { get; internal set; }
        public int ShadersCompiled { get; internal set; }
        public int ShaderCompilationFailures { get; internal set; }
        public int SrvHandles { get; internal set; }
        public int RtvHandles { get; internal set; }
        public int DsvHandles { get; internal set; }
        public int UavHandles { get; internal set; }
        public int ValidHandles { get; internal set; }
        public int InvalidHandles { get; internal set; }
        public int RenderWidth { get; internal set; }
        public int RenderHeight { get; internal set; }

        public int DescriptorHandles => SrvHandles + RtvHandles + DsvHandles + UavHandles;

        public string Describe()
        {
            return "resources(tex=" + TexturesCreated.ToString(CultureInfo.InvariantCulture) +
                   " released=" + TexturesReleased.ToString(CultureInfo.InvariantCulture) +
                   " pso=" + PsoCreated.ToString(CultureInfo.InvariantCulture) +
                   "(g/c=" + GraphicsPsoCreated.ToString(CultureInfo.InvariantCulture) + "/" +
                   ComputePsoCreated.ToString(CultureInfo.InvariantCulture) + ")" +
                   " rootsig=" + RootSignaturesCreated.ToString(CultureInfo.InvariantCulture) +
                   " shaders=" + ShadersCompiled.ToString(CultureInfo.InvariantCulture) +
                   " shaderFails=" + ShaderCompilationFailures.ToString(CultureInfo.InvariantCulture) +
                   " handles(srv/rtv/dsv/uav)=" + SrvHandles.ToString(CultureInfo.InvariantCulture) + "/" +
                   RtvHandles.ToString(CultureInfo.InvariantCulture) + "/" +
                   DsvHandles.ToString(CultureInfo.InvariantCulture) + "/" +
                   UavHandles.ToString(CultureInfo.InvariantCulture) +
                   " valid/invalid=" + ValidHandles.ToString(CultureInfo.InvariantCulture) + "/" +
                   InvalidHandles.ToString(CultureInfo.InvariantCulture) +
                   " size=" + RenderWidth.ToString(CultureInfo.InvariantCulture) + "x" +
                   RenderHeight.ToString(CultureInfo.InvariantCulture) + ")";
        }
    }
}
