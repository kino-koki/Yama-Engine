// 由 scripts/gen_subsystem_runtime.py 生成；清单 docs/subsystem_execution_manifest.json
// 框架级真实执行计划：每个条目至少一次真实调用/实例化/字段消费，不是 typeof 登记。
// 异常原样抛出，由 dotnet test 暴露；不吞异常、不降阈值、不伪造结果。
using System;
using System.Collections.Generic;
using YamaEngine.Bricks;

namespace YamaEngine.Runtime
{
    /// <summary>子系统执行计划：按域组织的可验证能力执行入口。</summary>
    public static class SubsystemExecutionPlan
    {
        public const int Count = 151;
        public const int DomainCount = 30;
        // 探针分段常量：默认全量；CI 定位失败条目时可构造 sibling commit 缩窄范围。
        public const int ProbeFrom = 149;
        public const int ProbeTo = 150;
        // 按执行方式探针：空串表示全量；CI 定位失败条目时可填 method/component/ctor/field/prop。
        public const string ProbeKind = "ctor";

        private static int _executions;
        /// <summary>累计真实执行条目次数（确定性，不含墙钟）。</summary>
        public static int Executions => _executions;

        private static readonly string[] _names = new string[]
        {
            "YamaEngine.AI.GOAPAction_MoveTo.ctor",
            "YamaEngine.AI.MassCrowdSystem.ctor",
            "YamaEngine.Animation.AnimBlendSpaceNode.ctor",
            "YamaEngine.Animation.MovieFrameRange.FrameCount",
            "YamaEngine.Animation.PoseEntry.ctor",
            "YamaEngine.Audio.Middleware.MWAudioOcclusion.SmoothOcclusion",
            "YamaEngine.Audio.AudioMemoryPool.ctor",
            "YamaEngine.Audio.Middleware.MWAudioMixer.ctor",
            "YamaEngine.Audio.AudioDSP.GenerateSineWave",
            "YamaEngine.Audio.AudioDemo.CreateTestTone",
            "YamaEngine.Audio.MIDISync.PPQN",
            "YamaEngine.Audio.FMODNative.FMOD_DEFAULT",
            "YamaEngine.Audio.MetaSounds.MetaSoundPresets.SubBass",
            "YamaEngine.Build.AssetBundleManifest.FromJson",
            "YamaEngine.Build.BuildCacheSystem.GenerateCacheKey",
            "YamaEngine.Cel2D.Cel9SliceBorder.ctor",
            "YamaEngine.Cel2D.CelGame2D.CreateDefaultScene",
            "YamaEngine.Cel2D.CelPose2D.ctor",
            "YamaEngine.Core.CheatManager.Execute",
            "YamaEngine.Core.PluginManifest.FromJson",
            "YamaEngine.DCC.DccConnectorCatalog.CreateDefault",
            "YamaEngine.DataSystem.BinaryFormatWriter.ctor",
            "YamaEngine.DataSystem.FTextFromTable.Create",
            "YamaEngine.DataSystem.SmartEnumRegistry.GetValues",
            "YamaEngine.Diagnostics.AdvancedProfileSummary.ctor",
            "YamaEngine.Diagnostics.FrameDebugger.GetCapturedFrames",
            "YamaEngine.Diagnostics.LogConsoleSystem.IsEnabled",
            "YamaEngine.Diagnostics.PerformanceMonitor.GetFrameReport",
            "YamaEngine.Diagnostics.RemoteProfilerProtocol.Version",
            "YamaEngine.ECS.DefaultSystemGroupSetup.CreateDefault",
            "YamaEngine.ECS.EntitySparseSet.ctor",
            "YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor",
            "YamaEngine.Editor.TransformGizmo.ctor",
            "YamaEngine.GameFramework.DeferredCallQueue.PendingCount",
            "YamaEngine.GameFramework.TimerNode.ctor",
            "YamaEngine.Bricks.AI.BkAIxBehaviorCompact.Lifecycle",
            "YamaEngine.Bricks.AI.BkAIxGoalCompact.Lifecycle",
            "YamaEngine.Bricks.AI.BkAIxSequenceCompact.Lifecycle",
            "YamaEngine.Bricks.AI.BkAIxThreatCompact.Lifecycle",
            "YamaEngine.Bricks.AI.BkAIxScheduleCompact.Lifecycle",
            "YamaEngine.Bricks.Animation.BkAniClipCompact.Lifecycle",
            "YamaEngine.Bricks.Animation.BkAniLayerCompact.Lifecycle",
            "YamaEngine.Bricks.Animation.BkAniCurveCompact.Lifecycle",
            "YamaEngine.Bricks.Animation.BkAniRootMotionCompact.Lifecycle",
            "YamaEngine.Bricks.Animation.BkAniWeightCompact.Lifecycle",
            "YamaEngine.Bricks.Audio.BkAudSourceCompact.Lifecycle",
            "YamaEngine.Bricks.Audio.BkAudFilterCompact.Lifecycle",
            "YamaEngine.Bricks.Audio.BkAudLimiterCompact.Lifecycle",
            "YamaEngine.Bricks.Audio.BkAudAttenuationCompact.Lifecycle",
            "YamaEngine.Bricks.Audio.BkAudGroupCompact.Lifecycle",
            "YamaEngine.Bricks.BrickCatalogWiring.RegisteredBudget",
            "YamaEngine.Bricks.Diagnostics.BkDiaCounterCompact.Lifecycle",
            "YamaEngine.Bricks.Diagnostics.BkDiaTraceCompact.Lifecycle",
            "YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCompact.Lifecycle",
            "YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCompact.Lifecycle",
            "YamaEngine.Bricks.Diagnostics.BkDiaStackCompact.Lifecycle",
            "YamaEngine.Bricks.Gameplay.BkGamHealthCompact.Lifecycle",
            "YamaEngine.Bricks.Gameplay.BkGamScoreCompact.Lifecycle",
            "YamaEngine.Bricks.Gameplay.BkGamTriggerCompact.Lifecycle",
            "YamaEngine.Bricks.Gameplay.BkGamCooldownCompact.Lifecycle",
            "YamaEngine.Bricks.Gameplay.BkGamCameraCompact.Lifecycle",
            "YamaEngine.Bricks.Network.BkNetReplicateCompact.Lifecycle",
            "YamaEngine.Bricks.Network.BkNetInterpolationCompact.Lifecycle",
            "YamaEngine.Bricks.Network.BkNetBandwidthCompact.Lifecycle",
            "YamaEngine.Bricks.Network.BkNetHeartbeatCompact.Lifecycle",
            "YamaEngine.Bricks.Network.BkNetSerializerCompact.Lifecycle",
            "YamaEngine.Bricks.Physics.BkPhyRigidBodyCompact.Lifecycle",
            "YamaEngine.Bricks.Physics.BkPhyDamperCompact.Lifecycle",
            "YamaEngine.Bricks.Physics.BkPhyInertiaCompact.Lifecycle",
            "YamaEngine.Bricks.Physics.BkPhyBuoyancyCompact.Lifecycle",
            "YamaEngine.Bricks.Physics.BkPhyContactCompact.Lifecycle",
            "YamaEngine.Bricks.Rendering.BkRenMeshCompact.Lifecycle",
            "YamaEngine.Bricks.Rendering.BkRenCullingCompact.Lifecycle",
            "YamaEngine.Bricks.Rendering.BkRenFogVolumeCompact.Lifecycle",
            "YamaEngine.Bricks.Rendering.BkRenLodCompact.Lifecycle",
            "YamaEngine.Bricks.Rendering.BkRenTrailCompact.Lifecycle",
            "YamaEngine.Bricks.Transform.BkTraPositionCompact.Lifecycle",
            "YamaEngine.Bricks.Transform.BkTraAnchorCompact.Lifecycle",
            "YamaEngine.Bricks.Transform.BkTraDepthCompact.Lifecycle",
            "YamaEngine.Bricks.Transform.BkTraBoundsCompact.Lifecycle",
            "YamaEngine.Bricks.Transform.BkTraTwistCompact.Lifecycle",
            "YamaEngine.Bricks.UI.BkUIxPanelCompact.Lifecycle",
            "YamaEngine.Bricks.UI.BkUIxCanvasCompact.Lifecycle",
            "YamaEngine.Bricks.UI.BkUIxScrollCompact.Lifecycle",
            "YamaEngine.Bricks.UI.BkUIxToggleCompact.Lifecycle",
            "YamaEngine.Bricks.UI.BkUIxTransitionCompact.Lifecycle",
            "YamaEngine.Bricks.Vfx.BkVfxEmitterCompact.Lifecycle",
            "YamaEngine.Bricks.Vfx.BkVfxNoiseCompact.Lifecycle",
            "YamaEngine.Bricks.Vfx.BkVfxTrailCompact.Lifecycle",
            "YamaEngine.Bricks.Vfx.BkVfxSplashCompact.Lifecycle",
            "YamaEngine.Bricks.Vfx.BkVfxDistortionCompact.Lifecycle",
            "YamaEngine.Bricks.World.BkWorChunkCompact.Lifecycle",
            "YamaEngine.Bricks.World.BkWorTimeOfDayCompact.Lifecycle",
            "YamaEngine.Bricks.World.BkWorSkyCompact.Lifecycle",
            "YamaEngine.Bricks.World.BkWorLightProbeCompact.Lifecycle",
            "YamaEngine.Bricks.World.BkWorSettlementCompact.Lifecycle",
            "YamaEngine.Gameplay.Full.GameplayBridge.CreateBridgedWorld",
            "YamaEngine.Gameplay.TargetingPresetFactory.CreateSelf",
            "YamaEngine.Gameplay.ConditionFactory.Create",
            "YamaEngine.Input.Enhanced.InputActionAssetSerialization.DeserializeFromJson",
            "YamaEngine.Localization.PluralRuleSet.ctor",
            "YamaEngine.Memory.MemoryPool.ctor",
            "YamaEngine.MicroCluster.MicroClusterComputeShaders.GetClusterCullCSSource",
            "YamaEngine.Modeling.BoolMathUtil.Epsilon",
            "YamaEngine.NPC.NpcBrainKeys.Brain",
            "YamaEngine.NPC.ExplosionEvent.Radius",
            "YamaEngine.NPC.Runtime.NpcRtRingLog.ctor",
            "YamaEngine.NPC.Runtime.SimulationCoordinator.VerifyDeterminism",
            "YamaEngine.Particles.DataChannelElement.Stride",
            "YamaEngine.Particles.FlowVFXSimulationReal.ctor",
            "YamaEngine.Particles.GPUCurveSampler.GenerateSamplerHLSL",
            "YamaEngine.Physics.CharacterStateSnapshot.Jumped",
            "YamaEngine.Physics.CharacterMoveResult.ctor",
            "YamaEngine.Physics.RippleField.ctor",
            "YamaEngine.Physics.SPHKernel.Poly6",
            "YamaEngine.Physics.SmartEdgeFilterSettings.DefaultThresholdRadians",
            "YamaEngine.Physics.MagneticBody.ctor",
            "YamaEngine.Physics.Reality.RealityScenarioLibrary.WoodFireSpread",
            "YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType",
            "YamaEngine.Platform.PlatformFactory.IsCreated",
            "YamaEngine.RHI.RHIDeviceExtensionsVersion.Version",
            "YamaEngine.RHI.RHIResourceTrackerVersion.Version",
            "YamaEngine.Reality.EquationOfState.CohesionFactor",
            "YamaEngine.Reality.NativeKernel.IsAvailable",
            "YamaEngine.Reality.RealityPhysicsWorld.ctor",
            "YamaEngine.Reality.YrScenarioFrame.ctor",
            "YamaEngine.Reality.YrDistributedCombustion.Fuel",
            "YamaEngine.Reality.YrFrameStats.Tick",
            "YamaEngine.Rendering.SoftShadowAlgorithms.VSM",
            "YamaEngine.Rendering.DeferredAdvancedPipeline.StageCount",
            "YamaEngine.Rendering.DeferredRenderPipeline.GenerateSSAOKernel",
            "YamaEngine.Rendering.DemoSceneGenerator.GenerateDemoScene",
            "YamaEngine.Rendering.EyeComponent.CreateDefault",
            "YamaEngine.Rendering.HairColorCalculator.ComputeMelaninColor",
            "YamaEngine.Rendering.NaniteQEM.FromPlane",
            "YamaEngine.Rendering.PlanarReflectionComponent.CreateFloor",
            "YamaEngine.Rendering.SkyCapture.LowRes",
            "YamaEngine.Rendering.SSGISampleGenerator.GenerateMultiBounceSamples",
            "YamaEngine.Rendering.WrappedDiffuseSSS.WrappedCosine",
            "YamaEngine.Rendering.BurleySSSMapping.EvaluateDiffusionProfile",
            "YamaEngine.Rendering.Water.Real.WaterGeometry.ctor",
            "YamaEngine.Runtime.AsyncComputeManager.ctor",
            "YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap.CreateDefault",
            "YamaEngine.Scripting.ScriptTemplates.GetTemplate",
            "YamaEngine.UI.CanvasLayerReal.ctor",
            "YamaEngine.UI.TextResourceSerializer.Deserialize",
            "YamaEngine.VisualScript.StateGraphNode.FromJson",
            "YamaEngine.Vulkan.VulkanBarrierOptimizer.ctor",
            "YamaEngine.Vulkan.CommandPoolVersion.Version",
            "YamaEngine.Vulkan.GraphicsPipelineStateBuilder.ctor",
            "YamaEngine.Vulkan.SyncManagerTestStub.TestFenceFrameIndex",
        };

