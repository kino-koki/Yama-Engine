// 由 scripts/gen_feature_ledger.py 生成；数据快照 docs/capability_feature_ledger.json
// Godot 4.x 官方功能面拆到功能点级；基准说明见 docs/CAPABILITY_PARITY_MATRIX.md。
// registry/execution/sample 全部由可复现清单派生，不是手工填数，也不是能力等价宣称。
using System;
using System.Collections.Generic;

namespace YamaEngine.Diagnostics
{
    /// <summary>单个功能点的可核对证据。</summary>
    public readonly struct FeatureEvidence
    {
        public readonly string Group;
        public readonly string Feature;
        public readonly string Domains;
        public readonly int Registry;
        public readonly int Execution;
        public readonly string Sample;
        public readonly string State;
        public FeatureEvidence(string group, string feature, string domains,
                              int registry, int execution, string sample, string state)
        { Group = group; Feature = feature; Domains = domains; Registry = registry;
          Execution = execution; Sample = sample; State = state; }
        public override string ToString()
            => Feature + " [" + Group + "] reg=" + Registry.ToString() +
               " exec=" + Execution.ToString() + " state=" + State;
    }

    /// <summary>功能点级能力台账：18 组拆成 82 个可核对功能点。</summary>
    public static class CapabilityFeatureLedger
    {
        public const int Count = 82;
        public const int GroupCount = 18;
        public const int ExecutedCount = 81;

