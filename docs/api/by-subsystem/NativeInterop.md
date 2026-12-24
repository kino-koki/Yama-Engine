# API 参考 · NativeInterop

> 源码目录 `NativeInterop` 下 4 个 C# 文件、4 个类型声明、13 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 4 |
| 类型声明 | 4 |
| 公开/受保护成员 | 13 |
| 带 XML/行注释的类型 | 1 |
| 源码行数（含注释与空行） | 120 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaEngine.NativeInterop` — 4 个类型

## 类型与成员

### 源文件 `YamaEngine/NativeInterop/NativeAudio.cs`

该文件 20 行；下列 1 个类型声明。
文件级 using（1）：`System.Runtime.InteropServices`

#### `YamaEngine.NativeInterop.NativeAudio`

- 类别：`public static class`
- 声明位置：`YamaEngine/NativeInterop/NativeAudio.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.NativeInterop`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static extern void yama_audio_fft_forward(float[] real, float[] imag, int n)` | 10 |  |
| `static extern void yama_audio_fft_inverse(float[] real, float[] imag, int n)` | 13 |  |
| `static extern void yama_audio_resample_sinc(` | 16 |  |

### 源文件 `YamaEngine/NativeInterop/NativeMath.cs`

该文件 17 行；下列 1 个类型声明。
文件级 using（1）：`System.Runtime.InteropServices`

#### `YamaEngine.NativeInterop.NativeMath`

- 类别：`public static class`
- 声明位置：`YamaEngine/NativeInterop/NativeMath.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.NativeInterop`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static extern void yama_simd_matrix_multiply(` | 10 |  |
| `static extern void yama_simd_vector_transform(` | 14 |  |

### 源文件 `YamaEngine/NativeInterop/NativePhysics.cs`

该文件 19 行；下列 1 个类型声明。
文件级 using（1）：`System.Runtime.InteropServices`

#### `YamaEngine.NativeInterop.NativePhysics`

- 类别：`public static class`
- 声明位置：`YamaEngine/NativeInterop/NativePhysics.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.NativeInterop`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static extern int yama_physics_broadphase_sap(` | 10 |  |
| `static extern float yama_physics_gjk_distance(` | 14 |  |

### 源文件 `YamaEngine/NativeInterop/RustInterop.cs`

该文件 64 行；下列 1 个类型声明。
文件级 using（1）：`System.Runtime.InteropServices`

#### `YamaEngine.NativeInterop.RustInterop`

- 类别：`public static class`
- 声明位置：`YamaEngine/NativeInterop/RustInterop.cs:8`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.NativeInterop`
- 源码注释摘要：summary> / Rust 安全层 P/Invoke 封装。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static extern IntPtr yama_rust_create_package(` | 13 |  |
| `static extern void yama_rust_free(IntPtr ptr, ulong len)` | 22 |  |
| `static extern int yama_rust_serialize_varint(` | 25 |  |
| `static extern int yama_rust_deserialize_varint(` | 29 |  |
| `static extern ulong yama_rust_fnv1a_hash(byte[] data, ulong len)` | 33 |  |
| `static ulong HashFNV1a(byte[] data)` | 38 | summary> |