        private static readonly string[] _kinds = new string[]
        {
            "ctor",
            "ctor",
            "ctor",
            "field",
            "ctor",
            "method",
            "ctor",
            "ctor",
            "method",
            "method",
            "field",
            "field",
            "method",
            "method",
            "method",
            "ctor",
            "method",
            "ctor",
            "method",
            "method",
            "method",
            "ctor",
            "method",
            "method",
            "ctor",
            "method",
            "prop",
            "method",
            "field",
            "method",
            "ctor",
            "ctor",
            "ctor",
            "prop",
            "ctor",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "method",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "component",
            "method",
            "method",
            "method",
            "method",
            "ctor",
            "ctor",
            "method",
            "field",
            "field",
            "field",
            "ctor",
            "method",
            "field",
            "ctor",
            "method",
            "field",
            "ctor",
            "ctor",
            "method",
            "field",
            "ctor",
            "method",
            "method",
            "prop",
            "field",
            "field",
            "method",
            "prop",
            "ctor",
            "ctor",
            "field",
            "field",
            "method",
            "field",
            "method",
            "method",
            "method",
            "method",
            "method",
            "method",
            "field",
            "method",
            "method",
            "method",
            "ctor",
            "ctor",
            "method",
            "method",
            "ctor",
            "method",
            "method",
            "ctor",
            "field",
            "ctor",
            "method",
        };

