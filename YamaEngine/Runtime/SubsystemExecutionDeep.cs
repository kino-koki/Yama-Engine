// 由 scripts/gen_runtime_deep.py 生成；清单 docs/subsystem_execution_deep_manifest.json
// 深度执行层：静态方法 / 实例方法 / 实例属性，均为真实执行而非 typeof 登记。
// 异常原样抛出，由 dotnet test 暴露；不吞异常、不降阈值、不伪造结果。
using System;
using System.Collections.Generic;

namespace YamaEngine.Runtime
{
    /// <summary>深度执行层：把执行计划 1 未覆盖的登记面文件接入真实方法执行。</summary>
    public static class SubsystemExecutionDeep
    {
        public const int Count = 369;
        public const int ProbeFrom = 0;
        public const int ProbeTo = Count;
        public const string ProbeKind = "";

        private static int _executions;
        public static int Executions => _executions;

        private static readonly string[] _names = new string[]
        {
            "YamaEngine.AI.EnhancedPerceptionComponent.RotateY#0",
            "YamaEngine.AI.EnhancedPerceptionTarget.SyncFromActor#1",
            "YamaEngine.AI.AABBOcclusionChecker.AddBox#2",
            "YamaEngine.AI.AABBOcclusionChecker.IsOccluded#3",
            "YamaEngine.AI.PerceptionFilter.HearingStrength#4",
            "YamaEngine.AI.EnhancedSmellSense.DropScent#5",
            "YamaEngine.AI.ShortTermMemory.Record#6",
            "YamaEngine.AI.ShortTermMemory.Update#7",
            "YamaEngine.AI.ShortTermMemory.LastKnownPosition#8",
            "YamaEngine.AI.LongTermMemory.Encounter#9",
            "YamaEngine.AI.LongTermMemory.Confidence#10",
            "YamaEngine.AI.PerceptionMemorySystem.Update#11",
            "YamaEngine.AI.LLMConfigFactory.Qwen#0",
            "YamaEngine.AI.LLMConfigFactory.Ernie#1",
            "YamaEngine.AI.LLMConfigFactory.FromEnvironment#2",
            "YamaEngine.AI.FunnelSmoother.AddPortal#0",
            "YamaEngine.AI.FunnelSmoother.Clear#1",
            "YamaEngine.AI.FunnelSmoother.Smooth#2",
            "YamaEngine.AI.PathCorridor.Reset#3",
            "YamaEngine.AI.PathCorridor.Move#4",
            "YamaEngine.AI.PathCorridor.GetRemainingPath#5",
            "YamaEngine.AI.PathCorridor.Position#6",
            "YamaEngine.AI.PathCorridor.HasPath#7",
            "YamaEngine.Animation.AnimationRetargeter.Initialize#0",
            "YamaEngine.Animation.AnimationRetargeter.RetargetIKTarget#1",
            "YamaEngine.Animation.AnimationRetargeter.RetargetPosition#2",
            "YamaEngine.Animation.AnimationRetargeter.GetBoneMapping#3",
            "YamaEngine.Animation.AnimationRetargeter.GetBoneMapping#4",
            "YamaEngine.Animation.AnimationRetargeter.GetUnmappedSourceBones#5",
            "YamaEngine.Animation.AnimationRetargeter.GetUnmappedTargetBones#6",
            "YamaEngine.Animation.BoneMappingReal.SourceBoneIndex#7",
            "YamaEngine.Animation.BoneMappingReal.TargetBoneIndex#8",
            "YamaEngine.Animation.BlendSpaces.BlendSpace3D.Rebuild#0",
            "YamaEngine.Animation.BlendSpaces.BlendSpace3D.GetTetrahedra#1",
            "YamaEngine.Animation.BlendSpaces.BlendSpace3D.Tetrahedralize#2",
            "YamaEngine.Animation.BlendSpaces.BlendSpace3D.GetSampleWeights#3",
            "YamaEngine.Animation.BlendSpaces.BlendSpace3D.Sample#4",
            "YamaEngine.Animation.BlendSpaces.BlendSpace3D.Sample#5",
            "YamaEngine.Animation.BlendSpaces.BlendSpaceSample3D.Clip#6",
            "YamaEngine.Animation.BlendSpaces.BlendSpaceSample3D.Position#7",
            "YamaEngine.Assets.Importers.AlembicImporterAdapter.Import#0",
            "YamaEngine.Assets.Importers.AlembicImporterAdapter.SupportedExtensions#1",
            "YamaEngine.Assets.Importers.AnimationImporterAdapter.Import#0",
            "YamaEngine.Assets.Importers.AnimationImporterAdapter.SupportedExtensions#1",
            "YamaEngine.Assets.Importers.PLYImporterAdapter.Import#0",
            "YamaEngine.Assets.Importers.PLYImporterAdapter.SupportedExtensions#1",
            "YamaEngine.Assets.Importers.STLImporterAdapter.Import#0",
            "YamaEngine.Assets.Importers.STLImporterAdapter.SupportedExtensions#1",
            "YamaEngine.Audio.Audio3DSpatializer.SetListener#0",
            "YamaEngine.Audio.Audio3DSpatializer.CalculateDoppler#1",
            "YamaEngine.Audio.StreamingAudioManager.RegisterStreamingClip#2",
            "YamaEngine.Audio.StreamingAudioManager.StreamChunk#3",
            "YamaEngine.Audio.VoiceChatManager.GetNextFrame#4",
            "YamaEngine.Audio.AudioSourceInstance.IsFinished#5",
            "YamaEngine.Audio.StreamingAudioManager.ActiveStreams#6",
            "YamaEngine.Audio.Middleware.MWDistanceCurve.AddPoint#0",
            "YamaEngine.Audio.Middleware.MWDistanceCurve.Evaluate#1",
            "YamaEngine.Audio.Middleware.MWConeSettings.CalculateConeFactor#2",
            "YamaEngine.Audio.Middleware.MWAudio3DProperties.CalculateVolume#3",
            "YamaEngine.Audio.Middleware.MWAudioSound.Release#4",
            "YamaEngine.Audio.Middleware.MWAudioSound.EstimateMemoryUsage#5",
            "YamaEngine.Audio.Middleware.MWPreloadPool.HasMemoryFor#6",
            "YamaEngine.Audio.Middleware.MWAudioSound.Looping#7",
            "YamaEngine.Audio.Middleware.MWAudioSound.MinLoopCount#8",
            "YamaEngine.Build.AdvancedBuildValidationPipeline.RequireSetting#0",
            "YamaEngine.Build.BuildValidationSnapshot.Files#1",
            "YamaEngine.Build.BuildValidationSnapshot.Directories#2",
            "YamaEngine.Build.BuildConfiguration.IconPath#0",
            "YamaEngine.Build.BuildTaskProfile.ThreadId#0",
            "YamaEngine.Build.BuildTaskProfile.StartTimeUtc#1",
            "YamaEngine.Build.DeployConfig.Port#0",
            "YamaEngine.Build.DeployConfig.Username#1",
            "YamaEngine.Build.HotUpdateConfig.VerifyKey#0",
            "YamaEngine.Build.PatchFileEntry.ChangeType#1",
            "YamaEngine.Build.PackageConfig.IconPath#0",
            "YamaEngine.Build.PackageConfig.CrashReportEndpoint#1",
            "YamaEngine.Cel2D.CelAnimationStateMachine2D.Enter#0",
            "YamaEngine.Cel2D.CelAnimationStateMachine2D.Update#1",
            "YamaEngine.Cel2D.CelAnimationStateMachine2D.Fire#2",
            "YamaEngine.Cel2D.CelAnimTransition2D.TriggerKey#3",
            "YamaEngine.Character.DnaPreset.Instantiate#0",
            "YamaEngine.Character.DnaMorphMapping.Invert#1",
            "YamaEngine.Character.DnaMorphMapping.Offset#2",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.SaveCurrentDocument#0",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.SaveAllDocuments#1",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.RequestCompletion#2",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.HideCompletion#3",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.RequestSignatureHelp#4",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.HideSignatureHelp#5",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.RefreshDiagnostics#6",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.RefreshBreakpoints#7",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.FormatDocument#8",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.GetFoldRanges#9",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.FindAll#10",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.ReplaceCurrent#11",
            "YamaEngine.CodeEditing.YamaDebugViewModel.ApplyCameraPose#0",
            "YamaEngine.CodeEditing.YamaDebugViewModel.ApplyInspectorNodeCount#1",
            "YamaEngine.CodeEditing.YamaDebugViewModel.DebugStateText#2",
            "YamaEngine.CodeEditing.YamaDebugViewModel.IsPaused#3",
            "YamaEngine.Core.TaskHandle.Wait#0",
            "YamaEngine.Core.TaskHandle.Wait#1",
            "YamaEngine.Core.ThreadPoolManager.WorkerCount#2",
            "YamaEngine.Core.ThreadPoolManager.TotalScheduled#3",
            "YamaEngine.Diagnostics.ProjectDiagnosticsOptions.Assets#0",
            "YamaEngine.Diagnostics.ProjectDiagnosticsReport.Success#1",
            "YamaEngine.ECS.ArchetypeGraph.NodeCount#0",
            "YamaEngine.ECS.ArchetypeGraph.AddEdgeCount#1",
            "YamaEngine.ECS.ChunkIteratorExtensions.ToChunkArray#0",
            "YamaEngine.ECS.ChunkIteratorExtensions.WithIndex#1",
            "YamaEngine.ECS.ComponentChunkIterator.ChunkCount#2",
            "YamaEngine.ECS.ArchetypeChunkArray.ChunkCount#3",
            "YamaEngine.ECS.SystemScheduler.Update#0",
            "YamaEngine.ECS.SchedulerStats.ToString#1",
            "YamaEngine.ECS.SystemScheduler.SystemCount#2",
            "YamaEngine.ECS.SystemScheduler.NeedsRebuild#3",
            "YamaEngine.Editor.EditorSceneController.Dispose#0",
            "YamaEngine.Editor.EditorSceneController.MarkDirty#1",
            "YamaEngine.Editor.EditorSceneController.ClearDirty#2",
            "YamaEngine.Editor.EditorSceneController.SceneManager#3",
            "YamaEngine.Editor.EditorSceneController.CurrentScenePath#4",
            "YamaEngine.Editor.LevelEditor.PrefabInstance.AddOverride#0",
            "YamaEngine.Editor.LevelEditor.PrefabInstance.RemoveOverride#1",
            "YamaEngine.Editor.LevelEditor.PrefabInstance.GetOverriddenPaths#2",
            "YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator.GetInstances#3",
            "YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator.PropagateChanges#4",
            "YamaEngine.Editor.LevelEditor.PrefabVariant.MarkObjectAdded#5",
            "YamaEngine.Editor.LevelEditor.PrefabVariant.MarkObjectRemoved#6",
            "YamaEngine.Editor.LevelEditor.PrefabInstance.IsNested#7",
            "YamaEngine.Editor.LevelEditor.PrefabInstance.IsLoadedInScene#8",
            "YamaEngine.Editor.Panels.TimelineEditorPanel.Render#0",
            "YamaEngine.Editor.Panels.TimelineEditorPanel.Reset#1",
            "YamaEngine.EngineApplication.AssetDatabase#0",
            "YamaEngine.EngineApplication.Config#1",
            "YamaEngine.GameFramework.GameObjectPool.AvailableCount#0",
            "YamaEngine.GameFramework.GameObjectPool.LeasedCount#1",
            "YamaEngine.GameFramework.PackedScene.Name#0",
            "YamaEngine.GameFramework.PackedScene.ChildCount#1",
            "YamaEngine.Gameplay.AchievementSystem.Definitions#0",
            "YamaEngine.Gameplay.AchievementSystem.UnlockedCount#1",
            "YamaEngine.Gameplay.DialogueSpeaker.GetLocalizedDisplayName#0",
            "YamaEngine.Gameplay.DialogueChoice.GetLocalizedText#1",
            "YamaEngine.Gameplay.DialogueNode.GetLocalizedText#2",
            "YamaEngine.Gameplay.DialogueHistory.Clear#3",
            "YamaEngine.Gameplay.DialogueCondition.Threshold#4",
            "YamaEngine.Gameplay.DialogueChoice.Condition#5",
            "YamaEngine.Localization.LocalizedTextAsset.SetTextPath#0",
            "YamaEngine.Localization.LocalizedTextAsset.SetTextContent#1",
            "YamaEngine.Localization.LocalizedAudioAsset.SetAudioPath#2",
            "YamaEngine.Localization.LocalizedImageAsset.SetImagePath#3",
            "YamaEngine.Localization.LocalizedVideoAsset.SetVideoPath#4",
            "YamaEngine.Localization.LocalizedFontAsset.GetFontConfig#5",
            "YamaEngine.Localization.LocalizedFontAsset.GetFontPath#6",
            "YamaEngine.Localization.LocalizedFontAsset.GetSizeScale#7",
            "YamaEngine.Localization.LocalizedFontAsset.GetScaledSize#8",
            "YamaEngine.Localization.LocalizedFontAsset.GetAssetPath#9",
            "YamaEngine.Localization.LocalizationAssetRegistry.GetAsset#10",
            "YamaEngine.Localization.LocalizationAssetRegistry.GetAssetsByType#11",
            "YamaEngine.Localization.LocalizationBuildReport.ToString#0",
            "YamaEngine.Localization.LocalizationBuildConfig.TargetLocales#1",
            "YamaEngine.Localization.LocalizationBuildPipeline.CurrentReport#2",
            "YamaEngine.Modeling.MeshChart.VertexSet#0",
            "YamaEngine.Modeling.MeshChart.VertexList#1",
            "YamaEngine.NPC.NpcDecisionSystem.OnCreate#0",
            "YamaEngine.NPC.NpcDecisionSystem.OnDestroy#1",
            "YamaEngine.NPC.NpcDecisionSystem.OnUpdate#2",
            "YamaEngine.NPC.NpcDecisionSystem.NpcCount#3",
            "YamaEngine.NPC.Runtime.NpcCharacterHost.DescribePersona#0",
            "YamaEngine.NPC.Runtime.NpcCharacterHost.ReadValence#1",
            "YamaEngine.NPC.Runtime.NpcCharacterHost.ReadRelationship#2",
            "YamaEngine.NPC.Runtime.NpcCharacterHost.RecallSummary#3",
            "YamaEngine.NPC.Runtime.NpcCharacterHost.OnReflect#4",
            "YamaEngine.NPC.Runtime.NpcBrainExecutor.Stop#5",
            "YamaEngine.NPC.Runtime.NpcRtStraightPathSource.FindPath#0",
            "YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.SetDestination#1",
            "YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.Tick#2",
            "YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.Cancel#3",
            "YamaEngine.NPC.Runtime.NpcRtWaypointExecutor.Stop#4",
            "YamaEngine.Network.NetworkInterpolator.GetInterpolatedValue#0",
            "YamaEngine.Network.NetworkInterpolator.Dispose#1",
            "YamaEngine.Network.ObjectInterpolator.ObjectId#2",
            "YamaEngine.Network.ObjectInterpolator.Config#3",
            "YamaEngine.Network.RPCMethodEntry.IsStatic#0",
            "YamaEngine.Network.RPCMethodEntry.HasReturnValue#1",
            "YamaEngine.Network.NetworkSessionManager.LeaveRoom#0",
            "YamaEngine.Network.NetworkSessionManager.Heartbeat#1",
            "YamaEngine.Network.NetworkSessionManager.Update#2",
            "YamaEngine.Network.NetworkSessionManager.GetPlayerId#3",
            "YamaEngine.Network.NetworkSessionManager.GetConnectionId#4",
            "YamaEngine.Network.NetworkSessionManager.Dispose#5",
            "YamaEngine.Network.NetworkSessionManager.OnlinePlayerCount#6",
            "YamaEngine.Particles.FlowVFXParameterStore.GetSystemParameter#0",
            "YamaEngine.Particles.FlowVFXParameterStore.SetFloat#1",
            "YamaEngine.Particles.FlowVFXParameterStore.SetVector3#2",
            "YamaEngine.Particles.FlowVFXParameterStore.SetColor#3",
            "YamaEngine.Particles.FlowVFXParameterStore.MarkDirty#4",
            "YamaEngine.Particles.FlowVFXParameterStore.MarkAllDirty#5",
            "YamaEngine.Particles.FlowVFXParameterStore.GetConstantBuffer#6",
            "YamaEngine.Particles.FlowVFXParameterStore.Dispose#7",
            "YamaEngine.Particles.FlowVFXAttributeInterface.GetVector3#8",
            "YamaEngine.Particles.FlowVFXAttributeInterface.GetVector4#9",
            "YamaEngine.Particles.FlowVFXAttributeInterface.GetVector2#10",
            "YamaEngine.Particles.FlowVFXAttributeInterface.GetFloat#11",
            "YamaEngine.Physics.CCDSystem.Reset#0",
            "YamaEngine.Physics.CCDSystem.HasCCDThisFrame#1",
            "YamaEngine.Physics.CCDSystem.Config#2",
            "YamaEngine.Physics.ClothSimulationSystem.AddConstraint#0",
            "YamaEngine.Physics.ClothSimulationSystem.UnpinParticle#1",
            "YamaEngine.Physics.ClothSimulationSystem.Step#2",
            "YamaEngine.Physics.ClothSimulationSystem.GetPositions#3",
            "YamaEngine.Physics.ClothSimulationSystem.GetTornConstraintCount#4",
            "YamaEngine.Physics.ClothSimulationSystem.ApplyForce#5",
            "YamaEngine.Physics.ClothSimulationSystem.BoundaryMin#6",
            "YamaEngine.Physics.ClothSimulationSystem.BoundaryMax#7",
            "YamaEngine.Physics.DebugDrawConfig.Clone#0",
            "YamaEngine.Physics.DebugSnapshot.ToString#1",
            "YamaEngine.Physics.PhysicsDebugger.Config#2",
            "YamaEngine.Physics.PhysicsDebugger.HasSelection#3",
            "YamaEngine.Physics.EnhancedPhysicsBody.ApplyImpulse#0",
            "YamaEngine.Physics.PhysicsEngineEnhanced.Step#1",
            "YamaEngine.Physics.EnhancedPhysicsBody.IsStatic#2",
            "YamaEngine.Physics.EnhancedPhysicsBody.IsKinematic#3",
            "YamaEngine.Physics.Real.PhysicsComponent.ApplyForce#0",
            "YamaEngine.Physics.Real.PhysicsComponent.ApplyForceAtPoint#1",
            "YamaEngine.Physics.Real.PhysicsComponent.ApplyImpulse#2",
            "YamaEngine.Physics.Real.PhysicsComponent.ApplyImpulseAtPoint#3",
            "YamaEngine.Physics.Real.PhysicsComponent.SetVelocity#4",
            "YamaEngine.Physics.Real.PhysicsComponent.SetAngularVelocity#5",
            "YamaEngine.Physics.Real.PhysicsComponent.WakeUp#6",
            "YamaEngine.Physics.Real.PhysicsComponent.SetStatic#7",
            "YamaEngine.Physics.Real.PhysicsComponent.Dispose#8",
            "YamaEngine.Physics.Real.PhysicsComponent.Name#9",
            "YamaEngine.Physics.Real.PhysicsComponent.Material#10",
            "YamaEngine.Physics.RopeSimulationSystem.SetWind#0",
            "YamaEngine.Physics.RopeSimulationSystem.EnableBendConstraint#1",
            "YamaEngine.Physics.RopeSimulationSystem.AddNode#2",
            "YamaEngine.Physics.RopeSimulationSystem.AddSegment#3",
            "YamaEngine.Physics.RopeSimulationSystem.Step#4",
            "YamaEngine.Physics.RopeSimulationSystem.GetNodePosition#5",
            "YamaEngine.Physics.RopeSimulationSystem.SetNodePosition#6",
            "YamaEngine.Physics.RopeSimulationSystem.PinNode#7",
            "YamaEngine.Physics.RopeSimulationSystem.UnpinNode#8",
            "YamaEngine.Physics.RopeSimulationSystem.ApplyImpulse#9",
            "YamaEngine.Physics.RopeSimulationSystem.ApplyForce#10",
            "YamaEngine.Physics.RopeSimulationSystem.GetPositions#11",
            "YamaEngine.Physics.UnityHingeJoint.SetLimits#0",
            "YamaEngine.Physics.UnityHingeJoint.SetMotor#1",
            "YamaEngine.Physics.UnityConfigurableJoint.UpdateConfiguration#2",
            "YamaEngine.Physics.UnityConfigurableJoint.SetTargetPosition#3",
            "YamaEngine.Physics.UnityConfigurableJoint.SetTargetVelocity#4",
            "YamaEngine.Physics.UnityHingeJoint.Axis#5",
            "YamaEngine.Physics.UnityHingeJoint.Anchor#6",
            "YamaEngine.PluginSystem.PatchContext.SetReturnValue#0",
            "YamaEngine.PluginSystem.PatchContext.SetArgument#1",
            "YamaEngine.PluginSystem.ContentPatcher.EnablePatch#2",
            "YamaEngine.PluginSystem.ContentPatcher.DisablePatch#3",
            "YamaEngine.PluginSystem.ContentPatcher.GetPatchesByPlugin#4",
            "YamaEngine.PluginSystem.ContentPatcher.GetAllPatches#5",
            "YamaEngine.PluginSystem.ContentPatcher.GetStats#6",
            "YamaEngine.PluginSystem.ContentPatcher.ClearAll#7",
            "YamaEngine.PluginSystem.PatchContext.ReturnValue#8",
            "YamaEngine.PluginSystem.PatchContext.Instance#9",
            "YamaEngine.PluginSystem.PluginMarket.RollbackPlugin#0",
            "YamaEngine.PluginSystem.PluginMarket.GetReviews#1",
            "YamaEngine.PluginSystem.PluginMarket.ReportReview#2",
            "YamaEngine.PluginSystem.PluginMarket.ModerateReview#3",
            "YamaEngine.PluginSystem.PluginMarket.CalculateRating#4",
            "YamaEngine.PluginSystem.PluginMarket.ClearSearchCache#5",
            "YamaEngine.PluginSystem.PluginMarket.ClearDetailCache#6",
            "YamaEngine.PluginSystem.PluginMarket.ClearAllCache#7",
            "YamaEngine.PluginSystem.PluginMarket.GetStats#8",
            "YamaEngine.PluginSystem.MarketPluginInfo.DownloadSize#9",
            "YamaEngine.PluginSystem.MarketPluginInfo.DownloadCount#10",
            "YamaEngine.Reality.YrShapeMatch.Solve#0",
            "YamaEngine.Reality.YrShapeMatch.Count#1",
            "YamaEngine.Reality.YrVolumeConstraint.Volume#0",
            "YamaEngine.Reality.YrVolumeConstraint.TotalVolume#1",
            "YamaEngine.Reality.YrVolumeConstraint.Gradients#2",
            "YamaEngine.Reality.YrVolumeConstraint.TetrahedronCount#3",
            "YamaEngine.Reality.YrVolumeConstraint.Compliance#4",
            "YamaEngine.Rendering.DeferredGpuRenderer.Plan#0",
            "YamaEngine.Rendering.DeferredGpuRenderer.TargetCount#1",
            "YamaEngine.Rendering.DOFProcessorConfig.ComputeCoCPhysical#0",
            "YamaEngine.Rendering.DepthOfFieldProcessor.Config#1",
            "YamaEngine.Rendering.DynamicResolutionScaler.CurrentScale#0",
            "YamaEngine.Rendering.DynamicResolutionScaler.CurrentWidth#1",
            "YamaEngine.Rendering.IrisRefraction.RefractIrisUV#0",
            "YamaEngine.Rendering.IrisRefraction.ComputeCorneaNormal#1",
            "YamaEngine.Rendering.EyeRenderingSystem.Parameters#2",
            "YamaEngine.Rendering.EyeRenderingSystem.SpecParams#3",
            "YamaEngine.Rendering.ToneMapper.ACESFilm#0",
            "YamaEngine.Rendering.ToneMapper.Reinhard#1",
            "YamaEngine.Rendering.ToneMapper.Linear#2",
            "YamaEngine.Rendering.VolumetricLightBeam.LightPosition#3",
            "YamaEngine.Rendering.LightweightLightingPipeline.GodRays#4",
            "YamaEngine.Rendering.MeshImportPipeline.LogMessages#0",
            "YamaEngine.Rendering.CameraMotionData.CalculateVelocities#0",
            "YamaEngine.Rendering.CameraMotionData.EstimateMaxScreenVelocity#1",
            "YamaEngine.Rendering.CameraMotionData.AngularVelocity#2",
            "YamaEngine.Rendering.CameraMotionData.LinearVelocity#3",
            "YamaEngine.Rendering.ResolutionRegion.ContainsPoint#0",
            "YamaEngine.Rendering.ResolutionRegion.GetWeight#1",
            "YamaEngine.Rendering.MultiResolutionRenderer.Width#2",
            "YamaEngine.Rendering.MultiResolutionRenderer.Height#3",
            "YamaEngine.Rendering.RenderGapReport.Summary#0",
            "YamaEngine.Rendering.RenderGapReport.GapCount#1",
            "YamaEngine.Rendering.HZBBuilder.MipLevels#0",
            "YamaEngine.Rendering.PhysicalPageAllocation.IsFree#0",
            "YamaEngine.Rendering.VSMPageTable.MaxPhysicalPages#1",
            "YamaEngine.Rendering.ToneMappingFunctions.ACESFit#0",
            "YamaEngine.Rendering.ToneMappingFunctions.ACESFilmic#1",
            "YamaEngine.Rendering.ToneMappingFunctions.Reinhard#2",
            "YamaEngine.Rendering.ToneMappingFunctions.ReinhardExtended#3",
            "YamaEngine.Rendering.ToneMappingFunctions.Hable#4",
            "YamaEngine.Rendering.ToneMappingFunctions.AgX#5",
            "YamaEngine.Rendering.ToneMappingFunctions.UEFourToneMap#6",
            "YamaEngine.Rendering.ToneMappingStack.Config#7",
            "YamaEngine.Rendering.ToneMappingStack.AverageLuminance#8",
            "YamaEngine.Rendering.VolumetricCloudConfig.ApplyPreset#0",
            "YamaEngine.Rendering.CloudSimulation.SampleCloudDensity#0",
            "YamaEngine.Rendering.CloudSimulation.RenderCloud#1",
            "YamaEngine.Rendering.RippleSimulation.AddImpulse#0",
            "YamaEngine.Rendering.RippleSimulation.Dispose#1",
            "YamaEngine.Rendering.SplashParticleGenerator.DetectAndEmit#2",
            "YamaEngine.Rendering.SplashParticleGenerator.Update#3",
            "YamaEngine.Rendering.FoamSimulation.Dispose#4",
            "YamaEngine.Rendering.WetnessMap.AddWetSpot#5",
            "YamaEngine.Rendering.WetnessMap.Dispose#6",
            "YamaEngine.Rendering.WaterBodyInteraction.ApplyDefaults#7",
            "YamaEngine.Rendering.WaterBodyInteraction.FlowVector#8",
            "YamaEngine.Rendering.WaterInteractionSystem.Name#9",
            "YamaEngine.Runtime.AsyncComputeManager.Start#0",
            "YamaEngine.Runtime.AsyncComputeManager.Stop#1",
            "YamaEngine.Runtime.AsyncComputeManager.GetStats#2",
            "YamaEngine.Runtime.AsyncComputeManager.Dispose#3",
            "YamaEngine.Runtime.ComputeTask.ShaderName#4",
            "YamaEngine.Runtime.ComputeTask.ThreadGroupsX#5",
            "YamaEngine.UI.ColorRamp.AddStop#0",
            "YamaEngine.UI.ColorRamp.Sample#1",
            "YamaEngine.UI.CPUParticles2D.Update#2",
            "YamaEngine.UI.CPUParticles2D.Restart#3",
            "YamaEngine.UI.ColorRamp.StopCount#4",
            "YamaEngine.UI.CPUParticles2D.OneShot#5",
            "YamaEngine.UI.ParallaxBackground.UpdateScroll#0",
            "YamaEngine.UI.ParallaxBackground.Layer#1",
            "YamaEngine.UI.ParallaxBackground.Camera#2",
            "YamaEngine.UI.RigidBody2D.ApplyImpulse#0",
            "YamaEngine.UI.RigidBody2D.ApplyImpulseAtOffset#1",
            "YamaEngine.UI.RigidBody2D.ApplyTorque#2",
            "YamaEngine.UI.RigidBody2D.ApplyAngularImpulse#3",
            "YamaEngine.UI.RigidBody2D.IntegrateRotation#4",
            "YamaEngine.UI.RigidBody2D.ApplyForce#5",
            "YamaEngine.UI.RigidBody2D.IntegrateGravity#6",
            "YamaEngine.UI.RigidBody2D.IntegratePosition#7",
            "YamaEngine.UI.RigidBody2D.ResolveBounce#8",
            "YamaEngine.UI.RigidBody2D.UpdateSleep#9",
            "YamaEngine.UI.RigidBodyWorld.Step#10",
            "YamaEngine.UI.RigidBody2D.LinearVelocity#11",
            "YamaEngine.UI.TextBox.DisplayText#0",
            "YamaEngine.UI.AutoTileRules.AddCandidate#0",
            "YamaEngine.UI.AutoTileCandidate.TileId#1",
            "YamaEngine.UI.AutoTileCandidate.TemplateMask#2",
            "YamaEngine.UI.WidgetTree.Clear#0",
            "YamaEngine.UI.WidgetTree.MarkLayoutDirty#1",
            "YamaEngine.UI.WidgetTree.GetSortedRoots#2",
            "YamaEngine.UI.WidgetTree.GetTotalWidgetCount#3",
            "YamaEngine.UI.WidgetTree.FindWidgetByName#4",
            "YamaEngine.UI.WidgetTree.UpdateLayout#5",
            "YamaEngine.UI.HitTestResult.IsValid#6",
            "YamaEngine.UI.WidgetTree.Roots#7",
        };
        private static readonly string[] _kinds = new string[]
        {
            "sm",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "sm",
            "sm",
            "sm",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "ip",
            "im",
            "ip",
            "im",
            "ip",
            "im",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "ip",
            "ip",
            "ip",
            "ip",
            "ip",
            "ip",
            "ip",
            "ip",
            "ip",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "ip",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "ip",
            "ip",
            "ip",
            "ip",
            "ip",
            "ip",
            "sm",
            "sm",
            "ip",
            "ip",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "ip",
            "ip",
            "ip",
            "ip",
            "ip",
            "ip",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "ip",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "ip",
            "ip",
            "im",
            "ip",
            "ip",
            "ip",
            "sm",
            "sm",
            "ip",
            "ip",
            "sm",
            "sm",
            "sm",
            "ip",
            "ip",
            "ip",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "ip",
            "ip",
            "ip",
            "ip",
            "sm",
            "sm",
            "sm",
            "sm",
            "sm",
            "sm",
            "sm",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
        };
        private static readonly string[] _domains = new string[]
        {
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "AI",
            "Animation",
            "Animation",
            "Animation",
            "Animation",
            "Animation",
            "Animation",
            "Animation",
            "Animation",
            "Animation",
            "Animation",
            "Animation",
            "Animation",
            "Animation",
            "Animation",
            "Animation",
            "Animation",
            "Animation",
            "Assets",
            "Assets",
            "Assets",
            "Assets",
            "Assets",
            "Assets",
            "Assets",
            "Assets",
            "Audio",
            "Audio",
            "Audio",
            "Audio",
            "Audio",
            "Audio",
            "Audio",
            "Audio",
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
            "Build",
            "Build",
            "Build",
            "Build",
            "Build",
            "Build",
            "Build",
            "Build",
            "Build",
            "Build",
            "Cel2D",
            "Cel2D",
            "Cel2D",
            "Cel2D",
            "Character",
            "Character",
            "Character",
            "CodeEditing",
            "CodeEditing",
            "CodeEditing",
            "CodeEditing",
            "CodeEditing",
            "CodeEditing",
            "CodeEditing",
            "CodeEditing",
            "CodeEditing",
            "CodeEditing",
            "CodeEditing",
            "CodeEditing",
            "CodeEditing",
            "CodeEditing",
            "CodeEditing",
            "CodeEditing",
            "Core",
            "Core",
            "Core",
            "Core",
            "Diagnostics",
            "Diagnostics",
            "ECS",
            "ECS",
            "ECS",
            "ECS",
            "ECS",
            "ECS",
            "ECS",
            "ECS",
            "ECS",
            "ECS",
            "Editor",
            "Editor",
            "Editor",
            "Editor",
            "Editor",
            "Editor",
            "Editor",
            "Editor",
            "Editor",
            "Editor",
            "Editor",
            "Editor",
            "Editor",
            "Editor",
            "Editor",
            "Editor",
            "Root",
            "Root",
            "GameFramework",
            "GameFramework",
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
            "Localization",
            "Localization",
            "Localization",
            "Localization",
            "Localization",
            "Localization",
            "Localization",
            "Localization",
            "Localization",
            "Localization",
            "Localization",
            "Localization",
            "Localization",
            "Localization",
            "Localization",
            "Modeling",
            "Modeling",
            "NPC",
            "NPC",
            "NPC",
            "NPC",
            "NPC",
            "NPC",
            "NPC",
            "NPC",
            "NPC",
            "NPC",
            "NPC",
            "NPC",
            "NPC",
            "NPC",
            "NPC",
            "Network",
            "Network",
            "Network",
            "Network",
            "Network",
            "Network",
            "Network",
            "Network",
            "Network",
            "Network",
            "Network",
            "Network",
            "Network",
            "Particles",
            "Particles",
            "Particles",
            "Particles",
            "Particles",
            "Particles",
            "Particles",
            "Particles",
            "Particles",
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
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "Physics",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "PluginSystem",
            "Reality",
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
            "Runtime",
            "Runtime",
            "Runtime",
            "Runtime",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
            "UI",
        };

