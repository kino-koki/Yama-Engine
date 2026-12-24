# API 参考 · Assets

> 源码目录 `Assets` 下 34 个 C# 文件、300 个类型声明、1714 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 34 |
| 类型声明 | 300 |
| 公开/受保护成员 | 1714 |
| 带 XML/行注释的类型 | 224 |
| 源码行数（含注释与空行） | 30588 |
| 涉及命名空间 | 2 |

---

## 本组命名空间

- `YamaEngine.Assets` — 174 个类型
- `YamaEngine.Assets.Importers` — 126 个类型

## 类型与成员

### 源文件 `YamaEngine/Assets/AssetCooker.cs`

该文件 1891 行；下列 26 个类型声明。
文件级 using（13）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Security.Cryptography`, `System.Text`, `System.Text.Json`, `YamaEngine.Audio`, `YamaEngine.Materials`, `YamaEngine.RHI`, `YamaEngine.RHI.RHIFormat = RHIFormat`, `YamaEngine.Rendering`

#### `YamaEngine.Assets.CookTargetPlatform`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 目标平台枚举。与构建管线的 <c>TargetPlatform</c> 保持一致, / 用于为不同平台选择最优的压缩格式与处理策略。

#### `YamaEngine.Assets.TextureCompressionFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 纹理压缩格式。不同平台硬件支持的块压缩格式不同, / Cook 阶段需根据 <see cref="CookTargetPlatform"/> 选择最优格式。

#### `YamaEngine.Assets.VertexCompressionLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:88`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 顶点格式压缩级别。决定顶点属性占用的位宽, / 在视觉质量与带宽/显存占用之间权衡。

#### `YamaEngine.Assets.AudioCodecFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:101`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>音频编码格式。</summary>

#### `YamaEngine.Assets.TextureCookSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:120`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 纹理 Cook 配置。描述单张纹理在 Cook 阶段的处理参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool GenerateMipmaps` | 123 | summary>是否生成 Mipmap 链。UI 贴图通常关闭, 3D 贴图开启。</summary> |
| `int MaxMipLevels` | 125 | summary>最大 Mipmap 层级数 (0 = 自动)。</summary> |
| `bool Srgb` | 127 | summary>是否为 sRGB 颜色空间贴图 (漫反射/自发光)。</summary> |
| `bool SplitAlpha` | 129 | summary>是否分离 Alpha 通道为独立纹理 (避免 BC1 无 Alpha 问题)。</summary> |
| `bool AtlasCandidate` | 131 | summary>是否参与纹理图集打包。</summary> |
| `TextureCompressionFormat CompressionFormat` | 133 | summary>指定的压缩格式 (None = 按平台自动选择)。</summary> |
| `bool AnisotropicFiltering` | 135 | summary>是否启用各向异性过滤 (影响采样器生成)。</summary> |
| `string MipmapFilter` | 137 | summary>Mipmap 生成时使用的过滤器 (Box / Kaiser)。</summary> |
| `int MaxResolution` | 139 | summary>纹理缩放边界 (最大分辨率, 超出则缩放)。</summary> |

#### `YamaEngine.Assets.MeshCookSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:145`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 网格 Cook 配置。描述网格在 Cook 阶段的优化参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool OptimizeVertexCache` | 148 | summary>是否对顶点缓冲进行缓存友好的重排序 (Forsyth / Tom Forsyth 算法)。</summary> |
| `bool OptimizeIndexBuffer` | 150 | summary>是否对索引缓冲进行后变换缓存优化 (FIFO 模拟)。</summary> |
| `bool GenerateLod` | 152 | summary>是否自动生成 LOD 链。</summary> |
| `int LodCount` | 154 | summary>LOD 生成数量 (包含 LOD0)。</summary> |
| `float[] LodScreenRatios` | 156 | summary>LOD 屏幕占比阈值 (三角形缩减比例序列)。</summary> |
| `VertexCompressionLevel Compression` | 158 | summary>顶点压缩级别。</summary> |
| `bool EnableMicroClusterPreprocess` | 160 | summary>是否启用 MicroCluster 虚拟几何体预处理 (簇化 + LOD DAG)。</summary> |
| `bool RemoveDegenerateTriangles` | 162 | summary>是否剔除退化三角形 (零面积)。</summary> |
| `float WeldThreshold` | 164 | summary>是否合并相同顶点 (welding 容差)。</summary> |

#### `YamaEngine.Assets.AudioCookSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:170`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 音频 Cook 配置。描述音频资产在 Cook 阶段的转码参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TargetSampleRate` | 173 | summary>目标采样率 (Hz)。移动端常用 44100 或 48000。</summary> |
| `int TargetChannels` | 175 | summary>目标声道数 (1 = 单声道, 2 = 立体声)。</summary> |
| `AudioCodecFormat Codec` | 177 | summary>编码格式。</summary> |
| `int Quality` | 179 | summary>编码质量 (0-100, 越高越好)。</summary> |
| `bool Streaming` | 181 | summary>是否标记为流式加载 (长音频)。</summary> |
| `int StreamChunkSize` | 183 | summary>流式加载的块大小 (字节, 0 = 自动)。</summary> |
| `bool SeamlessLoop` | 185 | summary>是否启用循环无缝处理。</summary> |

#### `YamaEngine.Assets.AnimationCookSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 动画 Cook 配置。描述动画剪辑在 Cook 阶段的压缩参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EnableCompression` | 194 | summary>是否启用动画压缩。</summary> |
| `float KeyframeReductionThreshold` | 196 | summary>关键帧减少阈值 (误差容差, 单位 cm)。</summary> |
| `bool UniformSampling` | 198 | summary>是否使用均匀采样 (固定帧率)。</summary> |
| `int UniformSampleRate` | 200 | summary>均匀采样帧率 (fps)。</summary> |
| `bool LinearSimplification` | 202 | summary>是否启用线性插值简化 (将 Bezier 转为线性)。</summary> |
| `bool PreserveRootMotion` | 204 | summary>是否保留根运动轨迹。</summary> |

#### `YamaEngine.Assets.MaterialCookSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:210`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 材质 Cook 配置。描述材质在 Cook 阶段的变体预编译参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool PrecompileVariants` | 213 | summary>是否预编译所有可能的着色器变体 (Permutation)。</summary> |
| `bool BakeStaticParameters` | 215 | summary>是否烘焙静态材质参数 (减少运行时 uniform 设置)。</summary> |
| `bool PackToConstantBuffer` | 217 | summary>是否将材质参数打包到常量缓冲。</summary> |
| `bool MergeInstances` | 219 | summary>是否启用材质实例合并 (相同着色器的材质共享 PSO)。</summary> |
| `string TargetShaderModel` | 221 | summary>目标着色器模型 (决定 Permutation 编译的 SM 版本)。</summary> |

#### `YamaEngine.Assets.CookPlatformConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:228`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 平台 Cook 配置。针对单个目标平台的整体 Cook 策略, / 包含纹理/网格/音频等的默认格式选择。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CookTargetPlatform Platform` | 231 | summary>目标平台。</summary> |
| `TextureCompressionFormat DefaultTextureFormat` | 233 | summary>该平台推荐的默认纹理压缩格式。</summary> |
| `TextureCompressionFormat NormalMapFormat` | 235 | summary>该平台推荐的法线图压缩格式。</summary> |
| `TextureCompressionFormat HdrFormat` | 237 | summary>该平台推荐的 HDR 贴图压缩格式。</summary> |
| `AudioCodecFormat DefaultAudioCodec` | 239 | summary>该平台推荐的音频编码格式。</summary> |
| `int DefaultSampleRate` | 241 | summary>该平台默认采样率。</summary> |
| `bool SupportsMicroCluster` | 243 | summary>该平台是否支持 MicroCluster 虚拟几何体。</summary> |
| `int MaxTextureResolution` | 245 | summary>该平台最大纹理分辨率。</summary> |
| `bool SupportsMeshShaders` | 247 | summary>该平台是否支持网格着色器 (影响 MicroCluster 路径选择)。</summary> |
| `static CookPlatformConfig ForPlatform(CookTargetPlatform platform)` | 252 | summary> |

#### `YamaEngine.Assets.AssetCookResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:351`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 单个资产的 Cook 结果。记录处理后的输出路径、压缩前后大小与处理耗时。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssetGuid` | 354 | summary>源资产 GUID (字符串形式)。</summary> |
| `string SourcePath` | 356 | summary>源资产路径。</summary> |
| `string OutputPath` | 358 | summary>Cook 后的输出路径 (相对于 Cook 根目录)。</summary> |
| `AssetType AssetType` | 360 | summary>资产类型。</summary> |
| `long OriginalSize` | 362 | summary>Cook 前大小 (字节)。</summary> |
| `long CookedSize` | 364 | summary>Cook 后大小 (字节)。</summary> |
| `double CookTimeMs` | 366 | summary>Cook 耗时 (毫秒)。</summary> |
| `string AppliedCompression` | 368 | summary>应用的压缩格式 (纹理 / 网格)。</summary> |
| `List<string> Warnings` | 370 | summary>处理过程中的警告信息。</summary> |
| `bool Success` | 372 | summary>是否成功。</summary> |
| `float CompressionRatio` | 375 | summary>压缩率 (0-1, 越小压缩越多)。</summary> |

#### `YamaEngine.Assets.CookReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:381`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 整体 Cook 报告。汇总所有资产的 Cook 结果, 供构建报告使用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CookTargetPlatform Platform` | 384 | summary>目标平台。</summary> |
| `DateTime StartedAtUtc` | 386 | summary>Cook 开始时间 (UTC)。</summary> |
| `DateTime FinishedAtUtc` | 388 | summary>Cook 结束时间 (UTC)。</summary> |
| `double TotalSeconds` | 390 | summary>总耗时 (秒)。</summary> |
| `List<AssetCookResult> Results` | 392 | summary>各资产的 Cook 结果列表。</summary> |
| `Dictionary<string, long> SizeByType` | 394 | summary>按类型分组的大小统计。</summary> |
| `int SuccessCount` | 396 | summary>成功资产数。</summary> |
| `int FailureCount` | 398 | summary>失败资产数。</summary> |
| `long TotalOriginalSize` | 400 | summary>Cook 前总大小 (字节)。</summary> |
| `long TotalCookedSize` | 402 | summary>Cook 后总大小 (字节)。</summary> |
| `float GlobalCompressionRatio` | 404 | summary>全局压缩率。</summary> |
| `List<string> Warnings` | 407 | summary>警告汇总。</summary> |
| `void Write(string path)` | 416 | summary>将报告序列化为 JSON 文件。</summary> |

#### `YamaEngine.Assets.TextureCooker`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:432`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 纹理 Cook 模块。 / 负责: Mipmap 生成、压缩格式选择、sRGB 处理、Alpha 通道分离、纹理图集。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHIFormat ToRHIFormat(TextureCompressionFormat fmt, bool srgb)` | 438 | summary> |
| `static float BitsPerPixel(TextureCompressionFormat fmt)` | 464 | summary> |
| `static long EstimateCookedSize(int width, int height, TextureCompressionFormat fmt, bool mipmaps)` | 488 | summary> |
| `static TextureCompressionFormat SelectFormat(` | 501 | summary> |
| `static AssetCookResult Cook(` | 522 | summary> |

#### `YamaEngine.Assets.MeshCooker`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:659`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 网格 Cook 模块。 / 负责: 顶点缓冲缓存友好重排序、索引缓冲优化、LOD 生成、顶点格式压缩、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AssetCookResult Cook(` | 666 | summary> |
| `static int GetBytesPerVertex(VertexCompressionLevel level)` | 795 | summary> |
| `static int[] OptimizeVertexCacheOrder(int[] indices, int cacheSize = 32)` | 834 | summary> |

#### `YamaEngine.Assets.AudioCooker`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:898`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 音频 Cook 模块。 / 负责: 采样率转换、Vorbis/Opus/ADPCM 编码、流式 vs 内存加载标记。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AssetCookResult Cook(` | 904 | summary> |

#### `YamaEngine.Assets.AnimationCooker`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:1045`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 动画 Cook 模块。 / 负责: 动画压缩、关键帧减少、均匀采样。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AssetCookResult Cook(` | 1051 | summary> |

#### `YamaEngine.Assets.MaterialCooker`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:1172`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 材质 Cook 模块。 / 负责: 着色器变体预编译、材质参数烘焙、材质实例合并。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AssetCookResult Cook(` | 1179 | summary> |

#### `YamaEngine.Assets.AssetDependencySerializer`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:1296`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 资源依赖序列化器。 / 将 <see cref="AssetDependencyGraph"/> 序列化为运行时可读的依赖表,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Serialize(AssetDependencyGraph graph, string outputPath)` | 1308 | summary> |
| `static DependencyManifest Deserialize(string inputPath)` | 1340 | summary> |
| `static List<string> GetTransitiveClosure(AssetDependencyGraph graph, string assetId)` | 1353 | summary> |

#### `YamaEngine.Assets.DependencyManifest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:1360`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>运行时依赖清单 (序列化格式)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<DependencyNodeEntry> Nodes` | 1363 | summary>节点列表。</summary> |
| `List<DependencyEdgeEntry> Edges` | 1365 | summary>依赖边列表。</summary> |
| `List<MissingRefEntry> MissingReferences` | 1367 | summary>缺失引用列表。</summary> |
| `DateTime SerializedAt` | 1369 | summary>序列化时间 (UTC)。</summary> |

#### `YamaEngine.Assets.DependencyNodeEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:1373`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>依赖清单中的节点条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 1376 | summary>节点 ID (资产路径)。</summary> |
| `string Type` | 1378 | summary>节点类型。</summary> |
| `string Name` | 1380 | summary>节点名称。</summary> |

#### `YamaEngine.Assets.DependencyEdgeEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:1384`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>依赖清单中的边条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Source` | 1387 | summary>依赖方 (源)。</summary> |
| `string Target` | 1389 | summary>被依赖方 (目标)。</summary> |

#### `YamaEngine.Assets.MissingRefEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:1393`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>依赖清单中的缺失引用条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Source` | 1396 | summary>引用方。</summary> |
| `string Target` | 1398 | summary>缺失的目标。</summary> |
| `string Reason` | 1400 | summary>引用原因。</summary> |

#### `YamaEngine.Assets.PlatformAssetPathMapper`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:1415`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 平台资源路径映射器。 / 将编辑器中的统一资产路径 (如 "Assets/Textures/hero.png")

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PlatformAssetPathMapper(CookPlatformConfig platform)` | 1426 | summary> |
| `string MapToRuntimePath(string editorAssetPath, AssetType assetType)` | 1435 | summary> |
| `static string GetCookedExtension(AssetType assetType)` | 1483 | summary> |
| `string GetContentRoot()` | 1504 | summary> |
| `void ClearCache()` | 1510 | summary>清空路径缓存。</summary> |

#### `YamaEngine.Assets.AssetSigner`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:1522`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 资源签名器。 / 为每个 Cook 后的资产生成 SHA-256 签名, 用于运行时完整性校验

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string SignatureExtension = ".sig"` | 1525 | summary>签名文件扩展名。</summary> |
| `static AssetSignature Sign(string assetPath, string assetGuid)` | 1531 | summary> |
| `static bool Verify(string assetPath, AssetSignature expectedSignature)` | 1575 | summary> |
| `static AssetSignature LoadSignature(string signaturePath)` | 1601 | summary> |
| `static string SignCookDirectory(string cookDir, out int signedFileCount)` | 1614 | summary> |

#### `YamaEngine.Assets.AssetSignature`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:1636`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>资产签名信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssetGuid` | 1639 | summary>资产 GUID。</summary> |
| `string FilePath` | 1641 | summary>文件路径 (相对)。</summary> |
| `long FileSize` | 1643 | summary>文件大小 (字节)。</summary> |
| `string Sha256` | 1645 | summary>SHA-256 哈希。</summary> |
| `DateTime SignedAtUtc` | 1647 | summary>签名时间 (UTC)。</summary> |
| `string EngineVersion` | 1649 | summary>引擎版本。</summary> |

#### `YamaEngine.Assets.AssetCooker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetCooker.cs:1667`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 资源 Cook 系统主入口。 / 协调纹理、网格、音频、动画、材质各 Cook 模块,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Action<int, int, string>? OnProgress` | 1676 | summary>Cook 进度回调 (当前资产索引, 总数, 资产名)。</summary> |
| `Action<AssetCookResult>? OnAssetCooked` | 1678 | summary>单个资产 Cook 完成回调。</summary> |
| `AssetCooker(AssetDatabase assetDatabase, CookPlatformConfig platformConfig)` | 1685 | summary> |
| `CookReport CookAll(string outputDir, AssetDependencyGraph? dependencyGraph = null)` | 1700 | summary> |
| `AssetCookResult CookSingle(AssetMetadata asset, string outputDir)` | 1810 | summary> |
| `PlatformAssetPathMapper GetPathMapper()` | 1884 | summary> |
| `CookPlatformConfig GetPlatformConfig()` | 1889 | summary> |

### 源文件 `YamaEngine/Assets/AssetDatabase.cs`

该文件 710 行；下列 8 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Security.Cryptography`, `System.Text`, `YamaEngine.Rendering`, `YamaEngine.Scenes`

#### `YamaEngine.Assets.AssetType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/AssetDatabase.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`

#### `YamaEngine.Assets.AssetMetadata`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/AssetDatabase.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Guid` | 38 |  |
| `string AssetPath = string.Empty` | 39 |  |
| `string SourceFile = string.Empty` | 40 |  |
| `string Name = string.Empty` | 41 |  |
| `AssetType Type = AssetType.Unknown` | 42 |  |
| `long FileSize` | 43 |  |
| `DateTime ImportedAt` | 44 |  |
| `DateTime LastModified` | 45 |  |
| `string Hash = string.Empty` | 46 |  |
| `Dictionary<string, object> Properties = new()` | 47 |  |
| `string GetCachePath()` | 49 |  |

#### `YamaEngine.Assets.SceneObject`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/AssetDatabase.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：36
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id = Guid.NewGuid()` | 58 |  |
| `string Name = "GameObject"` | 59 |  |
| `bool IsVisible = true` | 60 |  |
| `bool IsSelected` | 61 |  |
| `int Layer = 0` | 62 |  |
| `Vector3 Position = Vector3.Zero` | 63 |  |
| `Quaternion Rotation = Quaternion.Identity` | 64 |  |
| `Quaternion Orientation` | 65 |  |
| `Vector3 Scale = Vector3.One` | 66 |  |
| `Vector3 LocalPosition = Vector3.Zero` | 67 |  |
| `Quaternion LocalRotation = Quaternion.Identity` | 68 |  |
| `Vector3 LocalScale = Vector3.One` | 69 |  |
| `Matrix4x4 WorldMatrix` | 70 |  |
| `SceneObject? Parent` | 71 |  |
| `List<SceneObject> Children = new()` | 72 |  |
| `List<IAssetComponent> Components = new()` | 73 |  |
| `string MeshAssetPath = string.Empty` | 74 |  |
| `string MaterialAssetPath = string.Empty` | 75 |  |
| `string MaterialPath` | 77 | summary>材质路径别名 (兼容导出 / 序列化使用)。</summary> |
| `Vector3 BaseColor = Vector3.One` | 78 |  |
| `float Metallic` | 79 |  |
| `float Roughness = 0.5f` | 80 |  |
| `string? TextureAssetPath` | 81 |  |
| `bool CastShadow = true` | 82 |  |
| `bool ReceiveShadow = true` | 83 |  |
| `BoundingBox Bounds` | 84 |  |
| `string PrefabSourceGuid = string.Empty` | 85 |  |
| `string ParentGuid = string.Empty` | 87 | summary>父对象 Guid (序列化/层级恢复用)。</summary> |
| `Matrix4x4 LocalToWorldMatrix` | 89 |  |
| `T? GetComponent<T>() where T : class, IAssetComponent` | 94 |  |
| `T AddComponent<T>() where T : IAssetComponent, new()` | 100 |  |
| `YamaEngine.ECS.LightComponent? LightComponent` | 108 | summary>灯光组件 (转为 ECS 结构体, 供运行时 PIE 使用)。</summary> |
| `YamaEngine.ECS.CameraComponent? CameraComponent` | 129 | summary>相机组件 (转为 ECS 结构体)。</summary> |
| `YamaEngine.ECS.RigidbodyComponent? RigidbodyComponent` | 147 | summary>刚体组件 (转为 ECS 结构体)。</summary> |
| `void AttachChild(SceneObject child)` | 172 |  |
| `void DetachFromParent()` | 180 |  |

#### `YamaEngine.Assets.IAssetComponent`

- 类别：`public interface`
- 声明位置：`YamaEngine/Assets/AssetDatabase.cs:190`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`

#### `YamaEngine.Assets.CameraComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/AssetDatabase.cs:196`
- 继承/泛型尾缀：`: IAssetComponent`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 198 |  |
| `float FieldOfView = 60f` | 199 |  |
| `float NearClip = 0.1f` | 200 |  |
| `float FarClip = 1000f` | 201 |  |
| `float AspectRatio = 1.777f` | 202 |  |
| `bool IsMain` | 203 |  |
| `Matrix4x4 ViewMatrix` | 206 | summary>最近一次 Update 缓存的视图矩阵 (世界 -> 相机空间), 供渲染/剔除复用。</summary> |
| `Matrix4x4 GetProjectionMatrix()` | 208 |  |
| `Matrix4x4 GetViewProjectionMatrix()` | 215 | summary>组合视图投影矩阵 (View * Projection)。</summary> |
| `void Update(float deltaTime, SceneObject owner)` | 217 |  |

#### `YamaEngine.Assets.LightComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/AssetDatabase.cs:235`
- 继承/泛型尾缀：`: IAssetComponent`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 237 |  |
| `string LightType = "Directional"` | 238 |  |
| `Vector3 Color = Vector3.One` | 239 |  |
| `float Intensity = 1.0f` | 240 |  |
| `float Range = 10f` | 241 |  |
| `float InnerAngle = 30f` | 242 |  |
| `float OuterAngle = 45f` | 243 |  |
| `bool CastsShadows = true` | 244 |  |
| `float ShadowBias = 0.005f` | 245 |  |
| `void Update(float deltaTime, SceneObject owner)` | 247 |  |

#### `YamaEngine.Assets.RigidbodyComponent`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/AssetDatabase.cs:262`
- 继承/泛型尾缀：`: IAssetComponent`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>场景对象上的刚体组件 (PIE 物理导出用)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 264 |  |
| `YamaEngine.Physics.ColliderType ColliderType = YamaEngine.Physics.ColliderType.Box` | 265 |  |
| `Vector3 ColliderSize = Vector3.One` | 266 |  |
| `bool IsKinematic` | 267 |  |
| `float Mass = 1f` | 268 |  |
| `void Update(float deltaTime, SceneObject owner)` | 270 |  |