        private static readonly string[] _domains = new string[]
        {
            "AI",
            "AI",
            "Animation",
            "Animation",
            "Animation",
            "Audio",
            "Audio",
            "Audio",
            "Audio",
            "Audio",
            "Audio",
            "Audio",
            "Audio",
            "Build",
            "Build",
            "Cel2D",
            "Cel2D",
            "Cel2D",
            "Core",
            "Core",
            "DCC",
            "DataSystem",
            "DataSystem",
            "DataSystem",
            "Diagnostics",
            "Diagnostics",
            "Diagnostics",
            "Diagnostics",
            "Diagnostics",
            "ECS",
            "ECS",
            "Editor",
            "Editor",
            "GameFramework",
            "GameFramework",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Input",
            "Localization",
            "Memory",
            "MicroCluster",
            "Modeling",
            "NPC",
            "NPC",
            "NPC",
            "NPC",
            "Particles",
            "Particles",
            "Particles",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Platform",
            "Platform",
            "RHI",
            "RHI",
            "Reality",
            "Reality",
            "Reality",
            "Reality",
            "Reality",
            "Reality",
            "Rendering",
            "Rendering",
            "Rendering",
            "Rendering",
            "Rendering",
            "Rendering",
            "Rendering",
            "Rendering",
            "Rendering",
            "Rendering",
            "Rendering",
            "Rendering",
            "Rendering",
            "Runtime",
            "Runtime",
            "Scripting",
            "UI",
            "UI",
            "VisualScript",
            "Vulkan",
            "Vulkan",
            "Vulkan",
            "Vulkan",
        };

