# 深度执行层（执行计划 1 未覆盖文件的真实方法执行）

> 由 `scripts/gen_runtime_deep.py` 生成；清单 `docs/subsystem_execution_deep_manifest.json`。
> 采集输入与执行计划 1 同源（注册表清单 + Bricks 组件目录），排除已覆盖文件，因此可复现、不随审计分级漂移。

## 这层解决什么

`SubsystemExecutionPlan.cs` 用 component 生命周期 / ctor / 静态方法 / 字段消费覆盖了 150 个文件；
本层对剩余文件中能静态证明安全的，做**真实方法/属性执行**：
- `sm`：public static 方法，参数为可静态构造的合法实参（含 Vector3 / List / 数组 / `"{}"` JSON）；
- `im`：`new` 具体类型（显式安全构造或隐式无参构造）后调用 public 实例方法；
- `ip`：`new` 具体类型后读取 public 实例属性，或 `default(struct)` 的 readonly 字段。

- 新增覆盖 **74** 文件 / **40286** 行，共 **372** 条真实执行；
  候选未覆盖文件 91 个，其中 {'无安全执行入口': 17}；每文件最多 12 条、ip 最多 2 条
- 执行方式分布：{'sm': 39, 'im': 251, 'ip': 82}；覆盖子系统域 **26** 个

## 安全筛选

- 方法体 ≤39 行，无 goto、throw、Parse、Json、序列化、反射、IO/网络/设备/时间/随机/线程/unsafe/lock（有界循环允许）；
- 构造体 ≤14 行，额外允许 `?? throw new Argument...Exception` 参数校验（实参恒非 null）；- 顶层 public 具体类型，跳过泛型类、嵌套类型与 `[Obsolete]`；
- 参数必须能由静态合法表达式构造，不传空串到已知 JSON 解析器；
- **异常原样抛出**，由 dotnet test 判红；不吞异常、不降阈值、不伪造结果。

## 提供的入口

| API | 作用 |
| --- | --- |
| `Execute(int)` | 按下标真实执行，越界返回 null |
| `ExecuteAll()` / `ExecuteDomain(string)` | 全量 / 按域执行 |
| `KindCounts()` / `DomainCounts()` / `Verify(out reason)` | 聚合与自校验 |
| `Diagnostics()` / `Executions` | 条目数、方式分布、累计执行次数 |

## 逐文件清单

