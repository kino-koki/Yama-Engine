# 签名倒排索引 · `YamaCel2DSandbox`

> 4 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 4 |
| 不同成员名 | 4 |
| 涉及类型 | 3 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `Encode` | `PngWriter` | `static byte[] Encode(byte[] rgba, int width, int height)` | `YamaCel2DSandbox/PngWriter.cs` | 43 |
| `GenerateCharacter` | `CelSpriteGen` | `static byte[] GenerateCharacter()` | `YamaCel2DSandbox/CelSpriteGen.cs` | 32 |
| `RunHeadless` | `Cel2DSandboxApp` | `static int RunHeadless(string outputPath, int width = 800, int height = 600)` | `YamaCel2DSandbox/Cel2DSandboxApp.cs` | 24 |
| `Size` | `CelSpriteGen` | `const int Size = 256` | `YamaCel2DSandbox/CelSpriteGen.cs` | 17 |
