# 签名倒排索引 · `YamaEngine.Animation.Montage`

> 42 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 42 |
| 不同成员名 | 37 |
| 涉及类型 | 8 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AddLayer` | `MontageLayerStack` | `MontageSlotLayer AddLayer(string slotName, MontageInstance instance, float weight = 1f)` | `YamaEngine/Animation/MontageNotifySystem.cs` | 217 |
| `AddNotify` | `MontageNotifyTrack` | `void AddNotify(AnimNotify notify)` | `YamaEngine/Animation/MontageNotifySystem.cs` | 69 |
| `AddState` | `MontageNotifyTrack` | `void AddState(AnimNotifyState state)` | `YamaEngine/Animation/MontageNotifySystem.cs` | 74 |
| `Begin` | `AnimNotifyState` | `virtual void Begin(AnimNotifyContext ctx)` | `YamaEngine/Animation/MontageNotifySystem.cs` | 56 |
| `Clear` | `AnimNotifyLog` | `void Clear()` | `YamaEngine/Animation/MontageNotifySystem.cs` | 85 |
| `Clear` | `MontageLayerStack` | `void Clear()` | `YamaEngine/Animation/MontageNotifySystem.cs` | 252 |
| `End` | `AnimNotifyState` | `virtual void End(AnimNotifyContext ctx)` | `YamaEngine/Animation/MontageNotifySystem.cs` | 59 |
| `EndTime` | `AnimNotifyState` | `float EndTime` | `YamaEngine/Animation/MontageNotifySystem.cs` | 52 |
| `Events` | `AnimNotifyLog` | `List<string> Events` | `YamaEngine/Animation/MontageNotifySystem.cs` | 83 |
| `Fire` | `AnimNotify` | `virtual void Fire(AnimNotifyContext ctx)` | `YamaEngine/Animation/MontageNotifySystem.cs` | 44 |
| `GetLayer` | `MontageLayerStack` | `MontageSlotLayer? GetLayer(string slotName)` | `YamaEngine/Animation/MontageNotifySystem.cs` | 244 |
| `Instance` | `AnimNotifyContext` | `MontageInstance? Instance` | `YamaEngine/Animation/MontageNotifySystem.cs` | 31 |
| `Instance` | `MontageSlotLayer` | `MontageInstance? Instance` | `YamaEngine/Animation/MontageNotifySystem.cs` | 186 |
| `Layers` | `MontageLayerStack` | `IReadOnlyList<MontageSlotLayer> Layers` | `YamaEngine/Animation/MontageNotifySystem.cs` | 214 |
| `Log` | `AnimNotifyLog` | `void Log(string message)` | `YamaEngine/Animation/MontageNotifySystem.cs` | 84 |
| `Log` | `MontageNotifyRuntime` | `AnimNotifyLog Log` | `YamaEngine/Animation/MontageNotifySystem.cs` | 97 |
| `Mask` | `MontageSlotLayer` | `HashSet<string>? Mask` | `YamaEngine/Animation/MontageNotifySystem.cs` | 189 |
| `MontageLayerStack` | `MontageLayerStack` | `MontageLayerStack(Skeleton skeleton)` | `YamaEngine/Animation/MontageNotifySystem.cs` | 209 |
| `MontageNotifyRuntime` | `MontageNotifyRuntime` | `MontageNotifyRuntime(MontageInstance instance, IEnumerable<MontageNotifyTrack> tracks)` | `YamaEngine/Animation/MontageNotifySystem.cs` | 108 |
| `MontageSlotLayer` | `MontageSlotLayer` | `MontageSlotLayer(string slotName, MontageInstance instance, float weight = 1f)` | `YamaEngine/Animation/MontageNotifySystem.cs` | 191 |
| `Name` | `AnimNotify` | `string Name = ""` | `YamaEngine/Animation/MontageNotifySystem.cs` | 39 |
| `Name` | `AnimNotifyState` | `string Name = ""` | `YamaEngine/Animation/MontageNotifySystem.cs` | 50 |
| `Notifies` | `MontageNotifyTrack` | `List<AnimNotify> Notifies` | `YamaEngine/Animation/MontageNotifySystem.cs` | 66 |
| `NotifyFired` | `MontageNotifyRuntime` | `event Action<AnimNotify>? NotifyFired` | `YamaEngine/Animation/MontageNotifySystem.cs` | 100 |
| `RemoveInstance` | `MontageLayerStack` | `bool RemoveInstance(MontageInstance instance)` | `YamaEngine/Animation/MontageNotifySystem.cs` | 231 |
| `RemoveLayer` | `MontageLayerStack` | `bool RemoveLayer(string slotName)` | `YamaEngine/Animation/MontageNotifySystem.cs` | 225 |
| `Reset` | `MontageNotifyRuntime` | `void Reset()` | `YamaEngine/Animation/MontageNotifySystem.cs` | 166 |
| `SampleBlendedPose` | `MontageLayerStack` | `AnimPoseOutput SampleBlendedPose()` | `YamaEngine/Animation/MontageNotifySystem.cs` | 258 |
| `SetLayerWeight` | `MontageLayerStack` | `void SetLayerWeight(string slotName, float weight)` | `YamaEngine/Animation/MontageNotifySystem.cs` | 237 |
| `Skeleton` | `AnimNotifyContext` | `Skeleton? Skeleton` | `YamaEngine/Animation/MontageNotifySystem.cs` | 32 |
| `Skeleton` | `MontageLayerStack` | `Skeleton Skeleton` | `YamaEngine/Animation/MontageNotifySystem.cs` | 205 |
| `SlotName` | `MontageSlotLayer` | `string SlotName = "DefaultSlot"` | `YamaEngine/Animation/MontageNotifySystem.cs` | 184 |
| `StartTime` | `AnimNotifyState` | `float StartTime` | `YamaEngine/Animation/MontageNotifySystem.cs` | 51 |
| `StateBegan` | `MontageNotifyRuntime` | `event Action<AnimNotifyState>? StateBegan` | `YamaEngine/Animation/MontageNotifySystem.cs` | 103 |
| `StateEnded` | `MontageNotifyRuntime` | `event Action<AnimNotifyState>? StateEnded` | `YamaEngine/Animation/MontageNotifySystem.cs` | 106 |
| `States` | `MontageNotifyTrack` | `List<AnimNotifyState> States` | `YamaEngine/Animation/MontageNotifySystem.cs` | 67 |
| `Tick` | `MontageNotifyRuntime` | `void Tick(float deltaTime)` | `YamaEngine/Animation/MontageNotifySystem.cs` | 117 |
| `Time` | `AnimNotifyContext` | `float Time` | `YamaEngine/Animation/MontageNotifySystem.cs` | 33 |
| `TrackName` | `MontageNotifyTrack` | `string TrackName = "DefaultTrack"` | `YamaEngine/Animation/MontageNotifySystem.cs` | 65 |
| `Tracks` | `MontageNotifyRuntime` | `IReadOnlyList<MontageNotifyTrack> Tracks` | `YamaEngine/Animation/MontageNotifySystem.cs` | 114 |
| `TriggerTime` | `AnimNotify` | `float TriggerTime` | `YamaEngine/Animation/MontageNotifySystem.cs` | 40 |
| `Weight` | `MontageSlotLayer` | `float Weight = 1f` | `YamaEngine/Animation/MontageNotifySystem.cs` | 185 |