#### `YamaEngine.Assets.AssetDatabase`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/AssetDatabase.cs:274`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：39
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<AssetMetadata>? OnAssetImported` | 284 |  |
| `event Action<AssetMetadata>? OnAssetUpdated` | 285 |  |
| `event Action<string>? OnAssetDeleted` | 286 |  |
| `event Action<SceneObject>? OnObjectCreated` | 287 |  |
| `event Action<SceneObject>? OnObjectSelected` | 288 |  |
| `event Action? OnSceneChanged` | 289 |  |
| `IReadOnlyList<SceneObject> SceneObjects` | 291 |  |
| `int AssetCount` | 292 |  |
| `int ObjectCount` | 293 |  |
| `string CurrentSceneName` | 296 | summary>当前打开场景的名称 (PIE 导出 / 标题栏使用)。</summary> |
| `string RootPath` | 298 |  |
| `string LibraryPath` | 299 |  |
| `AssetDatabase(string rootPath)` | 301 |  |
| `void Dispose()` | 312 | summary> |
| `string GenerateHash(string input)` | 329 |  |
| `AssetMetadata? ImportAsset(string sourceFile, AssetType type = AssetType.Unknown)` | 338 |  |
| `bool RemoveAsset(Guid guid)` | 410 |  |
| `AssetMetadata? GetAsset(Guid guid)` | 423 |  |
| `T? GetAsset<T>(Guid guid) where T : class` | 432 | summary> |
| `AssetMetadata? GetAssetByGuid(string guid)` | 437 |  |
| `AssetMetadata RegisterAsset(string assetPath, Guid guid, AssetType type, string name)` | 443 |  |
| `AssetMetadata? GetAsset(string path)` | 466 |  |
| `List<AssetMetadata> GetAllAssets(AssetType? filter = null)` | 472 |  |
| `DCC.DCCMeshData? GetMeshData(string cacheKey)` | 482 |  |
| `SceneObject CreateObject(string? name = null, string meshType = "Box", Vector3? position = null)` | 487 |  |
| `SceneObject AddObject(SceneObject obj)` | 520 |  |
| `SceneObject CreateLight(string type = "Directional", Vector3? position = null, Vector3? color = null)` | 529 |  |
| `SceneObject CreateCamera(Vector3? position = null, bool isMain = true)` | 550 |  |
| `bool RemoveObject(SceneObject obj)` | 567 |  |
| `SceneObject? FindObjectByName(string name)` | 580 |  |
| `void SelectObject(SceneObject? obj, bool additive = false)` | 587 |  |
| `void SelectObjects(List<SceneObject> objects)` | 600 |  |
| `List<SceneObject> GetSelectedObjects()` | 610 |  |
| `SceneObject? DuplicateObject(SceneObject? source)` | 617 |  |
| `void ClearScene()` | 642 |  |
| `bool SaveScene(string filePath)` | 648 |  |
| `bool SaveScene(string filePath, string sceneName)` | 653 |  |
| `bool LoadScene(string filePath)` | 667 |  |
| `BoundingBox CalculateSceneBounds()` | 696 |  |

### 源文件 `YamaEngine/Assets/AssetDatabaseAdvanced.cs`

该文件 1298 行；下列 9 个类型声明。
文件级 using（11）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Security.Cryptography`, `System.Text`, `System.Text.Json`, `System.Text.Json.Serialization`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Assets.AssetEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetDatabaseAdvanced.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 完整的资产条目。包含资产的所有元信息: GUID、路径、类型、标签、依赖关系等。 / 是引擎资源管理的核心数据结构。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid GUID` | 42 | summary>全局唯一标识符。</summary> |
| `string Path` | 45 | summary>资产虚拟路径 (相对于项目根目录, 使用 '/' 分隔)。</summary> |
| `AssetType Type` | 48 | summary>资产类型。</summary> |
| `string[] Tags` | 51 | summary>标签数组 (用于分类/搜索)。</summary> |
| `Guid[] Dependencies` | 54 | summary>依赖的其他资产 GUID 数组 (此资产引用了哪些资产)。</summary> |
| `Guid[] References` | 57 | summary>引用此资产的其他资产 GUID 数组 (谁引用了这个资产)。</summary> |
| `long FileSize` | 60 | summary>文件大小 (字节)。</summary> |
| `DateTime ImportTime` | 63 | summary>导入时间 (UTC)。</summary> |
| `DateTime LastModifiedTime` | 66 | summary>最后修改时间 (UTC)。</summary> |
| `string ContentHash` | 69 | summary>文件内容哈希 (SHA256)。</summary> |
| `Dictionary<string, object> Meta` | 72 | summary>附加元数据 (可扩展, 由各 Importer 填充)。</summary> |
| `bool IsLoaded` | 75 | summary>资产是否已加载到内存。</summary> |
| `object? RuntimeAsset` | 78 | summary>加载后的运行时对象引用。</summary> |
| `string DisplayName` | 81 | summary>获取显示名称 (路径中的文件名)。</summary> |
| `string Extension` | 86 | summary>获取文件扩展名 (含 '.')。</summary> |
| `string ToJson()` | 91 | summary>序列化为 JSON。</summary> |
| `static AssetEntry? FromJson(string json)` | 97 | summary>从 JSON 反序列化。</summary> |

#### `YamaEngine.Assets.IAssetImporter`

- 类别：`public interface`
- 声明位置：`YamaEngine/Assets/AssetDatabaseAdvanced.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 资产导入器接口。每种支持的文件格式实现此接口。 / /summary>

#### `YamaEngine.Assets.AssetImportResult`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/AssetDatabaseAdvanced.cs:126`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>资产导入结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AssetEntry Entry` | 129 | summary>导入后的资产条目。</summary> |
| `object? RuntimeAsset` | 132 | summary>导入后的运行时对象 (可为 null)。</summary> |
| `bool Success` | 135 | summary>导入是否成功。</summary> |
| `string? ErrorMessage` | 138 | summary>错误消息 (失败时)。</summary> |

#### `YamaEngine.Assets.ImportQueue`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/AssetDatabaseAdvanced.cs:148`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 异步资产导入队列。按优先级处理导入任务, 支持并行和取消。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PendingCount` | 159 | summary>队列中等待的任务数。</summary> |
| `int ActiveCount` | 162 | summary>当前正在处理的任务数。</summary> |
| `event Action<AssetEntry>? OnImportCompleted` | 165 | summary>导入完成事件。</summary> |
| `event Action<string, Exception>? OnImportFailed` | 168 | summary>导入失败事件。</summary> |
| `ImportQueue(int maxParallelism = 4)` | 170 |  |
| `void Start()` | 176 | summary>启动导入队列。</summary> |
| `void Enqueue(ImportTask task)` | 188 | summary>入队一个导入任务。</summary> |
| `void Enqueue(string filePath, Guid guid, string virtualPath, int priority = 0)` | 196 | summary>入队一个简单导入任务。</summary> |
| `void Dispose()` | 250 |  |

#### `YamaEngine.Assets.ImportTask`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/AssetDatabaseAdvanced.cs:262`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>导入任务描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FilePath` | 264 |  |
| `Guid GUID` | 265 |  |
| `string VirtualPath` | 266 |  |
| `int Priority` | 267 |  |
| `CancellationToken CancellationToken` | 268 |  |

#### `YamaEngine.Assets.AssetManifest`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/AssetDatabaseAdvanced.cs:278`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 资产清单数据结构, 用于 JSON 序列化/反序列化。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 281 | summary>清单版本。</summary> |
| `DateTime GeneratedAt` | 284 | summary>生成时间 (UTC)。</summary> |
| `string ProjectRoot` | 287 | summary>项目根路径。</summary> |
| `List<AssetEntry> Assets` | 290 | summary>所有资产条目。</summary> |

#### `YamaEngine.Assets.AssetManifestSerializerContext`

- 类别：`public partial class`
- 声明位置：`YamaEngine/Assets/AssetDatabaseAdvanced.cs:298`
- 继承/泛型尾缀：`: JsonSerializerContext`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`

#### `YamaEngine.Assets.GlobalAssetDatabase`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetDatabaseAdvanced.cs:308`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：40
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 全局资产数据库。引擎级资源管理核心, 替换简单的资源缓存, / 提供目录扫描、格式识别、依赖追踪、全文搜索、异步导入等完整功能。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `event Action<AssetEntry>? OnAssetImported` | 346 | summary>资产导入完成事件。</summary> |
| `event Action<AssetEntry>? OnAssetDeleted` | 349 | summary>资产删除事件。</summary> |
| `event Action<AssetEntry>? OnAssetModified` | 352 | summary>资产修改事件。</summary> |
| `int TotalAssets` | 356 | summary>资产总数。</summary> |
| `int LoadedAssetCount` | 359 | summary>已加载资产数。</summary> |
| `string ProjectRoot` | 362 | summary>项目根路径。</summary> |
| `ImportQueue ImportQueueInstance` | 365 | summary>导入队列。</summary> |
| `IEnumerable<AssetEntry> AllEntries` | 368 | summary>获取所有资产条目。</summary> |
| `static GlobalAssetDatabase Instance` | 374 | summary>全局实例 (首次访问时需先调用 Initialize)。</summary> |
| `static bool IsInitialized` | 378 | summary>是否已初始化。</summary> |
| `static void Initialize(string projectRoot, int maxImportParallelism = 4)` | 385 | summary> |
| `static void Shutdown()` | 395 | summary>关闭全局资产数据库。</summary> |
| `List<AssetEntry> ScanDirectory(string directoryPath, bool recursive = true)` | 455 | summary> |
| `List<AssetEntry> ScanProject()` | 521 | summary>扫描整个项目目录。</summary> |
| `AssetEntry? Import(string filePath)` | 533 | summary> |
| `Task<AssetEntry?> ImportAsync(string filePath, CancellationToken cancellationToken = default)` | 585 | summary>异步导入资产文件。</summary> |
| `AssetEntry? FindByGUID(Guid guid)` | 595 | summary>通过 GUID 查找资产条目。</summary> |
| `AssetEntry? FindByPath(string path)` | 601 | summary>通过路径查找资产条目。</summary> |
| `AssetEntry[] FindByTag(params string[] tags)` | 608 | summary>通过标签查找资产条目 (任一标签匹配)。</summary> |
| `AssetEntry[] FindByAllTags(params string[] tags)` | 625 | summary>通过标签查找 (所有标签必须匹配)。</summary> |
| `AssetEntry[] FindByType(AssetType type)` | 650 | summary>通过资产类型查找。</summary> |
| `AssetEntry[] Search(string query)` | 662 | summary> |
| `Guid[] GetDependencies(Guid guid)` | 713 | summary> |
| `Guid[] GetReferences(Guid guid)` | 744 | summary> |
| `void AddDependency(Guid assetGuid, Guid dependencyGuid)` | 754 | summary> |
| `void RemoveDependency(Guid assetGuid, Guid dependencyGuid)` | 792 | summary> |
| `bool IsReferenced(Guid guid)` | 823 | summary> |
| `int GetReferenceCount(Guid guid)` | 829 | summary>获取资产的引用计数。</summary> |
| `bool RemoveAsset(Guid guid, bool force = false)` | 844 | summary> |
| `void AddTags(Guid guid, params string[] tags)` | 905 | summary>为资产添加标签。</summary> |
| `void RemoveTags(Guid guid, params string[] tags)` | 927 | summary>移除资产的标签。</summary> |
| `void CacheAsset(Guid guid, object asset)` | 952 | summary>将已加载的资产对象缓存到数据库中。</summary> |
| `T? GetCachedAsset<T>(Guid guid) where T : class` | 964 | summary>从缓存中获取资产对象。</summary> |
| `void UncacheAsset(Guid guid)` | 970 | summary>从缓存中移除资产对象。</summary> |
| `void ClearCache()` | 981 | summary>清空所有缓存。</summary> |
| `bool SaveManifest(string? filePath = null)` | 999 | summary> |
| `bool LoadManifest(string? filePath = null)` | 1033 | summary> |
| `void RegisterImporter(IAssetImporter importer)` | 1089 | summary>注册自定义资产导入器。</summary> |
| `IAssetImporter? FindImporter(string extension)` | 1096 | summary>查找能处理指定扩展名的导入器。</summary> |
| `void Dispose()` | 1226 |  |

#### `YamaEngine.Assets.GenericAssetImporter`

- 类别：`internal class`
- 声明位置：`YamaEngine/Assets/AssetDatabaseAdvanced.cs:1250`
- 继承/泛型尾缀：`: IAssetImporter`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 通用资产导入器。用于不需要特殊处理的文件格式, / 仅创建资产条目而不实际加载运行时对象。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string[] SupportedExtensions` | 1252 |  |
| `AssetType AssetType` | 1253 |  |
| `GenericAssetImporter(string[] extensions, AssetType type)` | 1255 |  |
| `AssetImportResult Import(string filePath, Guid guid, string virtualPath)` | 1261 |  |
| `bool NeedsReimport(string filePath, string lastContentHash)` | 1280 |  |

### 源文件 `YamaEngine/Assets/AssetDependencyGraph.cs`

该文件 232 行；下列 6 个类型声明。
文件级 using（2）：`System.Text.Json`, `YamaEngine.Prefabs`

#### `YamaEngine.Assets.AssetDependencyGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetDependencyGraph.cs:6`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<AssetDependencyNode> Nodes` | 12 |  |
| `IReadOnlyList<AssetDependencyEdge> Edges` | 13 |  |
| `List<AssetMissingReference> MissingReferences` | 16 |  |
| `static AssetDependencyGraph Build(AssetDependencyGraphOptions options)` | 23 |  |
| `IEnumerable<string> GetDirectDependencies(string nodeId)` | 35 |  |
| `IEnumerable<string> GetDirectDependents(string nodeId)` | 42 |  |
| `IEnumerable<string> GetTransitiveDependencies(string nodeId)` | 49 |  |

#### `YamaEngine.Assets.AssetDependencyGraphOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetDependencyGraph.cs:208`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ProjectRoot` | 210 |  |
| `AssetDatabase? Assets` | 211 |  |
| `string SceneName` | 212 |  |

#### `YamaEngine.Assets.AssetDependencyNode`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/Assets/AssetDependencyGraph.cs:215`
- 继承/泛型尾缀：`(string Id, AssetDependencyNodeType Type, string Name)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`

#### `YamaEngine.Assets.AssetDependencyEdge`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/Assets/AssetDependencyGraph.cs:217`
- 继承/泛型尾缀：`(string SourceId, string TargetId)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`

#### `YamaEngine.Assets.AssetMissingReference`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/Assets/AssetDependencyGraph.cs:219`
- 继承/泛型尾缀：`(string SourceId, string TargetId, string Reason)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`

#### `YamaEngine.Assets.AssetDependencyNodeType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/AssetDependencyGraph.cs:221`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`

### 源文件 `YamaEngine/Assets/AssetImportPipelineV2.cs`

该文件 263 行；下列 12 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Security.Cryptography`, `System.Text`

#### `YamaEngine.Assets.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Assets/AssetImportPipelineV2.cs:11`
- 继承/泛型尾缀：`AssetGuid(Guid Value)`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static AssetGuid NewGuid()` | 13 |  |
| `override string ToString()` | 14 |  |

#### `YamaEngine.Assets.AssetImportInput`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/Assets/AssetImportPipelineV2.cs:17`
- 继承/泛型尾缀：`(string SourcePath, string ProjectRelativePath, string ImporterId, Dictionary<string, string> Options)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`

#### `YamaEngine.Assets.AssetImportArtifact`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/Assets/AssetImportPipelineV2.cs:18`
- 继承/泛型尾缀：`(AssetGuid Guid, string ArtifactPath, string ContentHash, IReadOnlyList<string> Dependencies, DateTime ImportedAt)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`

#### `YamaEngine.Assets.IAssetImporterV2`

- 类别：`public interface`
- 声明位置：`YamaEngine/Assets/AssetImportPipelineV2.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`

#### `YamaEngine.Assets.AssetImportContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetImportPipelineV2.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ArtifactRoot` | 31 |  |
| `IReadOnlyList<string> Dependencies` | 32 |  |
| `IReadOnlyList<string> Warnings` | 33 |  |
| `AssetImportContext(string artifactRoot)` | 35 |  |
| `void DependsOn(string path)` | 41 |  |
| `void Warn(string message)` | 47 |  |
| `string AllocateArtifactPath(AssetGuid guid, string extension)` | 52 |  |

#### `YamaEngine.Assets.TextAssetImporterV2`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetImportPipelineV2.cs:59`
- 继承/泛型尾缀：`: IAssetImporterV2`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Id` | 61 |  |
| `IReadOnlyList<string> Extensions` | 62 |  |
| `AssetImportArtifact Import(AssetImportInput input, AssetImportContext context)` | 64 |  |

#### `YamaEngine.Assets.AssetHash`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/AssetImportPipelineV2.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string Compute(string text)` | 79 |  |
| `static string ComputeFile(string path)` | 86 |  |

#### `YamaEngine.Assets.AssetDependencyGraphV2`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetImportPipelineV2.cs:95`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void SetDependencies(string asset, IEnumerable<string> dependencies)` | 100 |  |
| `IReadOnlyList<string> GetDependencies(string asset)` | 118 |  |
| `IReadOnlyList<string> GetDependents(string asset)` | 121 |  |
| `IReadOnlyList<string> CollectDirtyClosure(IEnumerable<string> changedFiles)` | 124 |  |

#### `YamaEngine.Assets.IncrementalImportDatabase`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetImportPipelineV2.cs:139`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool NeedsImport(string sourcePath)` | 144 |  |
| `void Accept(string sourcePath, AssetImportArtifact artifact)` | 150 |  |
| `bool TryGetArtifact(string sourcePath, out AssetImportArtifact artifact)` | 156 |  |

#### `YamaEngine.Assets.AssetImportPipelineV2`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetImportPipelineV2.cs:169`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IncrementalImportDatabase Database` | 172 |  |
| `AssetDependencyGraphV2 Dependencies` | 173 |  |
| `void Register(IAssetImporterV2 importer)` | 175 |  |
| `IReadOnlyList<AssetImportArtifact> ImportChanged(IEnumerable<string> sourceFiles, string artifactRoot)` | 181 |  |
| `static AssetImportPipelineV2 CreateDefault()` | 205 |  |

#### `YamaEngine.Assets.ContentCatalogEntry`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/Assets/AssetImportPipelineV2.cs:213`
- 继承/泛型尾缀：`(string Address, AssetGuid Guid, string ArtifactPath, string Hash, long Size)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`

#### `YamaEngine.Assets.ContentCatalogBuilderV2`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetImportPipelineV2.cs:215`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<ContentCatalogEntry> Entries` | 218 |  |
| `void Add(string address, AssetImportArtifact artifact)` | 220 |  |
| `IReadOnlyList<string> Validate()` | 227 |  |
| `string ToJsonLike()` | 240 |  |

### 源文件 `YamaEngine/Assets/AssetMeta.cs`

该文件 51 行；下列 1 个类型声明。
文件级 using（1）：`System.Text.Json`

#### `YamaEngine.Assets.AssetMeta`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/AssetMeta.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Guid` | 7 |  |
| `string AssetPath` | 8 |  |
| `string Type` | 9 |  |
| `DateTime ImportedAtUtc` | 10 |  |
| `string SourceHash` | 11 |  |
| `Dictionary<string, string> ImportSettings` | 12 |  |
| `List<string> Dependencies` | 13 |  |
| `static AssetMeta FromMetadata(AssetMetadata metadata)` | 21 |  |
| `static AssetMeta Read(string path)` | 39 |  |
| `void Write(string path)` | 45 |  |

### 源文件 `YamaEngine/Assets/EngineContent.cs`

该文件 871 行；下列 12 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.RHI`

#### `YamaEngine.Assets.EngineBuiltinShaders`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/EngineContent.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 引擎内置着色器集合。 / 所有 HLSL 代码以字符串形式内嵌，无需外部文件即可运行。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string DefaultVertexShader = @"` | 32 | summary> |

#### `YamaEngine.Assets.VSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Assets/EngineContent.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`

#### `YamaEngine.Assets.VSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Assets/EngineContent.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string DefaultPixelShader = @"` | 80 | summary> |

#### `YamaEngine.Assets.PSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Assets/EngineContent.cs:95`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string WireframeVertexShader = @"` | 122 | summary> |

#### `YamaEngine.Assets.VSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Assets/EngineContent.cs:130`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`

#### `YamaEngine.Assets.VSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Assets/EngineContent.cs:135`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string WireframePixelShader = @"` | 153 | summary> |
| `const string SolidColorPixelShader = @"` | 163 | summary> |

#### `YamaEngine.Assets.EngineBuiltinTextures`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/EngineContent.cs:184`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 引擎内置纹理生成器。 / 所有纹理程序化生成，无需外部文件。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static byte[] GenerateWhitePixel()` | 189 | summary> |
| `static byte[] GenerateBlackPixel()` | 197 | summary> |
| `static byte[] GenerateTransparentPixel()` | 205 | summary> |
| `static byte[] GenerateCheckerboardTexture(` | 217 | summary> |
| `static byte[] GenerateGradientTexture(` | 251 | summary> |
| `static byte[] GenerateFlatNormalMap(int width = 1, int height = 1)` | 281 | summary> |

#### `YamaEngine.Assets.DefaultMaterial`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/EngineContent.cs:305`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 默认材质描述。 / 使用内置白色纹理和默认着色器。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 308 | summary>材质名称</summary> |
| `Vector4 BaseColor` | 311 | summary>基础颜色（线性空间）</summary> |
| `float Metallic` | 314 | summary>金属度 [0, 1]</summary> |
| `float Roughness` | 317 | summary>粗糙度 [0, 1]</summary> |
| `float Emissive` | 320 | summary>自发光强度</summary> |
| `float Opacity` | 323 | summary>不透明度 [0, 1]</summary> |
| `string? DiffuseTexturePath` | 326 | summary>漫反射纹理路径（null 表示使用 BaseColor）</summary> |
| `string? NormalTexturePath` | 329 | summary>法线贴图路径</summary> |
| `string? VertexShaderPath` | 332 | summary>顶点着色器路径（null 表示使用默认）</summary> |
| `string? PixelShaderPath` | 335 | summary>像素着色器路径（null 表示使用默认）</summary> |
| `bool Wireframe` | 338 | summary>是否使用线框模式</summary> |
| `bool DoubleSided` | 341 | summary>是否双面渲染</summary> |
| `Dictionary<string, object> Properties` | 344 | summary>额外属性</summary> |
| `static DefaultMaterial CreateBuiltin()` | 349 | summary> |

#### `YamaEngine.Assets.ProceduralVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Assets/EngineContent.cs:369`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 371 |  |
| `Vector3 Normal` | 372 |  |
| `Vector2 TexCoord` | 373 |  |
| `Vector3 Tangent` | 374 |  |
| `static readonly int SizeInBytes = System.Runtime.InteropServices.Marshal.SizeOf<ProceduralVertex>()` | 376 |  |
| `ProceduralVertex(Vector3 position, Vector3 normal, Vector2 texCoord, Vector3 tangent)` | 378 |  |

#### `YamaEngine.Assets.ProceduralMesh`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/EngineContent.cs:390`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 程序化几何体生成结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProceduralVertex[] Vertices` | 393 | summary>顶点数据</summary> |
| `uint[] Indices` | 396 | summary>索引数据</summary> |
| `RHIBuffer? GpuVertexBuffer` | 399 | summary>GPU 顶点缓冲区（延迟上传）</summary> |
| `RHIBuffer? GpuIndexBuffer` | 402 | summary>GPU 索引缓冲区（延迟上传）</summary> |
| `ProceduralMesh(ProceduralVertex[] vertices, uint[] indices)` | 404 |  |
| `void UploadToGpu(RHIDevice device, string name = "")` | 413 | summary> |
| `void Dispose()` | 444 |  |

#### `YamaEngine.Assets.EngineBuiltinGeometry`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/EngineContent.cs:454`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 引擎内置几何体生成器。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static ProceduralMesh GenerateCube(float size = 1.0f)` | 464 | summary> |
| `static ProceduralMesh GenerateSphere(float radius = 0.5f, int segments = 32, int rings = 16)` | 546 | summary> |
| `static ProceduralMesh GeneratePlane(` | 614 | summary> |
| `static ProceduralMesh GenerateDisc(float radius = 0.5f, int segments = 32)` | 674 | summary> |

#### `YamaEngine.Assets.EngineContent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/EngineContent.cs:722`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 引擎内置内容管理器。 / 统一管理所有内置着色器、纹理、材质和几何体资源。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LoadedTexture? WhiteTexture` | 731 | summary>默认 1x1 白色纹理</summary> |
| `LoadedTexture? CheckerboardTexture` | 734 | summary>默认棋盘格纹理</summary> |
| `ProceduralMesh? DefaultCube` | 737 | summary>默认立方体网格</summary> |
| `ProceduralMesh? DefaultSphere` | 740 | summary>默认球体网格</summary> |
| `ProceduralMesh? DefaultPlane` | 743 | summary>默认平面网格</summary> |
| `DefaultMaterial DefaultMaterial` | 746 | summary>默认材质</summary> |
| `EngineContent(RHIDevice device)` | 748 |  |
| `void EnsureBuiltinContentLoaded()` | 756 | summary> |
| `LoadedTexture? GetTexture(string name)` | 798 | summary> |
| `LoadedShader? GetShader(string name)` | 807 | summary> |
| `ProceduralMesh? GetMesh(string name)` | 816 | summary> |
| `void Dispose()` | 856 |  |

### 源文件 `YamaEngine/Assets/FBXTextImporter.cs`

该文件 557 行；下列 3 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Numerics`

#### `YamaEngine.Assets.OBJImporter`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/FBXTextImporter.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / Wavefront OBJ 文本格式导入器。 / 解析 v / vt / vn / f，支持 .mtl 材质，自动三角化多边形面。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LoadedModel Load(string path)` | 32 | summary>从 .obj 文件路径加载模型。</summary> |

#### `YamaEngine.Assets.FbxStubImporter`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/FBXTextImporter.cs:500`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`

#### `YamaEngine.Assets.FbxImportResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/FBXTextImporter.cs:503`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>FBX 导入结果，包含模型数据或错误信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LoadedModel? Model` | 505 |  |
| `bool Success` | 506 |  |
| `string Error` | 507 |  |
| `FbxImportResult Load(string path)` | 513 | summary> |
| `System.Threading.Tasks.Task<FbxImportResult> LoadAsync(string path)` | 552 | summary> |

### 源文件 `YamaEngine/Assets/FileSystem.cs`

该文件 740 行；下列 3 个类型声明。
文件级 using（8）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.IO`, `System.IO.Compression`, `System.Linq`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Assets.MountType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/FileSystem.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 挂载点类型，决定文件来源。 / /summary>

#### `YamaEngine.Assets.MountPoint`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/FileSystem.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 单个挂载点的描述信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string VirtualPath` | 38 | summary>挂载的虚拟路径前缀，例如 "/engine/" 或 "/assets/"</summary> |
| `MountType Type` | 41 | summary>挂载点类型</summary> |
| `string PhysicalPath` | 44 | summary>物理根路径（目录挂载时为目录路径，Pak 时为 .pak 文件路径）</summary> |
| `int Priority` | 47 | summary>挂载优先级（数字越大优先级越高，优先匹配）</summary> |
| `bool IsEnabled` | 50 | summary>此挂载点是否激活</summary> |
| `MountPoint(string virtualPath, string physicalPath, MountType type, int priority = 0)` | 61 |  |

