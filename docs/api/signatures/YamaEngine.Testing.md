# 签名倒排索引 · `YamaEngine.Testing`

> 149 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 149 |
| 不同成员名 | 122 |
| 涉及类型 | 34 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Add` | `AdvancedAutomationRunner` | `void Add(string name, IEnumerable<string> tags, Action body, int retries = 0)` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 38 |
| `Add` | `AdvancedBenchmarkRunner` | `void Add(string name, int warmupIterations, int measuredIterations, Action body)` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 96 |
| `AreApproximatelyEqual` | `Assert` | `static void AreApproximatelyEqual(float expected, float actual, float tolerance = 0.0001f, string message = "")` | `YamaEngine/Testing/EngineTestFramework.cs` | 87 |
| `AreApproximatelyEqual` | `Assert` | `static void AreApproximatelyEqual(double expected, double actual, double tolerance = 0.0001, string message = "")` | `YamaEngine/Testing/EngineTestFramework.cs` | 93 |
| `AssertException` | `AssertException` | `AssertException(string message) : base(message)` | `YamaEngine/Testing/EngineTestFramework.cs` | 139 |
| `Attempts` | `AutomationTestResult` | `int Attempts` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 17 |
| `AverageNanoseconds` | `BenchmarkResult` | `double AverageNanoseconds` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 75 |
| `Body` | `AdvancedAutomationRunner` | `Action Body = ()` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 32 |
| `Body` | `AdvancedBenchmarkRunner` | `Action Body = ()` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 91 |
| `BooleanUnion` | `MeshOperations` | `static Mesh BooleanUnion(Mesh a, Mesh b)` | `YamaEngine/Testing/EngineTestFramework.cs` | 660 |
| `ClassName` | `TestClassResult` | `string ClassName` | `YamaEngine/Testing/EngineTestFramework.cs` | 158 |
| `ClassName` | `TestResult` | `string ClassName` | `YamaEngine/Testing/EngineTestFramework.cs` | 147 |
| `ClassResults` | `TestReport` | `List<TestClassResult> ClassResults` | `YamaEngine/Testing/EngineTestFramework.cs` | 339 |
| `ClassType` | `TestMethodInfo` | `Type ClassType` | `YamaEngine/Testing/EngineTestFramework.cs` | 170 |
| `ComponentAddAndGet` | `ECSTest` | `void ComponentAddAndGet()` | `YamaEngine/Testing/EngineTestFramework.cs` | 686 |
| `ComponentQuery` | `ECSTest` | `void ComponentQuery()` | `YamaEngine/Testing/EngineTestFramework.cs` | 696 |
| `ComponentSerialization` | `SerializationTest` | `void ComponentSerialization()` | `YamaEngine/Testing/EngineTestFramework.cs` | 850 |
| `ComputeLOD` | `MeshOperations` | `static Mesh ComputeLOD(Mesh source, float quality)` | `YamaEngine/Testing/EngineTestFramework.cs` | 649 |
| `CreateTranslation` | `Matrix4x4` | `static Matrix4x4 CreateTranslation(Vector3 t)` | `YamaEngine/Testing/EngineTestFramework.cs` | 561 |
| `Cross` | `Vector3` | `Vector3 Cross(Vector3 other)` | `YamaEngine/Testing/EngineTestFramework.cs` | 534 |
| `Direction` | `Ray` | `Vector3 Direction` | `YamaEngine/Testing/EngineTestFramework.cs` | 613 |
| `DiscoverTests` | `TestDiscovery` | `List<TestMethodInfo> DiscoverTests(Assembly assembly)` | `YamaEngine/Testing/EngineTestFramework.cs` | 182 |
| `DiscoverTests` | `TestRunner` | `List<TestMethodInfo> DiscoverTests(Assembly assembly)` | `YamaEngine/Testing/EngineTestFramework.cs` | 229 |
| `DisplayName` | `TestMethodInfo` | `string DisplayName` | `YamaEngine/Testing/EngineTestFramework.cs` | 172 |
| `Dispose` | `EngineTestFixture` | `void Dispose()` | `YamaEngine/Testing/EngineTestFramework.cs` | 505 |
| `Distance` | `RaycastHit` | `float Distance` | `YamaEngine/Testing/EngineTestFramework.cs` | 619 |
| `Dot` | `Vector3` | `float Dot(Vector3 other)` | `YamaEngine/Testing/EngineTestFramework.cs` | 533 |
| `Duration` | `TestClassResult` | `TimeSpan Duration` | `YamaEngine/Testing/EngineTestFramework.cs` | 160 |
| `Duration` | `TestResult` | `TimeSpan Duration` | `YamaEngine/Testing/EngineTestFramework.cs` | 149 |
| `Entities` | `Scene` | `List<Entity> Entities` | `YamaEngine/Testing/EngineTestFramework.cs` | 607 |
| `Entity` | `Entity` | `Entity(int id)` | `YamaEngine/Testing/EngineTestFramework.cs` | 594 |
| `EntityCreation` | `ECSTest` | `void EntityCreation()` | `YamaEngine/Testing/EngineTestFramework.cs` | 678 |
| `Equals` | `Vector3` | `override bool Equals(object obj)` | `YamaEngine/Testing/EngineTestFramework.cs` | 537 |
| `Error` | `AutomationTestResult` | `string Error` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 18 |
| `ErrorMessage` | `TestResult` | `string ErrorMessage` | `YamaEngine/Testing/EngineTestFramework.cs` | 150 |
| `Fail` | `Assert` | `static void Fail(string message = "")` | `YamaEngine/Testing/EngineTestFramework.cs` | 131 |
| `FailedCount` | `TestClassResult` | `int FailedCount` | `YamaEngine/Testing/EngineTestFramework.cs` | 162 |
| `FailedTests` | `TestReport` | `int FailedTests` | `YamaEngine/Testing/EngineTestFramework.cs` | 344 |
| `FromAxisAngle` | `Quaternion` | `static Quaternion FromAxisAngle(Vector3 axis, float angle)` | `YamaEngine/Testing/EngineTestFramework.cs` | 546 |
| `GenerateConsoleReport` | `TestReport` | `void GenerateConsoleReport(bool colored = true)` | `YamaEngine/Testing/EngineTestFramework.cs` | 348 |
| `GenerateHtmlReport` | `TestReport` | `string GenerateHtmlReport()` | `YamaEngine/Testing/EngineTestFramework.cs` | 394 |
| `GenerateJsonReport` | `TestReport` | `string GenerateJsonReport()` | `YamaEngine/Testing/EngineTestFramework.cs` | 447 |
| `GetAllComponents` | `Entity` | `IEnumerable<object> GetAllComponents()` | `YamaEngine/Testing/EngineTestFramework.cs` | 598 |
| `GetHashCode` | `Vector3` | `override int GetHashCode()` | `YamaEngine/Testing/EngineTestFramework.cs` | 538 |
| `Id` | `Entity` | `int Id` | `YamaEngine/Testing/EngineTestFramework.cs` | 592 |
| `Identity` | `Matrix4x4` | `static Matrix4x4 Identity` | `YamaEngine/Testing/EngineTestFramework.cs` | 557 |
| `Identity` | `Quaternion` | `static Quaternion Identity` | `YamaEngine/Testing/EngineTestFramework.cs` | 545 |
| `IgnoreAttribute` | `IgnoreAttribute` | `IgnoreAttribute(string reason = "")` | `YamaEngine/Testing/EngineTestFramework.cs` | 44 |
| `IgnoreReason` | `TestMethodInfo` | `string IgnoreReason` | `YamaEngine/Testing/EngineTestFramework.cs` | 175 |
| `IgnoreReason` | `TestResult` | `string IgnoreReason` | `YamaEngine/Testing/EngineTestFramework.cs` | 153 |
| `IgnoredCount` | `TestClassResult` | `int IgnoredCount` | `YamaEngine/Testing/EngineTestFramework.cs` | 163 |
| `IgnoredTests` | `TestReport` | `int IgnoredTests` | `YamaEngine/Testing/EngineTestFramework.cs` | 345 |
| `IncludeTags` | `AutomationRunFilter` | `string[] IncludeTags` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 10 |
| `Indices` | `Mesh` | `int[] Indices` | `YamaEngine/Testing/EngineTestFramework.cs` | 643 |
| `IsFalse` | `Assert` | `static void IsFalse(bool condition, string message = "")` | `YamaEngine/Testing/EngineTestFramework.cs` | 69 |
| `IsIgnored` | `TestMethodInfo` | `bool IsIgnored` | `YamaEngine/Testing/EngineTestFramework.cs` | 174 |
| `IsIgnored` | `TestResult` | `bool IsIgnored` | `YamaEngine/Testing/EngineTestFramework.cs` | 152 |
| `IsNotNull` | `Assert` | `static void IsNotNull(object obj, string message = "")` | `YamaEngine/Testing/EngineTestFramework.cs` | 81 |
| `IsNull` | `Assert` | `static void IsNull(object obj, string message = "")` | `YamaEngine/Testing/EngineTestFramework.cs` | 75 |
| `IsTrue` | `Assert` | `static void IsTrue(bool condition, string message = "")` | `YamaEngine/Testing/EngineTestFramework.cs` | 63 |
| `IsValid` | `RaycastHit` | `bool IsValid` | `YamaEngine/Testing/EngineTestFramework.cs` | 620 |
| `Iterations` | `BenchmarkResult` | `int Iterations` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 74 |
| `LODGeneration` | `MeshTest` | `void LODGeneration()` | `YamaEngine/Testing/EngineTestFramework.cs` | 875 |
| `LODLevel` | `Mesh` | `int LODLevel` | `YamaEngine/Testing/EngineTestFramework.cs` | 644 |
| `Length` | `Vector3` | `float Length()` | `YamaEngine/Testing/EngineTestFramework.cs` | 532 |
| `M44` | `Matrix4x4` | `float M11, M12, M13, M14, M21, M22, M23, M24, M31, M32, M33, M34, M41, M42, M43, M44` | `YamaEngine/Testing/EngineTestFramework.cs` | 556 |
| `MatrixMultiply` | `MathTest` | `void MatrixMultiply()` | `YamaEngine/Testing/EngineTestFramework.cs` | 772 |
| `Measured` | `AdvancedBenchmarkRunner` | `int Measured` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 90 |
| `MeshBooleanUnion` | `MeshTest` | `void MeshBooleanUnion()` | `YamaEngine/Testing/EngineTestFramework.cs` | 890 |
| `MeshCreation` | `MeshTest` | `void MeshCreation()` | `YamaEngine/Testing/EngineTestFramework.cs` | 862 |
| `MeshLODLevels` | `MeshTest` | `void MeshLODLevels()` | `YamaEngine/Testing/EngineTestFramework.cs` | 910 |
| `Method` | `TestMethodInfo` | `MethodInfo Method` | `YamaEngine/Testing/EngineTestFramework.cs` | 171 |
| `Milliseconds` | `TimeoutAttribute` | `int Milliseconds` | `YamaEngine/Testing/EngineTestFramework.cs` | 36 |
| `Name` | `AdvancedAutomationRunner` | `string Name = ""` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 30 |
| `Name` | `AdvancedBenchmarkRunner` | `string Name = ""` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 88 |
| `Name` | `AutomationTestResult` | `string Name` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 15 |
| `Name` | `BenchmarkResult` | `string Name` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 73 |
| `Name` | `Mesh` | `string Name` | `YamaEngine/Testing/EngineTestFramework.cs` | 641 |
| `Name` | `Scene` | `string Name` | `YamaEngine/Testing/EngineTestFramework.cs` | 606 |
| `OnSetup` | `EngineTestFixture` | `virtual void OnSetup()` | `YamaEngine/Testing/EngineTestFramework.cs` | 502 |
| `OnTeardown` | `EngineTestFixture` | `virtual void OnTeardown()` | `YamaEngine/Testing/EngineTestFramework.cs` | 503 |
| `One` | `Vector3` | `static Vector3 One` | `YamaEngine/Testing/EngineTestFramework.cs` | 528 |
| `Origin` | `Ray` | `Vector3 Origin` | `YamaEngine/Testing/EngineTestFramework.cs` | 612 |
| `PassRate` | `TestReport` | `double PassRate` | `YamaEngine/Testing/EngineTestFramework.cs` | 346 |
| `Passed` | `AutomationTestResult` | `bool Passed` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 16 |
| `Passed` | `TestResult` | `bool Passed` | `YamaEngine/Testing/EngineTestFramework.cs` | 148 |
| `PassedCount` | `TestClassResult` | `int PassedCount` | `YamaEngine/Testing/EngineTestFramework.cs` | 161 |
| `PassedTests` | `TestReport` | `int PassedTests` | `YamaEngine/Testing/EngineTestFramework.cs` | 343 |
| `Point` | `RaycastHit` | `Vector3 Point` | `YamaEngine/Testing/EngineTestFramework.cs` | 618 |
| `Quaternion` | `Quaternion` | `Quaternion(float x, float y, float z, float w)` | `YamaEngine/Testing/EngineTestFramework.cs` | 544 |
| `QuaternionIdentity` | `MathTest` | `void QuaternionIdentity()` | `YamaEngine/Testing/EngineTestFramework.cs` | 762 |
| `RatioToBaseline` | `BenchmarkResult` | `double RatioToBaseline` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 76 |
| `Raycast` | `PhysicsWorld` | `bool Raycast(Ray ray, out RaycastHit hit, float maxDistance = 1000f)` | `YamaEngine/Testing/EngineTestFramework.cs` | 625 |
| `RaycastHit` | `PhysicsTest` | `void RaycastHit()` | `YamaEngine/Testing/EngineTestFramework.cs` | 794 |
| `RaycastMiss` | `PhysicsTest` | `void RaycastMiss()` | `YamaEngine/Testing/EngineTestFramework.cs` | 816 |
| `Reason` | `IgnoreAttribute` | `string Reason` | `YamaEngine/Testing/EngineTestFramework.cs` | 43 |
| `ReportTime` | `TestReport` | `DateTime ReportTime` | `YamaEngine/Testing/EngineTestFramework.cs` | 340 |
| `Results` | `AutomationRunReport` | `List<AutomationTestResult> Results` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 23 |
| `Results` | `BenchmarkReport` | `List<BenchmarkResult> Results` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 81 |
| `Results` | `TestRunner` | `IReadOnlyList<TestClassResult> Results` | `YamaEngine/Testing/EngineTestFramework.cs` | 227 |
| `Retries` | `AdvancedAutomationRunner` | `int Retries` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 33 |
| `Run` | `AdvancedAutomationRunner` | `AutomationRunReport Run(AutomationRunFilter filter)` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 43 |
| `Run` | `AdvancedBenchmarkRunner` | `BenchmarkReport Run(IReadOnlyDictionary<string, double> baselines)` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 101 |
| `RunAll` | `TestRunner` | `void RunAll(Assembly assembly, int maxParallelism = 4)` | `YamaEngine/Testing/EngineTestFramework.cs` | 231 |
| `RunTest` | `TestRunner` | `TestResult RunTest(TestMethodInfo test)` | `YamaEngine/Testing/EngineTestFramework.cs` | 243 |
| `RunTestClass` | `TestRunner` | `void RunTestClass(Assembly assembly, string className, int maxParallelism = 4)` | `YamaEngine/Testing/EngineTestFramework.cs` | 237 |
| `RunTests` | `EngineTestEntry` | `static int RunTests(string[] args)` | `YamaEngine/Testing/EngineTestFramework.cs` | 930 |
| `SceneEntitiesCount` | `SerializationTest` | `void SceneEntitiesCount()` | `YamaEngine/Testing/EngineTestFramework.cs` | 841 |
| `SceneJsonRoundtrip` | `SerializationTest` | `void SceneJsonRoundtrip()` | `YamaEngine/Testing/EngineTestFramework.cs` | 829 |
| `Setup` | `EngineTestFixture` | `virtual void Setup()` | `YamaEngine/Testing/EngineTestFramework.cs` | 488 |
| `SetupMethod` | `TestMethodInfo` | `MethodInfo? SetupMethod` | `YamaEngine/Testing/EngineTestFramework.cs` | 176 |
| `SphereCast` | `PhysicsTest` | `void SphereCast()` | `YamaEngine/Testing/EngineTestFramework.cs` | 805 |
| `SphereCast` | `PhysicsWorld` | `bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hit, float maxDistance = 1000f)` | `YamaEngine/Testing/EngineTestFramework.cs` | 631 |
| `StackTrace` | `TestResult` | `string StackTrace` | `YamaEngine/Testing/EngineTestFramework.cs` | 151 |
| `SystemUpdate` | `ECSTest` | `void SystemUpdate()` | `YamaEngine/Testing/EngineTestFramework.cs` | 710 |
| `T` | `Entity` | `T GetComponent<T>()` | `YamaEngine/Testing/EngineTestFramework.cs` | 596 |
| `T` | `Entity` | `bool HasComponent<T>()` | `YamaEngine/Testing/EngineTestFramework.cs` | 597 |
| `Teardown` | `EngineTestFixture` | `virtual void Teardown()` | `YamaEngine/Testing/EngineTestFramework.cs` | 496 |
| `TeardownMethod` | `TestMethodInfo` | `MethodInfo? TeardownMethod` | `YamaEngine/Testing/EngineTestFramework.cs` | 177 |
| `TempDirectory` | `EngineTestFixture` | `string? TempDirectory` | `YamaEngine/Testing/EngineTestFramework.cs` | 485 |
| `TestName` | `TestResult` | `string TestName` | `YamaEngine/Testing/EngineTestFramework.cs` | 146 |
| `Tests` | `TestClassResult` | `List<TestResult> Tests` | `YamaEngine/Testing/EngineTestFramework.cs` | 159 |
| `TimeoutAttribute` | `TimeoutAttribute` | `TimeoutAttribute(int milliseconds)` | `YamaEngine/Testing/EngineTestFramework.cs` | 37 |
| `TimeoutMs` | `TestMethodInfo` | `int? TimeoutMs` | `YamaEngine/Testing/EngineTestFramework.cs` | 173 |
| `TotalDuration` | `TestReport` | `TimeSpan TotalDuration` | `YamaEngine/Testing/EngineTestFramework.cs` | 341 |
| `TotalTests` | `TestReport` | `int TotalTests` | `YamaEngine/Testing/EngineTestFramework.cs` | 342 |
| `Vector3` | `Vector3` | `Vector3(float x, float y, float z)` | `YamaEngine/Testing/EngineTestFramework.cs` | 526 |
| `Vector3Addition` | `MathTest` | `void Vector3Addition()` | `YamaEngine/Testing/EngineTestFramework.cs` | 732 |
| `Vector3Cross` | `MathTest` | `void Vector3Cross()` | `YamaEngine/Testing/EngineTestFramework.cs` | 751 |
| `Vector3Dot` | `MathTest` | `void Vector3Dot()` | `YamaEngine/Testing/EngineTestFramework.cs` | 743 |
| `Vector3Length` | `MathTest` | `void Vector3Length()` | `YamaEngine/Testing/EngineTestFramework.cs` | 783 |
| `Vertices` | `Mesh` | `Vector3[] Vertices` | `YamaEngine/Testing/EngineTestFramework.cs` | 642 |
| `W` | `Quaternion` | `float X, Y, Z, W` | `YamaEngine/Testing/EngineTestFramework.cs` | 543 |
| `Warmup` | `AdvancedBenchmarkRunner` | `int Warmup` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 89 |
| `Z` | `Vector3` | `float X, Y, Z` | `YamaEngine/Testing/EngineTestFramework.cs` | 525 |
| `Zero` | `Vector3` | `static Vector3 Zero` | `YamaEngine/Testing/EngineTestFramework.cs` | 527 |
| `b` | `Matrix4x4` | `static Matrix4x4 operator *(Matrix4x4 a, Matrix4x4 b)` | `YamaEngine/Testing/EngineTestFramework.cs` | 566 |
| `b` | `Vector3` | `static Vector3 operator +(Vector3 a, Vector3 b)` | `YamaEngine/Testing/EngineTestFramework.cs` | 529 |
| `b` | `Vector3` | `static Vector3 operator -(Vector3 a, Vector3 b)` | `YamaEngine/Testing/EngineTestFramework.cs` | 530 |
| `component` | `Entity` | `void AddComponent<T>(T component)` | `YamaEngine/Testing/EngineTestFramework.cs` | 595 |
| `message` | `Assert` | `static void AreEqual<T>(T expected, T actual, string message = "")` | `YamaEngine/Testing/EngineTestFramework.cs` | 51 |
| `message` | `Assert` | `static void AreNotEqual<T>(T notExpected, T actual, string message = "")` | `YamaEngine/Testing/EngineTestFramework.cs` | 57 |
| `message` | `Assert` | `static void Throws<TException>(Action action, string message = "") where TException : Exception` | `YamaEngine/Testing/EngineTestFramework.cs` | 99 |
| `message` | `Assert` | `static void CollectionEqual<T>(IEnumerable<T> expected, IEnumerable<T> actual, string message = "")` | `YamaEngine/Testing/EngineTestFramework.cs` | 112 |
| `message` | `Assert` | `static void CollectionContains<T>(IEnumerable<T> collection, T item, string message = "")` | `YamaEngine/Testing/EngineTestFramework.cs` | 125 |
| `new` | `AdvancedAutomationRunner` | `HashSet<string> Tags = new(StringComparer.OrdinalIgnoreCase)` | `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs` | 31 |
| `operator` | `Vector3` | `static bool operator ==(Vector3 a, Vector3 b)` | `YamaEngine/Testing/EngineTestFramework.cs` | 535 |
| `operator` | `Vector3` | `static bool operator !=(Vector3 a, Vector3 b)` | `YamaEngine/Testing/EngineTestFramework.cs` | 536 |
| `s` | `Vector3` | `static Vector3 operator *(Vector3 a, float s)` | `YamaEngine/Testing/EngineTestFramework.cs` | 531 |
