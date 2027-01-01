// MicroClusterVisibilityTests.cs — MicroCluster 可见性系统 (视锥剔除 + LOD 选择 + 流式加载 + 帧生命周期) 验证套件
// 覆盖:
//   * 视锥剔除: 视锥内聚类可见, 视锥外/相机背后聚类被剔除
//   * LOD 选择: 远距离小子聚类回退父聚类, 近距离选自身
//   * 帧生命周期: BeginFrame 重置上一帧可见性 / 递增 FrameIndex / EndFrame 固化帧统计快照
//   * PopulateCullResult: 填充正确聚类 ID
//   * 流式加载: HandleStreamingRequest 卸载后即使视锥内也不可见
//   * 聚类注册/移除/清空: 自动分配 ID / RemoveCluster / ClearClusters
//   * 端到端剔除管线: 注册多聚类 → 剔除 → 验证可见集 + 剔除计数
// 全部 CPU 级确定性, 不依赖真实 RHI/GPU (空设备容忍)。
using System;
using System.Numerics;
using YamaEngine.MicroCluster;
using YamaEngine.Rendering;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

/// <summary>MicroCluster 可见性系统验证套件（对齐 UE4.7 Nanite/MicroCluster 可见性缓冲）。</summary>
public sealed class MicroClusterVisibilityTests
{
    // 相机在 (0,0,10) 朝 -Z 看, FOV 90° 透视
    private static readonly Matrix4x4 View =
        Matrix4x4.CreateLookAt(new Vector3(0, 0, 10), new Vector3(0, 0, 0), Vector3.UnitY);
    private static readonly Matrix4x4 Proj =
        Matrix4x4.CreatePerspectiveFieldOfView(MathF.PI * 0.5f, 1f, 0.1f, 1000f);

    private static ViewFrustum MakeFrustum() => new()
    {
        Position = new Vector3(0, 0, 10),
        Direction = new Vector3(0, 0, -1),
        Near = 0.1f,
        Far = 1000f,
        VerticalFov = MathF.PI * 0.5f
    };

    private static MicroClusterCluster MakeCluster(int id, Vector3 center, float size)
    {
        var half = new Vector3(size * 0.5f);
        return new MicroClusterCluster
        {
            ClusterId = id,
            BoundsMin = center - half,
            BoundsMax = center + half
        };
    }

    /// <summary>视锥剔除: 视锥内聚类可见, 视锥外/背后聚类被剔除。</summary>
    public static void TestFrustumCullingSelectsVisibleClusters()
    {
        var vis = new MicroClusterVisibility(null);
        vis.RegisterCluster(MakeCluster(1, new Vector3(0, 0, 0), 1f));      // 前方 → 可见
        vis.RegisterCluster(MakeCluster(2, new Vector3(100, 0, 0), 1f));    // 侧面 → 剔除
        vis.RegisterCluster(MakeCluster(3, new Vector3(0, 0, 50), 1f));     // 背后 → 剔除

        vis.UpdateVisibility(View, Proj, MakeFrustum());

        AssertTrue(vis.IsClusterVisible(1), "视锥内聚类应可见。");
        AssertTrue(!vis.IsClusterVisible(2), "视锥外侧聚类应被剔除。");
        AssertTrue(!vis.IsClusterVisible(3), "相机背后聚类应被剔除。");
        AssertEqual(2, vis.FrustumCulledCount, "应剔除 2 个聚类。");
        AssertEqual(1, vis.VisibleClusterCount, "应恰有 1 个可见聚类。");
    }