#### `YamaEngine.Assets.VFileSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/FileSystem.cs:82`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / VFileSystem —— 引擎虚拟文件系统。 / 提供统一的 ReadAllBytes / ReadAllText / Exists / Enumerate / ReadAsync 接口。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MountCount` | 88 | summary>挂载点数量</summary> |
| `MountPoint MountDirectory(string virtualPath, string physicalDirectory, int priority = 0)` | 105 | summary> |
| `MountPoint MountPakFile(string virtualPath, string pakFilePath, int priority = 10)` | 115 | summary> |
| `MountPoint MountMemory(string virtualPath, int priority = 20)` | 130 | summary> |
| `void Mount(MountPoint mount)` | 140 | summary> |
| `bool Unmount(MountPoint mount)` | 154 | summary> |
| `static string NormalizePath(string path)` | 178 | summary> |
| `bool Exists(string virtualPath)` | 234 | summary> |
| `byte[] ReadAllBytes(string virtualPath)` | 279 | summary> |
| `string ReadAllText(string virtualPath)` | 331 | summary> |
| `async Task<byte[]> ReadAsync(string virtualPath, CancellationToken cancellationToken = default)` | 339 | summary> |
| `async Task<string> ReadTextAsync(string virtualPath, CancellationToken cancellationToken = default)` | 428 | summary> |
| `List<string> EnumerateFiles(string virtualDirectory, string searchPattern = "*",` | 442 | summary> |
| `List<string> EnumerateDirectories(string virtualDirectory)` | 523 | summary> |
| `void WriteMemoryFile(MountPoint memoryMount, string relativePath, byte[] data)` | 588 | summary> |
| `bool DeleteMemoryFile(MountPoint memoryMount, string relativePath)` | 603 | summary> |
| `static VFileSystem Instance` | 623 | summary> |
| `void Dispose()` | 724 |  |

### 源文件 `YamaEngine/Assets/Importers/AlembicImporter.cs`

该文件 970 行；下列 7 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Numerics`, `System.Text`

#### `YamaEngine.Assets.Importers.AbcImportOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AlembicImporter.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>Alembic 导入选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Scale = 1.0f` | 39 | summary>全局缩放比例。</summary> |
| `bool ConvertToLeftHanded = true` | 42 | summary>是否将右手坐标系转换为左手坐标系。</summary> |
| `double? StartTime = null` | 45 | summary>动画起始时间（秒）。null 表示使用文件起始时间。</summary> |
| `double? EndTime = null` | 48 | summary>动画结束时间（秒）。null 表示使用文件结束时间。</summary> |
| `double SampleInterval = 0` | 51 | summary>采样间隔（秒）。0 表示使用原始采样率。</summary> |
| `bool OptimizeStaticMesh = true` | 54 | summary>是否优化静态网格（如果网格在所有帧中不变，只保留一帧）。</summary> |
| `bool BakeDeformAnimation = true` | 57 | summary>是否烘焙形变动画为关键帧。</summary> |
| `float BakeFrameRate = 30f` | 60 | summary>烘焙帧率（帧/秒）。</summary> |
| `bool ImportNormals = true` | 63 | summary>是否导入法线。</summary> |
| `bool ImportUVs = true` | 66 | summary>是否导入 UV。</summary> |
| `bool ImportPoints = true` | 69 | summary>是否导入点云。</summary> |
| `bool ImportCurves = false` | 72 | summary>是否导入曲线。</summary> |

#### `YamaEngine.Assets.Importers.AbcSchemaType`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Assets/Importers/AlembicImporter.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>Alembic Schema 类型枚举。</summary>

#### `YamaEngine.Assets.Importers.AbcObjectNode`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AlembicImporter.cs:101`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>Alembic 对象层级节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 103 |  |
| `string Path = string.Empty` | 104 |  |
| `AbcSchemaType SchemaType = AbcSchemaType.Unknown` | 105 |  |
| `Dictionary<string, object> Properties = new(StringComparer.Ordinal)` | 106 |  |
| `List<AbcObjectNode> Children = new()` | 107 |  |
| `List<AbcTimeSample> TimeSamples = new()` | 108 |  |

#### `YamaEngine.Assets.Importers.AbcTimeSample`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AlembicImporter.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>Alembic 时间采样数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double Time` | 114 |  |
| `double TimeSeconds` | 115 |  |
| `Dictionary<string, object> Data = new(StringComparer.Ordinal)` | 116 |  |

#### `YamaEngine.Assets.Importers.AbcMeshSample`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AlembicImporter.cs:124`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>Alembic 网格采样数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3[] Positions = Array.Empty<Vector3>()` | 126 |  |
| `Vector3[] Normals = Array.Empty<Vector3>()` | 127 |  |
| `Vector2[] UVs = Array.Empty<Vector2>()` | 128 |  |
| `int[] FaceIndices = Array.Empty<int>()` | 129 |  |
| `int[] FaceCounts = Array.Empty<int>()` | 130 |  |

#### `YamaEngine.Assets.Importers.AlembicImporter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AlembicImporter.cs:142`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / Alembic (.abc) 交换格式导入器。 / 支持 Ogawa 后端，HDF5 为占位。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeScene? Scene` | 160 | summary>解析产出的统一场景格式。</summary> |
| `AlembicImporter(string filePath)` | 163 | summary>构造 Alembic 导入器。</summary> |
| `InterchangeScene Import(AbcImportOptions? options = null)` | 169 | summary>使用选项执行导入。</summary> |

#### `YamaEngine.Assets.Importers.AlembicImporterAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AlembicImporter.cs:958`
- 继承/泛型尾缀：`: IAssetImporter`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>Alembic 导入器适配器（用于 AssetImportManager 注册）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IEnumerable<string> SupportedExtensions` | 961 | summary>支持的扩展名。</summary> |
| `InterchangeScene Import(string filePath)` | 964 | summary>导入 Alembic 文件。</summary> |

### 源文件 `YamaEngine/Assets/Importers/AnimationImporter.cs`

该文件 1256 行；下列 6 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Numerics`, `System.Text`, `System.Xml`

#### `YamaEngine.Assets.Importers.AnimationImportOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AnimationImporter.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>动画导入选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TargetFrameRate = 30f` | 41 | summary>目标帧率。</summary> |
| `bool CompressAnimation = true` | 44 | summary>是否压缩动画（关键帧简化）。</summary> |
| `float CompressionTolerance = 0.001f` | 47 | summary>压缩容差（位置/旋转误差阈值）。</summary> |
| `bool ExtractRootMotion = false` | 50 | summary>是否提取根运动。</summary> |
| `string RootBoneName = "Root"` | 53 | summary>根骨骼名称。</summary> |
| `bool DetectLooping = false` | 56 | summary>是否检测循环动画。</summary> |
| `float LoopDetectionThreshold = 0.01f` | 59 | summary>循环检测阈值。</summary> |
| `List<AnimationSplitRange>? SplitRanges = null` | 62 | summary>是否分割动画（按时间范围分割多个剪辑）。</summary> |
| `Dictionary<string, string>? RetargetMapping = null` | 65 | summary>骨骼重定向映射（源骨骼名 → 目标骨骼名）。</summary> |
| `bool ConvertBVHRotationOrder = true` | 68 | summary>是否将 BVH 旋转顺序转换为引擎四元数。</summary> |
| `float Scale = 1.0f` | 71 | summary>全局缩放比例。</summary> |

#### `YamaEngine.Assets.Importers.AnimationSplitRange`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AnimationImporter.cs:75`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>动画分割范围。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 77 |  |
| `float StartTime` | 78 |  |
| `float EndTime` | 79 |  |
| `bool Loop = false` | 80 |  |

#### `YamaEngine.Assets.Importers.AnimationFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/AnimationImporter.cs:88`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>动画源格式。</summary>

#### `YamaEngine.Assets.Importers.BvhNode`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AnimationImporter.cs:102`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>BVH 骨骼节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 104 |  |
| `Vector3 Offset` | 105 |  |
| `int[] Channels = new int[6]; // 通道索引（-1=无此通道）` | 106 |  |
| `string ChannelOrder = string.Empty; // 如 "Xposition Yposition Zposition Zrotation Xrotation Yrotation"` | 107 |  |
| `int ChannelCount` | 108 |  |
| `bool IsEndSite = false` | 109 |  |
| `List<BvhNode> Children = new()` | 110 |  |

#### `YamaEngine.Assets.Importers.AnimationImporter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AnimationImporter.cs:121`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 动画导入器。支持 FBX、glTF、BVH、Collada DAE 动画格式。 / 输出为 InterchangeScene（含 AnimationClips）统一格式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeScene? Scene` | 128 | summary>解析产出的统一场景格式。</summary> |
| `AnimationImporter(string filePath)` | 131 | summary>构造动画导入器。</summary> |
| `InterchangeScene Import(AnimationImportOptions? options = null)` | 137 | summary>使用选项执行导入。</summary> |

#### `YamaEngine.Assets.Importers.AnimationImporterAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AnimationImporter.cs:1244`
- 继承/泛型尾缀：`: IAssetImporter`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>动画导入器适配器（用于 AssetImportManager 注册）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IEnumerable<string> SupportedExtensions` | 1247 | summary>支持的扩展名。</summary> |
| `InterchangeScene Import(string filePath)` | 1250 | summary>导入动画文件。</summary> |

### 源文件 `YamaEngine/Assets/Importers/AssetImportManager.cs`

该文件 643 行；下列 9 个类型声明。
文件级 using（7）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Assets.Importers.ImportResultStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/AssetImportManager.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>导入结果状态。</summary>

#### `YamaEngine.Assets.Importers.ImportResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AssetImportManager.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>导入结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SourceFilePath = string.Empty` | 42 | summary>源文件路径。</summary> |
| `ImportResultStatus Status` | 45 | summary>导入状态。</summary> |
| `InterchangeScene? Scene` | 48 | summary>导入产出的场景（成功时）。</summary> |
| `List<string> Messages = new()` | 51 | summary>错误 / 警告消息列表。</summary> |
| `long ElapsedMs` | 54 | summary>导入耗时（毫秒）。</summary> |
| `int MeshCount` | 57 | summary>网格数量。</summary> |
| `int MaterialCount` | 60 | summary>材质数量。</summary> |
| `int TotalVertices` | 63 | summary>顶点总数。</summary> |
| `int TotalTriangles` | 66 | summary>三角形总数。</summary> |

#### `YamaEngine.Assets.Importers.ImportTaskState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/AssetImportManager.cs:74`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>导入任务状态。</summary>

#### `YamaEngine.Assets.Importers.ImportTask`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AssetImportManager.cs:84`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>导入任务。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id = Guid.NewGuid()` | 87 | summary>任务唯一 ID。</summary> |
| `string FilePath = string.Empty` | 90 | summary>源文件路径。</summary> |
| `ImportTaskState State = ImportTaskState.Pending` | 93 | summary>当前状态。</summary> |
| `float Progress` | 96 | summary>进度 [0..1]。</summary> |
| `string Message = string.Empty` | 99 | summary>进度消息。</summary> |
| `ImportResult? Result` | 102 | summary>导入结果。</summary> |
| `event Action<ImportTask, float, string>? OnProgress` | 108 | summary>进度回调。</summary> |
| `event Action<ImportTask>? OnCompleted` | 111 | summary>完成回调。</summary> |

#### `YamaEngine.Assets.Importers.IAssetImporter`

- 类别：`public interface`
- 声明位置：`YamaEngine/Assets/Importers/AssetImportManager.cs:138`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 导入器接口。每个导入器负责解析一种特定格式的文件。 / /summary>

#### `YamaEngine.Assets.Importers.FbxImporterAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AssetImportManager.cs:152`
- 继承/泛型尾缀：`: IAssetImporter`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>FBX 导入器适配器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IEnumerable<string> SupportedExtensions` | 154 |  |
| `InterchangeScene Import(string filePath)` | 156 |  |

#### `YamaEngine.Assets.Importers.UsdImporterAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AssetImportManager.cs:164`
- 继承/泛型尾缀：`: IAssetImporter`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>USD 导入器适配器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IEnumerable<string> SupportedExtensions` | 166 |  |
| `InterchangeScene Import(string filePath)` | 168 |  |

#### `YamaEngine.Assets.Importers.AssetImportManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AssetImportManager.cs:188`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 资产导入管理器。负责： / 1. 文件类型检测（扩展名 + Magic Bytes）

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxConcurrentImports = 4` | 211 | summary>最大并行导入数。</summary> |
| `bool EnableCache = true` | 214 | summary>是否启用缓存（相同文件避免重复导入）。</summary> |
| `bool EnableMagicDetection = true` | 217 | summary>是否自动检测文件类型（通过 Magic Bytes）。</summary> |
| `event Action<ImportTask, float, string>? OnTaskProgress` | 221 | summary>任务进度事件。</summary> |
| `event Action<ImportTask>? OnTaskCompleted` | 224 | summary>任务完成事件。</summary> |
| `event Action<string, Exception>? OnImportError` | 227 | summary>导入错误事件。</summary> |
| `event Action<string>? OnLog` | 230 | summary>日志事件。</summary> |
| `AssetImportManager()` | 233 | summary>构造导入管理器并注册默认导入器。</summary> |
| `void RegisterImporter(IAssetImporter importer)` | 244 | summary>注册一个导入器。</summary> |
| `void RegisterMagic(string magic, string formatKey)` | 256 | summary>注册 Magic Bytes 检测规则。</summary> |
| `string DetectFileType(string filePath)` | 284 | summary> |
| `bool IsFormatSupported(string filePath)` | 318 | summary>检查文件类型是否受支持。</summary> |
| `ImportResult ImportFile(string filePath)` | 331 | summary> |
| `Task<ImportResult> ImportFileAsync(string filePath)` | 417 | summary> |
| `ImportTask EnqueueImport(string filePath)` | 429 | summary> |
| `List<ImportTask> EnqueueBatch(IEnumerable<string> filePaths)` | 449 | summary> |
| `List<ImportTask> ImportDirectory(string directoryPath, bool recursive = true,` | 463 | summary> |
| `void ClearCache()` | 566 | summary>清空导入结果缓存。</summary> |
| `void RemoveFromCache(string filePath)` | 573 | summary>从缓存中移除指定文件的结果。</summary> |
| `bool IsCached(string filePath)` | 580 | summary>检查文件是否已缓存。</summary> |
| `ImportManagerStats GetStats()` | 591 | summary>获取管理器统计信息。</summary> |
| `void Dispose()` | 615 |  |

#### `YamaEngine.Assets.Importers.ImportManagerStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AssetImportManager.cs:632`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>导入管理器统计信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int RegisteredImporters` | 635 | summary>已注册导入器数量。</summary> |
| `int CachedResults` | 638 | summary>缓存结果数量。</summary> |
| `int PendingTasks` | 641 | summary>待处理任务数。</summary> |

### 源文件 `YamaEngine/Assets/Importers/AudioImporter.cs`

该文件 1237 行；下列 7 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.Audio`

#### `YamaEngine.Assets.Importers.AudioFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/AudioImporter.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>音频文件格式（导入判定用）。</summary>

#### `YamaEngine.Assets.Importers.ImportedAudio`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AudioImporter.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>导入后的音频数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 55 | summary>音频名称。</summary> |
| `string SourcePath = string.Empty` | 58 | summary>源文件路径。</summary> |
| `string SourceFormat = string.Empty` | 61 | summary>源格式。</summary> |
| `int SampleRate` | 64 | summary>采样率（Hz）。</summary> |
| `int Channels` | 67 | summary>声道数（1=单声道, 2=立体声, 6=5.1环绕）。</summary> |
| `int BitsPerSample` | 70 | summary>位深度（8/16/24/32）。</summary> |
| `long SampleCount` | 73 | summary>总采样数（每声道）。</summary> |
| `double Duration` | 76 | summary>时长（秒）。</summary> |
| `bool IsFloat` | 79 | summary>是否为浮点格式。</summary> |
| `float[]? Samples` | 82 | summary>音频样本数据（交错排列，浮点 [-1, 1]）。</summary> |
| `int? LoopStart` | 85 | summary>循环点（采样索引）。null 表示无循环。</summary> |
| `int? LoopEnd` | 88 | summary>循环结束点（采样索引）。</summary> |
| `bool IsSeamlessLoop` | 91 | summary>是否为无缝循环。</summary> |
| `Dictionary<string, string> Metadata = new(StringComparer.Ordinal)` | 94 | summary>原始元数据（ID3 标签等）。</summary> |
| `List<string> Messages = new()` | 97 | summary>导入信息消息。</summary> |

#### `YamaEngine.Assets.Importers.AudioImportOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AudioImporter.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>音频导入选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TargetSampleRate = 0` | 108 | summary>目标采样率（0=保持原始）。</summary> |
| `int TargetChannels = 0` | 111 | summary>目标声道数（0=保持原始）。</summary> |
| `int TargetBitsPerSample = 0` | 114 | summary>目标位深度（0=保持原始）。</summary> |
| `ResampleQuality ResampleQuality = ResampleQuality.Cubic` | 117 | summary>重采样质量。</summary> |
| `bool Normalize = false` | 120 | summary>是否标准化音频。</summary> |
| `NormalizeMode NormalizeMode = NormalizeMode.Peak` | 123 | summary>标准化模式。</summary> |
| `float NormalizeTargetLevel = -1.0f` | 126 | summary>标准化目标电平（dB）。</summary> |
| `bool DetectLoopPoints = false` | 129 | summary>是否检测循环点。</summary> |
| `float LoopDetectionThreshold = 0.001f` | 132 | summary>循环检测阈值。</summary> |
| `AudioCompression RuntimeCompression = AudioCompression.None` | 135 | summary>运行时压缩格式。</summary> |

#### `YamaEngine.Assets.Importers.ResampleQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/AudioImporter.cs:139`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>重采样质量。</summary>

#### `YamaEngine.Assets.Importers.NormalizeMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/AudioImporter.cs:149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>标准化模式。</summary>

#### `YamaEngine.Assets.Importers.AudioCompression`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/AudioImporter.cs:157`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>音频压缩格式。</summary>

#### `YamaEngine.Assets.Importers.AudioImporter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/AudioImporter.cs:174`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 音频导入器。支持多种音频格式的导入与处理。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ImportedAudio Import(string filePath, AudioImportOptions? options = null)` | 179 | summary>导入单个音频文件。</summary> |
| `List<ImportedAudio> ImportBatch(IEnumerable<string> filePaths,` | 208 | summary>批量导入音频文件。</summary> |
| `static AudioFormat DetectFormat(string filePath)` | 253 | summary>根据文件头检测音频格式。</summary> |

### 源文件 `YamaEngine/Assets/Importers/FbxBinaryParser.cs`

该文件 778 行；下列 5 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.IO`, `System.IO.Compression`, `System.Text`

#### `YamaEngine.Assets.Importers.FbxBinaryNode`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/Importers/FbxBinaryParser.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / FBX 二进制文件解析后的节点树中的一个节点。 / 每个节点包含名称、属性列表、嵌套子节点列表。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 36 | summary>节点名称。</summary> |
| `List<FbxBinaryProperty> Properties = new()` | 39 | summary>属性列表。</summary> |
| `List<FbxBinaryNode> Children = new()` | 42 | summary>子节点列表。</summary> |
| `override string ToString()` | 44 |  |

#### `YamaEngine.Assets.Importers.FbxBinaryProperty`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/Importers/FbxBinaryParser.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / FBX 二进制节点的一个属性。包含类型标识和类型化的值。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `char TypeCode` | 57 | summary>属性类型字节标识。</summary> |
| `object? ScalarValue` | 60 | summary>标量值（char / short / int / long / float / double / string）。</summary> |
| `Array? ArrayValue` | 63 | summary>数组值（各种元素类型的数组）。</summary> |
| `bool IsArray` | 66 | summary>是否为数组属性。</summary> |
| `override string ToString()` | 68 |  |

#### `YamaEngine.Assets.Importers.FbxBinaryTypeCodes`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/Importers/FbxBinaryParser.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>FBX 二进制属性类型编码。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const char Byte    = 'B';  // byte (uint8)` | 82 |  |
| `const char Char    = 'C';  // char (int8 / bool)` | 83 |  |
| `const char Int16   = 'Y';  // 16-bit integer` | 84 |  |
| `const char Int32   = 'I';  // 32-bit integer` | 85 |  |
| `const char Int64   = 'L';  // 64-bit integer` | 86 |  |
| `const char Float   = 'F';  // 32-bit float` | 87 |  |
| `const char Double  = 'D';  // 64-bit double` | 88 |  |
| `const char String  = 'S';  // string (length-prefixed)` | 89 |  |
| `const char Raw     = 'R';  // raw binary` | 90 |  |
| `const char Bool    = 'Z';  // bool (2014+)` | 91 |  |
| `const char Int64_2 = 'l';  // 64-bit integer (lowercase L)` | 92 |  |
| `const char Float_2 = 'f';  // 32-bit float (lowercase F)` | 93 |  |
| `const char Double_2= 'd';  // 64-bit double (lowercase D)` | 94 |  |
| `const char ArrayStart = 'a'; // array start marker (internal)` | 95 |  |
| `const char ArrayInt32  = 'i';  // int32[]` | 98 |  |
| `const char ArrayInt64  = 'l';  // int64[]` | 99 |  |
| `const char ArrayFloat  = 'f';  // float32[]` | 100 |  |
| `const char ArrayDouble = 'd';  // float64[]` | 101 |  |
| `const char ArrayBool   = 'b';  // bool[]` | 102 |  |
| `const char ArrayByte   = 'B';  // byte[]` | 103 |  |
| `const char ArrayInt16  = 'y';  // int16[]` | 104 |  |

#### `YamaEngine.Assets.Importers.FbxBinaryParser`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/FbxBinaryParser.cs:115`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / FBX 二进制格式底层解析器。 / 端序无关的二进制数据读取、属性反序列化、节点树构建、CRC64 校验。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Version` | 128 | summary>FBX 版本号（从文件头读取）。</summary> |
| `List<FbxBinaryNode> RootNodes` | 131 | summary>根节点列表。Parse() 后填充。</summary> |
| `ulong FooterCrc64` | 134 | summary>文件末尾的 CRC64 校验值。</summary> |
| `FbxBinaryParser(string filePath)` | 137 | summary>构造解析器。</summary> |
| `void Parse()` | 143 | summary>打开并解析 FBX 二进制文件。</summary> |
| `static ulong ComputeCrc64(byte[] data)` | 666 | summary> |
| `static bool IsBinaryFbx(string filePath)` | 701 | summary> |
| `static int ReadVersion(string filePath)` | 721 | summary> |
| `void Dispose()` | 729 |  |

#### `YamaEngine.Assets.Importers.XzStream`

- 类别：`internal class`
- 声明位置：`YamaEngine/Assets/Importers/FbxBinaryParser.cs:746`
- 继承/泛型尾缀：`: Stream`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `XzStream(Stream inner)` | 751 |  |
| `override bool CanRead` | 753 |  |
| `override bool CanSeek` | 754 |  |
| `override bool CanWrite` | 755 |  |
| `override long Length` | 756 |  |
| `override long Position` | 757 |  |
| `override int Read(byte[] buffer, int offset, int count)` | 759 |  |
| `override void Flush()` | 766 |  |
| `override long Seek(long offset, SeekOrigin origin)` | 767 |  |
| `override void SetLength(long value)` | 768 |  |
| `override void Write(byte[] buffer, int offset, int count)` | 769 |  |
| `override void Dispose(bool disposing)` | 771 |  |

### 源文件 `YamaEngine/Assets/Importers/FbxImporter.cs`

