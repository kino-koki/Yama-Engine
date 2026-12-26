// 由 scripts/gen_runtime_deep.py 生成；清单 docs/subsystem_execution_deep_manifest.json
// 深度执行层：静态方法 / 实例方法 / 实例属性，均为真实执行而非 typeof 登记。
// 异常转为结构化诊断（ERR:<类型>:<消息>）返回，由门禁以 ::error:: 工作流命令上报注解；
// 不把异常伪装成成功：TestDeepNoDiagnostics 断言 ERR 条目必须为 0。
using System;
using System.Collections.Generic;

namespace YamaEngine.Runtime
{
    /// <summary>深度执行层：把执行计划 1 未覆盖的登记面文件接入真实方法执行。</summary>
    public static class SubsystemExecutionDeep
    {
        public const int Count = 371;
        public const int ProbeFrom = 333;
        public const int ProbeTo = 334;
        public const string ProbeKind = "";

        private static int _executions;
        public static int Executions => _executions;

        private static readonly string[] _names = new string[]
        {
            "YamaEngine.AI.ForgettingCurve.Retention#0",
            "YamaEngine.AI.ForgettingCurve.Reinforce#1",
            "YamaEngine.AI.EnhancedPerceptionTarget.SyncFromActor#2",
            "YamaEngine.AI.AABBOcclusionChecker.AddBox#3",
            "YamaEngine.AI.AABBOcclusionChecker.IsOccluded#4",
            "YamaEngine.AI.PerceptionFilter.HearingStrength#5",
            "YamaEngine.AI.EnhancedSightSense.Update#6",
            "YamaEngine.AI.EnhancedSightSense.DebugDraw#7",
            "YamaEngine.AI.EnhancedHearingSense.Update#8",
            "YamaEngine.AI.EnhancedHearingSense.DebugDraw#9",
            "YamaEngine.AI.EnhancedSmellSense.DropScent#10",
            "YamaEngine.AI.EnhancedSmellSense.Update#11",
            "YamaEngine.AI.LLMConfigFactory.Qwen#0",
            "YamaEngine.AI.LLMConfigFactory.Ernie#1",
            "YamaEngine.AI.LLMConfigFactory.FromEnvironment#2",
            "YamaEngine.Animation.AnimationRetargeter.Initialize#0",
            "YamaEngine.Animation.AnimationRetargeter.RetargetIKTarget#1",
            "YamaEngine.Animation.AnimationRetargeter.RetargetPosition#2",
            "YamaEngine.Animation.AnimationRetargeter.GetBoneMapping#3",
            "YamaEngine.Animation.AnimationRetargeter.GetBoneMapping#4",
            "YamaEngine.Animation.AnimationRetargeter.GetUnmappedSourceBones#5",
            "YamaEngine.Animation.AnimationRetargeter.GetUnmappedTargetBones#6",
            "YamaEngine.Animation.BoneMappingReal.SourceBoneIndex#7",
            "YamaEngine.Animation.BoneMappingReal.TargetBoneIndex#8",
            "YamaEngine.Animation.BlendSpaces.BlendSpaceSample3D.Clip#0",
            "YamaEngine.Animation.BlendSpaces.BlendSpaceSample3D.Position#1",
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
            "YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance.SetParameter#0",
            "YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance.Trigger#1",
            "YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance.ReadInput#2",
            "YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance.Eval#3",
            "YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance.IsTriggered#4",
            "YamaEngine.Audio.MetaSounds.MetaSoundVoice.ReadSamples#5",
            "YamaEngine.Audio.MetaSounds.MetaSoundVoice.RenderInto#6",
            "YamaEngine.Audio.MetaSounds.MetaSoundVoice.RenderToClip#7",
            "YamaEngine.Build.AdvancedCodeHealthAnalyzer.AnalyzeText#0",
            "YamaEngine.Build.AdvancedBuildValidationPipeline.RequireSetting#1",
            "YamaEngine.Build.BuildValidationReport.Success#2",
            "YamaEngine.Build.BuildConfiguration.IconPath#0",
            "YamaEngine.Build.BuildTaskProfile.ThreadId#0",
            "YamaEngine.Build.BuildTaskProfile.StartTimeUtc#1",
            "YamaEngine.Build.DeployConfig.Port#0",
            "YamaEngine.Build.DeployConfig.Username#1",
            "YamaEngine.Build.HotUpdateConfig.VerifyKey#0",
            "YamaEngine.Build.PatchFileEntry.ChangeType#1",
            "YamaEngine.Build.PackageConfig.IconPath#0",
            "YamaEngine.Build.PackageConfig.CrashReportEndpoint#1",
            "YamaEngine.Cel2D.CelAnimationStateMachine2D.BindSprite#0",
            "YamaEngine.Cel2D.CelAnimationStateMachine2D.Enter#1",
            "YamaEngine.Cel2D.CelAnimationStateMachine2D.Update#2",
            "YamaEngine.Cel2D.CelAnimationStateMachine2D.Fire#3",
            "YamaEngine.Cel2D.CelAnimTransition2D.TriggerKey#4",
            "YamaEngine.Character.CharacterDNAExtensions.ComputeDifference#0",
            "YamaEngine.Character.CharacterDNAExtensions.DeepClone#1",
            "YamaEngine.Character.DnaPresetLibrary.ApplyPreset#2",
            "YamaEngine.Character.DnaPreset.Instantiate#3",
            "YamaEngine.Character.DnaMorphMapping.Invert#4",
            "YamaEngine.Character.DnaMorphMapping.Offset#5",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.NewDocument#0",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.SaveCurrentDocument#1",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.SaveAllDocuments#2",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.RequestCompletion#3",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.HideCompletion#4",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.RequestSignatureHelp#5",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.HideSignatureHelp#6",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.RefreshDiagnostics#7",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.RefreshBreakpoints#8",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.FormatDocument#9",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.GetFoldRanges#10",
            "YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.FindAll#11",
            "YamaEngine.CodeEditing.YamaDebugViewModel.ApplyCameraPose#0",
            "YamaEngine.CodeEditing.YamaDebugViewModel.ApplyInspectorNodeCount#1",
            "YamaEngine.CodeEditing.YamaDebugViewModel.DebugStateText#2",
            "YamaEngine.CodeEditing.YamaDebugViewModel.IsPaused#3",
            "YamaEngine.Diagnostics.ProjectDiagnosticsOptions.Assets#0",
            "YamaEngine.Diagnostics.ProjectDiagnosticsReport.Success#1",
            "YamaEngine.ECS.ArchetypeGraph.Dispose#0",
            "YamaEngine.ECS.ArchetypeGraph.ToDebugString#1",
            "YamaEngine.ECS.ArchetypeGraph.NodeCount#2",
            "YamaEngine.ECS.ArchetypeGraph.AddEdgeCount#3",
            "YamaEngine.ECS.ChunkIteratorExtensions.ToChunkArray#0",
            "YamaEngine.ECS.ChunkIteratorExtensions.WithIndex#1",
            "YamaEngine.ECS.SchedulerStats.ToString#0",
            "YamaEngine.ECS.SchedulerStats.TotalSystemUpdates#1",
            "YamaEngine.ECS.SchedulerStats.TotalErrors#2",
            "YamaEngine.Editor.LevelEditor.PrefabInstance.AddOverride#0",
            "YamaEngine.Editor.LevelEditor.PrefabInstance.RemoveOverride#1",
            "YamaEngine.Editor.LevelEditor.PrefabInstance.GetOverriddenPaths#2",
            "YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator.RegisterInstance#3",
            "YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator.GetInstances#4",
            "YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator.PropagateChanges#5",
            "YamaEngine.Editor.LevelEditor.PrefabVariant.MarkObjectAdded#6",
            "YamaEngine.Editor.LevelEditor.PrefabVariant.MarkObjectRemoved#7",
            "YamaEngine.Editor.LevelEditor.PrefabWorkflowManager.CreateVariantFromInstance#8",
            "YamaEngine.Editor.LevelEditor.PrefabInstance.IsNested#9",
            "YamaEngine.Editor.LevelEditor.PrefabInstance.IsLoadedInScene#10",
            "YamaEngine.EngineApplication.Dispose#0",
            "YamaEngine.EngineApplication.AssetDatabase#1",
            "YamaEngine.EngineApplication.Config#2",
            "YamaEngine.GameFramework.GameObjectPool.Get#0",
            "YamaEngine.GameFramework.GameObjectPool.Release#1",
            "YamaEngine.GameFramework.GameObjectPool.ClearAvailable#2",
            "YamaEngine.GameFramework.GameObjectPool.AvailableCount#3",
            "YamaEngine.GameFramework.GameObjectPool.LeasedCount#4",
            "YamaEngine.GameFramework.PackedScene.Name#0",
            "YamaEngine.GameFramework.PackedScene.ChildCount#1",
            "YamaEngine.Gameplay.AchievementDef.Hidden#0",
            "YamaEngine.Gameplay.DialogueCondition.Evaluate#0",
            "YamaEngine.Gameplay.DialogueSpeaker.GetLocalizedDisplayName#1",
            "YamaEngine.Gameplay.DialogueChoice.GetLocalizedText#2",
            "YamaEngine.Gameplay.DialogueNode.GetLocalizedText#3",
            "YamaEngine.Gameplay.DialogueGraph.AddNode#4",
            "YamaEngine.Gameplay.DialogueGraph.AddSpeaker#5",
            "YamaEngine.Gameplay.DialogueGraph.Validate#6",
            "YamaEngine.Gameplay.DialogueHistory.Add#7",
            "YamaEngine.Gameplay.DialogueHistory.Clear#8",
            "YamaEngine.Gameplay.DialogueHistory.ExportText#9",
            "YamaEngine.Gameplay.DialogueSystem.RegisterGraph#10",
            "YamaEngine.Gameplay.DialogueSystem.SetVariable#11",
            "YamaEngine.Localization.FontConfig.FallbackFont#0",
            "YamaEngine.Localization.LocalizationBuildReport.ToString#0",
            "YamaEngine.Localization.LocalizationBuildConfig.TargetLocales#1",
            "YamaEngine.Localization.LocalizationBuildPipeline.CurrentReport#2",
            "YamaEngine.Modeling.UVUnwrapper.ProjectPlanar#0",
            "YamaEngine.Modeling.UVUnwrapper.ProjectBox#1",
            "YamaEngine.Modeling.UVUnwrapper.ProjectSpherical#2",
            "YamaEngine.Modeling.UVUnwrapper.MarkSeamBySharpAngle#3",
            "YamaEngine.Modeling.MeshChart.VertexSet#4",
            "YamaEngine.Modeling.MeshChart.VertexList#5",
            "YamaEngine.NPC.NpcDecisionSystem.OnCreate#0",
            "YamaEngine.NPC.NpcDecisionSystem.OnDestroy#1",
            "YamaEngine.NPC.NpcDecisionSystem.OnUpdate#2",
            "YamaEngine.NPC.NpcDecisionSystem.RegisterNpc#3",
            "YamaEngine.NPC.NpcDecisionSystem.NpcCount#4",
            "YamaEngine.NPC.Runtime.NpcCharacterHost.DescribePersona#0",
            "YamaEngine.NPC.Runtime.NpcCharacterHost.ReadValence#1",
            "YamaEngine.NPC.Runtime.NpcCharacterHost.ReadRelationship#2",
            "YamaEngine.NPC.Runtime.NpcCharacterHost.RecallSummary#3",
            "YamaEngine.NPC.Runtime.NpcCharacterHost.OnReflect#4",
            "YamaEngine.NPC.Runtime.NpcBrainExecutor.Bind#5",
            "YamaEngine.NPC.Runtime.NpcBrainExecutor.Apply#6",
            "YamaEngine.NPC.Runtime.NpcBrainExecutor.Stop#7",
            "YamaEngine.NPC.Runtime.NpcRtStraightPathSource.FindPath#0",
            "YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.WaypointCount#1",
            "YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.ReplanCount#2",
            "YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.CurrentWaypoint#3",
            "YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.SetDestination#4",
            "YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.Tick#5",
            "YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.Cancel#6",
            "YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.Capture#7",
            "YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.Restore#8",
            "YamaEngine.Network.ObjectInterpolator.AddSample#0",
            "YamaEngine.Network.ObjectInterpolator.GetInterpolatedValue#1",
            "YamaEngine.Network.ObjectInterpolator.Clear#2",
            "YamaEngine.Network.ObjectInterpolator.GetStatistics#3",
            "YamaEngine.Network.ObjectInterpolator.Dispose#4",
            "YamaEngine.Network.NetworkInterpolator.GetInterpolatedValue#5",
            "YamaEngine.Network.NetworkInterpolator.Dispose#6",
            "YamaEngine.Network.ObjectInterpolator.ObjectId#7",
            "YamaEngine.Network.ObjectInterpolator.Config#8",
            "YamaEngine.Network.RPCDispatcherReal.TotalCallsSent#0",
            "YamaEngine.Network.RPCDispatcherReal.TotalCallsReceived#1",
            "YamaEngine.Network.NetworkSessionManager.LeaveRoom#0",
            "YamaEngine.Network.NetworkSessionManager.Heartbeat#1",
            "YamaEngine.Network.NetworkSessionManager.Update#2",
            "YamaEngine.Network.NetworkSessionManager.GetPlayerId#3",
            "YamaEngine.Network.NetworkSessionManager.GetConnectionId#4",
            "YamaEngine.Network.NetworkSessionManager.Dispose#5",
            "YamaEngine.Network.NetworkSessionManager.OnlinePlayerCount#6",
            "YamaEngine.Particles.FlowVFXParameterStore.RegisterSystemParameter#0",
            "YamaEngine.Particles.FlowVFXParameterStore.RegisterEmitterParameter#1",
            "YamaEngine.Particles.FlowVFXParameterStore.RegisterModuleParameter#2",
            "YamaEngine.Particles.FlowVFXParameterStore.GetSystemParameter#3",
            "YamaEngine.Particles.FlowVFXParameterStore.SetFloat#4",
            "YamaEngine.Particles.FlowVFXParameterStore.SetVector3#5",
            "YamaEngine.Particles.FlowVFXParameterStore.SetColor#6",
            "YamaEngine.Particles.FlowVFXParameterStore.MarkDirty#7",
            "YamaEngine.Particles.FlowVFXParameterStore.MarkAllDirty#8",
            "YamaEngine.Particles.FlowVFXParameterStore.AddBinding#9",
            "YamaEngine.Particles.FlowVFXParameterStore.GetConstantBuffer#10",
            "YamaEngine.Particles.FlowVFXParameterStore.Dispose#11",
            "YamaEngine.Physics.ClothSimulationSystem.AddConstraint#0",
            "YamaEngine.Physics.ClothSimulationSystem.PinParticle#1",
            "YamaEngine.Physics.ClothSimulationSystem.UnpinParticle#2",
            "YamaEngine.Physics.ClothSimulationSystem.Step#3",
            "YamaEngine.Physics.ClothSimulationSystem.GetPositions#4",
            "YamaEngine.Physics.ClothSimulationSystem.GetTornConstraintCount#5",
            "YamaEngine.Physics.ClothSimulationSystem.ApplyForce#6",
            "YamaEngine.Physics.ClothSimulationSystem.BoundaryMin#7",
            "YamaEngine.Physics.ClothSimulationSystem.BoundaryMax#8",
            "YamaEngine.Physics.DebugColors.ForBodyState#0",
            "YamaEngine.Physics.DebugColors.ForCollisionSeverity#1",
            "YamaEngine.Physics.PhysicsDebugger.CompareSnapshots#2",
            "YamaEngine.Physics.DebugDrawConfig.Clone#3",
            "YamaEngine.Physics.PhysicsDebugger.Dispose#4",
            "YamaEngine.Physics.PhysicsDebugger.BeginFrame#5",
            "YamaEngine.Physics.PhysicsDebugger.EndFrame#6",
            "YamaEngine.Physics.PhysicsDebugger.UpdateTime#7",
            "YamaEngine.Physics.PhysicsDebugger.DrawAxes#8",
            "YamaEngine.Physics.PhysicsDebugger.ClearPersistent#9",
            "YamaEngine.Physics.PhysicsDebugger.LogWarning#10",
            "YamaEngine.Physics.PhysicsDebugger.SetWarningLifetime#11",
            "YamaEngine.Physics.EnhancedPhysicsBody.ApplyImpulse#0",
            "YamaEngine.Physics.PhysicsEngineEnhanced.Step#1",
            "YamaEngine.Physics.PhysicsEngineEnhanced.Raycast#2",
            "YamaEngine.Physics.PhysicsEngineEnhanced.SphereCast#3",
            "YamaEngine.Physics.PhysicsEngineEnhanced.GenerateDebugLines#4",
            "YamaEngine.Physics.EnhancedPhysicsBody.IsStatic#5",
            "YamaEngine.Physics.EnhancedPhysicsBody.IsKinematic#6",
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
            "YamaEngine.Physics.UnityFixedJoint.Create#0",
            "YamaEngine.PluginSystem.PatchContext.SetReturnValue#0",
            "YamaEngine.PluginSystem.PatchContext.SetArgument#1",
            "YamaEngine.PluginSystem.PatchContext.ReturnValue#2",
            "YamaEngine.PluginSystem.PatchContext.Instance#3",
            "YamaEngine.PluginSystem.MarketPluginInfo.DownloadSize#0",
            "YamaEngine.PluginSystem.MarketPluginInfo.DownloadCount#1",
            "YamaEngine.Reality.ContactFriction.InsideCone#0",
            "YamaEngine.Reality.YrFluidRigid.SurfaceVelocity#0",
            "YamaEngine.Reality.YrShapeMatch.Solve#0",
            "YamaEngine.Reality.YrShapeMatch.Count#1",
            "YamaEngine.Reality.YrVolumeConstraint.Volume#0",
            "YamaEngine.Reality.YrVolumeConstraint.TotalVolume#1",
            "YamaEngine.Reality.YrVolumeConstraint.Gradients#2",
            "YamaEngine.Reality.YrVolumeConstraint.TetrahedronCount#3",
            "YamaEngine.Reality.YrVolumeConstraint.Compliance#4",
            "YamaEngine.Rendering.DOFProcessorConfig.ComputeCoCPhysical#0",
            "YamaEngine.Rendering.DOFProcessorConfig.ComputeCoCSmoothstep#1",
            "YamaEngine.Rendering.IrisRefraction.RefractIrisUV#0",
            "YamaEngine.Rendering.IrisRefraction.ComputeCorneaNormal#1",
            "YamaEngine.Rendering.LightweightLightingConfig.AutoDetect#0",
            "YamaEngine.Rendering.ToneMapper.ACESFilm#1",
            "YamaEngine.Rendering.ToneMapper.Reinhard#2",
            "YamaEngine.Rendering.ToneMapper.Linear#3",
            "YamaEngine.Rendering.LUTColorGrading.UpdateLUT#4",
            "YamaEngine.Rendering.LUTColorGrading.SampleLUT#5",
            "YamaEngine.Rendering.LUTColorGrading.LoadPreset#6",
            "YamaEngine.Rendering.VolumetricLightBeam.ComputeBeamContribution#7",
            "YamaEngine.Rendering.AtmosphericScatteringApprox.ComputeSkyColor#8",
            "YamaEngine.Rendering.AtmosphericScatteringApprox.ComputeFogColor#9",
            "YamaEngine.Rendering.LightweightBloom.Composite#10",
            "YamaEngine.Rendering.LightweightLightingPipeline.EstimateCostMS#11",
            "YamaEngine.Rendering.CameraMotionData.CalculateVelocities#0",
            "YamaEngine.Rendering.CameraMotionData.EstimateMaxScreenVelocity#1",
            "YamaEngine.Rendering.CameraMotionData.AngularVelocity#2",
            "YamaEngine.Rendering.CameraMotionData.LinearVelocity#3",
            "YamaEngine.Rendering.ResolutionRegion.ContainsPoint#0",
            "YamaEngine.Rendering.ResolutionRegion.GetWeight#1",
            "YamaEngine.Rendering.RenderGapReport.Summary#0",
            "YamaEngine.Rendering.RenderGapReport.GapCount#1",
            "YamaEngine.Rendering.HZBBuilder.Build#0",
            "YamaEngine.Rendering.HZBBuilder.SampleDepth#1",
            "YamaEngine.Rendering.FSR2Upscaler.ResetHistory#2",
            "YamaEngine.Rendering.HZBBuilder.MipLevels#3",
            "YamaEngine.Rendering.VSMPageTable.RequestPage#0",
            "YamaEngine.Rendering.VSMPageTable.MarkPageResident#1",
            "YamaEngine.Rendering.VSMPageTable.MarkPageDirty#2",
            "YamaEngine.Rendering.VSMPageTable.MarkAllDirty#3",
            "YamaEngine.Rendering.VSMPageTable.FindPhysicalPage#4",
            "YamaEngine.Rendering.VSMPageTable.GetPagesNeedingRasterization#5",
            "YamaEngine.Rendering.VSMPageTable.GetClippedRangeUV#6",
            "YamaEngine.Rendering.VisibilityCache.BeginFrame#7",
            "YamaEngine.Rendering.VisibilityCache.IsPageCached#8",
            "YamaEngine.Rendering.VisibilityCache.EndFrame#9",
            "YamaEngine.Rendering.VisibilityCache.GetHitRate#10",
            "YamaEngine.Rendering.PageStreaming.EnqueueRequest#11",
            "YamaEngine.Rendering.ToneMappingFunctions.ACESFit#0",
            "YamaEngine.Rendering.ToneMappingFunctions.ACESFilmic#1",
            "YamaEngine.Rendering.ToneMappingFunctions.Reinhard#2",
            "YamaEngine.Rendering.ToneMappingFunctions.ReinhardExtended#3",
            "YamaEngine.Rendering.ToneMappingFunctions.Hable#4",
            "YamaEngine.Rendering.ToneMappingFunctions.AgX#5",
            "YamaEngine.Rendering.ToneMappingFunctions.UEFourToneMap#6",
            "YamaEngine.Rendering.CloudDensitySampler.FBM#0",
            "YamaEngine.Rendering.VolumetricCloudConfig.ApplyPreset#1",
            "YamaEngine.Rendering.CloudSimulation.SampleCloudDensity#0",
            "YamaEngine.Rendering.CloudSimulation.RenderCloud#1",
            "YamaEngine.Rendering.WaterBodyInteraction.ApplyDefaults#0",
            "YamaEngine.Rendering.WaterBodyInteraction.FlowVector#1",
            "YamaEngine.Runtime.AsyncComputeManager.Start#0",
            "YamaEngine.Runtime.AsyncComputeManager.Stop#1",
            "YamaEngine.Runtime.AsyncComputeManager.GetStats#2",
            "YamaEngine.Runtime.AsyncComputeManager.Dispose#3",
            "YamaEngine.Runtime.AsyncComputeManager.ComputeQueue#4",
            "YamaEngine.Runtime.AsyncComputeManager.GraphScheduler#5",
            "YamaEngine.Testing.AdvancedAutomationRunner.Run#0",
            "YamaEngine.UI.ColorRamp.AddStop#0",
            "YamaEngine.UI.ColorRamp.Sample#1",
            "YamaEngine.UI.CPUParticles2D.GetParticles#2",
            "YamaEngine.UI.CPUParticles2D.Update#3",
            "YamaEngine.UI.CPUParticles2D.Restart#4",
            "YamaEngine.UI.ColorRamp.StopCount#5",
            "YamaEngine.UI.CPUParticles2D.OneShot#6",
            "YamaEngine.UI.EcsUIBridge.Dispose#0",
            "YamaEngine.UI.EcsUIBridge.Update#1",
            "YamaEngine.UI.EcsUIBridge.Tick#2",
            "YamaEngine.UI.EcsUIBridge.GetCanvas#3",
            "YamaEngine.UI.EcsUIBridge.Cleanup#4",
            "YamaEngine.UI.ParallaxBackground.PredictScreenOffset#0",
            "YamaEngine.UI.ParallaxBackground.UpdateScroll#1",
            "YamaEngine.UI.ParallaxBackground.Layer#2",
            "YamaEngine.UI.ParallaxBackground.Camera#3",
            "YamaEngine.UI.RigidBodyWorld.AddBody#0",
            "YamaEngine.UI.RigidBodyWorld.Step#1",
            "YamaEngine.UI.RigidBodyWorld.BodyCount#2",
            "YamaEngine.UI.RigidBodyWorld.StaticCount#3",
            "YamaEngine.UI.TextBox.DisplayText#0",
            "YamaEngine.UI.TileMapAutotileExtensions.SetAutoTileRules#0",
            "YamaEngine.UI.TileMapAutotileExtensions.GetAutoTileRules#1",
            "YamaEngine.UI.TileMapAutotileExtensions.ClearAutoTileRules#2",
            "YamaEngine.UI.AutoTileRules.AddCandidate#3",
            "YamaEngine.UI.AutoTileRules.PickTileForMask#4",
            "YamaEngine.UI.AutoTileCandidate.TileId#5",
            "YamaEngine.UI.AutoTileCandidate.TemplateMask#6",
            "YamaEngine.UI.WidgetTree.Clear#0",
            "YamaEngine.UI.WidgetTree.MarkLayoutDirty#1",
            "YamaEngine.UI.WidgetTree.GetSortedRoots#2",
            "YamaEngine.UI.WidgetTree.GetTotalWidgetCount#3",
            "YamaEngine.UI.WidgetTree.FindWidgetByName#4",
            "YamaEngine.UI.WidgetTree.UpdateLayout#5",
            "YamaEngine.UI.WidgetSystem.Initialize#6",
            "YamaEngine.UI.WidgetSystem.CreateCanvas#7",
            "YamaEngine.UI.WidgetSystem.RemoveCanvas#8",
            "YamaEngine.UI.WidgetSystem.GetCanvases#9",
            "YamaEngine.UI.WidgetSystem.FocusNextWidget#10",
            "YamaEngine.UI.WidgetSystem.FocusPreviousWidget#11",
        };
        private static readonly string[] _kinds = new string[]
        {
            "sm",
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
            "sm",
            "sm",
            "sm",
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
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "sm",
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
            "im",
            "im",
            "im",
            "im",
            "ip",
            "sm",
            "sm",
            "sm",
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
            "ip",
            "ip",
            "im",
            "im",
            "ip",
            "ip",
            "sm",
            "sm",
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
            "ip",
            "im",
            "im",
            "im",
            "ip",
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
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "im",
            "ip",
            "ip",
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
            "im",
            "im",
            "im",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "sm",
            "sm",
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
            "im",
            "im",
            "ip",
            "ip",
            "ip",
            "ip",
            "sm",
            "sm",
            "im",
            "ip",
            "im",
            "im",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "sm",
            "sm",
            "sm",
            "sm",
            "sm",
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
            "ip",
            "ip",
            "im",
            "im",
            "im",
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
            "sm",
            "sm",
            "sm",
            "sm",
            "sm",
            "sm",
            "sm",
            "sm",
            "im",
            "im",
            "im",
            "im",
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
            "ip",
            "ip",
            "im",
            "im",
            "im",
            "im",
            "im",
            "sm",
            "im",
            "ip",
            "ip",
            "im",
            "im",
            "ip",
            "ip",
            "ip",
            "sm",
            "sm",
            "sm",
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
            "Cel2D",
            "Character",
            "Character",
            "Character",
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
            "Root",
            "GameFramework",
            "GameFramework",
            "GameFramework",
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
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Gameplay",
            "Localization",
            "Localization",
            "Localization",
            "Localization",
            "Modeling",
            "Modeling",
            "Modeling",
            "Modeling",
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
            "Physics",
            "Physics",
            "Physics",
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
            "Rendering",
            "Rendering",
            "Runtime",
            "Runtime",
            "Runtime",
            "Runtime",
            "Runtime",
            "Runtime",
            "Testing",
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

        /// <summary>按下标真实执行一个条目；越界返回 null，异常转为 ERR: 诊断。</summary>
        public static string? Execute(int index)
        {
            _executions++;
            if (index < 0 || index >= Count) return null;
            if (index < ProbeFrom || index >= ProbeTo) return "skipped";
            if (ProbeKind.Length > 0 &&
                !string.Equals(_kinds[index], ProbeKind, StringComparison.Ordinal)) return "skipped";
            try
            {
                switch (index)
                {
                    case 0: return Describe(global::YamaEngine.AI.ForgettingCurve.Retention(1f, 1f));
                    case 1: return Describe(global::YamaEngine.AI.ForgettingCurve.Reinforce(1f, 1));
                    case 2: new global::YamaEngine.AI.EnhancedPerceptionTarget(1).SyncFromActor(); return "void-ok";
                    case 3: new global::YamaEngine.AI.AABBOcclusionChecker().AddBox(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One); return "void-ok";
                    case 4: return Describe(new global::YamaEngine.AI.AABBOcclusionChecker().IsOccluded(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One));
                    case 5: return Describe(new global::YamaEngine.AI.PerceptionFilter().HearingStrength(global::System.Numerics.Vector3.One, 1f, global::System.Numerics.Vector3.One, 1f));
                    case 6: new global::YamaEngine.AI.EnhancedSightSense().Update(new global::YamaEngine.AI.EnhancedPerceptionComponent(), 1f, 1f); return "void-ok";
                    case 7: new global::YamaEngine.AI.EnhancedSightSense().DebugDraw(new global::YamaEngine.AI.EnhancedPerceptionComponent(), new global::YamaEngine.AI.PerceptionDebugDraw()); return "void-ok";
                    case 8: new global::YamaEngine.AI.EnhancedHearingSense().Update(new global::YamaEngine.AI.EnhancedPerceptionComponent(), 1f, 1f); return "void-ok";
                    case 9: new global::YamaEngine.AI.EnhancedHearingSense().DebugDraw(new global::YamaEngine.AI.EnhancedPerceptionComponent(), new global::YamaEngine.AI.PerceptionDebugDraw()); return "void-ok";
                    case 10: new global::YamaEngine.AI.EnhancedSmellSense().DropScent(1, global::System.Numerics.Vector3.One, 1f); return "void-ok";
                    case 11: new global::YamaEngine.AI.EnhancedSmellSense().Update(new global::YamaEngine.AI.EnhancedPerceptionComponent(), 1f, 1f); return "void-ok";
                    case 12: return Describe(global::YamaEngine.AI.LLMConfigFactory.Qwen("{}", "{}"));
                    case 13: return Describe(global::YamaEngine.AI.LLMConfigFactory.Ernie("{}", "{}", "{}"));
                    case 14: return Describe(global::YamaEngine.AI.LLMConfigFactory.FromEnvironment());
                    case 15: new global::YamaEngine.Animation.AnimationRetargeter().Initialize(); return "void-ok";
                    case 16: return Describe(new global::YamaEngine.Animation.AnimationRetargeter().RetargetIKTarget(global::System.Numerics.Vector3.One));
                    case 17: return Describe(new global::YamaEngine.Animation.AnimationRetargeter().RetargetPosition(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One));
                    case 18: return Describe(new global::YamaEngine.Animation.AnimationRetargeter().GetBoneMapping(1));
                    case 19: return Describe(new global::YamaEngine.Animation.AnimationRetargeter().GetBoneMapping("{}"));
                    case 20: return Describe(new global::YamaEngine.Animation.AnimationRetargeter().GetUnmappedSourceBones());
                    case 21: return Describe(new global::YamaEngine.Animation.AnimationRetargeter().GetUnmappedTargetBones());
                    case 22: return Describe(new global::YamaEngine.Animation.BoneMappingReal().SourceBoneIndex);
                    case 23: return Describe(new global::YamaEngine.Animation.BoneMappingReal().TargetBoneIndex);
                    case 24: return Describe(new global::YamaEngine.Animation.BlendSpaces.BlendSpaceSample3D(new global::YamaEngine.Animation.AnimationClip(), global::System.Numerics.Vector3.One).Clip);
                    case 25: return Describe(new global::YamaEngine.Animation.BlendSpaces.BlendSpaceSample3D(new global::YamaEngine.Animation.AnimationClip(), global::System.Numerics.Vector3.One).Position);
                    case 26: return Describe(new global::YamaEngine.Assets.Importers.AlembicImporterAdapter().Import("{}"));
                    case 27: return Describe(new global::YamaEngine.Assets.Importers.AlembicImporterAdapter().SupportedExtensions);
                    case 28: return Describe(new global::YamaEngine.Assets.Importers.AnimationImporterAdapter().Import("{}"));
                    case 29: return Describe(new global::YamaEngine.Assets.Importers.AnimationImporterAdapter().SupportedExtensions);
                    case 30: return Describe(new global::YamaEngine.Assets.Importers.PLYImporterAdapter().Import("{}"));
                    case 31: return Describe(new global::YamaEngine.Assets.Importers.PLYImporterAdapter().SupportedExtensions);
                    case 32: return Describe(new global::YamaEngine.Assets.Importers.STLImporterAdapter().Import("{}"));
                    case 33: return Describe(new global::YamaEngine.Assets.Importers.STLImporterAdapter().SupportedExtensions);
                    case 34: new global::YamaEngine.Audio.Audio3DSpatializer().SetListener(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One); return "void-ok";
                    case 35: return Describe(new global::YamaEngine.Audio.Audio3DSpatializer().CalculateDoppler(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One, 1f));
                    case 36: new global::YamaEngine.Audio.StreamingAudioManager().RegisterStreamingClip("{}", "{}", 1f, 1); return "void-ok";
                    case 37: return Describe(new global::YamaEngine.Audio.StreamingAudioManager().StreamChunk("{}", 1, 1));
                    case 38: return Describe(new global::YamaEngine.Audio.VoiceChatManager().GetNextFrame());
                    case 39: return Describe(new global::YamaEngine.Audio.AudioSourceInstance().IsFinished);
                    case 40: return Describe(new global::YamaEngine.Audio.StreamingAudioManager().ActiveStreams);
                    case 41: new global::YamaEngine.Audio.Middleware.MWDistanceCurve(default(global::YamaEngine.Audio.Middleware.MWCurveType)).AddPoint(1f, 1f); return "void-ok";
                    case 42: return Describe(new global::YamaEngine.Audio.Middleware.MWDistanceCurve(default(global::YamaEngine.Audio.Middleware.MWCurveType)).Evaluate(1f));
                    case 43: return Describe(new global::YamaEngine.Audio.Middleware.MWConeSettings().CalculateConeFactor(1f));
                    case 44: return Describe(new global::YamaEngine.Audio.Middleware.MWAudio3DProperties().CalculateVolume(1f));
                    case 45: return Describe(new global::YamaEngine.Audio.Middleware.MWAudioSound().Release());
                    case 46: return Describe(new global::YamaEngine.Audio.Middleware.MWAudioSound().EstimateMemoryUsage());
                    case 47: return Describe(new global::YamaEngine.Audio.Middleware.MWPreloadPool().HasMemoryFor(1L));
                    case 48: return Describe(new global::YamaEngine.Audio.Middleware.MWAudioSound().Looping);
                    case 49: return Describe(new global::YamaEngine.Audio.Middleware.MWAudioSound().MinLoopCount);
                    case 50: new global::YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).SetParameter("{}", 1f); return "void-ok";
                    case 51: new global::YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).Trigger(); return "void-ok";
                    case 52: return Describe(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).ReadInput(new global::YamaEngine.Audio.MetaSounds.MetaSoundNode(), 1, 1));
                    case 53: return Describe(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).Eval(new global::YamaEngine.Audio.MetaSounds.MetaSoundNode(), 1, 1));
                    case 54: return Describe(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).IsTriggered(new global::YamaEngine.Audio.MetaSounds.MetaSoundNode(), 1, 1));
                    case 55: return Describe(new global::YamaEngine.Audio.MetaSounds.MetaSoundVoice(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).ReadSamples(new float[] { 1f }, 1, 1));
                    case 56: return Describe(new global::YamaEngine.Audio.MetaSounds.MetaSoundVoice(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).RenderInto(new float[] { 1f }, 1, 1, 1));
                    case 57: return Describe(new global::YamaEngine.Audio.MetaSounds.MetaSoundVoice(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).RenderToClip(1f, 1));
                    case 58: return Describe(global::YamaEngine.Build.AdvancedCodeHealthAnalyzer.AnalyzeText("{}", "{}"));
                    case 59: return Describe(new global::YamaEngine.Build.AdvancedBuildValidationPipeline().RequireSetting("{}", "{}"));
                    case 60: return Describe(new global::YamaEngine.Build.BuildValidationReport().Success);
                    case 61: return Describe(new global::YamaEngine.Build.BuildConfiguration().IconPath);
                    case 62: return Describe(new global::YamaEngine.Build.BuildTaskProfile().ThreadId);
                    case 63: return Describe(new global::YamaEngine.Build.BuildTaskProfile().StartTimeUtc);
                    case 64: return Describe(new global::YamaEngine.Build.DeployConfig().Port);
                    case 65: return Describe(new global::YamaEngine.Build.DeployConfig().Username);
                    case 66: return Describe(new global::YamaEngine.Build.HotUpdateConfig().VerifyKey);
                    case 67: return Describe(new global::YamaEngine.Build.PatchFileEntry().ChangeType);
                    case 68: return Describe(new global::YamaEngine.Build.PackageConfig().IconPath);
                    case 69: return Describe(new global::YamaEngine.Build.PackageConfig().CrashReportEndpoint);
                    case 70: new global::YamaEngine.Cel2D.CelAnimationStateMachine2D().BindSprite(new global::YamaEngine.Cel2D.CelSpriteData()); return "void-ok";
                    case 71: return Describe(new global::YamaEngine.Cel2D.CelAnimationStateMachine2D().Enter("{}"));
                    case 72: new global::YamaEngine.Cel2D.CelAnimationStateMachine2D().Update(1f); return "void-ok";
                    case 73: return Describe(new global::YamaEngine.Cel2D.CelAnimationStateMachine2D().Fire("{}"));
                    case 74: return Describe(new global::YamaEngine.Cel2D.CelAnimTransition2D().TriggerKey);
                    case 75: return Describe(global::YamaEngine.Character.CharacterDNAExtensions.ComputeDifference(new global::YamaEngine.Character.CharacterDNA(), new global::YamaEngine.Character.CharacterDNA()));
                    case 76: return Describe(global::YamaEngine.Character.CharacterDNAExtensions.DeepClone(new global::YamaEngine.Character.CharacterDNA()));
                    case 77: return Describe(global::YamaEngine.Character.DnaPresetLibrary.ApplyPreset(new global::YamaEngine.Character.CharacterDNA(), "{}"));
                    case 78: return Describe(new global::YamaEngine.Character.DnaPreset().Instantiate());
                    case 79: return Describe(new global::YamaEngine.Character.DnaMorphMapping().Invert);
                    case 80: return Describe(new global::YamaEngine.Character.DnaMorphMapping().Offset);
                    case 81: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().NewDocument(); return "void-ok";
                    case 82: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().SaveCurrentDocument(); return "void-ok";
                    case 83: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().SaveAllDocuments(); return "void-ok";
                    case 84: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().RequestCompletion(1); return "void-ok";
                    case 85: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().HideCompletion(); return "void-ok";
                    case 86: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().RequestSignatureHelp(1); return "void-ok";
                    case 87: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().HideSignatureHelp(); return "void-ok";
                    case 88: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().RefreshDiagnostics(); return "void-ok";
                    case 89: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().RefreshBreakpoints(); return "void-ok";
                    case 90: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().FormatDocument(); return "void-ok";
                    case 91: return Describe(new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().GetFoldRanges());
                    case 92: new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().FindAll("{}"); return "void-ok";
                    case 93: new global::YamaEngine.CodeEditing.YamaDebugViewModel().ApplyCameraPose("{}"); return "void-ok";
                    case 94: new global::YamaEngine.CodeEditing.YamaDebugViewModel().ApplyInspectorNodeCount(1); return "void-ok";
                    case 95: return Describe(new global::YamaEngine.CodeEditing.YamaDebugViewModel().DebugStateText);
                    case 96: return Describe(new global::YamaEngine.CodeEditing.YamaDebugViewModel().IsPaused);
                    case 97: return Describe(new global::YamaEngine.Diagnostics.ProjectDiagnosticsOptions().Assets);
                    case 98: return Describe(new global::YamaEngine.Diagnostics.ProjectDiagnosticsReport().Success);
                    case 99: new global::YamaEngine.ECS.ArchetypeGraph(new global::YamaEngine.ECS.ArchetypeManager()).Dispose(); return "void-ok";
                    case 100: return Describe(new global::YamaEngine.ECS.ArchetypeGraph(new global::YamaEngine.ECS.ArchetypeManager()).ToDebugString());
                    case 101: return Describe(new global::YamaEngine.ECS.ArchetypeGraph(new global::YamaEngine.ECS.ArchetypeManager()).NodeCount);
                    case 102: return Describe(new global::YamaEngine.ECS.ArchetypeGraph(new global::YamaEngine.ECS.ArchetypeManager()).AddEdgeCount);
                    case 103: return Describe(global::YamaEngine.ECS.ChunkIteratorExtensions.ToChunkArray(default(global::YamaEngine.ECS.ComponentChunkIterator)));
                    case 104: return Describe(global::YamaEngine.ECS.ChunkIteratorExtensions.WithIndex(default(global::YamaEngine.ECS.ComponentChunkIterator)));
                    case 105: return Describe(new global::YamaEngine.ECS.SchedulerStats().ToString());
                    case 106: return Describe(new global::YamaEngine.ECS.SchedulerStats().TotalSystemUpdates);
                    case 107: return Describe(new global::YamaEngine.ECS.SchedulerStats().TotalErrors);
                    case 108: new global::YamaEngine.Editor.LevelEditor.PrefabInstance().AddOverride("{}", "{}", "{}"); return "void-ok";
                    case 109: return Describe(new global::YamaEngine.Editor.LevelEditor.PrefabInstance().RemoveOverride("{}"));
                    case 110: return Describe(new global::YamaEngine.Editor.LevelEditor.PrefabInstance().GetOverriddenPaths());
                    case 111: new global::YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator().RegisterInstance(new global::YamaEngine.Editor.LevelEditor.PrefabInstance()); return "void-ok";
                    case 112: return Describe(new global::YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator().GetInstances("{}"));
                    case 113: return Describe(new global::YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator().PropagateChanges("{}"));
                    case 114: new global::YamaEngine.Editor.LevelEditor.PrefabVariant().MarkObjectAdded("{}"); return "void-ok";
                    case 115: new global::YamaEngine.Editor.LevelEditor.PrefabVariant().MarkObjectRemoved("{}"); return "void-ok";
                    case 116: return Describe(new global::YamaEngine.Editor.LevelEditor.PrefabWorkflowManager().CreateVariantFromInstance(new global::YamaEngine.Editor.LevelEditor.PrefabInstance(), "{}", "{}"));
                    case 117: return Describe(new global::YamaEngine.Editor.LevelEditor.PrefabInstance().IsNested);
                    case 118: return Describe(new global::YamaEngine.Editor.LevelEditor.PrefabInstance().IsLoadedInScene);
                    case 119: new global::YamaEngine.EngineApplication().Dispose(); return "void-ok";
                    case 120: return Describe(new global::YamaEngine.EngineApplication().AssetDatabase);
                    case 121: return Describe(new global::YamaEngine.EngineApplication().Config);
                    case 122: return Describe(new global::YamaEngine.GameFramework.GameObjectPool(new global::YamaEngine.GameFramework.GameObjectReal(), 1, 1).Get());
                    case 123: return Describe(new global::YamaEngine.GameFramework.GameObjectPool(new global::YamaEngine.GameFramework.GameObjectReal(), 1, 1).Release(new global::YamaEngine.GameFramework.GameObjectReal()));
                    case 124: return Describe(new global::YamaEngine.GameFramework.GameObjectPool(new global::YamaEngine.GameFramework.GameObjectReal(), 1, 1).ClearAvailable());
                    case 125: return Describe(new global::YamaEngine.GameFramework.GameObjectPool(new global::YamaEngine.GameFramework.GameObjectReal(), 1, 1).AvailableCount);
                    case 126: return Describe(new global::YamaEngine.GameFramework.GameObjectPool(new global::YamaEngine.GameFramework.GameObjectReal(), 1, 1).LeasedCount);
                    case 127: return Describe(new global::YamaEngine.GameFramework.PackedScene(new global::YamaEngine.GameFramework.GameObjectReal()).Name);
                    case 128: return Describe(new global::YamaEngine.GameFramework.PackedScene(new global::YamaEngine.GameFramework.GameObjectReal()).ChildCount);
                    case 129: return Describe(new global::YamaEngine.Gameplay.AchievementDef().Hidden);
                    case 130: return Describe(new global::YamaEngine.Gameplay.DialogueCondition().Evaluate(new global::YamaEngine.Gameplay.DialogueSystem()));
                    case 131: return Describe(new global::YamaEngine.Gameplay.DialogueSpeaker().GetLocalizedDisplayName());
                    case 132: return Describe(new global::YamaEngine.Gameplay.DialogueChoice().GetLocalizedText());
                    case 133: return Describe(new global::YamaEngine.Gameplay.DialogueNode().GetLocalizedText());
                    case 134: new global::YamaEngine.Gameplay.DialogueGraph().AddNode(new global::YamaEngine.Gameplay.DialogueNode()); return "void-ok";
                    case 135: new global::YamaEngine.Gameplay.DialogueGraph().AddSpeaker(new global::YamaEngine.Gameplay.DialogueSpeaker()); return "void-ok";
                    case 136: return Describe(new global::YamaEngine.Gameplay.DialogueGraph().Validate());
                    case 137: new global::YamaEngine.Gameplay.DialogueHistory().Add(new global::YamaEngine.Gameplay.DialogueHistoryEntry()); return "void-ok";
                    case 138: new global::YamaEngine.Gameplay.DialogueHistory().Clear(); return "void-ok";
                    case 139: return Describe(new global::YamaEngine.Gameplay.DialogueHistory().ExportText());
                    case 140: new global::YamaEngine.Gameplay.DialogueSystem().RegisterGraph(new global::YamaEngine.Gameplay.DialogueGraph()); return "void-ok";
                    case 141: new global::YamaEngine.Gameplay.DialogueSystem().SetVariable(new global::YamaEngine.Gameplay.DialogueVariable()); return "void-ok";
                    case 142: return Describe(new global::YamaEngine.Localization.FontConfig().FallbackFont);
                    case 143: return Describe(new global::YamaEngine.Localization.LocalizationBuildReport().ToString());
                    case 144: return Describe(new global::YamaEngine.Localization.LocalizationBuildConfig().TargetLocales);
                    case 145: return Describe(new global::YamaEngine.Localization.LocalizationBuildPipeline().CurrentReport);
                    case 146: global::YamaEngine.Modeling.UVUnwrapper.ProjectPlanar(new global::YamaEngine.Modeling.EditableMesh(), default(global::YamaEngine.Modeling.UvProjectionAxis)); return "void-ok";
                    case 147: global::YamaEngine.Modeling.UVUnwrapper.ProjectBox(new global::YamaEngine.Modeling.EditableMesh()); return "void-ok";
                    case 148: global::YamaEngine.Modeling.UVUnwrapper.ProjectSpherical(new global::YamaEngine.Modeling.EditableMesh()); return "void-ok";
                    case 149: return Describe(global::YamaEngine.Modeling.UVUnwrapper.MarkSeamBySharpAngle(new global::YamaEngine.Modeling.EditableMesh(), 1f));
                    case 150: return Describe(new global::YamaEngine.Modeling.MeshChart().VertexSet);
                    case 151: return Describe(new global::YamaEngine.Modeling.MeshChart().VertexList);
                    case 152: new global::YamaEngine.NPC.NpcDecisionSystem().OnCreate(); return "void-ok";
                    case 153: new global::YamaEngine.NPC.NpcDecisionSystem().OnDestroy(); return "void-ok";
                    case 154: new global::YamaEngine.NPC.NpcDecisionSystem().OnUpdate(1f); return "void-ok";
                    case 155: return Describe(new global::YamaEngine.NPC.NpcDecisionSystem().RegisterNpc(new global::YamaEngine.NPC.NpcCharacter()));
                    case 156: return Describe(new global::YamaEngine.NPC.NpcDecisionSystem().NpcCount);
                    case 157: return Describe(new global::YamaEngine.NPC.Runtime.NpcCharacterHost(new global::YamaEngine.NPC.NpcWorld()).DescribePersona("{}"));
                    case 158: return Describe(new global::YamaEngine.NPC.Runtime.NpcCharacterHost(new global::YamaEngine.NPC.NpcWorld()).ReadValence("{}"));
                    case 159: return Describe(new global::YamaEngine.NPC.Runtime.NpcCharacterHost(new global::YamaEngine.NPC.NpcWorld()).ReadRelationship("{}", "{}"));
                    case 160: return Describe(new global::YamaEngine.NPC.Runtime.NpcCharacterHost(new global::YamaEngine.NPC.NpcWorld()).RecallSummary("{}", 1));
                    case 161: new global::YamaEngine.NPC.Runtime.NpcCharacterHost(new global::YamaEngine.NPC.NpcWorld()).OnReflect("{}", "{}", "{}", 1f); return "void-ok";
                    case 162: new global::YamaEngine.NPC.Runtime.NpcBrainExecutor().Bind("{}", new global::YamaEngine.NPC.NpcCharacter(), 1f); return "void-ok";
                    case 163: return Describe(new global::YamaEngine.NPC.Runtime.NpcBrainExecutor().Apply(new global::YamaEngine.NPC.Runtime.NpcRtCommand()));
                    case 164: new global::YamaEngine.NPC.Runtime.NpcBrainExecutor().Stop("{}"); return "void-ok";
                    case 165: return Describe(new global::YamaEngine.NPC.Runtime.NpcRtStraightPathSource().FindPath(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One));
                    case 166: return Describe(new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().WaypointCount("{}"));
                    case 167: return Describe(new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().ReplanCount("{}"));
                    case 168: return Describe(new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().CurrentWaypoint("{}"));
                    case 169: new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().SetDestination("{}", global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One); return "void-ok";
                    case 170: return Describe(new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().Tick("{}", global::System.Numerics.Vector3.One, 1f));
                    case 171: new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().Cancel("{}"); return "void-ok";
                    case 172: new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().Capture(new global::YamaEngine.NPC.Runtime.NpcRtStateBag(), "{}"); return "void-ok";
                    case 173: new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().Restore(new global::YamaEngine.NPC.Runtime.NpcRtStateBag(), "{}"); return "void-ok";
                    case 174: new global::YamaEngine.Network.ObjectInterpolator(1u, new global::YamaEngine.Network.InterpolationConfig()).AddSample(default(global::YamaEngine.Network.TimedSample)); return "void-ok";
                    case 175: return Describe(new global::YamaEngine.Network.ObjectInterpolator(1u, new global::YamaEngine.Network.InterpolationConfig()).GetInterpolatedValue(1L));
                    case 176: new global::YamaEngine.Network.ObjectInterpolator(1u, new global::YamaEngine.Network.InterpolationConfig()).Clear(); return "void-ok";
                    case 177: return Describe(new global::YamaEngine.Network.ObjectInterpolator(1u, new global::YamaEngine.Network.InterpolationConfig()).GetStatistics());
                    case 178: new global::YamaEngine.Network.ObjectInterpolator(1u, new global::YamaEngine.Network.InterpolationConfig()).Dispose(); return "void-ok";
                    case 179: return Describe(new global::YamaEngine.Network.NetworkInterpolator().GetInterpolatedValue(1u));
                    case 180: new global::YamaEngine.Network.NetworkInterpolator().Dispose(); return "void-ok";
                    case 181: return Describe(new global::YamaEngine.Network.ObjectInterpolator(1u, new global::YamaEngine.Network.InterpolationConfig()).ObjectId);
                    case 182: return Describe(new global::YamaEngine.Network.ObjectInterpolator(1u, new global::YamaEngine.Network.InterpolationConfig()).Config);
                    case 183: return Describe(new global::YamaEngine.Network.RPCDispatcherReal(new global::YamaEngine.Network.RPCRegistryReal()).TotalCallsSent);
                    case 184: return Describe(new global::YamaEngine.Network.RPCDispatcherReal(new global::YamaEngine.Network.RPCRegistryReal()).TotalCallsReceived);
                    case 185: return Describe(new global::YamaEngine.Network.NetworkSessionManager().LeaveRoom(1));
                    case 186: new global::YamaEngine.Network.NetworkSessionManager().Heartbeat(1, 1f); return "void-ok";
                    case 187: new global::YamaEngine.Network.NetworkSessionManager().Update(1f); return "void-ok";
                    case 188: return Describe(new global::YamaEngine.Network.NetworkSessionManager().GetPlayerId(1));
                    case 189: return Describe(new global::YamaEngine.Network.NetworkSessionManager().GetConnectionId("{}"));
                    case 190: new global::YamaEngine.Network.NetworkSessionManager().Dispose(); return "void-ok";
                    case 191: return Describe(new global::YamaEngine.Network.NetworkSessionManager().OnlinePlayerCount);
                    case 192: return Describe(new global::YamaEngine.Particles.FlowVFXParameterStore().RegisterSystemParameter("{}", default(global::YamaEngine.Particles.FlowVFXParameterType)));
                    case 193: return Describe(new global::YamaEngine.Particles.FlowVFXParameterStore().RegisterEmitterParameter("{}", "{}", default(global::YamaEngine.Particles.FlowVFXParameterType)));
                    case 194: return Describe(new global::YamaEngine.Particles.FlowVFXParameterStore().RegisterModuleParameter("{}", "{}", "{}", default(global::YamaEngine.Particles.FlowVFXParameterType)));
                    case 195: return Describe(new global::YamaEngine.Particles.FlowVFXParameterStore().GetSystemParameter("{}"));
                    case 196: new global::YamaEngine.Particles.FlowVFXParameterStore().SetFloat("{}", 1f); return "void-ok";
                    case 197: new global::YamaEngine.Particles.FlowVFXParameterStore().SetVector3("{}", global::System.Numerics.Vector3.One); return "void-ok";
                    case 198: new global::YamaEngine.Particles.FlowVFXParameterStore().SetColor("{}", global::System.Numerics.Vector4.One); return "void-ok";
                    case 199: new global::YamaEngine.Particles.FlowVFXParameterStore().MarkDirty("{}"); return "void-ok";
                    case 200: new global::YamaEngine.Particles.FlowVFXParameterStore().MarkAllDirty(); return "void-ok";
                    case 201: new global::YamaEngine.Particles.FlowVFXParameterStore().AddBinding("{}", default(global::YamaEngine.Particles.FlowVFXParameterType), 1u, 1u); return "void-ok";
                    case 202: return Describe(new global::YamaEngine.Particles.FlowVFXParameterStore().GetConstantBuffer(1u));
                    case 203: new global::YamaEngine.Particles.FlowVFXParameterStore().Dispose(); return "void-ok";
                    case 204: new global::YamaEngine.Physics.ClothSimulationSystem().AddConstraint(1, 1, 1f, default(global::YamaEngine.Physics.ClothPBDConstraintType), 1f); return "void-ok";
                    case 205: new global::YamaEngine.Physics.ClothSimulationSystem().PinParticle(1); return "void-ok";
                    case 206: new global::YamaEngine.Physics.ClothSimulationSystem().UnpinParticle(1, 1f); return "void-ok";
                    case 207: new global::YamaEngine.Physics.ClothSimulationSystem().Step(1f); return "void-ok";
                    case 208: return Describe(new global::YamaEngine.Physics.ClothSimulationSystem().GetPositions());
                    case 209: return Describe(new global::YamaEngine.Physics.ClothSimulationSystem().GetTornConstraintCount());
                    case 210: new global::YamaEngine.Physics.ClothSimulationSystem().ApplyForce(1, global::System.Numerics.Vector3.One); return "void-ok";
                    case 211: return Describe(new global::YamaEngine.Physics.ClothSimulationSystem().BoundaryMin);
                    case 212: return Describe(new global::YamaEngine.Physics.ClothSimulationSystem().BoundaryMax);
                    case 213: return Describe(global::YamaEngine.Physics.DebugColors.ForBodyState(default(global::YamaEngine.Physics.BodyDebugState)));
                    case 214: return Describe(global::YamaEngine.Physics.DebugColors.ForCollisionSeverity(default(global::YamaEngine.Physics.CollisionSeverity)));
                    case 215: return Describe(global::YamaEngine.Physics.PhysicsDebugger.CompareSnapshots(new global::YamaEngine.Physics.DebugSnapshot(), new global::YamaEngine.Physics.DebugSnapshot()));
                    case 216: return Describe(new global::YamaEngine.Physics.DebugDrawConfig().Clone());
                    case 217: new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).Dispose(); return "void-ok";
                    case 218: new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).BeginFrame(); return "void-ok";
                    case 219: new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).EndFrame(); return "void-ok";
                    case 220: new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).UpdateTime(1.0); return "void-ok";
                    case 221: new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).DrawAxes(global::System.Numerics.Vector3.One, 1f, true); return "void-ok";
                    case 222: new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).ClearPersistent(); return "void-ok";
                    case 223: new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).LogWarning("{}"); return "void-ok";
                    case 224: new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).SetWarningLifetime(1f); return "void-ok";
                    case 225: new global::YamaEngine.Physics.EnhancedPhysicsBody(1).ApplyImpulse(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One); return "void-ok";
                    case 226: new global::YamaEngine.Physics.PhysicsEngineEnhanced().Step(1f); return "void-ok";
                    case 227: return Describe(new global::YamaEngine.Physics.PhysicsEngineEnhanced().Raycast(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One, 1f));
                    case 228: return Describe(new global::YamaEngine.Physics.PhysicsEngineEnhanced().SphereCast(global::System.Numerics.Vector3.One, 1f, global::System.Numerics.Vector3.One, 1f));
                    case 229: return Describe(new global::YamaEngine.Physics.PhysicsEngineEnhanced().GenerateDebugLines());
                    case 230: return Describe(new global::YamaEngine.Physics.EnhancedPhysicsBody(1).IsStatic);
                    case 231: return Describe(new global::YamaEngine.Physics.EnhancedPhysicsBody(1).IsKinematic);
                    case 232: new global::YamaEngine.Physics.Real.PhysicsComponent().ApplyForce(global::System.Numerics.Vector3.One); return "void-ok";
                    case 233: new global::YamaEngine.Physics.Real.PhysicsComponent().ApplyForceAtPoint(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One); return "void-ok";
                    case 234: new global::YamaEngine.Physics.Real.PhysicsComponent().ApplyImpulse(global::System.Numerics.Vector3.One); return "void-ok";
                    case 235: new global::YamaEngine.Physics.Real.PhysicsComponent().ApplyImpulseAtPoint(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One); return "void-ok";
                    case 236: new global::YamaEngine.Physics.Real.PhysicsComponent().SetVelocity(global::System.Numerics.Vector3.One); return "void-ok";
                    case 237: new global::YamaEngine.Physics.Real.PhysicsComponent().SetAngularVelocity(global::System.Numerics.Vector3.One); return "void-ok";
                    case 238: new global::YamaEngine.Physics.Real.PhysicsComponent().WakeUp(); return "void-ok";
                    case 239: new global::YamaEngine.Physics.Real.PhysicsComponent().SetStatic(); return "void-ok";
                    case 240: new global::YamaEngine.Physics.Real.PhysicsComponent().Dispose(); return "void-ok";
                    case 241: return Describe(new global::YamaEngine.Physics.Real.PhysicsComponent().Name);
                    case 242: return Describe(new global::YamaEngine.Physics.Real.PhysicsComponent().Material);
                    case 243: new global::YamaEngine.Physics.RopeSimulationSystem().SetWind(1f, global::System.Numerics.Vector3.One); return "void-ok";
                    case 244: new global::YamaEngine.Physics.RopeSimulationSystem().EnableBendConstraint(true, 1f); return "void-ok";
                    case 245: return Describe(new global::YamaEngine.Physics.RopeSimulationSystem().AddNode(global::System.Numerics.Vector3.One, 1f, 1f));
                    case 246: new global::YamaEngine.Physics.RopeSimulationSystem().AddSegment(1, 1, 1f, 1f); return "void-ok";
                    case 247: new global::YamaEngine.Physics.RopeSimulationSystem().Step(1f); return "void-ok";
                    case 248: return Describe(new global::YamaEngine.Physics.RopeSimulationSystem().GetNodePosition(1));
                    case 249: new global::YamaEngine.Physics.RopeSimulationSystem().SetNodePosition(1, global::System.Numerics.Vector3.One); return "void-ok";
                    case 250: new global::YamaEngine.Physics.RopeSimulationSystem().PinNode(1); return "void-ok";
                    case 251: new global::YamaEngine.Physics.RopeSimulationSystem().UnpinNode(1); return "void-ok";
                    case 252: new global::YamaEngine.Physics.RopeSimulationSystem().ApplyImpulse(1, global::System.Numerics.Vector3.One); return "void-ok";
                    case 253: new global::YamaEngine.Physics.RopeSimulationSystem().ApplyForce(1, global::System.Numerics.Vector3.One, 1f); return "void-ok";
                    case 254: return Describe(new global::YamaEngine.Physics.RopeSimulationSystem().GetPositions());
                    case 255: return Describe(global::YamaEngine.Physics.UnityFixedJoint.Create(default(global::YamaEngine.Physics.PhysicsSystemHandle), 1u, 1u));
                    case 256: new global::YamaEngine.PluginSystem.PatchContext().SetReturnValue(null); return "void-ok";
                    case 257: new global::YamaEngine.PluginSystem.PatchContext().SetArgument(1, null); return "void-ok";
                    case 258: return Describe(new global::YamaEngine.PluginSystem.PatchContext().ReturnValue);
                    case 259: return Describe(new global::YamaEngine.PluginSystem.PatchContext().Instance);
                    case 260: return Describe(new global::YamaEngine.PluginSystem.MarketPluginInfo().DownloadSize);
                    case 261: return Describe(new global::YamaEngine.PluginSystem.MarketPluginInfo().DownloadCount);
                    case 262: return Describe(global::YamaEngine.Reality.ContactFriction.InsideCone(default(global::YamaEngine.Reality.RVec3), 1f, 1f));
                    case 263: return Describe(global::YamaEngine.Reality.YrFluidRigid.SurfaceVelocity(new global::YamaEngine.Reality.RigidBody3D(), default(global::YamaEngine.Reality.RVec3)));
                    case 264: new global::YamaEngine.Reality.YrShapeMatch().Solve(new float[] { 1f }, new float[] { 1f }, new float[] { 1f }); return "void-ok";
                    case 265: return Describe(new global::YamaEngine.Reality.YrShapeMatch().Count);
                    case 266: return Describe(new global::YamaEngine.Reality.YrVolumeConstraint().Volume(1, new float[] { 1f }, new float[] { 1f }, new float[] { 1f }));
                    case 267: return Describe(new global::YamaEngine.Reality.YrVolumeConstraint().TotalVolume(new float[] { 1f }, new float[] { 1f }, new float[] { 1f }));
                    case 268: return Describe(new global::YamaEngine.Reality.YrVolumeConstraint().Gradients(1, new float[] { 1f }, new float[] { 1f }, new float[] { 1f }));
                    case 269: return Describe(new global::YamaEngine.Reality.YrVolumeConstraint().TetrahedronCount);
                    case 270: return Describe(new global::YamaEngine.Reality.YrVolumeConstraint().Compliance);
                    case 271: return Describe(new global::YamaEngine.Rendering.DOFProcessorConfig().ComputeCoCPhysical(1f, 1f, 1f, 1f));
                    case 272: return Describe(new global::YamaEngine.Rendering.DOFProcessorConfig().ComputeCoCSmoothstep(1f));
                    case 273: return Describe(global::YamaEngine.Rendering.IrisRefraction.RefractIrisUV(global::System.Numerics.Vector2.One, 1f, 1f));
                    case 274: return Describe(global::YamaEngine.Rendering.IrisRefraction.ComputeCorneaNormal(global::System.Numerics.Vector2.One, global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One));
                    case 275: return Describe(global::YamaEngine.Rendering.LightweightLightingConfig.AutoDetect(1, 1));
                    case 276: return Describe(global::YamaEngine.Rendering.ToneMapper.ACESFilm(global::System.Numerics.Vector3.One, 1f));
                    case 277: return Describe(global::YamaEngine.Rendering.ToneMapper.Reinhard(global::System.Numerics.Vector3.One, 1f));
                    case 278: return Describe(global::YamaEngine.Rendering.ToneMapper.Linear(global::System.Numerics.Vector3.One, 1f));
                    case 279: new global::YamaEngine.Rendering.LUTColorGrading(new global::YamaEngine.Rendering.LightweightLightingConfig()).UpdateLUT(); return "void-ok";
                    case 280: return Describe(new global::YamaEngine.Rendering.LUTColorGrading(new global::YamaEngine.Rendering.LightweightLightingConfig()).SampleLUT(global::System.Numerics.Vector3.One));
                    case 281: new global::YamaEngine.Rendering.LUTColorGrading(new global::YamaEngine.Rendering.LightweightLightingConfig()).LoadPreset(default(global::YamaEngine.Rendering.ColorGradingPreset)); return "void-ok";
                    case 282: return Describe(new global::YamaEngine.Rendering.VolumetricLightBeam(new global::YamaEngine.Rendering.LightweightLightingConfig()).ComputeBeamContribution(global::System.Numerics.Vector3.One));
                    case 283: return Describe(new global::YamaEngine.Rendering.AtmosphericScatteringApprox(new global::YamaEngine.Rendering.LightweightLightingConfig()).ComputeSkyColor(global::System.Numerics.Vector3.One));
                    case 284: return Describe(new global::YamaEngine.Rendering.AtmosphericScatteringApprox(new global::YamaEngine.Rendering.LightweightLightingConfig()).ComputeFogColor(global::System.Numerics.Vector3.One, 1f, 1f));
                    case 285: return Describe(new global::YamaEngine.Rendering.LightweightBloom(new global::YamaEngine.Rendering.LightweightLightingConfig()).Composite(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One));
                    case 286: return Describe(new global::YamaEngine.Rendering.LightweightLightingPipeline().EstimateCostMS(1, 1));
                    case 287: new global::YamaEngine.Rendering.CameraMotionData().CalculateVelocities(1f); return "void-ok";
                    case 288: return Describe(new global::YamaEngine.Rendering.CameraMotionData().EstimateMaxScreenVelocity(1, 1f));
                    case 289: return Describe(new global::YamaEngine.Rendering.CameraMotionData().AngularVelocity);
                    case 290: return Describe(new global::YamaEngine.Rendering.CameraMotionData().LinearVelocity);
                    case 291: return Describe(new global::YamaEngine.Rendering.ResolutionRegion().ContainsPoint(1f, 1f));
                    case 292: return Describe(new global::YamaEngine.Rendering.ResolutionRegion().GetWeight(1f, 1f));
                    case 293: return Describe(new global::YamaEngine.Rendering.RenderGapReport().Summary());
                    case 294: return Describe(new global::YamaEngine.Rendering.RenderGapReport().GapCount);
                    case 295: new global::YamaEngine.Rendering.HZBBuilder(new global::YamaEngine.Rendering.ScreenSpaceReflectionConfig()).Build(new float[] { 1f }, 1, 1); return "void-ok";
                    case 296: return Describe(new global::YamaEngine.Rendering.HZBBuilder(new global::YamaEngine.Rendering.ScreenSpaceReflectionConfig()).SampleDepth(1, 1f, 1f));
                    case 297: new global::YamaEngine.Rendering.FSR2Upscaler(new global::YamaEngine.Rendering.ScreenSpaceReflectionConfig()).ResetHistory(); return "void-ok";
                    case 298: return Describe(new global::YamaEngine.Rendering.HZBBuilder(new global::YamaEngine.Rendering.ScreenSpaceReflectionConfig()).MipLevels);
                    case 299: return Describe(new global::YamaEngine.Rendering.VSMPageTable(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).RequestPage(1, 1, 1, 1, 1));
                    case 300: new global::YamaEngine.Rendering.VSMPageTable(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).MarkPageResident(1L); return "void-ok";
                    case 301: new global::YamaEngine.Rendering.VSMPageTable(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).MarkPageDirty(1L, 1); return "void-ok";
                    case 302: new global::YamaEngine.Rendering.VSMPageTable(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).MarkAllDirty(1); return "void-ok";
                    case 303: return Describe(new global::YamaEngine.Rendering.VSMPageTable(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).FindPhysicalPage(1, 1, 1, 1));
                    case 304: return Describe(new global::YamaEngine.Rendering.VSMPageTable(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).GetPagesNeedingRasterization());
                    case 305: return Describe(new global::YamaEngine.Rendering.VSMPageTable(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).GetClippedRangeUV(global::System.Numerics.Vector2.One, 1, 1));
                    case 306: new global::YamaEngine.Rendering.VisibilityCache(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).BeginFrame(); return "void-ok";
                    case 307: return Describe(new global::YamaEngine.Rendering.VisibilityCache(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).IsPageCached(1L));
                    case 308: new global::YamaEngine.Rendering.VisibilityCache(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).EndFrame(); return "void-ok";
                    case 309: return Describe(new global::YamaEngine.Rendering.VisibilityCache(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).GetHitRate());
                    case 310: new global::YamaEngine.Rendering.PageStreaming(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).EnqueueRequest(1L, 1f, 1); return "void-ok";
                    case 311: return Describe(global::YamaEngine.Rendering.ToneMappingFunctions.ACESFit(global::System.Numerics.Vector3.One));
                    case 312: return Describe(global::YamaEngine.Rendering.ToneMappingFunctions.ACESFilmic(global::System.Numerics.Vector3.One));
                    case 313: return Describe(global::YamaEngine.Rendering.ToneMappingFunctions.Reinhard(global::System.Numerics.Vector3.One));
                    case 314: return Describe(global::YamaEngine.Rendering.ToneMappingFunctions.ReinhardExtended(global::System.Numerics.Vector3.One, 1f));
                    case 315: return Describe(global::YamaEngine.Rendering.ToneMappingFunctions.Hable(global::System.Numerics.Vector3.One));
                    case 316: return Describe(global::YamaEngine.Rendering.ToneMappingFunctions.AgX(global::System.Numerics.Vector3.One));
                    case 317: return Describe(global::YamaEngine.Rendering.ToneMappingFunctions.UEFourToneMap(global::System.Numerics.Vector3.One));
                    case 318: return Describe(global::YamaEngine.Rendering.CloudDensitySampler.FBM(global::System.Numerics.Vector3.One, 1));
                    case 319: new global::YamaEngine.Rendering.VolumetricCloudConfig().ApplyPreset(default(global::YamaEngine.Rendering.CloudPreset)); return "void-ok";
                    case 320: return Describe(new global::YamaEngine.Rendering.CloudSimulation().SampleCloudDensity(global::System.Numerics.Vector3.One));
                    case 321: return Describe(new global::YamaEngine.Rendering.CloudSimulation().RenderCloud(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One, 1f, global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One));
                    case 322: new global::YamaEngine.Rendering.WaterBodyInteraction(default(global::YamaEngine.Rendering.WaterBodyType)).ApplyDefaults(); return "void-ok";
                    case 323: return Describe(new global::YamaEngine.Rendering.WaterBodyInteraction(default(global::YamaEngine.Rendering.WaterBodyType)).FlowVector);
                    case 324: new global::YamaEngine.Runtime.AsyncComputeManager().Start(); return "void-ok";
                    case 325: new global::YamaEngine.Runtime.AsyncComputeManager().Stop(); return "void-ok";
                    case 326: return Describe(new global::YamaEngine.Runtime.AsyncComputeManager().GetStats());
                    case 327: new global::YamaEngine.Runtime.AsyncComputeManager().Dispose(); return "void-ok";
                    case 328: return Describe(new global::YamaEngine.Runtime.AsyncComputeManager().ComputeQueue);
                    case 329: return Describe(new global::YamaEngine.Runtime.AsyncComputeManager().GraphScheduler);
                    case 330: return Describe(new global::YamaEngine.Testing.AdvancedAutomationRunner().Run(new global::YamaEngine.Testing.AutomationRunFilter()));
                    case 331: new global::YamaEngine.UI.ColorRamp().AddStop(1f, global::System.Numerics.Vector4.One); return "void-ok";
                    case 332: return Describe(new global::YamaEngine.UI.ColorRamp().Sample(1f));
                    case 333: return Describe(new global::YamaEngine.UI.CPUParticles2D("{}").GetParticles());
                    case 334: new global::YamaEngine.UI.CPUParticles2D("{}").Update(1f); return "void-ok";
                    case 335: new global::YamaEngine.UI.CPUParticles2D("{}").Restart(); return "void-ok";
                    case 336: return Describe(new global::YamaEngine.UI.ColorRamp().StopCount);
                    case 337: return Describe(new global::YamaEngine.UI.CPUParticles2D("{}").OneShot);
                    case 338: new global::YamaEngine.UI.EcsUIBridge(new global::YamaEngine.ECS.EntityComponentSystem()).Dispose(); return "void-ok";
                    case 339: new global::YamaEngine.UI.EcsUIBridge(new global::YamaEngine.ECS.EntityComponentSystem()).Update(1f, global::System.Numerics.Vector2.One); return "void-ok";
                    case 340: new global::YamaEngine.UI.EcsUIBridge(new global::YamaEngine.ECS.EntityComponentSystem()).Tick(1f); return "void-ok";
                    case 341: return Describe(new global::YamaEngine.UI.EcsUIBridge(new global::YamaEngine.ECS.EntityComponentSystem()).GetCanvas(1));
                    case 342: new global::YamaEngine.UI.EcsUIBridge(new global::YamaEngine.ECS.EntityComponentSystem()).Cleanup(); return "void-ok";
                    case 343: return Describe(global::YamaEngine.UI.ParallaxBackground.PredictScreenOffset(global::System.Numerics.Vector2.One, global::System.Numerics.Vector2.One, global::System.Numerics.Vector2.One));
                    case 344: new global::YamaEngine.UI.ParallaxBackground("{}").UpdateScroll(); return "void-ok";
                    case 345: return Describe(new global::YamaEngine.UI.ParallaxBackground("{}").Layer);
                    case 346: return Describe(new global::YamaEngine.UI.ParallaxBackground("{}").Camera);
                    case 347: new global::YamaEngine.UI.RigidBodyWorld().AddBody(new global::YamaEngine.UI.RigidBody2D()); return "void-ok";
                    case 348: new global::YamaEngine.UI.RigidBodyWorld().Step(1f); return "void-ok";
                    case 349: return Describe(new global::YamaEngine.UI.RigidBodyWorld().BodyCount);
                    case 350: return Describe(new global::YamaEngine.UI.RigidBodyWorld().StaticCount);
                    case 351: return Describe(new global::YamaEngine.UI.TextBox().DisplayText);
                    case 352: global::YamaEngine.UI.TileMapAutotileExtensions.SetAutoTileRules(new global::YamaEngine.UI.TileMap(), new global::YamaEngine.UI.AutoTileRules()); return "void-ok";
                    case 353: return Describe(global::YamaEngine.UI.TileMapAutotileExtensions.GetAutoTileRules(new global::YamaEngine.UI.TileMap()));
                    case 354: global::YamaEngine.UI.TileMapAutotileExtensions.ClearAutoTileRules(new global::YamaEngine.UI.TileMap()); return "void-ok";
                    case 355: new global::YamaEngine.UI.AutoTileRules().AddCandidate(1, default(global::YamaEngine.UI.TileNeighbor)); return "void-ok";
                    case 356: return Describe(new global::YamaEngine.UI.AutoTileRules().PickTileForMask(default(global::YamaEngine.UI.TileNeighbor)));
                    case 357: return Describe(new global::YamaEngine.UI.AutoTileCandidate(1, default(global::YamaEngine.UI.TileNeighbor)).TileId);
                    case 358: return Describe(new global::YamaEngine.UI.AutoTileCandidate(1, default(global::YamaEngine.UI.TileNeighbor)).TemplateMask);
                    case 359: new global::YamaEngine.UI.WidgetTree().Clear(); return "void-ok";
                    case 360: new global::YamaEngine.UI.WidgetTree().MarkLayoutDirty(); return "void-ok";
                    case 361: return Describe(new global::YamaEngine.UI.WidgetTree().GetSortedRoots());
                    case 362: return Describe(new global::YamaEngine.UI.WidgetTree().GetTotalWidgetCount());
                    case 363: return Describe(new global::YamaEngine.UI.WidgetTree().FindWidgetByName("{}"));
                    case 364: new global::YamaEngine.UI.WidgetTree().UpdateLayout(); return "void-ok";
                    case 365: new global::YamaEngine.UI.WidgetSystem(new global::YamaEngine.UI.CanvasRenderer()).Initialize(1f, 1f); return "void-ok";
                    case 366: return Describe(new global::YamaEngine.UI.WidgetSystem(new global::YamaEngine.UI.CanvasRenderer()).CreateCanvas("{}"));
                    case 367: new global::YamaEngine.UI.WidgetSystem(new global::YamaEngine.UI.CanvasRenderer()).RemoveCanvas(new global::YamaEngine.UI.CanvasPanel()); return "void-ok";
                    case 368: return Describe(new global::YamaEngine.UI.WidgetSystem(new global::YamaEngine.UI.CanvasRenderer()).GetCanvases());
                    case 369: new global::YamaEngine.UI.WidgetSystem(new global::YamaEngine.UI.CanvasRenderer()).FocusNextWidget(); return "void-ok";
                    case 370: new global::YamaEngine.UI.WidgetSystem(new global::YamaEngine.UI.CanvasRenderer()).FocusPreviousWidget(); return "void-ok";
                    default: return null;
                }
            }
            catch (Exception ex)
            {
                var msg = ex.Message ?? "";
                msg = msg.Replace("\r", " ").Replace("\n", " ").Replace("%", "%25");
                if (msg.Length > 160) msg = msg.Substring(0, 160);
                return "ERR:" + ex.GetType().Name + ":" + msg;
            }
        }

        public static string[] ExecuteAll()
        {
            var r = new string[371];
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