    /// <summary>LOD 选择: 远距离小子聚类回退父聚类, 近距离选自身。</summary>
    public static void TestLodSelectsParentWhenProjectedSmall()
    {
        var vis = new MicroClusterVisibility(null);

        // 大父聚类 id=1, 小子聚类 id=2 (ParentCluster=parent)
        var parent = MakeCluster(1, new Vector3(0, 0, 0), 20f);
        var child = MakeCluster(2, new Vector3(0, 0, 0), 0.2f);
        child.ParentCluster = parent;
        vis.RegisterCluster(parent);
        vis.RegisterCluster(child);

        // 近距离: 相机在 (0,0,10) → child 投影 ~18px > 4 → 选自身 (id 2)
        vis.UpdateVisibility(View, Proj, MakeFrustum());
        AssertTrue(vis.IsClusterVisible(2), "近距离小子聚类应选自身。");
        AssertTrue(vis.IsClusterVisible(1), "大父聚类也应可见。");

        // 远距离: 相机移到 (0,0,1000) → child 投影 ~0.18px < 4 → 回退父聚类 (id 1)
        var farView = Matrix4x4.CreateLookAt(new Vector3(0, 0, 1000), new Vector3(0, 0, 0), Vector3.UnitY);
        var farFrustum = MakeFrustum();
        farFrustum.Position = new Vector3(0, 0, 1000);
        vis.UpdateVisibility(farView, Proj, farFrustum);

        AssertTrue(vis.IsClusterVisible(1), "远距离父聚类应可见。");
        AssertTrue(!vis.IsClusterVisible(2), "远距离小子聚类应回退父聚类 (自身不入选)。");
    }

    /// <summary>帧生命周期: BeginFrame 清空上一帧可见性并递增 FrameIndex。</summary>
    public static void TestBeginFrameResetsState()
    {
        var vis = new MicroClusterVisibility(null);
        vis.RegisterCluster(MakeCluster(1, new Vector3(0, 0, 0), 1f));
        vis.UpdateVisibility(View, Proj, MakeFrustum());
        AssertEqual(1, vis.VisibleClusterCount, "前置: 应有一帧可见聚类。");

        int frameBefore = vis.FrameIndex;
        vis.BeginFrame();

        AssertEqual(frameBefore + 1, vis.FrameIndex, "BeginFrame 应递增 FrameIndex。");
        AssertEqual(0, vis.VisibleClusterCount, "BeginFrame 应清空上一帧可见性。");
        AssertEqual(0, vis.FrustumCulledCount, "BeginFrame 应清空剔除计数。");
    }

    /// <summary>PopulateCullResult: 填入正确的聚类 ID。</summary>
    public static void TestPopulateCullResultFillsIds()
    {
        var vis = new MicroClusterVisibility(null);
        vis.RegisterCluster(MakeCluster(10, new Vector3(0, 0, 0), 1f));    // 可见
        vis.RegisterCluster(MakeCluster(11, new Vector3(200, 0, 0), 1f));  // 剔除
        vis.UpdateVisibility(View, Proj, MakeFrustum());

        var result = new SceneCullResult();
        vis.PopulateCullResult(result);

        AssertEqual(1, result.Count, "剔除结果应含 1 个图元。");
        AssertEqual(10u, result.VisiblePrimitives[0], "剔除结果应为聚类 id=10。");
    }

    /// <summary>流式加载: HandleStreamingRequest 卸载后即使视锥内也不可见。</summary>
    public static void TestStreamingOutMakesClusterInvisible()
    {
        var vis = new MicroClusterVisibility(null);
        vis.RegisterCluster(MakeCluster(20, new Vector3(0, 0, 0), 1f));
        vis.UpdateVisibility(View, Proj, MakeFrustum());
        AssertTrue(vis.IsClusterVisible(20), "前置: 流式加载聚类应可见。");

        // 卸载聚类 (以 ClusterOffset 寻址聚类 ID)
        vis.HandleStreamingRequest(new SceneStreamingRequest { ClusterOffset = 20, ShouldLoad = false });
        vis.UpdateVisibility(View, Proj, MakeFrustum());

        AssertTrue(!vis.IsClusterVisible(20), "流式卸载的聚类即使视锥内也不可见。");
        AssertEqual(0, vis.VisibleClusterCount, "卸载后应无可见聚类。");

        // 重新加载
        vis.HandleStreamingRequest(new SceneStreamingRequest { ClusterOffset = 20, ShouldLoad = true });
        vis.UpdateVisibility(View, Proj, MakeFrustum());
        AssertTrue(vis.IsClusterVisible(20), "重新加载后应恢复可见。");
    }

