// CameraMotionDetector.cs — 路径追踪渐进式累积的相机运动检测（纯 CPU，无 RHI 依赖）
//
// 背景：PathTracer.DetectCameraMovement 此前是桩实现，注释写着「简化: 始终假设移动
// (实际应比较与上帧的差异)」，代码却是 `return _frameIndex == 1;` —— 注释与代码矛盾，
// 实际效果是**只有第一帧重置累积**：相机平移/旋转/变 FOV 后旧视角的辐射度仍混在
// 累积缓冲里，造成拖影与错误收敛。渐进式累积的正确条件是「相对上一帧的相机状态变化」。
//
// 本类把判定抽成无 RHICommandList / RHIDevice 依赖的纯 CPU 组件，因此可在 xUnit
// 套件中完整回归；PathTracer 只持有一个实例并委托判定，GPU 管线代码不变。
//
// 口径：这是 CPU 侧累积重置逻辑的修复，不等于真机画质验证；拖影改善、
// 收敛速度与帧时间仍需 Windows + Vulkan 真机出图与帧时间基线背书。

using System;
using System.Numerics;

namespace YamaEngine.Rendering;

/// <summary>
/// 逐帧比较 view / proj 矩阵与相机位置，判定是否需要重置渐进式累积。
/// 历史**每帧更新**（无论是否判定为移动），保证比较对象是上一帧而非首帧。
/// </summary>
public sealed class CameraMotionDetector
{
    private const float DefaultEpsilon = 1e-5f;

    private readonly float _epsilon;
    private bool _hasHistory;
    private Matrix4x4 _lastView;
    private Matrix4x4 _lastProj;
    private Vector3 _lastCameraPos;

    public CameraMotionDetector(float epsilon = DefaultEpsilon)
    {
        if (float.IsNaN(epsilon) || epsilon <= 0f)
            throw new ArgumentOutOfRangeException(nameof(epsilon), "容差必须是正有限值。");
        _epsilon = epsilon;
    }

    /// <summary>是否已记录上一帧相机状态。</summary>
    public bool HasHistory => _hasHistory;

    /// <summary>判定容差（矩阵元素与相机位置的绝对差阈值）。</summary>
    public float Epsilon => _epsilon;

    /// <summary>清除历史；下一次 Detect 视为首帧。</summary>
    public void Reset()
    {
        _hasHistory = false;
        _lastView = default;
        _lastProj = default;
        _lastCameraPos = default;
    }

    /// <summary>
    /// 返回 true 表示相机状态相对上一帧发生变化，调用方应把累积帧数归零。
    /// 首帧（无历史）也返回 true，与原有「首帧重置」行为一致。
    /// </summary>
    public bool Detect(in Matrix4x4 view, in Matrix4x4 proj, Vector3 cameraPos)
    {
        if (!_hasHistory)
        {
            Save(view, proj, cameraPos);
            return true;
        }
        bool moved = !NearEqual(_lastView, view, _epsilon)
                  || !NearEqual(_lastProj, proj, _epsilon)
                  || (cameraPos - _lastCameraPos).LengthSquared() > _epsilon * _epsilon;
        Save(view, proj, cameraPos);
        return moved;
    }

    private void Save(in Matrix4x4 view, in Matrix4x4 proj, Vector3 cameraPos)
    {
        _lastView = view;
        _lastProj = proj;
        _lastCameraPos = cameraPos;
        _hasHistory = true;
    }

    private static bool NearEqual(in Matrix4x4 a, in Matrix4x4 b, float eps)
        => MathF.Abs(a.M11 - b.M11) <= eps && MathF.Abs(a.M12 - b.M12) <= eps
        && MathF.Abs(a.M13 - b.M13) <= eps && MathF.Abs(a.M14 - b.M14) <= eps
        && MathF.Abs(a.M21 - b.M21) <= eps && MathF.Abs(a.M22 - b.M22) <= eps
        && MathF.Abs(a.M23 - b.M23) <= eps && MathF.Abs(a.M24 - b.M24) <= eps
        && MathF.Abs(a.M31 - b.M31) <= eps && MathF.Abs(a.M32 - b.M32) <= eps
        && MathF.Abs(a.M33 - b.M33) <= eps && MathF.Abs(a.M34 - b.M34) <= eps
        && MathF.Abs(a.M41 - b.M41) <= eps && MathF.Abs(a.M42 - b.M42) <= eps
        && MathF.Abs(a.M43 - b.M43) <= eps && MathF.Abs(a.M44 - b.M44) <= eps;
}
