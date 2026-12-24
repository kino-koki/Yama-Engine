# API 参考 · Testing

> 源码目录 `Testing` 下 16 个 C# 文件、57 个类型声明、230 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 16 |
| 类型声明 | 57 |
| 公开/受保护成员 | 230 |
| 带 XML/行注释的类型 | 0 |
| 源码行数（含注释与空行） | 2618 |
| 涉及命名空间 | 2 |

---

## 本组命名空间

- `YamaEngine.Testing` — 41 个类型
- `YamaEngine.Tests` — 16 个类型

## 类型与成员

### 源文件 `YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs`

该文件 123 行；下列 7 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`

#### `YamaEngine.Testing.AutomationRunFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs:8`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string[] IncludeTags` | 10 |  |

#### `YamaEngine.Testing.AutomationTestResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 15 |  |
| `bool Passed` | 16 |  |
| `int Attempts` | 17 |  |
| `string Error` | 18 |  |

#### `YamaEngine.Testing.AutomationRunReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<AutomationTestResult> Results` | 23 |  |

#### `YamaEngine.Testing.AdvancedAutomationRunner`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 30 |  |
| `HashSet<string> Tags = new(StringComparer.OrdinalIgnoreCase)` | 31 |  |
| `Action Body = ()` | 32 |  |
| `int Retries` | 33 |  |
| `void Add(string name, IEnumerable<string> tags, Action body, int retries = 0)` | 38 |  |
| `AutomationRunReport Run(AutomationRunFilter filter)` | 43 |  |

#### `YamaEngine.Testing.BenchmarkResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 73 |  |
| `int Iterations` | 74 |  |
| `double AverageNanoseconds` | 75 |  |
| `double RatioToBaseline` | 76 |  |

#### `YamaEngine.Testing.BenchmarkReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<BenchmarkResult> Results` | 81 |  |

#### `YamaEngine.Testing.AdvancedBenchmarkRunner`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Testing/AdvancedAutomationAndBenchmarking.cs:84`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 88 |  |
| `int Warmup` | 89 |  |
| `int Measured` | 90 |  |
| `Action Body = ()` | 91 |  |
| `void Add(string name, int warmupIterations, int measuredIterations, Action body)` | 96 |  |
| `BenchmarkReport Run(IReadOnlyDictionary<string, double> baselines)` | 101 |  |

### 源文件 `YamaEngine/Testing/AnimationTests.cs`

该文件 124 行；下列 1 个类型声明。
文件级 using（1）：`YamaEngine.Testing`

#### `YamaEngine.Tests.AnimationTests`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/AnimationTests.cs:9`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void SkeletonCreateBipedHierarchy()` | 12 |  |
| `void SkeletonRoundtripWithMeta()` | 29 |  |
| `void SkinBindingAutoWeightsAreNormalized()` | 50 |  |
| `void CpuSkinningDeformsMeshWithPose()` | 67 |  |
| `void AnimationClipSamplesBoneKeyframes()` | 83 |  |
| `void AnimatorCrossFadesBetweenStates()` | 100 |  |

### 源文件 `YamaEngine/Testing/AssetTests.cs`

该文件 135 行；下列 1 个类型声明。
文件级 using（2）：`YamaEngine.Testing`, `YamaEngine.Testing.MockEngine = MockEngine`

#### `YamaEngine.Tests.AssetTests`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/AssetTests.cs:10`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void SceneJsonRoundtrip()` | 13 |  |
| `void SceneEntitiesCount()` | 25 |  |
| `void ComponentSerialization()` | 34 |  |
| `void AssetImportCreatesStableMeta()` | 42 |  |
| `void AssetDependencyGraphTracksSceneAndPrefabReferences()` | 71 |  |
| `void AssetDependencyGraphReportsMissingReferences()` | 114 |  |

### 源文件 `YamaEngine/Testing/BuildTests.cs`

该文件 110 行；下列 1 个类型声明。
文件级 using（2）：`System.Text.Json`, `YamaEngine.Testing`

#### `YamaEngine.Tests.BuildTests`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/BuildTests.cs:10`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void BuildPipelineExportsPlayableDemoLayout()` | 13 |  |
| `void BuildPipelineWritesBuildReport()` | 44 |  |
| `void BuildPipelineCookCopiesAssets()` | 83 |  |

### 源文件 `YamaEngine/Testing/DiagnosticsTests.cs`

该文件 78 行；下列 1 个类型声明。
文件级 using（1）：`YamaEngine.Testing`

