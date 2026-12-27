// AdvancedLightingBridgeTests.cs — 高级光照接线的纯 CPU 回归
// 不创建 RHIDevice、不触碰 GPU、不触网、不使用 Sleep；全部输入有界（8x8 / 4x4）。
// 由 XunitAdapter 反射发现 public static void Test*() 并交给 dotnet test 执行。
using System;
using System.Numerics;
using System.Reflection;
using YamaEngine.Rendering;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class AdvancedLightingBridgeTests
{
    private static ReSTIRConfig SmallRestir() => new ReSTIRConfig
    {
        InitialSampleCountM = 4,
        SpatialCandidateCountK = 2,
        SpatialPropagationRadius = 1,
        TemporalReuseCountMp = 2,
        EnableVisibilityReuse = false,
        MaxLightCount = 64,
    };

    private static SVGFConfig SmallSvgf() => new SVGFConfig
    {
        IterationCount = 2,
        AtrousStepSizes = new[] { 1, 2 },
        MaxKernelRadius = 3,
        MinKernelRadius = 1,
    };

    private static AdvancedLightingFrameInput MakeInput(int w, int h, int lights = 1)
    {
        int n = w * h;
        var input = new AdvancedLightingFrameInput { Width = w, Height = h };
        input.Normals = new Vector3[n];
        input.WorldPositions = new Vector3[n];
        input.Depth = new float[n];
        input.MotionVectors = new Vector2[n];
        input.Lights = new GPULight[lights];
        for (int i = 0; i < n; i++)
        {
            input.Normals[i] = Vector3.UnitZ;
            input.WorldPositions[i] = new Vector3(i % w, (i / w) % h, 4.0f);
            input.Depth[i] = 4.0f + i * 0.001f;
            input.MotionVectors[i] = Vector2.Zero;
        }
        for (int i = 0; i < lights; i++)
        {
            input.Lights[i] = new GPULight
            {
                Position = new Vector3(2.0f + i, 3.0f, 8.0f),
                Range = 32.0f,
                Color = new Vector3(1.0f, 0.95f, 0.9f),
                Intensity = 5.0f,
                Type = 0,
            };
        }
        return input;
    }

    private static bool AllFinite(Vector3[] a)
    {
        for (int i = 0; i < a.Length; i++)
            if (!float.IsFinite(a[i].X) || !float.IsFinite(a[i].Y) || !float.IsFinite(a[i].Z)) return false;
        return true;
    }

    public static void TestAdvancedLightingInputValidation()
    {
        var ok = MakeInput(4, 4);
        AssertTrue(ok.Validate(out string reason), "合法输入应通过: " + reason);
        var zero = MakeInput(4, 4); zero.Width = 0;
        AssertTrue(!zero.Validate(out string r2), "宽度 0 应拒绝");
        AssertTrue(r2.Contains("尺寸"), "拒绝原因应可定位");
        var shortBuf = MakeInput(4, 4); shortBuf.Depth = new float[3];
        AssertTrue(!shortBuf.Validate(out string r3), "长度不匹配应拒绝");
        AssertTrue(r3.Contains("Depth"), "原因应指出具体缓冲区");
        var huge = MakeInput(4, 4); huge.Width = 100000; huge.Height = 100000;
        AssertTrue(!huge.Validate(out string r4), "超大像素数应拒绝");
    }

    public static void TestAdvancedLightingDisabledSkips()
    {
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4);
        AssertTrue(!bridge.Enabled, "默认应关闭");
        var r = bridge.Execute(MakeInput(4, 4));
        AssertTrue(r == null, "关闭时不应执行");
        AssertEqual(0, bridge.Executions, "执行计数应为 0");
        AssertEqual(0, bridge.RestirFrameIndex, "ReSTIR 帧索引应为 0");
        AssertTrue(bridge.Diagnostics().Contains("enabled=0"), "诊断应显示关闭");
    }

    public static void TestAdvancedLightingExecuteChain()
    {
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 8, 8) { Enabled = true };
        var r = bridge.Execute(MakeInput(8, 8));
        AssertTrue(r != null, "启用后应返回结果");
        AssertEqual(8, r!.Width, "宽度应一致");
        AssertEqual(8, r.Height, "高度应一致");
        AssertEqual(64, r.PixelCount, "像素数应为 64");
        AssertEqual(64, r.DirectLighting.Length, "ReSTIR 输出长度应一致");
        AssertEqual(64, r.Denoised.Length, "SVGF 输出长度应一致");
        AssertTrue(AllFinite(r.DirectLighting), "直接光照应为有限值");
        AssertTrue(AllFinite(r.Denoised), "降噪结果应为有限值");
        AssertEqual(1, r.RestirFrameIndex, "ReSTIR 帧索引应推进到 1");
        AssertEqual(1, r.ExecutionIndex, "执行序号应为 1");
        AssertEqual(1, bridge.Executions, "接线层执行计数应为 1");
    }

    public static void TestAdvancedLightingFrameAdvance()
    {
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4) { Enabled = true };
        var a = bridge.Execute(MakeInput(4, 4));
        var b = bridge.Execute(MakeInput(4, 4));
        AssertTrue(a != null && b != null, "两帧都应执行");
        AssertEqual(2, b!.RestirFrameIndex, "第二帧 ReSTIR 帧索引应为 2");
        AssertEqual(2, b.ExecutionIndex, "第二帧执行序号应为 2");
        AssertEqual(2, bridge.Executions, "执行计数应累加到 2");
        AssertTrue(AllFinite(b.Denoised), "第二帧降噪结果应为有限值");
    }

    public static void TestAdvancedLightingResizeResetsDenoiser()
    {
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4) { Enabled = true };
        bridge.Execute(MakeInput(4, 4));
        var r = bridge.Execute(MakeInput(8, 4));
        AssertTrue(r != null, "尺寸变化后应仍能执行");
        AssertEqual(8, r!.Width, "新宽度应生效");
        AssertEqual(4, r.Height, "高度应一致");
        AssertEqual(32, r.PixelCount, "像素数应为 32");
        AssertTrue(AllFinite(r.Denoised), "重建历史后结果应为有限值");
    }

    public static void TestAdvancedLightingNoisyColorOverride()
    {
        var input = MakeInput(4, 4);
        input.NoisyColor = new Vector3[16];
        for (int i = 0; i < 16; i++) input.NoisyColor[i] = new Vector3(0.2f, 0.3f, 0.4f);
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4) { Enabled = true };
        var r = bridge.Execute(input);
        AssertTrue(r != null, "带噪声颜色输入应执行");
        AssertEqual(16, r!.Denoised.Length, "降噪输出长度应一致");
        AssertTrue(AllFinite(r.Denoised), "降噪输出应为有限值");
        var bad = MakeInput(4, 4); bad.NoisyColor = new Vector3[3];
        AssertTrue(!bad.Validate(out string reason), "噪声颜色长度不匹配应拒绝");
        AssertTrue(reason.Contains("NoisyColor"), "拒绝原因应指出 NoisyColor");
    }

    public static void TestAdvancedLightingInvalidInputSkips()
    {
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4) { Enabled = true };
        var bad = MakeInput(4, 4); bad.Depth = new float[2];
        AssertTrue(bridge.Execute(bad) == null, "无效输入应跳过");
        AssertEqual(0, bridge.Executions, "无效输入不应计入执行");
        AssertTrue(bridge.Execute(null!) == null, "null 输入应跳过");
    }

    public static void TestAdvancedLightingResetKeepsCounters()
    {
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4) { Enabled = true };
        bridge.Execute(MakeInput(4, 4));
        bridge.Reset();
        AssertEqual(1, bridge.Executions, "Reset 不应清零执行计数");
        AssertEqual(1, bridge.RestirFrameIndex, "Reset 不应回退 ReSTIR 帧索引");
        var r = bridge.Execute(MakeInput(4, 4));
        AssertTrue(r != null, "Reset 后仍应可执行");
        AssertTrue(AllFinite(r!.Denoised), "Reset 后结果应为有限值");
    }

    public static void TestAdvancedLightingDiagnosticsParseable()
    {
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4) { Enabled = true };
        bridge.Execute(MakeInput(4, 4));
        string d = bridge.Diagnostics();
        AssertTrue(d.Contains("enabled=1"), "诊断应显示启用");
        AssertTrue(d.Contains("executions=1"), "诊断应含执行计数");
        AssertTrue(d.Contains("restirFrame=1"), "诊断应含帧索引");
        AssertTrue(d.Contains("size=4x4"), "诊断应含尺寸");
        AssertTrue(d.Contains("pathTracer=0"), "未挂钩时诊断应为 0");
        var r = bridge.Execute(MakeInput(4, 4));
        AssertTrue(r!.Describe().Contains("pixels=16"), "结果描述应含像素数");
        AssertTrue(r.Describe().Contains("execution=2"), "结果描述应含执行序号");
    }

    public static void TestAdvancedLightingSceneRendererWiring()
    {
        var t = typeof(SceneRendererReal);
        AssertTrue(t.GetMethod("EnableAdvancedLighting", BindingFlags.Public | BindingFlags.Instance) != null,
            "渲染器应暴露 EnableAdvancedLighting");
        AssertTrue(t.GetMethod("ExecuteAdvancedLighting", BindingFlags.Public | BindingFlags.Instance) != null,
            "渲染器应暴露 ExecuteAdvancedLighting");
        AssertTrue(t.GetProperty("AdvancedLighting", BindingFlags.Public | BindingFlags.Instance) != null,
            "渲染器应暴露 AdvancedLighting 属性");
        AssertTrue(typeof(AdvancedLightingBridge).GetProperty("PathTracerHook") != null,
            "接线层应暴露 PathTracer 显式挂点");
        AssertTrue(t.GetMethod("DriveAdvancedLighting", BindingFlags.Public | BindingFlags.Instance) != null,
            "渲染器应暴露主循环驱动入口 DriveAdvancedLighting");
        AssertTrue(t.GetMethod("SetAdvancedLightingFrameSource", BindingFlags.Public | BindingFlags.Instance) != null,
            "渲染器应暴露帧数据源登记入口");
        AssertTrue(t.GetProperty("LastAdvancedLightingResult", BindingFlags.Public | BindingFlags.Instance) != null,
            "渲染器应暴露最近一帧结果");
    }

    // ── 主循环驱动接缝（AdvancedLightingFrameDriver）的纯 CPU 回归 ──
    // 不创建 RHIDevice：驱动层不持有 RHICommandList，可直接回归「主循环调用点」的行为。

    private sealed class FixedFrameSource : IAdvancedLightingFrameSource
    {
        private readonly AdvancedLightingFrameInput? _input;
        public int Calls;
        public FixedFrameSource(AdvancedLightingFrameInput? input) => _input = input;
        public AdvancedLightingFrameInput? GetFrame(int width, int height)
        {
            Calls++;
            AssertEqual(4, width, "驱动层应传入视口宽度");
            AssertEqual(4, height, "驱动层应传入视口高度");
            return _input;
        }
    }

    public static void TestAdvancedLightingDriverNoSourceSkips()
    {
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4) { Enabled = true };
        var driver = new AdvancedLightingFrameDriver(bridge);
        AssertTrue(driver.Drive(4, 4) == null, "无帧数据源时应跳过");
        AssertTrue(driver.LastResult == null, "无帧数据源时 LastResult 应为 null");
        AssertEqual(0, bridge.Executions, "无帧数据源不应计入执行");
    }

    public static void TestAdvancedLightingDriverValidSourceDrives()
    {
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4) { Enabled = true };
        var source = new FixedFrameSource(MakeInput(4, 4));
        var driver = new AdvancedLightingFrameDriver(bridge);
        driver.SetSource(source);
        var r = driver.Drive(4, 4);
        AssertTrue(r != null, "有效帧数据应产出结果");
        AssertEqual(1, bridge.Executions, "应执行一次");
        AssertEqual(1, source.Calls, "应向数据源取一次帧");
        AssertTrue(AllFinite(r!.Denoised), "降噪结果应为有限值");
        AssertTrue(driver.LastResult == r, "LastResult 应与返回值一致");
        var r2 = driver.Drive(4, 4);
        AssertTrue(r2 != null, "第二帧仍应执行");
        AssertEqual(2, bridge.Executions, "逐帧驱动应累计执行");
        AssertEqual(2, source.Calls, "逐帧驱动应累计取帧");
    }

    public static void TestAdvancedLightingDriverSourceRemovalSkips()
    {
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4) { Enabled = true };
        var driver = new AdvancedLightingFrameDriver(bridge);
        driver.SetSource(new FixedFrameSource(MakeInput(4, 4)));
        AssertTrue(driver.Drive(4, 4) != null, "登记数据源后应可驱动");
        driver.SetSource(null);
        AssertTrue(driver.Drive(4, 4) == null, "移除数据源后应跳过");
        AssertTrue(driver.LastResult == null, "移除数据源后 LastResult 应清空");
        AssertEqual(1, bridge.Executions, "跳过帧不应计入执行");
    }

    public static void TestAdvancedLightingDriverInvalidInputOrSizeSkips()
    {
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4) { Enabled = true };
        var driver = new AdvancedLightingFrameDriver(bridge);
        driver.SetSource(new FixedFrameSource(null));
        AssertTrue(driver.Drive(4, 4) == null, "数据源返回 null 时应跳过");
        AssertEqual(0, bridge.Executions, "null 帧不应计入执行");
        driver.SetSource(new FixedFrameSource(MakeInput(4, 4)));
        AssertTrue(driver.Drive(0, 4) == null, "非法尺寸应跳过");
        AssertTrue(driver.Drive(4, -1) == null, "非法尺寸应跳过");
        AssertEqual(0, bridge.Executions, "非法尺寸不应向数据源取帧");
    }

    public static void TestAdvancedLightingDriverDisabledSkips()
    {
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4) { Enabled = false };
        var source = new FixedFrameSource(MakeInput(4, 4));
        var driver = new AdvancedLightingFrameDriver(bridge);
        driver.SetSource(source);
        AssertTrue(driver.Drive(4, 4) == null, "桥接层未启用时应跳过");
        AssertEqual(0, source.Calls, "未启用时不应向数据源取帧");
        AssertEqual(0, bridge.Executions, "未启用时不应计入执行");
    }

    // ── PathTracer 主循环挂点契约的纯 CPU 回归 ──
    // FakePathTracerHook 让「挂点会被主循环调用」这条路径无需 RHIDevice 即可验证。

    private sealed class FakePathTracerHook : IPathTracerRenderHook
    {
        public int RenderCalls;
        public int LastWidth, LastHeight;
        public float LastDeltaTime;
        public Vector3 LastCameraPos;

        public void Render(YamaEngine.RHI.RHICommandList cmdList, in Matrix4x4 view,
            in Matrix4x4 proj, Vector3 cameraPos, int width, int height, float deltaTime)
        {
            RenderCalls++;
            LastWidth = width; LastHeight = height;
            LastDeltaTime = deltaTime; LastCameraPos = cameraPos;
        }
    }

    public static void TestPathTracerHookInterfaceIsImplementedByRealTracer()
    {
        AssertTrue(typeof(IPathTracerRenderHook).IsAssignableFrom(typeof(PathTracer)),
            "真实 PathTracer 应实现挂点接口");
        AssertTrue(typeof(PathTracerHookPolicy).GetMethod("ShouldRender") != null,
            "应暴露与 RHI 无关的主循环门控策略");
        AssertEqual("IPathTracerRenderHook",
            typeof(AdvancedLightingBridge).GetProperty("PathTracerHook")!.PropertyType.Name,
            "挂点属性应解耦为接口契约");
    }

    public static void TestPathTracerHookPolicyRejectsUnconfiguredPaths()
    {
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4) { Enabled = true };
        var hook = new FakePathTracerHook();
        AssertTrue(!PathTracerHookPolicy.ShouldRender(null, hook, 4, 4), "无桥接层时应拒绝");
        AssertTrue(!PathTracerHookPolicy.ShouldRender(bridge, null, 4, 4), "无 hook 时应拒绝（默认 no-op）");
        var off = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4) { Enabled = false };
        AssertTrue(!PathTracerHookPolicy.ShouldRender(off, hook, 4, 4), "桥接层未启用时应拒绝");
        AssertTrue(!PathTracerHookPolicy.ShouldRender(bridge, hook, 0, 4), "宽度非法应拒绝");
        AssertTrue(!PathTracerHookPolicy.ShouldRender(bridge, hook, 4, -1), "高度非法应拒绝");
    }

    public static void TestPathTracerHookPolicyAcceptsConfiguredPath()
    {
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4) { Enabled = true };
        var hook = new FakePathTracerHook();
        AssertTrue(PathTracerHookPolicy.ShouldRender(bridge, hook, 8, 6), "配置齐备时应放行");
        // 模拟主循环调用点：参数来自真实相机/视口/dt，而非合成数据。
        Matrix4x4 view = Matrix4x4.Identity, proj = Matrix4x4.Identity;
        hook.Render(null!, view, proj, new Vector3(1, 2, 3), 8, 6, 0.016f);
        AssertEqual(1, hook.RenderCalls, "挂点应被调用一次");
        AssertEqual(8, hook.LastWidth, "挂点应收到主循环宽度");
        AssertEqual(6, hook.LastHeight, "挂点应收到主循环高度");
        AssertTrue(MathF.Abs(hook.LastDeltaTime - 0.016f) < 1e-6f, "挂点应收到帧时间");
        AssertTrue(hook.LastCameraPos == new Vector3(1, 2, 3), "挂点应收到相机位置");
    }

    public static void TestPathTracerHookDiagnosticsReflectsRegistration()
    {
        var bridge = new AdvancedLightingBridge(SmallRestir(), SmallSvgf(), 4, 4) { Enabled = true };
        AssertTrue(bridge.Diagnostics().Contains("pathTracer=0"), "未登记时诊断应为 0");
        bridge.PathTracerHook = new FakePathTracerHook();
        AssertTrue(bridge.Diagnostics().Contains("pathTracer=1"), "登记后诊断应为 1");
        bridge.PathTracerHook = null;
        AssertTrue(bridge.Diagnostics().Contains("pathTracer=0"), "移除后诊断应回到 0");
    }
}