    /// <summary>聚类注册/移除/清空: 自动分配 ID / RemoveCluster / ClearClusters。</summary>
    public static void TestRegisterRemoveClearClusters()
    {
        var vis = new MicroClusterVisibility(null);

        // 未分配 ID (0) 的聚类应自动分配唯一 ID
        vis.RegisterCluster(MakeCluster(0, new Vector3(0, 0, 0), 1f));
        AssertEqual(1, vis.TotalClusterCount, "应注册 1 个聚类。");
        var autoCluster = vis.GetCluster(1);
        AssertTrue(autoCluster != null, "自动分配的聚类应可通过 ID 查询。");

        // 移除
        vis.RegisterCluster(MakeCluster(5, new Vector3(5, 0, 0), 1f));
        AssertEqual(2, vis.TotalClusterCount, "应注册 2 个聚类。");
        AssertTrue(vis.RemoveCluster(5), "RemoveCluster 应成功。");
        AssertEqual(1, vis.TotalClusterCount, "移除后应剩 1 个聚类。");
        AssertTrue(!vis.RemoveCluster(5), "再次移除应失败。");

        // 清空
        vis.ClearClusters();
        AssertEqual(0, vis.TotalClusterCount, "清空后应无聚类。");
    }

    /// <summary>端到端剔除管线: 注册多聚类 → 剔除 → 验证可见集 + 剔除计数。</summary>
    public static void TestEndToEndCullPipeline()
    {
        var vis = new MicroClusterVisibility(null);
        vis.RegisterCluster(MakeCluster(1, new Vector3(0, 0, 0), 1f));      // 可见
        vis.RegisterCluster(MakeCluster(2, new Vector3(-1, 0, 0), 1f));     // 可见
        vis.RegisterCluster(MakeCluster(3, new Vector3(0, 20, 0), 1f));     // 上侧 → 剔除 (63° > 45° 半 FOV)
        vis.RegisterCluster(MakeCluster(4, new Vector3(0, 0, -30), 1f));    // 前方远处 → 可见
        vis.RegisterCluster(MakeCluster(5, new Vector3(500, 0, 0), 1f));    // 侧面 → 剔除

        vis.UpdateVisibility(View, Proj, MakeFrustum());

        AssertEqual(3, vis.VisibleClusterCount, "应恰有 3 个可见聚类。");
        AssertEqual(2, vis.FrustumCulledCount, "应剔除 2 个聚类。");
        AssertTrue(vis.IsClusterVisible(1), "聚类 1 应可见。");
        AssertTrue(vis.IsClusterVisible(2), "聚类 2 应可见。");
        AssertTrue(!vis.IsClusterVisible(3), "上侧聚类 3 应剔除。");
        AssertTrue(vis.IsClusterVisible(4), "前方聚类 4 应可见。");
        AssertTrue(!vis.IsClusterVisible(5), "侧面聚类 5 应剔除。");

        // 端到端: 剔除结果可被消费
        var result = new SceneCullResult();
        vis.PopulateCullResult(result);
        AssertEqual(3, result.Count, "剔除结果应含 3 个图元。");
    }

    // ════════════════════════════════════════════════════════════
    //  测试盲区回归：自动 ID 与显式 ID 冲突 / 移除后可见状态残留
    // ════════════════════════════════════════════════════════════

    /// <summary>自动分配的 ID 不得撞上已显式注册的小 ID 并覆盖字典。</summary>
    public static void TestAutoIdSkipsExplicitIds()
    {
        var vis = new MicroClusterVisibility(null);
        var explicitOne = MakeCluster(1, new Vector3(0, 0, 0), 1f);
        var auto = MakeCluster(0, new Vector3(2, 0, 0), 1f);
        vis.RegisterCluster(explicitOne);
        vis.RegisterCluster(auto);

        AssertEqual(2, vis.TotalClusterCount, "应注册 2 个聚类。");
        AssertTrue(vis.GetCluster(1) == explicitOne, "显式 id=1 的聚类不应被自动分配覆盖。");
        AssertTrue(auto.ClusterId != 1, "自动分配应跳过已占用的 1。");
        AssertTrue(vis.GetCluster(auto.ClusterId) == auto, "自动分配的聚类应可通过新 ID 查询。");
        AssertTrue(vis.GetCluster(1) != auto, "字典不应指向后注册的聚类。");
    }

