// CameraMotionDetectorTests.cs — 渐进式累积相机运动检测的纯 CPU 回归
// 不创建 RHIDevice、不触碰 GPU、不触网；全部输入有界（矩阵 + 向量）。
// 由 XunitAdapter 反射发现 public static void Test*() 并交给 dotnet test 执行。
using System;
using System.Numerics;
using System.Reflection;
using YamaEngine.Rendering;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class CameraMotionDetectorTests
{
    private static Matrix4x4 View(float x)
        => Matrix4x4.CreateLookAt(new Vector3(x, 0f, 0f), new Vector3(x, 0f, 1f), Vector3.UnitY);

    private static Matrix4x4 Proj(float fov)
        => Matrix4x4.CreatePerspectiveFieldOfView(fov, 16f / 9f, 0.1f, 1000f);

    private static readonly Matrix4x4 BaseView = View(0f);
    private static readonly Matrix4x4 BaseProj = Proj(MathF.PI / 3f);
    private static readonly Vector3 BasePos = Vector3.Zero;

    public static void TestCameraMotionFirstFrameResetsAndStoresHistory()
    {
        var d = new CameraMotionDetector();
        AssertTrue(!d.HasHistory, "初始应无历史");
        AssertTrue(d.Detect(BaseView, BaseProj, BasePos), "首帧应重置累积");
        AssertTrue(d.HasHistory, "首帧后应记录历史");
    }

    public static void TestCameraMotionStaticFrameDoesNotReset()
    {
        var d = new CameraMotionDetector();
        AssertTrue(d.Detect(BaseView, BaseProj, BasePos), "首帧应重置");
        for (int i = 0; i < 8; i++)
            AssertTrue(!d.Detect(BaseView, BaseProj, BasePos), "静止帧不应重置累积");
    }

    public static void TestCameraMotionTranslationResets()
    {
        var d = new CameraMotionDetector();
        d.Detect(BaseView, BaseProj, BasePos);
        AssertTrue(d.Detect(BaseView, BaseProj, new Vector3(0.5f, 0f, 0f)), "相机平移应重置");
        AssertTrue(!d.Detect(BaseView, BaseProj, new Vector3(0.5f, 0f, 0f)), "停在新位置后不应持续重置");
    }

    public static void TestCameraMotionViewChangeResets()
    {
        var d = new CameraMotionDetector();
        d.Detect(BaseView, BaseProj, BasePos);
        AssertTrue(d.Detect(View(2f), BaseProj, new Vector3(2f, 0f, 0f)), "view 矩阵变化应重置");
        AssertTrue(!d.Detect(View(2f), BaseProj, new Vector3(2f, 0f, 0f)), "视角稳定后不应重置");
    }

    public static void TestCameraMotionProjectionChangeResets()
    {
        var d = new CameraMotionDetector();
        d.Detect(BaseView, BaseProj, BasePos);
        AssertTrue(d.Detect(BaseView, Proj(MathF.PI / 4f), BasePos), "FOV/投影变化应重置");
        AssertTrue(!d.Detect(BaseView, Proj(MathF.PI / 4f), BasePos), "投影稳定后不应重置");
    }

    public static void TestCameraMotionSubEpsilonNoiseIgnored()
    {
        var d = new CameraMotionDetector(1e-3f);
        d.Detect(BaseView, BaseProj, BasePos);
        AssertTrue(!d.Detect(BaseView, BaseProj, new Vector3(1e-4f, 0f, 0f)),
            "亚容差抖动应被忽略");
        AssertTrue(d.Detect(BaseView, BaseProj, new Vector3(1e-2f, 0f, 0f)),
            "超容差位移应被检出");
    }

    public static void TestCameraMotionHistoryAdvancesEveryFrame()
    {
        // 连续小步平移：每步都相对「上一帧」超容差，应逐帧检出而非只比对首帧
        var loose = new CameraMotionDetector(1e-6f);
        loose.Detect(BaseView, BaseProj, BasePos);
        for (int i = 1; i <= 5; i++)
        {
            float x = i * 0.01f;
            AssertTrue(loose.Detect(View(x), BaseProj, new Vector3(x, 0f, 0f)),
                "每帧应相对上一帧判定");
        }
        AssertTrue(!loose.Detect(View(0.05f), BaseProj, new Vector3(0.05f, 0f, 0f)),
            "停止移动后历史应停在最后一帧");
    }

    public static void TestCameraMotionResetClearsHistory()
    {
        var d = new CameraMotionDetector();
        d.Detect(BaseView, BaseProj, BasePos);
        d.Reset();
        AssertTrue(!d.HasHistory, "Reset 应清空历史");
        AssertTrue(d.Detect(BaseView, BaseProj, BasePos), "Reset 后首帧应重置累积");
        AssertTrue(!d.Detect(BaseView, BaseProj, BasePos), "Reset 后静止帧不应重置");
    }

    public static void TestCameraMotionRejectsInvalidEpsilon()
    {
        AssertThrows<ArgumentOutOfRangeException>(() => new CameraMotionDetector(0f), "零容差应拒绝");
        AssertThrows<ArgumentOutOfRangeException>(() => new CameraMotionDetector(-1f), "负容差应拒绝");
        AssertThrows<ArgumentOutOfRangeException>(() => new CameraMotionDetector(float.NaN), "NaN 容差应拒绝");
        var d = new CameraMotionDetector(1e-4f);
        AssertTrue(MathF.Abs(d.Epsilon - 1e-4f) < 1e-9f, "应保留构造容差");
    }

    public static void TestCameraMotionDetectorHasNoRhiDependency()
    {
        // 证明该组件可在无 GPU 的纯 CPU 套件中回归：字段不得引用 RHI 类型
        var t = typeof(CameraMotionDetector);
        foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
        {
            string tn = f.FieldType.FullName ?? "";
            AssertTrue(!tn.Contains(".RHI."), "检测器字段不应依赖 RHI 类型: " + tn);
        }
        AssertTrue(t.GetMethod("Detect", BindingFlags.Public | BindingFlags.Instance) != null,
            "应暴露 Detect 入口");
        AssertTrue(t.GetMethod("Reset", BindingFlags.Public | BindingFlags.Instance) != null,
            "应暴露 Reset 入口");
    }

    public static void TestPathTracerUsesCameraMotionDetector()
    {
        // 防回退：PathTracer 必须持有检测器并委托判定，不能退回 `_frameIndex == 1` 桩实现
        var t = typeof(PathTracer);
        var f = t.GetField("_cameraMotion", BindingFlags.Instance | BindingFlags.NonPublic);
        AssertTrue(f != null, "PathTracer 应持有 _cameraMotion 字段");
        AssertEqual(typeof(CameraMotionDetector), f!.FieldType, "检测器字段类型应为 CameraMotionDetector");
        var m = t.GetMethod("DetectCameraMovement", BindingFlags.Instance | BindingFlags.NonPublic);
        AssertTrue(m != null, "PathTracer 应保留 DetectCameraMovement 判定入口");
        AssertEqual(3, m!.GetParameters().Length, "判定入口应接收 view/proj/cameraPos 三项");
    }
}