        public static IReadOnlyList<string> Names() => _names;
        public static IReadOnlyList<string> Kinds() => _kinds;
        public static IReadOnlyList<string> Domains() => _domains;

        private static string Describe(object? v)
        {
            if (v == null) return "null";
            var s = v.ToString();
            return string.IsNullOrEmpty(s) ? "empty" : s;
        }

        /// <summary>按下标真实执行一个条目；越界返回 null，异常原样抛出。</summary>
        public static string? Execute(int index)
        {
            _executions++;
            if (index < 0 || index >= Count) return null;
            if (index < ProbeFrom || index >= ProbeTo) return "skipped";
            if (ProbeKind.Length > 0 &&
                !string.Equals(_kinds[index], ProbeKind, StringComparison.Ordinal)) return "skipped";
            switch (index)
            {
                case 0: return Describe(global::YamaEngine.AI.EnhancedPerceptionComponent.RotateY(global::System.Numerics.Vector3.One, 1f));
                case 1: new global::YamaEngine.AI.EnhancedPerceptionTarget().SyncFromActor(); return "void-ok";
                case 2: new global::YamaEngine.AI.AABBOcclusionChecker().AddBox(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One); return "void-ok";
                case 3: return Describe(new global::YamaEngine.AI.AABBOcclusionChecker().IsOccluded(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One));
                case 4: return Describe(new global::YamaEngine.AI.PerceptionFilter().HearingStrength(global::System.Numerics.Vector3.One, 1f, global::System.Numerics.Vector3.One, 1f));
                case 5: new global::YamaEngine.AI.EnhancedSmellSense().DropScent(1, global::System.Numerics.Vector3.One, 1f); return "void-ok";
                case 6: new global::YamaEngine.AI.ShortTermMemory().Record(1, global::System.Numerics.Vector3.One, 1f, 1f); return "void-ok";
                case 7: new global::YamaEngine.AI.ShortTermMemory().Update(1f); return "void-ok";
                case 8: return Describe(new global::YamaEngine.AI.ShortTermMemory().LastKnownPosition(1));
                case 9: new global::YamaEngine.AI.LongTermMemory().Encounter("{}", 1f, 1f); return "void-ok";
                case 10: return Describe(new global::YamaEngine.AI.LongTermMemory().Confidence("{}", 1f));
                case 11: new global::YamaEngine.AI.PerceptionMemorySystem().Update(1f); return "void-ok";
                case 12: return Describe(global::YamaEngine.AI.LLMConfigFactory.Qwen("{}", "{}"));
                case 13: return Describe(global::YamaEngine.AI.LLMConfigFactory.Ernie("{}", "{}", "{}"));
                case 14: return Describe(global::YamaEngine.AI.LLMConfigFactory.FromEnvironment());
                case 15: new global::YamaEngine.AI.FunnelSmoother().AddPortal(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One, 1); return "void-ok";
                case 16: new global::YamaEngine.AI.FunnelSmoother().Clear(); return "void-ok";
                case 17: return Describe(new global::YamaEngine.AI.FunnelSmoother().Smooth(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One));
                case 18: new global::YamaEngine.AI.PathCorridor().Reset(global::System.Numerics.Vector3.One); return "void-ok";
                case 19: return Describe(new global::YamaEngine.AI.PathCorridor().Move(global::System.Numerics.Vector3.One, 1f));
                case 20: return Describe(new global::YamaEngine.AI.PathCorridor().GetRemainingPath());
                case 21: return Describe(new global::YamaEngine.AI.PathCorridor().Position);
                case 22: return Describe(new global::YamaEngine.AI.PathCorridor().HasPath);
                case 23: new global::YamaEngine.Animation.AnimationRetargeter().Initialize(); return "void-ok";
                case 24: return Describe(new global::YamaEngine.Animation.AnimationRetargeter().RetargetIKTarget(global::System.Numerics.Vector3.One));
                case 25: return Describe(new global::YamaEngine.Animation.AnimationRetargeter().RetargetPosition(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One));
                case 26: return Describe(new global::YamaEngine.Animation.AnimationRetargeter().GetBoneMapping(1));
                case 27: return Describe(new global::YamaEngine.Animation.AnimationRetargeter().GetBoneMapping("{}"));
                case 28: return Describe(new global::YamaEngine.Animation.AnimationRetargeter().GetUnmappedSourceBones());
                case 29: return Describe(new global::YamaEngine.Animation.AnimationRetargeter().GetUnmappedTargetBones());
                case 30: return Describe(new global::YamaEngine.Animation.BoneMappingReal().SourceBoneIndex);
                case 31: return Describe(new global::YamaEngine.Animation.BoneMappingReal().TargetBoneIndex);
                case 32: new global::YamaEngine.Animation.BlendSpaces.BlendSpace3D().Rebuild(); return "void-ok";
                case 33: return Describe(new global::YamaEngine.Animation.BlendSpaces.BlendSpace3D().GetTetrahedra());
                case 34: return Describe(new global::YamaEngine.Animation.BlendSpaces.BlendSpace3D().Tetrahedralize());
                case 35: return Describe(new global::YamaEngine.Animation.BlendSpaces.BlendSpace3D().GetSampleWeights(global::System.Numerics.Vector3.One));
                case 36: return Describe(new global::YamaEngine.Animation.BlendSpaces.BlendSpace3D().Sample());
                case 37: return Describe(new global::YamaEngine.Animation.BlendSpaces.BlendSpace3D().Sample(global::System.Numerics.Vector3.One, 1f));
                case 38: return Describe(new global::YamaEngine.Animation.BlendSpaces.BlendSpaceSample3D().Clip);
                case 39: return Describe(new global::YamaEngine.Animation.BlendSpaces.BlendSpaceSample3D().Position);
                case 40: return Describe(new global::YamaEngine.Assets.Importers.AlembicImporterAdapter().Import("{}"));
                case 41: return Describe(new global::YamaEngine.Assets.Importers.AlembicImporterAdapter().SupportedExtensions);
                case 42: return Describe(new global::YamaEngine.Assets.Importers.AnimationImporterAdapter().Import("{}"));
                case 43: return Describe(new global::YamaEngine.Assets.Importers.AnimationImporterAdapter().SupportedExtensions);
                case 44: return Describe(new global::YamaEngine.Assets.Importers.PLYImporterAdapter().Import("{}"));
                case 45: return Describe(new global::YamaEngine.Assets.Importers.PLYImporterAdapter().SupportedExtensions);
                case 46: return Describe(new global::YamaEngine.Assets.Importers.STLImporterAdapter().Import("{}"));
                case 47: return Describe(new global::YamaEngine.Assets.Importers.STLImporterAdapter().SupportedExtensions);
                case 48: new global::YamaEngine.Audio.Audio3DSpatializer().SetListener(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One); return "void-ok";
                case 49: return Describe(new global::YamaEngine.Audio.Audio3DSpatializer().CalculateDoppler(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One, 1f));
                case 50: new global::YamaEngine.Audio.StreamingAudioManager().RegisterStreamingClip("{}", "{}", 1f, 1); return "void-ok";
                case 51: return Describe(new global::YamaEngine.Audio.StreamingAudioManager().StreamChunk("{}", 1, 1));
                case 52: return Describe(new global::YamaEngine.Audio.VoiceChatManager().GetNextFrame());
                case 53: return Describe(new global::YamaEngine.Audio.AudioSourceInstance().IsFinished);
                case 54: return Describe(new global::YamaEngine.Audio.StreamingAudioManager().ActiveStreams);
                case 55: new global::YamaEngine.Audio.Middleware.MWDistanceCurve(default(global::YamaEngine.Audio.Middleware.MWCurveType)).AddPoint(1f, 1f); return "void-ok";
                case 56: return Describe(new global::YamaEngine.Audio.Middleware.MWDistanceCurve(default(global::YamaEngine.Audio.Middleware.MWCurveType)).Evaluate(1f));
                case 57: return Describe(new global::YamaEngine.Audio.Middleware.MWConeSettings().CalculateConeFactor(1f));
                case 58: return Describe(new global::YamaEngine.Audio.Middleware.MWAudio3DProperties().CalculateVolume(1f));
                case 59: return Describe(new global::YamaEngine.Audio.Middleware.MWAudioSound().Release());
                case 60: return Describe(new global::YamaEngine.Audio.Middleware.MWAudioSound().EstimateMemoryUsage());
                case 61: return Describe(new global::YamaEngine.Audio.Middleware.MWPreloadPool().HasMemoryFor(1L));
                case 62: return Describe(new global::YamaEngine.Audio.Middleware.MWAudioSound().Looping);
                case 63: return Describe(new global::YamaEngine.Audio.Middleware.MWAudioSound().MinLoopCount);
                case 64: return Describe(new global::YamaEngine.Build.AdvancedBuildValidationPipeline().RequireSetting("{}", "{}"));
                case 65: return Describe(new global::YamaEngine.Build.BuildValidationSnapshot().Files);
                case 66: return Describe(new global::YamaEngine.Build.BuildValidationSnapshot().Directories);
                case 67: return Describe(new global::YamaEngine.Build.BuildConfiguration().IconPath);
                case 68: return Describe(new global::YamaEngine.Build.BuildTaskProfile().ThreadId);
                case 69: return Describe(new global::YamaEngine.Build.BuildTaskProfile().StartTimeUtc);
                case 70: return Describe(new global::YamaEngine.Build.DeployConfig().Port);
                case 71: return Describe(new global::YamaEngine.Build.DeployConfig().Username);
                case 72: return Describe(new global::YamaEngine.Build.HotUpdateConfig().VerifyKey);
                case 73: return Describe(new global::YamaEngine.Build.PatchFileEntry().ChangeType);
                case 74: return Describe(new global::YamaEngine.Build.PackageConfig().IconPath);
                case 75: return Describe(new global::YamaEngine.Build.PackageConfig().CrashReportEndpoint);
                case 76: return Describe(new global::YamaEngine.Cel2D.CelAnimationStateMachine2D().Enter("{}"));
                case 77: new global::YamaEngine.Cel2D.CelAnimationStateMachine2D().Update(1f); return "void-ok";
                case 78: return Describe(new global::YamaEngine.Cel2D.CelAnimationStateMachine2D().Fire("{}"));
                case 79: return Describe(new global::YamaEngine.Cel2D.CelAnimTransition2D().TriggerKey);
                case 80: return Describe(new global::YamaEngine.Character.DnaPreset().Instantiate());
                case 81: return Describe(new global::YamaEngine.Character.DnaMorphMapping().Invert);
                case 82: return Describe(new global::YamaEngine.Character.DnaMorphMapping().Offset);
                case 83: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().SaveCurrentDocument(); return "void-ok";
                case 84: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().SaveAllDocuments(); return "void-ok";
                case 85: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().RequestCompletion(1); return "void-ok";
                case 86: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().HideCompletion(); return "void-ok";
                case 87: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().RequestSignatureHelp(1); return "void-ok";
                case 88: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().HideSignatureHelp(); return "void-ok";
                case 89: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().RefreshDiagnostics(); return "void-ok";
                case 90: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().RefreshBreakpoints(); return "void-ok";
                case 91: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().FormatDocument(); return "void-ok";
                case 92: return Describe(new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().GetFoldRanges());
                case 93: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().FindAll("{}"); return "void-ok";
                case 94: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().ReplaceCurrent("{}"); return "void-ok";
                case 95: new global::YamaEngine.CodeEditing.YamaDebugViewModel().ApplyCameraPose("{}"); return "void-ok";
                case 96: new global::YamaEngine.CodeEditing.YamaDebugViewModel().ApplyInspectorNodeCount(1); return "void-ok";
                case 97: return Describe(new global::YamaEngine.CodeEditing.YamaDebugViewModel().DebugStateText);
                case 98: return Describe(new global::YamaEngine.CodeEditing.YamaDebugViewModel().IsPaused);
                case 99: new global::YamaEngine.Core.TaskHandle().Wait(); return "void-ok";
                case 100: return Describe(new global::YamaEngine.Core.TaskHandle().Wait(1));
                case 101: return Describe(new global::YamaEngine.Core.ThreadPoolManager().WorkerCount);
                case 102: return Describe(new global::YamaEngine.Core.ThreadPoolManager().TotalScheduled);
                case 103: return Describe(new global::YamaEngine.Diagnostics.ProjectDiagnosticsOptions().Assets);
                case 104: return Describe(new global::YamaEngine.Diagnostics.ProjectDiagnosticsReport().Success);
                case 105: return Describe(new global::YamaEngine.ECS.ArchetypeGraph().NodeCount);
                case 106: return Describe(new global::YamaEngine.ECS.ArchetypeGraph().AddEdgeCount);
                case 107: return Describe(global::YamaEngine.ECS.ChunkIteratorExtensions.ToChunkArray(default(global::YamaEngine.ECS.ComponentChunkIterator)));
                case 108: return Describe(global::YamaEngine.ECS.ChunkIteratorExtensions.WithIndex(default(global::YamaEngine.ECS.ComponentChunkIterator)));
                case 109: return Describe(new global::YamaEngine.ECS.ComponentChunkIterator().ChunkCount);
                case 110: return Describe(new global::YamaEngine.ECS.ArchetypeChunkArray().ChunkCount);
                case 111: new global::YamaEngine.ECS.SystemScheduler().Update(1f); return "void-ok";
                case 112: return Describe(new global::YamaEngine.ECS.SchedulerStats().ToString());
                case 113: return Describe(new global::YamaEngine.ECS.SystemScheduler().SystemCount);
                case 114: return Describe(new global::YamaEngine.ECS.SystemScheduler().NeedsRebuild);
                case 115: new global::YamaEngine.Editor.EditorSceneController().Dispose(); return "void-ok";
                case 116: new global::YamaEngine.Editor.EditorSceneController().MarkDirty(); return "void-ok";
                case 117: new global::YamaEngine.Editor.EditorSceneController().ClearDirty(); return "void-ok";
                case 118: return Describe(new global::YamaEngine.Editor.EditorSceneController().SceneManager);
                case 119: return Describe(new global::YamaEngine.Editor.EditorSceneController().CurrentScenePath);
                case 120: new global::YamaEngine.Editor.LevelEditor.PrefabInstance().AddOverride("{}", "{}", "{}"); return "void-ok";
                case 121: return Describe(new global::YamaEngine.Editor.LevelEditor.PrefabInstance().RemoveOverride("{}"));
                case 122: return Describe(new global::YamaEngine.Editor.LevelEditor.PrefabInstance().GetOverriddenPaths());
                case 123: return Describe(new global::YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator().GetInstances("{}"));
                case 124: return Describe(new global::YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator().PropagateChanges("{}"));
                case 125: new global::YamaEngine.Editor.LevelEditor.PrefabVariant().MarkObjectAdded("{}"); return "void-ok";
                case 126: new global::YamaEngine.Editor.LevelEditor.PrefabVariant().MarkObjectRemoved("{}"); return "void-ok";
                case 127: return Describe(new global::YamaEngine.Editor.LevelEditor.PrefabInstance().IsNested);
                case 128: return Describe(new global::YamaEngine.Editor.LevelEditor.PrefabInstance().IsLoadedInScene);
                case 129: new global::YamaEngine.Editor.Panels.TimelineEditorPanel().Render(); return "void-ok";
                case 130: new global::YamaEngine.Editor.Panels.TimelineEditorPanel().Reset(); return "void-ok";
                case 131: return Describe(new global::YamaEngine.EngineApplication().AssetDatabase);
                case 132: return Describe(new global::YamaEngine.EngineApplication().Config);
                case 133: return Describe(new global::YamaEngine.GameFramework.GameObjectPool().AvailableCount);
                case 134: return Describe(new global::YamaEngine.GameFramework.GameObjectPool().LeasedCount);
                case 135: return Describe(new global::YamaEngine.GameFramework.PackedScene().Name);
                case 136: return Describe(new global::YamaEngine.GameFramework.PackedScene().ChildCount);
                case 137: return Describe(new global::YamaEngine.Gameplay.AchievementSystem().Definitions);
                case 138: return Describe(new global::YamaEngine.Gameplay.AchievementSystem().UnlockedCount);
                case 139: return Describe(new global::YamaEngine.Gameplay.DialogueSpeaker().GetLocalizedDisplayName());
                case 140: return Describe(new global::YamaEngine.Gameplay.DialogueChoice().GetLocalizedText());
                case 141: return Describe(new global::YamaEngine.Gameplay.DialogueNode().GetLocalizedText());
                case 142: new global::YamaEngine.Gameplay.DialogueHistory().Clear(); return "void-ok";
                case 143: return Describe(new global::YamaEngine.Gameplay.DialogueCondition().Threshold);
                case 144: return Describe(new global::YamaEngine.Gameplay.DialogueChoice().Condition);
                case 145: new global::YamaEngine.Localization.LocalizedTextAsset().SetTextPath("{}", "{}"); return "void-ok";
                case 146: new global::YamaEngine.Localization.LocalizedTextAsset().SetTextContent("{}", "{}"); return "void-ok";
                case 147: new global::YamaEngine.Localization.LocalizedAudioAsset().SetAudioPath("{}", "{}"); return "void-ok";
                case 148: new global::YamaEngine.Localization.LocalizedImageAsset().SetImagePath("{}", "{}"); return "void-ok";
                case 149: new global::YamaEngine.Localization.LocalizedVideoAsset().SetVideoPath("{}", "{}"); return "void-ok";
                case 150: return Describe(new global::YamaEngine.Localization.LocalizedFontAsset().GetFontConfig("{}"));
                case 151: return Describe(new global::YamaEngine.Localization.LocalizedFontAsset().GetFontPath("{}"));
                case 152: return Describe(new global::YamaEngine.Localization.LocalizedFontAsset().GetSizeScale("{}"));
                case 153: return Describe(new global::YamaEngine.Localization.LocalizedFontAsset().GetScaledSize("{}", 1f));
                case 154: return Describe(new global::YamaEngine.Localization.LocalizedFontAsset().GetAssetPath("{}"));
                case 155: return Describe(new global::YamaEngine.Localization.LocalizationAssetRegistry().GetAsset("{}"));
                case 156: return Describe(new global::YamaEngine.Localization.LocalizationAssetRegistry().GetAssetsByType(default(global::YamaEngine.Localization.LocalizationAssetType)));
                case 157: return Describe(new global::YamaEngine.Localization.LocalizationBuildReport().ToString());
                case 158: return Describe(new global::YamaEngine.Localization.LocalizationBuildConfig().TargetLocales);
                case 159: return Describe(new global::YamaEngine.Localization.LocalizationBuildPipeline().CurrentReport);
                case 160: return Describe(new global::YamaEngine.Modeling.MeshChart().VertexSet);
                case 161: return Describe(new global::YamaEngine.Modeling.MeshChart().VertexList);
                case 162: new global::YamaEngine.NPC.NpcDecisionSystem().OnCreate(); return "void-ok";
                case 163: new global::YamaEngine.NPC.NpcDecisionSystem().OnDestroy(); return "void-ok";
                case 164: new global::YamaEngine.NPC.NpcDecisionSystem().OnUpdate(1f); return "void-ok";
                case 165: return Describe(new global::YamaEngine.NPC.NpcDecisionSystem().NpcCount);
                case 166: return Describe(new global::YamaEngine.NPC.Runtime.NpcCharacterHost().DescribePersona("{}"));
                case 167: return Describe(new global::YamaEngine.NPC.Runtime.NpcCharacterHost().ReadValence("{}"));
                case 168: return Describe(new global::YamaEngine.NPC.Runtime.NpcCharacterHost().ReadRelationship("{}", "{}"));
                case 169: return Describe(new global::YamaEngine.NPC.Runtime.NpcCharacterHost().RecallSummary("{}", 1));
                case 170: new global::YamaEngine.NPC.Runtime.NpcCharacterHost().OnReflect("{}", "{}", "{}", 1f); return "void-ok";
                case 171: new global::YamaEngine.NPC.Runtime.NpcBrainExecutor().Stop("{}"); return "void-ok";
                case 172: return Describe(new global::YamaEngine.NPC.Runtime.NpcRtStraightPathSource().FindPath(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One));
                case 173: new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().SetDestination("{}", global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One); return "void-ok";
                case 174: return Describe(new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().Tick("{}", global::System.Numerics.Vector3.One, 1f));
                case 175: new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().Cancel("{}"); return "void-ok";
                case 176: new global::YamaEngine.NPC.Runtime.NpcRtWaypointExecutor().Stop("{}"); return "void-ok";
                case 177: return Describe(new global::YamaEngine.Network.NetworkInterpolator().GetInterpolatedValue(1u));
                case 178: new global::YamaEngine.Network.NetworkInterpolator().Dispose(); return "void-ok";
                case 179: return Describe(new global::YamaEngine.Network.ObjectInterpolator().ObjectId);
                case 180: return Describe(new global::YamaEngine.Network.ObjectInterpolator().Config);
                case 181: return Describe(new global::YamaEngine.Network.RPCMethodEntry().IsStatic);
                case 182: return Describe(new global::YamaEngine.Network.RPCMethodEntry().HasReturnValue);
                case 183: return Describe(new global::YamaEngine.Network.NetworkSessionManager().LeaveRoom(1));
                case 184: new global::YamaEngine.Network.NetworkSessionManager().Heartbeat(1, 1f); return "void-ok";
                case 185: new global::YamaEngine.Network.NetworkSessionManager().Update(1f); return "void-ok";
                case 186: return Describe(new global::YamaEngine.Network.NetworkSessionManager().GetPlayerId(1));
                case 187: return Describe(new global::YamaEngine.Network.NetworkSessionManager().GetConnectionId("{}"));
                case 188: new global::YamaEngine.Network.NetworkSessionManager().Dispose(); return "void-ok";
                case 189: return Describe(new global::YamaEngine.Network.NetworkSessionManager().OnlinePlayerCount);
                case 190: return Describe(new global::YamaEngine.Particles.FlowVFXParameterStore().GetSystemParameter("{}"));
                case 191: new global::YamaEngine.Particles.FlowVFXParameterStore().SetFloat("{}", 1f); return "void-ok";
                case 192: new global::YamaEngine.Particles.FlowVFXParameterStore().SetVector3("{}", global::System.Numerics.Vector3.One); return "void-ok";
                case 193: new global::YamaEngine.Particles.FlowVFXParameterStore().SetColor("{}", global::System.Numerics.Vector4.One); return "void-ok";
                case 194: new global::YamaEngine.Particles.FlowVFXParameterStore().MarkDirty("{}"); return "void-ok";
                case 195: new global::YamaEngine.Particles.FlowVFXParameterStore().MarkAllDirty(); return "void-ok";
                case 196: return Describe(new global::YamaEngine.Particles.FlowVFXParameterStore().GetConstantBuffer(1u));
                case 197: new global::YamaEngine.Particles.FlowVFXParameterStore().Dispose(); return "void-ok";
                case 198: return Describe(new global::YamaEngine.Particles.FlowVFXAttributeInterface().GetVector3(default(global::YamaEngine.Particles.FlowVFXAttributeType), 1));
                case 199: return Describe(new global::YamaEngine.Particles.FlowVFXAttributeInterface().GetVector4(default(global::YamaEngine.Particles.FlowVFXAttributeType), 1));
                case 200: return Describe(new global::YamaEngine.Particles.FlowVFXAttributeInterface().GetVector2(default(global::YamaEngine.Particles.FlowVFXAttributeType), 1));
                case 201: return Describe(new global::YamaEngine.Particles.FlowVFXAttributeInterface().GetFloat(default(global::YamaEngine.Particles.FlowVFXAttributeType), 1));
                case 202: new global::YamaEngine.Physics.CCDSystem().Reset(); return "void-ok";
                case 203: return Describe(new global::YamaEngine.Physics.CCDSystem().HasCCDThisFrame);
                case 204: return Describe(new global::YamaEngine.Physics.CCDSystem().Config);
                case 205: new global::YamaEngine.Physics.ClothSimulationSystem().AddConstraint(1, 1, 1f, default(global::YamaEngine.Physics.ClothPBDConstraintType), 1f); return "void-ok";
                case 206: new global::YamaEngine.Physics.ClothSimulationSystem().UnpinParticle(1, 1f); return "void-ok";
                case 207: new global::YamaEngine.Physics.ClothSimulationSystem().Step(1f); return "void-ok";
                case 208: return Describe(new global::YamaEngine.Physics.ClothSimulationSystem().GetPositions());
                case 209: return Describe(new global::YamaEngine.Physics.ClothSimulationSystem().GetTornConstraintCount());
                case 210: new global::YamaEngine.Physics.ClothSimulationSystem().ApplyForce(1, global::System.Numerics.Vector3.One); return "void-ok";
                case 211: return Describe(new global::YamaEngine.Physics.ClothSimulationSystem().BoundaryMin);
                case 212: return Describe(new global::YamaEngine.Physics.ClothSimulationSystem().BoundaryMax);
                case 213: return Describe(new global::YamaEngine.Physics.DebugDrawConfig().Clone());
                case 214: return Describe(new global::YamaEngine.Physics.DebugSnapshot().ToString());
                case 215: return Describe(new global::YamaEngine.Physics.PhysicsDebugger().Config);
                case 216: return Describe(new global::YamaEngine.Physics.PhysicsDebugger().HasSelection);
                case 217: new global::YamaEngine.Physics.EnhancedPhysicsBody().ApplyImpulse(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One); return "void-ok";
                case 218: new global::YamaEngine.Physics.PhysicsEngineEnhanced().Step(1f); return "void-ok";
                case 219: return Describe(new global::YamaEngine.Physics.EnhancedPhysicsBody().IsStatic);
                case 220: return Describe(new global::YamaEngine.Physics.EnhancedPhysicsBody().IsKinematic);
                case 221: new global::YamaEngine.Physics.Real.PhysicsComponent().ApplyForce(global::System.Numerics.Vector3.One); return "void-ok";
                case 222: new global::YamaEngine.Physics.Real.PhysicsComponent().ApplyForceAtPoint(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One); return "void-ok";
                case 223: new global::YamaEngine.Physics.Real.PhysicsComponent().ApplyImpulse(global::System.Numerics.Vector3.One); return "void-ok";
                case 224: new global::YamaEngine.Physics.Real.PhysicsComponent().ApplyImpulseAtPoint(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One); return "void-ok";
                case 225: new global::YamaEngine.Physics.Real.PhysicsComponent().SetVelocity(global::System.Numerics.Vector3.One); return "void-ok";
                case 226: new global::YamaEngine.Physics.Real.PhysicsComponent().SetAngularVelocity(global::System.Numerics.Vector3.One); return "void-ok";
                case 227: new global::YamaEngine.Physics.Real.PhysicsComponent().WakeUp(); return "void-ok";
                case 228: new global::YamaEngine.Physics.Real.PhysicsComponent().SetStatic(); return "void-ok";
                case 229: new global::YamaEngine.Physics.Real.PhysicsComponent().Dispose(); return "void-ok";
                case 230: return Describe(new global::YamaEngine.Physics.Real.PhysicsComponent().Name);
                case 231: return Describe(new global::YamaEngine.Physics.Real.PhysicsComponent().Material);
                case 232: new global::YamaEngine.Physics.RopeSimulationSystem().SetWind(1f, global::System.Numerics.Vector3.One); return "void-ok";
                case 233: new global::YamaEngine.Physics.RopeSimulationSystem().EnableBendConstraint(true, 1f); return "void-ok";
                case 234: return Describe(new global::YamaEngine.Physics.RopeSimulationSystem().AddNode(global::System.Numerics.Vector3.One, 1f, 1f));
                case 235: new global::YamaEngine.Physics.RopeSimulationSystem().AddSegment(1, 1, 1f, 1f); return "void-ok";
                case 236: new global::YamaEngine.Physics.RopeSimulationSystem().Step(1f); return "void-ok";
                case 237: return Describe(new global::YamaEngine.Physics.RopeSimulationSystem().GetNodePosition(1));
                case 238: new global::YamaEngine.Physics.RopeSimulationSystem().SetNodePosition(1, global::System.Numerics.Vector3.One); return "void-ok";
                case 239: new global::YamaEngine.Physics.RopeSimulationSystem().PinNode(1); return "void-ok";
                case 240: new global::YamaEngine.Physics.RopeSimulationSystem().UnpinNode(1); return "void-ok";
                case 241: new global::YamaEngine.Physics.RopeSimulationSystem().ApplyImpulse(1, global::System.Numerics.Vector3.One); return "void-ok";
                case 242: new global::YamaEngine.Physics.RopeSimulationSystem().ApplyForce(1, global::System.Numerics.Vector3.One, 1f); return "void-ok";
                case 243: return Describe(new global::YamaEngine.Physics.RopeSimulationSystem().GetPositions());
                case 244: new global::YamaEngine.Physics.UnityHingeJoint().SetLimits(1f, 1f); return "void-ok";
                case 245: new global::YamaEngine.Physics.UnityHingeJoint().SetMotor(default(global::YamaEngine.Physics.JointDrive)); return "void-ok";
                case 246: new global::YamaEngine.Physics.UnityConfigurableJoint().UpdateConfiguration(); return "void-ok";
                case 247: new global::YamaEngine.Physics.UnityConfigurableJoint().SetTargetPosition(global::System.Numerics.Vector3.One); return "void-ok";
                case 248: new global::YamaEngine.Physics.UnityConfigurableJoint().SetTargetVelocity(global::System.Numerics.Vector3.One); return "void-ok";
                case 249: return Describe(new global::YamaEngine.Physics.UnityHingeJoint().Axis);
                case 250: return Describe(new global::YamaEngine.Physics.UnityHingeJoint().Anchor);
                case 251: new global::YamaEngine.PluginSystem.PatchContext().SetReturnValue(null); return "void-ok";
                case 252: new global::YamaEngine.PluginSystem.PatchContext().SetArgument(1, null); return "void-ok";
                case 253: return Describe(new global::YamaEngine.PluginSystem.ContentPatcher().EnablePatch("{}"));
                case 254: return Describe(new global::YamaEngine.PluginSystem.ContentPatcher().DisablePatch("{}"));
                case 255: return Describe(new global::YamaEngine.PluginSystem.ContentPatcher().GetPatchesByPlugin("{}"));
                case 256: return Describe(new global::YamaEngine.PluginSystem.ContentPatcher().GetAllPatches());
                case 257: return Describe(new global::YamaEngine.PluginSystem.ContentPatcher().GetStats());
                case 258: new global::YamaEngine.PluginSystem.ContentPatcher().ClearAll(); return "void-ok";
                case 259: return Describe(new global::YamaEngine.PluginSystem.PatchContext().ReturnValue);
                case 260: return Describe(new global::YamaEngine.PluginSystem.PatchContext().Instance);
                case 261: return Describe(new global::YamaEngine.PluginSystem.PluginMarket().RollbackPlugin("{}"));
                case 262: return Describe(new global::YamaEngine.PluginSystem.PluginMarket().GetReviews("{}"));
                case 263: return Describe(new global::YamaEngine.PluginSystem.PluginMarket().ReportReview("{}", "{}"));
                case 264: return Describe(new global::YamaEngine.PluginSystem.PluginMarket().ModerateReview("{}", default(global::YamaEngine.PluginSystem.ReviewStatus)));
                case 265: return Describe(new global::YamaEngine.PluginSystem.PluginMarket().CalculateRating("{}"));
                case 266: new global::YamaEngine.PluginSystem.PluginMarket().ClearSearchCache(); return "void-ok";
                case 267: new global::YamaEngine.PluginSystem.PluginMarket().ClearDetailCache(); return "void-ok";
                case 268: new global::YamaEngine.PluginSystem.PluginMarket().ClearAllCache(); return "void-ok";
                case 269: return Describe(new global::YamaEngine.PluginSystem.PluginMarket().GetStats());
                case 270: return Describe(new global::YamaEngine.PluginSystem.MarketPluginInfo().DownloadSize);
                case 271: return Describe(new global::YamaEngine.PluginSystem.MarketPluginInfo().DownloadCount);
                case 272: new global::YamaEngine.Reality.YrShapeMatch().Solve(new float[] { 1f }, new float[] { 1f }, new float[] { 1f }); return "void-ok";
                case 273: return Describe(new global::YamaEngine.Reality.YrShapeMatch().Count);
                case 274: return Describe(new global::YamaEngine.Reality.YrVolumeConstraint().Volume(1, new float[] { 1f }, new float[] { 1f }, new float[] { 1f }));
                case 275: return Describe(new global::YamaEngine.Reality.YrVolumeConstraint().TotalVolume(new float[] { 1f }, new float[] { 1f }, new float[] { 1f }));
                case 276: return Describe(new global::YamaEngine.Reality.YrVolumeConstraint().Gradients(1, new float[] { 1f }, new float[] { 1f }, new float[] { 1f }));
                case 277: return Describe(new global::YamaEngine.Reality.YrVolumeConstraint().TetrahedronCount);
                case 278: return Describe(new global::YamaEngine.Reality.YrVolumeConstraint().Compliance);
                case 279: return Describe(new global::YamaEngine.Rendering.DeferredGpuRenderer().Plan);
                case 280: return Describe(new global::YamaEngine.Rendering.DeferredGpuRenderer().TargetCount);
                case 281: return Describe(new global::YamaEngine.Rendering.DOFProcessorConfig().ComputeCoCPhysical(1f, 1f, 1f, 1f));
                case 282: return Describe(new global::YamaEngine.Rendering.DepthOfFieldProcessor().Config);
                case 283: return Describe(new global::YamaEngine.Rendering.DynamicResolutionScaler().CurrentScale);
                case 284: return Describe(new global::YamaEngine.Rendering.DynamicResolutionScaler().CurrentWidth);
                case 285: return Describe(global::YamaEngine.Rendering.IrisRefraction.RefractIrisUV(global::System.Numerics.Vector2.One, 1f, 1f));
                case 286: return Describe(global::YamaEngine.Rendering.IrisRefraction.ComputeCorneaNormal(global::System.Numerics.Vector2.One, global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One));
                case 287: return Describe(new global::YamaEngine.Rendering.EyeRenderingSystem().Parameters);
                case 288: return Describe(new global::YamaEngine.Rendering.EyeRenderingSystem().SpecParams);
                case 289: return Describe(global::YamaEngine.Rendering.ToneMapper.ACESFilm(global::System.Numerics.Vector3.One, 1f));
                case 290: return Describe(global::YamaEngine.Rendering.ToneMapper.Reinhard(global::System.Numerics.Vector3.One, 1f));
                case 291: return Describe(global::YamaEngine.Rendering.ToneMapper.Linear(global::System.Numerics.Vector3.One, 1f));
                case 292: return Describe(new global::YamaEngine.Rendering.VolumetricLightBeam().LightPosition);
                case 293: return Describe(new global::YamaEngine.Rendering.LightweightLightingPipeline().GodRays);
                case 294: return Describe(new global::YamaEngine.Rendering.MeshImportPipeline().LogMessages);
                case 295: new global::YamaEngine.Rendering.CameraMotionData().CalculateVelocities(1f); return "void-ok";
                case 296: return Describe(new global::YamaEngine.Rendering.CameraMotionData().EstimateMaxScreenVelocity(1, 1f));
                case 297: return Describe(new global::YamaEngine.Rendering.CameraMotionData().AngularVelocity);
                case 298: return Describe(new global::YamaEngine.Rendering.CameraMotionData().LinearVelocity);
                case 299: return Describe(new global::YamaEngine.Rendering.ResolutionRegion().ContainsPoint(1f, 1f));
                case 300: return Describe(new global::YamaEngine.Rendering.ResolutionRegion().GetWeight(1f, 1f));
                case 301: return Describe(new global::YamaEngine.Rendering.MultiResolutionRenderer().Width);
                case 302: return Describe(new global::YamaEngine.Rendering.MultiResolutionRenderer().Height);
                case 303: return Describe(new global::YamaEngine.Rendering.RenderGapReport().Summary());
                case 304: return Describe(new global::YamaEngine.Rendering.RenderGapReport().GapCount);
                case 305: return Describe(new global::YamaEngine.Rendering.HZBBuilder().MipLevels);
                case 306: return Describe(new global::YamaEngine.Rendering.PhysicalPageAllocation().IsFree);
                case 307: return Describe(new global::YamaEngine.Rendering.VSMPageTable().MaxPhysicalPages);
                case 308: return Describe(global::YamaEngine.Rendering.ToneMappingFunctions.ACESFit(global::System.Numerics.Vector3.One));
                case 309: return Describe(global::YamaEngine.Rendering.ToneMappingFunctions.ACESFilmic(global::System.Numerics.Vector3.One));
                case 310: return Describe(global::YamaEngine.Rendering.ToneMappingFunctions.Reinhard(global::System.Numerics.Vector3.One));
                case 311: return Describe(global::YamaEngine.Rendering.ToneMappingFunctions.ReinhardExtended(global::System.Numerics.Vector3.One, 1f));
                case 312: return Describe(global::YamaEngine.Rendering.ToneMappingFunctions.Hable(global::System.Numerics.Vector3.One));
                case 313: return Describe(global::YamaEngine.Rendering.ToneMappingFunctions.AgX(global::System.Numerics.Vector3.One));
                case 314: return Describe(global::YamaEngine.Rendering.ToneMappingFunctions.UEFourToneMap(global::System.Numerics.Vector3.One));
                case 315: return Describe(new global::YamaEngine.Rendering.ToneMappingStack().Config);
                case 316: return Describe(new global::YamaEngine.Rendering.ToneMappingStack().AverageLuminance);
                case 317: new global::YamaEngine.Rendering.VolumetricCloudConfig().ApplyPreset(default(global::YamaEngine.Rendering.CloudPreset)); return "void-ok";
                case 318: return Describe(new global::YamaEngine.Rendering.CloudSimulation().SampleCloudDensity(global::System.Numerics.Vector3.One));
                case 319: return Describe(new global::YamaEngine.Rendering.CloudSimulation().RenderCloud(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One, 1f, global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One));
                case 320: new global::YamaEngine.Rendering.RippleSimulation().AddImpulse(global::System.Numerics.Vector2.One, 1f, 1f); return "void-ok";
                case 321: new global::YamaEngine.Rendering.RippleSimulation().Dispose(); return "void-ok";
                case 322: return Describe(new global::YamaEngine.Rendering.SplashParticleGenerator().DetectAndEmit(default(global::YamaEngine.Rendering.WaterInteractionComponent), 1f, 1f, 1f));
                case 323: new global::YamaEngine.Rendering.SplashParticleGenerator().Update(1f, global::System.Numerics.Vector3.One, global::System.Numerics.Matrix4x4.Identity, global::System.Numerics.Matrix4x4.Identity); return "void-ok";
                case 324: new global::YamaEngine.Rendering.FoamSimulation().Dispose(); return "void-ok";
                case 325: new global::YamaEngine.Rendering.WetnessMap().AddWetSpot(global::System.Numerics.Vector2.One, 1f); return "void-ok";
                case 326: new global::YamaEngine.Rendering.WetnessMap().Dispose(); return "void-ok";
                case 327: new global::YamaEngine.Rendering.WaterBodyInteraction(default(global::YamaEngine.Rendering.WaterBodyType)).ApplyDefaults(); return "void-ok";
                case 328: return Describe(new global::YamaEngine.Rendering.WaterBodyInteraction(default(global::YamaEngine.Rendering.WaterBodyType)).FlowVector);
                case 329: return Describe(new global::YamaEngine.Rendering.WaterInteractionSystem().Name);
                case 330: new global::YamaEngine.Runtime.AsyncComputeManager().Start(); return "void-ok";
                case 331: new global::YamaEngine.Runtime.AsyncComputeManager().Stop(); return "void-ok";
                case 332: return Describe(new global::YamaEngine.Runtime.AsyncComputeManager().GetStats());
                case 333: new global::YamaEngine.Runtime.AsyncComputeManager().Dispose(); return "void-ok";
                case 334: return Describe(new global::YamaEngine.Runtime.ComputeTask().ShaderName);
                case 335: return Describe(new global::YamaEngine.Runtime.ComputeTask().ThreadGroupsX);
                case 336: new global::YamaEngine.UI.ColorRamp().AddStop(1f, global::System.Numerics.Vector4.One); return "void-ok";
                case 337: return Describe(new global::YamaEngine.UI.ColorRamp().Sample(1f));
                case 338: new global::YamaEngine.UI.CPUParticles2D().Update(1f); return "void-ok";
                case 339: new global::YamaEngine.UI.CPUParticles2D().Restart(); return "void-ok";
                case 340: return Describe(new global::YamaEngine.UI.ColorRamp().StopCount);
                case 341: return Describe(new global::YamaEngine.UI.CPUParticles2D().OneShot);
                case 342: new global::YamaEngine.UI.ParallaxBackground().UpdateScroll(); return "void-ok";
                case 343: return Describe(new global::YamaEngine.UI.ParallaxBackground().Layer);
                case 344: return Describe(new global::YamaEngine.UI.ParallaxBackground().Camera);
                case 345: new global::YamaEngine.UI.RigidBody2D().ApplyImpulse(global::System.Numerics.Vector2.One); return "void-ok";
                case 346: new global::YamaEngine.UI.RigidBody2D().ApplyImpulseAtOffset(global::System.Numerics.Vector2.One, global::System.Numerics.Vector2.One); return "void-ok";
                case 347: new global::YamaEngine.UI.RigidBody2D().ApplyTorque(1f, 1f); return "void-ok";
                case 348: new global::YamaEngine.UI.RigidBody2D().ApplyAngularImpulse(1f); return "void-ok";
                case 349: new global::YamaEngine.UI.RigidBody2D().IntegrateRotation(1f); return "void-ok";
                case 350: new global::YamaEngine.UI.RigidBody2D().ApplyForce(global::System.Numerics.Vector2.One, 1f); return "void-ok";
                case 351: new global::YamaEngine.UI.RigidBody2D().IntegrateGravity(global::System.Numerics.Vector2.One, 1f); return "void-ok";
                case 352: new global::YamaEngine.UI.RigidBody2D().IntegratePosition(1f); return "void-ok";
                case 353: new global::YamaEngine.UI.RigidBody2D().ResolveBounce(global::System.Numerics.Vector2.One); return "void-ok";
                case 354: return Describe(new global::YamaEngine.UI.RigidBody2D().UpdateSleep());
                case 355: new global::YamaEngine.UI.RigidBodyWorld().Step(1f); return "void-ok";
                case 356: return Describe(new global::YamaEngine.UI.RigidBody2D().LinearVelocity);
                case 357: return Describe(new global::YamaEngine.UI.TextBox().DisplayText);
                case 358: new global::YamaEngine.UI.AutoTileRules().AddCandidate(1, default(global::YamaEngine.UI.TileNeighbor)); return "void-ok";
                case 359: return Describe(new global::YamaEngine.UI.AutoTileCandidate().TileId);
                case 360: return Describe(new global::YamaEngine.UI.AutoTileCandidate().TemplateMask);
                case 361: new global::YamaEngine.UI.WidgetTree().Clear(); return "void-ok";
                case 362: new global::YamaEngine.UI.WidgetTree().MarkLayoutDirty(); return "void-ok";
                case 363: return Describe(new global::YamaEngine.UI.WidgetTree().GetSortedRoots());
                case 364: return Describe(new global::YamaEngine.UI.WidgetTree().GetTotalWidgetCount());
                case 365: return Describe(new global::YamaEngine.UI.WidgetTree().FindWidgetByName("{}"));
                case 366: new global::YamaEngine.UI.WidgetTree().UpdateLayout(); return "void-ok";
                case 367: return Describe(new global::YamaEngine.UI.HitTestResult().IsValid);
                case 368: return Describe(new global::YamaEngine.UI.WidgetTree().Roots);
                default: return null;
            }
        }

