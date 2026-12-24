# API 参考 · tools

> 源码目录 `tools` 下 3 个 C# 文件、4 个类型声明、4 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 3 |
| 类型声明 | 4 |
| 公开/受保护成员 | 4 |
| 带 XML/行注释的类型 | 3 |
| 源码行数（含注释与空行） | 231 |
| 涉及命名空间 | 2 |

---

## 本组命名空间

- `PhysDiag` — 3 个类型
- `(global)` — 1 个类型

## 类型与成员

### 源文件 `tools/NanRepro/FrictionKineticDiag.cs`

该文件 53 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Numerics`, `YamaEngine.Physics.Real`

#### `PhysDiag.FrictionKineticDiag`

- 类别：`public static class`
- 声明位置：`tools/NanRepro/FrictionKineticDiag.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`PhysDiag`
- 源码注释摘要：动摩擦诊断：盒 μ=0.5，settle 90 步，冲量 5 m/s 滑行 30 步。 / 期望减速度 μg=4.905，实测 10.443≈2×。追踪每步法向/切向冲量与速度。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Run()` | 11 |  |

### 源文件 `tools/NanRepro/ManifoldDiag.cs`

该文件 82 行；下列 2 个类型声明。
文件级 using（3）：`System`, `System.Numerics`, `YamaEngine.Physics.Real`

#### `PhysDiag.ManifoldDiag`

- 类别：`public static class`
- 声明位置：`tools/NanRepro/ManifoldDiag.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`PhysDiag`
- 源码注释摘要：动摩擦 manifold 诊断：复现 TestKineticFrictionDeceleration 场景， / 在 Step 中段（Cleanup 清空前）通过反射读私有 _contacts，看 manifold 点数/深度/法线。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Run()` | 11 |  |

#### `PhysDiag.EngineExt`

- 类别：`public static class`
- 声明位置：`tools/NanRepro/ManifoldDiag.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`PhysDiag`
- 源码注释摘要：小 helper：从引擎拿 collider 列表（公开 API 若无则退化）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Collider ColliderFor(this RealPhysicsEngine e, Rigidbody b)` | 71 |  |

### 源文件 `tools/NanRepro/Program.cs`

该文件 96 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Numerics`, `YamaEngine.Physics.Real`

#### `NanRepro`

- 类别：`public static class`
- 声明位置：`tools/NanRepro/Program.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`(global)`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Main()` | 7 |  |