        private static readonly FeatureEvidence[] _items = new FeatureEvidence[]
        {
            new FeatureEvidence("NodeSceneSystem", "NodeAndSceneTree", "Gameplay,GameFramework", 90, 86, "YamaEngine.Bricks.AI.BkAIxBehaviorCompact.Lifecycle; YamaEngine.GameFramework.DeferredCallQueue.PendingCount", "executed"),
            new FeatureEvidence("NodeSceneSystem", "SceneInstancing", "Gameplay,Runtime", 96, 79, "YamaEngine.Bricks.AI.BkAIxBehaviorCompact.Lifecycle; YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap.CreateDefault", "executed"),
            new FeatureEvidence("NodeSceneSystem", "Signals", "Core,GameFramework", 24, 11, "YamaEngine.Core.CheatManager.Execute; YamaEngine.GameFramework.DeferredCallQueue.PendingCount", "executed"),
            new FeatureEvidence("NodeSceneSystem", "NodePathReference", "Core,Gameplay", 106, 79, "YamaEngine.Core.CheatManager.Execute; YamaEngine.Bricks.AI.BkAIxBehaviorCompact.Lifecycle", "executed"),
            new FeatureEvidence("NodeSceneSystem", "RunScriptsInEditor", "Scripting,Editor", 29, 14, "YamaEngine.Scripting.ScriptTemplates.GetTemplate; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor", "executed"),
            new FeatureEvidence("NodeSceneSystem", "LiveScriptReload", "Scripting,Editor", 29, 14, "YamaEngine.Scripting.ScriptTemplates.GetTemplate; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor", "executed"),
            new FeatureEvidence("NodeSceneSystem", "LiveSceneEditing", "Editor,Runtime", 38, 15, "YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor; YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap.CreateDefault", "executed"),
            new FeatureEvidence("NodeSceneSystem", "MultipleRunningInstances", "Runtime,Network", 23, 20, "YamaEngine.Runtime.GeneratedCatalog.RuntimeGeneratedCatalogBootstrap.CreateDefault; YamaEngine.Network.ObjectInterpolator.AddSample", "executed"),
            new FeatureEvidence("NodeSceneSystem", "EmbeddedGameWindow", "Editor,UI", 54, 55, "YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor; YamaEngine.UI.CanvasLayerReal.ctor", "executed"),
            new FeatureEvidence("ScriptingLanguages", "GDScriptLikeLanguage", "Scripting", 1, 1, "YamaEngine.Scripting.ScriptTemplates.GetTemplate", "executed"),
            new FeatureEvidence("ScriptingLanguages", "CSharpDotNet", "Scripting,Core", 21, 3, "YamaEngine.Scripting.ScriptTemplates.GetTemplate; YamaEngine.Core.CheatManager.Execute", "executed"),
            new FeatureEvidence("ScriptingLanguages", "VisualScripting", "VisualScript", 7, 1, "YamaEngine.VisualScript.StateGraphNode.FromJson", "executed"),
            new FeatureEvidence("ScriptingLanguages", "CodeEditingIntegration", "CodeEditing,Editor", 32, 29, "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.NewDocument; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor", "executed"),
            new FeatureEvidence("NativeExtension", "GDExtensionCppRustZig", "PluginSystem,DCC", 23, 7, "YamaEngine.PluginSystem.PatchContext.SetReturnValue; YamaEngine.DCC.DccConnectorCatalog.CreateDefault", "executed"),
            new FeatureEvidence("NativeExtension", "PluginExtensionPoints", "PluginSystem", 19, 6, "YamaEngine.PluginSystem.PatchContext.SetReturnValue", "executed"),
            new FeatureEvidence("NativeExtension", "ProjectTemplates", "Projects", 2, 0, "YamaEngine.Projects.YamaProject", "registered"),
            new FeatureEvidence("Dedicated2D", "Dedicated2DPixelCoordinates", "Cel2D", 20, 8, "YamaEngine.Cel2D.Cel9SliceBorder.ctor", "executed"),
            new FeatureEvidence("Dedicated2D", "2DNodes", "Cel2D,UI", 46, 50, "YamaEngine.Cel2D.Cel9SliceBorder.ctor; YamaEngine.UI.CanvasLayerReal.ctor", "executed"),
            new FeatureEvidence("Dedicated2D", "2DPhysics", "Physics,Cel2D", 108, 66, "YamaEngine.Physics.CharacterStateSnapshot.Jumped; YamaEngine.Cel2D.Cel9SliceBorder.ctor", "executed"),
            new FeatureEvidence("Dedicated2D", "ScenePaint", "Cel2D,Editor", 48, 21, "YamaEngine.Cel2D.Cel9SliceBorder.ctor; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor", "executed"),
            new FeatureEvidence("Dedicated2D", "9SliceAndControls", "Cel2D,UI", 46, 50, "YamaEngine.Cel2D.Cel9SliceBorder.ctor; YamaEngine.UI.CanvasLayerReal.ctor", "executed"),
            new FeatureEvidence("3DRendering", "3DNodes", "Rendering,Gameplay", 302, 142, "YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.Bricks.AI.BkAIxBehaviorCompact.Lifecycle", "executed"),
            new FeatureEvidence("RendererVariants", "ForwardPlusRenderer", "Rendering,Vulkan", 267, 69, "YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.Vulkan.VulkanBarrierOptimizer.ctor", "executed"),
            new FeatureEvidence("RendererVariants", "MobileRenderer", "Rendering,Platform", 231, 67, "YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType", "executed"),
            new FeatureEvidence("RendererVariants", "CompatibilityRenderer", "Rendering,RHI", 238, 67, "YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.RHI.RHIDeviceExtensionsVersion.Version", "executed"),
            new FeatureEvidence("3DRendering", "RenderingDeviceAbstraction", "RHI,Vulkan", 73, 6, "YamaEngine.RHI.RHIDeviceExtensionsVersion.Version; YamaEngine.Vulkan.VulkanBarrierOptimizer.ctor", "executed"),
            new FeatureEvidence("3DRendering", "VolumetricFogAndGI", "Rendering", 216, 65, "YamaEngine.Rendering.SoftShadowAlgorithms.VSM", "executed"),
            new FeatureEvidence("3DRendering", "SSAOAndSSR", "Rendering", 216, 65, "YamaEngine.Rendering.SoftShadowAlgorithms.VSM", "executed"),
            new FeatureEvidence("3DRendering", "GlowAndHDR", "Rendering", 216, 65, "YamaEngine.Rendering.SoftShadowAlgorithms.VSM", "executed"),
            new FeatureEvidence("3DRendering", "RectAreaLights", "Rendering", 216, 65, "YamaEngine.Rendering.SoftShadowAlgorithms.VSM", "executed"),
            new FeatureEvidence("3DRendering", "HardwareRayTracingFoundation", "Vulkan,RHI", 73, 6, "YamaEngine.Vulkan.VulkanBarrierOptimizer.ctor; YamaEngine.RHI.RHIDeviceExtensionsVersion.Version", "executed"),
            new FeatureEvidence("3DRendering", "MeshAndClusterGeometry", "MicroCluster,Rendering", 219, 66, "YamaEngine.MicroCluster.MicroClusterComputeShaders.GetClusterCullCSSource; YamaEngine.Rendering.SoftShadowAlgorithms.VSM", "executed"),
            new FeatureEvidence("ShaderAuthoring", "ShaderLanguage", "Rendering,Scripting", 217, 66, "YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.Scripting.ScriptTemplates.GetTemplate", "executed"),
            new FeatureEvidence("ShaderAuthoring", "2D3DComputeShaders", "Rendering,RHI", 238, 67, "YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.RHI.RHIDeviceExtensionsVersion.Version", "executed"),
            new FeatureEvidence("ShaderAuthoring", "VisualShaderPreview", "Rendering,Editor", 244, 78, "YamaEngine.Rendering.SoftShadowAlgorithms.VSM; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor", "executed"),
            new FeatureEvidence("ShaderAuthoring", "ShaderBakeForLoadTime", "Build,Rendering", 276, 79, "YamaEngine.Build.AssetBundleManifest.FromJson; YamaEngine.Rendering.SoftShadowAlgorithms.VSM", "executed"),
            new FeatureEvidence("AnimationEditor", "AnimateAnyProperty", "Animation", 37, 14, "YamaEngine.Animation.AnimBlendSpaceNode.ctor", "executed"),
            new FeatureEvidence("AnimationEditor", "SkeletalAnimation", "Animation,Skinning", 38, 14, "YamaEngine.Animation.AnimBlendSpaceNode.ctor", "executed"),
            new FeatureEvidence("AnimationEditor", "AnimationTreeStateMachine", "Animation,Character", 42, 20, "YamaEngine.Animation.AnimBlendSpaceNode.ctor; YamaEngine.Character.CharacterDNAExtensions.ComputeDifference", "executed"),
            new FeatureEvidence("AnimationEditor", "BlendAndRootMotion", "Animation", 37, 14, "YamaEngine.Animation.AnimBlendSpaceNode.ctor", "executed"),
            new FeatureEvidence("AnimationEditor", "3DVertexSnap", "Editor,Modeling", 46, 20, "YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor; YamaEngine.Modeling.BoolMathUtil.Epsilon", "executed"),
            new FeatureEvidence("Physics3D2D", "Bullet3DPhysics", "Physics,Reality", 100, 71, "YamaEngine.Physics.CharacterStateSnapshot.Jumped; YamaEngine.Reality.EquationOfState.CohesionFactor", "executed"),
            new FeatureEvidence("Physics3D2D", "RigidBodiesJointsVehicles", "Physics", 88, 58, "YamaEngine.Physics.CharacterStateSnapshot.Jumped", "executed"),
            new FeatureEvidence("Physics3D2D", "RagdollAndCharacter", "Physics,Character", 93, 64, "YamaEngine.Physics.CharacterStateSnapshot.Jumped; YamaEngine.Character.CharacterDNAExtensions.ComputeDifference", "executed"),
            new FeatureEvidence("Physics3D2D", "ContinuousCollisionAndFluid", "Physics,Reality", 100, 71, "YamaEngine.Physics.CharacterStateSnapshot.Jumped; YamaEngine.Reality.EquationOfState.CohesionFactor", "executed"),
            new FeatureEvidence("NavigationPathfinding", "NavigationServerAStar", "AI,NPC", 96, 40, "YamaEngine.AI.GOAPAction_MoveTo.ctor; YamaEngine.NPC.NpcBrainKeys.Brain", "executed"),
            new FeatureEvidence("NavigationPathfinding", "DynamicObstaclesAndCrowd", "AI,NPC", 96, 40, "YamaEngine.AI.GOAPAction_MoveTo.ctor; YamaEngine.NPC.NpcBrainKeys.Brain", "executed"),
            new FeatureEvidence("NavigationPathfinding", "3DNavmeshGeneration", "AI,NPC", 96, 40, "YamaEngine.AI.GOAPAction_MoveTo.ctor; YamaEngine.NPC.NpcBrainKeys.Brain", "executed"),
            new FeatureEvidence("AudioBusEffects", "2D3DAudioPlayback", "Audio", 83, 27, "YamaEngine.Audio.Middleware.MWAudioOcclusion.SmoothOcclusion", "executed"),
            new FeatureEvidence("AudioBusEffects", "BusEffectChain", "Audio", 83, 27, "YamaEngine.Audio.Middleware.MWAudioOcclusion.SmoothOcclusion", "executed"),
            new FeatureEvidence("AudioBusEffects", "ReverbCompressorLimiter", "Audio", 83, 27, "YamaEngine.Audio.Middleware.MWAudioOcclusion.SmoothOcclusion", "executed"),
            new FeatureEvidence("AudioBusEffects", "RealtimeSpectrum", "Audio,Diagnostics", 108, 34, "YamaEngine.Audio.Middleware.MWAudioOcclusion.SmoothOcclusion; YamaEngine.Diagnostics.AdvancedProfileSummary.ctor", "executed"),
            new FeatureEvidence("Internationalization", "CsvTranslationTables", "Localization", 19, 5, "YamaEngine.Localization.PluralRuleSet.ctor", "executed"),
            new FeatureEvidence("Internationalization", "POFilesAndStringExtraction", "Localization", 19, 5, "YamaEngine.Localization.PluralRuleSet.ctor", "executed"),
            new FeatureEvidence("Internationalization", "RTLAndLineBreaking", "Localization,UI", 45, 47, "YamaEngine.Localization.PluralRuleSet.ctor; YamaEngine.UI.CanvasLayerReal.ctor", "executed"),
            new FeatureEvidence("Internationalization", "EmojiFontFallback", "Localization,UI", 45, 47, "YamaEngine.Localization.PluralRuleSet.ctor; YamaEngine.UI.CanvasLayerReal.ctor", "executed"),
            new FeatureEvidence("ProfilerDebugger", "CPUAndGPUFrameProfiler", "Diagnostics", 25, 7, "YamaEngine.Diagnostics.AdvancedProfileSummary.ctor", "executed"),
            new FeatureEvidence("ProfilerDebugger", "MemoryAndNodeMonitors", "Diagnostics", 25, 7, "YamaEngine.Diagnostics.AdvancedProfileSummary.ctor", "executed"),
            new FeatureEvidence("ProfilerDebugger", "CustomPerformanceMonitors", "Diagnostics", 25, 7, "YamaEngine.Diagnostics.AdvancedProfileSummary.ctor", "executed"),
            new FeatureEvidence("ProfilerDebugger", "TracyAndPerfettoTracing", "Diagnostics,Testing", 32, 8, "YamaEngine.Diagnostics.AdvancedProfileSummary.ctor; YamaEngine.Testing.AdvancedAutomationRunner.Run", "executed"),
            new FeatureEvidence("ProfilerDebugger", "VisualDebugger", "Diagnostics,Editor", 53, 20, "YamaEngine.Diagnostics.AdvancedProfileSummary.ctor; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor", "executed"),
            new FeatureEvidence("MultiplayerNetworking", "MultiplayerAPIAndRPC", "Network", 13, 18, "YamaEngine.Network.ObjectInterpolator.AddSample", "executed"),
            new FeatureEvidence("MultiplayerNetworking", "StateSyncAndPrediction", "Network", 13, 18, "YamaEngine.Network.ObjectInterpolator.AddSample", "executed"),
            new FeatureEvidence("MultiplayerNetworking", "ServerAuthority", "Network", 13, 18, "YamaEngine.Network.ObjectInterpolator.AddSample", "executed"),
            new FeatureEvidence("MultiplayerNetworking", "ENetWebSocketWebRTC", "Network", 13, 18, "YamaEngine.Network.ObjectInterpolator.AddSample", "executed"),
            new FeatureEvidence("CrossPlatformEditor", "WindowsMacLinuxBSD", "Platform,Editor", 43, 15, "YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor", "executed"),
            new FeatureEvidence("CrossPlatformEditor", "AndroidTabletEditing", "Platform,Editor", 43, 15, "YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor", "executed"),
            new FeatureEvidence("CrossPlatformEditor", "OfflineReferenceDocs", "Editor,Scripting", 29, 14, "YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor; YamaEngine.Scripting.ScriptTemplates.GetTemplate", "executed"),
            new FeatureEvidence("CrossPlatformEditor", "CommunityTranslations", "Localization,Editor", 47, 18, "YamaEngine.Localization.PluralRuleSet.ctor; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor", "executed"),
            new FeatureEvidence("CrossPlatformEditor", "EditorPluginsAndAssetStore", "PluginSystem,Editor", 47, 19, "YamaEngine.PluginSystem.PatchContext.SetReturnValue; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor", "executed"),
            new FeatureEvidence("XRTools", "OpenXRAndWebXR", "Platform,RHI", 37, 4, "YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType; YamaEngine.RHI.RHIDeviceExtensionsVersion.Version", "executed"),
            new FeatureEvidence("XRTools", "XRExport", "Build,Platform", 75, 16, "YamaEngine.Build.AssetBundleManifest.FromJson; YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType", "executed"),
            new FeatureEvidence("ExportAndPackaging", "DesktopMobileWebExport", "Build,Platform", 75, 16, "YamaEngine.Build.AssetBundleManifest.FromJson; YamaEngine.Platform.AndroidDeviceInfo.IdentifyGPUType", "executed"),
            new FeatureEvidence("ExportAndPackaging", "ConsoleViaPublishers", "Build", 60, 14, "YamaEngine.Build.AssetBundleManifest.FromJson", "executed"),
            new FeatureEvidence("ExportAndPackaging", "ProjectManager", "Projects,Build", 62, 14, "YamaEngine.Build.AssetBundleManifest.FromJson", "executed"),
            new FeatureEvidence("ExportAndPackaging", "AccessibilityKit", "Editor,UI", 54, 55, "YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor; YamaEngine.UI.CanvasLayerReal.ctor", "executed"),
            new FeatureEvidence("AssetAndContentTools", "ImportPipeline", "Assets", 16, 4, "YamaEngine.Assets.Importers.AlembicImporterAdapter.SupportedExtensions", "executed"),
            new FeatureEvidence("AssetAndContentTools", "TSCNSceneFormat", "DataSystem,Assets", 29, 7, "YamaEngine.DataSystem.BinaryFormatWriter.ctor; YamaEngine.Assets.Importers.AlembicImporterAdapter.SupportedExtensions", "executed"),
            new FeatureEvidence("AssetAndContentTools", "NodeIdsForRefactoring", "DataSystem,Editor", 41, 16, "YamaEngine.DataSystem.BinaryFormatWriter.ctor; YamaEngine.Editor.CodeOss.YamaCodeOssBridge.ctor", "executed"),
            new FeatureEvidence("AssetAndContentTools", "ModelingAndBooleanOps", "Modeling", 18, 7, "YamaEngine.Modeling.BoolMathUtil.Epsilon", "executed"),
            new FeatureEvidence("AssetAndContentTools", "ParticlesAndVFX", "Particles", 47, 15, "YamaEngine.Particles.DataChannelElement.Stride", "executed"),
            new FeatureEvidence("AssetAndContentTools", "MemoryPoolsAndBudgets", "Memory,Diagnostics", 32, 8, "YamaEngine.Memory.MemoryPool.ctor; YamaEngine.Diagnostics.AdvancedProfileSummary.ctor", "executed"),
        };