    /// <summary>显式大 ID 之后连续自动分配，均不得冲突。</summary>
    public static void TestAutoIdAfterHighExplicitId()
    {
        var vis = new MicroClusterVisibility(null);
        var high = MakeCluster(400, new Vector3(0, 0, 0), 1f);
        vis.RegisterCluster(high);
        var a = MakeCluster(0, new Vector3(2, 0, 0), 1f);
        var b = MakeCluster(0, new Vector3(4, 0, 0), 1f);
        vis.RegisterCluster(a);
        vis.RegisterCluster(b);

        AssertEqual(3, vis.TotalClusterCount, "应注册 3 个聚类。");
        AssertTrue(vis.GetCluster(400) == high, "显式大 ID 应保持可查。");
        AssertTrue(a.ClusterId != 400 && b.ClusterId != 400, "自动 ID 不应占用 400。");
        AssertTrue(a.ClusterId != b.ClusterId, "连续自动分配应互不相同。");
        AssertTrue(vis.GetCluster(a.ClusterId) == a && vis.GetCluster(b.ClusterId) == b,
            "自动分配的聚类都应可通过各自 ID 查询。");
    }

    /// <summary>重复显式 ID 应被重新分配，且不得覆盖先注册者。</summary>
    public static void TestDuplicateExplicitIdGetsUniqueId()
    {
        var vis = new MicroClusterVisibility(null);
        var first = MakeCluster(7, new Vector3(0, 0, 0), 1f);
        var second = MakeCluster(7, new Vector3(2, 0, 0), 1f);
        vis.RegisterCluster(first);
        vis.RegisterCluster(second);

        AssertEqual(7, first.ClusterId, "先注册者应保留原 ID。");
        AssertTrue(second.ClusterId != 7, "重复显式 ID 应被重新分配。");
        AssertEqual(2, vis.TotalClusterCount, "两个聚类都应保留。");
        AssertTrue(vis.GetCluster(7) == first, "字典中 7 仍应指向先注册者。");
        AssertTrue(vis.GetCluster(second.ClusterId) == second, "重分配者应可通过新 ID 查询。");
    }

    /// <summary>移除当前帧可见的聚类后，可见集合与剔除结果必须同步收敛。</summary>
    public static void TestRemoveClusterClearsVisibleState()
    {
        var vis = new MicroClusterVisibility(null);
        vis.RegisterCluster(MakeCluster(1, new Vector3(0, 0, 0), 1f));
        vis.RegisterCluster(MakeCluster(2, new Vector3(-1, 0, 0), 1f));
        vis.UpdateVisibility(View, Proj, MakeFrustum());
        AssertEqual(2, vis.VisibleClusterCount, "前置: 两个聚类都应可见。");

        AssertTrue(vis.RemoveCluster(1), "移除应成功。");
        AssertTrue(!vis.IsClusterVisible(1), "已删除聚类不应仍报告可见。");
        AssertTrue(!vis.IsVisible(1), "IsVisible 也应同步。");
        AssertEqual(1, vis.VisibleClusterCount, "可见数应降为 1。");
        foreach (var id in vis.VisibleClusterIds)
            AssertTrue(id != 1, "可见 ID 列表不应残留已删除聚类。");

        var result = new SceneCullResult();
        vis.PopulateCullResult(result);
        AssertEqual(1, result.Count, "剔除结果不应含已删除聚类。");
        AssertEqual(2u, result.VisiblePrimitives[0], "剔除结果应只含保留的聚类。");
    }

