// 由 scripts/gen_capability_probe.py 生成；候选筛选口径见 docs/CAPABILITY_PROBE.md
// 真实方法调用入口：不是 typeof 登记，而是逐个调用可证明安全的纯静态方法。
// 异常原样抛出，由 dotnet test 暴露；不吞异常、不降阈值、不伪造结果。
using System;
using System.Collections.Generic;

namespace YamaEngine.Diagnostics
{
    /// <summary>子系统能力探针：把登记面实现变成编译集内真实可执行的调用。</summary>
    public static class SubsystemCapabilityProbe
    {
        public const int Count = 25;

        /// <summary>与 Invoke 下标一致的完整方法名。</summary>
        public static string[] Names()
        {
            return new string[]
            {
                "YamaEngine.Audio.MetaSounds.MetaSoundPresets.SubBass",
                "YamaEngine.Audio.MetaSounds.MetaSoundPresets.Pluck",
                "YamaEngine.Audio.MetaSounds.MetaSoundPresets.NoisePerc",
                "YamaEngine.Audio.MetaSounds.MetaSoundPresets.FilterSweep",
                "YamaEngine.DCC.DccConnectorCatalog.CreateDefault",
                "YamaEngine.Diagnostics.FrameDebugger.GetCapturedFrames",
                "YamaEngine.Diagnostics.FrameDebugger.GetLastFrame",
                "YamaEngine.Diagnostics.PerformanceMonitor.GetFrameReport",
                "YamaEngine.ECS.DefaultSystemGroupSetup.CreateDefault",
                "YamaEngine.Bricks.BrickCatalogWiring.RegisteredBudget",
                "YamaEngine.Bricks.BrickCatalogWiring.Diagnostics",
                "YamaEngine.Gameplay.Full.GameplayBridge.CreateBridgedWorld",
                "YamaEngine.Gameplay.TargetingPresetFactory.CreateSelf",
                "YamaEngine.Gameplay.TargetingPresetFactory.GetAllPresets",
                "YamaEngine.Gameplay.TargetingSystemBootstrap.Initialize",
                "YamaEngine.MicroCluster.MicroClusterComputeShaders.GetClusterCullCSSource",
                "YamaEngine.MicroCluster.MicroClusterComputeShaders.GetClusterRenderVSSource",
                "YamaEngine.MicroCluster.MicroClusterComputeShaders.GetClusterRenderPSSource",
                "YamaEngine.MicroCluster.MicroClusterComputeShaders.GetEdgeCollapseCSSource",
                "YamaEngine.MicroCluster.MicroClusterComputeShaders.GetImpostorRenderVSSource",
                "YamaEngine.MicroCluster.MicroClusterComputeShaders.GetImpostorRenderPSSource",
                "YamaEngine.MicroCluster.MicroClusterComputeShaders.GetAllShaderSources",
                "YamaEngine.Particles.GPUCurveSampler.GenerateSamplerHLSL",
                "YamaEngine.Rendering.DemoSceneGenerator.GenerateDemoScene",
                "YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap.CreateDefault",
            };
        }

        /// <summary>按下标真实调用；返回可核对的结果摘要，越界返回 null。</summary>
        public static string? Invoke(int index)
        {
            switch (index)
            {
                case 0: return Describe(global::YamaEngine.Audio.MetaSounds.MetaSoundPresets.SubBass());
                case 1: return Describe(global::YamaEngine.Audio.MetaSounds.MetaSoundPresets.Pluck());
                case 2: return Describe(global::YamaEngine.Audio.MetaSounds.MetaSoundPresets.NoisePerc());
                case 3: return Describe(global::YamaEngine.Audio.MetaSounds.MetaSoundPresets.FilterSweep());
                case 4: return Describe(global::YamaEngine.DCC.DccConnectorCatalog.CreateDefault());
                case 5: return Describe(global::YamaEngine.Diagnostics.FrameDebugger.GetCapturedFrames());
                case 6: return Describe(global::YamaEngine.Diagnostics.FrameDebugger.GetLastFrame());
                case 7: return Describe(global::YamaEngine.Diagnostics.PerformanceMonitor.GetFrameReport());
                case 8: return Describe(global::YamaEngine.ECS.DefaultSystemGroupSetup.CreateDefault());
                case 9: return Describe(global::YamaEngine.Bricks.BrickCatalogWiring.RegisteredBudget());
                case 10: return Describe(global::YamaEngine.Bricks.BrickCatalogWiring.Diagnostics());
                case 11: return Describe(global::YamaEngine.Gameplay.Full.GameplayBridge.CreateBridgedWorld());
                case 12: return Describe(global::YamaEngine.Gameplay.TargetingPresetFactory.CreateSelf());
                case 13: return Describe(global::YamaEngine.Gameplay.TargetingPresetFactory.GetAllPresets());
                case 14: return Describe(global::YamaEngine.Gameplay.TargetingSystemBootstrap.Initialize());
                case 15: return Describe(global::YamaEngine.MicroCluster.MicroClusterComputeShaders.GetClusterCullCSSource());
                case 16: return Describe(global::YamaEngine.MicroCluster.MicroClusterComputeShaders.GetClusterRenderVSSource());
                case 17: return Describe(global::YamaEngine.MicroCluster.MicroClusterComputeShaders.GetClusterRenderPSSource());
                case 18: return Describe(global::YamaEngine.MicroCluster.MicroClusterComputeShaders.GetEdgeCollapseCSSource());
                case 19: return Describe(global::YamaEngine.MicroCluster.MicroClusterComputeShaders.GetImpostorRenderVSSource());
                case 20: return Describe(global::YamaEngine.MicroCluster.MicroClusterComputeShaders.GetImpostorRenderPSSource());
                case 21: return Describe(global::YamaEngine.MicroCluster.MicroClusterComputeShaders.GetAllShaderSources());
                case 22: return Describe(global::YamaEngine.Particles.GPUCurveSampler.GenerateSamplerHLSL());
                case 23: return Describe(global::YamaEngine.Rendering.DemoSceneGenerator.GenerateDemoScene());
                case 24: return Describe(global::YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap.CreateDefault());
                default: return null;
            }
        }

        private static string Describe(object? value)
        {
            if (value == null) return "null";
            var s = value.ToString();
            return s == null ? "empty" : (s.Length > 0 ? s : "empty");
        }

        /// <summary>顺序调用全部探针，返回每个结果摘要；任一异常原样抛出。</summary>
        public static string[] InvokeAll()
        {
            var result = new string[25];
            for (int i = 0; i < Count; i++)
                result[i] = Invoke(i) ?? "null";
            return result;
        }

        /// <summary>可核对诊断：探针数、覆盖文件数、结果摘要数。</summary>
        public static string Diagnostics()
        {
            return "probes=" + Count.ToString() + " files=12" +
                   " results=" + InvokeAll().Length.ToString();
        }
    }
}