该文件 1594 行；下列 2 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Numerics`, `System.Text`

#### `YamaEngine.Assets.Importers.FbxImporter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/FbxImporter.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：73
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 纯 C# FBX 解析器。支持 ASCII FBX（FBX 2010-2020）和二进制 FBX（FBX 2014+）。 / 输出为 InterchangeScene 统一格式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeScene? Scene` | 34 | summary>解析产出的统一场景格式。</summary> |
| `FbxImporter(string filePath)` | 37 | summary>构造 FBX 导入器。</summary> |
| `InterchangeScene Import()` | 43 | summary>执行导入。检测格式、解析、输出 InterchangeScene。</summary> |
| `string Name = string.Empty` | 149 |  |
| `List<object> Properties = new()` | 150 |  |
| `List<FbxNode> Children = new()` | 151 |  |
| `FbxNode? FindChild(string name)` | 153 |  |
| `List<FbxNode> FindChildren(string name)` | 161 |  |
| `T? GetProperty<T>(int index) where T : class` | 170 |  |
| `T GetPropertyValue<T>(int index, T defaultValue = default!)` | 176 |  |
| `FbxTokenType Type` | 224 |  |
| `string Text` | 225 |  |
| `double NumberValue` | 226 |  |
| `FbxAsciiLexer(string text)` | 235 |  |
| `List<FbxToken> Tokenize()` | 237 |  |
| `FbxAsciiParser(List<FbxToken> tokens)` | 354 |  |
| `List<FbxNode> Parse()` | 356 |  |
| `long Id` | 535 |  |
| `string Name` | 536 |  |
| `float[] Vertices` | 537 |  |
| `int[] PolygonVertexIndex` | 538 |  |
| `float[] Normals` | 539 |  |
| `float[] UVs` | 540 |  |
| `float[] Tangents` | 541 |  |
| `float[] Colors` | 542 |  |
| `int NormalMappingMode` | 544 |  |
| `int UVMappingMode` | 545 |  |
| `int MaterialMappingMode` | 546 |  |
| `int[] MaterialIndices` | 548 |  |
| `long Id` | 553 |  |
| `string Name` | 554 |  |
| `string ShadingModel` | 555 |  |
| `float[] Diffuse` | 557 |  |
| `float[] Emissive` | 558 |  |
| `float[] Specular` | 559 |  |
| `float[] Ambient` | 560 |  |
| `float Shininess` | 561 |  |
| `float Transparency` | 562 |  |
| `float[] NormalMap` | 563 |  |
| `long Id` | 568 |  |
| `string Name` | 569 |  |
| `long? ParentId` | 570 |  |
| `double[] Translation` | 571 |  |
| `double[] Rotation` | 572 |  |
| `double[] Scale` | 573 |  |
| `double[] RotationOffset` | 574 |  |
| `double[] RotationPivot` | 575 |  |
| `double[] ScalingOffset` | 576 |  |
| `double[] ScalingPivot` | 577 |  |
| `long? AttributeId` | 578 |  |
| `long Id` | 583 |  |
| `string Name` | 584 |  |
| `long? LinkId;       // 骨骼节点 ID` | 585 |  |
| `long? SkinId;       // 所属蒙皮 ID` | 586 |  |
| `double[] Transform; // 变换矩阵 (16 doubles)` | 587 |  |
| `double[] TransformLink; // 绑定矩阵 (16 doubles)` | 588 |  |
| `List<int> Indices = new()` | 589 |  |
| `List<double> Weights = new()` | 590 |  |
| `FbxClusterData()` | 591 |  |
| `long Id` | 596 |  |
| `string Name` | 597 |  |
| `long? GeometryId; // 蒙皮的网格 ID` | 598 |  |
| `List<long> ClusterIds = new()` | 599 |  |
| `FbxSkinData()` | 600 |  |
| `long Id` | 605 |  |
| `string Name` | 606 |  |
| `bool IsBindPose` | 607 |  |
| `List<(long NodeId, double[] Matrix)> PoseNodes = new()` | 608 |  |
| `FbxPoseData()` | 609 |  |
| `long Id` | 614 |  |
| `string Name` | 615 |  |
| `float[] KeyTimes` | 616 |  |
| `float[] KeyValues` | 617 |  |

#### `YamaEngine.Assets.Importers.FbxImporterFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/Importers/FbxImporter.cs:1585`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>FBX 导入器的便捷静态入口。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static InterchangeScene Import(string filePath)` | 1588 | summary>导入 FBX 文件。</summary> |

### 源文件 `YamaEngine/Assets/Importers/InterchangeScene.cs`

该文件 533 行；下列 9 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Assets.Importers.InterchangeScene`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/InterchangeScene.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 统一中间场景格式。FBX 和 USD 解析器的共同输出目标。 / 场景结构为节点树（InterchangeNode），每个节点可挂载网格 / 材质 / 骨骼引用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 31 | summary>场景名称（通常为文件名无扩展名）。</summary> |
| `string SourceFilePath = string.Empty` | 34 | summary>源文件路径。</summary> |
| `string SourceFormat = string.Empty` | 37 | summary>源文件格式标识（"FBX" / "USD"）。</summary> |
| `List<InterchangeNode> RootNodes = new()` | 40 | summary>根节点列表（场景层级树的顶层）。</summary> |
| `List<InterchangeMesh> Meshes = new()` | 43 | summary>扁平网格列表（场景中所有网格）。</summary> |
| `List<InterchangeMaterial> Materials = new()` | 46 | summary>扁平材质列表（场景中所有材质）。</summary> |
| `List<InterchangeBone> Bones = new()` | 49 | summary>扁平骨骼列表（场景中所有骨骼）。</summary> |
| `List<InterchangeAnimationClip> AnimationClips = new()` | 52 | summary>动画剪辑列表。</summary> |
| `List<string> ImportMessages = new()` | 55 | summary>导入过程中记录的警告 / 错误消息。</summary> |
| `Dictionary<string, InterchangeNode> Nodes` | 60 | summary>节点索引表（名称 → 节点），按需从根节点树构建。</summary> |

#### `YamaEngine.Assets.Importers.InterchangeNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/InterchangeScene.cs:88`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 场景层级节点。包含名称、变换矩阵、子节点、以及网格/材质/骨骼引用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 91 | summary>节点名称。</summary> |
| `Matrix4x4 LocalTransform = Matrix4x4.Identity` | 94 | summary>局部变换矩阵（相对于父节点）。</summary> |
| `Vector3 Translation` | 97 | summary>平移（从 LocalTransform 分解得到，方便访问）。</summary> |
| `Quaternion Rotation` | 100 | summary>旋转四元数（从 LocalTransform 分解得到）。</summary> |
| `Vector3 Scale` | 110 | summary>缩放（从 LocalTransform 分解得到）。</summary> |
| `List<InterchangeNode> Children = new()` | 120 | summary>子节点列表。</summary> |
| `int MeshIndex = -1` | 123 | summary>引用的网格索引（-1 表示无网格）。</summary> |
| `List<int> MaterialIndices = new()` | 126 | summary>引用的材质索引列表（按子网格 / 面组顺序）。</summary> |
| `int BoneIndex = -1` | 129 | summary>引用的骨骼索引（-1 表示无蒙皮）。</summary> |
| `Dictionary<string, string> Metadata = new(StringComparer.Ordinal)` | 132 | summary>元数据字典（格式特定附加信息）。</summary> |
| `bool IsTransformNode` | 135 | summary>是否为纯变换节点（无网格 / 材质 / 骨骼引用）。</summary> |

#### `YamaEngine.Assets.Importers.InterchangeMesh`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/InterchangeScene.cs:145`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 网格：包含几何数据（顶点 / 索引 / UV / 法线 / 切线 / 颜色 / 骨骼权重）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 148 | summary>网格名称。</summary> |
| `string NodeId = string.Empty` | 151 | summary>所属节点名称（对应 <see cref="InterchangeNode.Name"/>，用于应用节点变换）。</summary> |
| `List<Vector3> Vertices = new()` | 154 | summary>顶点位置数组。</summary> |
| `List<int> Indices = new()` | 157 | summary>三角形索引数组（每 3 个一组构成一个三角形）。</summary> |
| `List<Vector3> Normals = new()` | 160 | summary>法线数组（与顶点一一对应）。</summary> |
| `List<Vector2> UV0 = new()` | 163 | summary>UV 通道 0 数组（与顶点一一对应）。</summary> |
| `List<Vector4> Tangents = new()` | 166 | summary>切线数组（与顶点一一对应，w 分量表示副法线方向）。</summary> |
| `List<Vector4> Colors = new()` | 169 | summary>顶点颜色数组（与顶点一一对应）。</summary> |
| `List<InterchangeVertexWeight> BoneWeights = new()` | 172 | summary>骨骼权重数组（与顶点一一对应）。</summary> |
| `List<int> MaterialIndices = new()` | 175 | summary>使用该网格的材质索引列表（按子网格顺序）。</summary> |
| `int TriangleCount` | 178 | summary>三角形数量。</summary> |
| `Dictionary<string, string> Metadata = new(StringComparer.Ordinal)` | 181 | summary>元数据字典（格式特定附加信息）。</summary> |

#### `YamaEngine.Assets.Importers.InterchangeVertexWeight`

- 类别：`public struct`
- 声明位置：`YamaEngine/Assets/Importers/InterchangeScene.cs:191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 单顶点的骨骼权重。最多支持 4 根骨骼影响。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BoneIndex0; public int BoneIndex1; public int BoneIndex2; public int BoneIndex3` | 194 | summary>骨骼索引（在 InterchangeScene.Bones 中的索引）。</summary> |
| `float Weight0; public float Weight1; public float Weight2; public float Weight3` | 197 | summary>对应骨骼的权重（应归一化到 [0,1] 且和为 1）。</summary> |
| `int Influences` | 200 | summary>有效骨骼数量（0~4）。</summary> |
| `InterchangeVertexWeight(int b0, float w0)` | 213 |  |
| `InterchangeVertexWeight(int b0, float w0, int b1, float w1)` | 214 |  |
| `InterchangeVertexWeight(int b0, float w0, int b1, float w1, int b2, float w2)` | 216 |  |
| `InterchangeVertexWeight(int b0, float w0, int b1, float w1, int b2, float w2, int b3, float w3)` | 218 |  |
| `InterchangeVertexWeight Normalize()` | 222 | summary>归一化权重（确保权重和为 1）。</summary> |

#### `YamaEngine.Assets.Importers.InterchangeMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/InterchangeScene.cs:242`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / PBR 材质：包含漫反射/法线/粗糙度/金属度/自发光贴图路径。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 245 | summary>材质名称。</summary> |
| `Vector3 DiffuseColor = Vector3.One` | 248 | summary>漫反射颜色（线性 RGB）。</summary> |
| `Vector3 EmissiveColor = Vector3.Zero` | 251 | summary>自发光颜色（线性 RGB）。</summary> |
| `float EmissiveIntensity = 0f` | 254 | summary>自发光强度。</summary> |
| `float Roughness = 0.5f` | 257 | summary>粗糙度 [0,1]。</summary> |
| `float Metallic = 0f` | 260 | summary>金属度 [0,1]。</summary> |
| `float Opacity = 1f` | 263 | summary>不透明度 [0,1]（1=不透明）。</summary> |
| `bool DoubleSided = false` | 266 | summary>是否双面渲染。</summary> |
| `string DiffuseTexturePath = string.Empty` | 269 | summary>漫反射贴图路径（可为空）。</summary> |
| `string NormalTexturePath = string.Empty` | 272 | summary>法线贴图路径（可为空）。</summary> |
| `string RoughnessTexturePath = string.Empty` | 275 | summary>粗糙度贴图路径（可为空）。</summary> |
| `string MetallicTexturePath = string.Empty` | 278 | summary>金属度贴图路径（可为空）。</summary> |
| `string EmissiveTexturePath = string.Empty` | 281 | summary>自发光贴图路径（可为空）。</summary> |
| `string OcclusionTexturePath = string.Empty` | 284 | summary>环境光遮蔽贴图路径（可为空）。</summary> |
| `Dictionary<string, string> ExtraTextureSlots = new(StringComparer.Ordinal)` | 287 | summary>额外纹理槽位键值对。</summary> |
| `string ShadingModel = "PBR"` | 290 | summary>着色模型（"Phong" / "Lambert" / "PBR" / "Standard"）。</summary> |

#### `YamaEngine.Assets.Importers.InterchangeBone`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/InterchangeScene.cs:300`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 单根骨骼：名称、父级、绑定姿势矩阵。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 303 | summary>骨骼名称。</summary> |
| `string ParentName = string.Empty` | 306 | summary>父骨骼名称（根骨骼为空）。</summary> |
| `int ParentIndex = -1` | 309 | summary>父骨骼索引（-1 表示根骨骼）。</summary> |
| `Vector3 LocalPosition` | 312 | summary>绑定姿势位置（局部空间）。</summary> |
| `Quaternion LocalRotation = Quaternion.Identity` | 314 | summary>绑定姿势旋转（局部空间）。</summary> |
| `Vector3 LocalScale = Vector3.One` | 316 | summary>绑定姿势缩放（局部空间）。</summary> |
| `Matrix4x4 BindPoseLocal = Matrix4x4.Identity` | 319 | summary>绑定姿势矩阵（局部空间，相对于父骨骼）。</summary> |
| `Matrix4x4 InverseBindPose = Matrix4x4.Identity` | 322 | summary>绑定姿势的逆矩阵（世界空间），用于蒙皮计算。</summary> |

#### `YamaEngine.Assets.Importers.InterchangeAnimationClip`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/InterchangeScene.cs:332`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 动画剪辑：包含名称、时长、帧率以及骨骼动画通道列表。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 335 | summary>动画剪辑名称。</summary> |
| `float Duration` | 338 | summary>动画时长（秒）。</summary> |
| `float FrameRate = 30f` | 341 | summary>帧率（帧 / 秒）。</summary> |
| `List<InterchangeBoneTrack> BoneTracks = new()` | 344 | summary>骨骼轨道列表。</summary> |
| `Dictionary<string, string> Metadata = new(StringComparer.Ordinal)` | 347 | summary>元数据字典（格式特定附加信息，如根运动骨骼、循环标记等）。</summary> |

#### `YamaEngine.Assets.Importers.InterchangeBoneTrack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/InterchangeScene.cs:357`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 单根骨骼的动画轨道：包含位置 / 旋转 / 缩放关键帧序列。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string BoneName = string.Empty` | 360 | summary>目标骨骼名称。</summary> |
| `List<(float Time, Vector3 Value)> PositionKeys = new()` | 363 | summary>位置关键帧（时间秒, 位移向量）。</summary> |
| `List<(float Time, Quaternion Value)> RotationKeys = new()` | 366 | summary>旋转关键帧（时间秒, 四元数）。</summary> |
| `List<(float Time, Vector3 Value)> ScaleKeys = new()` | 369 | summary>缩放关键帧（时间秒, 缩放向量）。</summary> |

#### `YamaEngine.Assets.Importers.InterchangeSceneBridge`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/Importers/InterchangeScene.cs:383`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 桥接器：将 InterchangeScene 转换为 InterchangeBaseNodeContainer（IR 节点树）。 / 转换后可通过 InterchangeJobManager 的管线 / 工厂系统进一步处理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static InterchangeBaseNodeContainer ToNodeContainer(InterchangeScene scene)` | 390 | summary> |

### 源文件 `YamaEngine/Assets/Importers/MeshSimplifier.cs`

该文件 603 行；下列 4 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.Assets.Importers.LODLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/MeshSimplifier.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>LOD 级别。</summary>

#### `YamaEngine.Assets.Importers.SimplificationConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/MeshSimplifier.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>网格简化配置参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TargetRatio = 0.5f` | 50 | summary>目标三角形数比例（0~1，1=不简化）。</summary> |
| `int? TargetTriangleCount` | 53 | summary>目标三角形绝对数量（优先级高于 TargetRatio）。</summary> |
| `float UVWeight = 1.0f` | 56 | summary>UV 权重（越大 UV 保持越好，默认 1.0）。</summary> |
| `float NormalWeight = 1.0f` | 59 | summary>法线权重（越大法线保持越好，默认 1.0）。</summary> |
| `bool ProtectBoundary = true` | 62 | summary>边界边保护（保持开放边不折叠，默认 true）。</summary> |
| `double MaxCost = 1e10` | 65 | summary>最大折叠代价（超过此值的边不折叠，默认 1e10）。</summary> |
| `Action<float, string>? ProgressCallback` | 68 | summary>进度回调。</summary> |

#### `YamaEngine.Assets.Importers.MeshSimplifier`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/MeshSimplifier.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 基于 Quadric Error Metric 的网格简化器。 / 接收 InterchangeMesh 输入，输出简化后的 InterchangeMesh。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double A2, B2, C2;  // x², y², z²` | 88 |  |
| `double AB, AC, BC;  // xy, xz, yz` | 89 |  |
| `double AD, BD, CD;  // x, y, z` | 90 |  |
| `double D2;          // 常数项` | 91 |  |
| `static Quadric FromPlane(Vector3 p, Vector3 n)` | 93 |  |
| `static Quadric operator +(Quadric a, Quadric b)` | 108 |  |
| `double Evaluate(Vector3 v)` | 117 | summary>计算向量 v 在二次型下的误差值。</summary> |
| `int V0, V1; // 顶点索引（V0 折叠到 V1）` | 130 |  |
| `double Cost` | 131 |  |
| `Vector3 OptimalPosition` | 132 |  |
| `InterchangeMesh Simplify(InterchangeMesh inputMesh, int targetTriangleCount,` | 160 | summary> |
| `InterchangeMesh Simplify(InterchangeMesh inputMesh, float ratio,` | 213 | summary> |
| `List<InterchangeMesh> GenerateLODChain(InterchangeMesh inputMesh,` | 226 | summary> |

#### `YamaEngine.Assets.Importers.MeshSimplifierFactory`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/Importers/MeshSimplifier.cs:578`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>网格简化的静态便捷 API。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static InterchangeMesh Simplify(InterchangeMesh mesh, int targetTriangleCount,` | 583 | summary>简化网格到指定三角形数。</summary> |
| `static InterchangeMesh Simplify(InterchangeMesh mesh, float ratio,` | 590 | summary>简化网格到指定比例。</summary> |
| `static List<InterchangeMesh> GenerateLODChain(InterchangeMesh mesh,` | 597 | summary>生成 LOD 链。</summary> |

### 源文件 `YamaEngine/Assets/Importers/OBJImporter.cs`

该文件 878 行；下列 4 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Numerics`, `System.Text`

#### `YamaEngine.Assets.Importers.ObjImportOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/OBJImporter.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>OBJ 导入选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Scale = 1.0f` | 36 | summary>全局缩放比例。</summary> |
| `bool FlipYAxis = false` | 39 | summary>是否翻转 Y 轴（OBJ 默认 Y 朝上）。</summary> |
| `bool FlipZAxis = false` | 42 | summary>是否翻转 Z 轴（OBJ 右手 → 引擎左手）。</summary> |
| `bool GenerateNormals = true` | 45 | summary>缺少法线时是否自动计算。</summary> |
| `bool GenerateTangents = true` | 48 | summary>是否生成切线。</summary> |
| `bool MergeSameMaterial = true` | 51 | summary>是否合并使用相同材质的网格。</summary> |
| `bool UseSmoothGroups = true` | 54 | summary>是否使用平滑组计算法线。</summary> |
| `bool SplitByObject = false` | 57 | summary>是否导入为独立对象（按 o 标签分割）。</summary> |
| `bool SplitByGroup = false` | 60 | summary>是否导入为独立组（按 g 标签分割）。</summary> |

#### `YamaEngine.Assets.Importers.ObjFace`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Assets/Importers/OBJImporter.cs:74`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>OBJ 面（多边形）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int[] PositionIndices` | 76 |  |
| `int[] TexCoordIndices` | 77 |  |
| `int[] NormalIndices` | 78 |  |
| `int MaterialIndex` | 79 |  |
| `int SmoothGroup` | 80 |  |
| `bool HasTexCoords` | 82 |  |
| `bool HasNormals` | 83 |  |

#### `YamaEngine.Assets.Importers.OBJImporter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/OBJImporter.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / Wavefront OBJ 导入器。支持 .obj + .mtl 格式。 / 输出为 InterchangeScene 统一格式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeScene? Scene` | 141 | summary>解析产出的统一场景格式。</summary> |
| `OBJImporter(string filePath)` | 144 | summary>构造 OBJ 导入器。</summary> |
| `InterchangeScene Import(ObjImportOptions? options = null)` | 150 | summary>使用选项执行导入。</summary> |

#### `YamaEngine.Assets.Importers.OBJImporterAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/OBJImporter.cs:866`
- 继承/泛型尾缀：`: IAssetImporter`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>OBJ 导入器适配器（用于 AssetImportManager 注册）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IEnumerable<string> SupportedExtensions` | 869 | summary>支持的扩展名。</summary> |
| `InterchangeScene Import(string filePath)` | 872 | summary>导入 OBJ 文件。</summary> |

### 源文件 `YamaEngine/Assets/Importers/PLYImporter.cs`

该文件 949 行；下列 9 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Numerics`, `System.Text`

#### `YamaEngine.Assets.Importers.PlyImportOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/PLYImporter.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>PLY 导入选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Scale = 1.0f` | 34 | summary>全局缩放比例。</summary> |
| `bool ImportColors = true` | 37 | summary>是否导入顶点颜色。</summary> |
| `bool ImportNormals = true` | 40 | summary>是否导入法线。</summary> |
| `bool ImportUVs = true` | 43 | summary>是否导入 UV 坐标。</summary> |
| `bool GenerateNormals = true` | 46 | summary>缺少法线时是否自动计算。</summary> |
| `float ColorScale = 1f / 255f` | 49 | summary>颜色缩放因子（8 位颜色通常为 1/255）。</summary> |

#### `YamaEngine.Assets.Importers.PlyFormat`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Assets/Importers/PLYImporter.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>PLY 格式类型。</summary>

#### `YamaEngine.Assets.Importers.PlyDataType`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Assets/Importers/PLYImporter.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>PLY 属性数据类型。</summary>

#### `YamaEngine.Assets.Importers.PlyProperty`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/PLYImporter.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>PLY 属性定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 85 |  |
| `PlyDataType Type` | 86 |  |
| `PlyDataType ListCountType` | 88 |  |
| `PlyDataType ListElementType` | 89 |  |
| `bool IsList` | 90 |  |

#### `YamaEngine.Assets.Importers.PlyElement`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/PLYImporter.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>PLY 元素定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 96 |  |
| `int Count` | 97 |  |
| `List<PlyProperty> Properties = new()` | 98 |  |

#### `YamaEngine.Assets.Importers.PlyVertex`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Assets/Importers/PLYImporter.cs:102`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>PLY 顶点数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 104 |  |
| `Vector3 Normal` | 105 |  |
| `Vector2 UV` | 106 |  |
| `Vector4 Color` | 107 |  |
| `bool HasPosition` | 108 |  |
| `bool HasNormal` | 109 |  |
| `bool HasUV` | 110 |  |
| `bool HasColor` | 111 |  |

#### `YamaEngine.Assets.Importers.PlyFace`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Assets/Importers/PLYImporter.cs:115`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>PLY 面数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int[] Indices` | 117 |  |

#### `YamaEngine.Assets.Importers.PLYImporter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/PLYImporter.cs:128`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / PLY 多边形文件格式导入器。支持 ASCII 和 Binary（小端/大端）格式。 / 输出为 InterchangeScene 统一格式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeScene? Scene` | 144 | summary>解析产出的统一场景格式。</summary> |
| `PLYImporter(string filePath)` | 147 | summary>构造 PLY 导入器。</summary> |
| `InterchangeScene Import(PlyImportOptions? options = null)` | 153 | summary>使用选项执行导入。</summary> |

#### `YamaEngine.Assets.Importers.PLYImporterAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/PLYImporter.cs:937`
- 继承/泛型尾缀：`: IAssetImporter`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>PLY 导入器适配器（用于 AssetImportManager 注册）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IEnumerable<string> SupportedExtensions` | 940 | summary>支持的扩展名。</summary> |
| `InterchangeScene Import(string filePath)` | 943 | summary>导入 PLY 文件。</summary> |

### 源文件 `YamaEngine/Assets/Importers/STLImporter.cs`

该文件 619 行；下列 7 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Numerics`, `System.Text`

#### `YamaEngine.Assets.Importers.StlImportOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/STLImporter.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>STL 导入选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Scale = 1.0f` | 30 | summary>全局缩放比例。</summary> |
| `bool MergeDuplicateVertices = true` | 33 | summary>是否合并重复顶点（位置相同的顶点合并为一个）。</summary> |
| `bool RecalculateNormals = false` | 36 | summary>是否从面法线计算顶点法线（而非使用面法线）。</summary> |
| `bool GenerateUVs = false` | 39 | summary>是否生成 UV 坐标（球面映射 / 盒形映射）。</summary> |
| `StlUVGenerationMode UVMode = StlUVGenerationMode.BoxProjection` | 42 | summary>UV 生成方式。</summary> |
| `StlUnitType SourceUnit = StlUnitType.Millimeter` | 45 | summary>单位转换。</summary> |
| `StlUnitType TargetUnit = StlUnitType.Meter` | 48 | summary>目标单位。</summary> |

#### `YamaEngine.Assets.Importers.StlUVGenerationMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/STLImporter.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>STL UV 生成模式。</summary>

#### `YamaEngine.Assets.Importers.StlUnitType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/STLImporter.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>STL 单位类型。</summary>

#### `YamaEngine.Assets.Importers.StlTriangle`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Assets/Importers/STLImporter.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Normal` | 78 |  |
| `Vector3 V0` | 79 |  |
| `Vector3 V1` | 80 |  |
| `Vector3 V2` | 81 |  |
| `ushort Attribute` | 82 |  |

