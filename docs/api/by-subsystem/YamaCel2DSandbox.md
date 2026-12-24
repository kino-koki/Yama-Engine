# API 参考 · YamaCel2DSandbox

> 源码目录 `YamaCel2DSandbox` 下 4 个 C# 文件、4 个类型声明、4 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 4 |
| 类型声明 | 4 |
| 公开/受保护成员 | 4 |
| 带 XML/行注释的类型 | 0 |
| 源码行数（含注释与空行） | 537 |
| 涉及命名空间 | 1 |

---

## 本组命名空间

- `YamaCel2DSandbox` — 4 个类型

## 类型与成员

### 源文件 `YamaCel2DSandbox/Cel2DSandboxApp.cs`

该文件 212 行；下列 1 个类型声明。
文件级 using（3）：`System.Numerics`, `YamaEngine.Cel2D`, `YamaEngine.RHI`

#### `YamaCel2DSandbox.Cel2DSandboxApp`

- 类别：`internal static class`
- 声明位置：`YamaCel2DSandbox/Cel2DSandboxApp.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaCel2DSandbox`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int RunHeadless(string outputPath, int width = 800, int height = 600)` | 24 | summary>headless 离屏渲染单帧并保存 PNG。返回进程退出码。</summary> |

### 源文件 `YamaCel2DSandbox/CelSpriteGen.cs`

该文件 184 行；下列 1 个类型声明。

#### `YamaCel2DSandbox.CelSpriteGen`

- 类别：`internal static class`
- 声明位置：`YamaCel2DSandbox/CelSpriteGen.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaCel2DSandbox`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int Size = 256` | 17 |  |
| `static byte[] GenerateCharacter()` | 32 | summary>生成 256x256 RGBA 角色精灵（行序自顶向下）。</summary> |

### 源文件 `YamaCel2DSandbox/PngWriter.cs`

该文件 113 行；下列 1 个类型声明。
文件级 using（1）：`System.IO.Compression`

#### `YamaCel2DSandbox.PngWriter`

- 类别：`internal static class`
- 声明位置：`YamaCel2DSandbox/PngWriter.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaCel2DSandbox`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static byte[] Encode(byte[] rgba, int width, int height)` | 43 | summary> |

### 源文件 `YamaCel2DSandbox/Program.cs`

该文件 28 行；下列 1 个类型声明。

#### `YamaCel2DSandbox.Program`

- 类别：`internal static class`
- 声明位置：`YamaCel2DSandbox/Program.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaCel2DSandbox`