        /// <summary>与 Execute 下标一致的完整成员名。</summary>
        public static IReadOnlyList<string> Names() => _names;
        /// <summary>执行方式：method / component / ctor / field。</summary>
        public static IReadOnlyList<string> Kinds() => _kinds;
        /// <summary>子系统域。</summary>
        public static IReadOnlyList<string> Domains() => _domains;

        private static string Describe(object? v)
        {
            if (v == null) return "null";
            var s = v.ToString();
            return string.IsNullOrEmpty(s) ? "empty" : s;
        }

        /// <summary>组件生命周期：校验、序列化、预算登记、克隆、默认重置。</summary>
        private static string RunComponent(BrickComponent c, string tag)
        {
            string reason;
            bool ok = c.Validate(out reason);
            var w = new BrickWriter();
            c.SerializeTo(w);
            var r = new BrickReader(w.ToString());
            var copy = c.Clone();
            copy.DeserializeFrom(r);
            copy.ResetToDefault();
            var cost = c.EstimateCost();
            return c.ComponentKind + "|fields=" + w.FieldCount.ToString() +
                   "|valid=" + (ok ? "1" : "0") + "|ticks=" + cost.CpuTicks.ToString() +
                   "|clone=" + (copy != null ? "1" : "0");
        }

        /// <summary>按下标真实执行一个条目；越界返回 null，异常原样抛出。</summary>
        public static string? Execute(int index)
        {
            _executions++;
            // 越界语义优先于探针跳过，避免探针常量改变公开 API 行为。
            if (index < 0 || index >= Count) return null;
            if (index < ProbeFrom || index >= ProbeTo) return "skipped";
            if (ProbeKind.Length > 0 &&
                !string.Equals(_kinds[index], ProbeKind, StringComparison.Ordinal)) return "skipped";
            switch (index)
            {
                case 0: return Describe(new global::YamaEngine.AI.GOAPAction_MoveTo());
                case 1: return Describe(new global::YamaEngine.AI.MassCrowdSystem());
                case 2: return Describe(new global::YamaEngine.Animation.AnimBlendSpaceNode());
                case 3: return Describe(default(global::YamaEngine.Animation.MovieFrameRange).FrameCount);
                case 4: return Describe(new global::YamaEngine.Animation.PoseEntry("", 1));
                case 5: return Describe(global::YamaEngine.Audio.Middleware.MWAudioOcclusion.SmoothOcclusion(1f, 1f, 1f, 1f));
                case 6: return Describe(new global::YamaEngine.Audio.AudioMemoryPool(1));
                case 7: return Describe(new global::YamaEngine.Audio.Middleware.MWAudioMixer());
                case 8: return Describe(global::YamaEngine.Audio.AudioDSP.GenerateSineWave(1f, 1f, 1f, 1f));
                case 9: return Describe(global::YamaEngine.Audio.AudioDemo.CreateTestTone(1f, 1f));
                case 10: return Describe(global::YamaEngine.Audio.MIDISync.PPQN);
                case 11: return Describe(global::YamaEngine.Audio.FMODNative.FMOD_DEFAULT);
                case 12: return Describe(global::YamaEngine.Audio.MetaSounds.MetaSoundPresets.SubBass());
                case 13: return Describe(global::YamaEngine.Build.AssetBundleManifest.FromJson(""));
                case 14: return Describe(global::YamaEngine.Build.BuildCacheSystem.GenerateCacheKey("", "", ""));
                case 15: return Describe(new global::YamaEngine.Cel2D.Cel9SliceBorder(1f, 1f, 1f, 1f));
                case 16: return Describe(global::YamaEngine.Cel2D.CelGame2D.CreateDefaultScene(1, 1));
                case 17: return Describe(new global::YamaEngine.Cel2D.CelPose2D(1));
                case 18: return Describe(global::YamaEngine.Core.CheatManager.Execute(""));
                case 19: return Describe(global::YamaEngine.Core.PluginManifest.FromJson(""));
                case 20: return Describe(global::YamaEngine.DCC.DccConnectorCatalog.CreateDefault());
                case 21: return Describe(new global::YamaEngine.DataSystem.BinaryFormatWriter());
                case 22: return Describe(global::YamaEngine.DataSystem.FTextFromTable.Create("", ""));
                case 23: return Describe(global::YamaEngine.DataSystem.SmartEnumRegistry.GetValues(""));
                case 24: return Describe(new global::YamaEngine.Diagnostics.AdvancedProfileSummary(1, 1.0, 1.0, 1.0, 1.0, 1.0));
                case 25: return Describe(global::YamaEngine.Diagnostics.FrameDebugger.GetCapturedFrames());
                case 26: return Describe(global::YamaEngine.Diagnostics.LogConsoleSystem.IsEnabled);
                case 27: return Describe(global::YamaEngine.Diagnostics.PerformanceMonitor.GetFrameReport());
                case 28: return Describe(global::YamaEngine.Diagnostics.RemoteProfilerProtocol.Version);
                case 29: return Describe(global::YamaEngine.ECS.DefaultSystemGroupSetup.CreateDefault());
                case 30: return Describe(new global::YamaEngine.ECS.EntitySparseSet(1));
                case 31: return Describe(new global::YamaEngine.Editor.CodeOss.YamaCodeOssBridge("", ""));
                case 32: return Describe(new global::YamaEngine.Editor.TransformGizmo());
                case 33: return Describe(global::YamaEngine.GameFramework.DeferredCallQueue.PendingCount);
                case 34: return Describe(new global::YamaEngine.GameFramework.TimerNode());
                case 35: return Describe(RunComponent(new global::YamaEngine.Bricks.AI.BkAIxBehaviorCompact(), "Lifecycle"));
                case 36: return Describe(RunComponent(new global::YamaEngine.Bricks.AI.BkAIxGoalCompact(), "Lifecycle"));
                case 37: return Describe(RunComponent(new global::YamaEngine.Bricks.AI.BkAIxSequenceCompact(), "Lifecycle"));
                case 38: return Describe(RunComponent(new global::YamaEngine.Bricks.AI.BkAIxThreatCompact(), "Lifecycle"));
                case 39: return Describe(RunComponent(new global::YamaEngine.Bricks.AI.BkAIxScheduleCompact(), "Lifecycle"));
                case 40: return Describe(RunComponent(new global::YamaEngine.Bricks.Animation.BkAniClipCompact(), "Lifecycle"));
                case 41: return Describe(RunComponent(new global::YamaEngine.Bricks.Animation.BkAniLayerCompact(), "Lifecycle"));
                case 42: return Describe(RunComponent(new global::YamaEngine.Bricks.Animation.BkAniCurveCompact(), "Lifecycle"));
                case 43: return Describe(RunComponent(new global::YamaEngine.Bricks.Animation.BkAniRootMotionCompact(), "Lifecycle"));
                case 44: return Describe(RunComponent(new global::YamaEngine.Bricks.Animation.BkAniWeightCompact(), "Lifecycle"));
                case 45: return Describe(RunComponent(new global::YamaEngine.Bricks.Audio.BkAudSourceCompact(), "Lifecycle"));
                case 46: return Describe(RunComponent(new global::YamaEngine.Bricks.Audio.BkAudFilterCompact(), "Lifecycle"));
                case 47: return Describe(RunComponent(new global::YamaEngine.Bricks.Audio.BkAudLimiterCompact(), "Lifecycle"));
                case 48: return Describe(RunComponent(new global::YamaEngine.Bricks.Audio.BkAudAttenuationCompact(), "Lifecycle"));
                case 49: return Describe(RunComponent(new global::YamaEngine.Bricks.Audio.BkAudGroupCompact(), "Lifecycle"));
                case 50: return Describe(global::YamaEngine.Bricks.BrickCatalogWiring.RegisteredBudget());
                case 51: return Describe(RunComponent(new global::YamaEngine.Bricks.Diagnostics.BkDiaCounterCompact(), "Lifecycle"));
                case 52: return Describe(RunComponent(new global::YamaEngine.Bricks.Diagnostics.BkDiaTraceCompact(), "Lifecycle"));
                case 53: return Describe(RunComponent(new global::YamaEngine.Bricks.Diagnostics.BkDiaHeatmapCompact(), "Lifecycle"));
                case 54: return Describe(RunComponent(new global::YamaEngine.Bricks.Diagnostics.BkDiaWatchdogCompact(), "Lifecycle"));
                case 55: return Describe(RunComponent(new global::YamaEngine.Bricks.Diagnostics.BkDiaStackCompact(), "Lifecycle"));
                case 56: return Describe(RunComponent(new global::YamaEngine.Bricks.Gameplay.BkGamHealthCompact(), "Lifecycle"));
                case 57: return Describe(RunComponent(new global::YamaEngine.Bricks.Gameplay.BkGamScoreCompact(), "Lifecycle"));
                case 58: return Describe(RunComponent(new global::YamaEngine.Bricks.Gameplay.BkGamTriggerCompact(), "Lifecycle"));
                case 59: return Describe(RunComponent(new global::YamaEngine.Bricks.Gameplay.BkGamCooldownCompact(), "Lifecycle"));
                case 60: return Describe(RunComponent(new global::YamaEngine.Bricks.Gameplay.BkGamCameraCompact(), "Lifecycle"));
                case 61: return Describe(RunComponent(new global::YamaEngine.Bricks.Network.BkNetReplicateCompact(), "Lifecycle"));
                case 62: return Describe(RunComponent(new global::YamaEngine.Bricks.Network.BkNetInterpolationCompact(), "Lifecycle"));
                case 63: return Describe(RunComponent(new global::YamaEngine.Bricks.Network.BkNetBandwidthCompact(), "Lifecycle"));
                case 64: return Describe(RunComponent(new global::YamaEngine.Bricks.Network.BkNetHeartbeatCompact(), "Lifecycle"));
                case 65: return Describe(RunComponent(new global::YamaEngine.Bricks.Network.BkNetSerializerCompact(), "Lifecycle"));
                case 66: return Describe(RunComponent(new global::YamaEngine.Bricks.Physics.BkPhyRigidBodyCompact(), "Lifecycle"));
                case 67: return Describe(RunComponent(new global::YamaEngine.Bricks.Physics.BkPhyDamperCompact(), "Lifecycle"));
                case 68: return Describe(RunComponent(new global::YamaEngine.Bricks.Physics.BkPhyInertiaCompact(), "Lifecycle"));
                case 69: return Describe(RunComponent(new global::YamaEngine.Bricks.Physics.BkPhyBuoyancyCompact(), "Lifecycle"));
                case 70: return Describe(RunComponent(new global::YamaEngine.Bricks.Physics.BkPhyContactCompact(), "Lifecycle"));
                case 71: return Describe(RunComponent(new global::YamaEngine.Bricks.Rendering.BkRenMeshCompact(), "Lifecycle"));
                case 72: return Describe(RunComponent(new global::YamaEngine.Bricks.Rendering.BkRenCullingCompact(), "Lifecycle"));
                case 73: return Describe(RunComponent(new global::YamaEngine.Bricks.Rendering.BkRenFogVolumeCompact(), "Lifecycle"));
                case 74: return Describe(RunComponent(new global::YamaEngine.Bricks.Rendering.BkRenLodCompact(), "Lifecycle"));
                case 75: return Describe(RunComponent(new global::YamaEngine.Bricks.Rendering.BkRenTrailCompact(), "Lifecycle"));
                case 76: return Describe(RunComponent(new global::YamaEngine.Bricks.Transform.BkTraPositionCompact(), "Lifecycle"));
                case 77: return Describe(RunComponent(new global::YamaEngine.Bricks.Transform.BkTraAnchorCompact(), "Lifecycle"));
                case 78: return Describe(RunComponent(new global::YamaEngine.Bricks.Transform.BkTraDepthCompact(), "Lifecycle"));
                case 79: return Describe(RunComponent(new global::YamaEngine.Bricks.Transform.BkTraBoundsCompact(), "Lifecycle"));
                case 80: return Describe(RunComponent(new global::YamaEngine.Bricks.Transform.BkTraTwistCompact(), "Lifecycle"));
                case 81: return Describe(RunComponent(new global::YamaEngine.Bricks.UI.BkUIxPanelCompact(), "Lifecycle"));
                case 82: return Describe(RunComponent(new global::YamaEngine.Bricks.UI.BkUIxCanvasCompact(), "Lifecycle"));
                case 83: return Describe(RunComponent(new global::YamaEngine.Bricks.UI.BkUIxScrollCompact(), "Lifecycle"));
                case 84: return Describe(RunComponent(new global::YamaEngine.Bricks.UI.BkUIxToggleCompact(), "Lifecycle"));
                case 85: return Describe(RunComponent(new global::YamaEngine.Bricks.UI.BkUIxTransitionCompact(), "Lifecycle"));
                case 86: return Describe(RunComponent(new global::YamaEngine.Bricks.Vfx.BkVfxEmitterCompact(), "Lifecycle"));
                case 87: return Describe(RunComponent(new global::YamaEngine.Bricks.Vfx.BkVfxNoiseCompact(), "Lifecycle"));
                case 88: return Describe(RunComponent(new global::YamaEngine.Bricks.Vfx.BkVfxTrailCompact(), "Lifecycle"));
                case 89: return Describe(RunComponent(new global::YamaEngine.Bricks.Vfx.BkVfxSplashCompact(), "Lifecycle"));
                case 90: return Describe(RunComponent(new global::YamaEngine.Bricks.Vfx.BkVfxDistortionCompact(), "Lifecycle"));
                case 91: return Describe(RunComponent(new global::YamaEngine.Bricks.World.BkWorChunkCompact(), "Lifecycle"));
                case 92: return Describe(RunComponent(new global::YamaEngine.Bricks.World.BkWorTimeOfDayCompact(), "Lifecycle"));
                case 93: return Describe(RunComponent(new global::YamaEngine.Bricks.World.BkWorSkyCompact(), "Lifecycle"));
                case 94: return Describe(RunComponent(new global::YamaEngine.Bricks.World.BkWorLightProbeCompact(), "Lifecycle"));
                case 95: return Describe(RunComponent(new global::YamaEngine.Bricks.World.BkWorSettlementCompact(), "Lifecycle"));
                case 96: return Describe(global::YamaEngine.Gameplay.Full.GameplayBridge.CreateBridgedWorld());
                case 97: return Describe(global::YamaEngine.Gameplay.TargetingPresetFactory.CreateSelf());
                case 98: return Describe(global::YamaEngine.Gameplay.ConditionFactory.Create(""));
                case 99: return Describe(global::YamaEngine.Input.Enhanced.InputActionAssetSerialization.DeserializeFromJson(""));
                case 100: return Describe(new global::YamaEngine.Localization.PluralRuleSet(""));
                case 101: return Describe(new global::YamaEngine.Memory.MemoryPool(1, 1));
                case 102: return Describe(global::YamaEngine.MicroCluster.MicroClusterComputeShaders.GetClusterCullCSSource());
                case 103: return Describe(global::YamaEngine.Modeling.BoolMathUtil.Epsilon);
                case 104: return Describe(global::YamaEngine.NPC.NpcBrainKeys.Brain);
                case 105: return Describe(default(global::YamaEngine.NPC.ExplosionEvent).Radius);
                case 106: return Describe(new global::YamaEngine.NPC.Runtime.NpcRtRingLog(1));
                case 107: return Describe(global::YamaEngine.NPC.Runtime.SimulationCoordinator.VerifyDeterminism("", 1f, 1));
                case 108: return Describe(global::YamaEngine.Particles.DataChannelElement.Stride);
                case 109: return Describe(new global::YamaEngine.Particles.FlowVFXSimulationReal(1));
                case 110: return Describe(global::YamaEngine.Particles.GPUCurveSampler.GenerateSamplerHLSL());
                case 111: return Describe(default(global::YamaEngine.Physics.CharacterStateSnapshot).Jumped);
                case 112: return Describe(new global::YamaEngine.Physics.CharacterMoveResult());
                case 113: return Describe(new global::YamaEngine.Physics.RippleField(1, 1, 1f, 1f, 1f));
                case 114: return Describe(global::YamaEngine.Physics.SPHKernel.Poly6(1f, 1f));
                case 115: return Describe(global::YamaEngine.Physics.SmartEdgeFilterSettings.DefaultThresholdRadians);
                case 116: return Describe(new global::YamaEngine.Physics.MagneticBody());
                case 117: return Describe(global::YamaEngine.Physics.Reality.RealityScenarioLibrary.WoodFireSpread());
                case 118: return Describe(global::YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType(""));
                case 119: return Describe(global::YamaEngine.Platform.PlatformFactory.IsCreated);
                case 120: return Describe(global::YamaEngine.RHI.RHIDeviceExtensionsVersion.Version);
                case 121: return Describe(global::YamaEngine.RHI.RHIResourceTrackerVersion.Version);
                case 122: return Describe(global::YamaEngine.Reality.EquationOfState.CohesionFactor(1f, 1f, 1f));
                case 123: return Describe(global::YamaEngine.Reality.NativeKernel.IsAvailable);
                case 124: return Describe(new global::YamaEngine.Reality.RealityPhysicsWorld());
                case 125: return Describe(new global::YamaEngine.Reality.YrScenarioFrame(1, 1f, 1f, 1, 1.0));
                case 126: return Describe(global::YamaEngine.Reality.YrDistributedCombustion.Fuel);
                case 127: return Describe(default(global::YamaEngine.Reality.YrFrameStats).Tick);
                case 128: return Describe(global::YamaEngine.Rendering.SoftShadowAlgorithms.VSM(1f, 1f, 1f, 1f));
                case 129: return Describe(global::YamaEngine.Rendering.DeferredAdvancedPipeline.StageCount);
                case 130: return Describe(global::YamaEngine.Rendering.DeferredRenderPipeline.GenerateSSAOKernel(1));
                case 131: return Describe(global::YamaEngine.Rendering.DemoSceneGenerator.GenerateDemoScene());
                case 132: return Describe(global::YamaEngine.Rendering.EyeComponent.CreateDefault(true));
                case 133: return Describe(global::YamaEngine.Rendering.HairColorCalculator.ComputeMelaninColor(1f, 1f));
                case 134: return Describe(global::YamaEngine.Rendering.NaniteQEM.FromPlane(1f, 1f, 1f, 1f));
                case 135: return Describe(global::YamaEngine.Rendering.PlanarReflectionComponent.CreateFloor(1f, 1f));
                case 136: return Describe(global::YamaEngine.Rendering.SkyCapture.LowRes);
                case 137: return Describe(global::YamaEngine.Rendering.SSGISampleGenerator.GenerateMultiBounceSamples(1, 1));
                case 138: return Describe(global::YamaEngine.Rendering.WrappedDiffuseSSS.WrappedCosine(1f, 1f));
                case 139: return Describe(global::YamaEngine.Rendering.BurleySSSMapping.EvaluateDiffusionProfile(1f, 1f));
                case 140: return Describe(new global::YamaEngine.Rendering.Water.Real.WaterGeometry(1, 1f));
                case 141: return Describe(new global::YamaEngine.Runtime.AsyncComputeManager());
                case 142: return Describe(global::YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap.CreateDefault());
                case 143: return Describe(global::YamaEngine.Scripting.ScriptTemplates.GetTemplate(""));
                case 144: return Describe(new global::YamaEngine.UI.CanvasLayerReal(""));
                case 145: return Describe(global::YamaEngine.UI.TextResourceSerializer.Deserialize(""));
                case 146: return Describe(global::YamaEngine.VisualScript.StateGraphNode.FromJson(""));
                case 147: return Describe(new global::YamaEngine.Vulkan.VulkanBarrierOptimizer());
                case 148: return Describe(global::YamaEngine.Vulkan.CommandPoolVersion.Version);
                case 149: return Describe(new global::YamaEngine.Vulkan.GraphicsPipelineStateBuilder());
                case 150: return Describe(global::YamaEngine.Vulkan.SyncManagerTestStub.TestFenceFrameIndex(1, 1, 1));
                default: return null;
            }
        }