#### `YamaEngine.Assets.Importers.STLImporter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/STLImporter.cs:93`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / STL 导入器。支持 ASCII (.stl) 和 Binary (.stl) 格式。 / 输出为 InterchangeScene 统一格式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeScene? Scene` | 100 | summary>解析产出的统一场景格式。</summary> |
| `STLImporter(string filePath)` | 103 | summary>构造 STL 导入器。</summary> |
| `InterchangeScene Import(StlImportOptions? options = null)` | 109 | summary>使用选项执行导入。</summary> |

#### `YamaEngine.Assets.Importers.Vector3EqualityComparer`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/STLImporter.cs:581`
- 继承/泛型尾缀：`: IEqualityComparer<Vector3>`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>Vector3 相等比较器（浮点容差）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Equals(Vector3 a, Vector3 b)` | 585 |  |
| `int GetHashCode(Vector3 v)` | 592 |  |

#### `YamaEngine.Assets.Importers.STLImporterAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/STLImporter.cs:607`
- 继承/泛型尾缀：`: IAssetImporter`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>STL 导入器适配器（用于 AssetImportManager 注册）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IEnumerable<string> SupportedExtensions` | 610 | summary>支持的扩展名。</summary> |
| `InterchangeScene Import(string filePath)` | 613 | summary>导入 STL 文件。</summary> |

### 源文件 `YamaEngine/Assets/Importers/TextureImporter.cs`

该文件 1933 行；下列 10 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Threading`, `System.Threading.Tasks`

#### `YamaEngine.Assets.Importers.ImportedTexture`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/TextureImporter.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>导入后的纹理数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 46 | summary>纹理名称。</summary> |
| `string SourcePath = string.Empty` | 49 | summary>源文件路径。</summary> |
| `string SourceFormat = string.Empty` | 52 | summary>源格式。</summary> |
| `int Width` | 55 | summary>宽度（像素）。</summary> |
| `int Height` | 58 | summary>高度（像素）。</summary> |
| `byte[]? PixelData` | 61 | summary>原始像素数据（RGBA, 每通道 8 位或 16 位）。</summary> |
| `int BitsPerChannel = 8` | 64 | summary>每通道位深（8/16/32）。</summary> |
| `int Channels = 4` | 67 | summary>通道数（1=灰度, 2=灰度+Alpha, 3=RGB, 4=RGBA）。</summary> |
| `bool IsHDR = false` | 70 | summary>是否为 HDR（高动态范围）纹理。</summary> |
| `float[]? HDRPixelData` | 73 | summary>HDR 浮点数据（当 IsHDR 为 true 时使用）。</summary> |
| `bool HasAlpha = false` | 76 | summary>是否包含 Alpha 通道。</summary> |
| `bool HasMipmaps = false` | 79 | summary>是否有 MipMap 链。</summary> |
| `List<byte[]> Mipmaps = new()` | 82 | summary>MipMap 数据列表。</summary> |
| `bool IsCubemap = false` | 85 | summary>是否为 Cubemap。</summary> |
| `bool IsAnimated = false` | 88 | summary>是否为动画纹理（GIF）。</summary> |
| `List<ImportedTexture> AnimationFrames = new()` | 91 | summary>动画帧列表。</summary> |
| `int FrameDelay = 100` | 94 | summary>动画帧延迟（毫秒）。</summary> |
| `List<string> Messages = new()` | 97 | summary>导入信息消息。</summary> |

#### `YamaEngine.Assets.Importers.TextureImportOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/TextureImporter.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>纹理导入选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TextureColorSpace ColorSpace = TextureColorSpace.sRGB` | 108 | summary>颜色空间类型。</summary> |
| `TextureType TextureType = TextureType.Default` | 111 | summary>纹理类型。</summary> |
| `bool GenerateMipmaps = true` | 114 | summary>是否生成 Mipmap。</summary> |
| `MipmapFilter MipmapFilter = MipmapFilter.Box` | 117 | summary>Mipmap 过滤器。</summary> |
| `int MaxSize = 0` | 120 | summary>最大纹理尺寸（0=不限制）。</summary> |
| `bool PowerOfTwo = false` | 123 | summary>是否对齐到 2 的幂次。</summary> |
| `TextureResizeMode ResizeMode = TextureResizeMode.Scale` | 126 | summary>尺寸调整模式。</summary> |
| `TextureCompression Compression = TextureCompression.Auto` | 129 | summary>压缩格式。</summary> |
| `AlphaHandling AlphaHandling = AlphaHandling.Premultiplied` | 132 | summary>Alpha 处理模式。</summary> |
| `bool GenerateThumbnail = false` | 135 | summary>是否生成缩略图。</summary> |
| `int ThumbnailSize = 128` | 138 | summary>缩略图最大尺寸。</summary> |
| `bool KeepPSDLayers = false` | 141 | summary>是否保留 PSD 图层（不合并）。</summary> |
| `int PSDLayerIndex = -1` | 144 | summary>PSD 导出层索引（-1=合并所有层）。</summary> |

#### `YamaEngine.Assets.Importers.TextureColorSpace`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/TextureImporter.cs:148`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>纹理颜色空间。</summary>

#### `YamaEngine.Assets.Importers.TextureType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/TextureImporter.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>纹理类型。</summary>

#### `YamaEngine.Assets.Importers.MipmapFilter`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/TextureImporter.cs:167`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>Mipmap 生成过滤器类型。</summary>

#### `YamaEngine.Assets.Importers.TextureResizeMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/TextureImporter.cs:177`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>纹理尺寸调整模式。</summary>

#### `YamaEngine.Assets.Importers.TextureCompression`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/TextureImporter.cs:186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>纹理压缩格式。</summary>

#### `YamaEngine.Assets.Importers.AlphaHandling`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/TextureImporter.cs:202`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>Alpha 处理模式。</summary>

#### `YamaEngine.Assets.Importers.ImageFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/TextureImporter.cs:215`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>图像格式枚举。</summary>

#### `YamaEngine.Assets.Importers.TextureImporter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/TextureImporter.cs:239`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 纹理导入器。支持多种图像格式的导入与处理。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ImportedTexture Import(string filePath, TextureImportOptions? options = null)` | 256 | summary>导入单个纹理文件。</summary> |
| `List<ImportedTexture> ImportBatch(IEnumerable<string> filePaths,` | 291 | summary>批量导入纹理文件。</summary> |
| `static ImageFormat DetectFormat(string filePath)` | 337 | summary>根据文件头检测图像格式。</summary> |

### 源文件 `YamaEngine/Assets/Importers/UsdCrateParser.cs`

该文件 716 行；下列 8 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.IO`, `System.Text`

#### `YamaEngine.Assets.Importers.UsdCrateHeader`

- 类别：`public struct`
- 声明位置：`YamaEngine/Assets/Importers/UsdCrateParser.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>USD Crate 文件头信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Magic` | 31 | summary>Magic number (8 bytes): "PXR-USDC"</summary> |
| `int Version` | 33 | summary>版本号（小端 int32）。</summary> |
| `long TocOffset` | 35 | summary>分区表偏移（小端 int64）。</summary> |

#### `YamaEngine.Assets.Importers.UsdCrateSectionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/Importers/UsdCrateParser.cs:43`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>Crate 分区类型。</summary>

#### `YamaEngine.Assets.Importers.UsdCrateSection`

- 类别：`public struct`
- 声明位置：`YamaEngine/Assets/Importers/UsdCrateParser.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>Crate 分区索引条目。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UsdCrateSectionType Type` | 62 | summary>分区类型。</summary> |
| `long Offset` | 64 | summary>分区数据起始偏移（文件内绝对位置）。</summary> |
| `long Size` | 66 | summary>分区数据大小（字节）。</summary> |

#### `YamaEngine.Assets.Importers.UsdCrateData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/UsdCrateParser.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / USD Crate 解析后的扁平数据表。 / 包含路径、Token、字符串、字段、Spec 的反序列化结果。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UsdCrateHeader Header` | 80 | summary>文件头信息。</summary> |
| `List<string> Paths = new()` | 83 | summary>路径表（每个路径对应一个 Prim 或属性的分层路径）。</summary> |
| `List<string> Tokens = new()` | 86 | summary>Token 表（重复使用的标识符字符串）。</summary> |
| `List<string> Strings = new()` | 89 | summary>字符串表（长字符串数据）。</summary> |
| `List<UsdCrateField> Fields = new()` | 92 | summary>字段条目（字段名 -> 值列表）。</summary> |
| `List<UsdCrateSpec> Specs = new()` | 95 | summary>Spec 表格（每个 Spec = 一个 Prim 或属性定义）。</summary> |
| `List<UsdCrateFieldIndex> FieldIndices = new()` | 98 | summary>字段索引（Spec -> Fields 的映射关系）。</summary> |

#### `YamaEngine.Assets.Importers.UsdCrateField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/UsdCrateParser.cs:102`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>Crate 字段：一个命名的数据值。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NameTokenIndex` | 105 | summary>字段名（Token 表中的索引）。</summary> |
| `string ValueType = "unknown"` | 108 | summary>字段值类型。</summary> |
| `object? Value` | 111 | summary>字段值（反序列化后的 .NET 对象）。</summary> |
| `override string ToString()` | 113 |  |

#### `YamaEngine.Assets.Importers.UsdCrateSpec`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/UsdCrateParser.cs:117`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>Crate Spec：一个 Prim 或属性定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SpecType` | 120 | summary>Spec 类型标识。</summary> |
| `int PathIndex` | 123 | summary>路径表中的索引。</summary> |
| `List<int> FieldIndices = new()` | 126 | summary>关联的字段索引列表。</summary> |

#### `YamaEngine.Assets.Importers.UsdCrateFieldIndex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Assets/Importers/UsdCrateParser.cs:130`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>字段索引条目（Spec -> Fields 映射）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SpecIndex` | 133 | summary>Spec 索引（在 Specs 列表中的位置）。</summary> |
| `int FieldIndex` | 135 | summary>字段索引（在 Fields 列表中的位置）。</summary> |

#### `YamaEngine.Assets.Importers.UsdCrateParser`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/UsdCrateParser.cs:146`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / USD Crate 二进制格式解析器（简化版）。 / 读取 .usdc 文件并提取路径、Token、字段和 Spec 数据。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `UsdCrateData Data` | 154 | summary>解析后的 Crate 数据。</summary> |
| `UsdCrateParser(string filePath)` | 157 | summary>构造解析器。</summary> |
| `void Parse()` | 163 | summary>打开并解析 USD Crate 文件。</summary> |
| `static bool IsUsdCrate(string filePath)` | 689 | summary> |
| `void Dispose()` | 706 |  |

### 源文件 `YamaEngine/Assets/Importers/UsdImporter.cs`

该文件 1654 行；下列 8 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Numerics`, `System.Text`

#### `YamaEngine.Assets.Importers.UsdImporter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/UsdImporter.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 基础 USD 导入器。支持 .usda (ASCII) 和 .usdc (Crate 二进制) 格式。 / 提供基本的网格 / 材质 / 变换导入功能。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeScene Scene` | 45 | summary>解析产出的统一场景格式。</summary> |
| `UsdImporter(string filePath)` | 48 | summary>构造 USD 导入器。</summary> |
| `InterchangeScene Import()` | 60 | summary>执行导入。</summary> |

#### `YamaEngine.Assets.Importers.UsdAdvancedImportOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/UsdImporter.cs:247`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>USD 高级导入选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Scale = 1.0f` | 250 | summary>全局缩放比例。</summary> |
| `bool ConvertToLeftHanded = true` | 253 | summary>是否将右手坐标系转换为左手坐标系。</summary> |
| `bool ImportMaterials = true` | 256 | summary>是否导入材质。</summary> |
| `bool ImportCameras = true` | 259 | summary>是否导入相机。</summary> |
| `bool ImportLights = true` | 262 | summary>是否导入灯光。</summary> |
| `bool ImportSkeletons = true` | 265 | summary>是否导入骨骼动画。</summary> |
| `bool ImportTimeSamples = true` | 268 | summary>是否导入时间采样动画。</summary> |
| `Dictionary<string, string> VariantSelections = new(StringComparer.Ordinal)` | 271 | summary>是否使用变体集选择。</summary> |
| `double? TimeCode = null` | 274 | summary>时间码（用于读取时间采样属性）。null 表示使用默认时间。</summary> |
| `bool ExpandInstances = false` | 277 | summary>是否展开实例化原型。</summary> |
| `bool LoadPayloads = true` | 280 | summary>是否加载 Payload。</summary> |
| `bool GenerateNormals = true` | 283 | summary>缺少法线时是否自动计算。</summary> |
| `bool GenerateTangents = true` | 286 | summary>是否生成切线。</summary> |

#### `YamaEngine.Assets.Importers.UsdPrimType`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Assets/Importers/UsdImporter.cs:294`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>USD Prim 类型枚举。</summary>

#### `YamaEngine.Assets.Importers.UsdInterpolation`

- 类别：`internal enum`
- 声明位置：`YamaEngine/Assets/Importers/UsdImporter.cs:318`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>USD 属性插值类型。</summary>

#### `YamaEngine.Assets.Importers.UsdPrimNode`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/UsdImporter.cs:332`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>USD Prim 节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Path = string.Empty` | 334 |  |
| `string Name = string.Empty` | 335 |  |
| `UsdPrimType Type = UsdPrimType.Unknown` | 336 |  |
| `Dictionary<string, UsdAttribute> Attributes = new(StringComparer.Ordinal)` | 337 |  |
| `List<UsdPrimNode> Children = new()` | 338 |  |
| `Dictionary<string, string> VariantSelection = new(StringComparer.Ordinal)` | 339 |  |
| `List<string> References = new()` | 340 |  |
| `List<string> Payloads = new()` | 341 |  |
| `string? InstancePath; // 实例化引用路径` | 342 |  |
| `bool IsActive = true` | 343 |  |
| `bool IsInstance = false` | 344 |  |

#### `YamaEngine.Assets.Importers.UsdAttribute`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/UsdImporter.cs:348`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>USD 属性。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 350 |  |
| `string TypeName = string.Empty` | 351 |  |
| `UsdInterpolation Interpolation = UsdInterpolation.Constant` | 352 |  |
| `object? Value` | 353 |  |
| `List<(double Time, object Value)> TimeSamples = new()` | 354 |  |
| `bool HasTimeSamples` | 355 |  |

#### `YamaEngine.Assets.Importers.USDImporterAdvanced`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/UsdImporter.cs:367`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / 增强版 USD 导入器。支持 .usda / .usdc / .usdz 格式。 / 扩展已有 UsdImporter，支持变体集、实例化、时间采样、层组合等高级特性。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeScene? Scene` | 385 | summary>解析产出的统一场景格式。</summary> |
| `USDImporterAdvanced(string filePath)` | 414 | summary>构造 USD 增强导入器。</summary> |
| `InterchangeScene Import(UsdAdvancedImportOptions? options = null)` | 420 | summary>使用选项执行导入。</summary> |

#### `YamaEngine.Assets.Importers.USDImporterAdvancedAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/UsdImporter.cs:1642`
- 继承/泛型尾缀：`: IAssetImporter`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>USD 增强导入器适配器（用于 AssetImportManager 注册）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IEnumerable<string> SupportedExtensions` | 1645 | summary>支持的扩展名。</summary> |
| `InterchangeScene Import(string filePath)` | 1648 | summary>导入 USD 文件。</summary> |

### 源文件 `YamaEngine/Assets/Importers/glTFImporter.cs`

该文件 2304 行；下列 31 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Numerics`, `System.Text`, `System.Text.Json`

#### `YamaEngine.Assets.Importers.GltfImportOptions`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>glTF 导入选项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Scale = 1.0f` | 40 | summary>全局缩放比例。</summary> |
| `bool ConvertToLeftHanded = true` | 43 | summary>是否将右手坐标系转换为左手坐标系（glTF 默认右手）。</summary> |
| `bool GenerateNormals = true` | 46 | summary>缺少法线时是否自动计算。</summary> |
| `bool GenerateTangents = true` | 49 | summary>缺少切线时是否自动生成。</summary> |
| `bool MergePrimitives = false` | 52 | summary>是否合并同节点的多个网格 primitives。</summary> |
| `bool OptimizeMesh = true` | 55 | summary>是否优化网格（去重顶点）。</summary> |
| `bool ImportAnimations = true` | 58 | summary>是否导入动画。</summary> |
| `bool ImportSkins = true` | 61 | summary>是否导入蒙皮。</summary> |
| `bool ImportMorphTargets = true` | 64 | summary>是否导入 Morph Targets。</summary> |
| `bool ImportCameras = true` | 67 | summary>是否导入相机。</summary> |
| `bool ImportLights = true` | 70 | summary>是否导入灯光（KHR_lights_punctual）。</summary> |
| `bool GenerateLOD = false` | 73 | summary>是否生成 LOD。</summary> |
| `Func<byte[], int, int, byte[]>? DracoDecompressCallback` | 76 | summary>Draco 解压回调（若为 null 则跳过 Draco 压缩的网格）。</summary> |
| `int MaxTextureSize = 0` | 79 | summary>单纹理最大尺寸（0=不限制）。</summary> |
| `delegate void GltfImportProgressCallback(float progress, string message)` | 89 | summary>导入进度报告委托。</summary> |

#### `YamaEngine.Assets.Importers.GltfDocument`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:96`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>glTF 根文档。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GltfAsset Asset = new()` | 98 |  |
| `List<GltfScene> Scenes = new()` | 99 |  |
| `List<GltfNode> Nodes = new()` | 100 |  |
| `List<GltfMesh> Meshes = new()` | 101 |  |
| `List<GltfMaterial> Materials = new()` | 102 |  |
| `List<GltfTexture> Textures = new()` | 103 |  |
| `List<GltfImage> Images = new()` | 104 |  |
| `List<GltfSampler> Samplers = new()` | 105 |  |
| `List<GltfBuffer> Buffers = new()` | 106 |  |
| `List<GltfBufferView> BufferViews = new()` | 107 |  |
| `List<GltfAccessor> Accessors = new()` | 108 |  |
| `List<GltfSkin> Skins = new()` | 109 |  |
| `List<GltfAnimation> Animations = new()` | 110 |  |
| `List<GltfCamera> Cameras = new()` | 111 |  |
| `int? Scene = 0` | 112 |  |
| `List<string> ExtensionsUsed = new()` | 113 |  |
| `List<string> ExtensionsRequired = new()` | 114 |  |
| `JsonElement? Extensions = null` | 115 |  |
| `JsonElement? Extras = null` | 116 |  |

#### `YamaEngine.Assets.Importers.GltfAsset`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Version = "2.0"` | 121 |  |
| `string Generator = string.Empty` | 122 |  |
| `string Copyright = string.Empty` | 123 |  |
| `string MinVersion = string.Empty` | 124 |  |

#### `YamaEngine.Assets.Importers.GltfScene`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<int> Nodes = new()` | 129 |  |
| `string Name = string.Empty` | 130 |  |

#### `YamaEngine.Assets.Importers.GltfNode`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 135 |  |
| `int? Mesh` | 136 |  |
| `int? Skin` | 137 |  |
| `int? Camera` | 138 |  |
| `List<int> Children = new()` | 139 |  |
| `float[]? Translation` | 140 |  |
| `float[]? Rotation` | 141 |  |
| `float[]? Scale` | 142 |  |
| `float[]? Weights` | 143 |  |
| `string Matrix = string.Empty` | 144 |  |
| `int? Light; // KHR_lights_punctual` | 145 |  |

#### `YamaEngine.Assets.Importers.GltfMesh`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:148`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 150 |  |
| `List<GltfPrimitive> Primitives = new()` | 151 |  |
| `float[]? Weights` | 152 |  |

#### `YamaEngine.Assets.Importers.GltfPrimitive`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, int> Attributes = new()` | 157 |  |
| `int? Indices` | 158 |  |
| `int? Material` | 159 |  |
| `int Mode = 4; // TRIANGLES` | 160 |  |
| `List<GltfMorphTarget> Targets = new()` | 161 |  |
| `JsonElement? Extensions = null` | 162 |  |

#### `YamaEngine.Assets.Importers.GltfMorphTarget`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:165`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, int> Attributes = new()` | 167 |  |

#### `YamaEngine.Assets.Importers.GltfMaterial`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:170`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 172 |  |
| `GltfPbrMetallicRoughness? PbrMetallicRoughness` | 173 |  |
| `GltfPbrSpecularGlossiness? PbrSpecularGlossiness; // KHR_materials_pbrSpecularGlossiness` | 174 |  |
| `float[]? EmissiveFactor` | 175 |  |
| `int? NormalTexture` | 176 |  |
| `int? OcclusionTexture` | 177 |  |
| `int? EmissiveTexture` | 178 |  |
| `string AlphaMode = "OPAQUE"` | 179 |  |
| `float AlphaCutoff = 0.5f` | 180 |  |
| `bool DoubleSided = false` | 181 |  |
| `bool Unlit = false; // KHR_materials_unlit` | 182 |  |
| `JsonElement? Extensions = null` | 183 |  |

#### `YamaEngine.Assets.Importers.GltfPbrMetallicRoughness`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float[]? BaseColorFactor` | 188 |  |
| `int? BaseColorTexture` | 189 |  |
| `float? MetallicFactor` | 190 |  |
| `float? RoughnessFactor` | 191 |  |
| `int? MetallicRoughnessTexture` | 192 |  |

#### `YamaEngine.Assets.Importers.GltfPbrSpecularGlossiness`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:195`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float[]? DiffuseFactor` | 197 |  |
| `int? DiffuseTexture` | 198 |  |
| `float[]? SpecularFactor` | 199 |  |
| `float? GlossinessFactor` | 200 |  |
| `int? SpecularGlossinessTexture` | 201 |  |

#### `YamaEngine.Assets.Importers.GltfTextureInfo`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:204`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index` | 206 |  |
| `int TexCoord` | 207 |  |
| `float Scale = 1.0f; // KHR_texture_transform` | 208 |  |
| `float[]? Offset` | 209 |  |
| `float[]? Rotation` | 210 |  |

#### `YamaEngine.Assets.Importers.GltfTexture`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:213`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int? Source` | 215 |  |
| `int? Sampler` | 216 |  |
| `string Name = string.Empty` | 217 |  |
| `int? BasisuSource; // KHR_texture_basisu` | 218 |  |

#### `YamaEngine.Assets.Importers.GltfImage`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:221`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Uri = string.Empty` | 223 |  |
| `int? BufferView` | 224 |  |
| `string MimeType = string.Empty` | 225 |  |
| `string Name = string.Empty` | 226 |  |

#### `YamaEngine.Assets.Importers.GltfSampler`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:229`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MagFilter = 9729; // LINEAR` | 231 |  |
| `int MinFilter = 9987; // LINEAR_MIPMAP_LINEAR` | 232 |  |
| `int WrapS = 10497;    // REPEAT` | 233 |  |
| `int WrapT = 10497;    // REPEAT` | 234 |  |
| `string Name = string.Empty` | 235 |  |

#### `YamaEngine.Assets.Importers.GltfBuffer`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:238`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Uri = string.Empty` | 240 |  |
| `int ByteLength` | 241 |  |
| `string Name = string.Empty` | 242 |  |
| `byte[]? Data; // 加载后的原始数据` | 243 |  |

#### `YamaEngine.Assets.Importers.GltfBufferView`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:246`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Buffer` | 248 |  |
| `int ByteOffset` | 249 |  |
| `int ByteLength` | 250 |  |
| `int? ByteStride` | 251 |  |
| `int? Target` | 252 |  |
| `string Name = string.Empty` | 253 |  |

#### `YamaEngine.Assets.Importers.GltfAccessor`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:256`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int? BufferView` | 258 |  |
| `int ByteOffset` | 259 |  |
| `int ComponentType;  // 5120=BYTE,5121=UBYTE,5122=SHORT,5123=USHORT,5125=UINT,5126=FLOAT` | 260 |  |
| `int Count` | 261 |  |
| `string Type = "SCALAR"; // SCALAR/VEC2/VEC3/VEC4/MAT2/MAT3/MAT4` | 262 |  |
| `float[]? Max` | 263 |  |
| `float[]? Min` | 264 |  |
| `bool Normalized = false` | 265 |  |
| `string Name = string.Empty` | 266 |  |

#### `YamaEngine.Assets.Importers.GltfSkin`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:269`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int? InverseBindMatrices` | 271 |  |
| `int? Skeleton` | 272 |  |
| `List<int> Joints = new()` | 273 |  |
| `string Name = string.Empty` | 274 |  |

#### `YamaEngine.Assets.Importers.GltfAnimation`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:277`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<GltfAnimationChannel> Channels = new()` | 279 |  |
| `List<GltfAnimationSampler> Samplers = new()` | 280 |  |
| `string Name = string.Empty` | 281 |  |

#### `YamaEngine.Assets.Importers.GltfAnimationChannel`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:284`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Sampler` | 286 |  |
| `GltfAnimationTarget Target = new()` | 287 |  |

