# 签名倒排索引 · `YamaEngine.NativeInterop`

> 13 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 13 |
| 不同成员名 | 13 |
| 涉及类型 | 4 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `HashFNV1a` | `RustInterop` | `static ulong HashFNV1a(byte[] data)` | `YamaEngine/NativeInterop/RustInterop.cs` | 38 |
| `yama_audio_fft_forward` | `NativeAudio` | `static extern void yama_audio_fft_forward(float[] real, float[] imag, int n)` | `YamaEngine/NativeInterop/NativeAudio.cs` | 10 |
| `yama_audio_fft_inverse` | `NativeAudio` | `static extern void yama_audio_fft_inverse(float[] real, float[] imag, int n)` | `YamaEngine/NativeInterop/NativeAudio.cs` | 13 |
| `yama_audio_resample_sinc` | `NativeAudio` | `static extern void yama_audio_resample_sinc(` | `YamaEngine/NativeInterop/NativeAudio.cs` | 16 |
| `yama_physics_broadphase_sap` | `NativePhysics` | `static extern int yama_physics_broadphase_sap(` | `YamaEngine/NativeInterop/NativePhysics.cs` | 10 |
| `yama_physics_gjk_distance` | `NativePhysics` | `static extern float yama_physics_gjk_distance(` | `YamaEngine/NativeInterop/NativePhysics.cs` | 14 |
| `yama_rust_create_package` | `RustInterop` | `static extern IntPtr yama_rust_create_package(` | `YamaEngine/NativeInterop/RustInterop.cs` | 13 |
| `yama_rust_deserialize_varint` | `RustInterop` | `static extern int yama_rust_deserialize_varint(` | `YamaEngine/NativeInterop/RustInterop.cs` | 29 |
| `yama_rust_fnv1a_hash` | `RustInterop` | `static extern ulong yama_rust_fnv1a_hash(byte[] data, ulong len)` | `YamaEngine/NativeInterop/RustInterop.cs` | 33 |
| `yama_rust_free` | `RustInterop` | `static extern void yama_rust_free(IntPtr ptr, ulong len)` | `YamaEngine/NativeInterop/RustInterop.cs` | 22 |
| `yama_rust_serialize_varint` | `RustInterop` | `static extern int yama_rust_serialize_varint(` | `YamaEngine/NativeInterop/RustInterop.cs` | 25 |
| `yama_simd_matrix_multiply` | `NativeMath` | `static extern void yama_simd_matrix_multiply(` | `YamaEngine/NativeInterop/NativeMath.cs` | 10 |
| `yama_simd_vector_transform` | `NativeMath` | `static extern void yama_simd_vector_transform(` | `YamaEngine/NativeInterop/NativeMath.cs` | 14 |
