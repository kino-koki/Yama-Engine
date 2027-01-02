// WorldPipelineResourceLayoutTests.cs — 世界渲染管线资源规格表 + 真实 RHI 分配接线深度回归
// 覆盖: 声明表自洽与规模 / 纹理尺寸档位与标志 / PSO RTV 解析与真实 HLSL 入口 /
//       内存估计口径 / Initialize 后真实纹理与描述符 / 真实 PSO 编译与 desc /
//       句柄唯一性 / Resize 释放重建 / 后端未实现 SRV/UAV 时如实登记 invalid /
//       Dispose / 未初始化守卫 / 与 RenderGraph 声明表的口径一致性 / 诊断文本。
// 全部纯 CPU 确定性, 使用 RHI 替身设备, 不触碰 GPU、不使用 Sleep。
using System;
using System.Collections.Generic;
using YamaEngine.Rendering;
using YamaEngine.RHI;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

/// <summary>纯 CPU 纹理替身：保存真实 desc，记录释放。</summary>
public sealed class LayoutStubTexture : RHITexture
{
    private readonly RHITextureDesc _desc;
    private readonly Action<LayoutStubTexture>? _onDispose;
    public int DisposeCount;
    public LayoutStubTexture(in RHITextureDesc desc, Action<LayoutStubTexture>? onDispose = null)
    {
        _desc = desc;
        _onDispose = onDispose;
        Name = desc.Name ?? "";
    }
    public override RHITextureDesc? TextureDesc => _desc;
    public override RHIResourceState CurrentState { get; set; }
    public override string Name { get; set; }
    public override ulong AllocatedBytes =>
        (ulong)_desc.Width * (ulong)_desc.Height * (ulong)RHIFormatUtils.BytesPerPixel(_desc.Format);
    public override void Dispose()
    {
        DisposeCount++;
        _onDispose?.Invoke(this);
    }
}

/// <summary>纯 CPU 管线状态替身。</summary>
public sealed class LayoutStubPipelineState : RHIPipelineState
{
    public int DisposeCount;
    public LayoutStubPipelineState(string name, RHIPipelineType type)
    { Name = name; PipelineType = type; }
    public override string Name { get; set; }
    public override RHIPipelineType PipelineType { get; }
    public override void Dispose() => DisposeCount++;
}

/// <summary>纯 CPU 根签名替身。</summary>
public sealed class LayoutStubRootSignature : RHIRootSignature
{
    public int DisposeCount;
    public override string Name { get; set; } = "WorldPipelineRoot";
    public override void Dispose() => DisposeCount++;
}

/// <summary>
/// RHI 替身设备：记录 CreateTexture / CreatePSO / CompileShader / 描述符创建，
/// 返回纯 CPU 替身对象与唯一句柄。未被管线 Initialize 路径调用的抽象成员返回
/// null!/default，不产生任何 GPU 行为。
/// </summary>
public sealed class LayoutRecordingDevice : RHIDevice
{
    public readonly List<(string Name, RHITextureDesc Desc)> CreatedTextures = new();
    public readonly List<(string Name, RHIGraphicsPipelineDesc Desc)> GraphicsPsos = new();
    public readonly List<(string Name, RHIComputePipelineDesc Desc)> ComputePsos = new();
    public readonly List<(string Entry, RHIShaderStage Stage, string SourceName, int SourceLength)> Compiled = new();
    public readonly List<(RHIDescriptorType Type, ulong Native)> Descriptors = new();
    public readonly List<RHIRootSignatureDesc> RootSignatures = new();
    public readonly List<string> DisposedTextureNames = new();
    public bool SimulateInvalidSrvUav;
    private ulong _nextHandle = 1;

    private RHIDescriptorHandle MakeHandle(RHIDescriptorType type)
    {
        ulong n = _nextHandle++;
        Descriptors.Add((type, n));
        return new RHIDescriptorHandle(n, type);
    }

    public override RHITexture CreateTexture(in RHITextureDesc desc, string name = "")
    {
        var d = desc;
        if (string.IsNullOrEmpty(d.Name)) d.Name = name;
        CreatedTextures.Add((name, d));
        return new LayoutStubTexture(d, t => DisposedTextureNames.Add(t.Name));
    }

    // RHIDescriptorType 没有 RTV / DSV 取值，替身用未占用的枚举值编码类型，
    // 仅用于回归区分四类描述符；Native 仍是唯一递增整数。
    public override RHIDescriptorHandle CreateRTV(RHITexture texture, uint mipSlice = 0,
        uint arraySlice = 0) => MakeHandle(RHIDescriptorType.ConstantBufferView);

    public override RHIDescriptorHandle CreateDSV(RHITexture texture, uint mipSlice = 0,
        uint arraySlice = 0) => MakeHandle(RHIDescriptorType.AccelerationStructure);

