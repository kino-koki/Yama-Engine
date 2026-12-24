# 签名倒排索引 · `PhysDiag`

> 3 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 3 |
| 不同成员名 | 2 |
| 涉及类型 | 3 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `ColliderFor` | `EngineExt` | `static Collider ColliderFor(this RealPhysicsEngine e, Rigidbody b)` | `tools/NanRepro/ManifoldDiag.cs` | 71 |
| `Run` | `FrictionKineticDiag` | `static void Run()` | `tools/NanRepro/FrictionKineticDiag.cs` | 11 |
| `Run` | `ManifoldDiag` | `static void Run()` | `tools/NanRepro/ManifoldDiag.cs` | 11 |