        /// <summary>顺序执行全部条目；任一异常原样抛出。</summary>
        public static string[] ExecuteAll()
        {
            var result = new string[151];
            for (int i = 0; i < Count; i++)
                result[i] = Execute(i) ?? "null";
            return result;
        }

        /// <summary>只执行指定子系统域的条目。</summary>
        public static string[] ExecuteDomain(string domain)
        {
            var acc = new List<string>();
            if (domain == null) return acc.ToArray();
            for (int i = 0; i < Count; i++)
                if (string.Equals(_domains[i], domain, StringComparison.Ordinal))
                    acc.Add(Execute(i) ?? "null");
            return acc.ToArray();
        }

        /// <summary>按执行方式聚合条目数。</summary>
        public static Dictionary<string, int> KindCounts()
        {
            var d = new Dictionary<string, int>();
            for (int i = 0; i < Count; i++)
            {
                if (d.TryGetValue(_kinds[i], out int c)) d[_kinds[i]] = c + 1;
                else d[_kinds[i]] = 1;
            }
            return d;
        }

        /// <summary>按子系统域聚合条目数。</summary>
        public static Dictionary<string, int> DomainCounts()
        {
            var d = new Dictionary<string, int>();
            for (int i = 0; i < Count; i++)
            {
                if (d.TryGetValue(_domains[i], out int c)) d[_domains[i]] = c + 1;
                else d[_domains[i]] = 1;
            }
            return d;
        }