    public override RHIDescriptorHandle CreateSRV(RHITexture texture, uint mostDetailedMip = 0,
        uint mipLevels = 0)
        => SimulateInvalidSrvUav ? default : MakeHandle(RHIDescriptorType.ShaderResource);

    public override RHIDescriptorHandle CreateUAV(RHITexture texture, uint mipSlice = 0)
        => SimulateInvalidSrvUav ? default : MakeHandle(RHIDescriptorType.UnorderedAccess);

    public override RHIShaderBytecode CompileShader(string hlslSource, string entryPoint,
        RHIShaderStage stage, RHIShaderModel shaderModel, string? sourceName = null, bool debug = false)
    {
        Compiled.Add((entryPoint, stage, sourceName ?? "", hlslSource.Length));
        return new RHIShaderBytecode(new byte[] { 1, 2, 3, 4 }, entryPoint, stage, sourceName ?? "");
    }

    public override RHIPipelineState CreateGraphicsPipelineState(in RHIGraphicsPipelineDesc desc,
        string name = "")
    {
        GraphicsPsos.Add((name, desc));
        return new LayoutStubPipelineState(name, RHIPipelineType.Graphics);
    }

    public override RHIPipelineState CreateComputePipelineState(in RHIComputePipelineDesc desc,
        string name = "")
    {
        ComputePsos.Add((name, desc));
        return new LayoutStubPipelineState(name, RHIPipelineType.Compute);
    }

    public override RHIRootSignature CreateRootSignature(in RHIRootSignatureDesc desc, string name = "")
    {
        RootSignatures.Add(desc);
        return new LayoutStubRootSignature { Name = name };
    }

    // ── 以下抽象成员不被管线 Initialize / Resize / Dispose 路径调用 ──
    public override string AdapterName => "LayoutRecordingDevice";
    public override ulong DedicatedVideoMemory => 0;
    public override ulong DedicatedSystemMemory => 0;
    public override ulong SharedSystemMemory => 0;
    public override RHIShaderModel MaxShaderModel => RHIShaderModel.SM_6_6;
    public override bool SupportsMeshShaders => false;
    public override bool SupportsRayTracing => false;
    public override bool SupportsVariableRateShading => false;
    public override bool SupportsSamplerFeedback => false;
    public override string MaxFeatureLevel => "SM_6_6";
    public override RHICommandQueue GetCommandQueue(RHIQueueType type) => null!;
    public override RHIBuffer CreateBuffer(in RHIBufferDesc desc, string name = "") => null!;
    public override RHIBuffer CreateCommittedBuffer(in RHIBufferDesc desc, byte[] initialData,
        string name = "") => null!;
    public override void UploadToBuffer<T>(RHIBuffer dest, ReadOnlySpan<T> data,
        ulong destOffset = 0) where T : struct { }
    public override RHIDescriptorHeap CreateDescriptorHeap(RHIDescriptorHeapType type, int capacity,
        bool shaderVisible = true) => null!;
    public override RHIDescriptorHandle CreateCBV(RHIBuffer buffer, ulong offset, uint sizeInBytes)
        => MakeHandle(RHIDescriptorType.ConstantBuffer);
    public override RHIDescriptorHandle CreateSRV(RHIBuffer buffer, RHIFormat format, bool isStructured,
        uint firstElement, uint numElements, uint structureStride)
        => MakeHandle(RHIDescriptorType.ShaderResource);
    public override RHIDescriptorHandle CreateUAV(RHIBuffer buffer, RHIFormat format, bool isStructured,
        uint firstElement, uint numElements, uint structureStride, RHIBuffer? counterBuffer = null,
        ulong counterOffset = 0) => MakeHandle(RHIDescriptorType.UnorderedAccess);
    public override RHIDescriptorHandle CreateSampler(RHISamplerDesc desc)
        => MakeHandle(RHIDescriptorType.Sampler);
    public override RHIPipelineState CreateMeshPipelineState(in RHIMeshPipelineDesc desc,
        string name = "") => null!;
    public override RHICommandList CreateCommandList(RHIQueueType type, string name = "") => null!;
    public override RHIFence CreateFence(ulong initialValue, string name = "") => null!;
    public override RHISwapChain CreateSwapChain(IntPtr hwnd, int width, int height, RHIFormat format,
        int bufferCount, bool vsync, string name = "") => null!;
    public override RHIShaderBytecode CompileShaderFromFile(string filePath, string entryPoint,
        RHIShaderStage stage, RHIShaderModel shaderModel, bool debug = false) => default;
    public override void Dispose() { }
}

public static class WorldPipelineResourceLayoutTests
{
    private static WorldRenderPipeline Init(LayoutRecordingDevice dev, int w = 800, int h = 600)
    {
        var p = new WorldRenderPipeline(dev);
        p.Initialize(dev, null, w, h);
        return p;
    }

    // ══════════════════════════════════════════════════════════════
    //  1. 声明表
    // ══════════════════════════════════════════════════════════════