#### `YamaEngine.Tests.DiagnosticsTests`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/DiagnosticsTests.cs:9`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void EngineDiagnosticsReportsHealthyProject()` | 12 |  |
| `void EngineDiagnosticsFindsMissingProjectFilesAndSceneReferences()` | 50 |  |

### 源文件 `YamaEngine/Testing/EcsTests.cs`

该文件 62 行；下列 1 个类型声明。
文件级 using（2）：`YamaEngine.Testing`, `YamaEngine.Testing.MockEngine = MockEngine`

#### `YamaEngine.Tests.EcsTests`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EcsTests.cs:10`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void EntityCreation()` | 13 |  |
| `void ComponentAddAndGet()` | 21 |  |
| `void ComponentQuery()` | 31 |  |
| `void SystemUpdate()` | 45 |  |

### 源文件 `YamaEngine/Testing/EditorTests.cs`

该文件 86 行；下列 1 个类型声明。
文件级 using（1）：`YamaEngine.Testing`

#### `YamaEngine.Tests.EditorTests`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EditorTests.cs:9`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void EditorCommandStackUndoRedoCreateAndDelete()` | 12 |  |
| `void EditorCommandStackUndoRedoMoveAndPropertyEdit()` | 51 |  |

### 源文件 `YamaEngine/Testing/EngineTestFramework.cs`

该文件 961 行；下列 34 个类型声明。
文件级 using（12）：`System`, `System.Collections`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Linq`, `System.Reflection`, `System.Text`, `System.Text.Json`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.MicroCluster`

#### `YamaEngine.Testing.TestClassAttribute`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:19`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Testing`

#### `YamaEngine.Testing.TestMethodAttribute`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:22`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Testing`

#### `YamaEngine.Testing.TestAttribute`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:25`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Testing`

#### `YamaEngine.Testing.SetupAttribute`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:28`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Testing`

#### `YamaEngine.Testing.TeardownAttribute`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:31`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Testing`

#### `YamaEngine.Testing.TimeoutAttribute`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:34`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Milliseconds` | 36 |  |
| `TimeoutAttribute(int milliseconds)` | 37 |  |