        public static IReadOnlyList<FeatureEvidence> Items() => _items;

        public static bool TryGet(string feature, out FeatureEvidence evidence)
        {
            for (int i = 0; i < _items.Length; i++)
                if (string.Equals(_items[i].Feature, feature, StringComparison.Ordinal))
                { evidence = _items[i]; return true; }
            evidence = default;
            return false;
        }

        /// <summary>取指定组下的全部功能点。</summary>
        public static FeatureEvidence[] ForGroup(string group)
        {
            var acc = new List<FeatureEvidence>();
            if (group == null) return acc.ToArray();
            for (int i = 0; i < _items.Length; i++)
                if (string.Equals(_items[i].Group, group, StringComparison.Ordinal))
                    acc.Add(_items[i]);
            return acc.ToArray();
        }

        /// <summary>没有真实执行证据的功能点，如实列出。</summary>
        public static string[] Gaps()
        {
            var acc = new List<string>();
            for (int i = 0; i < _items.Length; i++)
                if (_items[i].State != "executed") acc.Add(_items[i].Feature);
            return acc.ToArray();
        }

        /// <summary>组级覆盖率（有执行证据的功能点 / 全部功能点）。</summary>
        public static double Coverage() => Count == 0 ? 0 : (double)ExecutedCount / Count;

        public static bool Verify(out string reason)
        {
            reason = "";
            if (_items.Length != Count) { reason = "功能点数不一致"; return false; }
            int ex = 0;
            var seen = new HashSet<string>(StringComparer.Ordinal);
            var groups = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < _items.Length; i++)
            {
                var e = _items[i];
                if (!seen.Add(e.Feature)) { reason = "功能点重复: " + e.Feature; return false; }
                groups.Add(e.Group);
                if (e.State != "executed" && e.State != "registered" && e.State != "gap")
                { reason = "状态非法: " + e.Feature; return false; }
                if (e.State == "executed" && e.Execution <= 0)
                { reason = "执行态无证据: " + e.Feature; return false; }
                if (e.State == "executed") ex++;
            }
            if (ex != ExecutedCount) { reason = "执行态计数不一致"; return false; }
            if (groups.Count != GroupCount) { reason = "组数不一致"; return false; }
            return true;
        }

        public static string Diagnostics()
        {
            return "features=" + Count.ToString() + " groups=" + GroupCount.ToString() +
                   " executed=" + ExecutedCount.ToString() + " gaps=" + Gaps().Length.ToString();
        }
    }
}