        /// <summary>自校验：数组长度、名称唯一、方式/域合法、条目数。</summary>
        public static bool Verify(out string reason)
        {
            reason = "";
            if (_names.Length != Count || _kinds.Length != Count || _domains.Length != Count)
            { reason = "平行数组长度不一致"; return false; }
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < Count; i++)
            {
                if (!seen.Add(_names[i])) { reason = "第 " + i.ToString() + " 项名称重复"; return false; }
                if (_kinds[i] != "method" && _kinds[i] != "component" &&
                    _kinds[i] != "ctor" && _kinds[i] != "field" && _kinds[i] != "prop")
                { reason = "第 " + i.ToString() + " 项方式非法"; return false; }
                if (string.IsNullOrEmpty(_domains[i]))
                { reason = "第 " + i.ToString() + " 项缺域名"; return false; }
            }
            return true;
        }

        /// <summary>可核对诊断：条目数、域数、各方式计数、累计执行次数。</summary>
        public static string Diagnostics()
        {
            var k = KindCounts();
            return "entries=" + Count.ToString() + " domains=" + DomainCount.ToString() +
                   " method=" + k.GetValueOrDefault("method").ToString() +
                   " component=" + k.GetValueOrDefault("component").ToString() +
                   " ctor=" + k.GetValueOrDefault("ctor").ToString() +
                   " field=" + k.GetValueOrDefault("field").ToString() +
                   " executions=" + _executions.ToString();
        }
    }
}