#### `YamaEngine.Testing.IgnoreAttribute`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:41`
- 继承/泛型尾缀：`: Attribute`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Reason` | 43 |  |
| `IgnoreAttribute(string reason = "")` | 44 |  |

#### `YamaEngine.Testing.Assert`

- 类别：`public static class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void AreEqual<T>(T expected, T actual, string message = "")` | 51 |  |
| `static void AreNotEqual<T>(T notExpected, T actual, string message = "")` | 57 |  |
| `static void IsTrue(bool condition, string message = "")` | 63 |  |
| `static void IsFalse(bool condition, string message = "")` | 69 |  |
| `static void IsNull(object obj, string message = "")` | 75 |  |
| `static void IsNotNull(object obj, string message = "")` | 81 |  |
| `static void AreApproximatelyEqual(float expected, float actual, float tolerance = 0.0001f, string message = "")` | 87 |  |
| `static void AreApproximatelyEqual(double expected, double actual, double tolerance = 0.0001, string message = "")` | 93 |  |
| `static void Throws<TException>(Action action, string message = "") where TException : Exception` | 99 |  |
| `static void CollectionEqual<T>(IEnumerable<T> expected, IEnumerable<T> actual, string message = "")` | 112 |  |
| `static void CollectionContains<T>(IEnumerable<T> collection, T item, string message = "")` | 125 |  |
| `static void Fail(string message = "")` | 131 |  |

#### `YamaEngine.Testing.AssertException`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:137`
- 继承/泛型尾缀：`: Exception`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AssertException(string message) : base(message)` | 139 |  |

#### `YamaEngine.Testing.TestResult`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:144`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string TestName` | 146 |  |
| `string ClassName` | 147 |  |
| `bool Passed` | 148 |  |
| `TimeSpan Duration` | 149 |  |
| `string ErrorMessage` | 150 |  |
| `string StackTrace` | 151 |  |
| `bool IsIgnored` | 152 |  |
| `string IgnoreReason` | 153 |  |

#### `YamaEngine.Testing.TestClassResult`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:156`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ClassName` | 158 |  |
| `List<TestResult> Tests` | 159 |  |
| `TimeSpan Duration` | 160 |  |
| `int PassedCount` | 161 |  |
| `int FailedCount` | 162 |  |
| `int IgnoredCount` | 163 |  |

#### `YamaEngine.Testing.TestMethodInfo`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:168`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Type ClassType` | 170 |  |
| `MethodInfo Method` | 171 |  |
| `string DisplayName` | 172 |  |
| `int? TimeoutMs` | 173 |  |
| `bool IsIgnored` | 174 |  |
| `string IgnoreReason` | 175 |  |
| `MethodInfo? SetupMethod` | 176 |  |
| `MethodInfo? TeardownMethod` | 177 |  |

#### `YamaEngine.Testing.TestDiscovery`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:180`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<TestMethodInfo> DiscoverTests(Assembly assembly)` | 182 |  |

#### `YamaEngine.Testing.TestRunner`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:223`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<TestClassResult> Results` | 227 |  |
| `List<TestMethodInfo> DiscoverTests(Assembly assembly)` | 229 |  |
| `void RunAll(Assembly assembly, int maxParallelism = 4)` | 231 |  |
| `void RunTestClass(Assembly assembly, string className, int maxParallelism = 4)` | 237 |  |
| `TestResult RunTest(TestMethodInfo test)` | 243 |  |

#### `YamaEngine.Testing.TestReport`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:337`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<TestClassResult> ClassResults` | 339 |  |
| `DateTime ReportTime` | 340 |  |
| `TimeSpan TotalDuration` | 341 |  |
| `int TotalTests` | 342 |  |
| `int PassedTests` | 343 |  |
| `int FailedTests` | 344 |  |
| `int IgnoredTests` | 345 |  |
| `double PassRate` | 346 |  |
| `void GenerateConsoleReport(bool colored = true)` | 348 |  |
| `string GenerateHtmlReport()` | 394 |  |
| `string GenerateJsonReport()` | 447 |  |

#### `YamaEngine.Testing.EngineTestFixture`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:483`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? TempDirectory` | 485 |  |
| `virtual void Setup()` | 488 |  |
| `virtual void Teardown()` | 496 |  |
| `virtual void OnSetup()` | 502 |  |
| `virtual void OnTeardown()` | 503 |  |
| `void Dispose()` | 505 |  |

#### `YamaEngine.Testing.Vector3`

- 类别：`public struct`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:523`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float X, Y, Z` | 525 |  |
| `Vector3(float x, float y, float z)` | 526 |  |
| `static Vector3 Zero` | 527 |  |
| `static Vector3 One` | 528 |  |
| `static Vector3 operator +(Vector3 a, Vector3 b)` | 529 |  |
| `static Vector3 operator -(Vector3 a, Vector3 b)` | 530 |  |
| `static Vector3 operator *(Vector3 a, float s)` | 531 |  |
| `float Length()` | 532 |  |
| `float Dot(Vector3 other)` | 533 |  |
| `Vector3 Cross(Vector3 other)` | 534 |  |
| `static bool operator ==(Vector3 a, Vector3 b)` | 535 |  |
| `static bool operator !=(Vector3 a, Vector3 b)` | 536 |  |
| `override bool Equals(object obj)` | 537 |  |
| `override int GetHashCode()` | 538 |  |

#### `YamaEngine.Testing.Quaternion`

- 类别：`public struct`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:541`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float X, Y, Z, W` | 543 |  |
| `Quaternion(float x, float y, float z, float w)` | 544 |  |
| `static Quaternion Identity` | 545 |  |
| `static Quaternion FromAxisAngle(Vector3 axis, float angle)` | 546 |  |

#### `YamaEngine.Testing.Matrix4x4`

- 类别：`public struct`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:554`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float M11, M12, M13, M14, M21, M22, M23, M24, M31, M32, M33, M34, M41, M42, M43, M44` | 556 |  |
| `static Matrix4x4 Identity` | 557 |  |
| `static Matrix4x4 CreateTranslation(Vector3 t)` | 561 |  |
| `static Matrix4x4 operator *(Matrix4x4 a, Matrix4x4 b)` | 566 |  |

#### `YamaEngine.Testing.Entity`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:590`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 592 |  |
| `Entity(int id)` | 594 |  |
| `void AddComponent<T>(T component)` | 595 |  |
| `T GetComponent<T>()` | 596 |  |
| `bool HasComponent<T>()` | 597 |  |
| `IEnumerable<object> GetAllComponents()` | 598 |  |

#### `YamaEngine.Testing.ComponentA`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:601`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Testing`

#### `YamaEngine.Testing.ComponentB`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:602`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Testing`

#### `YamaEngine.Testing.Scene`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:604`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 606 |  |
| `List<Entity> Entities` | 607 |  |

#### `YamaEngine.Testing.Ray`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:610`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Origin` | 612 |  |
| `Vector3 Direction` | 613 |  |

#### `YamaEngine.Testing.RaycastHit`