#### `YamaEngine.Assets.Importers.GltfAnimationTarget`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:290`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Node` | 292 |  |
| `string Path = ""; // translation/rotation/scale/weights` | 293 |  |

#### `YamaEngine.Assets.Importers.GltfAnimationSampler`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:296`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Input` | 298 |  |
| `int Output` | 299 |  |
| `string Interpolation = "LINEAR"; // LINEAR/STEP/CUBICSPLINE` | 300 |  |

#### `YamaEngine.Assets.Importers.GltfCamera`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:303`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 305 |  |
| `string Type = "perspective"; // perspective/orthographic` | 306 |  |
| `GltfCameraPerspective? Perspective` | 307 |  |
| `GltfCameraOrthographic? Orthographic` | 308 |  |

#### `YamaEngine.Assets.Importers.GltfCameraPerspective`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:311`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float AspectRatio = 0f` | 313 |  |
| `float YFov` | 314 |  |
| `float ZFar = 0f` | 315 |  |
| `float ZNear` | 316 |  |

#### `YamaEngine.Assets.Importers.GltfCameraOrthographic`

- 类别：`internal sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:319`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float XMag` | 321 |  |
| `float YMag` | 322 |  |
| `float ZFar` | 323 |  |
| `float ZNear` | 324 |  |

#### `YamaEngine.Assets.Importers.GltfConstants`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:331`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Assets.Importers`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int GL_BYTE = 5120` | 333 |  |
| `const int GL_UNSIGNED_BYTE = 5121` | 334 |  |
| `const int GL_SHORT = 5122` | 335 |  |
| `const int GL_UNSIGNED_SHORT = 5123` | 336 |  |
| `const int GL_UNSIGNED_INT = 5125` | 337 |  |
| `const int GL_FLOAT = 5126` | 338 |  |
| `const int GL_ARRAY_BUFFER = 34962` | 340 |  |
| `const int GL_ELEMENT_ARRAY_BUFFER = 34963` | 341 |  |
| `const int GL_POINTS = 0` | 343 |  |
| `const int GL_LINES = 1` | 344 |  |
| `const int GL_LINE_LOOP = 2` | 345 |  |
| `const int GL_LINE_STRIP = 3` | 346 |  |
| `const int GL_TRIANGLES = 4` | 347 |  |
| `const int GL_TRIANGLE_STRIP = 5` | 348 |  |
| `const int GL_TRIANGLE_FAN = 6` | 349 |  |
| `const int GL_NEAREST = 9728` | 352 |  |
| `const int GL_LINEAR = 9729` | 353 |  |
| `const int GL_NEAREST_MIPMAP_NEAREST = 9984` | 354 |  |
| `const int GL_LINEAR_MIPMAP_NEAREST = 9985` | 355 |  |
| `const int GL_NEAREST_MIPMAP_LINEAR = 9986` | 356 |  |
| `const int GL_LINEAR_MIPMAP_LINEAR = 9987` | 357 |  |
| `const int GL_CLAMP_TO_EDGE = 33071` | 360 |  |
| `const int GL_MIRRORED_REPEAT = 33648` | 361 |  |
| `const int GL_REPEAT = 10497` | 362 |  |
| `static int GetComponentTypeSize(int componentType)` | 365 | summary>获取组件类型的大小（字节）。</summary> |
| `static int GetComponentsCount(string type)` | 380 | summary>获取 accessor 类型对应的组件数。</summary> |

#### `YamaEngine.Assets.Importers.GlbHeader`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:401`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>GLB 文件头。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Magic;       // 0x46546C67 = "glTF"` | 403 |  |
| `uint Version;     // 2` | 404 |  |
| `uint Length;      // 文件总长度` | 405 |  |

#### `YamaEngine.Assets.Importers.GlbChunk`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:409`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>GLB 数据块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint ChunkLength` | 411 |  |
| `uint ChunkType;   // 0x4E4F534A = JSON, 0x004E4942 = BIN` | 412 |  |
| `byte[] Data` | 413 |  |

#### `YamaEngine.Assets.Importers.GlTFImporter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:424`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary> / glTF 2.0 导入器。支持 .gltf (JSON) 和 .glb (二进制) 格式。 / 输出为 InterchangeScene 统一格式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeScene? Scene` | 433 | summary>解析产出的统一场景格式。</summary> |
| `GlTFImporter(string filePath)` | 436 | summary>构造 glTF 导入器。</summary> |
| `InterchangeScene Import(GltfImportOptions? options = null,` | 442 | summary>使用选项执行导入。</summary> |

#### `YamaEngine.Assets.Importers.GlTFImporterAdapter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/Importers/glTFImporter.cs:2292`
- 继承/泛型尾缀：`: IAssetImporter`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets.Importers`
- 源码注释摘要：summary>glTF 导入器适配器（用于 AssetImportManager 注册）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IEnumerable<string> SupportedExtensions` | 2295 | summary>支持的扩展名。</summary> |
| `InterchangeScene Import(string filePath)` | 2298 | summary>导入 glTF 文件。</summary> |

### 源文件 `YamaEngine/Assets/InterchangeSystem.cs`

该文件 3143 行；下列 50 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Text.Json`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.Modeling`

#### `YamaEngine.Assets.InterchangeAssetType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / Interchange 内部资产类型（对齐 UE5 EInterchangeAssetType）。 / 描述一个 IR 节点在语义上代表哪一类资产，用于工厂匹配与管线过滤。

#### `YamaEngine.Assets.InterchangeUpAxis`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:91`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>坐标轴朝向约定（对齐 UE5 EInterchangeAxis 与 Maya/Max/Blender 约定）。</summary>

#### `YamaEngine.Assets.InterchangeCoordSystem`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>坐标系手性（对齐 UE5 EInterchangeCoordSystem）。</summary>

#### `YamaEngine.Assets.InterchangeSourceNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 源节点：描述一次导入的源文件信息（对齐 UE5 UInterchangeSourceNode）。 / 包含文件路径、格式标识、坐标轴/单位约定，供管线消费。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FilePath = string.Empty` | 115 | summary>源文件绝对路径。</summary> |
| `string Format = string.Empty` | 117 | summary>格式标识（"FBX" / "OBJ" / "GLTF" / "GLB" / "USD" / "IMAGE"）。</summary> |
| `InterchangeUpAxis UpAxis = InterchangeUpAxis.ZUp` | 119 | summary>源文件坐标轴朝向（默认 ZUp，OBJ/Maya 约定）。</summary> |
| `InterchangeCoordSystem CoordSystem = InterchangeCoordSystem.RightHanded` | 121 | summary>源文件坐标系手性。</summary> |
| `float UnitScale = 1.0f` | 123 | summary>源文件单位相对米的缩放系数（1 单位 = UnitScale 米）。OBJ 常为 1，FBX 常为 1（cm 则 0.01）。</summary> |
| `string ContentHash = string.Empty` | 125 | summary>源文件内容哈希（用于增量重导入判断）。</summary> |
| `static string FormatFromExtension(string filePath)` | 128 | summary>从文件扩展名推断格式标识。</summary> |

#### `YamaEngine.Assets.InterchangeBaseNode`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:157`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / IR 节点基类（对齐 UE5 UInterchangeBaseNode）。 / 解析阶段产出的所有节点都派生自此类，构成 IR 节点树。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string UniqueId = string.Empty` | 160 | summary>节点唯一标识（在容器内全局唯一）。</summary> |
| `string DisplayLabel = "Node"` | 162 | summary>显示标签（编辑器中展示的名称）。</summary> |
| `string? ParentUid` | 164 | summary>父节点 UID（根节点为 null/空）。</summary> |
| `InterchangeAssetType AssetType` | 166 | summary>节点语义类型。</summary> |
| `List<string> ChildrenUids = new()` | 168 | summary>子节点 UID 列表（由容器在添加节点时维护）。</summary> |
| `Dictionary<string, string> Metadata = new(StringComparer.Ordinal)` | 170 | summary>元数据字典（承载格式特定附加信息，如 FBX 的 Layer / glTF 的 extras）。</summary> |
| `void SetMetadata(string key, string value)` | 173 | summary>写入一条元数据。</summary> |
| `string GetMetadata(string key, string defaultValue = "")` | 175 | summary>读取一条元数据，不存在则返回默认值。</summary> |
| `bool TryGetMetadata(string key, out string value)` | 178 | summary>尝试读取元数据。</summary> |

#### `YamaEngine.Assets.InterchangeBaseNodeContainer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:193`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 节点容器：IR 中间表示（对齐 UE5 UInterchangeBaseNodeContainer）。 / 解析器 Parse() 的返回值，管线 Execute() 的输入/输出，工厂的输入源。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeSourceNode Source = new()` | 199 | summary>源节点（描述本次导入的源文件信息）。</summary> |
| `int NodeCount` | 202 | summary>容器内节点总数。</summary> |
| `IReadOnlyList<string> RootUids` | 205 | summary>所有根节点 UID（只读）。</summary> |
| `void AddNode(InterchangeBaseNode node, string? parentUid = null)` | 210 | summary>添加一个节点到容器，并建立父子关系。</summary> |
| `InterchangeBaseNode? GetNode(string uid)` | 231 | summary>按 UID 获取节点，不存在返回 null。</summary> |
| `List<InterchangeBaseNode> GetRoots()` | 235 | summary>获取所有根节点。</summary> |
| `List<InterchangeBaseNode> GetChildren(string uid)` | 239 | summary>获取指定节点的子节点。</summary> |
| `List<T> GetNodes<T>() where T : InterchangeBaseNode` | 247 | summary>获取指定类型的所有节点（泛型）。</summary> |
| `List<InterchangeBaseNode> GetNodesByType(InterchangeAssetType type)` | 251 | summary>获取指定 InterchangeAssetType 的所有节点。</summary> |
| `IEnumerable<InterchangeBaseNode> Traverse()` | 255 | summary>遍历所有节点（深度优先，从根开始）。</summary> |
| `bool RemoveNode(string uid)` | 272 | summary>移除一个节点（同时从父节点的子列表中移除）。</summary> |

#### `YamaEngine.Assets.InterchangeSceneNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:294`
- 继承/泛型尾缀：`: InterchangeBaseNode`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 场景节点（对齐 UE5 UInterchangeSceneNode）。 / 描述变换层级中的一个节点：局部 Translation/Rotation/Scale、几何体引用、父子关系。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Translation = Vector3.Zero` | 297 | summary>局部平移。</summary> |
| `Quaternion Rotation = Quaternion.Identity` | 299 | summary>局部旋转（四元数）。</summary> |
| `Vector3 Scale = Vector3.One` | 301 | summary>局部缩放。</summary> |
| `string? GeometryUid` | 303 | summary>引用的几何体（网格节点）UID，可为空（纯变换节点）。</summary> |
| `List<string> MaterialUids = new()` | 305 | summary>引用的材质 UID 列表（按槽位顺序，可空）。</summary> |
| `InterchangeSceneNode()` | 308 | summary>构造时设置 AssetType。</summary> |
| `Matrix4x4 LocalMatrix` | 311 | summary>计算局部变换矩阵（行向量约定 v*M：S*R*T）。</summary> |

#### `YamaEngine.Assets.InterchangeMeshNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:321`
- 继承/泛型尾缀：`: InterchangeBaseNode`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 网格节点（对齐 UE5 UInterchangeMeshNode）。 / 承载顶点 / 索引 / 法线 / UV / 切线 / 骨骼绑定等几何数据，引用自几何体。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<Vector3> Vertices = new()` | 324 | summary>顶点位置数组。</summary> |
| `List<int> Indices = new()` | 326 | summary>三角形索引数组（每 3 个一组，逆时针为正面）。</summary> |
| `List<Vector3> Normals = new()` | 328 | summary>法线数组（与顶点一一对应，可为空表示缺失）。</summary> |
| `List<Vector2> UV0 = new()` | 330 | summary>UV0 通道数组（与顶点一一对应，可为空）。</summary> |
| `List<Vector4> Tangents = new()` | 332 | summary>切线数组（与顶点一一对应，可为空）。</summary> |
| `List<InterchangeBoneWeight> BoneWeights = new()` | 334 | summary>骨骼绑定：每个顶点的骨骼权重（骨骼名 + 权重，最多 4 影响）。</summary> |
| `string? SkeletonUid` | 336 | summary>引用的骨骼节点 UID（蒙皮时使用）。</summary> |
| `List<string> MaterialUids = new()` | 338 | summary>该网格使用的材质 UID 列表（按子网格/面组顺序）。</summary> |
| `InterchangeMeshNode()` | 341 | summary>构造时设置 AssetType。</summary> |
| `int TriangleCount` | 344 | summary>三角形数量。</summary> |

#### `YamaEngine.Assets.InterchangeBoneWeight`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:348`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>顶点骨骼权重（最多 4 根骨骼影响）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string Bone0; public readonly string Bone1; public readonly string Bone2; public readonly string Bone3` | 351 | summary>骨骼名（对应 SkeletonNode 中的骨骼名）。</summary> |
| `readonly float W0; public readonly float W1; public readonly float W2; public readonly float W3` | 353 | summary>权重（归一化）。</summary> |
| `InterchangeBoneWeight(string b0, float w0, string b1 = "", float w1 = 0f, string b2 = "", float w2 = 0f, string b3 = "", float w3 = 0f)` | 354 |  |

#### `YamaEngine.Assets.InterchangeMaterialNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:362`
- 继承/泛型尾缀：`: InterchangeBaseNode`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 材质节点（对齐 UE5 UInterchangeMaterialNode + UInterchangeMaterialInstanceNode）。 / 承载 PBR 标量属性与纹理引用槽位（BaseColor/Metallic/Roughness/Emissive/Normal/ORM）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 BaseColor = Vector3.One` | 365 | summary>基色（线性 RGB）。</summary> |
| `float Metallic = 0f` | 367 | summary>金属度 [0..1]。</summary> |
| `float Roughness = 0.5f` | 369 | summary>粗糙度 [0..1]。</summary> |
| `Vector3 Emissive = Vector3.Zero` | 371 | summary>自发光颜色（线性 RGB）。</summary> |
| `float EmissiveIntensity = 0f` | 373 | summary>自发光强度。</summary> |
| `float Alpha = 1f` | 375 | summary>不透明度 [0..1]。</summary> |
| `float AlphaCutoff = 0.5f` | 377 | summary>Alpha 截断阈值。</summary> |
| `bool DoubleSided = false` | 379 | summary>是否双面。</summary> |
| `float NormalScale = 1f` | 381 | summary>法线贴图强度。</summary> |
| `Dictionary<string, string> TextureSlots = new(StringComparer.Ordinal)` | 384 | summary>纹理槽位（槽位名 -> 纹理节点 UID）。</summary> |
| `InterchangeMaterialNode()` | 387 | summary>构造时设置 AssetType。</summary> |

#### `YamaEngine.Assets.Slots`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:390`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>标准纹理槽位名（对齐 glTF PBR 与 UE5 材质属性）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string BaseColor = "BaseColor"` | 392 |  |
| `const string MetallicRoughness = "MetallicRoughness"` | 393 |  |
| `const string Normal = "Normal"` | 394 |  |
| `const string Emissive = "Emissive"` | 395 |  |
| `const string Occlusion = "Occlusion"` | 396 |  |
| `const string ORM = "ORM"` | 398 | summary>ORM 打包贴图（Occlusion/Roughness/Metallic 三通道）。</summary> |

#### `YamaEngine.Assets.InterchangeTextureNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:406`
- 继承/泛型尾缀：`: InterchangeBaseNode`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 纹理节点（对齐 UE5 UInterchangeTextureNode）。 / 承载图像文件路径、像素格式、sRGB 标志与尺寸。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string FilePath = string.Empty` | 409 | summary>图像文件路径（可能是源文件相对路径或绝对路径）。</summary> |
| `string Format = string.Empty` | 411 | summary>像素格式标识（"PNG"/"JPEG"/"TGA"/"DDS"/"WEBP"/"HDR"）。</summary> |
| `bool SRgb = true` | 413 | summary>是否 sRGB 颜色空间（颜色贴图为 true，数据贴图如法线/ORM 为 false）。</summary> |
| `int Width` | 415 | summary>图像宽度（0 表示未读取，留待纹理工厂填充）。</summary> |
| `int Height` | 417 | summary>图像高度。</summary> |
| `InterchangeTextureNode()` | 420 | summary>构造时设置 AssetType。</summary> |

#### `YamaEngine.Assets.InterchangeAnimationTrack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:426`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 动画轨道：单根骨骼的变换序列（对齐 UE5 UInterchangeAnimationTrack）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string BoneName = string.Empty` | 429 | summary>所属骨骼名。</summary> |
| `List<(float Time, Vector3 Value)> PositionKeys = new()` | 431 | summary>位置关键帧（时间秒, 位移）。</summary> |
| `List<(float Time, Quaternion Value)> RotationKeys = new()` | 433 | summary>旋转关键帧（时间秒, 四元数）。</summary> |
| `List<(float Time, Vector3 Value)> ScaleKeys = new()` | 435 | summary>缩放关键帧（时间秒, 缩放）。</summary> |

#### `YamaEngine.Assets.InterchangeAnimationNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:442`
- 继承/泛型尾缀：`: InterchangeBaseNode`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 动画节点（对齐 UE5 UInterchangeAnimationNode）。 / 承载轨道列表、时长与帧率。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<InterchangeAnimationTrack> Tracks = new()` | 445 | summary>动画轨道列表。</summary> |
| `float Duration = 0f` | 447 | summary>动画时长（秒）。</summary> |
| `float FrameRate = 30f` | 449 | summary>帧率（帧/秒）。</summary> |
| `InterchangeAnimationNode()` | 452 | summary>构造时设置 AssetType。</summary> |

#### `YamaEngine.Assets.InterchangeSkeletonNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:459`
- 继承/泛型尾缀：`: InterchangeBaseNode`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 骨骼节点（对齐 UE5 UInterchangeSkeletonNode）。 / 承载骨骼层级与每根骨骼的局部变换。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<InterchangeBone> Bones = new()` | 462 | summary>骨骼列表（按父先子后顺序排列，便于矩阵计算）。</summary> |
| `InterchangeSkeletonNode()` | 465 | summary>构造时设置 AssetType。</summary> |

#### `YamaEngine.Assets.InterchangeBone`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:469`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>单根骨骼（对齐 UE5 FInterchangeSkeletonBone）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 472 | summary>骨骼名。</summary> |
| `string ParentName = string.Empty` | 474 | summary>父骨骼名（根骨骼为空）。</summary> |
| `Vector3 LocalPosition = Vector3.Zero` | 476 | summary>局部平移。</summary> |
| `Quaternion LocalRotation = Quaternion.Identity` | 478 | summary>局部旋转。</summary> |
| `Vector3 LocalScale = Vector3.One` | 480 | summary>局部缩放。</summary> |

#### `YamaEngine.Assets.InterchangePipelineBase`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:494`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 管线基类（对齐 UE5 UInterchangePipeline）。 / 派生类重写 Execute()，对 IR 容器做就地处理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Pipeline"` | 497 | summary>管线显示名称。</summary> |
| `bool Enabled = true` | 499 | summary>是否启用。</summary> |
| `abstract void Execute(InterchangeBaseNodeContainer container)` | 502 | summary>执行管线：对容器做就地处理。</summary> |
| `override string ToString()` | 504 |  |

#### `YamaEngine.Assets.AxisTransformPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:516`
- 继承/泛型尾缀：`: InterchangePipelineBase`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 坐标轴变换管线（对齐 UE5 UInterchangeGenericMeshPipeline 的轴变换部分）。 / 根据源节点坐标约定（UpAxis/CoordSystem/UnitScale）与目标约定，计算变换矩阵

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeUpAxis TargetUpAxis = InterchangeUpAxis.YUp` | 519 | summary>目标坐标轴朝向（默认 YUp，引擎约定）。</summary> |
| `float TargetUnitScale = 1.0f` | 521 | summary>目标单位缩放（1 单位 = TargetUnitScale 米，默认 1）。</summary> |
| `AxisTransformPipeline()` | 524 | summary>构造。</summary> |
| `override void Execute(InterchangeBaseNodeContainer container)` | 527 | inheritdoc/> |

#### `YamaEngine.Assets.MeshPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:593`
- 继承/泛型尾缀：`: InterchangePipelineBase`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 网格处理管线（对齐 UE5 UInterchangeGenericMeshPipeline 的网格处理部分）。 / 提供合并重复顶点、生成法线、生成切线、UV 变换等子能力，可按开关启用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool MergeDuplicateVertices = true` | 596 | summary>是否合并重复顶点（位置 + UV + 法线均相同）。</summary> |
| `bool GenerateNormals = true` | 598 | summary>法线缺失时是否生成法线。</summary> |
| `bool GenerateTangents = true` | 600 | summary>切线缺失时是否生成切线（基于 UV 的近似 Mikkspace）。</summary> |
| `Vector2 UVTiling = Vector2.One` | 602 | summary>UV 平铺。</summary> |
| `Vector2 UVOffset = Vector2.Zero` | 604 | summary>UV 偏移。</summary> |
| `MeshPipeline()` | 607 | summary>构造。</summary> |
| `override void Execute(InterchangeBaseNodeContainer container)` | 610 | inheritdoc/> |
| `static void MergeDuplicates(InterchangeMeshNode mesh)` | 626 | summary>合并重复顶点（位置 + UV + 法线三元组相同），重映射索引。</summary> |
| `static void GenerateMeshNormals(InterchangeMeshNode mesh)` | 664 | summary>按面法线加权生成顶点法线（对齐 EditableMesh.RecalculateNormals 算法）。</summary> |
| `static void GenerateMeshTangents(InterchangeMeshNode mesh)` | 682 | summary>近似切线生成（基于 UV 梯度的 Lengyel 切线）。</summary> |

#### `YamaEngine.Assets.MaterialPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:726`
- 继承/泛型尾缀：`: InterchangePipelineBase`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 材质处理管线（对齐 UE5 UInterchangeGenericMaterialPipeline）。 / 负责纹理路径重定向（相对路径 -> 项目资产路径）、属性默认值填充。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? SourceDirectory` | 729 | summary>源文件所在目录（用于解析相对纹理路径）。</summary> |
| `bool ResolveTexturePaths = true` | 731 | summary>是否把纹理相对路径解析为绝对路径。</summary> |
| `MaterialPipeline()` | 734 | summary>构造。</summary> |
| `override void Execute(InterchangeBaseNodeContainer container)` | 737 | inheritdoc/> |

#### `YamaEngine.Assets.OptimizationPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:795`
- 继承/泛型尾缀：`: InterchangePipelineBase`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 优化管线（对齐 UE5 UInterchangeGenericMeshPipeline 的优化部分）。 / 剥离未被引用的节点（网格 / 材质 / 纹理）、合并同材质网格、LOD 简化（占位）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool StripUnreferenced = true` | 798 | summary>是否剥离未引用节点。</summary> |
| `bool MergeSameMaterialMeshes = true` | 800 | summary>是否合并同材质网格。</summary> |
| `float LODReductionRatio = 1.0f` | 802 | summary>LOD 简化比例（0~1，1=不简化，占位实现仅按比例抽稀索引）。</summary> |
| `OptimizationPipeline()` | 805 | summary>构造。</summary> |
| `override void Execute(InterchangeBaseNodeContainer container)` | 808 | inheritdoc/> |

#### `YamaEngine.Assets.BakePipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:1210`
- 继承/泛型尾缀：`: InterchangePipelineBase`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 烘焙管线（对齐 UE5 中 BakePipelines）：把场景节点的世界变换烘焙到网格顶点， / 使网格变为「已实例化」的世界空间几何，便于导出或运行时直接使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BakePipeline()` | 1213 | summary>构造。</summary> |
| `override void Execute(InterchangeBaseNodeContainer container)` | 1216 | inheritdoc/> |

#### `YamaEngine.Assets.IInterchangeSourceParser`

- 类别：`public interface`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:1272`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 源文件解析器接口（对齐 UE5 UInterchangeSourceParser）。 / Parse() 读取源文件并产出 IR 节点容器。

#### `YamaEngine.Assets.FBXSourceParser`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:1286`
- 继承/泛型尾缀：`: IInterchangeSourceParser`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / FBX 解析器（自研纯 C# 实现）。 / 使用 YamaEngine.Assets.Importers.FbxImporter 解析 ASCII / 二进制 FBX，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SupportedFormat` | 1289 | inheritdoc/> |
| `InterchangeBaseNodeContainer Parse(string filePath)` | 1292 | inheritdoc/> |

#### `YamaEngine.Assets.USDSourceParser`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:1311`
- 继承/泛型尾缀：`: IInterchangeSourceParser`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / USD 解析器（自研纯 C# 实现）。 / 使用 YamaEngine.Assets.Importers.UsdImporter 解析 ASCII .usda / 二进制 .usdc，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SupportedFormat` | 1314 | inheritdoc/> |
| `InterchangeBaseNodeContainer Parse(string filePath)` | 1317 | inheritdoc/> |