    /// <summary>EndFrame 固化本帧真实状态：可见/剔除/流式/LOD 掩码均来自本帧。</summary>
    public static void TestEndFrameSnapshotsRealFrameState()
    {
        var vis = new MicroClusterVisibility(null);
        vis.RegisterCluster(MakeCluster(1, new Vector3(0, 0, 0), 1f));      // 可见, LOD 0
        vis.RegisterCluster(MakeCluster(2, new Vector3(100, 0, 0), 1f));    // 剔除
        vis.RegisterCluster(MakeCluster(3, new Vector3(0, 0, 50), 1f));     // 背后剔除
        var lod2 = MakeCluster(4, new Vector3(-1, 0, 0), 1f);
        lod2.LODLevel = 2;
        vis.RegisterCluster(lod2);                                          // 可见, LOD 2

        vis.BeginFrame();
        vis.UpdateVisibility(View, Proj, MakeFrustum());
        AssertEqual(0, vis.LastFrameStats.VisibleClusterCount, "EndFrame 之前不应提前发布快照。");
        vis.EndFrame();

        var s = vis.LastFrameStats;
        AssertEqual(vis.FrameIndex, s.FrameIndex, "快照帧索引应等于当前帧。");
        AssertEqual(4, s.TotalClusterCount, "快照应记录 4 个注册聚类。");
        AssertEqual(2, s.VisibleClusterCount, "快照应有 2 个可见聚类。");
        AssertEqual(2, s.FrustumCulledCount, "快照应记录 2 个视锥剔除。");
        AssertEqual(0, s.StreamedOutCount, "本帧无流式卸载。");
        AssertEqual(0, s.RecordedClusterCount, "空设备不应录制可见性绘制。");
        AssertEqual(1 | (1 << 2), s.VisibleLodMask, "LOD 掩码应含第 0 与第 2 级。");
        AssertTrue(s.VisibilityMs >= 0.0, "可见性耗时应非负。");
    }

    /// <summary>EndFrame 同帧幂等；BeginFrame 清零录制计数与可见集合。</summary>
    public static void TestEndFrameIsIdempotentAndBeginFrameClearsRecording()
    {
        var vis = new MicroClusterVisibility(null);
        vis.RegisterCluster(MakeCluster(1, new Vector3(0, 0, 0), 1f));
        vis.BeginFrame(); // 真实帧生命周期从 BeginFrame 起，帧索引先推进到 1
        vis.UpdateVisibility(View, Proj, MakeFrustum());
        vis.EndFrame();
        AssertEqual(1, vis.LastFrameStats.VisibleClusterCount, "首帧快照应有 1 个可见聚类。");

        vis.EndFrame(); // 同帧重复调用不得累加或漂移
        AssertEqual(1, vis.LastFrameStats.VisibleClusterCount, "重复 EndFrame 不应累加可见数。");
        AssertEqual(1, vis.LastFrameStats.FrameIndex, "重复 EndFrame 不应推进帧索引。");

        vis.BeginFrame();
        AssertEqual(0, vis.RecordedClusterCount, "BeginFrame 应清零本帧录制计数。");
        AssertEqual(0, vis.VisibleClusterCount, "BeginFrame 应清空可见集合。");
        vis.EndFrame();
        AssertEqual(2, vis.LastFrameStats.FrameIndex, "新帧快照帧索引应递增。");
        AssertEqual(0, vis.LastFrameStats.VisibleClusterCount, "新帧未剔除时可见数应为 0。");
    }

    /// <summary>帧统计跟踪流式卸载状态与非零 LOD 层级。</summary>
    public static void TestFrameStatsTrackStreamingAndLod()
    {
        var vis = new MicroClusterVisibility(null);
        var a = MakeCluster(1, new Vector3(0, 0, 0), 1f);
        a.LODLevel = 3;
        vis.RegisterCluster(a);
        vis.RegisterCluster(MakeCluster(2, new Vector3(1, 0, 0), 1f));
        vis.HandleStreamingRequest(new SceneStreamingRequest { ClusterOffset = 2, ShouldLoad = false });
        vis.UpdateVisibility(View, Proj, MakeFrustum());
        vis.EndFrame();

        var s = vis.LastFrameStats;
        AssertEqual(1, s.StreamedOutCount, "快照应记录 1 个流式卸载聚类。");
        AssertEqual(1, s.VisibleClusterCount, "仅 LOD 3 聚类可见。");
        AssertEqual(1 << 3, s.VisibleLodMask, "LOD 掩码应只含第 3 级。");
        AssertEqual(0, s.FrustumCulledCount, "流式卸载不计入视锥剔除。");
    }
}