| 域 | 文件 | 行数 | 方式 | 执行目标 | 表达式 |
| --- | --- | ---: | --- | --- | --- |
| AI | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 809 | sm | `YamaEngine.AI.ForgettingCurve.Retention` | `global::YamaEngine.AI.ForgettingCurve.Retention(1f, 1f)` |
| AI | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 809 | sm | `YamaEngine.AI.ForgettingCurve.Reinforce` | `global::YamaEngine.AI.ForgettingCurve.Reinforce(1f, 1)` |
| AI | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 809 | im | `YamaEngine.AI.EnhancedPerceptionTarget.SyncFromActor` | `new global::YamaEngine.AI.EnhancedPerceptionTarget(1).SyncFromActor()` |
| AI | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 809 | im | `YamaEngine.AI.AABBOcclusionChecker.AddBox` | `new global::YamaEngine.AI.AABBOcclusionChecker().AddBox(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One)` |
| AI | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 809 | im | `YamaEngine.AI.AABBOcclusionChecker.IsOccluded` | `new global::YamaEngine.AI.AABBOcclusionChecker().IsOccluded(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One)` |
| AI | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 809 | im | `YamaEngine.AI.PerceptionFilter.HearingStrength` | `new global::YamaEngine.AI.PerceptionFilter().HearingStrength(global::System.Numerics.Vector3.One, 1f, global::System.Numerics.Vector3.One, 1f)` |
| AI | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 809 | im | `YamaEngine.AI.EnhancedSightSense.Update` | `new global::YamaEngine.AI.EnhancedSightSense().Update(new global::YamaEngine.AI.EnhancedPerceptionComponent(), 1f, 1f)` |
| AI | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 809 | im | `YamaEngine.AI.EnhancedSightSense.DebugDraw` | `new global::YamaEngine.AI.EnhancedSightSense().DebugDraw(new global::YamaEngine.AI.EnhancedPerceptionComponent(), new global::YamaEngine.AI.PerceptionDebugDraw())` |
| AI | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 809 | im | `YamaEngine.AI.EnhancedHearingSense.Update` | `new global::YamaEngine.AI.EnhancedHearingSense().Update(new global::YamaEngine.AI.EnhancedPerceptionComponent(), 1f, 1f)` |
| AI | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 809 | im | `YamaEngine.AI.EnhancedHearingSense.DebugDraw` | `new global::YamaEngine.AI.EnhancedHearingSense().DebugDraw(new global::YamaEngine.AI.EnhancedPerceptionComponent(), new global::YamaEngine.AI.PerceptionDebugDraw())` |
| AI | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 809 | im | `YamaEngine.AI.EnhancedSmellSense.DropScent` | `new global::YamaEngine.AI.EnhancedSmellSense().DropScent(1, global::System.Numerics.Vector3.One, 1f)` |
| AI | `YamaEngine/AI/EnhancedPerceptionSystem.cs` | 809 | im | `YamaEngine.AI.EnhancedSmellSense.Update` | `new global::YamaEngine.AI.EnhancedSmellSense().Update(new global::YamaEngine.AI.EnhancedPerceptionComponent(), 1f, 1f)` |
| AI | `YamaEngine/AI/LLMConfigFactory.cs` | 69 | sm | `YamaEngine.AI.LLMConfigFactory.Qwen` | `global::YamaEngine.AI.LLMConfigFactory.Qwen("{}", "{}")` |
| AI | `YamaEngine/AI/LLMConfigFactory.cs` | 69 | sm | `YamaEngine.AI.LLMConfigFactory.Ernie` | `global::YamaEngine.AI.LLMConfigFactory.Ernie("{}", "{}", "{}")` |
| AI | `YamaEngine/AI/LLMConfigFactory.cs` | 69 | sm | `YamaEngine.AI.LLMConfigFactory.FromEnvironment` | `global::YamaEngine.AI.LLMConfigFactory.FromEnvironment()` |
| Animation | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 755 | im | `YamaEngine.Animation.AnimationRetargeter.Initialize` | `new global::YamaEngine.Animation.AnimationRetargeter().Initialize()` |
| Animation | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 755 | im | `YamaEngine.Animation.AnimationRetargeter.RetargetIKTarget` | `new global::YamaEngine.Animation.AnimationRetargeter().RetargetIKTarget(global::System.Numerics.Vector3.One)` |
| Animation | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 755 | im | `YamaEngine.Animation.AnimationRetargeter.RetargetPosition` | `new global::YamaEngine.Animation.AnimationRetargeter().RetargetPosition(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One)` |
| Animation | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 755 | im | `YamaEngine.Animation.AnimationRetargeter.GetBoneMapping` | `new global::YamaEngine.Animation.AnimationRetargeter().GetBoneMapping(1)` |
| Animation | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 755 | im | `YamaEngine.Animation.AnimationRetargeter.GetBoneMapping` | `new global::YamaEngine.Animation.AnimationRetargeter().GetBoneMapping("{}")` |
| Animation | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 755 | im | `YamaEngine.Animation.AnimationRetargeter.GetUnmappedSourceBones` | `new global::YamaEngine.Animation.AnimationRetargeter().GetUnmappedSourceBones()` |
| Animation | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 755 | im | `YamaEngine.Animation.AnimationRetargeter.GetUnmappedTargetBones` | `new global::YamaEngine.Animation.AnimationRetargeter().GetUnmappedTargetBones()` |
| Animation | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 755 | ip | `YamaEngine.Animation.BoneMappingReal.SourceBoneIndex` | `new global::YamaEngine.Animation.BoneMappingReal().SourceBoneIndex` |
| Animation | `YamaEngine/Animation/AnimationRetargetingReal.cs` | 755 | ip | `YamaEngine.Animation.BoneMappingReal.TargetBoneIndex` | `new global::YamaEngine.Animation.BoneMappingReal().TargetBoneIndex` |
| Animation | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 410 | ip | `YamaEngine.Animation.BlendSpaces.BlendSpaceSample3D.Clip` | `new global::YamaEngine.Animation.BlendSpaces.BlendSpaceSample3D(new global::YamaEngine.Animation.AnimationClip(), global::System.Numerics.Vector3.One).Clip` |
| Animation | `YamaEngine/Animation/BlendSpace3DSystem.cs` | 410 | ip | `YamaEngine.Animation.BlendSpaces.BlendSpaceSample3D.Position` | `new global::YamaEngine.Animation.BlendSpaces.BlendSpaceSample3D(new global::YamaEngine.Animation.AnimationClip(), global::System.Numerics.Vector3.One).Position` |
| Assets | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 970 | im | `YamaEngine.Assets.Importers.AlembicImporterAdapter.Import` | `new global::YamaEngine.Assets.Importers.AlembicImporterAdapter().Import("{}")` |
| Assets | `YamaEngine/Assets/Importers/AlembicImporter.cs` | 970 | ip | `YamaEngine.Assets.Importers.AlembicImporterAdapter.SupportedExtensions` | `new global::YamaEngine.Assets.Importers.AlembicImporterAdapter().SupportedExtensions` |
| Assets | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 1256 | im | `YamaEngine.Assets.Importers.AnimationImporterAdapter.Import` | `new global::YamaEngine.Assets.Importers.AnimationImporterAdapter().Import("{}")` |
| Assets | `YamaEngine/Assets/Importers/AnimationImporter.cs` | 1256 | ip | `YamaEngine.Assets.Importers.AnimationImporterAdapter.SupportedExtensions` | `new global::YamaEngine.Assets.Importers.AnimationImporterAdapter().SupportedExtensions` |
| Assets | `YamaEngine/Assets/Importers/PLYImporter.cs` | 949 | im | `YamaEngine.Assets.Importers.PLYImporterAdapter.Import` | `new global::YamaEngine.Assets.Importers.PLYImporterAdapter().Import("{}")` |
| Assets | `YamaEngine/Assets/Importers/PLYImporter.cs` | 949 | ip | `YamaEngine.Assets.Importers.PLYImporterAdapter.SupportedExtensions` | `new global::YamaEngine.Assets.Importers.PLYImporterAdapter().SupportedExtensions` |
| Assets | `YamaEngine/Assets/Importers/STLImporter.cs` | 619 | im | `YamaEngine.Assets.Importers.STLImporterAdapter.Import` | `new global::YamaEngine.Assets.Importers.STLImporterAdapter().Import("{}")` |
| Assets | `YamaEngine/Assets/Importers/STLImporter.cs` | 619 | ip | `YamaEngine.Assets.Importers.STLImporterAdapter.SupportedExtensions` | `new global::YamaEngine.Assets.Importers.STLImporterAdapter().SupportedExtensions` |
| Audio | `YamaEngine/Audio/AudioMixer.cs` | 153 | im | `YamaEngine.Audio.Audio3DSpatializer.SetListener` | `new global::YamaEngine.Audio.Audio3DSpatializer().SetListener(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One)` |
| Audio | `YamaEngine/Audio/AudioMixer.cs` | 153 | im | `YamaEngine.Audio.Audio3DSpatializer.CalculateDoppler` | `new global::YamaEngine.Audio.Audio3DSpatializer().CalculateDoppler(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One, 1f)` |
| Audio | `YamaEngine/Audio/AudioMixer.cs` | 153 | im | `YamaEngine.Audio.StreamingAudioManager.RegisterStreamingClip` | `new global::YamaEngine.Audio.StreamingAudioManager().RegisterStreamingClip("{}", "{}", 1f, 1)` |
| Audio | `YamaEngine/Audio/AudioMixer.cs` | 153 | im | `YamaEngine.Audio.StreamingAudioManager.StreamChunk` | `new global::YamaEngine.Audio.StreamingAudioManager().StreamChunk("{}", 1, 1)` |
| Audio | `YamaEngine/Audio/AudioMixer.cs` | 153 | im | `YamaEngine.Audio.VoiceChatManager.GetNextFrame` | `new global::YamaEngine.Audio.VoiceChatManager().GetNextFrame()` |
| Audio | `YamaEngine/Audio/AudioMixer.cs` | 153 | ip | `YamaEngine.Audio.AudioSourceInstance.IsFinished` | `new global::YamaEngine.Audio.AudioSourceInstance().IsFinished` |
| Audio | `YamaEngine/Audio/AudioMixer.cs` | 153 | ip | `YamaEngine.Audio.StreamingAudioManager.ActiveStreams` | `new global::YamaEngine.Audio.StreamingAudioManager().ActiveStreams` |
| Audio | `YamaEngine/Audio/AudioSoundSystem.cs` | 550 | im | `YamaEngine.Audio.Middleware.MWDistanceCurve.AddPoint` | `new global::YamaEngine.Audio.Middleware.MWDistanceCurve(default(global::YamaEngine.Audio.Middleware.MWCurveType)).AddPoint(1f, 1f)` |
| Audio | `YamaEngine/Audio/AudioSoundSystem.cs` | 550 | im | `YamaEngine.Audio.Middleware.MWDistanceCurve.Evaluate` | `new global::YamaEngine.Audio.Middleware.MWDistanceCurve(default(global::YamaEngine.Audio.Middleware.MWCurveType)).Evaluate(1f)` |
| Audio | `YamaEngine/Audio/AudioSoundSystem.cs` | 550 | im | `YamaEngine.Audio.Middleware.MWConeSettings.CalculateConeFactor` | `new global::YamaEngine.Audio.Middleware.MWConeSettings().CalculateConeFactor(1f)` |
| Audio | `YamaEngine/Audio/AudioSoundSystem.cs` | 550 | im | `YamaEngine.Audio.Middleware.MWAudio3DProperties.CalculateVolume` | `new global::YamaEngine.Audio.Middleware.MWAudio3DProperties().CalculateVolume(1f)` |
| Audio | `YamaEngine/Audio/AudioSoundSystem.cs` | 550 | im | `YamaEngine.Audio.Middleware.MWAudioSound.Release` | `new global::YamaEngine.Audio.Middleware.MWAudioSound().Release()` |
| Audio | `YamaEngine/Audio/AudioSoundSystem.cs` | 550 | im | `YamaEngine.Audio.Middleware.MWAudioSound.EstimateMemoryUsage` | `new global::YamaEngine.Audio.Middleware.MWAudioSound().EstimateMemoryUsage()` |
| Audio | `YamaEngine/Audio/AudioSoundSystem.cs` | 550 | im | `YamaEngine.Audio.Middleware.MWPreloadPool.HasMemoryFor` | `new global::YamaEngine.Audio.Middleware.MWPreloadPool().HasMemoryFor(1L)` |
| Audio | `YamaEngine/Audio/AudioSoundSystem.cs` | 550 | ip | `YamaEngine.Audio.Middleware.MWAudioSound.Looping` | `new global::YamaEngine.Audio.Middleware.MWAudioSound().Looping` |
| Audio | `YamaEngine/Audio/AudioSoundSystem.cs` | 550 | ip | `YamaEngine.Audio.Middleware.MWAudioSound.MinLoopCount` | `new global::YamaEngine.Audio.Middleware.MWAudioSound().MinLoopCount` |
| Audio | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 413 | im | `YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance.SetParameter` | `new global::YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).SetParameter("{}", 1f)` |
| Audio | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 413 | im | `YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance.Trigger` | `new global::YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).Trigger()` |
| Audio | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 413 | im | `YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance.ReadInput` | `new global::YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).ReadInput(new global::YamaEngine.Audio.MetaSounds.MetaSoundNode(), 1, 1)` |
| Audio | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 413 | im | `YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance.Eval` | `new global::YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).Eval(new global::YamaEngine.Audio.MetaSounds.MetaSoundNode(), 1, 1)` |
| Audio | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 413 | im | `YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance.IsTriggered` | `new global::YamaEngine.Audio.MetaSounds.MetaSoundGraphInstance(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).IsTriggered(new global::YamaEngine.Audio.MetaSounds.MetaSoundNode(), 1, 1)` |
| Audio | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 413 | im | `YamaEngine.Audio.MetaSounds.MetaSoundVoice.ReadSamples` | `new global::YamaEngine.Audio.MetaSounds.MetaSoundVoice(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).ReadSamples(new float[] { 1f }, 1, 1)` |
| Audio | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 413 | im | `YamaEngine.Audio.MetaSounds.MetaSoundVoice.RenderInto` | `new global::YamaEngine.Audio.MetaSounds.MetaSoundVoice(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).RenderInto(new float[] { 1f }, 1, 1, 1)` |
| Audio | `YamaEngine/Audio/MetaSounds/MetaSoundRuntime.cs` | 413 | im | `YamaEngine.Audio.MetaSounds.MetaSoundVoice.RenderToClip` | `new global::YamaEngine.Audio.MetaSounds.MetaSoundVoice(new global::YamaEngine.Audio.MetaSounds.MetaSoundGraph(), 1.0).RenderToClip(1f, 1)` |
| Build | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 104 | sm | `YamaEngine.Build.AdvancedCodeHealthAnalyzer.AnalyzeText` | `global::YamaEngine.Build.AdvancedCodeHealthAnalyzer.AnalyzeText("{}", "{}")` |
| Build | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 104 | im | `YamaEngine.Build.AdvancedBuildValidationPipeline.RequireSetting` | `new global::YamaEngine.Build.AdvancedBuildValidationPipeline().RequireSetting("{}", "{}")` |
| Build | `YamaEngine/Build/AdvancedBuildValidationAndCodeHealth.cs` | 104 | ip | `YamaEngine.Build.BuildValidationReport.Success` | `new global::YamaEngine.Build.BuildValidationReport().Success` |
| Build | `YamaEngine/Build/BuildConfiguration.cs` | 85 | ip | `YamaEngine.Build.BuildConfiguration.IconPath` | `new global::YamaEngine.Build.BuildConfiguration().IconPath` |
| Build | `YamaEngine/Build/BuildProfilerSystem.cs` | 510 | ip | `YamaEngine.Build.BuildTaskProfile.ThreadId` | `new global::YamaEngine.Build.BuildTaskProfile().ThreadId` |
| Build | `YamaEngine/Build/BuildProfilerSystem.cs` | 510 | ip | `YamaEngine.Build.BuildTaskProfile.StartTimeUtc` | `new global::YamaEngine.Build.BuildTaskProfile().StartTimeUtc` |
| Build | `YamaEngine/Build/DeploySystem.cs` | 908 | ip | `YamaEngine.Build.DeployConfig.Port` | `new global::YamaEngine.Build.DeployConfig().Port` |
| Build | `YamaEngine/Build/DeploySystem.cs` | 908 | ip | `YamaEngine.Build.DeployConfig.Username` | `new global::YamaEngine.Build.DeployConfig().Username` |
| Build | `YamaEngine/Build/HotUpdateSystem.cs` | 642 | ip | `YamaEngine.Build.HotUpdateConfig.VerifyKey` | `new global::YamaEngine.Build.HotUpdateConfig().VerifyKey` |
| Build | `YamaEngine/Build/HotUpdateSystem.cs` | 642 | ip | `YamaEngine.Build.PatchFileEntry.ChangeType` | `new global::YamaEngine.Build.PatchFileEntry().ChangeType` |
| Build | `YamaEngine/Build/PackageSystem.cs` | 886 | ip | `YamaEngine.Build.PackageConfig.IconPath` | `new global::YamaEngine.Build.PackageConfig().IconPath` |
| Build | `YamaEngine/Build/PackageSystem.cs` | 886 | ip | `YamaEngine.Build.PackageConfig.CrashReportEndpoint` | `new global::YamaEngine.Build.PackageConfig().CrashReportEndpoint` |
| Cel2D | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 154 | im | `YamaEngine.Cel2D.CelAnimationStateMachine2D.BindSprite` | `new global::YamaEngine.Cel2D.CelAnimationStateMachine2D().BindSprite(new global::YamaEngine.Cel2D.CelSpriteData())` |
| Cel2D | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 154 | im | `YamaEngine.Cel2D.CelAnimationStateMachine2D.Enter` | `new global::YamaEngine.Cel2D.CelAnimationStateMachine2D().Enter("{}")` |
| Cel2D | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 154 | im | `YamaEngine.Cel2D.CelAnimationStateMachine2D.Update` | `new global::YamaEngine.Cel2D.CelAnimationStateMachine2D().Update(1f)` |
| Cel2D | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 154 | im | `YamaEngine.Cel2D.CelAnimationStateMachine2D.Fire` | `new global::YamaEngine.Cel2D.CelAnimationStateMachine2D().Fire("{}")` |
| Cel2D | `YamaEngine/Cel2D/CelAnimationStateMachine2D.cs` | 154 | ip | `YamaEngine.Cel2D.CelAnimTransition2D.TriggerKey` | `new global::YamaEngine.Cel2D.CelAnimTransition2D().TriggerKey` |
| Character | `YamaEngine/Character/CharacterDNA.cs` | 561 | sm | `YamaEngine.Character.CharacterDNAExtensions.ComputeDifference` | `global::YamaEngine.Character.CharacterDNAExtensions.ComputeDifference(new global::YamaEngine.Character.CharacterDNA(), new global::YamaEngine.Character.CharacterDNA())` |
| Character | `YamaEngine/Character/CharacterDNA.cs` | 561 | sm | `YamaEngine.Character.CharacterDNAExtensions.DeepClone` | `global::YamaEngine.Character.CharacterDNAExtensions.DeepClone(new global::YamaEngine.Character.CharacterDNA())` |
| Character | `YamaEngine/Character/CharacterDNA.cs` | 561 | sm | `YamaEngine.Character.DnaPresetLibrary.ApplyPreset` | `global::YamaEngine.Character.DnaPresetLibrary.ApplyPreset(new global::YamaEngine.Character.CharacterDNA(), "{}")` |
| Character | `YamaEngine/Character/CharacterDNA.cs` | 561 | im | `YamaEngine.Character.DnaPreset.Instantiate` | `new global::YamaEngine.Character.DnaPreset().Instantiate()` |
| Character | `YamaEngine/Character/CharacterDNA.cs` | 561 | ip | `YamaEngine.Character.DnaMorphMapping.Invert` | `new global::YamaEngine.Character.DnaMorphMapping().Invert` |
| Character | `YamaEngine/Character/CharacterDNA.cs` | 561 | ip | `YamaEngine.Character.DnaMorphMapping.Offset` | `new global::YamaEngine.Character.DnaMorphMapping().Offset` |
| CodeEditing | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 431 | im | `YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.NewDocument` | `new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().NewDocument()` |
| CodeEditing | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 431 | im | `YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.SaveCurrentDocument` | `new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().SaveCurrentDocument()` |
| CodeEditing | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 431 | im | `YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.SaveAllDocuments` | `new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().SaveAllDocuments()` |
| CodeEditing | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 431 | im | `YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.RequestCompletion` | `new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().RequestCompletion(1)` |
| CodeEditing | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 431 | im | `YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.HideCompletion` | `new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().HideCompletion()` |
| CodeEditing | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 431 | im | `YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.RequestSignatureHelp` | `new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().RequestSignatureHelp(1)` |
| CodeEditing | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 431 | im | `YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.HideSignatureHelp` | `new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().HideSignatureHelp()` |
| CodeEditing | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 431 | im | `YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.RefreshDiagnostics` | `new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().RefreshDiagnostics()` |
| CodeEditing | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 431 | im | `YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.RefreshBreakpoints` | `new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().RefreshBreakpoints()` |
| CodeEditing | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 431 | im | `YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.FormatDocument` | `new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().FormatDocument()` |
| CodeEditing | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 431 | im | `YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.GetFoldRanges` | `new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().GetFoldRanges()` |
| CodeEditing | `YamaEngine/CodeEditing/CodeEditorViewModel.cs` | 431 | im | `YamaEngine.CodeEditing.CodeEditorViewModelAdvanced.FindAll` | `new global::YamaEngine.CodeEditing.CodeEditorViewModelAdvanced().FindAll("{}")` |
| CodeEditing | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 158 | im | `YamaEngine.CodeEditing.YamaDebugViewModel.ApplyCameraPose` | `new global::YamaEngine.CodeEditing.YamaDebugViewModel().ApplyCameraPose("{}")` |
| CodeEditing | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 158 | im | `YamaEngine.CodeEditing.YamaDebugViewModel.ApplyInspectorNodeCount` | `new global::YamaEngine.CodeEditing.YamaDebugViewModel().ApplyInspectorNodeCount(1)` |
| CodeEditing | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 158 | ip | `YamaEngine.CodeEditing.YamaDebugViewModel.DebugStateText` | `new global::YamaEngine.CodeEditing.YamaDebugViewModel().DebugStateText` |
| CodeEditing | `YamaEngine/CodeEditing/YamaDebugViewModel.cs` | 158 | ip | `YamaEngine.CodeEditing.YamaDebugViewModel.IsPaused` | `new global::YamaEngine.CodeEditing.YamaDebugViewModel().IsPaused` |
| Diagnostics | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 154 | ip | `YamaEngine.Diagnostics.ProjectDiagnosticsOptions.Assets` | `new global::YamaEngine.Diagnostics.ProjectDiagnosticsOptions().Assets` |
| Diagnostics | `YamaEngine/Diagnostics/EngineDiagnostics.cs` | 154 | ip | `YamaEngine.Diagnostics.ProjectDiagnosticsReport.Success` | `new global::YamaEngine.Diagnostics.ProjectDiagnosticsReport().Success` |
| ECS | `YamaEngine/ECS/ArchetypeGraph.cs` | 480 | im | `YamaEngine.ECS.ArchetypeGraph.Dispose` | `new global::YamaEngine.ECS.ArchetypeGraph(new global::YamaEngine.ECS.ArchetypeManager()).Dispose()` |
| ECS | `YamaEngine/ECS/ArchetypeGraph.cs` | 480 | im | `YamaEngine.ECS.ArchetypeGraph.ToDebugString` | `new global::YamaEngine.ECS.ArchetypeGraph(new global::YamaEngine.ECS.ArchetypeManager()).ToDebugString()` |
| ECS | `YamaEngine/ECS/ArchetypeGraph.cs` | 480 | ip | `YamaEngine.ECS.ArchetypeGraph.NodeCount` | `new global::YamaEngine.ECS.ArchetypeGraph(new global::YamaEngine.ECS.ArchetypeManager()).NodeCount` |
| ECS | `YamaEngine/ECS/ArchetypeGraph.cs` | 480 | ip | `YamaEngine.ECS.ArchetypeGraph.AddEdgeCount` | `new global::YamaEngine.ECS.ArchetypeGraph(new global::YamaEngine.ECS.ArchetypeManager()).AddEdgeCount` |
| ECS | `YamaEngine/ECS/ComponentChunkIterator.cs` | 792 | sm | `YamaEngine.ECS.ChunkIteratorExtensions.ToChunkArray` | `global::YamaEngine.ECS.ChunkIteratorExtensions.ToChunkArray(default(global::YamaEngine.ECS.ComponentChunkIterator))` |
| ECS | `YamaEngine/ECS/ComponentChunkIterator.cs` | 792 | sm | `YamaEngine.ECS.ChunkIteratorExtensions.WithIndex` | `global::YamaEngine.ECS.ChunkIteratorExtensions.WithIndex(default(global::YamaEngine.ECS.ComponentChunkIterator))` |
| ECS | `YamaEngine/ECS/SystemScheduler.cs` | 660 | im | `YamaEngine.ECS.SchedulerStats.ToString` | `new global::YamaEngine.ECS.SchedulerStats().ToString()` |
| ECS | `YamaEngine/ECS/SystemScheduler.cs` | 660 | ip | `YamaEngine.ECS.SchedulerStats.TotalSystemUpdates` | `new global::YamaEngine.ECS.SchedulerStats().TotalSystemUpdates` |
| ECS | `YamaEngine/ECS/SystemScheduler.cs` | 660 | ip | `YamaEngine.ECS.SchedulerStats.TotalErrors` | `new global::YamaEngine.ECS.SchedulerStats().TotalErrors` |
| Editor | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 445 | im | `YamaEngine.Editor.LevelEditor.PrefabInstance.AddOverride` | `new global::YamaEngine.Editor.LevelEditor.PrefabInstance().AddOverride("{}", "{}", "{}")` |
| Editor | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 445 | im | `YamaEngine.Editor.LevelEditor.PrefabInstance.RemoveOverride` | `new global::YamaEngine.Editor.LevelEditor.PrefabInstance().RemoveOverride("{}")` |
| Editor | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 445 | im | `YamaEngine.Editor.LevelEditor.PrefabInstance.GetOverriddenPaths` | `new global::YamaEngine.Editor.LevelEditor.PrefabInstance().GetOverriddenPaths()` |
| Editor | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 445 | im | `YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator.RegisterInstance` | `new global::YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator().RegisterInstance(new global::YamaEngine.Editor.LevelEditor.PrefabInstance())` |
| Editor | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 445 | im | `YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator.GetInstances` | `new global::YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator().GetInstances("{}")` |
| Editor | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 445 | im | `YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator.PropagateChanges` | `new global::YamaEngine.Editor.LevelEditor.PrefabUpdatePropagator().PropagateChanges("{}")` |
| Editor | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 445 | im | `YamaEngine.Editor.LevelEditor.PrefabVariant.MarkObjectAdded` | `new global::YamaEngine.Editor.LevelEditor.PrefabVariant().MarkObjectAdded("{}")` |
| Editor | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 445 | im | `YamaEngine.Editor.LevelEditor.PrefabVariant.MarkObjectRemoved` | `new global::YamaEngine.Editor.LevelEditor.PrefabVariant().MarkObjectRemoved("{}")` |
| Editor | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 445 | im | `YamaEngine.Editor.LevelEditor.PrefabWorkflowManager.CreateVariantFromInstance` | `new global::YamaEngine.Editor.LevelEditor.PrefabWorkflowManager().CreateVariantFromInstance(new global::YamaEngine.Editor.LevelEditor.PrefabInstance(), "{}", "{}")` |
| Editor | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 445 | ip | `YamaEngine.Editor.LevelEditor.PrefabInstance.IsNested` | `new global::YamaEngine.Editor.LevelEditor.PrefabInstance().IsNested` |
| Editor | `YamaEngine/Editor/LevelEditor/PrefabEditorWorkflow.cs` | 445 | ip | `YamaEngine.Editor.LevelEditor.PrefabInstance.IsLoadedInScene` | `new global::YamaEngine.Editor.LevelEditor.PrefabInstance().IsLoadedInScene` |
| GameFramework | `YamaEngine/GameFramework/GameObjectPool.cs` | 108 | im | `YamaEngine.GameFramework.GameObjectPool.Get` | `new global::YamaEngine.GameFramework.GameObjectPool(new global::YamaEngine.GameFramework.GameObjectReal(), 1, 1).Get()` |
| GameFramework | `YamaEngine/GameFramework/GameObjectPool.cs` | 108 | im | `YamaEngine.GameFramework.GameObjectPool.Release` | `new global::YamaEngine.GameFramework.GameObjectPool(new global::YamaEngine.GameFramework.GameObjectReal(), 1, 1).Release(new global::YamaEngine.GameFramework.GameObjectReal())` |
| GameFramework | `YamaEngine/GameFramework/GameObjectPool.cs` | 108 | im | `YamaEngine.GameFramework.GameObjectPool.ClearAvailable` | `new global::YamaEngine.GameFramework.GameObjectPool(new global::YamaEngine.GameFramework.GameObjectReal(), 1, 1).ClearAvailable()` |
| GameFramework | `YamaEngine/GameFramework/GameObjectPool.cs` | 108 | ip | `YamaEngine.GameFramework.GameObjectPool.AvailableCount` | `new global::YamaEngine.GameFramework.GameObjectPool(new global::YamaEngine.GameFramework.GameObjectReal(), 1, 1).AvailableCount` |
| GameFramework | `YamaEngine/GameFramework/GameObjectPool.cs` | 108 | ip | `YamaEngine.GameFramework.GameObjectPool.LeasedCount` | `new global::YamaEngine.GameFramework.GameObjectPool(new global::YamaEngine.GameFramework.GameObjectReal(), 1, 1).LeasedCount` |
| GameFramework | `YamaEngine/GameFramework/PackedScene.cs` | 60 | ip | `YamaEngine.GameFramework.PackedScene.Name` | `new global::YamaEngine.GameFramework.PackedScene(new global::YamaEngine.GameFramework.GameObjectReal()).Name` |
| GameFramework | `YamaEngine/GameFramework/PackedScene.cs` | 60 | ip | `YamaEngine.GameFramework.PackedScene.ChildCount` | `new global::YamaEngine.GameFramework.PackedScene(new global::YamaEngine.GameFramework.GameObjectReal()).ChildCount` |
| Gameplay | `YamaEngine/Gameplay/AchievementSystem.cs` | 268 | ip | `YamaEngine.Gameplay.AchievementDef.Hidden` | `new global::YamaEngine.Gameplay.AchievementDef().Hidden` |
| Gameplay | `YamaEngine/Gameplay/DialogueSystem.cs` | 1198 | im | `YamaEngine.Gameplay.DialogueCondition.Evaluate` | `new global::YamaEngine.Gameplay.DialogueCondition().Evaluate(new global::YamaEngine.Gameplay.DialogueSystem())` |
| Gameplay | `YamaEngine/Gameplay/DialogueSystem.cs` | 1198 | im | `YamaEngine.Gameplay.DialogueSpeaker.GetLocalizedDisplayName` | `new global::YamaEngine.Gameplay.DialogueSpeaker().GetLocalizedDisplayName()` |
| Gameplay | `YamaEngine/Gameplay/DialogueSystem.cs` | 1198 | im | `YamaEngine.Gameplay.DialogueChoice.GetLocalizedText` | `new global::YamaEngine.Gameplay.DialogueChoice().GetLocalizedText()` |
| Gameplay | `YamaEngine/Gameplay/DialogueSystem.cs` | 1198 | im | `YamaEngine.Gameplay.DialogueNode.GetLocalizedText` | `new global::YamaEngine.Gameplay.DialogueNode().GetLocalizedText()` |
| Gameplay | `YamaEngine/Gameplay/DialogueSystem.cs` | 1198 | im | `YamaEngine.Gameplay.DialogueGraph.AddNode` | `new global::YamaEngine.Gameplay.DialogueGraph().AddNode(new global::YamaEngine.Gameplay.DialogueNode())` |
| Gameplay | `YamaEngine/Gameplay/DialogueSystem.cs` | 1198 | im | `YamaEngine.Gameplay.DialogueGraph.AddSpeaker` | `new global::YamaEngine.Gameplay.DialogueGraph().AddSpeaker(new global::YamaEngine.Gameplay.DialogueSpeaker())` |
| Gameplay | `YamaEngine/Gameplay/DialogueSystem.cs` | 1198 | im | `YamaEngine.Gameplay.DialogueGraph.Validate` | `new global::YamaEngine.Gameplay.DialogueGraph().Validate()` |
| Gameplay | `YamaEngine/Gameplay/DialogueSystem.cs` | 1198 | im | `YamaEngine.Gameplay.DialogueHistory.Add` | `new global::YamaEngine.Gameplay.DialogueHistory().Add(new global::YamaEngine.Gameplay.DialogueHistoryEntry())` |
| Gameplay | `YamaEngine/Gameplay/DialogueSystem.cs` | 1198 | im | `YamaEngine.Gameplay.DialogueHistory.Clear` | `new global::YamaEngine.Gameplay.DialogueHistory().Clear()` |
| Gameplay | `YamaEngine/Gameplay/DialogueSystem.cs` | 1198 | im | `YamaEngine.Gameplay.DialogueHistory.ExportText` | `new global::YamaEngine.Gameplay.DialogueHistory().ExportText()` |
| Gameplay | `YamaEngine/Gameplay/DialogueSystem.cs` | 1198 | im | `YamaEngine.Gameplay.DialogueSystem.RegisterGraph` | `new global::YamaEngine.Gameplay.DialogueSystem().RegisterGraph(new global::YamaEngine.Gameplay.DialogueGraph())` |
| Gameplay | `YamaEngine/Gameplay/DialogueSystem.cs` | 1198 | im | `YamaEngine.Gameplay.DialogueSystem.SetVariable` | `new global::YamaEngine.Gameplay.DialogueSystem().SetVariable(new global::YamaEngine.Gameplay.DialogueVariable())` |
| Localization | `YamaEngine/Localization/LocalizationAssetSystem.cs` | 679 | ip | `YamaEngine.Localization.FontConfig.FallbackFont` | `new global::YamaEngine.Localization.FontConfig().FallbackFont` |
| Localization | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 540 | im | `YamaEngine.Localization.LocalizationBuildReport.ToString` | `new global::YamaEngine.Localization.LocalizationBuildReport().ToString()` |
| Localization | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 540 | ip | `YamaEngine.Localization.LocalizationBuildConfig.TargetLocales` | `new global::YamaEngine.Localization.LocalizationBuildConfig().TargetLocales` |
| Localization | `YamaEngine/Localization/LocalizationBuildPipeline.cs` | 540 | ip | `YamaEngine.Localization.LocalizationBuildPipeline.CurrentReport` | `new global::YamaEngine.Localization.LocalizationBuildPipeline().CurrentReport` |
| Modeling | `YamaEngine/Modeling/UVUnwrapper.cs` | 536 | sm | `YamaEngine.Modeling.UVUnwrapper.ProjectPlanar` | `global::YamaEngine.Modeling.UVUnwrapper.ProjectPlanar(new global::YamaEngine.Modeling.EditableMesh(), default(global::YamaEngine.Modeling.UvProjectionAxis))` |
| Modeling | `YamaEngine/Modeling/UVUnwrapper.cs` | 536 | sm | `YamaEngine.Modeling.UVUnwrapper.ProjectBox` | `global::YamaEngine.Modeling.UVUnwrapper.ProjectBox(new global::YamaEngine.Modeling.EditableMesh())` |
| Modeling | `YamaEngine/Modeling/UVUnwrapper.cs` | 536 | sm | `YamaEngine.Modeling.UVUnwrapper.ProjectSpherical` | `global::YamaEngine.Modeling.UVUnwrapper.ProjectSpherical(new global::YamaEngine.Modeling.EditableMesh())` |
| Modeling | `YamaEngine/Modeling/UVUnwrapper.cs` | 536 | sm | `YamaEngine.Modeling.UVUnwrapper.MarkSeamBySharpAngle` | `global::YamaEngine.Modeling.UVUnwrapper.MarkSeamBySharpAngle(new global::YamaEngine.Modeling.EditableMesh(), 1f)` |
| Modeling | `YamaEngine/Modeling/UVUnwrapper.cs` | 536 | ip | `YamaEngine.Modeling.MeshChart.VertexSet` | `new global::YamaEngine.Modeling.MeshChart().VertexSet` |
| Modeling | `YamaEngine/Modeling/UVUnwrapper.cs` | 536 | ip | `YamaEngine.Modeling.MeshChart.VertexList` | `new global::YamaEngine.Modeling.MeshChart().VertexList` |
| NPC | `YamaEngine/NPC/NpcDecisionSystem.cs` | 192 | im | `YamaEngine.NPC.NpcDecisionSystem.OnCreate` | `new global::YamaEngine.NPC.NpcDecisionSystem().OnCreate()` |
| NPC | `YamaEngine/NPC/NpcDecisionSystem.cs` | 192 | im | `YamaEngine.NPC.NpcDecisionSystem.OnDestroy` | `new global::YamaEngine.NPC.NpcDecisionSystem().OnDestroy()` |
| NPC | `YamaEngine/NPC/NpcDecisionSystem.cs` | 192 | im | `YamaEngine.NPC.NpcDecisionSystem.OnUpdate` | `new global::YamaEngine.NPC.NpcDecisionSystem().OnUpdate(1f)` |
| NPC | `YamaEngine/NPC/NpcDecisionSystem.cs` | 192 | im | `YamaEngine.NPC.NpcDecisionSystem.RegisterNpc` | `new global::YamaEngine.NPC.NpcDecisionSystem().RegisterNpc(new global::YamaEngine.NPC.NpcCharacter())` |
| NPC | `YamaEngine/NPC/NpcDecisionSystem.cs` | 192 | ip | `YamaEngine.NPC.NpcDecisionSystem.NpcCount` | `new global::YamaEngine.NPC.NpcDecisionSystem().NpcCount` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 142 | im | `YamaEngine.NPC.Runtime.NpcCharacterHost.DescribePersona` | `new global::YamaEngine.NPC.Runtime.NpcCharacterHost(new global::YamaEngine.NPC.NpcWorld()).DescribePersona("{}")` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 142 | im | `YamaEngine.NPC.Runtime.NpcCharacterHost.ReadValence` | `new global::YamaEngine.NPC.Runtime.NpcCharacterHost(new global::YamaEngine.NPC.NpcWorld()).ReadValence("{}")` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 142 | im | `YamaEngine.NPC.Runtime.NpcCharacterHost.ReadRelationship` | `new global::YamaEngine.NPC.Runtime.NpcCharacterHost(new global::YamaEngine.NPC.NpcWorld()).ReadRelationship("{}", "{}")` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 142 | im | `YamaEngine.NPC.Runtime.NpcCharacterHost.RecallSummary` | `new global::YamaEngine.NPC.Runtime.NpcCharacterHost(new global::YamaEngine.NPC.NpcWorld()).RecallSummary("{}", 1)` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 142 | im | `YamaEngine.NPC.Runtime.NpcCharacterHost.OnReflect` | `new global::YamaEngine.NPC.Runtime.NpcCharacterHost(new global::YamaEngine.NPC.NpcWorld()).OnReflect("{}", "{}", "{}", 1f)` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 142 | im | `YamaEngine.NPC.Runtime.NpcBrainExecutor.Bind` | `new global::YamaEngine.NPC.Runtime.NpcBrainExecutor().Bind("{}", new global::YamaEngine.NPC.NpcCharacter(), 1f)` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 142 | im | `YamaEngine.NPC.Runtime.NpcBrainExecutor.Apply` | `new global::YamaEngine.NPC.Runtime.NpcBrainExecutor().Apply(new global::YamaEngine.NPC.Runtime.NpcRtCommand())` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs` | 142 | im | `YamaEngine.NPC.Runtime.NpcBrainExecutor.Stop` | `new global::YamaEngine.NPC.Runtime.NpcBrainExecutor().Stop("{}")` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 176 | im | `YamaEngine.NPC.Runtime.NpcRtStraightPathSource.FindPath` | `new global::YamaEngine.NPC.Runtime.NpcRtStraightPathSource().FindPath(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One)` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 176 | im | `YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.WaypointCount` | `new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().WaypointCount("{}")` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 176 | im | `YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.ReplanCount` | `new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().ReplanCount("{}")` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 176 | im | `YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.CurrentWaypoint` | `new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().CurrentWaypoint("{}")` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 176 | im | `YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.SetDestination` | `new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().SetDestination("{}", global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One)` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 176 | im | `YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.Tick` | `new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().Tick("{}", global::System.Numerics.Vector3.One, 1f)` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 176 | im | `YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.Cancel` | `new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().Cancel("{}")` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 176 | im | `YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.Capture` | `new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().Capture(new global::YamaEngine.NPC.Runtime.NpcRtStateBag(), "{}")` |
| NPC | `YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs` | 176 | im | `YamaEngine.NPC.Runtime.NpcRtWaypointPlanner.Restore` | `new global::YamaEngine.NPC.Runtime.NpcRtWaypointPlanner().Restore(new global::YamaEngine.NPC.Runtime.NpcRtStateBag(), "{}")` |
| Network | `YamaEngine/Network/NetworkInterpolator.cs` | 994 | im | `YamaEngine.Network.ObjectInterpolator.AddSample` | `new global::YamaEngine.Network.ObjectInterpolator(1u, new global::YamaEngine.Network.InterpolationConfig()).AddSample(default(global::YamaEngine.Network.TimedSample))` |
| Network | `YamaEngine/Network/NetworkInterpolator.cs` | 994 | im | `YamaEngine.Network.ObjectInterpolator.GetInterpolatedValue` | `new global::YamaEngine.Network.ObjectInterpolator(1u, new global::YamaEngine.Network.InterpolationConfig()).GetInterpolatedValue(1L)` |
| Network | `YamaEngine/Network/NetworkInterpolator.cs` | 994 | im | `YamaEngine.Network.ObjectInterpolator.Clear` | `new global::YamaEngine.Network.ObjectInterpolator(1u, new global::YamaEngine.Network.InterpolationConfig()).Clear()` |
| Network | `YamaEngine/Network/NetworkInterpolator.cs` | 994 | im | `YamaEngine.Network.ObjectInterpolator.GetStatistics` | `new global::YamaEngine.Network.ObjectInterpolator(1u, new global::YamaEngine.Network.InterpolationConfig()).GetStatistics()` |
| Network | `YamaEngine/Network/NetworkInterpolator.cs` | 994 | im | `YamaEngine.Network.ObjectInterpolator.Dispose` | `new global::YamaEngine.Network.ObjectInterpolator(1u, new global::YamaEngine.Network.InterpolationConfig()).Dispose()` |
| Network | `YamaEngine/Network/NetworkInterpolator.cs` | 994 | im | `YamaEngine.Network.NetworkInterpolator.GetInterpolatedValue` | `new global::YamaEngine.Network.NetworkInterpolator().GetInterpolatedValue(1u)` |
| Network | `YamaEngine/Network/NetworkInterpolator.cs` | 994 | im | `YamaEngine.Network.NetworkInterpolator.Dispose` | `new global::YamaEngine.Network.NetworkInterpolator().Dispose()` |
| Network | `YamaEngine/Network/NetworkInterpolator.cs` | 994 | ip | `YamaEngine.Network.ObjectInterpolator.ObjectId` | `new global::YamaEngine.Network.ObjectInterpolator(1u, new global::YamaEngine.Network.InterpolationConfig()).ObjectId` |
| Network | `YamaEngine/Network/NetworkInterpolator.cs` | 994 | ip | `YamaEngine.Network.ObjectInterpolator.Config` | `new global::YamaEngine.Network.ObjectInterpolator(1u, new global::YamaEngine.Network.InterpolationConfig()).Config` |
| Network | `YamaEngine/Network/NetworkRPCReal.cs` | 944 | ip | `YamaEngine.Network.RPCDispatcherReal.TotalCallsSent` | `new global::YamaEngine.Network.RPCDispatcherReal(new global::YamaEngine.Network.RPCRegistryReal()).TotalCallsSent` |
| Network | `YamaEngine/Network/NetworkRPCReal.cs` | 944 | ip | `YamaEngine.Network.RPCDispatcherReal.TotalCallsReceived` | `new global::YamaEngine.Network.RPCDispatcherReal(new global::YamaEngine.Network.RPCRegistryReal()).TotalCallsReceived` |
| Network | `YamaEngine/Network/NetworkSessionManager.cs` | 278 | im | `YamaEngine.Network.NetworkSessionManager.LeaveRoom` | `new global::YamaEngine.Network.NetworkSessionManager().LeaveRoom(1)` |
| Network | `YamaEngine/Network/NetworkSessionManager.cs` | 278 | im | `YamaEngine.Network.NetworkSessionManager.Heartbeat` | `new global::YamaEngine.Network.NetworkSessionManager().Heartbeat(1, 1f)` |
| Network | `YamaEngine/Network/NetworkSessionManager.cs` | 278 | im | `YamaEngine.Network.NetworkSessionManager.Update` | `new global::YamaEngine.Network.NetworkSessionManager().Update(1f)` |
| Network | `YamaEngine/Network/NetworkSessionManager.cs` | 278 | im | `YamaEngine.Network.NetworkSessionManager.GetPlayerId` | `new global::YamaEngine.Network.NetworkSessionManager().GetPlayerId(1)` |
| Network | `YamaEngine/Network/NetworkSessionManager.cs` | 278 | im | `YamaEngine.Network.NetworkSessionManager.GetConnectionId` | `new global::YamaEngine.Network.NetworkSessionManager().GetConnectionId("{}")` |
| Network | `YamaEngine/Network/NetworkSessionManager.cs` | 278 | im | `YamaEngine.Network.NetworkSessionManager.Dispose` | `new global::YamaEngine.Network.NetworkSessionManager().Dispose()` |
| Network | `YamaEngine/Network/NetworkSessionManager.cs` | 278 | ip | `YamaEngine.Network.NetworkSessionManager.OnlinePlayerCount` | `new global::YamaEngine.Network.NetworkSessionManager().OnlinePlayerCount` |
| Particles | `YamaEngine/Particles/FlowVFXSystem.cs` | 2019 | im | `YamaEngine.Particles.FlowVFXParameterStore.RegisterSystemParameter` | `new global::YamaEngine.Particles.FlowVFXParameterStore().RegisterSystemParameter("{}", default(global::YamaEngine.Particles.FlowVFXParameterType))` |
| Particles | `YamaEngine/Particles/FlowVFXSystem.cs` | 2019 | im | `YamaEngine.Particles.FlowVFXParameterStore.RegisterEmitterParameter` | `new global::YamaEngine.Particles.FlowVFXParameterStore().RegisterEmitterParameter("{}", "{}", default(global::YamaEngine.Particles.FlowVFXParameterType))` |
| Particles | `YamaEngine/Particles/FlowVFXSystem.cs` | 2019 | im | `YamaEngine.Particles.FlowVFXParameterStore.RegisterModuleParameter` | `new global::YamaEngine.Particles.FlowVFXParameterStore().RegisterModuleParameter("{}", "{}", "{}", default(global::YamaEngine.Particles.FlowVFXParameterType))` |
| Particles | `YamaEngine/Particles/FlowVFXSystem.cs` | 2019 | im | `YamaEngine.Particles.FlowVFXParameterStore.GetSystemParameter` | `new global::YamaEngine.Particles.FlowVFXParameterStore().GetSystemParameter("{}")` |
| Particles | `YamaEngine/Particles/FlowVFXSystem.cs` | 2019 | im | `YamaEngine.Particles.FlowVFXParameterStore.SetFloat` | `new global::YamaEngine.Particles.FlowVFXParameterStore().SetFloat("{}", 1f)` |
| Particles | `YamaEngine/Particles/FlowVFXSystem.cs` | 2019 | im | `YamaEngine.Particles.FlowVFXParameterStore.SetVector3` | `new global::YamaEngine.Particles.FlowVFXParameterStore().SetVector3("{}", global::System.Numerics.Vector3.One)` |
| Particles | `YamaEngine/Particles/FlowVFXSystem.cs` | 2019 | im | `YamaEngine.Particles.FlowVFXParameterStore.SetColor` | `new global::YamaEngine.Particles.FlowVFXParameterStore().SetColor("{}", global::System.Numerics.Vector4.One)` |
| Particles | `YamaEngine/Particles/FlowVFXSystem.cs` | 2019 | im | `YamaEngine.Particles.FlowVFXParameterStore.MarkDirty` | `new global::YamaEngine.Particles.FlowVFXParameterStore().MarkDirty("{}")` |
| Particles | `YamaEngine/Particles/FlowVFXSystem.cs` | 2019 | im | `YamaEngine.Particles.FlowVFXParameterStore.MarkAllDirty` | `new global::YamaEngine.Particles.FlowVFXParameterStore().MarkAllDirty()` |
| Particles | `YamaEngine/Particles/FlowVFXSystem.cs` | 2019 | im | `YamaEngine.Particles.FlowVFXParameterStore.AddBinding` | `new global::YamaEngine.Particles.FlowVFXParameterStore().AddBinding("{}", default(global::YamaEngine.Particles.FlowVFXParameterType), 1u, 1u)` |
| Particles | `YamaEngine/Particles/FlowVFXSystem.cs` | 2019 | im | `YamaEngine.Particles.FlowVFXParameterStore.GetConstantBuffer` | `new global::YamaEngine.Particles.FlowVFXParameterStore().GetConstantBuffer(1u)` |
| Particles | `YamaEngine/Particles/FlowVFXSystem.cs` | 2019 | im | `YamaEngine.Particles.FlowVFXParameterStore.Dispose` | `new global::YamaEngine.Particles.FlowVFXParameterStore().Dispose()` |
| Physics | `YamaEngine/Physics/ClothSimulationSystem.cs` | 488 | im | `YamaEngine.Physics.ClothSimulationSystem.AddConstraint` | `new global::YamaEngine.Physics.ClothSimulationSystem().AddConstraint(1, 1, 1f, default(global::YamaEngine.Physics.ClothPBDConstraintType), 1f)` |
| Physics | `YamaEngine/Physics/ClothSimulationSystem.cs` | 488 | im | `YamaEngine.Physics.ClothSimulationSystem.PinParticle` | `new global::YamaEngine.Physics.ClothSimulationSystem().PinParticle(1)` |
| Physics | `YamaEngine/Physics/ClothSimulationSystem.cs` | 488 | im | `YamaEngine.Physics.ClothSimulationSystem.UnpinParticle` | `new global::YamaEngine.Physics.ClothSimulationSystem().UnpinParticle(1, 1f)` |
| Physics | `YamaEngine/Physics/ClothSimulationSystem.cs` | 488 | im | `YamaEngine.Physics.ClothSimulationSystem.Step` | `new global::YamaEngine.Physics.ClothSimulationSystem().Step(1f)` |
| Physics | `YamaEngine/Physics/ClothSimulationSystem.cs` | 488 | im | `YamaEngine.Physics.ClothSimulationSystem.GetPositions` | `new global::YamaEngine.Physics.ClothSimulationSystem().GetPositions()` |
| Physics | `YamaEngine/Physics/ClothSimulationSystem.cs` | 488 | im | `YamaEngine.Physics.ClothSimulationSystem.GetTornConstraintCount` | `new global::YamaEngine.Physics.ClothSimulationSystem().GetTornConstraintCount()` |
| Physics | `YamaEngine/Physics/ClothSimulationSystem.cs` | 488 | im | `YamaEngine.Physics.ClothSimulationSystem.ApplyForce` | `new global::YamaEngine.Physics.ClothSimulationSystem().ApplyForce(1, global::System.Numerics.Vector3.One)` |
| Physics | `YamaEngine/Physics/ClothSimulationSystem.cs` | 488 | ip | `YamaEngine.Physics.ClothSimulationSystem.BoundaryMin` | `new global::YamaEngine.Physics.ClothSimulationSystem().BoundaryMin` |
| Physics | `YamaEngine/Physics/ClothSimulationSystem.cs` | 488 | ip | `YamaEngine.Physics.ClothSimulationSystem.BoundaryMax` | `new global::YamaEngine.Physics.ClothSimulationSystem().BoundaryMax` |
| Physics | `YamaEngine/Physics/PhysicsDebugger.cs` | 2572 | sm | `YamaEngine.Physics.DebugColors.ForBodyState` | `global::YamaEngine.Physics.DebugColors.ForBodyState(default(global::YamaEngine.Physics.BodyDebugState))` |
| Physics | `YamaEngine/Physics/PhysicsDebugger.cs` | 2572 | sm | `YamaEngine.Physics.DebugColors.ForCollisionSeverity` | `global::YamaEngine.Physics.DebugColors.ForCollisionSeverity(default(global::YamaEngine.Physics.CollisionSeverity))` |
| Physics | `YamaEngine/Physics/PhysicsDebugger.cs` | 2572 | sm | `YamaEngine.Physics.PhysicsDebugger.CompareSnapshots` | `global::YamaEngine.Physics.PhysicsDebugger.CompareSnapshots(new global::YamaEngine.Physics.DebugSnapshot(), new global::YamaEngine.Physics.DebugSnapshot())` |
| Physics | `YamaEngine/Physics/PhysicsDebugger.cs` | 2572 | im | `YamaEngine.Physics.DebugDrawConfig.Clone` | `new global::YamaEngine.Physics.DebugDrawConfig().Clone()` |
| Physics | `YamaEngine/Physics/PhysicsDebugger.cs` | 2572 | im | `YamaEngine.Physics.PhysicsDebugger.Dispose` | `new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).Dispose()` |
| Physics | `YamaEngine/Physics/PhysicsDebugger.cs` | 2572 | im | `YamaEngine.Physics.PhysicsDebugger.BeginFrame` | `new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).BeginFrame()` |
| Physics | `YamaEngine/Physics/PhysicsDebugger.cs` | 2572 | im | `YamaEngine.Physics.PhysicsDebugger.EndFrame` | `new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).EndFrame()` |
| Physics | `YamaEngine/Physics/PhysicsDebugger.cs` | 2572 | im | `YamaEngine.Physics.PhysicsDebugger.UpdateTime` | `new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).UpdateTime(1.0)` |
| Physics | `YamaEngine/Physics/PhysicsDebugger.cs` | 2572 | im | `YamaEngine.Physics.PhysicsDebugger.DrawAxes` | `new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).DrawAxes(global::System.Numerics.Vector3.One, 1f, true)` |
| Physics | `YamaEngine/Physics/PhysicsDebugger.cs` | 2572 | im | `YamaEngine.Physics.PhysicsDebugger.ClearPersistent` | `new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).ClearPersistent()` |
| Physics | `YamaEngine/Physics/PhysicsDebugger.cs` | 2572 | im | `YamaEngine.Physics.PhysicsDebugger.LogWarning` | `new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).LogWarning("{}")` |
| Physics | `YamaEngine/Physics/PhysicsDebugger.cs` | 2572 | im | `YamaEngine.Physics.PhysicsDebugger.SetWarningLifetime` | `new global::YamaEngine.Physics.PhysicsDebugger(new global::YamaEngine.Physics.DebugDrawConfig()).SetWarningLifetime(1f)` |
| Physics | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 607 | im | `YamaEngine.Physics.EnhancedPhysicsBody.ApplyImpulse` | `new global::YamaEngine.Physics.EnhancedPhysicsBody(1).ApplyImpulse(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One)` |
| Physics | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 607 | im | `YamaEngine.Physics.PhysicsEngineEnhanced.Step` | `new global::YamaEngine.Physics.PhysicsEngineEnhanced().Step(1f)` |
| Physics | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 607 | im | `YamaEngine.Physics.PhysicsEngineEnhanced.Raycast` | `new global::YamaEngine.Physics.PhysicsEngineEnhanced().Raycast(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One, 1f)` |
| Physics | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 607 | im | `YamaEngine.Physics.PhysicsEngineEnhanced.SphereCast` | `new global::YamaEngine.Physics.PhysicsEngineEnhanced().SphereCast(global::System.Numerics.Vector3.One, 1f, global::System.Numerics.Vector3.One, 1f)` |
| Physics | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 607 | im | `YamaEngine.Physics.PhysicsEngineEnhanced.GenerateDebugLines` | `new global::YamaEngine.Physics.PhysicsEngineEnhanced().GenerateDebugLines()` |
| Physics | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 607 | ip | `YamaEngine.Physics.EnhancedPhysicsBody.IsStatic` | `new global::YamaEngine.Physics.EnhancedPhysicsBody(1).IsStatic` |
| Physics | `YamaEngine/Physics/PhysicsEngineEnhanced.cs` | 607 | ip | `YamaEngine.Physics.EnhancedPhysicsBody.IsKinematic` | `new global::YamaEngine.Physics.EnhancedPhysicsBody(1).IsKinematic` |
| Physics | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 275 | im | `YamaEngine.Physics.Real.PhysicsComponent.ApplyForce` | `new global::YamaEngine.Physics.Real.PhysicsComponent().ApplyForce(global::System.Numerics.Vector3.One)` |
| Physics | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 275 | im | `YamaEngine.Physics.Real.PhysicsComponent.ApplyForceAtPoint` | `new global::YamaEngine.Physics.Real.PhysicsComponent().ApplyForceAtPoint(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One)` |
| Physics | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 275 | im | `YamaEngine.Physics.Real.PhysicsComponent.ApplyImpulse` | `new global::YamaEngine.Physics.Real.PhysicsComponent().ApplyImpulse(global::System.Numerics.Vector3.One)` |
| Physics | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 275 | im | `YamaEngine.Physics.Real.PhysicsComponent.ApplyImpulseAtPoint` | `new global::YamaEngine.Physics.Real.PhysicsComponent().ApplyImpulseAtPoint(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One)` |
| Physics | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 275 | im | `YamaEngine.Physics.Real.PhysicsComponent.SetVelocity` | `new global::YamaEngine.Physics.Real.PhysicsComponent().SetVelocity(global::System.Numerics.Vector3.One)` |
| Physics | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 275 | im | `YamaEngine.Physics.Real.PhysicsComponent.SetAngularVelocity` | `new global::YamaEngine.Physics.Real.PhysicsComponent().SetAngularVelocity(global::System.Numerics.Vector3.One)` |
| Physics | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 275 | im | `YamaEngine.Physics.Real.PhysicsComponent.WakeUp` | `new global::YamaEngine.Physics.Real.PhysicsComponent().WakeUp()` |
| Physics | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 275 | im | `YamaEngine.Physics.Real.PhysicsComponent.SetStatic` | `new global::YamaEngine.Physics.Real.PhysicsComponent().SetStatic()` |
| Physics | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 275 | im | `YamaEngine.Physics.Real.PhysicsComponent.Dispose` | `new global::YamaEngine.Physics.Real.PhysicsComponent().Dispose()` |
| Physics | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 275 | ip | `YamaEngine.Physics.Real.PhysicsComponent.Name` | `new global::YamaEngine.Physics.Real.PhysicsComponent().Name` |
| Physics | `YamaEngine/Physics/Real/PhysicsComponent.cs` | 275 | ip | `YamaEngine.Physics.Real.PhysicsComponent.Material` | `new global::YamaEngine.Physics.Real.PhysicsComponent().Material` |
| Physics | `YamaEngine/Physics/RopeSimulationSystem.cs` | 623 | im | `YamaEngine.Physics.RopeSimulationSystem.SetWind` | `new global::YamaEngine.Physics.RopeSimulationSystem().SetWind(1f, global::System.Numerics.Vector3.One)` |
| Physics | `YamaEngine/Physics/RopeSimulationSystem.cs` | 623 | im | `YamaEngine.Physics.RopeSimulationSystem.EnableBendConstraint` | `new global::YamaEngine.Physics.RopeSimulationSystem().EnableBendConstraint(true, 1f)` |
| Physics | `YamaEngine/Physics/RopeSimulationSystem.cs` | 623 | im | `YamaEngine.Physics.RopeSimulationSystem.AddNode` | `new global::YamaEngine.Physics.RopeSimulationSystem().AddNode(global::System.Numerics.Vector3.One, 1f, 1f)` |
| Physics | `YamaEngine/Physics/RopeSimulationSystem.cs` | 623 | im | `YamaEngine.Physics.RopeSimulationSystem.AddSegment` | `new global::YamaEngine.Physics.RopeSimulationSystem().AddSegment(1, 1, 1f, 1f)` |
| Physics | `YamaEngine/Physics/RopeSimulationSystem.cs` | 623 | im | `YamaEngine.Physics.RopeSimulationSystem.Step` | `new global::YamaEngine.Physics.RopeSimulationSystem().Step(1f)` |
| Physics | `YamaEngine/Physics/RopeSimulationSystem.cs` | 623 | im | `YamaEngine.Physics.RopeSimulationSystem.GetNodePosition` | `new global::YamaEngine.Physics.RopeSimulationSystem().GetNodePosition(1)` |
| Physics | `YamaEngine/Physics/RopeSimulationSystem.cs` | 623 | im | `YamaEngine.Physics.RopeSimulationSystem.SetNodePosition` | `new global::YamaEngine.Physics.RopeSimulationSystem().SetNodePosition(1, global::System.Numerics.Vector3.One)` |
| Physics | `YamaEngine/Physics/RopeSimulationSystem.cs` | 623 | im | `YamaEngine.Physics.RopeSimulationSystem.PinNode` | `new global::YamaEngine.Physics.RopeSimulationSystem().PinNode(1)` |
| Physics | `YamaEngine/Physics/RopeSimulationSystem.cs` | 623 | im | `YamaEngine.Physics.RopeSimulationSystem.UnpinNode` | `new global::YamaEngine.Physics.RopeSimulationSystem().UnpinNode(1)` |
| Physics | `YamaEngine/Physics/RopeSimulationSystem.cs` | 623 | im | `YamaEngine.Physics.RopeSimulationSystem.ApplyImpulse` | `new global::YamaEngine.Physics.RopeSimulationSystem().ApplyImpulse(1, global::System.Numerics.Vector3.One)` |
| Physics | `YamaEngine/Physics/RopeSimulationSystem.cs` | 623 | im | `YamaEngine.Physics.RopeSimulationSystem.ApplyForce` | `new global::YamaEngine.Physics.RopeSimulationSystem().ApplyForce(1, global::System.Numerics.Vector3.One, 1f)` |
| Physics | `YamaEngine/Physics/RopeSimulationSystem.cs` | 623 | im | `YamaEngine.Physics.RopeSimulationSystem.GetPositions` | `new global::YamaEngine.Physics.RopeSimulationSystem().GetPositions()` |
| Physics | `YamaEngine/Physics/UnityJointSystem.cs` | 446 | sm | `YamaEngine.Physics.UnityFixedJoint.Create` | `global::YamaEngine.Physics.UnityFixedJoint.Create(default(global::YamaEngine.Physics.PhysicsSystemHandle), 1u, 1u)` |
| PluginSystem | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 806 | im | `YamaEngine.PluginSystem.PatchContext.SetReturnValue` | `new global::YamaEngine.PluginSystem.PatchContext().SetReturnValue(null)` |
| PluginSystem | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 806 | im | `YamaEngine.PluginSystem.PatchContext.SetArgument` | `new global::YamaEngine.PluginSystem.PatchContext().SetArgument(1, null)` |
| PluginSystem | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 806 | ip | `YamaEngine.PluginSystem.PatchContext.ReturnValue` | `new global::YamaEngine.PluginSystem.PatchContext().ReturnValue` |
| PluginSystem | `YamaEngine/PluginSystem/ContentPatchSystem.cs` | 806 | ip | `YamaEngine.PluginSystem.PatchContext.Instance` | `new global::YamaEngine.PluginSystem.PatchContext().Instance` |
| PluginSystem | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 1073 | ip | `YamaEngine.PluginSystem.MarketPluginInfo.DownloadSize` | `new global::YamaEngine.PluginSystem.MarketPluginInfo().DownloadSize` |
| PluginSystem | `YamaEngine/PluginSystem/PluginMarketSystem.cs` | 1073 | ip | `YamaEngine.PluginSystem.MarketPluginInfo.DownloadCount` | `new global::YamaEngine.PluginSystem.MarketPluginInfo().DownloadCount` |
| Reality | `YamaEngine/Reality/ContactFriction.cs` | 54 | sm | `YamaEngine.Reality.ContactFriction.InsideCone` | `global::YamaEngine.Reality.ContactFriction.InsideCone(default(global::YamaEngine.Reality.RVec3), 1f, 1f)` |
| Reality | `YamaEngine/Reality/YrFluidRigid.cs` | 74 | sm | `YamaEngine.Reality.YrFluidRigid.SurfaceVelocity` | `global::YamaEngine.Reality.YrFluidRigid.SurfaceVelocity(new global::YamaEngine.Reality.RigidBody3D(), default(global::YamaEngine.Reality.RVec3))` |
| Reality | `YamaEngine/Reality/YrShapeMatch.cs` | 125 | im | `YamaEngine.Reality.YrShapeMatch.Solve` | `new global::YamaEngine.Reality.YrShapeMatch().Solve(new float[] { 1f }, new float[] { 1f }, new float[] { 1f })` |
| Reality | `YamaEngine/Reality/YrShapeMatch.cs` | 125 | ip | `YamaEngine.Reality.YrShapeMatch.Count` | `new global::YamaEngine.Reality.YrShapeMatch().Count` |
| Reality | `YamaEngine/Reality/YrVolumeConstraint.cs` | 106 | im | `YamaEngine.Reality.YrVolumeConstraint.Volume` | `new global::YamaEngine.Reality.YrVolumeConstraint().Volume(1, new float[] { 1f }, new float[] { 1f }, new float[] { 1f })` |
| Reality | `YamaEngine/Reality/YrVolumeConstraint.cs` | 106 | im | `YamaEngine.Reality.YrVolumeConstraint.TotalVolume` | `new global::YamaEngine.Reality.YrVolumeConstraint().TotalVolume(new float[] { 1f }, new float[] { 1f }, new float[] { 1f })` |
| Reality | `YamaEngine/Reality/YrVolumeConstraint.cs` | 106 | im | `YamaEngine.Reality.YrVolumeConstraint.Gradients` | `new global::YamaEngine.Reality.YrVolumeConstraint().Gradients(1, new float[] { 1f }, new float[] { 1f }, new float[] { 1f })` |
| Reality | `YamaEngine/Reality/YrVolumeConstraint.cs` | 106 | ip | `YamaEngine.Reality.YrVolumeConstraint.TetrahedronCount` | `new global::YamaEngine.Reality.YrVolumeConstraint().TetrahedronCount` |
| Reality | `YamaEngine/Reality/YrVolumeConstraint.cs` | 106 | ip | `YamaEngine.Reality.YrVolumeConstraint.Compliance` | `new global::YamaEngine.Reality.YrVolumeConstraint().Compliance` |
| Rendering | `YamaEngine/Rendering/DepthOfFieldProcessor.cs` | 264 | im | `YamaEngine.Rendering.DOFProcessorConfig.ComputeCoCPhysical` | `new global::YamaEngine.Rendering.DOFProcessorConfig().ComputeCoCPhysical(1f, 1f, 1f, 1f)` |
| Rendering | `YamaEngine/Rendering/DepthOfFieldProcessor.cs` | 264 | im | `YamaEngine.Rendering.DOFProcessorConfig.ComputeCoCSmoothstep` | `new global::YamaEngine.Rendering.DOFProcessorConfig().ComputeCoCSmoothstep(1f)` |
| Rendering | `YamaEngine/Rendering/EyeRenderingSystem.cs` | 317 | sm | `YamaEngine.Rendering.IrisRefraction.RefractIrisUV` | `global::YamaEngine.Rendering.IrisRefraction.RefractIrisUV(global::System.Numerics.Vector2.One, 1f, 1f)` |
| Rendering | `YamaEngine/Rendering/EyeRenderingSystem.cs` | 317 | sm | `YamaEngine.Rendering.IrisRefraction.ComputeCorneaNormal` | `global::YamaEngine.Rendering.IrisRefraction.ComputeCorneaNormal(global::System.Numerics.Vector2.One, global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One)` |
| Rendering | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 934 | sm | `YamaEngine.Rendering.LightweightLightingConfig.AutoDetect` | `global::YamaEngine.Rendering.LightweightLightingConfig.AutoDetect(1, 1)` |
| Rendering | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 934 | sm | `YamaEngine.Rendering.ToneMapper.ACESFilm` | `global::YamaEngine.Rendering.ToneMapper.ACESFilm(global::System.Numerics.Vector3.One, 1f)` |
| Rendering | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 934 | sm | `YamaEngine.Rendering.ToneMapper.Reinhard` | `global::YamaEngine.Rendering.ToneMapper.Reinhard(global::System.Numerics.Vector3.One, 1f)` |
| Rendering | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 934 | sm | `YamaEngine.Rendering.ToneMapper.Linear` | `global::YamaEngine.Rendering.ToneMapper.Linear(global::System.Numerics.Vector3.One, 1f)` |
| Rendering | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 934 | im | `YamaEngine.Rendering.LUTColorGrading.UpdateLUT` | `new global::YamaEngine.Rendering.LUTColorGrading(new global::YamaEngine.Rendering.LightweightLightingConfig()).UpdateLUT()` |
| Rendering | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 934 | im | `YamaEngine.Rendering.LUTColorGrading.SampleLUT` | `new global::YamaEngine.Rendering.LUTColorGrading(new global::YamaEngine.Rendering.LightweightLightingConfig()).SampleLUT(global::System.Numerics.Vector3.One)` |
| Rendering | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 934 | im | `YamaEngine.Rendering.LUTColorGrading.LoadPreset` | `new global::YamaEngine.Rendering.LUTColorGrading(new global::YamaEngine.Rendering.LightweightLightingConfig()).LoadPreset(default(global::YamaEngine.Rendering.ColorGradingPreset))` |
| Rendering | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 934 | im | `YamaEngine.Rendering.VolumetricLightBeam.ComputeBeamContribution` | `new global::YamaEngine.Rendering.VolumetricLightBeam(new global::YamaEngine.Rendering.LightweightLightingConfig()).ComputeBeamContribution(global::System.Numerics.Vector3.One)` |
| Rendering | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 934 | im | `YamaEngine.Rendering.AtmosphericScatteringApprox.ComputeSkyColor` | `new global::YamaEngine.Rendering.AtmosphericScatteringApprox(new global::YamaEngine.Rendering.LightweightLightingConfig()).ComputeSkyColor(global::System.Numerics.Vector3.One)` |
| Rendering | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 934 | im | `YamaEngine.Rendering.AtmosphericScatteringApprox.ComputeFogColor` | `new global::YamaEngine.Rendering.AtmosphericScatteringApprox(new global::YamaEngine.Rendering.LightweightLightingConfig()).ComputeFogColor(global::System.Numerics.Vector3.One, 1f, 1f)` |
| Rendering | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 934 | im | `YamaEngine.Rendering.LightweightBloom.Composite` | `new global::YamaEngine.Rendering.LightweightBloom(new global::YamaEngine.Rendering.LightweightLightingConfig()).Composite(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One)` |
| Rendering | `YamaEngine/Rendering/LightweightLightingSystem.cs` | 934 | im | `YamaEngine.Rendering.LightweightLightingPipeline.EstimateCostMS` | `new global::YamaEngine.Rendering.LightweightLightingPipeline().EstimateCostMS(1, 1)` |
| Rendering | `YamaEngine/Rendering/MotionBlurSystem.cs` | 222 | im | `YamaEngine.Rendering.CameraMotionData.CalculateVelocities` | `new global::YamaEngine.Rendering.CameraMotionData().CalculateVelocities(1f)` |
| Rendering | `YamaEngine/Rendering/MotionBlurSystem.cs` | 222 | im | `YamaEngine.Rendering.CameraMotionData.EstimateMaxScreenVelocity` | `new global::YamaEngine.Rendering.CameraMotionData().EstimateMaxScreenVelocity(1, 1f)` |
| Rendering | `YamaEngine/Rendering/MotionBlurSystem.cs` | 222 | ip | `YamaEngine.Rendering.CameraMotionData.AngularVelocity` | `new global::YamaEngine.Rendering.CameraMotionData().AngularVelocity` |
| Rendering | `YamaEngine/Rendering/MotionBlurSystem.cs` | 222 | ip | `YamaEngine.Rendering.CameraMotionData.LinearVelocity` | `new global::YamaEngine.Rendering.CameraMotionData().LinearVelocity` |
| Rendering | `YamaEngine/Rendering/MultiResolutionRenderer.cs` | 301 | im | `YamaEngine.Rendering.ResolutionRegion.ContainsPoint` | `new global::YamaEngine.Rendering.ResolutionRegion().ContainsPoint(1f, 1f)` |
| Rendering | `YamaEngine/Rendering/MultiResolutionRenderer.cs` | 301 | im | `YamaEngine.Rendering.ResolutionRegion.GetWeight` | `new global::YamaEngine.Rendering.ResolutionRegion().GetWeight(1f, 1f)` |
| Rendering | `YamaEngine/Rendering/RenderGapAudit.cs` | 192 | im | `YamaEngine.Rendering.RenderGapReport.Summary` | `new global::YamaEngine.Rendering.RenderGapReport().Summary()` |
| Rendering | `YamaEngine/Rendering/RenderGapAudit.cs` | 192 | ip | `YamaEngine.Rendering.RenderGapReport.GapCount` | `new global::YamaEngine.Rendering.RenderGapReport().GapCount` |
| Rendering | `YamaEngine/Rendering/ScreenSpaceReflections.cs` | 1061 | im | `YamaEngine.Rendering.HZBBuilder.Build` | `new global::YamaEngine.Rendering.HZBBuilder(new global::YamaEngine.Rendering.ScreenSpaceReflectionConfig()).Build(new float[] { 1f }, 1, 1)` |
| Rendering | `YamaEngine/Rendering/ScreenSpaceReflections.cs` | 1061 | im | `YamaEngine.Rendering.HZBBuilder.SampleDepth` | `new global::YamaEngine.Rendering.HZBBuilder(new global::YamaEngine.Rendering.ScreenSpaceReflectionConfig()).SampleDepth(1, 1f, 1f)` |
| Rendering | `YamaEngine/Rendering/ScreenSpaceReflections.cs` | 1061 | im | `YamaEngine.Rendering.FSR2Upscaler.ResetHistory` | `new global::YamaEngine.Rendering.FSR2Upscaler(new global::YamaEngine.Rendering.ScreenSpaceReflectionConfig()).ResetHistory()` |
| Rendering | `YamaEngine/Rendering/ScreenSpaceReflections.cs` | 1061 | ip | `YamaEngine.Rendering.HZBBuilder.MipLevels` | `new global::YamaEngine.Rendering.HZBBuilder(new global::YamaEngine.Rendering.ScreenSpaceReflectionConfig()).MipLevels` |
| Rendering | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 1180 | im | `YamaEngine.Rendering.VSMPageTable.RequestPage` | `new global::YamaEngine.Rendering.VSMPageTable(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).RequestPage(1, 1, 1, 1, 1)` |
| Rendering | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 1180 | im | `YamaEngine.Rendering.VSMPageTable.MarkPageResident` | `new global::YamaEngine.Rendering.VSMPageTable(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).MarkPageResident(1L)` |
| Rendering | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 1180 | im | `YamaEngine.Rendering.VSMPageTable.MarkPageDirty` | `new global::YamaEngine.Rendering.VSMPageTable(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).MarkPageDirty(1L, 1)` |
| Rendering | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 1180 | im | `YamaEngine.Rendering.VSMPageTable.MarkAllDirty` | `new global::YamaEngine.Rendering.VSMPageTable(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).MarkAllDirty(1)` |
| Rendering | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 1180 | im | `YamaEngine.Rendering.VSMPageTable.FindPhysicalPage` | `new global::YamaEngine.Rendering.VSMPageTable(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).FindPhysicalPage(1, 1, 1, 1)` |
| Rendering | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 1180 | im | `YamaEngine.Rendering.VSMPageTable.GetPagesNeedingRasterization` | `new global::YamaEngine.Rendering.VSMPageTable(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).GetPagesNeedingRasterization()` |
| Rendering | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 1180 | im | `YamaEngine.Rendering.VSMPageTable.GetClippedRangeUV` | `new global::YamaEngine.Rendering.VSMPageTable(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).GetClippedRangeUV(global::System.Numerics.Vector2.One, 1, 1)` |
| Rendering | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 1180 | im | `YamaEngine.Rendering.VisibilityCache.BeginFrame` | `new global::YamaEngine.Rendering.VisibilityCache(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).BeginFrame()` |
| Rendering | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 1180 | im | `YamaEngine.Rendering.VisibilityCache.IsPageCached` | `new global::YamaEngine.Rendering.VisibilityCache(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).IsPageCached(1L)` |
| Rendering | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 1180 | im | `YamaEngine.Rendering.VisibilityCache.EndFrame` | `new global::YamaEngine.Rendering.VisibilityCache(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).EndFrame()` |
| Rendering | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 1180 | im | `YamaEngine.Rendering.VisibilityCache.GetHitRate` | `new global::YamaEngine.Rendering.VisibilityCache(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).GetHitRate()` |
| Rendering | `YamaEngine/Rendering/SparseShadowAtlas.cs` | 1180 | im | `YamaEngine.Rendering.PageStreaming.EnqueueRequest` | `new global::YamaEngine.Rendering.PageStreaming(new global::YamaEngine.Rendering.SparseShadowAtlasConfig()).EnqueueRequest(1L, 1f, 1)` |
| Rendering | `YamaEngine/Rendering/ToneMappingStack.cs` | 255 | sm | `YamaEngine.Rendering.ToneMappingFunctions.ACESFit` | `global::YamaEngine.Rendering.ToneMappingFunctions.ACESFit(global::System.Numerics.Vector3.One)` |
| Rendering | `YamaEngine/Rendering/ToneMappingStack.cs` | 255 | sm | `YamaEngine.Rendering.ToneMappingFunctions.ACESFilmic` | `global::YamaEngine.Rendering.ToneMappingFunctions.ACESFilmic(global::System.Numerics.Vector3.One)` |
| Rendering | `YamaEngine/Rendering/ToneMappingStack.cs` | 255 | sm | `YamaEngine.Rendering.ToneMappingFunctions.Reinhard` | `global::YamaEngine.Rendering.ToneMappingFunctions.Reinhard(global::System.Numerics.Vector3.One)` |
| Rendering | `YamaEngine/Rendering/ToneMappingStack.cs` | 255 | sm | `YamaEngine.Rendering.ToneMappingFunctions.ReinhardExtended` | `global::YamaEngine.Rendering.ToneMappingFunctions.ReinhardExtended(global::System.Numerics.Vector3.One, 1f)` |
| Rendering | `YamaEngine/Rendering/ToneMappingStack.cs` | 255 | sm | `YamaEngine.Rendering.ToneMappingFunctions.Hable` | `global::YamaEngine.Rendering.ToneMappingFunctions.Hable(global::System.Numerics.Vector3.One)` |
| Rendering | `YamaEngine/Rendering/ToneMappingStack.cs` | 255 | sm | `YamaEngine.Rendering.ToneMappingFunctions.AgX` | `global::YamaEngine.Rendering.ToneMappingFunctions.AgX(global::System.Numerics.Vector3.One)` |
| Rendering | `YamaEngine/Rendering/ToneMappingStack.cs` | 255 | sm | `YamaEngine.Rendering.ToneMappingFunctions.UEFourToneMap` | `global::YamaEngine.Rendering.ToneMappingFunctions.UEFourToneMap(global::System.Numerics.Vector3.One)` |
| Rendering | `YamaEngine/Rendering/VolumetricCloudRenderer.cs` | 319 | sm | `YamaEngine.Rendering.CloudDensitySampler.FBM` | `global::YamaEngine.Rendering.CloudDensitySampler.FBM(global::System.Numerics.Vector3.One, 1)` |
| Rendering | `YamaEngine/Rendering/VolumetricCloudRenderer.cs` | 319 | im | `YamaEngine.Rendering.VolumetricCloudConfig.ApplyPreset` | `new global::YamaEngine.Rendering.VolumetricCloudConfig().ApplyPreset(default(global::YamaEngine.Rendering.CloudPreset))` |
| Rendering | `YamaEngine/Rendering/VolumetricClouds.cs` | 113 | im | `YamaEngine.Rendering.CloudSimulation.SampleCloudDensity` | `new global::YamaEngine.Rendering.CloudSimulation().SampleCloudDensity(global::System.Numerics.Vector3.One)` |
| Rendering | `YamaEngine/Rendering/VolumetricClouds.cs` | 113 | im | `YamaEngine.Rendering.CloudSimulation.RenderCloud` | `new global::YamaEngine.Rendering.CloudSimulation().RenderCloud(global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One, 1f, global::System.Numerics.Vector3.One, global::System.Numerics.Vector3.One)` |
| Rendering | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 1059 | im | `YamaEngine.Rendering.WaterBodyInteraction.ApplyDefaults` | `new global::YamaEngine.Rendering.WaterBodyInteraction(default(global::YamaEngine.Rendering.WaterBodyType)).ApplyDefaults()` |
| Rendering | `YamaEngine/Rendering/WaterInteractionSystem.cs` | 1059 | ip | `YamaEngine.Rendering.WaterBodyInteraction.FlowVector` | `new global::YamaEngine.Rendering.WaterBodyInteraction(default(global::YamaEngine.Rendering.WaterBodyType)).FlowVector` |
| Root | `YamaEngine/EngineApplication.cs` | 1831 | im | `YamaEngine.EngineApplication.Run` | `new global::YamaEngine.EngineApplication().Run()` |
| Root | `YamaEngine/EngineApplication.cs` | 1831 | im | `YamaEngine.EngineApplication.Dispose` | `new global::YamaEngine.EngineApplication().Dispose()` |
| Root | `YamaEngine/EngineApplication.cs` | 1831 | ip | `YamaEngine.EngineApplication.AssetDatabase` | `new global::YamaEngine.EngineApplication().AssetDatabase` |
| Root | `YamaEngine/EngineApplication.cs` | 1831 | ip | `YamaEngine.EngineApplication.Config` | `new global::YamaEngine.EngineApplication().Config` |
| Runtime | `YamaEngine/Runtime/AsyncComputeManager.cs` | 697 | im | `YamaEngine.Runtime.AsyncComputeManager.Start` | `new global::YamaEngine.Runtime.AsyncComputeManager().Start()` |
| Runtime | `YamaEngine/Runtime/AsyncComputeManager.cs` | 697 | im | `YamaEngine.Runtime.AsyncComputeManager.Stop` | `new global::YamaEngine.Runtime.AsyncComputeManager().Stop()` |
| Runtime | `YamaEngine/Runtime/AsyncComputeManager.cs` | 697 | im | `YamaEngine.Runtime.AsyncComputeManager.GetStats` | `new global::YamaEngine.Runtime.AsyncComputeManager().GetStats()` |
| Runtime | `YamaEngine/Runtime/AsyncComputeManager.cs` | 697 | im | `YamaEngine.Runtime.AsyncComputeManager.Dispose` | `new global::YamaEngine.Runtime.AsyncComputeManager().Dispose()` |
| Runtime | `YamaEngine/Runtime/AsyncComputeManager.cs` | 697 | ip | `YamaEngine.Runtime.AsyncComputeManager.ComputeQueue` | `new global::YamaEngine.Runtime.AsyncComputeManager().ComputeQueue` |
| Runtime | `YamaEngine/Runtime/AsyncComputeManager.cs` | 697 | ip | `YamaEngine.Runtime.AsyncComputeManager.GraphScheduler` | `new global::YamaEngine.Runtime.AsyncComputeManager().GraphScheduler` |
| Testing | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 123 | im | `YamaEngine.Testing.AdvancedAutomationRunner.Run` | `new global::YamaEngine.Testing.AdvancedAutomationRunner().Run(new global::YamaEngine.Testing.AutomationRunFilter())` |
| UI | `YamaEngine/UI/CPUParticles2D.cs` | 272 | im | `YamaEngine.UI.ColorRamp.AddStop` | `new global::YamaEngine.UI.ColorRamp().AddStop(1f, global::System.Numerics.Vector4.One)` |
| UI | `YamaEngine/UI/CPUParticles2D.cs` | 272 | im | `YamaEngine.UI.ColorRamp.Sample` | `new global::YamaEngine.UI.ColorRamp().Sample(1f)` |
| UI | `YamaEngine/UI/CPUParticles2D.cs` | 272 | im | `YamaEngine.UI.CPUParticles2D.GetParticles` | `new global::YamaEngine.UI.CPUParticles2D("{}").GetParticles()` |
| UI | `YamaEngine/UI/CPUParticles2D.cs` | 272 | im | `YamaEngine.UI.CPUParticles2D.Update` | `new global::YamaEngine.UI.CPUParticles2D("{}").Update(1f)` |
| UI | `YamaEngine/UI/CPUParticles2D.cs` | 272 | im | `YamaEngine.UI.CPUParticles2D.Restart` | `new global::YamaEngine.UI.CPUParticles2D("{}").Restart()` |
| UI | `YamaEngine/UI/CPUParticles2D.cs` | 272 | ip | `YamaEngine.UI.ColorRamp.StopCount` | `new global::YamaEngine.UI.ColorRamp().StopCount` |
| UI | `YamaEngine/UI/CPUParticles2D.cs` | 272 | ip | `YamaEngine.UI.CPUParticles2D.OneShot` | `new global::YamaEngine.UI.CPUParticles2D("{}").OneShot` |
| UI | `YamaEngine/UI/EcsUIBridge.cs` | 287 | im | `YamaEngine.UI.EcsUIBridge.Dispose` | `new global::YamaEngine.UI.EcsUIBridge(new global::YamaEngine.ECS.EntityComponentSystem()).Dispose()` |
| UI | `YamaEngine/UI/EcsUIBridge.cs` | 287 | im | `YamaEngine.UI.EcsUIBridge.Update` | `new global::YamaEngine.UI.EcsUIBridge(new global::YamaEngine.ECS.EntityComponentSystem()).Update(1f, global::System.Numerics.Vector2.One)` |
| UI | `YamaEngine/UI/EcsUIBridge.cs` | 287 | im | `YamaEngine.UI.EcsUIBridge.Tick` | `new global::YamaEngine.UI.EcsUIBridge(new global::YamaEngine.ECS.EntityComponentSystem()).Tick(1f)` |
| UI | `YamaEngine/UI/EcsUIBridge.cs` | 287 | im | `YamaEngine.UI.EcsUIBridge.GetCanvas` | `new global::YamaEngine.UI.EcsUIBridge(new global::YamaEngine.ECS.EntityComponentSystem()).GetCanvas(1)` |
| UI | `YamaEngine/UI/EcsUIBridge.cs` | 287 | im | `YamaEngine.UI.EcsUIBridge.Cleanup` | `new global::YamaEngine.UI.EcsUIBridge(new global::YamaEngine.ECS.EntityComponentSystem()).Cleanup()` |
| UI | `YamaEngine/UI/Parallax2D.cs` | 137 | sm | `YamaEngine.UI.ParallaxBackground.PredictScreenOffset` | `global::YamaEngine.UI.ParallaxBackground.PredictScreenOffset(global::System.Numerics.Vector2.One, global::System.Numerics.Vector2.One, global::System.Numerics.Vector2.One)` |
| UI | `YamaEngine/UI/Parallax2D.cs` | 137 | im | `YamaEngine.UI.ParallaxBackground.UpdateScroll` | `new global::YamaEngine.UI.ParallaxBackground("{}").UpdateScroll()` |
| UI | `YamaEngine/UI/Parallax2D.cs` | 137 | ip | `YamaEngine.UI.ParallaxBackground.Layer` | `new global::YamaEngine.UI.ParallaxBackground("{}").Layer` |
| UI | `YamaEngine/UI/Parallax2D.cs` | 137 | ip | `YamaEngine.UI.ParallaxBackground.Camera` | `new global::YamaEngine.UI.ParallaxBackground("{}").Camera` |
| UI | `YamaEngine/UI/RigidBody2D.cs` | 393 | im | `YamaEngine.UI.RigidBodyWorld.AddBody` | `new global::YamaEngine.UI.RigidBodyWorld().AddBody(new global::YamaEngine.UI.RigidBody2D())` |
| UI | `YamaEngine/UI/RigidBody2D.cs` | 393 | im | `YamaEngine.UI.RigidBodyWorld.Step` | `new global::YamaEngine.UI.RigidBodyWorld().Step(1f)` |
| UI | `YamaEngine/UI/RigidBody2D.cs` | 393 | ip | `YamaEngine.UI.RigidBodyWorld.BodyCount` | `new global::YamaEngine.UI.RigidBodyWorld().BodyCount` |
| UI | `YamaEngine/UI/RigidBody2D.cs` | 393 | ip | `YamaEngine.UI.RigidBodyWorld.StaticCount` | `new global::YamaEngine.UI.RigidBodyWorld().StaticCount` |
| UI | `YamaEngine/UI/TextBox.cs` | 121 | ip | `YamaEngine.UI.TextBox.DisplayText` | `new global::YamaEngine.UI.TextBox().DisplayText` |
| UI | `YamaEngine/UI/TileMapAutotile.cs` | 220 | sm | `YamaEngine.UI.TileMapAutotileExtensions.SetAutoTileRules` | `global::YamaEngine.UI.TileMapAutotileExtensions.SetAutoTileRules(new global::YamaEngine.UI.TileMap(), new global::YamaEngine.UI.AutoTileRules())` |
| UI | `YamaEngine/UI/TileMapAutotile.cs` | 220 | sm | `YamaEngine.UI.TileMapAutotileExtensions.GetAutoTileRules` | `global::YamaEngine.UI.TileMapAutotileExtensions.GetAutoTileRules(new global::YamaEngine.UI.TileMap())` |
| UI | `YamaEngine/UI/TileMapAutotile.cs` | 220 | sm | `YamaEngine.UI.TileMapAutotileExtensions.ClearAutoTileRules` | `global::YamaEngine.UI.TileMapAutotileExtensions.ClearAutoTileRules(new global::YamaEngine.UI.TileMap())` |
| UI | `YamaEngine/UI/TileMapAutotile.cs` | 220 | im | `YamaEngine.UI.AutoTileRules.AddCandidate` | `new global::YamaEngine.UI.AutoTileRules().AddCandidate(1, default(global::YamaEngine.UI.TileNeighbor))` |
| UI | `YamaEngine/UI/TileMapAutotile.cs` | 220 | im | `YamaEngine.UI.AutoTileRules.PickTileForMask` | `new global::YamaEngine.UI.AutoTileRules().PickTileForMask(default(global::YamaEngine.UI.TileNeighbor))` |
| UI | `YamaEngine/UI/TileMapAutotile.cs` | 220 | ip | `YamaEngine.UI.AutoTileCandidate.TileId` | `new global::YamaEngine.UI.AutoTileCandidate(1, default(global::YamaEngine.UI.TileNeighbor)).TileId` |
| UI | `YamaEngine/UI/TileMapAutotile.cs` | 220 | ip | `YamaEngine.UI.AutoTileCandidate.TemplateMask` | `new global::YamaEngine.UI.AutoTileCandidate(1, default(global::YamaEngine.UI.TileNeighbor)).TemplateMask` |
| UI | `YamaEngine/UI/WidgetSystem.cs` | 682 | im | `YamaEngine.UI.WidgetTree.Clear` | `new global::YamaEngine.UI.WidgetTree().Clear()` |
| UI | `YamaEngine/UI/WidgetSystem.cs` | 682 | im | `YamaEngine.UI.WidgetTree.MarkLayoutDirty` | `new global::YamaEngine.UI.WidgetTree().MarkLayoutDirty()` |
| UI | `YamaEngine/UI/WidgetSystem.cs` | 682 | im | `YamaEngine.UI.WidgetTree.GetSortedRoots` | `new global::YamaEngine.UI.WidgetTree().GetSortedRoots()` |
| UI | `YamaEngine/UI/WidgetSystem.cs` | 682 | im | `YamaEngine.UI.WidgetTree.GetTotalWidgetCount` | `new global::YamaEngine.UI.WidgetTree().GetTotalWidgetCount()` |
| UI | `YamaEngine/UI/WidgetSystem.cs` | 682 | im | `YamaEngine.UI.WidgetTree.FindWidgetByName` | `new global::YamaEngine.UI.WidgetTree().FindWidgetByName("{}")` |
| UI | `YamaEngine/UI/WidgetSystem.cs` | 682 | im | `YamaEngine.UI.WidgetTree.UpdateLayout` | `new global::YamaEngine.UI.WidgetTree().UpdateLayout()` |
| UI | `YamaEngine/UI/WidgetSystem.cs` | 682 | im | `YamaEngine.UI.WidgetSystem.Initialize` | `new global::YamaEngine.UI.WidgetSystem(new global::YamaEngine.UI.CanvasRenderer()).Initialize(1f, 1f)` |
| UI | `YamaEngine/UI/WidgetSystem.cs` | 682 | im | `YamaEngine.UI.WidgetSystem.CreateCanvas` | `new global::YamaEngine.UI.WidgetSystem(new global::YamaEngine.UI.CanvasRenderer()).CreateCanvas("{}")` |
| UI | `YamaEngine/UI/WidgetSystem.cs` | 682 | im | `YamaEngine.UI.WidgetSystem.RemoveCanvas` | `new global::YamaEngine.UI.WidgetSystem(new global::YamaEngine.UI.CanvasRenderer()).RemoveCanvas(new global::YamaEngine.UI.CanvasPanel())` |
| UI | `YamaEngine/UI/WidgetSystem.cs` | 682 | im | `YamaEngine.UI.WidgetSystem.GetCanvases` | `new global::YamaEngine.UI.WidgetSystem(new global::YamaEngine.UI.CanvasRenderer()).GetCanvases()` |
| UI | `YamaEngine/UI/WidgetSystem.cs` | 682 | im | `YamaEngine.UI.WidgetSystem.FocusNextWidget` | `new global::YamaEngine.UI.WidgetSystem(new global::YamaEngine.UI.CanvasRenderer()).FocusNextWidget()` |
| UI | `YamaEngine/UI/WidgetSystem.cs` | 682 | im | `YamaEngine.UI.WidgetSystem.FocusPreviousWidget` | `new global::YamaEngine.UI.WidgetSystem(new global::YamaEngine.UI.CanvasRenderer()).FocusPreviousWidget()` |

## 口径边界

- 深度执行仍是**能力自检 / 运行时引导**，不等于业务管线每帧调用；审计器把它计入 A1b（执行驱动链）并单列披露，不与 A1a 混算。
- 静态筛选是保守判定，间接副作用需云端 CI 实测兜底；本层不修改任何既有业务文件。
- `TestDeepSecondRunDoesNotThrow` 做二次执行弱幂等性验证（不抛异常、不空摘要），不比较字符串相等。

## 再生

```bash
python3 scripts/gen_runtime_deep.py --collect   # 重新采集并固化清单
python3 scripts/gen_runtime_deep.py            # 从快照重生成代码/测试/文档
python3 scripts/effective_code_audit.py        # 复核 A1a/A1b/A2 变化
```