#### `YamaEngine.Assets.OBJSourceParser`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:1336`
- 继承/泛型尾缀：`: IInterchangeSourceParser`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / OBJ 解析器（实现基础真实解析）。 / 解析 Wavefront OBJ 的 v / vt / vn / f 行，以及通过 mtllib 引用的 MTL 材质。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SupportedFormat` | 1339 | inheritdoc/> |
| `InterchangeBaseNodeContainer Parse(string filePath)` | 1368 | inheritdoc/> |
| `string MaterialName = string.Empty` | 1473 |  |
| `List<string> Faces = new()` | 1474 |  |

#### `YamaEngine.Assets.GlTFSourceParser`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:1637`
- 继承/泛型尾缀：`: IInterchangeSourceParser`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / glTF / GLB 解析器（实现基础真实解析）。 / 解析 glTF 2.0 的 JSON 描述 + 二进制缓冲，读取 mesh primitive 的

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SupportedFormat` | 1643 | inheritdoc/> |
| `InterchangeBaseNodeContainer Parse(string filePath)` | 1646 | inheritdoc/> |

#### `YamaEngine.Assets.GenericImageParser`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2160`
- 继承/泛型尾缀：`: IInterchangeSourceParser`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 通用图像解析器（对齐 UE5 中纹理导入的元数据读取阶段）。 / 读取图片文件头，产出纹理节点（FilePath / Format / sRGB）。尺寸留待纹理工厂填充。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SupportedFormat` | 2163 | inheritdoc/> |
| `InterchangeBaseNodeContainer Parse(string filePath)` | 2166 | inheritdoc/> |

#### `YamaEngine.Assets.InterchangeFactoryResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2282`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 工厂创建结果：包含生成的引擎资产对象、注册得到的元数据与源 IR 节点。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `object? Asset` | 2285 | summary>生成的引擎资产对象（EditableMesh / MaterialAsset / TextureAsset / ...）。</summary> |
| `AssetMetadata? Metadata` | 2287 | summary>注册到 AssetDatabase 得到的元数据。</summary> |
| `InterchangeBaseNode? SourceNode` | 2289 | summary>源 IR 节点。</summary> |

#### `YamaEngine.Assets.IInterchangeFactory`

- 类别：`public interface`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2296`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 目标资产工厂接口（对齐 UE5 UInterchangeFactory）。 / 从 IR 节点生成引擎资产并注册到 AssetDatabase。

#### `YamaEngine.Assets.MeshFactory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2313`
- 继承/泛型尾缀：`: IInterchangeFactory`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 网格工厂：InterchangeMeshNode -> EditableMesh + 注册到 AssetDatabase。 / 把 IR 网格节点的顶点 / 索引 / 法线 / UV 转换为引擎 EditableMesh，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeAssetType TargetType` | 2316 | inheritdoc/> |
| `bool CanCreate(InterchangeBaseNode node)` | 2319 | inheritdoc/> |
| `InterchangeFactoryResult CreateAsset(InterchangeBaseNode node, AssetDatabase database)` | 2322 | inheritdoc/> |

#### `YamaEngine.Assets.MaterialFactory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2364`
- 继承/泛型尾缀：`: IInterchangeFactory`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 材质工厂：InterchangeMaterialNode -> MaterialAsset + 注册到 AssetDatabase。 / 把 IR 材质节点的 PBR 属性与纹理槽位映射为引擎材质资产（AssetType.Material）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeAssetType TargetType` | 2367 | inheritdoc/> |
| `bool CanCreate(InterchangeBaseNode node)` | 2370 | inheritdoc/> |
| `InterchangeFactoryResult CreateAsset(InterchangeBaseNode node, AssetDatabase database)` | 2373 | inheritdoc/> |

#### `YamaEngine.Assets.TextureFactory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2407`
- 继承/泛型尾缀：`: IInterchangeFactory`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 纹理工厂：InterchangeTextureNode -> TextureAsset + 注册到 AssetDatabase。 / 把 IR 纹理节点映射为引擎纹理资产（AssetType.Texture2D）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeAssetType TargetType` | 2410 | inheritdoc/> |
| `bool CanCreate(InterchangeBaseNode node)` | 2413 | inheritdoc/> |
| `InterchangeFactoryResult CreateAsset(InterchangeBaseNode node, AssetDatabase database)` | 2416 | inheritdoc/> |

#### `YamaEngine.Assets.AnimationFactory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2453`
- 继承/泛型尾缀：`: IInterchangeFactory`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 动画工厂：InterchangeAnimationNode -> AnimationClipAsset + 注册到 AssetDatabase。 / 把 IR 动画节点映射为引擎动画资产（AssetType.Animation）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeAssetType TargetType` | 2456 | inheritdoc/> |
| `bool CanCreate(InterchangeBaseNode node)` | 2459 | inheritdoc/> |
| `InterchangeFactoryResult CreateAsset(InterchangeBaseNode node, AssetDatabase database)` | 2462 | inheritdoc/> |

#### `YamaEngine.Assets.SkeletonFactory`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2497`
- 继承/泛型尾缀：`: IInterchangeFactory`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 骨骼工厂：InterchangeSkeletonNode -> SkeletonAsset + 注册到 AssetDatabase。 / 把 IR 骨骼节点映射为引擎骨骼资产（AssetType.Skeleton）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeAssetType TargetType` | 2500 | inheritdoc/> |
| `bool CanCreate(InterchangeBaseNode node)` | 2503 | inheritdoc/> |
| `InterchangeFactoryResult CreateAsset(InterchangeBaseNode node, AssetDatabase database)` | 2506 | inheritdoc/> |

#### `YamaEngine.Assets.MaterialAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2542`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>Interchange 产出的材质资产（PBR 属性 + 纹理槽位）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Material"` | 2544 |  |
| `Vector3 BaseColor = Vector3.One` | 2545 |  |
| `float Metallic = 0f` | 2546 |  |
| `float Roughness = 0.5f` | 2547 |  |
| `Vector3 Emissive = Vector3.Zero` | 2548 |  |
| `float EmissiveIntensity = 0f` | 2549 |  |
| `float Alpha = 1f` | 2550 |  |
| `float AlphaCutoff = 0.5f` | 2551 |  |
| `bool DoubleSided = false` | 2552 |  |
| `float NormalScale = 1f` | 2553 |  |
| `Dictionary<string, string> TextureSlots = new(StringComparer.Ordinal)` | 2554 |  |

#### `YamaEngine.Assets.TextureAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2558`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>Interchange 产出的纹理资产。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Texture"` | 2560 |  |
| `string SourcePath = string.Empty` | 2561 |  |
| `string Format = string.Empty` | 2562 |  |
| `bool SRgb = true` | 2563 |  |
| `int Width` | 2564 |  |
| `int Height` | 2565 |  |

#### `YamaEngine.Assets.AnimationClipAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2569`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>Interchange 产出的动画资产（轨道 + 时长 + 帧率）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Animation"` | 2571 |  |
| `float Duration = 0f` | 2572 |  |
| `float FrameRate = 30f` | 2573 |  |
| `List<Track> Tracks = new()` | 2574 |  |

#### `YamaEngine.Assets.Track`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2576`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string BoneName = string.Empty` | 2578 |  |
| `List<(float Time, Vector3 Value)> PositionKeys = new()` | 2579 |  |
| `List<(float Time, Quaternion Value)> RotationKeys = new()` | 2580 |  |
| `List<(float Time, Vector3 Value)> ScaleKeys = new()` | 2581 |  |

#### `YamaEngine.Assets.SkeletonAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2586`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>Interchange 产出的骨骼资产。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Skeleton"` | 2588 |  |
| `List<Bone> Bones = new()` | 2589 |  |

#### `YamaEngine.Assets.Bone`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2591`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 2593 |  |
| `string ParentName = string.Empty` | 2594 |  |
| `Vector3 LocalPosition = Vector3.Zero` | 2595 |  |
| `Quaternion LocalRotation = Quaternion.Identity` | 2596 |  |
| `Vector3 LocalScale = Vector3.One` | 2597 |  |

#### `YamaEngine.Assets.InterchangeJobType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2609`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>任务类型（导入 / 导出）。</summary>

#### `YamaEngine.Assets.InterchangeJobState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2618`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>任务状态。</summary>

#### `YamaEngine.Assets.InterchangeJob`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2636`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 导入 / 导出任务（对齐 UE5 一次 Interchange 操作的封装）。 / 持有源文件、解析器、管线列表、工厂列表、状态与结果。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id = Guid.NewGuid()` | 2639 | summary>任务唯一 ID。</summary> |
| `InterchangeJobType JobType = InterchangeJobType.Import` | 2641 | summary>任务类型。</summary> |
| `string FilePath = string.Empty` | 2643 | summary>源文件路径（导入）或目标文件路径（导出）。</summary> |
| `IInterchangeSourceParser? Parser` | 2645 | summary>源文件解析器（导入用）。</summary> |
| `List<InterchangePipelineBase> Pipelines = new()` | 2647 | summary>管线列表（按顺序执行）。</summary> |
| `List<IInterchangeFactory> Factories = new()` | 2649 | summary>工厂列表（用于从 IR 节点生成资产）。</summary> |
| `InterchangeJobState State = InterchangeJobState.Pending` | 2651 | summary>当前状态。</summary> |
| `float Progress` | 2653 | summary>进度 [0..1]。</summary> |
| `string Message = string.Empty` | 2655 | summary>状态/错误消息。</summary> |
| `List<InterchangeFactoryResult> Results = new()` | 2657 | summary>产出的工厂结果列表。</summary> |
| `InterchangeBaseNodeContainer? Container` | 2659 | summary>解析得到的 IR 容器（管线处理后的最终 IR）。</summary> |

#### `YamaEngine.Assets.InterchangeJobManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2669`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 任务管理器（对齐 UE5 UInterchangeManager 的调度职责）。 / 负责创建任务、按格式选择解析器、异步执行「解析 -> 管线 -> 工厂」三段式流水线，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, IInterchangeSourceParser> Parsers` | 2677 | summary>已注册的解析器（按格式标识索引）。</summary> |
| `List<IInterchangeFactory> Factories` | 2679 | summary>已注册的工厂。</summary> |
| `event Action<InterchangeJob, float, string>? OnProgress` | 2682 | summary>进度回调（任务, 进度, 消息）。</summary> |
| `event Action<InterchangeJob, string, string>? OnLog` | 2684 | summary>日志回调（任务, 级别, 消息）。</summary> |
| `event Action<InterchangeJob>? OnJobCompleted` | 2686 | summary>任务完成回调。</summary> |
| `bool ParallelExecution = false` | 2689 | summary>是否并行执行队列（false=串行）。</summary> |
| `InterchangeJobManager(AssetDatabase database, InterchangeSettings? settings = null)` | 2692 | summary>构造：注入 AssetDatabase 与设置。</summary> |
| `IInterchangeSourceParser? SelectParser(string filePath)` | 2722 | summary>按格式选择解析器。</summary> |
| `InterchangeJob CreateImportJob(string sourceFile, List<InterchangePipelineBase>? pipelines = null)` | 2729 | summary>创建导入任务。</summary> |
| `InterchangeJob CreateExportJob(string targetFile, List<InterchangePipelineBase>? pipelines = null)` | 2743 | summary>创建导出任务（占位：导出管线待实现）。</summary> |
| `void Enqueue(InterchangeJob job)` | 2757 | summary>把任务加入队列。</summary> |
| `async Task<InterchangeJob> RunJobAsync(InterchangeJob job)` | 2763 | summary>异步执行单个任务（解析 -> 管线 -> 工厂）。</summary> |
| `async Task RunQueueAsync()` | 2848 | summary>异步执行队列中所有任务（按 ParallelExecution 决定串行/并行）。</summary> |
| `void Cancel(InterchangeJob job)` | 2863 | summary>取消指定任务。</summary> |
| `void CancelAll()` | 2869 | summary>取消队列中所有任务。</summary> |

#### `YamaEngine.Assets.InterchangeSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2900`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / Interchange 全局设置（对齐 UE5 Interchange Project Settings）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<InterchangePipelineBase> DefaultPipelines = new()` | 2903 | summary>默认导入管线顺序（按列表顺序执行）。</summary> |
| `List<string> AutoImportDirectories = new()` | 2913 | summary>自动监视导入的目录列表（变化时触发重导入）。</summary> |
| `Dictionary<string, string> FileAssociation = new(StringComparer.OrdinalIgnoreCase)` | 2916 | summary>文件扩展名 -> 解析器格式标识关联表。</summary> |
| `InterchangeUpAxis DefaultTargetUpAxis = InterchangeUpAxis.YUp` | 2936 | summary>默认目标坐标轴朝向。</summary> |
| `float DefaultTargetUnitScale = 1.0f` | 2938 | summary>默认目标单位缩放（1 单位 = 该值米）。</summary> |
| `bool BakeTransformsOnImport = false` | 2940 | summary>是否在导入后自动烘焙场景变换到网格。</summary> |
| `bool StripUnreferencedNodes = true` | 2942 | summary>是否剥离未引用节点。</summary> |
| `string GetFormatForFile(string filePath)` | 2945 | summary>根据文件路径返回关联的解析器格式标识。</summary> |

#### `YamaEngine.Assets.InterchangeTranslator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:2962`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 翻译器：把 IR 节点容器翻译为 SceneObject 树，供场景编辑器使用。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `InterchangeTranslator(AssetDatabase database)` | 2967 | summary>构造：注入 AssetDatabase（用于查找已注册资产路径）。</summary> |
| `List<SceneObject> Translate(InterchangeBaseNodeContainer container)` | 2973 | summary>把 IR 容器翻译为场景对象树根节点列表。</summary> |

#### `YamaEngine.Assets.InterchangeDebugger`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:3037`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 调试器：输出 IR 节点树结构供编辑器可视化。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string DumpNodeTree(InterchangeBaseNodeContainer container)` | 3040 | summary>把容器的节点树转为带缩进的文本。</summary> |

#### `YamaEngine.Assets.MatrixDecomposer`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:3095`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>矩阵工具：把 TRS 矩阵分解回平移 / 旋转 / 缩放。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void DecomposeTRS(Matrix4x4 m, out Vector3 translation, out Quaternion rotation, out Vector3 scale)` | 3098 | summary>分解 4x4 矩阵为 Translation / Rotation / Scale（假设无负缩放镜像）。</summary> |

#### `YamaEngine.Assets.InterchangeNodeExtensions`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Assets/InterchangeSystem.cs:3127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>InterchangeBaseNode 的扩展方法（类型标识字符串，供调试输出）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string AsTypeIdentifier(this InterchangeBaseNode node)` | 3129 |  |

### 源文件 `YamaEngine/Assets/MaterialImporterBridge.cs`

该文件 177 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.IO`, `System.Numerics`

#### `YamaEngine.Assets.MaterialImporterBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/MaterialImporterBridge.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 材质导入桥梁。负责从 <see cref="InterchangeMaterialNode"/> 提取 PBR 属性与纹理引用， / 生成引擎可用的 <see cref="MaterialAsset"/>，并支持创建默认白色漫反射材质。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MaterialImporterBridge(AssetDatabase assetDatabase)` | 29 | summary>构造桥梁实例。</summary> |
| `MaterialAsset ImportMaterialFromInterchange(InterchangeMaterialNode node, string basePath)` | 44 | summary> |
| `MaterialAsset CreateDefaultMaterial()` | 94 | summary> |

### 源文件 `YamaEngine/Assets/MeshImporterBridge.cs`

该文件 416 行；下列 4 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Threading.Tasks`, `YamaEngine.RHI`, `YamaEngine.Rendering`

#### `YamaEngine.Assets.AABB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Assets/MeshImporterBridge.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>轴对齐包围盒（Axis-Aligned Bounding Box）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Min` | 28 | summary>最小角点。</summary> |
| `Vector3 Max` | 30 | summary>最大角点。</summary> |
| `Vector3 Center` | 33 | summary>中心点。</summary> |
| `Vector3 Extents` | 36 | summary>尺寸（Max - Min）。</summary> |
| `AABB(Vector3 min, Vector3 max)` | 38 |  |
| `static AABB FromPoints(IEnumerable<Vector3> points)` | 45 | summary>由一组点构建 AABB。</summary> |

#### `YamaEngine.Assets.SubMeshRange`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Assets/MeshImporterBridge.cs:66`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>子网格在全局索引缓冲中的范围。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int StartIndex` | 69 | summary>起始索引（在索引数组中的偏移）。</summary> |
| `readonly int IndexCount` | 71 | summary>索引数量。</summary> |
| `readonly int MaterialIndex` | 73 | summary>材质索引（在材质数组中的位置，-1 表示无材质）。</summary> |
| `SubMeshRange(int startIndex, int indexCount, int materialIndex)` | 75 |  |

#### `YamaEngine.Assets.ImportedMeshData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/MeshImporterBridge.cs:88`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary>从 InterchangeMeshNode 提取并转换后的中间网格数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<RenderVertex> Vertices = new()` | 91 | summary>顶点数组（与 RenderVertex 一一对应）。</summary> |
| `List<uint> Indices = new()` | 94 | summary>索引数组（每 3 个一组构成三角形）。</summary> |
| `List<SubMeshRange> SubMeshes = new()` | 97 | summary>子网格范围列表（按材质分组）。</summary> |
| `string Name = string.Empty` | 100 | summary>网格名称。</summary> |
| `AABB Bounds` | 103 | summary>局部空间包围盒。</summary> |

#### `YamaEngine.Assets.MeshImporterBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/MeshImporterBridge.cs:114`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 网格导入桥梁。负责将外部模型文件（glTF/OBJ/FBX）通过 InterchangeSystem 解析， / 提取顶点/索引/法线/UV，自动计算缺失的几何属性，最终生成 <see cref="MeshGpuResource"/>。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MeshImporterBridge(AssetDatabase assetDatabase)` | 120 | summary>构造桥梁实例。</summary> |
| `List<MeshGpuResource> ImportFromInterchange(string filePath, RHIDevice device)` | 139 | summary> |
| `async Task<List<MeshGpuResource>> ImportFromInterchangeAsync(string filePath, RHIDevice device)` | 184 | summary> |
| `ImportedMeshData ExtractMeshFromNode(InterchangeMeshNode node)` | 197 | summary> |

### 源文件 `YamaEngine/Assets/ModelToMeshConverter.cs`

该文件 164 行；下列 1 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Assets.Importers`, `YamaEngine.Modeling`

#### `YamaEngine.Assets.ModelToMeshConverter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/ModelToMeshConverter.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 将 DCC 导入的 <see cref="InterchangeScene"/> 转换为引擎可编辑的 <see cref="EditableMesh"/> 列表。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<EditableMesh> Convert(InterchangeScene scene)` | 18 | summary> |
| `static EditableMesh ConvertMesh(InterchangeMesh mesh, Matrix4x4? transform = null)` | 97 | summary> |

### 源文件 `YamaEngine/Assets/ObjImporter.cs`

该文件 928 行；下列 5 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Numerics`, `System.Text`

#### `YamaEngine.Assets.ObjFaceVertex`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Assets/ObjImporter.cs:25`
- 继承/泛型尾缀：`: IEquatable<ObjFaceVertex>`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / OBJ 面顶点索引。OBJ 使用 1-based 索引，支持 v, v/vt, v/vt/vn, v//vn 格式。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int PositionIndex;   // 1-based` | 27 |  |
| `readonly int TexCoordIndex;   // 1-based, 0 = 未指定` | 28 |  |
| `readonly int NormalIndex;     // 1-based, 0 = 未指定` | 29 |  |
| `ObjFaceVertex(int position, int texCoord, int normal)` | 31 |  |
| `bool Equals(ObjFaceVertex other)` | 38 |  |
| `override bool Equals(object obj)` | 43 |  |
| `override int GetHashCode()` | 44 |  |
| `static bool operator ==(ObjFaceVertex a, ObjFaceVertex b)` | 45 |  |
| `static bool operator !=(ObjFaceVertex a, ObjFaceVertex b)` | 46 |  |

#### `YamaEngine.Assets.ObjObject`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/ObjImporter.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / OBJ 文件中的单个对象或组（对应一个子网格）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 59 | summary>对象/组名称。</summary> |
| `string MaterialName` | 62 | summary>使用的材质名称。</summary> |
| `float[] Positions` | 65 | summary>展开后的顶点位置数组（每3个float为一个顶点）。</summary> |
| `float[] Normals` | 68 | summary>展开后的法线数组（每3个float为一个法线，可能为空）。</summary> |
| `float[] TexCoords` | 71 | summary>展开后的纹理坐标数组（每2个float为一个UV，可能为空）。</summary> |
| `uint[] Indices` | 74 | summary>展开后的索引数组（所有面三角化后的顺序索引）。</summary> |
| `int VertexCount` | 77 | summary>唯一顶点数量。</summary> |
| `int TriangleCount` | 80 | summary>三角形数量。</summary> |
| `int IndexCount` | 83 | summary>索引数量。</summary> |
| `ObjMaterial Material` | 86 | summary>关联材质数据。</summary> |

#### `YamaEngine.Assets.ObjMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/ObjImporter.cs:96`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：41
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / OBJ 材质数据（从 .mtl 文件解析）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 99 | summary>材质名称。</summary> |
| `Vector3 DiffuseColor` | 102 | summary>漫反射颜色 (Kd)。</summary> |
| `Vector3 AmbientColor` | 105 | summary>环境光颜色 (Ka)。</summary> |
| `Vector3 SpecularColor` | 108 | summary>高光颜色 (Ks)。</summary> |
| `Vector3 EmissiveColor` | 111 | summary>发射颜色 (Ke)。</summary> |
| `Vector3 TransmissionFilter` | 114 | summary>透射颜色 (Tf)。</summary> |
| `float SpecularExponent` | 117 | summary>高光指数 (Ns)。</summary> |
| `float Dissolve` | 120 | summary>透明度 (d) 或溶解度 (Tr = 1 - d)。</summary> |
| `float OpticalDensity` | 123 | summary>光学密度 / 折射率 (Ni)。</summary> |
| `float Roughness` | 126 | summary>粗糙度 (PBR 扩展: Pr)。</summary> |
| `float Metallic` | 129 | summary>金属度 (PBR 扩展: Pm)。</summary> |
| `string? DiffuseMap` | 132 | summary>漫反射贴图路径 (map_Kd)。</summary> |
| `string? NormalMap` | 135 | summary>法线贴图路径 (map_bump / bump)。</summary> |
| `string? SpecularMap` | 138 | summary>高光贴图路径 (map_Ks)。</summary> |
| `string? RoughnessMap` | 141 | summary>粗糙度贴图路径 (map_Pr / map_roughness)。</summary> |
| `string? MetallicMap` | 144 | summary>金属度贴图路径 (map_Pm / map_metallic)。</summary> |
| `string? AlphaMap` | 147 | summary>Alpha 贴图路径 (map_d)。</summary> |
| `bool DoubleSided` | 150 | summary>是否双面渲染。</summary> |
| `int IlluminationModel` | 153 | summary>光照模型类型（1=Constant, 2=Lambert, 3=Blinn-Phong, 4=PBR）。</summary> |
| `Vector3 Diffuse` | 159 | summary>漫反射颜色 (Kd)。</summary> |
| `Vector3 Ambient` | 161 | summary>环境光颜色 (Ka)。</summary> |
| `Vector3 Specular` | 163 | summary>高光颜色 (Ks)。</summary> |
| `Vector3 Emissive` | 165 | summary>发射颜色 (Ke)。</summary> |
| `float Opacity` | 168 | summary>透明度 [0,1]，1 为不透明。</summary> |
| `float Shininess` | 170 | summary>高光指数 (Ns)。</summary> |
| `float RefractionIndex` | 172 | summary>折射率 (Ni)。</summary> |
| `string? DiffuseTexture` | 175 | summary>漫反射贴图路径 (map_Kd)。</summary> |
| `string? DiffuseTexturePath` | 177 | summary>漫反射贴图路径（同 DiffuseTexture 的别名，供旧调用方使用）。</summary> |
| `string? AmbientTexture` | 179 | summary>环境光/遮挡贴图路径 (map_Ka)。</summary> |
| `string? SpecularTexture` | 181 | summary>高光贴图路径 (map_Ks)。</summary> |
| `string? SpecularTexturePath` | 183 | summary>高光贴图路径（同 SpecularTexture 别名）。</summary> |
| `string? EmissiveTexture` | 185 | summary>发射贴图路径 (map_Ke)。</summary> |
| `string? NormalTexture` | 187 | summary>法线贴图路径 (map_Bump)。</summary> |
| `string? NormalTexturePath` | 189 | summary>法线贴图路径（同 NormalTexture 别名）。</summary> |
| `string? BumpTexture` | 191 | summary>凹凸贴图路径 (bump)。</summary> |
| `string? OpacityTexture` | 193 | summary>透明贴图路径 (map_d)。</summary> |
| `string? ReflectionTexture` | 195 | summary>反射贴图路径 (map_Ka/reflect)。</summary> |
| `string? RoughnessTexture` | 197 | summary>粗糙度贴图路径 (map_Pr)。</summary> |
| `string? MetallicTexture` | 199 | summary>金属度贴图路径 (map_Pm)。</summary> |
| `string? DisplacementTexture` | 201 | summary>置换贴图路径 (disp)。</summary> |
| `LoadedMaterial ToLoadedMaterial()` | 204 |  |