    /// <summary>声明表自洽、精确规模与按名查询。</summary>
    public static void TestLayoutValidateAndCount()
    {
        AssertTrue(WorldPipelineResourceLayout.Validate(out string err), "声明表应自洽: " + err);
        AssertEqual("", err, "自洽时不应有错误信息。");
        var c = WorldPipelineResourceLayout.Count();
        AssertEqual(14, c.Textures, "应声明 14 个纹理。");
        AssertEqual(9, c.Psos, "应声明 9 个 PSO。");
        AssertEqual(2, c.HalfResTextures, "应有 2 个半分辨率纹理。");
        AssertEqual(2, c.ComputePsos, "应有 2 个 compute PSO。");
        AssertEqual(2, c.DepthTextures, "应有 2 个深度纹理。");
        AssertEqual(12, c.ColorTextures, "应有 12 个颜色纹理。");

        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var t in WorldPipelineResourceLayout.Textures)
            AssertTrue(names.Add(t.Name), "纹理名不应重复。");
        foreach (var p in WorldPipelineResourceLayout.Psos)
            AssertTrue(p.HasShaderSource, p.Name + " 应有可编译源码。");
        AssertTrue(WorldPipelineResourceLayout.FindTexture("SceneColor_HDR") != null,
            "应能按名查到 SceneColor_HDR。");
        AssertTrue(WorldPipelineResourceLayout.FindTexture("不存在") == null, "未知纹理名应返回 null。");
        AssertTrue(WorldPipelineResourceLayout.FindPso("GeometryBuffer") != null,
            "应能按名查到 GeometryBuffer PSO。");
        AssertTrue(WorldPipelineResourceLayout.FindPso("不存在") == null, "未知 PSO 名应返回 null。");
    }

    /// <summary>纹理尺寸档位、保底、标志与 ToDesc 精确。</summary>
    public static void TestTextureSlotSizeFlagsAndDesc()
    {
        var full = WorldPipelineResourceLayout.FindTexture("GeometryBuffer_Albedo")!;
        var half = WorldPipelineResourceLayout.FindTexture("PostProcess_HalfRes")!;
        var depth = WorldPipelineResourceLayout.FindTexture("DepthBuffer")!;
        AssertEqual(800, full.ResolveSize(800, 600).Width, "全分辨率宽应等于渲染宽度。");
        AssertEqual(600, full.ResolveSize(800, 600).Height, "全分辨率高应等于渲染高度。");
        AssertEqual(400, half.ResolveSize(800, 600).Width, "半分辨率宽应为 1/2。");
        AssertEqual(300, half.ResolveSize(800, 600).Height, "半分辨率高应为 1/2。");
        AssertEqual(1, half.ResolveSize(1, 1).Width, "极小分辨率应保底为 1。");
        AssertEqual(1, full.ResolveSize(-4, 0).Height, "非法尺寸应保底为 1。");

        var cf = full.ResolveFlags();
        AssertTrue(cf.HasFlag(RHITextureFlags.RenderTarget) && cf.HasFlag(RHITextureFlags.ShaderResource) &&
                   cf.HasFlag(RHITextureFlags.UnorderedAccess), "颜色纹理应有 RT/SRV/UAV 标志。");
        var df = depth.ResolveFlags();
        AssertTrue(df.HasFlag(RHITextureFlags.DepthStencil) && df.HasFlag(RHITextureFlags.ShaderResource),
            "深度纹理应有 DS/SRV 标志。");
        AssertTrue(!df.HasFlag(RHITextureFlags.RenderTarget) && !df.HasFlag(RHITextureFlags.UnorderedAccess),
            "深度纹理不应有 RTV/UAV 标志。");

        var desc = half.ToDesc(800, 600);
        AssertEqual(RHIResourceDimension.Texture2D, desc.Dimension, "维度应为 Texture2D。");
        AssertEqual(RHIFormat.R16G16B16A16_Float, desc.Format, "格式应来自规格。");
        AssertEqual(400, desc.Width, "desc 宽应为半分辨率。");
        AssertEqual(300, desc.Height, "desc 高应为半分辨率。");
        AssertEqual(1, desc.MipLevels, "mip 应为 1。");
        AssertEqual(1, desc.SampleCount, "sample 应为 1。");
        AssertEqual("PostProcess_HalfRes", desc.Name, "desc 名应来自规格。");
    }

    /// <summary>PSO 的 RTVFormats 解析、真实 HLSL 入口与 stage 一致性。</summary>
    public static void TestPsoSlotRtvFormatsAndShaderEntries()
    {
        var z = WorldPipelineResourceLayout.FindPso("ZPrepass")!;
        AssertEqual(0, z.ResolveRtvFormats().Length, "纯深度 PSO 应无 RTV 格式。");
        AssertEqual(RHIFormat.D32_Float, z.DsFormat, "ZPrepass 深度格式应为 D32_Float。");
        var g = WorldPipelineResourceLayout.FindPso("GeometryBuffer")!;
        AssertEqual(4, g.ResolveRtvFormats().Length, "GBuffer 应有 4 个 MRT 格式。");
        foreach (var f in g.ResolveRtvFormats())
            AssertEqual(RHIFormat.R16G16B16A16_Float, f, "4 个 MRT 格式应一致。");
        var c = WorldPipelineResourceLayout.FindPso("SSAO")!;
        AssertEqual(0, c.ResolveRtvFormats().Length, "compute PSO 不应解析 RTV 格式。");
        AssertTrue(c.IsCompute, "SSAO 应是 compute PSO。");

        int entries = 0;
        foreach (var p in WorldPipelineResourceLayout.Psos)
        {
            if (p.VsEntry != null)
            {
                AssertTrue(p.VsSource!.Contains(p.VsEntry, StringComparison.Ordinal),
                    p.Name + " 的 VS 入口应真实存在于源码中。");
                AssertTrue(p.VsEntry.StartsWith("VS_", StringComparison.Ordinal), "VS 入口前缀应一致。");
                entries++;
            }
            if (p.PsEntry != null)
            {
                AssertTrue(p.PsSource!.Contains(p.PsEntry, StringComparison.Ordinal),
                    p.Name + " 的 PS 入口应真实存在于源码中。");
                AssertTrue(p.PsEntry.StartsWith("PS_", StringComparison.Ordinal), "PS 入口前缀应一致。");
                entries++;
            }
            if (p.CsEntry != null)
            {
                AssertTrue(p.CsSource!.Contains(p.CsEntry, StringComparison.Ordinal),
                    p.Name + " 的 CS 入口应真实存在于源码中。");
                AssertTrue(p.CsEntry.StartsWith("CS_", StringComparison.Ordinal), "CS 入口前缀应一致。");
                entries++;
            }
        }
        AssertEqual(11, entries, "应声明 11 个真实着色器入口。");
    }

    /// <summary>内存估计与逐项手工复算一致，分辨率翻倍时按 ×4 增长。</summary>
    public static void TestEstimateTextureBytes()
    {
        long expected = 0;
        foreach (var t in WorldPipelineResourceLayout.Textures)
        {
            var (w, h) = t.ResolveSize(800, 600);
            expected += (long)w * h * RHIFormatUtils.BytesPerPixel(t.Format);
        }
        long got = WorldPipelineResourceLayout.EstimateTextureBytes(800, 600);
        AssertEqual(expected, got, "内存估计应等于逐项手工复算。");
        AssertTrue(got > 0, "估计值应为正。");
        AssertEqual(4L * got, WorldPipelineResourceLayout.EstimateTextureBytes(1600, 1200),
            "宽高翻倍时全/半分辨率项都翻倍，总字节应为 4 倍。");
    }

    /// <summary>
    /// 两套口径一致：本表与 RenderGraph 声明表的同名资源格式必须一致，
    /// 交集之外的资源名互不干扰。
    /// </summary>
    public static void TestLayoutConsistentWithRenderGraphTable()
    {
        var graphNames = new Dictionary<string, RHIFormat>(StringComparer.Ordinal);
        foreach (var r in WorldRenderGraphResourceTable.Resources)
            graphNames[r.Name] = r.Format;
        int shared = 0;
        foreach (var t in WorldPipelineResourceLayout.Textures)
        {
            if (!graphNames.TryGetValue(t.Name, out var fmt)) continue;
            shared++;
            AssertEqual(fmt, t.Format, t.Name + " 在两套声明表中的格式应一致。");
        }
        AssertEqual(14, shared, "终局收敛后两表 14 张纹理应逐名逐格式一致。");
        AssertEqual(WorldPipelineResourceLayout.Textures.Length, graphNames.Count,
            "两表资源数应完全相等。");
        AssertTrue(!graphNames.ContainsKey(WorldRenderGraphResourceTable.ShadowAtlas),
            "ShadowAtlas 由 CSM 渲染器自身承载，应从 RenderGraph 声明表退场。");
        AssertTrue(!graphNames.ContainsKey(WorldRenderGraphResourceTable.BackBuffer),
            "BackBuffer 由 RenderGraph.SetBackBuffer 独立导入，应从声明表退场。");
        AssertTrue(WorldPipelineResourceLayout.FindTexture("PostProcess_Temp") != null &&
                   graphNames.ContainsKey("PostProcess_Temp"),
            "后处理中间缓冲应在两表中同时存在。");
    }

    // ══════════════════════════════════════════════════════════════
    //  2. Initialize：真实纹理与描述符
    // ══════════════════════════════════════════════════════════════

    /// <summary>Initialize 后 14 个真实纹理与规格逐项一致，描述符登记齐全。</summary>
    public static void TestInitializeCreatesRealTexturesAndDescriptors()
    {
        var dev = new LayoutRecordingDevice();
        var p = Init(dev);
        AssertEqual(14, dev.CreatedTextures.Count, "应真实创建 14 个纹理。");
        AssertEqual(14, p.ResourceDiagnostics.TexturesCreated, "诊断应登记 14 个纹理。");
        AssertEqual(800, p.ResourceDiagnostics.RenderWidth, "应登记渲染宽度。");
        AssertEqual(600, p.ResourceDiagnostics.RenderHeight, "应登记渲染高度。");

        var byName = new Dictionary<string, RHITextureDesc>(StringComparer.Ordinal);
        foreach (var (name, desc) in dev.CreatedTextures) byName[name] = desc;
        foreach (var t in WorldPipelineResourceLayout.Textures)
        {
            AssertTrue(byName.TryGetValue(t.Name, out var d), t.Name + " 应被真实创建。");
            AssertEqual(t.Format, d.Format, t.Name + " 格式应一致。");
            var (w, h) = t.ResolveSize(800, 600);
            AssertEqual(w, d.Width, t.Name + " 宽应一致。");
            AssertEqual(h, d.Height, t.Name + " 高应一致。");
            AssertEqual(t.ResolveFlags(), d.Flags, t.Name + " 标志应一致。");
            AssertTrue(p.GetRenderTarget(t.Name) != null, t.Name + " 应可从管线取回。");
        }
        AssertEqual(400, byName["PostProcess_HalfRes"].Width, "半分辨率纹理应为 400 宽。");
        AssertEqual(300, byName["PostProcess_Bloom"].Height, "半分辨率纹理应为 300 高。");
        AssertTrue(p.GetRenderTarget("不存在") == null, "未知名称应返回 null。");

        AssertEqual(14, p.ResourceDiagnostics.SrvHandles, "应登记 14 个 SRV。");
        AssertEqual(12, p.ResourceDiagnostics.RtvHandles, "应登记 12 个 RTV。");
        AssertEqual(2, p.ResourceDiagnostics.DsvHandles, "应登记 2 个 DSV。");
        AssertEqual(12, p.ResourceDiagnostics.UavHandles, "应登记 12 个 UAV。");
        AssertEqual(40, p.ResourceDiagnostics.DescriptorHandles, "总句柄数应为 40。");
        AssertEqual(40, p.ResourceDiagnostics.ValidHandles, "替身后端下所有句柄应有效。");
        AssertEqual(0, p.ResourceDiagnostics.InvalidHandles, "不应有无效句柄。");
        AssertTrue(p.GetRTV("GeometryBuffer_Albedo").IsValid, "颜色纹理 RTV 应有效。");
        AssertTrue(p.GetDSV("DepthBuffer").IsValid, "深度纹理 DSV 应有效。");
        AssertTrue(p.GetSRV("SceneColor_LDR").IsValid, "SRV 应有效。");
        AssertTrue(p.GetUAV("SceneColor_HDR").IsValid, "UAV 应有效。");
        AssertTrue(!p.GetDSV("GeometryBuffer_Albedo").IsValid, "颜色纹理不应有 DSV 句柄。");
        AssertTrue(!p.GetUAV("DepthBuffer").IsValid, "深度纹理不应有 UAV 句柄。");

        var text = p.GetDiagnosticsString();
        AssertTrue(text.Contains("Render Targets: 14"), "诊断字符串应含真实 RT 数。");
        AssertTrue(text.Contains("PSO Cache: 9"), "诊断字符串应含真实 PSO 数。");
        AssertTrue(text.Contains("Resources: resources("), "应含资源分配诊断行。");
    }

    /// <summary>Initialize 后 9 个真实 PSO、11 次编译与 desc 精确。</summary>
    public static void TestInitializeCreatesRealPsos()
    {
        var dev = new LayoutRecordingDevice();
        var p = Init(dev);
        AssertEqual(9, p.ResourceDiagnostics.PsoCreated, "应创建 9 个 PSO。");
        AssertEqual(7, p.ResourceDiagnostics.GraphicsPsoCreated, "应有 7 个图形 PSO。");
        AssertEqual(2, p.ResourceDiagnostics.ComputePsoCreated, "应有 2 个 compute PSO。");
        AssertEqual(7, dev.GraphicsPsos.Count, "设备应收到 7 次图形 PSO 创建。");
        AssertEqual(2, dev.ComputePsos.Count, "设备应收到 2 次 compute PSO 创建。");
        AssertEqual(11, dev.Compiled.Count, "应编译 11 个真实着色器。");
        AssertEqual(11, p.ResourceDiagnostics.ShadersCompiled, "诊断编译数应一致。");
        AssertEqual(0, p.ResourceDiagnostics.ShaderCompilationFailures, "替身后端不应有编译失败。");
        AssertEqual(1, p.ResourceDiagnostics.RootSignaturesCreated, "应创建 1 个根签名。");
        AssertEqual(1, dev.RootSignatures.Count, "设备应收到 1 次根签名创建。");
        AssertEqual(2, dev.RootSignatures[0].StaticSamplers.Length, "根签名应有 2 个静态采样器。");
        AssertTrue(dev.RootSignatures[0].AllowInputAssembler, "根签名应允许输入装配。");

        var expectedStages = new Dictionary<string, RHIShaderStage>(StringComparer.Ordinal)
        {
            { "VS_ZPrepass", RHIShaderStage.Vertex }, { "PS_ZPrepass", RHIShaderStage.Pixel },
            { "VS_GeometryBuffer", RHIShaderStage.Vertex }, { "PS_GeometryBuffer", RHIShaderStage.Pixel },
            { "CS_LightResolve", RHIShaderStage.Compute }, { "CS_SSAO", RHIShaderStage.Compute },
            { "PS_ToneMapping", RHIShaderStage.Pixel }, { "PS_FXAA", RHIShaderStage.Pixel },
            { "PS_TAAResolve", RHIShaderStage.Pixel }, { "PS_BloomExtract", RHIShaderStage.Pixel },
            { "PS_MotionBlur", RHIShaderStage.Pixel }
        };
        foreach (var (entry, stage, _, srcLen) in dev.Compiled)
        {
            AssertTrue(expectedStages.ContainsKey(entry), "编译入口应在声明表中: " + entry);
            AssertEqual(expectedStages[entry], stage, entry + " 的 stage 应一致。");
            AssertTrue(srcLen > 0, entry + " 的源码不应为空。");
        }

        var gdesc = new Dictionary<string, RHIGraphicsPipelineDesc>(StringComparer.Ordinal);
        foreach (var (name, d) in dev.GraphicsPsos) gdesc[name] = d;
        AssertEqual(0, gdesc["ZPrepass"].RTVFormats.Length, "ZPrepass 不应有 RTV 格式。");
        AssertEqual(RHIFormat.D32_Float, gdesc["ZPrepass"].DSVFormat, "ZPrepass DSV 格式应一致。");
        AssertTrue(gdesc["ZPrepass"].DepthStencilState.DepthEnable &&
                   gdesc["ZPrepass"].DepthStencilState.DepthWriteEnable, "ZPrepass 应写深度。");
        AssertEqual(4, gdesc["GeometryBuffer"].RTVFormats.Length, "GBuffer 应有 4 个 MRT。");
        AssertEqual(4, gdesc["GeometryBuffer"].NumRenderTargets, "NumRenderTargets 应一致。");
        AssertEqual(RHIFormat.D24_UNorm_S8_UInt, gdesc["GeometryBuffer"].DSVFormat,
            "GBuffer DSV 格式应一致。");
        AssertTrue(!gdesc["ToneMapping"].DepthStencilState.DepthEnable,
            "后处理 PSO 不应启用深度。");
        AssertTrue(gdesc["ZPrepass"].VS.HasValue && gdesc["ZPrepass"].VS.Value.IsValid,
            "ZPrepass VS 字节码应有效。");
        AssertTrue(gdesc["ToneMapping"].PS.HasValue && gdesc["ToneMapping"].PS.Value.IsValid,
            "ToneMapping PS 字节码应有效。");
        AssertTrue(gdesc["ToneMapping"].VS == null, "仅 PS 的 PSO 不应有 VS。");

        foreach (var (name, d) in dev.ComputePsos)
        {
            AssertTrue(d.CS.HasValue && d.CS.Value.IsValid, name + " 的 CS 字节码应有效。");
            AssertTrue(d.RootSignature != null, name + " 应绑定根签名。");
        }
    }

    /// <summary>描述符句柄 Native 唯一且类型正确，按名索引不重复。</summary>
    public static void TestDescriptorHandlesAreUniqueAndTyped()
    {
        var dev = new LayoutRecordingDevice();
        Init(dev);
        AssertEqual(40, dev.Descriptors.Count, "设备应创建 40 个描述符句柄。");
        var seen = new HashSet<ulong>();
        foreach (var (_, n) in dev.Descriptors)
            AssertTrue(seen.Add(n), "句柄 Native 应互不相同。");
        int srv = 0, rtv = 0, dsv = 0, uav = 0;
        foreach (var (t, _) in dev.Descriptors)
        {
            if (t == RHIDescriptorType.ShaderResource) srv++;
            else if (t == RHIDescriptorType.ConstantBufferView) rtv++;
            else if (t == RHIDescriptorType.AccelerationStructure) dsv++;
            else if (t == RHIDescriptorType.UnorderedAccess) uav++;
        }
        AssertEqual(14, srv, "SRV 句柄数应一致。");
        AssertEqual(12, rtv, "RTV 句柄数应一致。");
        AssertEqual(2, dsv, "DSV 句柄数应一致。");
        AssertEqual(12, uav, "UAV 句柄数应一致。");
    }

    // ══════════════════════════════════════════════════════════════
    //  3. Resize / 后端能力 / Dispose / 守卫
    // ══════════════════════════════════════════════════════════════

    /// <summary>Resize 释放旧纹理并按新分辨率重建，非法/同尺寸调用不重建。</summary>
    public static void TestResizeReleasesAndRecreates()
    {
        var dev = new LayoutRecordingDevice();
        var p = Init(dev);
        p.Resize(1600, 1200);
        AssertEqual(14, dev.DisposedTextureNames.Count, "应释放 14 个旧纹理。");
        AssertEqual(14, p.ResourceDiagnostics.TexturesReleased, "诊断应登记 14 次释放。");
        AssertEqual(28, dev.CreatedTextures.Count, "累计应创建 28 个纹理。");
        AssertEqual(28, p.ResourceDiagnostics.TexturesCreated, "累计创建数应一致。");
        AssertEqual(1600, p.ResourceDiagnostics.RenderWidth, "应登记新宽度。");
        AssertEqual(1200, p.ResourceDiagnostics.RenderHeight, "应登记新高度。");
        var latest = dev.CreatedTextures.GetRange(14, 14);
        var byName = new Dictionary<string, RHITextureDesc>(StringComparer.Ordinal);
        foreach (var (name, d) in latest) byName[name] = d;
        AssertEqual(1600, byName["SceneColor_HDR"].Width, "全分辨率应重建为 1600。");
        AssertEqual(1200, byName["SceneColor_HDR"].Height, "全分辨率应重建为 1200。");
        AssertEqual(800, byName["PostProcess_HalfRes"].Width, "半分辨率应重建为 800。");
        AssertEqual(600, byName["PostProcess_Bloom"].Height, "半分辨率应重建为 600。");
        AssertTrue(p.GetRenderTarget("SceneColor_HDR") != null, "重建后仍可取回纹理。");
        AssertTrue(p.GetRTV("SceneColor_HDR").IsValid, "重建后 RTV 应有效。");

        p.Resize(1600, 1200);
        AssertEqual(28, dev.CreatedTextures.Count, "同尺寸 Resize 不应重建。");
        p.Resize(0, 100);
        p.Resize(-1, 100);
        AssertEqual(28, dev.CreatedTextures.Count, "非法尺寸 Resize 不应重建。");
        AssertEqual(14, dev.DisposedTextureNames.Count, "不应重复释放。");
    }

    /// <summary>后端未实现纹理 SRV/UAV 便捷重载时如实登记 invalid，不伪造句柄。</summary>
    public static void TestInvalidSrvUavBackendIsReportedNotFaked()
    {
        var dev = new LayoutRecordingDevice { SimulateInvalidSrvUav = true };
        var p = Init(dev);
        AssertEqual(40, p.ResourceDiagnostics.DescriptorHandles, "登记总数不应变化。");
        AssertEqual(26, p.ResourceDiagnostics.InvalidHandles, "14 个 SRV + 12 个 UAV 应为 invalid。");
        AssertEqual(14, p.ResourceDiagnostics.ValidHandles, "12 个 RTV + 2 个 DSV 应有效。");
        AssertTrue(!p.GetSRV("SceneColor_HDR").IsValid, "SRV 不应被伪造。");
        AssertTrue(!p.GetUAV("SceneColor_HDR").IsValid, "UAV 不应被伪造。");
        AssertTrue(p.GetRTV("SceneColor_HDR").IsValid, "RTV 仍应有效。");
        AssertTrue(p.GetDSV("DepthBuffer").IsValid, "DSV 仍应有效。");
        AssertEqual(14, dev.Descriptors.Count, "设备只应创建有效的 RTV/DSV 句柄。");
    }

    /// <summary>Dispose 释放全部纹理，诊断可用且字典清空。</summary>
    public static void TestDisposeReleasesAll()
    {
        var dev = new LayoutRecordingDevice();
        var p = Init(dev);
        p.Dispose();
        AssertEqual(14, dev.DisposedTextureNames.Count, "应释放 14 个纹理。");
        AssertEqual(14, p.ResourceDiagnostics.TexturesReleased, "诊断应登记 14 次释放。");
        AssertTrue(p.GetRenderTarget("SceneColor_HDR") == null, "释放后不应再取回纹理。");
        AssertTrue(!p.GetRTV("SceneColor_HDR").IsValid, "释放后 RTV 字典应清空。");
        p.Dispose();
        AssertEqual(14, dev.DisposedTextureNames.Count, "重复 Dispose 不应重复释放。");
        AssertTrue(p.GetDiagnosticsString().Contains("Initialized: False"),
            "释放后诊断字符串仍可用。");
    }

    /// <summary>未初始化守卫与非法 Initialize 参数。</summary>
    public static void TestUninitializedGuards()
    {
        var dev = new LayoutRecordingDevice();
        var p = new WorldRenderPipeline(dev);
        AssertEqual(0, p.ResourceDiagnostics.TexturesCreated, "初始不应有纹理。");
        AssertEqual(0, p.ResourceDiagnostics.PsoCreated, "初始不应有 PSO。");
        AssertTrue(p.GetRenderTarget("SceneColor_HDR") == null, "初始不应取回纹理。");
        AssertTrue(!p.GetRTV("SceneColor_HDR").IsValid, "初始 RTV 应为 default。");
        AssertTrue(!p.GetSRV("SceneColor_HDR").IsValid, "初始 SRV 应为 default。");
        var text = p.GetDiagnosticsString();
        AssertTrue(text.Contains("Render Targets: 0") && text.Contains("PSO Cache: 0"),
            "初始诊断字符串应如实为 0。");
        AssertTrue(text.Contains("GPU Timer: uninitialized"), "GPU Timer 行应保持。");
        AssertTrue(text.Contains("Resources: resources("), "资源诊断行始终存在。");

        bool badDevice = false, badWidth = false;
        try { new WorldRenderPipeline(null!).Initialize(null!, null, 800, 600); }
        catch (ArgumentNullException) { badDevice = true; }
        try { p.Initialize(dev, null, 0, 600); }
        catch (ArgumentException) { badWidth = true; }
        AssertTrue(badDevice && badWidth, "非法 Initialize 参数应显式抛异常。");
        AssertEqual(0, dev.CreatedTextures.Count, "非法 Initialize 不应创建任何资源。");
    }

    /// <summary>多分辨率下声明规模不变，解析尺寸与内存估计始终自洽。</summary>
    public static void TestMultipleResolutionsLayoutDeterminism()
    {
        var c = WorldPipelineResourceLayout.Count();
        foreach (var (w, h) in new[] { (320, 200), (800, 600), (1920, 1080) })
        {
            var dev = new LayoutRecordingDevice();
            var p = Init(dev, w, h);
            AssertEqual(c.Textures, dev.CreatedTextures.Count, "纹理数不应随分辨率变化。");
            AssertEqual(c.Psos, p.ResourceDiagnostics.PsoCreated, "PSO 数不应随分辨率变化。");
            AssertEqual(w, p.ResourceDiagnostics.RenderWidth, "应登记真实宽度。");
            AssertEqual(h, p.ResourceDiagnostics.RenderHeight, "应登记真实高度。");
            long expected = 0;
            foreach (var t in WorldPipelineResourceLayout.Textures)
            {
                var (tw, th) = t.ResolveSize(w, h);
                expected += (long)tw * th * RHIFormatUtils.BytesPerPixel(t.Format);
            }
            AssertEqual(expected, WorldPipelineResourceLayout.EstimateTextureBytes(w, h),
                "内存估计应始终与解析尺寸自洽。");
        }
    }

    /// <summary>管线真实纹理可导入 RenderGraph 声明表（两套口径接线）。</summary>
    public static void TestPipelineTargetsCanFeedRenderGraphBinder()
    {
        var dev = new LayoutRecordingDevice();
        var p = Init(dev);
        var external = new Dictionary<string, RHITexture>(StringComparer.Ordinal);
        foreach (var r in WorldRenderGraphResourceTable.Resources)
        {
            var tex = p.GetRenderTarget(r.Name);
            if (tex != null) external[r.Name] = tex;
        }
        AssertEqual(14, external.Count, "布局表 14 张纹理应全部可同名导入 RenderGraph 声明表。");
        var graph = new RenderGraph("LayoutBinding");
        var binder = WorldRenderGraphResourceBinder.Bind(graph,
            new WorldRenderContext { RenderWidth = 800, RenderHeight = 600 }, external);
        AssertEqual(external.Count, binder.Stats.ImportedResources, "导入数应等于交集大小。");
        AssertEqual(0, binder.Stats.CreatedResources, "终局下 14 张纹理全部可由管线真实纹理导入。");
        AssertEqual(14, graph.ResourceCount, "RenderGraph 资源总数为 14。");
        var result = WorldRenderGraphResourceBinder.BuildGraph(
            new WorldRenderContext { RenderWidth = 800, RenderHeight = 600 },
            "LayoutGraph", external).Graph.Compile();
        AssertTrue(result.IsValid, "含管线纹理导入的图应能编译。");
        AssertEqual(9, result.Passes.Count, "9 个 Pass 应全部保留。");
    }

    /// <summary>诊断文本字段完整可解析。</summary>
    public static void TestDiagnosticsDescribeIsParseable()
    {
        var dev = new LayoutRecordingDevice();
        var p = Init(dev);
        var s = p.ResourceDiagnostics.Describe();
        foreach (var key in new[] { "tex=14", "pso=9", "(g/c=7/2)", "rootsig=1",
                                   "shaders=11", "shaderFails=0", "handles(srv/rtv/dsv/uav)=14/12/2/12",
                                   "valid/invalid=40/0", "size=800x600" })
            AssertTrue(s.Contains(key, StringComparison.Ordinal), "诊断应含字段: " + key);
    }
}