- 类别：`public struct`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:616`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Point` | 618 |  |
| `float Distance` | 619 |  |
| `bool IsValid` | 620 |  |

#### `YamaEngine.Testing.PhysicsWorld`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:623`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Raycast(Ray ray, out RaycastHit hit, float maxDistance = 1000f)` | 625 |  |
| `bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hit, float maxDistance = 1000f)` | 631 |  |

#### `YamaEngine.Testing.Mesh`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:639`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 641 |  |
| `Vector3[] Vertices` | 642 |  |
| `int[] Indices` | 643 |  |
| `int LODLevel` | 644 |  |

#### `YamaEngine.Testing.MeshOperations`

- 类别：`public static class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:647`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Mesh ComputeLOD(Mesh source, float quality)` | 649 |  |
| `static Mesh BooleanUnion(Mesh a, Mesh b)` | 660 |  |

#### `YamaEngine.Testing.ECSTest`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:675`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void EntityCreation()` | 678 |  |
| `void ComponentAddAndGet()` | 686 |  |
| `void ComponentQuery()` | 696 |  |
| `void SystemUpdate()` | 710 |  |

#### `YamaEngine.Testing.MathTest`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:729`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Vector3Addition()` | 732 |  |
| `void Vector3Dot()` | 743 |  |
| `void Vector3Cross()` | 751 |  |
| `void QuaternionIdentity()` | 762 |  |
| `void MatrixMultiply()` | 772 |  |
| `void Vector3Length()` | 783 |  |

#### `YamaEngine.Testing.PhysicsTest`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:791`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void RaycastHit()` | 794 |  |
| `void SphereCast()` | 805 |  |
| `void RaycastMiss()` | 816 |  |

#### `YamaEngine.Testing.SerializationTest`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:826`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void SceneJsonRoundtrip()` | 829 |  |
| `void SceneEntitiesCount()` | 841 |  |
| `void ComponentSerialization()` | 850 |  |

#### `YamaEngine.Testing.MeshTest`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:859`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void MeshCreation()` | 862 |  |
| `void LODGeneration()` | 875 |  |
| `void MeshBooleanUnion()` | 890 |  |
| `void MeshLODLevels()` | 910 |  |

#### `YamaEngine.Testing.EngineTestEntry`

- 类别：`public static class`
- 声明位置：`YamaEngine/Testing/EngineTestFramework.cs:928`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Testing`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int RunTests(string[] args)` | 930 |  |

### 源文件 `YamaEngine/Testing/GameplayTests.cs`

该文件 141 行；下列 3 个类型声明。
文件级 using（1）：`YamaEngine.Testing`

#### `YamaEngine.Tests.GameplayTests`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/GameplayTests.cs:9`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void GameplayActorLifecycleAndComponentTick()` | 12 |  |
| `void PlayerControllerPossessesPawnAndDrivesMovement()` | 44 |  |
| `void GameplayWorldSpawnsDefaultPlayerAndScoresMatch()` | 71 |  |
| `void GameplayWorldDestroysActorAndStopsTicking()` | 97 |  |

#### `YamaEngine.Tests.TrackingActor`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Testing/GameplayTests.cs:116`
- 继承/泛型尾缀：`: YamaEngine.Gameplay.Actor`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BeginPlayCount` | 118 |  |
| `int TickCount` | 119 |  |
| `int EndPlayCount` | 120 |  |
| `override void OnBeginPlay()` | 122 |  |
| `override void OnTick(float deltaTime)` | 123 |  |
| `override void OnEndPlay()` | 124 |  |

#### `YamaEngine.Tests.TrackingComponent`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Testing/GameplayTests.cs:127`
- 继承/泛型尾缀：`: YamaEngine.Gameplay.ActorComponent`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BeginPlayCount` | 129 |  |
| `int TickCount` | 130 |  |
| `int EndPlayCount` | 131 |  |
| `bool TickEnabled` | 132 |  |
| `override void OnBeginPlay()` | 134 |  |
| `override void OnTick(float deltaTime)` | 135 |  |
| `override void OnEndPlay()` | 139 |  |

### 源文件 `YamaEngine/Testing/MaterialTests.cs`

该文件 86 行；下列 1 个类型声明。
文件级 using（1）：`YamaEngine.Testing`

#### `YamaEngine.Tests.MaterialTests`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/MaterialTests.cs:9`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void PbrMaterialSaveLoadAndMeta()` | 12 |  |
| `void MaterialGraphEvaluatesPbrPreviewAndRoundtrips()` | 39 |  |
| `void MaterialGraphDetectsCyclesAndMissingMaster()` | 70 |  |

### 源文件 `YamaEngine/Testing/MathTests.cs`

该文件 70 行；下列 1 个类型声明。
文件级 using（2）：`YamaEngine.Testing`, `YamaEngine.Testing.MockEngine = MockEngine`

#### `YamaEngine.Tests.MathTests`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/MathTests.cs:10`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Vector3Addition()` | 13 |  |
| `void Vector3Dot()` | 24 |  |
| `void Vector3Cross()` | 32 |  |
| `void QuaternionIdentity()` | 43 |  |
| `void MatrixMultiply()` | 53 |  |
| `void Vector3Length()` | 64 |  |

### 源文件 `YamaEngine/Testing/ModelingTests.cs`

该文件 114 行；下列 1 个类型声明。
文件级 using（1）：`YamaEngine.Testing`

#### `YamaEngine.Tests.ModelingTests`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/ModelingTests.cs:9`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void EditableMeshCubeSaveLoadRoundtrip()` | 12 |  |
| `void MeshEditExtrudeFaceCreatesCapAndSideWalls()` | 37 |  |
| `void MeshEditInsetFaceShrinksRingTowardsCentroid()` | 52 |  |
| `void MeshEditBevelEdgeChamfersTriangle()` | 66 |  |
| `void UvUnwrapperPlanarBoxAndSphericalProjection()` | 82 |  |
| `void MeshEditLoopCutSplitsSharedEdge()` | 99 |  |

### 源文件 `YamaEngine/Testing/PhysicsTests.cs`

该文件 43 行；下列 1 个类型声明。
文件级 using（2）：`YamaEngine.Testing`, `YamaEngine.Testing.MockEngine = MockEngine`

#### `YamaEngine.Tests.PhysicsTests`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/PhysicsTests.cs:10`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void RaycastHit()` | 13 |  |
| `void SphereCast()` | 24 |  |
| `void RaycastMiss()` | 35 |  |

### 源文件 `YamaEngine/Testing/RenderTests.cs`

该文件 221 行；下列 1 个类型声明。
文件级 using（2）：`YamaEngine.Testing`, `YamaEngine.Testing.MockEngine = MockEngine`

#### `YamaEngine.Tests.RenderTests`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/RenderTests.cs:10`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void MeshCreation()` | 13 |  |
| `void LODGeneration()` | 26 |  |
| `void MeshBooleanUnion()` | 41 |  |
| `void MeshLODLevels()` | 61 |  |
| `void RenderSceneBuilderCreatesStableSnapshot()` | 77 |  |
| `void NullRenderDeviceReturnsFrameStats()` | 114 |  |
| `void RenderGraphCompilesPassDependencies()` | 136 |  |
| `void RenderGraphDetectsCyclicResourceDependencies()` | 162 |  |
| `void NullRenderDeviceExecutesCompiledRenderGraph()` | 180 |  |

### 源文件 `YamaEngine/Testing/RuntimeTests.cs`

该文件 148 行；下列 1 个类型声明。
文件级 using（1）：`YamaEngine.Testing`

#### `YamaEngine.Tests.RuntimeTests`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/RuntimeTests.cs:9`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void RuntimeSceneLoaderLoadsExportedDemoPackage()` | 12 |  |
| `void RuntimeSceneLoaderReportsMissingPackageFiles()` | 47 |  |
| `void RuntimeGameLoopTicksComponentsAndRendersFrame()` | 61 |  |
| `void RuntimeGameLoopRunsFixedStepsWithAccumulator()` | 94 |  |
| `string Name` | 134 |  |
| `int UpdateCount` | 135 |  |
| `float TotalDeltaSeconds` | 136 |  |
| `RuntimeCounterComponent(System.Numerics.Vector3 velocity)` | 138 |  |
| `void Update(float deltaTime, YamaEngine.Assets.SceneObject owner)` | 140 |  |

### 源文件 `YamaEngine/Testing/SceneTests.cs`

该文件 116 行；下列 1 个类型声明。
文件级 using（1）：`YamaEngine.Testing`

#### `YamaEngine.Tests.SceneTests`

- 类别：`public class`
- 声明位置：`YamaEngine/Testing/SceneTests.cs:9`
- 继承/泛型尾缀：`: EngineTestFixture`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Tests`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void SceneSerializerSaveLoadRoundtrip()` | 12 |  |
| `void PrefabSaveAndInstantiateRoundtrip()` | 41 |  |
| `void ProjectSystemCreatesBasic3DProject()` | 70 |  |
| `void SceneJsonFormatVersion()` | 86 |  |
| `void EmptySceneRoundtrip()` | 102 |  |