#### `YamaEngine.Assets.LoadedObjModel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/ObjImporter.cs:230`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / OBJ 加载后的完整模型数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 233 | summary>模型名称。</summary> |
| `List<ObjObject> Objects` | 236 | summary>子对象/组列表（每个 object/group 对应一个子网格）。</summary> |
| `Dictionary<string, ObjMaterial> Materials` | 239 | summary>解析出的所有材质。</summary> |
| `int TotalVertexCount` | 242 | summary>总顶点数。</summary> |
| `int TotalTriangleCount` | 253 | summary>总三角形数。</summary> |
| `LoadedModel ToLoadedModel()` | 264 | summary>转换为引擎统一的 LoadedModel。</summary> |

#### `YamaEngine.Assets.ObjLoader`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/ObjImporter.cs:301`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / Wavefront OBJ 文件加载器。支持 .obj/.mtl 解析、多边形三角化、 / 索引展开为非索引顶点（因 OBJ 的 v/vt/vn 引用组合不固定）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static LoadedObjModel Load(string path)` | 308 | summary> |
| `static Dictionary<string, ObjMaterial> LoadMtl(string path)` | 328 | summary>仅解析 .mtl 材质文件。</summary> |
| `LoadedObjModel Model` | 913 |  |
| `List<Vector3> Positions = new()` | 914 |  |
| `List<Vector3> Normals = new()` | 915 |  |
| `List<Vector3> TexCoords = new()` | 916 |  |
| `List<ObjFaceVertex> FaceTriangles = new()` | 917 |  |
| `string? CurrentObjectName = null` | 918 |  |
| `string? CurrentGroupName = null` | 919 |  |
| `string CurrentMaterialName = string.Empty` | 920 |  |
| `ParseContext(LoadedObjModel model)` | 922 |  |

### 源文件 `YamaEngine/Assets/ObjectAnimationClip.cs`

该文件 92 行；下列 2 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`

#### `YamaEngine.Assets.ObjectKeyframe`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/ObjectAnimationClip.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 对象级动画关键帧：存储某个时间点的位置、旋转、缩放。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TimeSeconds` | 17 |  |
| `Vector3 Position` | 18 |  |
| `Quaternion Rotation` | 19 |  |
| `Vector3 Scale` | 20 |  |
| `ObjectKeyframe()` | 22 |  |
| `ObjectKeyframe(float time, Vector3 position, Quaternion rotation, Vector3 scale)` | 24 |  |

#### `YamaEngine.Assets.ObjectAnimationClip`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/ObjectAnimationClip.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 对象级动画剪辑：一组关键帧，描述 SceneObject 随时间变化的变换。 / 简化版，直接操作 SceneObject 的 Transform。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 39 |  |
| `float LengthSeconds` | 40 |  |
| `bool Looping` | 41 |  |
| `List<ObjectKeyframe> Keyframes` | 42 |  |
| `void AddKeyframe(float time, Vector3 position, Quaternion rotation, Vector3 scale)` | 45 | summary>添加关键帧并自动按时间排序。</summary> |
| `(Vector3 position, Quaternion rotation, Vector3 scale) Sample(float time)` | 53 | summary>在指定时间采样，返回插值后的变换。</summary> |

### 源文件 `YamaEngine/Assets/ObjectAnimatorComponent.cs`

该文件 93 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Assets.ObjectAnimatorComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/ObjectAnimatorComponent.cs:14`
- 继承/泛型尾缀：`: IAssetComponent`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 附加到 <see cref="SceneObject"/> 的简化动画组件。管理一个 <see cref="ObjectAnimationClip"/> 的播放状态， / 并在 Tick 中直接更新所属 SceneObject 的 Transform。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 16 |  |
| `ObjectAnimationClip? Clip` | 19 | summary>当前播放的动画剪辑。</summary> |
| `string ClipAssetPath` | 22 | summary>动画资产路径（可选，用于从文件加载）。</summary> |
| `bool PlayOnStart` | 25 | summary>是否启用自动播放。</summary> |
| `float Speed` | 28 | summary>动画播放速度倍率。</summary> |
| `bool IsPlaying` | 31 | summary>是否正在播放。</summary> |
| `float CurrentTime` | 34 | summary>当前播放时间（秒）。</summary> |
| `void Play()` | 40 | summary>开始播放。</summary> |
| `void Pause()` | 48 | summary>暂停播放。</summary> |
| `void Stop()` | 54 | summary>停止播放并回到起始位置。</summary> |
| `void Update(float deltaTime, SceneObject owner)` | 64 | summary> |

### 源文件 `YamaEngine/Assets/ResourceLoader.cs`

该文件 998 行；下列 7 个类型声明。
文件级 using（11）：`System`, `System.Collections.Concurrent`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Runtime.InteropServices`, `System.Threading`, `System.Threading.Tasks`, `YamaEngine.Assets.Importers`, `YamaEngine.Audio`, `YamaEngine.RHI`

#### `YamaEngine.Assets.ResourceRequest`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/ResourceLoader.cs:29`
- 继承/泛型尾缀：`: IComparable<ResourceRequest>`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 资源加载请求，描述加载任务的路径、类型、优先级和完成回调。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Path` | 32 | summary>资源虚拟路径</summary> |
| `AssetType Type` | 35 | summary>资源类型</summary> |
| `int Priority` | 38 | summary>加载优先级（数字越大越优先）</summary> |
| `Action<object?>? OnCompleted` | 41 | summary>加载完成回调，参数为加载结果对象或 null（失败时）</summary> |
| `Action<Exception?>? OnFailed` | 44 | summary>加载失败回调</summary> |
| `object? UserState` | 47 | summary>用户状态，用于关联上下文</summary> |
| `DateTime CreatedAt` | 50 | summary>请求创建时间</summary> |
| `bool IsCompleted` | 53 | summary>是否已完成</summary> |
| `CancellationToken CancellationToken` | 56 | summary>取消令牌</summary> |
| `ResourceRequest(string path, AssetType type, int priority = 0)` | 58 |  |
| `int CompareTo(ResourceRequest? other)` | 65 |  |

#### `YamaEngine.Assets.ResourceCache`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/ResourceLoader.cs:82`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / LRU（最近最少使用）资源缓存。 / 当缓存达到容量上限时，自动驱逐最久未使用的资源。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Count` | 90 | summary>缓存条目数量</summary> |
| `int MaxItems` | 99 | summary>缓存容量上限（条目数），0 表示无限制</summary> |
| `ResourceCache(int maxItems = 256)` | 101 |  |
| `object Resource` | 108 |  |
| `ulong SizeBytes` | 109 |  |
| `DateTime LastAccessTime` | 110 |  |
| `LinkedListNode<string> LruNode` | 111 |  |
| `void Add(string key, object resource, ulong sizeBytes = 0)` | 117 | summary> |
| `object? Get(string key)` | 154 | summary> |
| `T? Get<T>(string key) where T : class` | 175 | summary> |
| `bool Contains(string key)` | 183 | summary> |
| `bool Remove(string key)` | 192 | summary> |
| `void Clear()` | 212 | summary> |
| `ulong TotalSizeBytes` | 228 | summary> |
| `void Dispose()` | 256 |  |

#### `YamaEngine.Assets.LoadedTexture`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/ResourceLoader.cs:269`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 纹理加载结果，包含 GPU 纹理对象和元数据。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? GpuTexture` | 272 | summary>RHI GPU 纹理对象</summary> |
| `int Width` | 275 | summary>纹理宽度</summary> |
| `int Height` | 278 | summary>纹理高度</summary> |
| `int MipLevels` | 281 | summary>Mipmap 层数</summary> |
| `RHIFormat Format` | 284 | summary>纹理格式</summary> |
| `byte[]? PixelData` | 287 | summary>原始像素数据（CPU 端，可选择性保留）</summary> |
| `string SourcePath` | 290 | summary>源文件路径</summary> |
| `LoadedTexture(RHITexture? gpuTexture, int width, int height, int mipLevels,` | 292 |  |
| `void Dispose()` | 304 |  |

#### `YamaEngine.Assets.LoadedShader`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/ResourceLoader.cs:317`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 着色器加载结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string SourceCode` | 320 | summary>着色器源代码文本</summary> |
| `string EntryPoint` | 323 | summary>着色器入口函数名</summary> |
| `string ShaderModel` | 326 | summary>着色器模型（如 "vs_6_0"）</summary> |
| `string SourcePath` | 329 | summary>源文件路径</summary> |
| `LoadedShader(string sourceCode, string entryPoint, string shaderModel, string sourcePath)` | 331 |  |

#### `YamaEngine.Assets.LoadedAudio`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/ResourceLoader.cs:347`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 音频加载结果。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `byte[] Data` | 350 | summary>原始音频数据</summary> |
| `AudioFormat Format` | 353 | summary>音频格式</summary> |
| `int SampleRate` | 356 | summary>采样率</summary> |
| `int Channels` | 359 | summary>声道数</summary> |
| `int BitsPerSample` | 362 | summary>位深度</summary> |
| `string SourcePath` | 365 | summary>源文件路径</summary> |
| `LoadedAudio(byte[] data, AudioFormat format, int sampleRate, int channels,` | 367 |  |
| `void Dispose()` | 378 |  |

#### `YamaEngine.Assets.LoadedModel`

- 类别：`public class`
- 声明位置：`YamaEngine/Assets/ResourceLoader.cs:390`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 模型加载结果（占位实现）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 393 | summary>模型名称。</summary> |
| `List<LoadedNode> Nodes` | 396 | summary>节点层级列表（导入器填充）。</summary> |
| `RHIBuffer? VertexBuffer` | 399 | summary>顶点数据缓冲区（GPU）</summary> |
| `RHIBuffer? IndexBuffer` | 402 | summary>索引数据缓冲区（GPU）</summary> |
| `int VertexCount` | 405 | summary>顶点数量</summary> |
| `int IndexCount` | 408 | summary>索引数量</summary> |
| `int VertexStride` | 411 | summary>顶点步长</summary> |
| `List<ModelSubMesh> SubMeshes` | 414 | summary>子网格列表</summary> |
| `string SourcePath` | 417 | summary>源文件路径</summary> |
| `byte[]? RawVertexData` | 420 | summary>CPU 端交错顶点数据（导入器填充，可直接上传 GPU）。null 表示尚未生成或已上传后释放。</summary> |
| `byte[]? RawIndexData` | 423 | summary>CPU 端索引数据（导入器填充，可直接上传 GPU）。</summary> |
| `bool Use32BitIndices` | 426 | summary>是否使用 32 位索引；false 表示 16 位索引。</summary> |
| `List<LoadedMaterial> Materials` | 429 | summary>解析得到的材质列表（可选，导入器填充）。</summary> |
| `System.Numerics.Matrix4x4 RootTransform` | 432 | summary>模型根节点的本地变换矩阵（来自导入文件的节点层级）。</summary> |
| `LoadedModel(string sourcePath = "")` | 434 |  |
| `void Dispose()` | 439 |  |

#### `YamaEngine.Assets.ResourceLoader`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/ResourceLoader.cs:456`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 资源加载器，提供纹理、着色器、音频、模型的同步/异步加载。 / 内置 LRU 缓存和优先级驱动的后台加载队列。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ResourceCache Cache` | 468 | summary>资源缓存</summary> |
| `int PendingRequests` | 471 | summary>当前排队请求数</summary> |
| `RHIDevice Device` | 480 | summary>RHI 设备引用</summary> |
| `ResourceLoader(RHIDevice device, VFileSystem? vfs = null, int cacheSize = 256)` | 482 |  |
| `LoadedTexture LoadTexture(string path)` | 505 | summary> |
| `LoadedShader LoadShader(string path, string entryPoint = "main", string? shaderModel = null)` | 597 | summary> |
| `LoadedAudio LoadAudio(string path)` | 618 | summary> |
| `LoadedModel LoadModel(string path)` | 665 | summary> |
| `void LoadAsync(ResourceRequest request)` | 686 | summary> |
| `void LoadTextureAsync(string path, int priority = 0,` | 701 | summary> |
| `void LoadShaderAsync(string path, int priority = 0,` | 715 | summary> |
| `string EntryPoint` | 729 |  |
| `string? ShaderModel` | 730 |  |
| `static int CalculateMipLevels(int width, int height)` | 800 | summary> |
| `int SampleRate` | 878 |  |
| `int Channels` | 879 |  |
| `int BitsPerSample` | 880 |  |
| `bool IsFloat` | 881 |  |
| `bool Unload(string path)` | 965 | summary> |
| `void UnloadAll()` | 973 | summary> |
| `void Dispose()` | 984 |  |

### 源文件 `YamaEngine/Assets/ScriptComponent.cs`

该文件 247 行；下列 3 个类型声明。
文件级 using（8）：`Microsoft.CodeAnalysis.CSharp.Scripting`, `Microsoft.CodeAnalysis.Scripting`, `System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Threading.Tasks`, `YamaEngine.Input`

#### `YamaEngine.Assets.ScriptGlobals`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/ScriptComponent.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 提供给 C# 脚本的全局对象。脚本可通过 <c>Owner</c>、<c>DeltaTime</c>、<c>Input</c> 等访问引擎状态。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SceneObject Owner` | 22 | summary>当前脚本所属的场景对象。</summary> |
| `float DeltaTime` | 25 | summary>帧间隔时间（秒）。</summary> |
| `ScriptInput Input` | 28 | summary>简化输入 API。</summary> |
| `void Log(object? message)` | 31 | summary>打印日志。</summary> |

#### `YamaEngine.Assets.ScriptInput`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/ScriptComponent.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 脚本可用的简化输入 API。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsKeyDown(string key)` | 44 | summary>检查指定按键是否被按下。</summary> |
| `bool IsKeyPressed(string key)` | 53 | summary>检查指定按键是否在当前帧被按下（边缘触发）。</summary> |

#### `YamaEngine.Assets.ScriptComponent`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/ScriptComponent.cs:69`
- 继承/泛型尾缀：`: IAssetComponent`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 附加到 <see cref="SceneObject"/> 的轻量级脚本组件。使用 Roslyn C# Scripting 在运行时编译执行脚本代码。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 71 |  |
| `string ScriptAssetPath` | 74 | summary>.cs 脚本文件路径（可选）。</summary> |
| `string ScriptText` | 77 | summary>内联脚本内容（优先于文件）。</summary> |
| `bool Enabled` | 80 | summary>是否启用。</summary> |
| `string LastError` | 83 | summary>上次编译的诊断信息。</summary> |
| `void OnStart()` | 99 | summary> |
| `void OnUpdate(float dt)` | 108 | summary> |
| `void OnDestroy()` | 129 | summary> |
| `void Update(float deltaTime, SceneObject owner)` | 144 | summary> |
| `bool Compile()` | 157 | summary> |
| `bool CompileAndRun()` | 199 | summary> |
| `void Tick(float dt, SceneObject owner)` | 220 | summary> |
| `Task<bool> CompileAsync()` | 228 | summary> |

### 源文件 `YamaEngine/Assets/glTFImporter.cs`

该文件 1050 行；下列 20 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Text`, `System.Text.Json`

#### `YamaEngine.Assets.GlbHeader`

- 类别：`public struct`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / GLB 文件头结构（12字节）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Magic` | 28 | summary>GLB 魔数 "glTF"（0x46546C67）。</summary> |
| `uint DataLength` | 31 | summary>GLB 文件总字节长度（含 header）。</summary> |
| `uint FormatVersion` | 34 | summary>glTF 格式版本（2）。</summary> |
| `static readonly uint GlbMagic = 0x46546C67; // "glTF" little-endian` | 36 |  |
| `static GlbHeader Read(byte[] data)` | 39 | summary>从字节流读取 GLB header。</summary> |

#### `YamaEngine.Assets.GlbChunk`

- 类别：`public struct`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / GLB chunk 结构。glB 格式由多个 chunk 组成（JSON chunk + BIN chunk）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint ChunkLength` | 59 | summary>chunk 数据长度（字节数，不含本字段）。</summary> |
| `uint ChunkType` | 62 | summary>chunk 类型：0x4E4F534A（JSON）或 0x004E4942（BIN）。</summary> |
| `int DataOffset` | 65 | summary>chunk 起始偏移（数据段，不含 8 字节 chunk header）。</summary> |
| `static readonly uint JsonChunkType = 0x4E4F534A; // "JSON"` | 67 |  |
| `static readonly uint BinChunkType = 0x004E4942;  // "BIN\0"` | 68 |  |

#### `YamaEngine.Assets.GlTFModel`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:78`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / glTF 文档根对象。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GlTFAsset? Asset` | 80 |  |
| `List<GlTFScene>? Scenes` | 81 |  |
| `int? DefaultScene` | 82 |  |
| `List<GlTFNode>? Nodes` | 83 |  |
| `List<GlTFMesh>? Meshes` | 84 |  |
| `List<GlTFAccessor>? Accessors` | 85 |  |
| `List<GlTFBufferView>? BufferViews` | 86 |  |
| `List<GlTFBuffer>? Buffers` | 87 |  |
| `List<GlTFMaterial>? Materials` | 88 |  |
| `List<GlTFTexture>? Textures` | 89 |  |
| `List<GlTFImage>? Images` | 90 |  |
| `List<GlTFTextureInfo>? TextureSamplers` | 91 |  |

#### `YamaEngine.Assets.GlTFAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Version` | 96 |  |
| `string? Generator` | 97 |  |
| `string? Copyright` | 98 |  |

#### `YamaEngine.Assets.GlTFScene`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:101`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<int>? Nodes` | 103 |  |
| `string? Name` | 104 |  |

#### `YamaEngine.Assets.GlTFNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:107`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<int>? Children` | 109 |  |
| `float[]? Translation` | 110 |  |
| `float[]? Rotation` | 111 |  |
| `float[]? Scale` | 112 |  |
| `float[]? Matrix` | 113 |  |
| `int? Mesh` | 114 |  |
| `int? Skin` | 115 |  |
| `int? Camera` | 116 |  |
| `string? Name` | 117 |  |

#### `YamaEngine.Assets.GlTFMesh`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:120`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<GlTFPrimitive>? Primitives` | 122 |  |
| `List<float[]>? Weights` | 123 |  |
| `string? Name` | 124 |  |

#### `YamaEngine.Assets.GlTFPrimitive`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Dictionary<string, int>? Attributes` | 129 |  |
| `int? Indices` | 130 |  |
| `int? Material` | 131 |  |
| `string? Mode` | 132 |  |

#### `YamaEngine.Assets.GlTFAccessor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:135`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BufferView` | 137 |  |
| `int ByteOffset` | 138 |  |
| `int ComponentType` | 139 |  |
| `bool Normalized` | 140 |  |
| `int Count` | 141 |  |
| `string? Type` | 142 |  |
| `float[]? Max` | 143 |  |
| `float[]? Min` | 144 |  |
| `Dictionary<string, object>? Sparse` | 145 |  |
| `int GetNumComponents()` | 148 | summary>每个完整元素的组件数量（标量=1, VEC2=2, VEC3=3, VEC4=4, ...）。</summary> |
| `int GetComponentSize()` | 164 | summary>单个组件的字节大小。</summary> |
| `bool IsUnsignedInt` | 177 | summary>组件类型是否为无符号整型（用于索引解析）。</summary> |
| `bool IsUnsignedShort` | 178 |  |
| `bool IsUnsignedByte` | 179 |  |
| `bool IsFloat` | 180 |  |

#### `YamaEngine.Assets.GlTFBufferView`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:183`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Buffer` | 185 |  |
| `int ByteOffset` | 186 |  |
| `int ByteStride` | 187 |  |
| `int ByteLength` | 188 |  |
| `int? Target` | 189 |  |

#### `YamaEngine.Assets.GlTFBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:192`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ByteLength` | 194 |  |
| `string? Uri` | 195 |  |

#### `YamaEngine.Assets.GlTFMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:202`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Name` | 204 |  |
| `GlTFPBRMetallicRoughness? PbrMetallicRoughness` | 205 |  |
| `GlTFTextureInfo? NormalTexture` | 206 |  |
| `GlTFTextureInfo? OcclusionTexture` | 207 |  |
| `GlTFTextureInfo? EmissiveTexture` | 208 |  |
| `float[]? EmissiveFactor` | 209 |  |
| `string? AlphaMode` | 210 |  |
| `double? AlphaCutoff` | 211 |  |
| `bool? DoubleSided` | 212 |  |

#### `YamaEngine.Assets.GlTFPBRMetallicRoughness`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:215`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float[]? BaseColorFactor` | 217 |  |
| `double? MetallicFactor` | 218 |  |
| `double? RoughnessFactor` | 219 |  |
| `GlTFTextureInfo? BaseColorTexture` | 220 |  |
| `GlTFTextureInfo? MetallicRoughnessTexture` | 221 |  |

#### `YamaEngine.Assets.GlTFTextureInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:224`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index` | 226 |  |
| `int? TexCoord` | 227 |  |

#### `YamaEngine.Assets.GlTFTexture`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:230`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int? Source` | 232 |  |
| `int? Sampler` | 233 |  |
| `string? Name` | 234 |  |

#### `YamaEngine.Assets.GlTFImage`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:237`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Assets`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string? Uri` | 239 |  |
| `string? MimeType` | 240 |  |
| `int? BufferView` | 241 |  |
| `string? Name` | 242 |  |

#### `YamaEngine.Assets.ModelSubMesh`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:252`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 加载后的子网格数据（单个 primitive）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 255 | summary>子网格名称。</summary> |
| `float[] Positions` | 258 | summary>顶点位置数据（每3个float为一个顶点）。</summary> |
| `float[]? Normals` | 261 | summary>法线数据（每3个float为一个法线，可选）。</summary> |
| `float[]? TexCoords0` | 264 | summary>纹理坐标数据（每2个float为一个UV，可选）。</summary> |
| `uint[] Indices` | 267 | summary>索引数据（uint 或 ushort，取决于 glTF accessor 组件类型）。</summary> |
| `int IndexStart` | 270 | summary>索引起始偏移（相对整个网格索引缓冲）。</summary> |
| `int VertexCount` | 273 | summary>顶点数量。</summary> |
| `int IndexCount` | 277 |  |
| `int TriangleCount` | 284 | summary>三角形数量。</summary> |
| `bool Use32BitIndices` | 287 | summary>索引是否为32位（uint）。</summary> |
| `int MaterialIndex` | 290 | summary>关联材质索引（在原始 glTF 中）。</summary> |
| `LoadedMaterial Material` | 293 | summary>材质参数。</summary> |

#### `YamaEngine.Assets.LoadedMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:299`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 加载后的材质数据（PBR）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 301 |  |
| `Vector4 BaseColorFactor` | 304 | summary>基础颜色因子 [R, G, B, A]，默认白色不透明。</summary> |
| `float MetallicFactor` | 307 | summary>金属度因子 (0.0 = 非金属, 1.0 = 金属)。</summary> |
| `float RoughnessFactor` | 310 | summary>粗糙度因子 (0.0 = 光滑, 1.0 = 粗糙)。</summary> |
| `Vector3 EmissiveFactor` | 313 | summary>自发光颜色。</summary> |
| `string AlphaMode` | 316 | summary>AlphaMode (OPAQUE/MASK/BLEND)。</summary> |
| `float AlphaCutoff` | 319 | summary>Alpha 裁剪阈值。</summary> |
| `bool DoubleSided` | 322 | summary>是否双面渲染。</summary> |
| `string? BaseColorTexturePath` | 325 | summary>基础颜色贴图路径（可选）。</summary> |
| `string? NormalTexturePath` | 328 | summary>法线贴图路径（可选）。</summary> |
| `string? MetallicRoughnessTexturePath` | 331 | summary>金属度/粗糙度贴图路径（可选）。</summary> |

#### `YamaEngine.Assets.LoadedNode`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:341`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / 加载后的节点（含世界变换矩阵）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 343 |  |
| `Matrix4x4 LocalTransform` | 344 |  |
| `Matrix4x4 WorldTransform` | 345 |  |
| `int MeshIndex` | 346 |  |
| `List<int> ChildIndices` | 347 |  |

#### `YamaEngine.Assets.GlTFLoader`

- 类别：`public static class`
- 声明位置：`YamaEngine/Assets/glTFImporter.cs:357`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Assets`
- 源码注释摘要：summary> / glTF 2.0 加载器。支持 .gltf（JSON + 外部 .bin/.texture）和 .glb（二进制容器）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static LoadedModel Load(string path)` | 367 | summary> |

