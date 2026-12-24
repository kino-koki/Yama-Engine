// ════════════════════════════════════════════════════════════════════════
// ApiSurfaceContractTests.cs — API 表面契约回归（自动生成，勿手工编辑）
// 生成脚本: scripts/gen_contract_tests.py
// 数据来源: tracked C# 源码中的顶层 public 类型声明及其 public 方法名。
// 目的: 当重构误删/改名 public 类型时，dotnet test 会在反射断言处红灯。
// 契约粒度为「类型存在性」；成员签名倒排索引见 docs/api/signatures/。
// ════════════════════════════════════════════════════════════════════════
using System.Reflection;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class ApiSurfaceContractTests
{
    private static Assembly Engine => typeof(YamaEngine.EngineApplication).Assembly;

    private static bool TypeExists(string fullName) => Engine.GetType(fullName) != null;


    // 子系统 AI：11 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_AI_0()
    {
        AssertTrue(TypeExists("YamaEngine.AI.BehaviorTreeBuilder"), "类型应存在: YamaEngine.AI.BehaviorTreeBuilder (YamaEngine/AI/BehaviorTreeBuilder.cs:3)");
        AssertTrue(TypeExists("YamaEngine.AI.BehaviorStatus"), "类型应存在: YamaEngine.AI.BehaviorStatus (YamaEngine/AI/BehaviorTreeBuilder.cs:81)");
        AssertTrue(TypeExists("YamaEngine.AI.BehaviorNode"), "类型应存在: YamaEngine.AI.BehaviorNode (YamaEngine/AI/BehaviorTreeBuilder.cs:83)");
        AssertTrue(TypeExists("YamaEngine.AI.ActionNode"), "类型应存在: YamaEngine.AI.ActionNode (YamaEngine/AI/BehaviorTreeBuilder.cs:90)");
        AssertTrue(TypeExists("YamaEngine.AI.ConditionNode"), "类型应存在: YamaEngine.AI.ConditionNode (YamaEngine/AI/BehaviorTreeBuilder.cs:97)");
        AssertTrue(TypeExists("YamaEngine.AI.CompositeNode"), "类型应存在: YamaEngine.AI.CompositeNode (YamaEngine/AI/BehaviorTreeBuilder.cs:104)");
        AssertTrue(TypeExists("YamaEngine.AI.SelectorNode"), "类型应存在: YamaEngine.AI.SelectorNode (YamaEngine/AI/BehaviorTreeBuilder.cs:110)");
        AssertTrue(TypeExists("YamaEngine.AI.SequenceNode"), "类型应存在: YamaEngine.AI.SequenceNode (YamaEngine/AI/BehaviorTreeBuilder.cs:128)");
        AssertTrue(TypeExists("YamaEngine.AI.ParallelNode"), "类型应存在: YamaEngine.AI.ParallelNode (YamaEngine/AI/BehaviorTreeBuilder.cs:146)");
        AssertTrue(TypeExists("YamaEngine.AI.DecoratorNode"), "类型应存在: YamaEngine.AI.DecoratorNode (YamaEngine/AI/BehaviorTreeBuilder.cs:166)");
        AssertTrue(TypeExists("YamaEngine.AI.LLMConfigFactory"), "类型应存在: YamaEngine.AI.LLMConfigFactory (YamaEngine/AI/LLMConfigFactory.cs:23)");
    }

    // 子系统 Animation：35 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_Animation_0()
    {
        AssertTrue(TypeExists("YamaEngine.Animation.IKMethod"), "类型应存在: YamaEngine.Animation.IKMethod (YamaEngine/Animation/AnimationCore.cs:3)");
        AssertTrue(TypeExists("YamaEngine.Animation.AnimationBlendMode"), "类型应存在: YamaEngine.Animation.AnimationBlendMode (YamaEngine/Animation/AnimationCore.cs:4)");
        AssertTrue(TypeExists("YamaEngine.Animation.RootMotionMode"), "类型应存在: YamaEngine.Animation.RootMotionMode (YamaEngine/Animation/AnimationCore.cs:5)");
        AssertTrue(TypeExists("YamaEngine.Animation.BoneWeight"), "类型应存在: YamaEngine.Animation.BoneWeight (YamaEngine/Animation/AnimationCore.cs:7)");
        AssertTrue(TypeExists("YamaEngine.Animation.RigPose"), "类型应存在: YamaEngine.Animation.RigPose (YamaEngine/Animation/AnimationCore.cs:14)");
        AssertTrue(TypeExists("YamaEngine.Animation.AnimationClipCore"), "类型应存在: YamaEngine.Animation.AnimationClipCore (YamaEngine/Animation/AnimationCore.cs:67)");
        AssertTrue(TypeExists("YamaEngine.Animation.AnimEvent"), "类型应存在: YamaEngine.Animation.AnimEvent (YamaEngine/Animation/AnimationCore.cs:136)");
        AssertTrue(TypeExists("YamaEngine.Animation.AnimNotify"), "类型应存在: YamaEngine.Animation.AnimNotify (YamaEngine/Animation/AnimationCore.cs:144)");
        AssertTrue(TypeExists("YamaEngine.Animation.AnimStateMachine"), "类型应存在: YamaEngine.Animation.AnimStateMachine (YamaEngine/Animation/AnimationCore.cs:150)");
        AssertTrue(TypeExists("YamaEngine.Animation.AnimationNodeScript"), "类型应存在: YamaEngine.Animation.AnimationNodeScript (YamaEngine/Animation/AnimationNodeScript.cs:3)");
        AssertTrue(TypeExists("YamaEngine.Animation.AnimationInstancing"), "类型应存在: YamaEngine.Animation.AnimationInstancing (YamaEngine/Animation/AnimationNodeScript.cs:73)");
        AssertTrue(TypeExists("YamaEngine.Animation.AnimationLODSystem"), "类型应存在: YamaEngine.Animation.AnimationLODSystem (YamaEngine/Animation/AnimationNodeScript.cs:114)");
        AssertTrue(TypeExists("YamaEngine.Animation.RetargetingSystem"), "类型应存在: YamaEngine.Animation.RetargetingSystem (YamaEngine/Animation/AnimationNodeScript.cs:164)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.RigSpace"), "类型应存在: YamaEngine.Animation.ControlRig.RigSpace (YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:21)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.RigElementPose"), "类型应存在: YamaEngine.Animation.ControlRig.RigElementPose (YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:38)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.RigSolveContext"), "类型应存在: YamaEngine.Animation.ControlRig.RigSolveContext (YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:48)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.RigConstraint"), "类型应存在: YamaEngine.Animation.ControlRig.RigConstraint (YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:81)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.ParentConstraint"), "类型应存在: YamaEngine.Animation.ControlRig.ParentConstraint (YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:109)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.AimConstraint"), "类型应存在: YamaEngine.Animation.ControlRig.AimConstraint (YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:130)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.TransformConstraint"), "类型应存在: YamaEngine.Animation.ControlRig.TransformConstraint (YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:161)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.IKConstraint"), "类型应存在: YamaEngine.Animation.ControlRig.IKConstraint (YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:186)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.RigSpaceUtil"), "类型应存在: YamaEngine.Animation.ControlRig.RigSpaceUtil (YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:234)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.RigHierarchy"), "类型应存在: YamaEngine.Animation.ControlRig.RigHierarchy (YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:283)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.ControlRigEvaluator"), "类型应存在: YamaEngine.Animation.ControlRig.ControlRigEvaluator (YamaEngine/Animation/ControlRig/ControlRigConstraints.cs:360)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.RigValueType"), "类型应存在: YamaEngine.Animation.ControlRig.RigValueType (YamaEngine/Animation/ControlRig/ControlRigCore.cs:22)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.RigValue"), "类型应存在: YamaEngine.Animation.ControlRig.RigValue (YamaEngine/Animation/ControlRig/ControlRigCore.cs:28)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.RigTransform"), "类型应存在: YamaEngine.Animation.ControlRig.RigTransform (YamaEngine/Animation/ControlRig/ControlRigCore.cs:79)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.RigElementType"), "类型应存在: YamaEngine.Animation.ControlRig.RigElementType (YamaEngine/Animation/ControlRig/ControlRigCore.cs:117)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.RigElement"), "类型应存在: YamaEngine.Animation.ControlRig.RigElement (YamaEngine/Animation/ControlRig/ControlRigCore.cs:119)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.ControlRigControl"), "类型应存在: YamaEngine.Animation.ControlRig.ControlRigControl (YamaEngine/Animation/ControlRig/ControlRigCore.cs:129)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.RigCurve"), "类型应存在: YamaEngine.Animation.ControlRig.RigCurve (YamaEngine/Animation/ControlRig/ControlRigCore.cs:140)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.RigPortSpec"), "类型应存在: YamaEngine.Animation.ControlRig.RigPortSpec (YamaEngine/Animation/ControlRig/ControlRigCore.cs:168)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.RigNodeData"), "类型应存在: YamaEngine.Animation.ControlRig.RigNodeData (YamaEngine/Animation/ControlRig/ControlRigCore.cs:179)");
        AssertTrue(TypeExists("YamaEngine.Animation.ControlRig.ControlRigAsset"), "类型应存在: YamaEngine.Animation.ControlRig.ControlRigAsset (YamaEngine/Animation/ControlRig/ControlRigCore.cs:207)");
        AssertTrue(TypeExists("YamaEngine.Animation.FullBodyIKSystem.FullBodyIKChain"), "类型应存在: YamaEngine.Animation.FullBodyIKSystem.FullBodyIKChain (YamaEngine/Animation/FullBodyIK.cs:23)");
    }

    // 子系统 Animation：10 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_Animation_1()
    {
        AssertTrue(TypeExists("YamaEngine.Animation.FullBodyIKSystem.FullBodyIKSolver"), "类型应存在: YamaEngine.Animation.FullBodyIKSystem.FullBodyIKSolver (YamaEngine/Animation/FullBodyIK.cs:45)");
        AssertTrue(TypeExists("YamaEngine.Animation.FullBodyIKSystem.FootLockKey"), "类型应存在: YamaEngine.Animation.FullBodyIKSystem.FootLockKey (YamaEngine/Animation/FullBodyIK.cs:155)");
        AssertTrue(TypeExists("YamaEngine.Animation.FullBodyIKSystem.FootLockTrack"), "类型应存在: YamaEngine.Animation.FullBodyIKSystem.FootLockTrack (YamaEngine/Animation/FullBodyIK.cs:164)");
        AssertTrue(TypeExists("YamaEngine.Animation.FullBodyIKSystem.FootLockSystem"), "类型应存在: YamaEngine.Animation.FullBodyIKSystem.FootLockSystem (YamaEngine/Animation/FullBodyIK.cs:191)");
        AssertTrue(TypeExists("YamaEngine.Animation.FullBodyIKSystem.FootPlacementState"), "类型应存在: YamaEngine.Animation.FullBodyIKSystem.FootPlacementState (YamaEngine/Animation/FullBodyIK.cs:238)");
        AssertTrue(TypeExists("YamaEngine.Animation.FullBodyIKSystem.FootPlacementSystem"), "类型应存在: YamaEngine.Animation.FullBodyIKSystem.FootPlacementSystem (YamaEngine/Animation/FullBodyIK.cs:252)");
        AssertTrue(TypeExists("YamaEngine.Animation.FullBodyIKSystem.TwoBoneIK"), "类型应存在: YamaEngine.Animation.FullBodyIKSystem.TwoBoneIK (YamaEngine/Animation/FullBodyIK.cs:310)");
        AssertTrue(TypeExists("YamaEngine.Animation.TweenEngine"), "类型应存在: YamaEngine.Animation.TweenEngine (YamaEngine/Animation/TweenEngine.cs:11)");
        AssertTrue(TypeExists("YamaEngine.Animation.Easing"), "类型应存在: YamaEngine.Animation.Easing (YamaEngine/Animation/TweenEngine.cs:172)");
        AssertTrue(TypeExists("YamaEngine.Animation.ITween"), "类型应存在: YamaEngine.Animation.ITween (YamaEngine/Animation/TweenEngine.cs:219)");
    }

    // 子系统 Audio：13 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_Audio_0()
    {
        AssertTrue(TypeExists("YamaEngine.Audio.AudioDSP"), "类型应存在: YamaEngine.Audio.AudioDSP (YamaEngine/Audio/AudioDSP.cs:3)");
        AssertTrue(TypeExists("YamaEngine.Audio.AudioBusType"), "类型应存在: YamaEngine.Audio.AudioBusType (YamaEngine/Audio/AudioMixer.cs:3)");
        AssertTrue(TypeExists("YamaEngine.Audio.AudioCurveType"), "类型应存在: YamaEngine.Audio.AudioCurveType (YamaEngine/Audio/AudioMixer.cs:4)");
        AssertTrue(TypeExists("YamaEngine.Audio.AudioFilterType"), "类型应存在: YamaEngine.Audio.AudioFilterType (YamaEngine/Audio/AudioMixer.cs:5)");
        AssertTrue(TypeExists("YamaEngine.Audio.AudioChannel"), "类型应存在: YamaEngine.Audio.AudioChannel (YamaEngine/Audio/AudioMixer.cs:6)");
        AssertTrue(TypeExists("YamaEngine.Audio.AudioSpatialization"), "类型应存在: YamaEngine.Audio.AudioSpatialization (YamaEngine/Audio/AudioMixer.cs:7)");
        AssertTrue(TypeExists("YamaEngine.Audio.AudioCulling"), "类型应存在: YamaEngine.Audio.AudioCulling (YamaEngine/Audio/AudioMixer.cs:8)");
        AssertTrue(TypeExists("YamaEngine.Audio.AudioClipData"), "类型应存在: YamaEngine.Audio.AudioClipData (YamaEngine/Audio/AudioMixer.cs:10)");
        AssertTrue(TypeExists("YamaEngine.Audio.AudioSourceConfig"), "类型应存在: YamaEngine.Audio.AudioSourceConfig (YamaEngine/Audio/AudioMixer.cs:19)");
        AssertTrue(TypeExists("YamaEngine.Audio.AudioSourceInstance"), "类型应存在: YamaEngine.Audio.AudioSourceInstance (YamaEngine/Audio/AudioMixer.cs:34)");
        AssertTrue(TypeExists("YamaEngine.Audio.Audio3DSpatializer"), "类型应存在: YamaEngine.Audio.Audio3DSpatializer (YamaEngine/Audio/AudioMixer.cs:56)");
        AssertTrue(TypeExists("YamaEngine.Audio.StreamingAudioManager"), "类型应存在: YamaEngine.Audio.StreamingAudioManager (YamaEngine/Audio/AudioMixer.cs:88)");
        AssertTrue(TypeExists("YamaEngine.Audio.VoiceChatManager"), "类型应存在: YamaEngine.Audio.VoiceChatManager (YamaEngine/Audio/AudioMixer.cs:116)");
    }

    // 子系统 Core：23 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_Core_0()
    {
        AssertTrue(TypeExists("YamaEngine.Core.AssetHandle"), "类型应存在: YamaEngine.Core.AssetHandle (YamaEngine/Core/AssetHandle.cs:10)");
        AssertTrue(TypeExists("YamaEngine.Core.AssetHandleRegistry"), "类型应存在: YamaEngine.Core.AssetHandleRegistry (YamaEngine/Core/AssetHandle.cs:59)");
        AssertTrue(TypeExists("YamaEngine.Core.SoftAssetPtr`1"), "类型应存在: YamaEngine.Core.SoftAssetPtr`1 (YamaEngine/Core/AssetHandle.cs:93)");
        AssertTrue(TypeExists("YamaEngine.Core.CheatManager"), "类型应存在: YamaEngine.Core.CheatManager (YamaEngine/Core/CheatManager.cs:11)");
        AssertTrue(TypeExists("YamaEngine.Core.CheatCommand"), "类型应存在: YamaEngine.Core.CheatCommand (YamaEngine/Core/CheatManager.cs:222)");
        AssertTrue(TypeExists("YamaEngine.Core.CheatCommandAttribute"), "类型应存在: YamaEngine.Core.CheatCommandAttribute (YamaEngine/Core/CheatManager.cs:234)");
        AssertTrue(TypeExists("YamaEngine.Core.GameTimer"), "类型应存在: YamaEngine.Core.GameTimer (YamaEngine/Core/GameTimer.cs:9)");
        AssertTrue(TypeExists("YamaEngine.Core.MicroTimer"), "类型应存在: YamaEngine.Core.MicroTimer (YamaEngine/Core/GameTimer.cs:178)");
        AssertTrue(TypeExists("YamaEngine.Core.SerializedType"), "类型应存在: YamaEngine.Core.SerializedType (YamaEngine/Core/SerializationSystem.cs:7)");
        AssertTrue(TypeExists("YamaEngine.Core.SerializedField"), "类型应存在: YamaEngine.Core.SerializedField (YamaEngine/Core/SerializationSystem.cs:16)");
        AssertTrue(TypeExists("YamaEngine.Core.BinarySerializer"), "类型应存在: YamaEngine.Core.BinarySerializer (YamaEngine/Core/SerializationSystem.cs:23)");
        AssertTrue(TypeExists("YamaEngine.Core.JsonSerializerWrapper"), "类型应存在: YamaEngine.Core.JsonSerializerWrapper (YamaEngine/Core/SerializationSystem.cs:353)");
        AssertTrue(TypeExists("YamaEngine.Core.CSVSerializer"), "类型应存在: YamaEngine.Core.CSVSerializer (YamaEngine/Core/SerializationSystem.cs:378)");
        AssertTrue(TypeExists("YamaEngine.Core.VersionedSerializer"), "类型应存在: YamaEngine.Core.VersionedSerializer (YamaEngine/Core/SerializationSystem.cs:401)");
        AssertTrue(TypeExists("YamaEngine.Core.SplineType"), "类型应存在: YamaEngine.Core.SplineType (YamaEngine/Core/SplinePath.cs:3)");
        AssertTrue(TypeExists("YamaEngine.Core.SplineWrapMode"), "类型应存在: YamaEngine.Core.SplineWrapMode (YamaEngine/Core/SplinePath.cs:4)");
        AssertTrue(TypeExists("YamaEngine.Core.SplineTangentMode"), "类型应存在: YamaEngine.Core.SplineTangentMode (YamaEngine/Core/SplinePath.cs:5)");
        AssertTrue(TypeExists("YamaEngine.Core.PathFollowMode"), "类型应存在: YamaEngine.Core.PathFollowMode (YamaEngine/Core/SplinePath.cs:6)");
        AssertTrue(TypeExists("YamaEngine.Core.SplinePoint"), "类型应存在: YamaEngine.Core.SplinePoint (YamaEngine/Core/SplinePath.cs:8)");
        AssertTrue(TypeExists("YamaEngine.Core.Spline"), "类型应存在: YamaEngine.Core.Spline (YamaEngine/Core/SplinePath.cs:16)");
        AssertTrue(TypeExists("YamaEngine.Core.SplinePathFollower"), "类型应存在: YamaEngine.Core.SplinePathFollower (YamaEngine/Core/SplinePath.cs:294)");
        AssertTrue(TypeExists("YamaEngine.Core.ThreadPoolManager"), "类型应存在: YamaEngine.Core.ThreadPoolManager (YamaEngine/Core/ThreadPoolManager.cs:12)");
        AssertTrue(TypeExists("YamaEngine.Core.TaskHandle"), "类型应存在: YamaEngine.Core.TaskHandle (YamaEngine/Core/ThreadPoolManager.cs:212)");
    }

    // 子系统 Diagnostics：3 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_Diagnostics_0()
    {
        AssertTrue(TypeExists("YamaEngine.Diagnostics.FrameDebugger"), "类型应存在: YamaEngine.Diagnostics.FrameDebugger (YamaEngine/Diagnostics/FrameDebugger.cs:11)");
        AssertTrue(TypeExists("YamaEngine.Diagnostics.FrameSnapshot"), "类型应存在: YamaEngine.Diagnostics.FrameSnapshot (YamaEngine/Diagnostics/FrameDebugger.cs:122)");
        AssertTrue(TypeExists("YamaEngine.Diagnostics.FrameEvent"), "类型应存在: YamaEngine.Diagnostics.FrameEvent (YamaEngine/Diagnostics/FrameDebugger.cs:134)");
    }

    // 子系统 Gameplay：10 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_Gameplay_0()
    {
        AssertTrue(TypeExists("YamaEngine.Gameplay.AbilityInput"), "类型应存在: YamaEngine.Gameplay.AbilityInput (YamaEngine/Gameplay/AbilitySystem.cs:4)");
        AssertTrue(TypeExists("YamaEngine.Gameplay.AbilityState"), "类型应存在: YamaEngine.Gameplay.AbilityState (YamaEngine/Gameplay/AbilitySystem.cs:5)");
        AssertTrue(TypeExists("YamaEngine.Gameplay.EffectType"), "类型应存在: YamaEngine.Gameplay.EffectType (YamaEngine/Gameplay/AbilitySystem.cs:6)");
        AssertTrue(TypeExists("YamaEngine.Gameplay.DamageType"), "类型应存在: YamaEngine.Gameplay.DamageType (YamaEngine/Gameplay/AbilitySystem.cs:7)");
        AssertTrue(TypeExists("YamaEngine.Gameplay.GameplayEffectManager"), "类型应存在: YamaEngine.Gameplay.GameplayEffectManager (YamaEngine/Gameplay/AbilitySystem.cs:14)");
        AssertTrue(TypeExists("YamaEngine.Gameplay.AchievementSystem"), "类型应存在: YamaEngine.Gameplay.AchievementSystem (YamaEngine/Gameplay/AchievementSystem.cs:12)");
        AssertTrue(TypeExists("YamaEngine.Gameplay.AchievementDef"), "类型应存在: YamaEngine.Gameplay.AchievementDef (YamaEngine/Gameplay/AchievementSystem.cs:243)");
        AssertTrue(TypeExists("YamaEngine.Gameplay.SaveGameSystem"), "类型应存在: YamaEngine.Gameplay.SaveGameSystem (YamaEngine/Gameplay/SaveGameSystem.cs:13)");
        AssertTrue(TypeExists("YamaEngine.Gameplay.SaveMetadata"), "类型应存在: YamaEngine.Gameplay.SaveMetadata (YamaEngine/Gameplay/SaveGameSystem.cs:285)");
        AssertTrue(TypeExists("YamaEngine.Gameplay.SaveSlotInfo"), "类型应存在: YamaEngine.Gameplay.SaveSlotInfo (YamaEngine/Gameplay/SaveGameSystem.cs:299)");
    }

    // 子系统 NPC：35 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_NPC_0()
    {
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.AiNpcState"), "类型应存在: YamaEngine.NPC.AiNpc.AiNpcState (YamaEngine/NPC/AiNpc/AiNpcAgent.cs:13)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.AiNpcAudioChunk"), "类型应存在: YamaEngine.NPC.AiNpc.AiNpcAudioChunk (YamaEngine/NPC/AiNpc/AiNpcAgent.cs:23)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.AiNpcAgent"), "类型应存在: YamaEngine.NPC.AiNpc.AiNpcAgent (YamaEngine/NPC/AiNpc/AiNpcAgent.cs:41)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.AiNpcConfig"), "类型应存在: YamaEngine.NPC.AiNpc.AiNpcConfig (YamaEngine/NPC/AiNpc/AiNpcConfig.cs:11)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.KimodoConfig"), "类型应存在: YamaEngine.NPC.AiNpc.KimodoConfig (YamaEngine/NPC/AiNpc/AiNpcConfig.cs:80)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.MossLiveConfig"), "类型应存在: YamaEngine.NPC.AiNpc.MossLiveConfig (YamaEngine/NPC/AiNpc/AiNpcConfig.cs:100)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.LipSyncConfig"), "类型应存在: YamaEngine.NPC.AiNpc.LipSyncConfig (YamaEngine/NPC/AiNpc/AiNpcConfig.cs:114)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.AiNpcRigConfig"), "类型应存在: YamaEngine.NPC.AiNpc.AiNpcRigConfig (YamaEngine/NPC/AiNpc/AiNpcConfig.cs:125)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.AiNpcMotionPostProcessor"), "类型应存在: YamaEngine.NPC.AiNpc.AiNpcMotionPostProcessor (YamaEngine/NPC/AiNpc/AiNpcMotionPostProcessor.cs:26)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.AiNpcRuntime"), "类型应存在: YamaEngine.NPC.AiNpc.AiNpcRuntime (YamaEngine/NPC/AiNpc/AiNpcRuntime.cs:14)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.IKimodoMotionSource"), "类型应存在: YamaEngine.NPC.AiNpc.IKimodoMotionSource (YamaEngine/NPC/AiNpc/KimodoMotionClient.cs:13)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.KimodoIntegrationException"), "类型应存在: YamaEngine.NPC.AiNpc.KimodoIntegrationException (YamaEngine/NPC/AiNpc/KimodoMotionClient.cs:19)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.KimodoMotionClient"), "类型应存在: YamaEngine.NPC.AiNpc.KimodoMotionClient (YamaEngine/NPC/AiNpc/KimodoMotionClient.cs:37)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.KimodoConvertedMotion"), "类型应存在: YamaEngine.NPC.AiNpc.KimodoConvertedMotion (YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs:10)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.KimodoMotionConverter"), "类型应存在: YamaEngine.NPC.AiNpc.KimodoMotionConverter (YamaEngine/NPC/AiNpc/KimodoMotionConverter.cs:32)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.KimodoGenerateRequest"), "类型应存在: YamaEngine.NPC.AiNpc.KimodoGenerateRequest (YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs:12)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.KimodoConstraint"), "类型应存在: YamaEngine.NPC.AiNpc.KimodoConstraint (YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs:30)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.KimodoHealthResponse"), "类型应存在: YamaEngine.NPC.AiNpc.KimodoHealthResponse (YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs:46)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.KimodoMotionResponse"), "类型应存在: YamaEngine.NPC.AiNpc.KimodoMotionResponse (YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs:59)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.KimodoSkeletonDef"), "类型应存在: YamaEngine.NPC.AiNpc.KimodoSkeletonDef (YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs:79)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.KimodoJointDef"), "类型应存在: YamaEngine.NPC.AiNpc.KimodoJointDef (YamaEngine/NPC/AiNpc/KimodoMotionProtocol.cs:85)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.IMossLiveTransport"), "类型应存在: YamaEngine.NPC.AiNpc.IMossLiveTransport (YamaEngine/NPC/AiNpc/MossLiveClient.cs:13)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.WebSocketMossTransport"), "类型应存在: YamaEngine.NPC.AiNpc.WebSocketMossTransport (YamaEngine/NPC/AiNpc/MossLiveClient.cs:23)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.MossLiveClient"), "类型应存在: YamaEngine.NPC.AiNpc.MossLiveClient (YamaEngine/NPC/AiNpc/MossLiveClient.cs:88)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.MossLiveProtocol"), "类型应存在: YamaEngine.NPC.AiNpc.MossLiveProtocol (YamaEngine/NPC/AiNpc/MossLiveProtocol.cs:11)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.MossServerEvent"), "类型应存在: YamaEngine.NPC.AiNpc.MossServerEvent (YamaEngine/NPC/AiNpc/MossLiveProtocol.cs:17)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.MossClientMessage"), "类型应存在: YamaEngine.NPC.AiNpc.MossClientMessage (YamaEngine/NPC/AiNpc/MossLiveProtocol.cs:56)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.MossSessionInfo"), "类型应存在: YamaEngine.NPC.AiNpc.MossSessionInfo (YamaEngine/NPC/AiNpc/MossLiveProtocol.cs:77)");
        AssertTrue(TypeExists("YamaEngine.NPC.AiNpc.MossConnectionState"), "类型应存在: YamaEngine.NPC.AiNpc.MossConnectionState (YamaEngine/NPC/AiNpc/MossLiveProtocol.cs:92)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcIntentKind"), "类型应存在: YamaEngine.NPC.NpcIntentKind (YamaEngine/NPC/NpcBrain.cs:35)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcIntent"), "类型应存在: YamaEngine.NPC.NpcIntent (YamaEngine/NPC/NpcBrain.cs:41)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcNeedType"), "类型应存在: YamaEngine.NPC.NpcNeedType (YamaEngine/NPC/NpcBrain.cs:62)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcNeeds"), "类型应存在: YamaEngine.NPC.NpcNeeds (YamaEngine/NPC/NpcBrain.cs:77)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcBrain"), "类型应存在: YamaEngine.NPC.NpcBrain (YamaEngine/NPC/NpcBrain.cs:180)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcQuestKind"), "类型应存在: YamaEngine.NPC.NpcQuestKind (YamaEngine/NPC/NpcBrain.cs:438)");
    }

    // 子系统 NPC：35 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_NPC_1()
    {
        AssertTrue(TypeExists("YamaEngine.NPC.NpcQuestState"), "类型应存在: YamaEngine.NPC.NpcQuestState (YamaEngine/NPC/NpcBrain.cs:439)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcQuest"), "类型应存在: YamaEngine.NPC.NpcQuest (YamaEngine/NPC/NpcBrain.cs:442)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcQuestSystem"), "类型应存在: YamaEngine.NPC.NpcQuestSystem (YamaEngine/NPC/NpcBrain.cs:475)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcSocialEvent"), "类型应存在: YamaEngine.NPC.NpcSocialEvent (YamaEngine/NPC/NpcBrain.cs:509)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcSocialSimulation"), "类型应存在: YamaEngine.NPC.NpcSocialSimulation (YamaEngine/NPC/NpcBrain.cs:525)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcDialogueResult"), "类型应存在: YamaEngine.NPC.NpcDialogueResult (YamaEngine/NPC/NpcBrain.cs:628)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcToNpcConversation"), "类型应存在: YamaEngine.NPC.NpcToNpcConversation (YamaEngine/NPC/NpcBrain.cs:640)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcActivityKindExtension"), "类型应存在: YamaEngine.NPC.NpcActivityKindExtension (YamaEngine/NPC/NpcBrain.cs:758)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcRoutineGenerator"), "类型应存在: YamaEngine.NPC.NpcRoutineGenerator (YamaEngine/NPC/NpcBrain.cs:780)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcBrainKeys"), "类型应存在: YamaEngine.NPC.NpcBrainKeys (YamaEngine/NPC/NpcBrainWiring.cs:22)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcBrainResolver"), "类型应存在: YamaEngine.NPC.NpcBrainResolver (YamaEngine/NPC/NpcBrainWiring.cs:34)");
        AssertTrue(TypeExists("YamaEngine.NPC.BTService_NpcBrain"), "类型应存在: YamaEngine.NPC.BTService_NpcBrain (YamaEngine/NPC/NpcBrainWiring.cs:44)");
        AssertTrue(TypeExists("YamaEngine.NPC.BTTask_NpcIntent"), "类型应存在: YamaEngine.NPC.BTTask_NpcIntent (YamaEngine/NPC/NpcBrainWiring.cs:67)");
        AssertTrue(TypeExists("YamaEngine.NPC.StateTreeTask_NpcIntent"), "类型应存在: YamaEngine.NPC.StateTreeTask_NpcIntent (YamaEngine/NPC/NpcBrainWiring.cs:94)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcDecisionSystem"), "类型应存在: YamaEngine.NPC.NpcDecisionSystem (YamaEngine/NPC/NpcDecisionSystem.cs:30)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcPersonality"), "类型应存在: YamaEngine.NPC.NpcPersonality (YamaEngine/NPC/NpcSystem.cs:29)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcEmotionType"), "类型应存在: YamaEngine.NPC.NpcEmotionType (YamaEngine/NPC/NpcSystem.cs:77)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcEmotionState"), "类型应存在: YamaEngine.NPC.NpcEmotionState (YamaEngine/NPC/NpcSystem.cs:83)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcMemoryKind"), "类型应存在: YamaEngine.NPC.NpcMemoryKind (YamaEngine/NPC/NpcSystem.cs:135)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcMemoryEntry"), "类型应存在: YamaEngine.NPC.NpcMemoryEntry (YamaEngine/NPC/NpcSystem.cs:138)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcMemory"), "类型应存在: YamaEngine.NPC.NpcMemory (YamaEngine/NPC/NpcSystem.cs:151)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcRelationship"), "类型应存在: YamaEngine.NPC.NpcRelationship (YamaEngine/NPC/NpcSystem.cs:212)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcActivityKind"), "类型应存在: YamaEngine.NPC.NpcActivityKind (YamaEngine/NPC/NpcSystem.cs:243)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcScheduleActivity"), "类型应存在: YamaEngine.NPC.NpcScheduleActivity (YamaEngine/NPC/NpcSystem.cs:246)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcSchedule"), "类型应存在: YamaEngine.NPC.NpcSchedule (YamaEngine/NPC/NpcSystem.cs:262)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcDialogue"), "类型应存在: YamaEngine.NPC.NpcDialogue (YamaEngine/NPC/NpcSystem.cs:305)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcCharacter"), "类型应存在: YamaEngine.NPC.NpcCharacter (YamaEngine/NPC/NpcSystem.cs:373)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcWorld"), "类型应存在: YamaEngine.NPC.NpcWorld (YamaEngine/NPC/NpcSystem.cs:435)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcPerceivedEntity"), "类型应存在: YamaEngine.NPC.NpcPerceivedEntity (YamaEngine/NPC/NpcSystem.cs:470)");
        AssertTrue(TypeExists("YamaEngine.NPC.NpcPerception"), "类型应存在: YamaEngine.NPC.NpcPerception (YamaEngine/NPC/NpcSystem.cs:488)");
        AssertTrue(TypeExists("YamaEngine.NPC.ExplosionEvent"), "类型应存在: YamaEngine.NPC.ExplosionEvent (YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs:25)");
        AssertTrue(TypeExists("YamaEngine.NPC.PhysicsEmotionCrowdBridge"), "类型应存在: YamaEngine.NPC.PhysicsEmotionCrowdBridge (YamaEngine/NPC/PhysicsEmotionCrowdBridge.cs:43)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcCharacterHost"), "类型应存在: YamaEngine.NPC.Runtime.NpcCharacterHost (YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs:13)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcBrainExecutor"), "类型应存在: YamaEngine.NPC.Runtime.NpcBrainExecutor (YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs:64)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRuntimeLlmAdapter"), "类型应存在: YamaEngine.NPC.Runtime.NpcRuntimeLlmAdapter (YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs:105)");
    }

    // 子系统 NPC：35 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_NPC_2()
    {
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRuntimeBridge"), "类型应存在: YamaEngine.NPC.Runtime.NpcRuntimeBridge (YamaEngine/NPC/Runtime/NpcRuntimeAdapter.cs:118)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtBelief"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtBelief (YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs:11)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtBeliefStore"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtBeliefStore (YamaEngine/NPC/Runtime/NpcRuntimeBeliefs.cs:30)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtScope"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtScope (YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs:11)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtFact"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtFact (YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs:13)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRuntimeBlackboard"), "类型应存在: YamaEngine.NPC.Runtime.NpcRuntimeBlackboard (YamaEngine/NPC/Runtime/NpcRuntimeBlackboard.cs:23)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtMemoryRecord"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtMemoryRecord (YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs:9)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtMemoryStore"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtMemoryStore (YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs:29)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtSocialEdge"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtSocialEdge (YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs:185)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtSocialGraph"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtSocialGraph (YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs:193)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtCandidate"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtCandidate (YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs:291)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtMotivationArbiter"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtMotivationArbiter (YamaEngine/NPC/Runtime/NpcRuntimeCognition.cs:300)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtPhase"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtPhase (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:11)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtLod"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtLod (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:12)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtNeed"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtNeed (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:13)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtMemoryKind"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtMemoryKind (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:14)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtIntentNames"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtIntentNames (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:17)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtRandom"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtRandom (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:34)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtStateBag"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtStateBag (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:55)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.INpcRtStateful"), "类型应存在: YamaEngine.NPC.Runtime.INpcRtStateful (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:104)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtActor"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtActor (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:111)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtPercept"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtPercept (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:164)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtCommand"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtCommand (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:178)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtArbitration"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtArbitration (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:192)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtBudget"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtBudget (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:202)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.INpcRtHost"), "类型应存在: YamaEngine.NPC.Runtime.INpcRtHost (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:215)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.INpcRtExecutor"), "类型应存在: YamaEngine.NPC.Runtime.INpcRtExecutor (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:225)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.INpcRtLlmPort"), "类型应存在: YamaEngine.NPC.Runtime.INpcRtLlmPort (YamaEngine/NPC/Runtime/NpcRuntimeCore.cs:233)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtStarvationReport"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtStarvationReport (YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs:9)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtFairScheduler"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtFairScheduler (YamaEngine/NPC/Runtime/NpcRuntimeFairness.cs:23)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtGuardResult"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtGuardResult (YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs:13)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRuntimeGuard"), "类型应存在: YamaEngine.NPC.Runtime.NpcRuntimeGuard (YamaEngine/NPC/Runtime/NpcRuntimeGuard.cs:25)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.INpcRtPathSource"), "类型应存在: YamaEngine.NPC.Runtime.INpcRtPathSource (YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs:11)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtStraightPathSource"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtStraightPathSource (YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs:17)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtWaypointPlanner"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtWaypointPlanner (YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs:29)");
    }

    // 子系统 NPC：11 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_NPC_3()
    {
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtWaypointExecutor"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtWaypointExecutor (YamaEngine/NPC/Runtime/NpcRuntimeNavigation.cs:139)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtRingLog"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtRingLog (YamaEngine/NPC/Runtime/NpcRuntimeScale.cs:11)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtConflictResolver"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtConflictResolver (YamaEngine/NPC/Runtime/NpcRuntimeScale.cs:90)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtScaleReport"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtScaleReport (YamaEngine/NPC/Runtime/NpcRuntimeScale.cs:124)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRtScaleProbe"), "类型应存在: YamaEngine.NPC.Runtime.NpcRtScaleProbe (YamaEngine/NPC/Runtime/NpcRuntimeScale.cs:138)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcRuntimeWorld"), "类型应存在: YamaEngine.NPC.Runtime.NpcRuntimeWorld (YamaEngine/NPC/Runtime/NpcRuntimeScheduler.cs:10)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.NpcHeatRequest"), "类型应存在: YamaEngine.NPC.Runtime.NpcHeatRequest (YamaEngine/NPC/Runtime/SimulationCoordinator.cs:15)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.SimulationBridgeStats"), "类型应存在: YamaEngine.NPC.Runtime.SimulationBridgeStats (YamaEngine/NPC/Runtime/SimulationCoordinator.cs:24)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.ConservationGate"), "类型应存在: YamaEngine.NPC.Runtime.ConservationGate (YamaEngine/NPC/Runtime/SimulationCoordinator.cs:40)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.SimulationCoordinator"), "类型应存在: YamaEngine.NPC.Runtime.SimulationCoordinator (YamaEngine/NPC/Runtime/SimulationCoordinator.cs:60)");
        AssertTrue(TypeExists("YamaEngine.NPC.Runtime.SimulationChaos"), "类型应存在: YamaEngine.NPC.Runtime.SimulationChaos (YamaEngine/NPC/Runtime/SimulationCoordinator.cs:253)");
    }

    // 子系统 Network：11 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_Network_0()
    {
        AssertTrue(TypeExists("YamaEngine.Network.MatchmakingRegion"), "类型应存在: YamaEngine.Network.MatchmakingRegion (YamaEngine/Network/NetworkMatchmaking.cs:3)");
        AssertTrue(TypeExists("YamaEngine.Network.MatchmakingMode"), "类型应存在: YamaEngine.Network.MatchmakingMode (YamaEngine/Network/NetworkMatchmaking.cs:4)");
        AssertTrue(TypeExists("YamaEngine.Network.GameMode"), "类型应存在: YamaEngine.Network.GameMode (YamaEngine/Network/NetworkMatchmaking.cs:5)");
        AssertTrue(TypeExists("YamaEngine.Network.SkillBucket"), "类型应存在: YamaEngine.Network.SkillBucket (YamaEngine/Network/NetworkMatchmaking.cs:6)");
        AssertTrue(TypeExists("YamaEngine.Network.PlayerMatchData"), "类型应存在: YamaEngine.Network.PlayerMatchData (YamaEngine/Network/NetworkMatchmaking.cs:8)");
        AssertTrue(TypeExists("YamaEngine.Network.MatchConfig"), "类型应存在: YamaEngine.Network.MatchConfig (YamaEngine/Network/NetworkMatchmaking.cs:17)");
        AssertTrue(TypeExists("YamaEngine.Network.MatchResult"), "类型应存在: YamaEngine.Network.MatchResult (YamaEngine/Network/NetworkMatchmaking.cs:28)");
        AssertTrue(TypeExists("YamaEngine.Network.LeaderboardEntry"), "类型应存在: YamaEngine.Network.LeaderboardEntry (YamaEngine/Network/NetworkMatchmaking.cs:36)");
        AssertTrue(TypeExists("YamaEngine.Network.MatchmakingQueue"), "类型应存在: YamaEngine.Network.MatchmakingQueue (YamaEngine/Network/NetworkMatchmaking.cs:45)");
        AssertTrue(TypeExists("YamaEngine.Network.SkillRatingSystem"), "类型应存在: YamaEngine.Network.SkillRatingSystem (YamaEngine/Network/NetworkMatchmaking.cs:104)");
        AssertTrue(TypeExists("YamaEngine.Network.Leaderboard"), "类型应存在: YamaEngine.Network.Leaderboard (YamaEngine/Network/NetworkMatchmaking.cs:149)");
    }

    // 子系统 Physics：35 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_Physics_0()
    {
        AssertTrue(TypeExists("YamaEngine.Physics.ShapeType"), "类型应存在: YamaEngine.Physics.ShapeType (YamaEngine/Physics/PhysicsSystem.cs:10)");
        AssertTrue(TypeExists("YamaEngine.Physics.BodyType"), "类型应存在: YamaEngine.Physics.BodyType (YamaEngine/Physics/PhysicsSystem.cs:11)");
        AssertTrue(TypeExists("YamaEngine.Physics.CollisionChannel"), "类型应存在: YamaEngine.Physics.CollisionChannel (YamaEngine/Physics/PhysicsSystem.cs:12)");
        AssertTrue(TypeExists("YamaEngine.Physics.CollisionResponse"), "类型应存在: YamaEngine.Physics.CollisionResponse (YamaEngine/Physics/PhysicsSystem.cs:13)");
        AssertTrue(TypeExists("YamaEngine.Physics.ConstraintTypeKind"), "类型应存在: YamaEngine.Physics.ConstraintTypeKind (YamaEngine/Physics/PhysicsSystem.cs:14)");
        AssertTrue(TypeExists("YamaEngine.Physics.RigidBodyConfig"), "类型应存在: YamaEngine.Physics.RigidBodyConfig (YamaEngine/Physics/PhysicsSystem.cs:17)");
        AssertTrue(TypeExists("YamaEngine.Physics.HitResult"), "类型应存在: YamaEngine.Physics.HitResult (YamaEngine/Physics/PhysicsSystem.cs:26)");
        AssertTrue(TypeExists("YamaEngine.Physics.ConstraintConfig"), "类型应存在: YamaEngine.Physics.ConstraintConfig (YamaEngine/Physics/PhysicsSystem.cs:32)");
        AssertTrue(TypeExists("YamaEngine.Physics.DynamicBVH"), "类型应存在: YamaEngine.Physics.DynamicBVH (YamaEngine/Physics/PhysicsSystem.cs:41)");
        AssertTrue(TypeExists("YamaEngine.Physics.CollisionUtils"), "类型应存在: YamaEngine.Physics.CollisionUtils (YamaEngine/Physics/PhysicsSystem.cs:103)");
        AssertTrue(TypeExists("YamaEngine.Physics.PhysicsWorldSystem"), "类型应存在: YamaEngine.Physics.PhysicsWorldSystem (YamaEngine/Physics/PhysicsSystem.cs:160)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.ThermalExpansion"), "类型应存在: YamaEngine.Physics.Reality.ThermalExpansion (YamaEngine/Physics/Reality/RealityActiveSet.cs:11)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.ActiveCellSet"), "类型应存在: YamaEngine.Physics.Reality.ActiveCellSet (YamaEngine/Physics/Reality/RealityActiveSet.cs:52)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.RealitySchema"), "类型应存在: YamaEngine.Physics.Reality.RealitySchema (YamaEngine/Physics/Reality/RealityActiveSet.cs:141)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.ChemFormula"), "类型应存在: YamaEngine.Physics.Reality.ChemFormula (YamaEngine/Physics/Reality/RealityChemistry.cs:9)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.ChemTerm"), "类型应存在: YamaEngine.Physics.Reality.ChemTerm (YamaEngine/Physics/Reality/RealityChemistry.cs:46)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.ChemEquation"), "类型应存在: YamaEngine.Physics.Reality.ChemEquation (YamaEngine/Physics/Reality/RealityChemistry.cs:53)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.ChemReaction"), "类型应存在: YamaEngine.Physics.Reality.ChemReaction (YamaEngine/Physics/Reality/RealityChemistry.cs:128)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.ChemReactor"), "类型应存在: YamaEngine.Physics.Reality.ChemReactor (YamaEngine/Physics/Reality/RealityChemistry.cs:156)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.ChemPhase"), "类型应存在: YamaEngine.Physics.Reality.ChemPhase (YamaEngine/Physics/Reality/RealityCore.cs:10)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.ChemSubstance"), "类型应存在: YamaEngine.Physics.Reality.ChemSubstance (YamaEngine/Physics/Reality/RealityCore.cs:12)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.ChemSubstanceTable"), "类型应存在: YamaEngine.Physics.Reality.ChemSubstanceTable (YamaEngine/Physics/Reality/RealityCore.cs:37)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.ChemUnits"), "类型应存在: YamaEngine.Physics.Reality.ChemUnits (YamaEngine/Physics/Reality/RealityCore.cs:108)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.RealityAssert"), "类型应存在: YamaEngine.Physics.Reality.RealityAssert (YamaEngine/Physics/Reality/RealityCore.cs:118)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.RealityEvent"), "类型应存在: YamaEngine.Physics.Reality.RealityEvent (YamaEngine/Physics/Reality/RealityCore.cs:130)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.RealityRng"), "类型应存在: YamaEngine.Physics.Reality.RealityRng (YamaEngine/Physics/Reality/RealityCore.cs:143)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.IRealityBodySink"), "类型应存在: YamaEngine.Physics.Reality.IRealityBodySink (YamaEngine/Physics/Reality/RealityCore.cs:158)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.IdealGas"), "类型应存在: YamaEngine.Physics.Reality.IdealGas (YamaEngine/Physics/Reality/RealityGas.cs:11)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.PressureVessel"), "类型应存在: YamaEngine.Physics.Reality.PressureVessel (YamaEngine/Physics/Reality/RealityGas.cs:35)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.ReversibleReaction"), "类型应存在: YamaEngine.Physics.Reality.ReversibleReaction (YamaEngine/Physics/Reality/RealityGas.cs:112)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.RealityMassLedger"), "类型应存在: YamaEngine.Physics.Reality.RealityMassLedger (YamaEngine/Physics/Reality/RealityScenarios.cs:10)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.RealityScenarioResult"), "类型应存在: YamaEngine.Physics.Reality.RealityScenarioResult (YamaEngine/Physics/Reality/RealityScenarios.cs:32)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.RealityScenarioLibrary"), "类型应存在: YamaEngine.Physics.Reality.RealityScenarioLibrary (YamaEngine/Physics/Reality/RealityScenarios.cs:48)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.RealityStressWalk"), "类型应存在: YamaEngine.Physics.Reality.RealityStressWalk (YamaEngine/Physics/Reality/RealityScenarios.cs:113)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.ThermalGrid"), "类型应存在: YamaEngine.Physics.Reality.ThermalGrid (YamaEngine/Physics/Reality/RealityThermodynamics.cs:10)");
    }

    // 子系统 Physics：7 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_Physics_1()
    {
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.CombustionModel"), "类型应存在: YamaEngine.Physics.Reality.CombustionModel (YamaEngine/Physics/Reality/RealityThermodynamics.cs:169)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.SpeciesField"), "类型应存在: YamaEngine.Physics.Reality.SpeciesField (YamaEngine/Physics/Reality/RealityTransport.cs:10)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.DegradationCell"), "类型应存在: YamaEngine.Physics.Reality.DegradationCell (YamaEngine/Physics/Reality/RealityTransport.cs:115)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.MaterialDegradation"), "类型应存在: YamaEngine.Physics.Reality.MaterialDegradation (YamaEngine/Physics/Reality/RealityTransport.cs:124)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.ConservationReport"), "类型应存在: YamaEngine.Physics.Reality.ConservationReport (YamaEngine/Physics/Reality/RealityWorld.cs:10)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.RealitySnapshot"), "类型应存在: YamaEngine.Physics.Reality.RealitySnapshot (YamaEngine/Physics/Reality/RealityWorld.cs:23)");
        AssertTrue(TypeExists("YamaEngine.Physics.Reality.RealityWorld"), "类型应存在: YamaEngine.Physics.Reality.RealityWorld (YamaEngine/Physics/Reality/RealityWorld.cs:68)");
    }

    // 子系统 Rendering：35 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_Rendering_0()
    {
        AssertTrue(TypeExists("YamaEngine.Rendering.AdditionalEffectShadersGLSL"), "类型应存在: YamaEngine.Rendering.AdditionalEffectShadersGLSL (YamaEngine/Rendering/AdditionalEffectShadersGLSL.cs:16)");
        AssertTrue(TypeExists("YamaEngine.Rendering.AtmosphereShadersGLSL"), "类型应存在: YamaEngine.Rendering.AtmosphereShadersGLSL (YamaEngine/Rendering/AtmosphereShadersGLSL.cs:17)");
        AssertTrue(TypeExists("YamaEngine.Rendering.TonemapOperator"), "类型应存在: YamaEngine.Rendering.TonemapOperator (YamaEngine/Rendering/ColorGrading.cs:3)");
        AssertTrue(TypeExists("YamaEngine.Rendering.ColorSpace"), "类型应存在: YamaEngine.Rendering.ColorSpace (YamaEngine/Rendering/ColorGrading.cs:4)");
        AssertTrue(TypeExists("YamaEngine.Rendering.WhiteBalanceMode"), "类型应存在: YamaEngine.Rendering.WhiteBalanceMode (YamaEngine/Rendering/ColorGrading.cs:5)");
        AssertTrue(TypeExists("YamaEngine.Rendering.LutResolution"), "类型应存在: YamaEngine.Rendering.LutResolution (YamaEngine/Rendering/ColorGrading.cs:6)");
        AssertTrue(TypeExists("YamaEngine.Rendering.ColorGrading"), "类型应存在: YamaEngine.Rendering.ColorGrading (YamaEngine/Rendering/ColorGrading.cs:9)");
        AssertTrue(TypeExists("YamaEngine.Rendering.BloomEffect"), "类型应存在: YamaEngine.Rendering.BloomEffect (YamaEngine/Rendering/ColorGrading.cs:180)");
        AssertTrue(TypeExists("YamaEngine.Rendering.MotionBlurEffect"), "类型应存在: YamaEngine.Rendering.MotionBlurEffect (YamaEngine/Rendering/ColorGrading.cs:207)");
        AssertTrue(TypeExists("YamaEngine.Rendering.DepthOfFieldEffect"), "类型应存在: YamaEngine.Rendering.DepthOfFieldEffect (YamaEngine/Rendering/ColorGrading.cs:213)");
        AssertTrue(TypeExists("YamaEngine.Rendering.LensFlareEffect"), "类型应存在: YamaEngine.Rendering.LensFlareEffect (YamaEngine/Rendering/ColorGrading.cs:228)");
        AssertTrue(TypeExists("YamaEngine.Rendering.SSAOEffect"), "类型应存在: YamaEngine.Rendering.SSAOEffect (YamaEngine/Rendering/ColorGrading.cs:249)");
        AssertTrue(TypeExists("YamaEngine.Rendering.DeferredAdvancedPipeline"), "类型应存在: YamaEngine.Rendering.DeferredAdvancedPipeline (YamaEngine/Rendering/DeferredAdvancedPipeline.cs:25)");
        AssertTrue(TypeExists("YamaEngine.Rendering.DeferredLightingUBO"), "类型应存在: YamaEngine.Rendering.DeferredLightingUBO (YamaEngine/Rendering/DeferredGpuRenderer.cs:27)");
        AssertTrue(TypeExists("YamaEngine.Rendering.DeferredMaterialUBO"), "类型应存在: YamaEngine.Rendering.DeferredMaterialUBO (YamaEngine/Rendering/DeferredGpuRenderer.cs:49)");
        AssertTrue(TypeExists("YamaEngine.Rendering.DeferredGpuRenderer"), "类型应存在: YamaEngine.Rendering.DeferredGpuRenderer (YamaEngine/Rendering/DeferredGpuRenderer.cs:62)");
        AssertTrue(TypeExists("YamaEngine.Rendering.DeferredLightKind"), "类型应存在: YamaEngine.Rendering.DeferredLightKind (YamaEngine/Rendering/DeferredRenderPipeline.cs:26)");
        AssertTrue(TypeExists("YamaEngine.Rendering.DeferredLight"), "类型应存在: YamaEngine.Rendering.DeferredLight (YamaEngine/Rendering/DeferredRenderPipeline.cs:35)");
        AssertTrue(TypeExists("YamaEngine.Rendering.DeferredSurface"), "类型应存在: YamaEngine.Rendering.DeferredSurface (YamaEngine/Rendering/DeferredRenderPipeline.cs:73)");
        AssertTrue(TypeExists("YamaEngine.Rendering.DeferredRenderPipeline"), "类型应存在: YamaEngine.Rendering.DeferredRenderPipeline (YamaEngine/Rendering/DeferredRenderPipeline.cs:97)");
        AssertTrue(TypeExists("YamaEngine.Rendering.DeferredShadersGLSL"), "类型应存在: YamaEngine.Rendering.DeferredShadersGLSL (YamaEngine/Rendering/DeferredShadersGLSL.cs:22)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GpuPassKind"), "类型应存在: YamaEngine.Rendering.GpuPassKind (YamaEngine/Rendering/GpuDeferredPipeline.cs:26)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GpuRenderTarget"), "类型应存在: YamaEngine.Rendering.GpuRenderTarget (YamaEngine/Rendering/GpuDeferredPipeline.cs:36)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GpuPassRecord"), "类型应存在: YamaEngine.Rendering.GpuPassRecord (YamaEngine/Rendering/GpuDeferredPipeline.cs:53)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GpuPipelineDesc"), "类型应存在: YamaEngine.Rendering.GpuPipelineDesc (YamaEngine/Rendering/GpuDeferredPipeline.cs:68)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GpuPipelineStats"), "类型应存在: YamaEngine.Rendering.GpuPipelineStats (YamaEngine/Rendering/GpuDeferredPipeline.cs:79)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GpuFramePlan"), "类型应存在: YamaEngine.Rendering.GpuFramePlan (YamaEngine/Rendering/GpuDeferredPipeline.cs:106)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GpuDeferredPipeline"), "类型应存在: YamaEngine.Rendering.GpuDeferredPipeline (YamaEngine/Rendering/GpuDeferredPipeline.cs:160)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GpuPipelineBridge"), "类型应存在: YamaEngine.Rendering.GpuPipelineBridge (YamaEngine/Rendering/GpuDeferredPipeline.cs:555)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GpuShaderCompileResult"), "类型应存在: YamaEngine.Rendering.GpuShaderCompileResult (YamaEngine/Rendering/GpuShaderCompiler.cs:19)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GpuShaderCompiler"), "类型应存在: YamaEngine.Rendering.GpuShaderCompiler (YamaEngine/Rendering/GpuShaderCompiler.cs:40)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GeometryBufferTexture"), "类型应存在: YamaEngine.Rendering.GeometryBufferTexture (YamaEngine/Rendering/HybridShading.cs:3)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GeometryBuffer"), "类型应存在: YamaEngine.Rendering.GeometryBuffer (YamaEngine/Rendering/HybridShading.cs:6)");
        AssertTrue(TypeExists("YamaEngine.Rendering.PunctualLight"), "类型应存在: YamaEngine.Rendering.PunctualLight (YamaEngine/Rendering/HybridShading.cs:29)");
        AssertTrue(TypeExists("YamaEngine.Rendering.LightGridCell"), "类型应存在: YamaEngine.Rendering.LightGridCell (YamaEngine/Rendering/HybridShading.cs:36)");
    }

    // 子系统 Rendering：35 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_Rendering_1()
    {
        AssertTrue(TypeExists("YamaEngine.Rendering.ClusteredLightCulling"), "类型应存在: YamaEngine.Rendering.ClusteredLightCulling (YamaEngine/Rendering/HybridShading.cs:41)");
        AssertTrue(TypeExists("YamaEngine.Rendering.MaterialShaderParams"), "类型应存在: YamaEngine.Rendering.MaterialShaderParams (YamaEngine/Rendering/HybridShading.cs:89)");
        AssertTrue(TypeExists("YamaEngine.Rendering.ShaderEvaluator"), "类型应存在: YamaEngine.Rendering.ShaderEvaluator (YamaEngine/Rendering/HybridShading.cs:98)");
        AssertTrue(TypeExists("YamaEngine.Rendering.ShaderLibrary"), "类型应存在: YamaEngine.Rendering.ShaderLibrary (YamaEngine/Rendering/HybridShading.cs:141)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GeometryHelpers"), "类型应存在: YamaEngine.Rendering.GeometryHelpers (YamaEngine/Rendering/HybridShading.cs:229)");
        AssertTrue(TypeExists("YamaEngine.Rendering.IBLShadersGLSL"), "类型应存在: YamaEngine.Rendering.IBLShadersGLSL (YamaEngine/Rendering/IBLShadersGLSL.cs:19)");
        AssertTrue(TypeExists("YamaEngine.Rendering.PostProcessStackGLSL"), "类型应存在: YamaEngine.Rendering.PostProcessStackGLSL (YamaEngine/Rendering/PostProcessStackGLSL.cs:13)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GapStatus"), "类型应存在: YamaEngine.Rendering.GapStatus (YamaEngine/Rendering/RenderGapAudit.cs:17)");
        AssertTrue(TypeExists("YamaEngine.Rendering.RenderGapItem"), "类型应存在: YamaEngine.Rendering.RenderGapItem (YamaEngine/Rendering/RenderGapAudit.cs:20)");
        AssertTrue(TypeExists("YamaEngine.Rendering.RenderGapReport"), "类型应存在: YamaEngine.Rendering.RenderGapReport (YamaEngine/Rendering/RenderGapAudit.cs:29)");
        AssertTrue(TypeExists("YamaEngine.Rendering.RenderPath"), "类型应存在: YamaEngine.Rendering.RenderPath (YamaEngine/Rendering/RenderPipeline.cs:9)");
        AssertTrue(TypeExists("YamaEngine.Rendering.ShadowQuality"), "类型应存在: YamaEngine.Rendering.ShadowQuality (YamaEngine/Rendering/RenderPipeline.cs:10)");
        AssertTrue(TypeExists("YamaEngine.Rendering.AntiAliasing"), "类型应存在: YamaEngine.Rendering.AntiAliasing (YamaEngine/Rendering/RenderPipeline.cs:11)");
        AssertTrue(TypeExists("YamaEngine.Rendering.ReflectionMethod"), "类型应存在: YamaEngine.Rendering.ReflectionMethod (YamaEngine/Rendering/RenderPipeline.cs:12)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GlobalIllumination"), "类型应存在: YamaEngine.Rendering.GlobalIllumination (YamaEngine/Rendering/RenderPipeline.cs:13)");
        AssertTrue(TypeExists("YamaEngine.Rendering.RenderFeatureFlags"), "类型应存在: YamaEngine.Rendering.RenderFeatureFlags (YamaEngine/Rendering/RenderPipeline.cs:16)");
        AssertTrue(TypeExists("YamaEngine.Rendering.RenderPipelineSettings"), "类型应存在: YamaEngine.Rendering.RenderPipelineSettings (YamaEngine/Rendering/RenderPipeline.cs:28)");
        AssertTrue(TypeExists("YamaEngine.Rendering.AABB"), "类型应存在: YamaEngine.Rendering.AABB (YamaEngine/Rendering/RenderPipeline.cs:46)");
        AssertTrue(TypeExists("YamaEngine.Rendering.Sphere"), "类型应存在: YamaEngine.Rendering.Sphere (YamaEngine/Rendering/RenderPipeline.cs:83)");
        AssertTrue(TypeExists("YamaEngine.Rendering.Plane"), "类型应存在: YamaEngine.Rendering.Plane (YamaEngine/Rendering/RenderPipeline.cs:84)");
        AssertTrue(TypeExists("YamaEngine.Rendering.Ray"), "类型应存在: YamaEngine.Rendering.Ray (YamaEngine/Rendering/RenderPipeline.cs:85)");
        AssertTrue(TypeExists("YamaEngine.Rendering.IntersectionResult"), "类型应存在: YamaEngine.Rendering.IntersectionResult (YamaEngine/Rendering/RenderPipeline.cs:87)");
        AssertTrue(TypeExists("YamaEngine.Rendering.Frustum"), "类型应存在: YamaEngine.Rendering.Frustum (YamaEngine/Rendering/RenderPipeline.cs:89)");
        AssertTrue(TypeExists("YamaEngine.Rendering.ViewData"), "类型应存在: YamaEngine.Rendering.ViewData (YamaEngine/Rendering/RenderPipeline.cs:124)");
        AssertTrue(TypeExists("YamaEngine.Rendering.FrameResourcePool"), "类型应存在: YamaEngine.Rendering.FrameResourcePool (YamaEngine/Rendering/RenderPipeline.cs:137)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GPUDrivenCullingSystem"), "类型应存在: YamaEngine.Rendering.GPUDrivenCullingSystem (YamaEngine/Rendering/RenderPipeline.cs:153)");
        AssertTrue(TypeExists("YamaEngine.Rendering.IRenderPass"), "类型应存在: YamaEngine.Rendering.IRenderPass (YamaEngine/Rendering/RenderPipeline.cs:182)");
        AssertTrue(TypeExists("YamaEngine.Rendering.BaseRenderPass"), "类型应存在: YamaEngine.Rendering.BaseRenderPass (YamaEngine/Rendering/RenderPipeline.cs:184)");
        AssertTrue(TypeExists("YamaEngine.Rendering.ShadowMapPass"), "类型应存在: YamaEngine.Rendering.ShadowMapPass (YamaEngine/Rendering/RenderPipeline.cs:192)");
        AssertTrue(TypeExists("YamaEngine.Rendering.SSAOPass"), "类型应存在: YamaEngine.Rendering.SSAOPass (YamaEngine/Rendering/RenderPipeline.cs:214)");
        AssertTrue(TypeExists("YamaEngine.Rendering.BloomPass"), "类型应存在: YamaEngine.Rendering.BloomPass (YamaEngine/Rendering/RenderPipeline.cs:234)");
        AssertTrue(TypeExists("YamaEngine.Rendering.TonemappingPass"), "类型应存在: YamaEngine.Rendering.TonemappingPass (YamaEngine/Rendering/RenderPipeline.cs:242)");
        AssertTrue(TypeExists("YamaEngine.Rendering.DepthOfFieldPass"), "类型应存在: YamaEngine.Rendering.DepthOfFieldPass (YamaEngine/Rendering/RenderPipeline.cs:251)");
        AssertTrue(TypeExists("YamaEngine.Rendering.MotionBlurPass"), "类型应存在: YamaEngine.Rendering.MotionBlurPass (YamaEngine/Rendering/RenderPipeline.cs:252)");
        AssertTrue(TypeExists("YamaEngine.Rendering.ScreenSpaceReflectionPass"), "类型应存在: YamaEngine.Rendering.ScreenSpaceReflectionPass (YamaEngine/Rendering/RenderPipeline.cs:253)");
    }

    // 子系统 Rendering：21 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_Rendering_2()
    {
        AssertTrue(TypeExists("YamaEngine.Rendering.GeometryBufferPass"), "类型应存在: YamaEngine.Rendering.GeometryBufferPass (YamaEngine/Rendering/RenderPipeline.cs:254)");
        AssertTrue(TypeExists("YamaEngine.Rendering.MainLightingPass"), "类型应存在: YamaEngine.Rendering.MainLightingPass (YamaEngine/Rendering/RenderPipeline.cs:255)");
        AssertTrue(TypeExists("YamaEngine.Rendering.PresentPass"), "类型应存在: YamaEngine.Rendering.PresentPass (YamaEngine/Rendering/RenderPipeline.cs:256)");
        AssertTrue(TypeExists("YamaEngine.Rendering.SceneRenderData"), "类型应存在: YamaEngine.Rendering.SceneRenderData (YamaEngine/Rendering/RenderPipeline.cs:262)");
        AssertTrue(TypeExists("YamaEngine.Rendering.VirtualTextureSystem"), "类型应存在: YamaEngine.Rendering.VirtualTextureSystem (YamaEngine/Rendering/RenderPipeline.cs:275)");
        AssertTrue(TypeExists("YamaEngine.Rendering.LightManager"), "类型应存在: YamaEngine.Rendering.LightManager (YamaEngine/Rendering/RenderPipeline.cs:312)");
        AssertTrue(TypeExists("YamaEngine.Rendering.DecalManager"), "类型应存在: YamaEngine.Rendering.DecalManager (YamaEngine/Rendering/RenderPipeline.cs:343)");
        AssertTrue(TypeExists("YamaEngine.Rendering.RenderPipeline"), "类型应存在: YamaEngine.Rendering.RenderPipeline (YamaEngine/Rendering/RenderPipeline.cs:365)");
        AssertTrue(TypeExists("YamaEngine.Rendering.CloudLayerConfig"), "类型应存在: YamaEngine.Rendering.CloudLayerConfig (YamaEngine/Rendering/VolumetricClouds.cs:3)");
        AssertTrue(TypeExists("YamaEngine.Rendering.TextureShape"), "类型应存在: YamaEngine.Rendering.TextureShape (YamaEngine/Rendering/VolumetricClouds.cs:17)");
        AssertTrue(TypeExists("YamaEngine.Rendering.CloudSimulation"), "类型应存在: YamaEngine.Rendering.CloudSimulation (YamaEngine/Rendering/VolumetricClouds.cs:19)");
        AssertTrue(TypeExists("YamaEngine.Rendering.WaterQuality"), "类型应存在: YamaEngine.Rendering.WaterQuality (YamaEngine/Rendering/WaterRendering.cs:4)");
        AssertTrue(TypeExists("YamaEngine.Rendering.WaterRenderMode"), "类型应存在: YamaEngine.Rendering.WaterRenderMode (YamaEngine/Rendering/WaterRendering.cs:5)");
        AssertTrue(TypeExists("YamaEngine.Rendering.ShoreBlendMode"), "类型应存在: YamaEngine.Rendering.ShoreBlendMode (YamaEngine/Rendering/WaterRendering.cs:6)");
        AssertTrue(TypeExists("YamaEngine.Rendering.WaterConfig"), "类型应存在: YamaEngine.Rendering.WaterConfig (YamaEngine/Rendering/WaterRendering.cs:8)");
        AssertTrue(TypeExists("YamaEngine.Rendering.GerstnerWave"), "类型应存在: YamaEngine.Rendering.GerstnerWave (YamaEngine/Rendering/WaterRendering.cs:25)");
        AssertTrue(TypeExists("YamaEngine.Rendering.WaterWaveSimulation"), "类型应存在: YamaEngine.Rendering.WaterWaveSimulation (YamaEngine/Rendering/WaterRendering.cs:50)");
        AssertTrue(TypeExists("YamaEngine.Rendering.WaterBody"), "类型应存在: YamaEngine.Rendering.WaterBody (YamaEngine/Rendering/WaterRendering.cs:100)");
        AssertTrue(TypeExists("YamaEngine.Rendering.WaterManager"), "类型应存在: YamaEngine.Rendering.WaterManager (YamaEngine/Rendering/WaterRendering.cs:149)");
        AssertTrue(TypeExists("YamaEngine.Rendering.WaterInteraction"), "类型应存在: YamaEngine.Rendering.WaterInteraction (YamaEngine/Rendering/WaterRendering.cs:196)");
        AssertTrue(TypeExists("YamaEngine.Rendering.ShorelineGenerator"), "类型应存在: YamaEngine.Rendering.ShorelineGenerator (YamaEngine/Rendering/WaterRendering.cs:237)");
    }

    // 子系统 Scripting：3 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_Scripting_0()
    {
        AssertTrue(TypeExists("YamaEngine.Scripting.RotatingObject"), "类型应存在: YamaEngine.Scripting.RotatingObject (YamaEngine/Scripting/ScriptTemplates.cs:93)");
        AssertTrue(TypeExists("YamaEngine.Scripting.TriggerZone"), "类型应存在: YamaEngine.Scripting.TriggerZone (YamaEngine/Scripting/ScriptTemplates.cs:165)");
        AssertTrue(TypeExists("YamaEngine.Scripting.FollowTarget"), "类型应存在: YamaEngine.Scripting.FollowTarget (YamaEngine/Scripting/ScriptTemplates.cs:276)");
    }

    // 子系统 UI：8 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_UI_0()
    {
        AssertTrue(TypeExists("YamaEngine.UI.ButtonState"), "类型应存在: YamaEngine.UI.ButtonState (YamaEngine/UI/Button.cs:3)");
        AssertTrue(TypeExists("YamaEngine.UI.ButtonStyle"), "类型应存在: YamaEngine.UI.ButtonStyle (YamaEngine/UI/Button.cs:4)");
        AssertTrue(TypeExists("YamaEngine.UI.ClickType"), "类型应存在: YamaEngine.UI.ClickType (YamaEngine/UI/Button.cs:5)");
        AssertTrue(TypeExists("YamaEngine.UI.Toggle"), "类型应存在: YamaEngine.UI.Toggle (YamaEngine/UI/ProgressBar.cs:4)");
        AssertTrue(TypeExists("YamaEngine.UI.Dropdown"), "类型应存在: YamaEngine.UI.Dropdown (YamaEngine/UI/ProgressBar.cs:27)");
        AssertTrue(TypeExists("YamaEngine.UI.Modifier"), "类型应存在: YamaEngine.UI.Modifier (YamaEngine/UI/TextBox.cs:5)");
        AssertTrue(TypeExists("YamaEngine.UI.YamaClipboard"), "类型应存在: YamaEngine.UI.YamaClipboard (YamaEngine/UI/TextBox.cs:15)");
        AssertTrue(TypeExists("YamaEngine.UI.TextBox"), "类型应存在: YamaEngine.UI.TextBox (YamaEngine/UI/TextBox.cs:27)");
    }

    // 子系统 VisualScript：4 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_VisualScript_0()
    {
        AssertTrue(TypeExists("YamaEngine.VisualScript.BlueprintAsset"), "类型应存在: YamaEngine.VisualScript.BlueprintAsset (YamaEngine/VisualScript/BlueprintAsset.cs:18)");
        AssertTrue(TypeExists("YamaEngine.VisualScript.BlueprintVariable"), "类型应存在: YamaEngine.VisualScript.BlueprintVariable (YamaEngine/VisualScript/BlueprintClassSystem.cs:21)");
        AssertTrue(TypeExists("YamaEngine.VisualScript.BlueprintClass"), "类型应存在: YamaEngine.VisualScript.BlueprintClass (YamaEngine/VisualScript/BlueprintClassSystem.cs:51)");
        AssertTrue(TypeExists("YamaEngine.VisualScript.BlueprintInstance"), "类型应存在: YamaEngine.VisualScript.BlueprintInstance (YamaEngine/VisualScript/BlueprintClassSystem.cs:105)");
    }

    // 子系统 World：8 个契约条目，源文件见各组声明位置。
    public static void TestApiSurface_World_0()
    {
        AssertTrue(TypeExists("YamaEngine.World.TerrainConfig"), "类型应存在: YamaEngine.World.TerrainConfig (YamaEngine/World/TerrainSystem.cs:3)");
        AssertTrue(TypeExists("YamaEngine.World.TerrainHeightmap"), "类型应存在: YamaEngine.World.TerrainHeightmap (YamaEngine/World/TerrainSystem.cs:14)");
        AssertTrue(TypeExists("YamaEngine.World.TerrainSplatmap"), "类型应存在: YamaEngine.World.TerrainSplatmap (YamaEngine/World/TerrainSystem.cs:114)");
        AssertTrue(TypeExists("YamaEngine.World.TerrainGrass"), "类型应存在: YamaEngine.World.TerrainGrass (YamaEngine/World/TerrainSystem.cs:142)");
        AssertTrue(TypeExists("YamaEngine.World.TerrainTrees"), "类型应存在: YamaEngine.World.TerrainTrees (YamaEngine/World/TerrainSystem.cs:159)");
        AssertTrue(TypeExists("YamaEngine.World.TerrainWater"), "类型应存在: YamaEngine.World.TerrainWater (YamaEngine/World/TerrainSystem.cs:175)");
        AssertTrue(TypeExists("YamaEngine.World.TerrainDebugger"), "类型应存在: YamaEngine.World.TerrainDebugger (YamaEngine/World/TerrainSystem.cs:199)");
        AssertTrue(TypeExists("YamaEngine.World.TerrainCollider"), "类型应存在: YamaEngine.World.TerrainCollider (YamaEngine/World/TerrainSystem.cs:223)");
    }

}
