# 签名倒排索引 · `MockEngine`

> 64 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 64 |
| 不同成员名 | 57 |
| 涉及类型 | 16 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `BooleanUnion` | `MeshOperations` | `static Mesh BooleanUnion(Mesh a, Mesh b)` | `YamaEngine/Testing/EngineTestFramework.cs` | 660 |
| `ComponentAddAndGet` | `ECSTest` | `void ComponentAddAndGet()` | `YamaEngine/Testing/EngineTestFramework.cs` | 686 |
| `ComponentQuery` | `ECSTest` | `void ComponentQuery()` | `YamaEngine/Testing/EngineTestFramework.cs` | 696 |
| `ComponentSerialization` | `SerializationTest` | `void ComponentSerialization()` | `YamaEngine/Testing/EngineTestFramework.cs` | 850 |
| `ComputeLOD` | `MeshOperations` | `static Mesh ComputeLOD(Mesh source, float quality)` | `YamaEngine/Testing/EngineTestFramework.cs` | 649 |
| `CreateTranslation` | `Matrix4x4` | `static Matrix4x4 CreateTranslation(Vector3 t)` | `YamaEngine/Testing/EngineTestFramework.cs` | 561 |
| `Cross` | `Vector3` | `Vector3 Cross(Vector3 other)` | `YamaEngine/Testing/EngineTestFramework.cs` | 534 |
| `Direction` | `Ray` | `Vector3 Direction` | `YamaEngine/Testing/EngineTestFramework.cs` | 613 |
| `Distance` | `RaycastHit` | `float Distance` | `YamaEngine/Testing/EngineTestFramework.cs` | 619 |
| `Dot` | `Vector3` | `float Dot(Vector3 other)` | `YamaEngine/Testing/EngineTestFramework.cs` | 533 |
| `Entities` | `Scene` | `List<Entity> Entities` | `YamaEngine/Testing/EngineTestFramework.cs` | 607 |
| `Entity` | `Entity` | `Entity(int id)` | `YamaEngine/Testing/EngineTestFramework.cs` | 594 |
| `EntityCreation` | `ECSTest` | `void EntityCreation()` | `YamaEngine/Testing/EngineTestFramework.cs` | 678 |
| `Equals` | `Vector3` | `override bool Equals(object obj)` | `YamaEngine/Testing/EngineTestFramework.cs` | 537 |
| `FromAxisAngle` | `Quaternion` | `static Quaternion FromAxisAngle(Vector3 axis, float angle)` | `YamaEngine/Testing/EngineTestFramework.cs` | 546 |
| `GetAllComponents` | `Entity` | `IEnumerable<object> GetAllComponents()` | `YamaEngine/Testing/EngineTestFramework.cs` | 598 |
| `GetHashCode` | `Vector3` | `override int GetHashCode()` | `YamaEngine/Testing/EngineTestFramework.cs` | 538 |
| `Id` | `Entity` | `int Id` | `YamaEngine/Testing/EngineTestFramework.cs` | 592 |
| `Identity` | `Matrix4x4` | `static Matrix4x4 Identity` | `YamaEngine/Testing/EngineTestFramework.cs` | 557 |
| `Identity` | `Quaternion` | `static Quaternion Identity` | `YamaEngine/Testing/EngineTestFramework.cs` | 545 |
| `Indices` | `Mesh` | `int[] Indices` | `YamaEngine/Testing/EngineTestFramework.cs` | 643 |
| `IsValid` | `RaycastHit` | `bool IsValid` | `YamaEngine/Testing/EngineTestFramework.cs` | 620 |
| `LODGeneration` | `MeshTest` | `void LODGeneration()` | `YamaEngine/Testing/EngineTestFramework.cs` | 875 |
| `LODLevel` | `Mesh` | `int LODLevel` | `YamaEngine/Testing/EngineTestFramework.cs` | 644 |
| `Length` | `Vector3` | `float Length()` | `YamaEngine/Testing/EngineTestFramework.cs` | 532 |
| `M44` | `Matrix4x4` | `float M11, M12, M13, M14, M21, M22, M23, M24, M31, M32, M33, M34, M41, M42, M43, M44` | `YamaEngine/Testing/EngineTestFramework.cs` | 556 |
| `MatrixMultiply` | `MathTest` | `void MatrixMultiply()` | `YamaEngine/Testing/EngineTestFramework.cs` | 772 |
| `MeshBooleanUnion` | `MeshTest` | `void MeshBooleanUnion()` | `YamaEngine/Testing/EngineTestFramework.cs` | 890 |
| `MeshCreation` | `MeshTest` | `void MeshCreation()` | `YamaEngine/Testing/EngineTestFramework.cs` | 862 |
| `MeshLODLevels` | `MeshTest` | `void MeshLODLevels()` | `YamaEngine/Testing/EngineTestFramework.cs` | 910 |
| `Name` | `Mesh` | `string Name` | `YamaEngine/Testing/EngineTestFramework.cs` | 641 |
| `Name` | `Scene` | `string Name` | `YamaEngine/Testing/EngineTestFramework.cs` | 606 |
| `One` | `Vector3` | `static Vector3 One` | `YamaEngine/Testing/EngineTestFramework.cs` | 528 |
| `Origin` | `Ray` | `Vector3 Origin` | `YamaEngine/Testing/EngineTestFramework.cs` | 612 |
| `Point` | `RaycastHit` | `Vector3 Point` | `YamaEngine/Testing/EngineTestFramework.cs` | 618 |
| `Quaternion` | `Quaternion` | `Quaternion(float x, float y, float z, float w)` | `YamaEngine/Testing/EngineTestFramework.cs` | 544 |
| `QuaternionIdentity` | `MathTest` | `void QuaternionIdentity()` | `YamaEngine/Testing/EngineTestFramework.cs` | 762 |
| `Raycast` | `PhysicsWorld` | `bool Raycast(Ray ray, out RaycastHit hit, float maxDistance = 1000f)` | `YamaEngine/Testing/EngineTestFramework.cs` | 625 |
| `RaycastHit` | `PhysicsTest` | `void RaycastHit()` | `YamaEngine/Testing/EngineTestFramework.cs` | 794 |
| `RaycastMiss` | `PhysicsTest` | `void RaycastMiss()` | `YamaEngine/Testing/EngineTestFramework.cs` | 816 |
| `RunTests` | `EngineTestEntry` | `static int RunTests(string[] args)` | `YamaEngine/Testing/EngineTestFramework.cs` | 930 |
| `SceneEntitiesCount` | `SerializationTest` | `void SceneEntitiesCount()` | `YamaEngine/Testing/EngineTestFramework.cs` | 841 |
| `SceneJsonRoundtrip` | `SerializationTest` | `void SceneJsonRoundtrip()` | `YamaEngine/Testing/EngineTestFramework.cs` | 829 |
| `SphereCast` | `PhysicsTest` | `void SphereCast()` | `YamaEngine/Testing/EngineTestFramework.cs` | 805 |
| `SphereCast` | `PhysicsWorld` | `bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hit, float maxDistance = 1000f)` | `YamaEngine/Testing/EngineTestFramework.cs` | 631 |
| `SystemUpdate` | `ECSTest` | `void SystemUpdate()` | `YamaEngine/Testing/EngineTestFramework.cs` | 710 |
| `T` | `Entity` | `T GetComponent<T>()` | `YamaEngine/Testing/EngineTestFramework.cs` | 596 |
| `T` | `Entity` | `bool HasComponent<T>()` | `YamaEngine/Testing/EngineTestFramework.cs` | 597 |
| `Vector3` | `Vector3` | `Vector3(float x, float y, float z)` | `YamaEngine/Testing/EngineTestFramework.cs` | 526 |
| `Vector3Addition` | `MathTest` | `void Vector3Addition()` | `YamaEngine/Testing/EngineTestFramework.cs` | 732 |
| `Vector3Cross` | `MathTest` | `void Vector3Cross()` | `YamaEngine/Testing/EngineTestFramework.cs` | 751 |
| `Vector3Dot` | `MathTest` | `void Vector3Dot()` | `YamaEngine/Testing/EngineTestFramework.cs` | 743 |
| `Vector3Length` | `MathTest` | `void Vector3Length()` | `YamaEngine/Testing/EngineTestFramework.cs` | 783 |
| `Vertices` | `Mesh` | `Vector3[] Vertices` | `YamaEngine/Testing/EngineTestFramework.cs` | 642 |
| `W` | `Quaternion` | `float X, Y, Z, W` | `YamaEngine/Testing/EngineTestFramework.cs` | 543 |
| `Z` | `Vector3` | `float X, Y, Z` | `YamaEngine/Testing/EngineTestFramework.cs` | 525 |
| `Zero` | `Vector3` | `static Vector3 Zero` | `YamaEngine/Testing/EngineTestFramework.cs` | 527 |
| `b` | `Matrix4x4` | `static Matrix4x4 operator *(Matrix4x4 a, Matrix4x4 b)` | `YamaEngine/Testing/EngineTestFramework.cs` | 566 |
| `b` | `Vector3` | `static Vector3 operator +(Vector3 a, Vector3 b)` | `YamaEngine/Testing/EngineTestFramework.cs` | 529 |
| `b` | `Vector3` | `static Vector3 operator -(Vector3 a, Vector3 b)` | `YamaEngine/Testing/EngineTestFramework.cs` | 530 |
| `component` | `Entity` | `void AddComponent<T>(T component)` | `YamaEngine/Testing/EngineTestFramework.cs` | 595 |
| `operator` | `Vector3` | `static bool operator ==(Vector3 a, Vector3 b)` | `YamaEngine/Testing/EngineTestFramework.cs` | 535 |
| `operator` | `Vector3` | `static bool operator !=(Vector3 a, Vector3 b)` | `YamaEngine/Testing/EngineTestFramework.cs` | 536 |
| `s` | `Vector3` | `static Vector3 operator *(Vector3 a, float s)` | `YamaEngine/Testing/EngineTestFramework.cs` | 531 |
