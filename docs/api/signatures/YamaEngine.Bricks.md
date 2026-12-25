# 签名倒排索引 · `YamaEngine.Bricks`

> 108 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 108 |
| 不同成员名 | 93 |
| 涉及类型 | 16 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Accept` | `BrickComponent` | `virtual void Accept(IBrickVisitor v)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 103 |
| `Active` | `BrickEntity` | `bool Active` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 112 |
| `Add` | `BrickCost` | `BrickCost Add(BrickCost o)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 26 |
| `Add` | `BrickHotPathCounter` | `void Add(int ticks)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 353 |
| `AllKinds` | `BrickCatalogWiring` | `static string[] AllKinds()` | `YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs` | 2428 |
| `AllocBytes` | `BrickCost` | `readonly int AllocBytes` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 23 |
| `AttachTo` | `BrickCatalogWiring` | `static int AttachTo(BrickEntity entity, params string[] kinds)` | `YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs` | 4855 |
| `Available` | `BrickPool` | `int Available` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 267 |
| `BeginFrame` | `BrickBatchScheduler` | `void BeginFrame(int frameTicks)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 290 |
| `BrickComponent` | `BrickEntity` | `T Add<T>(T c) where T : BrickComponent` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 117 |
| `BrickComponent` | `BrickEntity` | `T? Get<T>() where T : BrickComponent` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 125 |
| `BrickComponent` | `BrickEntity` | `bool TryGet<T>(out T? value) where T : BrickComponent` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 131 |
| `BrickCost` | `BrickCost` | `BrickCost(int cpuTicks, int managedBytes, int allocBytes)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 24 |
| `BrickCursor` | `BrickCursor` | `BrickCursor(Span<BrickComponent> span)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 363 |
| `BrickPool` | `BrickPool` | `BrickPool(int limit = 1024)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 268 |
| `BrickPrefab` | `BrickPrefab` | `BrickPrefab(string name)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 167 |
| `BrickReader` | `BrickReader` | `BrickReader(string text)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 56 |
| `Calls` | `BrickHotPathCounter` | `long Calls` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 350 |
| `Clone` | `BrickComponent` | `abstract BrickComponent Clone()` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 99 |
| `ComponentCount` | `BrickCatalogWiring` | `const int ComponentCount = 2400` | `YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs` | 13 |
| `ComponentCount` | `BrickEntity` | `int ComponentCount` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 114 |
| `ComponentId` | `BrickComponent` | `int ComponentId` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 91 |
| `ComponentKind` | `BrickComponent` | `abstract string ComponentKind` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 94 |
| `Components` | `BrickEntity` | `IReadOnlyList<BrickComponent> Components` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 115 |
| `Contains` | `BrickChangeSet` | `bool Contains(int id)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 317 |
| `Count` | `BrickChangeSet` | `int Count` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 304 |
| `Count` | `BrickPrefab` | `int Count` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 166 |
| `Count` | `BrickReader` | `int Count` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 72 |
| `Count` | `BrickScene` | `int Count` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 185 |
| `CountKind` | `BrickDiagnostics` | `static int CountKind(IReadOnlyList<BrickComponent> items, string kind)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 383 |
| `CountOf` | `BrickScene` | `int CountOf(Type t)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 222 |
| `CpuTicks` | `BrickCost` | `readonly int CpuTicks` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 21 |
| `Create` | `BrickCatalogWiring` | `static BrickComponent? Create(string kind)` | `YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs` | 18 |
| `Create` | `BrickScene` | `BrickEntity Create(string name)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 189 |
| `Created` | `BrickPool` | `int Created` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 266 |
| `Current` | `BrickCursor` | `BrickComponent Current` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 365 |
| `DeferredCount` | `BrickBatchScheduler` | `int DeferredCount` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 289 |
| `Describe` | `BrickDiagnostics` | `static string Describe(BrickScene scene)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 371 |
| `DeserializeFrom` | `BrickComponent` | `abstract void DeserializeFrom(BrickReader r)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 101 |
| `Destroy` | `BrickScene` | `bool Destroy(int id)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 199 |
| `Diagnostics` | `BrickCatalogWiring` | `static string Diagnostics()` | `YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs` | 4875 |
| `DomainCount` | `BrickCatalogWiring` | `const int DomainCount = 12` | `YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs` | 14 |
| `DomainCounts` | `BrickCatalogWiring` | `static Dictionary<string, int> DomainCounts()` | `YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs` | 4836 |
| `DrainInto` | `BrickChangeSet` | `int DrainInto(List<int> target)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 310 |
| `Enabled` | `BrickComponent` | `bool Enabled` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 92 |
| `Entries` | `BrickBudgetLedger` | `int Entries` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 327 |
| `EstimateCost` | `BrickComponent` | `abstract BrickCost EstimateCost()` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 95 |
| `FieldCount` | `BrickWriter` | `int FieldCount` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 40 |
| `FillScratch` | `BrickScene` | `int FillScratch(Type t)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 225 |
| `Find` | `BrickScene` | `BrickEntity? Find(int id)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 208 |
| `FrameShare` | `BrickBudgetLedger` | `double FrameShare(double frameTicks)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 330 |
| `FrameShare` | `BrickCost` | `double FrameShare(double frameTicks)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 28 |
| `FrameTicks` | `BrickBatchScheduler` | `int FrameTicks` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 287 |
| `Id` | `BrickEntity` | `int Id` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 110 |
| `Instantiate` | `BrickPrefab` | `BrickEntity Instantiate(BrickScene scene, string name)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 169 |
| `InvalidateQueries` | `BrickScene` | `void InvalidateQueries()` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 209 |
| `LastUsedTicks` | `BrickScene` | `int LastUsedTicks` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 250 |
| `Ledger` | `BrickCostVisitor` | `BrickBudgetLedger Ledger` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 343 |
| `ManagedBytes` | `BrickCost` | `readonly int ManagedBytes` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 22 |
| `Mark` | `BrickChangeSet` | `bool Mark(int id)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 305 |
| `MeanTicks` | `BrickHotPathCounter` | `double MeanTicks` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 355 |
| `MoveNext` | `BrickCursor` | `bool MoveNext()` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 364 |
| `Name` | `BrickEntity` | `string Name` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 111 |
| `Name` | `BrickPrefab` | `string Name` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 165 |
| `OnAttach` | `BrickComponent` | `virtual void OnAttach(BrickEntity owner)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 96 |
| `OnDetach` | `BrickComponent` | `virtual void OnDetach()` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 97 |
| `OverBudget` | `BrickBudgetLedger` | `bool OverBudget(int frameTicks)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 329 |
| `Owner` | `BrickComponent` | `BrickEntity? Owner` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 93 |
| `ParentId` | `BrickEntity` | `int ParentId` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 113 |
| `Peak` | `BrickHotPathCounter` | `int Peak` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 352 |
| `PooledCount` | `BrickScene` | `int PooledCount` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 186 |
| `Query` | `BrickScene` | `IReadOnlyList<BrickComponent> Query(Type t)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 212 |
| `QueryCacheCount` | `BrickScene` | `int QueryCacheCount` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 187 |
| `ReadBool` | `BrickReader` | `bool ReadBool(string key, bool d)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 78 |
| `ReadInt32` | `BrickReader` | `int ReadInt32(string key, int d)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 76 |
| `ReadSingle` | `BrickReader` | `float ReadSingle(string key, float d)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 74 |
| `ReadString` | `BrickReader` | `string ReadString(string key, string d)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 80 |
| `Record` | `BrickBudgetLedger` | `void Record(BrickCost c)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 328 |
| `RegisteredBudget` | `BrickCatalogWiring` | `static BrickCost RegisteredBudget()` | `YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs` | 4869 |
| `RemainingTicks` | `BrickBatchScheduler` | `int RemainingTicks` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 296 |
| `Remove` | `BrickEntity` | `bool Remove(BrickComponent c)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 133 |
| `Rent` | `BrickPool` | `T Rent()` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 269 |
| `Report` | `BrickBudgetLedger` | `string Report()` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 331 |
| `ResetToDefault` | `BrickComponent` | `abstract void ResetToDefault()` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 98 |
| `Return` | `BrickPool` | `void Return(T item)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 275 |
| `ScratchAt` | `BrickScene` | `BrickComponent ScratchAt(int i)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 232 |
| `Serialize` | `BrickEntity` | `string Serialize()` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 145 |
| `SerializeTo` | `BrickComponent` | `abstract void SerializeTo(BrickWriter w)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 100 |
| `TickBudgeted` | `BrickScene` | `int TickBudgeted(Type t, int frameTicks)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 235 |
| `Ticks` | `BrickHotPathCounter` | `long Ticks` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 351 |
| `ToString` | `BrickCost` | `override string ToString()` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 30 |
| `ToString` | `BrickWriter` | `override string ToString()` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 49 |
| `TotalAllocBytes` | `BrickBudgetLedger` | `int TotalAllocBytes` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 326 |
| `TotalCost` | `BrickEntity` | `BrickCost TotalCost()` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 138 |
| `TotalCost` | `BrickScene` | `BrickCost TotalCost()` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 252 |
| `TotalManagedBytes` | `BrickBudgetLedger` | `int TotalManagedBytes` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 325 |
| `TotalTicks` | `BrickBudgetLedger` | `int TotalTicks` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 324 |
| `TryConsume` | `BrickBatchScheduler` | `bool TryConsume(BrickCost c)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 291 |
| `UsedTicks` | `BrickBatchScheduler` | `int UsedTicks` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 288 |
| `Validate` | `BrickComponent` | `abstract bool Validate(out string reason)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 102 |
| `VariantCount` | `BrickCatalogWiring` | `const int VariantCount = 10` | `YamaEngine/Gameplay/Bricks/BrickCatalogWiring.cs` | 15 |
| `Visit` | `BrickCostVisitor` | `void Visit(BrickComponent c)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 344 |
| `Visited` | `BrickCostVisitor` | `int Visited` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 342 |
| `With` | `BrickPrefab` | `BrickPrefab With(BrickComponent c)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 168 |
| `Write` | `BrickWriter` | `void Write(string key, float v)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 41 |
| `Write` | `BrickWriter` | `void Write(string key, int v)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 43 |
| `Write` | `BrickWriter` | `void Write(string key, bool v)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 45 |
| `Write` | `BrickWriter` | `void Write(string key, string v)` | `YamaEngine/Gameplay/Bricks/BrickKitCore.cs` | 47 |