        public static string[] ExecuteAll()
        {
            var r = new string[369];
            for (int i = 0; i < Count; i++) r[i] = Execute(i) ?? "null";
            return r;
        }

        public static string[] ExecuteDomain(string domain)
        {
            var acc = new List<string>();
            if (domain == null) return acc.ToArray();
            for (int i = 0; i < Count; i++)
                if (string.Equals(_domains[i], domain, StringComparison.Ordinal))
                    acc.Add(Execute(i) ?? "null");
            return acc.ToArray();
        }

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

        public static bool Verify(out string reason)
        {
            reason = "";
            if (_names.Length != Count || _kinds.Length != Count || _domains.Length != Count)
            { reason = "平行数组长度不一致"; return false; }
            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < Count; i++)
            {
                if (!seen.Add(_names[i])) { reason = "第 " + i.ToString() + " 项名称重复"; return false; }
                if (_kinds[i] != "sm" && _kinds[i] != "im" && _kinds[i] != "ip")
                { reason = "第 " + i.ToString() + " 项方式非法"; return false; }
            }
            return true;
        }

        public static string Diagnostics()
        {
            var k = KindCounts();
            return "deep-entries=" + Count.ToString() + " sm=" + k.GetValueOrDefault("sm").ToString() +
                   " im=" + k.GetValueOrDefault("im").ToString() +
                   " ip=" + k.GetValueOrDefault("ip").ToString() +
                   " domains=" + DomainCounts().Count.ToString() +
                   " executions=" + _executions.ToString();
        }
    }
}

