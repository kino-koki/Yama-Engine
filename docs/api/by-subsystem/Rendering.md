# API 参考 · Rendering

> 源码目录 `Rendering` 下 127 个 C# 文件、1214 个类型声明、9341 个公开/受保护成员签名。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| C# 文件 | 127 |
| 类型声明 | 1214 |
| 公开/受保护成员 | 9341 |
| 带 XML/行注释的类型 | 764 |
| 源码行数（含注释与空行） | 99291 |
| 涉及命名空间 | 4 |

---

## 本组命名空间

- `YamaEngine.Rendering` — 1192 个类型
- `YamaEngine.RHI` — 11 个类型
- `YamaEngine.Rendering.Water.Real` — 10 个类型
- `YamaEngine.Rendering.Water.Real.Tests` — 1 个类型

## 类型与成员

### 源文件 `YamaEngine/Rendering/AdaptiveQualitySystem.cs`

该文件 672 行；下列 5 个类型声明。
文件级 using（2）：`System`, `System.Collections.Generic`

#### `YamaEngine.Rendering.QualityLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/AdaptiveQualitySystem.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 渲染质量等级。每个等级对应一组预配置的渲染参数。 / /summary>

#### `YamaEngine.Rendering.DegradationStep`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/AdaptiveQualitySystem.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 质量降级策略步骤。当 GPU 时间超标时，按此顺序逐步降级。 / /summary>

#### `YamaEngine.Rendering.QualityPreset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AdaptiveQualitySystem.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 质量预设: 定义每个质量等级对应的渲染参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `QualityLevel Level` | 79 | summary>质量等级。</summary> |
| `float ResolutionScale` | 81 | summary>分辨率缩放因子。</summary> |
| `int ShadowMapSize` | 83 | summary>阴影贴图分辨率。</summary> |
| `int ShadowCascadeCount` | 85 | summary>阴影级联数量。</summary> |
| `bool EnableSSAO` | 87 | summary>是否启用 SSAO。</summary> |
| `int SSAOSampleCount` | 89 | summary>SSAO 采样数。</summary> |
| `bool EnableBloom` | 91 | summary>是否启用 Bloom。</summary> |
| `bool EnableMotionBlur` | 93 | summary>是否启用运动模糊。</summary> |
| `bool EnableTAA` | 95 | summary>是否启用 TAA。</summary> |
| `int LODBias` | 97 | summary>LOD 偏移 (0=最高细节)。</summary> |
| `int TextureMipBias` | 99 | summary>纹理 Mip 偏移。</summary> |
| `int MaxLights` | 101 | summary>最大光源数量。</summary> |
| `int AAMethod` | 103 | summary>抗锯齿方法 (0=FXAA, 1=TAA, 2=TSR)。</summary> |
| `static QualityPreset GetPreset(QualityLevel level)` | 106 | summary>获取内置质量预设。</summary> |

#### `YamaEngine.Rendering.AdaptiveQualityState`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/AdaptiveQualitySystem.cs:199`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 当前自适应质量系统的状态快照，用于 UI 显示或调试。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `QualityLevel CurrentQualityLevel` | 202 | summary>当前质量等级。</summary> |
| `float ResolutionScale` | 204 | summary>当前分辨率缩放。</summary> |
| `float SmoothedGPUTimeMs` | 206 | summary>平滑后的 GPU 时间 (毫秒)。</summary> |
| `float TargetFrameTimeMs` | 208 | summary>目标帧时间 (毫秒)。</summary> |
| `float CurrentFPS` | 210 | summary>帧率 (FPS)。</summary> |
| `bool IsDegrading` | 212 | summary>是否正在降级。</summary> |
| `DegradationStep ActiveDegradations` | 214 | summary>已启用的降级步骤。</summary> |
| `int OverBudgetFrames` | 216 | summary>连续超标帧数。</summary> |
| `int UnderBudgetFrames` | 218 | summary>连续低于预算帧数。</summary> |

#### `YamaEngine.Rendering.AdaptiveQualitySystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AdaptiveQualitySystem.cs:230`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 自适应质量系统: 根据实时 GPU 帧时间动态调整渲染分辨率和渲染质量， / 确保帧率稳定在目标范围内。使用指数移动平均 (EMA) 平滑输入，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void SetTargetFrameRate(int fps)` | 239 | summary>设置目标帧率 (FPS)。</summary> |
| `void SetMinResolutionScale(float scale)` | 245 | summary>设置最小分辨率缩放下限。</summary> |
| `void SetMaxResolutionScale(float scale)` | 251 | summary>设置最大分辨率缩放上限。</summary> |
| `void AttachToPipeline(WorldRenderPipeline pipeline)` | 257 | summary>将自适应质量系统挂接到渲染管线。</summary> |
| `WorldRenderPipeline? AttachedPipeline` | 263 | summary>当前挂接的渲染管线 (可能为 null)。</summary> |
| `event Action<float>? OnResolutionScaleChanged` | 298 | summary> |
| `event Action<QualityLevel>? OnQualityLevelChanged` | 303 | summary> |
| `event Action<DegradationStep>? OnDegradationChanged` | 308 | summary> |
| `float TargetGPUTime` | 315 | summary>目标帧时间 (毫秒)。默认 16.67ms (60fps)。</summary> |
| `float MinResolutionScale` | 322 | summary>最低分辨率缩放因子。默认 0.5。</summary> |
| `float MaxResolutionScale` | 329 | summary>最高分辨率缩放因子。默认 1.5。</summary> |
| `float ResolutionScale` | 336 | summary>当前分辨率缩放因子。</summary> |
| `QualityLevel CurrentQualityLevel` | 339 | summary>当前质量等级。</summary> |
| `float SmoothedGPUTimeMs` | 342 | summary>平滑后的 GPU 时间 (毫秒)。</summary> |
| `QualityPreset CurrentPreset` | 345 | summary>当前质量预设。</summary> |
| `float CurrentFPS` | 348 | summary>当前帧率 (基于平滑 GPU 时间)。</summary> |
| `void Update(float gpuTimeMs, float deltaTime)` | 359 | summary> |
| `void SetResolutionScaleManual(float scale)` | 538 | summary> |
| `void SetQualityLevel(QualityLevel level)` | 554 | summary> |
| `void AutoDetectQualityLevel(float targetFPS)` | 577 | summary> |
| `AdaptiveQualityState GetState()` | 597 | summary> |
| `float GetAverageGPUTime()` | 616 | summary> |
| `float GetGPUTimePercentile(float percentile)` | 629 | summary> |
| `void Reset()` | 646 | summary> |
| `override string ToString()` | 664 | summary> |

### 源文件 `YamaEngine/Rendering/AdditionalEffectShadersGLSL.cs`

该文件 236 行；下列 1 个类型声明。

#### `YamaEngine.Rendering.AdditionalEffectShadersGLSL`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AdditionalEffectShadersGLSL.cs:16`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>附加效果真实 GLSL shader 源码。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string SsgiFragmentShader = @"#version 450 core` | 20 |  |
| `const string ContactShadowsFragmentShader = @"#version 450 core` | 86 |  |
| `const string TaaFragmentShader = @"#version 450 core` | 122 |  |
| `const string LensFlareFragmentShader = @"#version 450 core` | 161 |  |
| `const string VignetteFragmentShader = @"#version 450 core` | 196 |  |
| `const string ChromaticAberrationFragmentShader = @"#version 450 core` | 216 |  |

### 源文件 `YamaEngine/Rendering/AdvancedPBRShading.cs`

该文件 896 行；下列 12 个类型声明。
文件级 using（6）：`System`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.Core`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.PBRMath`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AdvancedPBRShading.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>PBR 着色常用数学工具。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float ClampEps(float x, float eps = 1e-5f)` | 37 | summary>Clamp to [eps, 1-eps]。</summary> |
| `static Vector3 SchlickFresnel(float cosTheta, Vector3 f0)` | 40 | summary>Schlick Fresnel 近似。</summary> |
| `static float SchlickFresnel(float cosTheta, float f0)` | 48 | summary>Schlick Fresnel (标量F0)。</summary> |
| `static float PerceptualRoughnessToAlpha(float perceptualRoughness)` | 56 | summary>粗糙度重映射: perceptualRoughness -> alpha。</summary> |
| `static float AlphaToPerceptualRoughness(float alpha)` | 62 | summary>Alpha -> perceptualRoughness。</summary> |
| `static Vector3 SphericalToDirection(float cosTheta, float sinTheta, float phi)` | 68 | summary>球面坐标（theta, phi）到方向向量。</summary> |
| `static void GetAnisotropicDirections(` | 74 | summary>各向异性方向。</summary> |

#### `YamaEngine.Rendering.AdvancedMaterialParameters`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/AdvancedPBRShading.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>高级PBR材质参数（完整迪士尼原则化材质）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 BaseColor` | 90 | summary>基础色（反照率, linear sRGB）。</summary> |
| `float PerceptualRoughness` | 92 | summary>感知粗糙度 [0,1]。</summary> |
| `float Metallic` | 94 | summary>金属度 [0,1]。</summary> |
| `float Subsurface` | 96 | summary>次表面散射权重 (subsurface, Disney diffuse中的SSS项)。</summary> |
| `Vector3 SubsurfaceColor` | 98 | summary>次表面颜色。</summary> |
| `float Sheen` | 100 | summary>光泽层强度 (Sheen)。</summary> |
| `Vector3 SheenColor` | 102 | summary>光泽层颜色。</summary> |
| `float Clearcoat` | 104 | summary>Clearcoat强度。</summary> |
| `float ClearcoatGloss` | 106 | summary>Clearcoat粗糙度。</summary> |
| `float Anisotropy` | 108 | summary>各向异性强度 [-1, 1]（负值=沿Bitangent拉伸）。</summary> |
| `float AnisotropyRotation` | 110 | summary>各向异性旋转角度（弧度）。</summary> |
| `float ThinFilmThickness` | 112 | summary>薄膜干涉厚度 (nm)。</summary> |
| `float Transmission` | 114 | summary>透射率 (Transmission, 用于玻璃/水等材质)。</summary> |
| `float IOR` | 116 | summary>IOR (折射率)。</summary> |
| `float Thickness` | 118 | summary>厚度 (用于次表面散射的传输近似)。</summary> |
| `Vector3 ScatterColor` | 120 | summary>散射系数 (Scatter)。</summary> |
| `float AttenuationDistance` | 122 | summary>衰减距离。</summary> |
| `int MaterialType` | 124 | summary>材质类型 (0=Standard, 1=Cloth, 2=Eye, 3=Hair)。</summary> |
| `float ClothWrap` | 126 | summary>布料颜色绕射角度（wrap, 用于Cloth）。</summary> |
| `Vector3 IrisColor` | 128 | summary>虹膜参数（用于Eye shading）。</summary> |
| `float IrisDepth` | 130 | summary>虹膜深度偏移。</summary> |
| `float LimbalRingIntensity` | 132 | summary>Limbal Ring 强度。</summary> |
| `float CausticIntensity` | 134 | summary>焦散强度。</summary> |
| `static AdvancedMaterialParameters CreateDefault()` | 137 | summary>创建默认标准材质。</summary> |

#### `YamaEngine.Rendering.GGXNDF`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AdvancedPBRShading.cs:171`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GGX (Trowbridge-Reitz) 法线分布函数 (NDF)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Evaluate(float alpha, float NdotH)` | 174 | summary>标准 GGX NDF: D(h) = alpha^2 / (pi * (NdotH^2 * (alpha^2 - 1) + 1)^2)。</summary> |
| `static float SmithG(float alpha, float NdotV, float NdotL)` | 183 | summary>Smith G 函数 (联合遮蔽-阴影项)。</summary> |
| `static float SmithG1(float alpha, float NdotV)` | 194 | summary>Smith G1 (单方向遮蔽函数)。</summary> |
| `static float SmithG1HeightCorrelated(float alpha, float NdotV, float NdotL)` | 202 | summary>Smith G1 高度相关版本（更精确）。</summary> |
| `static float AnisotropicEvaluate(float alphaT, float alphaB, float NdotH, float TdotH, float BdotH)` | 216 | summary>各向异性 GGX NDF。</summary> |
| `static float AnisotropicG1(float alphaT, float alphaB, Vector3 direction,` | 226 | summary>各向异性 Smith G1。</summary> |

#### `YamaEngine.Rendering.DisneyPrincipledBRDF`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AdvancedPBRShading.cs:243`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>迪士尼原则化 BRDF 完整实现。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 Evaluate(` | 258 | summary>完整迪士尼 BRDF 求值。</summary> |
| `static Vector3 ComputeThinFilmF0(float thickness, float ior)` | 404 | summary>计算薄膜干涉的F0偏移。</summary> |

#### `YamaEngine.Rendering.BurleyDiffuse`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AdvancedPBRShading.cs:434`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Burley Normalized Diffuse（原迪士尼漫反射，含次表面散射近似项）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 Evaluate(` | 443 | summary>Disney/Burley 漫反射项。</summary> |

#### `YamaEngine.Rendering.SubsurfaceScattering`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AdvancedPBRShading.cs:477`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>次表面散射传输剖面近似（基于薄板模型）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 EvaluateTransmission(` | 484 | summary>传输剖面计算: 基于Disney的translucency参数。</summary> |
| `static Vector3 ScreenSpaceSubsurfaceApprox(` | 511 | summary>屏幕空间次表面散射近似 (Screen-Space Subsurface)。</summary> |

#### `YamaEngine.Rendering.CharlieSheen`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AdvancedPBRShading.cs:573`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Charlie Sheen 光泽层 NDF。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Evaluate(float sheen, Vector3 sheenColor, float NdotH, float NdotV, float NdotL)` | 580 | summary>Charlie NDF (用于布料光泽的高光分布)。</summary> |

#### `YamaEngine.Rendering.ClothShading`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AdvancedPBRShading.cs:602`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>布料着色模型 (Cloth Shading)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 Evaluate(` | 612 | summary>布料着色完整求值。</summary> |

#### `YamaEngine.Rendering.EyeShading`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AdvancedPBRShading.cs:651`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>眼睛着色模型 (Eye Shading)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 Evaluate(` | 660 | summary>眼睛着色完整求值。</summary> |
| `static Vector3 RefractApprox(Vector3 incident, Vector3 normal, float ior)` | 707 | summary>虹膜折射的Snell定律近似。</summary> |

#### `YamaEngine.Rendering.MaterialLayering`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AdvancedPBRShading.cs:729`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>材质分层系统: Top Coat / Base Coat 叠加。</summary> / remarks> / 实现多层材质的能量守恒叠加:

#### `YamaEngine.Rendering.MaterialLayer`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/AdvancedPBRShading.cs:732`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>材质层描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AdvancedMaterialParameters Material` | 735 | summary>材质参数。</summary> |
| `float Thickness` | 737 | summary>层厚度 (0=无厚度/透明, 1=完全不透明)。</summary> |
| `float LayerIOR` | 739 | summary>层IOR (影响Fresnel和折射)。</summary> |
| `static Vector3 EvaluateLayered(` | 751 | summary>计算两层材质的能量守恒叠加。</summary> |
| `static Vector3 EvaluateMultiLayer(` | 806 | summary>计算多层（超过2层）材质叠加。</summary> |

#### `YamaEngine.Rendering.AdvancedPBRCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/AdvancedPBRShading.cs:868`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 BaseColor` | 870 |  |
| `float PerceptualRoughness` | 871 |  |
| `float Metallic` | 872 |  |
| `float Subsurface` | 873 |  |
| `float Sheen` | 874 |  |
| `float Clearcoat` | 875 |  |
| `Vector3 SubsurfaceColor` | 876 |  |
| `float ClearcoatGloss` | 877 |  |
| `Vector3 SheenColor` | 878 |  |
| `float Anisotropy` | 879 |  |
| `float AnisotropyRotation` | 880 |  |
| `float ThinFilmThickness` | 881 |  |
| `float Transmission` | 882 |  |
| `float IOR` | 883 |  |
| `float Thickness` | 884 |  |
| `float AttenuationDistance` | 885 |  |
| `Vector3 ScatterColor` | 886 |  |
| `int MaterialType` | 887 |  |
| `float ClothWrap` | 888 |  |
| `Vector3 IrisColor` | 889 |  |
| `float IrisDepth` | 890 |  |
| `float LimbalRingIntensity` | 891 |  |
| `float CausticIntensity` | 892 |  |
| `float Padding1` | 893 |  |
| `float Padding2` | 894 |  |

### 源文件 `YamaEngine/Rendering/AdvancedShadowPipeline.cs`

该文件 1274 行；下列 13 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.AdvancedShadowQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/AdvancedShadowPipeline.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>高级阴影质量档位。</summary>

#### `YamaEngine.Rendering.ShadowLODMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/AdvancedShadowPipeline.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>阴影 LOD 模式。</summary>

#### `YamaEngine.Rendering.PointLightShadowMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/AdvancedShadowPipeline.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>点光源阴影模式。</summary>

#### `YamaEngine.Rendering.AdvancedShadowConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AdvancedShadowPipeline.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：32
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>高级阴影配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AdvancedShadowQuality Quality = AdvancedShadowQuality.High` | 65 |  |
| `int CascadeCount = 4` | 68 |  |
| `int ShadowMapSize = 2048` | 69 |  |
| `float ShadowDistance = 200.0f` | 70 |  |
| `float LogSplitWeight = 0.8f` | 71 |  |
| `bool EnableLiSPSM = true` | 72 |  |
| `float LiSPSMWarpFactor = 0.8f` | 73 |  |
| `bool EnableAutoBias = true` | 74 |  |
| `float BaseDepthBias = 0.0005f` | 75 |  |
| `float SlopeScaledBias = 1.5f` | 76 |  |
| `float NormalOffset = 0.5f` | 77 |  |
| `bool EnableTexelSnapping = true` | 78 |  |
| `ShadowFilterMethod SoftShadowMethod = ShadowFilterMethod.PCSS` | 81 |  |
| `float PCSSSearchRadius = 8.0f` | 82 |  |
| `float PCSSPenumbraScale = 1.0f` | 83 |  |
| `float VSMLightBleedingReduction = 0.2f` | 84 |  |
| `float EVSMPositiveExponent = 40.0f` | 85 |  |
| `float EVSMNegativeExponent = 5.0f` | 86 |  |
| `int MSMMomentCount = 4` | 87 |  |
| `PointLightShadowMode PointLightMode = PointLightShadowMode.Cubemap` | 90 |  |
| `int PointLightShadowSize = 1024` | 91 |  |
| `float PointLightShadowDistance = 50.0f` | 92 |  |
| `bool EnableSpatialFilter = true` | 95 |  |
| `int SpatialFilterRadius = 2` | 96 |  |
| `bool EnableTemporalAccumulation = true` | 97 |  |
| `float TemporalAlpha = 0.9f` | 98 |  |
| `bool EnableContactHardening = true` | 99 |  |
| `float ContactHardeningDistance = 5.0f` | 100 |  |
| `float CSMDisableDistance = 150.0f` | 103 |  |
| `float PointLightDisableDistance = 40.0f` | 104 |  |
| `bool EnableShadowLOD = true` | 105 |  |
| `void ApplyQualityPreset(AdvancedShadowQuality q)` | 107 |  |

#### `YamaEngine.Rendering.AdaptiveCascadeSplitter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AdvancedShadowPipeline.cs:144`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 自适应级联分割: 基于场景深度分布自动计算级联边界, / 结合对数划分 (远处精度好) 和线性划分 (近处精度好)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static (float near, float far)[] ComputeSplits(` | 155 | summary> |
| `static Vector3 ComputeTexelSnapOffset(in Vector3 lightPos, in Matrix4x4 lightView,` | 217 | summary>计算 Texel Snapping 偏移 (稳定投影)。</summary> |

#### `YamaEngine.Rendering.LiSPSMCalculator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AdvancedShadowPipeline.cs:244`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / liSPSM: 在光空间应用透视变换, 使近处物体获得更高的阴影贴图精度。 / 通过 warp 矩阵将深度分布不均匀问题转化为透视投影下的均匀分布。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Matrix4x4 ComputeLiSPSMMatrix(` | 249 | summary> |

#### `YamaEngine.Rendering.SoftShadowAlgorithms`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AdvancedShadowPipeline.cs:345`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 软阴影算法实现: PCSS, VSM, EVSM2, MSM。 / 提供 CPU 侧参考实现, GPU 着色器使用相同公式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float PCSS(in float[,] shadowMap, int smSize,` | 355 | summary> |
| `static float PCFFilter(in float[,] shadowMap, int smSize,` | 393 | summary>PCF (Percentage-Closer Filtering)。</summary> |
| `static float VSM(float mean, float variance, float depth, float lightBleedingReduction)` | 412 | summary>VSM: 使用切比雪夫不等式计算上界。</summary> |
| `static float EVSM2(float depth, float shadowDepth,` | 430 | summary>EVSM2: 指数映射解决漏光, 双通道 (正/负指数)。</summary> |
| `static (float mean, float variance) ComputeExponentialMoments(` | 451 | summary>计算指数映射后的均值和方差。</summary> |
| `static float MSM4(float depth, float m0, float m1, float m2, float m3,` | 476 | summary>MSM: 4 阶矩阴影图, 更精确的可见性近似。</summary> |
| `static float ContactHardening(float baseShadow, float distance,` | 552 | summary>接触硬化: 接触表面附近阴影更锐利。</summary> |

#### `YamaEngine.Rendering.PointLightShadowRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AdvancedShadowPipeline.cs:568`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 点光源阴影渲染: 支持 Cubemap (6 面) 和双抛物面 (2 面) 两种模式。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? CubemapDepth` | 577 | summary>Cubemap 深度纹理。</summary> |
| `RHITexture? DualParaboloidDepth` | 579 | summary>双抛物面深度纹理。</summary> |

#### `YamaEngine.Rendering.PointLightShadowConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/AdvancedShadowPipeline.cs:583`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 FaceViewMatrix0` | 585 |  |
| `Matrix4x4 FaceViewMatrix1` | 586 |  |
| `Matrix4x4 FaceViewMatrix2` | 587 |  |
| `Matrix4x4 FaceViewMatrix3` | 588 |  |
| `Matrix4x4 FaceViewMatrix4` | 589 |  |
| `Matrix4x4 FaceViewMatrix5` | 590 |  |
| `Vector3 LightPos` | 591 |  |
| `float FarPlane` | 592 |  |
| `float ShadowMapSize` | 593 |  |
| `PointLightShadowRenderer(RHIDevice device, AdvancedShadowConfig config)` | 597 |  |
| `void Initialize()` | 604 | summary>初始化资源。</summary> |
| `static Matrix4x4[] ComputeCubemapViewMatrices(in Vector3 lightPos)` | 640 | summary>计算 Cubemap 6 面的 ViewMatrix。</summary> |
| `static (Vector2 uv, int face) DualParaboloidEncode(in Vector3 dir)` | 654 | summary>双抛物面映射: 将方向向量编码到 2D UV + 面索引。</summary> |
| `static Vector3 DualParaboloidDecode(Vector2 uv, int face)` | 672 | summary>双抛物面解码: 从 UV + 面索引重建方向。</summary> |
| `static float SampleCubemapShadow(in float[,,] shadowDepth, int size,` | 691 | summary>查询 Cubemap 阴影可见性 (CPU 参考)。</summary> |
| `void Dispose()` | 726 |  |

#### `YamaEngine.Rendering.ShadowFilterEnhanced`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AdvancedShadowPipeline.cs:742`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 阴影过滤: 空间降噪 (深度感知), 时序累积 (多帧抖动), 接触硬化。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShadowFilterEnhanced(RHIDevice device, AdvancedShadowConfig config)` | 752 |  |
| `void Initialize(int width, int height)` | 759 | summary>初始化资源。</summary> |
| `void SpatialFilter(RHICommandList cmdList, RHITexture inputShadow,` | 793 | summary>空间降噪: 深度感知双边滤波。</summary> |
| `void TemporalAccumulate(RHICommandList cmdList, RHITexture currentShadow,` | 813 | summary>时序累积: 多帧抖动累积。</summary> |
| `static float SpatialBilateralWeight(float depthDiff, float normalDiff,` | 837 | summary>空间降噪双边权重 (CPU 参考)。</summary> |
| `void Dispose()` | 846 |  |

#### `YamaEngine.Rendering.ShadowLODSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AdvancedShadowPipeline.cs:863`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 阴影 LOD: 根据距离切换 CSM → 点光阴影 → 禁用。 / 近距离使用高精度 CSM, 中距离使用点光源阴影, 远距离禁用阴影。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShadowLODSystem(AdvancedShadowConfig config)` | 867 |  |
| `ShadowLODMode DetermineLOD(float distance, bool hasDirectionalLight, bool hasPointLight)` | 873 | summary>根据距离决定阴影 LOD 模式。</summary> |
| `float ComputeShadowFade(float distance, float fadeStart, float fadeEnd)` | 892 | summary>计算阴影淡化因子。</summary> |
| `float ComputeLODBlendWeight(float distance, float transitionStart, float transitionEnd)` | 900 | summary>计算 LOD 间的平滑过渡权重。</summary> |

#### `YamaEngine.Rendering.AdvancedShadowPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AdvancedShadowPipeline.cs:916`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 高级阴影管线主系统。组合 CSM 增强、软阴影、点光源阴影、阴影过滤和阴影 LOD, / 提供完整的实时阴影解决方案。

#### `YamaEngine.Rendering.AdvancedShadowConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/AdvancedShadowPipeline.cs:934`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：41
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 CascadeViewProj0` | 936 |  |
| `Matrix4x4 CascadeViewProj1` | 937 |  |
| `Matrix4x4 CascadeViewProj2` | 938 |  |
| `Matrix4x4 CascadeViewProj3` | 939 |  |
| `Matrix4x4 CascadeViewProj4` | 940 |  |
| `Matrix4x4 CascadeViewProj5` | 941 |  |
| `Matrix4x4 CascadeViewProj6` | 942 |  |
| `Matrix4x4 CascadeViewProj7` | 943 |  |
| `Vector4 CascadeSplits; // 最多 8 级, 每级一个 float (far)` | 944 |  |
| `Vector4 CascadeSplits2` | 945 |  |
| `float ShadowMapSize` | 946 |  |
| `float ShadowDistance` | 947 |  |
| `int CascadeCount` | 948 |  |
| `float DepthBias` | 949 |  |
| `float SlopeScaledBias` | 950 |  |
| `float NormalOffset` | 951 |  |
| `int SoftShadowMethod` | 952 |  |
| `float PCSSSearchRadius` | 953 |  |
| `float PCSSPenumbraScale` | 954 |  |
| `float VSMLightBleedingReduction` | 955 |  |
| `float EVSMPositiveExponent` | 956 |  |
| `float EVSMNegativeExponent` | 957 |  |
| `int EnableContactHardening` | 958 |  |
| `float ContactHardeningDistance` | 959 |  |
| `int EnableTemporalAccumulation` | 960 |  |
| `float TemporalAlpha` | 961 |  |
| `uint FrameIndex` | 962 |  |
| `AdvancedShadowConfig Config` | 967 | summary>配置。</summary> |
| `PointLightShadowRenderer PointLightRenderer` | 969 | summary>点光源阴影渲染器。</summary> |
| `ShadowFilterEnhanced ShadowFilter` | 971 | summary>阴影过滤器。</summary> |
| `ShadowLODSystem LODSystem` | 973 | summary>阴影 LOD 系统。</summary> |
| `RHITexture? CSMDepthArray` | 975 | summary>CSM 深度数组。</summary> |
| `(float near, float far)[] CascadeSplits` | 977 | summary>级联分割。</summary> |
| `AdvancedShadowPipeline(RHIDevice device, AdvancedShadowConfig? config = null)` | 979 |  |
| `void Initialize(int renderWidth, int renderHeight)` | 992 | summary>初始化系统。</summary> |
| `void UpdateCascades(in CameraData camera, float[]? depthHistogram = null)` | 1021 | summary>更新级联分割和矩阵。</summary> |
| `void RenderCSM(RHICommandList cmdList)` | 1131 | summary>渲染 CSM 阴影贴图。</summary> |
| `void Render(RHICommandList cmdList, in CameraData camera,` | 1145 | summary>执行完整的阴影管线: 渲染 + 过滤。</summary> |
| `void UpdateConstants(in CameraData camera, uint frameIndex)` | 1198 | summary>上传常量缓冲。</summary> |
| `float ComputeAutoBias(int cascadeIndex, float cascadeDistance)` | 1255 | summary>自动深度偏差调整: 基于级联距离和分辨率。</summary> |
| `void Dispose()` | 1265 |  |

### 源文件 `YamaEngine/Rendering/AdvancedVisibility.cs`

该文件 248 行；下列 10 个类型声明。
文件级 using（1）：`System.Numerics`

#### `YamaEngine.Rendering.HzbOcclusionBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AdvancedVisibility.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 11 |  |
| `int Height` | 12 |  |
| `int MipCount` | 13 |  |
| `HzbOcclusionBuffer(int width, int height)` | 15 |  |
| `void Clear(float depth)` | 24 |  |
| `void SetDepth(int x, int y, float depth)` | 38 |  |
| `void BuildMips()` | 44 |  |
| `bool IsOccluded(Vector2 screenMin, Vector2 screenMax, float objectNearDepth)` | 80 |  |

#### `YamaEngine.Rendering.GpuDrawCandidate`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AdvancedVisibility.cs:107`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 109 |  |
| `string MeshAssetPath` | 110 |  |
| `string MaterialAssetPath` | 111 |  |
| `Vector2 ScreenMin` | 112 |  |
| `Vector2 ScreenMax` | 113 |  |
| `float Depth` | 114 |  |
| `ulong SortKey` | 115 |  |
| `int InstanceCount` | 116 |  |
| `GpuDrawCandidate(string name, string meshAssetPath, string materialAssetPath)` | 118 |  |

#### `YamaEngine.Rendering.GpuDrawCommand`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AdvancedVisibility.cs:126`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 128 |  |
| `string MeshAssetPath` | 129 |  |
| `string MaterialAssetPath` | 130 |  |
| `int InstanceCount` | 131 |  |
| `ulong SortKey` | 132 |  |

#### `YamaEngine.Rendering.GpuDrivenDrawList`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AdvancedVisibility.cs:135`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<GpuDrawCommand> Commands` | 137 |  |
| `int InputCount` | 138 |  |
| `int OccludedCount` | 139 |  |
| `int VisibleCount` | 140 |  |

#### `YamaEngine.Rendering.GpuDrivenDrawListBuilder`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AdvancedVisibility.cs:143`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GpuDrivenDrawList Build(IEnumerable<GpuDrawCandidate> candidates, HzbOcclusionBuffer? hzb = null)` | 145 |  |

#### `YamaEngine.Rendering.AdvancedVisibilityStats`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AdvancedVisibility.cs:181`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void WriteTo(FrameStats stats, GpuDrivenDrawList drawList, SparseShadowAtlasPlan shadowPlan)` | 183 |  |

#### `YamaEngine.Rendering.SparseShadowAtlasRequest`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/Rendering/AdvancedVisibility.cs:197`
- 继承/泛型尾缀：`(string LightName, int RequestedPages, float Priority)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VSMAllocatedPage`

- 类别：`public sealed record`
- 声明位置：`YamaEngine/Rendering/AdvancedVisibility.cs:199`
- 继承/泛型尾缀：`(string LightName, int PageIndex, float Priority)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.SparseShadowAtlasPlan`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AdvancedVisibility.cs:201`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<VSMAllocatedPage> AllocatedPages` | 203 |  |
| `int PhysicalPageBudget` | 204 |  |
| `int RequestedPageCount` | 205 |  |
| `int EvictedPageCount` | 206 |  |

#### `YamaEngine.Rendering.SparseShadowAtlasScheduler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AdvancedVisibility.cs:209`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxPhysicalPages` | 211 |  |
| `SparseShadowAtlasScheduler(int maxPhysicalPages)` | 213 |  |
| `SparseShadowAtlasPlan Schedule(IEnumerable<SparseShadowAtlasRequest> requests)` | 219 |  |

### 源文件 `YamaEngine/Rendering/AtmosphereRenderer.cs`

该文件 2147 行；下列 16 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.AtmosphereSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：39
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Configuration for the atmosphere and sky rendering system. / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PlanetRadius = 6371000f` | 25 | summary>Planet radius in metres (Earth = 6371e3).</summary> |
| `float AtmosphereHeight = 100000f` | 27 | summary>Atmosphere thickness above the surface in metres.</summary> |
| `float RayleighScaleHeight = 8500f` | 29 | summary>Rayleigh scale height (m). Determines falloff of air density.</summary> |
| `float MieScaleHeight = 1200f` | 31 | summary>Mie scale height (m). Determines falloff of aerosol density.</summary> |
| `Vector3 RayleighScattering = new(5.802e-6f, 13.558e-6f, 33.100e-6f)` | 35 | summary>Rayleigh scattering coefficients at sea level (RGB).</summary> |
| `float MieScattering = 21e-6f` | 37 | summary>Mie scattering coefficient at sea level.</summary> |
| `float MieAbsorption = 1.2e-6f` | 39 | summary>Mie absorption coefficient at sea level.</summary> |
| `float MiePhaseG = 0.758f` | 41 | summary>Mie phase function asymmetry parameter g (forward scattering).</summary> |
| `Vector3 GroundAlbedo = new(0.3f, 0.3f, 0.3f)` | 43 | summary>Ground albedo for multi-bounce contributions.</summary> |
| `Vector3 SunDirection = Vector3.Normalize(new Vector3(0.5f, 0.6f, 0.4f))` | 47 | summary>Sun direction (normalized, points towards sun).</summary> |
| `float SunIlluminance = 100000f` | 49 | summary>Sun illuminance in lux.</summary> |
| `float SunAngularRadius = 0.00935f` | 51 | summary>Sun angular radius in radians (0.00935 for our sun).</summary> |
| `bool EnableAerialPerspective = true` | 55 | summary>Enables distance-based atmospheric fog tinting.</summary> |
| `float FogMaxDistance = 5000f` | 57 | summary>Maximum fog distance in world units.</summary> |
| `float FogDensity = 1.0f` | 59 | summary>Fog density multiplier.</summary> |
| `bool EnableClouds = true` | 63 | summary>Enables ray-marched volumetric cloud rendering.</summary> |
| `float CloudAltitudeStart = 1500f` | 65 | summary>Cloud layer start altitude (m).</summary> |
| `float CloudThickness = 3500f` | 67 | summary>Cloud layer thickness (m).</summary> |
| `int CloudRayMarchSteps = 64` | 69 | summary>Number of ray-march steps through the cloud layer.</summary> |
| `float CloudDensity = 1.0f` | 71 | summary>Cloud density multiplier.</summary> |
| `float CloudCoverage = 0.55f` | 73 | summary>Cloud coverage [0,1].</summary> |
| `Vector2 CloudWindDirection = new(1f, 0.2f)` | 75 | summary>Wind direction (horizontal).</summary> |
| `float CloudWindSpeed = 15f` | 77 | summary>Wind speed in m/s.</summary> |
| `bool EnableCloudShadows = true` | 79 | summary>Enables cloud shadow projection.</summary> |
| `bool EnableGodRays = true` | 83 | summary>Enables screen-space god-ray light shafts.</summary> |
| `int GodRaySamples = 64` | 85 | summary>Number of god-ray radial samples.</summary> |
| `float GodRayIntensity = 0.4f` | 87 | summary>God ray intensity.</summary> |
| `float GodRayDecay = 0.96f` | 89 | summary>God ray decay per sample.</summary> |
| `float GodRayExposure = 0.25f` | 91 | summary>God ray exposure weight.</summary> |
| `bool EnableOcean = true` | 95 | summary>Enables FFT-based ocean water rendering.</summary> |
| `int OceanFFTSize = 256` | 97 | summary>FFT grid resolution (must be power of 2).</summary> |
| `float OceanPatchSize = 2000f` | 99 | summary>Ocean patch size in world units.</summary> |
| `float OceanWindSpeed = 12f` | 101 | summary>Wind speed for wave spectrum (m/s).</summary> |
| `Vector2 OceanWindDirection = new(1f, 0f)` | 103 | summary>Wind direction for wave propagation.</summary> |
| `float OceanAmplitude = 1.0f` | 105 | summary>Wave amplitude scale.</summary> |
| `Vector3 OceanDeepColor = new(0.02f, 0.08f, 0.15f)` | 107 | summary>Deep water colour.</summary> |
| `Vector3 OceanShallowColor = new(0.1f, 0.4f, 0.5f)` | 109 | summary>Shallow water colour.</summary> |
| `float OceanChoppiness = 1.2f` | 111 | summary>Ocean choppiness for Gerstner waves.</summary> |
| `float OceanTimeScale = 1.0f` | 113 | summary>Time scale for wave animation.</summary> |

#### `YamaEngine.Rendering.AtmosphereLUT`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:121`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Precomputed atmosphere lookup tables. The transmittance LUT maps / (view zenith, view horizon) to a transmittance RGB; the multi-scatter

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? Transmittance` | 124 | summary>Transmittance LUT (2D texture, R16G16B16A16_Float).</summary> |
| `RHITexture? MultiScatter` | 126 | summary>Multi-scattering LUT (2D texture, R16G16B16A16_Float).</summary> |
| `RHITexture? SkyView` | 128 | summary>Sky-view LUT (2D texture storing sky radiance for all directions).</summary> |
| `RHITexture? AerialPerspective` | 130 | summary>Aerial-perspective LUT (3D texture storing transmittance × distance).</summary> |
| `RHIDescriptorHandle TransmittanceSRV` | 133 | summary>SRV handles for shader binding.</summary> |
| `RHIDescriptorHandle MultiScatterSRV` | 135 | summary>Multi-scatter SRV.</summary> |
| `RHIDescriptorHandle SkyViewSRV` | 137 | summary>Sky-view SRV.</summary> |
| `RHIDescriptorHandle AerialPerspectiveSRV` | 139 | summary>Aerial-perspective SRV.</summary> |
| `const int TransmittanceWidth = 256` | 142 | summary>Width of the transmittance LUT.</summary> |
| `const int TransmittanceHeight = 64` | 144 | summary>Height of the transmittance LUT.</summary> |
| `const int SkyViewWidth = 256` | 146 | summary>Width of the sky-view LUT.</summary> |
| `const int SkyViewHeight = 128` | 148 | summary>Height of the sky-view LUT.</summary> |
| `const int AerialWidth = 32` | 150 | summary>Width of the aerial-perspective LUT.</summary> |
| `const int AerialHeight = 32` | 152 | summary>Height of the aerial-perspective LUT.</summary> |
| `const int AerialDepth = 32` | 154 | summary>Depth slices of the aerial-perspective LUT.</summary> |

#### `YamaEngine.Rendering.AtmospherePhysics`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:163`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / CPU-side transmittance computation following the Bruneton &amp; Nakamae / precomputation method. Computes the optical depth along a ray from a

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float Epsilon = 1e-4f` | 166 | summary>Planet centre is at origin; altitude is measured from surface.</summary> |
| `static bool RayIntersectsGround(float r, float mu, float planetRadius)` | 172 | summary> |
| `static float RaySphereDistance(float r, float mu, float planetRadius, float atmosphereRadius)` | 186 | summary> |
| `static float RayleighOpticalDepth(float r, float mu, float dt,` | 208 | summary> |
| `static float MieOpticalDepth(float r, float mu, float dt,` | 228 | summary> |
| `static Vector3 ComputeTransmittance(` | 238 | summary> |
| `static Vector3 TransmittanceFromOpticalDepth(Vector3 opticalDepth)` | 252 | summary>Beer-Lambert transmittance from optical depth vector.</summary> |
| `static float RayleighPhase(float cosTheta)` | 263 | summary> |
| `static float MiePhase(float cosTheta, float g)` | 273 | summary> |
| `static Vector3 ComputeSingleScattering(` | 285 | summary> |
| `static Vector3 ComputeMultiScattering(` | 342 | summary> |
| `static (Vector3 Transmittance, Vector3 InScattering) ComputeAerialPerspective(` | 367 | summary> |

#### `YamaEngine.Rendering.CloudNoiseGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:418`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Volumetric cloud noise generator. Produces 3D Perlin-Worley and Worley / noise textures used as the shape and detail basis for cloud ray-marching.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? ShapeNoise` | 421 | summary>Shape noise texture (3D, R8G8B8A8, 128^3).</summary> |
| `RHITexture? DetailNoise` | 423 | summary>Detail noise texture (3D, R8, 32^3).</summary> |
| `RHITexture? WeatherMap` | 425 | summary>Weather texture (2D, R8G8B8A8, 1024^2) controlling coverage/type.</summary> |
| `RHIDescriptorHandle ShapeNoiseSRV` | 428 | summary>Shape noise SRV.</summary> |
| `RHIDescriptorHandle DetailNoiseSRV` | 430 | summary>Detail noise SRV.</summary> |
| `RHIDescriptorHandle WeatherSRV` | 432 | summary>Weather map SRV.</summary> |
| `const int ShapeRes = 128` | 435 | summary>Shape noise resolution.</summary> |
| `const int DetailRes = 32` | 437 | summary>Detail noise resolution.</summary> |
| `const int WeatherRes = 1024` | 439 | summary>Weather map resolution.</summary> |
| `CloudNoiseGenerator(int seed = 42)` | 445 | summary>Creates a noise generator with the given seed.</summary> |
| `void GenerateShapeNoise(RHIDevice device)` | 471 | summary> |
| `void GenerateDetailNoise(RHIDevice device)` | 517 | summary> |
| `void GenerateWeatherMap(RHIDevice device, float coverage = 0.55f)` | 555 | summary> |
| `float PerlinNoise3D(float x, float y, float z)` | 613 | summary>3D Perlin noise in [-1,1].</summary> |
| `float PerlinNoise2D(float x, float y)` | 645 | summary>2D Perlin noise in [-1,1].</summary> |
| `float WorleyNoise3D(float x, float y, float z, int seed)` | 654 | summary> |

#### `YamaEngine.Rendering.VolumetricCloudRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:697`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Volumetric cloud renderer using ray-marching through 3D noise textures. / Implements forward-scattering Beer-Lambert extinction with Henyey-Greenstein

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDescriptorHandle CloudColorSRV` | 704 | summary>Cloud colour output SRV (read by the composite pass).</summary> |
| `RHIDescriptorHandle CloudAlphaSRV` | 706 | summary>Cloud alpha output SRV.</summary> |
| `VolumetricCloudRenderer(RHIDevice device, CloudNoiseGenerator noise, AtmosphereSettings settings)` | 714 | summary>Creates the cloud renderer.</summary> |
| `void AllocateTargets(int width, int height)` | 722 | summary>Allocates the cloud render targets at the given resolution.</summary> |
| `float ComputeCloudDensity(Vector3 worldPos, float heightFraction)` | 751 | summary> |
| `float HeightGradient(float h)` | 788 | summary> |
| `float HenyeyGreenstein(float cosTheta, float g)` | 799 | summary> |
| `float PowderEffect(float density, float cosTheta)` | 808 | summary> |
| `(Vector3 Color, float Alpha) RayMarchCloud(` | 818 | summary> |
| `unsafe void Render(RHICommandList cmd, int width, int height,` | 910 | summary> |

#### `YamaEngine.Rendering.CloudShadowRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:986`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Cloud shadow renderer. Projects cloud density onto the ground plane / using the sun direction to compute shadow coordinates.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDescriptorHandle ShadowSRV` | 992 | summary>Shadow texture SRV (R8, sampled by the lighting pass).</summary> |
| `CloudShadowRenderer(RHIDevice device, AtmosphereSettings settings)` | 996 | summary>Creates the cloud shadow renderer.</summary> |
| `void Allocate(int texSize, float worldSize)` | 1003 | summary>Allocates the cloud shadow texture at a given world-space resolution.</summary> |
| `float ComputeShadow(Vector3 worldPos, VolumetricCloudRenderer clouds)` | 1021 | summary> |

#### `YamaEngine.Rendering.GodRayRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:1046`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / God-ray / light-shaft renderer. Uses a screen-space radial blur / centred on the sun's screen position, sampling the depth buffer

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDescriptorHandle GodRaySRV` | 1052 | summary>God-ray output SRV (additive blend onto scene).</summary> |
| `GodRayRenderer(RHIDevice device, AtmosphereSettings settings)` | 1059 | summary>Creates the god-ray renderer.</summary> |
| `void Allocate(int width, int height)` | 1066 | summary>Allocates god-ray textures at the given resolution.</summary> |
| `unsafe void Render(RHICommandList cmd, RHIDescriptorHandle sceneColorSRV,` | 1086 | summary> |
| `Vector3 ComputeGodRayPixel(` | 1122 | summary> |

#### `YamaEngine.Rendering.OceanRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:1171`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / FFT-based ocean water renderer. Generates a Phillips wave spectrum, / performs inverse FFT to obtain height/displacement maps, and renders

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDescriptorHandle HeightMapSRV` | 1185 | summary>Height map SRV.</summary> |
| `RHIDescriptorHandle NormalMapSRV` | 1187 | summary>Normal map SRV.</summary> |
| `RHIDescriptorHandle DisplacementSRV` | 1189 | summary>Displacement map SRV.</summary> |
| `readonly int N` | 1202 | summary>FFT grid size (N x N).</summary> |
| `readonly float PatchSize` | 1204 | summary>World-space patch length.</summary> |
| `OceanRenderer(RHIDevice device, AtmosphereSettings settings)` | 1207 | summary>Creates the ocean renderer.</summary> |
| `void GeneratePhillipsSpectrum()` | 1225 | summary> |
| `Complex[] ComputeHeightSpectrum(float time)` | 1278 | summary> |
| `(Complex[] Dx, Complex[] Dz) ComputeDisplacementSpectrum(Complex[] heightSpectrum)` | 1312 | summary> |
| `static void FFT1D(Complex[] data, bool inverse)` | 1341 | summary> |
| `(float[] Height, Vector2[] Displacement, Vector3[] Normals) ComputeOceanField(float time)` | 1391 | summary> |
| `static Vector3 GerstnerWave(` | 1480 | summary> |
| `static (Vector3 Displacement, Vector3 Normal) SumGerstnerWaves(` | 1499 | summary> |
| `static float FresnelWater(float cosTheta)` | 1529 | summary> |
| `Vector3 ComputeOceanBRDF(` | 1539 | summary> |
| `void AllocateGPUResources()` | 1570 | summary> |
| `void UploadOceanField(float[] heights, Vector2[] displacements, Vector3[] normals)` | 1609 | summary> |

#### `YamaEngine.Rendering.GerstnerWaveParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:1646`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Direction` | 1649 | summary>Wave propagation direction (normalized).</summary> |
| `float Amplitude` | 1651 | summary>Wave amplitude in metres.</summary> |
| `float Wavelength` | 1653 | summary>Wavelength in metres.</summary> |
| `float Speed` | 1655 | summary>Phase speed multiplier.</summary> |
| `float Steepness` | 1657 | summary>Steepness [0,1].</summary> |

#### `YamaEngine.Rendering.CloudMarchCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:1662`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 CameraPos` | 1665 | summary>Camera world position.</summary> |
| `int Steps` | 1667 | summary>Number of ray-march steps.</summary> |
| `Matrix4x4 InvViewProj` | 1669 | summary>Inverse view-projection matrix.</summary> |
| `Vector3 SunDirection` | 1671 | summary>Sun direction (normalized).</summary> |
| `float CloudBottom` | 1673 | summary>Cloud layer bottom altitude.</summary> |
| `float CloudTop` | 1675 | summary>Cloud layer top altitude.</summary> |
| `float Coverage` | 1677 | summary>Cloud coverage [0,1].</summary> |
| `float Density` | 1679 | summary>Cloud density multiplier.</summary> |
| `float Time` | 1681 | summary>Current time.</summary> |
| `Vector2 WindDir` | 1683 | summary>Wind offset vector.</summary> |
| `Vector2 Resolution` | 1685 | summary>Screen resolution.</summary> |

#### `YamaEngine.Rendering.GodRayCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:1690`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 SunScreenPos` | 1693 | summary>Sun position in screen UV space.</summary> |
| `int Samples` | 1695 | summary>Number of radial samples.</summary> |
| `float Intensity` | 1697 | summary>God-ray intensity.</summary> |
| `float Decay` | 1699 | summary>Per-sample decay.</summary> |
| `float Exposure` | 1701 | summary>Exposure weight.</summary> |
| `Vector2 Resolution` | 1703 | summary>Screen resolution.</summary> |
| `Vector2 InvResolution` | 1705 | summary>Inverse screen resolution.</summary> |

#### `YamaEngine.Rendering.AtmosphereRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:1713`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Master atmosphere renderer that orchestrates the physical sky, / aerial perspective, volumetric clouds, cloud shadows, god rays,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly AtmosphereLUT LUTs = new()` | 1719 | summary>Precomputed atmosphere LUTs.</summary> |
| `readonly CloudNoiseGenerator NoiseGen` | 1721 | summary>Cloud noise generator.</summary> |
| `readonly VolumetricCloudRenderer Clouds` | 1723 | summary>Volumetric cloud renderer.</summary> |
| `readonly CloudShadowRenderer CloudShadows` | 1725 | summary>Cloud shadow renderer.</summary> |
| `readonly GodRayRenderer GodRays` | 1727 | summary>God-ray renderer.</summary> |
| `readonly OceanRenderer Ocean` | 1729 | summary>Ocean renderer.</summary> |
| `RHIDescriptorHandle SkyColorSRV` | 1732 | summary>Sky colour output SRV.</summary> |
| `RHITexture? SkyColor` | 1734 | summary>Sky colour render target.</summary> |
| `AtmosphereRenderer(RHIDevice device, AtmosphereSettings? settings = null)` | 1744 | summary>Creates the atmosphere renderer and all subsystems.</summary> |
| `void Initialize()` | 1759 | summary> |
| `void OnResize(int width, int height)` | 1774 | summary> |
| `unsafe void PrecomputeLUTs(RHICommandList cmd)` | 1897 | summary> |
| `unsafe void Render(RHICommandList cmd, int width, int height,` | 1935 | summary> |
| `void UpdateOcean(float time)` | 1984 | summary> |
| `void Dispose()` | 1992 | inheritdoc/> |

#### `YamaEngine.Rendering.SkyPrecomputeCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:2013`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PlanetRadius` | 2016 | summary>Planet radius.</summary> |
| `float AtmosphereHeight` | 2018 | summary>Atmosphere height.</summary> |
| `float RayleighScaleHeight` | 2020 | summary>Rayleigh scale height.</summary> |
| `float MieScaleHeight` | 2022 | summary>Mie scale height.</summary> |
| `Vector3 RayleighScattering` | 2024 | summary>Rayleigh scattering coefficients.</summary> |
| `float MieScattering` | 2026 | summary>Mie scattering coefficient.</summary> |
| `float MieAbsorption` | 2028 | summary>Mie absorption coefficient.</summary> |
| `float MiePhaseG` | 2030 | summary>Mie phase g parameter.</summary> |
| `float Pad0` | 2032 | summary>Pad.</summary> |
| `Vector3 GroundAlbedo` | 2034 | summary>Ground albedo.</summary> |
| `Vector3 SunDirection` | 2036 | summary>Sun direction.</summary> |
| `float SunIlluminance` | 2038 | summary>Pad.</summary> |

#### `YamaEngine.Rendering.SkyRenderCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:2043`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 CameraPos` | 2046 | summary>Camera world position.</summary> |
| `float SunIlluminance` | 2048 | summary>Pad.</summary> |
| `Matrix4x4 InvViewProj` | 2050 | summary>Inverse view-projection.</summary> |
| `Vector3 SunDirection` | 2052 | summary>Sun direction.</summary> |
| `float PlanetRadius` | 2054 | summary>Planet radius.</summary> |
| `float AtmosphereHeight` | 2056 | summary>Atmosphere height.</summary> |
| `Vector2 Resolution` | 2058 | summary>Screen resolution.</summary> |

#### `YamaEngine.Rendering.RootParam`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:2063`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHIRootParameter Constants(int num32, uint reg)` | 2065 |  |
| `static RHIRootParameter SRV(int count, uint baseReg)` | 2072 |  |
| `static RHIRootParameter UAV(int count, uint baseReg)` | 2089 |  |

#### `YamaEngine.Rendering.Complex`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Rendering/AtmosphereRenderer.cs:2113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly float Real` | 2116 | summary>Real part.</summary> |
| `readonly float Imaginary` | 2118 | summary>Imaginary part.</summary> |
| `Complex(float real, float imaginary)` | 2121 | summary>Creates a complex number.</summary> |
| `static Complex Zero` | 2124 | summary>Zero.</summary> |
| `static Complex One` | 2126 | summary>One.</summary> |
| `float Magnitude` | 2129 | summary>Magnitude.</summary> |
| `float Phase` | 2131 | summary>Phase.</summary> |
| `static Complex Conjugate(Complex c)` | 2134 | summary>Complex conjugate.</summary> |
| `static Complex operator +(Complex a, Complex b)` | 2137 | summary>Addition.</summary> |
| `static Complex operator -(Complex a, Complex b)` | 2139 | summary>Subtraction.</summary> |
| `static Complex operator *(Complex a, Complex b)` | 2141 | summary>Multiplication.</summary> |
| `static Complex operator *(Complex a, float s)` | 2145 | summary>Scalar multiplication.</summary> |

### 源文件 `YamaEngine/Rendering/AtmosphereShadersGLSL.cs`

该文件 134 行；下列 1 个类型声明。

#### `YamaEngine.Rendering.AtmosphereShadersGLSL`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AtmosphereShadersGLSL.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>大气散射真实 GLSL shader 源码。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string SkyFragmentShader = @"#version 450 core` | 21 |  |
| `const string InscatterFragmentShader = @"#version 450 core` | 101 |  |

### 源文件 `YamaEngine/Rendering/AtmosphericScattering.cs`

该文件 525 行；下列 8 个类型声明。
文件级 using（6）：`System`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.AtmosphericModel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/AtmosphericScattering.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>大气模型。</summary>

#### `YamaEngine.Rendering.AtmosphericConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AtmosphericScattering.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：37
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>大气配置参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AtmosphericModel Model = AtmosphericModel.Preetham` | 43 |  |
| `float SunElevation = 45.0f; // 度` | 46 |  |
| `float SunAzimuth = 180.0f` | 47 |  |
| `float SunIntensity = 10.0f` | 48 |  |
| `Vector3 SunTint = Vector3.One` | 49 |  |
| `float SunAngularRadius = 0.00465f; // 半度` | 50 |  |
| `float GroundAlbedo = 0.1f` | 53 |  |
| `Vector3 GroundColor = new(0.3f, 0.25f, 0.2f)` | 54 |  |
| `float GroundHeight = 0.0f` | 55 |  |
| `float AtmosphereTopHeight = 100000.0f; // 100km` | 58 |  |
| `float RayleighDensity = 1.0f; // 归一化` | 59 |  |
| `float MieDensity = 0.005f; // 相对于 Rayleigh` | 60 |  |
| `float OzoneDensity = 0.001f` | 61 |  |
| `float AbsorptionDensity = 0.002f` | 62 |  |
| `float RayleighScatteringCoeff = 1.0f` | 65 |  |
| `float MieG = 0.76f; // 非对称因子` | 68 |  |
| `float MieScatteringCoeff = 1.0f` | 69 |  |
| `float MieAbsorptionCoeff = 0.1f` | 70 |  |
| `float RayleighHeightScale = 8500.0f` | 73 |  |
| `float MieHeightScale = 1200.0f` | 74 |  |
| `float OzoneHeightScale = 25000.0f` | 75 |  |
| `float AbsorptionHeightScale = 8000.0f` | 76 |  |
| `bool EnableStars = false` | 79 |  |
| `float StarIntensity = 0.5f` | 80 |  |
| `float MoonIntensity = 0.1f` | 81 |  |
| `Vector3 MoonDirection = new(-0.5f, 0.3f, 0.8f)` | 82 |  |
| `bool EnableLUT = true` | 85 |  |
| `int TransmittanceLUTSize = 256` | 86 |  |
| `int ScatteringLUTSize = 32` | 87 |  |
| `Vector3 RayleighScatteringColor = new Vector3(5.8f, 13.5f, 33.1f) * 1e-6f` | 90 |  |
| `Vector3 MieScatteringColor = new Vector3(2.0f, 2.0f, 2.0f) * 1e-6f` | 91 |  |
| `Vector3 GetSunDirection()` | 94 | summary>计算太阳方向向量。</summary> |
| `static AtmosphericConfig Sunset` | 105 | summary>日落预设。</summary> |
| `static AtmosphericConfig Noon` | 110 | summary>正午预设。</summary> |
| `static AtmosphericConfig Twilight` | 115 | summary>黄昏预设。</summary> |
| `static AtmosphericConfig Space` | 120 | summary>太空视角预设。</summary> |
| `static AtmosphericConfig Default` | 124 |  |

#### `YamaEngine.Rendering.RayleighScattering`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AtmosphericScattering.cs:132`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Rayleigh 散射计算。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 ScatteringCrossSection(Vector3 lambdaNm)` | 136 |  |
| `static float Phase(float cosTheta)` | 148 |  |
| `static float OpticalDepth(float height, float heightScale, float baseDensity, float pathLength)` | 154 | summary>Rayleigh 光学深度（沿路径积分）。</summary> |
| `static Vector3 ComputeScatteringCoefficients(float density)` | 162 | summary>多波长 Rayleigh 散射系数。</summary> |

#### `YamaEngine.Rendering.MieScattering`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AtmosphericScattering.cs:178`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Mie 散射计算。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Phase(float cosTheta, float g)` | 182 |  |
| `static float CornetteShankPhase(float cosTheta, float g)` | 192 |  |
| `static float DualLobePhase(float cosTheta, float gForward, float gBack, float weight)` | 202 | summary>双 lobe Mie（前向 + 后向散射）。</summary> |
| `static float OpticalDepth(float height, float heightScale, float density, float pathLength)` | 208 | summary>Mie 光学深度。</summary> |

#### `YamaEngine.Rendering.AtmosphericOptics`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AtmosphericScattering.cs:219`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>大气光学深度计算。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static (Vector3 Rayleigh, Vector3 Mie, float Ozone) ComputeOpticalDepth(` | 224 | summary>计算从点 A 到 B 的大气光学深度（简化）。</summary> |
| `static Vector3 Transmittance(Vector3 opticalDepth)` | 240 | summary>简化的大气透射率（单次散射）。</summary> |
| `static Vector3 ComputeSkyColor(` | 249 | summary>天空颜色计算（CPU 端参考，用于调试/LUT 预计算）。</summary> |

#### `YamaEngine.Rendering.TransmittanceLUTGenerator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/AtmosphericScattering.cs:293`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>大气透射率 LUT 生成器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector4[] Generate(int size, AtmosphericConfig config)` | 296 | summary>生成 2D 透射率 LUT (height x view_zenith_angle)。</summary> |

#### `YamaEngine.Rendering.AtmosphericCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/AtmosphericScattering.cs:339`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 SunDirection` | 341 |  |
| `float SunIntensity` | 342 |  |
| `Vector3 SunColor` | 343 |  |
| `float SunAngularRadius` | 344 |  |
| `Vector2 InvResolution` | 345 |  |
| `float GroundAlbedo` | 346 |  |
| `float GroundHeight` | 347 |  |
| `Vector3 GroundColor` | 348 |  |
| `float AtmosphereTopHeight` | 349 |  |
| `Vector3 RayleighScatter` | 350 |  |
| `float MieG` | 351 |  |
| `Vector3 MieScatter` | 352 |  |
| `float MieHeightScale` | 353 |  |
| `float RayleighHeightScale` | 354 |  |
| `float OzoneDensity` | 355 |  |
| `float AbsorptionDensity` | 356 |  |
| `float MieDensity` | 357 |  |
| `float RayleighDensity` | 358 |  |
| `int Model` | 359 |  |
| `int EnableStars` | 360 |  |
| `float StarIntensity` | 361 |  |
| `Vector3 MoonDir` | 362 |  |
| `float MoonIntensity` | 363 |  |
| `Vector3 CameraPos` | 364 |  |
| `float EarthRadius` | 365 |  |
| `static readonly int SizeOf = Marshal.SizeOf<AtmosphericCB>()` | 367 |  |

#### `YamaEngine.Rendering.AtmosphericScattering`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/AtmosphericScattering.cs:375`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>大气散射渲染器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AtmosphericConfig Config` | 391 |  |
| `RHITexture? Output` | 397 |  |
| `double LastTimeMs` | 398 |  |
| `AtmosphericScattering(RHIDevice device, int width, int height, AtmosphericConfig? config = null)` | 400 |  |
| `void RenderSky(RHITexture depthBuffer, RHITexture colorBuffer)` | 441 | summary>渲染天空。</summary> |
| `void ApplyAerialPerspective(RHITexture color, RHITexture depth)` | 487 | summary>应用大气雾效（aerial perspective）到已有颜色。</summary> |
| `void Resize(int w, int h)` | 498 |  |
| `Vector3 SampleSkyCPU(Vector3 viewDir)` | 505 | summary>获取天空颜色（CPU 端，调试用）。</summary> |
| `void Dispose()` | 517 |  |

### 源文件 `YamaEngine/Rendering/BloomEffect.cs`

该文件 681 行；下列 6 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.BloomSettings`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/BloomEffect.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 31 | summary>是否启用泛光。</summary> |
| `float Intensity` | 37 | summary> |
| `float Threshold` | 43 | summary> |
| `float SoftKnee` | 51 | summary> |
| `float SpreadRadius` | 57 | summary> |
| `Vector3 Tint` | 63 | summary> |
| `RHITexture? DirtTexture` | 69 | summary> |
| `float DirtIntensity` | 75 | summary> |
| `static BloomSettings Default` | 78 | summary>工厂方法：创建默认设置。</summary> |
| `static BloomSettings HighQuality` | 91 | summary>工厂方法：创建高质量泛光预设。</summary> |
| `static BloomSettings LowQuality` | 103 | summary>工厂方法：创建低性能泛光预设。</summary> |
| `static BloomSettings Disabled` | 115 | summary>工厂方法：禁用泛光。</summary> |

#### `YamaEngine.Rendering.BloomDownSampleCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BloomEffect.cs:123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvSourceResolution` | 125 |  |
| `Vector2 InvTargetResolution` | 126 |  |
| `float SpreadRadius` | 127 |  |
| `float Pad0, Pad1, Pad2` | 128 |  |

#### `YamaEngine.Rendering.BloomUpSampleCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BloomEffect.cs:132`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvSourceResolution` | 134 |  |
| `Vector2 InvTargetResolution` | 135 |  |
| `float BloomStrength` | 136 |  |
| `float Pad0, Pad1, Pad2` | 137 |  |

#### `YamaEngine.Rendering.BloomMipChain`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/BloomEffect.cs:151`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Bloom Mip链管理器。 / 最多6级，尺寸从输入的1/2递减到1/32。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int MaxMipLevels = 6` | 154 | summary>最大 Mip 级数。</summary> |

#### `YamaEngine.Rendering.MipLevel`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Rendering/BloomEffect.cs:157`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Mip级别描述信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Index` | 160 | summary>Mip 索引（0-based）。</summary> |
| `readonly int Width` | 162 | summary>该级纹理宽度。</summary> |
| `readonly int Height` | 164 | summary>该级纹理高度。</summary> |
| `readonly RHITexture Texture` | 166 | summary>该级纹理。</summary> |
| `MipLevel(int index, int width, int height, RHITexture texture)` | 168 |  |
| `int MipCount` | 175 | summary>实际的 Mip 级数（可能少于 MaxMipLevels，取决于分辨率）。</summary> |
| `BloomMipChain(RHIDevice device)` | 192 | summary>构造 Mip链。</summary> |
| `void Create(int screenWidth, int screenHeight)` | 202 | summary> |
| `int GetMipWidth(int mipIndex)` | 245 | summary>获取指定 Mip 级别的宽度。</summary> |
| `int GetMipHeight(int mipIndex)` | 252 | summary>获取指定 Mip 级别的高度。</summary> |
| `RHITexture? Texture` | 259 | summary>获取 Mip链纹理。</summary> |
| `MipLevel GetMip(int index)` | 262 | summary>获取指定 Mip 级别信息。</summary> |
| `int GetActiveMipCount(float spreadRadius)` | 265 | summary>计算降采样级数（根据 SpreadRadius）。</summary> |
| `void Dispose()` | 274 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.BloomPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/BloomEffect.cs:289`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 泛光管线：完整的 Bloom 效果实现。 / 执行流程：Prefilter → DownSample(多级) → UpSample+Blur(多级) → Composite

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BloomMipChain MipChain` | 297 | summary>Mip 链管理器。</summary> |
| `BloomSettings Settings` | 335 | summary>当前设置。</summary> |
| `bool IsInitialized` | 338 | summary>是否已初始化。</summary> |
| `BloomPipeline(RHIDevice device, BloomSettings settings)` | 343 | summary>构造泛光管线。</summary> |
| `void Initialize(int screenWidth, int screenHeight)` | 353 | summary>初始化管线和资源。</summary> |
| `void Execute(RHICommandList cmdList, RHITexture sceneColor, RHITexture output)` | 400 | summary> |
| `static float SoftKneeCurve(float brightness, float threshold, float softKnee)` | 587 | summary> |
| `static Vector3 Katz13TapDownSample(Func<Vector2, Vector3> getPixel, Vector2 uv, Vector2 texelSize)` | 609 | summary> |
| `static Vector3 Cross5TapUpSample(` | 627 | summary> |
| `void UpdateSettings(BloomSettings settings)` | 662 | summary>更新泛光设置。</summary> |
| `void Dispose()` | 670 | summary>释放资源。</summary> |

### 源文件 `YamaEngine/Rendering/BloomSystem.cs`

该文件 230 行；下列 6 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.BloomConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/BloomSystem.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Threshold = 1.0f` | 23 |  |
| `float Knee = 0.5f` | 24 |  |
| `float Intensity = 0.5f` | 25 |  |
| `float Scatter = 0.7f` | 26 |  |
| `int MipLevels = 6` | 27 |  |
| `int DownsampleStep = 2` | 28 |  |
| `bool EnableLensDirt = false` | 29 |  |
| `string LensDirtTexture = string.Empty` | 30 |  |
| `bool EnableAnamorphic = false` | 31 |  |
| `float AnamorphicRatio = 2.0f` | 32 |  |
| `bool EnableLensFlare = false` | 33 |  |
| `int LensFlareGhosts = 5` | 34 |  |
| `float LensFlareIntensity = 0.3f` | 35 |  |
| `bool EnableTint = true` | 36 |  |
| `Vector3 Tint = new Vector3(1.0f, 0.9f, 0.8f)` | 37 |  |
| `float MaxBrightness = 10.0f` | 38 |  |
| `bool EnableDebugMipView = false` | 39 |  |
| `int DebugMipLevel = 0` | 40 |  |
| `float SoftKnee(float brightness)` | 43 | summary>软阈值：smoothstep 转换。</summary> |
| `static BloomConfig Performance` | 51 |  |
| `static BloomConfig Quality` | 52 |  |

#### `YamaEngine.Rendering.BloomPrefilterCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/BloomSystem.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvResolution` | 58 |  |
| `float Threshold` | 59 |  |
| `float SoftKnee` | 60 |  |
| `Vector3 Tint` | 61 |  |
| `float Knee` | 62 |  |
| `float MaxBrightness` | 63 |  |
| `int MipCount` | 64 |  |
| `float Pad` | 65 |  |

#### `YamaEngine.Rendering.BloomDownsampleCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/BloomSystem.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 SrcInvResolution` | 71 |  |
| `int MipLevel` | 72 |  |
| `Vector3 Pad` | 73 |  |

#### `YamaEngine.Rendering.BloomUpsampleCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/BloomSystem.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 DstInvResolution` | 79 |  |
| `float Scatter` | 80 |  |
| `float Intensity` | 81 |  |
| `int MipLevel` | 82 |  |
| `Vector2 Pad` | 83 |  |
| `float TintR, TintG, TintB` | 84 |  |
| `int EnableTint` | 85 |  |

#### `YamaEngine.Rendering.BloomCompositeCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/BloomSystem.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvResolution` | 91 |  |
| `float BloomIntensity` | 92 |  |
| `float DirtIntensity` | 93 |  |
| `int EnableDirt` | 94 |  |
| `int EnableFlare` | 95 |  |
| `float FlareIntensity` | 96 |  |
| `int FlareGhosts` | 97 |  |
| `Vector3 Tint` | 98 |  |
| `int EnableAnamorphic` | 99 |  |
| `float AnamorphicRatio` | 100 |  |
| `int HasDirt` | 101 |  |
| `float Pad0` | 102 |  |
| `float Pad1` | 103 |  |
| `float Pad2` | 104 |  |

#### `YamaEngine.Rendering.BloomSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/BloomSystem.cs:107`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BloomConfig Config` | 118 |  |
| `int MipCount` | 119 |  |
| `BloomSystem(RHIDevice device, int width, int height, BloomConfig? config = null)` | 121 |  |
| `void Execute(RHITexture hdrInput)` | 155 | summary>执行泛光。</summary> |
| `RHITexture GetOutput()` | 210 |  |
| `RHITexture GetMip(int level)` | 211 |  |
| `void Resize(int w, int h)` | 213 |  |
| `void Dispose()` | 222 |  |

### 源文件 `YamaEngine/Rendering/BuiltinShaders.cs`

该文件 783 行；下列 19 个类型声明。
文件级 using（2）：`System.Numerics`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.BuiltinShaders`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 内建 HLSL 着色器源码集合。 / 所有着色器使用 Shader Model 5.0（最大兼容性）。

#### `YamaEngine.Rendering.FrameConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>每帧相机常量（Slot 0, b0）</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewMatrix` | 31 |  |
| `Matrix4x4 ProjectionMatrix` | 32 |  |
| `Matrix4x4 ViewProjectionMatrix` | 33 |  |
| `Vector3 CameraPosition` | 34 |  |
| `float _pad0` | 35 |  |
| `Vector3 LightDirection` | 36 |  |
| `float _pad1` | 37 |  |
| `Vector4 LightColor;       // RGB + intensity` | 38 |  |
| `Vector4 AmbientColor;     // RGB + intensity` | 39 |  |

#### `YamaEngine.Rendering.ObjectConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>每对象常量（Slot 1, b1）</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 WorldMatrix` | 45 |  |
| `Matrix4x4 WorldInverseTranspose` | 46 |  |
| `Vector4 BaseColor;        // RGB + alpha` | 47 |  |
| `float Metallic` | 48 |  |
| `float Roughness` | 49 |  |
| `float UseTexture;         // > 0.5 时使用纹理` | 50 |  |
| `float _pad1` | 51 |  |

#### `YamaEngine.Rendering.ShadowConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>阴影常量（Slot 3, b3）</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 LightViewProj` | 57 |  |
| `float ShadowMapSize` | 58 |  |
| `float ShadowBias` | 59 |  |
| `Vector2 _pad` | 60 |  |

#### `YamaEngine.Rendering.LineConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>线段渲染常量（Slot 0, b0）</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProjectionMatrix` | 66 |  |
| `Vector4 Color` | 67 |  |
| `const string MeshVertexShader = @"` | 76 |  |

#### `YamaEngine.Rendering.VSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:101`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:108`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string MeshPixelShader = @"` | 142 |  |

#### `YamaEngine.Rendering.PSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:181`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string LineVertexShader = @"` | 277 |  |

#### `YamaEngine.Rendering.VSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:284`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:290`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string LinePixelShader = @"` | 309 |  |

#### `YamaEngine.Rendering.PSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:310`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string GetShaderSource(string name)` | 327 | summary>获取着色器源码</summary> |
| `const int MeshVertexStride = 32` | 341 | summary>网格顶点结构体大小（Position12 + Normal12 + UV8 = 32字节）</summary> |
| `const int LineVertexStride = 28` | 344 | summary>线段顶点结构体大小（Position12 + Color16 = 28字节，对齐到32）</summary> |
| `static byte[] BuildMeshVertexBuffer(` | 350 | summary> |
| `static byte[] BuildMeshIndexBuffer(IReadOnlyList<(int A, int B, int C)> faces)` | 377 | summary> |
| `static byte[] BuildLineVertexBuffer(IReadOnlyList<(Vector3 Pos, Vector4 Color)> vertices)` | 391 | summary>构建线段顶点缓冲区</summary> |
| `const string PBRVertexShader = @"` | 447 |  |

#### `YamaEngine.Rendering.VSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:461`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:469`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string PBRPixelShader = @"` | 493 |  |

#### `YamaEngine.Rendering.PSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:530`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string PostProcessVertexShader = @"` | 613 | summary>后处理全屏四边形顶点着色器</summary> |

#### `YamaEngine.Rendering.VSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:614`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:620`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string BloomExtractPixelShader = @"` | 636 | summary>Bloom 亮度提取像素着色器</summary> |

#### `YamaEngine.Rendering.PSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:650`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string BloomBlurPixelShader = @"` | 666 | summary>Bloom 高斯模糊像素着色器（水平/垂直共用）</summary> |

#### `YamaEngine.Rendering.PSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:680`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string TonemapPixelShader = @"` | 701 | summary>色调映射 + Bloom 合并像素着色器</summary> |

#### `YamaEngine.Rendering.PSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShaders.cs:716`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHIShaderBytecode CompileBasicVertexShader(RHIDevice device, bool debug = false)` | 749 | summary>编译基础网格顶点着色器</summary> |
| `static RHIShaderBytecode CompileBasicPixelShader(RHIDevice device, bool debug = false)` | 756 | summary>编译基础网格像素着色器</summary> |
| `static RHIShaderBytecode CompilePBRVertexShader(RHIDevice device, bool debug = false)` | 763 | summary>编译 PBR 顶点着色器</summary> |
| `static RHIShaderBytecode CompilePBRPixelShader(RHIDevice device, bool debug = false)` | 770 | summary>编译 PBR 像素着色器</summary> |
| `static RHIShaderBytecode CompileSkinnedVertexShader(RHIDevice device, bool debug = false)` | 777 | summary>编译骨骼蒙皮顶点着色器</summary> |

### 源文件 `YamaEngine/Rendering/BuiltinShadersGLSL.cs`

该文件 420 行；下列 5 个类型声明。
文件级 using（1）：`System.Numerics`

#### `YamaEngine.Rendering.BuiltinShadersGLSL`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/BuiltinShadersGLSL.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Vulkan 后端内建 GLSL 着色器源码集合。 / 所有着色器使用 #version 450 core，通过 shaderc 编译为 SPIR-V。

#### `YamaEngine.Rendering.FrameConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShadersGLSL.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>每帧相机常量（binding=0）— 与 BuiltinShaders.FrameConstants 内存布局一致。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewMatrix` | 41 |  |
| `Matrix4x4 ProjectionMatrix` | 42 |  |
| `Matrix4x4 ViewProjectionMatrix` | 43 |  |
| `Vector3 CameraPosition` | 44 |  |
| `float _pad0` | 45 |  |
| `Vector3 LightDirection` | 46 |  |
| `float _pad1` | 47 |  |
| `Vector4 LightColor` | 48 |  |
| `Vector4 AmbientColor` | 49 |  |

#### `YamaEngine.Rendering.ObjectConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShadersGLSL.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>每对象常量（binding=1）— 与 BuiltinShaders.ObjectConstants 内存布局一致。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 WorldMatrix` | 55 |  |
| `Matrix4x4 WorldInverseTranspose` | 56 |  |
| `Vector4 BaseColor` | 57 |  |
| `float Metallic` | 58 |  |
| `float Roughness` | 59 |  |
| `float UseTexture` | 60 |  |
| `float _pad1` | 61 |  |

#### `YamaEngine.Rendering.ShadowConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShadersGLSL.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>阴影常量（binding=2）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 LightViewProj` | 67 |  |
| `float ShadowMapSize` | 68 |  |
| `float ShadowBias` | 69 |  |
| `Vector2 _pad` | 70 |  |

#### `YamaEngine.Rendering.LineConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/BuiltinShadersGLSL.cs:74`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>线段渲染常量（binding=3）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProjectionMatrix` | 76 |  |
| `Vector4 Color` | 77 |  |
| `const string MeshVertexShader = @"#version 450 core` | 88 | summary>顶点着色器 — 基础 PBR 网格渲染。</summary> |
| `const string MeshFragmentShader = @"#version 450 core` | 133 | summary>片段着色器 — 基础 PBR 着色（方向光 + 环境光 + 简单 BRDF）。</summary> |
| `const string LineVertexShader = @"#version 450 core` | 249 | summary>顶点着色器 — 线段 / Gizmo / 调试线渲染。</summary> |
| `const string LineFragmentShader = @"#version 450 core` | 269 | summary>片段着色器 — 线段渲染。</summary> |
| `const string GridVertexShader = @"#version 450 core` | 281 | summary>顶点着色器 — 无限编辑器网格 (屏幕空间投影)。</summary> |
| `const string GridFragmentShader = @"#version 450 core` | 313 | summary>片段着色器 — 无限网格 (基于距离淡出)。</summary> |
| `const string FullScreenVertexShader = @"#version 450 core` | 338 | summary>顶点着色器 — 全屏三角形 (后处理 / Blit 用)。</summary> |
| `const string FullScreenBlitFragmentShader = @"#version 450 core` | 360 | summary>片段着色器 — 全屏 Blit (纹理直通)。</summary> |
| `const string ShadowVertexShader = @"#version 450 core` | 374 | summary>顶点着色器 — 阴影深度 pass (仅写深度, 偏移修正)。</summary> |
| `static (string vs, string fs) GetMeshShaders()` | 409 | summary>获取基础网格渲染的顶点+片段着色器。</summary> |
| `static (string vs, string fs) GetLineShaders()` | 412 | summary>获取线段渲染的顶点+片段着色器。</summary> |
| `static (string vs, string fs) GetGridShaders()` | 415 | summary>获取网格渲染的顶点+片段着色器。</summary> |
| `static (string vs, string fs) GetFullScreenBlitShaders()` | 418 | summary>获取全屏 Blit 的顶点+片段着色器。</summary> |

### 源文件 `YamaEngine/Rendering/CascadeShadowMapRenderer.cs`

该文件 1855 行；下列 24 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.CascadeSplitMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>级联划分模式。</summary>

#### `YamaEngine.Rendering.CascadeQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>级联渲染质量。</summary>

#### `YamaEngine.Rendering.ShadowFilterMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:61`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>阴影过滤方法。</summary>

#### `YamaEngine.Rendering.CascadeShadowConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:84`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：29
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>CSM 配置参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CascadeCount = 4` | 87 | summary>级联数量（1~8）。</summary> |
| `int ShadowMapSize = 2048` | 90 | summary>每级阴影贴图分辨率。</summary> |
| `CascadeSplitMode SplitMode = CascadeSplitMode.Practical` | 93 | summary>级联划分模式。</summary> |
| `float LogSplitWeight = 0.8f` | 96 | summary>Practical 模式下对数权重（0=纯线性，1=纯对数）。</summary> |
| `float ShadowNearOffset = 0.0f` | 99 | summary>阴影最近距离（相机近裁剪面之外的偏移）。</summary> |
| `float ShadowDistance = 200.0f` | 102 | summary>阴影最远距离。</summary> |
| `float[] ManualSplitRatios =` | 105 | summary>手动级联边界（Manual 模式下使用，0~1 归一化）。</summary> |
| `float BlendDistance = 5.0f` | 108 | summary>级联融合宽度（世界单位，0 表示无融合）。</summary> |
| `float DepthBias = 0.0005f` | 111 | summary>深度偏移（避免 shadow acne）。</summary> |
| `float SlopeScaledBias = 1.5f` | 114 | summary>斜率偏移（坡面上的 acne 用这个）。</summary> |
| `float NormalOffset = 0.5f` | 117 | summary>法线偏移（沿法线方向偏移采样点，减少 peter-panning）。</summary> |
| `ShadowFilterMethod FilterMethod = ShadowFilterMethod.PCF5x5` | 120 | summary>阴影过滤方法。</summary> |
| `bool EnableTexelSnapping = true` | 123 | summary>是否启用 Texel Snapping（稳定投影）。</summary> |
| `bool EnableCascadeBlend = true` | 126 | summary>是否启用级联间融合。</summary> |
| `bool EnableFrustumCulling = true` | 129 | summary>是否按距离剔除几何（只渲染可能产生阴影的物体）。</summary> |
| `bool EnableScreenSpaceFilter = true` | 132 | summary>是否启用屏幕空间阴影过滤（CSM 之后再来一遍）。</summary> |
| `bool HalfResolution = false` | 135 | summary>是否启用半分辨率渲染（性能优化）。</summary> |
| `bool UseTextureArray = true` | 138 | summary>是否使用纹理数组（true）或纹理图集（false）。</summary> |
| `Vector3 ShadowColor = new(0.1f, 0.1f, 0.15f)` | 141 | summary>阴影颜色（不透明度）。</summary> |
| `float ShadowIntensity = 0.85f` | 144 | summary>阴影强度（0=全黑，1=无阴影）。</summary> |
| `bool EnableFade = true` | 147 | summary>是否启用阴影淡化（远处阴影淡出）。</summary> |
| `float FadeStart = 150.0f` | 150 | summary>阴影淡出开始距离。</summary> |
| `float FadeEnd = 200.0f` | 153 | summary>阴影淡出结束距离。</summary> |
| `bool EnablePointLightShadows = false` | 156 | summary>是否启用点光源阴影（非 CSM 路径）。</summary> |
| `int PointLightShadowSize = 1024` | 159 | summary>点光源阴影立方体贴图分辨率。</summary> |
| `void ApplyQuality(CascadeQuality quality)` | 162 | summary>应用质量预设。</summary> |
| `static CascadeShadowConfig Default` | 197 |  |
| `static CascadeShadowConfig Mobile` | 199 |  |
| `static CascadeShadowConfig Cinematic` | 210 |  |

#### `YamaEngine.Rendering.CascadeData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:228`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>单个级联的运行时数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index` | 231 | summary>级联索引（0=最近）。</summary> |
| `float NearPlane` | 234 | summary>该级联覆盖的近裁剪距离（世界空间，沿相机视线）。</summary> |
| `float FarPlane` | 237 | summary>该级联覆盖的远裁剪距离。</summary> |
| `Matrix4x4 ViewMatrix` | 240 | summary>该级 cascade 的 View 矩阵（光源视角）。</summary> |
| `Matrix4x4 ProjMatrix` | 243 | summary>正交投影矩阵。</summary> |
| `Matrix4x4 ViewProjMatrix` | 246 | summary>组合的 ViewProj。</summary> |
| `Matrix4x4 RawViewProjMatrix` | 249 | summary>Texel Snapping 前的 ViewProj（调试用）。</summary> |
| `Vector3 TexelSnapOffset` | 252 | summary>Texel Snapping 用的偏移量。</summary> |
| `Vector3 OrthoCenter` | 255 | summary>正交盒的中心（世界空间）。</summary> |
| `Vector3 OrthoExtents` | 258 | summary>正交盒的半尺寸（世界空间）。</summary> |
| `float TexelWorldSize` | 261 | summary>每 Texel 的世界尺寸。</summary> |
| `int Resolution` | 264 | summary>该级 cascade 的分辨率（可能因级联而异）。</summary> |
| `readonly List<RenderableItem> Renderables = new(256)` | 267 | summary>渲染到该级 cascade 的物体列表。</summary> |
| `int RenderableCount` | 270 | summary>该级 cascade 的物体数量。</summary> |
| `BoundingBox WorldAABB` | 273 | summary>该级 cascade 的 AABB（世界空间）。</summary> |
| `BoundingBox LightSpaceAABB` | 276 | summary>该级 cascade 的 AABB（光源空间）。</summary> |
| `void ClearRenderables()` | 278 |  |
| `void AddRenderable(RenderableItem item)` | 283 |  |
| `Matrix4x4 GetTextureMatrix()` | 289 | summary>计算级联的纹理变换矩阵（用于采样）。</summary> |

#### `YamaEngine.Rendering.BoundingBox`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:303`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Min` | 305 |  |
| `Vector3 Max` | 306 |  |
| `BoundingBox(Vector3 min, Vector3 max)` | 308 |  |
| `Vector3 Center` | 314 |  |
| `Vector3 Extents` | 315 |  |
| `Vector3 Size` | 316 |  |
| `bool IsValid` | 318 |  |
| `static BoundingBox Merge(BoundingBox a, BoundingBox b)` | 321 | summary>合并两个 AABB。</summary> |
| `BoundingBox Transform(Matrix4x4 m)` | 331 | summary>变换 AABB。</summary> |
| `Vector3[] GetCorners()` | 346 | summary>获取 8 个角点。</summary> |
| `bool Contains(Vector3 p)` | 362 | summary>点是否在 AABB 内。</summary> |
| `bool Intersects(BoundingBox other)` | 370 | summary>和另一个 AABB 是否相交。</summary> |
| `bool IntersectsSphere(Vector3 center, float radius)` | 378 | summary>与球体是否相交。</summary> |
| `float DistanceTo(Vector3 p)` | 387 | summary>点到包围盒的距离（内部为 0）。</summary> |
| `float DistanceToPoint(Vector3 p)` | 396 | summary>点到包围盒的距离的别名（兼容 StreamingSystem）。</summary> |

#### `YamaEngine.Rendering.RenderableItem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:400`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染项（简化版，真实项目从 SceneCulling 结果获取）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint ObjectId` | 402 |  |
| `RHIMesh? Mesh` | 403 |  |
| `RHIShaderResourceView? MaterialSRV` | 404 |  |
| `Matrix4x4 WorldMatrix` | 405 |  |
| `Matrix4x4 PrevWorldMatrix` | 406 |  |
| `BoundingBox WorldBounds` | 407 |  |
| `bool CastShadow = true` | 408 |  |
| `bool ReceiveShadow = true` | 409 |  |
| `int SubmeshCount = 1` | 410 |  |
| `bool IsSkinned = false` | 411 |  |
| `bool IsTwoSided = false` | 412 |  |
| `float CullDistance = float.MaxValue` | 413 |  |

#### `YamaEngine.Rendering.CSMShadowVSConstants`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:422`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProjMatrix` | 424 |  |
| `Matrix4x4 WorldMatrix` | 425 |  |
| `uint CascadeIndex` | 426 |  |
| `uint Pad0, Pad1, Pad2` | 427 |  |

#### `YamaEngine.Rendering.CSMShadowPSConstants`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:432`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 CascadeViewProj0` | 434 |  |
| `Matrix4x4 CascadeViewProj1` | 435 |  |
| `Matrix4x4 CascadeViewProj2` | 436 |  |
| `Matrix4x4 CascadeViewProj3` | 437 |  |
| `Matrix4x4 CascadeViewProj4` | 438 |  |
| `Matrix4x4 CascadeViewProj5` | 439 |  |
| `Matrix4x4 CascadeViewProj6` | 440 |  |
| `Matrix4x4 CascadeViewProj7` | 441 |  |
| `Vector4 CascadeScales; // XYZ: texel size, W: cascade count` | 442 |  |
| `Vector4 CascadeOffsets; // XYZ: texel snap offsets` | 443 |  |
| `Vector4 CascadeDistances; // XYZW: 前4级远距离` | 444 |  |
| `Vector4 CascadeDistances2; // XYZW: 后4级远距离` | 445 |  |
| `Vector4 ShadowParams; // X: bias, Y: slope bias, Z: normal offset, W: blend distance` | 446 |  |
| `Vector4 ShadowParams2; // X: intensity, Y: fade start, Z: fade end, W: padding` | 447 |  |
| `Vector3 ShadowColor` | 448 |  |
| `float Pad0` | 449 |  |
| `Vector3 LightDir` | 450 |  |
| `float Pad1` | 451 |  |
| `Vector3 CameraPos` | 452 |  |
| `int FilterMethod` | 453 |  |
| `int EnableBlend` | 454 |  |
| `int EnableFade` | 455 |  |
| `int HalfResolution` | 456 |  |

#### `YamaEngine.Rendering.CSMSplitCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:461`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float NearPlane` | 463 |  |
| `float FarPlane` | 464 |  |
| `float LogWeight` | 465 |  |
| `float Pad0` | 466 |  |
| `Vector4 SplitRatios; // 归一化的级联边界` | 467 |  |

#### `YamaEngine.Rendering.CascadeSplitCalculator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:475`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>级联划分计算器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static (float near, float far)[] ComputeSplitDistances(` | 482 | summary>计算每个级联的近远平面距离。</summary> |
| `static float GetRecommendedLambda(int cascadeCount)` | 568 | summary>获取 Practical 模式下推荐的 lambda 值（根据级联数自适应）。</summary> |
| `static float[] Compute(int cascadeCount, float cameraNear, float cameraFar,` | 582 | summary>便捷计算各级联的 far 距离（ShadowSystem 等使用的高层入口）。</summary> |

#### `YamaEngine.Rendering.CascadeCuller`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:624`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>级联剔除器：确定哪些物体需要渲染到哪些级联。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void AssignRenderablesToCascades(` | 627 | summary>把场景物体分配到各个级联。</summary> |
| `void AssignWithLightFrustumCulling(` | 658 | summary>更精细的剔除：使用光源视锥剔除。</summary> |
| `void BuildCascadeAABBs(` | 689 | summary>构建级联的世界空间 AABB（基于相机视锥的 8 角点）。</summary> |
| `static Vector3[] ComputeFrustumCorners(` | 713 | summary>计算相机视锥的 8 个角点。</summary> |

#### `YamaEngine.Rendering.OrthoProjectionBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:750`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>正交投影构建器：根据视锥角点和光源方向计算最佳正交投影。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static (Matrix4x4 view, Matrix4x4 proj, Matrix4x4 viewProj,` | 757 | summary>根据视锥角点构建光源视角的正交投影。</summary> |
| `static Vector3 ApplyTexelSnapping(` | 816 | summary>Texel Snapping：让正交投影对齐到 texel 边界，消除阴影抖动。</summary> |
| `static Matrix4x4 RebuildWithSnappedCenter(` | 832 | summary>用对齐后的中心重建 ViewProj。</summary> |

#### `YamaEngine.Rendering.CSMShadowMapResources`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:857`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>CSM 阴影贴图资源（纹理数组或图集）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CascadeCount` | 866 |  |
| `int ShadowMapSize` | 867 |  |
| `bool UseTextureArray` | 868 |  |
| `RHIFormat Format` | 869 |  |
| `RHITexture ShadowMap` | 871 |  |
| `RHIShaderResourceView SRV` | 872 |  |
| `RHIDepthStencilView GetDSV(int cascade)` | 873 |  |
| `CSMShadowMapResources(RHIDevice device, int cascadeCount, int size,` | 875 |  |
| `void Clear(RHICommandList cmdList, int cascade = -1)` | 958 |  |
| `void Dispose()` | 974 |  |

#### `YamaEngine.Rendering.CascadeShadowMapRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:995`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 级联阴影贴图渲染器 (Cascade Shadow Map Renderer)。 / 支持 4 级级联、自动划分、Texel Snapping、级联融合。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CascadeShadowConfig Config` | 1031 |  |
| `CascadeData[] Cascades` | 1032 |  |
| `CSMShadowMapResources? ShadowResources` | 1033 |  |
| `Vector3 LightDirection` | 1034 |  |
| `Vector3 LightColor` | 1039 |  |
| `float LightIntensity` | 1040 |  |
| `int TotalShadowDrawCalls` | 1042 |  |
| `int TotalCascadedObjects` | 1043 |  |
| `float LastShadowRenderTimeMs` | 1044 |  |
| `CascadeShadowMapRenderer(RHIDevice device, CascadeShadowConfig? config = null)` | 1046 |  |
| `void Initialize()` | 1058 | summary>初始化渲染器（创建阴影贴图、PSO、常量缓冲等）。</summary> |
| `void UpdateCascades(` | 1130 | summary>更新级联的投影矩阵和剔除。</summary> |
| `void RenderShadowMaps(RHICommandList cmdList)` | 1218 | summary>渲染所有级联的阴影贴图。</summary> |
| `void UpdateShadowSamplingConstants(CameraData camera)` | 1288 | summary>更新像素着色器常量缓冲（供主渲染阶段采样阴影使用）。</summary> |
| `void BindShadowResources(RHICommandList cmdList, int srvSlot, int cbSlot)` | 1365 | summary>绑定阴影贴图 SRV 到着色器（主渲染阶段）。</summary> |
| `void ApplyScreenSpaceFilter(` | 1376 | summary>应用屏幕空间阴影过滤（减少阴影噪声）。</summary> |
| `int SelectCascadeIndex(float viewSpaceDepth)` | 1405 |  |
| `(float blendWeight, int nextCascade) ComputeCascadeBlend(` | 1420 | summary>计算级联融合权重（用于级联间平滑过渡）。</summary> |
| `float SampleShadowFactorCPU(` | 1442 | summary>采样单个级联的阴影因子（CPU 参考）。</summary> |
| `float SampleShadowFactorBlendedCPU(` | 1475 | summary>采样阴影因子（考虑级联选择和融合）。</summary> |
| `float ComputeShadowFade(float viewSpaceDepth)` | 1496 |  |
| `void SetCascadeCount(int count)` | 1509 | summary>更改级联数量（需要重建阴影贴图）。</summary> |
| `void SetShadowMapSize(int size)` | 1521 | summary>更改阴影贴图分辨率（需要重建阴影贴图）。</summary> |
| `string GetDebugInfo()` | 1553 | summary>获取调试信息字符串。</summary> |
| `static readonly Vector4[] CascadeDebugColors = new Vector4[8]` | 1575 | summary>获取每级 cascade 的可视化颜色（调试用）。</summary> |
| `void Dispose()` | 1588 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.ShadowMapSampler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:1609`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>阴影贴图采样器：从阴影贴图采样并应用过滤。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShadowMapSampler(CSMShadowMapResources resources, CascadeData[] cascades)` | 1617 |  |
| `void SetDepthData(int cascade, float[] data)` | 1625 | summary>设置 CPU 端的深度数据（调试用）。</summary> |
| `float Sample(` | 1631 | summary>采样阴影贴图。</summary> |

#### `YamaEngine.Rendering.CameraData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:1760`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>相机数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 1762 |  |
| `Vector3 Forward` | 1763 |  |
| `Vector3 Right` | 1764 |  |
| `Vector3 Up` | 1765 |  |
| `float NearPlane = 0.1f` | 1766 |  |
| `float FarPlane = 1000.0f` | 1767 |  |
| `float FOV = 60.0f * MathF.PI / 180.0f` | 1768 |  |
| `float AspectRatio = 16.0f / 9.0f` | 1769 |  |
| `Vector3 LightDirection` | 1770 |  |
| `Matrix4x4 ViewMatrix` | 1771 |  |
| `Matrix4x4 ProjMatrix` | 1772 |  |
| `Matrix4x4 ViewProjMatrix` | 1773 |  |
| `Matrix4x4 InvViewProjMatrix` | 1774 |  |
| `Matrix4x4 ViewProjectionMatrix` | 1777 |  |
| `Matrix4x4 ProjectionMatrix` | 1779 | summary>投影矩阵（与 ProjMatrix 等价）。</summary> |
| `float FieldOfView` | 1781 | summary>视场角（弧度，同 FOV）。</summary> |
| `float NearClip` | 1783 | summary>近裁剪面（与 NearPlane 等价）。</summary> |
| `float FarClip` | 1785 | summary>远裁剪面（与 FarPlane 等价）。</summary> |
| `void UpdateMatrices()` | 1787 |  |

#### `YamaEngine.Rendering.RHIConstantBuffer`

- 类别：`public class`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:1804`
- 继承/泛型尾缀：`: RHIBuffer`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override RHIResourceState CurrentState` | 1806 |  |
| `override string Name` | 1807 |  |
| `override ulong AllocatedBytes` | 1808 |  |
| `void UpdateData<T>(ref T data) where T : struct` | 1809 |  |
| `override void Dispose()` | 1810 |  |

#### `YamaEngine.Rendering.RHIDepthStencilView`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:1813`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Dispose()` | 1815 |  |
| `static implicit operator RHIDescriptorHandle(RHIDepthStencilView v)` | 1817 | summary>隐式转换为底层描述符句柄（供 RHICommandList 绑定用）。</summary> |

#### `YamaEngine.Rendering.RHIShaderResourceView`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:1820`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Dispose()` | 1822 |  |

#### `YamaEngine.Rendering.RHIDSVDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:1825`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIFormat Format` | 1827 |  |
| `RHIDSVDimension ViewDimension` | 1828 |  |
| `int FirstArraySlice` | 1829 |  |
| `int ArraySize` | 1830 |  |

#### `YamaEngine.Rendering.RHIDSVDimension`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:1833`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.RHIMesh`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:1835`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int VertexCount` | 1837 |  |
| `int IndexCount` | 1838 |  |
| `int VertexStride` | 1839 |  |
| `void Dispose()` | 1840 |  |

#### `YamaEngine.Rendering.RendererViewExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/CascadeShadowMapRenderer.cs:1844`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染命名空间的视图创建扩展（返回渲染层视图句柄）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RHIDepthStencilView CreateDepthStencilView(this RHIDevice d, RHITexture tex, RHIDSVDesc desc)` | 1846 |  |
| `static RHIShaderResourceView CreateShaderResourceView(this RHIDevice d, RHITexture tex, RHISRVDesc desc)` | 1848 |  |
| `static void DrawIndexed(this RHICommandList cl, RHIMesh mesh)` | 1850 |  |
| `static void SetShaderResourceView(this RHICommandList cl, int slot, RHIShaderResourceView srv)` | 1852 |  |

### 源文件 `YamaEngine/Rendering/ChromaticAberrationVignette.cs`

该文件 766 行；下列 13 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.ChromaticAberrationSettings`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ChromaticAberrationVignette.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 28 | summary>是否启用。</summary> |
| `float Intensity` | 31 | summary>色差强度 [0, 1]。值越大偏移越明显。</summary> |
| `float StartOffset` | 34 | summary>从屏幕中心开始生效的径向距离 [0, 1]。</summary> |
| `static ChromaticAberrationSettings Default` | 37 | summary>默认设置。</summary> |
| `static ChromaticAberrationSettings Disabled` | 42 |  |

#### `YamaEngine.Rendering.ChromaticAberrationEffect`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ChromaticAberrationVignette.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 色差效果：RGB通道分别偏移采样。 / 算法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 Apply(` | 64 | summary> |
| `static Vector3 ApplyLensModel(` | 99 | summary> |

#### `YamaEngine.Rendering.VignetteSettings`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ChromaticAberrationVignette.cs:129`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 132 | summary>是否启用。</summary> |
| `float Intensity` | 135 | summary>暗角强度 [0, 1]。</summary> |
| `float Smoothness` | 138 | summary>过渡平滑度 [0, 1]。值越大暗角越柔和。</summary> |
| `float Roundness` | 141 | summary>暗角圆度 [0, 1]。1=圆形，0=方形。</summary> |
| `Vector3 Color` | 144 | summary>暗角颜色（通常黑色）。</summary> |
| `static VignetteSettings Default` | 147 | summary>默认设置。</summary> |
| `static VignetteSettings Disabled` | 153 |  |

#### `YamaEngine.Rendering.VignetteEffect`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ChromaticAberrationVignette.cs:163`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 暗角效果：画面边缘暗化。 / 算法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 Apply(Vector3 color, Vector2 uv, float intensity,` | 166 | summary>CPU 侧暗角计算。</summary> |

#### `YamaEngine.Rendering.FilmGrainType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ChromaticAberrationVignette.cs:203`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>颗粒类型。</summary>

#### `YamaEngine.Rendering.FilmGrainSettings`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ChromaticAberrationVignette.cs:215`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 218 | summary>是否启用。</summary> |
| `float Intensity` | 221 | summary>颗粒强度 [0, 1]。</summary> |
| `float Size` | 224 | summary>颗粒大小。影响噪声的空间频率。</summary> |
| `float Response` | 227 | summary>响应曲线 [0, 1]。控制颗粒在亮/暗区域的表现。</summary> |
| `FilmGrainType Type` | 230 | summary>颗粒类型。</summary> |
| `static FilmGrainSettings Default` | 233 | summary>默认设置。</summary> |
| `static FilmGrainSettings Disabled` | 239 |  |

#### `YamaEngine.Rendering.FilmGrainEffect`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ChromaticAberrationVignette.cs:250`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 胶片颗粒效果：基于时间的伪随机噪声。 / 算法：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Hash(int x, int y, int seed)` | 256 | summary> |
| `static float Noise(Vector2 uv, float time)` | 268 | summary> |
| `static Vector3 Apply(Vector3 color, Vector2 uv, float time,` | 282 | summary> |
| `static Vector2 TAAJitter(Vector2 uv, int frameIndex, float intensity)` | 305 | summary> |

#### `YamaEngine.Rendering.ToneMappingSettings`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ChromaticAberrationVignette.cs:336`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 339 | summary>是否启用。</summary> |
| `float Exposure` | 341 | summary>曝光值 (EV)。</summary> |
| `float Contrast` | 343 | summary>对比度。</summary> |
| `float Saturation` | 345 | summary>饱和度。</summary> |
| `static ToneMappingSettings Default` | 348 | summary>默认设置。</summary> |

#### `YamaEngine.Rendering.GodRaySettings`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ChromaticAberrationVignette.cs:360`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 363 | summary>是否启用。</summary> |
| `float Intensity` | 365 | summary>光线强度。</summary> |
| `float Decay` | 367 | summary>光线衰减率。</summary> |
| `int Samples` | 369 | summary>光线采样数。</summary> |
| `float Weight` | 371 | summary>光线权重。</summary> |
| `static GodRaySettings Default` | 374 | summary>默认设置。</summary> |
| `static GodRaySettings Disabled` | 380 |  |

#### `YamaEngine.Rendering.FXAASettings`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ChromaticAberrationVignette.cs:389`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 392 | summary>是否启用。</summary> |
| `float QualitySubpix` | 394 | summary>质量子像素去锯齿强度。</summary> |
| `float EdgeThreshold` | 396 | summary>边缘检测阈值。</summary> |
| `float EdgeThresholdMin` | 398 | summary>最小边缘阈值。</summary> |
| `static FXAASettings Default` | 401 | summary>默认设置。</summary> |

#### `YamaEngine.Rendering.ColorGradingSettings`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ChromaticAberrationVignette.cs:418`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Brightness` | 421 | summary>亮度调整 [-2, 2]。</summary> |
| `float Contrast` | 423 | summary>对比度 [0, 3]。</summary> |
| `float Saturation` | 425 | summary>饱和度 [0, 3]。</summary> |
| `float HueShift` | 427 | summary>色相偏移 [-180, 180] 度。</summary> |
| `float Temperature` | 429 | summary>色温 [-1 暖, +1 冷]。</summary> |
| `float Tint` | 431 | summary>色调偏移（绿-品红）。</summary> |
| `Vector3 Lift` | 435 | summary>Lift（阴影提升）：影响暗部区域。</summary> |
| `Vector3 Gamma` | 437 | summary>Gamma（伽马曲线）：影响中间调。</summary> |
| `Vector3 Gain` | 439 | summary>Gain（增益）：影响高光区域。</summary> |
| `Vector3 Shadows` | 443 | summary>阴影调整（Luminance 加权分离）。</summary> |
| `Vector3 Midtones` | 445 | summary>中间调调整。</summary> |
| `Vector3 Highlights` | 447 | summary>高光调整。</summary> |
| `RHITexture? LutTexture` | 451 | summary>3D LUT 纹理（32x32x32）。</summary> |
| `float LutIntensity` | 453 | summary>LUT 强度 [0, 1]。</summary> |
| `TonemapOperator Tonemap` | 457 | summary>色调映射算子。</summary> |
| `float Exposure` | 459 | summary>曝光 [0, 8]，默认 1。</summary> |
| `float GammaValue` | 461 | summary>伽马值（曲线中点控制）。</summary> |
| `float Vibrance` | 463 | summary>泛音（Vibrance）强度。</summary> |
| `float ShadowStart` | 465 | summary>分离调整过渡区间（阴影起止 / 高光起止）。</summary> |
| `float ShadowEnd` | 466 |  |
| `float HighlightStart` | 467 |  |
| `float HighlightEnd` | 468 |  |
| `float VignetteSmoothness` | 470 | summary>暗角平滑度。</summary> |
| `bool Enabled` | 472 | summary>该效果是否启用。</summary> |
| `static ColorGradingSettings Default` | 475 | summary>默认设置。</summary> |

#### `YamaEngine.Rendering.ColorGradingEffect`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ChromaticAberrationVignette.cs:509`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 颜色分级效果。 / 包含 CDL 色彩校正、色温/色调调整、饱和度/对比度、

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 ApplyCDL(Vector3 color, Vector3 slope, Vector3 offset, Vector3 power)` | 515 | summary> |
| `static Vector3 ApplyWhiteBalance(Vector3 color, float temperature, float tint)` | 534 | summary> |
| `static Vector3 ApplyHueShift(Vector3 color, float hueShiftDegrees)` | 553 | summary> |
| `static Vector3 ApplySaturation(Vector3 color, float saturation)` | 581 | summary> |
| `static Vector3 ApplyTonalRegions(Vector3 color,` | 596 | summary> |
| `static Vector3 ApplyFullGrading(Vector3 color, in ColorGradingSettings settings)` | 622 | summary> |
| `static Vector2 ComputeLutUV(Vector3 color, int lutSize = 32)` | 656 | summary> |

#### `YamaEngine.Rendering.LensEffectPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ChromaticAberrationVignette.cs:679`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 镜头特效组合管线：将色差、暗角、胶片颗粒合并为一个 Compute Shader Pass 执行。 / 颜色分级（含LUT）通常在独立的 Tonemap Pass 中执行。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsInitialized` | 691 | summary>是否已初始化。</summary> |
| `LensEffectPipeline(RHIDevice device)` | 693 |  |
| `void Initialize(int width, int height)` | 699 | summary>初始化。</summary> |
| `void ExecuteLensEffects(RHICommandList cmdList, RHITexture source, RHITexture output,` | 726 | summary> |
| `void ExecuteColorGrading(RHICommandList cmdList, RHITexture source, RHITexture output,` | 744 | summary> |
| `void Dispose()` | 758 | summary>释放资源。</summary> |

### 源文件 `YamaEngine/Rendering/ClusterForwardRenderer.cs`

该文件 1209 行；下列 19 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Numerics`, `System.Runtime.InteropServices`, `System.Text`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.ClusterForwardRendererConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>聚簇前向渲染器配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ClusterCountX = 16` | 39 | summary>X 方向簇数量（屏幕水平切分）。</summary> |
| `int ClusterCountY = 16` | 41 | summary>Y 方向簇数量（屏幕垂直切分）。</summary> |
| `int ClusterCountZ = 24` | 43 | summary>Z 方向簇数量（深度切片）。</summary> |
| `float NearPlane = 0.1f` | 45 | summary>近平面。</summary> |
| `float FarPlane = 500.0f` | 47 | summary>远平面。</summary> |
| `float ZLogExp = 3.0f` | 49 | summary>Z 轴对数分布指数。越大近处簇越密。</summary> |
| `int MaxLightsPerCluster = 256` | 51 | summary>每簇最大光源数（超出会被截断）。</summary> |
| `int MaxTotalLights = 4096` | 53 | summary>全局最大光源数。</summary> |
| `bool EnableZPrePass = true` | 55 | summary>启用 Z-PrePass。</summary> |
| `bool EnableClusteredLighting = true` | 57 | summary>启用 Clustered Lighting（关闭则退化为传统前向）。</summary> |
| `bool EnableCSM = true` | 59 | summary>启用级联阴影。</summary> |
| `int CSMShadowCount = 4` | 61 | summary>级联数量。</summary> |
| `int CSMResolution = 2048` | 63 | summary>级联阴影分辨率。</summary> |
| `float CSMSplitExponent = 0.75f` | 65 | summary>级联分割指数。</summary> |
| `bool EnableOIT = true` | 67 | summary>启用 OIT（顺序无关透明）。</summary> |
| `int OITMaxPixels = 4` | 69 | summary>OIT 最大像素数。</summary> |
| `bool DebugHeatmap = false` | 71 | summary>启用 Debug 热力图。</summary> |
| `bool DebugClusterBounds = false` | 73 | summary>启用 Debug 簇边界可视化。</summary> |
| `LightCullingPrecision CullingPrecision = LightCullingPrecision.AABB` | 75 | summary>光源剔除精度模式。</summary> |
| `bool UseComputeForClustering = true` | 77 | summary>集群光照使用 Compute Shader。</summary> |
| `TransparentSortMode TransparentSort = TransparentSortMode.RadixSort` | 79 | summary>透明物体排序方法。</summary> |

#### `YamaEngine.Rendering.LightCullingPrecision`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>光源剔除精度。</summary>

#### `YamaEngine.Rendering.TransparentSortMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:92`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>透明物体排序模式。</summary>

#### `YamaEngine.Rendering.ClusterCoord`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:106`
- 继承/泛型尾缀：`: IEquatable<ClusterCoord>`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int X, Y, Z` | 108 |  |
| `ClusterCoord(int x, int y, int z)` | 110 |  |
| `bool Equals(ClusterCoord other)` | 112 |  |
| `override bool Equals(object? obj)` | 113 |  |
| `override int GetHashCode()` | 114 |  |
| `static bool operator ==(ClusterCoord a, ClusterCoord b)` | 115 |  |
| `static bool operator !=(ClusterCoord a, ClusterCoord b)` | 116 |  |
| `readonly int Flatten(int gridX, int gridY)` | 119 | summary>展平为一维索引。</summary> |

#### `YamaEngine.Rendering.ClusterAABB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:124`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Min` | 126 |  |
| `Vector3 Max` | 127 |  |
| `readonly bool Contains(Vector3 point)` | 130 | summary>检测点是否在 AABB 内。</summary> |
| `readonly bool IntersectsSphere(Vector3 center, float radius)` | 138 | summary>AABB 和球的相交测试。</summary> |
| `void Expand(Vector3 point)` | 147 | summary>扩展 AABB 包含一个点。</summary> |
| `readonly float Diagonal()` | 154 | summary>计算 AABB 对角线长度。</summary> |
| `readonly Vector3 Center()` | 157 | summary>计算 AABB 中心。</summary> |
| `readonly Vector3[] GetCorners()` | 160 | summary>获取 AABB 的 8 个顶点。</summary> |
| `static ClusterAABB Union(ClusterAABB a, ClusterAABB b)` | 172 | summary>合并两个 AABB。</summary> |
| `readonly float Volume()` | 182 | summary>AABB 体积。</summary> |

#### `YamaEngine.Rendering.GPUClusterData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint LightCount` | 193 |  |
| `uint LightOffset` | 194 |  |
| `Vector2 MinZ_MaxZ; // X = MinZ, Y = MaxZ` | 195 |  |
| `uint Pad0, Pad1` | 196 |  |

#### `YamaEngine.Rendering.ClusterForwardCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:201`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProj` | 203 |  |
| `Matrix4x4 InvViewProj` | 204 |  |
| `Matrix4x4 View` | 205 |  |
| `Matrix4x4 InvProj` | 206 |  |
| `Matrix4x4 InvView` | 207 |  |
| `Vector3 CameraPos` | 208 |  |
| `float NearPlane` | 209 |  |
| `float FarPlane` | 210 |  |
| `Vector3 GridDim` | 211 |  |
| `float InvGridDimX` | 212 |  |
| `float InvGridDimY` | 213 |  |
| `float InvGridDimZ` | 214 |  |
| `float ZLogExp` | 215 |  |
| `float TileScaleX` | 216 |  |
| `float TileScaleY` | 217 |  |
| `int MaxLightsPerCluster` | 218 |  |
| `int LightCount` | 219 |  |
| `int EnableShadows` | 220 |  |
| `float Pad0` | 221 |  |
| `int CSMShadowCount` | 222 |  |
| `Vector3 Pad1` | 223 |  |

#### `YamaEngine.Rendering.CFRCsmCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:228`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 LightViewProj0` | 230 |  |
| `Matrix4x4 LightViewProj1` | 231 |  |
| `Matrix4x4 LightViewProj2` | 232 |  |
| `Matrix4x4 LightViewProj3` | 233 |  |
| `Vector4 SplitDistances` | 234 |  |
| `Vector4 CascadeColor` | 235 |  |
| `Vector3 LightDir` | 236 |  |
| `float ShadowBias` | 237 |  |
| `float NormalBias` | 238 |  |
| `float FilterRadius` | 239 |  |
| `int ShadowMapSize` | 240 |  |
| `Vector2 TexelOffset0` | 241 |  |
| `Vector2 TexelOffset1` | 242 |  |
| `Vector2 TexelOffset2` | 243 |  |
| `Vector2 TexelOffset3` | 244 |  |

#### `YamaEngine.Rendering.ClusterGridBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:252`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>聚簇网格构建器：CPU 端构建 3D 聚簇网格，分配光源。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridCountX` | 260 |  |
| `int GridCountY` | 261 |  |
| `int GridCountZ` | 262 |  |
| `int TotalClusters` | 263 |  |
| `IReadOnlyList<int>[] ClusterLights` | 264 |  |
| `ClusterGridBuilder(ClusterForwardRendererConfig config)` | 266 |  |
| `void BuildGrid(Matrix4x4 invViewProj, float screenWidth, float screenHeight)` | 277 | summary>根据相机参数重新计算每个簇的 AABB。</summary> |
| `void AssignLights(IReadOnlyList<GPULight> lights, Vector3[] positions, int[] types, float[] ranges)` | 348 | summary>分配光源到聚簇。支持点光源、聚光灯和方向光。</summary> |
| `ClusterCompactResult Compact()` | 433 | summary>把稀疏的光源索引压缩成连续的 Link List（GPU 友好的格式）。</summary> |
| `ClusterAABB GetClusterAABB(ClusterCoord coord)` | 465 | summary>获取指定簇的 AABB。</summary> |
| `ulong EstimateMemoryBytes()` | 472 | summary>估算簇网格内存占用。</summary> |
| `(int max, int avg, int empty, int overflow) GetClusterLightStats()` | 482 | summary>获取每个簇的光源数统计。</summary> |

#### `YamaEngine.Rendering.ClusterCompactResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:498`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>紧凑化结果（GPU buffer 数据）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GPUClusterData[]? ClusterData` | 500 |  |
| `uint[]? LightIndexList` | 501 |  |
| `uint[]? GlobalLights` | 502 |  |
| `int TotalLightIndices` | 503 |  |

#### `YamaEngine.Rendering.ZPrePassRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:511`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Z-PrePass：先生成深度缓冲，后续光照剔除和 HSR 可以用。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsEnabled` | 516 |  |
| `int DrawCallCount` | 517 |  |
| `int TriCount` | 518 |  |
| `ZPrePassRenderer(RHIDevice device)` | 520 |  |
| `void Render(RHICommandList cmd, RenderMeshInstance[] opaqueMeshes, RHITexture depthTarget)` | 547 | summary>执行 Z-PrePass。</summary> |

#### `YamaEngine.Rendering.OpaqueForwardPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:583`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>不透明物体前向渲染 Pass，使用聚簇光照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int DrawCallCount` | 589 |  |
| `int TriCount` | 590 |  |
| `OpaqueForwardPass(RHIDevice device)` | 592 |  |
| `void Render(RHICommandList cmd, ClusterForwardCB clusterCB,` | 615 | summary>渲染不透明物体。</summary> |

#### `YamaEngine.Rendering.OITRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:681`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>顺序无关透明渲染器，使用 Per-Pixel Linked List。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsEnabled` | 690 |  |
| `int MaxFragmentsPerPixel` | 691 |  |
| `OITRenderer(RHIDevice device)` | 693 |  |
| `void InitResources(int width, int height)` | 700 | summary>初始化 OIT 资源。</summary> |
| `void Render(RHICommandList cmd, RenderMeshInstance[] transparentMeshes, RHITexture depthTarget)` | 714 | summary>渲染透明物体到 OIT 缓冲区。</summary> |
| `void Resolve(RHICommandList cmd, RHITexture colorTarget, RHITexture depthTarget)` | 724 | summary>解析 OIT 结果并合成到最终颜色目标。</summary> |
| `void Resized(int width, int height)` | 730 |  |

#### `YamaEngine.Rendering.CSMManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:744`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>级联阴影贴图管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? ShadowMap` | 753 |  |
| `int ShadowMapSize` | 754 |  |
| `CSMManager(RHIDevice device, ClusterForwardRendererConfig config)` | 756 |  |
| `void ComputeCascades(Matrix4x4 viewProj, Vector3 lightDir, float near, float far)` | 794 | summary>计算级联分割和光空间矩阵。</summary> |
| `void RenderShadows(RHICommandList cmd, RenderMeshInstance[] shadowCasters)` | 848 | summary>渲染阴影贴图。</summary> |
| `CFRCsmCB BuildCsmCB(Vector3 lightDir)` | 880 | summary>构建 CSM CB。</summary> |
| `void Dispose()` | 903 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.PBRMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:917`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>最小占位 PBR 材质类型。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? AlbedoTexture` | 919 |  |
| `RHITexture? NormalTexture` | 920 |  |
| `RHITexture? RoughnessTexture` | 921 |  |
| `RHITexture? MetallicTexture` | 922 |  |
| `RHITexture? AOTexture` | 923 |  |
| `RHITexture? EmissiveTexture` | 924 |  |
| `bool TwoSided` | 925 |  |
| `bool AlphaTest` | 926 |  |
| `int MaterialId` | 927 |  |
| `ShadingModel ShadingModel = ShadingModel.DefaultLit` | 928 |  |

#### `YamaEngine.Rendering.RenderMeshInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:932`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染网格实例。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 934 |  |
| `RenderMesh? Mesh` | 935 |  |
| `PBRMaterial? Material` | 936 |  |
| `Matrix4x4 WorldMatrix = Matrix4x4.Identity` | 937 |  |
| `Matrix4x4 PrevWorldMatrix = Matrix4x4.Identity` | 938 |  |
| `bool Visible = true` | 939 |  |
| `bool CastShadow = true` | 940 |  |
| `bool ReceiveShadow = true` | 941 |  |
| `bool IsTransparent = false` | 942 |  |
| `bool IsSkinned = false` | 943 |  |
| `int ObjectId` | 944 |  |
| `float DistanceSquaredToScreen` | 945 |  |

#### `YamaEngine.Rendering.RenderObjectCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:950`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 World` | 952 |  |
| `Matrix4x4 InvWorld` | 953 |  |
| `Matrix4x4 WorldViewProj` | 954 |  |
| `Matrix4x4 PrevWorldViewProj` | 955 |  |
| `int ObjectId` | 956 |  |
| `int MaterialId` | 957 |  |
| `float Pad0, Pad1` | 958 |  |

#### `YamaEngine.Rendering.ClusterForwardStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:962`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>聚簇前向渲染器帧统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalDrawCalls` | 964 |  |
| `int OpaqueDrawCalls` | 965 |  |
| `int TransparentDrawCalls` | 966 |  |
| `int ShadowDrawCalls` | 967 |  |
| `int TotalTriangles` | 968 |  |
| `int ClusterCount` | 969 |  |
| `int ActiveClusterCount` | 970 |  |
| `float ClusterBuildMs` | 971 |  |
| `float ZPrePassMs` | 972 |  |
| `float OpaqueMs` | 973 |  |
| `float TransparentMs` | 974 |  |
| `float ShadowMs` | 975 |  |
| `float TotalMs` | 976 |  |

#### `YamaEngine.Rendering.ClusterForwardRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusterForwardRenderer.cs:980`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>yama聚簇前向渲染器。完整实现 16x16x24 3D 聚簇网格。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ClusterForwardRendererConfig Config` | 1004 |  |
| `ClusterForwardStats LastStats` | 1005 |  |
| `RHITexture? OutputColor` | 1006 |  |
| `RHITexture? OutputDepth` | 1007 |  |
| `ClusterForwardRenderer(RHIDevice device, ClusterForwardRendererConfig? config = null)` | 1009 |  |
| `void Resize(int width, int height)` | 1026 | summary>初始化/调整渲染目标。</summary> |
| `void Render(RHICommandList cmd, Matrix4x4 viewProj, Matrix4x4 invViewProj,` | 1062 | summary>渲染一帧。</summary> |
| `string GetDebugInfo()` | 1181 | summary>获取聚簇调试信息。</summary> |
| `void Dispose()` | 1194 |  |

### 源文件 `YamaEngine/Rendering/ClusteredForwardRenderer.cs`

该文件 303 行；下列 7 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Numerics`, `System.Runtime.InteropServices`, `System.Text`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.ClusteredForwardConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusteredForwardRenderer.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Forward+ 渲染器配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TileSize = 16` | 31 |  |
| `int MaxLightsPerTile = 64` | 32 |  |
| `int MaxTotalLights = 2048` | 33 |  |
| `bool EnableZPrePass = true` | 34 |  |
| `bool EnableCSM = true` | 35 |  |
| `int CSMCount = 4` | 36 |  |
| `int CSMResolution = 2048` | 37 |  |
| `float CSMSplitExp = 0.75f` | 38 |  |
| `bool EnableOIT = false` | 39 |  |
| `bool DepthBounds = true` | 40 |  |
| `bool UseComputeCulling = true` | 41 |  |
| `bool EnableDebugOverlay = false` | 42 |  |
| `static ClusteredForwardConfig Default` | 43 |  |
| `static ClusteredForwardConfig Performance` | 44 |  |
| `static ClusteredForwardConfig Quality` | 45 |  |

#### `YamaEngine.Rendering.FPTileData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ClusteredForwardRenderer.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinDepth` | 52 |  |
| `float MaxDepth` | 53 |  |
| `uint LightCount` | 54 |  |
| `uint LightOffset` | 55 |  |

#### `YamaEngine.Rendering.FPLightingCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ClusteredForwardRenderer.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 InvViewProj` | 62 |  |
| `Vector3 CameraPos` | 63 |  |
| `float NearPlane` | 64 |  |
| `float FarPlane` | 65 |  |
| `Vector2 ScreenSize` | 66 |  |
| `Vector2 InvScreenSize` | 67 |  |
| `Vector2 TileSize` | 68 |  |
| `float InvTileSizeX` | 69 |  |
| `float InvTileSizeY` | 70 |  |
| `Vector2 TileCount` | 71 |  |
| `int MaxLightsPerTile` | 72 |  |
| `int LightCount` | 73 |  |
| `int DepthBounds` | 74 |  |
| `float Pad0` | 75 |  |

#### `YamaEngine.Rendering.FPTileDepthReducer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusteredForwardRenderer.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Forward+ tile 深度范围计算器（compute shader 或 CPU fallback）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridX` | 85 |  |
| `int GridY` | 86 |  |
| `FPTileData[] Tiles` | 87 |  |
| `FPTileDepthReducer(ClusteredForwardConfig config)` | 89 |  |
| `void Init(int sw, int sh)` | 91 |  |
| `void ComputeDepthRanges(RHITexture depthTex, RHICommandList cmd)` | 103 | summary>CPU 端计算 tile 的 depth range（从深度缓冲读取）。</summary> |

#### `YamaEngine.Rendering.FPLightCuller`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusteredForwardRenderer.cs:118`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Forward+ 光源剔除器（2.5D：tile + depth range）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FPTileData[] TileData` | 125 |  |
| `uint[] LightIndices` | 126 |  |
| `int GridX` | 127 |  |
| `int GridY` | 128 |  |
| `FPLightCuller(ClusteredForwardConfig config)` | 130 |  |
| `void Init(int sw, int sh)` | 132 |  |
| `void CullLights(GPULight[] lights, FPTileData[] depthTiles, Matrix4x4 invViewProj, Matrix4x4 viewProj, int sw, int sh)` | 142 | summary>2.5D 光源剔除：利用 tile 的 depth range 做更精确的测试。</summary> |
| `float GetAverageLightsPerTile()` | 199 |  |

#### `YamaEngine.Rendering.FPStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ClusteredForwardRenderer.cs:208`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Forward+ 统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double TotalMs, ZPrePassMs, DepthReduceMs, LightCullMs, ShadeMs` | 210 |  |
| `int DrawCalls, Lights, Tiles, AvgLightsPerTileInt` | 211 |  |

#### `YamaEngine.Rendering.ClusteredForwardRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusteredForwardRenderer.cs:215`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>yama Forward+ 渲染器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ClusteredForwardConfig Config` | 225 |  |
| `FPStats LastStats` | 226 |  |
| `RHITexture? Output` | 227 |  |
| `ClusteredForwardRenderer(RHIDevice device, ClusteredForwardConfig? config = null)` | 229 |  |
| `void Resize(int w, int h)` | 236 |  |
| `void Render(RHICommandList cmd, Matrix4x4 viewProj, Matrix4x4 invViewProj, Vector3 camPos, float near, float far, GPULight[] lights, RenderMeshInstance[] meshes)` | 249 |  |
| `string GetDebugInfo()` | 300 |  |
| `void Dispose()` | 301 |  |

### 源文件 `YamaEngine/Rendering/ClusteredLighting.cs`

该文件 398 行；下列 6 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.LightType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ClusteredLighting.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>光源类型。数值与底层光照数据布局对齐，可用于 (LightType) 强转。</summary>

#### `YamaEngine.Rendering.GPULight`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ClusteredLighting.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 42 |  |
| `float Range` | 43 |  |
| `Vector3 Direction` | 44 |  |
| `float SpotAngle` | 45 |  |
| `Vector3 Color` | 46 |  |
| `float Intensity` | 47 |  |
| `Vector3 ShadowMapOffset` | 48 |  |
| `int Type` | 49 |  |
| `Vector2 ShadowMapScale` | 50 |  |
| `int CastShadows` | 51 |  |
| `int Pad` | 52 |  |

#### `YamaEngine.Rendering.ClusteredLightingSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusteredLighting.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>集群光照配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ClusterCountX = 64` | 59 | summary>屏幕 X 方向簇数量。</summary> |
| `int ClusterCountY = 64` | 61 | summary>屏幕 Y 方向簇数量。</summary> |
| `int ClusterCountZ = 32` | 63 | summary>视图 Z 方向簇数量。</summary> |
| `float NearPlane = 0.1f` | 65 | summary>近平面。</summary> |
| `float FarPlane = 1000.0f` | 67 | summary>远平面。</summary> |
| `float ZDistributionExp = 2.0f` | 69 | summary>Z 分布指数 (0=线性, 1=均匀对数)。</summary> |
| `int MaxLightsPerCluster = 128` | 71 | summary>每簇最大光源数。</summary> |
| `int MaxTotalLights = 1024` | 73 | summary>全局最大光源数。</summary> |
| `bool DebugHeatmap = false` | 75 | summary>启用热力图调试。</summary> |

#### `YamaEngine.Rendering.ClusterLightData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ClusteredLighting.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Offset` | 82 |  |
| `uint Count` | 83 |  |
| `uint Pad0` | 84 |  |
| `uint Pad1` | 85 |  |

#### `YamaEngine.Rendering.ClusteredLightingCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ClusteredLighting.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 InvProj` | 92 |  |
| `Matrix4x4 ViewMatrix` | 93 |  |
| `Vector2 ClusterSize` | 94 |  |
| `float NearPlane` | 95 |  |
| `float FarPlane` | 96 |  |
| `float ZDistributionExp` | 97 |  |
| `int ClusterCountX` | 98 |  |
| `int ClusterCountY` | 99 |  |
| `int ClusterCountZ` | 100 |  |
| `int TotalClusterCount` | 101 |  |
| `int LightCount` | 102 |  |
| `int MaxLightsPerCluster` | 103 |  |
| `Vector2 Resolution` | 104 |  |
| `float Pad0` | 105 |  |

#### `YamaEngine.Rendering.ClusteredLighting`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ClusteredLighting.cs:111`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Clustered Lighting 主系统: 管理分簇、光源分配与光照计算。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ClusteredLightingSettings Settings` | 138 |  |
| `int LightCount` | 139 |  |
| `IReadOnlyList<GPULight> Lights` | 140 |  |
| `RHIBuffer? LightBuffer` | 141 |  |
| `RHIBuffer? ClusterLightDataBuffer` | 142 |  |
| `RHIBuffer? LightIndexBuffer` | 143 |  |
| `ClusteredLighting(RHIDevice device, ClusteredLightingSettings? settings = null)` | 145 |  |
| `void Initialize(int width, int height)` | 152 | summary>初始化 GPU 资源与管线。</summary> |
| `void AddLight(in GPULight light)` | 266 | summary>添加光源。</summary> |
| `void ClearLights()` | 274 | summary>清除所有光源。</summary> |
| `void UpdateLightBuffer(RHICommandList cmdList)` | 281 | summary>更新 GPU 光源缓冲 (若光源列表有变化)。</summary> |
| `void Update(RHICommandList cmdList, in Matrix4x4 view, in Matrix4x4 proj)` | 290 | summary>每帧更新: 构建簇 AABB + 光源剔除 + 生成分簇列表。</summary> |
| `void RenderLighting(RHICommandList cmdList, RHITexture sceneColor,` | 345 | summary>执行 Clustered Deferred Lighting Pass。</summary> |
| `void Resize(int width, int height)` | 369 | summary>窗口尺寸变化。</summary> |
| `void Dispose()` | 383 | summary>释放资源。</summary> |

### 源文件 `YamaEngine/Rendering/ColorGrading.cs`

该文件 271 行；下列 11 个类型声明。

#### `YamaEngine.Rendering.TonemapOperator`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ColorGrading.cs:3`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.ColorSpace`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ColorGrading.cs:4`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.WhiteBalanceMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ColorGrading.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.LutResolution`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ColorGrading.cs:6`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.ColorGrading`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGrading.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ColorGradingSettings Settings` | 11 |  |
| `Vector3 Apply(Vector3 color)` | 13 |  |
| `Vector3 ApplyTonemapping(Vector3 color)` | 26 |  |
| `Vector3 ApplyWhiteBalance(Vector3 color)` | 41 |  |
| `Vector3 ApplyContrast(Vector3 color)` | 51 |  |
| `Vector3 ApplySaturation(Vector3 color)` | 58 |  |
| `Vector3 ApplyVibrance(Vector3 color)` | 65 |  |
| `Vector3 ApplyLiftGammaGain(Vector3 color)` | 76 |  |
| `Vector3 ApplyHueShift(Vector3 color)` | 84 |  |
| `Vector3 ApplyShadowsMidtonesHighlights(Vector3 color)` | 94 |  |
| `float ApplyVignette(Vector2 uv, float intensity)` | 105 |  |
| `float ApplyFilmGrain(float value, float strength)` | 113 |  |
| `(Vector2 redOffset, Vector2 blueOffset) ApplyChromaticAberration(float intensity)` | 120 |  |
| `static string[] OperatorNames =` | 171 |  |
| `static float[] OperatorEval(Vector3 color, TonemapOperator op)` | 172 |  |

#### `YamaEngine.Rendering.BloomEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGrading.cs:180`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Intensity = 1f, Threshold = 1f, SoftThreshold = 0.5f, Scatter = 0.7f` | 182 |  |
| `int DownsampleSteps = 6, UpsampleSteps = 6` | 183 |  |
| `float AnamorphicRatio = 1f` | 184 |  |
| `float[] GenerateKernel(int radius, float sigma)` | 185 |  |
| `float Prefilter(float luminance)` | 197 |  |

#### `YamaEngine.Rendering.MotionBlurEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGrading.cs:207`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SampleCount = 8; public float Strength = 1f, MaxRadius = 0.5f` | 209 |  |
| `bool FullResolution; public int Downsample = 2` | 210 |  |

#### `YamaEngine.Rendering.DepthOfFieldEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGrading.cs:213`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FocalDistance = 10f, FocalRegion = 3f, MaxBlurSize = 0.5f` | 215 |  |
| `int SampleCount = 16` | 216 |  |
| `bool Autofocus; public float FocusSpeed = 5f` | 217 |  |

#### `YamaEngine.Rendering.Quality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ColorGrading.cs:218`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Quality BlurQuality = Quality.High16Taps` | 219 |  |
| `float ComputeCoC(float depth, float focalDist, float focalRegion)` | 221 |  |

#### `YamaEngine.Rendering.LensFlareEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGrading.cs:228`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Intensity = 0.2f, Brightness = 1f, Scale = 1f` | 230 |  |
| `int GhostCount = 5; public float GhostDispersal = 0.3f, HaloWidth = 0.5f` | 231 |  |
| `float FlareThreshold = 0.5f` | 232 |  |
| `float ChromaticAberration = 0.002f` | 233 |  |
| `float[] GenerateGhostPositions(float angle, float brightness)` | 234 |  |

#### `YamaEngine.Rendering.SSAOEffect`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGrading.cs:249`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Radius = 0.5f, Power = 2f, Bias = 0.025f` | 251 |  |
| `int SampleCount = 16; public float BlurSigma = 2f` | 252 |  |
| `bool HalfResolution = false` | 253 |  |
| `int BlurPasses = 2` | 254 |  |
| `float[] GenerateSampleKernel()` | 256 |  |

### 源文件 `YamaEngine/Rendering/ColorGradingSystem.cs`

该文件 2465 行；下列 29 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.IO`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.LUTFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>LUT 加载格式。</summary>

#### `YamaEngine.Rendering.LUTDimension`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>LUT 维度。</summary>

#### `YamaEngine.Rendering.LUTInterpolation`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>LUT 插值方式。</summary>

#### `YamaEngine.Rendering.ColorGradingSpace`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>调色工作空间。</summary>

#### `YamaEngine.Rendering.FilmEmulationPreset`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>胶片模拟预设。</summary>

#### `YamaEngine.Rendering.TonalRange`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>调色区域（基于亮度）。</summary>

#### `YamaEngine.Rendering.LUT3D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:119`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>3D LUT 数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Size` | 124 |  |
| `LUTFormat SourceFormat` | 125 |  |
| `string Name` | 126 |  |
| `string FilePath` | 127 |  |
| `float DomainMin` | 128 |  |
| `float DomainMax` | 129 |  |
| `LUT3D(int size, LUTFormat format = LUTFormat.Cube)` | 131 |  |
| `Span<float> Data` | 140 |  |
| `Vector3 this[int r, int g, int b]` | 142 |  |
| `Vector3 SampleTrilinear(Vector3 uvw)` | 159 | summary>CPU 端三线性采样（调试用，生产环境走 GPU）。</summary> |
| `Vector3 SampleTetrahedral(Vector3 uvw)` | 191 | summary>四面体插值采样（质量更好）。</summary> |
| `void Dispose()` | 230 |  |

#### `YamaEngine.Rendering.LUT1D`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:241`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>1D LUT（Shaper LUT）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Size` | 246 |  |
| `int ChannelCount` | 247 |  |
| `LUT1D(int size, int channels = 3)` | 249 |  |
| `Span<float> Data` | 256 |  |
| `Vector3 Sample(float r, float g, float b)` | 258 |  |
| `void Dispose()` | 277 |  |

#### `YamaEngine.Rendering.ASC_CDL`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:293`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Slope` | 296 | summary>Slope（Gain，乘法）。</summary> |
| `Vector3 Offset` | 298 | summary>Offset（Lift，加法）。</summary> |
| `Vector3 Power` | 300 | summary>Power（Gamma，幂）。</summary> |
| `float Saturation` | 302 | summary>Saturation。</summary> |
| `static ASC_CDL Identity` | 304 |  |
| `Vector3 Apply(Vector3 color)` | 314 |  |
| `static Vector3 ApplySaturation(Vector3 color, float sat)` | 328 |  |

#### `YamaEngine.Rendering.ColorGradingParams`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:337`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：41
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Temperature = 6500.0f` | 341 | summary>白平衡色温（Kelvin，2800=暖黄，10000=冷蓝）。</summary> |
| `float Tint = 0.0f` | 343 | summary>白平衡色调（绿/品红，-100~100）。</summary> |
| `float Contrast = 1.0f` | 345 | summary>对比度（0.5~2.0，1.0=无变化）。</summary> |
| `float Saturation = 1.0f` | 347 | summary>全局饱和度。</summary> |
| `float ExposureOffset = 0.0f` | 349 | summary>全局亮度（曝光偏移，stop）。</summary> |
| `ASC_CDL Shadows = ASC_CDL.Identity` | 352 |  |
| `ASC_CDL Midtones = ASC_CDL.Identity` | 353 |  |
| `ASC_CDL Highlights = ASC_CDL.Identity` | 354 |  |
| `float ShadowRange = 0.18f` | 356 | summary>阴影/中间调分界（luma 0~1）。</summary> |
| `float HighlightRange = 0.7f` | 358 | summary>中间调/高光分界。</summary> |
| `float TonalFeathering = 0.2f` | 360 | summary>区域过渡平滑度。</summary> |
| `Vector3 Lift = Vector3.Zero;     // 阴影偏移` | 363 |  |
| `Vector3 Gamma = Vector3.One;     // 中间调幂` | 364 |  |
| `Vector3 Gain = Vector3.One;      // 高光乘法` | 365 |  |
| `float HueShift = 0.0f` | 369 | summary>色相偏移（-180~180度）。</summary> |
| `float HSL_Saturation = 1.0f` | 371 | summary>HSL 饱和度（0~2）。</summary> |
| `float HSL_Lightness = 1.0f` | 373 | summary>HSL 亮度（0~2）。</summary> |
| `Matrix3x3 ChannelMixer = Matrix3x3.Identity` | 377 | summary>RGB 通道混合矩阵（3x3，按行存：R=G_out_R, G_out_R, B_out_R）。</summary> |
| `bool EnableLUT = false` | 380 |  |
| `string LUTPath = string.Empty` | 381 |  |
| `float LUTBlend = 1.0f; // 0=原图，1=完全用 LUT` | 382 |  |
| `FilmEmulationPreset FilmPreset = FilmEmulationPreset.None` | 385 |  |
| `float FilmStrength = 1.0f` | 386 |  |
| `bool EnableGrain = false` | 389 |  |
| `float GrainAmount = 0.1f` | 390 |  |
| `float GrainSize = 1.5f` | 391 |  |
| `float GrainLumaResponse = 0.5f` | 393 | summary>颗粒亮度响应（0=均匀，1=暗部更多）。</summary> |
| `int GrainSeed = 42` | 394 |  |
| `bool EnableVignette = false` | 397 |  |
| `float VignetteIntensity = 0.5f` | 398 |  |
| `float VignetteRadius = 0.8f` | 399 |  |
| `float VignetteSoftness = 0.5f` | 400 |  |
| `Vector3 VignetteColor = new(0, 0, 0)` | 401 |  |
| `bool VignetteRoundness = true` | 402 |  |
| `ColorGradingSpace WorkingSpace = ColorGradingSpace.LinearSRGB` | 405 |  |
| `static ColorGradingParams Default` | 408 |  |
| `static ColorGradingParams Cinematic` | 410 |  |
| `static ColorGradingParams Vintage` | 427 |  |
| `static ColorGradingParams CoolTeal` | 441 |  |
| `static ColorGradingParams WarmGoldenHour` | 451 |  |
| `ColorGradingParams Clone()` | 461 | summary>克隆。</summary> |

#### `YamaEngine.Rendering.Matrix3x3`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:469`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float M00, M01, M02` | 471 |  |
| `float M10, M11, M12` | 472 |  |
| `float M20, M21, M22` | 473 |  |
| `static Matrix3x3 Identity` | 475 |  |
| `Vector3 Transform(Vector3 v)` | 482 |  |
| `static Matrix3x3 operator *(Matrix3x3 a, Matrix3x3 b)` | 487 |  |

#### `YamaEngine.Rendering.LUTLoader`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:506`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>LUT 文件加载器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static LUT3D? Load3D(string path)` | 509 | summary>从文件加载 3D LUT。</summary> |
| `static LUT3D LoadCube(string path)` | 536 | summary>加载 .cube 格式（Adobe）。</summary> |
| `static LUT3D Load3DL(string path)` | 612 | summary>加载 .3dl 格式（Autodesk）。</summary> |
| `static LUT3D LoadBinary(string path)` | 660 | summary>加载二进制格式（自定义，最快）。</summary> |
| `static void SaveBinary(LUT3D lut, string path)` | 692 | summary>保存为二进制格式。</summary> |
| `static LUT3D GenerateIdentity(int size)` | 707 | summary>生成恒等 LUT（不做任何变换，调试用）。</summary> |
| `static LUT3D GenerateTemperatureLUT(int size, float kelvin)` | 721 | summary>生成色温 LUT（暖色/冷色）。</summary> |

#### `YamaEngine.Rendering.ColorSpaceTransform`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:750`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>颜色空间转换工具。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float SRGBToLinear(float v)` | 754 |  |
| `static float LinearToSRGB(float v)` | 760 |  |
| `static Vector3 SRGBToLinear(Vector3 c)` | 766 |  |
| `static Vector3 LinearToSRGB(Vector3 c)` | 770 |  |
| `static Vector3 LinearSRGBToACEScg(Vector3 c)` | 789 |  |
| `static Vector3 ACEScgToLinearSRGB(Vector3 c)` | 790 |  |
| `static float ACEScctToACEScg(float v)` | 794 |  |
| `static float ACEScgToACEScct(float v)` | 802 |  |
| `static Vector3 ToWorkingSpace(Vector3 linearSRGB, ColorGradingSpace space)` | 809 |  |
| `static Vector3 FromWorkingSpace(Vector3 c, ColorGradingSpace space)` | 826 |  |

#### `YamaEngine.Rendering.WhiteBalance`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:849`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>白平衡计算器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 ComputeBalance(float kelvin, float tint)` | 854 | summary>根据色温计算 RGB 调整系数。</summary> |

#### `YamaEngine.Rendering.FilmGrainGenerator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:925`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>胶片颗粒噪声生成器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float[] GenerateGrain(int width, int height, int seed, float size, float lumaResponse)` | 937 | summary>生成一帧颗粒数据。</summary> |

#### `YamaEngine.Rendering.FilmEmulationPresets`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:990`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>胶片模拟预设生成器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static LUT3D Generate(FilmEmulationPreset preset, int size = 33)` | 993 | summary>生成指定胶片预设的 3D LUT。</summary> |
| `static Vector3 ApplyFilmPreset(Vector3 c, FilmEmulationPreset preset)` | 1010 | summary>应用胶片预设到单个颜色。</summary> |

#### `YamaEngine.Rendering.ColorGradingCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:1123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：37
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 InvViewProj` | 1125 |  |
| `Vector3 CameraPos` | 1126 |  |
| `float Pad0` | 1127 |  |
| `Vector2 InvResolution` | 1128 |  |
| `float ExposureOffset` | 1129 |  |
| `int EnableLUT` | 1130 |  |
| `int LUTSize` | 1131 |  |
| `float LUTBlend` | 1132 |  |
| `int LUTInterpolation` | 1133 |  |
| `Vector3 WhiteBalance` | 1134 |  |
| `float Contrast` | 1135 |  |
| `float Saturation` | 1136 |  |
| `int WorkingSpace` | 1137 |  |
| `Vector3 Lift` | 1138 |  |
| `float Pad1` | 1139 |  |
| `Vector3 Gamma` | 1140 |  |
| `float Pad2` | 1141 |  |
| `Vector3 Gain` | 1142 |  |
| `float Pad3` | 1143 |  |
| `Vector3 ShadowSlope, ShadowOffset` | 1145 |  |
| `Vector3 ShadowPower, MidtoneSlope` | 1146 |  |
| `Vector3 MidtoneOffset, MidtonePower` | 1147 |  |
| `Vector3 HighlightSlope, HighlightOffset` | 1148 |  |
| `Vector3 HighlightPower` | 1149 |  |
| `float ShadowRange, HighlightRange, TonalFeathering` | 1150 |  |
| `float HueShift, HSL_Saturation, HSL_Lightness` | 1152 |  |
| `Vector3 MixerRow0, MixerRow1, MixerRow2` | 1154 |  |
| `int EnableGrain` | 1156 |  |
| `float GrainAmount, GrainSize, GrainLumaResponse` | 1157 |  |
| `int GrainSeed` | 1158 |  |
| `int EnableVignette` | 1160 |  |
| `float VignetteIntensity, VignetteRadius, VignetteSoftness` | 1161 |  |
| `Vector3 VignetteColor` | 1162 |  |
| `int VignetteRoundness` | 1163 |  |
| `int FilmPreset` | 1165 |  |
| `float FilmStrength` | 1166 |  |
| `static readonly int SizeOf = Marshal.SizeOf<ColorGradingCB>()` | 1168 |  |

#### `YamaEngine.Rendering.ColorGradingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:1179`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 颜色分级系统。 / 完整的 DI 风格调色管线，支持 LUT、白平衡、CDL、HSL、通道混合、胶片模拟、颗粒、暗角。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ColorGradingParams Params` | 1199 | summary>调色参数。</summary> |
| `RHITexture? Output` | 1205 |  |
| `LUT3D? CurrentLUT` | 1206 |  |
| `ColorGradingSystem(RHIDevice device, int width, int height, ColorGradingParams? initialParams = null)` | 1208 |  |
| `bool LoadLUT(string path)` | 1267 | summary>加载 3D LUT 文件。</summary> |
| `void SetLUT(LUT3D lut)` | 1281 | summary>设置程序生成的 LUT。</summary> |
| `bool LoadShaperLUT(string path)` | 1289 | summary>加载 Shaper LUT（1D，HDR 用）。</summary> |
| `void SetShaperLUT(LUT1D lut)` | 1297 | summary>设置 Shaper LUT。</summary> |
| `void Execute(RHITexture inputHDR, RHITexture? depthBuffer = null)` | 1323 | summary>执行颜色分级。</summary> |
| `LUT3D GetFilmLUT(FilmEmulationPreset preset)` | 1431 | summary>获取或生成胶片模拟 LUT。</summary> |
| `Vector3 GradeColorCPU(Vector3 linearHDR)` | 1442 | summary>CPU 端调色（调试/预览用）。</summary> |
| `void Resize(int width, int height)` | 1603 | summary>调整分辨率。</summary> |
| `void ApplyPreset(ColorGradingParams preset)` | 1634 | summary>应用预设。</summary> |
| `string GenerateReport()` | 1640 | summary>生成调色报告（调试用）。</summary> |
| `void Dispose()` | 1665 |  |

#### `YamaEngine.Rendering.ColorGradingPresetManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:1688`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>调色预设管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ColorGradingPresetManager()` | 1693 |  |
| `void RegisterPreset(string name, ColorGradingParams preset)` | 1703 |  |
| `ColorGradingParams? GetPreset(string name)` | 1708 |  |
| `bool RemovePreset(string name)` | 1713 |  |
| `IReadOnlyDictionary<string, ColorGradingParams> Presets` | 1715 |  |
| `void SavePreset(string name, string path)` | 1718 | summary>保存预设到文件。</summary> |
| `ColorGradingParams? LoadPreset(string path)` | 1749 | summary>从文件加载预设。</summary> |

#### `YamaEngine.Rendering.CurvePoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:1789`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float X; // 输入 [0,1]` | 1791 |  |
| `float Y; // 输出 [0,1]` | 1792 |  |
| `CurvePoint(float x, float y)` | 1794 |  |

#### `YamaEngine.Rendering.ToneCurve`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:1798`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>色调曲线（支持 R/G/B/Luma 四条曲线）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ToneCurve()` | 1811 |  |
| `void Reset()` | 1816 |  |
| `void AddPoint(TonalRange channel, CurvePoint point)` | 1825 |  |
| `void RemovePoint(TonalRange channel, int index)` | 1839 |  |
| `float[]? GetLUT(TonalRange channel)` | 1855 |  |
| `Vector3 Apply(Vector3 c)` | 1916 | summary>应用曲线到颜色。</summary> |

#### `YamaEngine.Rendering.ColorGradingVolume`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:1943`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>调色体积：在 3D 空间中应用不同调色参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Center` | 1946 | summary>体积中心（世界空间）。</summary> |
| `Vector3 Extents = new(10, 10, 10)` | 1948 | summary>体积范围。</summary> |
| `float BlendDistance = 2.0f` | 1950 | summary>边界过渡距离。</summary> |
| `int Priority = 0` | 1952 | summary>优先级（高的覆盖低的）。</summary> |
| `bool IsGlobal = false` | 1954 | summary>是否全局（无边界）。</summary> |
| `ColorGradingParams Params = ColorGradingParams.Default` | 1956 | summary>调色参数。</summary> |
| `bool Enabled = true` | 1958 | summary>启用。</summary> |
| `float CalculateWeight(Vector3 cameraPos)` | 1961 | summary>计算相机在体积内的权重（0~1）。</summary> |

#### `YamaEngine.Rendering.ColorGradingVolumeManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:1989`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>调色体积管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void AddVolume(ColorGradingVolume volume)` | 1993 |  |
| `void RemoveVolume(ColorGradingVolume volume)` | 1999 |  |
| `IReadOnlyList<ColorGradingVolume> Volumes` | 2004 |  |
| `ColorGradingParams Evaluate(Vector3 cameraPos)` | 2007 | summary>根据相机位置计算混合后的调色参数。</summary> |

#### `YamaEngine.Rendering.GamutChecker`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:2042`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>色域范围检测工具。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static bool IsInSRGBGamut(Vector3 linearRGB)` | 2045 | summary>检测颜色是否在 sRGB 色域内。</summary> |
| `static bool IsInRec2020Gamut(Vector3 linearRGB)` | 2053 | summary>检测颜色是否在 Rec.2020 色域内。</summary> |
| `static Vector3 SoftClip(Vector3 c, float knee = 0.9f)` | 2062 | summary>软裁剪到 [0,1] 范围（保留超出色域的信息用于 LUT 查找）。</summary> |

#### `YamaEngine.Rendering.WaveformGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:2084`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>调色波形图生成器（用于 UI 显示）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaveformGenerator(int width, int height)` | 2090 |  |
| `float[] Generate(Span<float> imageData, int imgWidth, int imgHeight)` | 2098 | summary>从纹理数据生成波形图。</summary> |
| `float[] GenerateRGB(Span<float> imageData, int imgWidth, int imgHeight)` | 2129 | summary>生成 RGB 分量波形图。</summary> |
| `float[] GenerateVectorscope(Span<float> imageData, int imgWidth, int imgHeight)` | 2171 | summary>生成矢量示波器（Vectorscope）。</summary> |

#### `YamaEngine.Rendering.LUTGenerator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:2214`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>程序化 LUT 生成器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static LUT3D GenerateContrastLUT(int size, float contrast, float pivot = 0.18f)` | 2217 | summary>生成对比度 LUT。</summary> |
| `static LUT3D GenerateSaturationLUT(int size, float saturation)` | 2235 | summary>生成饱和度 LUT。</summary> |
| `static LUT3D GenerateWhiteBalanceLUT(int size, float kelvin, float tint)` | 2252 | summary>生成色温 LUT。</summary> |
| `static LUT3D GenerateLiftGammaGainLUT(int size, Vector3 lift, Vector3 gamma, Vector3 gain)` | 2271 | summary>生成 Lift/Gamma/Gain LUT。</summary> |
| `static LUT3D GenerateChannelMixerLUT(int size, Matrix3x3 mixer)` | 2293 | summary>生成通道混合 LUT。</summary> |
| `static LUT3D GenerateHSLAdjustLUT(int size, float hueShift, float saturation, float lightness)` | 2310 | summary>生成 HSL 调整 LUT。</summary> |
| `static LUT3D Combine(params LUT3D[] luts)` | 2331 | summary>组合多个 LUT 为一个（依次应用）。</summary> |

#### `YamaEngine.Rendering.LUTBaker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:2357`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>把 ColorGradingParams 烘焙成单个 LUT（运行时更快）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LUTBaker(ColorGradingSystem system)` | 2361 |  |
| `LUT3D Bake(int size = 33)` | 2367 | summary>烘焙当前调色参数为 3D LUT。</summary> |
| `void BakeAndSave(string outputPath, int size = 33)` | 2385 | summary>烘焙并保存。</summary> |

#### `YamaEngine.Rendering.HDRDisplayMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:2398`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>HDR 显示模式。</summary>

#### `YamaEngine.Rendering.HDROutput`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ColorGradingSystem.cs:2408`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>HDR 输出处理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float GetPeakBrightness(HDRDisplayMode mode)` | 2411 | summary>根据 HDR 模式计算目标亮度。</summary> |
| `static float GetTargetGamma(HDRDisplayMode mode)` | 2422 | summary>根据 HDR 模式计算目标 gamma。</summary> |
| `static float EncodePQ(float linear, float peakBrightnessNits = 1000.0f)` | 2433 | summary>PQ (Perceptual Quantizer) 编码。</summary> |
| `static float DecodePQ(float pq, float peakBrightnessNits = 1000.0f)` | 2450 | summary>PQ 解码。</summary> |

### 源文件 `YamaEngine/Rendering/CrowdRenderingSystem.cs`

该文件 1256 行；下列 15 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.AI`, `YamaEngine.Animation`, `YamaEngine.Diagnostics`, `YamaEngine.ECS`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.CrowdAnimationLod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/CrowdRenderingSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 人群代理的动画 LOD 级别。根据代理到相机的距离自动切换， / 在视觉质量与性能之间取得平衡。

#### `YamaEngine.Rendering.CrowdAnimationState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/CrowdRenderingSystem.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 人群代理的动画状态。驱动 VAT 采样与动作切换， / 与 <see cref="Animator"/> 的状态机概念对齐。

#### `YamaEngine.Rendering.CrowdGroupBehavior`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/CrowdRenderingSystem.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 人群群组行为模式。决定群组内代理的整体运动倾向。 / /summary>

#### `YamaEngine.Rendering.MassEntityChunk`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CrowdRenderingSystem.cs:88`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 人群实体块。采用 SOA（Structure of Arrays）布局存储大量代理数据， / 每个块容纳固定数量的代理，便于 SIMD 与 cache 预取。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int ChunkCapacity = 512` | 91 | summary>每个块的最大容量</summary> |
| `readonly Vector3[] Positions = new Vector3[ChunkCapacity]` | 95 | summary>位置（XZ 平面，Y 为高度）</summary> |
| `readonly Vector3[] Velocities = new Vector3[ChunkCapacity]` | 97 | summary>速度</summary> |
| `readonly float[] Headings = new float[ChunkCapacity]` | 99 | summary>朝向（绕 Y 轴弧度）</summary> |
| `readonly float[] Scales = new float[ChunkCapacity]` | 101 | summary>缩放（随机变体）</summary> |
| `readonly int[] MeshVariantIndices = new int[ChunkCapacity]` | 103 | summary>网格变体索引（从变体池中选取）</summary> |
| `readonly int[] MaterialVariantIndices = new int[ChunkCapacity]` | 105 | summary>材质变体索引</summary> |
| `readonly CrowdAnimationState[] AnimStates = new CrowdAnimationState[ChunkCapacity]` | 107 | summary>动画状态</summary> |
| `readonly float[] AnimTimes = new float[ChunkCapacity]` | 109 | summary>动画归一化时间（用于 VAT 采样）</summary> |
| `readonly CrowdAnimationLod[] AnimLods = new CrowdAnimationLod[ChunkCapacity]` | 111 | summary>动画 LOD</summary> |
| `readonly int[] GroupIds = new int[ChunkCapacity]` | 113 | summary>群组 ID（-1 表示无群组）</summary> |
| `readonly bool[] Active = new bool[ChunkCapacity]` | 115 | summary>是否活跃（false 表示该槽位空闲）</summary> |
| `readonly float[] EmotionArousal = new float[ChunkCapacity]` | 122 | summary> |
| `int ActiveCount` | 125 | summary>当前块内活跃代理数</summary> |
| `int Allocate()` | 128 | summary>尝试分配一个空闲槽位，返回索引（-1 表示块已满）</summary> |
| `void Free(int index)` | 143 | summary>释放指定槽位</summary> |
| `bool IsFull` | 154 | summary>块是否已满</summary> |

#### `YamaEngine.Rendering.MassEntityHandle`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Rendering/CrowdRenderingSystem.cs:161`
- 继承/泛型尾缀：`: IEquatable<MassEntityHandle>`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / MassEntity 句柄。全局唯一标识一个人群代理， / 由块索引与块内槽位索引组成。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int ChunkIndex` | 164 | summary>块索引</summary> |
| `readonly int SlotIndex` | 166 | summary>块内槽位索引</summary> |
| `MassEntityHandle(int chunk, int slot)` | 168 |  |
| `bool IsValid` | 171 | summary>是否有效</summary> |
| `bool Equals(MassEntityHandle other)` | 173 |  |
| `override bool Equals(object? obj)` | 174 |  |
| `override int GetHashCode()` | 175 |  |
| `static bool operator ==(MassEntityHandle a, MassEntityHandle b)` | 176 |  |
| `static bool operator !=(MassEntityHandle a, MassEntityHandle b)` | 177 |  |

#### `YamaEngine.Rendering.MassEntityWorld`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CrowdRenderingSystem.cs:184`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / MassEntity 世界。管理所有人群代理的块集合， / 提供创建 / 销毁 / 遍历代理的统一接口。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ChunkCount` | 190 | summary>总块数</summary> |
| `int ActiveCount` | 192 | summary>总活跃代理数</summary> |
| `IReadOnlyList<MassEntityChunk> Chunks` | 194 | summary>所有块（只读访问）</summary> |
| `MassEntityHandle CreateEntity()` | 197 | summary>创建一个人群代理，返回句柄</summary> |
| `void DestroyEntity(MassEntityHandle handle)` | 221 | summary>销毁一个代理</summary> |
| `MassEntityChunk? GetChunk(int chunkIndex)` | 233 | summary>获取指定代理所在的块（用于直接访问 SOA 数据）</summary> |
| `void Clear()` | 237 | summary>清空所有代理</summary> |

#### `YamaEngine.Rendering.CrowdAgentProxy`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/CrowdRenderingSystem.cs:252`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 人群代理数据快照。从 MassEntityWorld 中读取某个代理的完整状态， / 用于行为更新与渲染提交。采用值类型减少 GC 压力。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MassEntityHandle Handle` | 255 | summary>句柄</summary> |
| `Vector3 Position` | 257 | summary>位置</summary> |
| `Vector3 Velocity` | 259 | summary>速度</summary> |
| `float Heading` | 261 | summary>朝向（弧度）</summary> |
| `float Scale` | 263 | summary>缩放</summary> |
| `int MeshVariantIndex` | 265 | summary>网格变体索引</summary> |
| `int MaterialVariantIndex` | 267 | summary>材质变体索引</summary> |
| `CrowdAnimationState AnimState` | 269 | summary>动画状态</summary> |
| `float AnimTime` | 271 | summary>动画时间</summary> |
| `CrowdAnimationLod AnimLod` | 273 | summary>动画 LOD</summary> |
| `int GroupId` | 275 | summary>群组 ID</summary> |
| `static CrowdAgentProxy Read(MassEntityChunk chunk, int slot)` | 278 | summary>从 MassEntityWorld 块中读取代理状态</summary> |
| `static void Write(MassEntityChunk chunk, int slot, in CrowdAgentProxy proxy)` | 297 | summary>将修改写回 MassEntityWorld 块</summary> |

#### `YamaEngine.Rendering.CrowdVariantConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CrowdRenderingSystem.cs:320`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 人群变体描述。定义可随机选取的网格、材质与缩放范围， / 让人群看起来不千篇一律。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<string> MeshVariants` | 323 | summary>网格变体资产路径列表（随机选取）</summary> |
| `List<string> MaterialVariants` | 325 | summary>材质变体资产路径列表</summary> |
| `float MinScale = 0.9f` | 327 | summary>缩放范围最小值</summary> |
| `float MaxScale = 1.1f` | 329 | summary>缩放范围最大值</summary> |
| `int RandomSeed = 1337` | 331 | summary>随机数种子（保证同一配置生成一致的变体）</summary> |
| `int PickMeshVariant(Random rng)` | 334 | summary>随机选取网格变体索引</summary> |
| `int PickMaterialVariant(Random rng)` | 338 | summary>随机选取材质变体索引</summary> |
| `float PickScale(Random rng)` | 342 | summary>随机生成缩放</summary> |

#### `YamaEngine.Rendering.FlowField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CrowdRenderingSystem.cs:356`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Flow Field（流场）。在网格化地形上预计算每个格子的最佳移动方向， / 人群代理只需查询所在格子的方向向量即可前进，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridWidth` | 359 | summary>网格分辨率 X</summary> |
| `int GridHeight` | 361 | summary>网格分辨率 Z</summary> |
| `float CellSize` | 363 | summary>每个格子的世界尺寸</summary> |
| `Vector3 Origin` | 365 | summary>网格原点（左下角世界坐标）</summary> |
| `FlowField(int width, int height, float cellSize, Vector3 origin)` | 374 |  |
| `bool WorldToGrid(Vector3 world, out int gx, out int gz)` | 390 | summary>世界坐标 -> 网格索引</summary> |
| `Vector3 GridToWorld(int gx, int gz)` | 400 | summary>网格索引 -> 世界坐标（格子中心）</summary> |
| `void SetCost(int gx, int gz, float cost)` | 404 | summary>设置某格子的通行代价（用于障碍物、不同地形）</summary> |
| `Vector2 GetDirection(int gx, int gz)` | 411 | summary>获取某格子的移动方向</summary> |
| `Vector2 GetDirectionAtWorld(Vector3 world)` | 419 | summary>查询某世界位置处的移动方向</summary> |
| `void Compute(Vector3 targetWorld)` | 430 | summary> |

#### `YamaEngine.Rendering.CrowdGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CrowdRenderingSystem.cs:508`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 人群群组。将代理分组以实现不同的群体行为模式。 / 每个群组有独立的行为模式、目标与 Flow Field。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 511 | summary>群组 ID</summary> |
| `CrowdGroupBehavior Behavior` | 513 | summary>行为模式</summary> |
| `Vector3 Target` | 515 | summary>群组目标位置</summary> |
| `MassEntityHandle Leader` | 517 | summary>领队代理句柄（Follow 模式使用）</summary> |
| `List<Vector3> FormationOffsets` | 519 | summary>编队偏移列表（Formation 模式使用）</summary> |
| `List<Vector3> PatrolPath` | 521 | summary>巡逻路径点</summary> |
| `int PatrolIndex` | 523 | summary>当前巡逻段索引</summary> |
| `int MemberCount` | 525 | summary>群组内代理数</summary> |
| `CrowdGroup(int id)` | 527 |  |

#### `YamaEngine.Rendering.VertexAnimationTexture`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CrowdRenderingSystem.cs:541`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 顶点动画贴图（Vertex Animation Texture）描述。 / 将骨骼动画预烘焙为纹理：每行存储一帧的顶点位置 / 法线，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 544 | summary>VAT 名称</summary> |
| `int VertexCount` | 546 | summary>动画纹理宽度（= 顶点数）</summary> |
| `int FrameCount` | 548 | summary>动画纹理高度（= 帧数）</summary> |
| `float FramesPerSecond` | 550 | summary>每秒帧数</summary> |
| `RHITexture? PositionTexture` | 552 | summary>位置纹理 RHI 资源（由渲染器上传）</summary> |
| `RHITexture? NormalTexture` | 554 | summary>法线纹理 RHI 资源</summary> |
| `Dictionary<CrowdAnimationState, (int start, int end)> StateFrameRanges` | 557 | summary>各动画状态对应的 VAT 帧范围 [start, end)</summary> |
| `float TimeToVTexCoord(float normalizedTime, CrowdAnimationState state)` | 560 | summary>将归一化时间 [0,1] 转换为 VAT 纹理 V 坐标</summary> |
| `float GetStateDuration(CrowdAnimationState state)` | 570 | summary>动画状态对应的循环时长（秒）</summary> |

#### `YamaEngine.Rendering.CrowdInstanceData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/CrowdRenderingSystem.cs:586`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 WorldPosAndScale` | 589 | summary>世界位置（XYZ）+ 缩放（W）</summary> |
| `Quaternion Heading` | 591 | summary>朝向四元数（绕 Y 轴）</summary> |
| `float AnimTime` | 593 | summary>动画归一化时间 + LOD 级别（打包）+ 变体索引</summary> |
| `float LodLevel` | 595 | summary>动画 LOD（0=Skeletal,1=VAT,2=Billboard）</summary> |
| `float MeshVariant` | 597 | summary>网格变体索引</summary> |
| `float MaterialVariant` | 599 | summary>材质变体索引</summary> |
| `float AnimStateValue` | 601 | summary>动画状态枚举值</summary> |
| `Vector3 _padding` | 603 |  |

#### `YamaEngine.Rendering.CrowdRenderBatch`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CrowdRenderingSystem.cs:610`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 人群渲染批次。将相同 LOD 与网格变体的代理聚合为一个批次， / 通过单次 DrawIndexedInstanced 调用渲染。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MeshVariantIndex` | 613 | summary>网格变体索引</summary> |
| `CrowdAnimationLod Lod` | 615 | summary>动画 LOD</summary> |
| `List<CrowdInstanceData> Instances` | 617 | summary>实例数据列表</summary> |
| `int IndexCount` | 619 | summary>索引缓冲中的索引数（该网格的三角形数 * 3）</summary> |
| `RHIBuffer? InstanceBuffer` | 621 | summary>该批次的实例缓冲 RHI 资源（由渲染器上传）</summary> |
| `void Clear()` | 623 |  |

#### `YamaEngine.Rendering.CrowdRenderingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CrowdRenderingSystem.cs:635`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：33
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 人群渲染系统。整合 MassEntityWorld、Flow Field、行为更新、 / 动画 LOD 与 GPU 实例化渲染，为引擎提供大规模人群的完整解决方案。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 CameraPosition` | 664 | summary>主相机世界位置（用于动画 LOD 距离判定）</summary> |
| `float LodSkeletalDistance` | 668 | summary>近距阈值（小于此距离用完整骨骼动画）</summary> |
| `float LodVertexAnimDistance` | 670 | summary>中距阈值（小于此距离用 VAT，大于则用公告牌）</summary> |
| `float AvoidanceRadius` | 674 | summary>RVO 避障邻居查询半径</summary> |
| `float AvoidanceStrength` | 676 | summary>避障强度（0=关闭，1=全力）</summary> |
| `float MaxSpeed` | 678 | summary>最大速度</summary> |
| `int LastFrameInstanceCount` | 682 | summary>上一帧渲染的实例总数</summary> |
| `int LastFrameBatchCount` | 684 | summary>上一帧批次数</summary> |
| `int LastFrameDrawCalls` | 686 | summary>上一帧 DrawCall 数</summary> |
| `string Name` | 689 | summary>系统名称</summary> |
| `MassEntityWorld World` | 692 | summary>MassEntity 世界（代理数据）</summary> |
| `FlowField? FlowField` | 695 | summary>Flow Field（流场寻路）</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 698 | summary>ECS 系统更新接口（人群系统作为 ECS 系统注册）</summary> |
| `void Initialize(NavigationSystem? navSystem = null, AnimationSystem? animationSystem = null)` | 715 | summary> |
| `void SetRenderResources(RHICommandList commandList,` | 722 | summary>设置 RHI 渲染资源（命令列表、管线状态）</summary> |
| `void SetVariantConfig(CrowdVariantConfig config)` | 734 | summary>设置变体配置</summary> |
| `void InitializeFlowField(int gridWidth, int gridHeight, float cellSize, Vector3 origin)` | 739 | summary> |
| `void RecomputeFlowField(Vector3 target)` | 745 | summary>为目标重新计算 Flow Field</summary> |
| `void SetVertexAnimationTexture(int meshVariantIndex, VertexAnimationTexture vat)` | 753 | summary>设置某网格变体对应的 VAT</summary> |
| `void SetIndexCountForVariant(int meshVariantIndex, int indexCount)` | 757 | summary>设置某网格变体在完整骨骼/顶点动画 LOD 下的索引数（由网格资产注册）。</summary> |
| `MassEntityHandle SpawnAgent(Vector3 position, int groupId = -1)` | 763 | summary>在指定位置生成一个人群代理</summary> |
| `List<MassEntityHandle> SpawnAgents(Vector3 center, float radius, int count, int groupId = -1)` | 786 | summary>批量生成代理（在区域内随机分布）</summary> |
| `void DespawnAgent(MassEntityHandle handle)` | 801 | summary>销毁代理</summary> |
| `CrowdGroup CreateGroup(CrowdGroupBehavior behavior, Vector3 target)` | 813 | summary>创建一个群组</summary> |
| `IReadOnlyList<CrowdGroup> Groups` | 822 | summary>获取所有群组</summary> |
| `void UpdateBehavior(float dt)` | 830 | summary> |
| `void UpdateAnimationLod(Vector3 cameraPosition)` | 965 | summary> |
| `void UpdateAnimationState(float dt)` | 994 | summary> |
| `void SetAgentAnimationState(MassEntityHandle handle, CrowdAnimationState state)` | 1042 | summary> |
| `void BuildBatches()` | 1059 | summary> |
| `void Render(RHICommandList? cmdList = null)` | 1130 | summary> |
| `CrowdRenderStats GetStats()` | 1211 | summary>获取人群渲染统计信息</summary> |
| `void Clear()` | 1223 | summary>清空所有人群代理与群组</summary> |

#### `YamaEngine.Rendering.CrowdRenderStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/CrowdRenderingSystem.cs:1234`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>人群渲染统计信息</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalAgents` | 1237 | summary>总代理数</summary> |
| `int TotalGroups` | 1239 | summary>总群组数</summary> |
| `int LastFrameInstances` | 1241 | summary>上一帧实例数</summary> |
| `int LastFrameBatches` | 1243 | summary>上一帧批次数</summary> |
| `int LastFrameDrawCalls` | 1245 | summary>上一帧 DrawCall 数</summary> |
| `bool FlowFieldReady` | 1247 | summary>Flow Field 是否就绪</summary> |
| `int VatCount` | 1249 | summary>VAT 数量</summary> |
| `override string ToString()` | 1251 |  |

### 源文件 `YamaEngine/Rendering/DecalRenderer.cs`

该文件 880 行；下列 11 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.ECS`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.DecalBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/DecalRenderer.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>贴花混合模式。</summary>

#### `YamaEngine.Rendering.DecalType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/DecalRenderer.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>贴花类型。</summary>

#### `YamaEngine.Rendering.DecalData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DecalRenderer.cs:78`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>单个贴花的数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Id` | 81 | summary>贴花唯一 ID。</summary> |
| `Matrix4x4 Transform = Matrix4x4.Identity` | 84 | summary>世界空间变换矩阵（位置 + 旋转 + 缩放）。</summary> |
| `Vector3 Size = new(2, 2, 5)` | 87 | summary>贴花尺寸（X=宽, Y=高, Z=深度/投影距离）。</summary> |
| `Vector4 Color = Vector4.One` | 90 | summary>贴花颜色（Tint）。</summary> |
| `DecalType Type = DecalType.Projection` | 93 | summary>贴花类型。</summary> |
| `RHITexture? AlbedoTexture` | 96 | summary>Albedo 纹理。</summary> |
| `RHITexture? NormalTexture` | 99 | summary>法线纹理。</summary> |
| `RHITexture? ORMTexture` | 102 | summary>ORM 纹理（R=AO, G=Roughness, B=Metalness）。</summary> |
| `RHITexture? EmissiveTexture` | 105 | summary>发光纹理。</summary> |
| `DecalBlendMode AlbedoBlend = DecalBlendMode.AlphaBlend` | 108 | summary>Albedo 混合模式。</summary> |
| `float NormalStrength = 1.0f` | 111 | summary>法线混合强度。</summary> |
| `float ORMStrength = 1.0f` | 114 | summary>ORM 覆盖强度。</summary> |
| `float EmissiveIntensity = 1.0f` | 117 | summary>发光强度。</summary> |
| `float Lifetime = -1.0f` | 120 | summary>生命周期（秒，-1=永久）。</summary> |
| `float Age` | 123 | summary>已存在时间。</summary> |
| `bool FadingOut` | 126 | summary>是否淡出中。</summary> |
| `float FadeOutDuration = 1.0f` | 129 | summary>淡出时间（秒）。</summary> |
| `bool EnableNormal = true` | 132 | summary>是否启用法线贴花。</summary> |
| `bool EnableORM = true` | 135 | summary>是否启用 ORM 贴花。</summary> |
| `bool EnableEmissive = false` | 138 | summary>是否启用发光。</summary> |
| `int SortOrder` | 141 | summary>排序顺序（越大越后渲染）。</summary> |
| `bool Enabled = true` | 144 | summary>是否启用。</summary> |
| `Matrix4x4 DecalProjection` | 147 | summary>贴花的 InvTransform * Projection（投影矩阵）。</summary> |
| `(Vector3 min, Vector3 max) WorldBounds` | 150 | summary>贴花的世界空间 AABB。</summary> |
| `Vector4 AtlasUVRect; // X=U, Y=V, Z=W, W=H` | 153 | summary>图集 UV 偏移和尺寸。</summary> |
| `void UpdateDerivedData()` | 156 | summary>更新派生数据。</summary> |
| `float GetCurrentAlpha()` | 204 | summary>获取当前透明度（考虑生命周期和淡出）。</summary> |

#### `YamaEngine.Rendering.DecalCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/DecalRenderer.cs:227`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 DecalProjection` | 229 |  |
| `Matrix4x4 InvViewProj` | 230 |  |
| `Vector4 DecalColor` | 231 |  |
| `Vector4 DecalParams; // X: normal strength, Y: ORM strength, Z: emissive intensity, W: alpha` | 232 |  |
| `Vector4 DecalParams2; // X: blend mode, Y: atlas U, Z: atlas V, W: atlas W` | 233 |  |
| `Vector4 AtlasUVRect; // X, Y, Z, W` | 234 |  |
| `int DecalIndex` | 235 |  |
| `int EnableNormal` | 236 |  |
| `int EnableORM` | 237 |  |
| `int EnableEmissive` | 238 |  |

#### `YamaEngine.Rendering.DecalPoolCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/DecalRenderer.cs:243`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 InvViewProj` | 245 |  |
| `Vector2 InvResolution` | 246 |  |
| `int DecalCount` | 247 |  |
| `int MaxDecals` | 248 |  |
| `float GlobalNormalStrength` | 249 |  |
| `float GlobalORMStrength` | 250 |  |
| `int Pad0, Pad1` | 251 |  |

#### `YamaEngine.Rendering.DecalGPUData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/DecalRenderer.cs:256`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 Projection` | 258 |  |
| `Vector4 Color` | 259 |  |
| `Vector4 Params; // X: normal str, Y: ORM str, Z: emissive, W: alpha` | 260 |  |
| `Vector4 AtlasUVRect` | 261 |  |
| `int TextureArrayIndex` | 262 |  |
| `int BlendMode` | 263 |  |
| `int EnableNormal` | 264 |  |
| `int EnableORM` | 265 |  |
| `int EnableEmissive` | 266 |  |
| `int Pad0, Pad1, Pad2, Pad3` | 267 |  |

#### `YamaEngine.Rendering.DecalAtlas`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DecalRenderer.cs:279`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>贴花图集管理器。</summary> / remarks> / 把多个小贴花纹理合入一张大图集，减少 SRV 切换。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture AtlasTexture` | 291 |  |
| `RHIShaderResourceView AtlasSRV` | 292 |  |
| `int SlotSize` | 293 |  |
| `int UsedSlots` | 294 |  |
| `int TotalSlots` | 295 |  |
| `DecalAtlas(RHIDevice device, int atlasSize = 4096, int slotSize = 256)` | 297 |  |
| `int AllocateSlot()` | 326 | summary>分配一个 slot。</summary> |
| `void FreeSlot(int slot)` | 340 | summary>释放一个 slot。</summary> |
| `Vector4 GetSlotUVRect(int slot)` | 348 | summary>获取 slot 的 UV 偏移和尺寸。</summary> |
| `void CopyTextureToSlot(RHITexture source, int slot, RHICommandList cmdList)` | 360 | summary>把纹理拷贝到指定 slot。</summary> |
| `void Dispose()` | 367 |  |

#### `YamaEngine.Rendering.DecalPool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DecalRenderer.cs:382`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>贴花池：管理所有活跃的贴花。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxDecals` | 390 | summary>最大贴花数量。</summary> |
| `int Count` | 397 | summary>当前贴花数量。</summary> |
| `bool IsFull` | 400 | summary>是否已满。</summary> |
| `DecalData Add(DecalData decal)` | 403 | summary>添加贴花。</summary> |
| `bool Remove(uint id)` | 413 | summary>移除贴花。</summary> |
| `DecalData? Get(uint id)` | 427 | summary>获取贴花。</summary> |
| `void Update(float deltaTime)` | 436 | summary>更新贴花（生命周期、排序）。</summary> |
| `List<DecalData> FilterVisible(Matrix4x4 viewProj, Vector3 cameraPos, float maxDistance = 100.0f)` | 474 | summary>按可见性过滤贴花（只返回可能在屏幕上的）。</summary> |
| `void Clear()` | 527 | summary>清空所有贴花。</summary> |
| `DecalGPUData[] BuildGPUDatas()` | 534 | summary>构建 GPU Structured Buffer 数据。</summary> |

#### `YamaEngine.Rendering.DecalRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DecalRenderer.cs:562`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>贴花渲染器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DecalPool Pool` | 584 | summary>贴花池。</summary> |
| `int MaxDecals` | 587 | summary>最大贴花数。</summary> |
| `int LastDecalCount` | 590 | summary>上帧渲染的贴花数量。</summary> |
| `float LastRenderTimeMs` | 593 | summary>上帧渲染耗时。</summary> |
| `IReadOnlyList<DecalMaterial> Materials` | 596 | summary>已注册的贴花材质表（索引与 RegisterMaterial 返回值对应）。</summary> |
| `int RegisterMaterial(DecalMaterial material)` | 599 | summary>注册一个贴花材质，返回其索引（-1 表示注册失败）。</summary> |
| `void Render(RHICommandList cmdList, EntityComponentSystem ecs,` | 607 | summary>按相机视图投影渲染所有可见贴花（前向路径，不依赖深度/GBuffer）。</summary> |
| `DecalRenderer(RHIDevice device, int maxDecals = 512)` | 618 |  |
| `void Initialize(int width, int height)` | 625 | summary>初始化。</summary> |
| `void RenderDeferred(` | 675 | summary>渲染所有贴花（延迟路径）。</summary> |
| `unsafe void RenderBatch(` | 711 | summary>批量渲染贴花（单次 dispatch）。</summary> |
| `DecalData CreateDynamicDecal(` | 808 | summary>创建动态贴花（子弹孔、血迹等便捷方法）。</summary> |
| `string GetDebugInfo()` | 836 | summary>获取调试信息。</summary> |
| `void Dispose()` | 843 |  |

#### `YamaEngine.Rendering.RHIDeviceExt`

- 类别：`public interface`
- 声明位置：`YamaEngine/Rendering/DecalRenderer.cs:865`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.RHIStructuredBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DecalRenderer.cs:873`
- 继承/泛型尾缀：`: RHIBuffer`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override RHIResourceState CurrentState` | 875 |  |
| `override string Name` | 876 |  |
| `override ulong AllocatedBytes` | 877 |  |
| `override void Dispose()` | 878 |  |

### 源文件 `YamaEngine/Rendering/DecalSystem.cs`

该文件 829 行；下列 13 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.DecalDepthBiasMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/DecalSystem.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>贴花 Z 冲突修复方式。</summary>

#### `YamaEngine.Rendering.DecalMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DecalSystem.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>贴花材质描述（轻量，避免与 PbrMaterial 强耦合）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? DiffuseTexture` | 58 | summary>漫反射贴图（RHI 纹理句柄，可为空）。</summary> |
| `RHITexture? NormalTexture` | 60 | summary>法线贴图。</summary> |
| `Vector3 EmissiveColor = Vector3.Zero` | 62 | summary>自发光颜色。</summary> |
| `Vector4 BaseColor = Vector4.One` | 64 | summary>基础颜色（无贴图时使用）。</summary> |
| `DecalBlendMode BlendMode = DecalBlendMode.Translucent` | 66 | summary>混合模式。</summary> |
| `float Opacity = 1f` | 68 | summary>整体不透明度。</summary> |

#### `YamaEngine.Rendering.DecalComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/DecalSystem.cs:75`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 贴花组件（ECS 组件）。描述一个贴花在世界中的位置、朝向、尺寸、材质与生命周期。 / 实现 IComponent 以便挂到 ECS 实体上集中管理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 78 | summary>所属实体 ID。</summary> |
| `Vector3 Position` | 81 | summary>世界位置（贴花盒体中心）。</summary> |
| `Quaternion Rotation` | 84 | summary>世界朝向（贴花前向为 -Z，与相机一致）。</summary> |
| `Vector3 HalfSize` | 87 | summary>贴花盒体半尺寸（X=宽半, Y=高半, Z=深度半）。</summary> |
| `int MaterialIndex` | 90 | summary>材质索引（指向 DecalSystem 维护的材质池）。</summary> |
| `DecalDepthBiasMode DepthBiasMode` | 93 | summary>Z 冲突修复方式。</summary> |
| `int SortPriority` | 96 | summary>渲染优先级（越大越后绘制，覆盖在前）。</summary> |
| `float FalloffExponent` | 99 | summary>距离衰减：贴花在盒体深度方向上的衰减指数。</summary> |
| `float Lifetime` | 102 | summary>生命周期：剩余存活时间（秒，<=0 表示永久）。</summary> |
| `float Elapsed` | 105 | summary>已存活时间。</summary> |
| `float FadeStartRatio` | 108 | summary>淡出开始时间（在 Lifetime 内的占比，0.8 表示最后 20% 淡出）。</summary> |
| `float CurrentOpacity` | 111 | summary>当前不透明度（由生命周期计算）。</summary> |
| `bool IsExpired` | 114 | summary>是否已过期（应被删除）。</summary> |
| `bool IsVisible` | 117 | summary>是否可见（视锥剔除后）。</summary> |
| `float DistanceSqrToCamera` | 120 | summary>到相机的平方距离（排序用）。</summary> |
| `static DecalComponent Create(Vector3 position, Quaternion rotation, Vector3 halfSize,` | 123 | summary>构建一个默认贴花组件。</summary> |

#### `YamaEngine.Rendering.DecalVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/DecalSystem.cs:150`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>贴花顶点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 152 |  |
| `Vector3 Normal` | 153 |  |
| `Vector2 TexCoord` | 155 | summary>贴花局部 UV（用于采样贴花材质）。</summary> |

#### `YamaEngine.Rendering.DecalMeshBuilder`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/DecalSystem.cs:164`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 贴花网格生成器。贴花本身是一个朝向 -Z 的盒体（视锥体近似）， / 渲染时用盒体的 8 个角点构成 6 个面。这里生成一个标准盒体网格，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static (DecalVertex[] vertices, ushort[] indices) BuildUnitBoxMesh()` | 167 | summary>生成单位盒体（半尺寸 1）的贴花网格，渲染时用世界矩阵缩放到实际尺寸。</summary> |
| `static Vector3[] ComputeWorldCorners(in DecalComponent decal)` | 232 | summary> |
| `static (Vector3 min, Vector3 max) ComputeWorldAABB(in DecalComponent decal)` | 248 | summary>计算贴花盒体的世界 AABB。</summary> |

#### `YamaEngine.Rendering.DecalProjector`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/DecalSystem.cs:269`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 贴花投影器。计算把世界空间变换到贴花局部空间的矩阵，供片元着色器 / 重建表面坐标并裁剪到盒体内部。同时提供深度→UV 的映射。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Matrix4x4 ComputeWorldToDecal(in DecalComponent decal)` | 275 | summary> |
| `static Matrix4x4 ComputeWorldMatrix(in DecalComponent decal)` | 289 | summary>计算贴花的世界矩阵（缩放 × 旋转 × 平移），用于盒体网格绘制。</summary> |
| `static float ComputeDepthFalloff(in DecalComponent decal, float localDepthNormalized)` | 297 | summary>计算深度衰减权重（盒体深度方向 0..1，按 FalloffExponent 衰减）。</summary> |

#### `YamaEngine.Rendering.DecalLifecycle`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/DecalSystem.cs:310`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>贴花生命周期管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void Update(ref DecalComponent decal, float dt)` | 315 | summary> |
| `static List<int> UpdateAll(EntityComponentSystem ecs, float dt)` | 349 | summary>批量推进并返回需要移除的实体列表。</summary> |

#### `YamaEngine.Rendering.DecalSortMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/DecalSystem.cs:369`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>贴花排序方式。</summary>

#### `YamaEngine.Rendering.DecalSorter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/DecalSystem.cs:380`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>贴花排序器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<int> Sort(EntityComponentSystem ecs, Vector3 cameraPosition, DecalSortMethod method)` | 383 | summary>对贴花实体列表排序，返回排序后的实体 ID 列表。</summary> |

#### `YamaEngine.Rendering.DecalPresetType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/DecalSystem.cs:425`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>贴花预设类型。</summary>

#### `YamaEngine.Rendering.DecalPreset`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/DecalSystem.cs:436`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>贴花预设工厂。提供常见贴花的快速创建参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static DecalComponent Create(DecalPresetType type, Vector3 position, Quaternion rotation,` | 439 | summary>根据预设类型创建一个贴花组件（材质索引由调用方映射）。</summary> |
| `static Quaternion AlignToSurface(Vector3 surfaceNormal, Vector3 upHint)` | 461 | summary>根据表面法线计算让贴花贴附该表面的朝向（贴花 -Z 对齐法线）。</summary> |

#### `YamaEngine.Rendering.DecalRenderResources`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DecalSystem.cs:492`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 贴花渲染所需的 RHI 资源集合。包括共享的盒体顶点/索引缓冲、PSO、根签名。 / 所有贴花复用同一份盒体网格，仅世界矩阵与材质不同。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer? VertexBuffer` | 498 | summary>共享盒体顶点缓冲。</summary> |
| `RHIBuffer? IndexBuffer` | 501 | summary>共享盒体索引缓冲。</summary> |
| `RHIBuffer? InstanceConstants` | 504 | summary>每实例常量缓冲（世界矩阵 + 衰减 + 不透明度）。</summary> |
| `RHIRootSignature? RootSignature` | 507 | summary>根签名。</summary> |
| `RHIPipelineState? TranslucentPSO` | 510 | summary>半透明贴花 PSO。</summary> |
| `RHIPipelineState? NormalPSO` | 513 | summary>法体贴花 PSO。</summary> |
| `RHIPipelineState? OpaquePSO` | 516 | summary>不透明贴花 PSO。</summary> |
| `int VertexCount` | 519 | summary>顶点数。</summary> |
| `int IndexCount` | 522 | summary>索引数。</summary> |
| `const int VertexStride = 32; // float3 pos + float3 normal + float2 uv = 8 floats` | 525 | summary>顶点结构大小（字节）。</summary> |
| `const int ConstantBufferSize = 256` | 528 | summary>常量缓冲大小（对齐到 256）。</summary> |
| `DecalRenderResources(RHIDevice device)` | 530 |  |
| `void Initialize()` | 536 | summary>初始化或重建 RHI 资源。</summary> |
| `RHIPipelineState? SelectPSO(DecalBlendMode mode)` | 693 | summary>根据混合模式选择 PSO。</summary> |
| `void UploadInstanceData(float[] data)` | 706 | summary> |
| `void Dispose()` | 713 |  |

#### `YamaEngine.Rendering.DecalSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DecalSystem.cs:752`
- 继承/泛型尾缀：`: ISystem, IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 贴花系统。统一管理贴花的创建、生命周期、排序与渲染。 / 实现 ISystem 以便挂到 ECS 的系统列表中每帧 tick。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DecalRenderer? Renderer` | 760 | summary>贴花渲染器（暴露给外部调用 Render）。</summary> |
| `DecalRenderResources? Resources` | 763 | summary>RHI 资源。</summary> |
| `string Name` | 765 |  |
| `DecalSystem(EntityComponentSystem ecs)` | 768 | summary>构造（无 RHI 模式，仅做生命周期/排序管理）。</summary> |
| `DecalSystem(EntityComponentSystem ecs, RHIDevice device) : this(ecs)` | 774 | summary>构造（带 RHI 设备，启用完整渲染）。</summary> |
| `int RegisterMaterial(DecalMaterial material)` | 782 | summary>注册一个贴花材质，返回索引。</summary> |
| `int SpawnDecal(DecalComponent decal)` | 786 | summary>在世界中放置一个贴花组件并返回实体 ID。</summary> |
| `int SpawnPreset(DecalPresetType type, Vector3 position, Vector3 surfaceNormal,` | 795 | summary>快捷放置预设贴花。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 805 | summary>每帧更新：推进生命周期、移除过期贴花。</summary> |
| `void Render(RHICommandList cmd, Vector3 cameraPosition, Matrix4x4 cameraViewProjection)` | 816 | summary>渲染所有可见贴花（在 GeometryBuffer/不透明 Pass 之后调用）。</summary> |
| `void Dispose()` | 821 |  |

### 源文件 `YamaEngine/Rendering/DeferredAdvancedPipeline.cs`

该文件 169 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Rendering.DeferredAdvancedPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DeferredAdvancedPipeline.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>CPU 延迟渲染高级阶段协调器。编排 4 个孤岛算法的 CPU 子算法为完整管线。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DeferredAdvancedPipeline(LightResolveConfig? lightConfig = null)` | 31 | summary>构造（LightResolveConfig 控制瓦片大小与光源上限）。</summary> |
| `(float near, float far)[] ComputeCascadeSplits(` | 47 | summary>计算级联分割距离（编排 CascadeShadowMapRenderer.CascadeShadowConfig）。</summary> |
| `Vector4[] GenerateSSAOKernel(int sampleCount)` | 77 | summary>生成半球采样核（编排 ScreenSpaceAmbientOcclusion.SSAOKernelGenerator）。</summary> |
| `float ComputeGTAO(` | 82 | summary>逐像素 GTAO 计算（编排 ScreenSpaceAmbientOcclusion.GTAOCalculator）。</summary> |
| `TiledLightData[] CullTileLights(` | 102 | summary>瓦片化光源剔除（编排 LightResolveProcessor.TiledLightCuller）。</summary> |
| `uint[] GetLightIndexList()` | 111 | summary>获取瓦片光源索引列表（CullTileLights 之后调用）。</summary> |
| `float GetAvgLightsPerTile()` | 114 | summary>获取平均每瓦片光源数（诊断用）。</summary> |
| `Vector2 PackNormalOctahedral(Vector3 normal)` | 121 | summary>打包法线到八面体编码（编排 GeometryBufferGenerator.NormalCodec）。</summary> |
| `Vector3 UnpackNormalOctahedral(Vector2 packed)` | 125 | summary>解包八面体编码法线。</summary> |
| `Vector3 ResolveLighting(` | 136 | summary> |
| `const int StageCount = 6` | 168 | summary>管线条数（诊断）。</summary> |

### 源文件 `YamaEngine/Rendering/DeferredGpuRenderer.cs`

该文件 438 行；下列 3 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Runtime.InteropServices`, `System.Text`, `YamaEngine.RHI`, `YamaEngine.Vulkan`

#### `YamaEngine.Rendering.DeferredLightingUBO`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/DeferredGpuRenderer.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 CameraPos` | 30 | summary>xyz = 相机位置。</summary> |
| `Vector4 DirLightDir` | 32 | summary>xyz = 方向光方向, w = 强度。</summary> |
| `Vector4 DirLightColor` | 34 | summary>rgb = 方向光颜色。</summary> |
| `Vector4 PointLightPos` | 36 | summary>xyz = 点光位置。</summary> |
| `Vector4 PointLightColor` | 38 | summary>rgb = 点光颜色, w = 范围。</summary> |
| `Vector4 SpotLightPos` | 40 | summary>xyz = 聚光位置, w = 内角 (弧度)。</summary> |
| `Vector4 SpotLightDir` | 42 | summary>xyz = 聚光方向, w = 外角 (弧度)。</summary> |
| `Vector4 SpotLightColor` | 44 | summary>rgb = 聚光颜色, w = 强度。</summary> |

#### `YamaEngine.Rendering.DeferredMaterialUBO`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/DeferredGpuRenderer.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 BaseColor` | 52 | summary>rgb = albedo, a = alpha。</summary> |
| `Vector4 Emissive` | 54 | summary>rgb = 自发光, a = 强度。</summary> |
| `Vector4 PbrParams` | 56 | summary>r = metallic, g = roughness, b = AO, a = opacity。</summary> |

#### `YamaEngine.Rendering.DeferredGpuRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DeferredGpuRenderer.cs:62`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Deferred GPU 执行器：渲染目标分配 / GLSL→SPIR-V 编译 / 管线创建 / 依序执行 pass。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GpuFramePlan? Plan` | 96 | summary>帧计划。</summary> |
| `int TargetCount` | 98 | summary>已分配渲染目标数。</summary> |
| `int PipelineCount` | 100 | summary>已创建管线数。</summary> |
| `bool HasMesh` | 102 | summary>是否已注册网格。</summary> |
| `DeferredGpuRenderer(RHIDevice device, int width, int height, RenderPipelineSettings? settings = null)` | 105 | summary>构造。</summary> |
| `void Initialize()` | 114 | summary>初始化：构建帧计划 → 分配渲染目标 → 编译着色器/创建管线 → 常量缓冲。</summary> |
| `void SetMesh(Vector3[] positions, Vector3[] normals, Vector2[]? uvs, Vector3[]? tangents, uint[] indices)` | 255 | summary> |
| `void SetMaterial(in DeferredMaterialUBO material)` | 291 | summary>设置 GBuffer 材质参数 (albedo/自发光/PBR)。</summary> |
| `void Execute(RHICommandList cmdList, in DeferredLightingUBO lighting)` | 303 | summary> |
| `void Dispose()` | 418 | summary>释放全部 GPU 资源。</summary> |

### 源文件 `YamaEngine/Rendering/DeferredRenderPipeline.cs`

该文件 280 行；下列 4 个类型声明。
文件级 using（2）：`System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Rendering.DeferredLightKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/DeferredRenderPipeline.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Deferred 光源类型。</summary>

#### `YamaEngine.Rendering.DeferredLight`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/DeferredRenderPipeline.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DeferredLightKind Kind` | 37 |  |
| `Vector3 Position;      // 点/聚光位置（平行光忽略）` | 38 |  |
| `Vector3 Direction;     // 光照方向（指向外）` | 39 |  |
| `Vector3 Color;         // 光照颜色` | 40 |  |
| `float Intensity;       // 强度` | 41 |  |
| `float Range;           // 衰减距离（平行光忽略）` | 42 |  |
| `float SpotAngle;       // 聚光半角（度）` | 43 |  |
| `float SpotFalloff;     // 聚光衰减指数` | 44 |  |
| `bool CastsShadow` | 45 |  |
| `float ShadowFactor;    // 阴影因子 0..1（1=无遮挡），CPU 参考阶段输入` | 46 |  |
| `static DeferredLight Directional(Vector3 dir, Vector3 color, float intensity = 1.0f)` | 48 |  |
| `static DeferredLight Point(Vector3 pos, Vector3 color, float intensity = 1.0f, float range = 100f)` | 55 |  |
| `static DeferredLight Spot(Vector3 pos, Vector3 dir, Vector3 color, float intensity = 1.0f,` | 62 |  |

#### `YamaEngine.Rendering.DeferredSurface`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Rendering/DeferredRenderPipeline.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>解码后的 GBuffer 材质数据（CPU 参考）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly Vector3 Albedo` | 75 |  |
| `readonly Vector3 Normal` | 76 |  |
| `readonly float Metallic` | 77 |  |
| `readonly float Roughness` | 78 |  |
| `readonly float AO` | 79 |  |
| `readonly Vector3 WorldPos` | 80 |  |
| `readonly Vector3 Emissive` | 81 |  |
| `readonly ShadingModel Model` | 82 |  |
| `DeferredSurface(Vector3 albedo, Vector3 normal, float metallic, float roughness,` | 84 |  |

#### `YamaEngine.Rendering.DeferredRenderPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DeferredRenderPipeline.cs:97`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / UE4.7 级延迟渲染管线。 / 提供 CPU 可验证的完整 Deferred 参考实现，并把孤岛算法组织为 RenderGraph 4-pass 图。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GeometryBufferPixel PackGBuffer(` | 104 | summary>把材质/几何数据打包为一个 GBuffer 像素（Normal 编码到 [0,1]，PBR 打包到 RGBA）。</summary> |
| `static DeferredSurface DecodeGBuffer(in GeometryBufferPixel gbuf)` | 133 | summary>从 GBuffer 像素解码出表面材质数据。</summary> |
| `static (float near, float far)[] ComputeCascadeSplits(` | 151 | summary>计算级联近远平面。委托给既有 <see cref="CascadeSplitCalculator"/>。</summary> |
| `static Vector4[] GenerateSSAOKernel(int sampleCount)` | 160 | summary>生成半球 SSAO 核（复用既有生成器）。</summary> |
| `static Vector3 EvaluateLight(` | 171 | summary> |
| `static Vector3 RenderDeferredPixel(` | 232 | summary>完整延迟光照一像素：遍历全部光源 + 自发光 + AO。</summary> |
| `static RenderGraph BuildGraph(int width, int height)` | 278 | summary>构建完整延迟渲染图（复用 <see cref="RenderGraph.CreateDefaultDeferredGraph"/>）。</summary> |

### 源文件 `YamaEngine/Rendering/DeferredShadersGLSL.cs`

该文件 351 行；下列 1 个类型声明。

#### `YamaEngine.Rendering.DeferredShadersGLSL`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/DeferredShadersGLSL.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Deferred 路径真实 GLSL shader 源码。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string GBufferVertexShader = @"#version 450 core` | 26 |  |
| `const string GBufferFragmentShader = @"#version 450 core` | 53 |  |
| `const string DeferredLightingFragmentShader = @"#version 450 core` | 108 |  |
| `const string SSAOFragmentShader = @"#version 450 core` | 214 |  |
| `const string SSAOBlurFragmentShader = @"#version 450 core` | 276 |  |
| `const string SSRFragmentShader = @"#version 450 core` | 299 |  |

### 源文件 `YamaEngine/Rendering/DemoSceneGenerator.cs`

该文件 552 行；下列 2 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Modeling`

#### `YamaEngine.Rendering.DemoSceneGenerator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/DemoSceneGenerator.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 演示场景生成器 - 创建默认的可视化场景内容。 / 让引擎启动后立即能看到 3D 内容（而非灰色清屏）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<DemoMesh> GenerateDemoScene()` | 27 | summary> |
| `static DemoMesh CreatePlane(string name, float width, float depth,` | 78 | summary> |
| `static DemoMesh CreateCube(string name, float size,` | 139 | summary> |
| `static DemoMesh CreateSphere(string name, float radius, int longitudeSegments, int latitudeSegments,` | 207 | summary> |
| `static DemoMesh CreateTorus(string name, float majorRadius, float minorRadius,` | 285 | summary> |
| `static DemoMesh CreateCylinder(string name, float radius, float height,` | 363 | summary> |
| `static DemoMesh CreateCone(string name, float radius, float height,` | 451 | summary> |

#### `YamaEngine.Rendering.DemoMesh`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/DemoSceneGenerator.cs:526`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 演示网格数据结构。包含网格几何体、变换、PBR 材质参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 529 | summary>网格名称。</summary> |
| `EditableMesh Mesh` | 532 | summary>EditableMesh 几何数据（顶点、法线、UV、面）。</summary> |
| `Vector3 Position` | 535 | summary>世界空间位置。</summary> |
| `Quaternion Rotation` | 538 | summary>旋转四元数。</summary> |
| `Vector3 Scale` | 541 | summary>缩放系数。</summary> |
| `Vector4 BaseColor` | 544 | summary>基础颜色（RGBA 线性空间）。</summary> |
| `float Metallic` | 547 | summary>金属度 [0, 1]。</summary> |
| `float Roughness` | 550 | summary>粗糙度 [0, 1]。</summary> |

### 源文件 `YamaEngine/Rendering/DepthOfFieldEffect.cs`

该文件 726 行；下列 7 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.BokehShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/DepthOfFieldEffect.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>散景光圈形状类型。</summary>

#### `YamaEngine.Rendering.DepthOfFieldSettings`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/DepthOfFieldEffect.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 50 | summary>是否启用景深。</summary> |
| `float FocusDistance` | 57 | summary> |
| `float NearFocusRange` | 64 | summary> |
| `float FarFocusRange` | 71 | summary> |
| `float NearBlurSize` | 78 | summary> |
| `float FarBlurSize` | 85 | summary> |
| `BokehShape BokehShape` | 88 | summary>散景光圈形状。</summary> |
| `int BladeCount` | 91 | summary>光圈叶片数（仅 Blade 模式使用）。</summary> |
| `static DepthOfFieldSettings Default` | 94 | summary>工厂方法：创建默认设置。</summary> |
| `static DepthOfFieldSettings Portrait` | 107 | summary>工厂方法：浅景深预设（人像模式）。</summary> |
| `static DepthOfFieldSettings Landscape` | 120 | summary>工厂方法：远景预设。</summary> |
| `static DepthOfFieldSettings Disabled` | 133 | summary>工厂方法：禁用景深。</summary> |

#### `YamaEngine.Rendering.DOFCoCCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/DepthOfFieldEffect.cs:141`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 InvProjMatrix` | 143 |  |
| `float FocusDistance` | 144 |  |
| `float NearFocusRange` | 145 |  |
| `float FarFocusRange` | 146 |  |
| `float FocalLength` | 147 |  |
| `float NearBlurSize` | 148 |  |
| `float FarBlurSize` | 149 |  |
| `float Pad0, Pad1` | 150 |  |

#### `YamaEngine.Rendering.DOFBlurCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/DepthOfFieldEffect.cs:154`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvResolution` | 156 |  |
| `float MaxBlurRadius` | 157 |  |
| `int BokehShape` | 158 |  |
| `float Pad0, Pad1, Pad2` | 159 |  |

#### `YamaEngine.Rendering.DOFCompositeCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/DepthOfFieldEffect.cs:163`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvResolution` | 165 |  |
| `float Pad0, Pad1` | 166 |  |

#### `YamaEngine.Rendering.BokehKernel`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/DepthOfFieldEffect.cs:177`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 散焦光圈采样核生成器。 / 根据光圈形状生成采样偏移和权重，用于 Compute Shader 的 Gather 采样。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static (Vector2 Offset, float Weight)[] GenerateSamples(` | 187 | summary> |
| `static (Vector2 Offset, float Weight)[] GenerateCircularSamples(float maxRadius, int sampleCount)` | 203 | summary> |
| `static (Vector2 Offset, float Weight)[] GenerateHexagonalSamples(float maxRadius, int sampleCount)` | 237 | summary> |
| `static (Vector2 Offset, float Weight)[] GenerateBladeSamples(` | 297 | summary> |
| `static float ComputeCoC(` | 377 | summary> |

#### `YamaEngine.Rendering.DepthOfFieldPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DepthOfFieldEffect.cs:425`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 景深管线：完整的 DoF 后处理效果实现。 / 执行流程：CoC 计算 → 近场模糊 → 远场模糊 → 前景散焦 → 合成

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DepthOfFieldSettings Settings` | 448 | summary>当前设置。</summary> |
| `RHITexture? CoCTexture` | 451 | summary>CoC 纹理（供其他系统读取）。</summary> |
| `bool IsInitialized` | 454 | summary>是否已初始化。</summary> |
| `DepthOfFieldPipeline(RHIDevice device, DepthOfFieldSettings settings)` | 458 |  |
| `void Initialize(int width, int height)` | 465 | summary>初始化。</summary> |
| `void Execute(RHICommandList cmdList, RHITexture sceneColor, RHITexture sceneDepth,` | 534 | summary> |
| `void UpdateSettings(DepthOfFieldSettings settings)` | 707 | summary>更新设置。</summary> |
| `void Dispose()` | 710 | summary>释放资源。</summary> |

### 源文件 `YamaEngine/Rendering/DepthOfFieldProcessor.cs`

该文件 264 行；下列 4 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.BokehShapeV2`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/DepthOfFieldProcessor.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.DOFProcessorConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DepthOfFieldProcessor.cs:22`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FocusDistance = 10.0f` | 24 |  |
| `float FocalLength = 50.0f` | 25 |  |
| `float Aperture = 2.8f` | 26 |  |
| `float SensorSize = 36.0f` | 27 |  |
| `float NearFocusRange = 2.0f` | 28 |  |
| `float FarFocusRange = 50.0f` | 29 |  |
| `float MaxBlurRadius = 30.0f` | 30 |  |
| `BokehShapeV2 BokehShape = BokehShapeV2.Hexagon` | 31 |  |
| `int BladeCount = 7` | 32 |  |
| `int MaxSamples = 64` | 33 |  |
| `bool EnableNearBlur = true` | 34 |  |
| `bool EnableFarBlur = true` | 35 |  |
| `bool EnableDepthPeel = true` | 36 |  |
| `int DepthPeelLayers = 2` | 37 |  |
| `float CoCScale = 1.0f` | 38 |  |
| `float CoCBias = 0.0f` | 39 |  |
| `bool EnablePhysicalModel = true` | 40 |  |
| `bool EnableDebugOverlay = false` | 41 |  |
| `float ComputeCoCPhysical(float depth, float focalLengthMM, float apertureF, float focusDist)` | 44 | summary>物理模型：CoC = f^2 * \|z - D\| / (N * z * (D - f))，简化版用 smoothstep。</summary> |
| `float ComputeCoCSmoothstep(float depth)` | 55 |  |
| `static DOFProcessorConfig Portrait` | 81 |  |
| `static DOFProcessorConfig Cinematic` | 82 |  |
| `static DOFProcessorConfig Disabled` | 83 |  |

#### `YamaEngine.Rendering.DOFProcessorCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/DepthOfFieldProcessor.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 InvProjMatrix` | 89 |  |
| `Vector2 InvResolution` | 90 |  |
| `float FocusDistance` | 91 |  |
| `float FocalLength` | 92 |  |
| `float Aperture` | 93 |  |
| `float SensorSize` | 94 |  |
| `float NearFocusRange` | 95 |  |
| `float FarFocusRange` | 96 |  |
| `float MaxBlurRadius` | 97 |  |
| `int BokehShape` | 98 |  |
| `int BladeCount` | 99 |  |
| `int MaxSamples` | 100 |  |
| `int EnableNear` | 101 |  |
| `int EnableFar` | 102 |  |
| `int EnablePhysical` | 103 |  |
| `float CoCScale` | 104 |  |
| `float CoCBias` | 105 |  |
| `int DebugMode` | 106 |  |

#### `YamaEngine.Rendering.DepthOfFieldProcessor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DepthOfFieldProcessor.cs:109`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DOFProcessorConfig Config` | 123 |  |
| `DepthOfFieldProcessor(RHIDevice device, int width, int height, DOFProcessorConfig? config = null)` | 125 |  |
| `void Execute(RHITexture inputColor, RHITexture depthBuffer, in Matrix4x4 invProj)` | 192 | summary>执行景深处理。</summary> |
| `RHITexture GetOutput()` | 244 |  |
| `RHITexture GetCoCTexture()` | 245 |  |
| `void Resize(int w, int h)` | 247 |  |
| `void Dispose()` | 256 |  |

### 源文件 `YamaEngine/Rendering/DynamicResolutionScaler.cs`

该文件 229 行；下列 5 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.DRSState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/DynamicResolutionScaler.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>缩放器状态。</summary>

#### `YamaEngine.Rendering.DRSConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DynamicResolutionScaler.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>动态分辨率配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int NativeWidth = 1920` | 37 |  |
| `int NativeHeight = 1080` | 38 |  |
| `float MinScale = 0.5f` | 39 |  |
| `float MaxScale = 1.0f` | 40 |  |
| `float TargetFPS = 60.0f` | 41 |  |
| `float ScaleChangeSpeed = 0.1f` | 42 |  |
| `float UpChangeSpeed = 0.02f` | 43 |  |
| `float ScaleHysteresis = 0.01f` | 44 |  |
| `bool SnapToInteger = true` | 45 |  |
| `bool EnableGPUQuery = true` | 46 |  |
| `bool EnablePredictive = true` | 47 |  |
| `int PredictiveWindow = 30` | 48 |  |
| `float CriticalBudgetRatio = 1.5f` | 49 |  |
| `bool EnableVSync = false` | 50 |  |
| `int MaxPixelCount = 2073600` | 51 |  |
| `bool ResetOnSceneChange = true` | 52 |  |
| `static DRSConfig Performance` | 54 |  |
| `static DRSConfig Balanced` | 55 |  |
| `static DRSConfig Quality` | 56 |  |

#### `YamaEngine.Rendering.DRSStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/DynamicResolutionScaler.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>动态分辨率统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CurrentScale` | 62 |  |
| `int CurrentWidth, CurrentHeight` | 63 |  |
| `DRSState State` | 64 |  |
| `float TargetFrameTimeMs` | 65 |  |
| `float LastFrameTimeMs` | 66 |  |
| `float AverageFrameTimeMs` | 67 |  |
| `float ScaleChangeRate` | 68 |  |
| `long TotalPixels` | 69 |  |
| `float PixelSavings` | 70 |  |

#### `YamaEngine.Rendering.DynamicResolutionScaler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/DynamicResolutionScaler.cs:74`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>动态分辨率缩放器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CurrentScale` | 90 |  |
| `int CurrentWidth` | 91 |  |
| `int CurrentHeight` | 92 |  |
| `DRSState State` | 93 |  |
| `float TargetFrameTimeMs` | 94 |  |
| `DynamicResolutionScaler(RHIDevice device, DRSConfig? config = null)` | 96 |  |
| `void Update(float frameTimeMs)` | 106 |  |
| `(RHITexture color, RHITexture depth) GetRenderTargets()` | 177 |  |
| `void UpsampleToOutput()` | 183 |  |
| `RHITexture GetOutput()` | 192 |  |
| `DRSStats GetStats()` | 194 |  |
| `void Reset()` | 209 |  |
| `void Dispose()` | 210 |  |

#### `YamaEngine.Rendering.DRSUpsampleCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/DynamicResolutionScaler.cs:219`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 SrcResolution` | 221 |  |
| `Vector2 DstResolution` | 222 |  |
| `Vector2 InvSrcResolution` | 223 |  |
| `Vector2 InvDstResolution` | 224 |  |
| `float Sharpness` | 225 |  |
| `int Method` | 226 |  |
| `Vector2 Pad` | 227 |  |

### 源文件 `YamaEngine/Rendering/EditorGridRenderer.cs`

该文件 628 行；下列 7 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Rendering.GridVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/EditorGridRenderer.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 48 | summary>顶点位置 (世界坐标)。</summary> |
| `Vector4 Color` | 51 | summary>顶点颜色 (RGBA, 含 alpha 用于距离渐隐)。</summary> |
| `static readonly int SizeInBytes = Marshal.SizeOf<GridVertex>()` | 54 | summary>顶点字节大小。</summary> |
| `GridVertex(Vector3 position, Vector4 color)` | 57 | summary>构造网格顶点。</summary> |

#### `YamaEngine.Rendering.GridSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EditorGridRenderer.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 网格渲染设置: 控制编辑器网格的外观和行为。 / 所有参数均可由编辑器 UI 实时修改。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PrimarySpacing = 1.0f` | 77 | summary>主网格间距 (世界单位, 默认 1.0)。</summary> |
| `float SecondarySpacing = 10.0f` | 80 | summary>次网格间距 (世界单位, 默认 10.0, 大格线)。</summary> |
| `Vector4 PrimaryColor = new Vector4(0.3f, 0.3f, 0.3f, 0.5f)` | 85 | summary>主网格线颜色 (灰, 半透明)。</summary> |
| `Vector4 SecondaryColor = new Vector4(0.5f, 0.5f, 0.5f, 0.7f)` | 88 | summary>次网格线颜色 (亮灰, 较不透明)。</summary> |
| `Vector4 AxisXColor = new Vector4(1.0f, 0.2f, 0.2f, 0.8f)` | 91 | summary>X 轴线颜色 (红)。</summary> |
| `Vector4 AxisZColor = new Vector4(0.2f, 0.4f, 1.0f, 0.8f)` | 94 | summary>Z 轴线颜色 (蓝)。</summary> |
| `float Extent = 100.0f` | 99 | summary>网格范围 (从中心到边缘的距离, 默认 100)。</summary> |
| `float FadingEdge = 80.0f` | 102 | summary>渐隐起始距离 (从中心开始淡出的距离, 默认 80)。</summary> |
| `bool ShowGrid = true` | 107 | summary>是否显示网格。</summary> |
| `bool ShowAxes = true` | 110 | summary>是否显示轴线 (X/Z 轴高亮)。</summary> |
| `bool EnableFading = true` | 113 | summary>是否启用距离渐隐。</summary> |
| `bool ShowSecondaryGrid = true` | 116 | summary>是否显示次网格线。</summary> |
| `float GridHeight = 0.0f` | 119 | summary>Y 高度 (网格所在平面的 Y 坐标, 默认 0)。</summary> |
| `void Validate()` | 124 | summary>验证并修正参数 (确保间距 > 0, 范围合理)。</summary> |

#### `YamaEngine.Rendering.GridRenderData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EditorGridRenderer.cs:141`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 网格渲染数据: 顶点缓冲和统计信息。 / 用于将生成的网格数据传递给 GPU 渲染管线。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GridVertex[] Vertices` | 144 | summary>网格顶点数组 (LineList 拓扑, 每条线 2 个顶点)。</summary> |
| `int VertexCount` | 147 | summary>顶点总数。</summary> |
| `int LineCount` | 150 | summary>线条总数 (顶点数 / 2)。</summary> |
| `Vector3 Center` | 153 | summary>网格中心位置 (跟随相机 XZ)。</summary> |
| `Vector3 CameraPosition` | 156 | summary>生成时的相机位置 (用于判断是否需要重建)。</summary> |
| `bool IsValid` | 159 | summary>数据是否有效。</summary> |

#### `YamaEngine.Rendering.GridRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EditorGridRenderer.cs:171`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 编辑器网格渲染器: 生成和渲染视口中的无限网格。 / 网格位于 XZ 平面 (Y=0), 使用 LineList 拓扑渲染。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GridSettings Settings` | 187 | summary>网格设置。</summary> |
| `int CurrentLineCount` | 199 | summary>当前渲染的线条数。</summary> |
| `int CurrentVertexCount` | 202 | summary>当前渲染的顶点数。</summary> |
| `GridRenderer()` | 207 | summary>创建网格渲染器, 使用默认设置。</summary> |
| `GridRenderer(GridSettings settings)` | 217 | summary>创建网格渲染器, 使用指定设置。</summary> |
| `GridRenderData GenerateGridVertices(Vector3 cameraPosition)` | 237 | summary> |
| `static string GetPipelineDescription()` | 488 | summary> |
| `static string GetShaderCode()` | 499 | summary> |

#### `YamaEngine.Rendering.VSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/EditorGridRenderer.cs:508`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/EditorGridRenderer.cs:514`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.PSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/EditorGridRenderer.cs:529`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Invalidate()` | 550 | summary> |
| `void UpdateSettings(GridSettings newSettings)` | 558 | summary> |
| `List<(Vector3 Start, Vector3 End, Vector4 Color)> GetGridLines(Vector3 cameraPosition)` | 569 | summary> |
| `long GetEstimatedMemoryUsage()` | 588 | summary> |
| `static int EstimateVertexCount(float extent, float primarySpacing, float secondarySpacing, bool showSecondary, bool showAxes)` | 597 | summary> |
| `BoundingBox GetGridBoundingBox(Vector3 cameraPosition)` | 612 | summary> |
| `void Dispose()` | 622 |  |

### 源文件 `YamaEngine/Rendering/EditorPostProcess.cs`

该文件 258 行；下列 1 个类型声明。
文件级 using（3）：`System`, `System.Numerics`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.EditorPostProcessController`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EditorPostProcess.cs:21`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 编辑器后处理控制器：桥接 SimpleSceneRenderer 和 PostProcessStack， / 为编辑器视口提供即开即用的后处理流程。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 39 | summary>后处理全局开关。</summary> |
| `PostProcessStack Stack` | 46 | summary>内部后处理栈（供高级配置使用）。</summary> |
| `RHITexture? SceneColorTexture` | 49 | summary>场景颜色中间纹理（R16G16B16A16_Float）。</summary> |
| `RHIDescriptorHandle SceneColorRTV` | 52 | summary>场景颜色 RTV。</summary> |
| `RHITexture? SceneDepthTexture` | 55 | summary>场景深度中间纹理（D32_Float）。</summary> |
| `RHIDescriptorHandle SceneDepthDSV` | 58 | summary>场景深度 DSV。</summary> |
| `EditorPostProcessController(RHIDevice device, int width, int height)` | 63 | summary>创建编辑器后处理控制器。</summary> |
| `void Resize(int width, int height)` | 74 | summary>调整中间纹理尺寸（SwapChain resize 时调用）。</summary> |
| `void EnableBloom(float intensity)` | 125 | summary>启用泛光。</summary> |
| `void EnableDOF(float focusDistance)` | 135 | summary>启用景深。</summary> |
| `void EnableMotionBlur(float intensity)` | 145 | summary>启用运动模糊。</summary> |
| `void EnableColorGrading(float contrast, float saturation)` | 155 | summary>启用颜色分级。</summary> |
| `void EnableVignette(float intensity)` | 166 | summary>启用暗角。</summary> |
| `void EnableFXAA()` | 176 | summary>启用 FXAA 抗锯齿。</summary> |
| `void DisableAll()` | 185 | summary>禁用所有后处理特效。</summary> |
| `void SetBloomIntensity(float intensity)` | 195 | summary>设置泛光强度。</summary> |
| `void SetDOFFocusDistance(float focusDistance)` | 202 | summary>设置景深对焦距离。</summary> |
| `void SetMotionBlurIntensity(float intensity)` | 209 | summary>设置运动模糊强度。</summary> |
| `void ToggleEffect(PostProcessEffectType effect)` | 216 | summary>切换指定特效的启用状态。</summary> |
| `void RenderPostProcess(` | 223 | summary> |
| `void Dispose()` | 246 | summary>释放所有资源。</summary> |

### 源文件 `YamaEngine/Rendering/EfficientGIApproximation.cs`

该文件 877 行；下列 8 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Rendering.SH2Coefficients`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/EfficientGIApproximation.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 二阶球谐 (SH L2) —— 9 个系数, 用于存储辐照度 / 比 SH L1 (4个) 更精确, 比 SH L3 (16个) 更省内存

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 L00` | 52 |  |
| `Vector3 L1_1, L10, L11` | 54 |  |
| `Vector3 L2_2, L2_1, L20, L21, L22` | 56 |  |
| `static SH2Coefficients Black` | 59 | summary>空系数 (全黑)</summary> |
| `static SH2Coefficients Ambient(Vector3 color)` | 62 | summary>环境光系数 (均匀)</summary> |
| `static SH2Coefficients FromDirectionalLight(Vector3 dir, Vector3 color, float intensity)` | 71 | summary>从方向光构建 SH 系数</summary> |
| `Vector3 Evaluate(Vector3 dir)` | 96 | summary>计算指定方向的辐照度</summary> |
| `static SH2Coefficients operator +(SH2Coefficients a, SH2Coefficients b)` | 118 | summary>加权累加</summary> |
| `static SH2Coefficients operator *(SH2Coefficients a, float s)` | 127 | summary>标量乘法</summary> |
| `static SH2Coefficients Lerp(SH2Coefficients a, SH2Coefficients b, float t)` | 136 | summary>线性插值</summary> |

#### `YamaEngine.Rendering.IrradianceProbe`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/EfficientGIApproximation.cs:149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 单个辐照探针 —— 存储一个空间点的 SH2 辐照度 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 151 |  |
| `SH2Coefficients SH` | 152 |  |
| `float LastUpdate;       // 上次更新时间` | 153 |  |
| `int UpdatePriority;     // 更新优先级 (0=最高)` | 154 |  |
| `bool IsValid;           // 是否有效` | 155 |  |
| `float Coverage;          // 覆盖半径` | 156 |  |

#### `YamaEngine.Rendering.SparseIrradianceProbeField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EfficientGIApproximation.cs:167`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 稀疏辐照探针场 —— 只在需要的位置放置探针 / 使用八叉树空间分区, 自动在表面附近密集分布探针

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ProbeCount` | 176 |  |
| `float CellSize` | 177 |  |
| `IReadOnlyList<IrradianceProbe> Probes` | 178 |  |
| `void Configure(float cellSize, int maxUpdatesPerFrame, float coverage)` | 183 | summary> |
| `int AddProbe(Vector3 position)` | 193 | summary> |
| `void AddProbeGrid(Vector3 min, Vector3 max, float spacing)` | 230 | summary> |
| `void AddProbesNearSurface(Vector3 surfacePos, Vector3 normal, float density)` | 243 | summary> |
| `SH2Coefficients Sample(Vector3 position, Vector3 normal)` | 265 | summary> |
| `void UpdateProbes(` | 326 | summary> |
| `void InvalidateAll()` | 366 | summary>设置所有探针失效 (场景变化时调用)</summary> |
| `void Clear()` | 382 | summary>清空所有探针</summary> |

#### `YamaEngine.Rendering.LightweightLPV`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EfficientGIApproximation.cs:410`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 轻量光传播体积 —— 近似间接光的传播 / 使用低分辨率 3D 网格存储球谐系数, 模拟光的一次弹射

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridWidth` | 420 |  |
| `int GridHeight` | 421 |  |
| `int GridDepth` | 422 |  |
| `int PropagationSteps` | 423 |  |
| `LightweightLPV(int gridW, int gridH, int gridD, Vector3 gridMin, float cellSize)` | 425 |  |
| `void InjectLight(Vector3 worldPos, SH2Coefficients sh)` | 439 | summary> |
| `void Propagate()` | 451 | summary> |
| `SH2Coefficients Sample(Vector3 worldPos)` | 484 | summary> |
| `void Clear()` | 494 | summary>清空网格</summary> |

#### `YamaEngine.Rendering.ScreenSpaceGI`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EfficientGIApproximation.cs:515`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 屏幕空间全局光照 —— 基于 G-Buffer 的间接光近似 / 在屏幕空间对附近的像素采样, 获取间接光

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SampleCount` | 522 |  |
| `float MaxRadius` | 523 |  |
| `float TemporalWeight` | 524 |  |
| `Vector3 ComputeSSGI(` | 533 | summary> |

#### `YamaEngine.Rendering.TemporalGIAccumulator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EfficientGIApproximation.cs:605`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 时间累积器 —— 跨帧累积 GI 结果, 减少噪声 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float BlendFactor` | 613 |  |
| `TemporalGIAccumulator(int width, int height)` | 615 |  |
| `Vector3 Accumulate(int x, int y, Vector3 current, Vector2? velocity = null)` | 625 | summary> |
| `void Reset()` | 649 | summary>重置历史缓冲</summary> |
| `void Resize(int width, int height)` | 656 | summary>调整大小</summary> |

#### `YamaEngine.Rendering.GIQualityLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/EfficientGIApproximation.cs:672`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / GI 质量等级 / /summary>

#### `YamaEngine.Rendering.EfficientGIPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EfficientGIApproximation.cs:689`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 高效 GI 管线 —— 整合所有 GI 组件 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GIQualityLevel Quality` | 699 |  |
| `SparseIrradianceProbeField ProbeField` | 709 |  |
| `LightweightLPV? LPV` | 710 |  |
| `ScreenSpaceGI? SSGI` | 711 |  |
| `TemporalGIAccumulator? Temporal` | 712 |  |
| `Vector3 AmbientColor` | 713 |  |
| `float AmbientIntensity` | 714 |  |
| `EfficientGIPipeline(GIQualityLevel quality = GIQualityLevel.ProbesHigh)` | 716 |  |
| `Vector3 ComputeIndirectLighting(` | 761 | summary> |
| `void Update(` | 812 | summary> |
| `static GIQualityLevel AutoDetect(int vramMB)` | 834 | summary> |
| `float EstimateCostMS(int screenWidth, int screenHeight)` | 846 | summary> |

### 源文件 `YamaEngine/Rendering/EyeRenderer.cs`

该文件 1308 行；下列 15 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.EyeRegion`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/EyeRenderer.cs:41`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 眼球解剖区域。标识渲染管线中的不同着色阶段和几何层。 / /summary>

#### `YamaEngine.Rendering.EyeAnatomy`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EyeRenderer.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 眼球解剖参数。描述眼球各结构的物理尺寸与光学特性。 / 这些参数基于真实人体眼球解剖数据，可根据角色风格调整。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float EyeballRadius = 1.2f` | 68 | summary>眼球半径（厘米）。成人约 1.2cm。</summary> |
| `float CorneaRadius = 0.78f` | 71 | summary>角膜半径（角膜球面的曲率半径，厘米）。成人约 0.78cm。</summary> |
| `float IrisRadius = 0.6f` | 74 | summary>虹膜半径（虹膜外缘到中心的距离，厘米）。成人约 0.6cm。</summary> |
| `float PupilMinRadius = 0.15f` | 77 | summary>瞳孔最小半径（厘米，强光下）。</summary> |
| `float PupilMaxRadius = 0.4f` | 80 | summary>瞳孔最大半径（厘米，暗光下）。</summary> |
| `float CorneaIOR = 1.376f` | 83 | summary>角膜折射率（空气 1.0，角膜约 1.376）。</summary> |
| `float AqueousHumorIOR = 1.336f` | 86 | summary>房水折射率（角膜后液体，约 1.336）。</summary> |
| `float IrisDepth = 0.15f` | 89 | summary>虹膜到角膜顶点的距离（厘米），决定折射偏移量。</summary> |
| `Vector3 ScleraBaseColor = new(0.95f, 0.92f, 0.88f)` | 92 | summary>巩膜基础颜色（偏白的淡黄色）。</summary> |
| `Vector3 ScleraVeinColor = new(0.75f, 0.25f, 0.2f)` | 95 | summary>巩膜血管颜色（淡红色）。</summary> |
| `float ScleraVeinDensity = 0.35f` | 98 | summary>巩膜血管密度（0=无血管，1=密集）。</summary> |
| `float SSSCoeff = 0.6f` | 101 | summary>次表面散射近似系数（控制光线穿透组织的程度）。</summary> |
| `float TearFilmReflectance = 0.8f` | 104 | summary>泪液层反射强度（湿润高光）。</summary> |
| `float EyelidThickness = 0.08f` | 107 | summary>眼睑皮肤厚度（厘米）。</summary> |

#### `YamaEngine.Rendering.EyeComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/EyeRenderer.cs:119`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 眼球 ECS 组件。附加到实体上使其拥有可渲染的眼球。 / 存储注视目标、瞳孔大小、眨眼状态、虹膜颜色等运行时参数。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsLeftEye` | 122 | summary>是否为左眼（false=右眼）。</summary> |
| `Vector3 LookAtTarget` | 125 | summary>注视目标的世界空间位置。眼球将朝向此位置旋转。</summary> |
| `bool GazeTrackingEnabled` | 128 | summary>是否启用注视追踪（true=朝向 LookAtTarget，false=保持朝前）。</summary> |
| `float PupilRadius` | 131 | summary>当前瞳孔半径（厘米），由光照自动驱动或手动设置。</summary> |
| `bool AutoPupilDilation` | 134 | summary>瞳孔是否根据环境光照自动缩放。</summary> |
| `float AmbientLightLevel` | 137 | summary>当前环境光照强度（0~1），用于自动瞳孔缩放。</summary> |
| `Vector3 IrisColor` | 140 | summary>虹膜基础颜色（RGB，0~1）。</summary> |
| `float IrisPigmentation` | 143 | summary>虹膜色素沉着强度（0=均匀，1=高度斑驳）。</summary> |
| `float IrisFiberDetail` | 146 | summary>虹膜纤维细节强度（0=光滑，1=高对比纤维纹理）。</summary> |
| `float BlinkAmount` | 149 | summary>当前眨眼闭合度（0=完全睁开，1=完全闭眼）。</summary> |
| `float BlinkTimer` | 152 | summary>下次自动眨眼的剩余时间（秒）。小于等于 0 时触发眨眼。</summary> |
| `Vector2 BlinkIntervalRange` | 155 | summary>自动眨眼间隔范围（秒）：(最小间隔, 最大间隔)。</summary> |
| `float BlinkDuration` | 158 | summary>单次眨眼持续时间（秒）。</summary> |
| `bool IsBlinking` | 161 | summary>是否正在眨眼中。</summary> |
| `float BlinkProgress` | 164 | summary>眨眼动画进度（0~1，0=开始闭眼，0.5=完全闭眼，1=睁眼完成）。</summary> |
| `Vector3 EyeOffset` | 167 | summary>眼球相对头部的偏移位置（局部空间）。</summary> |
| `float MaxGazeAngle` | 170 | summary>眼球最大旋转角度限制（度，防止眼球过度旋转）。</summary> |
| `bool Enabled` | 173 | summary>是否启用。</summary> |
| `float LodDistance` | 176 | summary>视线方向 LOD 距离阈值（米）。超过此距离使用简化着色。</summary> |
| `static EyeComponent CreateDefault(bool isLeft)` | 179 | summary>初始化默认值。</summary> |

#### `YamaEngine.Rendering.EyeVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/EyeRenderer.cs:213`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 眼球顶点。包含位置、法线、切线、UV 坐标。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 216 | summary>顶点位置（模型空间）。</summary> |
| `Vector3 Normal` | 218 | summary>顶点法线。</summary> |
| `Vector3 Tangent` | 220 | summary>顶点切线。</summary> |
| `Vector2 TexCoord` | 222 | summary>纹理坐标。</summary> |

#### `YamaEngine.Rendering.EyeMesh`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EyeRenderer.cs:228`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 眼球网格数据。包含顶点数组、索引数组以及所属的区域标识。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<EyeVertex> Vertices = new()` | 231 | summary>顶点数组。</summary> |
| `List<uint> Indices = new()` | 234 | summary>索引数组。</summary> |
| `EyeRegion Region` | 237 | summary>所属的眼球区域。</summary> |
| `RHIBuffer VertexBuffer` | 240 | summary>RHI 顶点缓冲区（UploadGPU 后有效）。</summary> |
| `RHIBuffer IndexBuffer` | 243 | summary>RHI 索引缓冲区（UploadGPU 后有效）。</summary> |
| `int VertexCount` | 246 | summary>顶点数。</summary> |
| `int IndexCount` | 249 | summary>索引数。</summary> |

#### `YamaEngine.Rendering.EyeMeshGenerator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/EyeRenderer.cs:265`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 眼球网格生成器。程序化生成眼球各层的几何体： / - 巩膜：球体的后半部分（略带前缘延伸）

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static EyeMesh GenerateSclera(EyeAnatomy anatomy, int longitudeSegments, int latitudeSegments)` | 268 | summary>生成巩膜（眼白）网格。球体去掉前部角膜区域。</summary> |
| `static EyeMesh GenerateCornea(EyeAnatomy anatomy, int segments)` | 304 | summary>生成角膜网格。前部凸起的球冠，半径略大于眼球以模拟折射凸面。</summary> |
| `static EyeMesh GenerateIris(EyeAnatomy anatomy, int segments)` | 334 | summary>生成虹膜网格。前凹的圆盘，带中心瞳孔孔洞。</summary> |
| `static EyeMesh GeneratePupil(EyeAnatomy anatomy, int segments)` | 367 | summary>生成瞳孔网格。黑色圆盘，位于虹膜中心。</summary> |
| `static EyeMesh GenerateEyelid(EyeAnatomy anatomy, int segments, bool upper)` | 405 | summary>生成眼睑网格。上下两条可变形条带，用于眨眼遮挡。</summary> |

#### `YamaEngine.Rendering.IrisTextureGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EyeRenderer.cs:488`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 虹膜程序化纹理生成器。在 CPU 上生成虹膜的纹理图集，包含： / - 放射状纤维细节（虹膜的肌肉纤维纹理）

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Resolution` | 491 | summary>纹理分辨率。</summary> |
| `int Seed` | 494 | summary>随机数种子。</summary> |
| `byte[] Generate(Vector3 irisColor, float pigmentation, float fiberDetail)` | 503 | summary> |
| `RHITexture UploadToGPU(RHIDevice device, byte[] pixels)` | 586 | summary>将生成的虹膜纹理上传到 GPU。</summary> |

#### `YamaEngine.Rendering.CorneaOptics`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/EyeRenderer.cs:639`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 角膜折射光学模拟。使用 Snell 定律计算光线穿过角膜-房水界面时的折射偏移， / 使虹膜和瞳孔在视觉上被角膜的凸面"放大"和位移，产生真实的光学效果。

#### `YamaEngine.Rendering.CorneaRefractParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/EyeRenderer.cs:644`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 计算角膜折射参数（传递给着色器）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float EtaRatio` | 647 | summary>角膜折射率比（角膜折射率 / 空气折射率）。</summary> |
| `float IrisDepth` | 649 | summary>虹膜深度（角膜顶点到虹膜平面的距离）。</summary> |
| `float CorneaCurvature` | 651 | summary>角膜曲率半径。</summary> |
| `float RefractionStrength` | 653 | summary>折射强度系数（控制折射效果明显程度）。</summary> |
| `static CorneaRefractParams ComputeParams(EyeAnatomy anatomy)` | 657 | summary>从解剖参数计算折射着色器参数。</summary> |
| `static Vector3 Refract(Vector3 incident, Vector3 normal, float eta)` | 672 | summary> |
| `static Vector2 ComputeIrisOffset(Vector3 viewDir, Vector3 corneaNormal, EyeAnatomy anatomy)` | 684 | summary> |

#### `YamaEngine.Rendering.GazeTracker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EyeRenderer.cs:702`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 注视追踪器。计算眼球朝向指定目标点旋转所需的四元数。 / 眼球默认朝前（+Z），追踪器计算从眼球位置到目标方向的旋转，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxHorizontalAngle = 35f * MathF.PI / 180f` | 705 | summary>眼球最大水平旋转角度（弧度）。</summary> |
| `float MaxVerticalAngle = 25f * MathF.PI / 180f` | 708 | summary>眼球最大垂直旋转角度（弧度）。</summary> |
| `float ConvergenceRate = 12f` | 711 | summary>眼球朝向目标的收敛速率（越大越快）。</summary> |
| `Quaternion CurrentRotation = Quaternion.Identity` | 714 | summary>当前眼球旋转（四元数）。</summary> |
| `void Update(Vector3 eyePosition, Vector3 targetPosition, Quaternion headRotation, float deltaTime)` | 723 | summary> |
| `Vector3 GetGazeDirection()` | 751 | summary>获取眼球朝向向量（头部局部空间）。</summary> |
| `void Reset()` | 757 | summary>重置眼球朝向。</summary> |

#### `YamaEngine.Rendering.EyelidAnimator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EyeRenderer.cs:773`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 眼睑动画控制器。管理自动眨眼和手动眨眼的动画曲线。 / 眨眼使用正弦曲线：闭眼阶段从 0 到 1（0~0.5），睁眼阶段从 1 到 0（0.5~1）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Update(ref EyeComponent component, float deltaTime, float gazePitch)` | 784 | summary> |
| `void TriggerBlink(ref EyeComponent component)` | 826 | summary> |

#### `YamaEngine.Rendering.EyeRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EyeRenderer.cs:851`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 眼球渲染器。统筹眼球各层网格的渲染管线，管理 GPU 资源， / 每帧将眼球组件状态映射为着色器常量并提交绘制命令。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EyeAnatomy Anatomy` | 873 | summary>眼球解剖参数。</summary> |
| `IrisTextureGenerator IrisGenerator` | 876 | summary>虹膜纹理生成器。</summary> |
| `bool IsInitialized` | 879 | summary>是否已初始化 GPU 资源。</summary> |
| `EyeRenderer(RHIDevice device, EyeAnatomy anatomy = null)` | 881 |  |
| `void Initialize(Vector3 irisColor, float pigmentation, float fiberDetail)` | 894 | summary> |
| `void Render(RHICommandList cmdList, EyeComponent component,` | 971 | summary> |
| `static float ComputeAutoPupilRadius(float lightLevel, EyeAnatomy anatomy)` | 1090 | summary> |
| `void Dispose()` | 1099 |  |

#### `YamaEngine.Rendering.EyeShaderConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/EyeRenderer.cs:1127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 WorldMatrix` | 1130 | summary>眼球世界矩阵。</summary> |
| `Vector3 IrisColor` | 1132 | summary>虹膜颜色。</summary> |
| `float PupilRadius` | 1134 | summary>瞳孔半径。</summary> |
| `float IrisRadius` | 1136 | summary>虹膜半径。</summary> |
| `Vector3 ScleraBaseColor` | 1138 | summary>巩膜基础颜色。</summary> |
| `Vector3 ScleraVeinColor` | 1140 | summary>巩膜血管颜色。</summary> |
| `float ScleraVeinDensity` | 1142 | summary>巩膜血管密度。</summary> |
| `float SSSCoeff` | 1144 | summary>SSS 系数。</summary> |
| `float TearFilmReflectance` | 1146 | summary>泪液层反射强度。</summary> |
| `float CorneaEtaRatio` | 1148 | summary>角膜折射率比。</summary> |
| `float IrisDepth` | 1150 | summary>虹膜深度。</summary> |
| `float CorneaCurvature` | 1152 | summary>角膜曲率。</summary> |
| `float RefractionStrength` | 1154 | summary>折射强度。</summary> |
| `float BlinkAmount` | 1156 | summary>眨眼量。</summary> |
| `float SimplifiedLOD` | 1158 | summary>是否简化 LOD。</summary> |
| `float IrisPigmentation` | 1160 | summary>虹膜色素沉着。</summary> |
| `float IrisFiberDetail` | 1162 | summary>虹膜纤维细节。</summary> |

#### `YamaEngine.Rendering.EyeRenderSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EyeRenderer.cs:1174`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 眼球渲染 ECS 系统。每帧查询所有 EyeComponent，更新注视追踪、瞳孔缩放、 / 眨眼动画，然后将渲染命令提交到 RHI 命令列表。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1181 | summary>系统名称。</summary> |
| `RHICommandList CommandList` | 1184 | summary>RHI 命令列表（由外部渲染管线设置）。</summary> |
| `Vector3 CameraPosition` | 1187 | summary>相机世界位置（用于计算视线距离 LOD）。</summary> |
| `bool IsRendererInitialized` | 1190 | summary>是否已初始化渲染器。</summary> |
| `EyeRenderSystem(EyeRenderer renderer)` | 1192 |  |
| `void Update(float dt, EntityComponentSystem ecs)` | 1198 | summary>每帧更新所有眼球组件并提交渲染。</summary> |
| `void InitializeRenderer(Vector3 irisColor, float pigmentation, float fiberDetail)` | 1254 | summary>初始化渲染器 GPU 资源。</summary> |

#### `YamaEngine.Rendering.BinocularEyeRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EyeRenderer.cs:1264`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 双眼渲染器。管理左右两只眼球的渲染，提供统一的初始化和更新接口。 / 通常一个角色实体附加两只眼球（左眼+右眼），通过此封装简化管理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EyeRenderer LeftEye` | 1271 | summary>左眼渲染器。</summary> |
| `EyeRenderer RightEye` | 1274 | summary>右眼渲染器。</summary> |
| `BinocularEyeRenderer(RHIDevice device, EyeAnatomy anatomy = null)` | 1276 |  |
| `void Initialize(Vector3 irisColor, float pigmentation, float fiberDetail)` | 1283 | summary>初始化左右眼渲染器。</summary> |
| `void Render(RHICommandList cmdList, EyeComponent leftEye, EyeComponent rightEye,` | 1290 | summary>渲染左右眼。</summary> |
| `void Dispose()` | 1297 |  |

### 源文件 `YamaEngine/Rendering/EyeRenderingSystem.cs`

该文件 317 行；下列 7 个类型声明。
文件级 using（7）：`System`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.Core`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.EyeShadingMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/EyeRenderingSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>眼球渲染模式。</summary>

#### `YamaEngine.Rendering.EyeParameters`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EyeRenderingSystem.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>眼球解剖学参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float ScleraRadius = 0.012f` | 50 | summary>巩膜半径（世界单位）。</summary> |
| `float CorneaRadius = 0.013f` | 52 | summary>角膜半径（略凸出）。</summary> |
| `float IrisRadius = 0.006f` | 54 | summary>虹膜半径。</summary> |
| `float PupilMinRadius = 0.001f` | 56 | summary>瞳孔最小半径（收缩）。</summary> |
| `float PupilMaxRadius = 0.005f` | 58 | summary>瞳孔最大半径（扩张）。</summary> |
| `float PupilRadius = 0.002f` | 60 | summary>当前瞳孔半径。</summary> |
| `float IrisDepth = 0.002f` | 62 | summary>虹膜深度（角膜后面多远）。</summary> |
| `float CorneaIOR = 1.376f` | 64 | summary>角膜折射率（真实值约 1.376）。</summary> |
| `float HumorIOR = 1.336f` | 66 | summary>眼球液体折射率。</summary> |
| `Vector3 ScleraColor = new(0.95f, 0.90f, 0.88f)` | 68 | summary>巩膜颜色。</summary> |
| `Vector3 IrisColor = new(0.3f, 0.15f, 0.05f)` | 70 | summary>虹膜颜色。</summary> |
| `Vector3 PupilColor = Vector3.Zero` | 72 | summary>瞳孔颜色（纯黑）。</summary> |
| `float TearWetness = 0.8f` | 74 | summary>泪膜湿润度 [0,1]。</summary> |
| `float IrisRotation = 0f` | 76 | summary>虹膜纹理旋转角度（度）。</summary> |
| `float IrisDensity = 0.7f` | 78 | summary>虹膜纹理密度。</summary> |
| `Vector3 ScleraSSSColor = new(0.8f, 0.3f, 0.2f)` | 80 | summary>巩膜 SSS 颜色。</summary> |
| `float ScleraSSSStrength = 0.15f` | 82 | summary>巩膜 SSS 强度。</summary> |
| `float UpperLidShadowStrength = 0.3f` | 84 | summary>上眼睑阴影强度。</summary> |
| `float UpperLidAngle = 5.0f` | 86 | summary>上眼睑角度（度，0=完全睁开，90=闭眼）。</summary> |
| `float LowerLidAngle = 0.0f` | 88 | summary>下眼睑角度。</summary> |
| `float VeinVisibility = 0.1f` | 90 | summary>巩膜细微血管可见度。</summary> |

#### `YamaEngine.Rendering.IrisRefraction`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/EyeRenderingSystem.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>虹膜折射计算器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector2 RefractIrisUV(Vector2 uv, float corneaIOR, float irisDepth)` | 106 |  |
| `static Vector3 ComputeCorneaNormal(Vector2 uv, Vector3 eyeForward, Vector3 eyeRight, Vector3 eyeUp)` | 130 |  |

#### `YamaEngine.Rendering.CorneaSpecularParams`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EyeRenderingSystem.cs:145`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>角膜高光参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 PrimaryHighlightOffset = new(0.15f, 0.15f)` | 148 | summary>主高光偏移（相对于瞳孔中心，UV 空间）。</summary> |
| `float PrimaryHighlightSize = 0.08f` | 150 | summary>主高光大小。</summary> |
| `float PrimaryHighlightIntensity = 2.0f` | 152 | summary>主高光强度。</summary> |
| `float SecondaryHighlightIntensity = 0.3f` | 154 | summary>次高光（环境反射）强度。</summary> |
| `float SpecularSharpness = 256.0f` | 156 | summary>高光锐度。</summary> |
| `float TearFilmFresnel = 0.04f` | 158 | summary>泪膜菲涅尔强度。</summary> |

#### `YamaEngine.Rendering.CorneaSpecular`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/EyeRenderingSystem.cs:162`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>角膜高光计算。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 ComputeSpecular(` | 165 | summary>计算角膜高光（双层：点光源 + 环境）。</summary> |

#### `YamaEngine.Rendering.EyeRenderingCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/EyeRenderingSystem.cs:201`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProj` | 203 |  |
| `Matrix4x4 World` | 204 |  |
| `Vector3 CameraPos` | 205 |  |
| `float CorneaIOR` | 206 |  |
| `Vector3 LightDir` | 207 |  |
| `float LightIntensity` | 208 |  |
| `Vector3 LightColor` | 209 |  |
| `float PupilRadius` | 210 |  |
| `Vector4 ScleraColor` | 211 |  |
| `Vector4 IrisColor` | 212 |  |
| `Vector4 ScleraSSS` | 213 |  |
| `Vector2 EyeUVCenter` | 214 |  |
| `float IrisDepth` | 215 |  |
| `float IrisRotation` | 216 |  |
| `float IrisDensity` | 217 |  |
| `float TearWetness` | 218 |  |
| `float UpperLidShadow` | 219 |  |
| `float SpecularSharpness` | 220 |  |
| `float SpecIntensity` | 221 |  |
| `float SecondarySpecIntensity` | 222 |  |
| `Vector2 InvResolution` | 223 |  |
| `int ShadingMode` | 224 |  |
| `float Pad0, Pad1, Pad2` | 225 |  |

#### `YamaEngine.Rendering.EyeRenderingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/EyeRenderingSystem.cs:233`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>眼球渲染系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EyeParameters Parameters` | 244 |  |
| `CorneaSpecularParams SpecParams` | 245 |  |
| `EyeRenderingSystem(RHIDevice device)` | 247 |  |
| `void Initialize()` | 253 | summary>初始化。</summary> |
| `void SetPupilSize(float t)` | 261 | summary>设置瞳孔大小（0=最小，1=最大）。</summary> |
| `void SetLookAt(Vector3 eyePos, Vector3 targetPos)` | 268 | summary>设置视线方向。</summary> |
| `void Render(RHICommandList cmdList, CameraData camera, int frameIndex)` | 277 | summary>渲染眼球。</summary> |
| `string GetDebugInfo()` | 306 | summary>获取调试信息。</summary> |
| `void Dispose()` | 310 |  |

### 源文件 `YamaEngine/Rendering/FoliageRenderingSystem.cs`

该文件 3080 行；下列 48 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.Core`, `YamaEngine.RHI`, `YamaEngine.Shaders`, `YamaEngine.World`

#### `YamaEngine.Rendering.FoliageConstants`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被渲染系统全局常量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int MaxFoliageTypes = 128` | 39 | summary>最大植被类型数。</summary> |
| `const int MaxInstancesPerType = 1 << 20; // 100 万` | 42 | summary>单类型最大实例数。</summary> |
| `const int MaxGrassInstances = 1 << 22; // 400 万` | 45 | summary>草地实例上限。</summary> |
| `const int MaxImposterAtlasSize = 8192` | 48 | summary>Imposter atlas 最大分辨率。</summary> |
| `const int OctahedralSlices = 16` | 51 | summary>八面体 impostor 采样方向数（每轴）。</summary> |
| `const int MaxImposterFrames = 256` | 54 | summary>Imposter 每帧烘焙的最大视角数。</summary> |
| `const int LODCount = 4` | 57 | summary>LOD 层数。</summary> |
| `const int WindFieldResolution = 128` | 60 | summary>风力场分辨率。</summary> |
| `const int InteractionMapSize = 256` | 63 | summary>交互影响图分辨率。</summary> |
| `const float GrassMeshDistance = 50.0f` | 66 | summary>草地近距 mesh 切换距离（米）。</summary> |
| `const float GrassBillboardDistance = 200.0f` | 69 | summary>草地 billboard 切换距离（米）。</summary> |
| `const float GrassMaxDistance = 500.0f` | 72 | summary>草地最大渲染距离（米）。</summary> |
| `const float TreeMaxDistance = 2000.0f` | 75 | summary>树木最大渲染距离（米）。</summary> |
| `const int ImposterOctahedralLayers = 8` | 78 | summary>Imposter 烘焙的视锥层数（八面体参数化）。</summary> |
| `const bool EnableTwoSidedGI = true` | 82 | summary>是否启用植被双面 GI。</summary> |

#### `YamaEngine.Rendering.FoliageType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被类型。</summary>

#### `YamaEngine.Rendering.FoliageLODLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:113`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被 LOD 层级。</summary>

#### `YamaEngine.Rendering.FoliageWindQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:128`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>风力动画质量。</summary>

#### `YamaEngine.Rendering.Season`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:142`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>季节。</summary>

#### `YamaEngine.Rendering.GrassRenderMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:151`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>草地渲染模式。</summary>

#### `YamaEngine.Rendering.ImposterBakeMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:162`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Imposter 烘焙模式。</summary>

#### `YamaEngine.Rendering.ImposterReconstructionMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:173`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Imposter 重建模式。</summary>

#### `YamaEngine.Rendering.FoliageAlphaMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:184`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被 Alpha 测试模式。</summary>

#### `YamaEngine.Rendering.FoliageInstance`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:202`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 PositionSeed` | 205 | summary>世界位置 XYZ + 随机种子 W。</summary> |
| `Vector4 ScaleRotation` | 207 | summary>缩放 XYZ + 旋转(弧度, 绕 Y) W。</summary> |
| `Vector4 ColorHeight` | 209 | summary>颜色乘数 RGB + 高度偏移 A。</summary> |
| `Vector4 WindPhaseLOD` | 211 | summary>风力相位偏移 XYZ + LOD 权重 W。</summary> |
| `readonly Vector3 WorldPosition` | 214 | summary>世界位置。</summary> |
| `readonly Vector3 Scale` | 216 | summary>缩放。</summary> |
| `readonly float RotationY` | 218 | summary>绕 Y 轴旋转（弧度）。</summary> |
| `readonly uint Seed` | 220 | summary>随机种子。</summary> |

#### `YamaEngine.Rendering.IndirectDrawArgs`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:225`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint IndexCountPerInstance` | 227 |  |
| `uint InstanceCount` | 228 |  |
| `uint StartIndexLocation` | 229 |  |
| `int BaseVertexLocation` | 230 |  |
| `uint StartInstanceLocation` | 231 |  |

#### `YamaEngine.Rendering.GrassBillboardInstance`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:236`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 PositionScale` | 239 | summary>世界位置 XYZ + 缩放 W。</summary> |
| `Vector4 ColorRotation` | 241 | summary>颜色 RGB + 随机旋转 W。</summary> |

#### `YamaEngine.Rendering.ImposterVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:246`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 249 | summary>位置（impostor quad 的本地坐标，-0.5~0.5）。</summary> |
| `Vector2 UV` | 251 | summary>UV。</summary> |
| `Vector3 Normal` | 253 | summary>法线（用于光照）。</summary> |
| `float SliceIndex` | 255 | summary>切片索引（八面体方向）。</summary> |

#### `YamaEngine.Rendering.FoliageTypeParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:260`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 LODDistances; // x=LOD0->1, y=LOD1->2, z=LOD2->3, w=LOD3->cull` | 263 | summary>LOD 切换距离（LOD0->1, 1->2, 2->3, 3->cull）。</summary> |
| `Vector4 WindParams` | 265 | summary>风力参数（振幅 X, 频率 Y, 阵风强度 Z, 阵风频率 W）。</summary> |
| `Vector4 SeasonTint` | 267 | summary>季节颜色乘数（春 X, 夏 Y, 秋 Z, 冬 W）。</summary> |
| `Vector4 SSSColor` | 269 | summary>SSS 颜色 + 强度。</summary> |
| `Vector4 AlphaParams; // x=alpha_cutoff, y=alpha_hash_scale, z=wpo_strength, w=double_sided` | 271 | summary>Alpha 阈值 + 杂项。</summary> |
| `Vector4 ImposterParams; // x=atlas_size, y=slices_per_row, z=slice_size, w=frames_count` | 273 | summary>Imposter 尺寸（atlas 中的单个切片像素大小）。</summary> |

#### `YamaEngine.Rendering.FoliageRenderConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:281`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被渲染系统配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FoliageWindQuality WindQuality = FoliageWindQuality.High` | 284 | summary>风力质量。</summary> |
| `GrassRenderMode GrassMode = GrassRenderMode.Hybrid` | 287 | summary>草地渲染模式。</summary> |
| `ImposterBakeMode ImposterBake = ImposterBakeMode.Octahedral` | 290 | summary>Imposter 烘焙模式。</summary> |
| `ImposterReconstructionMode ImposterReconstruct = ImposterReconstructionMode.Barycentric` | 293 | summary>Imposter 重建模式。</summary> |
| `FoliageAlphaMode AlphaMode = FoliageAlphaMode.AlphaToCoverage` | 296 | summary>Alpha 测试模式。</summary> |
| `Season CurrentSeason = Season.Summer` | 299 | summary>当前季节。</summary> |
| `float SeasonTransition = 1.0f` | 302 | summary>季节过渡进度（0~1，用于平滑季节切换）。</summary> |
| `float WindStrength = 0.6f` | 305 | summary>风力强度（0~1）。</summary> |
| `Vector3 WindDirection = new(1, 0, 0.3f)` | 308 | summary>风力方向（世界空间，XZ 平面）。</summary> |
| `float SSSIntensity = 0.8f` | 311 | summary>SSS 强度。</summary> |
| `int ImposterAtlasSize = 4096` | 314 | summary>Imposter atlas 分辨率。</summary> |
| `int MaxImposterBakePerFrame = 8` | 317 | summary>每帧最大 impostor 烘焙切片数。</summary> |
| `bool EnableInteraction = true` | 320 | summary>启用交互（踩踏）。</summary> |
| `float InteractionRadius = 2.0f` | 323 | summary>交互半径（米）。</summary> |
| `float InteractionStrength = 1.0f` | 326 | summary>交互强度。</summary> |
| `bool EnableHZBOcclusion = true` | 329 | summary>启用 HZB 遮挡剔除。</summary> |
| `bool EnableMicroClusterIntegration = true` | 332 | summary>启用 MicroCluster 集成（LOD0 使用 MicroCluster）。</summary> |
| `bool EnableGrassShadow = true` | 335 | summary>草地阴影投掷（是否让草地投射阴影）。</summary> |
| `int GIMode = 1` | 338 | summary>植被 GI 模式（0=关闭, 1=静态探针, 2=动态 SSGI）。</summary> |
| `int MaxVisibleInstances = 500000` | 341 | summary>最大可见植被实例数（per frame）。</summary> |
| `void ApplyPreset(string preset)` | 344 | summary>应用到配置档位。</summary> |
| `static FoliageRenderConfig Default` | 401 |  |

#### `YamaEngine.Rendering.OctahedralMapping`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:413`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 八面体参数化：把球面方向编码到 2D 纹理上。 / 这是 impostor 系统的核心数学工具。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector2 Encode(Vector3 dir)` | 417 |  |
| `static Vector3 Decode(Vector2 uv)` | 439 |  |
| `static Vector3[] GenerateSampleDirections(int n)` | 459 | summary>生成 N 个均匀分布的八面体采样方向。</summary> |
| `static (int i0, int i1, int i2, Vector3 bary) FindNearestSlices(Vector2 uv, int slicesPerRow)` | 480 | summary>计算八面体 UV 的 3 个最近邻切片索引（用于重心插值）。</summary> |

#### `YamaEngine.Rendering.WindFieldParams`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:518`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>风力场参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Direction = new(1, 0, 0.3f)` | 521 | summary>风力方向（归一化）。</summary> |
| `float Strength = 0.6f` | 523 | summary>风力强度。</summary> |
| `float Frequency = 0.8f` | 525 | summary>主频（摆动频率）。</summary> |
| `float GustFrequency = 0.15f` | 527 | summary>阵风频率。</summary> |
| `float GustStrength = 0.4f` | 529 | summary>阵风强度。</summary> |
| `float GustRadius = 15.0f` | 531 | summary>阵风半径（米）。</summary> |
| `float Time` | 533 | summary>时间（秒）。</summary> |
| `RHITexture? NoiseTexture` | 535 | summary>噪声纹理。</summary> |
| `RHITexture? WindFieldTexture` | 537 | summary>风力场纹理（运行时更新）。</summary> |

#### `YamaEngine.Rendering.WindFieldCalculator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:541`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>风力场计算器（CPU 端参考实现，实际用 GPU）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Noise2D(float x, float y)` | 545 |  |
| `static Vector3 ComputeWPO(` | 576 | summary>计算某点的风力偏移（WPO, World Position Offset）。</summary> |
| `static float ComputeGust(Vector3 worldPos, float t, WindFieldParams wind)` | 658 |  |
| `static float[] GenerateWindFieldData(int resolution, WindFieldParams wind)` | 669 | summary>更新风力场纹理（CPU 端生成数据，上传到 GPU）。</summary> |

#### `YamaEngine.Rendering.ImposterBakeRequest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:698`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Imposter 烘焙请求。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIMesh? SourceMesh` | 701 | summary>源 mesh。</summary> |
| `FoliageType Type` | 703 | summary>植被类型。</summary> |
| `ImposterBakeMode Mode = ImposterBakeMode.Octahedral` | 705 | summary>烘焙模式。</summary> |
| `int SliceCount = FoliageConstants.OctahedralSlices * FoliageConstants.OctahedralSlices` | 707 | summary>切片数（八面体 = OctahedralSlices^2）。</summary> |
| `int SliceResolution = 256` | 709 | summary>每切片分辨率。</summary> |
| `int FrameCount = 1` | 711 | summary>烘焙帧数（动画 impostor）。</summary> |
| `bool BakeNormal = true` | 713 | summary>是否烘焙法线。</summary> |
| `bool BakeDepth = true` | 715 | summary>是否烘焙深度。</summary> |
| `bool BakeColor = true` | 717 | summary>是否烘焙颜色。</summary> |
| `bool BakeORM = true` | 719 | summary>是否烘焙 ORM。</summary> |
| `bool BakeEmissive = false` | 721 | summary>是否烘焙发光。</summary> |

#### `YamaEngine.Rendering.ImposterBakeResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:725`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Imposter 烘焙结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? ColorAtlas` | 728 | summary>颜色 atlas。</summary> |
| `RHITexture? NormalAtlas` | 730 | summary>法线 atlas。</summary> |
| `RHITexture? DepthAtlas` | 732 | summary>深度 atlas。</summary> |
| `RHITexture? ORMAtlas` | 734 | summary>ORM atlas。</summary> |
| `int SliceCount` | 736 | summary>切片数。</summary> |
| `int SliceResolution` | 738 | summary>每切片分辨率。</summary> |
| `Vector3[] SliceDirections = Array.Empty<Vector3>()` | 740 | summary>切片方向（每个切片对应的视角方向）。</summary> |
| `RHIMesh? ImposterMesh` | 742 | summary>Imposter mesh（单 quad，UV 指向 atlas）。</summary> |
| `bool IsComplete` | 744 | summary>是否完成。</summary> |
| `int BakedSlices` | 746 | summary>已烘焙切片数。</summary> |

#### `YamaEngine.Rendering.ImposterBaker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:750`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Imposter 烘焙器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ImposterBakeRequest? CurrentRequest` | 761 | summary>当前烘焙任务。</summary> |
| `ImposterBakeResult Result` | 764 | summary>烘焙结果。</summary> |
| `ImposterBaker(RHIDevice device, FoliageRenderConfig config)` | 766 |  |
| `void BeginBake(ImposterBakeRequest request)` | 773 | summary>开始烘焙。</summary> |
| `bool BakeSlice()` | 847 | summary>烘焙一个切片（每帧调用，分摊到多帧）。</summary> |
| `void BakeProgressive(int maxSlicesPerFrame)` | 884 | summary>逐帧烘焙（分摊到多帧避免卡顿）。</summary> |
| `void BakeAll()` | 893 | summary>立即烘焙所有切片（阻塞）。</summary> |
| `static Vector3 ComputeImposterSampleDir(Vector3 cameraPos, Vector3 instancePos)` | 988 | summary>计算 impostor 采样方向（从相机到实例中心）。</summary> |
| `static Vector4 ComputeSliceUV(int sliceIndex, int slicesPerRow, int totalSlices)` | 994 | summary>计算 impostor atlas 上的 UV 偏移和缩放（找到最匹配的切片）。</summary> |
| `void Dispose()` | 1002 |  |

#### `YamaEngine.Rendering.FoliageTypeDesc`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:1019`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>单个植被类型描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 1022 | summary>类型 ID。</summary> |
| `FoliageType Type = FoliageType.BroadleafTree` | 1024 | summary>类型。</summary> |
| `string Name = "Tree"` | 1026 | summary>名称。</summary> |
| `RHIMesh? LOD0Mesh` | 1028 | summary>LOD0 mesh（最高细节）。</summary> |
| `RHIMesh? LOD1Mesh` | 1030 | summary>LOD1 mesh（简化）。</summary> |
| `RHIMesh? LOD2Mesh` | 1032 | summary>LOD2 mesh（billboard）。</summary> |
| `ImposterBakeResult? Imposter` | 1034 | summary>Imposter mesh + atlas。</summary> |
| `RHIMaterial? Material` | 1036 | summary>材质。</summary> |
| `Vector4 LODDistances = new(50, 150, 400, 1500)` | 1038 | summary>LOD 距离。</summary> |
| `Vector4 WindParams = new(0.3f, 0.8f, 0.4f, 0.15f)` | 1040 | summary>风力参数。</summary> |
| `Vector3 SSSColor = new(0.8f, 0.4f, 0.2f)` | 1042 | summary>SSS 颜色。</summary> |
| `float SSSStrength = 0.5f` | 1044 | summary>SSS 强度。</summary> |
| `float AlphaCutoff = 0.5f` | 1046 | summary>Alpha 阈值。</summary> |
| `float AlphaHashScale = 1.0f` | 1048 | summary>Alpha hash 缩放。</summary> |
| `float WPOStrength = 1.0f` | 1050 | summary>WPO 强度。</summary> |
| `bool DoubleSided = true` | 1052 | summary>是否双面。</summary> |
| `Vector4[] SeasonColors = new Vector4[4]` | 1054 | summary>季节颜色（春/夏/秋/冬）。</summary> |
| `Vector4[] SeasonTransitionColors = new Vector4[4]` | 1056 | summary>季节过渡颜色（秋冬之间的落叶色等）。</summary> |
| `int InstanceCount` | 1058 | summary>实例数。</summary> |
| `RHIBuffer? InstanceBuffer` | 1060 | summary>实例缓冲区。</summary> |
| `RHIBuffer?[] IndirectArgsBuffers = new RHIBuffer?[FoliageConstants.LODCount]` | 1062 | summary>Indirect draw args 缓冲区（每个 LOD 一个）。</summary> |
| `bool IsInitialized` | 1064 | summary>是否已初始化。</summary> |
| `void InitDefaultSeasonColors()` | 1067 | summary>初始化默认季节颜色。</summary> |
| `Vector4 GetSeasonColor(Season season, float transition)` | 1086 | summary>获取当前季节颜色。</summary> |
| `FoliageTypeParams ToGPUParams()` | 1096 | summary>转换为 GPU 参数。</summary> |

#### `YamaEngine.Rendering.FoliageCuller`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:1122`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被实例剔除器（CPU 端参考实现，实际用 GPU Compute）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FoliageCuller(FoliageRenderConfig config)` | 1126 |  |
| `void Cull(` | 1132 | summary>剔除不可见实例，输出每个 LOD 的可见实例列表。</summary> |
| `static FoliageLODLevel DetermineLOD(float dist, Vector4 lodDistances)` | 1200 |  |
| `static IndirectDrawArgs ComputeDrawArgs(RHIMesh mesh, int instanceCount)` | 1210 | summary>计算 indirect draw 参数。</summary> |

#### `YamaEngine.Rendering.SeasonSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:1228`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>季节系统（颜色变化、落叶、积雪）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Season CurrentSeason` | 1236 | summary>当前季节。</summary> |
| `Season TargetSeason` | 1239 | summary>目标季节。</summary> |
| `float TransitionProgress` | 1242 | summary>过渡进度（0~1）。</summary> |
| `void SetSeason(Season season, bool instant = false)` | 1245 | summary>设置季节（带过渡动画）。</summary> |
| `void Update(float dt)` | 1261 | summary>更新（每帧调用）。</summary> |
| `Vector4 GetSeasonTint(FoliageTypeDesc typeDesc)` | 1274 | summary>获取季节颜色乘数。</summary> |
| `float GetLeafFallIntensity()` | 1287 | summary>获取落叶强度（秋天最强）。</summary> |
| `float GetSnowIntensity()` | 1300 | summary>获取积雪强度（冬天最强）。</summary> |
| `Vector3 GetSnowColor()` | 1313 | summary>获取积雪颜色。</summary> |

#### `YamaEngine.Rendering.FoliageInteractionPoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:1326`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 1329 | summary>世界位置。</summary> |
| `float Radius` | 1331 | summary>影响半径。</summary> |
| `float Strength` | 1333 | summary>影响强度（0~1，1=完全压扁）。</summary> |
| `Vector3 Velocity` | 1335 | summary>速度（用于动态弯曲方向）。</summary> |
| `float Lifetime` | 1337 | summary>生命周期（秒，-1=永久）。</summary> |
| `float Age` | 1339 | summary>已存在时间。</summary> |
| `int Active` | 1341 | summary>是否激活。</summary> |

#### `YamaEngine.Rendering.FoliageInteractionSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:1345`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被交互系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxPoints` | 1355 | summary>最大交互点数。</summary> |
| `FoliageInteractionSystem(RHIDevice device, FoliageRenderConfig config)` | 1357 |  |
| `void Initialize()` | 1364 | summary>初始化。</summary> |
| `void AddPoint(Vector3 position, float radius, float strength, Vector3 velocity, float lifetime = -1)` | 1385 | summary>添加交互点。</summary> |
| `void Update(float dt)` | 1422 | summary>更新（每帧调用）。</summary> |
| `RHIBuffer? GetInteractionBuffer()` | 1457 | summary>获取交互缓冲区（GPU）。</summary> |
| `RHITexture? GetInteractionMap()` | 1460 | summary>获取交互贴图（GPU）。</summary> |
| `static Vector3 ComputeBendOffset(` | 1463 | summary>计算某个位置受交互影响的弯曲量（CPU 端参考实现）。</summary> |
| `void Dispose()` | 1497 |  |

#### `YamaEngine.Rendering.TreeRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:1518`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>树木渲染器（LOD 链 + impostor）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TreeRenderer(RHIDevice device, FoliageRenderConfig config)` | 1533 |  |
| `void Initialize()` | 1541 | summary>初始化。</summary> |
| `void RegisterType(FoliageTypeDesc typeDesc)` | 1645 | summary>注册植被类型。</summary> |
| `void BakeImposter(int typeId, ImposterBakeRequest request)` | 1655 | summary>烘焙 impostor。</summary> |
| `void UpdateImposterBaking()` | 1669 | summary>更新 impostor 烘焙进度。</summary> |
| `void Render(` | 1675 | summary>渲染所有树木。</summary> |
| `void Dispose()` | 1742 |  |

#### `YamaEngine.Rendering.LeafParticle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:1764`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 1766 |  |
| `Vector3 Velocity` | 1767 |  |
| `Vector3 Rotation` | 1768 |  |
| `Vector3 AngularVelocity` | 1769 |  |
| `float Size` | 1770 |  |
| `float Lifetime` | 1771 |  |
| `float Age` | 1772 |  |
| `uint Seed` | 1773 |  |
| `int Active` | 1774 |  |

#### `YamaEngine.Rendering.LeafFallSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:1778`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>落叶系统（季节相关）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxLeaves` | 1788 | summary>最大粒子数。</summary> |
| `int ActiveCount` | 1791 | summary>当前活动粒子数。</summary> |
| `LeafFallSystem(RHIDevice device, SeasonSystem season)` | 1793 |  |
| `void Initialize()` | 1800 | summary>初始化。</summary> |
| `void SpawnLeaves(Vector3 center, float radius, int count, Season season)` | 1820 | summary>生成落叶。</summary> |
| `void Update(float dt, Vector3 windDir, float windStrength)` | 1881 | summary>更新（每帧调用）。</summary> |
| `void Render(RHICommandList cmdList, Matrix4x4 viewProj)` | 1927 | summary>渲染落叶。</summary> |
| `void Dispose()` | 1933 |  |

#### `YamaEngine.Rendering.FoliageSSS`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:1948`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被次表面散射。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 ComputeTransmittance(` | 1958 | summary>计算树叶透光（简化版 SSS）。</summary> |
| `static float WrapLighting(float NdotL, float wrapFactor)` | 1978 |  |
| `static Vector3 ComputeTwoSidedLighting(` | 1984 | summary>计算双面光照。</summary> |

#### `YamaEngine.Rendering.FoliageAlphaTest`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2012`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被 Alpha 测试工具。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float AlphaHash(Vector2 uv, float scale)` | 2016 |  |
| `static float AlphaToCoverage(float alpha, float alphaCutoff, int sampleCount)` | 2033 |  |
| `static float SharpenAlphaAtMip(float alpha, int mipLevel, float sharpness)` | 2043 |  |

#### `YamaEngine.Rendering.FoliageShadowRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2059`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被阴影渲染器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FoliageShadowRenderer(RHIDevice device, FoliageRenderConfig config)` | 2067 |  |
| `void Initialize()` | 2074 | summary>初始化。</summary> |
| `void RenderToShadowMap(` | 2116 | summary>渲染植被到阴影图。</summary> |
| `void Dispose()` | 2135 |  |

#### `YamaEngine.Rendering.FoliageDistributionParams`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2150`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被分布参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinHeight = 0` | 2153 | summary>最小高度（米）。</summary> |
| `float MaxHeight = 1000` | 2155 | summary>最大高度（米）。</summary> |
| `float MinSlope = 0` | 2157 | summary>最小坡度（度）。</summary> |
| `float MaxSlope = 60` | 2159 | summary>最大坡度（度）。</summary> |
| `float BaseDensity = 0.01f` | 2161 | summary>基础密度（实例/平方米）。</summary> |
| `float DensityMapScale = 1.0f` | 2163 | summary>密度图缩放。</summary> |
| `float JitterRadius = 0.5f` | 2165 | summary>随机抖动半径（米）。</summary> |
| `float MinScale = 0.8f` | 2167 | summary>缩放下限。</summary> |
| `float MaxScale = 1.2f` | 2169 | summary>缩放上限。</summary> |
| `float ClusterStrength = 0.5f` | 2171 | summary>集群强度（0=均匀，1=强集群）。</summary> |
| `float ClusterRadius = 10.0f` | 2173 | summary>集群半径（米）。</summary> |

#### `YamaEngine.Rendering.FoliageDistributor`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2177`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被分布生成器（基于密度图 + 高度/坡度规则）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static FoliageInstance[] Generate(` | 2180 | summary>生成植被实例。</summary> |

#### `YamaEngine.Rendering.FoliageGI`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2276`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被全局光照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ProbeResolution` | 2285 | summary>GI 探针分辨率。</summary> |
| `FoliageGI(RHIDevice device, FoliageRenderConfig config)` | 2287 |  |
| `void Initialize()` | 2294 | summary>初始化。</summary> |
| `Vector3 ComputeDoubleSidedGI(` | 2315 | summary>计算双面 GI 贡献。</summary> |
| `void UpdateProbes(RHICommandList cmdList, RHITexture depthBuffer, RHITexture normalBuffer)` | 2327 | summary>更新 GI 探针（每帧或低频更新）。</summary> |
| `void Dispose()` | 2333 |  |

#### `YamaEngine.Rendering.FoliageRenderPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2348`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被渲染管线主入口。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float FrameTime` | 2364 | summary>帧时间。</summary> |
| `int VisibleInstanceCount` | 2367 | summary>可见实例数。</summary> |
| `FoliageRenderPipeline(RHIDevice device, FoliageRenderConfig? config = null)` | 2369 |  |
| `void Initialize()` | 2386 | summary>初始化所有子系统。</summary> |
| `void Update(float dt, Vector3 cameraPos, Vector3 cameraDir)` | 2397 | summary>更新（每帧调用）。</summary> |
| `void Render(` | 2423 | summary>渲染。</summary> |
| `void SetSeason(Season season, bool instant = false)` | 2454 | summary>设置季节。</summary> |
| `void AddInteractionPoint(Vector3 position, float radius, float strength, Vector3 velocity)` | 2460 | summary>添加交互点（角色踩踏）。</summary> |
| `void BakeImposter(int typeId, ImposterBakeRequest? request = null)` | 2467 | summary>烘焙某个类型的 impostor。</summary> |
| `void GenerateGrass(` | 2474 | summary>生成草地。</summary> |
| `void GenerateFoliage(` | 2484 | summary>生成植被分布。</summary> |
| `void Dispose()` | 2501 |  |

#### `YamaEngine.Rendering.FoliageShaders`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2520`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被着色器源码。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string GrassVS = @"` | 2523 | summary>草地顶点着色器（HLSL）。</summary> |

#### `YamaEngine.Rendering.FoliageInstance`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2524`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2549`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string GrassPS = @"` | 2611 | summary>草地像素着色器（HLSL）。</summary> |

#### `YamaEngine.Rendering.PSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2612`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string ImpostorVS = @"` | 2671 | summary>Impostor 顶点着色器（HLSL）。</summary> |

#### `YamaEngine.Rendering.FoliageInstance`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2672`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2691`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string ImpostorPS = @"` | 2748 | summary>Impostor 像素着色器（HLSL）。</summary> |

#### `YamaEngine.Rendering.PSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2749`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string WindFieldCS = @"` | 2776 | summary>风力 Compute Shader（更新风力场）。</summary> |
| `const string FoliageCullCS = @"` | 2824 | summary>实例剔除 Compute Shader。</summary> |

#### `YamaEngine.Rendering.FoliageInstance`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2825`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.IndirectDrawArgs`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2833`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.FoliageDebugVisualizer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2926`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被调试可视化。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FoliageDebugVisualizer(FoliageRenderPipeline pipeline)` | 2930 |  |
| `string GetDebugInfo()` | 2936 | summary>获取调试信息字符串。</summary> |
| `Dictionary<FoliageLODLevel, int> GetLODDistribution()` | 2947 | summary>获取 LOD 分布。</summary> |

#### `YamaEngine.Rendering.FoliageUtils`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:2965`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被工具方法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static (Vector3 min, Vector3 max) ComputeAABB(FoliageInstance instance, Vector3 meshHalfExtents)` | 2968 | summary>计算植被的 AABB。</summary> |
| `static Matrix4x4 ComputeWorldMatrix(FoliageInstance instance)` | 2977 | summary>计算植被的世界矩阵。</summary> |
| `static Matrix4x4 ComputeBillboardMatrix(Vector3 position, Vector3 cameraPos, float scale)` | 2985 | summary>计算 billboard 朝向相机的世界矩阵。</summary> |
| `static float ComputeFogFactor(float dist, float fogStart, float fogEnd)` | 3004 |  |
| `static float ComputeDistanceFade(float dist, float fadeStart, float fadeEnd)` | 3011 |  |

#### `YamaEngine.Rendering.FoliageTypeManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/FoliageRenderingSystem.cs:3022`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被类型管理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int RegisterType(FoliageType type, string name, RHIMesh? lod0Mesh = null)` | 3028 | summary>注册新类型。</summary> |
| `FoliageTypeDesc? GetType(int id)` | 3044 | summary>获取类型。</summary> |
| `IReadOnlyDictionary<int, FoliageTypeDesc> GetAllTypes()` | 3050 | summary>获取所有类型。</summary> |
| `bool RemoveType(int id)` | 3053 | summary>移除类型。</summary> |
| `void SetLODMesh(int typeId, int lod, RHIMesh mesh)` | 3059 | summary>设置 LOD mesh。</summary> |
| `void SetLODDistances(int typeId, float lod0To1, float lod1To2, float lod2To3, float lod3ToCull)` | 3071 | summary>设置 LOD 距离。</summary> |
| `int Count` | 3078 | summary>类型数量。</summary> |

### 源文件 `YamaEngine/Rendering/ForwardRenderer.cs`

该文件 898 行；下列 7 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.ForwardRendererSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ForwardRenderer.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>前向渲染器配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EnableMicroCluster = true` | 33 | summary>启用 MicroCluster 虚拟几何体。</summary> |
| `bool EnableProbeFieldGI = true` | 35 | summary>启用 ProbeField 全局光照。</summary> |
| `bool EnableTSR = true` | 37 | summary>启用 TSR 时序超分辨率。</summary> |
| `bool EnablePathTracing = false` | 39 | summary>启用路径追踪 (覆盖光栅化)。</summary> |
| `bool EnableCSM = true` | 41 | summary>启用级联阴影。</summary> |
| `int CascadeCount = 4` | 43 | summary>级联数量。</summary> |
| `int CascadeResolution = 2048` | 45 | summary>级联分辨率。</summary> |
| `float CascadeSplitExponent = 0.75f` | 47 | summary>级联分割方案指数。</summary> |
| `float ShadowFilterRadius = 2.0f` | 49 | summary>阴影过滤半径。</summary> |
| `bool EnableOIT = true` | 51 | summary>启用顺序无关透明 (OIT)。</summary> |
| `float ClusterResolutionScale = 1.0f` | 53 | summary>集群光照剔除分辨率倍率。</summary> |
| `int MaxLightsPerPixel = 64` | 55 | summary>最大每像素光源数。</summary> |
| `bool EnableAtmosphere = true` | 57 | summary>启用天空大气。</summary> |
| `bool EnableVolumetricFog = true` | 59 | summary>启用体积雾。</summary> |
| `float InternalResolutionScale = 1.0f` | 61 | summary>内部渲染分辨率比例 (TSR 时)。</summary> |

#### `YamaEngine.Rendering.ForwardCascadesCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ForwardRenderer.cs:66`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 CascadeViewProj0, CascadeViewProj1, CascadeViewProj2, CascadeViewProj3` | 69 | summary>每级级联的视图投影矩阵 (最多 4 级)。</summary> |
| `Vector4 CascadeDistances` | 71 | summary>级联分割距离。</summary> |
| `Vector4 CascadeScale, CascadeOffset` | 73 | summary>级联在图集中的缩放与偏移。</summary> |
| `float ShadowBias` | 75 | summary>阴影偏移。</summary> |
| `float NormalBias` | 76 |  |
| `float FilterRadius` | 77 |  |
| `int CascadeCount` | 78 |  |

#### `YamaEngine.Rendering.ForwardClusterCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ForwardRenderer.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 InvViewProj` | 85 |  |
| `Vector3 CameraPos` | 86 |  |
| `float NearZ` | 87 |  |
| `float FarZ` | 88 |  |
| `Vector3 GridDim;      // x, y, z 簇网格维度` | 89 |  |
| `float LogScale` | 90 |  |
| `float SliceScale` | 91 |  |
| `int MaxLightsPerCluster` | 92 |  |
| `int LightCount` | 93 |  |
| `float Pad0` | 94 |  |

#### `YamaEngine.Rendering.ForwardShadingCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ForwardRenderer.cs:99`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewMatrix` | 101 |  |
| `Matrix4x4 ProjMatrix` | 102 |  |
| `Matrix4x4 InvViewProj` | 103 |  |
| `Vector3 CameraPos` | 104 |  |
| `float Exposure` | 105 |  |
| `Vector2 InvResolution` | 106 |  |
| `int EnableProbeField` | 107 |  |
| `int EnableAtmosphere` | 108 |  |
| `Vector3 SkyLightColor` | 109 |  |
| `float SkyLightIntensity` | 110 |  |
| `Vector3 SunDirection` | 111 |  |
| `Vector3 SunColor` | 112 |  |
| `float SunIntensity` | 113 |  |
| `float Pad0` | 114 |  |

#### `YamaEngine.Rendering.ForwardPointLight`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ForwardRenderer.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 122 | summary>世界空间位置。</summary> |
| `float Radius` | 124 | summary>影响半径。</summary> |
| `Vector3 Color` | 126 | summary>光源颜色。</summary> |
| `float Intensity` | 128 | summary>强度。</summary> |
| `float Falloff` | 130 | summary>衰减指数。</summary> |
| `float CastShadow` | 132 | summary>是否投射阴影 (1=是)。</summary> |
| `uint LightID` | 134 | summary>光源 ID。</summary> |
| `float Padding` | 136 | summary>填充。</summary> |

#### `YamaEngine.Rendering.ForwardRenderResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ForwardRenderer.cs:140`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>前向渲染一帧的渲染结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? FinalColor` | 143 | summary>最终输出 (LDR, 后处理后)。</summary> |
| `RHITexture? SceneColor` | 145 | summary>HDR 场景颜色 (后处理前)。</summary> |
| `RHITexture? Depth` | 147 | summary>深度。</summary> |
| `RHITexture? MotionVectors` | 149 | summary>运动矢量。</summary> |
| `FrameStats Stats` | 151 | summary>本帧渲染统计。</summary> |

#### `YamaEngine.Rendering.ForwardRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ForwardRenderer.cs:157`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 前向渲染器主类。编排整个前向渲染管线的执行。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ForwardRendererSettings Settings` | 237 | summary>配置。</summary> |
| `MicroClusterRenderer? MicroCluster` | 239 | summary>MicroCluster 子系统。</summary> |
| `ProbeFieldGlobalIllumination? ProbeField` | 241 | summary>ProbeField GI 子系统。</summary> |
| `TemporalSuperResolution? TSR` | 243 | summary>TSR 子系统。</summary> |
| `PathTracer? PathTracer` | 245 | summary>路径追踪器。</summary> |
| `PostProcessingStack PostProcess` | 247 | summary>后处理栈。</summary> |
| `RHITexture? FinalOutput` | 249 | summary>最终输出。</summary> |
| `ForwardRenderer(RHIDevice device, ForwardRendererSettings? settings = null)` | 252 | summary>构造。</summary> |
| `void Initialize(int outputWidth, int outputHeight)` | 260 | summary>初始化渲染器与所有子系统。</summary> |
| `void Resize(int width, int height)` | 478 | summary>窗口尺寸变化时重建资源。</summary> |
| `ForwardRenderResult Render(RHICommandList cmdList, in Matrix4x4 view, in Matrix4x4 proj,` | 501 | summary> |
| `void RegisterMicroClusterMesh(MicroClusterMeshAsset asset, RHICommandList cmdList)` | 812 | summary>注册 MicroCluster 网格 (注册后重建页表与合并簇缓冲)。</summary> |
| `void SetLights(IReadOnlyList<ForwardPointLight> lights)` | 821 | summary>设置点光源列表 (覆盖)。</summary> |
| `void AddLight(in ForwardPointLight light)` | 829 | summary>添加单个点光源。</summary> |
| `void ClearLights()` | 832 | summary>清空全部点光源。</summary> |
| `int LightCount` | 835 | summary>当前光源数。</summary> |
| `void Dispose()` | 864 | summary>释放所有资源。</summary> |

### 源文件 `YamaEngine/Rendering/GPUDrivenPipeline.cs`

该文件 570 行；下列 8 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.GPUDrivenPipelineSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GPUDrivenPipeline.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GPU 驱动管线配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxInstances = 65536` | 29 | summary>最大实例数。</summary> |
| `int MaxVisibleInstances = 32768` | 31 | summary>最大可见实例数。</summary> |
| `int MaxVisibleClusters = 262144` | 33 | summary>最大可见簇数。</summary> |
| `bool EnableSoftwareRaster = true` | 35 | summary>启用软件光栅化 (子像素三角形)。</summary> |
| `bool EnableMeshShader = true` | 37 | summary>启用 Mesh Shader 硬件光栅。</summary> |
| `bool EnableHZBOcclusion = true` | 39 | summary>启用 HZB 遮挡剔除。</summary> |
| `bool EnableDrawCallMerging = true` | 41 | summary>启用 Draw Call 合并 (MegaDraw)。</summary> |
| `float ErrorThreshold = MicroClusterConstants.DefaultErrorThreshold` | 43 | summary>屏幕空间误差阈值。</summary> |

#### `YamaEngine.Rendering.InstanceCullCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GPUDrivenPipeline.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProjMatrix` | 50 |  |
| `Matrix4x4 PrevViewProjMatrix` | 51 |  |
| `Vector3 CameraPos` | 52 |  |
| `uint InstanceCount` | 53 |  |
| `Vector2 InvResolution` | 54 |  |
| `float LodDistanceScale` | 55 |  |
| `uint FrameIndex` | 56 |  |
| `uint Pad0` | 57 |  |
| `uint Pad1` | 58 |  |
| `uint Pad2` | 59 |  |

#### `YamaEngine.Rendering.ClusterCullCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GPUDrivenPipeline.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProjMatrix` | 66 |  |
| `Vector3 CameraPos` | 67 |  |
| `float ErrorThreshold` | 68 |  |
| `Vector2 InvResolution` | 69 |  |
| `uint TotalClusters` | 70 |  |
| `uint VisibleInstanceCount` | 71 |  |
| `float LodDistanceScale` | 72 |  |
| `uint FrameIndex` | 73 |  |
| `uint Pad0` | 74 |  |
| `uint Pad1` | 75 |  |

#### `YamaEngine.Rendering.DrawMergeCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GPUDrivenPipeline.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint VisibleClusterCount` | 82 |  |
| `uint MaxDrawCalls` | 83 |  |
| `uint Pad0` | 84 |  |
| `uint Pad1` | 85 |  |

#### `YamaEngine.Rendering.VisibilityGenCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GPUDrivenPipeline.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProjMatrix` | 92 |  |
| `Vector2 InvResolution` | 93 |  |
| `uint VisibleClusterCount` | 94 |  |
| `uint FrameIndex` | 95 |  |
| `uint Pad0` | 96 |  |
| `uint Pad1` | 97 |  |
| `uint Pad2` | 98 |  |
| `uint Pad3` | 99 |  |

#### `YamaEngine.Rendering.MegaDrawRecord`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GPUDrivenPipeline.cs:104`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint MaterialIndex` | 107 | summary>材质索引。</summary> |
| `uint ClusterCount` | 109 | summary>合并的簇数。</summary> |
| `uint ClusterListStart` | 111 | summary>簇列表起始偏移。</summary> |
| `uint IndirectArgsOffset` | 113 | summary>间接参数偏移。</summary> |

#### `YamaEngine.Rendering.GPUDrivenPipelineStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GPUDrivenPipeline.cs:117`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GPU 驱动管线统计信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint TotalInstances` | 120 | summary>总实例数。</summary> |
| `uint VisibleInstances` | 122 | summary>可见实例数。</summary> |
| `uint TotalClusters` | 124 | summary>总簇数。</summary> |
| `uint VisibleClusters` | 126 | summary>可见簇数。</summary> |
| `uint SoftwareRasterClusters` | 128 | summary>软件光栅簇数。</summary> |
| `uint HardwareRasterClusters` | 130 | summary>硬件光栅簇数。</summary> |
| `uint MergedDrawCalls` | 132 | summary>合并后的 Draw Call 数。</summary> |
| `float PipelineTimeMs` | 134 | summary>管线耗时 (毫秒)。</summary> |

#### `YamaEngine.Rendering.GPUDrivenPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GPUDrivenPipeline.cs:141`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / GPU 驱动渲染管线: 核心调度器。 / 编排实例剔除 -> 集群剔除 -> Draw 合并 -> 可见性缓冲生成 -> 属性解码的完整流程。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GPUScene GPUScene` | 162 | summary>GPU Scene。</summary> |
| `SoftwareRasterizer SoftwareRasterizer` | 164 | summary>软件光栅化器。</summary> |
| `MeshShaderPipeline MeshShaderPipeline` | 166 | summary>Mesh Shader 管线。</summary> |
| `HybridRasterStrategy RasterStrategy` | 168 | summary>混合光栅化策略。</summary> |
| `GPUDrivenPipelineStats Stats` | 170 | summary>统计信息。</summary> |
| `GPUDrivenPipelineSettings Settings` | 172 | summary>设置。</summary> |
| `void ExecuteOcclusionCulling(RHICommandList cmd, WorldRenderContext context)` | 175 | summary>执行 GPU 遮挡剔除（HZB / 软件光栅），供 <see cref="WorldRenderer"/> 每帧调用。</summary> |
| `RHIBuffer? MegaDrawBuffer` | 181 | summary>MegaDraw 缓冲。</summary> |
| `GPUDrivenPipeline(RHIDevice device, GPUDrivenPipelineSettings? settings = null)` | 184 | summary>构造 GPU 驱动管线。</summary> |
| `GPUDrivenPipeline(RHIDevice device, RenderGraph graph) : this(device, (GPUDrivenPipelineSettings?)null)` | 195 | summary>构造 GPU 驱动管线并关联渲染图。</summary> |
| `RenderGraph? RenderGraph` | 201 |  |
| `void SetSceneRenderer(SceneRendererReal sceneRenderer)` | 204 | summary>关联场景渲染器。</summary> |
| `void Initialize()` | 212 | summary>初始化所有子系统。</summary> |
| `void Resize(int width, int height)` | 303 | summary>根据屏幕尺寸重建资源。</summary> |
| `void CullInstances(RHICommandList cmdList, in Matrix4x4 viewProj, in Matrix4x4 prevViewProj,` | 317 | summary> |
| `void CullClusters(RHICommandList cmdList, in Matrix4x4 viewProj, Vector3 cameraPos, int width, int height)` | 362 | summary> |
| `void MergeDrawCalls(RHICommandList cmdList)` | 400 | summary> |
| `void GenerateVisibilityBuffer(RHICommandList cmdList, RHITexture visibilityTexture,` | 438 | summary> |
| `void DecodeVisibilityBuffer(RHICommandList cmdList, RHITexture visibilityTexture,` | 492 | summary> |
| `void RenderFrame(RHICommandList cmdList, in Matrix4x4 view, in Matrix4x4 proj,` | 526 | summary> |
| `void Dispose()` | 555 | summary>释放所有资源。</summary> |

### 源文件 `YamaEngine/Rendering/GPUScene.cs`

该文件 558 行；下列 7 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.GPUInstanceData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GPUScene.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 TransformRow0` | 29 | summary>世界变换矩阵的行 0 (X 基向量 + 平移 x)。</summary> |
| `Vector4 TransformRow1` | 31 | summary>世界变换矩阵的行 1 (Y 基向量 + 平移 y)。</summary> |
| `Vector4 TransformRow2` | 33 | summary>世界变换矩阵的行 2 (Z 基向量 + 平移 z)。</summary> |
| `Vector3 BoundsCenter` | 35 | summary>实例包围球中心 (世界空间)。</summary> |
| `float BoundsRadius` | 37 | summary>实例包围球半径。</summary> |
| `uint MeshIndex` | 39 | summary>所属网格资产索引 (GPU 端 mesh table 索引)。</summary> |
| `uint MaterialIndexBase` | 41 | summary>材质索引数组起始 (每个 mesh slot 一个)。</summary> |
| `uint LodLevel` | 43 | summary>当前 LOD 层级 (GPU 运行时更新)。</summary> |
| `uint Flags` | 45 | summary>实例自定义数据 (位掩码: cast shadow / visible / etc)。</summary> |
| `Vector3 PrevBoundsCenter` | 47 | summary>上一帧世界位置 (用于运动向量/时序重投影)。</summary> |
| `uint InstanceId` | 49 | summary>实例唯一 ID (用于 picking / 反馈)。</summary> |
| `Vector2 PrevScreenMin` | 51 | summary>上一帧屏幕包围盒 minXY (用于 HZB 增量更新区域)。</summary> |
| `Vector2 PrevScreenMax` | 53 | summary>上一帧屏幕包围盒 maxXY。</summary> |
| `bool IsVisible` | 56 | summary>实例是否可见 (Flags bit 0)。</summary> |
| `bool CastShadow` | 58 | summary>是否投射阴影 (Flags bit 1)。</summary> |
| `static GPUInstanceData FromTransform(Vector3 position, Quaternion rotation, Vector3 scale,` | 61 | summary>从位置/旋转/缩放构建三行变换矩阵。</summary> |

#### `YamaEngine.Rendering.DrawIndexedIndirectArgs`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GPUScene.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint IndexCountPerInstance` | 89 |  |
| `uint InstanceCount` | 90 |  |
| `uint StartIndexLocation` | 91 |  |
| `int BaseVertexLocation` | 92 |  |
| `uint StartInstanceLocation` | 93 |  |

#### `YamaEngine.Rendering.DispatchMeshIndirectArgs`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GPUScene.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint GroupCountX` | 100 |  |
| `uint GroupCountY` | 101 |  |
| `uint GroupCountZ` | 102 |  |

#### `YamaEngine.Rendering.ClusterDrawArgs`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GPUScene.cs:107`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint ClusterIndex` | 109 |  |
| `uint MeshId` | 110 |  |
| `uint TriangleCount` | 111 |  |
| `uint Pad` | 112 |  |

#### `YamaEngine.Rendering.VisibilityFeedback`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GPUScene.cs:117`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint RequestedPageId` | 120 | summary>请求加载的 Page ID。</summary> |
| `uint RequestedProbeId` | 122 | summary>请求更新探针的线性索引。</summary> |
| `uint LodFeedbackInstanceId` | 124 | summary>实例的运行时 LOD 选择结果。</summary> |
| `uint LodFeedbackLevel` | 126 | summary>该实例实际使用的 LOD 层级。</summary> |

#### `YamaEngine.Rendering.HZBConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GPUScene.cs:131`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvResolution` | 133 |  |
| `uint MipCount` | 134 |  |
| `uint Pad0` | 135 |  |
| `Vector2 InputInvResolution` | 136 |  |
| `float Pad1` | 137 |  |
| `float Pad2` | 138 |  |

#### `YamaEngine.Rendering.GPUScene`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GPUScene.cs:145`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / GPU Scene: 管理全部 GPU 驱动数据结构的容器。 / 负责实例缓冲的增量上传、裁剪结果缓冲分配、HZB 生成与反馈缓冲回读。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxInstances` | 184 | summary>最大实例数。</summary> |
| `uint ActiveInstanceCount` | 186 | summary>当前活跃实例数。</summary> |
| `RHIBuffer? InstanceBuffer` | 188 | summary>实例数据缓冲 (StructuredBuffer, GPU 端读取)。</summary> |
| `RHIBuffer? VisibleInstanceBuffer` | 190 | summary>可见实例列表 (UAV, 剔除 CS 写入)。</summary> |
| `RHIBuffer? VisibleClusterBuffer` | 192 | summary>可见 Cluster 列表 (UAV)。</summary> |
| `RHIBuffer? MeshShaderIndirectArgs` | 194 | summary>Mesh Shader 间接分发参数缓冲。</summary> |
| `RHIBuffer? DrawIndexedIndirectArgs` | 196 | summary>DrawIndexedIndirect 参数缓冲。</summary> |
| `RHIBuffer? CullCounterBuffer` | 198 | summary>裁剪计数缓冲 (可见实例/簇数量, 原子累加)。</summary> |
| `RHITexture? HZBTexture` | 200 | summary>HZB 纹理 (遮挡剔除用)。</summary> |
| `int HZBMipCount` | 202 | summary>HZB mip 层数。</summary> |
| `RHIBuffer? FeedbackBuffer` | 204 | summary>反馈缓冲 (UAV, GPU 写入)。</summary> |
| `GPUScene(RHIDevice device, int maxInstances = 65536,` | 211 | summary>构造 GPU Scene。</summary> |
| `void Initialize()` | 222 | summary>分配所有 GPU 缓冲资源。</summary> |
| `uint AddOrUpdateInstance(in GPUInstanceData instance)` | 333 | summary>添加或更新一个实例 (标记为脏, 下次 Upload 时上传)。</summary> |
| `void MarkDirty(uint instanceIndex)` | 356 | summary>标记实例为脏 (下次 Upload 重新上传)。</summary> |
| `void RemoveInstance(uint instanceId)` | 359 | summary>移除实例 (标记为不可见, 不立即压缩数组)。</summary> |
| `void UploadDirtyInstances(RHICommandList cmdList)` | 378 | summary> |
| `void ResetCullCounters(RHICommandList cmdList)` | 411 | summary>重置裁剪计数缓冲 (每帧剔除前调用)。</summary> |
| `void ResizeHZB(int width, int height)` | 423 | summary>根据深度缓冲分辨率重建 HZB 纹理。</summary> |
| `void BuildHZB(RHICommandList cmdList, RHITexture depthSource)` | 455 | summary> |
| `void RequestFeedbackReadback(RHICommandList cmdList, RHICommandQueue queue)` | 492 | summary>请求将反馈缓冲复制到回读堆 (异步, 下一帧可读取)。</summary> |
| `VisibilityFeedback[]? TryReadFeedback()` | 508 | summary> |
| `void ProcessFeedback(` | 519 | summary>处理反馈: 解析 Page 加载请求与 Probe 更新请求。</summary> |
| `ReadOnlySpan<GPUInstanceData> GetCpuInstances()` | 536 | summary>获取实例数据的 CPU 侧副本 (用于查询)。</summary> |
| `void Dispose()` | 539 | summary>释放所有 GPU 资源。</summary> |

### 源文件 `YamaEngine/Rendering/GeometryBufferGenerator.cs`

该文件 927 行；下列 17 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `System.Text`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.GeometryBufferChannel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GeometryBuffer 通道枚举（和 RT 索引对应）。</summary>

#### `YamaEngine.Rendering.ShadingModel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:45`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>着色模型类型，存在 GeometryBuffer RT2.A 通道。</summary>

#### `YamaEngine.Rendering.GeometryBufferMaterialFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:63`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.GeometryBufferFormats`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GeometryBuffer 各通道的格式配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const RHIFormat Albedo = RHIFormat.R8G8B8A8_UNorm` | 79 |  |
| `const RHIFormat Normal = RHIFormat.R10G10B10A2_UNorm` | 80 |  |
| `const RHIFormat PBR = RHIFormat.R8G8B8A8_UNorm` | 81 |  |
| `const RHIFormat WorldPos = RHIFormat.R16G16B16A16_Float` | 82 |  |
| `const RHIFormat Emissive = RHIFormat.R11G11B10_Float` | 83 |  |
| `const RHIFormat MotionVector = RHIFormat.R16G16B16A16_Float` | 84 |  |
| `const RHIFormat Tangent = RHIFormat.R10G10B10A2_UNorm` | 85 |  |
| `const RHIFormat MaterialData = RHIFormat.R8G8B8A8_UNorm` | 86 |  |
| `const int MaxTargets = 8` | 87 |  |
| `static readonly RHIFormat[] AllFormats =` | 89 |  |
| `static RHIFormat GetFormat(GeometryBufferChannel ch)` | 94 |  |
| `static string GetName(GeometryBufferChannel ch)` | 107 |  |
| `static ulong EstimateSizeBytes(int width, int height, int enabledChannels)` | 120 |  |

#### `YamaEngine.Rendering.GeometryBufferPixel`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:137`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 Albedo` | 139 |  |
| `Vector4 Normal` | 140 |  |
| `Vector4 PBR` | 141 |  |
| `Vector4 WorldPos` | 142 |  |
| `Vector4 Emissive` | 143 |  |
| `Vector4 MotionVector` | 144 |  |
| `Vector4 Tangent` | 145 |  |
| `Vector4 MaterialData` | 146 |  |
| `Vector3 DecodedNormal` | 147 |  |
| `float Roughness` | 148 |  |
| `float Metalness` | 149 |  |
| `float AO` | 150 |  |
| `ShadingModel ShadingModelType` | 151 |  |
| `bool IsValid` | 152 |  |

#### `YamaEngine.Rendering.GeometryBufferGenCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:157`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProj` | 159 |  |
| `Matrix4x4 PrevViewProj` | 160 |  |
| `Matrix4x4 InvViewProj` | 161 |  |
| `Vector3 CameraPos` | 162 |  |
| `float EnableChannelsMask` | 163 |  |
| `int OutputWidth` | 164 |  |
| `int OutputHeight` | 165 |  |
| `float NormalEncodeMethod` | 166 |  |
| `float RoughnessBias` | 167 |  |
| `float RoughnessScale` | 168 |  |
| `float MetallicBias` | 169 |  |
| `float MetallicScale` | 170 |  |
| `Vector3 Padding` | 171 |  |
| `int EncodeMotionVectors` | 172 |  |

#### `YamaEngine.Rendering.GeometryBufferObjectCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:177`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 World` | 179 |  |
| `Matrix4x4 InvWorld` | 180 |  |
| `Matrix4x4 WorldViewProj` | 181 |  |
| `Matrix4x4 PrevWorldViewProj` | 182 |  |
| `uint ObjectId` | 183 |  |
| `uint MaterialId` | 184 |  |
| `byte ShadingModelByte` | 185 |  |
| `byte MaterialFlagsByte` | 186 |  |
| `ushort Padding` | 187 |  |

#### `YamaEngine.Rendering.NormalEncodeMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:195`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>法线编码方法。</summary>

#### `YamaEngine.Rendering.NormalCodec`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:203`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>法线编解码工具类。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector2 EncodeOctahedral(Vector3 normal)` | 206 | summary>Octahedral 编码：把单位法线压缩到 2 个通道。</summary> |
| `static Vector3 DecodeOctahedral(Vector2 enc)` | 227 | summary>Octahedral 解码。</summary> |
| `static Vector2 EncodeSphereMap(Vector3 normal)` | 238 | summary>SphereMap 编码。</summary> |
| `static Vector3 DecodeSphereMap(Vector2 enc)` | 245 | summary>SphereMap 解码。</summary> |
| `static Vector2 EncodeTwoChannel(Vector3 normal)` | 254 | summary>TwoChannel 编码（最简单，只存 XY，Z 从符号重建）。</summary> |
| `static Vector3 DecodeTwoChannel(Vector2 enc, float zSign = 1.0f)` | 260 | summary>TwoChannel 解码。</summary> |

#### `YamaEngine.Rendering.GeometryBufferConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:274`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GeometryBuffer 生成器配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `byte EnabledChannelsMask = 0xFF; // 默认全部启用` | 277 | summary>启用的通道掩码（bit 0-7）。</summary> |
| `NormalEncodeMethod NormalEncode = NormalEncodeMethod.Octahedral` | 280 | summary>法线编码方法。</summary> |
| `bool WriteWorldPosition = true` | 283 | summary>写入世界坐标（调试用，生产环境通常关掉）。</summary> |
| `bool WriteMotionVectors = true` | 286 | summary>写入运动矢量。</summary> |
| `bool WriteEmissive = true` | 289 | summary>写入 Emissive。</summary> |
| `bool WriteTangent = false` | 292 | summary>写入 Tangent（用于各向异性材质）。</summary> |
| `bool WriteMaterialData = false` | 295 | summary>写入额外材质数据。</summary> |
| `float RoughnessBias = 0.0f` | 298 | summary>Roughness 偏移。</summary> |
| `float RoughnessScale = 1.0f` | 301 | summary>Roughness 缩放。</summary> |
| `float MetallicBias = 0.0f` | 304 | summary>Metalness 偏移。</summary> |
| `float MetallicScale = 1.0f` | 307 | summary>Metalness 缩放。</summary> |
| `GeometryBufferDebugMode DebugMode = GeometryBufferDebugMode.None` | 310 | summary>Debug 可视化模式。</summary> |
| `static GeometryBufferConfig Minimal` | 313 | summary>生成最小 GeometryBuffer 配置（只 3 个目标）。</summary> |
| `static GeometryBufferConfig Standard` | 324 | summary>生成标准 GeometryBuffer 配置（5 个目标）。</summary> |
| `static GeometryBufferConfig Full` | 335 | summary>生成完整 GeometryBuffer 配置（全部 8 个目标）。</summary> |

#### `YamaEngine.Rendering.GeometryBufferDebugMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:347`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GeometryBuffer Debug 可视化模式。</summary>

#### `YamaEngine.Rendering.GeometryBufferResources`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:369`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>一组 GeometryBuffer 渲染目标资源。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture DepthTarget` | 378 |  |
| `int Width` | 379 |  |
| `int Height` | 380 |  |
| `int ActiveTargetCount` | 381 |  |
| `RHITexture this[int index]` | 384 | summary>按通道索引获取渲染目标。</summary> |
| `RHITexture GetTarget(GeometryBufferChannel ch)` | 387 | summary>按枚举获取渲染目标。</summary> |
| `RHITexture[] GetActiveTargets()` | 390 | summary>获取启用的渲染目标数组（不含 null）。</summary> |
| `RHIFormat[] GetActiveFormats()` | 402 | summary>获取启用的渲染目标格式。</summary> |
| `GeometryBufferResources(RHIDevice device, GeometryBufferConfig config)` | 413 |  |
| `void Create(int width, int height)` | 420 | summary>创建/重建所有 GeometryBuffer 纹理。</summary> |
| `void Clear(RHICommandList cmd)` | 452 | summary>清除所有 GeometryBuffer。</summary> |
| `ulong EstimateMemoryBytes()` | 464 | summary>估算总显存占用。</summary> |
| `void Dispose()` | 478 |  |

#### `YamaEngine.Rendering.GeometryBufferPipelineCache`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:491`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GeometryBuffer Pipeline 变体（根据启用的通道组合缓存不同的 PSO）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GeometryBufferPipelineCache(RHIDevice device)` | 499 |  |
| `RHIPipeline GetPipeline(byte channelMask, RHIFormat[] activeFormats, RHIFormat depthFormat,` | 507 | summary>根据通道掩码获取或创建对应的 pipeline。</summary> |
| `RHIPipeline GetSkinnedPipeline(byte channelMask, RHIFormat[] activeFormats, RHIFormat depthFormat)` | 536 | summary>获取 Skinned Mesh 的 GeometryBuffer pipeline。</summary> |
| `void ClearCache()` | 543 | summary>清除所有缓存的 pipeline。</summary> |
| `int CachedCount` | 550 |  |

#### `YamaEngine.Rendering.GeometryBufferStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:558`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GeometryBuffer 生成统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int DrawCallCount` | 560 |  |
| `int TriangleCount` | 561 |  |
| `int ActiveTargets` | 562 |  |
| `double GenerateTimeMs` | 563 |  |
| `double ClearTimeMs` | 564 |  |
| `ulong MemoryBytes` | 565 |  |
| `int SkinnedMeshCount` | 566 |  |
| `int StaticMeshCount` | 567 |  |
| `int TwoSidedCount` | 568 |  |
| `int AlphaTestCount` | 569 |  |

#### `YamaEngine.Rendering.GeometryBufferGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:576`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / yama GeometryBuffer 生成器。 / 支持 MRT 8 目标的延迟渲染 GeometryBuffer 填充。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GeometryBufferResources Resources` | 587 | summary>GeometryBuffer 资源集。</summary> |
| `GeometryBufferConfig Config` | 588 |  |
| `GeometryBufferStats LastStats` | 589 |  |
| `GeometryBufferGenerator(RHIDevice device, GeometryBufferConfig? config = null)` | 591 |  |
| `void Resize(int width, int height)` | 603 | summary>初始化/调整 GeometryBuffer 尺寸。</summary> |
| `void Generate(RHICommandList cmd, Matrix4x4 viewProj, Matrix4x4 prevViewProj,` | 609 | summary>填充 GeometryBuffer。</summary> |
| `void DebugVisualize(RHICommandList cmd, GeometryBufferDebugMode mode, RHITexture output)` | 778 | summary>生成 Debug 可视化的颜色到目标纹理。</summary> |
| `string GetStatsString()` | 808 | summary>获取 GeometryBuffer 统计信息。</summary> |
| `void Dispose()` | 816 |  |

#### `YamaEngine.Rendering.GeometryBufferReader`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:832`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GeometryBuffer CPU 端读取器（用于编辑器 pick、debug 等）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GeometryBufferReader(RHIDevice device)` | 839 |  |
| `void Init(int width, int height, int channels)` | 846 | summary>初始化读取缓冲区大小。</summary> |
| `void ReadBack(RHICommandList cmd, GeometryBufferResources resources)` | 855 | summary>从 GPU 读取 GeometryBuffer 数据（注意：会 stall GPU！）。</summary> |
| `unsafe GeometryBufferPixel ReadPixel(int x, int y)` | 869 | summary>读取指定像素的 GeometryBuffer 数据。</summary> |

#### `YamaEngine.Rendering.GeometryBufferCompression`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/GeometryBufferGenerator.cs:901`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GeometryBuffer 压缩（把全精度 GeometryBuffer 压缩后存到磁盘或传输）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void CompressAlbedo(RHITexture source, RHITexture dest)` | 904 | summary>压缩 Albedo 通道（BC7 压缩，约 4:1）。</summary> |
| `static void CompressNormals(RHITexture source, RHITexture dest)` | 911 | summary>压缩 Normal 通道（BC6H，适合 HDR 法线）。</summary> |
| `static ulong EstimateCompressedSize(int width, int height, int channels)` | 917 | summary>估算压缩后的数据量。</summary> |

### 源文件 `YamaEngine/Rendering/GlobalIlluminationProbe.cs`

该文件 1255 行；下列 16 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.ECS`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.SHOrder`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>球谐阶数。</summary>

#### `YamaEngine.Rendering.SphericalHarmonics`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 球谐函数(Spherical Harmonics)工具: 提供 SH 基函数求值、Cubemap 投影、 / 方向辐照度重建与三阶/二阶切换。SH9 共 9 个系数，每系数 RGB 三通道。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int SH9Count = 9` | 58 | summary>SH9 系数数量。</summary> |
| `const int SH4Count = 4` | 60 | summary>SH4 系数数量。</summary> |
| `static float[] EvaluateSH9(Vector3 dir)` | 66 | summary> |
| `static float[] EvaluateSH4(Vector3 dir)` | 84 | summary>评估二阶 SH 基函数(前 4 个)。</summary> |
| `static void Project(Span<float> sh, Vector3 dir, Vector3 radiance, SHOrder order)` | 103 | summary> |
| `static Vector3 EvaluateIrradiance(ReadOnlySpan<float> sh, Vector3 normal, SHOrder order)` | 119 | summary> |
| `static void Normalize(Span<float> sh, int sampleCount, SHOrder order)` | 141 | summary>归一化 SH 系数(除以样本数)。</summary> |

#### `YamaEngine.Rendering.GIProbe`

- 类别：`public unsafe struct`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:157`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `fixed float SH[27]` | 160 | summary>SH 系数(SH9: 27 float; SH4: 12 float, 这里固定用 27 容量)。</summary> |
| `Vector3 Position` | 162 | summary>探针世界位置。</summary> |
| `float Range` | 164 | summary>影响半径(超出则无贡献)。</summary> |
| `Vector3 SelfOffset` | 166 | summary>自身偏移(沿法线方向偏移采样点)。</summary> |
| `float MeanDepth` | 168 | summary>平均深度(用于视差校正与遮挡判断)。</summary> |
| `int IsActive` | 170 | summary>是否已烘焙/激活。</summary> |
| `float LastUpdateTime` | 172 | summary>上次更新时间戳(用于增量烘焙调度)。</summary> |
| `float BakePriority` | 174 | summary>烘焙优先级(数值越大越优先)。</summary> |
| `uint AccumulatedSamples` | 176 | summary>累积采样数(时间平滑用)。</summary> |
| `void Accumulate(Vector3 dir, Vector3 radiance, SHOrder order)` | 179 | summary>累加一个辐照度样本到 SH 系数。</summary> |
| `Vector3 QueryIrradiance(Vector3 normal, SHOrder order)` | 194 | summary>查询某方向的漫反射辐照度。</summary> |
| `void NormalizeSH(SHOrder order)` | 207 | summary>归一化 SH 系数。</summary> |

#### `YamaEngine.Rendering.ProbeGrid`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:225`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 探针网格: 三维均匀分布的 GI 探针集合。 / 支持几何密集区域自适应加密(在三角形密集的体素增加探针)与探针剔除

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Resolution` | 232 | summary>网格分辨率(每轴探针数)。</summary> |
| `Vector3 Extent` | 234 | summary>世界范围(半尺寸)。</summary> |
| `Vector3 Origin` | 236 | summary>网格原点(中心)。</summary> |
| `SHOrder Order` | 238 | summary>SH 阶数。</summary> |
| `int ProbeCount` | 240 | summary>探针总数。</summary> |
| `ProbeGrid(Vector3 resolution, Vector3 extent, SHOrder order = SHOrder.Order3)` | 243 | summary>构造均匀探针网格。</summary> |
| `void AdaptToDensity(int[,,] densityMap, int threshold)` | 282 | summary> |
| `void CullEmbeddedProbes(Func<Vector3, bool> isInsideSolid)` | 301 | summary> |
| `void Initialize(RHIDevice device)` | 319 | summary>分配 GPU 结构化缓冲。</summary> |
| `ref GIProbe GetProbe(int index)` | 332 | summary>获取探针(索引)。</summary> |
| `IReadOnlyList<int> ActiveProbeIndices` | 335 | summary>获取所有活跃探针索引。</summary> |
| `Vector3 SampleIrradianceTrilinear(Vector3 worldPos, Vector3 normal)` | 340 | summary> |
| `void Dispose()` | 374 | summary>释放。</summary> |

#### `YamaEngine.Rendering.ProbeVolume`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:386`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 探针体积: 管理一个世界区域内所有探针网格的生命周期。 / 一个场景可包含多个探针体积(如室内/室外分别配置不同密度)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 389 | summary>体积唯一 Id。</summary> |
| `string Name` | 391 | summary>体积名称。</summary> |
| `Vector3 Center` | 393 | summary>世界边界(中心 + 半尺寸)。</summary> |
| `Vector3 HalfExtents` | 395 | summary>半尺寸。</summary> |
| `ProbeGrid? Grid` | 397 | summary>包含的探针网格。</summary> |
| `bool IsActive` | 399 | summary>是否激活(运行时)。</summary> |
| `float Priority` | 401 | summary>优先级(多个体积重叠时)。</summary> |
| `ProbeVolume(Vector3 center, Vector3 halfExtents, Vector3 gridResolution,` | 404 | summary>构造探针体积。</summary> |
| `void Initialize(RHIDevice device)` | 413 | summary>初始化 GPU 资源。</summary> |
| `bool Contains(Vector3 p)` | 416 | summary>点是否在体积内。</summary> |
| `void Dispose()` | 423 | summary>释放。</summary> |

#### `YamaEngine.Rendering.IrradianceVolume`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:435`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 辐照度体积: 将探针网格的 SH 系数烘焙到 3D 纹理，供着色器三线性采样。 / 每个体素存储 SH9 的若干系数(RGBA 打包)。支持视差校正(Parallax Correction):

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3i Resolution` | 445 | summary>3D 纹理分辨率(每轴体素数)。</summary> |
| `Vector3 Extent` | 447 | summary>世界范围(半尺寸)。</summary> |
| `Vector3 Origin` | 449 | summary>原点。</summary> |
| `SHOrder Order` | 451 | summary>SH 阶数。</summary> |
| `IrradianceVolume(RHIDevice device, Vector3i resolution, Vector3 extent, SHOrder order = SHOrder.Order3)` | 454 | summary>构造辐照度体积。</summary> |
| `void Initialize()` | 463 | summary>分配 3D 纹理资源。</summary> |
| `Vector3 SampleIrradiance(Vector3 worldPos, Vector3 normal)` | 487 | summary> |
| `Vector3 ParallaxCorrect(Vector3 reflectDir, Vector3 viewPos)` | 500 | summary> |
| `void Dispose()` | 523 | summary>释放。</summary> |

#### `YamaEngine.Rendering.Vector3i`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:534`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>三维整数向量(用于 3D 纹理分辨率)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int X, Y, Z` | 536 |  |
| `Vector3i(int x, int y, int z)` | 537 |  |
| `static implicit operator Vector3i((int, int, int) v)` | 538 |  |

#### `YamaEngine.Rendering.ProbeBaker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:545`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 探针烘焙器: 为每个探针渲染 Cubemap(6 面)，将 Cubemap 投影到 SH 系数， / 支持增量烘焙(每帧烘焙少量探针，分摊到多帧)与优先级调度(变化区域优先)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ProbesPerFrame` | 554 | summary>每帧烘焙预算(探针数)。</summary> |
| `int CubemapResolution` | 556 | summary>Cubemap 分辨率。</summary> |
| `ProbeBaker(RHIDevice device)` | 561 | summary>构造。</summary> |
| `void Initialize()` | 567 | summary>初始化 Cubemap 与投影管线。</summary> |
| `void EnqueueBake(int probeIndex, float priority = 0.0f)` | 597 | summary> |
| `void BakeIncremental(RHICommandList cmdList, ProbeGrid grid, Matrix4x4[] viewMatrices)` | 614 | summary> |
| `void MarkDirtyRegion(ProbeGrid grid, Vector3 regionCenter, float regionRadius)` | 666 | summary> |
| `void Dispose()` | 682 | summary>释放。</summary> |

#### `YamaEngine.Rendering.DynamicGIProbe`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:696`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 动态 GI 探针: 运行时更新的探针，支持动态场景。 / 基于渲染帧的反馈(如 GeometryBuffer/光照缓冲)更新探针辐照度，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float TemporalAlpha` | 703 | summary>时间累积 alpha(历史权重, 越大越平滑但响应越慢)。</summary> |
| `int ProbesPerFrame` | 705 | summary>每帧更新的探针数。</summary> |
| `bool Enabled` | 707 | summary>是否启用。</summary> |
| `DynamicGIProbe(RHIDevice device)` | 710 | summary>构造。</summary> |
| `void Initialize()` | 716 | summary>初始化。</summary> |
| `void Update(RHICommandList cmdList, ProbeGrid grid, RHITexture sceneColor, RHITexture sceneDepth, float deltaTime)` | 733 | summary> |
| `void Dispose()` | 750 | summary>释放。</summary> |

#### `YamaEngine.Rendering.ReflectionProbeMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:759`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>反射探针更新模式。</summary>

#### `YamaEngine.Rendering.ReflectionProbe`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:774`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 反射探针: 存储 Cubemap 用于镜面反射。与 GI 探针(低频漫反射)区分， / 反射探针保留高频方向信息(Cubemap)，适合镜面/金属材质。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 777 | summary>唯一 Id。</summary> |
| `string Name` | 779 | summary>名称。</summary> |
| `Vector3 Position` | 781 | summary>世界位置。</summary> |
| `float Range` | 783 | summary>影响半径。</summary> |
| `ReflectionProbeMode Mode` | 785 | summary>更新模式。</summary> |
| `float UpdateInterval` | 787 | summary>间隔更新周期(秒, Interval 模式)。</summary> |
| `int Resolution` | 789 | summary>Cubemap 分辨率。</summary> |
| `bool EnableParallaxCorrection` | 791 | summary>是否启用视差校正。</summary> |
| `Vector3 ParallaxHalfExtents` | 793 | summary>视差校正 AABB(局部空间)。</summary> |
| `Vector3 ParallaxOffset` | 795 | summary>视差校正原点偏移。</summary> |
| `float Priority` | 797 | summary>优先级(重叠时数值大的优先)。</summary> |
| `float LastUpdateTime` | 799 | summary>上次更新时间。</summary> |
| `RHITexture? Cubemap` | 801 | summary>当前 Cubemap 纹理。</summary> |
| `RHITexture? PreviousCubemap` | 803 | summary>前一帧 Cubemap(混合用)。</summary> |
| `float BlendWeight` | 805 | summary>混合权重(0=Previous, 1=Current)。</summary> |
| `ReflectionProbe(RHIDevice device)` | 810 | summary>构造。</summary> |
| `void Initialize()` | 816 | summary>分配 Cubemap 资源。</summary> |
| `void Update(RHICommandList cmdList, float currentTime, Action<int, RHITexture> renderCallback)` | 836 | summary> |
| `void AdvanceBlend(float deltaTime, float blendSpeed = 4.0f)` | 862 | summary>推进混合权重(用于平滑过渡)。</summary> |
| `void Dispose()` | 868 | summary>释放。</summary> |

#### `YamaEngine.Rendering.ProbeBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:877`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>探针混合模式。</summary>

#### `YamaEngine.Rendering.ProbeBlending`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:892`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 探针混合系统: 管理多个探针(GI/反射)的混合，避免穿墙问题。 / 探针权重图(Weight Map)记录墙体两侧探针的不可见性，确保混合时不会

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProbeBlendMode Mode` | 895 | summary>混合模式。</summary> |
| `int MaxBlendProbes` | 897 | summary>权重混合的最大探针数。</summary> |
| `float WallAttenuation` | 899 | summary>穿墙衰减(探针权重在墙体两侧的衰减)。</summary> |
| `void SetProbeVisibility(Guid probeA, Guid probeB, float visibility)` | 908 | summary> |
| `float GetProbeVisibility(Guid probeA, Guid probeB)` | 915 | summary>获取两个探针间的可见性。</summary> |
| `List<(Guid id, float weight)> ComputeBlendWeights(` | 927 | summary> |
| `Vector3 BlendReflections(IReadOnlyList<(ReflectionProbe probe, float weight)> contributions,` | 981 | summary> |

#### `YamaEngine.Rendering.GIProbeVolumeComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:1031`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / GI 探针体积组件(ECS): 声明场景中一个 GI 探针体积。 / 挂载到实体上，由系统读取配置创建对应的 ProbeVolume。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Center` | 1034 | summary>体积中心(可由 Transform 同步)。</summary> |
| `Vector3 HalfExtents` | 1036 | summary>半尺寸。</summary> |
| `Vector3 GridResolution` | 1038 | summary>网格分辨率(每轴探针数)。</summary> |
| `int SHOrder` | 1040 | summary>SH 阶数。</summary> |
| `bool Enabled` | 1042 | summary>是否启用。</summary> |
| `float Priority` | 1044 | summary>优先级。</summary> |

#### `YamaEngine.Rendering.ReflectionProbeComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:1050`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 反射探针组件(ECS): 声明场景中一个反射探针。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 1053 | summary>位置(可由 Transform 同步)。</summary> |
| `float Range` | 1055 | summary>影响半径。</summary> |
| `ReflectionProbeMode Mode` | 1057 | summary>更新模式。</summary> |
| `float UpdateInterval` | 1059 | summary>更新间隔(秒)。</summary> |
| `int Resolution` | 1061 | summary>Cubemap 分辨率。</summary> |
| `bool EnableParallaxCorrection` | 1063 | summary>启用视差校正。</summary> |
| `Vector3 ParallaxHalfExtents` | 1065 | summary>视差校正半尺寸。</summary> |
| `float Priority` | 1067 | summary>优先级。</summary> |
| `bool Enabled` | 1069 | summary>是否启用。</summary> |

#### `YamaEngine.Rendering.GlobalIlluminationProbeSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GlobalIlluminationProbe.cs:1077`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 全局光照探针系统: 统筹管理所有 GI 探针体积、反射探针、烘焙与动态更新。 / 作为 ProbeFieldGlobalIllumination 的补充层，提供稳定的低频环境光。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProbeBaker Baker` | 1088 | summary>烘焙器。</summary> |
| `DynamicGIProbe DynamicGI` | 1090 | summary>动态 GI。</summary> |
| `ProbeBlending Blending` | 1092 | summary>混合系统。</summary> |
| `IrradianceVolume? IrradianceVolume` | 1094 | summary>辐照度体积。</summary> |
| `int GIVolumeCount` | 1096 | summary>GI 体积数量。</summary> |
| `int ReflectionProbeCount` | 1098 | summary>反射探针数量。</summary> |
| `GlobalIlluminationProbeSystem(RHIDevice device)` | 1101 | summary>构造。</summary> |
| `void Initialize()` | 1109 | summary>初始化子系统。</summary> |
| `ProbeVolume AddGIVolume(Vector3 center, Vector3 halfExtents, Vector3 gridResolution,` | 1116 | summary>添加 GI 探针体积。</summary> |
| `ReflectionProbe AddReflectionProbe(Vector3 position, float range,` | 1126 | summary>添加反射探针。</summary> |
| `void SyncFromECS(EntityComponentSystem ecs)` | 1145 | summary> |
| `void Update(RHICommandList cmdList, ProbeFieldGISettings probefieldSettings,` | 1183 | summary> |
| `Vector3 QueryDiffuseIrradiance(Vector3 worldPos, Vector3 normal)` | 1213 | summary> |
| `ReflectionProbe? QueryReflectionProbe(Vector3 worldPos)` | 1228 | summary> |
| `void Dispose()` | 1245 | summary>释放所有资源。</summary> |

### 源文件 `YamaEngine/Rendering/GpuDeferredPipeline.cs`

该文件 610 行；下列 8 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Text`, `YamaEngine.RHI`, `YamaEngine.Vulkan`

#### `YamaEngine.Rendering.GpuPassKind`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/GpuDeferredPipeline.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GPU pass 类型（与 RenderPipelineSettings 特性对应）。</summary>

#### `YamaEngine.Rendering.GpuRenderTarget`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Rendering/GpuDeferredPipeline.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GPU 渲染目标描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly string Name` | 38 |  |
| `readonly RHIFormat Format` | 39 |  |
| `readonly float WidthScale;  // 相对主分辨率` | 40 |  |
| `readonly float HeightScale` | 41 |  |
| `readonly bool IsDepth` | 42 |  |
| `GpuRenderTarget(string name, RHIFormat format, float widthScale = 1f,` | 44 |  |

#### `YamaEngine.Rendering.GpuPassRecord`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GpuDeferredPipeline.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>单个 GPU pass 记录（shader 源码 + 目标 + 状态）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GpuPassKind Kind` | 55 |  |
| `string Name` | 56 |  |
| `string VertexShader` | 57 |  |
| `string FragmentShader` | 58 |  |
| `IReadOnlyList<string> ColorTargets` | 59 |  |
| `string? DepthTarget` | 60 |  |
| `bool IsFullScreen` | 61 |  |
| `RHIDepthDesc DepthState` | 62 |  |
| `RHIRasterizerDesc RasterizerState` | 63 |  |
| `RHIBlendDesc BlendState` | 64 |  |

#### `YamaEngine.Rendering.GpuPipelineDesc`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GpuDeferredPipeline.cs:68`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GPU pass 管线描述（真实 RHI 描述 + 源码引用）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GpuPassKind Kind` | 70 |  |
| `string Name` | 71 |  |
| `string VSSource` | 72 |  |
| `string FSSource` | 73 |  |
| `bool IsFullScreen` | 74 |  |
| `RHIGraphicsPipelineDesc Desc` | 75 |  |

#### `YamaEngine.Rendering.GpuPipelineStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GpuDeferredPipeline.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GPU 管线统计（验证/诊断）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GbufferTargets` | 81 |  |
| `int PassCount` | 82 |  |
| `int FullScreenPassCount` | 83 |  |
| `bool HasSSAO` | 84 |  |
| `bool HasSSR` | 85 |  |
| `bool HasBloom` | 86 |  |
| `bool HasColorGrading` | 87 |  |
| `bool HasDOF` | 88 |  |
| `bool HasMotionBlur` | 89 |  |
| `bool HasTonemap` | 90 |  |
| `bool HasIBL` | 91 |  |
| `bool HasAtmosphere` | 92 |  |
| `bool HasVolumetricFog` | 93 |  |
| `bool HasSSGI` | 94 |  |
| `bool HasContactShadows` | 95 |  |
| `bool HasTAA` | 96 |  |
| `bool HasLensFlare` | 97 |  |
| `bool HasVignette` | 98 |  |
| `bool HasChromaticAberration` | 99 |  |
| `override string ToString()` | 101 |  |

#### `YamaEngine.Rendering.GpuFramePlan`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/GpuDeferredPipeline.cs:106`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GPU 帧计划：渲染目标 + 有序 pass 图。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 111 |  |
| `int Height` | 112 |  |
| `GpuPipelineStats Stats` | 113 |  |
| `IReadOnlyDictionary<string, GpuRenderTarget> Targets` | 114 |  |
| `IReadOnlyList<GpuPassRecord> Passes` | 115 |  |
| `GpuFramePlan(int width, int height)` | 117 |  |
| `GpuFramePlan AddTarget(GpuRenderTarget t)` | 119 |  |
| `GpuFramePlan AddPass(GpuPassRecord p)` | 120 |  |
| `GpuRenderTarget Target(string name)` | 121 |  |
| `List<GpuPipelineDesc> BuildPipelineDescs()` | 124 | summary>生成每个 pass 的真实 RHI 管线描述（VS/PS bytecode 采用源码 UTF8；真实 GPU 用 GpuShaderCompiler 替换为 SPIR-V）。</summary> |

#### `YamaEngine.Rendering.GpuDeferredPipeline`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/GpuDeferredPipeline.cs:160`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：25
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GPU 管线构建器：规划 Deferred + 后处理 GPU 帧。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string GBufferWorldPos = "GBuffer.WorldPos"` | 163 |  |
| `const string GBufferAlbedo = "GBuffer.Albedo"` | 164 |  |
| `const string GBufferNormal = "GBuffer.Normal"` | 165 |  |
| `const string GBufferPBR = "GBuffer.PBR"` | 166 |  |
| `const string GBufferEmissive = "GBuffer.Emissive"` | 167 |  |
| `const string GBufferVelocity = "GBuffer.Velocity"` | 168 |  |
| `const string GBufferObjectId = "GBuffer.ObjectId"` | 169 |  |
| `const string GBufferSpare = "GBuffer.Spare"` | 170 |  |
| `const string DepthTarget = "Scene.Depth"` | 171 |  |
| `const string SSAOTarget = "Scene.SSAO"` | 172 |  |
| `const string HDRTarget = "Scene.HDR"` | 173 |  |
| `const string BloomATarget = "Bloom.A"` | 174 |  |
| `const string BloomBTarget = "Bloom.B"` | 175 |  |
| `const string FinalTarget = "Scene.Final"` | 176 |  |
| `const string SSRRTarget = "Scene.SSR"` | 177 |  |
| `const string IBLIrradianceTarget = "IBL.Irradiance"` | 178 |  |
| `const string IBLPrefilterTarget = "IBL.Prefilter"` | 179 |  |
| `const string IBLBrdfLUTTarget = "IBL.BrdfLUT"` | 180 |  |
| `const string AtmosphereTarget = "Scene.Atmosphere"` | 181 |  |
| `const string VolumetricFogTarget = "Scene.VolumetricFog"` | 182 |  |
| `const string SSGITarget = "Scene.SSGI"` | 183 |  |
| `const string ContactShadowTarget = "Scene.ContactShadow"` | 184 |  |
| `const string TAATarget = "Scene.TAA"` | 185 |  |
| `static readonly GpuRenderTarget[] GbufferTargets =` | 188 | summary>GBuffer MRT 8 目标（与 CPU DeferredRenderPipeline.PackGBuffer 对齐）。</summary> |
| `static GpuFramePlan BuildFramePlan(int width, int height, RenderPipelineSettings? settings = null)` | 201 | summary>构建完整 GPU 帧计划（Deferred + 后处理栈）。</summary> |

#### `YamaEngine.Rendering.GpuPipelineBridge`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/GpuDeferredPipeline.cs:555`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / GPU 管线桥接层：把 CPU 渲染 pass 框架接到 GPU 管线图（每帧环境状态）。 / RenderPipeline.Render 先 ResetFrame(宽,高,设置)，随后各 pass 的 Execute 调用

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static GpuFramePlan? Plan` | 558 | summary>当前帧 GPU 帧计划（ResetFrame 后有效）。</summary> |
| `static GpuPipelineStats Stats` | 561 | summary>当前帧已执行的 pass 统计。</summary> |
| `static GpuPassRecord? LastRecord` | 564 | summary>最近一次 Execute 命中的 GPU pass 记录。</summary> |
| `static bool LastMatched` | 567 | summary>最近一次 Execute 是否命中（pass 存在于管线图）。</summary> |
| `static GpuFramePlan ResetFrame(int width, int height, RenderPipelineSettings? settings = null)` | 570 | summary>开启一帧：构建 GPU 帧计划并重置统计。</summary> |
| `static GpuPassRecord? Execute(string passName)` | 579 | summary>按 pass 名在管线图中执行对应 GPU pass（记录活动，返回记录或 null）。</summary> |

### 源文件 `YamaEngine/Rendering/GpuShaderCompiler.cs`

该文件 157 行；下列 2 个类型声明。
文件级 using（3）：`System`, `System.Diagnostics`, `YamaEngine.Vulkan`

#### `YamaEngine.Rendering.GpuShaderCompileResult`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Rendering/GpuShaderCompiler.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GPU shader 编译结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly bool Success` | 21 |  |
| `readonly byte[]? Spirv` | 22 |  |
| `readonly string? Error` | 23 |  |
| `readonly long CompileTimeMs` | 24 |  |
| `readonly bool IsSourceOnly; // true = 无工具链，仅保留源码` | 25 |  |
| `GpuShaderCompileResult(bool success, byte[]? spirv, string? error,` | 27 |  |
| `override string ToString()` | 34 |  |

#### `YamaEngine.Rendering.GpuShaderCompiler`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/GpuShaderCompiler.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GPU shader 编译器：GLSL → SPIR-V（shaderc / glslang / source-only）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string SourceOnlyReason = "shader compiler unavailable (source-only mode)"` | 43 | summary>无工具链时的说明（headless 环境）。</summary> |
| `static bool IsShadercAvailable` | 49 | summary>shaderc_shared.dll 是否可用（惰性检测，缓存）。</summary> |
| `static GpuShaderCompileResult TryCompileToSpirv(string glsl, ShaderStageExt stage,` | 79 | summary> |

### 源文件 `YamaEngine/Rendering/HairRenderer.cs`

该文件 1494 行；下列 11 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.HairSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HairRenderer.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：33
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Configuration for the hair and fur rendering system. / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EnableStrandRendering = true` | 24 | summary>Enables strand-based hair rendering.</summary> |
| `float StrandRadius = 0.0003f` | 26 | summary>Strand radius in world units (thickness).</summary> |
| `int MaxStrandLOD = 4` | 28 | summary>Maximum strand tessellation LOD.</summary> |
| `float TessellationPixelsPerSegment = 8f` | 30 | summary>Screen-space tessellation factor per pixel.</summary> |
| `bool EnableAntiAliasing = true` | 32 | summary>Enables anti-aliased strand rendering.</summary> |
| `int StrandAASamples = 4` | 34 | summary>AA sample count for strand edges.</summary> |
| `float RIntensity = 1.0f` | 38 | summary>R lobe intensity (surface reflection).</summary> |
| `float TTIntensity = 0.4f` | 40 | summary>TT lobe intensity (transmission).</summary> |
| `float TRTIntensity = 0.6f` | 42 | summary>TRT lobe intensity (internal reflection).</summary> |
| `float LongitudinalRoughness = 0.15f` | 44 | summary>Longitudinal roughness (M term).</summary> |
| `float AzimuthalRoughness = 0.12f` | 46 | summary>Azimuthal roughness (N term).</summary> |
| `Vector3 HairColor = new(0.42f, 0.28f, 0.12f)` | 48 | summary>Hair base colour (melanin tinted).</summary> |
| `float HairIOR = 1.55f` | 50 | summary>Index of refaction of hair cortex.</summary> |
| `float RShift = -10f` | 52 | summary>Shift of the R lobe (degrees).</summary> |
| `float TTShift = 5f` | 54 | summary>Shift of the TT lobe (degrees).</summary> |
| `float TRTShift = -15f` | 56 | summary>Shift of the TRT lobe (degrees).</summary> |
| `bool EnableHairGI = true` | 58 | summary>Enables approximate hair GI.</summary> |
| `bool EnableSimulation = true` | 62 | summary>Enables TressFX-style PBD hair simulation.</summary> |
| `Vector3 Gravity = new(0f, -9.81f, 0f)` | 64 | summary>Gravity vector.</summary> |
| `Vector3 Wind = Vector3.Zero` | 66 | summary>Wind force vector.</summary> |
| `int SolverIterations = 8` | 68 | summary>Number of PBD solver iterations.</summary> |
| `float Damping = 0.96f` | 70 | summary>Global damping coefficient.</summary> |
| `float StrandStiffness = 0.9f` | 72 | summary>Strand stiffness (distance constraint).</summary> |
| `float BendStiffness = 0.3f` | 74 | summary>Bend constraint stiffness.</summary> |
| `float HeadRadius = 0.12f` | 76 | summary>Head/sphere collision radius.</summary> |
| `Vector3 HeadCenter = Vector3.Zero` | 78 | summary>Head/sphere collision centre.</summary> |
| `bool EnableSelfCollision = false` | 80 | summary>Enables self-collision via grid.</summary> |
| `bool EnableShellFur = false` | 84 | summary>Enables shell-based fur rendering as a fallback.</summary> |
| `int FurShellCount = 16` | 86 | summary>Number of fur shells.</summary> |
| `float FurLength = 0.05f` | 88 | summary>Fur length in world units.</summary> |
| `float FurDensity = 0.8f` | 90 | summary>Fur density (strands per unit area).</summary> |
| `Vector3 FurBaseColor = new(0.3f, 0.2f, 0.1f)` | 92 | summary>Fur colour at base.</summary> |
| `Vector3 FurTipColor = new(0.6f, 0.4f, 0.2f)` | 94 | summary>Fur colour at tip.</summary> |

#### `YamaEngine.Rendering.MarschnerBSDF`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/HairRenderer.cs:111`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Marschner hair scattering model. Computes the bidirectional / scattering distribution function (BSDF) for a cylindrical hair

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 Evaluate(` | 121 | summary> |
| `static Vector3 ProjectToNormalPlane(Vector3 dir, Vector3 tangent)` | 173 | summary> |
| `static float ComputeAzimuthalDifference(float phiR, float phiI)` | 182 | summary> |
| `static float LongitudinalScattering(float thetaI, float thetaR, float shift, float roughness)` | 194 | summary> |
| `static float AzimuthalScattering(float phi, int p, float eta, float roughness)` | 216 | summary> |
| `static float ComputeRefractionAngle(float phi, int p, float eta)` | 242 | summary> |
| `static Vector3 ComputeAbsorption(int p, Vector3 hairColor, float eta)` | 260 | summary> |
| `static float FresnelSchlick(float cosTheta, float f0)` | 282 | summary>Schlick Fresnel approximation.</summary> |
| `static float FresnelDielectric(float cosThetaI, float etaI, float etaT)` | 288 | summary>Dielectric Fresnel (unpolarized average).</summary> |
| `static Vector3 DiffuseTerm(Vector3 normal, Vector3 lightDir, Vector3 hairColor)` | 303 | summary> |
| `static Vector3 EvaluateLOD(` | 314 | summary> |

#### `YamaEngine.Rendering.HairStrandVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/HairRenderer.cs:343`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 346 | summary>Current world position.</summary> |
| `Vector3 OldPosition` | 348 | summary>Previous frame position (for Verlet integration).</summary> |
| `Vector3 Tangent` | 350 | summary>Strand tangent at this vertex.</summary> |
| `Vector3 RestPosition` | 352 | summary>Rest position (for shape constraints).</summary> |
| `float V` | 354 | summary>UV coordinate along the strand [0,1].</summary> |
| `float Pad0` | 356 | padding>Unused.</summary> |
| `float Pad1` | 358 | padding>Unused.</summary> |

#### `YamaEngine.Rendering.HairStrand`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/HairRenderer.cs:366`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int VertexStart` | 369 | summary>Start index into the global vertex buffer.</summary> |
| `int VertexCount` | 371 | summary>Number of vertices in this strand.</summary> |
| `Vector3 RootPosition` | 373 | summary>Root position (fixed in simulation).</summary> |
| `Vector3 RootDirection` | 375 | summary>Root direction (initial growth direction).</summary> |
| `float Length` | 377 | summary>Strand length.</summary> |
| `Vector3 Color` | 379 | summary>Strand colour multiplier.</summary> |
| `float Thickness` | 381 | summary>Strand thickness.</summary> |

#### `YamaEngine.Rendering.HairAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HairRenderer.cs:388`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / A complete hair asset containing all strands, their vertices, and / simulation parameters.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<HairStrandVertex> Vertices = new()` | 391 | summary>All strand vertices (concatenated).</summary> |
| `List<HairStrand> Strands = new()` | 393 | summary>All strands.</summary> |
| `List<float> RestDistances = new()` | 395 | summary>Rest distances between consecutive vertices per strand.</summary> |
| `int TotalVertices` | 398 | summary>Total vertex count.</summary> |
| `int TotalStrands` | 400 | summary>Total strand count.</summary> |
| `int MaxVerticesPerStrand` | 402 | summary>Maximum vertices per strand.</summary> |
| `static HairAsset GenerateOnSphere(` | 407 | summary> |

#### `YamaEngine.Rendering.HairPBDSimulator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HairRenderer.cs:477`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / TressFX-style position-based dynamics (PBD) hair simulator. / Uses Verlet integration for prediction, then solves distance

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HairPBDSimulator(HairSettings settings)` | 489 | summary>Creates the simulator with the given settings.</summary> |
| `void SetAsset(HairAsset asset)` | 495 | summary>Binds a hair asset to this simulator.</summary> |
| `void Simulate(float dt)` | 510 | summary> |
| `void ApplyImpulse(Vector3 worldPos, float radius, Vector3 impulse)` | 782 | summary> |

#### `YamaEngine.Rendering.HairStrandRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HairRenderer.cs:803`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Renders hair strands as anti-aliased line strips / tube geometry. / Supports LOD-based tessellation and screen-space AA.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDescriptorHandle HairColorSRV` | 820 | summary>Output colour SRV.</summary> |
| `RHIDescriptorHandle HairDepthSRV` | 822 | summary>Output depth SRV.</summary> |
| `HairStrandRenderer(RHIDevice device, HairSettings settings)` | 827 | summary>Creates the strand renderer.</summary> |
| `void UploadAsset(HairAsset asset)` | 836 | summary> |
| `void AllocateTargets(int width, int height)` | 894 | summary> |
| `unsafe void Render(RHICommandList cmd, int width, int height,` | 926 | summary> |
| `int ComputeLOD(Vector3 strandPos, Vector3 cameraPos, int screenWidth)` | 1043 | summary> |
| `static float ComputeAACoverage(` | 1110 | summary> |

#### `YamaEngine.Rendering.ShellFurRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HairRenderer.cs:1144`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Shell-based fur rendering fallback. Renders the mesh multiple times / at increasing offsets along the normal, with a noise-based fur

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShellFurRenderer(RHIDevice device, HairSettings settings)` | 1156 | summary>Creates the shell fur renderer.</summary> |
| `void GenerateFurTexture(int size = 256)` | 1167 | summary> |
| `unsafe void Render(RHICommandList cmd, RHIBuffer vertexBuffer,` | 1224 | summary> |

#### `YamaEngine.Rendering.HairRenderCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/HairRenderer.cs:1338`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProj` | 1341 | summary>View-projection matrix.</summary> |
| `Vector3 CameraPos` | 1343 | summary>Camera world position.</summary> |
| `Vector3 LightDir` | 1345 | summary>Light direction.</summary> |
| `Vector3 LightColor` | 1347 | summary>Light colour.</summary> |
| `Vector3 HairColor` | 1349 | summary>Hair base colour.</summary> |
| `float StrandRadius` | 1351 | summary>Strand radius.</summary> |
| `float RIntensity` | 1353 | summary>R lobe intensity.</summary> |
| `float TTIntensity` | 1355 | summary>TT lobe intensity.</summary> |
| `float TRTIntensity` | 1357 | summary>TRT lobe intensity.</summary> |
| `float LongitudinalRoughness` | 1359 | summary>Longitudinal roughness.</summary> |
| `float AzimuthalRoughness` | 1361 | summary>Azimuthal roughness.</summary> |
| `float HairIOR` | 1363 | summary>Hair index of refraction.</summary> |
| `int StrandCount` | 1365 | summary>Total strand count.</summary> |
| `int MaxVertsPerStrand` | 1367 | summary>Max vertices per strand.</summary> |
| `Vector2 Resolution` | 1369 | summary>Screen resolution.</summary> |
| `float TessellationPixelsPerSegment` | 1371 | summary>Tessellation factor (pixels per segment).</summary> |

#### `YamaEngine.Rendering.ShellFurCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/HairRenderer.cs:1376`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 WorldMatrix` | 1379 | summary>World matrix.</summary> |
| `Matrix4x4 ViewProj` | 1381 | summary>View-projection matrix.</summary> |
| `Vector3 CameraPos` | 1383 | summary>Camera world position.</summary> |
| `float ShellOffset` | 1385 | summary>Shell offset along normal.</summary> |
| `float LayerFraction` | 1387 | summary>Layer fraction [0,1].</summary> |
| `float FurLength` | 1389 | summary>Total fur length.</summary> |
| `Vector3 FurBaseColor` | 1391 | summary>Fur base colour.</summary> |
| `Vector3 FurTipColor` | 1393 | summary>Fur tip colour.</summary> |
| `int ShellIndex` | 1395 | summary>Current shell index.</summary> |
| `int ShellCount` | 1397 | summary>Total shell count.</summary> |

#### `YamaEngine.Rendering.HairRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HairRenderer.cs:1406`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Master hair and fur renderer that orchestrates strand-based rendering, / PBD simulation, and shell-based fur fallback.

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly HairPBDSimulator Simulator` | 1412 | summary>PBD hair simulator.</summary> |
| `readonly HairStrandRenderer Strands` | 1414 | summary>Strand-based hair renderer.</summary> |
| `readonly ShellFurRenderer Shells` | 1416 | summary>Shell-based fur renderer.</summary> |
| `HairRenderer(RHIDevice device, HairSettings? settings = null)` | 1422 | summary>Creates the master hair renderer.</summary> |
| `void LoadAsset(HairAsset asset)` | 1434 | summary> |
| `void UpdateSimulation(float dt)` | 1446 | summary> |
| `void Render(RHICommandList cmd, int width, int height,` | 1460 | summary> |
| `void OnResize(int width, int height)` | 1482 | summary> |
| `void Dispose()` | 1488 | inheritdoc/> |

### 源文件 `YamaEngine/Rendering/HairRenderingSystem.cs`

该文件 837 行；下列 14 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.HairShadingModel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/HairRenderingSystem.cs:34`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>头发着色模型。</summary>

#### `YamaEngine.Rendering.HairGeometryType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/HairRenderingSystem.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>头发几何类型。</summary>

#### `YamaEngine.Rendering.HairRenderingConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HairRenderingSystem.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>头发渲染配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HairShadingModel ShadingModel = HairShadingModel.SimplifiedMarschner` | 67 | summary>着色模型。</summary> |
| `HairGeometryType GeometryType = HairGeometryType.CubicBezier` | 70 | summary>几何类型。</summary> |
| `float HairThickness = 0.002f` | 73 | summary>头发粗细（世界单位）。</summary> |
| `float HairDensity = 150.0f` | 76 | summary>头发密度（每平方厘米的发丝数，参考值 100~200）。</summary> |
| `int ControlPointsPerStrand = 4` | 79 | summary>每根头发控制点数。</summary> |
| `int MaxStrandCount = 100000` | 82 | summary>最大头发数量。</summary> |
| `int SegmentsPerStrand = 16` | 85 | summary>头发段数（每根）。</summary> |
| `bool EnableSelfShadow = true` | 88 | summary>是否启用自阴影。</summary> |
| `float SelfShadowStrength = 0.3f` | 91 | summary>自阴影强度。</summary> |
| `bool EnableMultipleScattering = true` | 94 | summary>是否启用多次散射近似。</summary> |
| `int MultipleScatteringIterations = 3` | 97 | summary>多次散射迭代次数。</summary> |
| `bool EnableAnisotropicSpecular = true` | 100 | summary>是否启用各向异性高光。</summary> |
| `bool EnableWind = true` | 103 | summary>是否启用风。</summary> |
| `float WindStrength = 1.0f` | 106 | summary>风力强度。</summary> |
| `Vector3 WindDirection = new(0.5f, 0, 0.3f)` | 109 | summary>风力方向。</summary> |
| `bool EnableLOD = true` | 112 | summary>是否启用 LOD。</summary> |
| `float LODNearDistance = 5.0f` | 115 | summary>LOD 距离阈值（米）。</summary> |
| `float LODMidDistance = 20.0f` | 116 |  |
| `float LODFarDistance = 50.0f` | 117 |  |
| `bool EnableDepthSorting = true` | 120 | summary>是否启用深度排序（头发透明度排序）。</summary> |
| `HairColorMode ColorMode = HairColorMode.Melanin` | 123 | summary>头发颜色模式。</summary> |
| `void ApplyQuality(HairQuality quality)` | 126 | summary>应用质量预设。</summary> |
| `static HairRenderingConfig Default` | 166 |  |

#### `YamaEngine.Rendering.HairQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/HairRenderingSystem.cs:178`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>头发质量。</summary>

#### `YamaEngine.Rendering.HairColorMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/HairRenderingSystem.cs:181`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>头发颜色模式。</summary>

#### `YamaEngine.Rendering.HairColorParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/HairRenderingSystem.cs:197`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HairColorMode ColorMode` | 200 | summary>头发颜色模式。</summary> |
| `float MelaninConcentration` | 203 | summary>黑色素（深色色素）浓度 [0,1]。</summary> |
| `float MelaninRedness` | 206 | summary>黑色素红/棕比例 [0,1]。0=全黑, 1=全棕。</summary> |
| `Vector3 DirectColor` | 209 | summary>直接颜色（DirectColor 模式）。</summary> |
| `Vector3 DyeAbsorption` | 212 | summary>染料吸收系数。</summary> |
| `Vector3 RootColor` | 215 | summary>根端颜色。</summary> |
| `Vector3 TipColor` | 218 | summary>尖端颜色。</summary> |
| `float TipTransition` | 221 | summary>根端到尖端的渐变位置 [0,1]。</summary> |
| `Vector3 SpecularTint` | 224 | summary>高光色调偏移（让高光带一点蓝色/金色）。</summary> |
| `float GrayingFactor` | 227 | summary>白头发因子（0=正常, 1=全白）。</summary> |
| `static HairColorParams AsianBlack` | 230 | summary>默认参数（亚洲黑色头发）。</summary> |
| `static HairColorParams Blonde` | 237 | summary>金发。</summary> |
| `static HairColorParams Brown` | 244 | summary>棕发。</summary> |
| `static HairColorParams Red` | 251 | summary>红发。</summary> |

#### `YamaEngine.Rendering.HairColorCalculator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/HairRenderingSystem.cs:259`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>头发颜色计算器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 ComputeMelaninColor(float melaninConc, float melaninRedness)` | 265 | summary>根据黑色素浓度计算头发颜色（d'Eon 模型）。</summary> |
| `static Vector3 ComputeAlbedoFromAbsorption(Vector3 sigmaA)` | 280 | summary>根据吸收系数计算反射率（近似）。</summary> |
| `static Vector3 InterpolateHairColor(HairColorParams params_, float t)` | 294 |  |

#### `YamaEngine.Rendering.KajiyaKayHair`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/HairRenderingSystem.cs:327`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Kajiya-Kay 头发着色模型。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Diffuse(float cosThetaTD)` | 331 |  |
| `static float Specular(float cosThetaTD, float cosThetaTH, float specularPower)` | 343 |  |
| `static Vector3 Shade(` | 353 | summary>完整 Kajiya-Kay 着色。</summary> |

#### `YamaEngine.Rendering.MarschnerParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/HairRenderingSystem.cs:391`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float IOR` | 394 | summary>头发折射率。</summary> |
| `float ROffset` | 397 | summary>倾斜角偏移（R lobe 偏移）。</summary> |
| `float RRoughness` | 400 | summary>R lobe 粗糙度。</summary> |
| `float TTRoughness` | 403 | summary>TT lobe 粗糙度。</summary> |
| `float TRTRoughness` | 406 | summary>TRT lobe 粗糙度。</summary> |
| `float RScale` | 409 | summary>R lobe 强度缩放。</summary> |
| `float TTScale` | 412 | summary>TT lobe 强度缩放。</summary> |
| `float TRTScale` | 415 | summary>TRT lobe 强度缩放。</summary> |
| `float LongitudinalRoughness` | 418 | summary>纵向粗糙度。</summary> |
| `float AzimuthalRoughness` | 421 | summary>方位角粗糙度。</summary> |
| `static MarschnerParams Default` | 424 | summary>默认参数。</summary> |

#### `YamaEngine.Rendering.MarschnerHair`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/HairRenderingSystem.cs:432`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Marschner 头发着色模型。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Fresnel(float cosThetaI, float ior)` | 436 |  |
| `static float Gaussian(float x, float mu, float sigma)` | 449 |  |
| `static float RLobe(float thetaI, float thetaH, float thetaD,` | 458 |  |
| `static float TTLobe(float thetaI, float thetaH, float thetaD,` | 469 |  |
| `static float TRTLobe(float thetaI, float thetaH, float thetaD,` | 482 |  |
| `static Vector3 Shade(` | 493 | summary>完整的 Marschner 着色。</summary> |

#### `YamaEngine.Rendering.HairMultipleScattering`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/HairRenderingSystem.cs:550`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>头发多次散射近似。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 ApplyApproximation(` | 558 | summary>用全局光照探针近似多次散射。</summary> |

#### `YamaEngine.Rendering.HairWindSimulator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HairRenderingSystem.cs:589`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>头发风力模拟（简化版）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Update(float deltaTime, Vector3 windDir, float windStrength)` | 597 | summary>更新风力。</summary> |
| `Vector3 ComputeWindOffset(Vector3 worldPos, float stiffness = 0.5f)` | 605 | summary>计算给定位置的风力偏移。</summary> |
| `Vector3 ComputeNoiseWind(Vector3 pos)` | 622 | summary>计算噪声风场（更高频的变化）。</summary> |

#### `YamaEngine.Rendering.HairRenderingCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/HairRenderingSystem.cs:638`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProj` | 640 |  |
| `Matrix4x4 PrevViewProj` | 641 |  |
| `Vector3 CameraPos` | 642 |  |
| `float HairThickness` | 643 |  |
| `Vector3 LightDir` | 644 |  |
| `float LightIntensity` | 645 |  |
| `Vector3 LightColor` | 646 |  |
| `float ShadowStrength` | 647 |  |
| `Vector4 HairColor` | 648 |  |
| `Vector4 HairTipColor` | 649 |  |
| `Vector4 SpecularTint` | 650 |  |
| `Vector4 MarschnerParams; // X=IOR, Y=R offset, Z=R rough, W=TT rough` | 651 |  |
| `Vector4 MarschnerParams2; // X=TRT rough, Y=R scale, Z=TT scale, W=TRT scale` | 652 |  |
| `int ShadingModel` | 653 |  |
| `int EnableSelfShadow` | 654 |  |
| `int EnableMS` | 655 |  |
| `int FrameIndex` | 656 |  |
| `float WindStrength` | 657 |  |
| `Vector3 WindDir` | 658 |  |
| `Vector2 InvResolution` | 659 |  |
| `int SegmentsPerStrand` | 660 |  |
| `int MaxStrands` | 661 |  |

#### `YamaEngine.Rendering.HairRenderingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HairRenderingSystem.cs:669`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>头发渲染系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `HairRenderingConfig Config` | 692 |  |
| `int StrandCount` | 693 |  |
| `int LastRenderedStrands` | 694 |  |
| `HairRenderingSystem(RHIDevice device, HairRenderingConfig? config = null)` | 696 |  |
| `void Initialize(int width, int height)` | 703 | summary>初始化。</summary> |
| `void SetHairData(Vector3[] roots, int controlPointCount, int strandsPerControlPoint)` | 721 | summary>设置头发数据（从外部导入）。</summary> |
| `void Render(` | 758 | summary>渲染头发。</summary> |
| `string GetDebugInfo()` | 817 | summary>获取调试信息。</summary> |
| `void Dispose()` | 824 |  |

### 源文件 `YamaEngine/Rendering/HybridLightingRenderer.cs`

该文件 702 行；下列 10 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.GeometryBufferSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HybridLightingRenderer.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool UseHDRColorBuffer = true` | 28 |  |
| `bool UsePrepass = true` | 29 |  |
| `bool UseMotionVectors = true` | 30 |  |
| `bool UseAnisotropicRoughness = false` | 31 |  |

#### `YamaEngine.Rendering.AmbientOcclusionSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HybridLightingRenderer.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled = true` | 37 |  |
| `AOMethod Method = AOMethod.SSAO` | 38 |  |
| `float Radius = 0.5f` | 39 |  |
| `float Intensity = 1.0f` | 40 |  |

#### `YamaEngine.Rendering.LightingSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HybridLightingRenderer.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool UseClusteredLighting = true` | 45 |  |
| `bool UseProbeFieldGI = true` | 46 |  |
| `bool UseProbeField` | 47 |  |
| `int MaxLights = 1024` | 48 |  |
| `bool EnableSSR = true` | 49 |  |
| `bool EnableContactShadows = true` | 50 |  |

#### `YamaEngine.Rendering.AntialiasingSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HybridLightingRenderer.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AAMethod Method = AAMethod.TAA` | 55 |  |
| `float Quality = 1.0f` | 56 |  |
| `bool UseTSR = true` | 57 |  |

#### `YamaEngine.Rendering.DeferredRenderCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/HybridLightingRenderer.cs:62`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewMatrix` | 64 |  |
| `Matrix4x4 InvViewMatrix` | 65 |  |
| `Matrix4x4 ProjectionMatrix` | 66 |  |
| `Matrix4x4 InvProjectionMatrix` | 67 |  |
| `Matrix4x4 ViewProjectionMatrix` | 68 |  |
| `Matrix4x4 InvViewProjectionMatrix` | 69 |  |
| `Matrix4x4 PrevViewProjectionMatrix` | 70 |  |
| `Vector3 CameraPosition` | 71 |  |
| `float CameraNear` | 72 |  |
| `Vector3 CameraDirection` | 73 |  |
| `float CameraFar` | 74 |  |
| `Vector2 ScreenResolution` | 75 |  |
| `float ScreenWidth` | 76 |  |
| `float ScreenHeight` | 77 |  |
| `Vector2 ScreenSize` | 78 |  |
| `float Time` | 79 |  |
| `float DeltaTime` | 80 |  |
| `int FrameIndex` | 81 |  |
| `int RenderFlags` | 82 |  |
| `Vector2 JitterOffset` | 83 |  |
| `float Exposure` | 84 |  |
| `float Pad` | 85 |  |
| `int GeometryBufferFlag_UseHDR` | 86 |  |
| `int GeometryBufferFlag_UseMotionVectors` | 87 |  |
| `float GeometryBufferFlag_Anisotropy` | 88 |  |
| `float GeometryBufferFlag_Pad` | 89 |  |

#### `YamaEngine.Rendering.LightingConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/HybridLightingRenderer.cs:93`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 SunDirection` | 95 |  |
| `float SunIntensity` | 96 |  |
| `Vector3 SunColor` | 97 |  |
| `int LightCount` | 98 |  |
| `Vector3 AmbientColor` | 99 |  |
| `float AmbientIntensity` | 100 |  |
| `Matrix4x4 ShadowMatrix` | 101 |  |
| `float ShadowBias` | 102 |  |
| `float NormalBias` | 103 |  |
| `float PCFKernelRadius` | 104 |  |
| `int UsePCSS` | 105 |  |
| `Vector2 ShadowMapSize` | 106 |  |
| `float LightSize` | 107 |  |
| `float Pad` | 108 |  |

#### `YamaEngine.Rendering.LightData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/HybridLightingRenderer.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 114 |  |
| `float Range` | 115 |  |
| `Vector3 Color` | 116 |  |
| `float Intensity` | 117 |  |
| `Vector3 Direction` | 118 |  |
| `float SpotAngle` | 119 |  |
| `int Type` | 120 |  |
| `int CastShadows` | 121 |  |
| `Vector2 Pad` | 122 |  |

#### `YamaEngine.Rendering.AOMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/HybridLightingRenderer.cs:125`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.AAMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/HybridLightingRenderer.cs:126`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `delegate void RenderDelegate(RHICommandList cmdList)` | 128 |  |
| `delegate void RenderGraphDelegate(RenderGraph graph)` | 129 |  |

#### `YamaEngine.Rendering.HybridLightingRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HybridLightingRenderer.cs:131`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：32
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GeometryBufferSettings GeometryBufferSettings` | 136 |  |
| `ShadowSettings ShadowSettings` | 137 |  |
| `AmbientOcclusionSettings AOSettings` | 138 |  |
| `LightingSettings LightingSettings` | 139 |  |
| `AntialiasingSettings AASettings` | 140 |  |
| `PostProcessSettings PostProcessSettings` | 141 |  |
| `RHITexture? GeometryBufferColor` | 144 |  |
| `RHITexture? GeometryBufferNormals` | 145 |  |
| `RHITexture? GeometryBufferMaterial` | 146 |  |
| `RHITexture? GeometryBufferDepth` | 147 |  |
| `RHITexture? GeometryBufferMotionVectors` | 148 |  |
| `RHITexture? SceneColor` | 151 |  |
| `RHITexture? FinalOutput` | 152 |  |
| `RHITexture? ShadowMap` | 153 |  |
| `event RenderDelegate? OnBeforeRender` | 171 |  |
| `event RenderDelegate? OnAfterRender` | 172 |  |
| `event RenderDelegate? OnPreRender` | 173 |  |
| `event RenderDelegate? OnPostRender` | 174 |  |
| `event RenderDelegate? OnBeginFrame` | 175 |  |
| `event RenderDelegate? OnEndFrame` | 176 |  |
| `event RenderGraphDelegate? OnRenderGraphSetup` | 177 |  |
| `HybridLightingRenderer(RHIDevice device)` | 179 |  |
| `void Initialize(int width, int height)` | 195 |  |
| `void SetResolution(int width, int height)` | 358 |  |
| `void AddLight(in LightData light)` | 368 |  |
| `void ClearLights()` | 384 |  |
| `void Render(RHICommandList cmdList, Camera? camera, float deltaTime)` | 390 |  |
| `void SetRenderGraph(RenderGraph? graph)` | 659 |  |
| `RenderGraph CreateDefaultRenderGraph()` | 661 |  |
| `void RenderCamera(Camera camera, RHICommandList cmdList, float deltaTime)` | 667 |  |
| `void Present(RHICommandList cmdList)` | 672 |  |
| `void Dispose()` | 678 |  |

### 源文件 `YamaEngine/Rendering/HybridShading.cs`

该文件 286 行；下列 9 个类型声明。

#### `YamaEngine.Rendering.GeometryBufferTexture`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/HybridShading.cs:3`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.GeometryBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HybridShading.cs:6`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GeometryBuffer(GeometryBufferConfig config)` | 11 |  |
| `void Clear()` | 13 |  |
| `void Resolve(in FrameResourcePool pool)` | 18 |  |
| `void Dispose()` | 22 |  |

#### `YamaEngine.Rendering.PunctualLight`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/HybridShading.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position, Direction, Color; public float Intensity, Range` | 31 |  |
| `float SpotAngle, SpotBlur; public int LightType` | 32 |  |
| `Matrix4x4 ViewProjection; public int ShadowMapIndex` | 33 |  |

#### `YamaEngine.Rendering.LightGridCell`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/HybridShading.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Offset, Count` | 38 |  |

#### `YamaEngine.Rendering.ClusteredLightCulling`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/HybridShading.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `(int x, int y, int z) GridSize` | 46 |  |
| `void SetGrid(int x, int y, int z)` | 47 |  |
| `int[] CullLights(PunctualLight[] lights, Matrix4x4 view, Matrix4x4 proj, int screenW, int screenH, float near, float far)` | 49 |  |

#### `YamaEngine.Rendering.MaterialShaderParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/HybridShading.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 BaseColor = new(1, 1, 1, 1); public Vector3 Emissive = Vector3.Zero` | 91 |  |
| `float Metallic, Roughness, Specular, AmbientOcclusion, Opacity, NormalStrength` | 92 |  |
| `float Subsurface, ClearCoat, ClearCoatRoughness, Anisotropy` | 93 |  |
| `int AlbedoMap, NormalMap, RoughnessMap, MetallicMap, AOMap, EmissiveMap, OpacityMap` | 94 |  |
| `MaterialShaderParams()` | 95 |  |

#### `YamaEngine.Rendering.ShaderEvaluator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/HybridShading.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 EvaluateLighting(Vector3 normal, Vector3 viewDir, Vector3 lightDir, Vector3 lightColor, float intensity, MaterialShaderParams mat)` | 100 |  |
| `static Vector3 EvaluateIBL(Vector3 normal, Vector3 viewDir, MaterialShaderParams mat, Vector3 irradiance, Vector3 prefiltered, float brdfLUT)` | 117 |  |
| `static float GGXShadowing(float ndotl, float ndotv, float roughness)` | 132 |  |

#### `YamaEngine.Rendering.ShaderLibrary`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/HybridShading.cs:141`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly string[] PostProcessVariants =` | 143 |  |
| `static readonly string[] AntiAliasingMethods =` | 147 |  |
| `static readonly string[] ShadowQualityNames =` | 151 |  |
| `static readonly string[] ReflectionQualities =` | 155 |  |
| `static float GaussianWeight(float x, float sigma)` | 159 |  |
| `static float[] GenerateGaussianKernel(int radius, float sigma)` | 164 |  |
| `static float[] GeneratePoissonDisc(int count, int seed = 42)` | 172 |  |
| `static float[] HaltonSequence(int index, int base_b)` | 180 |  |
| `static Vector4 RGBMDecode(Vector4 rgbm, float range = 8f)` | 194 |  |
| `static Vector4 RGBMEncode(Vector3 color, float range = 8f)` | 199 |  |
| `static float Luminance(Vector3 color)` | 207 |  |
| `static float SmoothStep(float edge0, float edge1, float x)` | 209 |  |
| `static float LinearStep(float edge0, float edge1, float x)` | 215 |  |
| `static Vector3 WorldToScreen(Vector3 worldPos, Matrix4x4 viewProj, int screenW, int screenH)` | 220 |  |

#### `YamaEngine.Rendering.GeometryHelpers`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/HybridShading.cs:229`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3[] GenerateSphere(float radius, int segments, int rings)` | 231 |  |
| `static Vector3[] GenerateBox(float sx, float sy, float sz)` | 246 |  |
| `static int[] BoxIndices =` | 254 |  |
| `static Vector3[] GenerateCapsule(float radius, float height, int segments, int rings)` | 257 |  |

### 源文件 `YamaEngine/Rendering/IBLShadersGLSL.cs`

该文件 236 行；下列 1 个类型声明。

#### `YamaEngine.Rendering.IBLShadersGLSL`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/IBLShadersGLSL.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>IBL 环境光真实 GLSL shader 源码。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string IrradianceFragmentShader = @"#version 450 core` | 23 |  |
| `const string PrefilterFragmentShader = @"#version 450 core` | 63 |  |
| `const string BrdfLutFragmentShader = @"#version 450 core` | 133 |  |
| `const string AmbientFragmentShader = @"#version 450 core` | 200 |  |

### 源文件 `YamaEngine/Rendering/LensFlareSystem.cs`

该文件 852 行；下列 11 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.ECS`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.LensFlareElementType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/LensFlareSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>镜头眩光元素类型。</summary>

#### `YamaEngine.Rendering.LensFlareElement`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LensFlareSystem.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LensFlareElementType Type = LensFlareElementType.Glow` | 62 | summary>元素类型。</summary> |
| `float Position = 0.5f` | 65 | summary>沿轴线的归一化位置(0=屏幕中心, 1=光源)。</summary> |
| `float Size = 0.15f` | 68 | summary>基础尺寸(屏幕短边的归一化比例)。</summary> |
| `Vector3 Color = new(1.0f, 0.9f, 0.8f)` | 71 | summary>颜色(HDR 线性, 可超过1.0)。</summary> |
| `float Opacity = 0.8f` | 74 | summary>不透明度(0~1)。</summary> |
| `float Rotation = 0.0f` | 77 | summary>旋转角度(弧度)。</summary> |
| `float AspectStretch = 1.0f` | 80 | summary>宽高比拉伸(>1 横向拉伸, &lt;1 纵向拉伸)。</summary> |
| `float Dispersion = 0.0f` | 83 | summary>色散强度(不同波长偏移量, 0=无色散)。</summary> |
| `RHITexture? Texture` | 86 | summary>纹理引用(可为 null, 使用程序化形状)。</summary> |
| `float TextureTiling = 1.0f` | 89 | summary>纹理平铺次数。</summary> |
| `bool DistanceAttenuation = true` | 92 | summary>是否随光源距离衰减。</summary> |
| `float IntensityMultiplier = 1.0f` | 95 | summary>元素独立的强度乘数。</summary> |

#### `YamaEngine.Rendering.LensFlareAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LensFlareSystem.cs:102`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 镜头眩光资产: 一组眩光元素与全局参数的集合，可挂载到光源实体上。 / 一个资产描述某类光源(如太阳、聚光灯)的完整眩光外观。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "LensFlareAsset"` | 105 | summary>资产名称。</summary> |
| `List<LensFlareElement> Elements = new()` | 108 | summary>眩光元素列表。</summary> |
| `float GlobalIntensity = 1.0f` | 111 | summary>全局强度乘数。</summary> |
| `float GlobalDispersion = 0.3f` | 114 | summary>全局色散强度(影响所有 Ghost/Ring 元素)。</summary> |
| `float MaxScreenRadius = 1.5f` | 117 | summary>光源到屏幕中心距离的最大影响半径(归一化)。</summary> |
| `float OffscreenFalloff = 0.3f` | 120 | summary>光源在屏幕外时的衰减起始(归一化屏幕半径)。</summary> |
| `bool EnableDistanceAttenuation = true` | 123 | summary>是否启用距离衰减。</summary> |
| `static LensFlareAsset CreateDefaultSunFlare()` | 126 | summary>创建一个默认的太阳眩光资产。</summary> |

#### `YamaEngine.Rendering.LensFlareComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/LensFlareSystem.cs:181`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 镜头眩光组件(ECS): 挂载到光源实体上，声明该光源产生眩光及其参数。 / 通过 ECS 查询所有携带此组件的实体即可获得需要渲染眩光的光源列表。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LightEntityId` | 184 | summary>关联的光源实体 Id(通常与挂载本组件的实体相同)。</summary> |
| `LensFlareAsset? Asset` | 187 | summary>眩光资产引用(可为 null, 使用默认)。</summary> |
| `float Intensity` | 190 | summary>眩光强度乘数(与资产全局强度、Bloom 联动相乘)。</summary> |
| `bool IsVisible` | 193 | summary>是否可见(可被遮挡/开关)。</summary> |
| `bool UseLightColor` | 196 | summary>是否使用光源自身的颜色作为眩光颜色。</summary> |
| `float MaxDistance` | 199 | summary>最大可见距离(世界单位, 超过则不渲染)。</summary> |
| `bool EnableOcclusion` | 202 | summary>是否启用遮挡检测。</summary> |
| `float OcclusionSampleRadius` | 205 | summary>遮挡采样半径(屏幕空间像素, 用于部分遮挡渐变)。</summary> |

#### `YamaEngine.Rendering.LensDirtTexture`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LensFlareSystem.cs:213`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 镜头污渍纹理: 全屏屏幕蒙版，模拟镜头表面灰尘/水渍/划痕。 / 眩光元素会以污渍纹理为权重进行扩散，使眩光呈现不规则形态而非均匀圆盘。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? Texture` | 216 | summary>污渍纹理(RHI 纹理)。</summary> |
| `float Intensity` | 219 | summary>污渍强度(0=无污渍, 1=完全污渍)。</summary> |
| `float SpreadScale` | 222 | summary>污渍影响眩光的扩散范围乘数。</summary> |
| `LensDirtTexture(RHIDevice device)` | 227 | summary>构造。</summary> |
| `void SetTexture(RHITexture texture)` | 233 | summary>从已有纹理设置污渍。</summary> |
| `void GenerateDefault(int width = 256, int height = 256)` | 240 | summary>程序化生成默认污渍纹理(低分辨率噪声)。</summary> |
| `void Dispose()` | 255 | summary>释放。</summary> |

#### `YamaEngine.Rendering.AnamorphicFlare`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LensFlareSystem.cs:266`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 变形宽银幕眩光: 水平拉伸的蓝色光带，模拟变形宽银幕(anamorphic)镜头的 / 柱面光学畸变产生的横向光条。常用于电影感画面(如 JJ Abrams 风格)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float HorizontalStretch = 8.0f` | 269 | summary>光带水平拉伸倍数(越大越细长)。</summary> |
| `Vector3 Color = new(0.3f, 0.5f, 1.0f)` | 272 | summary>光带颜色(默认偏蓝)。</summary> |
| `float Intensity = 0.6f` | 275 | summary>光带强度。</summary> |
| `float VerticalWidth = 0.02f` | 278 | summary>光带垂直宽度(归一化)。</summary> |
| `float Softness = 3.0f` | 281 | summary>光带柔和度(高斯模糊半径)。</summary> |
| `bool EnableSecondaryBand = true` | 284 | summary>是否启用次级光带(蓝/青/品红三色错位)。</summary> |
| `AnamorphicFlareParams GetParams()` | 287 | summary>将变形眩光参数转换为可着色器使用的结构。</summary> |

#### `YamaEngine.Rendering.AnamorphicFlareParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/LensFlareSystem.cs:300`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float HorizontalStretch` | 302 |  |
| `float Intensity` | 303 |  |
| `float VerticalWidth` | 304 |  |
| `float Softness` | 305 |  |
| `Vector3 Color` | 306 |  |
| `int EnableSecondary` | 307 |  |

#### `YamaEngine.Rendering.LensFlareOcclusion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LensFlareSystem.cs:316`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 镜头眩光遮挡查询: 使用层次化 Z 缓冲(HZB)的多级 mip 进行渐进式精度遮挡检测。 / 思路: 先在低分辨率 mip(粗粒度)快速判断光源是否完全可见/完全遮挡，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? HzbTexture` | 319 | summary>HZB 纹理(多级 mip 的层次化深度)。</summary> |
| `RHITexture? DepthTexture` | 322 | summary>深度纹理(全分辨率)。</summary> |
| `int MaxMipLevels` | 325 | summary>最大 mip 级别数。</summary> |
| `int CoarseMipStart` | 328 | summary>初始粗粒度 mip(从最粗开始)。</summary> |
| `float EdgeFalloff` | 331 | summary>部分遮挡渐变宽度(归一化)。</summary> |
| `int SampleCount` | 334 | summary>采样次数(沿光源周围环形采样)。</summary> |
| `float SampleRadius` | 337 | summary>采样半径(屏幕空间, 归一化)。</summary> |
| `float QueryVisibility(Vector2 screenPos)` | 345 | summary> |

#### `YamaEngine.Rendering.LensFlarePerLightCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/LensFlareSystem.cs:390`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 ScreenPos` | 393 | summary>光源屏幕位置(NDC, [-1,1])。</summary> |
| `Vector2 ScreenDir` | 395 | summary>屏幕中心到光源的方向(归一化)。</summary> |
| `float ScreenDist` | 397 | summary>光源到屏幕中心的距离(归一化)。</summary> |
| `float Intensity` | 399 | summary>整体强度。</summary> |
| `float Visibility` | 401 | summary>可见度(遮挡)。</summary> |
| `float Dispersion` | 403 | summary>色散全局强度。</summary> |
| `float BloomContribution` | 405 | summary>Bloom 联动强度。</summary> |
| `Vector2 InvResolution` | 407 | summary>逆分辨率。</summary> |
| `Vector3 LightColor` | 409 | summary>光源颜色。</summary> |
| `int ElementCount` | 411 | summary>元素数量。</summary> |
| `int HasDirtTexture` | 413 | summary>是否启用污渍纹理。</summary> |
| `float DirtIntensity` | 415 | summary>污渍强度。</summary> |
| `float DirtSpread` | 417 | summary>污渍扩散。</summary> |
| `float Pad0, Pad1` | 419 | summary>填充。</summary> |

#### `YamaEngine.Rendering.LensFlareElementCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/LensFlareSystem.cs:424`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Type` | 426 |  |
| `float Position` | 427 |  |
| `float Size` | 428 |  |
| `float Opacity` | 429 |  |
| `Vector3 Color` | 430 |  |
| `float Rotation` | 431 |  |
| `float AspectStretch` | 432 |  |
| `float Dispersion` | 433 |  |
| `float IntensityMultiplier` | 434 |  |
| `float TextureTiling` | 435 |  |
| `int HasTexture` | 436 |  |
| `int DistanceAttenuation` | 437 |  |
| `float Pad0` | 438 |  |

#### `YamaEngine.Rendering.LensFlareRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LensFlareSystem.cs:445`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 镜头眩光渲染器: 核心系统，负责收集光源、计算屏幕位置、遮挡检测、 / 绘制眩光元素、色散、Bloom 联动与污渍调制。每帧由 PostProcessingStack 调用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LensFlareOcclusion Occlusion` | 465 | summary>遮挡查询器。</summary> |
| `LensDirtTexture? DirtTexture` | 467 | summary>镜头污渍纹理。</summary> |
| `AnamorphicFlare Anamorphic` | 473 | summary>变形宽银幕眩光。</summary> |
| `float CurrentBloomIntensity` | 475 | summary>当前 Bloom 强度(由 PostProcessingStack 反馈)。</summary> |
| `RHITexture? FlareAccumTexture` | 481 | summary>眩光累积纹理。</summary> |
| `LensFlareRenderer(RHIDevice device)` | 484 | summary>构造。</summary> |
| `void Initialize(int width, int height)` | 490 | summary>初始化 GPU 资源与管线。</summary> |
| `void Resize(int width, int height)` | 559 | summary>窗口尺寸变化。</summary> |
| `bool ComputeScreenPosition(Vector3 lightWorldPos, in Matrix4x4 viewProj,` | 577 | summary> |
| `void Render(RHICommandList cmdList, EntityComponentSystem ecs,` | 610 | summary> |
| `static void RegisterFlare(EntityComponentSystem ecs, int entityId,` | 821 | summary> |
| `void Dispose()` | 839 | summary>释放。</summary> |

### 源文件 `YamaEngine/Rendering/LightResolveProcessor.cs`

该文件 514 行；下列 12 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Numerics`, `System.Runtime.InteropServices`, `System.Text`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.LightResolveMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/LightResolveProcessor.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>延迟光照模式。</summary>

#### `YamaEngine.Rendering.LightResolveConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LightResolveProcessor.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>延迟光照配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LightResolveMode Mode = LightResolveMode.Tiled` | 39 |  |
| `int TileSize = 16` | 40 |  |
| `int ClusterZSlices = 32` | 41 |  |
| `int MaxLightsPerTile = 128` | 42 |  |
| `int MaxLightsPerCluster = 64` | 43 |  |
| `bool EnableShadows = true` | 44 |  |
| `bool EnableSSS = true` | 45 |  |
| `bool EnableClearCoat = true` | 46 |  |
| `bool EnableAnisotropy = true` | 47 |  |
| `bool EnableIBL = true` | 48 |  |
| `float IBLIntensity = 1.0f` | 49 |  |
| `bool UseComputeShader = true` | 50 |  |
| `bool EnableSpecular = true` | 51 |  |
| `bool EnableDiffuse = true` | 52 |  |
| `int MaxTotalLights = 4096` | 53 |  |
| `bool DebugLightCount = false` | 54 |  |
| `bool DebugHeatmap = false` | 55 |  |
| `static LightResolveConfig TiledDefault` | 56 |  |
| `static LightResolveConfig ClusteredDefault` | 57 |  |
| `static LightResolveConfig HighQuality` | 58 |  |
| `static LightResolveConfig Performance` | 59 |  |

#### `YamaEngine.Rendering.LightResolveCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/LightResolveProcessor.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 InvViewProj` | 66 |  |
| `Vector3 CameraPos` | 67 |  |
| `float NearPlane` | 68 |  |
| `float FarPlane` | 69 |  |
| `Vector2 ScreenSize` | 70 |  |
| `Vector2 InvScreenSize` | 71 |  |
| `Vector2 TileSize` | 72 |  |
| `Vector2 InvTileSize` | 73 |  |
| `Vector2 TileCount` | 74 |  |
| `float ClusterZScale` | 75 |  |
| `float ClusterZBias` | 76 |  |
| `int ClusterZCount` | 77 |  |
| `int MaxLightsPerTile` | 78 |  |
| `int LightCount` | 79 |  |
| `int EnableShadows` | 80 |  |
| `int EnableIBL` | 81 |  |
| `float IBLIntensity` | 82 |  |
| `Vector3 Padding0` | 83 |  |
| `int ShadingModelMode` | 84 |  |

#### `YamaEngine.Rendering.TiledLightData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/LightResolveProcessor.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint LightCount` | 91 |  |
| `uint LightOffset` | 92 |  |
| `uint Pad0` | 93 |  |
| `uint Pad1` | 94 |  |

#### `YamaEngine.Rendering.LightingResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/LightResolveProcessor.cs:99`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Diffuse` | 101 |  |
| `Vector3 Specular` | 102 |  |
| `float SpecularIntensity` | 103 |  |
| `Vector3 Emissive` | 104 |  |
| `float AO` | 105 |  |

#### `YamaEngine.Rendering.BRDFUtility`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/LightResolveProcessor.cs:113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>BRDF 计算工具。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float GGX_NDF(float NdotH, float roughness)` | 116 | summary>GGX Normal Distribution Function。</summary> |
| `static float SmithGGX_G(float NdotV, float NdotL, float roughness)` | 125 | summary>Smith GGX Geometry Function (height-correlated)。</summary> |
| `static Vector3 FresnelSchlick(float cosTheta, Vector3 F0)` | 135 | summary>Fresnel-Schlick Approximation。</summary> |
| `static Vector3 FresnelSchlickRoughness(float cosTheta, Vector3 F0, float roughness)` | 142 | summary>Fresnel-Schlick with roughness。</summary> |
| `static Vector3 CookTorranceSpecular(float NdotL, float NdotV, float NdotH, float HdotV,` | 149 | summary>Full Cook-Torrance Specular。</summary> |
| `static Vector3 LambertDiffuse(Vector3 albedo, Vector3 lc, float li, float NdotL)` | 160 | summary>Lambert Diffuse。</summary> |
| `static float CharlieNDF(float NdotH, float roughness)` | 166 | summary>Charlie NDF (cloth/sheen)。</summary> |
| `static float AshikhminDiffuse(float NdotL, float NdotV, float roughness)` | 175 | summary>Ashikhmin diffuse (布料)。</summary> |
| `static float DisneyDiffuse(float NdotL, float NdotV, float NdotH, float roughness)` | 184 | summary>Disney Diffuse (Burley)。</summary> |
| `static void ComputeBRDF(Vector3 N, Vector3 V, Vector3 L, Vector3 albedo, Vector3 F0,` | 193 | summary>Cook-Torrance BRDF 完整计算。</summary> |

#### `YamaEngine.Rendering.TiledLightCuller`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LightResolveProcessor.cs:221`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Tiled 光照剔除器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TileCountX` | 228 |  |
| `int TileCountY` | 229 |  |
| `TiledLightData[] TileData` | 230 |  |
| `uint[] LightIndexList` | 231 |  |
| `TiledLightCuller(LightResolveConfig config)` | 233 |  |
| `void Init(int screenWidth, int screenHeight)` | 235 |  |
| `void CullLights(GPULight[] lights, Matrix4x4 invViewProj, int sw, int sh)` | 245 | summary>CPU 端光源剔除（debug 用，生产环境用 compute shader）。</summary> |
| `float GetAverageLightsPerTile()` | 277 |  |

#### `YamaEngine.Rendering.ClusterDeferredLightCuller`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LightResolveProcessor.cs:286`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Cluster 延迟光照剔除器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GPUClusterData[] ClusterData` | 292 |  |
| `uint[] LightIndices` | 293 |  |
| `ClusterDeferredLightCuller(LightResolveConfig config)` | 295 |  |
| `void Init(int sw, int sh)` | 297 |  |
| `void CullLights(GPULight[] lights, float near, float far)` | 307 |  |

#### `YamaEngine.Rendering.LightResolveStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/LightResolveProcessor.cs:333`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>延迟光照统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `double LightCullTimeMs, ShadingTimeMs, TotalTimeMs` | 335 |  |
| `int TileCount, TotalLights, DispatchCount` | 336 |  |
| `float AvgLightsPerTile` | 337 |  |
| `ulong MemoryBytes` | 338 |  |

#### `YamaEngine.Rendering.LightResolveProcessor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LightResolveProcessor.cs:342`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>yama延迟光照处理器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LightResolveConfig Config` | 353 |  |
| `LightResolveStats LastStats` | 354 |  |
| `RHITexture? OutputDiffuse` | 355 |  |
| `RHITexture? OutputSpecular` | 356 |  |
| `LightResolveProcessor(RHIDevice device, LightResolveConfig? config = null)` | 358 |  |
| `void Resize(int w, int h)` | 366 |  |
| `void Process(RHICommandList cmd, GeometryBufferResources geometrybuffer, GPULight[] lights, Matrix4x4 invViewProj, Vector3 camPos, float near, float far)` | 381 | summary>执行延迟光照计算。</summary> |
| `string GetDebugInfo()` | 441 |  |
| `void Dispose()` | 447 |  |

#### `YamaEngine.Rendering.DeferredComposite`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LightResolveProcessor.cs:456`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>延迟光照合成器：把 diffuse + specular + emissive 合成到最终颜色。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DeferredComposite(RHIDevice device)` | 462 |  |
| `void Initialize(int w, int h)` | 464 |  |
| `void Composite(RHICommandList cmd, RHITexture diffuse, RHITexture specular, RHITexture emissiveGeometryBuffer, RHITexture output)` | 471 | summary>合成 GeometryBuffer + 光照结果到最终颜色输出。</summary> |

#### `YamaEngine.Rendering.DeferredIBL`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LightResolveProcessor.cs:484`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>IBL (Image Based Lighting) 集成到延迟光照。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Intensity` | 492 |  |
| `RHITexture? IrradianceMap` | 493 |  |
| `RHITexture? PrefilterEnvMap` | 494 |  |
| `RHITexture? BRDFLUT` | 495 |  |
| `DeferredIBL(RHIDevice device)` | 497 |  |
| `void SetEnvironmentMaps(RHITexture irradiance, RHITexture prefilter, RHITexture brdfLut)` | 499 |  |
| `void BindToCompute(RHICommandList cmd, int startSlot)` | 507 | summary>在延迟光照 compute shader 中绑定 IBL 纹理。</summary> |

### 源文件 `YamaEngine/Rendering/LightweightLightingSystem.cs`

该文件 934 行；下列 11 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Rendering.LightingQualityLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/LightweightLightingSystem.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 光效质量等级 —— 根据硬件自动选择 / /summary>

#### `YamaEngine.Rendering.LightweightLightingConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LightweightLightingSystem.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 轻量光效系统配置 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LightingQualityLevel Quality = LightingQualityLevel.Medium` | 56 | summary>质量等级</summary> |
| `float ResolutionScale = 0.5f` | 59 | summary>渲染分辨率缩放 (1.0=全分辨率, 0.5=半分辨率)</summary> |
| `bool EnableGodRays = true` | 62 |  |
| `int GodRaySamples = 24;          // 径向采样数 (16~64)` | 63 |  |
| `float GodRayDecay = 0.95f;      // 每次采样衰减` | 64 |  |
| `float GodRayExposure = 0.3f;    // 强度` | 65 |  |
| `float GodRayDensity = 0.8f;     // 采样间距` | 66 |  |
| `bool EnableLensFlare = true` | 69 |  |
| `int LensFlareGhosts = 4;        // 鬼影数量` | 70 |  |
| `float LensFlareIntensity = 0.5f` | 71 |  |
| `float LensFlareThreshold = 0.9f; // 亮度阈值` | 72 |  |
| `bool EnableColorGrading = true` | 75 |  |
| `float LUTIntensity = 1.0f;       // LUT 混合强度` | 76 |  |
| `bool EnableBloom = true` | 79 |  |
| `float BloomThreshold = 0.8f` | 80 |  |
| `float BloomIntensity = 0.4f` | 81 |  |
| `int BloomMipLevels = 4;         // 降采样层数` | 82 |  |
| `float BloomRadius = 0.5f;        // 模糊半径` | 83 |  |
| `bool EnableLightBeam = true` | 86 |  |
| `int LightBeamSamples = 16` | 87 |  |
| `float LightBeamIntensity = 0.3f` | 88 |  |
| `bool EnableAtmosphere = true` | 91 |  |
| `float AtmosphereIntensity = 0.5f` | 92 |  |
| `bool EnableToneMapping = true` | 95 |  |
| `float Exposure = 1.0f` | 96 |  |
| `static LightweightLightingConfig AutoDetect(int vramMB, int coreCount)` | 101 | summary> |

#### `YamaEngine.Rendering.ScreenSpaceGodRays`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LightweightLightingSystem.cs:171`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 屏幕空间体积光 —— 径向模糊法 / 从太阳位置向屏幕中心做径向采样, 累积亮度, 产生光束效果

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 SunScreenPosition` | 175 |  |
| `Vector3 SunColor` | 176 |  |
| `ScreenSpaceGodRays(LightweightLightingConfig config)` | 178 |  |
| `Vector3 ComputeGodRays(` | 187 | summary> |

#### `YamaEngine.Rendering.LightweightLensFlare`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LightweightLightingSystem.cs:238`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 轻量镜头光晕 —— 沿光轴分布的鬼影 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 LightScreenPosition` | 242 |  |
| `Vector3 LightColor` | 243 |  |
| `LightweightLensFlare(LightweightLightingConfig config)` | 248 |  |
| `Vector3 ComputeFlare(Vector2 uv, float sourceIntensity, bool isOccluded)` | 269 | summary> |

#### `YamaEngine.Rendering.LUTColorGrading`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LightweightLightingSystem.cs:315`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / LUT 色彩分级 —— 使用预计算查找表进行色彩映射 / 性能: 每像素一次 3D 纹理采样, 极低开销

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Exposure` | 322 |  |
| `float Contrast` | 323 |  |
| `float Saturation` | 324 |  |
| `Vector3 Temperature` | 325 |  |
| `Vector3 Tint` | 326 |  |
| `float Lift` | 327 |  |
| `float Gamma` | 328 |  |
| `float Gain` | 329 |  |
| `LUTColorGrading(LightweightLightingConfig config)` | 331 |  |
| `void UpdateLUT()` | 358 | summary> |
| `Vector3 SampleLUT(Vector3 color)` | 413 | summary> |
| `void LoadPreset(ColorGradingPreset preset)` | 454 | summary> |

#### `YamaEngine.Rendering.ColorGradingPreset`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/LightweightLightingSystem.cs:494`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>色彩分级预设</summary>

#### `YamaEngine.Rendering.VolumetricLightBeam`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LightweightLightingSystem.cs:511`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 体积光束 —— 聚光灯体积光, 使用 2D 距离场近似 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 LightPosition` | 515 |  |
| `Vector3 LightDirection` | 516 |  |
| `float ConeAngle` | 517 |  |
| `float Range` | 518 |  |
| `Vector3 LightColor` | 519 |  |
| `float Intensity` | 520 |  |
| `float VolumetricIntensity` | 521 |  |
| `VolumetricLightBeam(LightweightLightingConfig config)` | 523 |  |
| `Vector3 ComputeBeamContribution(Vector3 worldPos)` | 532 | summary> |

#### `YamaEngine.Rendering.AtmosphericScatteringApprox`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LightweightLightingSystem.cs:573`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 简化大气散射 —— 基于高度和视角方向的近似 / 不使用完整的 Preetham/Hosek 模型, 而是使用查表近似

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 SunDirection` | 577 |  |
| `Vector3 SunColor` | 578 |  |
| `float SunIntensity` | 579 |  |
| `float RayleighCoefficient` | 582 |  |
| `float MieCoefficient` | 583 |  |
| `float PlanetRadius` | 584 |  |
| `float AtmosphereHeight` | 585 |  |
| `Vector3 ZenithColor` | 588 |  |
| `Vector3 HorizonColor` | 589 |  |
| `AtmosphericScatteringApprox(LightweightLightingConfig config)` | 591 |  |
| `Vector3 ComputeSkyColor(Vector3 viewDir)` | 599 | summary> |
| `Vector3 ComputeFogColor(Vector3 viewDir, float distance, float height)` | 634 | summary> |

#### `YamaEngine.Rendering.LightweightBloom`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LightweightLightingSystem.cs:658`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 轻量泛光 —— 降采样 + 高斯模糊 + 合成 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LightweightBloom(LightweightLightingConfig config)` | 662 |  |
| `Vector3[] Downsample(Vector3[] source, int srcW, int srcH, int targetLevel)` | 670 | summary> |
| `Vector3[] GaussianBlur(Vector3[] source, int w, int h, float radius)` | 719 | summary> |
| `Vector3 Composite(Vector3 source, Vector3 bloom)` | 771 | summary> |

#### `YamaEngine.Rendering.ToneMapper`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/LightweightLightingSystem.cs:784`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 色调映射 —— HDR 到 LDR 转换 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 ACESFilm(Vector3 color, float exposure)` | 787 | summary>ACES 电影色调映射</summary> |
| `static Vector3 Reinhard(Vector3 color, float exposure)` | 802 | summary>Reinhard 色调映射 (更简单更快)</summary> |
| `static Vector3 Linear(Vector3 color, float exposure)` | 809 | summary>线性色调映射 (最简单)</summary> |

#### `YamaEngine.Rendering.LightweightLightingPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LightweightLightingSystem.cs:823`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 轻量光效管线 —— 整合所有光效, 按顺序执行 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScreenSpaceGodRays GodRays` | 826 |  |
| `LightweightLensFlare LensFlare` | 827 |  |
| `LUTColorGrading ColorGrading` | 828 |  |
| `VolumetricLightBeam LightBeam` | 829 |  |
| `AtmosphericScatteringApprox Atmosphere` | 830 |  |
| `LightweightBloom Bloom` | 831 |  |
| `LightweightLightingConfig Config` | 833 |  |
| `LightweightLightingPipeline(LightweightLightingConfig? config = null)` | 835 |  |
| `Vector3 ProcessPixel(` | 849 | summary> |
| `float EstimateCostMS(int width, int height)` | 905 | summary> |

### 源文件 `YamaEngine/Rendering/LumenGlobalIllumination.cs`

该文件 1327 行；下列 10 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.LumenQualityLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/LumenGlobalIllumination.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Lumen GI 质量档位。</summary>

#### `YamaEngine.Rendering.LumenGIConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LumenGlobalIllumination.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Lumen GI 配置参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LumenQualityLevel Quality = LumenQualityLevel.High` | 36 | summary>GI 质量档位。</summary> |
| `int SurfaceCacheResolution = 512` | 40 | summary>体素化深度缓存分辨率 (每轴)。</summary> |
| `int SurfaceCacheAtlasSize = 2048` | 42 | summary>表面缓存 Atlas 分辨率。</summary> |
| `int SurfaceCacheMipLevels = 8` | 44 | summary>表面缓存 Mip 链级数。</summary> |
| `int SurfaceCacheUpdateBudget = 65536` | 46 | summary>表面缓存更新每帧最大 texel 数。</summary> |
| `Vector3 ProbeGridResolution = new(24, 12, 24)` | 50 | summary>探针网格分辨率 (每轴探针数)。</summary> |
| `Vector3 ProbeGridExtent = new(80, 40, 80)` | 52 | summary>探针网格世界范围。</summary> |
| `int ProbeRayCount = 128` | 54 | summary>每探针射线数。</summary> |
| `int ProbeUpdateBudget = 64` | 56 | summary>每帧探针更新预算。</summary> |
| `int ProbeOctahedralSize = 8` | 58 | summary>探针八面体图分辨率。</summary> |
| `int RTGIRaysPerPixel = 1` | 62 | summary>每像素 RTGI 射线数。</summary> |
| `float RTGIMaxRayLength = 12.0f` | 64 | summary>短射线最大长度 (世界单位)。</summary> |
| `int RTGIRayMarchSteps = 16` | 66 | summary>RTGI ray-march 步数。</summary> |
| `int TemporalHistoryFrames = 8` | 70 | summary>时序累积历史帧数。</summary> |
| `float TemporalAlpha = 0.92f` | 72 | summary>时序累积基础 alpha。</summary> |
| `int BilateralFilterRadius = 3` | 74 | summary>双边滤波半径。</summary> |
| `int SvgfIterations = 4` | 76 | summary>SVGF atrous 迭代次数。</summary> |
| `float IndirectDiffuseIntensity = 1.0f` | 80 | summary>间接漫反射强度。</summary> |
| `float IndirectSpecularIntensity = 0.8f` | 82 | summary>间接镜面反射强度。</summary> |
| `float AOIntensity = 1.2f` | 84 | summary>AO 强度。</summary> |
| `Vector3 SkyLightColor = new(0.4f, 0.6f, 1.0f)` | 86 | summary>天空光颜色 (线性 HDR)。</summary> |
| `float SkyLightIntensity = 1.0f` | 88 | summary>天空光强度。</summary> |
| `void ApplyQualityPreset(LumenQualityLevel q)` | 91 | summary>应用质量预设。</summary> |

#### `YamaEngine.Rendering.OctahedralParameterization`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/LumenGlobalIllumination.cs:123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 八面体参数化 (Octahedral Parameterization): 将单位球面方向编码到 2D 纹理坐标, / 用于辐照度探针的紧凑存储。相比球面投影无极点畸变。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector2 Encode(Vector3 dir)` | 126 | summary>将单位方向向量编码为 [0,1]² 的 UV 坐标。</summary> |
| `static Vector3 Decode(Vector2 uv)` | 143 | summary>将 [0,1]² UV 坐标解码为单位方向向量。</summary> |
| `static Vector3[] GenerateUniformDirections(int count, uint seed = 0)` | 157 | summary>生成均匀分布在球面上的八面体采样方向。</summary> |

#### `YamaEngine.Rendering.LumenSurfaceCache`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LumenGlobalIllumination.cs:184`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 表面缓存: 环绕相机的体素化深度缓存, 缓存场景表面的 Albedo/Normal/直接光照。 / 使用 8 级 Mip 链支持远距离辐照度查询, 是 Lumen GI 的近场数据源。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int VoxelResolution` | 211 | summary>体素缓存分辨率。</summary> |
| `int AtlasSize` | 213 | summary>Atlas 分辨率。</summary> |
| `int AllocatedPages` | 215 | summary>当前已分配页数。</summary> |

#### `YamaEngine.Rendering.SurfaceCachePage`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/LumenGlobalIllumination.cs:219`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong MeshInstanceId` | 221 |  |
| `int PageSlot` | 222 |  |
| `int TexelOffsetX` | 223 |  |
| `int TexelOffsetY` | 224 |  |
| `int TexelWidth` | 225 |  |
| `int TexelHeight` | 226 |  |
| `uint LastUpdateFrame` | 227 |  |
| `float DistanceToCamera` | 228 |  |
| `LumenSurfaceCache(RHIDevice device, LumenGIConfig config)` | 231 |  |
| `void Initialize()` | 238 | summary>分配 GPU 资源。</summary> |
| `void Update(RHICommandList cmdList, RHITexture gbufferAlbedo, RHITexture gbufferNormal,` | 326 | summary>更新表面缓存: 从 GBuffer 采样表面参数, 体素化深度。</summary> |
| `SurfaceCachePage AllocatePage(ulong meshInstanceId, float distanceToCamera, uint frameIndex)` | 405 | summary>为 mesh 实例分配表面缓存页。</summary> |
| `Vector3 QueryRadiosityRayMarch(Vector3 origin, Vector3 direction, float maxDistance)` | 460 | summary>通过 ray-march 查询表面缓存辐照度。</summary> |
| `void Dispose()` | 510 | summary>释放 GPU 资源。</summary> |

#### `YamaEngine.Rendering.LumenIrradianceProbe`

- 类别：`public unsafe struct`
- 声明位置：`YamaEngine/Rendering/LumenGlobalIllumination.cs:533`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `fixed float ShCoefficients[27]` | 536 | summary>球谐系数 (9 x 3 = 27 floats)。</summary> |
| `float MeanDepth` | 538 | summary>平均深度 (背面投影遮挡测试)。</summary> |
| `float DepthVariance` | 540 | summary>深度方差。</summary> |
| `uint SampleCount` | 542 | summary>累计采样数。</summary> |
| `uint LastUpdateFrame` | 544 | summary>最后更新帧号。</summary> |
| `uint IsActive` | 546 | summary>是否激活。</summary> |
| `void Accumulate(in Vector3 dir, in Vector3 radiance)` | 549 | summary>累加 SH 样本。</summary> |
| `readonly Vector3 EvaluateIrradiance(in Vector3 dir)` | 562 | summary>评估方向辐照度 (从 SH 重建)。</summary> |
| `void Normalize()` | 576 | summary>归一化 (除以采样数)。</summary> |

#### `YamaEngine.Rendering.LumenProbeField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LumenGlobalIllumination.cs:605`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 辐照度探针场: 均匀网格布局的辐照度探针, 使用八面体参数化存储辐照度。 / 优先更新相机附近探针, 通过三线性+权重混合插值查询。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 GridResolution` | 619 | summary>网格分辨率。</summary> |
| `Vector3 GridExtent` | 621 | summary>世界范围。</summary> |
| `int ProbeCount` | 623 | summary>探针总数。</summary> |
| `LumenProbeField(RHIDevice device, LumenGIConfig config)` | 625 |  |
| `void Initialize()` | 636 | summary>分配 GPU 资源。</summary> |
| `void RequestProbeUpdates(Vector3 cameraPos, uint frameIndex)` | 671 | summary>请求更新探针: 按到相机距离建立优先级。</summary> |
| `void UpdateProbes(RHICommandList cmdList, LumenSurfaceCache surfaceCache, uint frameIndex)` | 693 | summary>更新探针: 从表面缓存采样, 累加 SH。</summary> |
| `Vector3 SampleIrradiance(in Vector3 worldPos, in Vector3 normal)` | 755 | summary>查询某位置的辐照度 (三线性 + 权重混合)。</summary> |
| `float SampleAmbientOcclusion(in Vector3 worldPos, in Vector3 normal)` | 803 | summary>采样环境光遮蔽 (AO)。</summary> |
| `void Dispose()` | 834 |  |

#### `YamaEngine.Rendering.LumenDenoiser`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LumenGlobalIllumination.cs:851`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Lumen 时空降噪器: 时序累积(8帧历史缓冲), 双边滤波(Edge-Preserving), / SVGF 变体 atrous 滤波, 亏格修复(基于深度的失效检测)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LumenDenoiser(RHIDevice device, LumenGIConfig config)` | 860 |  |
| `void Initialize(int width, int height)` | 868 | summary>分配历史缓冲资源。</summary> |
| `void TemporalAccumulate(RHICommandList cmdList, RHITexture currentInput,` | 893 | summary>时序累积: 加权混合当前帧与历史帧。</summary> |
| `bool DetectDisocclusion(float currentDepth, float historyDepth, float threshold)` | 918 | summary>亏格修复: 基于深度检测历史失效区域。</summary> |
| `void BilateralFilter(RHICommandList cmdList, RHITexture input, RHITexture output,` | 924 | summary>双边空间滤波 (Edge-Preserving)。</summary> |
| `void SvgfAtrousFilter(RHICommandList cmdList, RHITexture input, RHITexture output,` | 942 | summary>SVGF atrous 小波滤波 (多级迭代)。</summary> |
| `static float BilateralWeight(float depthDiff, float normalDiff, float colorDiff,` | 963 | summary>计算双边滤波权重 (CPU 侧逻辑, GPU 着色器使用相同公式)。</summary> |
| `void Dispose()` | 972 |  |

#### `YamaEngine.Rendering.LumenGlobalIllumination`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/LumenGlobalIllumination.cs:989`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Lumen 风格全局光照主系统。组合表面缓存、探针场、RTGI 和降噪器, / 生成最终的间接漫反射、间接镜面反射和环境光遮蔽。

#### `YamaEngine.Rendering.LumenConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/LumenGlobalIllumination.cs:1011`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：37
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewMatrix` | 1013 |  |
| `Matrix4x4 InvViewMatrix` | 1014 |  |
| `Matrix4x4 ProjMatrix` | 1015 |  |
| `Matrix4x4 InvProjMatrix` | 1016 |  |
| `Matrix4x4 ViewProjMatrix` | 1017 |  |
| `Matrix4x4 InvViewProjMatrix` | 1018 |  |
| `Matrix4x4 PrevViewProjMatrix` | 1019 |  |
| `Vector3 CameraPos` | 1020 |  |
| `float RTGIMaxRayLength` | 1021 |  |
| `Vector3 ProbeGridOrigin` | 1022 |  |
| `Vector3 ProbeGridExtent` | 1024 |  |
| `Vector3 ProbeGridResolution` | 1026 |  |
| `float TemporalAlpha` | 1028 |  |
| `float IndirectDiffuseIntensity` | 1029 |  |
| `float IndirectSpecularIntensity` | 1030 |  |
| `float AOIntensity` | 1031 |  |
| `Vector3 SkyLightColor` | 1032 |  |
| `float SkyLightIntensity` | 1033 |  |
| `uint FrameIndex` | 1034 |  |
| `float VoxelSize` | 1035 |  |
| `float VoxelResolution` | 1036 |  |
| `uint ProbeUpdateBudget` | 1037 |  |
| `LumenGIConfig Config` | 1041 | summary>配置。</summary> |
| `LumenSurfaceCache SurfaceCache` | 1043 | summary>表面缓存。</summary> |
| `LumenProbeField ProbeField` | 1045 | summary>探针场。</summary> |
| `LumenDenoiser Denoiser` | 1047 | summary>降噪器。</summary> |
| `RHITexture? IndirectDiffuse` | 1049 | summary>间接漫反射纹理。</summary> |
| `RHITexture? IndirectSpecular` | 1051 | summary>间接镜面反射纹理。</summary> |
| `RHITexture? AmbientOcclusion` | 1053 | summary>环境光遮蔽纹理。</summary> |
| `LumenGlobalIllumination(RHIDevice device, LumenGIConfig? config = null)` | 1055 |  |
| `void Initialize(int renderWidth, int renderHeight)` | 1065 | summary>初始化所有子系统。</summary> |
| `void Update(RHICommandList cmdList, in CameraData camera,` | 1132 | summary>执行完整的 Lumen GI 帧更新。</summary> |
| `(Vector3 diffuse, Vector3 specular, float ao) ComposePixelLighting(` | 1217 | summary> |
| `static Vector3 ImportanceSampleGGX(Vector2 xi, in Vector3 normal, float roughness)` | 1244 | summary>重要性采样: BRDF 采样方向 (GGX 微表面模型)。</summary> |
| `static Vector3 ImportanceSampleCosineHemisphere(Vector2 xi, in Vector3 normal)` | 1265 | summary>重要性采样: 光源采样方向 (余弦加权半球)。</summary> |
| `void UpdateConstants(in CameraData camera, uint frameIndex)` | 1281 | summary>上传常量缓冲。</summary> |
| `void Dispose()` | 1313 |  |

### 源文件 `YamaEngine/Rendering/MaterialSystem.cs`

该文件 477 行；下列 5 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.RHI`, `YamaEngine.ShaderGraph`

#### `YamaEngine.Rendering.MaterialTextureType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/MaterialSystem.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / PBR 工作流中支持的纹理类型。 / /summary>

#### `YamaEngine.Rendering.MaterialTextureSlot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MaterialSystem.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 材质纹理槽位。描述一种纹理类型的绑定信息。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MaterialTextureType Type` | 48 | summary>纹理类型</summary> |
| `RHITexture? Texture` | 51 | summary>GPU 纹理资源</summary> |
| `RHIDescriptorHandle? SrvHandle` | 54 | summary>纹理的 Shader Resource View 描述符句柄（由 TextureManager 创建）</summary> |
| `RHISamplerDesc? SamplerDesc` | 57 | summary>采样器描述（如为 null 则使用默认采样器）</summary> |
| `int UVChannel` | 60 | summary>UV 通道索引（默认 0）</summary> |
| `Vector2 Scale` | 63 | summary>UV 缩放</summary> |
| `Vector2 Offset` | 66 | summary>UV 偏移</summary> |
| `bool IsValid` | 69 | summary>是否已绑定有效纹理</summary> |
| `MaterialTextureSlot(MaterialTextureType type)` | 71 |  |
| `MaterialTextureSlot(MaterialTextureType type, RHITexture texture, RHISamplerDesc? sampler = null)` | 76 |  |

#### `YamaEngine.Rendering.MaterialProperties`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MaterialSystem.cs:91`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / PBR 材质属性集合。与 <see cref="MaterialConstants" /> 布局对应。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 AlbedoColor` | 94 | summary>基础颜色（RGBA）</summary> |
| `float Metallic` | 97 | summary>金属度（0 = 绝缘体, 1 = 金属）</summary> |
| `float Roughness` | 100 | summary>粗糙度（0 = 镜面, 1 = 漫反射）</summary> |
| `Vector3 EmissiveColor` | 103 | summary>自发光颜色（RGB）</summary> |
| `float EmissiveIntensity` | 106 | summary>自发光强度</summary> |
| `float NormalScale` | 109 | summary>法线贴图强度</summary> |
| `float OcclusionStrength` | 112 | summary>AO 强度</summary> |
| `float AlphaCutoff` | 115 | summary>Alpha 裁剪阈值</summary> |
| `bool IsTransparent` | 118 | summary>是否透明（开启 Alpha 混合）</summary> |
| `bool IsDoubleSided` | 121 | summary>是否双面渲染</summary> |
| `bool IsUnlit` | 124 | summary>是否无光照（Unlit）</summary> |
| `static MaterialProperties Default` | 127 | summary>默认 PBR 材质属性</summary> |
| `MaterialConstants ToConstants()` | 143 | summary>转换为着色器常量结构</summary> |

#### `YamaEngine.Rendering.MaterialAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MaterialSystem.cs:167`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 材质资产。定义材质名称、属性以及关联的纹理字典。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 170 | summary>材质名称</summary> |
| `Guid Guid` | 173 | summary>全局唯一标识</summary> |
| `MaterialProperties Properties` | 176 | summary>PBR 材质属性</summary> |
| `Dictionary<MaterialTextureType, MaterialTextureSlot> Textures` | 179 | summary>纹理字典（类型 -> 槽位）</summary> |
| `bool IsDisposed` | 182 | summary>是否已释放</summary> |
| `MaterialAsset()` | 184 |  |
| `MaterialAsset(string name)` | 186 |  |
| `void SetTexture(MaterialTextureType type, RHITexture texture, RHISamplerDesc? sampler = null)` | 194 | summary> |
| `void RemoveTexture(MaterialTextureType type)` | 202 | summary> |
| `MaterialTextureSlot? GetTexture(MaterialTextureType type)` | 210 | summary> |
| `static MaterialAsset CreateDefaultLit(string name = "DefaultLit")` | 218 | summary> |
| `static MaterialAsset CreateUnlit(string name = "Unlit", Vector4? color = null)` | 229 | summary> |
| `static MaterialAsset CreateWireframe(string name = "Wireframe")` | 245 | summary> |
| `static MaterialAsset CreateMetal(string name = "Metal", Vector4? color = null)` | 265 | summary> |
| `static MaterialAsset CreatePlastic(string name = "Plastic", Vector4? color = null)` | 282 | summary> |
| `uint ComputeTextureFlags()` | 299 | summary> |
| `void Dispose()` | 311 |  |

#### `YamaEngine.Rendering.MaterialInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MaterialSystem.cs:326`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 材质实例。引用父材质资产并允许运行时覆盖属性，不修改父材质。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MaterialAsset Parent` | 329 | summary>父材质资产</summary> |
| `MaterialProperties OverrideProperties` | 332 | summary>运行时覆盖的属性（仅覆盖非默认值字段）</summary> |
| `Dictionary<MaterialTextureType, MaterialTextureSlot> OverrideTextures` | 335 | summary>运行时覆盖的纹理（优先于父材质）</summary> |
| `MaterialProperties ResolvedProperties` | 338 | summary>合并后的材质属性（覆盖 + 父材质回退）</summary> |
| `uint ResolvedTextureFlags` | 364 | summary>合并后的纹理标志</summary> |
| `MaterialInstance(MaterialAsset parent)` | 380 |  |
| `MaterialTextureSlot? GetResolvedTexture(MaterialTextureType type)` | 391 | summary> |
| `void SetOverrideTexture(MaterialTextureType type, RHITexture texture, RHISamplerDesc? sampler = null)` | 401 | summary> |
| `void RemoveOverrideTexture(MaterialTextureType type)` | 409 | summary> |
| `void ApplyTo(ShaderProperty prop)` | 415 | summary>将覆盖值应用到着色器图属性（材质继承用）。</summary> |
| `bool HasOverride(string name)` | 422 | summary>判断指定名称的属性是否被显式覆盖。</summary> |
| `MaterialConstants ToConstants()` | 440 | summary> |
| `string Name` | 457 | summary>材质显示名。</summary> |
| `object? Type` | 460 | summary>材质类型（用于角色/数字人类材质分类）。</summary> |
| `MaterialInstance() : this(MaterialAsset.CreateDefaultLit("Instance"))` | 463 | summary>无参构造（供对象初始化器创建占位材质实例）。</summary> |
| `static MaterialInstance CreateSkinMaterial(object dna)` | 466 | summary>创建皮肤材质实例。</summary> |
| `static MaterialInstance CreateEyeMaterial(object dna)` | 470 | summary>创建眼睛材质实例。</summary> |
| `static MaterialInstance CreateHairMaterial(object dna)` | 474 | summary>创建头发材质实例。</summary> |

### 源文件 `YamaEngine/Rendering/Matrix4x4Utility.cs`

该文件 26 行；下列 1 个类型声明。
文件级 using（1）：`System.Numerics`

#### `YamaEngine.Rendering.Matrix4x4Utility`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/Matrix4x4Utility.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / yama引擎 4x4 矩阵数学工具类。 / 用于补齐渲染管线中广泛引用的便捷矩阵运算（被"掏空"后补齐的公共工具）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Matrix4x4 Inverse(Matrix4x4 m)` | 12 | summary>矩阵求逆。不可逆时回退到原矩阵。</summary> |
| `static Matrix4x4 CreateLookTo(Vector3 position, Vector3 direction, Vector3 up)` | 19 | summary>创建 Look To 视图矩阵（从 position 看向 direction）。</summary> |
| `static Matrix4x4 CreateOrthographicOffCenter(float left, float right, float bottom, float top, float zNear, float zFar)` | 23 | summary>创建正交投影矩阵（屏幕空间裁剪到 NDC）。</summary> |

### 源文件 `YamaEngine/Rendering/MeshImportPipeline.cs`

该文件 1247 行；下列 3 个类型声明。
文件级 using（10）：`System`, `System.Collections.Generic`, `System.Globalization`, `System.IO`, `System.Numerics`, `System.Text`, `YamaEngine.Assets.Importers`, `YamaEngine.DCC`, `YamaEngine.Modeling`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.ImportedMeshResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MeshImportPipeline.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 模型导入结果。包含转换后的 EditableMesh、材质列表、纹理路径列表。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EditableMesh? Mesh` | 49 | summary>转换后的可编辑网格（主网格，多子网格场景时为第一个）。</summary> |
| `List<EditableMesh> SubMeshes` | 52 | summary>场景中所有子网格（多子网格时按顺序排列）。</summary> |
| `bool Success` | 55 | summary>导入是否成功。</summary> |
| `string? Error` | 58 | summary>错误信息（失败时）。</summary> |
| `List<string> TexturePaths` | 61 | summary>所有纹理路径（从材质中提取）。</summary> |
| `List<ImportedMaterial> Materials` | 64 | summary>转换后的材质列表。</summary> |
| `InterchangeScene? SourceScene` | 67 | summary>源场景数据（保留完整场景引用，供后续使用）。</summary> |

#### `YamaEngine.Rendering.ImportedMaterial`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MeshImportPipeline.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 从导入结果中提取的材质信息。桥接 InterchangeMaterial 与引擎渲染材质。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 80 | summary>材质名称。</summary> |
| `Vector4 BaseColor` | 83 | summary>漫反射颜色 (线性空间)。</summary> |
| `float Metallic` | 86 | summary>金属度 [0,1]。</summary> |
| `float Roughness` | 89 | summary>粗糙度 [0,1]。</summary> |
| `float Opacity` | 92 | summary>不透明度 [0,1]。</summary> |
| `string? AlbedoTexturePath` | 95 | summary>漫反射纹理路径。</summary> |
| `string? NormalTexturePath` | 98 | summary>法线纹理路径。</summary> |
| `string? RoughnessTexturePath` | 101 | summary>粗糙度纹理路径。</summary> |
| `string? MetallicTexturePath` | 104 | summary>金属度纹理路径。</summary> |
| `string? EmissiveTexturePath` | 107 | summary>自发光纹理路径。</summary> |
| `int SourceMaterialIndex` | 110 | summary>对应的 InterchangeMaterial 索引。</summary> |

#### `YamaEngine.Rendering.MeshImportPipeline`

- 类别：`public class`
- 声明位置：`YamaEngine/Rendering/MeshImportPipeline.cs:125`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 模型导入管线：打通 文件导入 → 数据转换 → GPU上传 的完整流程。 / 使用方式:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<string> LogMessages` | 141 | summary>获取导入日志消息列表。</summary> |
| `MeshImportPipeline(RHIDevice device, SceneRendererReal renderer, TextureManager? textureManager = null)` | 149 | summary> |
| `ImportedMeshResult ImportAndUpload(string filePath, bool autoLoadTextures = true)` | 167 | summary> |
| `static EditableMesh InterchangeMeshToEditableMesh(` | 381 | summary> |
| `static EditableMesh DCCMeshDataToEditableMesh(DCCMeshData src)` | 462 | summary> |
| `RHITexture? GetLoadedTexture(string texturePath)` | 1076 | summary> |
| `string Name = string.Empty` | 1110 |  |
| `Vector3 Ambient = new(0.2f, 0.2f, 0.2f)` | 1111 |  |
| `Vector3 Diffuse = new(0.8f, 0.8f, 0.8f)` | 1112 |  |
| `Vector3 Specular = Vector3.Zero` | 1113 |  |
| `Vector3 Emissive = Vector3.Zero` | 1114 |  |
| `float Shininess` | 1115 |  |
| `float Opacity = 1f` | 1116 |  |
| `string DiffuseTexture = string.Empty` | 1117 |  |
| `string NormalTexture = string.Empty` | 1118 |  |
| `string BumpTexture = string.Empty` | 1119 |  |
| `string SpecularTexture = string.Empty` | 1120 |  |
| `string EmissiveTexture = string.Empty` | 1121 |  |
| `string OpacityTexture = string.Empty` | 1122 |  |
| `int[] PositionIndices` | 1127 |  |
| `int[] TexCoordIndices` | 1128 |  |
| `int[] NormalIndices` | 1129 |  |
| `int MaterialIndex` | 1130 |  |
| `string GroupName` | 1131 |  |
| `bool HasTexCoords` | 1132 |  |
| `bool HasNormals` | 1133 |  |

### 源文件 `YamaEngine/Rendering/MeshShaderPipeline.cs`

该文件 278 行；下列 5 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.MeshShaderConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MeshShaderPipeline.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint TrianglesPerCluster` | 26 | summary>每簇三角形数 (128)。</summary> |
| `uint MaxVerticesPerCluster` | 28 | summary>每簇最大顶点数 (256)。</summary> |
| `uint ClustersPerASGroup` | 30 | summary>每个 AS 线程组处理的簇数。</summary> |
| `uint ASGroupSize` | 32 | summary>Amplification 线程组大小。</summary> |

#### `YamaEngine.Rendering.ASDispatchArgs`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MeshShaderPipeline.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint GroupCountX` | 43 | summary>mesh shader 线程组数 X (可见簇数)。</summary> |
| `uint GroupCountY` | 45 | summary>mesh shader 线程组数 Y (1)。</summary> |
| `uint GroupCountZ` | 47 | summary>mesh shader 线程组数 Z (1)。</summary> |
| `uint Pad` | 49 | summary>保留。</summary> |

#### `YamaEngine.Rendering.MeshShaderCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MeshShaderPipeline.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProjMatrix` | 56 |  |
| `Vector3 CameraPos` | 57 |  |
| `float ErrorThreshold` | 58 |  |
| `Vector2 InvResolution` | 59 |  |
| `uint TotalClusters` | 60 |  |
| `uint VisibleClusterCount` | 61 |  |
| `uint FrameIndex` | 62 |  |
| `uint Pad0` | 63 |  |
| `uint Pad1` | 64 |  |
| `uint Pad2` | 65 |  |

#### `YamaEngine.Rendering.MeshShaderPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MeshShaderPipeline.cs:73`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Mesh Shader 管线: 管理 MicroCluster 大三角形硬件光栅化路径。 / 创建 AS+MS+PS 管线状态, 将每个 Cluster 映射到一个 Mesh Shader 线程组。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsSupported` | 81 | summary>硬件是否支持 Mesh Shader。</summary> |
| `RHIPipelineState? PipelineState` | 83 | summary>Mesh Shader PSO。</summary> |
| `RHIPipelineState? AmplificationPipeline` | 85 | summary>Amplification 计算管线 (用于间接生成 dispatch args)。</summary> |
| `RHIRootSignature? RootSignature` | 87 | summary>根签名。</summary> |
| `MeshShaderConstants Constants` | 89 | summary>Mesh Shader 常量。</summary> |
| `MeshShaderPipeline(RHIDevice device)` | 92 | summary>构造 Mesh Shader 管线。</summary> |
| `bool Initialize()` | 110 | summary> |
| `void Execute(RHICommandList cmdList, RHIBuffer visibleClusterBuffer, RHIBuffer indirectArgs,` | 188 | summary> |
| `void ExecuteIndirect(RHICommandList cmdList, RHIBuffer indirectArgs,` | 209 | summary> |
| `void Dispose()` | 230 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.HybridRasterStrategy`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MeshShaderPipeline.cs:243`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 混合光栅化策略: 根据三角形覆盖面积在硬件光栅 (Mesh Shader) 与软件光栅 (Compute) 之间选择。 / 大三角形使用硬件光栅化器, 子像素三角形使用软件光栅化器。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float SoftwareRasterThreshold` | 246 | summary>触发软件光栅化的三角形投影面积阈值 (像素)。</summary> |
| `bool EnableSoftwareRaster` | 248 | summary>是否启用软件光栅化路径。</summary> |
| `bool EnableMeshShader` | 250 | summary>是否启用硬件 Mesh Shader 路径。</summary> |
| `HybridRasterStrategy(MeshShaderPipeline meshShader, SoftwareRasterizer softwareRaster)` | 256 | summary>构造混合光栅化策略。</summary> |
| `bool ShouldUseSoftwareRaster(float projectedScreenSize)` | 268 | summary> |
| `bool UsingMeshShader` | 276 | summary>当前是否使用硬件 Mesh Shader 路径。</summary> |

### 源文件 `YamaEngine/Rendering/MeshShaderRenderer.cs`

该文件 1156 行；下列 2 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.MeshShaderDebugMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/MeshShaderRenderer.cs:123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：36
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Mesh Shader Debug 模式。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint VertexOffset` | 138 | summary>顶点偏移（在全局顶点缓冲中）。</summary> |
| `uint TriangleOffset` | 141 | summary>三角形偏移（在全局索引缓冲中）。</summary> |
| `uint8 VertexCount` | 144 | summary>顶点数量。</summary> |
| `uint8 TriangleCount` | 147 | summary>三角形数量。</summary> |
| `Vector3 BoundsCenter` | 150 | summary>包围球中心。</summary> |
| `float BoundsRadius` | 153 | summary>包围球半径。</summary> |
| `Vector3 NormalConeApex` | 156 | summary>法线锥 apex。</summary> |
| `float NormalConeAngle` | 159 | summary>法线锥半角（cos 值）。</summary> |
| `uint8 LastScreenMinX` | 162 | summary>上一个帧的屏幕包围盒。</summary> |
| `uint8 LastScreenMinY` | 163 |  |
| `uint8 LastScreenMaxX` | 164 |  |
| `uint8 LastScreenMaxY` | 165 |  |
| `uint8 LastCoverage` | 168 | summary>上一帧的覆盖率（0-255）。</summary> |
| `uint16 MaterialID` | 171 | summary>Material ID。</summary> |
| `uint MeshletIndex` | 174 | summary>Meshlet 在 mesh 中的索引。</summary> |
| `uint Pad0` | 177 | summary>padding。</summary> |
| `byte Value` | 184 |  |
| `static implicit operator byte(uint8 v)` | 185 |  |
| `static implicit operator uint8(byte v)` | 186 |  |
| `static implicit operator int(uint8 v)` | 187 |  |
| `ushort Value` | 194 |  |
| `static implicit operator ushort(uint16 v)` | 195 |  |
| `static implicit operator uint16(ushort v)` | 196 |  |
| `static implicit operator int(uint16 v)` | 197 |  |
| `uint MeshletIndex` | 208 | summary>Meshlet 索引。</summary> |
| `uint InstanceID` | 211 | summary>实例 ID。</summary> |
| `uint GlobalMeshletOffset` | 214 | summary>Meshlet 在全局数组中的偏移。</summary> |
| `uint VisibilityFlags` | 217 | summary>可见性标志（哪些面朝向相机）。</summary> |
| `Vector2 SubpixelOffset` | 220 | summary>小数位移（subpixel 偏移）。</summary> |
| `float LODEScale` | 223 | summary>缩放因子（LOD）。</summary> |
| `uint Pad0` | 226 | summary>padding。</summary> |
| `fixed byte UserData[96]` | 229 | summary>用户数据。</summary> |
| `uint ThreadGroupCountX` | 236 |  |
| `uint ThreadGroupCountY` | 237 |  |
| `uint ThreadGroupCountZ` | 238 |  |
| `uint PayloadSize` | 239 |  |

#### `YamaEngine.Rendering.MeshletCullReason`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/MeshShaderRenderer.cs:246`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：64
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReadOnlySpan<MeshShaderMeshlet> Meshlets` | 275 |  |
| `ReadOnlySpan<Vector3> UniqueVertices` | 276 |  |
| `ReadOnlySpan<byte> LocalIndices` | 277 |  |
| `int MeshletCount` | 278 |  |
| `int TotalVertices` | 279 |  |
| `int TotalIndices` | 280 |  |
| `MeshletBuilder(MeshShaderConfig? config = null)` | 282 |  |
| `void Build(ReadOnlySpan<Vector3> positions, ReadOnlySpan<uint> indices)` | 288 | summary>从索引网格构建 meshlet。</summary> |
| `ReadOnlySpan<uint> VisibleMeshlets` | 559 |  |
| `int VisibleCount` | 560 |  |
| `int TotalMeshlets` | 561 |  |
| `float CullRate` | 562 |  |
| `TaskShaderSimulator(MeshShaderConfig? config = null)` | 564 |  |
| `ReadOnlySpan<uint> Cull(` | 577 | summary>执行 task shader 剔除。</summary> |
| `DispatchMeshArguments GenerateDispatchArgs()` | 662 | summary>生成 dispatch 参数（间接 dispatch）。</summary> |
| `MeshletCullReason GetCullReason(int meshletIndex)` | 676 | summary>获取某个 meshlet 的剔除原因。</summary> |
| `(int frustum, int occlusion, int backface, int cone, int smallTri) GetCullStats()` | 684 | summary>获取剔除统计。</summary> |
| `BoundingFrustum()` | 710 |  |
| `void ExtractFromMatrix(in Matrix4x4 vp)` | 713 | summary>从 ViewProj 矩阵提取视锥体平面。</summary> |
| `bool Intersects(BoundingSphere sphere)` | 739 | summary>测试球体是否与视锥体相交。</summary> |
| `bool Intersects(Vector3 min, Vector3 max)` | 753 | summary>测试 AABB 是否与视锥体相交。</summary> |
| `MeshShaderConfig Config` | 802 |  |
| `int TotalMeshletsThisFrame` | 803 |  |
| `int VisibleMeshletsThisFrame` | 804 |  |
| `float CullRateThisFrame` | 805 |  |
| `MeshShaderRenderer(RHIDevice device, MeshShaderConfig? config = null)` | 808 |  |
| `void RegisterMesh(string name, ReadOnlySpan<Vector3> positions, ReadOnlySpan<uint> indices)` | 865 | summary>注册一个网格（预构建 meshlet）。</summary> |
| `void Draw(string meshName, in Matrix4x4 worldMatrix, uint instanceID = 0)` | 878 | summary>提交一个绘制命令。</summary> |
| `MeshShaderRenderStats Render(` | 897 | summary>执行渲染。</summary> |
| `void SetRenderTargets(RHITexture colorTarget, RHITexture depthTarget)` | 1069 | summary>设置渲染目标。</summary> |
| `void Dispose()` | 1076 |  |
| `string Name = string.Empty` | 1098 |  |
| `MeshletBuilder Builder = null!` | 1099 |  |
| `int VertexOffset` | 1100 |  |
| `int MeshletOffset` | 1101 |  |
| `string MeshName` | 1107 |  |
| `Matrix4x4 WorldMatrix` | 1108 |  |
| `uint InstanceID` | 1109 |  |
| `int MeshletOffset` | 1110 |  |
| `int MeshletCount` | 1111 |  |
| `Matrix4x4 ViewProj` | 1118 |  |
| `Vector3 CameraPos` | 1119 |  |
| `uint ScreenWidth` | 1120 |  |
| `uint ScreenHeight` | 1121 |  |
| `uint MeshletCount` | 1122 |  |
| `uint EnableFrustumCulling` | 1123 |  |
| `uint EnableOcclusionCulling` | 1124 |  |
| `uint EnableBackfaceCulling` | 1125 |  |
| `uint EnableConeCulling` | 1126 |  |
| `float ConeCullThreshold` | 1127 |  |
| `float SmallTriThreshold` | 1128 |  |
| `Vector2 Pad0` | 1129 |  |
| `int TotalMeshlets` | 1135 |  |
| `int VisibleMeshlets` | 1136 |  |
| `int FrustumCulled` | 1137 |  |
| `int BackfaceCulled` | 1138 |  |
| `int OcclusionCulled` | 1139 |  |
| `int SmallTriCulled` | 1140 |  |
| `int DrawCalls` | 1141 |  |
| `uint DispatchGroupCount` | 1142 |  |
| `double CullTimeMs` | 1143 |  |
| `double TotalRenderTimeMs` | 1144 |  |
| `float CullRate` | 1146 |  |
| `override string ToString()` | 1149 |  |

### 源文件 `YamaEngine/Rendering/MicroClusterVirtualGeometry.cs`

该文件 2125 行；下列 24 个类型声明。
文件级 using（10）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Numerics.Vector2 = Vector2`, `System.Numerics.Vector3 = Vector3`, `System.Runtime.InteropServices`, `YamaEngine.Core`, `YamaEngine.MicroCluster`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.MicroClusterConstants`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>MicroCluster 系统的全局常量定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int TrianglesPerCluster = 128` | 30 | summary>每个簇固定的三角形数量 (与 UE MicroCluster 对齐)。</summary> |
| `const int MaxVerticesPerCluster = 256` | 33 | summary>每个簇最多引用的顶点数量。</summary> |
| `const int ClusterPageSize = 16 * 1024` | 36 | summary>虚拟几何体页表的页大小 (字节)。</summary> |
| `const float DefaultErrorThreshold = 1.0f` | 39 | summary>屏幕空间误差阈值: 当簇的投影误差低于此值时不再细分。</summary> |
| `const float SoftwareRasterPixelThreshold = 16.0f` | 42 | summary>触发软件光栅化的三角形投影面积阈值 (像素)。</summary> |
| `const int PositionQuantizationBits = 13` | 45 | summary>位置数据量化精度位数 (每轴)。</summary> |

#### `YamaEngine.Rendering.MicroClusterClusterGroup`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Id` | 60 | summary>组 ID。</summary> |
| `uint LodLevel` | 62 | summary>LOD 层级。</summary> |
| `uint FirstChildCluster` | 64 | summary>子簇范围起始。</summary> |
| `uint ChildClusterCount` | 66 | summary>子簇数量。</summary> |
| `uint ParentClusterId` | 68 | summary>父簇 ID (合并后的粗 LOD 簇)。</summary> |
| `Vector3 BoundsCenter` | 70 | summary>组包围球中心。</summary> |
| `float BoundsRadius` | 72 | summary>组包围球半径。</summary> |
| `float MaxError` | 74 | summary>组的最大几何误差 (子簇误差的最大值)。</summary> |
| `float MinError` | 76 | summary>组的最小几何误差。</summary> |

#### `YamaEngine.Rendering.MicroClusterVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint PackedPosition` | 84 | summary>量化位置 (相对簇 AABB, 每轴 13 位)。</summary> |
| `ushort EncodedNormal` | 86 | summary>八面体编码法线 (16 位)。</summary> |
| `ushort EncodedU` | 88 | summary>压缩的 UV 坐标 (16 位浮点对)。</summary> |
| `ushort EncodedV` | 89 |  |
| `byte TangentSign` | 91 | summary>切线符号位与颜色索引。</summary> |
| `byte ColorIndex` | 92 |  |

#### `YamaEngine.Rendering.MicroClusterTriangle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:97`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `byte I0, I1, I2` | 100 | summary>三个顶点在簇内的本地索引 (8 位)。</summary> |
| `byte MaterialSlot` | 102 | summary>材质/绘制 ID。</summary> |
| `byte EdgeFlags` | 104 | summary>边缘标志位 (用于保守光栅/wireframe)。</summary> |

#### `YamaEngine.Rendering.MicroClusterQuadricError`

- 类别：`public unsafe struct`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:113`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `fixed float Q[10]` | 116 | summary>对称矩阵上三角 10 个元素 (a00..a33)。</summary> |
| `float Error` | 118 | summary>该簇的总误差。</summary> |
| `static MicroClusterQuadricError FromPlane(float a, float b, float c, float d)` | 121 | summary>从平面方程 ax+by+cz+d=0 构造平面二次矩阵。</summary> |
| `static MicroClusterQuadricError Add(in MicroClusterQuadricError a, in MicroClusterQuadricError b)` | 133 | summary>累加两个二次矩阵。</summary> |

#### `YamaEngine.Rendering.MicroClusterClusterizationResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:146`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 簇化结果: 网格被分解为簇数组 + LOD DAG 组结构。 / 这是离线导入阶段的产物, 之后上传到 GPU。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<MicroClusterCluster> Clusters = new()` | 149 | summary>所有层级的簇集合。</summary> |
| `List<MicroClusterClusterGroup> Groups = new()` | 151 | summary>LOD DAG 组。</summary> |
| `List<MicroClusterVertex> Vertices = new()` | 153 | summary>所有顶点数据 (已量化)。</summary> |
| `List<MicroClusterTriangle> Triangles = new()` | 155 | summary>所有三角形数据。</summary> |
| `int MaxLodLevel` | 157 | summary>最高 LOD 层级数。</summary> |
| `int TotalTriangleCount` | 159 | summary>总三角形数 (所有 LOD)。</summary> |
| `Vector3 BoundsMin, BoundsMax` | 161 | summary>网格 AABB。</summary> |
| `int ClusterCount` | 164 | summary>统计簇总数。</summary> |

#### `YamaEngine.Rendering.MicroClusterMeshAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:171`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / MicroCluster 网格资产: 一个已处理完成的虚拟几何体资源。 / 持有 GPU 缓冲、页表与 LOD DAG 元数据。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid AssetId` | 174 | summary>资产 GUID。</summary> |
| `string Name` | 176 | summary>资产名称。</summary> |
| `MicroClusterClusterizationResult? Clusterization` | 178 | summary>簇化结果 (CPU 侧元数据)。</summary> |
| `RHIBuffer? VertexBuffer` | 180 | summary>GPU 顶点缓冲 (结构化, 含所有 LOD 顶点)。</summary> |
| `RHIBuffer? TriangleBuffer` | 182 | summary>GPU 索引/三角形缓冲。</summary> |
| `RHIBuffer? ClusterBuffer` | 184 | summary>GPU 簇元数据缓冲 (结构化)。</summary> |
| `RHIBuffer? GroupBuffer` | 186 | summary>GPU 组元数据缓冲。</summary> |
| `RHIBuffer? ClusterAabbBuffer` | 188 | summary>每簇 AABB 起点缓冲 (用于位置解码)。</summary> |
| `uint PageTableBase` | 190 | summary>页表引用。</summary> |
| `Vector3 BoundsCenter` | 192 | summary>网格包围球。</summary> |
| `float BoundsRadius` | 193 |  |
| `bool IsGpuReady` | 195 | summary>是否已上传到 GPU。</summary> |
| `void Dispose()` | 198 | summary>释放 GPU 资源。</summary> |

#### `YamaEngine.Rendering.MicroClusterPageTable`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:213`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 虚拟页表: 将逻辑簇页映射到物理显存页。 / 支持按需流式加载, 类似虚拟内存的缺页机制。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ResidentPages` | 222 | summary>当前驻留页数。</summary> |
| `int TotalPages` | 224 | summary>总物理页数。</summary> |
| `Queue<uint> PageFaultRequests` | 226 | summary>本帧缺页请求队列。</summary> |
| `MicroClusterPageTable(int totalPages, ulong pageSizeBytes)` | 231 | summary>构造页表。</summary> |
| `bool IsResident(uint logicalPageId)` | 243 | summary>逻辑页是否已驻留。</summary> |
| `uint GetPhysicalOffset(uint logicalPageId)` | 246 | summary>查询逻辑页对应的物理页偏移 (未驻留返回 0xFFFFFFFF)。</summary> |
| `void MakeResident(uint logicalPageId, RHICommandList cmdList, RHIBuffer destHeap, RHIBuffer uploadBuffer, ReadOnlySpan<byte> pageData)` | 252 | summary>提交一页到显存 (从上传堆拷贝到默认堆)。</summary> |
| `void RequestPage(uint logicalPageId)` | 283 | summary>请求流式加载 (加入缺页队列, 由流式管理器异步处理)。</summary> |

#### `YamaEngine.Rendering.MicroClusterPhysicalPage`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:291`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>物理页描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Id` | 293 |  |
| `ulong GpuOffset` | 294 |  |
| `uint LogicalPageId` | 295 |  |
| `int LastUsedFrame` | 296 |  |

#### `YamaEngine.Rendering.MicroClusterPage`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:308`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint PageId` | 311 | summary>页 ID (逻辑地址)。</summary> |
| `uint FirstCluster` | 313 | summary>页内首个簇的全局索引。</summary> |
| `uint ClusterCount` | 315 | summary>页内簇数量。</summary> |
| `uint DataSize` | 317 | summary>页数据大小 (字节)。</summary> |
| `uint LodRange` | 319 | summary>页的 LOD 层级范围 (低 16 位 = min, 高 16 位 = max)。</summary> |
| `Vector3 BoundsCenter` | 321 | summary>页包围球中心。</summary> |
| `float BoundsRadius` | 323 | summary>页包围球半径。</summary> |
| `float MaxError` | 325 | summary>页的几何误差 (页内最大簇误差)。</summary> |
| `uint PhysicalOffset` | 327 | summary>物理页偏移 (GPU 端, 0xFFFFFFFF = 未驻留)。</summary> |
| `uint Resident` | 329 | summary>驻留标志 (1 = 驻留, 0 = 未驻留)。</summary> |
| `uint LastUsedFrame` | 331 | summary>最近使用帧号 (LRU 驱逐用)。</summary> |
| `readonly bool IsResident` | 334 | summary>是否驻留在 GPU。</summary> |
| `readonly uint MinLod` | 336 | summary>LOD 最小层级。</summary> |
| `readonly uint MaxLod` | 338 | summary>LOD 最大层级。</summary> |

#### `YamaEngine.Rendering.MicroClusterPageTableEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:346`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint PhysicalOffset` | 349 | summary>物理偏移 (字节, 0xFFFFFFFF = 未驻留/缺页)。</summary> |
| `uint FirstCluster` | 351 | summary>页内簇起始索引。</summary> |
| `uint ClusterCount` | 353 | summary>页内簇数量。</summary> |
| `uint Flags` | 355 | summary>驻留标志 + LOD 信息。</summary> |

#### `YamaEngine.Rendering.MicroClusterPagePacker`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:363`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 页打包器: 将簇集合打包到固定大小的页中。 / 策略: 按 LOD 层级与空间局部性分组, 优先将相邻簇打包到同一页,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int DefaultPageSize = 128 * 1024` | 366 | summary>默认页大小 (128KB, 与 UE MicroCluster 对齐)。</summary> |
| `static (List<MicroClusterPage> Pages, uint[] ClusterToPage) Pack(` | 374 | summary> |
| `static MicroClusterPageTableEntry[] BuildPageTableEntries(ReadOnlySpan<MicroClusterPage> pages)` | 428 | summary>构建 GPU 页表条目数组 (上传到 GPU StructuredBuffer)。</summary> |

#### `YamaEngine.Rendering.MicroClusterGPUPageTable`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:449`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / GPU 页表: 管理 GPU 端页表缓冲, 处理缺页反馈与页表更新。 / 集成 GPUScene 的反馈缓冲, 实现 GPU 驱动的流式加载。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PageCount` | 458 | summary>页总数。</summary> |
| `RHIBuffer? PageTableBuffer` | 460 | summary>GPU 页表缓冲 (StructuredBuffer, 着色器查询用)。</summary> |
| `int ResidentCount` | 462 | summary>驻留页数。</summary> |
| `MicroClusterGPUPageTable(RHIDevice device, List<MicroClusterPage> pages)` | 465 | summary>构造 GPU 页表。</summary> |
| `void Initialize()` | 472 | summary>分配 GPU 页表缓冲。</summary> |
| `void MarkResident(uint pageId, uint physicalOffset)` | 495 | summary>标记页为驻留 (物理偏移已分配)。</summary> |
| `void MarkEvicted(uint pageId)` | 507 | summary>标记页为未驻留 (驱逐)。</summary> |
| `void ProcessPageFaults(IEnumerable<VisibilityFeedback> feedback)` | 518 | summary>处理来自 GPU 反馈缓冲的缺页请求。</summary> |
| `void UpdatePageTable()` | 531 | summary>更新 GPU 页表缓冲 (上传脏页条目)。</summary> |
| `void UploadToGPU(RHICommandList cmdList)` | 541 | summary>将页表条目拷贝到 GPU 默认堆 (命令列表中执行)。</summary> |
| `void Dispose()` | 551 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.MicroClusterLODEvaluator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:567`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / LOD 评估器: 基于屏幕空间误差阈值进行 LOD 选择。 / 屏幕空间误差 = 几何误差 / (距离 * tan(fov/2)) * 屏幕高度 / 2

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float ComputeScreenSpaceError(in MicroClusterCluster cluster, Vector3 cameraPos,` | 578 | summary> |
| `static bool IsLODSufficient(in MicroClusterCluster cluster, Vector3 cameraPos,` | 602 | summary> |
| `static float ComputeProjectedScreenSize(in MicroClusterCluster cluster, Vector3 cameraPos,` | 613 | summary> |

#### `YamaEngine.Rendering.MicroClusterStreamingManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:628`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 流式加载管理器: 异步处理缺页请求, 从磁盘/SSD 加载几何页数据。 / 采用 LRU 策略管理驻留集, 并按优先级排序请求 (近处/大屏幕投影优先)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int UploadedThisFrame` | 636 | summary>本帧已加载页数。</summary> |
| `long TotalPageFaults` | 638 | summary>累计缺页次数。</summary> |
| `MicroClusterStreamingManager(MicroClusterPageTable pageTable, RHIBuffer geometryHeap, RHIBuffer uploadBuffer, int maxUploadsPerFrame = 8)` | 641 | summary>构造流式管理器。</summary> |
| `void ProcessPageFaults(RHICommandList cmdList, Func<uint, byte[]> pageDataProvider)` | 650 | summary>每帧处理缺页队列 (受预算限制)。</summary> |

#### `YamaEngine.Rendering.MicroClusterCullResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:673`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 剔除结果: GPU 驱动剔除 Pass 的输出, 包含可见簇列表与间接绘制参数。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer? VisibleClusterBuffer` | 676 | summary>可见簇索引缓冲 (DrawIndirect 参数)。</summary> |
| `RHIBuffer? IndirectArgsBuffer` | 678 | summary>间接绘制参数缓冲 (mesh-shader dispatch args)。</summary> |
| `RHIBuffer? SoftwareRasterClusterBuffer` | 680 | summary>软件光栅簇索引缓冲 (小三角形路径)。</summary> |
| `RHIBuffer? VisibleCountBuffer` | 682 | summary>本帧可见簇数 (回读到 CPU 用于统计)。</summary> |
| `int LastVisibleClusterCount` | 684 | summary>上帧回读的可见簇数。</summary> |
| `int LastSoftwareRasterClusterCount` | 686 | summary>软件光栅簇数。</summary> |
| `void Dispose()` | 689 | summary>释放 GPU 缓冲。</summary> |

#### `YamaEngine.Rendering.MicroClusterVisibilityBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:702`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 可见性缓冲: MicroCluster 的核心输出。每个像素记录命中的簇 ID + 三角形 ID + 重心坐标。 / 后续材质 Pass 通过解码此缓冲获取几何属性, 完全解耦几何与材质。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? VisibilityTexture` | 705 | summary>可见性缓冲纹理 (R32G32_UINT: clusterId/triangleId + barycentric)。</summary> |
| `RHITexture? DepthTexture` | 707 | summary>深度纹理。</summary> |
| `int Width` | 709 | summary>宽度。</summary> |
| `int Height` | 711 | summary>高度。</summary> |
| `void Resize(RHIDevice device, int width, int height)` | 714 | summary>分配/重建可见性缓冲。</summary> |
| `void Dispose()` | 746 | summary>释放。</summary> |

#### `YamaEngine.Rendering.MicroClusterMeshShaderArgs`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:758`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint GroupCountX` | 761 | summary>X 维度线程组数 (簇数)。</summary> |
| `uint GroupCountY` | 763 | summary>Y/Z 维度 (通常为 1)。</summary> |
| `uint GroupCountZ` | 764 |  |
| `uint Padding` | 766 | summary>预留。</summary> |

#### `YamaEngine.Rendering.MicroClusterCullCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:771`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewMatrix` | 773 |  |
| `Matrix4x4 ProjMatrix` | 774 |  |
| `Matrix4x4 ViewProjMatrix` | 775 |  |
| `Vector3 CameraPos` | 776 |  |
| `float ErrorThreshold` | 777 |  |
| `Vector2 InvResolution` | 778 |  |
| `float LodDistanceScale` | 779 |  |
| `uint TotalClusters` | 780 |  |
| `uint ClusterBufferOffset` | 781 |  |
| `uint GroupBufferOffset` | 782 |  |
| `uint FrameIndex` | 783 |  |
| `uint Pad0, Pad1` | 784 |  |

#### `YamaEngine.Rendering.MicroClusterClusterBuilder`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:791`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 簇构建器: 离线将普通网格分解为簇并构建 LOD DAG。 / 采用贪心边折叠 + 二次误差度量, 保证每个簇恰好 128 三角形。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static MicroClusterClusterizationResult Build(` | 799 | summary> |

#### `YamaEngine.Rendering.MicroClusterRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:1070`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / MicroCluster 渲染器: 集成簇化、流式加载、GPU 驱动剔除与可见性缓冲光栅化。 / 这是整个虚拟几何体管线的运行时入口。

#### `YamaEngine.Rendering.MicroClusterFrameConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:1119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：34
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewMatrix` | 1121 |  |
| `Matrix4x4 ProjMatrix` | 1122 |  |
| `Matrix4x4 ViewProjMatrix` | 1123 |  |
| `Matrix4x4 InvViewMatrix` | 1124 |  |
| `Matrix4x4 InvProjMatrix` | 1125 |  |
| `Matrix4x4 InvViewProjMatrix` | 1126 |  |
| `Matrix4x4 PrevViewProjMatrix` | 1127 |  |
| `Matrix4x4 PrevViewMatrix` | 1128 |  |
| `Vector4 CameraPos;        // w = nearZ` | 1129 |  |
| `Vector4 CameraForward;    // w = farZ` | 1130 |  |
| `Vector4 CameraParams;     // x=fov, y=aspect, z=near, w=far` | 1131 |  |
| `Vector4 ScreenParams;     // x=w, y=h, z=1/w, w=1/h` | 1132 |  |
| `Vector4 TimeParams;       // x=time, y=dt, z=frames, w=sin(time)` | 1133 |  |
| `Vector4 JitterParams` | 1134 |  |
| `Vector4 FogColor` | 1135 |  |
| `Vector4 FogParams` | 1136 |  |
| `uint RenderFlags` | 1137 |  |
| `uint FrameCount` | 1138 |  |
| `float Exposure` | 1139 |  |
| `float Padding0` | 1140 |  |
| `Dictionary<Guid, MicroClusterMeshAsset> Meshes` | 1172 | summary>已注册的 MicroCluster 网格资产。</summary> |
| `MicroClusterVisibilityBuffer VisibilityBuffer` | 1174 | summary>可见性缓冲。</summary> |
| `MicroClusterCullResult CullResult` | 1176 | summary>剔除结果。</summary> |
| `MicroClusterPageTable? PageTable` | 1178 | summary>页表。</summary> |
| `MicroClusterGPUPageTable? GPUPageTable` | 1180 | summary>GPU 页表 (虚拟地址映射)。</summary> |
| `SoftwareRasterizer? SoftwareRasterizer` | 1182 | summary>软件光栅化器。</summary> |
| `HybridRasterStrategy? HybridStrategy` | 1184 | summary>混合光栅化策略。</summary> |
| `bool EnableSoftwareRaster` | 1187 | summary>是否启用软件光栅化路径 (子像素三角形)。</summary> |
| `float ErrorThreshold` | 1189 | summary>屏幕空间误差阈值。</summary> |
| `MicroClusterRenderer(RHIDevice device)` | 1192 | summary>构造渲染器。</summary> |
| `void Initialize(int virtualPageBudget = 4096)` | 1198 | summary>初始化 GPU 资源 (管线状态、根签名、页表)。</summary> |
| `void Resize(int width, int height)` | 1328 | summary>根据屏幕尺寸重建软件光栅化器资源。</summary> |
| `void BuildPageTable()` | 1338 | summary> |
| `void ProcessPageFaultFeedback(RHICommandList cmdList, GPUScene gpuScene)` | 1386 | summary> |

#### `YamaEngine.Rendering.HZBBuildConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:1661`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint SrcWidth` | 1663 |  |
| `uint SrcHeight` | 1664 |  |
| `uint DstWidth` | 1665 |  |
| `uint DstHeight` | 1666 |  |
| `uint MipLevel` | 1667 |  |
| `uint Pad0` | 1668 |  |
| `uint Pad1` | 1669 |  |
| `uint Pad2` | 1670 |  |
| `void RegisterMesh(MicroClusterMeshAsset asset, RHICommandList cmdList)` | 1674 | summary>注册网格资产并上传到 GPU。</summary> |
| `void Cull(RHICommandList cmdList, in Matrix4x4 view, in Matrix4x4 proj, Vector3 cameraPos, int width, int height)` | 1740 | summary> |
| `void Rasterize(RHICommandList cmdList, in Matrix4x4 viewProj)` | 1831 | summary> |
| `void DecodeVisibility(RHICommandList cmdList, RHITexture albedoTarget, RHITexture normalTarget,` | 1915 | summary> |
| `void ProcessStreaming(RHICommandList cmdList, Func<uint, byte[]> pageDataProvider)` | 2060 | summary>处理流式加载缺页。</summary> |
| `uint GetTotalClusterCount()` | 2066 | summary>获取所有已注册网格的总簇数。</summary> |
| `void Dispose()` | 2076 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.MicroClusterVirtualGeometry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MicroClusterVirtualGeometry.cs:2110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / MicroCluster 虚拟几何体系统入口。管理网格资产的 MicroCluster 化处理、 / 运行时 LOD 选择、遮挡剔除与间接绘制提交。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Initialize(RHIDevice device, RHICommandQueue graphicsQueue, MicroClusterConfig config)` | 2116 |  |
| `void Dispose()` | 2123 |  |

### 源文件 `YamaEngine/Rendering/MotionBlurEffect.cs`

该文件 487 行；下列 6 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.MotionBlurSettings`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MotionBlurEffect.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 30 | summary>是否启用运动模糊。</summary> |
| `float Intensity` | 38 | summary> |
| `float MaxVelocity` | 45 | summary> |
| `int SampleCount` | 52 | summary> |
| `static MotionBlurSettings Default` | 55 | summary>工厂方法：创建默认设置。</summary> |
| `static MotionBlurSettings HighQuality` | 64 | summary>工厂方法：高质量预设。</summary> |
| `static MotionBlurSettings LowQuality` | 73 | summary>工厂方法：低性能预设。</summary> |
| `static MotionBlurSettings Disabled` | 82 | summary>工厂方法：禁用。</summary> |

#### `YamaEngine.Rendering.MBTileMaxCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/MotionBlurEffect.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvResolution` | 92 |  |
| `float MaxVelocity` | 93 |  |
| `int Pad0, Pad1, Pad2` | 94 |  |

#### `YamaEngine.Rendering.MBNeighborMaxCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/MotionBlurEffect.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvTileResolution` | 100 |  |
| `float MaxVelocity` | 101 |  |
| `int Pad0, Pad1, Pad2` | 102 |  |

#### `YamaEngine.Rendering.MBReconstructCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/MotionBlurEffect.cs:106`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvResolution` | 108 |  |
| `Vector2 InvTileResolution` | 109 |  |
| `float Intensity` | 110 |  |
| `int SampleCount` | 111 |  |
| `Matrix4x4 PrevViewProj` | 112 |  |
| `Matrix4x4 InvViewProj` | 113 |  |

#### `YamaEngine.Rendering.VelocityBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MotionBlurEffect.cs:126`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 运动向量缓冲管理器。 / 生成和管理 Per-Pixel 运动向量纹理，来源包括：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? Texture` | 140 | summary>运动向量纹理。</summary> |
| `VelocityBuffer(RHIDevice device)` | 145 |  |
| `void Create(int width, int height)` | 151 | summary>创建运动向量纹理资源。</summary> |
| `void UpdateViewProjection(in Matrix4x4 currentViewProj)` | 174 | summary> |
| `Matrix4x4 PrevViewProj` | 181 | summary>获取上一帧的 VP 矩阵。</summary> |
| `Vector2 ComputeCameraVelocity(float ndcX, float ndcY, float linearDepth)` | 192 | summary> |
| `void Dispose()` | 218 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.MotionBlurPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MotionBlurEffect.cs:233`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 运动模糊管线。 / 执行流程：TileMax → NeighborMax → Reconstruction

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VelocityBuffer Velocity` | 254 | summary>运动向量缓冲。</summary> |
| `MotionBlurSettings Settings` | 257 | summary>当前设置。</summary> |
| `bool IsInitialized` | 260 | summary>是否已初始化。</summary> |
| `MotionBlurPipeline(RHIDevice device, MotionBlurSettings settings)` | 262 |  |
| `void Initialize(int width, int height)` | 270 | summary>初始化。</summary> |
| `void Execute(RHICommandList cmdList, RHITexture sceneColor, RHITexture motionVectors,` | 325 | summary> |
| `static Vector3 CatmullRomInterpolate(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)` | 445 | summary> |
| `static float VelocityWeight(float t)` | 464 | summary> |
| `void UpdateSettings(MotionBlurSettings settings)` | 472 | summary>更新设置。</summary> |
| `void Dispose()` | 475 | summary>释放资源。</summary> |

### 源文件 `YamaEngine/Rendering/MotionBlurSystem.cs`

该文件 222 行；下列 6 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.MotionBlurQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/MotionBlurSystem.cs:23`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.MotionBlurConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MotionBlurSystem.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MotionBlurQuality Quality = MotionBlurQuality.Medium` | 27 |  |
| `float Intensity = 0.5f` | 28 |  |
| `float ShutterAngle = 180.0f; // 度，180 = 半帧曝光，360 = 全帧曝光` | 29 |  |
| `int MaxSampleCount = 16` | 30 |  |
| `float MinVelocityThreshold = 0.01f` | 31 |  |
| `float MaxVelocityClamp = 50.0f` | 32 |  |
| `bool EnableCameraMotionBlur = true` | 33 |  |
| `bool EnableObjectMotionBlur = true` | 34 |  |
| `bool EnableVelocityPrepass = true` | 35 |  |
| `int TileSize = 16` | 36 |  |
| `bool UseGatherMethod = true` | 37 |  |
| `float DepthWeight = 0.5f; // 深度越近模糊越少` | 38 |  |
| `bool EnableCenterWeight = true` | 39 |  |
| `bool EnableForegroundBlur = true` | 40 |  |
| `bool EnableBackgroundBlur = true` | 41 |  |
| `bool EnableDebugDraw = false` | 42 |  |
| `int GetEffectiveSampleCount()` | 44 |  |
| `static MotionBlurConfig Performance` | 50 |  |

#### `YamaEngine.Rendering.MotionBlurCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MotionBlurSystem.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvResolution` | 56 |  |
| `float Intensity` | 57 |  |
| `float ShutterAngleNorm; // [0, 1]` | 58 |  |
| `int SampleCount` | 59 |  |
| `float MinVelocity` | 60 |  |
| `float MaxVelocity` | 61 |  |
| `int TileSize` | 62 |  |
| `int EnableCamera` | 63 |  |
| `int EnableObject` | 64 |  |
| `float DepthWeight` | 65 |  |
| `int EnableDebug` | 66 |  |
| `Vector3 Pad` | 67 |  |

#### `YamaEngine.Rendering.CameraMotionData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MotionBlurSystem.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>相机运动数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 PreviousPosition` | 73 |  |
| `Vector3 CurrentPosition` | 74 |  |
| `Quaternion PreviousRotation` | 75 |  |
| `Quaternion CurrentRotation` | 76 |  |
| `float FoV` | 77 |  |
| `float AspectRatio` | 78 |  |
| `float NearPlane` | 79 |  |
| `float ExposureTime; // 归一化到帧时间` | 80 |  |
| `Vector3 AngularVelocity` | 82 |  |
| `Vector3 LinearVelocity` | 83 |  |
| `void CalculateVelocities(float deltaTime)` | 85 |  |
| `float EstimateMaxScreenVelocity(int screenWidth, float fov)` | 97 | summary>估算屏幕空间的最大运动速度（像素/帧）。</summary> |

#### `YamaEngine.Rendering.MotionBlurTile`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/MotionBlurSystem.cs:109`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MaxVelocityX` | 111 |  |
| `float MaxVelocityY` | 112 |  |
| `float AvgDepth` | 113 |  |
| `float MaxVelocityLength` | 114 |  |

#### `YamaEngine.Rendering.MotionBlurSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MotionBlurSystem.cs:117`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MotionBlurConfig Config` | 130 |  |
| `CameraMotionData CameraMotion` | 131 |  |
| `MotionBlurSystem(RHIDevice device, int width, int height, MotionBlurConfig? config = null)` | 133 |  |
| `void SetCameraMotion(in CameraMotionData motion)` | 162 | summary>设置相机运动数据（从相机的 prev/current 矩阵推导）。</summary> |
| `void Execute(RHITexture inputColor, RHITexture motionVectors, RHITexture depthBuffer)` | 165 | summary>执行运动模糊。</summary> |
| `RHITexture GetOutput()` | 201 |  |
| `void Resize(int width, int height)` | 203 |  |
| `void Dispose()` | 214 |  |

### 源文件 `YamaEngine/Rendering/MultiResolutionRenderer.cs`

该文件 301 行；下列 5 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.ResolutionRegion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MultiResolutionRenderer.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>多分辨率区域定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = string.Empty` | 33 |  |
| `float ScaleX = 1.0f` | 34 |  |
| `float ScaleY = 1.0f` | 35 |  |
| `float CenterX = 0.5f` | 36 |  |
| `float CenterY = 0.5f` | 37 |  |
| `float RadiusX = 0.5f` | 38 |  |
| `float RadiusY = 0.5f` | 39 |  |
| `float TransitionWidth = 0.02f` | 40 |  |
| `int ActualWidth` | 41 |  |
| `int ActualHeight` | 42 |  |
| `int OffsetX` | 43 |  |
| `int OffsetY` | 44 |  |
| `RHITexture ColorTarget` | 45 |  |
| `RHITexture DepthTarget` | 46 |  |
| `bool IsElliptical = true` | 47 |  |
| `bool ContainsPoint(float nx, float ny)` | 49 |  |
| `float GetWeight(float nx, float ny)` | 57 |  |

#### `YamaEngine.Rendering.UpsampleMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/MultiResolutionRenderer.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Upsampling 方法。</summary>

#### `YamaEngine.Rendering.MultiResolutionConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MultiResolutionRenderer.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>多分辨率渲染配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EnableFoveated = true` | 74 |  |
| `float FoveatedInnerScale = 1.0f` | 75 |  |
| `float FoveatedMiddleScale = 0.75f` | 76 |  |
| `float FoveatedOuterScale = 0.5f` | 77 |  |
| `float FoveatedInnerRadius = 0.15f` | 78 |  |
| `float FoveatedMiddleRadius = 0.35f` | 79 |  |
| `float FoveatedOuterRadius = 0.6f` | 80 |  |
| `bool UseMouseAsGaze = true` | 81 |  |
| `float GazeSmoothing = 0.1f` | 82 |  |
| `UpsampleMethod UpsampleMethod = UpsampleMethod.Bilinear` | 83 |  |
| `bool EnableSeamHandling = true` | 84 |  |
| `float SeamBlendWidth = 0.01f` | 85 |  |
| `int MaxRegionCount = 4` | 86 |  |
| `bool EnableAutoRegion = true` | 87 |  |
| `float MinScale = 0.5f` | 88 |  |
| `float MaxScale = 1.0f` | 89 |  |
| `static MultiResolutionConfig Quality` | 91 |  |
| `static MultiResolutionConfig Performance` | 92 |  |

#### `YamaEngine.Rendering.MultiResolutionRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/MultiResolutionRenderer.cs:96`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>多分辨率渲染器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 107 |  |
| `int Height` | 108 |  |
| `IReadOnlyList<ResolutionRegion> Regions` | 109 |  |
| `MultiResolutionRenderer(RHIDevice device, int width, int height, MultiResolutionConfig? config = null)` | 111 |  |
| `void UpdateGaze(float mouseX, float mouseY)` | 194 |  |
| `void SetRenderTargetsForRegion(int regionIndex)` | 204 |  |
| `void Composite()` | 212 |  |
| `RHITexture GetComposite()` | 270 |  |
| `void Resize(int width, int height)` | 272 |  |
| `void Dispose()` | 281 |  |

#### `YamaEngine.Rendering.MultiResUpsampleCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/MultiResolutionRenderer.cs:291`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 SrcResolution` | 293 |  |
| `Vector2 DstResolution` | 294 |  |
| `Vector2 SrcOffset` | 295 |  |
| `Vector2 InvSrcResolution` | 296 |  |
| `int Method` | 297 |  |
| `float Sharpness` | 298 |  |
| `Vector3 Pad` | 299 |  |

### 源文件 `YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs`

该文件 1104 行；下列 13 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.NaniteEnhancedConstants`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Nanite 增强系统全局常量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int TrianglesPerCluster = 128` | 41 | summary>每簇三角形数量。</summary> |
| `const int MaxVerticesPerCluster = 256` | 43 | summary>每簇最大顶点数。</summary> |
| `const int ClusterMergeFactor = 4` | 45 | summary>合并为父簇的子簇数。</summary> |
| `const int PositionQuantizationBits = 16` | 47 | summary>位置量化位数 (每轴)。</summary> |
| `const float DefaultScreenErrorThreshold = 1.0f` | 49 | summary>屏幕空间误差阈值 (像素)。</summary> |
| `const float SoftwareRasterThreshold = 16.0f` | 51 | summary>软件光栅化像素面积阈值。</summary> |

#### `YamaEngine.Rendering.NaniteQualityLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Nanite 质量档位。</summary>

#### `YamaEngine.Rendering.NaniteEnhancedConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs:58`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Nanite 增强配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NaniteQualityLevel Quality = NaniteQualityLevel.High` | 60 |  |
| `float ScreenErrorThreshold = NaniteEnhancedConstants.DefaultScreenErrorThreshold` | 61 |  |
| `bool EnableHiZCulling = true` | 62 |  |
| `bool EnableBackfaceCulling = true` | 63 |  |
| `bool EnableSoftwareRasterization = true` | 64 |  |
| `bool EnableMeshShaders = true` | 65 |  |
| `bool EnablePersistentMeshShader = true` | 66 |  |
| `int MaxLODLevels = 20` | 67 |  |
| `float SoftwareRasterPixelThreshold = NaniteEnhancedConstants.SoftwareRasterThreshold` | 68 |  |
| `int ClusterPageSize = 128 * 1024` | 69 |  |
| `void ApplyQualityPreset(NaniteQualityLevel q)` | 71 |  |

#### `YamaEngine.Rendering.NaniteEnhancedCluster`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs:98`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint ClusterId` | 100 |  |
| `uint LodLevel` | 101 |  |
| `uint ParentClusterId` | 102 |  |
| `uint FirstChildClusterId` | 103 |  |
| `uint ChildCount` | 104 |  |
| `uint VertexOffset` | 105 |  |
| `uint IndexOffset` | 106 |  |
| `uint TriangleCount` | 107 |  |
| `Vector3 BoundsCenter` | 108 |  |
| `float BoundsRadius` | 109 |  |
| `Vector3 BoundsMin` | 110 |  |
| `Vector3 BoundsMax` | 111 |  |
| `float ScreenError` | 112 |  |
| `float GeometricError` | 113 |  |
| `Vector3 NormalConeAxis` | 114 |  |
| `float NormalConeCosHalfAngle` | 115 |  |
| `uint MaterialSlot` | 116 |  |
| `uint PageId` | 117 |  |
| `uint PageOffset` | 118 |  |
| `uint IsLeaf` | 119 |  |
| `readonly bool IsRoot` | 121 |  |
| `readonly bool HasChildren` | 122 |  |

#### `YamaEngine.Rendering.NaniteEnhancedVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ushort PosX, PosY, PosZ` | 129 |  |
| `ushort EncodedNormal` | 130 |  |
| `ushort EncodedU` | 131 |  |
| `ushort EncodedV` | 132 |  |
| `byte TangentSign` | 133 |  |
| `byte ColorIndex` | 134 |  |
| `ushort Pad` | 135 |  |

#### `YamaEngine.Rendering.NaniteEnhancedTriangle`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs:140`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `byte I0, I1, I2` | 142 |  |
| `byte MaterialSlot` | 143 |  |
| `byte EdgeFlags` | 144 |  |

#### `YamaEngine.Rendering.NaniteQEM`

- 类别：`public unsafe struct`
- 声明位置：`YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs:149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `fixed float Q[10]` | 151 |  |
| `float Error` | 152 |  |
| `static NaniteQEM FromPlane(float a, float b, float c, float d)` | 154 |  |
| `static NaniteQEM Add(in NaniteQEM a, in NaniteQEM b)` | 164 |  |
| `float Evaluate(Vector3 v)` | 171 |  |

#### `YamaEngine.Rendering.NaniteMeshProcessor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs:191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Nanite 离线网格处理器: 将原始网格分割为簇, 通过 QEM 生成多级 LOD, / 构建层级 DAG, 量化位置数据。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<NaniteEnhancedCluster> Clusterize(` | 194 | summary>网格分割为簇 (每簇 ~128 三角形)。</summary> |
| `static (List<int> newIndices, float maxError) SimplifyCluster(` | 291 | summary> |
| `static void BuildHierarchy(List<NaniteEnhancedCluster> clusters, int maxLevels)` | 402 | summary>构建层级 DAG: 每 4 个簇合并为父簇, 递归到根。</summary> |
| `static NaniteEnhancedVertex QuantizeVertex(` | 457 | summary>16 位定点量化顶点位置到簇局部空间。</summary> |
| `static Vector3 DequantizePosition(in NaniteEnhancedVertex vertex,` | 486 | summary>解量化顶点位置。</summary> |

#### `YamaEngine.Rendering.NaniteVisibilityCulling`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs:504`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 运行时可见性剔除与 LOD 选择: BVH 遍历 + Hi-Z 遮挡剔除, / 基于屏幕误差阈值选择 LOD 层级。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer? VisibleClustersBuffer` | 516 | summary>可见簇缓冲。</summary> |
| `RHIBuffer? IndirectDrawArgs` | 518 | summary>间接绘制参数缓冲。</summary> |
| `RHITexture? HiZBuffer` | 520 | summary>Hi-Z 深度缓冲。</summary> |
| `NaniteVisibilityCulling(RHIDevice device, NaniteEnhancedConfig config)` | 522 |  |
| `void Initialize(int maxClusters, int renderWidth, int renderHeight)` | 529 | summary>初始化 GPU 资源。</summary> |
| `void BuildHiZ(RHICommandList cmdList, RHITexture depthBuffer, int width, int height)` | 571 | summary>构建 Hi-Z 深度 Mip 链 (从深度缓冲生成层级)。</summary> |
| `void Cull(RHICommandList cmdList, RHIBuffer clusterBuffer, int clusterCount,` | 595 | summary> |
| `static float ComputeScreenError(in NaniteEnhancedCluster cluster,` | 617 | summary>计算簇的屏幕空间误差 (CPU 侧逻辑, GPU 着色器使用相同公式)。</summary> |
| `static void SelectLOD(ReadOnlySpan<NaniteEnhancedCluster> clusters,` | 630 | summary>选择 LOD 层级 (递归选择最小满足屏幕误差阈值的簇)。</summary> |
| `static bool IsOccluded(in NaniteEnhancedCluster cluster,` | 664 | summary>Hi-Z 遮挡剔除测试 (CPU 侧逻辑)。</summary> |
| `void Dispose()` | 686 |  |

#### `YamaEngine.Rendering.NaniteVisibilityRasterizer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs:704`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 可见性缓冲光栅化器: 将簇光栅化到可见性缓冲 (visibility buffer) 而非 GBuffer。 / 微小三角形使用 compute shader 软件光栅化, 大三角形使用 mesh shader 硬件光栅化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? VisibilityBuffer` | 714 | summary>可见性缓冲纹理。</summary> |
| `RHITexture? VisibilityDepth` | 716 | summary>可见性深度。</summary> |
| `NaniteVisibilityRasterizer(RHIDevice device, NaniteEnhancedConfig config)` | 718 |  |
| `void Initialize(int width, int height, int maxInstances)` | 725 | summary>初始化资源。</summary> |
| `void RasterizeHardware(RHICommandList cmdList,` | 762 | summary> |
| `void RasterizeSoftware(RHICommandList cmdList,` | 799 | summary> |
| `void ExtractMaterials(RHICommandList cmdList,` | 828 | summary> |
| `static void SoftwareRasterizeTriangle(` | 859 | summary>软件光栅化三角形 (CPU 侧逻辑, GPU 着色器使用相同算法)。</summary> |
| `void Dispose()` | 886 |  |

#### `YamaEngine.Rendering.NaniteVirtualGeometryEnhanced`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs:903`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Nanite 风格虚拟几何增强主系统。组合离线处理、运行时剔除、 / 可见性缓冲光栅化和材质提取, 实现百万级三角形实时渲染。

#### `YamaEngine.Rendering.NaniteConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs:921`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProjMatrix` | 923 |  |
| `Matrix4x4 PrevViewProjMatrix` | 924 |  |
| `Vector3 CameraPos` | 925 |  |
| `float ScreenErrorThreshold` | 926 |  |
| `Vector2 ScreenResolution` | 927 |  |
| `Vector2 InvScreenResolution` | 928 |  |
| `float Fov` | 929 |  |
| `float SoftwareRasterThreshold` | 930 |  |
| `uint FrameIndex` | 931 |  |
| `uint TotalClusters` | 932 |  |
| `uint Pad0, Pad1` | 933 |  |
| `NaniteEnhancedConfig Config` | 937 | summary>配置。</summary> |
| `NaniteVisibilityCulling Culling` | 939 | summary>可见性剔除器。</summary> |
| `NaniteVisibilityRasterizer Rasterizer` | 941 | summary>光栅化器。</summary> |
| `RHITexture? VisibilityBuffer` | 943 | summary>可见性缓冲。</summary> |
| `NaniteVirtualGeometryEnhanced(RHIDevice device, NaniteEnhancedConfig? config = null)` | 945 |  |
| `void Initialize(int renderWidth, int renderHeight, int maxClusters)` | 954 | summary>初始化系统。</summary> |
| `NaniteEnhancedMeshAsset ProcessMesh(` | 962 | summary>处理并注册网格资产 (离线管线入口)。</summary> |
| `void UploadToGPU()` | 1007 | summary>上传所有资产到 GPU。</summary> |
| `void Render(RHICommandList cmdList, in CameraData camera,` | 1050 | summary>执行完整的 Nanite 渲染管线。</summary> |
| `void Dispose()` | 1081 |  |

#### `YamaEngine.Rendering.NaniteEnhancedMeshAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/NaniteVirtualGeometryEnhanced.cs:1094`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>处理后的 Nanite 网格资产。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid AssetId` | 1096 |  |
| `string Name` | 1097 |  |
| `List<NaniteEnhancedCluster> Clusters` | 1098 |  |
| `List<NaniteEnhancedVertex> Vertices` | 1099 |  |
| `List<NaniteEnhancedTriangle> Triangles` | 1100 |  |
| `Vector3 BoundsCenter` | 1101 |  |
| `float BoundsRadius` | 1102 |  |

### 源文件 `YamaEngine/Rendering/NeuralSuperResolution.cs`

该文件 763 行；下列 4 个类型声明。
文件级 using（3）：`System`, `System.Numerics`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.NeuralSRModel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/NeuralSuperResolution.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 超分辨率后端模型。不同模型使用不同的上采样算法。 / /summary>

#### `YamaEngine.Rendering.SRQualityMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/NeuralSuperResolution.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 超分辨率质量模式。控制输入分辨率相对于输出分辨率的比例。 / /summary>

#### `YamaEngine.Rendering.NeuralSRConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/NeuralSuperResolution.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 超分辨率系统配置。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NeuralSRModel Model` | 73 | summary>超分辨率模型。</summary> |
| `SRQualityMode QualityMode` | 75 | summary>质量模式。</summary> |
| `float Sharpness` | 77 | summary>RCAS 锐化强度 (0.0 ~ 1.0, 0=关闭, 0.5=默认)。</summary> |
| `float TemporalStrength` | 79 | summary>时域重建强度 (0.0 ~ 1.0)。</summary> |
| `int MaxHistoryFrames` | 81 | summary>最大历史帧回溯数 (用于重投影)。</summary> |
| `bool EnableAutoExposure` | 83 | summary>是否启用自动曝光。</summary> |
| `float JitterPhaseOffset` | 85 | summary>抖动相位偏移 (避免与 TAA 抖动冲突)。</summary> |
| `float VelocityThreshold` | 87 | summary>速度缓冲区阈值 (运动矢量长度超过此值则标记为高速)。</summary> |
| `static float GetQualityScale(SRQualityMode mode)` | 90 | summary>获取质量模式对应的分辨率缩放因子。</summary> |

#### `YamaEngine.Rendering.NeuralSuperResolution`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/NeuralSuperResolution.cs:109`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / AI 超分辨率系统: 将低分辨率渲染图像重建为全分辨率输出。 / 支持多种后端模型 (FSR3/DLSS3/XeSS/Internal)，内建 FSR3 兼容着色器。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `NeuralSRModel Model` | 133 | summary>当前使用的模型。</summary> |
| `NeuralSRConfig Config` | 135 | summary>当前配置。</summary> |
| `int FrameIndex` | 137 | summary>当前帧索引。</summary> |
| `bool IsInitialized` | 139 | summary>是否已初始化。</summary> |
| `NeuralSuperResolution(RHIDevice device, RenderGraph graph)` | 142 | summary>构造神经超分器并关联设备与渲染图。</summary> |
| `void SetQualityMode(int mode)` | 151 | summary>设置质量模式 (1=性能, 2=平衡, 3=质量)。</summary> |
| `void AttachToPipeline(WorldRenderPipeline pipeline)` | 156 | summary>将神经超分器挂接到渲染管线。</summary> |
| `float CurrentResolutionScale` | 163 | summary> |
| `void Initialize(RHIDevice device, NeuralSRModel model, NeuralSRConfig? config = null)` | 175 | summary> |
| `void Upscale(RHICommandList cmd, RHITexture input, RHITexture output,` | 213 | summary> |
| `void Reconstruct(RHICommandList cmd, RHITexture color, RHITexture depth,` | 254 | summary> |
| `Vector2 GenerateJitter(Vector2 resolution, int frameIndex)` | 284 | summary> |
| `Vector2 GenerateJitterNDC(Vector2 resolution, int frameIndex)` | 295 | summary> |
| `void Dispose()` | 452 |  |
| `const string FSR_EASU_CS = @"` | 480 | summary> |
| `const string SharpeningPS = @"` | 567 | summary> |
| `const string TemporalAccumulationCS = @"` | 640 | summary> |
| `const string FSR_RCAS_PS = SharpeningPS` | 761 | summary>FSR3 RCAS 像素着色器引用 (与 SharpeningPS 功能等价)。</summary> |

### 源文件 `YamaEngine/Rendering/ParticleRenderer.cs`

该文件 341 行；下列 2 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.ParticleData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ParticleRenderer.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 单个粒子数据（CPU → GPU 桥接格式）。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 26 |  |
| `Vector3 Velocity` | 27 |  |
| `float Size` | 28 |  |
| `Vector4 Color` | 29 |  |
| `float Life;      // 0.0 = 新生, 1.0 = 死亡` | 30 |  |
| `float MaxLife` | 31 |  |
| `float Rotation` | 32 |  |

#### `YamaEngine.Rendering.ParticleRenderer`

- 类别：`public class`
- 声明位置：`YamaEngine/Rendering/ParticleRenderer.cs:38`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / GPU 粒子渲染器 — 将 FlowVFX 模拟的粒子数据渲染为屏幕上的点精灵。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ParticleRenderer(RHIDevice device)` | 66 |  |
| `void Initialize()` | 74 | summary> |
| `void UploadParticles(IReadOnlyList<ParticleData> particles, Vector3 cameraRight, Vector3 cameraUp)` | 188 | summary> |
| `void RenderParticles(RHICommandList cmd, in CameraData camera, Matrix4x4 emitterWorldMatrix)` | 242 | summary> |
| `void Dispose()` | 329 |  |

### 源文件 `YamaEngine/Rendering/ParticleShaders.cs`

该文件 269 行；下列 6 个类型声明。
文件级 using（4）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`

#### `YamaEngine.Rendering.ParticleShaders`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ParticleShaders.cs:18`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 粒子着色器源码与缓冲区构建工具。 / /summary>

#### `YamaEngine.Rendering.ParticleFrameConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ParticleShaders.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>每帧相机常量（Slot 0, b0）</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProjectionMatrix` | 27 |  |
| `Vector3 CameraPosition` | 28 |  |
| `float _pad0` | 29 |  |

#### `YamaEngine.Rendering.ParticleEmitterConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ParticleShaders.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>发射器常量（Slot 1, b1）</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 EmitterWorldMatrix` | 35 |  |
| `Vector4 ParticleColorTint` | 36 |  |
| `float GlobalParticleSize` | 37 |  |
| `float _pad0` | 38 |  |
| `float _pad1` | 39 |  |
| `float _pad2` | 40 |  |
| `const string ParticleVertexShader = @"` | 51 | summary> |

#### `YamaEngine.Rendering.VSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/ParticleShaders.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/ParticleShaders.cs:74`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string ParticlePixelShader = @"` | 95 | summary> |

#### `YamaEngine.Rendering.PSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/ParticleShaders.cs:96`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int ParticleVertexStride = 36` | 124 | summary>单个粒子四边形顶点的字节大小：Position(12) + UV(8) + Color(16) = 36</summary> |
| `static byte[] BuildParticleQuadBuffer(` | 132 | summary> |
| `static byte[] BuildParticleQuadBuffer(` | 161 | summary> |
| `static byte[] BuildParticleIndexBuffer(int particleCount)` | 217 | summary> |

### 源文件 `YamaEngine/Rendering/PathTracer.cs`

该文件 851 行；下列 10 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.PathTracerMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/PathTracer.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>路径追踪模式。</summary>

#### `YamaEngine.Rendering.PathTracerSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PathTracer.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>路径追踪器配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PathTracerMode Mode = PathTracerMode.ReSTIR_DI` | 42 | summary>追踪模式。</summary> |
| `int SamplesPerPixel = 1` | 44 | summary>每像素采样数 (spp)。</summary> |
| `int MaxBounces = 4` | 46 | summary>最大反弹次数。</summary> |
| `int RussianRouletteDepth = 3` | 48 | summary>俄罗斯轮盘截断深度 (之后概率性终止)。</summary> |
| `float RussianRouletteProbability = 0.5f` | 50 | summary>俄罗斯轮盘继续概率。</summary> |
| `bool EnableNEE = true` | 52 | summary>启用 next-event estimation (直接光照采样)。</summary> |
| `bool EnableMIS = true` | 54 | summary>启用多重要性采样 (MIS)。</summary> |
| `bool EnableReSTIR = true` | 56 | summary>启用 ReSTIR 时空重采样。</summary> |
| `int ReSTIRCandidateCount = 32` | 58 | summary>ReSTIR 候选样本数。</summary> |
| `bool EnableDenoiser = true` | 60 | summary>启用 SVGF 降噪。</summary> |
| `int SvgfIterations = 5` | 62 | summary>SVGF atrous 迭代次数。</summary> |
| `bool EnableAccumulation = true` | 64 | summary>启用渐进式累积。</summary> |
| `int MaxAccumulationFrames = 1024` | 66 | summary>最大累积帧数 (超过后重置)。</summary> |
| `bool EnableSubsurface = true` | 68 | summary>启用次表面散射 (SSS)。</summary> |
| `bool EnableVolumetric = false` | 70 | summary>启用体积散射 (参与介质)。</summary> |
| `float MaxRayDistance = 10000.0f` | 72 | summary>光线最大传播距离。</summary> |
| `float RayEpsilon = 0.001f` | 74 | summary>光线最小偏移 (避免自相交)。</summary> |
| `bool EnableEnvironmentImportanceSampling = true` | 76 | summary>启用 HDRI 环境光重要性采样。</summary> |

#### `YamaEngine.Rendering.PathTracerReservoir`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PathTracer.cs:84`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint SampleIndex` | 87 | summary>选中的样本光源索引。</summary> |
| `float TargetPdf` | 89 | summary>选中样本的目标 PDF。</summary> |
| `float WeightSum` | 91 | summary>候选样本权重总和 (sum of w_i)。</summary> |
| `uint CandidateCount` | 93 | summary>候选样本数 (M)。</summary> |
| `float W` | 95 | summary>最终归一化权重 W (用于 MIS)。</summary> |
| `void Update(uint sampleIdx, float targetPdf, float random)` | 98 | summary>更新蓄水池 (流式 WRS)。</summary> |
| `void ComputeWeight(float sourcePdf)` | 110 | summary>计算归一化权重 W。</summary> |
| `void Merge(in PathTracerReservoir other, float random, float jacobian = 1.0f)` | 118 | summary>合并两个蓄水池 (时空复用)。</summary> |

#### `YamaEngine.Rendering.PathTracerBVHNode`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PathTracer.cs:133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 BoundsMin` | 136 | summary>AABB 最小角。</summary> |
| `uint LeftOrFirst` | 138 | summary>左子节点/图元偏移。</summary> |
| `Vector3 BoundsMax` | 140 | summary>AABB 最大角。</summary> |
| `uint PrimitiveCount` | 142 | summary>图元数量 (0 = 内部节点)。</summary> |
| `readonly bool IsLeaf` | 145 | summary>是否为叶子节点。</summary> |

#### `YamaEngine.Rendering.PathTracerVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PathTracer.cs:150`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 153 | summary>位置。</summary> |
| `Vector3 Normal` | 155 | summary>法线。</summary> |
| `Vector2 TexCoord` | 157 | summary>纹理坐标。</summary> |
| `Vector3 Albedo` | 159 | summary>反照率。</summary> |
| `float Roughness` | 161 | summary>粗糙度。</summary> |
| `float Metallic` | 163 | summary>金属度。</summary> |

#### `YamaEngine.Rendering.PathTracerAccelerationStructure`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PathTracer.cs:170`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 路径追踪加速结构: CPU 构建 LBVH → 上传 StructuredBuffer → 供 PathTraceCS 软件遍历。 / 三缓冲 (g_BVHNodes/g_Vertices/g_Indices) 布局与 PathTracerBVHBuilder 严格一致。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool IsBuilt` | 180 | summary>是否已构建。</summary> |
| `int MeshCount` | 182 | summary>已注册网格数。</summary> |
| `int TriangleCount` | 184 | summary>三角形总数 (构建后有效)。</summary> |
| `int NodeCount` | 186 | summary>BVH 节点数 (构建后有效)。</summary> |
| `int MaxDepth` | 188 | summary>BVH 最大深度 (构建后有效)。</summary> |
| `RHIDescriptorHandle BvhNodesSRV` | 191 | summary>g_BVHNodes (t0) SRV。</summary> |
| `RHIDescriptorHandle VerticesSRV` | 193 | summary>g_Vertices (t1) SRV。</summary> |
| `RHIDescriptorHandle IndicesSRV` | 195 | summary>g_Indices (t2) SRV。</summary> |
| `PathTracerAccelerationStructure(RHIDevice device)` | 198 | summary>构造。</summary> |
| `void RegisterMeshGeometry(Guid meshId, Vector3[] vertices, uint[] indices, in Matrix4x4 transform = default)` | 211 | summary> |
| `void BuildAll()` | 252 | summary> |
| `void Dispose()` | 328 | summary>释放。</summary> |

#### `YamaEngine.Rendering.PathTracerEnvironmentSampler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PathTracer.cs:346`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 环境光采样器: 对 HDRI 环境贴图构建重要性采样结构 (2D 累积分布函数)。 / 使光线更倾向射向明亮区域, 显著降低方差。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 355 | summary>环境贴图分辨率。</summary> |
| `int Height` | 357 | summary>环境贴图高度。</summary> |
| `float TotalLuminance` | 359 | summary>总亮度 (用于归一化)。</summary> |
| `bool IsBuilt` | 361 | summary>是否已构建。</summary> |
| `void SetEnvironmentMap(RHITexture envMap)` | 364 | summary>设置环境贴图并构建重要性采样结构。</summary> |
| `void SetDevice(RHIDevice device)` | 401 | summary>设置设备引用 (用于缓冲分配)。</summary> |
| `(Vector3 Direction, Vector3 Radiance, float Pdf) Sample(Vector2 uniform)` | 404 | summary>采样环境光 (返回方向 + 辐射度 + PDF)。</summary> |
| `void Dispose()` | 433 | summary>释放。</summary> |

#### `YamaEngine.Rendering.PathTracerCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PathTracer.cs:444`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewMatrix` | 446 |  |
| `Matrix4x4 ProjMatrix` | 447 |  |
| `Matrix4x4 InvViewMatrix` | 448 |  |
| `Matrix4x4 InvProjMatrix` | 449 |  |
| `Vector3 CameraPos` | 450 |  |
| `float RayEpsilon` | 451 |  |
| `Vector2 InvResolution` | 452 |  |
| `int SamplesPerPixel` | 453 |  |
| `int MaxBounces` | 454 |  |
| `int RussianRouletteDepth` | 455 |  |
| `float RussianRouletteProb` | 456 |  |
| `int EnableNEE` | 457 |  |
| `int EnableMIS` | 458 |  |
| `int EnableReSTIR` | 459 |  |
| `int ReSTIRCandidateCount` | 460 |  |
| `int EnableSSS` | 461 |  |
| `int EnableVolumetric` | 462 |  |
| `float MaxRayDistance` | 463 |  |
| `int FrameIndex` | 464 |  |
| `uint AccumulationFrame` | 465 |  |
| `Vector3 SkyColor` | 466 |  |
| `float SkyIntensity` | 467 |  |
| `Vector2 Jitter` | 468 |  |
| `float Pad0, Pad1` | 469 |  |

#### `YamaEngine.Rendering.PathTracerSvgfCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PathTracer.cs:474`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvResolution` | 476 |  |
| `int Iteration` | 477 |  |
| `int KernelRadius` | 478 |  |
| `float DepthSigma` | 479 |  |
| `float NormalSigma` | 480 |  |
| `float LuminanceSigma` | 481 |  |
| `int StepWidth` | 482 |  |
| `float Pad0, Pad1, Pad2` | 483 |  |

#### `YamaEngine.Rendering.PathTracer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PathTracer.cs:489`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 路径追踪器主类。编排 BVH 构建、光线追踪、材质积分、降噪与累积。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PathTracerSettings Settings` | 522 | summary>配置。</summary> |
| `PathTracerAccelerationStructure? AccelerationStructure` | 524 | summary>加速结构。</summary> |
| `void RegisterMeshGeometry(Guid meshId, Vector3[] vertices, uint[] indices, in Matrix4x4 transform = default)` | 527 | summary>注册网格几何用于路径追踪 (CPU 侧数据; 注册后加速结构待重建)。</summary> |
| `PathTracerEnvironmentSampler? EnvironmentSampler` | 530 | summary>环境采样器。</summary> |
| `bool IsHardwareRTSupported` | 532 | summary>是否支持硬件 RT。</summary> |
| `uint AccumulationFrame` | 534 | summary>累积帧数。</summary> |
| `RHITexture? Result` | 536 | summary>最终输出 (降噪+色调映射后)。</summary> |
| `PathTracer(RHIDevice device, PathTracerSettings? settings = null)` | 539 | summary>构造。</summary> |
| `void Initialize()` | 547 | summary>初始化路径追踪器。</summary> |
| `void Resize(int width, int height)` | 601 | summary>重建屏幕尺寸资源。</summary> |
| `void Render(RHICommandList cmdList, in Matrix4x4 view, in Matrix4x4 proj,` | 636 | summary> |
| `static Vector3 SampleGGX(Vector2 uniform, float roughness, in Vector3 n)` | 790 | summary>GGX 微表面 BRDF 重要性采样方向 (CPU 侧参考实现)。</summary> |
| `static float GGX_D(float nDotH, float roughness)` | 805 | summary>GGX 法线分布函数 D。</summary> |
| `static float Smith_G2(float nDotL, float nDotV, float roughness)` | 814 | summary>Smith 几何遮蔽函数 G2。</summary> |
| `static Vector3 SchlickFresnel(float cosTheta, in Vector3 f0)` | 823 | summary>Schlick 菲涅尔近似。</summary> |
| `void Dispose()` | 829 | summary>释放所有资源。</summary> |

### 源文件 `YamaEngine/Rendering/PathTracerBVHBuilder.cs`

该文件 255 行；下列 2 个类型声明。
文件级 using（3）：`System`, `System.Collections.Generic`, `System.Numerics`

#### `YamaEngine.Rendering.PathTracerBVHBuildResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PathTracerBVHBuilder.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>BVH 构建结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PathTracerBVHNode[] Nodes = Array.Empty<PathTracerBVHNode>()` | 28 | summary>BVH 节点数组 (根节点恒为 0)。</summary> |
| `uint[] Indices = Array.Empty<uint>()` | 30 | summary>索引数组: [0,3T) 顶点索引 + [3T,4T) 叶三角形 ID 列表。</summary> |
| `int TriangleCount` | 32 | summary>三角形总数。</summary> |
| `int LeafCount` | 34 | summary>叶节点数。</summary> |
| `int MaxDepth` | 36 | summary>最大树深 (根=0)。</summary> |

#### `YamaEngine.Rendering.PathTracerBVHBuilder`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/PathTracerBVHBuilder.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>路径追踪 BVH 构建器 (纯 CPU, 无设备依赖, 可单元验证)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static PathTracerBVHBuildResult Build(Vector3[] vertices, uint[] indices, int maxLeafSize = 8)` | 48 | summary> |

### 源文件 `YamaEngine/Rendering/PlanarReflectionSystem.cs`

该文件 1221 行；下列 10 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.ECS`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.PlanarReflectionSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PlanarReflectionSystem.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 平面反射全局设置。对应 UE5 中 FPlanarReflectionScreenPass 的全局参数与 / r.PlanarReflection.* 控制台变量。可在运行期修改。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float GlobalResolutionScale = 0.5f` | 48 | summary>全局反射纹理分辨率倍率 (相对屏幕分辨率)。1.0 = 全分辨率, 0.5 = 半分辨率。</summary> |
| `int MaxActiveReflections = 2` | 51 | summary>同时渲染的反射平面数量上限。多平面场景中按距离选最近的 N 个, 其余回退 SSR。</summary> |
| `int UpdateRate = 1` | 57 | summary> |
| `bool bEnableHalfResolution = false` | 60 | summary>是否强制半分辨率 (在 GlobalResolutionScale 之上再 /2)。</summary> |
| `bool bEnableScreenSpaceFallback = true` | 63 | summary>是否启用远距屏幕空间回退 (SSR)。关闭后超距平面直接不反射。</summary> |
| `int MaxReflectionTextureSize = 2048` | 66 | summary>反射纹理最大边长 (像素), 防止 4K 屏幕下反射纹理过大。</summary> |
| `int MinReflectionTextureSize = 128` | 69 | summary>反射纹理最小边长 (像素)。</summary> |
| `RHIFormat DefaultColorFormat = RHIFormat.R16G16B16A16_Float` | 72 | summary>反射颜色纹理格式 (HDR 场景使用 R16G16B16A16_Float, LDR 使用 R8G8B8A8_UNorm)。</summary> |
| `RHIFormat DefaultDepthFormat = RHIFormat.D32_Float` | 75 | summary>反射深度纹理格式。</summary> |
| `bool bFlipCulling = true` | 81 | summary> |
| `bool bEnabled = true` | 84 | summary>是否启用平面反射系统总开关。</summary> |
| `bool bDrawDebug = false` | 87 | summary>是否绘制调试可视化 (平面边界 / 法线 / 裁剪范围)。</summary> |
| `int PoolBucketCapacity = 4` | 90 | summary>渲染池中每种 (尺寸,格式) 桶保留的空闲纹理上限, 超出则立即销毁。</summary> |

#### `YamaEngine.Rendering.PlanarReflectionComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PlanarReflectionSystem.cs:102`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 平面反射组件。挂载到任意实体上即可声明一个反射平面 (镜面/地板/水面)。 / 对应 UE5 的 UPlanarReflectionComponent。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 PlaneNormal` | 105 | summary>反射平面法线 (世界空间, 无需归一化, 内部会归一化)。通常为 (0,1,0) 表示地板。</summary> |
| `Vector3 PlanePoint` | 108 | summary>反射平面上一点 (世界空间)。配合 PlaneNormal 确定平面位置, 如水面高度点。</summary> |
| `float ResolutionScale` | 111 | summary>反射纹理分辨率倍率 (相对屏幕)。0 = 使用全局 GlobalResolutionScale。</summary> |
| `float MaxViewDistance` | 114 | summary>最大反射距离 (世界单位)。超出此距离的平面不参与渲染, 回退 SSR。</summary> |
| `bool bUseHDR` | 117 | summary>是否使用 HDR 反射纹理。HDR 反射能保留高光过曝信息。</summary> |
| `bool bScreenSpaceFallback` | 120 | summary>远距是否回退到屏幕空间反射 (SSR)。关闭则超距直接消失。</summary> |
| `float FresnelStrength` | 123 | summary>菲涅尔强度。控制掠射角下反射增强的程度 (水面尤其依赖)。</summary> |
| `Vector2 DistanceFade` | 126 | summary>距离淡出 (x=起始距离, y=结束距离)。在 [x,y] 区间内反射线性淡出到 0。</summary> |
| `bool bEnabled` | 129 | summary>组件是否启用。</summary> |
| `int Priority` | 132 | summary>优先级 (相同距离时数值大的优先被选中渲染)。</summary> |
| `bool bTwoSided` | 135 | summary>是否双面反射 (法线正反两侧都反射)。水面通常 false, 镜子 true。</summary> |
| `bool bUsingScreenSpaceFallback` | 138 | summary>本帧是否已回退到 SSR (由系统填写, 供材质读取)。</summary> |
| `float CurrentStrength` | 141 | summary>本帧反射强度 (0~1, 已结合距离淡出与菲涅尔, 由系统填写, 供材质读取)。</summary> |
| `static PlanarReflectionComponent CreateFloor(float planeY, float resolutionScale = 0.5f)` | 144 | summary>构造一个典型地板/水面反射组件的便捷默认值。</summary> |

#### `YamaEngine.Rendering.PlanarReflectionCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PlanarReflectionSystem.cs:172`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ReflectionViewProj` | 175 | summary>反射摄像机 视图×投影 (含斜裁剪)。材质用它把世界坐标投影到反射纹理 UV。</summary> |
| `Matrix4x4 InvReflectionViewProj` | 178 | summary>ReflectionViewProj 的逆矩阵。用于从反射纹理 UV 反推世界坐标 (光线步进等)。</summary> |
| `Vector4 Plane` | 181 | summary>反射平面方程 (法线.xyz, d), 世界空间: dot(normal, p) + d = 0。</summary> |
| `Vector3 PlanePoint` | 184 | summary>平面上一点 (世界空间)。</summary> |
| `float FresnelStrength` | 187 | summary>菲涅尔强度。</summary> |
| `Vector2 DistanceFade` | 190 | summary>距离淡出 (起始, 结束)。</summary> |
| `float MaxViewDistance` | 193 | summary>最大反射距离。</summary> |
| `float ResolutionScale` | 196 | summary>分辨率倍率。</summary> |
| `Vector2 TextureSize` | 199 | summary>反射纹理尺寸 (像素)。</summary> |
| `float Strength` | 202 | summary>本帧反射强度 (已结合距离淡出)。材质按此 alpha 混合反射纹理。</summary> |
| `int bUseHDR` | 205 | summary>是否使用 HDR 纹理 (1=是, 0=否)。</summary> |
| `int bUsingSSR` | 208 | summary>是否回退到 SSR (1=是, 0=否)。</summary> |
| `float _pad0` | 211 | summary>对齐填充。</summary> |

#### `YamaEngine.Rendering.PlanarReflectionResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PlanarReflectionSystem.cs:222`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 一张反射纹理的运行期句柄。材质 (如水面/镜面材质) 通过实体 ID 查询本结果, / 取 ReflectionSRV 采样反射颜色, 取 ConstantBuffer 绑定反射参数。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 225 | summary>所属实体 ID。</summary> |
| `RHITexture? ReflectionColor` | 228 | summary>反射颜色纹理。</summary> |
| `RHIDescriptorHandle ReflectionSRV` | 231 | summary>反射颜色 SRV (供像素着色器采样)。</summary> |
| `RHIBuffer? ConstantBuffer` | 234 | summary>反射参数常量缓冲。</summary> |
| `ulong ConstantBufferGpuAddr` | 237 | summary>常量缓冲 GPU 虚拟地址。</summary> |
| `Matrix4x4 ReflectionViewProj` | 240 | summary>反射 (视图×投影), 含斜裁剪。</summary> |
| `Vector4 Plane` | 243 | summary>世界空间平面方程 (normal.xyz, d)。</summary> |
| `float Strength` | 246 | summary>本帧反射强度 (0~1)。</summary> |
| `float Fresnel` | 249 | summary>菲涅尔项 (0~1)。</summary> |
| `bool bUsingScreenSpaceFallback` | 252 | summary>是否已回退到 SSR。</summary> |
| `int Width, Height` | 255 | summary>反射纹理宽高。</summary> |
| `bool bUpdatedThisFrame` | 258 | summary>是否本帧已更新 (false 表示复用上帧结果)。</summary> |
| `PlanarReflectionCB CBData` | 264 | summary>常量缓冲数据快照 (CPU 侧)。</summary> |
| `void Dispose()` | 269 | inheritdoc/> |

#### `YamaEngine.Rendering.PlanarReflectionMath`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/PlanarReflectionSystem.cs:288`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 平面反射数学工具集。所有矩阵采用 System.Numerics 行向量约定 (p' = p * M), / 与引擎现有 TransformComponent.Matrix / ForwardRenderer 一致。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 Reflect(Vector3 v, Vector3 n)` | 294 | summary> |
| `static Vector3 ReflectCameraPosition(Vector3 camPos, Vector3 planeNormal, Vector3 planePoint)` | 304 | summary> |
| `static Matrix4x4 BuildReflectionMatrix(Vector3 planePoint, Vector3 planeNormal)` | 316 | summary> |
| `static Matrix4x4 BuildReflectedView(in Matrix4x4 view, Vector3 planePoint, Vector3 planeNormal)` | 338 | summary> |
| `static Matrix4x4 ReflectCameraView(Matrix4x4 view, Vector3 normal)` | 345 | summary> |
| `static Vector4 TransformWorldPlaneToView(Vector4 worldPlane, in Matrix4x4 view)` | 361 | summary> |
| `static Matrix4x4 ObliqueProjection(Matrix4x4 proj, Vector4 clipPlane)` | 393 | summary> |
| `static float ComputeFresnel(Vector3 viewDir, Vector3 normal, float fresnel0, float strength)` | 434 | summary> |
| `static float DistanceToPlane(Vector3 p, Vector3 planeNormal, Vector3 planePoint)` | 445 | summary>计算点到平面的有符号距离 (法线需归一化)。</summary> |
| `static float DistanceFadeAlpha(float distance, Vector2 fade)` | 452 | summary>把距离映射到 [fadeStart, fadeEnd] 区间的线性淡出 alpha (远端为 0)。</summary> |

#### `YamaEngine.Rendering.PooledReflectionRT`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PlanarReflectionSystem.cs:465`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>池化的一组反射 RT (颜色 + 深度, 含视图句柄)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? ColorTexture` | 467 |  |
| `RHIDescriptorHandle ColorRTV` | 468 |  |
| `RHIDescriptorHandle ColorSRV` | 469 |  |
| `RHITexture? DepthTexture` | 470 |  |
| `RHIDescriptorHandle DepthDSV` | 471 |  |
| `int Width` | 472 |  |
| `int Height` | 473 |  |
| `RHIFormat ColorFormat` | 474 |  |
| `bool InUse` | 475 |  |

#### `YamaEngine.Rendering.ReflectionRenderTargetPool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PlanarReflectionSystem.cs:482`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 反射渲染目标池。按 (宽, 高, 颜色格式) 分桶, Acquire 优先复用空闲纹理, / 否则新建; Release 归还桶供下次复用。对应 UE5 的 RenderTargetPool 机制。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReflectionRenderTargetPool(RHIDevice device, PlanarReflectionSettings settings)` | 492 | summary>构造。</summary> |
| `PooledReflectionRT Acquire(int width, int height, RHIFormat colorFormat,` | 501 | summary> |
| `void Release(PooledReflectionRT rt)` | 588 | summary>归还 RT 到桶, 供下次复用。</summary> |
| `void Trim()` | 614 | summary>清理所有空闲 (未使用) 的池化纹理, 回收显存。</summary> |
| `void Dispose()` | 642 | inheritdoc/> |
| `delegate void PlanarReflectionSceneRender(` | 664 | summary> |

#### `YamaEngine.Rendering.PlanarReflectionRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PlanarReflectionSystem.cs:676`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 平面反射渲染器。负责单个反射平面的: 反射摄像机计算、斜裁剪投影、 / 反射 RT 设置/清屏、调用场景渲染回调、上传常量缓冲、产出反射结果。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PlanarReflectionSceneRender? SceneRenderCallback` | 684 | summary>场景渲染回调。未绑定时反射纹理仅被清屏 (便于先跑通管线)。</summary> |
| `Vector3 SunDirection` | 687 | summary>主光源方向 (世界空间, 指向光源), 用于反射 Pass 的场景着色。</summary> |
| `PlanarReflectionRenderer(RHIDevice device, PlanarReflectionSettings settings,` | 690 | summary>构造。</summary> |
| `void RenderReflection(RHICommandList cmd, in PlanarReflectionComponent comp,` | 710 | summary> |
| `void Dispose()` | 829 | inheritdoc/> |
| `delegate void PlanarReflectionDebugLine(Vector3 a, Vector3 b, Vector4 color)` | 841 | summary>调试线段绘制回调 (宿主绑定到引擎 DebugLineRenderer)。</summary> |

#### `YamaEngine.Rendering.PlanarReflectionDebugger`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PlanarReflectionSystem.cs:847`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 平面反射调试器。绘制反射平面边界、法线、裁剪范围, 对应 UE5 的 / ShowFlag.PlanarReflections / PlanarReflectionDebug 视图模式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PlanarReflectionDebugLine? LineDraw` | 850 | summary>调试线绘制回调。</summary> |
| `void DrawPlane(Vector3 planeNormal, Vector3 planePoint, float size,` | 853 | summary>绘制单个反射平面的边界 (size×size 的方形) + 法线 + 裁剪范围。</summary> |
| `void DrawClipRange(Vector3 planeNormal, Vector3 planePoint,` | 882 | summary>绘制距离淡出范围 (两个同心方形)。</summary> |

#### `YamaEngine.Rendering.PlanarReflectionSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PlanarReflectionSystem.cs:900`
- 继承/泛型尾缀：`: ISystem, IDisposable`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 平面反射 ECS 系统。每帧收集所有 PlanarReflectionComponent, 按到主摄像机距离排序, / 选择前 MaxActiveReflections 个进行渲染, 管理 RT 池与结果字典, 实现隔帧更新与

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 903 | inheritdoc/> |
| `int ScreenWidth` | 920 | summary>屏幕宽度 (像素), 宿主每帧设置。</summary> |
| `int ScreenHeight` | 922 | summary>屏幕高度 (像素), 宿主每帧设置。</summary> |
| `Matrix4x4 MainView` | 926 | summary>主摄像机视图矩阵覆盖 (非零则使用, 否则从 CameraComponent 计算)。</summary> |
| `Matrix4x4 MainProj` | 928 | summary>主摄像机投影矩阵覆盖。</summary> |
| `Vector3 MainCameraPosition` | 930 | summary>主摄像机世界位置覆盖。</summary> |
| `bool bUseCameraOverride` | 932 | summary>是否使用覆盖的主摄像机矩阵。</summary> |
| `PlanarReflectionSettings Settings` | 935 | summary>设置 (运行期可改)。</summary> |
| `PlanarReflectionRenderer? Renderer` | 937 | summary>渲染器 (宿主可绑定其 SceneRenderCallback)。</summary> |
| `PlanarReflectionDebugger? Debugger` | 939 | summary>调试器。</summary> |
| `PlanarReflectionSystem() : this(new PlanarReflectionSettings())` | 942 | summary>无参构造 (延迟到首次 Update 时按需初始化, 需先设置 Device)。</summary> |
| `PlanarReflectionSystem(PlanarReflectionSettings settings)` | 945 | summary>带设置的构造。</summary> |
| `PlanarReflectionSystem(RHIDevice device, PlanarReflectionSettings? settings = null)` | 951 | summary>指定设备构造并立即初始化子系统。</summary> |
| `void Initialize(RHIDevice device)` | 958 | summary>初始化池 / 渲染器 / 调试器。可在设置 Device 后调用。</summary> |
| `RHIDevice? Device` | 967 | summary>设置设备 (用于无参构造后注入)。</summary> |
| `PlanarReflectionResult? GetResult(int entityId)` | 981 | summary>查询某实体的反射结果 (供材质/水面系统采样)。</summary> |
| `IReadOnlyDictionary<int, PlanarReflectionResult> ActiveResults` | 987 | summary>当前所有活跃反射结果。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 990 | inheritdoc/> |
| `void ClearResults()` | 1199 | summary>清空所有反射结果并释放 RT (场景切换时调用)。</summary> |
| `void Dispose()` | 1214 | inheritdoc/> |

### 源文件 `YamaEngine/Rendering/PostProcessStack.cs`

该文件 1471 行；下列 7 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.PostProcessEffectType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/PostProcessStack.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 后处理特效类型枚举。每种特效对应独立的 Pass 管线和配置结构。 / /summary>

#### `YamaEngine.Rendering.VolumeBoundsType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/PostProcessStack.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>体积影响范围类型。</summary>

#### `YamaEngine.Rendering.PostProcessProfile`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PostProcessStack.cs:86`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 后处理配置文件：包含所有后处理特效的参数配置。 / 每种 Settings 是可序列化的值类型结构体。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `BloomSettings Bloom = BloomSettings.Default` | 90 | summary>泛光设置。</summary> |
| `DepthOfFieldSettings DepthOfField = DepthOfFieldSettings.Default` | 94 | summary>景深设置。</summary> |
| `MotionBlurSettings MotionBlur = MotionBlurSettings.Default` | 98 | summary>运动模糊设置。</summary> |
| `ChromaticAberrationSettings ChromaticAberration` | 102 | summary>色差设置。</summary> |
| `VignetteSettings Vignette = VignetteSettings.Default` | 106 | summary>暗角设置。</summary> |
| `FilmGrainSettings FilmGrain` | 110 | summary>胶片颗粒设置。</summary> |
| `ToneMappingSettings ToneMapping` | 114 | summary>色调映射设置。</summary> |
| `FXAASettings FXAA = FXAASettings.Default` | 118 | summary>FXAA抗锯齿设置。</summary> |
| `GodRaySettings GodRays` | 122 | summary>上帝光线设置。</summary> |
| `ColorGradingSettings ColorGrading = ColorGradingSettings.Default` | 126 | summary>颜色分级设置。</summary> |
| `bool IsEnabled(PostProcessEffectType type)` | 129 | summary>获取指定特效类型的启用状态。</summary> |
| `void ResetToDefaults()` | 151 | summary>重置所有参数为默认值。</summary> |
| `PostProcessProfile Clone()` | 166 | summary>深度拷贝。</summary> |
| `void Dispose()` | 186 |  |

#### `YamaEngine.Rendering.PostProcessMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PostProcessStack.cs:201`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 后处理材质：封装全屏后处理Pass的着色器和纹理绑定。 / 使用全屏三角形（3个顶点，无索引缓冲）进行绘制。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 204 | summary>材质名称。</summary> |
| `byte[]? VertexShaderBytecode` | 207 | summary>顶点着色器字节码（全屏三角形）。</summary> |
| `byte[]? PixelShaderBytecode` | 210 | summary>像素着色器字节码。</summary> |
| `int ConstantBufferSize` | 219 | summary>常量缓冲区数据大小。</summary> |

#### `YamaEngine.Rendering.TextureSlot`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/PostProcessStack.cs:225`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>输入纹理槽位枚举。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PostProcessMaterial(string name, RHIDevice? device = null)` | 268 | summary>构造后处理材质。</summary> |
| `void SetShaders(byte[]? vs, byte[]? ps)` | 276 | summary>设置着色器字节码。</summary> |
| `void SetConstantBufferSize(int size)` | 283 | summary>设置常量缓冲大小。</summary> |
| `void SetTexture(TextureSlot slot, RHITexture? texture)` | 289 | summary>绑定输入纹理到指定槽位。</summary> |
| `RHITexture? GetTexture(TextureSlot slot)` | 295 | summary>获取指定槽位的输入纹理。</summary> |
| `void CreateFullScreenResources(RHIDevice device)` | 301 | summary>创建全屏顶点缓冲。</summary> |
| `void BuildPipeline(RHIDevice device, RHIFormat renderTargetFormat)` | 314 | summary>构建 RHI 管线。</summary> |
| `RHIPipelineState? PipelineState` | 374 | summary>获取管线状态（需先调用 BuildPipeline）。</summary> |
| `RHIRootSignature? RootSignature` | 377 | summary>获取根签名。</summary> |
| `RHIBuffer? VertexBuffer` | 380 | summary>获取全屏顶点缓冲。</summary> |
| `IReadOnlyDictionary<int, RHITexture?> BoundTextures` | 383 | summary>获取所有绑定的纹理槽位。</summary> |
| `void Dispose()` | 386 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.PostProcessStack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PostProcessStack.cs:403`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 后处理特效栈管理器：管理多个 PostProcessVolume 的叠加混合， / 生成最终渲染参数，驱动所有后处理 Pass 的执行。

#### `YamaEngine.Rendering.PipelineStage`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/PostProcessStack.cs:412`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：28
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>后处理管线执行阶段。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PostProcessProfile GlobalProfile` | 462 | summary>全局默认配置。</summary> |
| `bool Enabled` | 483 | summary>是否启用后处理（全局开关）。</summary> |
| `IReadOnlyList<PostProcessEffectType> ActiveEffects` | 486 | summary>当前激活的特效列表。</summary> |
| `void ToggleEffect(PostProcessEffectType effect)` | 489 | summary>切换指定特效的启用状态。</summary> |
| `void ClearActiveEffects()` | 496 | summary>清空全部激活特效。</summary> |
| `float Time` | 541 | summary>当前帧时间。</summary> |
| `int FrameIndex` | 543 | summary>当前帧索引。</summary> |
| `PostProcessProfile BlendedProfile` | 546 | summary>最终混合后的配置（只读）。</summary> |
| `float CurrentExposure` | 549 | summary>当前曝光值。</summary> |
| `PostProcessStack(RHIDevice device, PostProcessProfile? globalProfile = null)` | 554 | summary>构造后处理栈。</summary> |
| `void Initialize(int width, int height)` | 564 | summary>初始化栈：创建管线和资源。</summary> |
| `void Resize(int width, int height)` | 758 | summary>窗口尺寸变化时重新分配资源。</summary> |
| `void AddVolume(PostProcessVolume volume)` | 777 | summary>添加后处理体积。</summary> |
| `bool RemoveVolume(PostProcessVolume volume)` | 790 | summary>移除后处理体积。</summary> |
| `IReadOnlyList<PostProcessVolume> Volumes` | 798 | summary>获取所有已注册体积的只读列表。</summary> |
| `void MarkDirty()` | 801 | summary>标记需要重新混合（编辑器参数修改时调用）。</summary> |
| `void Evaluate(Vector3 cameraPosition, IReadOnlyList<Vector4>? cameraFrustumPlanes = null)` | 810 | summary> |
| `PostProcessProfile EditGlobalProfile` | 1166 | summary>获取全局配置的可修改引用（编辑器滑块绑定）。</summary> |
| `void SetGlobalParameter(PostProcessEffectType type, string parameterName, float value)` | 1169 | summary>通过特效类型和参数名修改全局配置。</summary> |
| `(RHITexture A, RHITexture B) PingPongTextures` | 1306 | summary>获取 Ping-Pong 纹理对。</summary> |
| `RHITexture? BloomMipChain` | 1309 | summary>获取 Bloom Mip链纹理。</summary> |
| `(RHITexture? TileMax, RHITexture? NeighborMax) MotionBlurTiles` | 1312 | summary>获取运动模糊 Tile 缓冲。</summary> |
| `RHITexture? CoCTexture` | 1316 | summary>获取 CoC 纹理。</summary> |
| `(RHITexture? Occlusion, RHITexture? Scattering) GodRayTextures` | 1319 | summary>获取 God Ray 缓冲。</summary> |
| `RHIBuffer? ExposureBuffer` | 1323 | summary>获取曝光缓冲。</summary> |
| `RHIRootSignature? RootSignature` | 1326 | summary>获取根签名。</summary> |
| `void RenderPostProcess(` | 1334 | summary> |
| `void Dispose()` | 1445 | summary>释放所有资源。</summary> |

### 源文件 `YamaEngine/Rendering/PostProcessStackGLSL.cs`

该文件 225 行；下列 1 个类型声明。

#### `YamaEngine.Rendering.PostProcessStackGLSL`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/PostProcessStackGLSL.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>后处理栈真实 GLSL shader 源码。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string BloomExtractFragmentShader = @"#version 450 core` | 17 |  |
| `const string BloomBlurFragmentShader = @"#version 450 core` | 36 |  |
| `const string TonemapFragmentShader = @"#version 450 core` | 56 |  |
| `const string ColorGradingFragmentShader = @"#version 450 core` | 76 |  |
| `const string DepthOfFieldFragmentShader = @"#version 450 core` | 107 |  |
| `const string MotionBlurFragmentShader = @"#version 450 core` | 138 |  |
| `const string VignetteFragmentShader = @"#version 450 core` | 159 |  |
| `const string ChromaticAberrationFragmentShader = @"#version 450 core` | 173 |  |
| `const string CompositeFragmentShader = @"#version 450 core` | 191 |  |

### 源文件 `YamaEngine/Rendering/PostProcessSystem.cs`

该文件 530 行；下列 1 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.PostProcessSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Rendering/PostProcessSystem.cs:18`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：32
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 后处理系统 — 色调映射 + 泛光(Bloom)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 57 | summary>当前宽度。</summary> |
| `int Height` | 59 | summary>当前高度。</summary> |
| `float Exposure = 1.0f` | 62 | summary>曝光值。</summary> |
| `float BloomIntensity = 0.8f` | 64 | summary>泛光强度。</summary> |
| `float BloomThreshold = 1.0f` | 66 | summary>泛光阈值。</summary> |
| `PostProcessSystem(RHIDevice device, int width, int height)` | 68 |  |
| `void Initialize()` | 75 |  |
| `void Resize(int width, int height)` | 86 | summary>调整尺寸（尺寸变化时重新创建资源）。</summary> |
| `RHIDescriptorHandle GetSceneColorRTV()` | 112 | summary>获取场景颜色渲染目标（主渲染通道输出到这里）。</summary> |
| `RHIDescriptorHandle GetSceneColorSRV()` | 115 | summary>获取场景颜色着色器资源视图。</summary> |
| `void RenderPostProcess(RHICommandList cmd, RHIDescriptorHandle outputRTV, int outputWidth, int outputHeight)` | 120 | summary> |
| `void Dispose()` | 483 |  |
| `Vector2 BlurDirection` | 507 |  |
| `Vector2 TexelSize` | 508 |  |
| `float BloomThreshold` | 509 |  |
| `float BloomIntensity` | 510 |  |
| `float Exposure` | 511 |  |
| `float Pad0` | 512 |  |
| `Vector4 Pad1` | 514 |  |
| `Vector4 Pad2` | 515 |  |
| `Vector4 Pad3` | 516 |  |
| `Vector4 Pad4` | 517 |  |
| `Vector4 Pad5` | 518 |  |
| `Vector4 Pad6` | 519 |  |
| `Vector4 Pad7` | 520 |  |
| `Vector4 Pad8` | 521 |  |
| `Vector4 Pad9` | 522 |  |
| `Vector4 Pad10` | 523 |  |
| `Vector4 Pad11` | 524 |  |
| `Vector4 Pad12` | 525 |  |
| `Vector4 Pad13` | 526 |  |
| `Vector4 Pad14` | 527 |  |

### 源文件 `YamaEngine/Rendering/PostProcessVolume.cs`

该文件 1016 行；下列 23 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.ECS`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.VolumeShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>后处理体积的形状类型。</summary>

#### `YamaEngine.Rendering.VolumeBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>体积混合模式：决定该体积如何与其它体积叠加（预留扩展，当前按优先级+权重混合）。</summary>

#### `YamaEngine.Rendering.SsaoQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSAO（屏幕空间环境光遮蔽）质量档位。</summary>

#### `YamaEngine.Rendering.SsrQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSR（屏幕空间反射）质量档位。</summary>

#### `YamaEngine.Rendering.ExposureOverride`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>自动曝光覆盖块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Override` | 67 |  |
| `bool Enabled` | 68 |  |
| `float Key` | 69 |  |
| `float Compensation` | 70 |  |
| `float AdaptationSpeed` | 71 |  |
| `float ManualExposure` | 72 |  |
| `float MinExposure` | 73 |  |
| `float MaxExposure` | 74 |  |
| `static implicit operator float(ExposureOverride e)` | 77 | summary>便捷转换：取手动曝光值（供传统实现直接赋给 float）。</summary> |

#### `YamaEngine.Rendering.DepthOfFieldOverride`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>景深（DoF）覆盖块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Override` | 83 |  |
| `bool Enabled` | 84 |  |
| `float FocusDistance` | 85 |  |
| `float Aperture` | 86 |  |
| `int BokehShape;          // 对应 BokehShape 枚举值` | 87 |  |
| `float MaxBokehRadius` | 88 |  |
| `float NearFocusStart` | 89 |  |
| `float FarFocusStart` | 90 |  |

#### `YamaEngine.Rendering.MotionBlurOverride`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>运动模糊覆盖块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Override` | 96 |  |
| `bool Enabled` | 97 |  |
| `float Strength` | 98 |  |
| `int Samples` | 99 |  |

#### `YamaEngine.Rendering.BloomOverride`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:103`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>泛光（Bloom）覆盖块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Override` | 105 |  |
| `bool Enabled` | 106 |  |
| `float Threshold` | 107 |  |
| `float Intensity` | 108 |  |
| `float Radius` | 109 |  |
| `Vector3 Tint` | 110 |  |

#### `YamaEngine.Rendering.LensFlareOverride`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:114`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>镜头光晕（Lens Flare）覆盖块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Override` | 116 |  |
| `bool Enabled` | 117 |  |
| `float Intensity` | 118 |  |
| `int RayCount` | 119 |  |

#### `YamaEngine.Rendering.ChromaticAberrationOverride`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>色差（Chromatic Aberration）覆盖块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Override` | 125 |  |
| `bool Enabled` | 126 |  |
| `float Amount` | 127 |  |
| `float RadialStart` | 128 |  |

#### `YamaEngine.Rendering.VignetteOverride`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:132`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>暗角（Vignette）覆盖块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Override` | 134 |  |
| `bool Enabled` | 135 |  |
| `float Intensity` | 136 |  |
| `float Radius` | 137 |  |
| `float Softness` | 138 |  |
| `Vector3 Color` | 139 |  |

#### `YamaEngine.Rendering.FilmGrainOverride`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:143`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>胶片颗粒（Film Grain）覆盖块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Override` | 145 |  |
| `bool Enabled` | 146 |  |
| `float Intensity` | 147 |  |
| `float Size` | 148 |  |
| `float Speed` | 149 |  |

#### `YamaEngine.Rendering.TonemappingOverride`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:153`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>色调映射覆盖块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Override` | 155 |  |
| `int Operator;           // 对应 TonemapOperator 枚举值` | 156 |  |
| `bool ApplySRGB` | 157 |  |

#### `YamaEngine.Rendering.ColorGradingOverride`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:161`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>颜色分级覆盖块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Override` | 163 |  |
| `bool Enabled` | 164 |  |
| `float WhiteBalanceTemp` | 165 |  |
| `float WhiteBalanceTint` | 166 |  |
| `float Saturation` | 167 |  |
| `float Contrast` | 168 |  |
| `float Gain` | 169 |  |
| `Vector3 ColorOffset` | 170 |  |
| `float LutIntensity` | 171 |  |
| `bool HasLut` | 172 |  |
| `RHITexture? LutTexture` | 173 |  |

#### `YamaEngine.Rendering.SsaoOverride`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:177`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSAO 覆盖块（供 SSAO Pass 消费，PostProcessingStack 暂不直接使用）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Override` | 179 |  |
| `bool Enabled` | 180 |  |
| `int Quality;            // 对应 SsaoQuality 枚举值` | 181 |  |
| `float Radius` | 182 |  |
| `float Intensity` | 183 |  |
| `float Power` | 184 |  |

#### `YamaEngine.Rendering.SsrOverride`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:188`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSR 覆盖块（供 SSR Pass 消费，PostProcessingStack 暂不直接使用）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Override` | 190 |  |
| `bool Enabled` | 191 |  |
| `int Quality;            // 对应 SsrQuality 枚举值` | 192 |  |
| `float MaxRoughness` | 193 |  |
| `float Intensity` | 194 |  |

#### `YamaEngine.Rendering.OutputScaleOverride`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:198`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>输出缩放覆盖块。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Override` | 200 |  |
| `float Scale` | 201 |  |

#### `YamaEngine.Rendering.PostProcessSettings`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:209`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 后处理设置结构（体积版）。每个特效块可独立覆盖；Override=false 表示 / “使用上一级”（更低优先级体积或引擎默认）。default(PostProcessSettings)

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 212 | summary>整体后处理开关（传统实现使用）。</summary> |
| `ExposureOverride Exposure` | 213 |  |
| `DepthOfFieldOverride DoF` | 214 |  |
| `MotionBlurOverride MotionBlur` | 215 |  |
| `BloomOverride Bloom` | 216 |  |
| `LensFlareOverride LensFlare` | 217 |  |
| `ChromaticAberrationOverride ChromaticAberration` | 218 |  |
| `VignetteOverride Vignette` | 219 |  |
| `FilmGrainOverride FilmGrain` | 220 |  |
| `TonemappingOverride Tonemapping` | 221 |  |
| `ColorGradingOverride ColorGrading` | 222 |  |
| `SsaoOverride Ssao` | 223 |  |
| `SsrOverride Ssr` | 224 |  |
| `OutputScaleOverride OutputScale` | 225 |  |
| `static PostProcessSettings EngineDefaults` | 228 | summary>引擎默认设置（所有块 Override=true，值为引擎缺省值），用作混合的最终回退。</summary> |

#### `YamaEngine.Rendering.Contribution`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:301`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>单个体积对最终结果的贡献（设置 + 权重 + 优先级）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly PostProcessSettings Settings` | 303 |  |
| `readonly float Weight` | 304 |  |
| `readonly int Priority` | 305 |  |
| `Contribution(PostProcessSettings settings, float weight, int priority)` | 306 |  |
| `static PostProcessSettings Blend(List<Contribution> activeVolumes)` | 393 | summary> |
| `void ApplyTo(PostProcessingStack stack)` | 549 | summary> |

#### `YamaEngine.Rendering.PostProcessVolume`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:635`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 后处理体积：在世界空间中描述一个区域，摄像机进入该区域时按权重混入其 / 后处理设置。支持球体/盒体/胶囊/凸包四种形状，以及无限范围（全局后处理）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid Id` | 638 | summary>唯一标识。</summary> |
| `string Name` | 641 | summary>体积名称（便于调试）。</summary> |
| `bool IsEnabled` | 644 | summary>是否启用。</summary> |
| `VolumeShape Shape` | 647 | summary>体积形状。</summary> |
| `bool IsInfiniteRange` | 650 | summary>无限范围：为 true 时该体积全局生效（权重恒为 BlendWeight），忽略形状。</summary> |
| `Vector3 Center` | 653 | summary>世界空间中心。</summary> |
| `Quaternion Orientation` | 656 | summary>朝向（盒体/胶囊用）。</summary> |
| `float Radius` | 659 | summary>球体/胶囊半径。</summary> |
| `Vector3 HalfExtents` | 662 | summary>盒体半尺寸。</summary> |
| `float Height` | 665 | summary>胶囊高度（含两端半球）。</summary> |
| `List<Vector4> ConvexPlanes` | 668 | summary>凸包平面列表（法线.xyz + 距离.w，平面方程 dot(N,P) + w &gt;= 0 为内侧）。</summary> |
| `float BlendDistance` | 671 | summary>混合距离：从边界向内/向外过渡的距离，权重在此范围内 smoothstep。</summary> |
| `float BlendWeight` | 674 | summary>该体积的最大影响权重（0~1）。</summary> |
| `PostProcessProfile Profile` | 677 | summary>后处理效果配置（Profile 引用，PostProcessStack 读取）。</summary> |
| `int Priority` | 680 | summary>优先级：数值越大越优先覆盖。</summary> |
| `VolumeBlendMode BlendMode` | 683 | summary>混合模式（预留扩展）。</summary> |
| `PostProcessSettings Settings` | 686 | summary>该体积的后处理设置（仅 Override=true 的块生效）。</summary> |
| `float ComputeWeight(Vector3 point)` | 707 | summary> |
| `bool Contains(Vector3 point)` | 781 | summary>点是否在体积内部（无限范围视为内部）。</summary> |
| `VolumeBoundsType Bounds` | 790 | summary>影响范围类型（供视锥剔除使用）。</summary> |
| `Vector3 BoxCenter` | 798 | summary>盒体中心（世界空间）。</summary> |
| `Vector3 SphereCenter` | 801 | summary>球体中心（世界空间）。</summary> |
| `Vector3 BoxHalfExtents` | 804 | summary>盒体半尺寸。</summary> |
| `float SphereRadius` | 807 | summary>球体半径。</summary> |
| `float ComputeWeightAt(Vector3 point)` | 810 | summary>计算给定点的影响权重（PostProcessStack 兼容入口，别名 ComputeWeight）。</summary> |
| `void Dispose()` | 813 | summary>释放体积（兼容 IDisposable 语义；当前无原生资源）。</summary> |

#### `YamaEngine.Rendering.VolumeStack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:824`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 体积栈：每帧由 VolumeBlendSystem 填充当前帧所有激活体积（设置+权重+优先级）， / 并提供混合接口输出最终后处理参数。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ActiveCount` | 829 | summary>当前帧激活体积数量。</summary> |
| `void Clear()` | 832 | summary>清空当前帧激活列表（每帧开始时调用）。</summary> |
| `void Add(PostProcessVolume volume, float weight)` | 835 | summary>注册一个激活体积的贡献。</summary> |
| `void Add(PostProcessSettings settings, float weight, int priority)` | 843 | summary>注册一个裸贡献（用于代码直接注入）。</summary> |
| `IReadOnlyList<PostProcessSettings.Contribution> Active` | 850 | summary>获取当前帧激活贡献的只读快照。</summary> |
| `PostProcessSettings Blend()` | 853 | summary>混合当前帧所有激活体积，输出最终后处理设置。</summary> |
| `void ApplyTo(PostProcessingStack stack)` | 856 | summary>混合并直接写回 PostProcessingStack。</summary> |

#### `YamaEngine.Rendering.PostProcessVolumeComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:867`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 后处理体积组件（ECS）。挂载到实体上即可让该实体成为一个后处理体积； / 实体的 TransformComponent 提供体积的中心与朝向（可由 SyncFromTransform 同步）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PostProcessVolume? Volume` | 870 | summary>该组件引用的后处理体积实例。</summary> |
| `bool Enabled` | 873 | summary>是否启用。</summary> |
| `float WeightScale` | 876 | summary>权重缩放（乘到计算所得权重上）。</summary> |
| `bool SyncFromTransform` | 879 | summary>是否每帧从实体 TransformComponent 同步体积的中心与朝向。</summary> |

#### `YamaEngine.Rendering.VolumeBlendSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PostProcessVolume.cs:889`
- 继承/泛型尾缀：`: ISystem`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 体积混合系统（ECS ISystem）。每帧： / 1. 确定摄像机位置（外部注入或查询主摄像机实体）；

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 899 | summary>系统名称。</summary> |
| `VolumeStack FrameStack` | 902 | summary>当前帧使用的体积栈（调试/可视化用）。</summary> |
| `VolumeBlendSystem(PostProcessingStack stack)` | 905 | summary>构造：绑定要驱动的后处理栈。</summary> |
| `void AddStandaloneVolume(PostProcessVolume volume)` | 911 | summary>添加一个不依赖实体的独立体积（代码驱动）。</summary> |
| `bool RemoveStandaloneVolume(PostProcessVolume volume)` | 918 | summary>移除独立体积。</summary> |
| `void SetCameraPosition(Vector3 position)` | 921 | summary>外部注入当前摄像机世界位置（优先于自动查询）。</summary> |
| `void ClearCameraPosition()` | 928 | summary>清除外部注入的摄像机位置，改用自动查询。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 931 | summary>每帧更新：收集、混合、写回。</summary> |

### 源文件 `YamaEngine/Rendering/PostProcessingStack.cs`

该文件 762 行；下列 8 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.PostProcessingSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PostProcessingStack.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：49
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>后处理栈配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool EnableAutoExposure = true` | 24 | summary>启用自动曝光。</summary> |
| `float ExposureKey = 0.18f` | 26 | summary>目标平均亮度 (关键值)。</summary> |
| `float ExposureCompensation = 0.0f` | 28 | summary>曝光补偿 (EV)。</summary> |
| `float ExposureAdaptationSpeed = 1.5f` | 30 | summary>曝光适应速度 (每秒)。</summary> |
| `float MinExposure = -8.0f` | 32 | summary>最小曝光值。</summary> |
| `float MaxExposure = 8.0f` | 34 | summary>最大曝光值。</summary> |
| `float ManualExposure = 0.0f` | 36 | summary>手动曝光值 (关闭自动时使用)。</summary> |
| `bool EnableDoF = true` | 40 | summary>启用景深。</summary> |
| `float FocusDistance = 10.0f` | 42 | summary>对焦距离 (世界单位)。</summary> |
| `float Aperture = 2.8f` | 44 | summary>光圈大小 (f值越小景深越浅)。</summary> |
| `BokehShape BokehShape = BokehShape.Circular` | 46 | summary>散景形状。</summary> |
| `float MaxBokehRadius = 24.0f` | 48 | summary>散景最大半径 (像素)。</summary> |
| `float NearFocusStart = 2.0f` | 50 | summary>近模糊开始距离。</summary> |
| `float FarFocusStart = 20.0f` | 52 | summary>远模糊开始距离。</summary> |
| `bool EnableMotionBlur = true` | 56 | summary>启用运动模糊。</summary> |
| `float MotionBlurStrength = 16.0f` | 58 | summary>运动模糊强度 (最大速度像素)。</summary> |
| `int MotionBlurSamples = 16` | 60 | summary>运动模糊采样数。</summary> |
| `bool EnableBloom = true` | 64 | summary>启用泛光。</summary> |
| `float BloomThreshold = 1.0f` | 66 | summary>泛光阈值 (亮度)。</summary> |
| `float BloomIntensity = 0.8f` | 68 | summary>泛光强度。</summary> |
| `float BloomRadius = 0.85f` | 70 | summary>泛光半径。</summary> |
| `Vector3 BloomTint = new(1.0f, 0.95f, 0.9f)` | 72 | summary>泛光弥散颜色。</summary> |
| `bool EnableLensFlare = true` | 76 | summary>启用镜头光晕。</summary> |
| `float LensFlareIntensity = 0.5f` | 78 | summary>光晕强度。</summary> |
| `int LensFlareRayCount = 6` | 80 | summary>光晕光线数。</summary> |
| `bool EnableChromaticAberration = true` | 84 | summary>启用色差。</summary> |
| `float ChromaticAberrationAmount = 0.002f` | 86 | summary>色差强度。</summary> |
| `float ChromaticAberrationRadialStart = 0.5f` | 88 | summary>色差径向衰减开始。</summary> |
| `bool EnableVignette = true` | 92 | summary>启用暗角。</summary> |
| `float VignetteIntensity = 0.5f` | 94 | summary>暗角强度。</summary> |
| `float VignetteRadius = 0.75f` | 96 | summary>暗角半径。</summary> |
| `float VignetteSoftness = 0.3f` | 98 | summary>暗角柔和度。</summary> |
| `Vector3 VignetteColor = new(0.0f, 0.0f, 0.0f)` | 100 | summary>暗角颜色。</summary> |
| `bool EnableFilmGrain = true` | 104 | summary>启用胶片颗粒。</summary> |
| `float FilmGrainIntensity = 0.05f` | 106 | summary>颗粒强度。</summary> |
| `float FilmGrainSize = 1.5f` | 108 | summary>颗粒大小。</summary> |
| `float FilmGrainSpeed = 1.0f` | 110 | summary>颗粒动画速度。</summary> |
| `TonemapOperator TonemapOperator = TonemapOperator.ACES` | 114 | summary>色调映射算子。</summary> |
| `bool ApplySRGBCurve = true` | 116 | summary>色调映射后是否应用 OETF (sRGB)。</summary> |
| `bool EnableColorGrading = true` | 120 | summary>启用颜色分级。</summary> |
| `float WhiteBalanceTemp = 0.0f` | 122 | summary>白平衡温度 (-1 暖, +1 冷)。</summary> |
| `float WhiteBalanceTint = 0.0f` | 124 | summary>白平衡色调。</summary> |
| `float Saturation = 1.0f` | 126 | summary>全局饱和度。</summary> |
| `float Contrast = 1.0f` | 128 | summary>全局对比度。</summary> |
| `float Gain = 1.0f` | 130 | summary>全局增益。</summary> |
| `Vector3 ColorOffset = Vector3.Zero` | 132 | summary>全局偏移。</summary> |
| `float LutIntensity = 1.0f` | 134 | summary>LUT 强度 (0=无, 1=完全)。</summary> |
| `RHITexture? LutTexture` | 136 | summary>LUT 纹理 (32x32x32)。</summary> |
| `float OutputScale = 1.0f` | 140 | summary>后处理输出缩放 (用于超分后)。</summary> |

#### `YamaEngine.Rendering.PostProcessCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessingStack.cs:145`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Time` | 147 |  |
| `float DeltaTime` | 148 |  |
| `int FrameIndex` | 149 |  |
| `float Pad` | 150 |  |

#### `YamaEngine.Rendering.PostProcessBloomCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessingStack.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Threshold` | 157 |  |
| `float Intensity` | 158 |  |
| `float Radius` | 159 |  |
| `Vector3 Tint` | 160 |  |
| `float Pad` | 161 |  |

#### `YamaEngine.Rendering.PostProcessDoFCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessingStack.cs:166`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ProjMatrix` | 168 |  |
| `float FocusDistance` | 169 |  |
| `float Aperture` | 170 |  |
| `float MaxBokehRadius` | 171 |  |
| `float NearFocusStart` | 172 |  |
| `float FarFocusStart` | 173 |  |
| `int BokehShape` | 174 |  |
| `float Pad0, Pad1, Pad2` | 175 |  |

#### `YamaEngine.Rendering.PostProcessMotionBlurCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessingStack.cs:180`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Strength` | 182 |  |
| `float MaxVelocity` | 183 |  |
| `int SampleCount` | 184 |  |
| `float Pad0` | 185 |  |
| `Matrix4x4 PrevViewProj` | 186 |  |
| `Matrix4x4 InvViewProj` | 187 |  |
| `float Pad1` | 188 |  |
| `float Pad2` | 189 |  |

#### `YamaEngine.Rendering.PostProcessTonemapCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessingStack.cs:194`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Exposure` | 196 |  |
| `int TonemapOperator` | 197 |  |
| `int ApplySRGB` | 198 |  |
| `int EnableColorGrading` | 199 |  |
| `float Saturation` | 200 |  |
| `float Contrast` | 201 |  |
| `float Gain` | 202 |  |
| `float Pad0` | 203 |  |
| `Vector3 ColorOffset` | 204 |  |
| `float WhiteBalanceTemp` | 205 |  |
| `float WhiteBalanceTint` | 206 |  |
| `float LutIntensity` | 207 |  |

#### `YamaEngine.Rendering.PostProcessExposureCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/PostProcessingStack.cs:212`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Key` | 214 |  |
| `float Compensation` | 215 |  |
| `float AdaptationSpeed` | 216 |  |
| `float MinExposure` | 217 |  |
| `float MaxExposure` | 218 |  |
| `float ManualExposure` | 219 |  |
| `int UseAutoExposure` | 220 |  |
| `float Pad0` | 221 |  |

#### `YamaEngine.Rendering.PostProcessingStack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/PostProcessingStack.cs:228`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 后处理栈: 编排所有后处理 Pass 的执行顺序与资源管理。 / 采用 Ping-Pong 中间纹理在 Pass 间传递。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PostProcessingSettings Settings` | 271 | summary>配置。</summary> |
| `float CurrentExposure` | 273 | summary>当前曝光值。</summary> |
| `PostProcessingStack(RHIDevice device, PostProcessingSettings? settings = null)` | 276 | summary>构造。</summary> |
| `void Initialize(int width, int height)` | 283 | summary>初始化管线与资源。</summary> |
| `void Resize(int width, int height)` | 413 | summary>窗口尺寸变化。</summary> |
| `void Process(RHICommandList cmdList, RHITexture sceneColor, RHITexture sceneDepth,` | 432 | summary> |
| `static Vector3 AcesTonemap(Vector3 color)` | 703 | summary> |
| `static Vector3 AgXTonemap(Vector3 color)` | 713 | summary>AgX 色调映射 (更中性的高动态范围保留)。</summary> |
| `static Vector3 ReinhardTonemap(Vector3 color)` | 726 | summary>Reinhard 色调映射。</summary> |
| `static Vector3 LinearToSRGB(Vector3 color)` | 729 | summary>线性 -> sRGB OETF。</summary> |
| `void Dispose()` | 738 | summary>释放资源。</summary> |

### 源文件 `YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs`

该文件 1395 行；下列 21 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.ProbeFieldQualityLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GI 质量档位。</summary>

#### `YamaEngine.Rendering.ProbeFieldTraceMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GI 光线追踪后端。</summary>

#### `YamaEngine.Rendering.ProbeFieldGISettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>ProbeField 全局光照系统配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProbeFieldQualityLevel Quality = ProbeFieldQualityLevel.High` | 44 | summary>GI 质量档位。</summary> |
| `ProbeFieldTraceMode TraceMode = ProbeFieldTraceMode.Hybrid` | 46 | summary>光线追踪后端模式。</summary> |
| `bool EnableSSGI = true` | 50 | summary>启用屏幕空间 GI 基础层。</summary> |
| `float SSGIRayStep = 2.0f` | 52 | summary>SSGI 光线步进步长 (像素)。</summary> |
| `float SSGIMaxRayLength = 64.0f` | 54 | summary>SSGI 最大光线长度 (像素)。</summary> |
| `int SSGISampleCount = 4` | 56 | summary>SSGI 每像素采样数。</summary> |
| `bool EnableSurfaceCache = true` | 60 | summary>启用表面缓存。</summary> |
| `int SurfaceCacheResolution = 1024` | 62 | summary>表面缓存图集分辨率。</summary> |
| `int SurfaceCacheMaxPages = 512` | 64 | summary>表面缓存最大图集页数。</summary> |
| `bool EnableVoxelScene = true` | 68 | summary>启用体素化场景。</summary> |
| `int VoxelVolumeResolution = 128` | 70 | summary>体素体积每轴分辨率。</summary> |
| `float VoxelVolumeExtent = 100.0f` | 72 | summary>体素体积世界范围。</summary> |
| `bool EnableHardwareRT = true` | 76 | summary>启用硬件光线追踪 GI。</summary> |
| `int RTRaysPerPixel = 1` | 78 | summary>RT 每像素最大射线数。</summary> |
| `int RTMaxBounces = 2` | 80 | summary>RT 最大反弹数。</summary> |
| `bool EnableProbeGrid = true` | 84 | summary>启用探针网格。</summary> |
| `Vector3 ProbeGridResolution = new(16, 8, 16)` | 86 | summary>探针网格分辨率 (每轴探针数)。</summary> |
| `Vector3 ProbeGridExtent = new(64, 32, 64)` | 88 | summary>探针网格世界范围。</summary> |
| `int ProbesRayCount = 144` | 90 | summary>每探针射线数。</summary> |
| `bool EnableDenoiser = true` | 94 | summary>启用 SVGF 去噪器。</summary> |
| `int SvgfIterations = 4` | 96 | summary>SVGF atrous 滤波迭代次数。</summary> |
| `float TemporalAlpha = 0.92f` | 98 | summary>时序累积 alpha (历史权重)。</summary> |
| `int BounceCount = 2` | 102 | summary>间接光反弹次数。</summary> |
| `Vector3 SkyLightColor = new(0.4f, 0.6f, 1.0f)` | 104 | summary>天空光颜色 (线性 HDR)。</summary> |
| `float SkyLightIntensity = 1.0f` | 106 | summary>天空光强度。</summary> |
| `float AmbientMultiplier = 0.15f` | 108 | summary>环境光乘数。</summary> |
| `void ApplyQualityPreset(ProbeFieldQualityLevel q)` | 111 | summary>根据质量档位自动调整参数。</summary> |

#### `YamaEngine.Rendering.ProbeFieldProbe`

- 类别：`public unsafe struct`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:146`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `fixed float Sh[27]` | 149 | summary>球谐系数 (9 系数 x 3 通道 = 27)。</summary> |
| `float MeanDepth` | 151 | summary>平均深度 (背面投影遮挡)。</summary> |
| `float DepthVariance` | 153 | summary>深度方差 (遮挡鲁棒性)。</summary> |
| `uint SampleCount` | 155 | summary>累计采样数。</summary> |
| `uint IsActive` | 157 | summary>是否已激活。</summary> |
| `void AccumulateSh(in Vector3 dir, in Vector3 radiance)` | 160 | summary>累加一次辐照度样本到球谐。</summary> |

#### `YamaEngine.Rendering.ProbeFieldProbeGrid`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:193`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 探针网格: 三维均匀分布的辐照度探针体积。 / 通过光线投射更新探针, 通过 SH 插值为任意位置提供漫反射间接光。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 GridResolution` | 202 | summary>配置。</summary> |
| `Vector3 GridExtent` | 204 | summary>世界范围。</summary> |
| `Vector3 GridOrigin` | 206 | summary>原点。</summary> |
| `int RayCount` | 208 | summary>每探针射线数。</summary> |
| `int ProbeCount` | 210 | summary>探针总数。</summary> |
| `ProbeFieldProbeGrid(Vector3 resolution, Vector3 extent, int rayCount)` | 213 | summary>构造探针网格。</summary> |
| `void Initialize(RHIDevice device)` | 224 | summary>分配 GPU 资源。</summary> |
| `void UpdateProbes(RHICommandList cmdList, RHIPipelineState updatePipeline, in Matrix4x4 view, float deltaTime)` | 251 | summary>更新探针: 光线投射 + 球谐累加 (GPU 计算着色器)。</summary> |
| `unsafe Vector3 SampleIrradiance(in Vector3 worldPos, in Vector3 normal)` | 265 | summary>查询某位置的漫反射辐照度 (三线性插值 8 个邻近探针)。</summary> |
| `void Dispose()` | 303 | summary>释放。</summary> |

#### `YamaEngine.Rendering.ProbeFieldSurfaceCache`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:317`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 表面缓存: 将场景表面参数化到 2D 图集, 缓存每个表面片的反照率、法线、 / 辐照度与辐照度历史。用于近场多跳 GI 与动态物体。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Resolution` | 328 | summary>图集分辨率。</summary> |
| `int MaxPages` | 330 | summary>最大页数。</summary> |
| `int AllocatedPages` | 332 | summary>已分配页数。</summary> |
| `ProbeFieldSurfaceCache(int resolution, int maxPages)` | 335 | summary>构造表面缓存。</summary> |
| `ProbeFieldSurfaceCache(RHIDevice device, int resolution, int maxPages) : this(resolution, maxPages)` | 341 |  |
| `RHIDevice? Device` | 346 |  |
| `void Initialize(RHIDevice device)` | 349 | summary>分配 GPU 图集资源。</summary> |
| `void Update(RHICommandList cmdList, RHIPipelineState rasterPipeline,` | 386 | summary> |
| `void Update(RHICommandList cmdList, GeometryBufferResources geometryBuffer, RHIResource? depthBuffer)` | 414 | summary> |
| `RHIBuffer? CardBuffer` | 423 | summary>表面卡片缓冲。</summary> |
| `RHIBuffer? PageBuffer` | 426 | summary>表面页面表缓冲 (预留)。</summary> |
| `int CardCount` | 429 | summary>当前表面卡片数量。</summary> |
| `void Dispose()` | 432 | summary>释放。</summary> |

#### `YamaEngine.Rendering.ProbeFieldVoxelScene`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:449`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 体素化场景: 将场景栅格化到 3D 纹理, 每体素存储反照率 + 法线 + 辐照度。 / 支持锥体追踪(镜面 GI) 与体素光线步进(漫反射 GI)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Resolution` | 457 | summary>体素分辨率 (每轴)。</summary> |
| `float Extent` | 459 | summary>世界范围。</summary> |
| `float VoxelSize` | 461 | summary>体素大小。</summary> |
| `Vector3 Origin` | 463 | summary>场景原点。</summary> |
| `ProbeFieldVoxelScene(int resolution, float extent)` | 466 | summary>构造体素场景。</summary> |
| `void Initialize(RHIDevice device)` | 473 | summary>分配 GPU 3D 纹理。</summary> |
| `void Voxelize(RHICommandList cmdList, RHIPipelineState voxelPipeline)` | 490 | summary>体素化场景 (保守光栅化写入 3D 纹理)。</summary> |
| `Vector3 ConeTrace(in Vector3 origin, in Vector3 direction, float tanHalfAngle, float maxDist)` | 506 | summary>锥体追踪: 沿反射方向进行锥体步进采样体素辐射度 (镜面 GI)。</summary> |
| `void Dispose()` | 527 | summary>释放。</summary> |

#### `YamaEngine.Rendering.ProbeFieldSSGICB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:539`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProj` | 541 |  |
| `Matrix4x4 InvViewProj` | 542 |  |
| `Matrix4x4 PrevViewProj` | 543 |  |
| `Vector3 CameraPos` | 544 |  |
| `float RayStep` | 545 |  |
| `Vector2 InvResolution` | 546 |  |
| `float MaxRayLength` | 547 |  |
| `int SampleCount` | 548 |  |
| `float TemporalAlpha` | 549 |  |
| `int FrameIndex` | 550 |  |
| `Vector2 Jitter` | 551 |  |
| `float Pad0` | 552 |  |

#### `YamaEngine.Rendering.ProbeFieldGatherCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:557`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProj` | 559 |  |
| `Matrix4x4 InvViewProj` | 560 |  |
| `Vector3 CameraPos` | 561 |  |
| `float IndirectIntensity` | 562 |  |
| `int BounceCount` | 563 |  |
| `float SkyIntensity` | 564 |  |
| `Vector3 SkyColor` | 565 |  |
| `float AmbientMul` | 566 |  |
| `Vector2 InvResolution` | 567 |  |
| `int EnableRT` | 568 |  |
| `int EnableVoxel` | 569 |  |

#### `YamaEngine.Rendering.ProbeFieldSvgfCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:574`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvResolution` | 576 |  |
| `int Iteration` | 577 |  |
| `int KernelRadius` | 578 |  |
| `float DepthSigma` | 579 |  |
| `float NormalSigma` | 580 |  |
| `float LuminanceSigma` | 581 |  |
| `float TemporalAlpha` | 582 |  |
| `int StepWidth` | 583 |  |
| `float Pad0, Pad1` | 584 |  |

#### `YamaEngine.Rendering.ProbeFieldProbeState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:593`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>探针状态: 决定探针的更新优先级与频率。</summary>

#### `YamaEngine.Rendering.ProbeFieldProbeStateData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:607`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProbeFieldProbeState State` | 610 | summary>探针状态。</summary> |
| `float Importance` | 612 | summary>重要性权重 (基于附近几何密度/可见性)。</summary> |
| `uint LastUpdateFrame` | 614 | summary>上次更新帧号。</summary> |
| `uint UpdatePeriod` | 616 | summary>更新周期 (帧, 越大更新越懒)。</summary> |
| `Vector3 WorldPos` | 618 | summary>探针世界位置。</summary> |
| `float Pad` | 620 | summary>保留。</summary> |

#### `YamaEngine.Rendering.ProbeFieldOctahedralEncoder`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:627`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 八面体编码器: 将探针 Irradiance/Depth 球面数据编码到 2D 纹理。 / 八面体编码将球面方向映射到正方形, 比立方体贴图更紧凑。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector2 Encode(Vector3 dir)` | 630 | summary>将球面方向编码为八面体 UV 坐标 [0,1]。</summary> |
| `static Vector3 Decode(Vector2 uv)` | 645 | summary>将八面体 UV 坐标解码为球面方向。</summary> |
| `const int ProbeAtlasTexels = 8` | 659 | summary>探针图集每边的纹素数 (八面体编码 = 2N x N 纹理)。</summary> |

#### `YamaEngine.Rendering.ProbeFieldCard`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:668`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Center` | 671 | summary>Card 中心 (世界空间)。</summary> |
| `Vector3 Normal` | 673 | summary>Card 法线 (朝向)。</summary> |
| `Vector3 Tangent` | 675 | summary>Card 切线 (U 方向)。</summary> |
| `Vector3 Bitangent` | 677 | summary>Card 副切线 (V 方向)。</summary> |
| `Vector2 Size` | 679 | summary>Card 尺寸 (U x V)。</summary> |
| `Vector2 AtlasOffset` | 681 | summary>图集中的 UV 偏移 (页分配)。</summary> |
| `Vector2 AtlasSize` | 683 | summary>图集中的 UV 尺寸。</summary> |
| `float Priority` | 685 | summary>Card 优先级 (越近/越亮优先更新)。</summary> |
| `uint LastUpdateFrame` | 687 | summary>上次更新帧号。</summary> |
| `uint Dirty` | 689 | summary>是否脏 (需要重新捕获)。</summary> |

#### `YamaEngine.Rendering.ProbeFieldSurfaceCacheUpdatePolicy`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:697`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 表面缓存增量更新策略: 优先更新最近变化的 Card。 / 通过脏标记 + 优先级排序, 每帧仅更新预算数量的 Card,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProbeFieldSurfaceCacheUpdatePolicy(List<ProbeFieldCard> cards, int budgetPerFrame = 32)` | 705 | summary>构造更新策略。</summary> |
| `void MarkDirty(int cardIndex, float priority = 1.0f)` | 712 | summary>标记 Card 为脏 (需要重新捕获)。</summary> |
| `List<int> SelectCardsToUpdate(uint frameIndex)` | 726 | summary> |

#### `YamaEngine.Rendering.ProbeFieldSparseVoxelOctree`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:759`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 稀疏体素八叉树 (SVO): 将场景体素化到稀疏八叉树结构。 / 仅在非空区域分配节点, 大幅降低显存占用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxDepth` | 768 | summary>八叉树最大深度。</summary> |
| `RHIBuffer? NodeBuffer` | 770 | summary>节点缓冲 (八叉树节点)。</summary> |
| `RHIBuffer? BrickPool` | 772 | summary>Brick 池 (叶节点的体素数据)。</summary> |
| `RHITexture? MipChain` | 774 | summary>多分辨率 mip chain 纹理。</summary> |

#### `YamaEngine.Rendering.SVONode`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:778`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Child0, Child1, Child2, Child3` | 781 | summary>子节点指针 (8 个, 0xFFFFFFFF = 空/叶)。</summary> |
| `uint Child4, Child5, Child6, Child7` | 782 |  |
| `uint BrickOffset` | 784 | summary>Brick 指针 (叶节点的体素数据偏移)。</summary> |
| `uint Flags` | 786 | summary>节点标志。</summary> |
| `ProbeFieldSparseVoxelOctree(RHIDevice device, int maxDepth = 7)` | 790 | summary>构造稀疏体素八叉树。</summary> |
| `void Initialize()` | 797 | summary>分配 GPU 资源。</summary> |
| `void Dispose()` | 835 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.ProbeFieldHiZTracer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:848`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / HiZ 光线追踪加速器: 使用层次 Z 缓冲 (HZB) 加速屏幕空间光线步进。 / 通过在 HZB 不同 mip 层级间切换, 大幅减少光线步进次数 (从 O(N) 到 O(log N))。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MaxMipLevel` | 851 | summary>最大 HiZ mip 层级。</summary> |
| `int StartMipLevel` | 853 | summary>初始 mip 层级 (粗粒度起步)。</summary> |
| `float ConvergenceThreshold` | 855 | summary>光线步进收敛阈值。</summary> |

#### `YamaEngine.Rendering.HiZTraceCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:861`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProj` | 863 |  |
| `Matrix4x4 InvViewProj` | 864 |  |
| `Vector3 CameraPos` | 865 |  |
| `float MaxDistance` | 866 |  |
| `Vector2 InvResolution` | 867 |  |
| `int MaxMipLevel` | 868 |  |
| `int StartMipLevel` | 869 |  |
| `float ConvergenceThreshold` | 870 |  |
| `int MaxIterations` | 871 |  |
| `float Pad0, Pad1, Pad2` | 872 |  |
| `HiZTraceCB BuildConstants(in Matrix4x4 viewProj, Vector3 cameraPos,` | 876 | summary>构建 HiZ 追踪常量缓冲。</summary> |

#### `YamaEngine.Rendering.ProbeFieldMotionVectorCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:896`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProj` | 898 |  |
| `Matrix4x4 PrevViewProj` | 899 |  |
| `Vector2 InvResolution` | 900 |  |
| `float Pad0, Pad1` | 901 |  |

#### `YamaEngine.Rendering.ProbeFieldGlobalIllumination`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ProbeFieldGlobalIllumination.cs:915`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / ProbeField 全局光照主系统: 编排所有 GI 子系统的更新与最终汇聚。 / 每帧流程:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProbeFieldGISettings Settings` | 953 | summary>配置。</summary> |
| `ProbeFieldProbeGrid? ProbeGrid` | 955 | summary>探针网格。</summary> |
| `ProbeFieldSurfaceCache? SurfaceCache` | 957 | summary>表面缓存。</summary> |
| `ProbeFieldVoxelScene? VoxelScene` | 959 | summary>体素场景。</summary> |
| `ProbeFieldSparseVoxelOctree? SparseVoxelOctree` | 961 | summary>稀疏体素八叉树。</summary> |
| `ProbeFieldHiZTracer? HiZTracer` | 963 | summary>HiZ 光线追踪加速器。</summary> |
| `ProbeFieldSurfaceCacheUpdatePolicy? SurfaceCacheUpdatePolicy` | 965 | summary>表面缓存增量更新策略。</summary> |
| `RHITexture? Result` | 967 | summary>最终去噪后的 GI 结果纹理。</summary> |
| `RHITexture? VelocityBuffer` | 969 | summary>运动向量缓冲。</summary> |
| `RHITexture? VarianceBuffer` | 971 | summary>方差缓冲 (SVGF 方差引导)。</summary> |
| `bool HardwareRTSupported` | 973 | summary>是否支持硬件 RT。</summary> |
| `ProbeFieldGlobalIllumination(RHIDevice device, ProbeFieldGISettings? settings = null)` | 976 | summary>构造。</summary> |
| `void Initialize()` | 984 | summary>初始化所有 GI 子系统与 GPU 资源。</summary> |
| `void Initialize(int width, int height)` | 1082 | summary>初始化并设置分辨率（HybridLightingRenderer 兼容）。</summary> |
| `void Render(RHICommandList cmdList, RHITexture sceneColor, RHITexture normalMap,` | 1089 | summary>Probe-field GI 渲染入口（框架封装，默认最小实现）。</summary> |
| `void Resize(int width, int height)` | 1097 | summary>重建屏幕尺寸资源。</summary> |
| `void Update(RHICommandList cmdList, in Matrix4x4 view, in Matrix4x4 proj,` | 1133 | summary> |
| `void Dispose()` | 1369 | summary>释放所有资源。</summary> |

### 源文件 `YamaEngine/Rendering/ProceduralSkySystem.cs`

该文件 1216 行；下列 16 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.ECS`, `YamaEngine.RHI`, `YamaEngine.Shaders`, `YamaEngine.World`

#### `YamaEngine.Rendering.SkyModel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:52`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>天空物理模型。决定天空辐射的计算方式与开销。</summary>

#### `YamaEngine.Rendering.SkyBakeMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:63`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Cubemap 烘焙模式。</summary>

#### `YamaEngine.Rendering.SkyCaptureTrigger`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:72`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>天空捕获触发条件。</summary>

#### `YamaEngine.Rendering.SkyAtmosphereConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:92`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 程序化天空的大气配置。它是对 <see cref="AtmosphereSettings"/> 的“高层语义” / 封装：以更直观的物理量（行星半径、大气层厚度、瑞利/米氏散射系数、臭氧层）

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float PlanetRadius = 6371000f` | 96 | summary>行星半径（米，地球 ≈ 6371e3）。</summary> |
| `float AtmosphereThickness = 100000f` | 98 | summary>大气层厚度（米，地表到大气顶界）。</summary> |
| `float RayleighScaleHeight = 8500f` | 100 | summary>瑞利标高（米），决定空气密度随高度的指数衰减。</summary> |
| `float MieScaleHeight = 1200f` | 102 | summary>米氏标高（米），决定气溶胶密度衰减。</summary> |
| `Vector3 RayleighScattering = new(5.802e-6f, 13.558e-6f, 33.100e-6f)` | 106 | summary>瑞利散射系数（RGB，1/米）。短波（蓝）远大于长波（红）。</summary> |
| `float MieScattering = 21e-6f` | 108 | summary>米氏散射系数（1/米）。</summary> |
| `float MieAbsorption = 1.2e-6f` | 110 | summary>米氏吸收系数（1/米）。</summary> |
| `float MiePhaseG = 0.758f` | 112 | summary>米氏相函数不对称参数 g（前向散射，0~1）。</summary> |
| `float OzoneLayerAltitude = 25000f` | 116 | summary>臭氧层中心高度（米）。</summary> |
| `float OzoneLayerThickness = 15000f` | 118 | summary>臭氧层厚度（米）。</summary> |
| `Vector3 OzoneAbsorption = new(6.002e-6f, 8.162e-6f, 0.0f)` | 120 | summary>臭氧吸收系数（RGB，1/米）。</summary> |
| `Vector3 GroundAlbedo = new(0.3f, 0.3f, 0.3f)` | 124 | summary>地面反照率，参与多次散射的地面反弹。</summary> |
| `float MultiScatterStrength = 1.0f` | 126 | summary>多次散射近似强度（0=仅单次散射，1=完整多次散射）。</summary> |
| `float Turbidity = 3.0f` | 130 | summary>大气浊度 Turbidity（2=清澈，6=朦胧，10=雾霾）。</summary> |
| `void ApplyTo(AtmosphereSettings target)` | 133 | summary>把本配置写入共享的 <see cref="AtmosphereSettings"/>。</summary> |

#### `YamaEngine.Rendering.ProceduralSkyComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:157`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 程序化天空组件。挂到代表“天空实体”的实体上。由于引擎 ECS 的 / c>AddComponent&lt;T&gt;</c> 约束为 <c>T : struct, IComponent</c>，故本

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 160 | summary>所属实体 ID（由 ECS 分配）。</summary> |
| `SkyAtmosphereConfig? Config` | 162 | summary>该天空使用的大气配置（可为空，回退到全局默认）。</summary> |
| `SkyModel Model` | 164 | summary>天空物理模型。</summary> |
| `bool Enabled` | 166 | summary>是否启用。</summary> |
| `bool EnableStars` | 168 | summary>是否启用星空。</summary> |
| `bool EnableSunGlare` | 170 | summary>是否启用太阳/月亮光晕与镜头眩光。</summary> |
| `bool EnableCloudShadow` | 172 | summary>是否启用云影投射到天空。</summary> |
| `bool AutoCapture` | 174 | summary>是否启用自动天空捕获（IBL）。</summary> |
| `SkyBakeMode BakeMode` | 176 | summary>Cubemap 烘焙模式。</summary> |

#### `YamaEngine.Rendering.ProceduralSkyCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:185`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 CameraPosition` | 188 | summary>相机世界位置。</summary> |
| `int SkyModel` | 190 | summary>天空模型（0=Preetham,1=Hosek,2=Nishita）。</summary> |
| `Vector3 SunDirection` | 192 | summary>太阳方向（归一化）。</summary> |
| `float SunIlluminance` | 194 | summary>太阳照度（lux）。</summary> |
| `Vector3 MoonDirection` | 196 | summary>月亮方向。</summary> |
| `float MoonIlluminance` | 198 | summary>月亮照度。</summary> |
| `float PlanetRadius` | 200 | summary>行星半径。</summary> |
| `float AtmosphereThickness` | 202 | summary>大气层厚度。</summary> |
| `float RayleighScaleHeight` | 204 | summary>瑞利标高。</summary> |
| `float MieScaleHeight` | 206 | summary>米氏标高。</summary> |
| `Vector3 RayleighScattering` | 208 | summary>瑞利散射系数。</summary> |
| `float MieScattering` | 210 | summary>米氏散射系数。</summary> |
| `float MiePhaseG` | 212 | summary>米氏相函数 g。</summary> |
| `float Turbidity` | 214 | summary>浊度。</summary> |
| `float MultiScatterStrength` | 216 | summary>多次散射强度。</summary> |
| `float StarIntensity` | 218 | summary>星光强度 [0,1]。</summary> |
| `Vector2 ViewportSize` | 220 | summary>视口尺寸。</summary> |
| `float Time` | 222 | summary>时间（秒）。</summary> |
| `float _pad0` | 224 | summary>对齐填充。</summary> |

#### `YamaEngine.Rendering.StarfieldCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:229`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int StarCount` | 232 | summary>星点数量。</summary> |
| `int DrawConstellations` | 234 | summary>是否绘制星座连线。</summary> |
| `float MilkyWayIntensity` | 236 | summary>银河带强度。</summary> |
| `float TwinkleStrength` | 238 | summary>星光闪烁强度。</summary> |
| `Matrix4x4 ViewRotation` | 240 | summary>相机方向基向量（用于将球面星点变换到视图）。</summary> |
| `float Time` | 242 | summary>时间。</summary> |
| `float _pad0` | 244 | summary>对齐填充。</summary> |
| `float _pad1` | 245 |  |
| `float _pad2` | 246 |  |

#### `YamaEngine.Rendering.CelestialDiskCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:251`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 ScreenPos` | 254 | summary>天体屏幕空间位置（NDC）。</summary> |
| `float AngularRadius` | 256 | summary>天体角半径（弧度）。</summary> |
| `int IsSun` | 258 | summary>是否为太阳（1）/月亮（0）。</summary> |
| `Vector3 Color` | 260 | summary>天体颜色。</summary> |
| `float GlareIntensity` | 262 | summary>光晕强度。</summary> |
| `float LensFlareIntensity` | 264 | summary>镜头眩光强度。</summary> |
| `Vector2 ViewportSize` | 266 | summary>视口尺寸。</summary> |
| `float _pad0` | 268 | summary>对齐填充。</summary> |

#### `YamaEngine.Rendering.CubemapBakeCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:273`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FaceIndex` | 276 | summary>面索引（0~5）。</summary> |
| `int Resolution` | 278 | summary>Cubemap 分辨率。</summary> |
| `int SkyModel` | 280 | summary>天空模型。</summary> |
| `float _pad0` | 282 | summary>对齐。</summary> |
| `Vector3 SunDirection` | 284 | summary>太阳方向。</summary> |
| `float SunIlluminance` | 286 | summary>太阳照度。</summary> |
| `Vector3 CameraPosition` | 288 | summary>相机位置（烘焙时取行星表面）。</summary> |
| `float PlanetRadius` | 290 | summary>行星半径。</summary> |
| `float AtmosphereThickness` | 292 | summary>大气层厚度。</summary> |
| `float RayleighScaleHeight` | 294 | summary>瑞利标高。</summary> |
| `float MieScaleHeight` | 296 | summary>米氏标高。</summary> |
| `Vector3 RayleighScattering` | 298 | summary>瑞利散射系数。</summary> |
| `float MieScattering` | 300 | summary>米氏散射系数。</summary> |

#### `YamaEngine.Rendering.SunPositionCalculator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:313`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 太阳位置计算器。由日期 / 时间 / 纬度 / 经度计算太阳高度角与方位角，并计算 / 月相。引擎内已有 <see cref="CelestialBody.ComputeSun"/> 的简化模型；本类提

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static (float elevation, float azimuth, Vector3 direction) ComputeSunPosition(` | 320 | summary>由日期时间与经纬度计算太阳位置。</summary> |
| `static float ComputeMoonPhase(DateTime utc)` | 395 | summary> |
| `static float JulianDay(DateTime utc)` | 406 | summary>计算儒略日。</summary> |

#### `YamaEngine.Rendering.StarfieldRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:434`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 星空渲染器。负责程序化生成星点、星座连线与银河带，并经 Compute Shader / 绘制到天空目标。星点按球面哈希分布，亮度由视星等映射，尺寸随亮度增长；

#### `YamaEngine.Rendering.StarPoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:438`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Direction` | 441 | summary>球面方向（归一化）。</summary> |
| `float Magnitude` | 443 | summary>视星等（越小越亮）。</summary> |
| `float ColorIndex` | 445 | summary>颜色色温偏移（B-V 色指数）。</summary> |
| `float Phase` | 447 | summary>闪烁相位。</summary> |
| `readonly List<StarPoint> Stars = new(MaxStars)` | 466 | summary>星点列表（CPU 端，供调试与序列化）。</summary> |
| `readonly List<(int a, int b)> ConstellationLines = new(MaxConstellationLines)` | 468 | summary>星座连线索引对（指向 Stars 列表）。</summary> |
| `float MilkyWayIntensity = 0.6f` | 470 | summary>银河带强度。</summary> |
| `float TwinkleStrength = 0.35f` | 472 | summary>星光闪烁强度。</summary> |
| `bool DrawConstellations = true` | 474 | summary>是否绘制星座连线。</summary> |
| `StarfieldRenderer(RHIDevice device)` | 476 |  |
| `void Generate(int seed = 1337)` | 479 | summary>程序化生成星点与星座。</summary> |
| `void Initialize()` | 531 | summary>分配 GPU 资源并上传星点数据。</summary> |
| `void Render(RHICommandList cmd, RHIDescriptorHandle skyUAV, Matrix4x4 viewRotation, float starIntensity, float time)` | 587 | summary>渲染星空到天空目标。</summary> |
| `void Dispose()` | 611 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.ProceduralSkyRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:633`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 程序化天空渲染器。在 <see cref="AtmosphereRenderer"/> 之上编排天空绘制： / 选择天空模型、应用多次散射近似、绘制太阳/月亮/星空、投射云影、烘焙 Cubemap。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly StarfieldRenderer Stars` | 647 | summary>星空渲染器。</summary> |
| `SkyModel Model = SkyModel.HosekWilkie` | 649 | summary>当前天空模型。</summary> |
| `bool EnableSunGlare = true` | 651 | summary>是否启用太阳/月亮光晕与镜头眩光。</summary> |
| `bool EnableCloudShadow = true` | 653 | summary>是否启用云影投射。</summary> |
| `bool EnableStars = true` | 655 | summary>是否启用星空。</summary> |
| `Vector3 SunDirection = Vector3.Normalize(new Vector3(0.5f, 0.6f, 0.4f))` | 657 | summary>当前太阳方向。</summary> |
| `float SunIlluminance = 100000f` | 659 | summary>当前太阳照度。</summary> |
| `Vector3 MoonDirection = Vector3.Normalize(new Vector3(-0.3f, 0.4f, -0.5f))` | 661 | summary>当前月亮方向。</summary> |
| `float MoonIlluminance = 0.3f` | 663 | summary>当前月亮照度。</summary> |
| `float StarIntensity` | 665 | summary>当前星光强度 [0,1]。</summary> |
| `RHIDescriptorHandle SkySRV` | 667 | summary>天空辐射输出 SRV（与 AtmosphereRenderer.SkyColorSRV 共享）。</summary> |
| `RHITexture? SkyTarget` | 669 | summary>天空辐射输出纹理。</summary> |
| `ProceduralSkyRenderer(RHIDevice device, AtmosphereRenderer atmosphere)` | 672 | summary>构造，绑定到已有的大气渲染器。</summary> |
| `void Initialize(int width, int height)` | 680 | summary>初始化 PSO 与星空资源。</summary> |
| `void OnResize(int width, int height)` | 725 | summary>视口尺寸变化。</summary> |
| `void UpdateCelestial(in Vector3 sunDir, float sunLux, in Vector3 moonDir, float moonLux, float starIntensity)` | 728 | summary>更新太阳/月亮/星光状态（通常由 DayNightCycleRenderer 调用）。</summary> |
| `void Render(RHICommandList cmd, Vector3 cameraPos, float time)` | 741 | summary>渲染天空（主入口）。</summary> |
| `Vector3 PreethamSky(Vector3 viewDir, float turbidity)` | 827 | summary> |
| `Vector3 HosekWilkieSky(Vector3 viewDir, float turbidity)` | 846 | summary>Hosek-Wilkie 模型（简化）：5 项多项式拟合，色彩更准确。</summary> |
| `Vector3 NishitaSky(Vector3 viewDir, AtmosphereSettings settings)` | 864 | summary> |
| `Vector3 ComputeSkyRadiance(Vector3 viewDir, AtmosphereSettings settings)` | 873 | summary>按当前模型计算 CPU 参考天空辐射。</summary> |
| `void BakeCubemap(RHICommandList cmd, int resolution, RHIBuffer bakeCBUpload, RHIDescriptorHandle[] cubemapUAVs)` | 890 | summary> |
| `void Dispose()` | 926 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.SkyCapture`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:949`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 天空捕获器。把天空辐射烘焙到 Cubemap，供 IBL（漫反射辐照度 / 镜面反射预滤波） / 与远景天空盒使用。支持按时间间隔或太阳角度变化触发捕获，并支持多分辨率：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SkyCaptureTrigger Trigger = SkyCaptureTrigger.SunAngleDelta` | 965 | summary>触发条件。</summary> |
| `float Interval = 2.0f` | 967 | summary>时间间隔（秒，TimeInterval 模式）。</summary> |
| `float SunAngleThreshold = 0.05f` | 969 | summary>太阳角度变化阈值（弧度，SunAngleDelta 模式）。</summary> |
| `const int LowRes = 64` | 971 | summary>低分辨率（反射用）。</summary> |
| `const int HighRes = 256` | 973 | summary>高分辨率（天空盒用）。</summary> |
| `RHIDescriptorHandle LowResSRV` | 975 | summary>低分辨率 Cubemap SRV。</summary> |
| `RHIDescriptorHandle HighResSRV` | 977 | summary>高分辨率 Cubemap SRV。</summary> |
| `SkyCapture(RHIDevice device, ProceduralSkyRenderer sky)` | 979 |  |
| `void Initialize()` | 986 | summary>分配 Cubemap 资源。</summary> |
| `void Update(RHICommandList cmd, float dt, float sunAltitude)` | 1023 | summary>每帧更新，按触发条件决定是否捕获。</summary> |
| `void Capture(RHICommandList cmd)` | 1043 | summary>执行捕获：烘焙低分辨率与高分辨率 Cubemap。</summary> |
| `void Dispose()` | 1053 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.DayNightCycleRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:1073`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 昼夜循环渲染器。与 <see cref="WeatherSystem.DayNight"/>（DayNightCycle）联动： / 读取其计算出的太阳/月亮位置、照度、星光强度与天色，写入

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ProceduralSkyRenderer? Sky` | 1076 | summary>程序化天空渲染器。</summary> |
| `AtmosphereSettings? Atmosphere` | 1078 | summary>共享大气设置。</summary> |
| `WeatherSystem? Weather` | 1080 | summary>天气系统（用于读取昼夜状态与天气染色）。</summary> |
| `bool OverrideSunDirection` | 1082 | summary>是否覆盖太阳方向（用于编辑器手动调试）。</summary> |
| `Vector3 ManualSunDirection = Vector3.Normalize(new Vector3(0.5f, 0.6f, 0.4f))` | 1084 | summary>手动太阳方向（OverrideSunDirection=true 时生效）。</summary> |
| `void SyncFromWeather()` | 1087 | summary>从天气系统同步昼夜状态到天空渲染器。</summary> |
| `void Update(float dt)` | 1109 | summary>每帧推进：先同步昼夜状态，再驱动天空捕获。</summary> |

#### `YamaEngine.Rendering.ProceduralSkySystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ProceduralSkySystem.cs:1121`
- 继承/泛型尾缀：`: ISystem, IDisposable`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 程序化天空 ECS 系统。查询挂有 <see cref="ProceduralSkyComponent"/> 的实体， / 把其配置应用到全局天空渲染器，并每帧推进渲染与捕获。引擎内通常只有一个

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 1124 | summary>系统名称。</summary> |
| `ProceduralSkyRenderer SkyRenderer` | 1128 | summary>程序化天空渲染器（由本系统持有）。</summary> |
| `SkyCapture? Capture` | 1130 | summary>天空捕获器。</summary> |
| `DayNightCycleRenderer DayNightRenderer = new()` | 1132 | summary>昼夜循环渲染器。</summary> |
| `AtmosphereRenderer? Atmosphere` | 1134 | summary>大气渲染器引用。</summary> |
| `WeatherSystem? Weather` | 1136 | summary>天气系统引用。</summary> |
| `RHICommandList? CommandList` | 1138 | summary>主命令列表（由渲染管线注入）。</summary> |
| `Vector3 CameraPosition` | 1140 | summary>主相机位置。</summary> |
| `float Time` | 1142 | summary>当前时间（秒）。</summary> |
| `ProceduralSkySystem(RHIDevice device, AtmosphereRenderer atmosphere)` | 1146 | summary>构造：绑定设备与大气渲染器。</summary> |
| `void Initialize(int width, int height, WeatherSystem? weather = null)` | 1157 | summary>初始化资源。</summary> |
| `void OnResize(int width, int height)` | 1170 | summary>视口尺寸变化。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 1173 | summary>每帧更新：同步组件配置、推进昼夜、渲染天空、更新捕获。</summary> |
| `void Dispose()` | 1208 | summary>释放资源。</summary> |

### 源文件 `YamaEngine/Rendering/RayTracedShadows.cs`

该文件 1224 行；下列 19 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.RayTracedShadowMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>光追阴影模式。</summary>

#### `YamaEngine.Rendering.RTShadowQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>光追阴影质量。</summary>

#### `YamaEngine.Rendering.RTLightType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:58`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>光源类型。</summary>

#### `YamaEngine.Rendering.RayTracedShadowConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>光追阴影配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RayTracedShadowMode Mode = RayTracedShadowMode.Soft` | 76 | summary>光追阴影模式。</summary> |
| `RTShadowQuality Quality = RTShadowQuality.High` | 79 | summary>质量等级。</summary> |
| `int RaysPerPixel = 1` | 83 | summary>每像素射线数（软阴影）。</summary> |
| `int MaxRaysPerFrame = 0; // 0=不限制` | 85 | summary>每帧最大射线数。</summary> |
| `float MaxRayLength = 500.0f` | 87 | summary>射线最大距离。</summary> |
| `float MinRayLength = 0.01f` | 89 | summary>射线最小距离（避免自相交）。</summary> |
| `int SoftShadowSamples = 4` | 93 | summary>软阴影采样数量（每像素多次发射）。</summary> |
| `float LightRadius = 1.0f` | 95 | summary>光源半径（用于软阴影采样偏移）。</summary> |
| `RTLightType LightType = RTLightType.Directional` | 97 | summary>光源形状。</summary> |
| `bool EnableTemporal = true` | 101 | summary>是否启用时域积累。</summary> |
| `float TemporalAlpha = 0.85f` | 103 | summary>时域混合因子（越大越稳定但拖影越严重）。</summary> |
| `float VarianceGamma = 3.0f` | 105 | summary>方差裁剪阈值（减少重影）。</summary> |
| `bool EnableSpatialFilter = true` | 109 | summary>是否启用空间滤波。</summary> |
| `int SpatialFilterRadius = 2` | 111 | summary>空间滤波半径。</summary> |
| `int SpatialFilterSteps = 4` | 113 | summary>空间滤波步长（A-Trous 波浪）。</summary> |
| `int ReSTIRCandidates = 32` | 117 | summary>ReSTIR 候选光采样数量。</summary> |
| `int ReSTIRTemporalReusePasses = 3` | 119 | summary>ReSTIR 时间重用轮数。</summary> |
| `int ReSTIRSpatialReusePasses = 2` | 121 | summary>ReSTIR 空间重用轮数。</summary> |
| `bool EnableTranslucentShadows = true` | 125 | summary>是否启用半透明物体阴影。</summary> |
| `int MaxTransmissionBounces = 4` | 127 | summary>最大透射追踪深度。</summary> |
| `bool FallbackToCSM = true` | 131 | summary>无 RT 硬件时是否 fallback 到 CSM。</summary> |
| `CascadeQuality FallbackCSMQuality = CascadeQuality.Medium` | 133 | summary>Fallback CSM 质量。</summary> |
| `bool EnableDebugVisualize = false` | 137 | summary>是否启用调试可视化。</summary> |
| `RTShadowDebugView DebugView = RTShadowDebugView.ShadowFactor` | 139 | summary>调试视图模式。</summary> |
| `void ApplyQuality(RTShadowQuality quality)` | 142 | summary>根据质量预设设置参数。</summary> |
| `static RayTracedShadowConfig Default` | 179 |  |

#### `YamaEngine.Rendering.RTShadowDebugView`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:191`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>调试视图模式。</summary>

#### `YamaEngine.Rendering.TLASInstance`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:206`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>TLAS (Top Level Acceleration Structure) 描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 Transform` | 208 |  |
| `Matrix4x4 PrevTransform` | 209 |  |
| `uint InstanceId` | 210 |  |
| `uint InstanceMask = 0xFF` | 211 |  |
| `uint InstanceContributionToHitGroupIndex` | 212 |  |
| `RHIBuffer? BLASBuffer` | 213 |  |
| `bool IsOpaque = true` | 214 |  |
| `bool IsTwoSided = false` | 215 |  |
| `Vector3 AABBMin` | 216 |  |
| `Vector3 AABBMax` | 217 |  |

#### `YamaEngine.Rendering.BLASData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:221`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>BLAS (Bottom Level Acceleration Structure) 描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer? VertexBuffer` | 223 |  |
| `RHIBuffer? IndexBuffer` | 224 |  |
| `int VertexCount` | 225 |  |
| `int IndexCount` | 226 |  |
| `int VertexStride` | 227 |  |
| `RHIFormat IndexFormat = RHIFormat.R32_UInt` | 228 |  |
| `bool IsOpaque = true` | 229 |  |
| `bool AllowUpdate = false` | 230 |  |
| `bool PreferFastTrace = true` | 231 |  |
| `bool PreferFastBuild = false` | 232 |  |
| `RHIAccelerationStructure? ASHandle` | 233 |  |

#### `YamaEngine.Rendering.RTShadowCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:244`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 InvViewProj` | 246 |  |
| `Matrix4x4 PrevInvViewProj` | 247 |  |
| `Vector3 CameraPos` | 248 |  |
| `float MaxRayLength` | 249 |  |
| `Vector3 LightDir` | 250 |  |
| `float LightRadius` | 251 |  |
| `Vector3 LightPos` | 252 |  |
| `float LightIntensity` | 253 |  |
| `Vector4 LightColorAndType; // XYZ: color, W: light type` | 254 |  |
| `Vector2 Resolution` | 255 |  |
| `Vector2 InvResolution` | 256 |  |
| `int FrameIndex` | 257 |  |
| `int RaysPerPixel` | 258 |  |
| `int SoftShadowSamples` | 259 |  |
| `int Mode` | 260 |  |
| `float TemporalAlpha` | 261 |  |
| `float VarianceGamma` | 262 |  |
| `float MinRayLength` | 263 |  |
| `float MaxTransmissionDepth` | 264 |  |
| `int EnableTemporal` | 265 |  |
| `int EnableSpatialFilter` | 266 |  |
| `int EnableTranslucent` | 267 |  |
| `int DebugView` | 268 |  |
| `Vector4 AreaLightParams; // X: width, Y: height, Z: radius, W: shape` | 270 |  |

#### `YamaEngine.Rendering.ShadowRayPayload`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:275`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Visibility` | 278 | summary>累积可见度 (0=全暗, 1=全亮)。</summary> |
| `float Transmission` | 280 | summary>累积透射率（半透明物体）。</summary> |
| `float HitDistance` | 282 | summary>命中距离。</summary> |
| `int HitCount` | 284 | summary>命中数量（调试）。</summary> |
| `int RemainingDepth` | 286 | summary>剩余深度。</summary> |

#### `YamaEngine.Rendering.ShadowHitAttributes`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:291`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float BarycentricsX` | 293 |  |
| `float BarycentricsY` | 294 |  |
| `int PrimitiveIndex` | 295 |  |
| `int InstanceIndex` | 296 |  |

#### `YamaEngine.Rendering.LightSampler`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:304`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>光源采样器：根据光源类型生成采样点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 SampleDirectionalLight(Vector3 lightDir, float lightRadius, Vector2 xi)` | 311 | summary>从方向光生成偏移方向（模拟有限大小光源的软阴影）。</summary> |
| `static Vector3 SamplePointLight(Vector3 lightPos, Vector3 surfacePos, float radius, Vector2 xi)` | 329 | summary>点光源采样。</summary> |
| `static (Vector3 dir, float dist, float pdf) SampleRectLight(` | 349 | summary>矩形区域光采样。</summary> |
| `static Vector3 SampleSphereLight(` | 369 | summary>球面光源采样。</summary> |
| `static Vector2 GetLowDiscrepancySample(int pixelX, int pixelY, int sampleIndex, int frameIndex)` | 402 | summary>生成低差异采样序列（用于多帧积累）。</summary> |

#### `YamaEngine.Rendering.ReSTIRSample`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:427`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 LightDir` | 429 |  |
| `float LightDist` | 430 |  |
| `float Weight` | 431 |  |
| `float Pdf` | 432 |  |
| `uint LightIndex` | 433 |  |
| `uint Pad0, Pad1, Pad2` | 434 |  |

#### `YamaEngine.Rendering.ReSTIRShadowPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:438`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>ReSTIR 阴影通道。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ReSTIRShadowPass(RHIDevice device, RayTracedShadowConfig config)` | 447 |  |
| `void Initialize(int width, int height)` | 454 | summary>初始化 ReSTIR 资源。</summary> |
| `void GenerateCandidates(` | 473 | summary>执行 ReSTIR 初始采样。</summary> |
| `void TemporalReuse(` | 488 | summary>执行时间重用（Temporal Reuse）。</summary> |
| `void SpatialReuse(` | 506 | summary>执行空间重用（Spatial Reuse）。</summary> |
| `void Resolve(` | 526 | summary>最终解析（从 ReSTIR 蓄水池输出阴影图）。</summary> |
| `void Dispose()` | 542 |  |

#### `YamaEngine.Rendering.RTShadowTemporalAccumulator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:559`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>光追阴影时域积累器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture HistoryShadow` | 568 |  |
| `RHITexture HistoryMoment` | 569 |  |
| `RTShadowTemporalAccumulator(RHIDevice device)` | 571 |  |
| `void Initialize(int width, int height)` | 577 | summary>初始化资源。</summary> |
| `void Accumulate(` | 601 | summary>执行时域积累。</summary> |
| `void ResetHistory(RHICommandList cmdList)` | 626 | summary>重置历史（场景切换、相机大移动时）。</summary> |
| `bool ShouldReset(Vector3 newCamPos, Vector3 prevCamPos, float maxDelta = 2.0f)` | 636 | summary>检测是否需要重置（相机移动过大）。</summary> |
| `void Dispose()` | 643 |  |

#### `YamaEngine.Rendering.RTShadowSpatialFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:658`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>光追阴影空间滤波器（A-Trous 小波）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RTShadowSpatialFilter(RHIDevice device)` | 665 |  |
| `void Initialize(int width, int height)` | 671 | summary>初始化。</summary> |
| `void Filter(` | 688 | summary>执行 A-Trous 小波滤波。</summary> |
| `void Dispose()` | 720 |  |

#### `YamaEngine.Rendering.RayTracedShadowRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:735`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>光线追踪阴影渲染器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RayTracedShadowConfig Config` | 755 |  |
| `RTAccelerationStructureManager ASManager` | 756 |  |
| `RHITexture CurrentShadow` | 757 |  |
| `RHITexture FilteredShadow` | 758 |  |
| `bool RTSupported` | 759 |  |
| `int TotalRaysCast` | 760 |  |
| `float LastRenderTimeMs` | 761 |  |
| `RayTracedShadowRenderer(RHIDevice device, RayTracedShadowConfig? config = null)` | 763 |  |
| `void Initialize(int width, int height)` | 774 | summary>初始化渲染器。</summary> |
| `void Render(` | 829 | summary>渲染光追阴影。</summary> |
| `void AddMeshToScene(RHIMesh mesh, Matrix4x4 transform)` | 1014 | summary>添加场景物体到加速结构。</summary> |
| `string GetDebugInfo()` | 1026 | summary>获取调试信息。</summary> |
| `void Dispose()` | 1035 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.RTAOIntegration`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:1056`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>RTAO (Ray Traced Ambient Occlusion) 集成到光追阴影系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SampleCount = 4` | 1066 | summary>RTAO 配置。</summary> |
| `float Radius = 2.0f` | 1067 |  |
| `float Intensity = 1.0f` | 1068 |  |
| `float Falloff = 5.0f` | 1069 |  |
| `bool EnableTemporal = true` | 1070 |  |
| `float TemporalAlpha = 0.9f` | 1071 |  |
| `RTAOIntegration(RHIDevice device)` | 1073 |  |
| `void Initialize(int width, int height)` | 1078 |  |
| `void Render(` | 1097 | summary>渲染 RTAO。</summary> |
| `void Dispose()` | 1112 |  |

#### `YamaEngine.Rendering.RHIConstantBuffer`

- 类别：`public class`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:1133`
- 继承/泛型尾缀：`<T> : RHIConstantBuffer where T : struct`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.RayTracedCommandListCompatibility`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Rendering/RayTracedShadows.cs:1142`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void SetShaderResourceView(this RHICommandList cl, int slot, RHITexture tex)` | 1144 |  |
| `static void SetShaderResourceView(this RHICommandList cl, int slot, RHIBuffer buf)` | 1146 |  |
| `static void SetShaderResourceView(this RHICommandList cl, int slot, RHITexture tex, int mipLevel)` | 1148 |  |
| `static void SetShaderResourceView(this RHICommandList cl, int slot, RHIBuffer buf, int isDetailOnly)` | 1150 |  |
| `static void SetUnorderedAccessView(this RHICommandList cl, int slot, RHITexture tex)` | 1152 |  |
| `static void SetUnorderedAccessView(this RHICommandList cl, int slot, RHIBuffer buf)` | 1154 |  |
| `static void SetUnorderedAccessView(this RHICommandList cl, int slot, RHITexture tex, int mipLevel)` | 1156 |  |
| `static void SetConstantBuffer(this RHICommandList cl, int slot, RHIBuffer buffer)` | 1158 |  |
| `static void SetConstantBuffer<T>(this RHICommandList cl, int slot, RHIConstantBuffer<T> buffer) where T : struct` | 1160 |  |
| `static void SetAccelerationStructure(this RHICommandList cl, int rootParameterIndex, object accel)` | 1162 |  |
| `static RHIConstantBuffer<T> CreateConstantBuffer<T>(this RHIDevice device, string name = "") where T : struct` | 1165 |  |
| `static RHIBuffer CreateBuffer(this RHIDevice d, byte[] data, int stride, RHIBufferUsage usage, string name = "")` | 1169 |  |
| `static RHIBuffer CreateBuffer(this RHIDevice d, ulong size, int stride, RHIBufferUsage usage, string name = "")` | 1174 |  |
| `static RHIBuffer CreateBuffer(this RHIDevice d, int size, int stride, RHIBufferUsage usage, string name = "")` | 1179 |  |
| `static void UpdateBuffer(this RHICommandList cl, RHIBuffer buffer, byte[] data)` | 1188 |  |
| `static void UpdateBuffer<T>(this RHICommandList cl, RHIBuffer buffer, in T data) where T : struct` | 1189 |  |
| `static void UpdateBuffer<T>(this RHICommandList cl, RHIBuffer buffer, T[] data) where T : struct` | 1190 |  |
| `static void UpdateBuffer(this RHIDevice d, RHIBuffer buffer, byte[] data)` | 1193 |  |
| `static void UpdateBuffer<T>(this RHIDevice d, RHIBuffer buffer, in T data) where T : struct` | 1198 |  |
| `static void UpdateBuffer<T>(this RHIDevice d, RHIBuffer buffer, T[] data) where T : struct` | 1204 |  |

### 源文件 `YamaEngine/Rendering/RayTracingReflections.cs`

该文件 1563 行；下列 25 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.RHI.RHIRayTracingGeometryType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>光线追踪几何体类型 (三角形 / 程序化图元)。</summary>

#### `YamaEngine.RHI.RHIAccelerationStructureLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>加速结构层级 (TLAS 顶层 / BLAS 底层)。</summary>

#### `YamaEngine.RHI.RHIAccelerationStructureBuildFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:36`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.RHI`

#### `YamaEngine.RHI.RHIHitGroupDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:54`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 57 | summary>命中组名称 (导出符号, 用于 SBT 寻址)。</summary> |
| `string? ClosestHitEntry` | 59 | summary>ClosestHit 着色器入口名 (可空)。</summary> |
| `string? AnyHitEntry` | 61 | summary>AnyHit 着色器入口名 (可空)。</summary> |
| `string? IntersectionEntry` | 63 | summary>Intersection 着色器入口名 (程序化图元用, 可空)。</summary> |
| `RHIRayTracingGeometryType GeometryType` | 65 | summary>几何类型。</summary> |
| `readonly bool IsProcedural` | 68 | summary>是否为程序化图元命中组。</summary> |

#### `YamaEngine.RHI.RHIRayTracingPipelineDesc`

- 类别：`public class`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:75`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 光线追踪管线状态对象 (RTPSO) 描述。 / 对应 DXR 的 D3D12_RAYTRACING_PIPELINE_STATE / Vulkan RT 的 VkRayTracingPipeline。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 78 | summary>管线名称。</summary> |
| `RHIShaderBytecode? ShaderLibrary` | 80 | summary>DXR 管线子对象集合的着色器库字节码 (含全部着色器)。</summary> |
| `string RayGenEntry = "RayGen"` | 82 | summary>RayGen 着色器入口名。</summary> |
| `string[] MissEntries = Array.Empty<string>()` | 84 | summary>Miss 着色器入口名数组 (反射/折射/阴影各一)。</summary> |
| `RHIHitGroupDesc[] HitGroups = Array.Empty<RHIHitGroupDesc>()` | 86 | summary>命中组描述数组。</summary> |
| `int MaxPayloadSizeInBytes = 32` | 88 | summary>最大光线负载大小 (字节, 通常 16~32)。</summary> |
| `int MaxAttributeSizeInBytes = 8` | 90 | summary>最大属性大小 (字节, 内置三角形为 8 = 2 个重心坐标)。</summary> |
| `int MaxRecursionDepth = 4` | 92 | summary>最大递归深度 (反射/折射弹射次数上限)。</summary> |
| `RHIRootSignature? GlobalRootSignature` | 94 | summary>根签名 (全局)。</summary> |
| `RHIRootSignature?[] LocalRootSignatures = Array.Empty<RHIRootSignature?>()` | 96 | summary>局部根签名数组 (每个命中组可绑定不同局部根签名)。</summary> |

#### `YamaEngine.RHI.RHIRayTracingPipeline`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:103`
- 继承/泛型尾缀：`: RHIPipelineState`
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 光线追踪管线状态对象 (RTPSO) 抽象基类。 / 继承自 RHIPipelineState, 由 D3D12/Vulkan RT 后端实现。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override RHIPipelineType PipelineType` | 106 | summary>管线类型固定为 RayTracing。</summary> |
| `abstract byte[] GetShaderIdentifier(string exportName)` | 111 | summary>获取着色器标识符 (用于构建 SBT)。</summary> |
| `abstract int ShaderIdentifierSize` | 114 | summary>着色器标识符大小 (字节)。</summary> |

#### `YamaEngine.RHI.RHIAccelerationStructure`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:121`
- 继承/泛型尾缀：`: RHIResource`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 加速结构 (Acceleration Structure) 抽象基类。 / 封装 DXR 的 TLAS/BLAS 或 Vulkan RT 的顶层/底层加速结构。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract RHIAccelerationStructureLevel Level` | 124 | summary>加速结构层级 (TLAS/BLAS)。</summary> |
| `abstract RHIAccelerationStructureBuildFlags BuildFlags` | 126 | summary>构建标志。</summary> |
| `override ulong GpuVirtualAddress` | 128 | summary>GPU 虚拟地址 (供着色器 TraceRay 使用)。</summary> |
| `abstract bool IsBuilt` | 130 | summary>是否已构建。</summary> |
| `override RHIResourceState CurrentState` | 133 | summary>当前资源状态默认为加速结构状态。</summary> |

#### `YamaEngine.RHI.RHIShaderBindingTableDesc`

- 类别：`public class`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:141`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / 着色器绑定表 (Shader Binding Table, SBT) 描述符。 / SBT 将着色器标识符与局部根参数打包, 是光线追踪调度的核心数据结构。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIRayTracingPipeline? Pipeline` | 144 | summary>RTPSO (提供着色器标识符)。</summary> |
| `RHISBTEntry RayGen = new()` | 146 | summary>RayGen 段: 着色器 ID + 局部根参数。</summary> |
| `List<RHISBTEntry> Miss = new()` | 148 | summary>Miss 段: 每个 Miss 着色器一条记录。</summary> |
| `List<RHISBTEntry> HitGroups = new()` | 150 | summary>HitGroup 段: 每个命中组/实例一条记录。</summary> |

#### `YamaEngine.RHI.RHISBTEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.RHI`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string ExportName` | 158 | summary>着色器导出名 (用于查询 ShaderIdentifier)。</summary> |
| `byte[] LocalRootArgs` | 160 | summary>局部根参数原始数据 (按局部根签名布局打包)。</summary> |

#### `YamaEngine.RHI.RHIShaderBindingTable`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:164`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary>构建好的 SBT (含 GPU 缓冲与各段偏移)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer? RayGenBuffer` | 167 | summary>RayGen 段 GPU 缓冲。</summary> |
| `RHIBuffer? MissBuffer` | 169 | summary>Miss 段 GPU 缓冲。</summary> |
| `RHIBuffer? HitGroupBuffer` | 171 | summary>HitGroup 段 GPU 缓冲。</summary> |
| `ulong RayGenGpuVA` | 173 | summary>RayGen 段起始 GPU 虚拟地址。</summary> |
| `ulong MissGpuVA` | 175 | summary>Miss 段起始 GPU 虚拟地址。</summary> |
| `ulong HitGroupGpuVA` | 177 | summary>HitGroup 段起始 GPU 虚拟地址。</summary> |
| `uint Stride` | 179 | summary>每条记录步长 (字节, 含对齐)。</summary> |
| `int MissCount` | 181 | summary>Miss 记录数。</summary> |
| `int HitGroupCount` | 183 | summary>HitGroup 记录数。</summary> |
| `void Dispose()` | 186 | summary>释放。</summary> |

#### `YamaEngine.RHI.RHIRayTracingCommandListExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:199`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.RHI`
- 源码注释摘要：summary> / RHI 命令列表的光线追踪扩展方法 (接口对接)。 / 由后端以扩展方法或虚方法实现, 此处声明为 partial 接口约定。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void BuildAccelerationStructure(this RHICommandList cmd,` | 205 | summary>构建加速结构 (约定方法名 BuildRaytracingAccelerationStructure)。</summary> |
| `static void DispatchRays(this RHICommandList cmd,` | 210 | summary>调度光线追踪 DispatchRays (约定方法名 DispatchRays)。</summary> |
| `static void SetRaytracingPipeline(this RHICommandList cmd,` | 215 | summary>设置 RTPSO 与 SBT (约定方法名 SetRaytracingPipeline)。</summary> |

#### `YamaEngine.Rendering.RTReflectionQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:241`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>RT 反射/折射质量档位。</summary>

#### `YamaEngine.Rendering.RTRayTypes`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:254`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>光线类型索引 (对应 SBT 中 Miss/HitGroup 的槽位)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int Reflection = 0` | 257 | summary>反射光线 (主)。</summary> |
| `const int Refraction = 1` | 259 | summary>折射光线 (透明材质)。</summary> |
| `const int Shadow = 2` | 261 | summary>阴影射线。</summary> |
| `const int AmbientOcclusion = 3` | 263 | summary>AO 射线。</summary> |
| `const int Count = 4` | 265 | summary>光线类型总数。</summary> |

#### `YamaEngine.Rendering.RTReflectionSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:269`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>RT 反射/折射系统配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RTReflectionQuality Quality = RTReflectionQuality.High` | 272 | summary>质量档位。</summary> |
| `int MaxReflectionBounces = 2` | 274 | summary>反射最大反弹次数。</summary> |
| `int MaxRefractionBounces = 2` | 276 | summary>折射最大弹射次数。</summary> |
| `float MaxRayDistance = 500.0f` | 278 | summary>光线最大传播距离 (世界单位, 截断远距离反射)。</summary> |
| `float RayEpsilon = 0.01f` | 280 | summary>光线偏移 (避免自相交)。</summary> |
| `float RoughnessFallbackThreshold = 0.85f` | 282 | summary>粗糙度阈值: 超过此值的像素回退到 SSR (不发射 RT 反射)。</summary> |
| `bool EnableRefraction = true` | 284 | summary>启用折射 (玻璃/水等透明材质)。</summary> |
| `bool EnableRTShadows = true` | 286 | summary>启用 RT 阴影。</summary> |
| `bool EnableRTAO = true` | 288 | summary>启用 RT 环境光遮蔽。</summary> |
| `int ShadowSamples = 4` | 290 | summary>阴影采样数 (软阴影, 1=硬阴影)。</summary> |
| `int AOSamples = 4` | 292 | summary>AO 采样数。</summary> |
| `float AORadius = 1.5f` | 294 | summary>AO 采样半径 (世界单位)。</summary> |
| `bool EnableDenoiser = true` | 296 | summary>启用 RT 降噪。</summary> |
| `RTDenoiserType DenoiserType = RTDenoiserType.ASVGF` | 298 | summary>降噪器类型。</summary> |
| `int MaxAccumulationFrames = 32` | 300 | summary>时序累积最大帧数。</summary> |
| `bool HalfResolution = false` | 302 | summary>半分辨率渲染 (低质量档)。</summary> |

#### `YamaEngine.Rendering.RTDenoiserType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:306`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>RT 降噪器类型。</summary>

#### `YamaEngine.Rendering.RefractionMaterial`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:321`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float IOR` | 324 | summary>折射率 (IOR)。空气=1.0, 水=1.33, 玻璃=1.5, 钻石=2.42。</summary> |
| `Vector3 Absorption` | 326 | summary>Beer-Lambert 吸收系数 (RGB, 每米吸收量)。</summary> |
| `float Thickness` | 328 | summary>材质厚度 (世界单位, 用于吸收计算)。</summary> |
| `float Roughness` | 330 | summary>粗糙度 (传输粗糙度, 控制折射模糊)。</summary> |
| `uint MaterialId` | 332 | summary>材质 ID (用于区分透明像素)。</summary> |
| `static RefractionMaterial Water` | 335 | summary>清水参数。</summary> |
| `static RefractionMaterial Glass` | 339 | summary>玻璃参数。</summary> |
| `static RefractionMaterial TintedGlass` | 343 | summary>有色玻璃 (绿色)。</summary> |

#### `YamaEngine.Rendering.RTReflectionConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:349`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewMatrix` | 352 | summary>视图矩阵。</summary> |
| `Matrix4x4 ProjMatrix` | 354 | summary>投影矩阵。</summary> |
| `Matrix4x4 InvViewMatrix` | 356 | summary>逆视图矩阵。</summary> |
| `Matrix4x4 InvProjMatrix` | 358 | summary>逆投影矩阵。</summary> |
| `Vector3 CameraPos` | 360 | summary>相机位置 (世界空间)。</summary> |
| `float RayEpsilon` | 362 | summary>光线偏移。</summary> |
| `Vector2 InvResolution` | 364 | summary>视口尺寸倒数。</summary> |
| `int MaxBounces` | 366 | summary>最大反弹次数。</summary> |
| `float MaxRayDistance` | 368 | summary>最大光线距离。</summary> |
| `float RoughnessFallbackThreshold` | 370 | summary>粗糙度回退阈值。</summary> |
| `int EnableRefraction` | 372 | summary>启用折射。</summary> |
| `int FrameIndex` | 374 | summary>帧索引 (用于时序/降噪)。</summary> |
| `int SamplesPerPixel` | 376 | summary>每像素采样数。</summary> |
| `Vector2 Jitter` | 378 | summary>Halton 抖动偏移。</summary> |
| `float AORadius` | 380 | summary>AO 半径。</summary> |
| `int AOSamples` | 382 | summary>AO 采样数。</summary> |
| `int ShadowSamples` | 384 | summary>阴影采样数。</summary> |
| `float Pad0, Pad1, Pad2` | 386 | summary>填充。</summary> |

#### `YamaEngine.Rendering.RTDenoiserConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:391`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvResolution` | 394 | summary>视口尺寸倒数。</summary> |
| `float TemporalAlpha` | 396 | summary>时序累积 alpha (指数移动平均系数)。</summary> |
| `int VarianceRadius` | 398 | summary>方差估计半径。</summary> |
| `int AtrousIterations` | 400 | summary>atrous 滤波迭代次数。</summary> |
| `float DepthSigma` | 402 | summary>深度方差阈值 (边缘停止)。</summary> |
| `float NormalSigma` | 404 | summary>法线方差阈值 (边缘停止)。</summary> |
| `float LuminanceSigma` | 406 | summary>亮度方差阈值 (边缘停止)。</summary> |
| `int StepWidth` | 408 | summary>当前 atrous 步宽。</summary> |
| `int DenoiserType` | 410 | summary>降噪器类型 (0=SVGF/1=ReLAX/2=A-SVGF)。</summary> |
| `float AdaptiveScale` | 412 | summary>自适应方差缩放 (A-SVGF)。</summary> |
| `float Pad0, Pad1` | 414 | summary>填充。</summary> |

#### `YamaEngine.Rendering.RTAccelerationStructureManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:421`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 加速结构管理器: 管理 TLAS/BLAS, 与 PathTracer 共享加速结构。 / 当 PathTracer 已构建 TLAS/BLAS 时, 反射系统复用同一结构避免重复构建。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIAccelerationStructure? TLAS` | 434 | summary>当前 TLAS。</summary> |
| `ulong TlasGpuVA` | 436 | summary>TLAS GPU 虚拟地址 (供 TraceRay 使用)。</summary> |
| `bool IsBuilt` | 438 | summary>是否已构建。</summary> |
| `PathTracerAccelerationStructure? SharedPathTracerAS` | 440 | summary>共享的 PathTracer 加速结构引用。</summary> |
| `RTAccelerationStructureManager(RHIDevice device)` | 443 | summary>构造。</summary> |
| `int InstanceCount` | 449 | summary>已登记的光追实例数。</summary> |
| `void AddInstance(TLASInstance instance)` | 452 | summary>添加一个 TLAS 实例 (供光追阴影系统使用)。</summary> |
| `void BuildPipeline(RayTracedShadowConfig config)` | 458 | summary>根据质量配置预配置加速结构构建参数 (占位实现)。</summary> |
| `void Build(RHICommandList cmdList)` | 464 | summary>提交 TLAS 构建命令 (占位实现, 实际构建由后端完成)。</summary> |
| `void ShareWithPathTracer(PathTracerAccelerationStructure pathTracerAS)` | 473 | summary> |
| `void BuildBLAS(Guid meshId, Vector3[] vertices, uint[] indices, in Matrix4x4 transform = default)` | 483 | summary>为网格注册 BLAS 几何 (CPU 侧数据, 供共享的 PathTracer LBVH 构建)。</summary> |
| `void BuildTLAS(RHICommandList cmdList, int instanceCount)` | 498 | summary>构建 TLAS (顶层加速结构), 组合所有实例。</summary> |
| `void Dispose()` | 511 | summary>释放。</summary> |

#### `YamaEngine.Rendering.RTPipelineManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:525`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / RTPSO 管理器: 创建并管理反射/折射/阴影/AO 所需的光线追踪管线状态对象。 / 每种用途一个 RTPSO, 含各自的 RayGen/Miss/HitGroup 配置。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIRayTracingPipeline? ReflectionPipeline` | 535 | summary>反射 RTPSO。</summary> |
| `RHIRayTracingPipeline? RefractionPipeline` | 537 | summary>折射 RTPSO。</summary> |
| `RHIRayTracingPipeline? ShadowPipeline` | 539 | summary>阴影 RTPSO。</summary> |
| `RHIRayTracingPipeline? AOPipeline` | 541 | summary>AO RTPSO。</summary> |
| `RHIRootSignature? GlobalRootSignature` | 543 | summary>全局根签名。</summary> |
| `RTPipelineManager(RHIDevice device)` | 546 | summary>构造。</summary> |
| `void Initialize()` | 552 | summary>初始化所有 RTPSO 与根签名。</summary> |
| `void Dispose()` | 714 | summary>释放。</summary> |

#### `YamaEngine.Rendering.SBTBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:729`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / SBT 构建器: 将 RTPSO 的着色器标识符与局部根参数打包成 GPU 缓冲, / 生成 RayGen/Miss/HitGroup 三段, 供 DispatchRays 使用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIShaderBindingTable? CurrentSBT` | 735 | summary>当前构建的 SBT。</summary> |
| `SBTBuilder(RHIDevice device)` | 738 | summary>构造。</summary> |
| `RHIShaderBindingTable Build(` | 751 | summary> |
| `void Dispose()` | 835 | summary>释放。</summary> |

#### `YamaEngine.Rendering.RTDenoiser`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:850`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / RT 降噪器 (SVGF / ReLAX / A-SVGF 风格)。 / 降噪低采样 (1~2 spp) 的 RT 反射/折射结果, 修复噪点:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RTDenoiserType Type` | 868 | summary>降噪器类型。</summary> |
| `RTDenoiser(RHIDevice device, RTDenoiserType type = RTDenoiserType.ASVGF)` | 871 | summary>构造。</summary> |
| `void Initialize()` | 878 | summary>初始化: 创建 PSO 与根签名。</summary> |
| `void Resize(int width, int height)` | 929 | summary>屏幕尺寸变化时重建缓冲。</summary> |
| `void Denoise(RHICommandList cmdList,` | 952 | summary> |
| `void Dispose()` | 1059 | summary>释放。</summary> |

#### `YamaEngine.Rendering.RTShadowRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:1079`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / RT 阴影渲染器: 精确硬阴影 + 多采样软阴影。 / 阴影射线从着色点射向光源, 命中则被遮挡 (硬阴影);

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? ShadowResult` | 1087 | summary>阴影输出纹理。</summary> |
| `RTShadowRenderer(RHIDevice device)` | 1090 | summary>构造。</summary> |
| `void Initialize()` | 1093 | summary>初始化。</summary> |
| `void Resize(int width, int height)` | 1105 | summary>屏幕尺寸变化时重建阴影 RT。</summary> |
| `void Render(RHICommandList cmdList,` | 1129 | summary> |
| `void Dispose()` | 1155 | summary>释放。</summary> |

#### `YamaEngine.Rendering.RTAmbientOcclusion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:1169`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / RT 环境光遮蔽渲染器 (GTAO/GI 替代)。 / 从每个像素沿半球发射多条 AO 射线, 命中即遮蔽。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? AOResult` | 1177 | summary>AO 输出纹理。</summary> |
| `RTAmbientOcclusion(RHIDevice device)` | 1180 | summary>构造。</summary> |
| `void Initialize()` | 1183 | summary>初始化。</summary> |
| `void Resize(int width, int height)` | 1195 | summary>屏幕尺寸变化时重建 AO RT。</summary> |
| `void Render(RHICommandList cmdList,` | 1209 | summary>渲染 RT AO。</summary> |
| `void Dispose()` | 1234 | summary>释放。</summary> |

#### `YamaEngine.Rendering.RayTracingReflections`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RayTracingReflections.cs:1247`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 硬件光线追踪反射/折射系统主类。 / 编排 RTPSO 管理、SBT 构建、加速结构、反射/折射 RayGen、降噪、阴影与 AO。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RTReflectionSettings Settings` | 1267 | summary>配置。</summary> |
| `bool IsHardwareRTSupported` | 1269 | summary>是否支持硬件 RT。</summary> |
| `RTPipelineManager? PipelineManager` | 1271 | summary>RTPSO 管理器。</summary> |
| `SBTBuilder? SBTBuilder` | 1273 | summary>SBT 构建器。</summary> |
| `RTAccelerationStructureManager? AccelerationStructureManager` | 1275 | summary>加速结构管理器。</summary> |
| `RTDenoiser? Denoiser` | 1277 | summary>降噪器。</summary> |
| `RTShadowRenderer? ShadowRenderer` | 1279 | summary>RT 阴影渲染器。</summary> |
| `RTAmbientOcclusion? AORenderer` | 1281 | summary>RT AO 渲染器。</summary> |
| `RHITexture? ReflectionResult` | 1283 | summary>反射输出。</summary> |
| `RayTracingReflections(RHIDevice device, RTReflectionSettings? settings = null)` | 1286 | summary>构造。</summary> |
| `void Initialize()` | 1294 | summary>初始化系统。</summary> |
| `void Resize(int width, int height)` | 1330 | summary>屏幕尺寸变化时重建渲染目标。</summary> |
| `void Render(RHICommandList cmdList,` | 1368 | summary> |
| `static Vector3 SampleGGXReflection(Vector2 uniform, float roughness, in Vector3 n, in Vector3 viewDir)` | 1487 | summary> |
| `static (Vector3 Refracted, bool TotalInternalReflection) Refract(` | 1510 | summary> |
| `static Vector3 BeerLambert(in Vector3 absorption, float distance)` | 1526 | summary> |
| `static float SchlickFresnelScalar(float cosTheta, float f0)` | 1537 | summary> |
| `void ShareAccelerationStructure(PathTracerAccelerationStructure pathTracerAS)` | 1543 | summary>与 PathTracer 共享加速结构。</summary> |
| `void Dispose()` | 1549 | summary>释放所有资源。</summary> |

### 源文件 `YamaEngine/Rendering/ReSTIRDirectIllumination.cs`

该文件 1116 行；下列 8 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.ReSTIRConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ReSTIRDirectIllumination.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>ReSTIR DI 管线配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int InitialSampleCountM = 32` | 36 | summary>每像素初始候选光源样本数 M。</summary> |
| `int SpatialCandidateCountK = 16` | 38 | summary>空间传播时每个候选光源候选邻居数 K。</summary> |
| `int SpatialPropagationRadius = 3` | 40 | summary>空间传播半径（像素）。</summary> |
| `int TemporalReuseCountMp = 16` | 42 | summary>时序复用候选数 M'（从历史帧获取的额外候选）。</summary> |
| `float TemporalMinWeight = 1e-6f` | 44 | summary>时序混合最低权重（防止完全丢失历史）。</summary> |
| `float JacobianCutoff = 100.0f` | 46 | summary>空间重采样 Jacobian 截断阈值（防止极端权重）。</summary> |
| `bool EnableVisibilityReuse = true` | 48 | summary>启用可见性复用（第二轮空间重采样 + RT可见性验证）。</summary> |
| `int VisibilityReuseRadius = 2` | 50 | summary>可见性复用的空间半径。</summary> |
| `int MaxLightCount = 4096` | 52 | summary>最大光源数量（光源树构建上限）。</summary> |
| `int MaxTreeDepth = 16` | 54 | summary>光源树最大深度。</summary> |

#### `YamaEngine.Rendering.LightSample`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ReSTIRDirectIllumination.cs:60`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>候选光源样本，包含光源选择信息及采样参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LightIndex` | 63 | summary>光源在场景光源数组中的索引。</summary> |
| `Vector3 SamplePosition` | 65 | summary>在光源表面上的采样点（世界空间）。</summary> |
| `Vector3 SampleDirection` | 67 | summary>从着色点到光源的方向（归一化）。</summary> |
| `float Distance` | 69 | summary>从着色点到光源的距离。</summary> |
| `float Pdf` | 71 | summary>该次采样的PDF值。</summary> |
| `Vector3 Radiance` | 73 | summary>该光源的单位辐射功率。</summary> |
| `Vector3 EvaluateTarget(Vector3 brdfValue, Vector3 normal)` | 78 | summary>计算当前样本的目标函数值: f_r * cos_theta * L_i。</summary> |

#### `YamaEngine.Rendering.TemporalReservoir`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ReSTIRDirectIllumination.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>加权重要性采样 Reservoir（单像素单通道）。</summary> / remarks> / 存储 M 个候选的联合采样结果: 选中一个样本 y，记录其权重和 W = sum(w_i)，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LightSample SelectedSample` | 93 | summary>选中的候选光源样本。</summary> |
| `float WeightSum` | 95 | summary>权重和 W = sum(w_i)，用于归一化。</summary> |
| `float TargetFuncSum` | 97 | summary>采样的目标函数和: sum(f(y_i) / p(y_i))。</summary> |
| `int SampleCountM` | 99 | summary>候选样本数 M（用于无偏估计的归一化因子）。</summary> |
| `float Weight` | 102 | summary>Reservoir 的有效权重（用于后续空间重采样）。</summary> |
| `void Reset()` | 105 | summary>重置 Reservoir。</summary> |
| `void BuildFromSamples(LightSample[] samples, float[] targetWeights, int count, ref Random rng)` | 126 | summary>从初始样本数组构建 Reservoir（加权选择）。</summary> |
| `void Update(LightSample sample, float targetWeight, int totalM, ref Random rng)` | 163 | summary>增量更新 Reservoir（用于时序/空间复用中逐个加入候选）。</summary> |
| `Vector3 EvaluateFinalShading(Vector3 brdfAtShadingPoint, Vector3 normal)` | 186 | summary>计算最终无偏光照估计值。</summary> |

#### `YamaEngine.Rendering.SpatialReservoir`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ReSTIRDirectIllumination.cs:200`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>空间 Reservoir，包含时序 Reservoir + 空间传播元数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TemporalReservoir Core` | 203 | summary>时序 Reservoir 核心。</summary> |
| `int PixelX` | 205 | summary>对应像素坐标。</summary> |
| `int PixelY` | 207 | summary>对应像素坐标。</summary> |
| `Vector3 Normal` | 209 | summary>该像素的几何法线（用于 Jacobian 和空间权重）。</summary> |
| `Vector3 WorldPosition` | 211 | summary>该像素的世界位置（用于 Jacobian）。</summary> |
| `bool IsValid` | 213 | summary>是否有效（有足够信息参与空间复用）。</summary> |

#### `YamaEngine.Rendering.LightTreeNode`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ReSTIRDirectIllumination.cs:219`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>光源 BVH 节点。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 BBoxMin` | 222 | summary>所有子光源的联合轴对齐包围盒（世界空间）。</summary> |
| `float BBoxMinW` | 224 | summary>BBox padding。</summary> |
| `Vector3 BBoxMax` | 226 | summary>包围盒最大角。</summary> |
| `float BBoxMaxW` | 228 | summary>BBox padding。</summary> |
| `Vector3 TotalRadiance` | 230 | summary>所有子光源的累积辐射功率 (R,G,B) 之和。</summary> |
| `float LuminousPower` | 232 | summary>光度加权强度标量（用于分割决策和采样 PDF）。</summary> |
| `int LeftChild` | 234 | summary>左子节点索引（-1表示叶节点）。</summary> |
| `int RightChild` | 236 | summary>右子节点索引（-1表示叶节点）。</summary> |
| `int LightIndex` | 238 | summary>叶节点光源索引（-1表示内部节点）。</summary> |
| `float BBoxArea` | 240 | summary>包围盒表面积。</summary> |
| `void ComputeBBoxArea()` | 243 | summary>计算包围盒表面积。</summary> |
| `static float ComputeLuminousPower(Vector3 radiance)` | 250 | summary>光度加权强度（基于人眼感知亮度: 0.2126R + 0.7152G + 0.0722B）。</summary> |

#### `YamaEngine.Rendering.LightTreeImportanceSampling`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ReSTIRDirectIllumination.cs:257`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>光源树重要性采样器，构建光源BVH并提供高效采样。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LightCount` | 268 | summary>当前光源数量。</summary> |
| `LightTreeImportanceSampling(ReSTIRConfig config)` | 270 |  |
| `void BuildTree(GPULight[] lights, int lightCount)` | 283 | summary>从场景光源列表构建光源 BVH。</summary> |
| `(int LightIndex, float Pdf) SampleLight(ref Random rng)` | 480 | summary>采样一个光源。返回 (光源索引, 采样PDF)。</summary> |
| `void SampleCandidateLights(` | 512 | summary>从光源树采样指定数量候选样本。</summary> |

#### `YamaEngine.Rendering.ReSTIRPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ReSTIRDirectIllumination.cs:683`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>ReSTIR DI 直接光照管线。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FrameIndex` | 696 | summary>当前帧索引（用于 RNG 种子）。</summary> |
| `ReSTIRPipeline(ReSTIRConfig config)` | 698 |  |
| `void Resize(int width, int height)` | 708 | summary>初始化/调整缓冲区大小。</summary> |
| `void Execute(` | 735 | summary>完整 ReSTIR DI 管线执行（每帧调用一次）。</summary> |

#### `YamaEngine.Rendering.ReSTIRCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ReSTIRDirectIllumination.cs:1098`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 1100 |  |
| `int Height` | 1101 |  |
| `int FrameIndex` | 1102 |  |
| `int InitialSampleCountM` | 1103 |  |
| `int SpatialCandidateCountK` | 1104 |  |
| `int SpatialPropagationRadius` | 1105 |  |
| `int TemporalReuseCountMp` | 1106 |  |
| `float TemporalMinWeight` | 1107 |  |
| `float JacobianCutoff` | 1108 |  |
| `int EnableVisibilityReuse` | 1109 |  |
| `int VisibilityReuseRadius` | 1110 |  |
| `int LightCount` | 1111 |  |
| `int Padding1` | 1112 |  |
| `int Padding2` | 1113 |  |
| `int Padding3` | 1114 |  |

### 源文件 `YamaEngine/Rendering/RenderAbstraction.cs`

该文件 365 行；下列 13 个类型声明。
文件级 using（8）：`System.Diagnostics`, `System.IO`, `System.Numerics`, `YamaEngine.Animation`, `YamaEngine.Assets`, `YamaEngine.Modeling`, `YamaEngine.RHI`, `YamaEngine.Skinning`

#### `YamaEngine.Rendering.IRenderDevice`

- 类别：`public interface`
- 声明位置：`YamaEngine/Rendering/RenderAbstraction.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.IResizableRenderDevice`

- 类别：`public interface`
- 声明位置：`YamaEngine/Rendering/RenderAbstraction.cs:24`
- 继承/泛型尾缀：`: IRenderDevice`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 可调整大小的渲染设备接口。由支持窗口尺寸变化的渲染后端实现 / （如 <see cref="VulkanRenderDevice"/>），<see cref="Runtime.RuntimeGameLoop"/>

#### `YamaEngine.Rendering.IRenderScene`

- 类别：`public interface`
- 声明位置：`YamaEngine/Rendering/RenderAbstraction.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.NullRenderDevice`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderAbstraction.cs:41`
- 继承/泛型尾缀：`: IRenderDevice`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 43 |  |
| `RenderDeviceCapabilities Capabilities` | 44 |  |
| `NullRenderDevice(string name = "Yama Null Render Device")` | 52 |  |
| `FrameStats Render(IRenderScene scene, float deltaTime)` | 57 |  |
| `FrameStats Render(IRenderScene scene, RenderGraph graph, float deltaTime)` | 77 |  |

#### `YamaEngine.Rendering.RenderSceneBuilder`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/RenderAbstraction.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RenderSceneSnapshot FromAssetDatabase(AssetDatabase assets, string sceneName = "Main")` | 98 |  |
| `static RenderSceneSnapshot FromObjects(IEnumerable<SceneObject> objects, string sceneName = "Main")` | 104 |  |

#### `YamaEngine.Rendering.RenderSceneSnapshot`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderAbstraction.cs:259`
- 继承/泛型尾缀：`: IRenderScene`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 261 |  |
| `IReadOnlyList<RenderMesh> Meshes` | 262 |  |
| `IReadOnlyList<RenderCamera> Cameras` | 263 |  |
| `IReadOnlyList<RenderLight> Lights` | 264 |  |
| `IReadOnlyList<RenderSkinnedMesh> SkinnedMeshes` | 265 |  |
| `FrameStats Stats` | 266 |  |

#### `YamaEngine.Rendering.RenderMesh`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderAbstraction.cs:269`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid ObjectId` | 271 |  |
| `string Name` | 272 |  |
| `string MeshAssetPath` | 273 |  |
| `Matrix4x4 WorldMatrix` | 274 |  |
| `RenderMaterial Material` | 275 |  |
| `bool IsVisible` | 276 |  |
| `bool CastShadow` | 277 |  |
| `bool ReceiveShadow` | 278 |  |
| `RHIBuffer? VertexBuffer` | 280 |  |
| `RHIBuffer? IndexBuffer` | 281 |  |
| `int VertexStride` | 282 |  |
| `int VertexCount` | 283 |  |
| `int IndexCount` | 284 |  |

#### `YamaEngine.Rendering.RenderSkinnedMesh`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderAbstraction.cs:290`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 骨骼蒙皮网格渲染数据。包含 EditableMesh 引用、骨骼矩阵与材质。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid ObjectId` | 292 |  |
| `string Name` | 293 |  |
| `string MeshAssetPath` | 294 |  |
| `EditableMesh? Mesh` | 295 |  |
| `Matrix4x4 WorldMatrix` | 296 |  |
| `Matrix4x4[] BoneMatrices` | 297 |  |
| `RenderMaterial Material` | 298 |  |
| `bool IsVisible` | 299 |  |
| `bool CastShadow` | 300 |  |
| `bool ReceiveShadow` | 301 |  |

#### `YamaEngine.Rendering.RenderMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderAbstraction.cs:304`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string AssetPath` | 306 |  |
| `string TextureAssetPath` | 307 |  |
| `Vector3 BaseColor` | 308 |  |
| `float Metallic` | 309 |  |
| `float Roughness` | 310 |  |

#### `YamaEngine.Rendering.RenderCamera`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderAbstraction.cs:313`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid ObjectId` | 315 |  |
| `string Name` | 316 |  |
| `Matrix4x4 WorldMatrix` | 317 |  |
| `float FieldOfView` | 318 |  |
| `float NearClip` | 319 |  |
| `float FarClip` | 320 |  |
| `float AspectRatio` | 321 |  |
| `bool IsMain` | 322 |  |

#### `YamaEngine.Rendering.RenderLight`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderAbstraction.cs:325`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid ObjectId` | 327 |  |
| `string Name` | 328 |  |
| `Matrix4x4 WorldMatrix` | 329 |  |
| `string LightType` | 330 |  |
| `Vector3 Color` | 331 |  |
| `float Intensity` | 332 |  |
| `float Range` | 333 |  |
| `bool CastsShadows` | 334 |  |

#### `YamaEngine.Rendering.RenderDeviceCapabilities`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderAbstraction.cs:337`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Backend` | 339 |  |
| `bool SupportsPbrMaterials` | 340 |  |
| `bool SupportsShadows` | 341 |  |
| `bool SupportsInstancing` | 342 |  |

#### `YamaEngine.Rendering.FrameStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderAbstraction.cs:345`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MeshCount` | 347 |  |
| `int VisibleMeshCount` | 348 |  |
| `int DrawCallCount` | 349 |  |
| `int CameraCount` | 350 |  |
| `int LightCount` | 351 |  |
| `float DeltaTimeSeconds` | 352 |  |
| `float FrameTimeMilliseconds` | 353 |  |
| `int RenderGraphPassCount` | 354 |  |
| `int TransientResourceCount` | 355 |  |
| `int ImportedResourceCount` | 356 |  |
| `long EstimatedRenderGraphMemoryBytes` | 357 |  |
| `int RenderGraphErrorCount` | 358 |  |
| `int VisibilityCandidateCount` | 359 |  |
| `int GpuVisibleDrawCount` | 360 |  |
| `int HzbOccludedCount` | 361 |  |
| `int SparseShadowAtlasAllocatedPages` | 362 |  |
| `int SparseShadowAtlasEvictedPages` | 363 |  |

### 源文件 `YamaEngine/Rendering/RenderGapAudit.cs`

该文件 192 行；下列 3 个类型声明。
文件级 using（1）：`System.Reflection`

#### `YamaEngine.Rendering.GapStatus`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderGapAudit.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>缺陷项状态。</summary>

#### `YamaEngine.Rendering.RenderGapItem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGapAudit.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>单个缺陷/覆盖项。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Category` | 22 |  |
| `string Name` | 23 |  |
| `GapStatus Status` | 24 |  |
| `string Detail` | 25 |  |

#### `YamaEngine.Rendering.RenderGapReport`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGapAudit.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染缺陷评估报告（结构化、可测）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<RenderGapItem> Items` | 31 |  |
| `int FeatureTotal` | 33 |  |
| `int FeatureWired` | 34 |  |
| `int FeaturePartial` | 35 |  |
| `int FeatureGap` | 36 |  |
| `int AlgorithmTotal` | 37 |  |
| `int AlgorithmWired` | 38 |  |
| `int PassTotal` | 39 |  |
| `int PassWired` | 40 |  |
| `double CoverageScore` | 43 | summary>覆盖率 0..1（特性 Wired 全额 + Partial 半额）。</summary> |
| `int GapCount` | 47 |  |
| `string Summary()` | 87 |  |
| `static RenderGapReport Audit(RenderPipelineSettings? settings = null, int width = 1920, int height = 1080)` | 99 | summary> |

### 源文件 `YamaEngine/Rendering/RenderGraph.cs`

该文件 846 行；下列 13 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.RenderGraphResourceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderGraph.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>RenderGraph 资源类型。</summary>

#### `YamaEngine.Rendering.RenderGraphResourceFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderGraph.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.RenderGraphResourceDesc`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraph.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>RenderGraph 资源描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 55 |  |
| `RenderGraphResourceType Type = RenderGraphResourceType.Texture2D` | 56 |  |
| `RHIFormat Format = RHIFormat.R8G8B8A8_UNorm` | 57 |  |
| `int Width = 1` | 58 |  |
| `int Height = 1` | 59 |  |
| `int DepthOrArraySize = 1` | 60 |  |
| `int MipLevels = 1` | 61 |  |
| `int SampleCount = 1` | 62 |  |
| `RenderGraphResourceFlags Flags = RenderGraphResourceFlags.ShaderResource` | 63 |  |
| `ulong BufferSize = 0` | 64 |  |
| `ulong BufferStride = 0` | 65 |  |
| `static RenderGraphResourceDesc Texture2D(string name, RHIFormat format, int width, int height,` | 67 |  |
| `static RenderGraphResourceDesc Texture3D(string name, RHIFormat format, int width, int height, int depth,` | 77 |  |
| `static RenderGraphResourceDesc Buffer(string name, ulong size, ulong stride,` | 87 |  |

#### `YamaEngine.Rendering.RenderGraphResourceHandle`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Rendering/RenderGraph.cs:99`
- 继承/泛型尾缀：`: IEquatable<RenderGraphResourceHandle>`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>RenderGraph 资源句柄 (编译时由 RenderGraph 分配)。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Index` | 101 |  |
| `readonly int Version` | 102 |  |
| `readonly bool IsValid` | 103 |  |
| `RenderGraphResourceHandle(int index, int version)` | 105 |  |
| `static readonly RenderGraphResourceHandle Invalid = new(-1, -1)` | 110 |  |
| `bool Equals(RenderGraphResourceHandle other)` | 112 |  |
| `override bool Equals(object? obj)` | 113 |  |
| `override int GetHashCode()` | 114 |  |
| `static bool operator ==(RenderGraphResourceHandle a, RenderGraphResourceHandle b)` | 115 |  |
| `static bool operator !=(RenderGraphResourceHandle a, RenderGraphResourceHandle b)` | 116 |  |
| `delegate void RenderGraphPassExecuteDelegate(RHICommandList cmdList, RenderGraphContext ctx)` | 120 | summary>Pass 执行委托。</summary> |

#### `YamaEngine.Rendering.RenderGraphPassType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderGraph.cs:123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Pass 类型。</summary>

#### `YamaEngine.Rendering.RenderGraphPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraph.cs:133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>RenderGraph Pass 定义。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 135 |  |
| `RenderGraphPassType PassType` | 136 |  |
| `int Index` | 137 |  |
| `RenderGraphPass(string name, RenderGraphPassType type)` | 144 |  |
| `RenderGraphPass Read(in RenderGraphResourceHandle handle, RenderGraphResourceAccess access = RenderGraphResourceAccess.ShaderRead)` | 151 | summary>读取资源。</summary> |
| `RenderGraphPass Write(in RenderGraphResourceHandle handle, RenderGraphResourceAccess access = RenderGraphResourceAccess.ShaderWrite)` | 158 | summary>写入/创建资源。</summary> |
| `RenderGraphPass SetExecute(RenderGraphPassExecuteDelegate execute)` | 165 | summary>设置执行体。</summary> |
| `RenderGraphPass SetHasSideEffects()` | 172 | summary>标记为副作用 Pass (无输出也要执行, 如 Present)。</summary> |

#### `YamaEngine.Rendering.RenderGraphResourceAccess`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderGraph.cs:180`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>资源访问类型 (决定状态转换目标)。</summary>

#### `YamaEngine.Rendering.CompiledRenderPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraph.cs:195`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>编译后的 Pass 信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RenderGraphPass Pass = null!` | 197 |  |
| `int SortIndex` | 198 |  |
| `List<CompiledRenderPass> Dependencies = new()` | 199 |  |
| `List<RHIResourceBarrier> Barriers = new()` | 200 |  |
| `bool IsCulled` | 201 |  |

#### `YamaEngine.Rendering.RenderGraphResourceLifetime`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraph.cs:205`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>资源生命周期区间。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RenderGraphResourceHandle Handle` | 207 |  |
| `int FirstPass` | 208 |  |
| `int LastPass` | 209 |  |
| `bool IsImported` | 210 |  |
| `bool IsPersistent` | 211 |  |

#### `YamaEngine.Rendering.RenderGraphContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraph.cs:215`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>RenderGraph 执行上下文: 供 Pass 委托查询实际 GPU 资源。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RenderGraphContext(RenderGraph graph, Dictionary<RenderGraphResourceHandle, RHIResource> resources)` | 220 |  |
| `RHITexture GetTexture(in RenderGraphResourceHandle handle)` | 227 | summary>获取资源对应的 RHI 纹理 (若为 Texture)。</summary> |
| `RHIBuffer GetBuffer(in RenderGraphResourceHandle handle)` | 235 | summary>获取资源对应的 RHI 缓冲 (若为 Buffer)。</summary> |
| `RHIResource GetResource(in RenderGraphResourceHandle handle)` | 243 | summary>获取任意 RHI 资源。</summary> |

#### `YamaEngine.Rendering.RenderGraphCompilationResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraph.cs:252`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>编译结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Success` | 254 |  |
| `List<string> Errors = new()` | 255 |  |
| `List<CompiledRenderPass> Passes = new()` | 256 |  |
| `List<RenderGraphResourceLifetime> Lifetimes = new()` | 257 |  |
| `long EstimatedMemoryBytes` | 258 |  |
| `RenderGraphStats Stats` | 261 | summary>编译统计摘要。</summary> |
| `bool IsValid` | 269 | summary>编译是否有效 (无错误)。</summary> |

#### `YamaEngine.Rendering.RenderGraphStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderGraph.cs:273`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染图编译统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TransientResourceCount` | 275 |  |
| `int ImportedResourceCount` | 276 |  |
| `long EstimatedMemoryBytes` | 277 |  |

#### `YamaEngine.Rendering.RenderGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraph.cs:283`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / RenderGraph 主类: 声明式构建一帧的渲染流程, 编译后执行。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 300 |  |
| `int PassCount` | 301 |  |
| `int ResourceCount` | 302 |  |
| `RenderGraph(RHIDevice? device, string name)` | 304 |  |
| `RenderGraph(RHIDevice device) : this(device, "RenderGraph")` | 310 |  |
| `RenderGraph(string name) : this((RHIDevice?)null, name)` | 316 | summary> |
| `void SetBackBuffer(RHITexture backBuffer)` | 319 | summary>绑定交换链的后台缓冲作为渲染目标资源。</summary> |
| `RenderGraphResourceHandle? BackBufferHandle` | 327 |  |
| `RenderGraphResourceHandle CreateResource(in RenderGraphResourceDesc desc)` | 330 | summary>创建瞬态资源 (RenderGraph 管理生命周期)。</summary> |
| `RenderGraphResourceHandle ImportResource(string name, RHIResource resource)` | 341 | summary>导入外部资源 (生命周期由外部管理)。</summary> |
| `RenderGraphPass AddPass(string name, RenderGraphPassType type)` | 381 | summary>添加 Pass。</summary> |
| `void AddPass(RenderGraphPass pass)` | 390 | summary>添加已构造的 Pass。</summary> |
| `void Reset()` | 398 | summary>清空本帧所有 Pass 与资源声明 (每帧重建)。</summary> |
| `RenderGraphCompilationResult Compile()` | 410 | summary>编译 RenderGraph: 拓扑排序 + 资源生命周期分析 + 屏障生成。</summary> |
| `void Execute(RHICommandList cmdList)` | 583 | summary>执行编译后的 RenderGraph。</summary> |
| `static RenderGraph CreateDefaultDeferredGraph(RHIDevice device, int width, int height)` | 752 | summary>创建默认延迟渲染图（绑定物理设备，可执行）。</summary> |
| `static RenderGraph CreateDefaultDeferredGraph(int width, int height)` | 756 | summary>创建默认延迟渲染图（编译专用，不绑定物理设备，仅供分析/测试）。</summary> |
| `void Clear()` | 824 | summary>清空图, 供下一帧复用。</summary> |
| `void Dispose()` | 835 | summary>释放所有分配的瞬态资源。</summary> |

### 源文件 `YamaEngine/Rendering/RenderGraphV2.cs`

该文件 2477 行；下列 34 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `System.Numerics`, `System.Runtime.InteropServices`, `System.Text`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.RG2ResourceType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染图 V2 资源类型。</summary>

#### `YamaEngine.Rendering.RG2ResourceFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:59`
- 继承/泛型尾缀：`: uint`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.RG2PassType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染图 V2 Pass 类型。</summary>

#### `YamaEngine.Rendering.RG2ResourceAccess`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:88`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>资源访问类型，决定屏障转换目标。</summary>

#### `YamaEngine.Rendering.RG2ResourceDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 114 |  |
| `RG2ResourceType Type` | 115 |  |
| `RHIFormat Format` | 116 |  |
| `int Width` | 117 |  |
| `int Height` | 118 |  |
| `int DepthOrArraySize` | 119 |  |
| `int MipLevels` | 120 |  |
| `int SampleCount` | 121 |  |
| `ulong BufferSize` | 122 |  |
| `ulong BufferStride` | 123 |  |
| `RG2ResourceFlags Flags` | 124 |  |
| `static RG2ResourceDesc Texture2D(string name, RHIFormat fmt, int w, int h,` | 126 |  |
| `static RG2ResourceDesc Texture2DMS(string name, RHIFormat fmt, int w, int h, int samples,` | 137 |  |
| `static RG2ResourceDesc Texture3D(string name, RHIFormat fmt, int w, int h, int d,` | 148 |  |
| `static RG2ResourceDesc TextureArray(string name, RHIFormat fmt, int w, int h, int arraySize,` | 159 |  |
| `static RG2ResourceDesc TextureCube(string name, RHIFormat fmt, int size,` | 170 |  |
| `static RG2ResourceDesc Buffer(string name, ulong size, ulong stride,` | 181 |  |
| `readonly ulong EstimateSizeBytes()` | 192 |  |

#### `YamaEngine.Rendering.RG2Handle`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:228`
- 继承/泛型尾缀：`: IEquatable<RG2Handle>`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染图 V2 资源句柄（不可变，版本化）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Index` | 230 |  |
| `readonly int Version` | 231 |  |
| `readonly bool IsValid` | 232 |  |
| `RG2Handle(int index, int version)` | 234 |  |
| `static readonly RG2Handle Invalid = new(-1, -1)` | 241 |  |
| `bool Equals(RG2Handle other)` | 243 |  |
| `override bool Equals(object? obj)` | 244 |  |
| `override int GetHashCode()` | 245 |  |
| `static bool operator ==(RG2Handle a, RG2Handle b)` | 246 |  |
| `static bool operator !=(RG2Handle a, RG2Handle b)` | 247 |  |
| `override string ToString()` | 248 |  |
| `delegate void RG2PassExecuteDelegate(RHICommandList cmdList, RG2ExecutionContext ctx)` | 256 | summary>Pass 执行委托。</summary> |
| `delegate void RG2PassSetupDelegate(RG2PassBuilder builder)` | 259 | summary>Pass setup 委托，在编译期执行，可动态创建资源。</summary> |
| `delegate void RG2PassCompletedDelegate(RG2PassStats stats)` | 262 | summary>Pass 完成回调，用于通知外部。</summary> |

#### `YamaEngine.Rendering.RG2Pass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:265`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染图 V2 Pass。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 267 |  |
| `RG2PassType PassType` | 268 |  |
| `int Index` | 269 |  |
| `int FrameIndex` | 270 |  |
| `bool HasSideEffects` | 280 |  |
| `bool IsCulled` | 281 |  |
| `bool IsAsyncEnabled` | 282 |  |
| `int EstimatedMs` | 283 |  |
| `int Priority` | 284 |  |
| `RG2Pass(string name, RG2PassType type)` | 290 |  |
| `RG2Pass Read(RG2Handle handle, RG2ResourceAccess access = RG2ResourceAccess.PixelShaderResource)` | 296 |  |
| `RG2Pass Write(RG2Handle handle, RG2ResourceAccess access = RG2ResourceAccess.UnorderedAccess)` | 303 |  |
| `RG2Pass ReadWrite(RG2Handle handle,` | 310 |  |
| `RG2Pass SetExecute(RG2PassExecuteDelegate execute)` | 319 |  |
| `RG2Pass SetSetup(RG2PassSetupDelegate setup)` | 325 |  |
| `RG2Pass OnCompleted(RG2PassCompletedDelegate cb)` | 331 |  |
| `RG2Pass SetHasSideEffects()` | 337 |  |
| `RG2Pass EnableAsync()` | 343 |  |
| `RG2Pass SetEstimatedMs(int ms)` | 349 |  |
| `RG2Pass SetPriority(int p)` | 355 |  |
| `bool HasProducers` | 362 | summary>该 Pass 是否产生可以被消费的输出。</summary> |
| `bool HasConsumers` | 365 | summary>该 Pass 是否消费任何输入。</summary> |

#### `YamaEngine.Rendering.RG2ResourceRef`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:370`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly RG2Handle Handle` | 372 |  |
| `readonly RG2ResourceAccess Access` | 373 |  |
| `RG2ResourceRef(RG2Handle handle, RG2ResourceAccess access)` | 375 |  |

#### `YamaEngine.Rendering.RG2PassBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:383`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Pass 构建器，用于 Setup 阶段动态创建资源。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RG2Handle CreateTexture(string name, RHIFormat fmt, int w, int h,` | 394 |  |
| `RG2Handle CreateBuffer(string name, ulong size, ulong stride,` | 402 |  |
| `RG2PassBuilder Read(RG2Handle h, RG2ResourceAccess a = RG2ResourceAccess.PixelShaderResource)` | 410 |  |
| `RG2PassBuilder Write(RG2Handle h, RG2ResourceAccess a = RG2ResourceAccess.UnorderedAccess)` | 416 |  |

#### `YamaEngine.Rendering.RG2AliasGroup`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:428`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>资源别名节点：一组生命周期不重叠的资源共享一块物理内存。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AliasId` | 430 |  |
| `ulong SizeBytes` | 431 |  |
| `ulong AlignedOffset` | 432 |  |
| `readonly List<RG2ResourceEntry> Members = new()` | 433 |  |
| `override string ToString()` | 435 |  |

#### `YamaEngine.Rendering.RG2ResourceEntry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:443`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RG2Handle Handle` | 445 |  |
| `string Name = ""` | 446 |  |
| `RG2ResourceDesc Desc` | 447 |  |
| `ulong SizeBytes` | 448 |  |
| `ulong AlignedOffset` | 449 |  |
| `int FirstPass = int.MaxValue` | 450 |  |
| `int LastPass = int.MinValue` | 451 |  |
| `bool IsImported` | 452 |  |
| `bool IsPersistent` | 453 |  |
| `bool IsHistory` | 454 |  |
| `RG2AliasGroup? AliasGroup` | 455 |  |
| `RHIResource? PhysicalResource` | 456 |  |
| `int HeapIndex = -1` | 457 |  |

#### `YamaEngine.Rendering.RG2LifetimeManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:465`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>资源生命周期管理：跟踪每个资源的 first/last pass，计算别名组。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<RG2AliasGroup> AliasGroups` | 471 |  |
| `IReadOnlyDictionary<RG2Handle, RG2ResourceEntry> Entries` | 472 |  |
| `RG2LifetimeManager(RenderGraphV2 graph)` | 474 |  |
| `void Track(RG2Handle handle, RG2ResourceDesc desc, bool imported, bool persistent, bool history)` | 480 | summary>注册一个资源到生命周期追踪。</summary> |
| `void RecordAccess(RG2Handle handle, int passIndex)` | 498 | summary>记录某 pass 访问了某资源。</summary> |
| `void ComputeAliasGroups()` | 507 | summary>计算资源别名组：基于生命周期不重叠的内存复用。</summary> |
| `RG2ResourceEntry? GetEntry(RG2Handle handle)` | 571 |  |
| `ulong EstimateTotalMemory()` | 577 | summary>估算总显存占用（不含导入资源）。</summary> |

#### `YamaEngine.Rendering.RG2BarrierBatcher`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:597`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>屏障合并：把同一 pass 内或相邻 pass 的同目标屏障合并。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Enqueue(RG2Handle handle, RG2ResourceAccess from, RG2ResourceAccess to)` | 601 |  |
| `List<RG2BarrierRecord> Flush()` | 607 | summary>合并相邻同目标屏障，返回优化后的列表。</summary> |

#### `YamaEngine.Rendering.RG2BarrierRecord`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:645`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly RG2Handle Handle` | 647 |  |
| `readonly RG2ResourceAccess FromState` | 648 |  |
| `readonly RG2ResourceAccess ToState` | 649 |  |
| `RG2BarrierRecord(RG2Handle h, RG2ResourceAccess from, RG2ResourceAccess to)` | 651 |  |
| `override string ToString()` | 656 |  |

#### `YamaEngine.Rendering.RG2AsyncComputeScheduler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:664`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>异步计算队列调度器：把 AsyncCompute pass 分流到异步队列。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<RG2Pass> AsyncPasses` | 671 |  |
| `IReadOnlyList<RG2Pass> GraphicsPasses` | 672 |  |
| `void Classify(IReadOnlyList<RG2Pass> allPasses)` | 675 | summary>分类 pass：AsyncCompute 进异步队列，其他进图形队列。</summary> |
| `void ComputeSyncPoints()` | 696 | summary>计算异步 pass 的同步点：哪些地方需要等待图形队列完成。</summary> |
| `float EstimateOverlapBenefit()` | 724 | summary>估算异步重叠收益（ms）。</summary> |

#### `YamaEngine.Rendering.RG2PassDependencyGraph`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:738`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Pass 依赖图：用于拓扑排序和循环检测。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RG2PassDependencyGraph(List<RG2Pass> passes)` | 745 |  |
| `List<int>? TopologicalSort()` | 787 | summary>Kahn 拓扑排序，返回排序后的 pass 索引。检测到环返回 null。</summary> |
| `void DeadPassElimination()` | 817 | summary>死代码消除：标记没有被消费且无副作用的 pass。</summary> |
| `IReadOnlyList<int> GetConsumers(int passIndex)` | 851 |  |
| `IReadOnlyList<int> GetProducers(int passIndex)` | 852 |  |

#### `YamaEngine.Rendering.RG2CompiledPlan`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:860`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染图编译计划。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<RG2Pass> SortedPasses = new()` | 862 |  |
| `List<RG2AliasGroup> AliasGroups = new()` | 863 |  |
| `List<string> Errors = new()` | 864 |  |
| `List<string> Warnings = new()` | 865 |  |
| `RG2CompileStats Stats` | 866 |  |
| `bool IsValid` | 867 |  |
| `override string ToString()` | 869 |  |

#### `YamaEngine.Rendering.RG2CompileStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:888`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>编译统计信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TotalPassCount` | 890 |  |
| `int CulledPassCount` | 891 |  |
| `int AsyncPassCount` | 892 |  |
| `int TotalBarriers` | 893 |  |
| `ulong EstimatedMemoryBytes` | 894 |  |
| `float EstimatedAsyncOverlapMs` | 895 |  |
| `int AliasGroupCount` | 896 |  |
| `int AliasResourceCount` | 897 |  |
| `int CompileTimeMs` | 898 |  |

#### `YamaEngine.Rendering.RG2PassStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:902`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Pass 执行统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PassName` | 904 |  |
| `long StartTick` | 905 |  |
| `long EndTick` | 906 |  |
| `double ElapsedMs` | 907 |  |
| `int DrawCallCount` | 908 |  |
| `int DispatchCount` | 909 |  |
| `int BarrierCount` | 910 |  |

#### `YamaEngine.Rendering.RG2ExecutionContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:914`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染图执行上下文：Pass 委托通过它访问物理资源。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDevice Device` | 922 |  |
| `RG2Pass? CurrentPass` | 923 |  |
| `RHITexture GetTexture(RG2Handle handle)` | 950 |  |
| `RHIBuffer GetBuffer(RG2Handle handle)` | 957 |  |
| `RHIResource GetResource(RG2Handle handle)` | 964 |  |
| `bool TryGetTexture(RG2Handle handle, out RHITexture? tex)` | 971 |  |
| `RG2ResourceDesc GetDesc(RG2Handle handle)` | 982 |  |

#### `YamaEngine.Rendering.RenderGraphV2`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:996`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：37
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / yama新一代渲染图系统。 / 支持自动资源别名、生命周期管理、异步计算队列、跨 Pass 资源传递。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDevice Device` | 1021 |  |
| `IReadOnlyList<RG2Pass> Passes` | 1022 |  |
| `RG2LifetimeManager Lifetime` | 1023 |  |
| `RG2AsyncComputeScheduler AsyncScheduler` | 1024 |  |
| `int FrameIndex` | 1025 |  |
| `int PassCount` | 1026 |  |
| `int ResourceCount` | 1027 |  |
| `RenderGraphV2(RHIDevice device)` | 1029 |  |
| `RG2Handle CreateTexture(string name, RHIFormat fmt, int w, int h,` | 1041 | summary>创建一个 2D 纹理资源。</summary> |
| `RG2Handle CreateTextureMS(string name, RHIFormat fmt, int w, int h, int samples,` | 1049 | summary>创建一个 2D MSAA 纹理。</summary> |
| `RG2Handle CreateTexture3D(string name, RHIFormat fmt, int w, int h, int d,` | 1057 | summary>创建 3D 纹理。</summary> |
| `RG2Handle CreateTextureArray(string name, RHIFormat fmt, int w, int h, int arraySize,` | 1065 | summary>创建纹理数组。</summary> |
| `RG2Handle CreateTextureCube(string name, RHIFormat fmt, int size,` | 1073 | summary>创建 Cube 纹理。</summary> |
| `RG2Handle CreateBuffer(string name, ulong size, ulong stride,` | 1081 | summary>创建 Buffer 资源。</summary> |
| `RG2Handle ImportTexture(string name, RHITexture texture,` | 1089 | summary>导入外部已存在的纹理。</summary> |
| `RG2Handle ImportBuffer(string name, RHIBuffer buffer,` | 1110 | summary>导入外部 Buffer。</summary> |
| `RG2Handle CreatePersistent(string name, in RG2ResourceDesc desc)` | 1128 | summary>创建一个持久资源（跨帧保留，不参与别名）。</summary> |
| `RG2Handle RegisterHistory(string name, in RG2ResourceDesc desc)` | 1134 | summary>注册历史帧资源（双缓冲，用于 TAA）。</summary> |
| `RG2Handle GetHistory(string name)` | 1143 | summary>获取历史帧资源句柄。</summary> |
| `void SwapHistory(string name)` | 1149 | summary>交换历史帧资源（帧末调用）。</summary> |
| `RG2Handle FindByName(string name)` | 1183 | summary>按名称查找资源。</summary> |
| `RG2ResourceDesc GetDesc(RG2Handle handle)` | 1189 | summary>获取资源描述。</summary> |
| `RG2Pass AddPass(string name, RG2PassType type = RG2PassType.Graphics)` | 1201 | summary>添加一个渲染 Pass。</summary> |
| `RG2Pass AddPassWithSetup(string name, RG2PassType type, RG2PassSetupDelegate setup, RG2PassExecuteDelegate execute)` | 1213 | summary>添加一个带 setup 的 Pass。</summary> |
| `RG2Pass AddRenderPass(string name, RG2PassExecuteDelegate execute)` | 1227 | summary>添加一个简单的图形 Pass。</summary> |
| `RG2Pass AddComputePass(string name, RG2PassExecuteDelegate execute)` | 1233 | summary>添加一个计算 Pass。</summary> |
| `RG2Pass AddAsyncComputePass(string name, RG2PassExecuteDelegate execute)` | 1239 | summary>添加一个异步计算 Pass。</summary> |
| `RG2Pass AddCopyPass(string name, RG2PassExecuteDelegate execute)` | 1245 | summary>添加一个拷贝 Pass。</summary> |
| `RG2CompiledPlan Compile()` | 1255 | summary>编译渲染图：拓扑排序 + 死代码消除 + 别名计算 + 异步调度。</summary> |
| `void Execute(RG2CompiledPlan plan, RHICommandList cmdList)` | 1355 | summary>执行编译后的渲染图。</summary> |
| `string ExportDot()` | 1535 | summary>导出 GraphViz DOT 格式，用于可视化渲染图。</summary> |
| `string ExportJson()` | 1587 | summary>导出 JSON 格式的渲染图描述。</summary> |
| `string DumpSummary()` | 1634 | summary>打印渲染图摘要。</summary> |
| `void BeginFrame()` | 1665 | summary>开始新一帧：重置瞬态资源，保留持久和历史。</summary> |
| `void EndFrame()` | 1684 | summary>结束当前帧。</summary> |
| `void Reset()` | 1691 | summary>重置整个渲染图（清空所有 pass 和瞬态资源）。</summary> |
| `void Dispose()` | 1704 |  |

#### `YamaEngine.Rendering.RG2Builder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:1737`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染图构建器：提供流式 API 构建复杂渲染图。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RG2Builder(RenderGraphV2 graph)` | 1742 |  |
| `RG2Builder BeginPass(string name, RG2PassType type = RG2PassType.Graphics)` | 1747 |  |
| `RG2Builder Read(RG2Handle handle, RG2ResourceAccess access = RG2ResourceAccess.PixelShaderResource)` | 1753 |  |
| `RG2Builder Write(RG2Handle handle, RG2ResourceAccess access = RG2ResourceAccess.UnorderedAccess)` | 1759 |  |
| `RG2Builder Execute(RG2PassExecuteDelegate execute)` | 1765 |  |
| `RG2Builder SideEffects()` | 1771 |  |
| `RG2Builder Async()` | 1777 |  |
| `RG2Builder EndPass()` | 1783 |  |
| `RG2Handle Texture(string name, RHIFormat fmt, int w, int h, int mips = 1)` | 1789 |  |
| `RG2Handle Buffer(string name, ulong size, ulong stride = 0)` | 1794 |  |

#### `YamaEngine.Rendering.RG2DebugView`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:1801`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染图调试视图：用于编辑器中展示渲染图状态。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RG2DebugView(RenderGraphV2 graph)` | 1805 |  |
| `int PassCount` | 1810 |  |
| `int ResourceCount` | 1811 |  |
| `int AliasGroupCount` | 1812 |  |
| `IEnumerable<string> GetPassNames()` | 1814 |  |
| `IEnumerable<string> GetResourceNames()` | 1819 |  |
| `IEnumerable<string> GetAliasGroups()` | 1825 |  |
| `string GetDotGraph()` | 1831 |  |

#### `YamaEngine.Rendering.RG2Profiler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:1838`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染图性能分析器：记录每帧每个 pass 的执行时间。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RG2Profiler(int maxHistoryFrames = 120)` | 1844 |  |
| `void RecordPass(string passName, double elapsedMs)` | 1849 |  |
| `double GetAverageMs(string passName)` | 1861 |  |
| `double GetMaxMs(string passName)` | 1868 |  |
| `double GetTotalAverageMs()` | 1875 |  |
| `IReadOnlyDictionary<string, List<double>> AllTimings` | 1880 |  |
| `void BeginFrame()` | 1882 |  |
| `string GetReport()` | 1887 |  |
| `void Reset()` | 1903 |  |

#### `YamaEngine.Rendering.RG2Validator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:1911`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染图验证器：检查常见错误。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static List<string> Validate(RenderGraphV2 graph)` | 1913 |  |

#### `YamaEngine.Rendering.RG2PassTemplates`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:1963`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>常用渲染图 Pass 模板。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RG2Pass FullScreenPostProcess(RenderGraphV2 graph, string name,` | 1966 | summary>创建一个全屏后处理 Pass。</summary> |
| `static RG2Pass ComputePass(RenderGraphV2 graph, string name,` | 1976 | summary>创建一个计算 Pass。</summary> |
| `static RG2Pass DownsamplePass(RenderGraphV2 graph, string name,` | 1988 | summary>创建一个降采样 Pass。</summary> |
| `static RG2Pass UpsamplePass(RenderGraphV2 graph, string name,` | 1998 | summary>创建一个升采样 Pass。</summary> |
| `static RG2Pass BlitPass(RenderGraphV2 graph, string name,` | 2008 | summary>创建一个 blit/copy Pass。</summary> |
| `static RG2Pass PresentPass(RenderGraphV2 graph, string name,` | 2024 | summary>创建一个Present Pass（输出到屏幕）。</summary> |
| `static RG2Pass GenerateMipsPass(RenderGraphV2 graph, string name, RG2Handle texture)` | 2041 | summary>创建一个 mipmap 生成 Pass。</summary> |
| `static RG2Pass ClearPass(RenderGraphV2 graph, string name,` | 2053 | summary>创建一个 clear Pass。</summary> |
| `static RG2Pass BarrierPass(RenderGraphV2 graph, string name,` | 2066 | summary>创建一个屏障 Pass。</summary> |

#### `YamaEngine.Rendering.RG2AliasHeap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:2081`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>别名堆：管理一块大内存，上面放置多个别名资源。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ulong Size` | 2090 |  |
| `int PlacedCount` | 2091 |  |
| `RG2AliasHeap(RHIDevice device, ulong size, bool isTexture = true)` | 2093 |  |
| `RHITexture PlaceTexture(RG2ResourceDesc desc, ulong offset)` | 2101 |  |
| `RHIBuffer PlaceBuffer(ulong size, ulong stride, ulong offset)` | 2116 |  |
| `void Dispose()` | 2122 |  |

#### `YamaEngine.Rendering.RG2ResourcePool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:2133`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>资源池：缓存常用资源，避免重复创建。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RG2ResourcePool(RHIDevice device)` | 2140 |  |
| `RHITexture GetOrCreateTexture(string key, Func<RHITextureDesc> descFactory)` | 2145 |  |
| `void Release(string key)` | 2159 |  |
| `void Clear()` | 2176 |  |
| `void Dispose()` | 2184 |  |

#### `YamaEngine.Rendering.RG2TimeSlicedExecutor`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:2197`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>时间分片执行器：把超时 Pass 跨帧执行。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float BudgetMs` | 2203 |  |
| `RG2TimeSlicedExecutor(RenderGraphV2 graph)` | 2209 |  |
| `void RegisterSlicedPass(string name, RG2PassExecuteDelegate execute, int totalSteps)` | 2215 | summary>注册一个可分片的 Pass（如 ProbeField 更新、MicroCluster LOD）。</summary> |
| `void Execute(RHICommandList cmd, RG2ExecutionContext ctx, float availableMs)` | 2221 | summary>执行分片 Pass，直到预算耗尽。</summary> |
| `TimeSlicedPass(string name, RG2PassExecuteDelegate execute, int totalSteps)` | 2242 |  |
| `void ExecuteStep(RHICommandList cmd, RG2ExecutionContext ctx)` | 2249 |  |

#### `YamaEngine.Rendering.RG2Blackboard`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:2265`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>跨 Pass 资源传递通道：用于 pass 间传递非纹理数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Set<T>(string key, T value)` | 2270 |  |
| `T? Get<T>(string key)` | 2275 |  |
| `void SetHandle(string key, RG2Handle handle)` | 2282 |  |
| `RG2Handle GetHandle(string key)` | 2287 |  |
| `bool Contains(string key)` | 2292 |  |
| `void Clear()` | 2294 |  |
| `IEnumerable<string> Keys` | 2300 |  |

#### `YamaEngine.Rendering.RG2BlackboardExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:2304`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染图黑板扩展：把黑板绑定到渲染图。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static RG2Blackboard GetBlackboard(this RenderGraphV2 graph)` | 2306 |  |

#### `YamaEngine.Rendering.RG2ExecutionContextExtensions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:2322`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>执行上下文的辅助扩展方法。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void SetRenderTarget(this RG2ExecutionContext ctx, RHICommandList cmd,` | 2325 | summary>设置渲染目标并开始渲染 pass。</summary> |
| `static void SetRenderTargetsMRT(this RG2ExecutionContext ctx, RHICommandList cmd,` | 2341 | summary>设置多个渲染目标（MRT）。</summary> |
| `static void BindPixelShaderResource(this RG2ExecutionContext ctx, RHICommandList cmd,` | 2360 | summary>绑定 SRV 到像素着色器。</summary> |
| `static void BindComputeShaderResource(this RG2ExecutionContext ctx, RHICommandList cmd,` | 2368 | summary>绑定 SRV 到计算着色器。</summary> |
| `static void BindComputeUAV(this RG2ExecutionContext ctx, RHICommandList cmd,` | 2376 | summary>绑定 UAV 到计算着色器。</summary> |

#### `YamaEngine.Rendering.RG2FrameStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:2389`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染图帧统计信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FrameIndex` | 2391 |  |
| `int TotalPassCount` | 2392 |  |
| `int CulledPassCount` | 2393 |  |
| `int AsyncPassCount` | 2394 |  |
| `int TotalBarriers` | 2395 |  |
| `double CompileTimeMs` | 2396 |  |
| `double ExecuteTimeMs` | 2397 |  |
| `double TotalFrameTimeMs` | 2398 |  |
| `ulong EstimatedMemoryBytes` | 2399 |  |
| `float AsyncOverlapMs` | 2400 |  |
| `List<RG2PassStats> PassStats = new()` | 2401 |  |
| `override string ToString()` | 2403 |  |

#### `YamaEngine.Rendering.RG2FrameStatsCollector`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderGraphV2.cs:2412`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染图帧统计收集器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyCollection<RG2FrameStats> History` | 2418 |  |
| `RG2FrameStatsCollector(int maxFrames = 120)` | 2420 |  |
| `void BeginFrame(int frameIndex)` | 2425 |  |
| `void RecordCompile(RG2CompiledPlan plan, double compileMs)` | 2430 |  |
| `void RecordExecute(double executeMs, List<RG2PassStats> passStats)` | 2442 |  |
| `void EndFrame(double totalMs)` | 2449 |  |
| `double GetAverageFrameTime()` | 2459 |  |
| `double GetMaxFrameTime()` | 2465 |  |
| `double GetAverageMemoryMB()` | 2471 |  |

### 源文件 `YamaEngine/Rendering/RenderPipeline.cs`

该文件 424 行；下列 36 个类型声明。
文件级 using（4）：`System.Collections.Concurrent`, `System.Numerics = Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`

#### `YamaEngine.Rendering.RenderPath`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.ShadowQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:10`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.AntiAliasing`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.ReflectionMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:12`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.GlobalIllumination`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.RenderFeatureFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:16`
- 继承/泛型尾缀：`: ulong`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.RenderPipelineSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RenderPath Path = RenderPath.Forward` | 30 |  |
| `ShadowQuality ShadowQuality = ShadowQuality.High` | 31 |  |
| `AntiAliasing AA = AntiAliasing.TAA_Medium` | 32 |  |
| `ReflectionMethod Reflections = ReflectionMethod.SSR` | 33 |  |
| `GlobalIllumination GI = GlobalIllumination.None` | 34 |  |
| `int ShadowAtlasSize = 4096` | 35 |  |
| `bool HDR = true; public bool VSync = true` | 36 |  |
| `bool DynamicResolution = false; public float ResolutionScale = 1.0f` | 37 |  |
| `RenderFeatureFlags FeatureFlags = RenderFeatureFlags.ShadowMaps \|` | 38 |  |

#### `YamaEngine.Rendering.AABB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Numerics.Vector3 Min, Max` | 48 |  |
| `Numerics.Vector3 Center` | 49 |  |
| `Numerics.Vector3 Extents` | 50 |  |
| `float Radius` | 51 |  |
| `float SurfaceArea` | 52 |  |
| `AABB(Numerics.Vector3 min, Numerics.Vector3 max)` | 53 |  |
| `static AABB FromCenterExtents(Numerics.Vector3 c, Numerics.Vector3 e)` | 55 |  |
| `static AABB FromPoints(ReadOnlySpan<Numerics.Vector3> pts)` | 56 |  |
| `Numerics.Vector3 GetPositiveVertex(Numerics.Vector3 n)` | 65 |  |
| `Numerics.Vector3 GetNegativeVertex(Numerics.Vector3 n)` | 67 |  |
| `bool Intersects(AABB o)` | 68 |  |
| `bool Contains(Numerics.Vector3 p)` | 69 |  |
| `AABB Transform(Numerics.Matrix4x4 m)` | 70 |  |
| `Numerics.Vector3[] GetCorners()` | 75 |  |
| `void Expand(float a)` | 78 |  |
| `void Encapsulate(Numerics.Vector3 p)` | 79 |  |
| `void Encapsulate(AABB o)` | 80 |  |

#### `YamaEngine.Rendering.Sphere`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.Plane`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:84`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.Ray`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:85`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.IntersectionResult`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.Frustum`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Plane[] Planes` | 91 |  |
| `static Frustum FromViewProjection(Numerics.Matrix4x4 vp)` | 93 |  |
| `IntersectionResult Intersects(AABB b)` | 106 |  |

#### `YamaEngine.Rendering.ViewData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:124`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Numerics.Matrix4x4 ViewMatrix, ProjectionMatrix, ViewProjectionMatrix, InvViewProjection, PrevViewProjection` | 126 |  |
| `Numerics.Vector3 CameraPosition, CameraDirection` | 127 |  |
| `float NearPlane, FarPlane, FOV, AspectRatio, JitterX, JitterY, DeltaTime, TotalTime` | 128 |  |
| `int FrameCount, RenderWidth, RenderHeight` | 129 |  |
| `Frustum GetFrustum()` | 130 |  |

#### `YamaEngine.Rendering.FrameResourcePool`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:137`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FrameResourcePool(int poolSize = 3)` | 143 |  |
| `void AdvanceFrame()` | 144 |  |
| `void SignalCompletion()` | 145 |  |
| `void Dispose()` | 146 |  |

#### `YamaEngine.Rendering.GPUDrivenCullingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:153`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VisibleInstance`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:155`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.DrawCommand`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:156`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<VisibleInstance> Visible` | 162 |  |
| `IReadOnlyList<DrawCommand> DrawCalls` | 163 |  |
| `int CulledCount` | 164 |  |
| `void Cull(Frustum f, ReadOnlySpan<AABB> bounds, ReadOnlySpan<int> ids)` | 166 |  |

#### `YamaEngine.Rendering.IRenderPass`

- 类别：`public interface`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:182`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.BaseRenderPass`

- 类别：`public abstract class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:184`
- 继承/泛型尾缀：`: IRenderPass`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `abstract string Name` | 186 |  |
| `virtual bool IsEnabled` | 187 |  |
| `abstract void Execute(ViewData view, SceneRenderData scene, FrameResourcePool pool, GPUDrivenCullingSystem culling)` | 188 |  |
| `virtual void Dispose()` | 189 |  |

#### `YamaEngine.Rendering.ShadowMapPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:192`
- 继承/泛型尾缀：`: BaseRenderPass`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 194 |  |
| `int CascadeCount = 4` | 195 |  |
| `int MapSize = 1024` | 196 |  |
| `float[] GetCascadeSplits(float near, float far)` | 198 |  |
| `override void Execute(ViewData view, SceneRenderData scene, FrameResourcePool pool, GPUDrivenCullingSystem culling)` | 211 |  |

#### `YamaEngine.Rendering.SSAOPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:214`
- 继承/泛型尾缀：`: BaseRenderPass`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 216 |  |
| `float Radius = 0.5f, Power = 2f` | 217 |  |
| `int SampleCount = 16` | 218 |  |
| `float[] GenerateKernel()` | 220 |  |
| `override void Execute(ViewData v, SceneRenderData s, FrameResourcePool p, GPUDrivenCullingSystem c)` | 231 |  |

#### `YamaEngine.Rendering.BloomPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:234`
- 继承/泛型尾缀：`: BaseRenderPass`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 236 |  |
| `float Intensity = 1f, Threshold = 1f, SoftThreshold = 0.5f` | 237 |  |
| `int DownsampleCount = 6` | 238 |  |
| `override void Execute(ViewData v, SceneRenderData s, FrameResourcePool p, GPUDrivenCullingSystem c)` | 239 |  |

#### `YamaEngine.Rendering.TonemappingPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:242`
- 继承/泛型尾缀：`: BaseRenderPass`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `override string Name` | 244 |  |
| `float Exposure = 1f, WhitePoint = 11.2f` | 245 |  |
| `static float ACES(float x)` | 246 |  |
| `static float Reinhard(float x)` | 247 |  |
| `override void Execute(ViewData v, SceneRenderData s, FrameResourcePool p, GPUDrivenCullingSystem c)` | 248 |  |

#### `YamaEngine.Rendering.DepthOfFieldPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:251`
- 继承/泛型尾缀：`: BaseRenderPass`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.MotionBlurPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:252`
- 继承/泛型尾缀：`: BaseRenderPass`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.ScreenSpaceReflectionPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:253`
- 继承/泛型尾缀：`: BaseRenderPass`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.GeometryBufferPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:254`
- 继承/泛型尾缀：`: BaseRenderPass`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.MainLightingPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:255`
- 继承/泛型尾缀：`: BaseRenderPass`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.PresentPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:256`
- 继承/泛型尾缀：`: BaseRenderPass`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.SceneRenderData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:262`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AABB[] InstanceBounds = Array.Empty<AABB>()` | 264 |  |
| `int[] InstanceIds = Array.Empty<int>()` | 265 |  |
| `Numerics.Matrix4x4[] InstanceTransforms = Array.Empty<Numerics.Matrix4x4>()` | 266 |  |
| `Sphere[] LightBounds = Array.Empty<Sphere>()` | 267 |  |
| `int VisibleLightCount, TotalLightCount` | 268 |  |

#### `YamaEngine.Rendering.VirtualTextureSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:275`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.Page`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:277`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PageFaults` | 281 |  |
| `VirtualTextureSystem(int pool = 4096, int pageSize = 128)` | 282 |  |
| `Page RequestPage(long addr, int mip, ulong frame)` | 287 |  |

#### `YamaEngine.Rendering.LightManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:312`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int LightCount` | 316 |  |
| `int VisibleLightCount` | 317 |  |
| `IReadOnlyList<LightData> Lights` | 318 |  |
| `IReadOnlyList<LightData> VisibleLights` | 319 |  |
| `int Add(LightData l)` | 321 |  |
| `bool Remove(int i)` | 322 |  |
| `void Update(int i, LightData l)` | 323 |  |
| `void Clear()` | 324 |  |
| `void Cull(Frustum f, ReadOnlySpan<Sphere> bounds)` | 326 |  |
| `void SortByImportance(Numerics.Vector3 camPos)` | 334 |  |

#### `YamaEngine.Rendering.DecalManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:343`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int DecalCount` | 348 |  |
| `int Add(DecalData d)` | 349 |  |
| `bool Remove(int i)` | 350 |  |
| `void Clear()` | 351 |  |
| `void Cull(Frustum f, ReadOnlySpan<AABB> bounds)` | 352 |  |

#### `YamaEngine.Rendering.RenderPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPipeline.cs:365`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RenderPipelineSettings Settings` | 374 |  |
| `ViewData CurrentView` | 375 |  |
| `IReadOnlyList<IRenderPass> Passes` | 376 |  |
| `event Action? OnBeforeRender, OnAfterRender` | 377 |  |
| `RenderPipeline(RenderPipelineSettings? s = null)` | 379 |  |
| `void Render(ViewData view, SceneRenderData scene)` | 401 |  |
| `void Dispose()` | 415 |  |

### 源文件 `YamaEngine/Rendering/RenderPrimitives.cs`

该文件 2096 行；下列 15 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.Assets`, `YamaEngine.Modeling`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.RenderVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderPrimitives.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position;   // offset 0,  12 bytes, semantic: POSITION` | 52 |  |
| `Vector3 Normal;     // offset 12, 12 bytes, semantic: NORMAL` | 53 |  |
| `Vector2 TexCoord;   // offset 24, 8 bytes,  semantic: TEXCOORD` | 54 |  |
| `Vector4 Color;      // offset 32, 16 bytes, semantic: COLOR` | 55 |  |
| `static readonly int SizeInBytes = Marshal.SizeOf<RenderVertex>()` | 57 |  |
| `RenderVertex(Vector3 position, Vector3 normal, Vector2 texCoord, Vector4 color)` | 59 |  |

#### `YamaEngine.Rendering.VertexData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderPrimitives.cs:77`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 79 |  |
| `Vector3 Normal` | 80 |  |
| `Vector2 TexCoord` | 81 |  |
| `Vector4 Color` | 82 |  |
| `static readonly int SizeInBytes = Marshal.SizeOf<VertexData>()` | 84 |  |
| `VertexData(Vector3 position, Vector3 normal, Vector2 texCoord, Vector4 color)` | 86 |  |
| `static implicit operator RenderVertex(VertexData v)` | 95 | summary>隐式转换：VertexData → RenderVertex</summary> |
| `static implicit operator VertexData(RenderVertex v)` | 99 | summary>隐式转换：RenderVertex → VertexData</summary> |

#### `YamaEngine.Rendering.PBRVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderPrimitives.cs:112`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position;    // 12 bytes, semantic: POSITION` | 114 |  |
| `Vector3 Normal;      // 12 bytes, semantic: NORMAL` | 115 |  |
| `Vector2 TexCoord;    // 8 bytes,  semantic: TEXCOORD` | 116 |  |
| `Vector4 Tangent;     // 16 bytes, semantic: TANGENT (xyz=tangent, w=handedness)` | 117 |  |
| `Vector4 Color;       // 16 bytes, semantic: COLOR` | 118 |  |
| `static readonly int SizeInBytes = Marshal.SizeOf<PBRVertex>()` | 120 |  |
| `PBRVertex(Vector3 position, Vector3 normal, Vector2 texCoord, Vector4 tangent, Vector4 color)` | 122 |  |

#### `YamaEngine.Rendering.WorldConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderPrimitives.cs:143`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 World;           // offset 0,   64 bytes` | 145 |  |
| `Matrix4x4 View;            // offset 64,  64 bytes` | 146 |  |
| `Matrix4x4 Projection;      // offset 128, 64 bytes` | 147 |  |
| `Vector3   LightDirection;  // offset 192, 12 bytes — 光照方向（从光源指向场景）` | 148 |  |
| `float     _pad0;           // offset 204, 4 bytes  — 对齐填充` | 149 |  |
| `Vector3   LightColor;      // offset 208, 12 bytes — 方向光颜色` | 150 |  |
| `float     _pad1;           // offset 220, 4 bytes  — 对齐填充` | 151 |  |
| `Vector3   AmbientColor;    // offset 224, 12 bytes — 环境光颜色` | 152 |  |
| `float     Time;            // offset 236, 4 bytes  — 运行时间` | 153 |  |
| `const uint Num32BitValues = 60` | 156 | summary>常量数据大小（dwords），用于 SetGraphicsRoot32BitConstants</summary> |
| `static readonly int SizeInBytes = Marshal.SizeOf<WorldConstants>()` | 159 | summary>常量数据大小（字节）</summary> |

#### `YamaEngine.Rendering.MaterialConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/RenderPrimitives.cs:172`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 AlbedoColor;      // offset 0,   16 bytes` | 174 |  |
| `Vector3 EmissiveColor;    // offset 16,  12 bytes` | 175 |  |
| `float EmissiveIntensity;  // offset 28,  4 bytes` | 176 |  |
| `float Metallic;           // offset 32,  4 bytes` | 177 |  |
| `float Roughness;          // offset 36,  4 bytes` | 178 |  |
| `float NormalScale;        // offset 40,  4 bytes` | 179 |  |
| `float AlphaCutoff;        // offset 44,  4 bytes` | 180 |  |
| `uint TextureFlags;        // offset 48,  4 bytes (bit0=HasAlbedo, bit1=HasNormal, bit2=HasMetallic, bit3=HasRoughness, bit4=HasOcclusion, bit5=HasEmissive)` | 181 |  |
| `uint _pad0;               // offset 52,  4 bytes` | 182 |  |
| `uint _pad1;               // offset 56,  4 bytes` | 183 |  |
| `uint _pad2;               // offset 60,  4 bytes` | 184 |  |
| `const uint Num32BitValues = 16` | 187 | summary>常量数据大小（dwords），用于 SetGraphicsRoot32BitConstants</summary> |
| `static readonly int SizeInBytes = Marshal.SizeOf<MaterialConstants>()` | 190 | summary>常量数据大小（字节）</summary> |

#### `YamaEngine.Rendering.MeshRenderResource`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPrimitives.cs:201`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 上传到 GPU 的网格资源。包含顶点缓冲、索引缓冲和索引计数。 / 通过 RHIDevice.CreateCommittedBuffer 创建，初始数据随创建一并上传。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer VertexBuffer` | 204 | summary>GPU 顶点缓冲区</summary> |
| `RHIBuffer IndexBuffer` | 207 | summary>GPU 索引缓冲区</summary> |
| `uint IndexCount` | 210 | summary>索引数量</summary> |
| `int VertexCount` | 213 | summary>顶点数量</summary> |
| `uint VertexStride` | 216 | summary>顶点步幅（字节）</summary> |
| `uint IndexBufferSizeBytes` | 219 | summary>索引缓冲大小（字节）</summary> |
| `uint VertexBufferSizeBytes` | 222 | summary>顶点缓冲大小（字节）</summary> |
| `MeshRenderResource(RHIDevice device, RenderVertex[] vertices, uint[] indices, string name = "")` | 231 | summary> |
| `static MeshRenderResource FromProceduralMesh(` | 277 | summary> |
| `void Dispose()` | 292 |  |

#### `YamaEngine.Rendering.MeshGpuResource`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPrimitives.cs:308`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 简化版 GPU 网格资源。 / 从 CPU 顶点/索引数组创建 GPU 缓冲，调用 RHIDevice.CreateCommittedBuffer + UploadToBuffer。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer VertexBuffer` | 311 | summary>GPU 顶点缓冲</summary> |
| `RHIBuffer IndexBuffer` | 314 | summary>GPU 索引缓冲</summary> |
| `uint IndexCount` | 317 | summary>索引数量</summary> |
| `uint VertexStride` | 320 | summary>顶点步幅（字节）</summary> |
| `uint VertexBufferSize` | 323 | summary>顶点缓冲大小（字节）</summary> |
| `uint IndexBufferSize` | 326 | summary>索引缓冲大小（字节）</summary> |
| `int VertexCount` | 329 | summary>顶点数量</summary> |
| `string Name` | 332 | summary>资源名称</summary> |
| `MeshGpuResource(RHIDevice device, RenderVertex[] vertices, uint[] indices, string name = "")` | 340 | summary> |
| `MeshGpuResource(RHIDevice device, VertexData[] vertices, uint[] indices, string name = "")` | 381 | summary> |
| `static MeshGpuResource FromProceduralMesh(` | 389 | summary> |
| `void Dispose()` | 414 |  |

#### `YamaEngine.Rendering.ShaderCompileResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPrimitives.cs:433`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 编译后的着色器字节码封装。 / 持有顶点着色器和像素着色器的 RHIShaderBytecode。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIShaderBytecode VertexShader` | 436 | summary>顶点着色器字节码</summary> |
| `RHIShaderBytecode PixelShader` | 439 | summary>像素着色器字节码</summary> |
| `bool HasVertexShader` | 442 | summary>顶点着色器是否有效</summary> |
| `bool HasPixelShader` | 445 | summary>像素着色器是否有效</summary> |
| `bool IsValid` | 448 | summary>是否所有着色器均有效</summary> |
| `ShaderCompileResult(RHIShaderBytecode vs, RHIShaderBytecode ps)` | 450 |  |
| `static ShaderCompileResult CompileBuiltin(RHIDevice device, bool debug = false)` | 459 | summary> |

#### `YamaEngine.Rendering.PipelineStateCache`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPrimitives.cs:476`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 管线状态对象缓存。持有 RootSignature 和 PipelineState。 / 输入布局：Position/Normal/TexCoord/Color（48 字节步幅）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIRootSignature RootSignature` | 479 | summary>根签名（Root Constants: 60 dwords at b0, AllowInputAssembler）</summary> |
| `RHIPipelineState PipelineState` | 482 | summary>图形管线状态对象</summary> |
| `PipelineStateCache(RHIDevice device, ShaderCompileResult shaders)` | 489 | summary> |
| `void Dispose()` | 545 |  |

#### `YamaEngine.Rendering.GpuConstantBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPrimitives.cs:562`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / GPU 常量缓冲：承载 WorldConstants 数据（World/View/Proj 矩阵 + 光照 + 时间）。 / 在 Upload 堆上分配，CPU 可直接写入，GPU 读取。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer Buffer` | 565 | summary>GPU 缓冲区（Upload 堆）</summary> |
| `uint DataSize` | 568 | summary>实际数据大小（字节）</summary> |
| `uint BufferSize` | 571 | summary>缓冲区大小（字节，256 字节对齐）</summary> |
| `WorldConstants Constants` | 574 | summary>当前常量数据（CPU 侧副本）</summary> |
| `GpuConstantBuffer(RHIDevice device, string name = "GpuConstantBuffer")` | 582 | summary> |
| `void Set(in WorldConstants constants)` | 606 | summary>更新全部常量并上传到 GPU</summary> |
| `void SetWorldMatrix(Matrix4x4 world)` | 613 | summary>更新 World 矩阵并上传</summary> |
| `void SetViewProjection(Matrix4x4 view, Matrix4x4 projection)` | 621 | summary>更新 View + Projection 矩阵并上传</summary> |
| `void SetLighting(Vector3 lightDir, Vector3 lightColor, Vector3 ambient)` | 630 | summary>更新光照参数并上传</summary> |
| `void SetTime(float time)` | 640 | summary>更新时间并上传</summary> |
| `RHIDescriptorHandle CreateCBV()` | 648 | summary>创建 CBV 描述符（用于 Root Descriptor Table 绑定）</summary> |
| `void Dispose()` | 659 |  |

#### `YamaEngine.Rendering.PipelineStateObject`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPrimitives.cs:678`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 管线状态对象封装。持有 RootSignature 和 GraphicsPipelineState。 / 提供标准输入布局（Position/Normal/TexCoord/Color，48 字节步幅），

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIRootSignature RootSignature` | 681 | summary>根签名</summary> |
| `RHIPipelineState PipelineState` | 684 | summary>图形管线状态对象</summary> |
| `static readonly RHIInputElement[] DefaultInputLayout = new RHIInputElement[]` | 687 | summary>输入布局（Position/Normal/TexCoord/Color，48 字节步幅）</summary> |
| `static readonly RHIInputElement[] PBRInputLayout = new RHIInputElement[]` | 696 | summary>PBR 输入布局（Position/Normal/TexCoord/Tangent/Color，64 字节步幅）</summary> |
| `PipelineStateObject(` | 708 | summary> |
| `PipelineStateObject(RHIDevice device, ShaderCompileResult shaders, string name = "DefaultPSO")` | 767 | summary> |
| `static PipelineStateObject CreateWireframe(` | 775 | summary> |
| `static PipelineStateObject CreatePBR(` | 800 | summary> |
| `void Dispose()` | 1008 |  |

#### `YamaEngine.Rendering.ConstantBuffer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPrimitives.cs:1025`
- 继承/泛型尾缀：`<T> : IDisposable where T : struct`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 通用常量缓冲封装。创建 Upload 堆缓冲区并支持更新数据。 / 注意：SceneRenderer 使用 Root Constants 而非此常量缓冲，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer Buffer` | 1028 | summary>GPU 缓冲区</summary> |
| `uint DataSize` | 1031 | summary>数据大小（字节）</summary> |
| `uint BufferSize` | 1034 | summary>缓冲区大小（字节，256 字节对齐，D3D12 CBV 要求）</summary> |
| `ConstantBuffer(RHIDevice device, string name = "")` | 1041 | summary> |
| `void Update(in T data)` | 1062 | summary> |
| `RHIDescriptorHandle CreateCBV()` | 1070 | summary> |
| `void Dispose()` | 1075 |  |

#### `YamaEngine.Rendering.RenderItem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPrimitives.cs:1088`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 可渲染项。包含网格资源、世界变换矩阵和材质颜色。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MeshRenderResource Mesh` | 1091 | summary>网格资源（顶点+索引缓冲）</summary> |
| `Matrix4x4 WorldMatrix` | 1094 | summary>世界变换矩阵</summary> |
| `Vector4 MaterialColor` | 1097 | summary>材质基础颜色（乘到顶点颜色上）</summary> |
| `MaterialAsset? Material` | 1100 | summary>材质资产（带纹理的 PBR 材质，可选）</summary> |
| `bool Visible` | 1103 | summary>是否可见</summary> |
| `string Name` | 1106 | summary>调试名称</summary> |
| `RenderItem(MeshRenderResource mesh, string name = "")` | 1108 |  |
| `RenderItem(MeshRenderResource mesh, Vector3 position, Vector3 scale, Vector4 color, string name = "")` | 1117 | summary> |
| `RenderItem(MeshGpuResource mesh, Vector3 position, Vector3 scale, Vector4 color, string name = "")` | 1127 | summary> |
| `RenderItem(MeshGpuResource mesh, Vector3 position, Vector3 scale, MaterialAsset material, string name = "")` | 1139 | summary> |

#### `YamaEngine.Rendering.SceneRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPrimitives.cs:1173`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 场景渲染器。管理深度缓冲、PSO、根签名和渲染项列表， / 执行完整的帧渲染流程：BeginFrame → Clear → RenderScene → EndFrame → Present。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 LightDirection` | 1192 | summary>方向光方向（从光源指向场景）</summary> |
| `Vector3 LightColor` | 1195 | summary>方向光颜色</summary> |
| `Vector3 AmbientColor` | 1198 | summary>环境光颜色</summary> |
| `Vector4 ClearColor` | 1202 | summary>背景清屏颜色</summary> |
| `bool IsInitialized` | 1213 | summary>是否已初始化</summary> |
| `int RenderItemCount` | 1216 | summary>渲染项数量</summary> |
| `SceneRenderer(` | 1226 | summary> |
| `void Initialize(bool debugShaders = false)` | 1248 | summary> |
| `void OnResize(int width, int height)` | 1304 | summary> |
| `void AddRenderItem(RenderItem item)` | 1321 | summary>添加渲染项</summary> |
| `void ClearRenderItems()` | 1328 | summary>清空渲染项列表</summary> |
| `bool RemoveRenderItemByName(string name)` | 1334 | summary>按名称移除渲染项（匹配首个）。</summary> |
| `void ClearRenderItemsExceptDefault()` | 1351 | summary> |
| `IReadOnlyList<RenderItem> GetRenderItems()` | 1365 | summary>获取渲染项列表（只读）</summary> |
| `void RenderFrame(in Matrix4x4 view, in Matrix4x4 projection, float time, bool vsync)` | 1378 | summary> |
| `void Dispose()` | 1494 |  |

#### `YamaEngine.Rendering.SimpleSceneRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/RenderPrimitives.cs:1530`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 简化版核心渲染器。 / 提供完整的 D3D12 渲染管线：编译着色器 → 创建PSO → 创建深度模板 → 上传网格 → 渲染。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 LightDirection` | 1553 | summary>方向光方向（从光源指向场景）</summary> |
| `Vector3 LightColor` | 1556 | summary>方向光颜色</summary> |
| `Vector3 AmbientColor` | 1559 | summary>环境光颜色</summary> |
| `Vector4 ClearColor` | 1562 | summary>清屏颜色</summary> |
| `bool IsInitialized` | 1573 | summary>是否已初始化</summary> |
| `int RenderItemCount` | 1576 | summary>渲染项数量</summary> |
| `IReadOnlyList<RenderItem> GetRenderItems()` | 1579 | summary>获取当前渲染项列表（只读）。</summary> |
| `void ClearRenderItemsExceptDefault()` | 1582 | summary>清除所有非默认的渲染项，保留默认测试网格（TestCube、GroundPlane）。</summary> |
| `SimpleSceneRenderer(` | 1599 |  |
| `void Init(bool debugShaders = false, RHIFormat[]? rtvFormats = null)` | 1623 | summary> |
| `void OnResize(int width, int height)` | 1696 | summary>窗口 resize 时重建深度模板</summary> |
| `void AddMesh(ProceduralMesh mesh, Vector3 position, Vector3 scale, Vector4 color, string name = "")` | 1716 | summary> |
| `void AddMesh(MeshGpuResource gpuMesh, Vector3 position, Vector3 scale, Vector4 color, string name = "")` | 1726 | summary>添加自定义 MeshGpuResource 渲染项</summary> |
| `void AddMesh(MeshRenderResource mesh, Vector3 position, Vector3 scale, Vector4 color, string name = "")` | 1734 | summary>添加 MeshRenderResource 渲染项</summary> |
| `void AddMesh(RenderItem item)` | 1742 | summary>添加 RenderItem</summary> |
| `MeshGpuResource UploadMesh(string meshPath, EditableMesh mesh)` | 1759 | summary> |
| `void RenderToTexture(` | 1829 | summary> |
| `void Render(in Matrix4x4 view, in Matrix4x4 projection, float time, bool vsync)` | 1940 | summary> |
| `void Dispose()` | 2084 |  |

### 源文件 `YamaEngine/Rendering/SVGFDenoiser.cs`

该文件 722 行；下列 7 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.SVGFConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SVGFDenoiser.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SVGF 降噪器配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int IterationCount = 3` | 33 | summary>Atrous 小波滤波迭代次数（每级一次）。</summary> |
| `int[] AtrousStepSizes =` | 35 | summary>各向异性小波步长序列（像素）。</summary> |
| `float ClampSigma = 2.5f` | 37 | summary>Clamping sigma（用于历史帧颜色裁剪，防止鬼影）。</summary> |
| `float TemporalAlpha = 0.1f` | 39 | summary>时域累积基础混合系数 alpha。</summary> |
| `float DisocclusionDepthThreshold = 0.1f` | 41 | summary>Disocclusion 检测深度阈值（线性空间）。</summary> |
| `float DisocclusionNormalThreshold = 0.9f` | 43 | summary>Disocclusion 检测法线阈值（点乘）。</summary> |
| `float VarianceEmaAlpha = 0.2f` | 45 | summary>方差估计的指数衰减系数。</summary> |
| `int MaxKernelRadius = 7` | 47 | summary>最大方差核半径。</summary> |
| `int MinKernelRadius = 2` | 49 | summary>最小方差核半径。</summary> |
| `bool EnableAtrousWavelet = true` | 51 | summary>启用 Atrous 小波滤波（禁用则退化为简单均值滤波）。</summary> |
| `bool EnableVarianceAdaptiveKernel = true` | 53 | summary>启用方差自适应核。</summary> |
| `int ColorSpaceMode = 1` | 55 | summary>颜色空间: 0=RGB, 1=YCoCg。</summary> |

#### `YamaEngine.Rendering.DenoisePixelData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SVGFDenoiser.cs:61`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>单像素的降噪中间数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 NoisyColor` | 64 | summary>原始噪声颜色（光线追踪输出）。</summary> |
| `Vector3 FilteredColor` | 66 | summary>滤波后的颜色。</summary> |
| `Vector3 HistoryColor` | 68 | summary>上一帧历史颜色（经过运动矢量回溯）。</summary> |
| `Vector3 Variance` | 70 | summary>当前帧的方差（E[x^2] - E[x]^2）。</summary> |
| `Vector3 AccumulatedVariance` | 72 | summary>累积方差（时域EMA）。</summary> |
| `float SampleCount` | 74 | summary>当前像素的有效样本数（时域累积）。</summary> |
| `bool IsDisoccluded` | 76 | summary>是否被 Disocclusion（历史不可信）。</summary> |
| `Vector2 MotionVector` | 78 | summary>运动矢量。</summary> |
| `float LinearDepth` | 80 | summary>线性深度。</summary> |
| `Vector3 Normal` | 82 | summary>世界空间法线。</summary> |

#### `YamaEngine.Rendering.AtrousWaveletFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SVGFDenoiser.cs:93`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>各向异性 Atrous 小波滤波器。</summary> / remarks> / 基于双线性小波变换的边缘保持滤波。使用 3x3 核在指定步长处对图像进行分解和重建。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AtrousWaveletFilter(SVGFConfig config)` | 112 |  |
| `void Filter(` | 127 | summary>对整帧执行单次 Atrous 小波滤波（指定步长）。</summary> |
| `Vector3[] MultiLevelFilter(` | 227 | summary>执行多级 Atrous 分解滤波。</summary> |

#### `YamaEngine.Rendering.TemporalAccumulation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SVGFDenoiser.cs:264`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>时域累积器，将历史帧与当前帧混合以降低方差。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TemporalAccumulation(SVGFConfig config)` | 276 |  |
| `(Vector3[] accumulatedColor, Vector3[] variance) Accumulate(` | 292 | summary>执行时域累积: 重投影历史帧 + 与当前帧混合。</summary> |
| `void ResetHistory()` | 480 | summary>重置历史（场景切换时调用）。</summary> |

#### `YamaEngine.Rendering.VarianceGuidedFiltering`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SVGFDenoiser.cs:494`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>方差导向滤波器: 根据每个像素的局部方差自适应调整滤波强度。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VarianceGuidedFiltering(SVGFConfig config)` | 498 |  |
| `Vector3[] Filter(` | 515 | summary>执行方差导向的空间滤波。</summary> |

#### `YamaEngine.Rendering.SVGFPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SVGFDenoiser.cs:613`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SVGF 完整降噪管线。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SVGFPipeline(SVGFConfig config)` | 622 |  |
| `Vector3[] Denoise(` | 638 | summary>执行完整 SVGF 降噪管线。</summary> |
| `void Reset()` | 685 | summary>重置降噪器状态（场景切换时调用）。</summary> |

#### `YamaEngine.Rendering.SVGFCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SVGFDenoiser.cs:704`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 706 |  |
| `int Height` | 707 |  |
| `int IterationCount` | 708 |  |
| `int AtrousStep0` | 709 |  |
| `int AtrousStep1` | 710 |  |
| `int AtrousStep2` | 711 |  |
| `float ClampSigma` | 712 |  |
| `float TemporalAlpha` | 713 |  |
| `float DisocclusionDepthThreshold` | 714 |  |
| `float DisocclusionNormalThreshold` | 715 |  |
| `float VarianceEmaAlpha` | 716 |  |
| `int MaxKernelRadius` | 717 |  |
| `int MinKernelRadius` | 718 |  |
| `int ColorSpaceMode` | 719 |  |
| `int Padding` | 720 |  |

### 源文件 `YamaEngine/Rendering/SceneRendererIntegrationTypes.cs`

该文件 158 行；下列 7 个类型声明。
文件级 using（3）：`System.Collections.Generic`, `System.Numerics`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.SceneViewInfo`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SceneRendererIntegrationTypes.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 场景视图信息: 包含视图/投影矩阵、视锥与相机位置, 用于剔除阶段。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewMatrix` | 39 | summary>视图矩阵。</summary> |
| `Matrix4x4 ProjectionMatrix` | 41 | summary>投影矩阵。</summary> |
| `ViewFrustum ViewFrustum` | 43 | summary>视锥 (用于视锥剔除)。</summary> |
| `Vector3 CameraPosition` | 45 | summary>相机位置 (用于 LOD 距离选择)。</summary> |

#### `YamaEngine.Rendering.ViewFrustum`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SceneRendererIntegrationTypes.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 视锥体 (最小结构体)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 54 | summary>相机位置。</summary> |
| `Vector3 Direction` | 56 | summary>视锥朝向。</summary> |
| `float Near` | 58 | summary>近裁剪面距离。</summary> |
| `float Far` | 60 | summary>远裁剪面距离。</summary> |
| `float VerticalFov` | 62 | summary>垂直视野(弧度)。</summary> |

#### `YamaEngine.Rendering.SceneCullResult`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SceneRendererIntegrationTypes.cs:68`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 剔除结果 (RegisterCullProvider 的 cullResult 形参)。由可见性系统填充。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IList<uint> VisiblePrimitives` | 73 | summary>可见图元 ID 列表。</summary> |
| `int Count` | 76 | summary>可见图元数量。</summary> |

#### `YamaEngine.Rendering.SceneRenderView`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SceneRendererIntegrationTypes.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 渲染视图: 描述一次绘制所需的视图/投影矩阵与 GBuffer 深度资源。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewMatrix` | 86 | summary>视图矩阵。</summary> |
| `Matrix4x4 ProjectionMatrix` | 88 | summary>投影矩阵。</summary> |
| `GeometryBufferResources? GeometryBufferResources` | 90 | summary>几何缓冲资源组。</summary> |
| `RHIResource? DepthBuffer` | 92 | summary>深度缓冲。</summary> |

#### `YamaEngine.Rendering.SceneStreamingRequest`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SceneRendererIntegrationTypes.cs:99`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / LOD 资源流式加载 / 卸载请求。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long ClusterOffset` | 102 | summary>目标簇偏移。</summary> |
| `long RegionOffset` | 104 | summary>目标区域偏移。</summary> |
| `string Key = string.Empty` | 106 | summary>资源键名。</summary> |
| `bool ShouldLoad = true` | 108 | summary>是否请求加载 (false 表示卸载)。</summary> |

#### `YamaEngine.Rendering.RenderPrimitive`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SceneRendererIntegrationTypes.cs:115`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 场景渲染图元 (供事件/回调传递的最小表示)。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PrimitiveId` | 118 | summary>图元 ID。</summary> |
| `bool ProbeFieldAffected` | 120 | summary>是否为全局光照 (ProbeField) 关注的图元。</summary> |

#### `YamaEngine.Rendering.SceneResourceManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SceneRendererIntegrationTypes.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 管理外部子系统注册到场景的 GPU 缓冲 / 纹理。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void RegisterExternalBuffer(string name, RHIResource resource)` | 133 | summary>注册外部缓冲。</summary> |
| `void RegisterExternalTexture(string name, RHITexture texture)` | 140 | summary>注册外部纹理。</summary> |
| `bool TryGetBuffer(string name, out RHIResource resource)` | 147 | summary>尝试获取已注册的外部缓冲。</summary> |
| `bool TryGetTexture(string name, out RHITexture texture)` | 153 | summary>尝试获取已注册的外部纹理。</summary> |

### 源文件 `YamaEngine/Rendering/SceneRendererReal.cs`

该文件 1525 行；下列 2 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.Modeling`, `YamaEngine.Particles`, `YamaEngine.RHI`, `YamaEngine.VFX`

#### `YamaEngine.Rendering.MeshGPUResources`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SceneRendererReal.cs:44`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 已上传到 GPU 的网格资源缓存。 / 包含顶点缓冲区、索引缓冲区及其尺寸信息。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer VertexBuffer = null!` | 47 | summary>顶点缓冲区 (Default 堆)</summary> |
| `RHIBuffer IndexBuffer = null!` | 49 | summary>索引缓冲区 (Default 堆)</summary> |
| `int VertexCount` | 51 | summary>顶点数量</summary> |
| `int IndexCount` | 53 | summary>索引数量 (面数 * 3)</summary> |
| `ulong VertexBufferSizeInBytes` | 55 | summary>顶点缓冲区字节数</summary> |
| `ulong IndexBufferSizeInBytes` | 57 | summary>索引缓冲区字节数</summary> |
| `void Dispose()` | 59 |  |

#### `YamaEngine.Rendering.SceneRendererReal`

- 类别：`public class`
- 声明位置：`YamaEngine/Rendering/SceneRendererReal.cs:76`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：30
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 真实场景渲染器: 通过 RHI API 录制 GPU 绘制命令，将 3D 网格渲染到渲染目标。 / 替代 NullRenderDevice 中仅统计 mesh 数量不发出任何 GPU 命令的 stub 行为。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FlowVFXParticleSimulationReal? ActiveParticleSimulation` | 141 | summary> |
| `void SetParticleRenderer(ParticleRenderer renderer)` | 146 | summary> |
| `void SetParticleBridge(FlowVFXRenderBridge bridge)` | 154 | summary> |
| `SceneRendererReal(RHIDevice device)` | 182 | summary>创建真实场景渲染器。</summary> |
| `SceneRendererReal(RHIDevice device, RenderGraph graph) : this(device)` | 188 |  |
| `RenderGraph? RenderGraph` | 194 |  |
| `void SetViewport(float width, float height)` | 197 | summary>设置视口尺寸 (像素)。</summary> |
| `string SceneName` | 211 | summary>当前场景名称。</summary> |
| `SceneResourceManager ResourceManager` | 214 | summary>场景资源管理器: 管理外部子系统注册的 GPU 缓冲 / 纹理。</summary> |
| `event Action? OnSceneBeginFrame` | 218 | summary>场景帧开始时触发 (MicroCluster / ProbeField 用于 BeginFrame)。</summary> |
| `event Action? OnSceneEndFrame` | 220 | summary>场景帧结束时触发 (MicroCluster / ProbeField 用于 EndFrame)。</summary> |
| `event Action<int, Matrix4x4>? OnPrimitiveTransformChanged` | 224 | summary>场景图元移动 / 变换变化时触发。</summary> |
| `event Action<RenderPrimitive>? OnPrimitiveAdded` | 226 | summary>场景图元被添加时触发。</summary> |
| `event Action<int>? OnPrimitiveRemoved` | 228 | summary>场景图元被移除时触发。</summary> |
| `void RegisterCullProvider(string name, CullProviderDelegate provider)` | 236 | summary>注册剔除提供商 (视锥剔除 / 遮挡剔除阶段调用)。</summary> |
| `void RegisterRenderProvider(string name, RenderProviderDelegate provider)` | 243 | summary>注册渲染提供商 (在对应渲染通道执行时调用)。</summary> |
| `void RegisterStreamingHandler(string name, StreamingHandlerDelegate handler)` | 250 | summary>注册流式加载处理器 (LOD 资源的流式加载 / 卸载)。</summary> |
| `void NotifySceneBeginFrame()` | 257 | summary>触发场景帧开始事件。</summary> |
| `void NotifySceneEndFrame()` | 260 | summary>触发场景帧结束事件。</summary> |
| `void SetTextureManager(TextureManager texManager)` | 263 | summary>设置纹理管理器（由 EditorViewport 在创建时调用）。</summary> |
| `void SetPostProcessSystem(PostProcessSystem? postProcess)` | 269 | summary>设置后处理系统（由 EditorViewport 在创建时调用）。</summary> |
| `void Dispose()` | 301 | summary>释放所有 GPU 资源。</summary> |
| `void EnsureDefaultTexture()` | 600 | summary> |
| `void UploadMesh(string meshPath, EditableMesh mesh)` | 837 | summary> |
| `void UploadSkinnedMesh(string meshPath, EditableMesh mesh)` | 850 | summary> |
| `void RenderScene(RHICommandList cmd, IRenderScene scene, in CameraData camera, float dt)` | 976 | summary> |
| `void RenderScene(RHICommandList cmd, IRenderScene scene, in CameraData camera, float dt, RHIDescriptorHandle outputRTV)` | 990 | summary> |
| `void RenderSkinnedMesh(RHICommandList cmd, EditableMesh mesh,` | 1247 | summary> |
| `void RenderGrid(RHICommandList cmd, in CameraData camera, float gridSize, int gridDivisions)` | 1329 | summary> |
| `void RenderLines(RHICommandList cmd, Vector3[] positions, Vector4[] colors, in CameraData camera)` | 1399 | summary> |

### 源文件 `YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs`

该文件 1034 行；下列 13 个类型声明。
文件级 using（7）：`System`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.Core`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.AOAlgorithm`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs:40`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>AO 算法类型。</summary>

#### `YamaEngine.Rendering.AOQualityPreset`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>AO 质量预设。</summary>

#### `YamaEngine.Rendering.AOBlurMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>AO 模糊模式。</summary>

#### `YamaEngine.Rendering.SSAOConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSAO/GTAO 配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `AOAlgorithm Algorithm = AOAlgorithm.GTAO` | 82 | summary>AO 算法。</summary> |
| `AOQualityPreset Quality = AOQualityPreset.High` | 85 | summary>质量预设。</summary> |
| `float Radius = 0.5f` | 88 | summary>AO 半径（世界空间）。</summary> |
| `float Intensity = 1.0f` | 91 | summary>AO 强度（0~3，1=标准）。</summary> |
| `float DepthBias = 0.02f` | 94 | summary>深度偏置（避免自遮挡）。</summary> |
| `float NormalBias = 0.05f` | 97 | summary>法线偏置。</summary> |
| `int SampleCount = 32` | 100 | summary>采样数量。</summary> |
| `int GTAO_SliceCount = 3` | 103 | summary>GTAO 切片数量（方向数）。</summary> |
| `int GTAO_StepsPerSlice = 8` | 106 | summary>GTAO 每个切片的步进数。</summary> |
| `bool HalfResolution = true` | 109 | summary>是否半分辨率计算。</summary> |
| `AOBlurMode BlurMode = AOBlurMode.Bilateral` | 112 | summary>模糊模式。</summary> |
| `int BlurRadius = 4` | 115 | summary>模糊半径（像素）。</summary> |
| `bool EnableTemporalFilter = true` | 118 | summary>是否启用时域滤波。</summary> |
| `float TemporalAlpha = 0.92f` | 121 | summary>时域衰减因子（0.9~0.99）。</summary> |
| `float TemporalNeighborhoodClamp = 2.5f` | 124 | summary>最近深度检测阈值。</summary> |
| `float FadeDistanceStart = 30.0f` | 127 | summary>远距离衰减。</summary> |
| `float FadeDistanceEnd = 80.0f` | 130 | summary>完全淡出距离。</summary> |
| `float MinOcclusion = 0.0f` | 133 | summary>最小 AO 值（防止全黑）。</summary> |
| `float MaxOcclusion = 1.0f` | 136 | summary>最大 AO 值（防止过暗）。</summary> |
| `bool EnableDebugDraw = false` | 139 | summary>启用 Debug 可视化。</summary> |
| `void ApplyPreset(AOQualityPreset preset)` | 142 | summary>根据质量预设设置参数。</summary> |
| `SSAOConfig Clone()` | 188 | summary>复制配置。</summary> |
| `static SSAOConfig Default` | 190 |  |
| `static SSAOConfig GTAO_Default` | 194 |  |

#### `YamaEngine.Rendering.SSAOKernelGenerator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs:205`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSAO 采样核生成器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector4[] GenerateKernel(int sampleCount)` | 208 | summary>生成半球采样核（黄金螺旋 + 高斯权重）。</summary> |
| `static Vector4[] GenerateMultiRingKernel(int sampleCount)` | 246 | summary>生成多环采样核（类似 Intel AO 的做法）。</summary> |
| `static Vector4[] GenerateRandomRotations(int texWidth = 4, int texHeight = 4)` | 280 | summary>生成随机旋转纹理数据（4x4 的旋转矩阵贴图）。</summary> |

#### `YamaEngine.Rendering.GTAOCalculator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs:307`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GTAO 角度域 AO 计算（CPU 侧参考实现）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float ComputeGTAO(` | 321 | summary>单个像素的 GTAO 计算。</summary> |
| `static float ComputeHBAO(` | 414 | summary>HBAO 计算（Horizon-Based AO）。</summary> |

#### `YamaEngine.Rendering.SSAOCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs:486`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 InvViewProj` | 488 |  |
| `Matrix4x4 View` | 489 |  |
| `Matrix4x4 Proj` | 490 |  |
| `Vector4 ProjInfo; // (1/fx, 1/fy, cx, cy) for unproject` | 491 |  |
| `Vector2 InvResolution` | 492 |  |
| `Vector2 InvFullResolution` | 493 |  |
| `float Radius` | 494 |  |
| `float RadiusSq` | 495 |  |
| `float Intensity` | 496 |  |
| `float DepthBias` | 497 |  |
| `float NormalBias` | 498 |  |
| `int SampleCount` | 499 |  |
| `int Algorithm` | 500 |  |
| `int SliceCount; // GTAO` | 501 |  |
| `int StepsPerSlice; // GTAO` | 502 |  |
| `float FadeStart` | 503 |  |
| `float FadeEnd` | 504 |  |
| `float InvFadeRange` | 505 |  |
| `float MinOcclusion` | 506 |  |
| `float MaxOcclusion` | 507 |  |
| `int FrameIndex` | 508 |  |
| `Vector2 Jitter; // 时域抖动` | 509 |  |
| `float TemporalAlpha` | 510 |  |
| `int EnableTemporal` | 511 |  |
| `float NearPlane` | 512 |  |
| `float FarPlane` | 513 |  |
| `static readonly int SizeOf = Marshal.SizeOf<SSAOCB>()` | 515 |  |

#### `YamaEngine.Rendering.AOBlurCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs:519`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvResolution` | 521 |  |
| `int BlurRadius` | 522 |  |
| `float Sharpness; // 边缘锐度` | 523 |  |
| `int Pass; // 0=H, 1=V` | 524 |  |
| `float Pad0, Pad1, Pad2` | 525 |  |
| `static readonly int SizeOf = Marshal.SizeOf<AOBlurCB>()` | 527 |  |

#### `YamaEngine.Rendering.AOUpsampleCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs:531`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvFullResolution` | 533 |  |
| `Vector2 InvHalfResolution` | 534 |  |
| `float Sharpness` | 535 |  |
| `float Pad0, Pad1, Pad2` | 536 |  |
| `static readonly int SizeOf = Marshal.SizeOf<AOUpsampleCB>()` | 538 |  |

#### `YamaEngine.Rendering.AOTemporalCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs:542`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvResolution` | 544 |  |
| `float Alpha` | 545 |  |
| `float NeighborhoodClamp` | 546 |  |
| `int EnableDebug` | 547 |  |
| `float Pad0, Pad1, Pad2` | 548 |  |
| `static readonly int SizeOf = Marshal.SizeOf<AOTemporalCB>()` | 550 |  |

#### `YamaEngine.Rendering.AOResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs:558`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>AO 计算结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? AOMap` | 560 |  |
| `int Width` | 561 |  |
| `int Height` | 562 |  |
| `double ComputeTimeMs` | 563 |  |

#### `YamaEngine.Rendering.ScreenSpaceAmbientOcclusion`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs:574`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 屏幕空间环境光遮蔽系统。 / 支持 SSAO / GTAO / HBAO，可选时域滤波和双边上采样。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SSAOConfig Config` | 607 |  |
| `RHITexture? OutputMap` | 613 |  |
| `double LastComputeTimeMs` | 614 |  |
| `double AverageComputeTimeMs` | 615 |  |
| `int FrameIndex` | 616 |  |
| `ScreenSpaceAmbientOcclusion(RHIDevice device, int width, int height, SSAOConfig? config = null)` | 618 |  |
| `void Execute(RHITexture depthBuffer, RHITexture normalBuffer, RHITexture? motionVectors = null)` | 699 | summary>执行 AO 计算。</summary> |
| `void Resize(int width, int height)` | 868 | summary>调整分辨率。</summary> |
| `void SetAlgorithm(AOAlgorithm algo)` | 878 | summary>设置算法。</summary> |
| `void ResetTemporal()` | 885 | summary>重置时域历史。</summary> |
| `string GetStats()` | 895 | summary>获取性能统计信息。</summary> |
| `static float ComputeAO_CPU(` | 906 | summary>CPU 端 AO 计算（调试/预览）。</summary> |
| `void Dispose()` | 959 |  |

#### `YamaEngine.Rendering.AOParameterTransition`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceAmbientOcclusion.cs:989`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>AO 参数平滑过渡器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SSAOConfig Current` | 997 |  |
| `AOParameterTransition(SSAOConfig initial)` | 999 |  |
| `void TransitionTo(SSAOConfig target, float duration)` | 1006 |  |
| `void Update(float deltaTime)` | 1015 |  |

### 源文件 `YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs`

该文件 960 行；下列 13 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.SSGIMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs:35`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSGI 模式。</summary>

#### `YamaEngine.Rendering.SSGISampleStrategy`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs:43`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSGI 采样策略。</summary>

#### `YamaEngine.Rendering.SSGIQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSGI 质量。</summary>

#### `YamaEngine.Rendering.SSGIConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs:66`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSGI 配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SSGIMode Mode = SSGIMode.MultiBounce` | 68 |  |
| `SSGISampleStrategy SampleStrategy = SSGISampleStrategy.CosineWeightedHemisphere` | 69 |  |
| `int SampleCount = 16` | 70 |  |
| `int RaySteps = 16` | 71 |  |
| `float RayStepSize = 0.3f` | 72 |  |
| `float MaxRayDistance = 5.0f` | 73 |  |
| `float Intensity = 1.0f` | 74 |  |
| `float DepthBias = 0.05f` | 75 |  |
| `int BounceCount = 3` | 76 |  |
| `float BounceAttenuation = 0.5f` | 77 |  |
| `float RoughnessThreshold = 0.5f` | 78 |  |
| `bool HalfResolution = true` | 79 |  |
| `bool EnableHiZ = true` | 80 |  |
| `bool EnableTemporal = true` | 81 |  |
| `float TemporalAlpha = 0.88f` | 82 |  |
| `float VarianceClampThreshold = 3.0f` | 83 |  |
| `int SpatialBlurRadius = 3` | 84 |  |
| `bool EnableSpatialFilter = true` | 85 |  |
| `int ATrousLevels = 4` | 86 |  |
| `bool EnableDebugDraw = false` | 87 |  |
| `float NormalTolerance = 0.5f` | 88 |  |
| `void ApplyQuality(SSGIQuality quality)` | 90 |  |
| `static SSGIConfig Default` | 114 |  |

#### `YamaEngine.Rendering.SSGISampleGenerator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs:130`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSGI 采样点生成器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3[] GenerateCosineHemisphere(int count, uint seed = 42)` | 133 | summary>Cosine 加权半球采样。</summary> |
| `static (Vector2 Xi, Vector3 Direction)[] GenerateHammersley(int count)` | 148 | summary>Hammersley 采样。</summary> |
| `static Vector3 SampleGGX(Vector2 xi, float roughness)` | 175 | summary>BRDF 重要性采样（GGX）。</summary> |
| `static Vector3[][] GenerateMultiBounceSamples(int bounceCount, int samplesPerBounce)` | 185 | summary>生成分层低差异序列（多 bounce 用）。</summary> |

#### `YamaEngine.Rendering.SSGICB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs:199`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 InvViewProj` | 201 |  |
| `Vector2 InvResolution` | 202 |  |
| `Vector2 InvFullResolution` | 203 |  |
| `float Intensity` | 204 |  |
| `float DepthBias` | 205 |  |
| `float RayStepSize` | 206 |  |
| `float MaxRayDistance` | 207 |  |
| `int SampleCount` | 208 |  |
| `int RaySteps` | 209 |  |
| `int Mode` | 210 |  |
| `int BounceIndex` | 211 |  |
| `float BounceAttenuation` | 212 |  |
| `float RoughnessThreshold` | 213 |  |
| `float NormalTolerance` | 214 |  |
| `float SpatialBlurSigma` | 215 |  |
| `int SpatialBlurRadius` | 216 |  |
| `int FrameIndex` | 217 |  |
| `float Pad0` | 218 |  |
| `Vector3 CameraPos` | 219 |  |
| `int EnableHiZ` | 220 |  |
| `int ATrousLevel` | 221 |  |
| `int EnableTemporal` | 222 |  |
| `float TemporalAlpha` | 223 |  |
| `float VarianceClamp` | 224 |  |
| `float Pad1, Pad2, Pad3` | 225 |  |
| `static readonly int SizeOf = Marshal.SizeOf<SSGICB>()` | 227 |  |

#### `YamaEngine.Rendering.HiZBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs:235`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Hi-Z 深度缓冲区构建（用于 SSGI 和 SSR 的 ray 加速）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture HiZTexture` | 243 |  |
| `int MipLevels` | 244 |  |
| `HiZBuilder(RHIDevice device, int width, int height)` | 246 |  |
| `void Build(RHITexture depthBuffer)` | 268 | summary>构建 Hi-Z mip chain。</summary> |
| `static bool HiZTrace(float[] hizMips, int mipLevels, int width, int height,` | 282 | summary>Hi-Z ray marching 交叉测试（CPU 侧参考实现）。</summary> |
| `void Dispose()` | 328 |  |

#### `YamaEngine.Rendering.MultiBounceGIDiffuser`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs:341`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>多弹射 GI 扩散器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? AccumulatedGI` | 349 |  |
| `MultiBounceGIDiffuser(RHIDevice device, int width, int height)` | 351 |  |
| `void DiffuseBounce(` | 398 | summary>执行一次 bounce 扩散。</summary> |
| `void ResetAccumulation()` | 428 | summary>重置累积。</summary> |
| `float EstimateBounceEnergy(float avgLuminance, int bounceIndex, float attenuation)` | 435 | summary>获取扩散强度估计。</summary> |
| `static Vector3 SimulateBounce(Vector3 incoming, Vector3 albedo, Vector3 normal,` | 443 | summary>CPU 侧 bounce 模拟（调试）。</summary> |
| `void Dispose()` | 461 |  |

#### `YamaEngine.Rendering.ATrousFilter`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs:477`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>A-Trous 小波变换滤波（用于 SSGI 降噪）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly (int OffsetX, int OffsetY, float Weight)[] Kernel5x5 =` | 480 | summary>A-Trous 5x5 核（步长为 2^level）。</summary> |
| `static void FilterLevel(` | 490 | summary>执行 A-Trous 滤波（单层级）。</summary> |
| `static Vector3 FilterPixelCPU(` | 507 | summary>CPU 侧 A-Trous 滤波参考实现。</summary> |
| `static int GetStep(int level)` | 547 | summary>获取指定层级的步长。</summary> |
| `static float GetKernelWeightSum()` | 550 | summary>预估核权重总和（归一化用）。</summary> |

#### `YamaEngine.Rendering.SSGIResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs:563`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSGI 结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture CombinedGI` | 565 |  |
| `RHITexture? DiffuseGI` | 566 |  |
| `RHITexture? SpecularGI` | 567 |  |
| `double TotalComputeTimeMs` | 568 |  |
| `int BounceCount` | 569 |  |

#### `YamaEngine.Rendering.ScreenSpaceGlobalIllumination`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs:573`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>屏幕空间全局光照系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SSGIConfig Config` | 604 |  |
| `RHITexture? Output` | 610 |  |
| `double LastTimeMs` | 611 |  |
| `ScreenSpaceGlobalIllumination(RHIDevice device, int width, int height, SSGIConfig? config = null)` | 613 |  |
| `SSGIResult Execute(` | 689 | summary>执行 SSGI。</summary> |
| `void Resize(int width, int height)` | 835 | summary>调整分辨率。</summary> |
| `void ResetTemporal()` | 845 | summary>重置时域历史。</summary> |
| `string GetStats()` | 852 | summary>获取统计信息。</summary> |
| `static Vector3 ComputeSSGI_CPU(` | 858 | summary>CPU 端 SSGI 计算（调试用）。</summary> |
| `void Dispose()` | 904 |  |

#### `YamaEngine.Rendering.SSGIDebugView`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs:925`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSGI 调试可视化。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static string GenerateDebugInfo(` | 928 | summary>生成 debug 可视化数据。</summary> |

#### `YamaEngine.Rendering.GIBrightnessEstimator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceGlobalIllumination.cs:942`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>GI 亮度估计（用于自适应采样）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float EstimateAverageLuminance(RHITexture giTexture, RHIDevice device)` | 945 | summary>从 GI 纹理估算平均亮度。</summary> |
| `static int AdaptiveSampleCount(float avgLuminance, int baseSamples, int maxSamples)` | 953 | summary>根据亮度动态调整采样数。</summary> |

### 源文件 `YamaEngine/Rendering/ScreenSpaceReflections.cs`

该文件 1061 行；下列 9 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.ScreenSpaceReflectionConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceReflections.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSGI+SSR 系统配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int SSRMaxRaySteps = 128` | 32 | summary>SSR 最大射线步数。</summary> |
| `float SSRStepSize = 16.0f` | 34 | summary>SSR 每步像素大小。</summary> |
| `float SSRThickness = 0.5f` | 36 | summary>SSR 射线厚度（HiZ相交检测容差）。</summary> |
| `int SSRBinarySearchIterations = 6` | 38 | summary>SSR 二分细化迭代次数。</summary> |
| `int SSGISampleCount = 16` | 40 | summary>SSGI 每像素采样射线数。</summary> |
| `float SSGIMaxRayLength = 64.0f` | 42 | summary>SSGI 最大射线长度（像素）。</summary> |
| `float SSGIRayStepSize = 2.0f` | 44 | summary>SSGI 光线步进步长。</summary> |
| `bool EnableTemporalAO = true` | 46 | summary>启用时域AO累积。</summary> |
| `float TemporalAOAlpha = 0.15f` | 48 | summary>时域AO混合系数。</summary> |
| `int HiZMaxMipLevels = 16` | 50 | summary>HiZ Mip链最大级别数。</summary> |
| `bool EnableFSRUpscaling = true` | 52 | summary>启用 FSR 2.2 风格上采样。</summary> |
| `float RCASSharpness = 0.4f` | 54 | summary>FSR RCAS 锐化强度。</summary> |
| `float FlickerReductionStrength = 0.5f` | 56 | summary>FSR 抗闪烁强度（邻域Clamp）。</summary> |
| `float ReflectionFalloff = 0.02f` | 58 | summary>反射强度衰减（距离衰减系数）。</summary> |
| `bool EnableFresnel = true` | 60 | summary>Fresnel效果启用。</summary> |
| `float RoughnessCutoff = 0.6f` | 62 | summary>粗糙度阈值（高于此值关闭SSR）。</summary> |

#### `YamaEngine.Rendering.HZBBuilder`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceReflections.cs:74`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Hierarchical-Z Buffer: 深度金字塔，用于加速屏幕空间射线追踪。</summary> / remarks> / Mip 0: 原始深度缓冲

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int MipLevels` | 87 | summary>HiZ Mip链最大级别数。</summary> |
| `HZBBuilder(ScreenSpaceReflectionConfig config)` | 89 |  |
| `void Build(float[] depthBuffer, int width, int height)` | 99 | summary>构建HiZ深度金字塔。</summary> |
| `float SampleDepth(int mipLevel, float u, float v)` | 162 | summary>采样指定Mip级别的深度值（双线性插值）。</summary> |
| `(int width, int height) GetMipSize(int mipLevel)` | 194 | summary>获取指定Mip级别的尺寸。</summary> |
| `(int x, int y) UVToPixel(int mipLevel, float u, float v)` | 201 | summary>将UV坐标转换到指定Mip级别的像素坐标。</summary> |

#### `YamaEngine.Rendering.RayHitResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceReflections.cs:213`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>射线相交结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Hit` | 216 | summary>是否命中。</summary> |
| `Vector2 HitUV` | 218 | summary>命中点的UV坐标。</summary> |
| `float HitDepth` | 220 | summary>命中点的深度值。</summary> |
| `float HitLinearDepth` | 222 | summary>命中点的线性深度（世界空间距离）。</summary> |
| `float RayDistance` | 224 | summary>射线行进的总距离。</summary> |
| `Vector2 HitPixel` | 226 | summary>命中点的像素坐标。</summary> |
| `int HitMipLevel` | 228 | summary>命中的Mip级别。</summary> |

#### `YamaEngine.Rendering.RayMarcher`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceReflections.cs:232`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>屏幕空间射线追踪器: HiZ加速的射线步进。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RayMarcher(ScreenSpaceReflectionConfig config, HZBBuilder hiz)` | 237 |  |
| `RayHitResult TraceRay(` | 251 | summary>从起点沿方向执行屏幕空间射线追踪。</summary> |

#### `YamaEngine.Rendering.SSGIRayResult`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceReflections.cs:376`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSGI 单根射线结果。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Radiance` | 379 | summary>射线命中颜色。</summary> |
| `Vector3 DiffuseGI` | 381 | summary>命中点的漫反射贡献。</summary> |
| `Vector3 SpecularGI` | 383 | summary>命中点的高光贡献。</summary> |
| `float AO` | 385 | summary>环境光遮蔽值 (0=完全遮挡, 1=无遮挡)。</summary> |
| `bool Hit` | 387 | summary>射线是否命中。</summary> |
| `float Distance` | 389 | summary>射线距离。</summary> |

#### `YamaEngine.Rendering.SSGIIntegrator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceReflections.cs:393`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>屏幕空间全局光照积分器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float[] CurrentAO` | 404 | summary>当前累积的AO值。</summary> |
| `SSGIIntegrator(ScreenSpaceReflectionConfig config, HZBBuilder hiz)` | 406 |  |
| `(Vector3[] ssgiColor, float[] ao) Integrate(` | 422 | summary>对整帧执行SSGI积分。</summary> |
| `void ResetHistory()` | 625 | summary>重置时域AO历史。</summary> |

#### `YamaEngine.Rendering.FSR2Upscaler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceReflections.cs:636`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>FidelityFX Super Resolution 2.2 风格上采样器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FSR2Upscaler(ScreenSpaceReflectionConfig config)` | 645 |  |
| `Vector3[] Upscale(` | 660 | summary>执行 FSR 2.2 上采样。</summary> |
| `void ResetHistory()` | 895 | summary>重置历史。</summary> |

#### `YamaEngine.Rendering.ScreenSpaceReflectionSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceReflections.cs:905`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>屏幕空间反射+全局光照主系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ScreenSpaceReflectionSystem(ScreenSpaceReflectionConfig config)` | 914 |  |
| `(Vector3[] reflections, Vector3[] ssgi, float[] ao, Vector3[] upscaled) Execute(` | 932 | summary>执行完整的SSR+SSGI管线。</summary> |

#### `YamaEngine.Rendering.SSRSSGICB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ScreenSpaceReflections.cs:1041`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 1043 |  |
| `int Height` | 1044 |  |
| `int SSRMaxRaySteps` | 1045 |  |
| `int SSGISampleCount` | 1046 |  |
| `float SSRStepSize` | 1047 |  |
| `float SSRThickness` | 1048 |  |
| `float SSGIMaxRayLength` | 1049 |  |
| `float SSGIRayStepSize` | 1050 |  |
| `float TemporalAOAlpha` | 1051 |  |
| `float RCASSharpness` | 1052 |  |
| `float FlickerReductionStrength` | 1053 |  |
| `float ReflectionFalloff` | 1054 |  |
| `float RoughnessCutoff` | 1055 |  |
| `int EnableTemporalAO` | 1056 |  |
| `int EnableFSR` | 1057 |  |
| `int EnableFresnel` | 1058 |  |
| `int Padding` | 1059 |  |

### 源文件 `YamaEngine/Rendering/ShadowFilteringSystem.cs`

该文件 1351 行；下列 14 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.ShadowFilterType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ShadowFilteringSystem.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>阴影过滤算法。</summary>

#### `YamaEngine.Rendering.ShadowFilterQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ShadowFilteringSystem.cs:57`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>过滤质量。</summary>

#### `YamaEngine.Rendering.ShadowFilterConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowFilteringSystem.cs:71`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：24
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>阴影过滤配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShadowFilterType FilterType = ShadowFilterType.PCSS` | 74 | summary>过滤类型。</summary> |
| `ShadowFilterQuality Quality = ShadowFilterQuality.High` | 77 | summary>质量等级。</summary> |
| `int PCFRadius = 2` | 81 | summary>固定 PCF 采样半径（像素）。</summary> |
| `int PCFSampleCount = 16` | 83 | summary>PCF 采样数量。</summary> |
| `int BlockerSearchRadius = 5` | 87 | summary>Blocker Search 搜索半径（像素）。</summary> |
| `int BlockerSearchSamples = 16` | 89 | summary>Blocker Search 采样数。</summary> |
| `int PCSSMaxRadius = 10` | 91 | summary>PCF 最大半径（像素）。</summary> |
| `int PCSSMinRadius = 1` | 93 | summary>PCF 最小半径（像素，低于此值退化成硬阴影）。</summary> |
| `float LightWidth = 1.0f` | 95 | summary>光线世界空间宽度（影响半影大小计算）。</summary> |
| `float VSMDepthBias = 0.001f` | 99 | summary>VSM 深度偏移（减轻自阴影）。</summary> |
| `float VSMMinVariance = 0.00001f` | 101 | summary>VSM 最小方差（防止除零和漏光）。</summary> |
| `float EVSMExponent = 40.0f` | 105 | summary>EVSM 指数（正负各一个）。</summary> |
| `float EVSMExponent2 = 5.0f` | 107 | summary>EVSM 第二个指数。</summary> |
| `float EVSMDepthScale = 10.0f` | 109 | summary>EVSM 深度缩放（把深度映射到 EVSM 的输入范围）。</summary> |
| `bool MSMUse4thMoment = true` | 113 | summary>MSM 使用 4 阶矩。</summary> |
| `float MSMDepthBias = 0.0001f` | 115 | summary>MSM 深度偏移。</summary> |
| `float MSMTruncate = 0.01f` | 117 | summary>MSM 截断值。</summary> |
| `bool EnableJitter = true` | 121 | summary>是否启用噪声抖动（减少规律性走样）。</summary> |
| `int JitterSeed = 0` | 123 | summary>抖动种子偏移。</summary> |
| `bool EnableEarlyOut = true` | 125 | summary>是否启用早期退出优化（PCSS: 无 blocker 时直接返回 1）。</summary> |
| `float NormalOffset = 0.3f` | 127 | summary>法线偏移（沿法线方向偏移采样点）。</summary> |
| `float DepthBias = 0.0005f` | 129 | summary>深度偏移。</summary> |
| `void ApplyQuality(ShadowFilterQuality quality)` | 132 | summary>根据质量设置自动配置参数。</summary> |
| `static ShadowFilterConfig Default` | 171 |  |

#### `YamaEngine.Rendering.ShadowSampleGenerator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ShadowFilteringSystem.cs:187`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>阴影采样点生成器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static readonly Vector2[] PoissonDisk16 =` | 190 | summary>Poisson 圆盘采样点（经典 16 点）。</summary> |
| `static readonly Vector2[] PoissonDisk32 = GeneratePoissonDisk(32, 42)` | 203 | summary>Poisson 圆盘 32 点。</summary> |
| `static readonly Vector2[] PoissonDisk64 = GeneratePoissonDisk(64, 137)` | 206 | summary>Poisson 圆盘 64 点。</summary> |
| `static Vector2[] GenerateVogelDisk(int count, float goldenAngle = 2.39996323f)` | 209 | summary>Vogel 圆盘采样。</summary> |
| `static Vector2[] GeneratePoissonDisk(int count, uint seed)` | 222 | summary>生成 Poisson 圆盘采样点。</summary> |
| `static Vector2[] GenerateGrid(int radius)` | 240 | summary>生成均匀网格采样（PCF 用）。</summary> |
| `static readonly float[] MSMWeights4 =` | 256 | summary>MSM 权重预计算（4 项式）。</summary> |
| `static readonly float[] MSMWeights3 =` | 266 | summary>MSM 权重预计算（3 项式）。</summary> |
| `static float[] GetMSMOffsets(int sampleCount)` | 274 | summary>获取 MSM 偏移值。</summary> |

#### `YamaEngine.Rendering.PCFFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowFilteringSystem.cs:292`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>PCF 阴影过滤器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PCFFilter(ShadowFilterConfig config)` | 298 |  |
| `float SamplePCF(` | 344 | summary>PCF 采样（CPU 参考）。</summary> |
| `float SampleGaussianPCF(` | 373 | summary>Gaussian 权重 PCF（更柔和的阴影边缘）。</summary> |

#### `YamaEngine.Rendering.PCSSFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowFilteringSystem.cs:408`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>PCSS (Percentage Closer Soft Shadows) 过滤器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float LastAverageFilterRadius` | 415 | summary>上一次 PCSS 使用的平均 filter radius（用于自适应）。</summary> |
| `float BlockerHitRate` | 418 | summary>Blocker search 命中率（调试用）。</summary> |
| `PCSSFilter(ShadowFilterConfig config)` | 420 |  |
| `float SamplePCSS(` | 451 | summary>PCSS 核心算法（CPU 参考实现）。</summary> |
| `float SamplePCSSImproved(` | 523 | summary>改进版 PCSS：用自适应搜索步长。</summary> |

#### `YamaEngine.Rendering.VSMFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowFilteringSystem.cs:598`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>VSM (Variance Shadow Map) 过滤器。</summary> / remarks> / VSM 存储深度和深度平方（M1, M2），然后用切比雪夫不等式估计 P(x > d)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VSMFilter(ShadowFilterConfig config)` | 602 |  |
| `float SampleVSM(float moment1, float moment2, float shadowDepth)` | 613 |  |
| `static (float m1, float m2) EncodeDepth(float depth)` | 635 |  |
| `float ReduceLightBleeding(float visibility, float maxLightBleeding = 0.2f)` | 642 |  |
| `float SampleBilinearVSM(` | 651 | summary>双线性插值采样 VSM。</summary> |

#### `YamaEngine.Rendering.EVSMFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowFilteringSystem.cs:686`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>EVSM (Exponential Variance Shadow Map) 过滤器。</summary> / remarks> / EVSM 把深度 wrap 到正负指数空间，有效减少 VSM 的漏光。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EVSMFilter(ShadowFilterConfig config)` | 690 |  |
| `Vector4 EncodeEVSM(float depth)` | 697 |  |
| `float SampleEVSM(Vector4 moments, float shadowDepth)` | 709 |  |

#### `YamaEngine.Rendering.MSMFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowFilteringSystem.cs:745`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>MSM (Moment Shadow Map) 过滤器。</summary> / remarks> / MSM 使用 3 或 4 阶矩来更精确地估计阴影可见度。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MSMFilter(ShadowFilterConfig config)` | 751 |  |
| `float WrapDepth(float depth, float minDepth, float maxDepth)` | 768 |  |
| `float UnwrapDepth(float wrapped, float minDepth, float maxDepth)` | 777 |  |
| `float EvaluateMSM(float depth)` | 787 | summary>MSM 可见度估算。</summary> |
| `Vector4 BuildMoments(` | 804 | summary>MSM 矩构建（从采样点累加）。</summary> |

#### `YamaEngine.Rendering.SummedAreaTable`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowFilteringSystem.cs:844`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Summed Area Table (SAT) 构建器。 / 用于加速大核 PCF：SAT[r,c] = sum of all pixels in [0..r, 0..c]。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 849 |  |
| `int Height` | 850 |  |
| `void Build(float[] depthData, int width, int height)` | 853 | summary>从深度数据构建 SAT。</summary> |
| `float QueryRectSum(int x0, int y0, int x1, int y1)` | 881 | summary>查询矩形区域的和（SAT 加速）。</summary> |
| `float SamplePCFSAT(` | 897 | summary>用 SAT 做大核 PCF。</summary> |

#### `YamaEngine.Rendering.ShadowFilterCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ShadowFilteringSystem.cs:930`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvShadowMapSize` | 932 |  |
| `Vector2 JitterOffset` | 933 |  |
| `Vector4 ShadowParams; // X: bias, Y: normal offset, Z: light width, W: filter type` | 934 |  |
| `Vector4 PCFParams; // X: radius, Y: sample count, Z: early out, W: pad` | 935 |  |
| `Vector4 PCSSParams; // X: search radius, Y: search samples, Z: max radius, W: min radius` | 936 |  |
| `Vector4 VSMParams; // X: depth bias, Y: min variance, Z: evsm exp, W: evsm exp2` | 937 |  |
| `Vector4 MSMParams; // X: use 4th moment, Y: depth bias, Z: truncate, W: pad` | 938 |  |
| `int FrameIndex` | 939 |  |
| `float ShadowMapSize` | 940 |  |
| `int CascadeIndex` | 941 |  |
| `float Pad0` | 942 |  |

#### `YamaEngine.Rendering.ShadowFilterPass`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowFilteringSystem.cs:946`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>阴影过滤渲染 Pass 描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShadowFilterPass(RHIDevice device)` | 957 |  |
| `void Initialize(int width, int height)` | 963 | summary>初始化 GPU 资源。</summary> |
| `void EncodeVSM(` | 976 | summary>执行 VSM 深度编码（深度 -> M1, M2）。</summary> |
| `void BlurVSM(` | 990 | summary>执行 VSM 模糊（高斯模糊 M1, M2）。</summary> |
| `void FilterPCSS(` | 1010 | summary>执行 PCSS 过滤（Compute Shader）。</summary> |
| `void Dispose()` | 1053 |  |

#### `YamaEngine.Rendering.AdaptiveShadowFilter`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowFilteringSystem.cs:1072`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>自适应阴影过滤器：根据场景复杂度自动选择算法和参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShadowFilterType CurrentFilterType` | 1085 | summary>当前使用的过滤类型（自适应选择结果）。</summary> |
| `float QualityFactor` | 1088 | summary>自适应质量调节因子。</summary> |
| `AdaptiveShadowFilter(ShadowFilterConfig config)` | 1090 |  |
| `void UpdateAdaptiveParams(float estimatedNoise)` | 1102 | summary>基于噪声估计自适应选择过滤参数。</summary> |
| `float EstimateNoise(float[] shadowMask, int width, int height)` | 1135 | summary>估计阴影噪声（对比相邻像素的阴影值差异）。</summary> |

#### `YamaEngine.Rendering.ShadowFilteringSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowFilteringSystem.cs:1164`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>阴影过滤系统统一入口。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShadowFilterConfig Config` | 1179 |  |
| `int TotalFilteredPixels` | 1182 | summary>渲染统计。</summary> |
| `float LastFilterTimeMs` | 1183 |  |
| `ShadowFilteringSystem(RHIDevice device, ShadowFilterConfig? config = null)` | 1185 |  |
| `void Initialize(int width, int height)` | 1192 | summary>初始化。</summary> |
| `float FilterCPU(` | 1211 | summary>CPU 端过滤（调试/参考用）。</summary> |
| `void FilterGPU(` | 1284 | summary>GPU 端过滤（主渲染路径）。</summary> |
| `void BuildSAT(float[] depthData, int width, int height)` | 1328 | summary>构建 SAT（用于大核 PCF 加速）。</summary> |
| `string GetDebugInfo()` | 1334 | summary>获取调试信息。</summary> |
| `void Dispose()` | 1343 |  |

### 源文件 `YamaEngine/Rendering/ShadowMapSystem.cs`

该文件 356 行；下列 4 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `YamaEngine.Assets`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.ShadowMapSystem`

- 类别：`public class`
- 声明位置：`YamaEngine/Rendering/ShadowMapSystem.cs:19`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / ShadowMap 阴影系统 — 基于简单的方向光 Shadow Map。 / 使用单个 2048x2048 深度纹理，正交投影（适合方向光）。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int ShadowMapSize = 2048` | 29 |  |

#### `YamaEngine.Rendering.ShadowConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ShadowMapSystem.cs:51`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>阴影常量缓冲区布局（与 HLSL 侧严格对应）</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 WorldViewProj` | 53 |  |
| `ShadowMapSystem(RHIDevice device)` | 56 |  |
| `void Initialize()` | 64 | summary> |
| `Matrix4x4 BeginShadowPass(RHICommandList cmd, Vector3 lightDirection, IRenderScene scene)` | 108 | summary> |
| `void SetShadowObjectConstants(RHICommandList cmd, Matrix4x4 worldMatrix)` | 141 | summary> |
| `void EndShadowPass(RHICommandList cmd)` | 154 | summary> |
| `RHIDescriptorHandle GetShadowMapSRV()` | 168 | summary> |
| `Matrix4x4 GetLightViewProjectionMatrix()` | 173 | summary> |
| `RHIRootSignature? GetShadowRootSignature()` | 178 | summary> |
| `RHIPipelineState? GetShadowPSO()` | 183 | summary> |

#### `YamaEngine.Rendering.VSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/ShadowMapSystem.cs:222`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/ShadowMapSystem.cs:227`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void Dispose()` | 343 |  |

### 源文件 `YamaEngine/Rendering/ShadowSystem.cs`

该文件 1507 行；下列 22 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `static YamaEngine.Rendering.MatrixMath`

#### `YamaEngine.Rendering.ShadowFilterMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.ShadowAtlasPackMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.CascadeSplitScheme`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.ShadowBias`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:46`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float ConstantBias` | 48 |  |
| `float SlopeScaledBias` | 49 |  |
| `float DepthBiasClamp` | 50 |  |
| `float NormalBias` | 51 |  |
| `static ShadowBias Default` | 53 |  |
| `static ShadowBias Aggressive` | 61 |  |
| `static ShadowBias None` | 69 |  |
| `float ComputeDepthBias(float slopeScale, int shadowMapResolution)` | 74 |  |

#### `YamaEngine.Rendering.ShadowSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：35
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool Enabled` | 92 |  |
| `int ShadowMapResolution` | 93 |  |
| `int MaxCascades` | 94 |  |
| `float CascadeSplitLambda` | 95 |  |
| `CascadeSplitScheme SplitScheme` | 96 |  |
| `float[] ManualSplitRatios` | 97 |  |
| `float CascadeBlendFraction` | 98 |  |
| `bool EnableTexelSnapping` | 99 |  |
| `ShadowFilterMode FilterMode` | 100 |  |
| `ShadowAtlasPackMode AtlasPackMode` | 101 |  |
| `int AtlasSize` | 102 |  |
| `bool PackIntoAtlas` | 103 |  |
| `ShadowBias DirectionalBias` | 104 |  |
| `ShadowBias PointBias` | 105 |  |
| `ShadowBias SpotBias` | 106 |  |
| `float MaxShadowDistance` | 107 |  |
| `float PointShadowNearPlane` | 108 |  |
| `float VSMLightBleedReduction` | 109 |  |
| `float VSMDarkness` | 110 |  |
| `float VSMMinVariance` | 111 |  |
| `bool Enable32BitDepth` | 112 |  |
| `bool ContactShadows` | 113 |  |
| `int ContactShadowSamples` | 114 |  |
| `float ContactShadowThickness` | 115 |  |
| `int ShadowMapSize` | 118 | summary>阴影贴图尺寸（与 ShadowMapResolution 等价，像素）。</summary> |
| `int CascadeCount` | 121 |  |
| `float ShadowBias` | 122 |  |
| `float NormalBias` | 123 |  |
| `float PCFKernelRadius` | 124 |  |
| `bool UsePCSS` | 125 |  |
| `float LightSize` | 126 |  |
| `RHIFormat ShadowDepthFormat` | 128 |  |
| `RHIFormat VsmFormat` | 129 |  |
| `RHIFormat Evsm4Format` | 130 |  |
| `int ClampResolution()` | 132 |  |

#### `YamaEngine.Rendering.CascadeFrustum`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:152`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Index` | 154 |  |
| `float NearDistance` | 155 |  |
| `float FarDistance` | 156 |  |
| `Vector3[] Corners` | 157 |  |
| `Matrix4x4 ViewMatrix` | 158 |  |
| `Matrix4x4 ProjectionMatrix` | 159 |  |
| `Matrix4x4 ViewProjectionMatrix` | 160 |  |
| `Vector3 LightPosition` | 161 |  |
| `float TexelSize` | 162 |  |
| `Vector2 AtlasOffset` | 163 |  |
| `Vector2 AtlasScale` | 164 |  |
| `Matrix4x4 ShadowMatrix` | 166 |  |

#### `YamaEngine.Rendering.ShadowFrustumComputer`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:169`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3[] ExtractFrustumCorners(Matrix4x4 viewProj, float nearDist, float farDist,` | 175 | summary> |
| `static CascadeFrustum ComputeDirectionalCascade(` | 231 | summary> |
| `static Matrix4x4[] ComputePointShadowMatrices(Vector3 lightPosition, float range, float nearPlane)` | 296 | summary> |
| `static Matrix4x4 ComputeSpotShadowMatrix(Vector3 lightPosition, Vector3 lightDirection,` | 314 | summary> |

#### `YamaEngine.Rendering.ShadowAtlasRect`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:332`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int X` | 334 |  |
| `int Y` | 335 |  |
| `int Width` | 336 |  |
| `int Height` | 337 |  |
| `bool IsValid` | 339 |  |
| `Vector2 Offset` | 340 |  |
| `Vector2 Scale` | 341 |  |
| `bool Contains(int px, int py)` | 343 |  |

#### `YamaEngine.Rendering.ShadowAtlasPacker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:346`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AtlasSize` | 354 |  |
| `ShadowAtlasPackMode Mode` | 355 |  |
| `int AllocatedCount` | 356 |  |
| `ShadowAtlasPacker(int atlasSize, ShadowAtlasPackMode mode = ShadowAtlasPackMode.Guillotine)` | 358 |  |
| `int Allocate(int width, int height)` | 366 |  |
| `ShadowAtlasRect GetRect(int id)` | 381 |  |
| `void Free(int id)` | 384 |  |
| `void Clear()` | 386 |  |
| `float ComputeUtilization()` | 394 |  |
| `int X, Y, Width, Height` | 563 |  |

#### `YamaEngine.Rendering.ShadowKernelGenerator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:571`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector2[] GeneratePoissonDisk(int sampleCount, float radius = 1f, int seed = 0)` | 573 |  |
| `static Vector2[] GenerateGridKernel(int extent)` | 634 |  |
| `static Vector2[] GetKernel(ShadowFilterMode mode)` | 645 |  |

#### `YamaEngine.Rendering.VarianceShadowMap`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:690`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float ChebyshevUpperBound(Vector2 moments, float t, float minVariance, float lightBleedReduction)` | 696 | summary> |
| `static float ReduceLightBleed(float pMax, float amount)` | 710 |  |
| `static Vector2 ComputeEvsm2Moments(float depth, float positiveExponent)` | 719 | summary> |
| `static Vector4 ComputeEvsm4Moments(float depth, float positiveExponent, float negativeExponent)` | 725 |  |
| `static float EvsmVisibility(Vector4 moments, float depth, float positiveExponent, float negativeExponent)` | 732 |  |

#### `YamaEngine.Rendering.ShadowMapType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:749`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.ShadowMapHandle`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:751`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 753 |  |
| `ShadowMapType Type` | 754 |  |
| `Guid LightId` | 755 |  |
| `string LightName` | 756 |  |
| `ShadowAtlasRect AtlasRect` | 757 |  |
| `int Resolution` | 758 |  |
| `int ArraySlice` | 759 |  |
| `Matrix4x4[] ViewProjections` | 760 |  |
| `Matrix4x4 ShadowMatrix` | 761 |  |
| `ShadowBias Bias` | 762 |  |
| `float BlendFraction` | 763 |  |
| `bool IsValid` | 764 |  |
| `Vector2 AtlasOffset` | 766 |  |
| `Vector2 AtlasScale` | 767 |  |

#### `YamaEngine.Rendering.DirectionalShadowHandle`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:772`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Guid LightId` | 774 |  |
| `string LightName` | 775 |  |
| `CascadeFrustum[] Cascades` | 776 |  |
| `float[] SplitDistances` | 777 |  |
| `ShadowAtlasRect[] AtlasRects` | 778 |  |
| `ShadowBias Bias` | 779 |  |
| `float BlendFraction` | 780 |  |
| `int Resolution` | 781 |  |

#### `YamaEngine.Rendering.DirectionalShadowRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:788`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `DirectionalShadowRenderer(ShadowSettings settings)` | 792 |  |
| `DirectionalShadowHandle BuildCascades(` | 797 |  |
| `static (int cascade, float blendWeight) SelectCascade(` | 879 | summary> |

#### `YamaEngine.Rendering.PointShadowRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:901`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PointShadowRenderer(ShadowSettings settings)` | 905 |  |
| `ShadowMapHandle Build(RenderLight light, ShadowAtlasPacker packer)` | 910 |  |
| `static Vector2[] GetFaceOffsets(ShadowAtlasRect rect, int resolution)` | 949 | summary> |

#### `YamaEngine.Rendering.SpotShadowRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:967`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SpotShadowRenderer(ShadowSettings settings)` | 971 |  |
| `ShadowMapHandle Build(RenderLight light, ShadowAtlasPacker packer)` | 976 |  |

#### `YamaEngine.Rendering.ShadowCascadesCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:1024`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ShadowMatrices` | 1026 |  |
| `Vector4 CascadeSplits;       // x,y,z,w = split distances` | 1027 |  |
| `Vector4 CascadeOffsets0;     // atlas offset/scale for cascade 0` | 1028 |  |
| `Vector4 CascadeOffsets1` | 1029 |  |
| `Vector4 CascadeOffsets2` | 1030 |  |
| `Vector4 CascadeOffsets3` | 1031 |  |
| `float ConstantBias` | 1032 |  |
| `float SlopeScaledBias` | 1033 |  |
| `float NormalBias` | 1034 |  |
| `float BlendFraction` | 1035 |  |
| `int FilterMode` | 1036 |  |
| `int KernelSize` | 1037 |  |
| `float ShadowTexelSize` | 1038 |  |
| `float Pad` | 1039 |  |

#### `YamaEngine.Rendering.ShadowPerLightCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:1043`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ShadowMatrix` | 1045 |  |
| `Vector3 LightPosition` | 1046 |  |
| `float LightRange` | 1047 |  |
| `Vector3 LightDirection` | 1048 |  |
| `float Bias` | 1049 |  |
| `int ShadowType;   // 0 = spot, 1 = point` | 1050 |  |
| `int FilterMode` | 1051 |  |
| `float TexelSize` | 1052 |  |
| `float Pad` | 1053 |  |

#### `YamaEngine.Rendering.ShadowAtlasResources`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:1060`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? DepthAtlas` | 1062 |  |
| `RHITexture? VsmAtlas` | 1063 |  |
| `RHIDescriptorHandle DepthSrv` | 1064 |  |
| `RHIDescriptorHandle VsmSrv` | 1065 |  |
| `RHIDescriptorHandle DepthDsv` | 1066 |  |
| `RHIDescriptorHandle Sampler` | 1067 |  |
| `RHIBuffer? CascadesCB` | 1068 |  |
| `RHIBuffer? PerLightCB` | 1069 |  |
| `int AtlasSize` | 1070 |  |
| `void Dispose()` | 1072 |  |

#### `YamaEngine.Rendering.ShadowSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:1085`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ShadowSettings Settings` | 1097 |  |
| `ShadowAtlasPacker AtlasPacker` | 1098 |  |
| `ShadowAtlasResources? Resources` | 1099 |  |
| `IReadOnlyList<DirectionalShadowHandle> DirectionalShadows` | 1100 |  |
| `IReadOnlyList<ShadowMapHandle> PointShadows` | 1101 |  |
| `IReadOnlyList<ShadowMapHandle> SpotShadows` | 1102 |  |
| `bool HasShadows` | 1103 |  |
| `ShadowSystem(ShadowSettings? settings = null)` | 1105 |  |
| `ShadowAtlasResources EnsureResources(RHIDevice device)` | 1117 | summary> |
| `void BuildFrameShadows(IRenderScene scene, RenderCamera camera)` | 1199 | summary> |
| `void RenderShadowDepth(RHICommandList cmd, IReadOnlyList<RenderMesh> shadowCasters,` | 1238 | summary> |
| `RenderResource AddToRenderGraph(RenderGraph graph)` | 1373 | summary> |
| `ShadowCascadesCB BuildCascadesCB(DirectionalShadowHandle? handle)` | 1399 | summary> |
| `ShadowPerLightCB BuildPerLightCB(ShadowMapHandle handle)` | 1444 | summary> |
| `float ComputeAtlasUtilization()` | 1464 |  |
| `void Dispose()` | 1466 |  |

#### `YamaEngine.Rendering.MatrixMath`

- 类别：`internal static class`
- 声明位置：`YamaEngine/Rendering/ShadowSystem.cs:1477`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static int NextPowerOfTwo(int value)` | 1479 |  |
| `static int AlignUp(int value, int alignment)` | 1491 |  |
| `static Vector3 ExtractTranslation(Matrix4x4 m)` | 1497 |  |
| `static Vector3 ExtractForward(Matrix4x4 m)` | 1499 |  |
| `static Vector3 ExtractUp(Matrix4x4 m)` | 1505 |  |

### 源文件 `YamaEngine/Rendering/SkinRenderingSystem.cs`

该文件 365 行；下列 8 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.SSSMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/SkinRenderingSystem.cs:32`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSS 方法。</summary>

#### `YamaEngine.Rendering.SkinType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/SkinRenderingSystem.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>皮肤类型。</summary>

#### `YamaEngine.Rendering.SkinRenderingConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SkinRenderingSystem.cs:66`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>皮肤渲染配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SSSMethod Method = SSSMethod.PreIntegratedSkin` | 68 |  |
| `SkinType SkinType = SkinType.Medium` | 69 |  |
| `float SSSStrength = 1.0f` | 70 |  |
| `float SSSRadius = 0.01f; // 世界单位的散射半径` | 71 |  |
| `Vector3 SSSColor = new(0.6f, 0.2f, 0.15f); // 皮肤次表面颜色` | 72 |  |
| `float SubsurfaceScale = 0.5f` | 73 |  |
| `float ScatterWidth = 0.5f` | 74 |  |
| `bool EnableOiliness = true` | 75 |  |
| `float OilinessAmount = 0.3f` | 76 |  |
| `float OilinessRoughness = 0.1f` | 77 |  |
| `bool EnableDetailNormal = true` | 78 |  |
| `float DetailNormalStrength = 0.3f` | 79 |  |
| `bool EnableVeinMap = true` | 80 |  |
| `float VeinVisibility = 0.15f` | 81 |  |
| `bool EnablePreIntegratedLUT = true` | 82 |  |
| `int LUTSize = 256` | 83 |  |
| `bool EnableTransmission = true` | 84 |  |
| `float TransmissionStrength = 0.5f` | 85 |  |
| `float ThicknessScale = 1.0f` | 86 |  |
| `void ApplySkinTypePreset(SkinType type)` | 89 | summary>皮肤散射配置（基于皮肤类型的预设）。</summary> |
| `static SkinRenderingConfig Default` | 110 |  |

#### `YamaEngine.Rendering.WrappedDiffuseSSS`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/SkinRenderingSystem.cs:126`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Wrapped Diffuse SSS 近似。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float WrappedCosine(float NdotL, float wrap)` | 130 |  |
| `static Vector3 Shade(` | 137 | summary>完整的 Wrapped Diffuse 着色。</summary> |

#### `YamaEngine.Rendering.PreIntegratedSkinBRDF`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/SkinRenderingSystem.cs:156`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Pre-integrated Skin BRDF 采样。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector4[] GenerateLUT(int size)` | 159 | summary>生成 Pre-integrated LUT（CPU 版）。</summary> |
| `static Vector4 SampleLUT(float NdotL, float scatterWidth, Vector4[] lut, int lutSize)` | 182 |  |

#### `YamaEngine.Rendering.SubsurfaceProfile`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SkinRenderingSystem.cs:204`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>次表面散射剖面。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = "Skin"` | 207 | summary>剖面名称。</summary> |
| `Vector3 ScatteringColor = new(0.6f, 0.2f, 0.15f)` | 209 | summary>散射颜色（RGB 各通道的散射系数）。</summary> |
| `Vector3 MeanFreePath = new(0.36f, 0.18f, 0.12f)` | 211 | summary>平均自由路径（单位：cm）。</summary> |
| `float IOR = 1.4f` | 213 | summary>折射率。</summary> |
| `float Roughness = 0.5f` | 215 | summary>粗糙度（影响模糊半径）。</summary> |
| `float ThicknessScale = 1.0f` | 217 | summary>厚度纹理缩放。</summary> |
| `int MaxRadius = 12` | 219 | summary>SSS 最大半径（像素）。</summary> |
| `int SampleCount = 11` | 221 | summary>模糊采样数量。</summary> |
| `static SubsurfaceProfile HumanSkin` | 224 | summary>人类皮肤剖面。</summary> |
| `static SubsurfaceProfile ThinSkin` | 230 | summary>耳朵/手指（薄皮肤）。</summary> |
| `float[] ComputeBlurWeights()` | 236 | summary>计算模糊权重。</summary> |

#### `YamaEngine.Rendering.SkinRenderingCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SkinRenderingSystem.cs:261`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProj` | 263 |  |
| `Matrix4x4 World` | 264 |  |
| `Vector3 CameraPos` | 265 |  |
| `float SSSStrength` | 266 |  |
| `Vector3 SSSColor` | 267 |  |
| `float SSSRadius` | 268 |  |
| `Vector3 LightDir` | 269 |  |
| `float LightIntensity` | 270 |  |
| `Vector3 LightColor` | 271 |  |
| `float ScatterWidth` | 272 |  |
| `Vector4 SSSProfile; // XYZ: mean free path, W: IOR` | 273 |  |
| `Vector4 SkinParams; // X: oiliness, Y: detail normal str, Z: vein vis, W: transmission` | 274 |  |
| `Vector2 InvResolution` | 275 |  |
| `int Method` | 276 |  |
| `int EnableOiliness` | 277 |  |
| `int EnableDetailNormal` | 278 |  |
| `int EnableVein` | 279 |  |

#### `YamaEngine.Rendering.SkinRenderingSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SkinRenderingSystem.cs:287`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>皮肤渲染系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SkinRenderingConfig Config` | 298 |  |
| `SubsurfaceProfile? CurrentProfile` | 299 |  |
| `SkinRenderingSystem(RHIDevice device, SkinRenderingConfig? config = null)` | 301 |  |
| `void Initialize(int width, int height)` | 309 | summary>初始化。</summary> |
| `void Render(RHICommandList cmdList, CameraData camera, int frameIndex)` | 327 | summary>渲染皮肤。</summary> |
| `void SetProfile(SubsurfaceProfile profile)` | 351 | summary>设置次表面剖面。</summary> |
| `string GetDebugInfo()` | 354 | summary>获取调试信息。</summary> |
| `void Dispose()` | 357 |  |

### 源文件 `YamaEngine/Rendering/SkinnedMeshShaders.cs`

该文件 185 行；下列 3 个类型声明。
文件级 using（2）：`System.Numerics`, `YamaEngine.Modeling`

#### `YamaEngine.Rendering.SkinnedMeshShaders`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/SkinnedMeshShaders.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 骨骼蒙皮着色器源码与顶点构建辅助。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string SkinnedMeshVertexShader = @"` | 23 |  |

#### `YamaEngine.Rendering.SkinnedVSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/SkinnedMeshShaders.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/SkinnedMeshShaders.cs:62`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int SkinnedVertexStride = 52` | 97 | summary>骨骼蒙皮顶点结构体大小（Position12 + Normal12 + UV8 + BoneWeights16 + BoneIndices4 = 52字节）</summary> |
| `static byte[] BuildSkinnedMeshVertexBuffer(` | 107 | summary> |

### 源文件 `YamaEngine/Rendering/SoftwareRasterizer.cs`

该文件 188 行；下列 6 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.SoftwareRasterConstants`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/SoftwareRasterizer.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>软件光栅化常量: tile 大小与缓冲配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int TileSize = 16` | 33 | summary>tile 边长 (像素), 16x16 = 256 像素/tile。</summary> |
| `const int MaxTrianglesPerBin = 64` | 35 | summary>每 bin (tile) 最多记录的三角形数。</summary> |
| `const int BinAssignGroupSize = 64` | 37 | summary>Bin 分配线程组大小 (X)。</summary> |
| `const int RasterGroupSize = 64` | 39 | summary>光栅化线程组大小 (每 tile 一组)。</summary> |
| `const int DecodeGroupSize = 8` | 41 | summary>属性解码线程组大小。</summary> |

#### `YamaEngine.Rendering.VisibilityBufferPixel`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SoftwareRasterizer.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Packed0` | 52 | summary>.x = (instanceId & 0xFFFFF) \| ((triangleId & 0xFFF) << 20)。</summary> |
| `uint Packed1` | 54 | summary>.y = f32tof16(bary.x) \| (f32tof16(bary.y) << 16)。</summary> |
| `static VisibilityBufferPixel Empty` | 57 | summary>空像素 (天空)。</summary> |
| `readonly bool IsEmpty` | 60 | summary>是否为空像素。</summary> |
| `readonly uint InstanceId` | 63 | summary>解包实例 ID。</summary> |
| `readonly uint TriangleId` | 65 | summary>解包三角形 ID (簇内)。</summary> |
| `readonly Vector2 Barycentric` | 68 | summary>解包重心坐标。</summary> |
| `uint PrimitiveID` | 73 | summary>图元 ID（簇内三角形索引）。</summary> |
| `uint InstanceID` | 75 | summary>实例 ID。</summary> |
| `float BaryX` | 77 | summary>重心坐标 X（透视校正后）。</summary> |
| `float BaryY` | 79 | summary>重心坐标 Y（透视校正后）。</summary> |
| `readonly float BaryZ` | 81 | summary>重心坐标 Z（自动求补）。</summary> |
| `readonly bool IsValid` | 83 | summary>是否为有效像素（非空）。</summary> |
| `static VisibilityBufferPixel Pack(uint instanceId, uint triangleId, Vector2 bary)` | 86 | summary>打包可见性数据。</summary> |

#### `YamaEngine.Rendering.BinTriangleRef`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SoftwareRasterizer.cs:126`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint TriangleIndex` | 129 | summary>全局三角形索引 (在软件光栅簇三角形列表中)。</summary> |
| `uint ClusterIndex` | 131 | summary>所属簇索引。</summary> |
| `uint InstanceIndex` | 133 | summary>所属实例索引。</summary> |
| `uint PackedMin` | 135 | summary>三角形屏幕包围盒 minXY (打包为 uint16x2)。</summary> |

#### `YamaEngine.Rendering.BinHeader`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SoftwareRasterizer.cs:140`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint TriangleCount` | 143 | summary>此 tile 内三角形数量。</summary> |
| `uint TriangleStart` | 145 | summary>三角形列表在全局 bin buffer 中的起始偏移。</summary> |
| `uint TileX` | 147 | summary>tile X 坐标。</summary> |
| `uint TileY` | 149 | summary>tile Y 坐标。</summary> |

#### `YamaEngine.Rendering.SoftwareRasterCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SoftwareRasterizer.cs:154`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProjMatrix` | 156 |  |
| `Vector3 CameraPos` | 157 |  |
| `uint VisibleClusterCount` | 158 |  |
| `Vector2 InvResolution` | 159 |  |
| `uint TileCountX` | 160 |  |
| `uint TileCountY` | 161 |  |
| `uint FrameIndex` | 162 |  |
| `uint Pad0` | 163 |  |
| `uint Pad1` | 164 |  |
| `uint Pad2` | 165 |  |

#### `YamaEngine.Rendering.AttributeDecodeCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SoftwareRasterizer.cs:170`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 InvViewProjMatrix` | 172 |  |
| `Vector3 CameraPos` | 173 |  |
| `float Pad0` | 174 |  |
| `Vector2 InvResolution` | 175 |  |
| `uint MaterialCount` | 176 |  |
| `uint Pad1` | 177 |  |
| `uint Pad2` | 178 |  |
| `uint Pad3` | 179 |  |
| `uint Pad4` | 180 |  |

### 源文件 `YamaEngine/Rendering/SparseShadowAtlas.cs`

该文件 1180 行；下列 15 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.SparseShadowAtlasConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlas.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>虚拟阴影贴图配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Resolution = 4096` | 33 | summary>虚拟贴图总分辨率（每级级联的最大分辨率边长）。</summary> |
| `int PageSize = 128` | 35 | summary>单个虚拟页的像素尺寸（Page必须是2的幂）。</summary> |
| `int MaxPageCount = 4096` | 37 | summary>最大页数（GPU显存中可驻留的最大Page数）。</summary> |
| `int CascadeCount = 4` | 39 | summary>级联级数（Frustum分割层数）。</summary> |
| `int MaxMipLevels = 5` | 41 | summary>最大Mip级别数（用于Mip Chain）。</summary> |
| `float LightViewDistance = 100.0f` | 43 | summary>光照距离（影响级联分割范围）。</summary> |
| `float CascadeSplitWeight = 0.2f` | 49 | summary>级联分割权重（靠近相机的级联分配更多分辨率）。</summary> |
| `int StreamRequestQueueSize = 256` | 51 | summary>Page流送优先级队列大小。</summary> |
| `bool EnableVisibilityCache = true` | 53 | summary>启用可见性缓存。</summary> |
| `bool EnableHiZDrivenRequests = true` | 55 | summary>启用HiZ驱动的Page请求。</summary> |
| `int PageExpireFrames = 60` | 57 | summary>页面LFU过期帧数。</summary> |
| `float ShadowBias = 0.005f` | 59 | summary>阴影偏差（防止阴影痤疮）。</summary> |
| `float NormalBias = 0.02f` | 61 | summary>法线偏差。</summary> |

#### `YamaEngine.Rendering.VSMPageState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlas.cs:67`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>虚拟阴影页状态。</summary>

#### `YamaEngine.Rendering.VSMPage`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlas.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>单个虚拟页元数据。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PageX` | 83 | summary>页在虚拟贴图中的 X 坐标（Page单位）。</summary> |
| `int PageY` | 85 | summary>页在虚拟贴图中的 Y 坐标（Page单位）。</summary> |
| `int CascadeIndex` | 87 | summary>所属级联索引。</summary> |
| `int MipLevel` | 89 | summary>Mip级别（0=全分辨率, 1=半分辨率, ...）。</summary> |
| `int PhysicalPageIndex` | 91 | summary>页在物理Page池中的索引（-1=未分配）。</summary> |
| `VSMPageState State` | 93 | summary>页当前状态。</summary> |
| `int LastUsedFrame` | 95 | summary>最近使用帧号（用于LFU淘汰）。</summary> |
| `int DirtyReason` | 97 | summary>脏标记原因: 0=无, 1=光源移动, 2=物体移动, 3=相机移动。</summary> |
| `long PageKey` | 100 | summary>生成页的唯一键（用于哈希查找）。</summary> |

#### `YamaEngine.Rendering.PhysicalPageAllocation`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlas.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>物理页池中的页分配信息。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long MappedVirtualPageKey` | 108 | summary>该物理页当前映射到的虚拟页键（-1=空闲）。</summary> |
| `bool IsFree` | 110 | summary>是否空闲。</summary> |

#### `YamaEngine.Rendering.VSMPageTable`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlas.cs:116`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>虚拟阴影贴图页表: 将虚拟Page坐标映射到物理Page索引。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ResidentPageCount` | 125 | summary>当前驻留页数。</summary> |
| `int MaxPhysicalPages` | 128 | summary>最大物理页数。</summary> |
| `VSMPageTable(SparseShadowAtlasConfig config)` | 130 |  |
| `int RequestPage(int pageX, int pageY, int cascadeIndex, int mipLevel, int currentFrame)` | 150 | summary>请求分配一个虚拟页。返回物理Page索引，若池满返回-1。</summary> |
| `void MarkPageResident(long pageKey)` | 199 | summary>标记页为已完成光栅化（Resident）。</summary> |
| `void MarkPageDirty(long pageKey, int reason)` | 209 | summary>标记页为脏（需要重新光栅化）。</summary> |
| `void MarkAllDirty(int reason)` | 220 | summary>标记所有页为脏（光源或相机大幅移动时）。</summary> |
| `int FindPhysicalPage(int pageX, int pageY, int cascadeIndex, int mipLevel)` | 232 | summary>查找虚拟页的物理索引。不存在返回-1。</summary> |
| `List<VSMPage> GetPagesNeedingRasterization()` | 245 | summary>获取当前所有需要光栅化的页列表。</summary> |
| `Vector2 GetClippedRangeUV(Vector2 virtualUV, int cascadeIndex, int mipLevel)` | 289 | summary>获取ClippedRange映射的UV坐标（将虚拟Page坐标映射到[0,1]纹理UV）。</summary> |

#### `YamaEngine.Rendering.CascadeViewInfo`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlas.cs:313`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>单级级联的视图投影矩阵和分割参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 LightViewMatrix` | 316 | summary>光空间视图矩阵。</summary> |
| `Matrix4x4 LightProjMatrix` | 318 | summary>光空间投影矩阵（正交）。</summary> |
| `Matrix4x4 ViewProjMatrix` | 320 | summary>组合的视图投影矩阵。</summary> |
| `float NearZ` | 322 | summary>级联近裁面（视空间Z）。</summary> |
| `float FarZ` | 324 | summary>级联远裁面（视空间Z）。</summary> |
| `float SplitWeight` | 326 | summary>级联分割权重。</summary> |
| `Vector4 UVScaleOffset` | 328 | summary>在虚拟贴图中的UV偏移和缩放。</summary> |

#### `YamaEngine.Rendering.LightViewMatrixCalculation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlas.cs:332`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>从定向光计算级联视图矩阵（CSM改进版: PRD分割）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `LightViewMatrixCalculation(SparseShadowAtlasConfig config)` | 337 |  |
| `CascadeViewInfo[] GetCascades()` | 344 | summary>获取当前帧的级联信息数组。</summary> |
| `void CalculateCascadeMatrices(` | 351 | summary>计算所有级联的视图投影矩阵。</summary> |

#### `YamaEngine.Rendering.RasterizationRequest`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlas.cs:540`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>光栅化请求: 指定哪些Page需要光栅化以及哪些Mesh需要处理。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VSMPage TargetPage` | 543 | summary>目标虚拟页。</summary> |
| `int[] MeshIndices` | 545 | summary>需要光栅化的Mesh索引列表（经过Cluster预剔除）。</summary> |
| `int MeshCount` | 547 | summary>Mesh数量。</summary> |

#### `YamaEngine.Rendering.MeshCluster`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlas.cs:551`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Cluster: 将Mesh按空间分组，用于预计算Page覆盖关系。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 LightSpaceMin` | 554 | summary>Cluster在光空间的AABB。</summary> |
| `float LightSpaceMinW` | 556 | summary>LightSpaceMax padding。</summary> |
| `Vector3 LightSpaceMax` | 557 |  |
| `float LightSpaceMaxW` | 559 | summary>LightSpaceMax padding。</summary> |
| `int TriangleStart` | 561 | summary>Cluster包含的三角形起始索引。</summary> |
| `int TriangleCount` | 563 | summary>Cluster包含的三角形数量。</summary> |
| `long[] CoveredPageKeys` | 565 | summary>预计算的覆盖Page列表（PageKey数组）。</summary> |
| `int CoveredPageCount` | 567 | summary>覆盖Page数量。</summary> |

#### `YamaEngine.Rendering.RasterizationPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlas.cs:571`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>MeshShader驱动的虚拟阴影贴图光栅化管线。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int PendingRequestCount` | 580 | summary>当前帧需要处理的栅格化请求数。</summary> |
| `RasterizationPipeline(SparseShadowAtlasConfig config)` | 582 |  |
| `void BuildClusters(` | 597 | summary>构建Cluster（将场景Mesh按空间分组）。</summary> |
| `void ExecuteRasterization(` | 692 | summary>执行光栅化（VS阶段: 顶点变换，MS阶段: MeshShader分发Page）。</summary> |

#### `YamaEngine.Rendering.VisibilityCache`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlas.cs:795`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>可见性缓存: 记录上帧哪些Page被命中，避免重复请求。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CacheHitCount` | 804 | summary>缓存命中数。</summary> |
| `int CacheMissCount` | 807 | summary>缓存未命中数。</summary> |
| `VisibilityCache(SparseShadowAtlasConfig config)` | 809 |  |
| `void BeginFrame()` | 821 | summary>开始新帧。</summary> |
| `bool IsPageCached(long pageKey)` | 829 | summary>查询Page是否在缓存中（上帧可见）。</summary> |
| `void EndFrame()` | 842 | summary>结束帧: 更新缓存。</summary> |
| `void InvalidateForReason(VSMPageTable pageTable, int reason)` | 854 | summary>设置脏标记: 当光源或物体移动时调用。</summary> |
| `float GetHitRate()` | 865 | summary>获取Page命中率统计。</summary> |

#### `YamaEngine.Rendering.PageStreamRequest`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlas.cs:875`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Page流送请求优先级。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `long PageKey` | 878 | summary>请求的虚拟Page键。</summary> |
| `float Priority` | 880 | summary>优先级值（越大越优先）。</summary> |
| `int Source` | 882 | summary>请求来源: 0=相机可见, 1=HiZ反馈, 2=预取。</summary> |

#### `YamaEngine.Rendering.PageStreaming`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlas.cs:886`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>按需Page流送管理器: 基于优先级队列驱动Page请求。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PageStreaming(SparseShadowAtlasConfig config)` | 892 |  |
| `void EnqueueRequest(long pageKey, float priority, int source)` | 903 | summary>添加Page请求到队列。</summary> |
| `void ProcessQueue(VSMPageTable pageTable, Vector3 cameraPosition)` | 939 | summary>处理队列: 按优先级排序后逐个请求Page分配。</summary> |
| `void HiZDrivenRequests(` | 972 | summary>基于HiZ反馈驱动Page请求。</summary> |

#### `YamaEngine.Rendering.SparseShadowAtlasSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlas.cs:1009`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>虚拟阴影贴图主系统。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CascadeCount` | 1021 | summary>当前帧级联数。</summary> |
| `SparseShadowAtlasSystem(SparseShadowAtlasConfig config)` | 1023 |  |
| `void Update(` | 1046 | summary>更新VSM系统（每帧调用一次）。</summary> |
| `float SampleShadow(Vector3 worldPosition, Vector3 normal, Vector3 lightDirection)` | 1117 | summary>采样阴影值（0=阴影, 1=光照）。</summary> |

#### `YamaEngine.Rendering.VSMCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlas.cs:1160`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 CascadeViewProj0` | 1162 |  |
| `Matrix4x4 CascadeViewProj1` | 1163 |  |
| `Matrix4x4 CascadeViewProj2` | 1164 |  |
| `Matrix4x4 CascadeViewProj3` | 1165 |  |
| `Vector4 CascadeUVScaleOffset0` | 1166 |  |
| `Vector4 CascadeUVScaleOffset1` | 1167 |  |
| `Vector4 CascadeUVScaleOffset2` | 1168 |  |
| `Vector4 CascadeUVScaleOffset3` | 1169 |  |
| `Vector4 CascadeSplitDistances; // .xyz = split0,1,2, .w = far` | 1170 |  |
| `int CascadeCount` | 1171 |  |
| `int PageSize` | 1172 |  |
| `int Resolution` | 1173 |  |
| `int MaxPageCount` | 1174 |  |
| `float ShadowBias` | 1175 |  |
| `float NormalBias` | 1176 |  |
| `int PageTableTextureIndex` | 1177 |  |
| `int PhysicalPagePoolIndex` | 1178 |  |

### 源文件 `YamaEngine/Rendering/SparseShadowAtlases.cs`

该文件 1819 行；下列 21 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Linq`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `static YamaEngine.Rendering.MatrixMath`

#### `YamaEngine.Rendering.VSMConstants`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:39`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>虚拟阴影图全局常量。所有虚拟纹理共享同一套页面尺寸约定。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int VirtualTextureSize = 16384` | 42 | summary>虚拟纹理边长（像素）。16K，与 UE5 默认一致。</summary> |
| `const int PageSize = 128` | 46 | summary>单个页面边长（像素）。128×128 是 UE5 的默认页面大小， |
| `const int PagesPerSideAtMip0 = VirtualTextureSize / PageSize; // 128` | 49 | summary>Mip 0 时每边的页面数 = 16384 / 128 = 128。</summary> |
| `const int PhysicalAtlasSize = 8192` | 52 | summary>物理阴影图集边长（像素）。8K 图集可容纳 (8192/128)^2 = 4096 个物理页面。</summary> |
| `const int PhysicalPagesPerSide = PhysicalAtlasSize / PageSize; // 64` | 55 | summary>物理图集每边的页面数 = 8192 / 128 = 64。</summary> |
| `const int TotalPhysicalPages = PhysicalPagesPerSide * PhysicalPagesPerSide; // 4096` | 58 | summary>物理页面总数 = 64 * 64 = 4096。</summary> |
| `const int PageTableIndexBits = 12` | 62 | summary>页表索引位宽。12 位可寻址 4096 个物理页面，恰好覆盖整个物理图集。 |
| `const uint InvalidPhysicalPage = 0xFFFu; // 4095` | 65 | summary>页表无效哨兵：表示该虚拟页面尚未映射到任何物理页面。</summary> |
| `const int MaxValidPhysicalPageIndex = (int)InvalidPhysicalPage - 1; // 4094` | 68 | summary>有效物理页面索引上界（不含哨兵）。</summary> |
| `const int MaxMipLevels = 8` | 72 | summary>最大 Mip 级数。16384/128=128=2^7，因此 Mip 0..7 共 8 级。 |
| `static int PagesPerSide(int mip)` | 75 | summary>计算给定 Mip 级下虚拟纹理每边的页面数。</summary> |
| `static int VirtualSizeAtMip(int mip)` | 78 | summary>计算给定 Mip 级下虚拟纹理的有效像素边长。</summary> |
| `static int LinearVirtualPageIndex(int mip, int pageX, int pageY)` | 81 | summary>计算 (mip, pageX, pageY) 的线性虚拟页面索引。用于在页表中寻址。</summary> |
| `static int TotalVirtualPages` | 92 | summary>所有 Mip 层级的虚拟页面总数（单个虚拟纹理）。</summary> |

#### `YamaEngine.Rendering.VSMLightType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>虚拟阴影图支持的光源类型。</summary>

#### `YamaEngine.Rendering.PhysicalPageState`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:116`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>物理页面的分配状态。</summary>

#### `YamaEngine.Rendering.SparseShadowAtlasPage`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:135`
- 继承/泛型尾缀：`: IEquatable<SparseShadowAtlasPage>`
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Mip` | 138 | summary>Mip 级别（0 = 最高精度，7 = 最低精度）。</summary> |
| `int PageX` | 140 | summary>该 Mip 下的页面 X 坐标（页面单位，非像素）。</summary> |
| `int PageY` | 142 | summary>该 Mip 下的页面 Y 坐标。</summary> |
| `int LightIndex` | 144 | summary>所属光源索引（用于多光源共享物理图集时区分）。</summary> |
| `int VirtualTextureIndex` | 146 | summary>该页面所属的虚拟纹理实例索引（如方向光的多级 Clipmap）。</summary> |
| `int CubeFace` | 148 | summary>立方体面索引（仅点光源有效，0..5；其它光源为 0）。</summary> |
| `bool Dirty` | 150 | summary>是否需要更新（脏页标记）。光源或物体移动时置位。</summary> |
| `readonly int PixelX` | 153 | summary>页面对应的虚拟纹理像素区域起点 X。</summary> |
| `readonly int PixelY` | 155 | summary>页面对应的虚拟纹理像素区域起点 Y。</summary> |
| `readonly int PagesPerSide` | 158 | summary>该 Mip 下每边的页面数。</summary> |
| `readonly int LinearIndex` | 161 | summary>线性虚拟页面索引（用于页表寻址）。</summary> |
| `SparseShadowAtlasPage(int mip, int pageX, int pageY, int lightIndex, int vtIndex, int cubeFace = 0)` | 163 |  |
| `readonly bool Equals(SparseShadowAtlasPage other)` | 170 |  |
| `override readonly bool Equals(object? obj)` | 175 |  |
| `override readonly int GetHashCode()` | 176 |  |
| `static bool operator ==(SparseShadowAtlasPage a, SparseShadowAtlasPage b)` | 177 |  |
| `static bool operator !=(SparseShadowAtlasPage a, SparseShadowAtlasPage b)` | 178 |  |
| `override readonly string ToString()` | 180 |  |

#### `YamaEngine.Rendering.PhysicalPageAddress`

- 类别：`public readonly struct`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:189`
- 继承/泛型尾缀：`: IEquatable<PhysicalPageAddress>`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int PageX` | 192 | summary>物理图集中的页面 X 坐标（页面单位，0..63）。</summary> |
| `readonly int PageY` | 194 | summary>物理图集中的页面 Y 坐标（0..63）。</summary> |
| `PhysicalPageAddress(int pageX, int pageY)` | 196 |  |
| `int PixelX` | 199 | summary>物理像素起点 X。</summary> |
| `int PixelY` | 201 | summary>物理像素起点 Y。</summary> |
| `uint LinearIndex` | 204 | summary>线性物理页面索引（0..4095），即 12 位页表索引。</summary> |
| `static PhysicalPageAddress FromLinear(uint linear)` | 207 | summary>由 12 位线性索引构造物理页面地址。</summary> |
| `bool Equals(PhysicalPageAddress other)` | 215 |  |
| `override bool Equals(object? obj)` | 216 |  |
| `override int GetHashCode()` | 217 |  |
| `static bool operator ==(PhysicalPageAddress a, PhysicalPageAddress b)` | 218 |  |
| `static bool operator !=(PhysicalPageAddress a, PhysicalPageAddress b)` | 219 |  |
| `override string ToString()` | 221 |  |

#### `YamaEngine.Rendering.PageTableEntry`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:229`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint Packed` | 231 |  |
| `PageTableEntry(uint packed)` | 233 |  |
| `readonly uint PhysicalIndex` | 236 | summary>12 位物理页面索引。0xFFF 表示未映射。</summary> |
| `readonly bool IsValid` | 238 | summary>是否已映射到物理页面。</summary> |
| `readonly int Mip` | 240 | summary>Mip 级别（3 位）。</summary> |
| `readonly uint FrameAge` | 242 | summary>帧龄：自上次使用以来的帧数，用于 LRU 淘汰。</summary> |
| `static PageTableEntry Create(uint physicalIndex, int mip)` | 245 | summary>构造一个有效的页表条目。</summary> |
| `static PageTableEntry Invalid` | 253 | summary>构造一个无效（未映射）的页表条目。</summary> |
| `PageTableEntry IncrementAge()` | 256 | summary>递增帧龄（用于 LRU），保留映射信息。</summary> |
| `PageTableEntry ResetAge()` | 265 | summary>重置帧龄为 0（页面被访问时调用）。</summary> |

#### `YamaEngine.Rendering.PageTable`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:281`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 页表：维护单个虚拟纹理的 虚拟页面 → 物理页面 映射。 / 类似操作系统的页表结构：给定 (mip, pageX, pageY) 查找物理页面地址。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int VirtualTextureIndex` | 286 | summary>该页表所属的虚拟纹理索引。</summary> |
| `int EntryCount` | 288 | summary>页表条目总数（所有 Mip 层级的虚拟页面之和）。</summary> |
| `PageTable(int virtualTextureIndex)` | 290 |  |
| `bool IsMapped(in SparseShadowAtlasPage page)` | 300 | summary>查询虚拟页面是否已映射到物理页面。</summary> |
| `PageTableEntry this[int linearIndex]` | 304 | summary>通过线性索引读写页表条目。</summary> |
| `PageTableEntry this[in SparseShadowAtlasPage page]` | 311 | summary>通过虚拟页面读写页表条目。</summary> |
| `void Map(in SparseShadowAtlasPage page, PhysicalPageAddress physical)` | 318 | summary>建立映射：将虚拟页面绑定到物理页面地址。</summary> |
| `void Unmap(in SparseShadowAtlasPage page)` | 324 | summary>解除映射：将虚拟页面标记为未映射。</summary> |
| `PhysicalPageAddress? Resolve(in SparseShadowAtlasPage page)` | 330 | summary>查找虚拟页面对应的物理页面地址。未映射返回 null。</summary> |
| `void IncrementAllAges()` | 338 | summary>对该页表所有条目递增帧龄（每帧调用一次，用于 LRU）。</summary> |
| `void Touch(in SparseShadowAtlasPage page)` | 345 | summary>重置指定虚拟页面的帧龄（页面被访问时调用）。</summary> |
| `void Clear()` | 352 | summary>清空所有映射。</summary> |

#### `YamaEngine.Rendering.PageAllocator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:368`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 物理页面分配器。管理 8K×8K 物理图集中 4096 个物理页面的分配/回收。 / 采用空闲列表 + LRU（最近最少使用）淘汰策略：

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int AllocatedCount` | 379 | summary>本帧已分配的页面数（统计用）。</summary> |
| `int EvictedCount` | 381 | summary>本帧淘汰的页面数（统计用）。</summary> |
| `PageAllocator()` | 383 |  |
| `PhysicalPageAddress? Allocate(IReadOnlyList<PageTable> pageTables, in SparseShadowAtlasPage requestedPage)` | 403 | summary> |
| `void Free(PhysicalPageAddress addr)` | 465 | summary>释放指定物理页面，归还空闲列表。</summary> |
| `bool IsAllocated(PhysicalPageAddress addr)` | 477 | summary>查询物理页面是否已被分配。</summary> |
| `SparseShadowAtlasPage? GetOwner(PhysicalPageAddress addr)` | 484 | summary>查询物理页面归属的虚拟页面（反向查找）。</summary> |
| `void ResetStats()` | 491 | summary>重置统计计数器（每帧开始调用）。</summary> |
| `void Clear()` | 494 | summary>释放所有物理页面（场景切换时调用）。</summary> |

#### `YamaEngine.Rendering.DirtyPageTracker`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:515`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 脏页跟踪器。当光源移动或场景物体移动时，受影响的虚拟页面被标记为脏， / 在 Pass 3 中重新渲染。避免每帧全量渲染阴影，大幅降低开销。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int DirtyCount` | 522 |  |
| `void MarkDirty(in SparseShadowAtlasPage page)` | 529 | summary>标记单个页面为脏。</summary> |
| `void MarkAllDirty(int virtualTextureIndex, int lightIndex, int cubeFace = 0)` | 541 | summary>标记整个虚拟纹理的所有页面为脏（光源移动/首次分配时）。</summary> |
| `void MarkRangeDirty(int virtualTextureIndex, int lightIndex, int mip,` | 553 | summary>标记光源视锥体覆盖范围内的页面为脏（光源小幅移动时）。</summary> |
| `IReadOnlyList<SparseShadowAtlasPage> GetDirtyPages()` | 567 | summary>获取当前所有脏页（只读快照）。</summary> |
| `void Clear()` | 570 | summary>清空脏页集合（Pass 3 渲染完成后调用）。</summary> |
| `bool IsDirty(in SparseShadowAtlasPage page)` | 577 | summary>页面是否为脏。</summary> |

#### `YamaEngine.Rendering.PhysicalShadowMap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:588`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 物理阴影图集。一张 8K×8K 的深度纹理，按 128×128 页面切分为 64×64=4096 个槽位。 / 所有虚拟纹理的可见页面最终都渲染到此图集的某个槽位。着色时通过页表查找槽位采样。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? DepthAtlas` | 593 | summary>物理深度图集纹理（8K×8K，深度格式）。</summary> |
| `RHIDescriptorHandle DepthSrv` | 595 | summary>深度 SRV（着色阶段采样用）。</summary> |
| `RHIDescriptorHandle DepthDsv` | 597 | summary>深度 DSV（页面渲染写入用，每个页面单独视口）。</summary> |
| `RHIDescriptorHandle ShadowSampler` | 599 | summary>阴影采样器（比较采样）。</summary> |
| `int AtlasSize` | 601 | summary>图集边长。</summary> |
| `PhysicalShadowMap(RHIDevice device)` | 603 |  |
| `RHIViewport GetPageViewport(PhysicalPageAddress addr)` | 631 | summary>计算物理页面对应的物理图集视口（用于 Pass 3 渲染）。</summary> |
| `RHIScissorRect GetPageScissor(PhysicalPageAddress addr)` | 635 | summary>计算物理页面对应的物理图集裁剪矩形。</summary> |
| `void ClearDepth(RHICommandList cmd)` | 639 | summary>清空整个物理图集深度（每帧或按需调用）。</summary> |
| `void Dispose()` | 646 |  |

#### `YamaEngine.Rendering.SparseShadowAtlasCache`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:661`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 虚拟阴影图缓存。封装单个虚拟纹理的页表 + 其页面的 LRU 缓存状态。 / 负责记录哪些页面在本帧被请求（可见）、维护帧龄、与全局页面分配器协作。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PageTable PageTable` | 664 | summary>该虚拟纹理的页表。</summary> |
| `int LightIndex` | 670 | summary>光源索引。</summary> |
| `int VirtualTextureIndex` | 672 | summary>虚拟纹理索引（在光源内的编号，如 Clipmap 层级或立方体面）。</summary> |
| `int CubeFace` | 674 | summary>立方体面（点光源 0..5，其它为 0）。</summary> |
| `SparseShadowAtlasCache(int lightIndex, int vtIndex, int cubeFace = 0)` | 676 |  |
| `void RequestPage(in SparseShadowAtlasPage page)` | 685 | summary>请求一个页面（Pass 2 中根据可见性调用）。</summary> |
| `IReadOnlyCollection<SparseShadowAtlasPage> RequestedPages` | 688 | summary>本帧请求的可见页面（只读）。</summary> |
| `IReadOnlyCollection<SparseShadowAtlasPage> CachedPages` | 691 | summary>已缓存页面集合。</summary> |
| `bool IsCached(in SparseShadowAtlasPage page)` | 694 | summary>页面是否已缓存（已映射到物理页面）。</summary> |
| `void RegisterCached(in SparseShadowAtlasPage page)` | 697 | summary>注册一个新分配的缓存页面。</summary> |
| `void UnregisterCached(in SparseShadowAtlasPage page)` | 704 | summary>注销一个被淘汰的缓存页面。</summary> |
| `void EndFrame()` | 707 | summary>帧结束清理：清空本帧请求集合，递增页表帧龄。</summary> |

#### `YamaEngine.Rendering.DirectionalVSM`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:722`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 方向光 VSM：使用 Clipmap 级联分层。每层一个虚拟纹理，越靠近相机的层覆盖范围越小 / （精度越高），类似传统 CSM 但每层是完整的 16K 虚拟纹理，按需页面化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ClipCount` | 725 | summary>Clipmap 层级数（级联数，通常 4~5）。</summary> |
| `List<SparseShadowAtlasCache> Caches` | 727 | summary>每层的虚拟阴影图缓存。</summary> |
| `float[] SplitDistances` | 729 | summary>每层的视锥分割距离。</summary> |
| `Matrix4x4[] ViewProjections` | 731 | summary>每层的光源 ViewProjection 矩阵。</summary> |
| `int LightIndex` | 733 | summary>光源索引。</summary> |
| `Vector3 LightDirection` | 735 | summary>光源方向。</summary> |
| `DirectionalVSM(int lightIndex, int clipCount)` | 737 |  |

#### `YamaEngine.Rendering.PointVSM`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:752`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 点光源 VSM：立方体贴图虚拟化。6 个面各一个 16K 虚拟纹理。 / 采样时通过立方体面 + 页表查找物理页面。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `List<SparseShadowAtlasCache> Caches` | 755 | summary>6 个面的虚拟阴影图缓存。</summary> |
| `Matrix4x4[] ViewProjections` | 757 | summary>6 个面的 ViewProjection 矩阵。</summary> |
| `int LightIndex` | 759 | summary>光源索引。</summary> |
| `Vector3 LightPosition` | 761 | summary>光源位置。</summary> |
| `float Range` | 763 | summary>光源范围。</summary> |
| `PointVSM(int lightIndex)` | 765 |  |

#### `YamaEngine.Rendering.SpotVSM`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:776`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 聚光灯 VSM：单张 16K 虚拟纹理。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SparseShadowAtlasCache Cache` | 779 | summary>虚拟阴影图缓存。</summary> |
| `Matrix4x4 ViewProjection` | 781 | summary>光源 ViewProjection 矩阵。</summary> |
| `int LightIndex` | 783 | summary>光源索引。</summary> |
| `Vector3 LightPosition` | 785 | summary>光源位置。</summary> |
| `Vector3 LightDirection` | 787 | summary>光源方向。</summary> |
| `SpotVSM(int lightIndex)` | 789 |  |

#### `YamaEngine.Rendering.VSMGpuResources`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:804`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / VSM 系统的全部 GPU 资源。包含物理图集、页表缓冲、页面列表缓冲、 / 常量缓冲以及计算着色器/图形管线状态对象(PSO)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `PhysicalShadowMap? PhysicalMap` | 807 | summary>物理阴影图集。</summary> |
| `RHIBuffer? PageTableBuffer` | 809 | summary>页表结构化缓冲（UAV 读写）。每个虚拟纹理一份；这里合并为大缓冲。</summary> |
| `RHIDescriptorHandle PageTableUav` | 811 | summary>页表 UAV 描述符。</summary> |
| `RHIDescriptorHandle PageTableSrv` | 813 | summary>页表 SRV 描述符（着色阶段只读访问）。</summary> |
| `RHIBuffer? PageRequestBuffer` | 815 | summary>可见页面请求列表缓冲（UAV，Pass 2 填充）。</summary> |
| `RHIDescriptorHandle PageRequestUav` | 816 |  |
| `RHIBuffer? PageRenderTaskBuffer` | 818 | summary>脏页面渲染任务列表缓冲（UAV，Pass 3 消费）。</summary> |
| `RHIDescriptorHandle PageRenderTaskUav` | 819 |  |
| `RHIBuffer? IndirectArgsBuffer` | 821 | summary>间接绘制参数缓冲（Pass 3 间接绘制用）。</summary> |
| `RHIBuffer? VSMConstantsCB` | 823 | summary>VSM 全局常量缓冲。</summary> |
| `RHIPipelineState? PageAllocationPSO` | 825 | summary>页面分配计算 PSO（Pass 2）。</summary> |
| `RHIPipelineState? PageRenderPSO` | 827 | summary>页面渲染图形 PSO（Pass 3，深度写入）。</summary> |
| `RHIRootSignature? PageRenderRootSig` | 829 | summary>页面渲染根签名。</summary> |
| `RHIRootSignature? PageAllocRootSig` | 831 | summary>页面分配计算根签名。</summary> |
| `RHICommandList? ComputeCmdList` | 833 | summary>计算命令列表（异步计算队列）。</summary> |
| `void Dispose()` | 835 |  |

#### `YamaEngine.Rendering.VSMConstantsCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:857`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int VirtualTextureSize` | 860 | summary>虚拟纹理边长（像素）。</summary> |
| `int PageSize` | 862 | summary>页面边长（像素）。</summary> |
| `int PhysicalAtlasSize` | 864 | summary>物理图集边长（像素）。</summary> |
| `int PhysicalPagesPerSide` | 866 | summary>物理图集每边页面数。</summary> |
| `int MaxMipLevels` | 868 | summary>最大 Mip 级数。</summary> |
| `uint InvalidPhysicalPage` | 870 | summary>无效物理页面哨兵。</summary> |
| `int PageTableIndexBits` | 872 | summary>页表索引位宽。</summary> |
| `float Pad0` | 874 | summary>对齐填充。</summary> |
| `Matrix4x4 LightViewProjection` | 876 | summary>光源 ViewProjection 矩阵（当前正在处理的层）。</summary> |
| `Vector3 LightPosition` | 878 | summary>光源位置。</summary> |
| `float LightRange` | 880 | summary>光源范围。</summary> |
| `Vector3 LightDirection` | 882 | summary>光源方向。</summary> |
| `int LightType` | 884 | summary>光源类型（0=方向, 1=点, 2=聚光）。</summary> |
| `static VSMConstantsCB Default` | 886 |  |

#### `YamaEngine.Rendering.VSMPageRenderTask`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:900`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Mip` | 903 | summary>虚拟页面 Mip。</summary> |
| `int PageX` | 905 | summary>虚拟页面 X。</summary> |
| `int PageY` | 907 | summary>虚拟页面 Y。</summary> |
| `int VirtualTextureIndex` | 909 | summary>虚拟纹理索引。</summary> |
| `uint PhysicalPageIndex` | 911 | summary>物理页面线性索引（12 位有效）。</summary> |
| `int CubeFace` | 913 | summary>立方体面。</summary> |
| `int LightIndex` | 915 | summary>光源索引。</summary> |
| `float Pad` | 917 | summary>对齐填充。</summary> |

#### `YamaEngine.Rendering.VSMPageRequest`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:922`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Mip` | 924 |  |
| `int PageX` | 925 |  |
| `int PageY` | 926 |  |
| `int VirtualTextureIndex` | 927 |  |
| `int CubeFace` | 928 |  |
| `int LightIndex` | 929 |  |
| `int LightType` | 930 |  |
| `int Pad` | 931 |  |

#### `YamaEngine.Rendering.VSMStats`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:939`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>VSM 系统每帧统计信息。用于回填 FrameStats 与性能分析。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int RequestedPages` | 942 | summary>本帧请求的可见页面数。</summary> |
| `int AllocatedPages` | 944 | summary>本帧分配的物理页面数。</summary> |
| `int EvictedPages` | 946 | summary>本帧淘汰的物理页面数。</summary> |
| `int RenderedPages` | 948 | summary>本帧渲染的脏页面数。</summary> |
| `int CacheHits` | 950 | summary>当前缓存命中数（已映射无需重分配）。</summary> |
| `float AtlasUtilization` | 952 | summary>物理图集利用率（0..1）。</summary> |
| `bool VSMAvailable` | 954 | summary>VSM 是否可用（硬件支持检查通过）。</summary> |
| `void ApplyTo(FrameStats stats)` | 957 | summary>回填到引擎 FrameStats 的相关字段。</summary> |

#### `YamaEngine.Rendering.IShadowProvider`

- 类别：`public interface`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:972`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 阴影提供者接口。ShadowSystem 通过此接口抽象阴影后端， / VSM 与传统 CSM 均可实现该接口，便于运行时切换与回退。

#### `YamaEngine.Rendering.SparseShadowAtlasManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SparseShadowAtlases.cs:995`
- 继承/泛型尾缀：`: IShadowProvider, IDisposable`
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 虚拟阴影图系统主管理器。实现 <see cref="IShadowProvider"/> 接口， / 作为 <see cref="ShadowSystem"/> 的阴影提供者之一。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 998 |  |
| `bool IsUsingFallback` | 1028 | summary>是否使用 CSM 回退。</summary> |
| `bool IsAvailable` | 1030 | summary>VSM 是否可用。</summary> |
| `SparseShadowAtlasManager(RHIDevice device, ShadowSettings? settings = null)` | 1039 |  |
| `void BuildFrameShadows(IRenderScene scene, RenderCamera camera)` | 1073 | summary>构建当前帧的 VSM 阴影（Pass 1 + Pass 2）。</summary> |
| `void RenderShadowDepth(RHICommandList cmd, IReadOnlyList<RenderMesh> shadowCasters)` | 1097 | summary>记录 VSM 阴影深度渲染（Pass 3）。</summary> |
| `VSMStats GetStats()` | 1114 |  |
| `float SampleShadow(Vector3 worldPos, int lightIndex, int vtIndex, Matrix4x4 vp)` | 1447 | summary> |
| `void EndFrame()` | 1720 | summary>帧结束：各缓存结束帧处理（递增帧龄、清理请求集合）。</summary> |
| `void OnLightMoved(int lightIndex, VSMLightType type)` | 1727 | summary>通知光源移动：标记受影响光源的所有页面为脏。</summary> |
| `void OnObjectMoved()` | 1748 | summary>通知物体移动：标记所有光源的页面为脏（保守策略，可优化为视锥裁剪）。</summary> |
| `void ForceFallback(bool enable)` | 1785 | summary>手动切换到 CSM 回退（调试用）。</summary> |
| `VSMGpuResources? GetGpuResources()` | 1791 | summary>获取 VSM GPU 资源（供外部渲染器绑定 SRV 采样）。</summary> |
| `IReadOnlyList<DirectionalVSM> DirectionalVSMs` | 1794 | summary>获取方向光 VSM 列表（只读）。</summary> |
| `IReadOnlyList<PointVSM> PointVSMs` | 1796 | summary>获取点光源 VSM 列表（只读）。</summary> |
| `IReadOnlyList<SpotVSM> SpotVSMs` | 1798 | summary>获取聚光灯 VSM 列表（只读）。</summary> |
| `void Dispose()` | 1804 |  |

### 源文件 `YamaEngine/Rendering/SubsurfaceScattering.cs`

该文件 830 行；下列 11 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.SSSQualityLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/SubsurfaceScattering.cs:30`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>SSS 渲染质量档位。</summary>

#### `YamaEngine.Rendering.SSSMaterialParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SubsurfaceScattering.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float ScatterRadius` | 50 | summary>散射半径 (世界单位), 控制光线在材质内部扩散的距离。值越大越"软"。</summary> |
| `Vector3 ScatterColor` | 52 | summary>散射颜色 (RGB), 光线在内部散射后的色调 (如皮肤的粉红)。</summary> |
| `Vector3 TransmissionColor` | 54 | summary>透射颜色, 光线穿过薄壁区域时附加的色调 (耳廓的红色)。</summary> |
| `float TransmissionAmount` | 56 | summary>透射强度 (0~1), 背面光照穿透皮肤的可见程度。</summary> |
| `float TransmissionDistortion` | 58 | summary>透射距离衰减 (世界单位), 控制透射随厚度衰减的速率。</summary> |
| `uint MaterialId` | 60 | summary>材质 ID, 用于屏幕空间 Pass 区分需要 SSS 的像素。</summary> |
| `float Curvature` | 62 | summary>表面曲率 (由法线/深度派生), 驱动预积分皮肤 BRDF 查表。</summary> |
| `float FresnelScale` | 64 | summary>菲涅尔缩放, 控制掠射角下的散射衰减。</summary> |
| `float Anisotropy` | 66 | summary>各向异性 (-1~1), 正值沿切线方向拉伸散射, 模拟皮肤纹理。</summary> |
| `static SSSMaterialParams DefaultSkin` | 69 | summary>默认皮肤参数 (中性肤色)。</summary> |
| `static SSSMaterialParams Jade` | 83 | summary>玉石/蜡质参数。</summary> |

#### `YamaEngine.Rendering.SSSLayerParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SubsurfaceScattering.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 109 |  |
| `float ScatterRadius` | 111 | summary>该层散射半径 (世界单位)。</summary> |
| `Vector3 ScatterColor` | 113 | summary>该层散射颜色。</summary> |
| `float Weight` | 115 | summary>该层权重 (各层权重之和应为 1)。</summary> |
| `float Transmission` | 117 | summary>该层透射贡献。</summary> |
| `static SSSLayerParams[] DefaultSkinLayers` | 120 | summary>默认三层皮肤 (表皮/真皮/皮下)。</summary> |

#### `YamaEngine.Rendering.SSSKernelSample`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SubsurfaceScattering.cs:133`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Offset` | 136 | summary>沿采样轴的归一化偏移 (乘以散射半径得到世界偏移)。</summary> |
| `Vector3 Weight` | 138 | summary>该样本颜色权重 (RGB, 已含各颜色通道的不同扩散)。</summary> |
| `int Index` | 140 | summary>样本索引 (调试)。</summary> |

#### `YamaEngine.Rendering.SeparableSSSKernel`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/SubsurfaceScattering.cs:148`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Separable SSS 扩散核生成器。基于 Jimenez 等人的 Separable SSS 方法, / 将径向扩散剖面 (radial diffusion profile) 拟合为若干高斯核的加权和,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Color` | 154 |  |
| `float Variance` | 155 |  |
| `float Weight` | 156 |  |
| `static SSSKernelSample[] Generate(int sampleCount, float scatterRadius, float strength = 1.0f)` | 176 | summary> |
| `static RHIBuffer UploadToGpu(RHIDevice device, SSSKernelSample[] kernel, string name = "SSSKernel")` | 224 | summary> |

#### `YamaEngine.Rendering.BurleySSSMapping`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/SubsurfaceScattering.cs:246`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Burley 参考模型参数映射。 / Burley 2015 (Disney) 次表面模型用物理参数 (单次散射反照率 albedo / 扩散半径 radius)

#### `YamaEngine.Rendering.BurleyProfile`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SubsurfaceScattering.cs:250`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 SingleScatterAlbedo` | 253 | summary>单次散射反照率 (RGB)。</summary> |
| `Vector3 DiffuseRadius` | 255 | summary>扩散半径 (RGB, 每通道不同)。</summary> |
| `float Anisotropy` | 257 | summary>各向异性。</summary> |
| `static SSSMaterialParams FromBurley(in BurleyProfile profile, uint materialId)` | 261 | summary>由 Burley 物理参数生成对应的工程材质参数。</summary> |
| `static BurleyProfile ToBurley(in SSSMaterialParams mat)` | 284 | summary>由工程材质参数反推 Burley 物理参数 (近似)。</summary> |
| `static float EvaluateDiffusionProfile(float r, float s)` | 298 | summary> |

#### `YamaEngine.Rendering.PreintegratedSkinBRDF`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SubsurfaceScattering.cs:313`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 预积分皮肤 BRDF (Preintegrated Skin BRDF)。 / Penner 等人提出: 将皮肤的漫反射预积分到一张 2D LUT,

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Resolution` | 320 | summary>LUT 分辨率 (NoL x Curvature)。</summary> |
| `PreintegratedSkinBRDF(RHIDevice device, int resolution = 256)` | 325 | summary>构造。</summary> |
| `void Build()` | 332 | summary>构建 (或加载) 预积分皮肤 LUT。</summary> |
| `Vector3 Evaluate(float nDotL, float curvature, in SSSMaterialParams mat)` | 354 | summary> |
| `RHIDescriptorHandle LutSrv` | 364 | summary>获取 LUT 的 SRV 描述符句柄 (供着色器绑定)。</summary> |
| `RHITexture? Texture` | 367 | summary>LUT 纹理。</summary> |
| `void Dispose()` | 370 | summary>释放。</summary> |

#### `YamaEngine.Rendering.SSSTransmissionCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SubsurfaceScattering.cs:379`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 TransmissionColor` | 382 | summary>透射颜色。</summary> |
| `float TransmissionAmount` | 384 | summary>透射强度。</summary> |
| `float TransmissionDistortion` | 386 | summary>距离失真系数。</summary> |
| `Vector3 LightDir` | 388 | summary>光线方向 (世界空间)。</summary> |
| `float ShadowAttenuation` | 390 | summary>阴影衰减 (来自阴影贴图)。</summary> |
| `float ThicknessScale` | 392 | summary>厚度缓冲缩放。</summary> |
| `float Pad0, Pad1, Pad2` | 394 | summary>填充对齐。</summary> |

#### `YamaEngine.Rendering.SSSConstantsCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/SubsurfaceScattering.cs:399`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvResolution` | 402 | summary>视口尺寸倒数。</summary> |
| `float ScatterRadius` | 404 | summary>散射半径 (世界单位)。</summary> |
| `uint MaterialIdMask` | 406 | summary>SSS 材质 ID 掩码 (该像素是否需要 SSS)。</summary> |
| `Matrix4x4 ProjMatrix` | 408 | summary>投影矩阵 (用于世界偏移转屏幕偏移)。</summary> |
| `int KernelSampleCount` | 410 | summary>核样本数。</summary> |
| `int PassIndex` | 412 | summary>当前 Pass (0=提取/1=水平/2=垂直/3=合成)。</summary> |
| `int EnableTransmission` | 414 | summary>透射开关。</summary> |
| `int EnableMultiLayer` | 416 | summary>多层 SSS 开关。</summary> |
| `float Anisotropy` | 418 | summary>各向异性。</summary> |
| `float NearZ` | 420 | summary>近裁面。</summary> |
| `float FarZ` | 422 | summary>远裁面。</summary> |
| `float Strength` | 424 | summary>强度缩放。</summary> |
| `float Pad0, Pad1` | 426 | summary>填充。</summary> |

#### `YamaEngine.Rendering.ScreenSpaceSSS`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/SubsurfaceScattering.cs:438`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 屏幕空间次表面散射渲染器 (Screen-Space SSS)。 / 在延迟渲染的 G-Buffer 上执行, 通过 4 个 Pass 完成散射模拟:

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `SSSQualityLevel Quality` | 475 | summary>质量档位。</summary> |
| `PreintegratedSkinBRDF? SkinBRDF` | 477 | summary>预积分皮肤 BRDF。</summary> |
| `int KernelSampleCount` | 479 | summary>扩散核样本数 (由质量决定)。</summary> |
| `ScreenSpaceSSS(RHIDevice device, SSSQualityLevel quality = SSSQualityLevel.High)` | 489 | summary>构造。</summary> |
| `void Initialize(float scatterRadius = 0.012f)` | 497 | summary>初始化: 创建 PSO、根签名、核缓冲。</summary> |
| `void RebuildKernel(float scatterRadius)` | 565 | summary>重建扩散核 (散射半径改变时调用)。</summary> |
| `void Resize(int width, int height)` | 595 | summary>屏幕尺寸变化时重建 SSS 渲染目标。</summary> |
| `void Render(` | 639 | summary> |
| `Vector3 EvaluateMultiLayer(SSSLayerParams[] layers, Vector3 baseColor)` | 789 | summary> |
| `void SetLayers(SSSLayerParams[] layers)` | 806 | summary>设置多层参数。</summary> |
| `SSSLayerParams[] GetLayers()` | 809 | summary>获取多层参数。</summary> |
| `void Dispose()` | 812 | summary>释放所有 GPU 资源。</summary> |

### 源文件 `YamaEngine/Rendering/TemporalAntiAliasing.cs`

该文件 359 行；下列 3 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.TAASettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/TemporalAntiAliasing.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>TAA 配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float HistoryWeight = 0.92f` | 27 | summary>历史帧混合权重 (0~1, 越大越平滑)。</summary> |
| `float MinHistoryWeight = 0.35f` | 29 | summary>最小混合权重 (运动时保留下限)。</summary> |
| `bool UseYCoCg = true` | 31 | summary>是否使用 YCoCg 空间裁剪。</summary> |
| `int ClipMode = 2` | 33 | summary>邻域裁剪模式: 0=None, 1=Clamp, 2=VarianceClip。</summary> |
| `float ClipBoxScale = 1.25f` | 35 | summary>方差裁剪膨胀系数 (越大允许历史偏离越多)。</summary> |
| `float MotionAdaptationSpeed = 2.0f` | 37 | summary>运动适应速度 (历史权重对运动速度的反应)。</summary> |
| `bool EnableSharpening = true` | 39 | summary>启用对比度自适应锐化。</summary> |
| `float SharpenIntensity = 0.25f` | 41 | summary>锐化强度。</summary> |
| `bool EnableStaticBoost = true` | 43 | summary>启用静态像素加强 (对静止场景增加历史权重)。</summary> |
| `float StaticBoost = 0.05f` | 45 | summary>静态像素历史权重加成。</summary> |
| `float VelocityRejectionThreshold = 16.0f` | 47 | summary>运动矢量可信度阈值 (像素)。</summary> |
| `int JitterPhaseCount = 16` | 49 | summary>低差异序列相位数。</summary> |
| `float JitterScale = 0.5f` | 51 | summary>抖动幅度 (子像素, 0.5=半像素)。</summary> |

#### `YamaEngine.Rendering.TAACB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/TemporalAntiAliasing.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProj` | 58 |  |
| `Matrix4x4 PrevViewProj` | 59 |  |
| `Matrix4x4 InvViewProj` | 60 |  |
| `Vector2 JitterOffset` | 61 |  |
| `Vector2 PrevJitterOffset` | 62 |  |
| `Vector2 Resolution` | 63 |  |
| `Vector2 InvResolution` | 64 |  |
| `float HistoryWeight` | 65 |  |
| `float MinHistoryWeight` | 66 |  |
| `float ClipBoxScale` | 67 |  |
| `int UseYCoCg` | 68 |  |
| `int ClipMode` | 69 |  |
| `float MotionAdaptationSpeed` | 70 |  |
| `float VelocityRejectionThreshold` | 71 |  |
| `int EnableSharpening` | 72 |  |
| `float SharpenIntensity` | 73 |  |
| `int EnableStaticBoost` | 74 |  |
| `float StaticBoost` | 75 |  |
| `int FrameIndex` | 76 |  |
| `float Pad0, Pad1` | 77 |  |

#### `YamaEngine.Rendering.TemporalAntiAliasing`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/TemporalAntiAliasing.cs:84`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Temporal Anti-Aliasing 主系统。 / 接收当前帧颜色 + 运动矢量, 输出抗锯齿后的颜色。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TAASettings Settings` | 109 |  |
| `Vector2 CurrentJitter` | 110 |  |
| `int Width` | 111 |  |
| `int Height` | 112 |  |
| `TemporalAntiAliasing(RHIDevice device, TAASettings? settings = null)` | 114 |  |
| `void Initialize(int width, int height)` | 121 | summary>初始化 TAA 资源与管线。</summary> |
| `void Resize(int width, int height)` | 179 | summary>窗口尺寸变化。</summary> |
| `Vector2 GetJitter()` | 187 | summary>获取本帧 Halton 抖动偏移 (用于投影矩阵)。</summary> |
| `Matrix4x4 ApplyJitterToProjection(Matrix4x4 proj)` | 198 | summary>应用抖动到投影矩阵。</summary> |
| `void Resolve(RHICommandList cmdList, RHITexture currentColor, RHITexture motionVectors,` | 216 | summary> |
| `static Vector3 RgbToYCoCg(Vector3 rgb)` | 321 | summary>RGB -> YCoCg 颜色空间转换。</summary> |
| `static Vector3 YCoCgToRgb(Vector3 ycocg)` | 330 | summary>YCoCg -> RGB。</summary> |
| `void ResetHistory(RHICommandList cmdList)` | 337 | summary>重置历史缓冲 (场景切换或剧烈变化时调用)。</summary> |
| `void Dispose()` | 348 | summary>释放资源。</summary> |

### 源文件 `YamaEngine/Rendering/TemporalAntiAliasingV2.cs`

该文件 223 行；下列 5 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.TAAJitterPattern`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/TemporalAntiAliasingV2.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.TAAV2Config`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/TemporalAntiAliasingV2.cs:26`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TAAJitterPattern JitterPattern = TAAJitterPattern.Halton23_8x8` | 28 |  |
| `float JitterStrength = 0.5f` | 29 |  |
| `int HistoryFrames = 8` | 30 |  |
| `float ClampStrength = 0.1f` | 31 |  |
| `bool EnableYCoCgClamp = true` | 32 |  |
| `bool EnableVarianceClamp = true` | 33 |  |
| `float VarianceGamma = 1.0f` | 34 |  |
| `bool EnableGhostRejection = true` | 35 |  |
| `float GhostRejectThreshold = 1.5f` | 36 |  |
| `bool EnableCatmullRom = true` | 37 |  |
| `bool EnableSharpness = true` | 38 |  |
| `float Sharpness = 0.3f` | 39 |  |
| `bool EnablePreExposure = true` | 40 |  |
| `float MaxLuminanceHistory = 16.0f` | 41 |  |
| `bool EnableDisocclusionDetect = true` | 42 |  |
| `float DisocclusionThreshold = 0.05f` | 43 |  |
| `bool EnableNeighborhoodClamp = true` | 44 |  |
| `int ClampNeighborhoodSize = 3` | 45 |  |
| `bool EnableToneMappingIntegration = true` | 46 |  |
| `float MotionVectorScale = 1.0f` | 47 |  |
| `bool EnableDebugDraw = false` | 48 |  |
| `static TAAV2Config Quality` | 50 |  |
| `static TAAV2Config Performance` | 51 |  |

#### `YamaEngine.Rendering.TAAV2CB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/TemporalAntiAliasingV2.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 JitterOffset` | 57 |  |
| `Vector2 InvResolution` | 58 |  |
| `Vector2 InvTexelSize` | 59 |  |
| `float ClampStrength` | 60 |  |
| `float Sharpness` | 61 |  |
| `int HistoryFrame` | 62 |  |
| `int EnableYCoCg` | 63 |  |
| `int EnableGhostReject` | 64 |  |
| `int EnableCatmullRom` | 65 |  |
| `int EnableVarianceClamp` | 66 |  |
| `float VarianceGamma` | 67 |  |
| `float GhostRejectThreshold` | 68 |  |
| `int DebugMode` | 69 |  |
| `Vector2 Pad` | 70 |  |

#### `YamaEngine.Rendering.HaltonSequence`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/TemporalAntiAliasingV2.cs:73`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float Halton(int index, int base_)` | 76 |  |
| `static Vector2 Halton23(int index)` | 91 |  |
| `static readonly Vector2[] JitterGrid8x8 = Generate8x8()` | 97 | summary>预计算 8x8 Halton(2,3) 抖动网格。</summary> |
| `static Vector2 GetJitter(int frameIndex, int patternSize)` | 110 |  |

#### `YamaEngine.Rendering.TemporalAntiAliasingV2`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/TemporalAntiAliasingV2.cs:119`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FrameIndex` | 132 |  |
| `Vector2 CurrentJitter` | 133 |  |
| `RHITexture HistoryColor` | 134 |  |
| `RHITexture ResolvedColor` | 135 |  |
| `TemporalAntiAliasingV2(RHIDevice device, int width, int height, TAAV2Config? config = null)` | 137 |  |
| `Matrix4x4 GetJitteredProjectionMatrix(in Matrix4x4 proj)` | 160 |  |
| `void Resolve(RHITexture currentColor, RHITexture motionVectors)` | 171 |  |
| `void Resize(int width, int height)` | 206 |  |
| `void ResetHistory()` | 214 |  |
| `void Dispose()` | 216 |  |

### 源文件 `YamaEngine/Rendering/TemporalSuperResolution.cs`

该文件 611 行；下列 8 个类型声明。
文件级 using（5）：`System`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.TSRQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolution.cs:24`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>TSR 质量档位。</summary>

#### `YamaEngine.Rendering.TSRBackend`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolution.cs:37`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>放大后端选择。</summary>

#### `YamaEngine.Rendering.TemporalSuperResolutionSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolution.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>TSR 渲染入口参数（HybridLightingRenderer 兼容）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int RenderWidth` | 52 |  |
| `int RenderHeight` | 53 |  |
| `int OutputWidth` | 54 |  |
| `int OutputHeight` | 55 |  |

#### `YamaEngine.Rendering.TSRSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolution.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>TSR 配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TSRBackend Backend = TSRBackend.BuiltIn` | 62 | summary>放大后端。</summary> |
| `TSRQuality Quality = TSRQuality.Quality` | 64 | summary>质量档位。</summary> |
| `float JitterScale = 1.0f` | 68 | summary>抖动幅度 (像素, 0-1)。</summary> |
| `int JitterPhaseCount = 8` | 71 | summary>抖动序列长度。</summary> |
| `float HistoryWeight = 0.9f` | 75 | summary>历史权重基础值 (越大越平滑但鬼影越多)。</summary> |
| `float MinHistoryWeight = 0.4f` | 77 | summary>最小历史权重 (运动剧烈时下限)。</summary> |
| `bool UseYCoCg = true` | 79 | summary>是否使用 YCoCg 颜色空间做时序累积 (更好的色度稳定性)。</summary> |
| `float ClipBoxScale = 1.25f` | 81 | summary>颜色裁箱膨胀因子 (Variance clipping)。</summary> |
| `float SharpeningAmount = 0.35f` | 85 | summary>锐化强度。</summary> |
| `float SharpeningRadius = 1.0f` | 87 | summary>锐化半径。</summary> |
| `float EdgeThreshold = 0.1f` | 89 | summary>边缘感知锐化阈值。</summary> |
| `float AntiAliasingStrength = 1.0f` | 93 | summary>时序抗锯齿强度。</summary> |
| `bool EnableAdaptiveResolution = true` | 97 | summary>启用动态分辨率缩放。</summary> |
| `float TargetFrameRate = 60.0f` | 99 | summary>目标帧率 (Hz)。</summary> |
| `float MinResolutionScale = 0.5f` | 101 | summary>最小内部分辨率比例。</summary> |
| `float MaxResolutionScale = 1.0f` | 103 | summary>最大内部分辨率比例。</summary> |
| `float CurrentResolutionScale = 1.0f` | 105 | summary>当前动态分辨率比例 (运行时更新)。</summary> |
| `void ApplyQualityPreset(TSRQuality q)` | 108 | summary>根据质量档位应用预设。</summary> |

#### `YamaEngine.Rendering.TSRAccumCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolution.cs:127`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewMatrix` | 129 |  |
| `Matrix4x4 ProjMatrix` | 130 |  |
| `Matrix4x4 ViewProjMatrix` | 131 |  |
| `Matrix4x4 PrevViewProjMatrix` | 132 |  |
| `Matrix4x4 InvViewProjMatrix` | 133 |  |
| `Vector3 CameraPos` | 134 |  |
| `float HistoryWeight` | 135 |  |
| `Vector2 InputResolution;   // 低分辨率` | 136 |  |
| `Vector2 OutputResolution;  // 高分辨率` | 137 |  |
| `Vector2 InvInputResolution` | 138 |  |
| `Vector2 InvOutputResolution` | 139 |  |
| `Vector2 Jitter` | 140 |  |
| `Vector2 PrevJitter` | 141 |  |
| `float MinHistoryWeight` | 142 |  |
| `float ClipBoxScale` | 143 |  |
| `int UseYCoCg` | 144 |  |
| `float AntiAliasingStrength` | 145 |  |
| `int FrameIndex` | 146 |  |
| `float DeltaTime` | 147 |  |
| `float Pad0, Pad1` | 148 |  |

#### `YamaEngine.Rendering.TSRUpscaleCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolution.cs:153`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InputResolution` | 155 |  |
| `Vector2 OutputResolution` | 156 |  |
| `Vector2 InvInputResolution` | 157 |  |
| `Vector2 InvOutputResolution` | 158 |  |
| `float SharpeningAmount` | 159 |  |
| `float SharpeningRadius` | 160 |  |
| `float EdgeThreshold` | 161 |  |
| `int UseYCoCg` | 162 |  |
| `float Pad0, Pad1, Pad2` | 163 |  |

#### `YamaEngine.Rendering.ITSRExternalUpscaler`

- 类别：`public interface`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolution.cs:167`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>外部放大器接口 (DLSS/FSR/XeSS 等第三方集成)。</summary>

#### `YamaEngine.Rendering.TemporalSuperResolution`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolution.cs:185`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：21
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 时序超分辨率主系统。负责抖动生成、运动矢量、时序累积、锐化与自适应分辨率。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TSRSettings Settings` | 218 | summary>配置。</summary> |
| `ITSRExternalUpscaler? ExternalUpscaler` | 220 | summary>外部放大器 (若使用)。</summary> |
| `Vector2 CurrentJitter` | 222 | summary>当前抖动偏移。</summary> |
| `int InternalWidth` | 224 | summary>当前内部渲染宽度。</summary> |
| `int InternalHeight` | 226 | summary>当前内部渲染高度。</summary> |
| `int OutputWidth` | 228 | summary>输出宽度。</summary> |
| `int OutputHeight` | 230 | summary>输出高度。</summary> |
| `RHITexture? HistoryTexture` | 232 | summary>历史纹理 (供外部读取)。</summary> |
| `TemporalSuperResolution(RHIDevice device, TSRSettings? settings = null)` | 235 | summary>构造。</summary> |
| `void Initialize(int outputWidth, int outputHeight)` | 242 | summary>初始化 TSR 系统 (创建管线与历史纹理)。</summary> |
| `void Resize(int outputWidth, int outputHeight)` | 312 | summary>窗口尺寸变化时重建资源。</summary> |
| `void UpdateInternalResolution()` | 321 | summary>根据自适应分辨率更新内部渲染尺寸。</summary> |
| `void UpdateAdaptiveResolution(float frameTimeMs)` | 339 | summary> |
| `Vector2 GetJitter()` | 354 | summary>获取本帧抖动偏移 (Halton 序列), 应用于渲染相机投影矩阵。</summary> |
| `Matrix4x4 ApplyJitterToProjection(Matrix4x4 proj)` | 365 | summary>获取带抖动的投影矩阵 (应传入基础投影矩阵)。</summary> |
| `void ComputeMotionVectors(RHICommandList cmdList, RHITexture depthTexture,` | 377 | summary> |
| `void Upscale(RHICommandList cmdList, RHITexture inputColor, RHITexture inputDepth,` | 405 | summary> |
| `void Render(RHICommandList cmdList, RHITexture inputColor, RHITexture inputDepth,` | 442 | summary> |
| `static Vector3 RgbToYCoCg(Vector3 rgb)` | 576 | summary> |
| `static Vector3 YCoCgToRgb(Vector3 ycocg)` | 585 | summary>YCoCg -> RGB。</summary> |
| `void Dispose()` | 595 | summary>释放资源。</summary> |

### 源文件 `YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs`

该文件 863 行；下列 8 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.TSREnhancedQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs:38`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>TSR 增强质量档位。</summary>

#### `YamaEngine.Rendering.TSRUpsampleFilter`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>上采样滤波器类型。</summary>

#### `YamaEngine.Rendering.TSREnhancedConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs:44`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>TSR 增强配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `TSREnhancedQuality Quality = TSREnhancedQuality.Quality` | 46 |  |
| `TSRUpsampleFilter UpsampleFilter = TSRUpsampleFilter.Adaptive` | 47 |  |
| `bool EnableBidirectionalMotion = true` | 50 |  |
| `float VelocityDisocclusionThreshold = 32.0f; // 像素` | 51 |  |
| `float DepthDisocclusionThreshold = 0.1f; // 归一化深度差` | 52 |  |
| `float HighFrequencyThreshold = 0.15f; // 高频检测阈值` | 55 |  |
| `int AdaptiveExtraSamples = 4; // 高频区域额外采样数` | 56 |  |
| `float LanczosWindow = 3.0f; // Lanczos a 参数` | 57 |  |
| `float BicubicB = 0.0f; // B-spline 参数` | 58 |  |
| `float BicubicC = 0.5f; // Catmull-Rom` | 59 |  |
| `float BaseHistoryWeight = 0.9f` | 62 |  |
| `float MinHistoryWeight = 0.4f` | 63 |  |
| `float MinNewFrameWeight = 0.05f` | 64 |  |
| `float MaxNewFrameWeight = 0.2f` | 65 |  |
| `float VelocityWeightScale = 0.02f` | 66 |  |
| `float SharpeningAmount = 0.35f` | 67 |  |
| `float SharpeningRadius = 1.0f` | 68 |  |
| `bool EnableDisocclusionFix = true` | 71 |  |
| `int DisocclusionFilterRadius = 2` | 72 |  |
| `bool UseYCoCg = true` | 75 |  |
| `int JitterPhaseCount = 8` | 78 |  |
| `void ApplyQualityPreset(TSREnhancedQuality q)` | 81 | summary>应用质量预设。</summary> |

#### `YamaEngine.Rendering.YCoCgColorSpace`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs:114`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / YCoCg 色彩空间转换工具。在 YCoCg 空间进行时序累积可避免色度偏移, / 因为亮度 (Y) 通道的高频细节比色度 (Co, Cg) 更重要。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 FromRGB(in Vector3 rgb)` | 117 | summary>RGB → YCoCg。</summary> |
| `static Vector3 ToRGB(in Vector3 ycocg)` | 127 | summary>YCoCg → RGB。</summary> |
| `static Vector3 RGBToYCoCg(in Vector3 rgb)` | 138 | summary>RGB → YCoCg（FromRGB 别名）。</summary> |
| `static Vector3 YCoCgToRGB(in Vector3 ycocg)` | 141 | summary>YCoCg → RGB（ToRGB 别名）。</summary> |
| `static (float Y, float Co, float Cg) ConvertPixel(float r, float g, float b)` | 144 | summary>向量化的 RGB → YCoCg (用于 GPU 着色器参考)。</summary> |

#### `YamaEngine.Rendering.TSRUpsampleFilters`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs:162`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 空间上采样滤波器: 双三次 (Bicubic) 和 Lanczos 实现。 / 提供 CPU 侧参考实现, GPU 着色器使用相同权重公式。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float BicubicWeight(float x, float b, float c)` | 165 | summary>Catmull-Rom 双三次权重函数。</summary> |
| `static float LanczosWeight(float x, float a)` | 177 | summary>Lanczos sinc 权重函数。</summary> |
| `static Vector3 SampleBicubic(in Vector3[,] src, float u, float v, int srcW, int srcH, float b, float c)` | 186 | summary>双三次 4x4 采样 (CPU 参考)。</summary> |
| `static Vector3 SampleLanczos(in Vector3[,] src, float u, float v, int srcW, int srcH, float a)` | 211 | summary>Lanczos 6x6 采样 (CPU 参考)。</summary> |
| `static float DetectHighFrequency(in Vector3[,] src, int x, int y, int w, int h)` | 237 | summary>检测高频区域 (Sobel 边缘检测)。</summary> |

#### `YamaEngine.Rendering.TSRMotionVectorCalculator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs:262`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 运动矢量计算器: 基于深度重新投影生成运动矢量, 支持双向运动。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? MotionVectors` | 272 | summary>运动矢量纹理。</summary> |
| `TSRMotionVectorCalculator(RHIDevice device, TSREnhancedConfig config)` | 274 |  |
| `void Initialize(int width, int height)` | 281 | summary>初始化资源。</summary> |
| `void Calculate(RHICommandList cmdList, RHITexture depthBuffer,` | 306 | summary> |
| `(Vector2 forward, Vector2 backward) ComputeBidirectionalMotion(` | 346 | summary>双向运动: 计算前向和后向运动矢量, 用于亏格检测。</summary> |
| `static Vector3 ReconstructWorldPos(float depth, Vector2 uv, in Matrix4x4 invViewProj)` | 363 | summary>从深度重建世界位置。</summary> |
| `void Dispose()` | 371 |  |

#### `YamaEngine.Rendering.TemporalSuperResolutionEnhanced`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs:387`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 时序超分辨率增强主系统。在低分辨率渲染后, 通过时序累积超采样到高分辨率输出。 / 在 YCoCg 空间工作避免色度偏移, 使用自适应采样和双三次/Lanczos 滤波器。

#### `YamaEngine.Rendering.TSREnhancedConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/TemporalSuperResolutionEnhanced.cs:417`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：45
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProjMatrix` | 419 |  |
| `Matrix4x4 PrevViewProjMatrix` | 420 |  |
| `Matrix4x4 InvViewProjMatrix` | 421 |  |
| `Vector3 CameraPos` | 422 |  |
| `Vector2 InputResolution` | 424 |  |
| `Vector2 OutputResolution` | 425 |  |
| `Vector2 InvInputResolution` | 426 |  |
| `Vector2 InvOutputResolution` | 427 |  |
| `Vector2 Jitter` | 428 |  |
| `Vector2 PrevJitter` | 429 |  |
| `float BaseHistoryWeight` | 430 |  |
| `float MinHistoryWeight` | 431 |  |
| `float MinNewFrameWeight` | 432 |  |
| `float MaxNewFrameWeight` | 433 |  |
| `float VelocityWeightScale` | 434 |  |
| `float VelocityDisocclusionThreshold` | 435 |  |
| `float DepthDisocclusionThreshold` | 436 |  |
| `float SharpeningAmount` | 437 |  |
| `float SharpeningRadius` | 438 |  |
| `float HighFrequencyThreshold` | 439 |  |
| `float LanczosWindow` | 440 |  |
| `float BicubicB` | 441 |  |
| `float BicubicC` | 442 |  |
| `int UseYCoCg` | 443 |  |
| `int UpsampleFilter` | 444 |  |
| `int FrameIndex` | 445 |  |
| `int EnableDisocclusionFix` | 446 |  |
| `TSREnhancedConfig Config` | 451 | summary>配置。</summary> |
| `TSRMotionVectorCalculator MotionCalculator` | 453 | summary>运动矢量计算器。</summary> |
| `int InputWidth` | 455 | summary>输入宽度。</summary> |
| `int InputHeight` | 457 | summary>输入高度。</summary> |
| `int OutputWidth` | 459 | summary>输出宽度。</summary> |
| `int OutputHeight` | 461 | summary>输出高度。</summary> |
| `TemporalSuperResolutionEnhanced(RHIDevice device, TSREnhancedConfig? config = null)` | 463 |  |
| `void Initialize(int inputWidth, int inputHeight, int outputWidth, int outputHeight)` | 471 | summary>初始化系统。</summary> |
| `Vector2 GenerateJitter(int frameIndex)` | 546 | summary>生成 Halton 抖动序列。</summary> |
| `void Update(RHICommandList cmdList, RHITexture inputColor, RHITexture inputDepth,` | 568 | summary>执行完整的 TSR 帧更新。</summary> |
| `float ComputeVelocityAwareWeight(Vector2 velocity, float baseWeight, float minWeight)` | 730 | summary>计算速度感知时序权重。</summary> |
| `float ComputeAdaptiveNewFrameWeight(float luminanceDiff)` | 738 | summary>计算自适应新帧权重 (基于亮度变化, 0.05-0.2)。</summary> |
| `bool IsVelocityInvalid(Vector2 velocity)` | 745 | summary>检测运动矢量失效。</summary> |
| `bool IsDepthInvalid(float currentDepth, float historyDepth)` | 751 | summary>检测深度失效。</summary> |
| `Vector3 BilateralReconstruct(in Vector3[,] colors, in float[,] depths,` | 757 | summary>双边滤波空间重建 (CPU 参考)。</summary> |
| `Vector3 ApplySharpening(in Vector3[,] colors, int x, int y, int w, int h,` | 787 | summary>锐化滤波 (Unsharp Mask)。</summary> |
| `void UpdateConstants(in CameraData camera)` | 812 | summary>上传常量缓冲。</summary> |
| `void Dispose()` | 850 |  |

### 源文件 `YamaEngine/Rendering/TerrainRenderer.cs`

该文件 252 行；下列 3 个类型声明。
文件级 using（3）：`System`, `System.Numerics`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.TerrainRenderer`

- 类别：`public class`
- 声明位置：`YamaEngine/Rendering/TerrainRenderer.cs:11`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：27
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 地形渲染器 — 基于高度图的分块地形渲染。 / 支持LOD、曲面细分、材质混合。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? HeightMap` | 19 |  |
| `int HeightMapResolution` | 20 |  |
| `float HeightScale` | 21 |  |
| `float TerrainSize` | 22 |  |
| `RHITexture? SplatMap` | 25 |  |
| `RHITexture? AlbedoLayer0` | 26 |  |
| `RHITexture? AlbedoLayer1` | 27 |  |
| `RHITexture? AlbedoLayer2` | 28 |  |
| `RHITexture? AlbedoLayer3` | 29 |  |
| `bool UseTessellation` | 32 |  |
| `float TessellationFactor` | 33 |  |
| `float TessellationDistance` | 34 |  |
| `object TerrainRootNode` | 44 | summary>地形根场景节点。</summary> |
| `event Action<object>? OnHeightmapUpdated` | 47 | summary>高度图更新事件。</summary> |
| `bool IsRegistered` | 50 | summary>是否已注册到世界渲染器。</summary> |
| `int VisiblePatchCount` | 53 | summary>可见地形块数量。</summary> |
| `int ChunkSize` | 56 | summary>地形块大小 (米)。</summary> |
| `int MaxLODLevel` | 59 | summary>最大 LOD 级别。</summary> |
| `void UpdateLOD(Vector3 cameraPosition, ViewFrustum viewFrustum)` | 62 | summary>根据相机位置与视锥更新 LOD 选择。</summary> |
| `void CullTerrainPatches(ViewFrustum viewFrustum, SceneCullResult cullResult)` | 70 | summary>对指定视锥执行地形块剔除。</summary> |
| `void RenderGeometryBuffer(RHICommandList commandList, SceneRenderView renderView)` | 76 | summary>录制地形几何缓冲通道命令。</summary> |
| `void RenderShadow(RHICommandList commandList, SceneRenderView shadowView)` | 82 | summary>录制地形阴影通道命令。</summary> |
| `TerrainRenderer(RHIDevice device)` | 87 |  |
| `TerrainRenderer(RHIDevice device, RenderGraph graph) : this(device)` | 93 |  |
| `RenderGraph? RenderGraph` | 99 |  |
| `void Render(RHICommandList cmd, Vector3 cameraPos, Matrix4x4 view, Matrix4x4 proj)` | 143 |  |
| `void Dispose()` | 224 |  |

#### `YamaEngine.Rendering.TerrainVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/TerrainRenderer.cs:234`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 236 |  |
| `Vector3 Normal` | 237 |  |
| `Vector2 UV` | 238 |  |

#### `YamaEngine.Rendering.TerrainConstants`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/TerrainRenderer.cs:241`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProjection` | 243 |  |
| `Vector4 CameraPosition` | 244 |  |
| `float HeightScale` | 245 |  |
| `float TerrainSize` | 246 |  |
| `float TessellationFactor` | 247 |  |
| `float TessellationDistance` | 248 |  |
| `uint UseTessellation` | 249 |  |
| `Vector3 _padding` | 250 |  |

### 源文件 `YamaEngine/Rendering/TerrainShaders.cs`

该文件 140 行；下列 9 个类型声明。

#### `YamaEngine.Rendering.TerrainShaders`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/TerrainShaders.cs:3`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string TerrainVertexShader = @"` | 5 |  |

#### `YamaEngine.Rendering.VSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/TerrainShaders.cs:15`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/TerrainShaders.cs:20`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string TerrainPixelShader = @"` | 48 |  |

#### `YamaEngine.Rendering.PSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/TerrainShaders.cs:49`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string TerrainHullShader = @"` | 78 |  |

#### `YamaEngine.Rendering.HSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/TerrainShaders.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.HSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/TerrainShaders.cs:80`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.HSConstantOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/TerrainShaders.cs:81`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string TerrainDomainShader = @"` | 104 |  |

#### `YamaEngine.Rendering.DSInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/TerrainShaders.cs:105`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.DSOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/TerrainShaders.cs:110`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

### 源文件 `YamaEngine/Rendering/TextureManager.cs`

该文件 506 行；下列 3 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.IO`, `System.Linq`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.TextureFormat`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/TextureManager.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 支持的 GPU 纹理格式。 / /summary>

#### `YamaEngine.Rendering.TextureImportSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/TextureManager.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 纹理导入设置。控制 Mipmap 生成、寻址模式、过滤模式等。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `bool GenerateMips` | 48 | summary>是否生成 Mipmap 链</summary> |
| `int MaxMipLevel` | 51 | summary>最大 Mipmap 级别（0 = 不限）</summary> |
| `RHITextureAddressMode WrapMode` | 54 | summary>纹理寻址模式</summary> |
| `RHIFilter FilterMode` | 57 | summary>纹理过滤模式</summary> |
| `int AnisotropyLevel` | 60 | summary>各向异性过滤级别（1 ~ 16）</summary> |
| `bool sRGB` | 63 | summary>是否存储在 sRGB 空间（用于 Albedo/Color 纹理）</summary> |
| `static TextureImportSettings Default` | 66 | summary>默认导入设置</summary> |

#### `YamaEngine.Rendering.TextureManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/TextureManager.cs:76`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 纹理管理器。负责从磁盘加载图像、上传到 GPU、Mipmap 生成以及生命周期管理。 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float UnusedReleaseThreshold` | 84 | summary>未使用纹理释放阈值（秒）</summary> |
| `int CacheHits` | 87 | summary>缓存命中统计</summary> |
| `int CacheMisses` | 90 | summary>缓存未命中统计</summary> |
| `TextureManager(RHIDevice device)` | 92 |  |
| `RHITexture LoadFromFile(string path, TextureImportSettings? settings = null)` | 105 | summary> |
| `RHITexture CreateFromData(int width, int height, byte[] rgbaData, TextureFormat format = TextureFormat.R8G8B8A8_UNorm, bool generateMips = true, string? name = null)` | 159 | summary> |
| `RHITexture CreateTexture2D(int width, int height, RHIFormat format, byte[] initialData, bool generateMips = true, int maxMipLevel = 0, string? name = null)` | 175 | summary> |
| `static byte[] BoxFilterDownsample(byte[] src, int srcW, int srcH, int dstW, int dstH)` | 251 | summary> |
| `RHITexture? GetCached(string path)` | 326 | summary> |
| `RHIDescriptorHandle? GetCachedSRV(string path)` | 342 | summary> |
| `int ReleaseUnused(float? thresholdSeconds = null)` | 358 | summary> |
| `void AddRef(string path)` | 395 | summary> |
| `void ReleaseRef(string path)` | 407 | summary> |
| `void ClearCache()` | 419 | summary> |
| `(int count, long estimatedBytes) GetStats()` | 434 | summary> |
| `void Dispose()` | 485 |  |
| `string Path = ""` | 498 |  |
| `RHITexture Texture = null!` | 499 |  |
| `RHIDescriptorHandle? SrvHandle` | 500 |  |
| `TextureImportSettings ImportSettings = null!` | 501 |  |
| `DateTime LastAccessTime` | 502 |  |
| `int RefCount` | 503 |  |

### 源文件 `YamaEngine/Rendering/ToneMappingStack.cs`

该文件 255 行；下列 5 个类型声明。
文件级 using（6）：`System`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.ToneMappingMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/ToneMappingStack.cs:29`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.ToneMappingConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ToneMappingStack.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ToneMappingMode Mode = ToneMappingMode.ACES` | 33 |  |
| `float ExposureCompensation = 0.0f` | 34 |  |
| `float PreExposure = 1.0f` | 35 |  |
| `float Gamma = 2.2f` | 36 |  |
| `bool EnableGammaCorrection = true` | 37 |  |
| `float MaxNits = 1000.0f` | 38 |  |
| `float MinNits = 0.005f` | 39 |  |
| `bool OutputHDR = false` | 40 |  |
| `float Contrast = 1.0f` | 41 |  |
| `float Brightness = 1.0f` | 42 |  |
| `float Saturation = 1.0f` | 43 |  |
| `float Temperature = 6500.0f` | 44 |  |
| `float Tint = 0.0f` | 45 |  |
| `bool EnableLuminanceStats = false` | 46 |  |
| `Vector4 CustomCurve = new(0.0f, 0.0f, 0.0f, 1.0f)` | 47 |  |
| `static ToneMappingConfig ACES_Default` | 49 |  |
| `static ToneMappingConfig Filmic` | 50 |  |
| `static ToneMappingConfig Reinhard` | 51 |  |
| `static ToneMappingConfig HDR` | 52 |  |

#### `YamaEngine.Rendering.ToneMappingCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/ToneMappingStack.cs:56`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvResolution` | 58 |  |
| `float ExposureComp` | 59 |  |
| `float PreExposure` | 60 |  |
| `float Gamma` | 61 |  |
| `int Mode` | 62 |  |
| `int EnableGamma` | 63 |  |
| `float MaxNits` | 64 |  |
| `float MinNits` | 65 |  |
| `int OutputHDR` | 66 |  |
| `float Contrast` | 67 |  |
| `float Brightness` | 68 |  |
| `float Saturation` | 69 |  |
| `float Temperature` | 70 |  |
| `float Tint` | 71 |  |
| `Vector4 CustomCurve` | 72 |  |

#### `YamaEngine.Rendering.ToneMappingFunctions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/ToneMappingStack.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>色调映射函数库（CPU 侧，用于工具和验证）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector3 ACESFit(Vector3 x)` | 80 |  |
| `static Vector3 ACESFilmic(Vector3 x)` | 90 |  |
| `static Vector3 Reinhard(Vector3 x)` | 105 |  |
| `static Vector3 ReinhardExtended(Vector3 x, float whitePoint)` | 115 |  |
| `static Vector3 Hable(Vector3 x)` | 126 |  |
| `static Vector3 AgX(Vector3 x)` | 137 |  |
| `static Vector3 UEFourToneMap(Vector3 x)` | 163 |  |
| `static float ComputeLuminance(Vector3 color)` | 177 |  |
| `static Vector3 ApplyExposure(Vector3 color, float exposure)` | 178 |  |

#### `YamaEngine.Rendering.ToneMappingStack`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/ToneMappingStack.cs:181`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `ToneMappingConfig Config` | 192 |  |
| `float AverageLuminance` | 193 |  |
| `float MaxLuminance` | 194 |  |
| `ToneMappingStack(RHIDevice device, int width, int height, ToneMappingConfig? config = null)` | 196 |  |
| `void Execute(RHITexture hdrInput)` | 208 |  |
| `RHITexture GetOutput()` | 225 |  |
| `Vector3 ApplyToneMappingCPU(Vector3 hdr)` | 228 | summary>CPU 侧色调映射（工具用）。</summary> |
| `void Resize(int w, int h)` | 244 |  |
| `void Dispose()` | 253 |  |

### 源文件 `YamaEngine/Rendering/VariableRateShading.cs`

该文件 910 行；下列 9 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.ShadingRate`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/VariableRateShading.cs:41`
- 继承/泛型尾缀：`: byte`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>着色率枚举（和 DX12/Vulkan 对齐）。</summary>

#### `YamaEngine.Rendering.ShadingRateCombiner`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/VariableRateShading.cs:66`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>VRS 组合精度（两个着色率组合时的行为）。</summary>

#### `YamaEngine.Rendering.VRSDriverMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/VariableRateShading.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>VRS 驱动模式。</summary>

#### `YamaEngine.Rendering.VRSConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VariableRateShading.cs:94`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>VRS 配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VRSDriverMode Mode = VRSDriverMode.Auto` | 97 | summary>驱动模式。</summary> |
| `ShadingRate UniformShadingRate = ShadingRate.TwoByTwo` | 100 | summary>统一模式下的固定着色率。</summary> |
| `ShadingRateCombiner PerDrawCombiner = ShadingRateCombiner.Keep` | 103 | summary>Per-draw combiner。</summary> |
| `ShadingRateCombiner PerPrimitiveCombiner = ShadingRateCombiner.Min` | 106 | summary>Per-primitive combiner。</summary> |
| `ShadingRateCombiner TextureCombiner = ShadingRateCombiner.Max` | 109 | summary>纹理驱动 combiner。</summary> |
| `float TextureResolutionScale = 0.25f` | 113 | summary>VRS 纹理分辨率比例（相对于屏幕）。</summary> |
| `bool MotionBased = true` | 116 | summary>是否基于运动矢量降低运动区域的着色率。</summary> |
| `float MotionThreshold = 2.0f` | 119 | summary>运动矢量的阈值（像素/帧），超过此值降低着色率。</summary> |
| `bool DepthEdgeProtection = true` | 122 | summary>是否基于深度不连续性保护边缘。</summary> |
| `float DepthEdgeThreshold = 0.02f` | 125 | summary>深度差阈值。</summary> |
| `bool ContentBased = true` | 128 | summary>是否基于亮度/内容复杂度降低着色率。</summary> |
| `float LuminanceChangeThreshold = 0.05f` | 131 | summary>亮度变化阈值。</summary> |
| `bool ChromaProtection = true` | 134 | summary>是否基于色差保护（VRS 会在低着色率区域产生色差）。</summary> |
| `FoveatedVRSConfig Foveated = new()` | 137 | summary>Foveated 设置。</summary> |
| `ShadingRate MinShadingRate = ShadingRate.TwoByTwo` | 140 | summary>最小着色率（不允许更低）。</summary> |
| `ShadingRate MaxShadingRate = ShadingRate.Full` | 143 | summary>最大着色率（不允许更高）。</summary> |
| `float TargetFrameRate = 60.0f` | 146 | summary>目标帧率（自适应 VRS 用）。</summary> |
| `static VRSConfig Performance` | 149 | summary>性能预设。</summary> |
| `static VRSConfig Balanced` | 161 | summary>平衡预设。</summary> |
| `static VRSConfig Quality` | 174 | summary>质量预设。</summary> |

#### `YamaEngine.Rendering.FoveatedVRSConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VariableRateShading.cs:189`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Foveated VRS 配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float GazeX = 0.5f` | 192 | summary>注视点 X（归一化 0-1）。</summary> |
| `float GazeY = 0.5f` | 195 | summary>注视点 Y（归一化 0-1）。</summary> |
| `float InnerRadius = 0.15f` | 198 | summary>内圈半径（归一化 0-0.5），使用 1x1 着色率。</summary> |
| `float MiddleRadius = 0.35f` | 201 | summary>中圈半径，使用 2x2 着色率。</summary> |
| `float OuterRadius = 0.5f` | 204 | summary>外圈半径，使用 4x4 着色率。</summary> |
| `float TransitionWidth = 0.05f` | 207 | summary>内外圈之间的过渡区域宽度。</summary> |
| `bool UseMouseAsGaze = true` | 210 | summary>是否用鼠标位置驱动注视点（无眼动追踪时）。</summary> |
| `float GazeSmoothing = 0.15f` | 213 | summary>注视点平滑插值速度（0-1，越大越快跟随）。</summary> |
| `ShadingRate InnerRate = ShadingRate.Full` | 216 | summary>内圈着色率。</summary> |
| `ShadingRate MiddleRate = ShadingRate.TwoByTwo` | 219 | summary>中圈着色率。</summary> |
| `ShadingRate OuterRate = ShadingRate.FourByFour` | 222 | summary>外圈着色率。</summary> |
| `static FoveatedVRSConfig Aggressive` | 225 | summary>激进预设（更小的内圈）。</summary> |
| `static FoveatedVRSConfig Balanced` | 236 | summary>平衡预设。</summary> |
| `static FoveatedVRSConfig Quality` | 247 | summary>质量预设（更大的内圈）。</summary> |

#### `YamaEngine.Rendering.VRSTool`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/VariableRateShading.cs:263`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>VRS 工具函数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static (int x, int y) GetShadingRateDimensions(ShadingRate rate)` | 267 |  |
| `static int GetShadingRateArea(ShadingRate rate)` | 281 |  |
| `static ShadingRate Combine(ShadingRate a, ShadingRate b, ShadingRateCombiner combiner)` | 289 |  |
| `static float DistanceToGaze(float px, float py, float gazeX, float gazeY, int width, int height)` | 333 |  |

#### `YamaEngine.Rendering.VRSTextureGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VariableRateShading.cs:352`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：/summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 366 |  |
| `int Height` | 367 |  |
| `int VRSWidth` | 368 |  |
| `int VRSHeight` | 369 |  |
| `ReadOnlySpan<byte> RateTexture` | 370 |  |
| `VRSTextureGenerator(int width, int height, VRSConfig? config = null)` | 372 |  |
| `void Resize(int width, int height)` | 386 | summary>调整大小。</summary> |
| `void UpdateMotionMap(ReadOnlySpan<Vector2> motionVectors, int srcWidth, int srcHeight)` | 400 | summary>更新运动矢量图（从运动矢量纹理降采样）。</summary> |
| `void UpdateDepthMap(ReadOnlySpan<float> depth, int srcWidth, int srcHeight)` | 428 | summary>更新深度图（降采样）。</summary> |
| `void UpdateLuminanceMap(ReadOnlySpan<Vector4> hdrColor, int srcWidth, int srcHeight)` | 447 | summary>更新亮度图（从 HDR 颜色计算）。</summary> |
| `void Generate(float mouseX = -1.0f, float mouseY = -1.0f)` | 471 | summary>生成 VRS 纹理。</summary> |
| `(int full, int oneByTwo, int twoByOne, int twoByTwo, int fourByFour) GetRateDistribution()` | 709 | summary>获取着色率分布统计。</summary> |
| `float EstimateSavings()` | 729 | summary>估算 VRS 节省的像素着色百分比。</summary> |

#### `YamaEngine.Rendering.VariableRateShadingManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VariableRateShading.cs:754`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：/summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VRSConfig Config` | 763 |  |
| `VRSTextureGenerator Generator` | 764 |  |
| `bool HardwareSupported` | 765 |  |
| `bool Enabled` | 766 |  |
| `float CurrentSavings` | 767 |  |
| `VariableRateShadingManager(RHIDevice device, int width, int height, VRSConfig? config = null)` | 769 |  |
| `void Update(float mouseX = -1.0f, float mouseY = -1.0f)` | 804 | summary>更新 VRS（每帧调用）。</summary> |
| `void ApplyShadingRate()` | 816 | summary>在绘制前调用：设置 VRS 状态。</summary> |
| `void ResetShadingRate()` | 831 | summary>在绘制后调用：重置 VRS 状态。</summary> |
| `void AdaptQuality(float currentFrameTimeMs)` | 839 | summary>自适应调整：根据帧率自动降低/提高 VRS 等级。</summary> |
| `void Resize(int width, int height)` | 860 | summary>调整渲染目标大小。</summary> |
| `string GetStats()` | 871 | summary>获取 VRS 统计信息。</summary> |
| `void Dispose()` | 881 |  |

#### `YamaEngine.Rendering.VRSPassCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/VariableRateShading.cs:894`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 InvScreenSize` | 896 |  |
| `float MotionThreshold` | 897 |  |
| `float DepthEdgeThreshold` | 898 |  |
| `float LuminanceThreshold` | 899 |  |
| `float GazeX` | 900 |  |
| `float GazeY` | 901 |  |
| `int Mode` | 902 |  |
| `int InnerRadius` | 903 |  |
| `int MiddleRadius` | 904 |  |
| `int OuterRadius` | 905 |  |
| `int MinRate` | 906 |  |
| `int MaxRate` | 907 |  |
| `Vector2 Pad` | 908 |  |

### 源文件 `YamaEngine/Rendering/VegetationSystem.cs`

该文件 1142 行；下列 16 个类型声明。
文件级 using（6）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.World`

#### `YamaEngine.Rendering.VegetationConstants`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:33`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被系统全局常量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int MaxInstancesPerType = 1 << 20; // ~100 万` | 36 | summary>单类型最大实例数。</summary> |
| `const int MaxVegetationTypes = 64` | 39 | summary>最大植被类型数。</summary> |
| `const int MaxGrassBillboards = 1 << 22; // ~400 万` | 42 | summary>草地最大公告牌数。</summary> |
| `const int DensityMapSize = 1024` | 45 | summary>密度图边长(像素)。</summary> |
| `const int ImposterTextureSize = 512` | 48 | summary>Imposter 八面体贴图分辨率。</summary> |
| `const int ImposterOctahedralSlices = 16` | 51 | summary>Imposter 采样方向数(八面体 = 2 * N)。</summary> |
| `const int LODCount = 4` | 54 | summary>LOD 层数。</summary> |
| `const float GrassMeshDistance = 40.0f` | 57 | summary>草地近距 Mesh 切换距离(米)。</summary> |
| `const float GrassMaxDistance = 250.0f` | 60 | summary>草地最大渲染距离(米)。</summary> |

#### `YamaEngine.Rendering.VegetationLODLevel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:64`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被 LOD 层级。</summary>

#### `YamaEngine.Rendering.WindQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:79`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>风力动画质量档位。</summary>

#### `YamaEngine.Rendering.VegetationInstance`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:104`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector4 PositionSeed` | 107 | summary>世界位置 XYZ + 随机种子 W。</summary> |
| `Vector4 ScaleRotation` | 109 | summary>缩放 XYZ + 旋转(弧度, 绕 Y) W。</summary> |
| `Vector4 ColorHeight` | 111 | summary>颜色乘数 RGB + 高度偏移 A。</summary> |
| `Vector4 WindPhaseLOD` | 113 | summary>风力相位偏移 XYZ + LOD 权重 W。</summary> |
| `readonly Vector3 WorldPosition` | 116 | summary>从实例取世界位置。</summary> |

#### `YamaEngine.Rendering.VegetationDistributionParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:122`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float MinHeight` | 125 | summary>最小出现高度(米)。</summary> |
| `float MaxHeight` | 127 | summary>最大出现高度(米)。</summary> |
| `float MinSlope` | 129 | summary>最小坡度(度)。</summary> |
| `float MaxSlope` | 131 | summary>最大坡度(度)。</summary> |
| `float BaseDensity` | 133 | summary>基础密度(实例/平方米)。</summary> |
| `float DensityMapScale` | 135 | summary>密度图乘数。</summary> |
| `float JitterRadius` | 137 | summary>随机抖动半径(米, 避免网格化)。</summary> |
| `float MinScale` | 139 | summary>缩放范围下限。</summary> |
| `float MaxScale` | 141 | summary>缩放范围上限。</summary> |
| `float ClusterStrength` | 143 | summary>集群强度(0=均匀, 1=强聚集)。</summary> |
| `float _pad0` | 145 | summary>对齐填充。</summary> |
| `float _pad1` | 146 |  |
| `float _pad2` | 147 |  |

#### `YamaEngine.Rendering.VegetationTypeDesc`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:151`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>植被类型描述。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name = ""` | 154 | summary>类型名称。</summary> |
| `int[] MeshIndices = new int[3]` | 156 | summary>LOD0/LOD1/LOD2 三个细节 Mesh 的索引缓冲/顶点缓冲句柄索引。</summary> |
| `int ImposterTextureIndex = -1` | 158 | summary>Imposter 贴图数组索引。</summary> |
| `int MaterialIndex = -1` | 160 | summary>材质索引。</summary> |
| `VegetationDistributionParams Distribution` | 162 | summary>分布参数。</summary> |
| `bool IsGrass` | 164 | summary>是否为草地类型(走草地管线)。</summary> |
| `bool UseMicroCluster` | 166 | summary>是否启用 MicroCluster 近距。</summary> |
| `float WindSensitivity = 1.0f` | 168 | summary>风力敏感度(0=不动, 1=最敏感)。</summary> |
| `float WindRootLockHeight = 2.0f` | 170 | summary>风力根部锁定高度(米, 以下不摆动)。</summary> |
| `float[] LODDistances = new float[3]` | 172 | summary>LOD 切换距离(LOD0->LOD1, LOD1->LOD2, LOD2->Imposter)。</summary> |

#### `YamaEngine.Rendering.VegetationCullCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:181`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 CameraPosition` | 184 | summary>相机位置。</summary> |
| `uint InstanceCount` | 186 | summary>实例总数。</summary> |
| `Matrix4x4 ViewProjection` | 188 | summary>视投影矩阵。</summary> |
| `Vector4 FrustumPlanes0` | 190 | summary>视锥体平面(6 个, 每个 Vector4)。</summary> |
| `Vector4 FrustumPlanes1` | 191 |  |
| `Vector4 FrustumPlanes2` | 192 |  |
| `Vector4 FrustumPlanes3` | 193 |  |
| `Vector4 FrustumPlanes4` | 194 |  |
| `Vector4 FrustumPlanes5` | 195 |  |
| `Vector3 LODDistances` | 197 | summary>LOD 切换距离。</summary> |
| `float MaxDistance` | 199 | summary>最大渲染距离。</summary> |
| `Vector2 ViewportSize` | 201 | summary>视口宽高。</summary> |
| `Vector2 HZBSize` | 203 | summary>HZB 最高 mip 的纹理尺寸。</summary> |
| `uint CullFlags` | 205 | summary>剔除模式标志。</summary> |
| `float _pad0` | 207 | summary>对齐填充。</summary> |
| `float _pad1` | 208 |  |
| `float _pad2` | 209 |  |

#### `YamaEngine.Rendering.WindCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:214`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 WindDirection` | 217 | summary>风向(XZ 平面, 归一化)。</summary> |
| `float WindSpeed` | 219 | summary>风速(米/秒)。</summary> |
| `float WindStrength` | 221 | summary>风力强度。</summary> |
| `float GustFrequency` | 223 | summary>阵风频率。</summary> |
| `float GustAmplitude` | 225 | summary>阵风幅度。</summary> |
| `float Time` | 227 | summary>当前时间(秒)。</summary> |
| `float NoiseTiling` | 229 | summary>风力噪声平铺。</summary> |
| `int WindQuality` | 231 | summary>风力质量档位。</summary> |
| `float _pad0` | 233 | summary>对齐填充。</summary> |
| `float _pad1` | 234 |  |
| `float _pad2` | 235 |  |

#### `YamaEngine.Rendering.VegetationScatterCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:240`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 RegionMin` | 243 | summary>分布区域最小角(世界 XZ)。</summary> |
| `Vector2 RegionMax` | 245 | summary>分布区域最大角(世界 XZ)。</summary> |
| `Vector2 HeightmapOrigin` | 247 | summary>地形高度图世界原点。</summary> |
| `float HeightmapWorldSize` | 249 | summary>地形高度图世界尺寸。</summary> |
| `float HeightRange` | 251 | summary>地形高度范围。</summary> |
| `VegetationDistributionParams Distribution` | 253 | summary>分布参数。</summary> |
| `uint RandomSeed` | 255 | summary>随机种子。</summary> |
| `uint MaxInstances` | 257 | summary>输出实例缓冲最大容量。</summary> |
| `float _pad0` | 259 | summary>对齐填充。</summary> |
| `float _pad1` | 260 |  |

#### `YamaEngine.Rendering.VegetationDensityMap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:272`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 植被密度图: R8 单通道纹理, 控制每种植被在空间上的分布密度。 / 支持运行时绘制编辑(类似地形 Splat 涂抹), 多类型共享一张 RGBA 密度图

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Size` | 275 | summary>密度图边长。</summary> |
| `RHITexture DensityTexture` | 277 | summary>密度图纹理(R8G8B8A8, 4 通道 = 4 种植被)。</summary> |
| `RHIDescriptorHandle DensitySRV` | 279 | summary>SRV 句柄。</summary> |
| `RHIDescriptorHandle DensityUAV` | 281 | summary>UAV 句柄(编辑用)。</summary> |
| `RHIDescriptorHandle DensitySampler` | 283 | summary>采样器句柄。</summary> |
| `Vector2 WorldCenter` | 285 | summary>密度图对应的世界范围(中心 + 半径)。</summary> |
| `float WorldRadius` | 286 |  |
| `VegetationDensityMap(RHIDevice device, int size = VegetationConstants.DensityMapSize)` | 291 |  |
| `Vector2 WorldToUV(Vector3 worldPos)` | 321 | summary>世界坐标 -> 密度图 UV。</summary> |
| `void Dispose()` | 329 | inheritdoc/> |

#### `YamaEngine.Rendering.WindAnimationSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:345`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 风力动画系统: 维护风向/风速/阵风参数, 在 Vertex Shader 端驱动顶点摆动。 / 高质量档使用预烘焙的方向噪声纹理(风场)采样。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer WindCBUpload` | 348 | summary>风力 CB 上传缓冲。</summary> |
| `RHITexture WindFieldTexture` | 350 | summary>风场噪声纹理(2D, R16G16 方向场)。</summary> |
| `RHIDescriptorHandle WindFieldSRV` | 352 | summary>风场 SRV。</summary> |
| `WindCB CurrentWind` | 354 | summary>当前风力参数。</summary> |
| `WindQuality Quality` | 356 | summary>风力质量。</summary> |
| `WindAnimationSystem(RHIDevice device)` | 361 |  |
| `void Update(Vector2 direction, float speed, float strength, float time, float gustFreq = 0.3f, float gustAmp = 0.4f)` | 382 | summary>更新风力参数(由游戏世界天气系统驱动)。</summary> |
| `void Dispose()` | 400 | inheritdoc/> |

#### `YamaEngine.Rendering.VegetationDistributionGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:417`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 植被分布生成器: 在 Compute Shader 上基于密度图 + 地形高度/坡度规则 / 散布实例。使用原子计数器(AtomicCounter)向实例缓冲追加, 支持流式生成。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIPipelineState ScatterPSO` | 420 | summary>散布 PSO。</summary> |
| `RHIRootSignature RootSignature` | 422 | summary>根签名。</summary> |
| `RHIBuffer InstanceCounterBuffer` | 424 | summary>原子计数器缓冲(记录已写入实例数)。</summary> |
| `RHIDescriptorHandle InstanceCounterUAV` | 426 | summary>计数器 UAV。</summary> |
| `RHIBuffer IndirectArgsBuffer` | 428 | summary>间接绘制参数缓冲。</summary> |
| `RHIDescriptorHandle IndirectArgsUAV` | 430 | summary>间接参数 UAV。</summary> |
| `RHIBuffer ScatterCBUpload` | 432 | summary>散布 CB 上传缓冲。</summary> |
| `VegetationDistributionGenerator(RHIDevice device)` | 437 |  |
| `void Scatter(RHICommandList cmd, VegetationTypeDesc type,` | 504 | summary> |
| `void ResetCounter(RHICommandList cmd)` | 545 | summary>重置计数器(重新散布前调用)。</summary> |
| `void Dispose()` | 555 | inheritdoc/> |

#### `YamaEngine.Rendering.VegetationLODManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:576`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / LOD 与剔除管理器: 在 Compute Shader 中对每种植被的实例执行 / 视锥剔除、HZB 遮挡剔除、距离 LOD 选择, 输出每 LOD 的可见实例缓冲

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIPipelineState CullPSO` | 579 | summary>剔除 PSO。</summary> |
| `RHIRootSignature RootSignature` | 581 | summary>根签名。</summary> |
| `RHIBuffer CullCBUpload` | 583 | summary>剔除 CB 上传缓冲。</summary> |
| `RHIBuffer[] VisibleInstanceBuffers` | 585 | summary>每 LOD 的可见实例缓冲(结构化)。</summary> |
| `RHIDescriptorHandle[] VisibleInstanceSRVs` | 587 | summary>每 LOD 可见实例 SRV。</summary> |
| `RHIDescriptorHandle[] VisibleInstanceUAVs` | 589 | summary>每 LOD 可见实例 UAV。</summary> |
| `RHIBuffer[] LODIndirectArgs` | 591 | summary>每 LOD 的间接绘制参数缓冲。</summary> |
| `RHIBuffer[] LODCounters` | 593 | summary>每 LOD 的可见计数器。</summary> |
| `VegetationLODManager(RHIDevice device)` | 598 |  |
| `void Cull(RHICommandList cmd, RHIBuffer inputInstances, uint instanceCount,` | 680 | summary>执行剔除与 LOD 分配。</summary> |
| `static void ExtractFrustumPlanes(Matrix4x4 m, Span<Vector4> planes)` | 732 | summary>从视投影矩阵提取 6 个视锥平面。</summary> |
| `void Dispose()` | 751 | inheritdoc/> |

#### `YamaEngine.Rendering.VegetationImposterGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:775`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 树木 Imposter(八面体公告牌)生成器: 将 3D 树木网格从多个方向离屏渲染到 / 一张八面体贴图数组, 远距时以单四边形采样该贴图, 大幅降低绘制开销。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture ImposterTextureArray` | 778 | summary>Imposter 贴图数组(八面体, 多植被类型)。</summary> |
| `RHIDescriptorHandle[] ImposterRTVs` | 780 | summary>RTV 句柄(用于离屏烘焙)。</summary> |
| `RHIDescriptorHandle ImposterSRV` | 782 | summary>SRV 句柄。</summary> |
| `RHITexture ImposterDepth` | 784 | summary>深度目标(烘焙用)。</summary> |
| `RHIDescriptorHandle ImposterDSV` | 786 | summary>DSV 句柄。</summary> |
| `RHIPipelineState BakePSO` | 788 | summary>烘焙用 PSO。</summary> |
| `RHIPipelineState RenderPSO` | 790 | summary>Imposter 渲染 PSO。</summary> |
| `RHIRootSignature RootSignature` | 792 | summary>根签名。</summary> |
| `VegetationImposterGenerator(RHIDevice device)` | 797 |  |
| `void BakeImposter(RHICommandList cmd, int typeIndex, RHIBuffer meshVB, RHIBuffer meshIB,` | 871 | summary>烘焙指定植被类型的八面体 Imposter。</summary> |
| `void Dispose()` | 898 | inheritdoc/> |

#### `YamaEngine.Rendering.MicroClusterVegetationBridge`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:927`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / MicroCluster 植被集成桥接: 将近距树木注册为 MicroCluster 虚拟几何体, / 获得像素级 LOD 与零绘制提交开销。远距自动回退到 Imposter。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `MicroClusterRenderer? MicroCluster` | 930 | summary>关联的 MicroCluster 渲染器(若存在)。</summary> |
| `Dictionary<int, MicroClusterMeshAsset> RegisteredAssets` | 932 | summary>已注册的植被类型 -> MicroCluster 资产映射。</summary> |
| `bool Enabled` | 934 | summary>是否启用 MicroCluster 植被。</summary> |
| `MicroClusterVegetationBridge(RHIDevice device)` | 939 |  |
| `void RegisterVegetationType(int typeIndex, MicroClusterMeshAsset asset, RHICommandList cmd)` | 945 | summary>注册一种植被类型到 MicroCluster。</summary> |
| `void Update(RHICommandList cmd, Matrix4x4 view, Matrix4x4 proj, Vector3 cameraPos, int width, int height)` | 953 | summary>每帧更新 MicroCluster 剔除与流式(若启用)。</summary> |
| `void Render(RHICommandList cmd, Matrix4x4 viewProj)` | 960 | summary>光栅化 MicroCluster 植被。</summary> |
| `void ProcessStreaming(RHICommandList cmd, Func<uint, byte[]> pageDataProvider)` | 967 | summary>处理页错误流式加载。</summary> |
| `void Dispose()` | 974 | inheritdoc/> |

#### `YamaEngine.Rendering.VegetationSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VegetationSystem.cs:992`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / yama植被系统主类: 统一管理植被类型、密度图、分布生成、风力、 / LOD 剔除、草地、Imposter 与 MicroCluster 集成。与 RHI 完全对接。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDevice Device` | 995 | summary>RHI 设备。</summary> |
| `VegetationDensityMap DensityMap` | 997 | summary>密度图。</summary> |
| `WindAnimationSystem WindSystem` | 999 | summary>风力系统。</summary> |
| `VegetationDistributionGenerator DistributionGenerator` | 1001 | summary>分布生成器。</summary> |
| `VegetationLODManager LODManager` | 1003 | summary>LOD 与剔除管理器。</summary> |
| `VegetationImposterGenerator ImposterGenerator` | 1005 | summary>Imposter 生成器。</summary> |
| `GrassRenderer GrassRenderer` | 1007 | summary>草地渲染器。</summary> |
| `MicroClusterVegetationBridge MicroClusterBridge` | 1009 | summary>MicroCluster 集成桥接。</summary> |
| `List<VegetationTypeDesc> Types` | 1011 | summary>植被类型列表。</summary> |
| `Dictionary<int, RHIBuffer> InstanceBuffers` | 1013 | summary>每类型的实例缓冲。</summary> |
| `Dictionary<int, uint> InstanceCounts` | 1015 | summary>每类型实例计数(CPU 影子)。</summary> |
| `RHIBuffer RenderCBUpload` | 1017 | summary>渲染 CB 上传缓冲。</summary> |
| `VegetationSystem(RHIDevice device)` | 1021 |  |
| `int RegisterType(VegetationTypeDesc type)` | 1035 | summary>注册一种植被类型。</summary> |
| `void ScatterAll(RHICommandList cmd, TerrainHeightmap heightmap,` | 1054 | summary>散布所有植被类型实例(基于密度图与地形规则)。</summary> |
| `void Update(RHICommandList cmd, Vector3 cameraPos, Matrix4x4 view, Matrix4x4 proj,` | 1070 | summary>每帧更新: 风力 + LOD 剔除 + MicroCluster。</summary> |
| `void Render(RHICommandList cmd, RHIDescriptorHandle dsv, RHIDescriptorHandle[] rtvs)` | 1094 | summary>渲染所有植被(由渲染器在 GeometryBuffer Pass 调用)。</summary> |
| `void BakeImposter(RHICommandList cmd, int typeIndex, RHIBuffer meshVB, RHIBuffer meshIB,` | 1117 | summary>烘焙指定类型的 Imposter。</summary> |
| `void Dispose()` | 1126 | inheritdoc/> |

### 源文件 `YamaEngine/Rendering/VirtualGeometry.cs`

该文件 214 行；下列 8 个类型声明。
文件级 using（2）：`System.Numerics`, `YamaEngine.Modeling`

#### `YamaEngine.Rendering.struct`

- 类别：`public readonly record`
- 声明位置：`YamaEngine/Rendering/VirtualGeometry.cs:6`
- 继承/泛型尾缀：`BoundingSphere(Vector3 Center, float Radius)`
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VirtualGeometryAsset`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VirtualGeometry.cs:8`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string MeshAssetPath` | 10 |  |
| `IReadOnlyList<VirtualGeometryCluster> Clusters` | 11 |  |

#### `YamaEngine.Rendering.VirtualGeometryCluster`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VirtualGeometry.cs:14`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Id` | 16 |  |
| `int LodLevel` | 17 |  |
| `int TriangleCount` | 18 |  |
| `int FirstTriangle` | 19 |  |
| `BoundingSphere Bounds` | 20 |  |
| `float GeometricError` | 21 |  |
| `Vector2 ScreenMin` | 22 |  |
| `Vector2 ScreenMax` | 23 |  |
| `float Depth` | 24 |  |

#### `YamaEngine.Rendering.VirtualGeometryBuilder`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/VirtualGeometry.cs:27`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static VirtualGeometryAsset Build(EditableMesh mesh, string meshAssetPath, int maxTrianglesPerCluster = 64)` | 29 |  |

#### `YamaEngine.Rendering.VirtualGeometrySelection`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VirtualGeometry.cs:125`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<VirtualGeometryCluster> SelectedClusters` | 127 |  |
| `int EstimatedTriangleCount` | 128 |  |
| `int LodLevel` | 129 |  |

#### `YamaEngine.Rendering.VirtualGeometryLodSelector`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/VirtualGeometry.cs:132`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static VirtualGeometrySelection Select(VirtualGeometryAsset asset, float cameraDistance, float errorThresholdPixels, int viewportHeight)` | 134 |  |

#### `YamaEngine.Rendering.VirtualGeometryDrawList`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VirtualGeometry.cs:170`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<GpuDrawCommand> Commands` | 172 |  |
| `int InputClusterCount` | 173 |  |
| `int OccludedClusterCount` | 174 |  |
| `int VisibleClusterCount` | 175 |  |

#### `YamaEngine.Rendering.VirtualGeometryDrawListBuilder`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/VirtualGeometry.cs:178`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static VirtualGeometryDrawList Build(VirtualGeometrySelection selection, HzbOcclusionBuffer? hzb, string materialAssetPath)` | 180 |  |

### 源文件 `YamaEngine/Rendering/VisibilityBufferRenderer.cs`

该文件 1661 行；下列 11 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.VisibilityInstanceData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/VisibilityBufferRenderer.cs:55`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 WorldMatrix` | 58 | summary>实例的世界矩阵。</summary> |
| `Matrix4x4 InvWorldMatrix` | 61 | summary>WorldMatrix 的逆。</summary> |
| `uint VertexOffset` | 64 | summary>顶点缓冲起始偏移。</summary> |
| `uint IndexOffset` | 67 | summary>索引缓冲起始偏移。</summary> |
| `uint TriangleCount` | 70 | summary>三角形数量。</summary> |
| `uint MaterialID` | 73 | summary>材质 ID（用于后续 shading）。</summary> |
| `uint InstanceID` | 76 | summary>实例 ID（draw call 内的 index）。</summary> |
| `uint ObjectID` | 79 | summary>对象 ID（用于 picking）。</summary> |
| `uint DoubleSided` | 82 | summary>是否双面渲染。</summary> |
| `uint Pad0, Pad1, Pad2` | 85 | summary>padding 对齐到 16 字节。</summary> |

#### `YamaEngine.Rendering.VisibilityVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/VisibilityBufferRenderer.cs:90`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 92 |  |
| `float Pad0` | 93 |  |
| `Vector3 Normal` | 94 |  |
| `float Pad1` | 95 |  |
| `Vector2 TexCoord` | 96 |  |
| `Vector2 Pad2` | 97 |  |

#### `YamaEngine.Rendering.VisibilityBufferConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VisibilityBufferRenderer.cs:101`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>可见性缓冲渲染配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int TileSize = 8` | 104 | summary>Tile 大小（软件光栅化用）。</summary> |
| `bool EnableBackFaceCulling = true` | 107 | summary>是否启用背面剔除。</summary> |
| `bool EnableNearFarClip = true` | 110 | summary>是否启用近远平面裁剪。</summary> |
| `bool EnableMSAA = false` | 113 | summary>是否启用 subpixel 采样（MSAA）。</summary> |
| `int MSAASampleCount = 1` | 116 | summary>MSAA 采样数（1/2/4/8）。</summary> |
| `bool ConservativeRasterization = false` | 119 | summary>是否使用保守光栅化。</summary> |
| `float ConservativeExpand = 0.5f` | 122 | summary>保守光栅化扩展像素数。</summary> |
| `bool EnableZPrePass = true` | 125 | summary>是否启用深度预 pass（软件 z-prepass）。</summary> |
| `bool EnableHiZ = true` | 128 | summary>是否启用 hierarchical z buffer（加速遮挡剔除）。</summary> |
| `int HiZMaxLevels = 8` | 131 | summary>Hi-Z 最大层级数。</summary> |
| `bool PreferMeshShader = false` | 134 | summary>是否启用 mesh shader 路径（如果硬件支持）。</summary> |
| `int MeshShaderTrisPerGroup = 64` | 137 | summary>Mesh Shader 每组的三角形数。</summary> |
| `VisibilityDebugMode DebugMode = VisibilityDebugMode.None` | 140 | summary>Debug 可视化模式。</summary> |
| `static VisibilityBufferConfig Quality` | 143 | summary>性能预设：高质量（MSAA + 保守光栅化）。</summary> |
| `static VisibilityBufferConfig Performance` | 154 | summary>性能预设：性能优先（关闭 MSAA，tile 较大）。</summary> |
| `static VisibilityBufferConfig SoftwareFallback` | 165 | summary>性能预设：极致性能（软件光栅化 fallback）。</summary> |

#### `YamaEngine.Rendering.VisibilityDebugMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/VisibilityBufferRenderer.cs:177`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>可见性缓冲 Debug 可视化模式。</summary>

#### `YamaEngine.Rendering.SoftwareRasterizer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VisibilityBufferRenderer.cs:197`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：35
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 软件光栅化器：在 CPU 上模拟 GPU 光栅化流程。 / 用于工具预览、验证、fallback。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 212 |  |
| `int Height` | 213 |  |
| `long TotalTriangles` | 214 |  |
| `long VisibleTriangles` | 215 |  |
| `long TotalPixelsShaded` | 216 |  |
| `long TotalPixelsTested` | 217 |  |
| `float AverageOverdraw` | 218 |  |
| `ReadOnlySpan<VisibilityBufferPixel> VisibilityBuffer` | 221 | summary>可见性缓冲像素数据。</summary> |
| `ReadOnlySpan<float> DepthBuffer` | 224 | summary>深度缓冲数据。</summary> |
| `SoftwareRasterizer(int width, int height, VisibilityBufferConfig? config = null)` | 226 |  |
| `SoftwareRasterizer(RHIDevice device)` | 241 |  |
| `void Initialize()` | 245 | summary>初始化（默认空实现，可被后期初始化流程调用）。</summary> |
| `bool IsInitialized` | 248 | summary>是否已初始化 (供 GPU 软件光栅路径查询)。</summary> |
| `void BinAssignPass(RHICommandList cmdList, RHIBuffer? clusterBuffer, SoftwareRasterCB cb)` | 251 | summary>阶段 1: Bin 分配 (GPU 软件光栅路径, 兼容存根)。</summary> |
| `void RasterizePass(RHICommandList cmdList, RHITexture visibilityTexture, RHITexture depthTexture, RHITexture? historyTexture = null)` | 257 | summary>阶段 2: Tile 光栅化 (GPU 软件光栅路径, 兼容存根)。</summary> |
| `void DecodePass(RHICommandList cmdList, RHITexture visibilityTexture, RHITexture[] targets, AttributeDecodeCB cb)` | 263 | summary>阶段 3: 属性解码 (GPU 软件光栅路径, 兼容存根)。</summary> |
| `void Clear()` | 269 | summary>清空缓冲（重置为无几何状态）。</summary> |
| `void Resize(int width, int height)` | 280 | summary>调整缓冲大小。</summary> |
| `static Vector4 TransformToClipSpace(Vector3 position, in Matrix4x4 world, in Matrix4x4 viewProj)` | 296 |  |
| `static Vector3 ClipToNDC(Vector4 clip)` | 304 |  |
| `Vector3 NDCToScreen(Vector3 ndc)` | 312 |  |
| `List<Vector4> ClipNearPlane(Vector4 v0, Vector4 v1, Vector4 v2)` | 330 |  |
| `bool GetScreenBounds(Vector3 s0, Vector3 s1, Vector3 s2, out int minX, out int minY, out int maxX, out int maxY)` | 362 |  |
| `static float EdgeFunction(Vector3 v0, Vector3 v1, float px, float py)` | 386 |  |
| `static float SignedArea2D(Vector3 v0, Vector3 v1, Vector3 v2)` | 395 |  |
| `static Vector3 ComputeBarycentric(Vector3 v0, Vector3 v1, Vector3 v2, float px, float py)` | 405 |  |
| `static Vector3 PerspectiveCorrectBarycentric(Vector3 screenBary, float w0, float w1, float w2)` | 424 |  |
| `void RasterizeTriangle(Vector4 clipV0, Vector4 clipV1, Vector4 clipV2, uint primitiveID, uint instanceID, bool doubleSided)` | 453 | summary> |
| `void RasterizeMesh(` | 723 | summary> |
| `void RasterizeInstances(` | 751 | summary> |
| `float[][] BuildHiZBuffer()` | 770 | summary>构建 Hierarchical Z Buffer，用于遮挡剔除。</summary> |
| `float QueryHiZ(float[][] hiZ, float screenX, float screenY, int level)` | 823 | summary>查询 Hi-Z 在某个屏幕位置的深度（用于遮挡测试）。</summary> |
| `Vector4[] GenerateDebugImage(VisibilityDebugMode mode)` | 844 | summary>生成 Debug 可视化图像（RGBA8）。</summary> |
| `int[] ComputeOverdrawStats()` | 903 | summary>统计 overdraw：每像素被覆盖几次。</summary> |
| `void Dispose()` | 920 |  |

#### `YamaEngine.Rendering.VisibilityBufferRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VisibilityBufferRenderer.cs:937`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 可见性缓冲渲染器：负责整体流程调度。 / 在 GPU 可用时用 mesh shader / 普通顶点管线，否则退化到软件光栅化。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 955 |  |
| `int Height` | 956 |  |
| `VisibilityBufferConfig Config` | 957 |  |
| `IReadOnlyList<VisibilityInstanceData> Instances` | 958 |  |
| `int InstanceCount` | 959 |  |
| `int VertexCount` | 960 |  |
| `int IndexCount` | 961 |  |
| `SoftwareRasterizer SoftwarePath` | 964 | summary>软件光栅化器（仅在软件路径启用时有效）。</summary> |
| `bool UseSoftwarePath` | 967 | summary>是否使用软件光栅化路径。</summary> |
| `VisibilityBufferRenderer(RHIDevice device, int width, int height, VisibilityBufferConfig? config = null)` | 969 |  |
| `void Resize(int width, int height)` | 1051 | summary>调整渲染目标大小。</summary> |
| `uint AddInstance(` | 1086 | summary>添加一个渲染实例。</summary> |
| `void ClearInstances()` | 1119 | summary>清除所有实例。</summary> |
| `VisibilityBufferStats Render(in Matrix4x4 viewProj)` | 1130 | summary>执行可见性缓冲渲染。</summary> |
| `RHITexture Shade(ReadOnlySpan<VisibilityVertex> vertices, ReadOnlySpan<uint> indices,` | 1304 | summary> |
| `VisibilityBufferPixel[] ReadBackVisibility()` | 1341 | summary>读取可见性缓冲回 CPU（用于 picking 等场景）。</summary> |
| `VisibilityBufferPixel Pick(int screenX, int screenY)` | 1356 | summary>Picking：获取屏幕某点的可见性信息。</summary> |
| `RHITexture GetVisibilityTexture()` | 1373 | summary>获取可见性缓冲纹理（GPU 路径）。</summary> |
| `RHITexture GetDepthTexture()` | 1376 | summary>获取深度纹理。</summary> |
| `void Dispose()` | 1378 |  |

#### `YamaEngine.Rendering.VisibilityRenderCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/VisibilityBufferRenderer.cs:1397`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 ViewProj` | 1399 |  |
| `Matrix4x4 InvViewProj` | 1400 |  |
| `uint InstanceCount` | 1401 |  |
| `uint TotalVertexCount` | 1402 |  |
| `uint TotalIndexCount` | 1403 |  |
| `uint Width` | 1404 |  |
| `uint Height` | 1405 |  |
| `uint EnableBackFaceCulling` | 1406 |  |
| `uint ConservativeRaster` | 1407 |  |
| `uint Pad0, Pad1` | 1408 |  |

#### `YamaEngine.Rendering.VisibilityBufferStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/VisibilityBufferRenderer.cs:1416`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>可见性缓冲渲染统计。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int InstanceCount` | 1418 |  |
| `long TriangleCount` | 1419 |  |
| `long VisibleTriangleCount` | 1420 |  |
| `long PixelsShaded` | 1421 |  |
| `long PixelsTested` | 1422 |  |
| `float AverageOverdraw` | 1423 |  |
| `bool UseSoftwarePath` | 1424 |  |
| `double RenderTimeMs` | 1425 |  |
| `override string ToString()` | 1427 |  |

#### `YamaEngine.Rendering.VisibilityAttributeReconstructor`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/VisibilityBufferRenderer.cs:1443`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 可见性缓冲属性重建：从可见性缓冲 + 几何数据重建像素属性。 / 这是可见性缓冲渲染的核心：shading pass 不读 GeometryBuffer，而是从原始几何拉数据。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static VisibilityVertex ReconstructAttributes(` | 1446 | summary>从可见性缓冲像素重建顶点属性。</summary> |
| `static Vector3 ReconstructWorldPos(VisibilityBufferPixel pix,` | 1479 | summary>重建世界坐标。</summary> |
| `static (Vector2 ddx, Vector2 ddy) ReconstructDerivatives(` | 1501 | summary>重建导数（用于 mipmap 选择）。</summary> |

#### `YamaEngine.Rendering.MeshletGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VisibilityBufferRenderer.cs:1526`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Meshlet 生成器：把网格拆分成 meshlet（mesh shader 的工作单元）。 / 每个 meshlet 包含一组三角形和它们引用的顶点。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int MaxVertices = 64` | 1529 | summary>Meshlet 顶点上限。</summary> |
| `const int MaxTriangles = 124; // 用 8-bit 索引所以最多 256 顶点，124 三角形` | 1532 | summary>Meshlet 三角形上限。</summary> |

#### `YamaEngine.Rendering.Meshlet`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/VisibilityBufferRenderer.cs:1536`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `uint VertexOffset` | 1538 |  |
| `uint TriangleOffset` | 1539 |  |
| `uint VertexCount` | 1540 |  |
| `uint TriangleCount` | 1541 |  |
| `uint MeshletID` | 1542 |  |
| `uint Pad0, Pad1, Pad2` | 1543 |  |
| `static (Meshlet[] meshlets, uint[] localVertices, uint8[] localIndices) Generate(` | 1547 | summary>生成 meshlet。</summary> |
| `static (Vector3 center, float radius) ComputeBounds(` | 1632 | summary>计算 meshlet 的包围球。</summary> |

### 源文件 `YamaEngine/Rendering/VolumetricCloudRenderer.cs`

该文件 319 行；下列 5 个类型声明。
文件级 using（7）：`System`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.Core`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.CloudPreset`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/VolumetricCloudRenderer.cs:28`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>云类型预设。</summary>

#### `YamaEngine.Rendering.VolumetricCloudConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VolumetricCloudRenderer.cs:45`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：36
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>体积云配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float CloudBaseHeight = 2000.0f` | 48 |  |
| `float CloudTopHeight = 4000.0f` | 49 |  |
| `float CloudBaseDensity = 0.5f` | 50 |  |
| `float CloudDensityMultiplier = 1.0f` | 51 |  |
| `float CloudCoverage = 0.5f` | 52 |  |
| `float CloudType = 0.5f; // 0=积云 1=层云` | 53 |  |
| `int RayMarchSteps = 64` | 56 |  |
| `int LightMarchSteps = 6` | 57 |  |
| `float MaxRayDistance = 30000.0f` | 58 |  |
| `float RayStepScale = 1.0f` | 59 |  |
| `float NoiseScale = 3.0e-5f` | 62 |  |
| `float DetailNoiseScale = 1.0e-4f` | 63 |  |
| `float CurlNoiseStrength = 0.1f` | 64 |  |
| `float AnvilBias = 0.0f` | 65 |  |
| `int NoiseOctaves = 6` | 66 |  |
| `int DetailOctaves = 4` | 67 |  |
| `float ScatteringG = 0.8f; // 云的前向散射很强` | 70 |  |
| `float AbsorptionCoefficient = 0.003f` | 71 |  |
| `float PowderEffect = 0.3f` | 72 |  |
| `float SilverLiningIntensity = 1.0f` | 73 |  |
| `float MultiScatteringBounces = 2` | 74 |  |
| `float AmbientOcclusionStrength = 0.3f` | 75 |  |
| `float ForwardScattering = 0.6f` | 76 |  |
| `float WindSpeed = 100.0f` | 79 |  |
| `Vector3 WindDirection = new(1, 0, 0.3f)` | 80 |  |
| `float CoverageAnimationSpeed = 0.01f` | 81 |  |
| `float DetailAnimationSpeed = 0.05f` | 82 |  |
| `bool HalfResolution = true` | 85 |  |
| `bool EnableTemporal = true` | 86 |  |
| `float TemporalAlpha = 0.85f` | 87 |  |
| `bool Enable2DLUT = true` | 88 |  |
| `int LUTSize = 128` | 89 |  |
| `CloudPreset Preset = CloudPreset.PartlyCloudy` | 92 |  |
| `static VolumetricCloudConfig Default` | 94 |  |
| `static VolumetricCloudConfig HighQuality` | 95 |  |
| `void ApplyPreset(CloudPreset preset)` | 101 |  |

#### `YamaEngine.Rendering.CloudCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/VolumetricCloudRenderer.cs:130`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：39
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 InvViewProj` | 132 |  |
| `Vector3 CameraPos` | 133 |  |
| `float NearPlane` | 134 |  |
| `Vector2 InvResolution` | 135 |  |
| `float CloudBaseHeight` | 136 |  |
| `float CloudTopHeight` | 137 |  |
| `float CloudThickness; // top - base` | 138 |  |
| `float CloudBaseDensity` | 139 |  |
| `float CloudDensityMul` | 140 |  |
| `float CloudCoverage` | 141 |  |
| `float CloudType` | 142 |  |
| `Vector3 SunDirection` | 143 |  |
| `float SunIntensity` | 144 |  |
| `Vector3 SunColor` | 145 |  |
| `float ScatteringG` | 146 |  |
| `int RayMarchSteps` | 147 |  |
| `int LightMarchSteps` | 148 |  |
| `float Absorption` | 149 |  |
| `float PowderEffect` | 150 |  |
| `float SilverLining` | 151 |  |
| `int MultiScatterBounces` | 152 |  |
| `float AmbientAO` | 153 |  |
| `float ForwardScatter` | 154 |  |
| `float WindSpeed` | 155 |  |
| `Vector3 WindDir` | 156 |  |
| `float Time` | 157 |  |
| `float NoiseScale` | 158 |  |
| `float DetailScale` | 159 |  |
| `float CurlStrength` | 160 |  |
| `float AnvilBias` | 161 |  |
| `int NoiseOctaves` | 162 |  |
| `int DetailOctaves` | 163 |  |
| `int FrameIndex` | 164 |  |
| `float TemporalAlpha` | 165 |  |
| `float MaxRayDist` | 166 |  |
| `int Enable2DLUT` | 167 |  |
| `int LUTSize` | 168 |  |
| `float CoverageAnimSpeed` | 169 |  |
| `float DetailAnimSpeed` | 170 |  |

#### `YamaEngine.Rendering.CloudDensitySampler`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/VolumetricCloudRenderer.cs:178`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：2
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>云密度采样（CPU 参考实现）。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float SampleDensity(` | 181 | summary>多层 FBM 噪声采样云密度。</summary> |
| `static float FBM(Vector3 p, int octaves)` | 218 | summary>FBM（分形布朗运动）噪声。</summary> |

#### `YamaEngine.Rendering.CloudLUTGenerator`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/VolumetricCloudRenderer.cs:264`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>云光照 2D LUT 预计算器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Vector4[] GenerateLightingLUT(` | 267 | summary>生成 2D 光照 LUT (density x light_angle)。</summary> |

### 源文件 `YamaEngine/Rendering/VolumetricClouds.cs`

该文件 113 行；下列 3 个类型声明。

#### `YamaEngine.Rendering.CloudLayerConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/VolumetricClouds.cs:3`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Altitude = 2000, Thickness = 1000` | 5 |  |
| `float Density = 1f, ExtinctionCoeff = 0.2f, ScatteringCoeff = 0.8f` | 6 |  |
| `Vector4 CloudColor = new(1, 1, 1, 1)` | 7 |  |
| `Vector4 AmbientColor = new(0.3f, 0.4f, 0.6f, 1)` | 8 |  |
| `Vector4 SunColor = new(1, 0.95f, 0.85f, 1)` | 9 |  |
| `float Coverage = 0.5f, Sharpness = 0.8f, Crumple = 0.3f` | 10 |  |
| `float WindSpeed = 10, WindDirection = 0` | 11 |  |
| `float SampleCount = 64, MaxSteps = 128` | 12 |  |
| `TextureShape CloudTexture = TextureShape.PerlinWorley` | 13 |  |
| `CloudLayerConfig()` | 14 |  |

#### `YamaEngine.Rendering.TextureShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/VolumetricClouds.cs:17`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.CloudSimulation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VolumetricClouds.cs:19`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CloudLayerConfig Config` | 24 |  |
| `void Tick(float dt)` | 26 |  |
| `float SampleCloudDensity(Vector3 worldPos)` | 28 |  |
| `Vector3 RenderCloud(Vector3 rayOrigin, Vector3 rayDir, float maxDist, Vector3 sunDir, Vector3 sunColor)` | 47 |  |

### 源文件 `YamaEngine/Rendering/VolumetricFogRenderer.cs`

该文件 508 行；下列 9 个类型声明。
文件级 using（6）：`System`, `System.Numerics`, `System.Runtime.CompilerServices`, `System.Runtime.InteropServices`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.VolumetricFogMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/VolumetricFogRenderer.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>体积雾模式。</summary>

#### `YamaEngine.Rendering.FogScatteringModel`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/VolumetricFogRenderer.cs:36`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>雾散射模型。</summary>

#### `YamaEngine.Rendering.VolumetricFogConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VolumetricFogRenderer.cs:53`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：36
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>体积雾配置。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `VolumetricFogMode Mode = VolumetricFogMode.FroxelRayMarch` | 55 |  |
| `FogScatteringModel Scattering = FogScatteringModel.HenyeyGreenstein` | 56 |  |
| `float FogDensity = 0.02f` | 59 |  |
| `Vector3 FogAlbedo = new(0.9f, 0.92f, 0.95f)` | 60 |  |
| `float FogHeightFalloff = 0.05f` | 61 |  |
| `float FogHeightOffset = 0.0f` | 62 |  |
| `float FogStartDistance = 0.0f` | 63 |  |
| `float FogEndDistance = 500.0f` | 64 |  |
| `float MaxOpacity = 0.98f` | 65 |  |
| `int RayMarchSteps = 64` | 68 |  |
| `float MaxTraceDistance = 300.0f` | 69 |  |
| `int FroxelWidth = 160` | 72 |  |
| `int FroxelHeight = 90` | 73 |  |
| `int FroxelDepth = 64` | 74 |  |
| `int EpipolarSamplesPerRay = 32` | 77 |  |
| `int EpipolarRayCount = 64` | 78 |  |
| `float ScatteringG = 0.3f; // 非对称因子 [-1, 1]` | 81 |  |
| `float ScatteringAnisotropy = 0.0f` | 82 |  |
| `float AmbientLightContrib = 0.1f` | 83 |  |
| `bool EnableNoise = true` | 86 |  |
| `float NoiseScale = 5.0f` | 87 |  |
| `float NoiseIntensity = 0.5f` | 88 |  |
| `float NoiseSpeed = 0.1f` | 89 |  |
| `int NoiseOctaves = 4` | 90 |  |
| `bool EnableShadowMap = true` | 93 |  |
| `float ShadowMapJitter = 1.5f` | 94 |  |
| `int MaxVolumetricLights = 4` | 97 |  |
| `float LightShaftIntensity = 1.0f` | 98 |  |
| `bool EnableTemporal = true` | 101 |  |
| `float TemporalAlpha = 0.9f` | 102 |  |
| `bool EnableDebugDraw = false` | 105 |  |
| `int TotalFroxelCount` | 108 | summary>计算 3D 网格总 voxel 数。</summary> |
| `ulong EstimateMemoryBytes()` | 111 | summary>估算显存占用。</summary> |
| `static VolumetricFogConfig Default` | 115 |  |
| `static VolumetricFogConfig Performance` | 117 |  |
| `static VolumetricFogConfig HighQuality` | 123 |  |

#### `YamaEngine.Rendering.FogVolume`

- 类别：`public class`
- 声明位置：`YamaEngine/Rendering/VolumetricFogRenderer.cs:137`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>局部雾体积。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FogVolumeShape Shape = FogVolumeShape.Sphere` | 139 |  |
| `Vector3 Position` | 140 |  |
| `Vector3 Extents = new(10, 10, 10)` | 141 |  |
| `float Density = 0.1f` | 142 |  |
| `Vector3 Color = Vector3.One` | 143 |  |
| `float HeightFalloff = 0.1f` | 144 |  |
| `bool Enabled = true` | 145 |  |
| `float SampleDensity(Vector3 worldPos)` | 148 | summary>计算点是否在体积内以及密度。</summary> |

#### `YamaEngine.Rendering.ScatteringFunctions`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/VolumetricFogRenderer.cs:183`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>体积散射相位函数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static float HenyeyGreenstein(float cosTheta, float g)` | 189 |  |
| `static float DualLobeHG(float cosTheta, float gForward, float gBack, float weight)` | 199 | summary>多 lobes HG（双峰散射）。</summary> |
| `static float Schlick(float cosTheta, float g)` | 207 |  |
| `static float CornetteShank(float cosTheta, float g)` | 217 |  |
| `static float Rayleigh(float cosTheta)` | 228 |  |
| `static float Evaluate(FogScatteringModel model, float cosTheta, float g)` | 234 | summary>统一调用。</summary> |

#### `YamaEngine.Rendering.VolumetricFogCB`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/VolumetricFogRenderer.cs:252`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：30
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 InvViewProj` | 254 |  |
| `Matrix4x4 View` | 255 |  |
| `Matrix4x4 Proj` | 256 |  |
| `Vector3 CameraPos` | 257 |  |
| `float NearPlane` | 258 |  |
| `Vector3 SunDirection` | 259 |  |
| `float SunIntensity` | 260 |  |
| `Vector3 SunColor` | 261 |  |
| `float Pad0` | 262 |  |
| `Vector2 InvResolution` | 263 |  |
| `float FogDensity` | 264 |  |
| `float FogHeightFalloff` | 265 |  |
| `float FogHeightOffset` | 266 |  |
| `float ScatteringG` | 267 |  |
| `float MaxOpacity` | 268 |  |
| `int RayMarchSteps` | 269 |  |
| `int Mode` | 270 |  |
| `int FroxelDepth` | 271 |  |
| `float NoiseScale` | 272 |  |
| `float NoiseIntensity` | 273 |  |
| `float NoiseSpeed` | 274 |  |
| `int NoiseOctaves` | 275 |  |
| `float AmbientLight` | 276 |  |
| `int MaxLights` | 277 |  |
| `float LightShaftIntensity` | 278 |  |
| `int FrameIndex` | 279 |  |
| `float TemporalAlpha` | 280 |  |
| `int EnableTemporal` | 281 |  |
| `Vector4 LightPosRadius0, LightPosRadius1, LightPosRadius2, LightPosRadius3` | 284 |  |
| `Vector4 LightColorIntensity0, LightColorIntensity1, LightColorIntensity2, LightColorIntensity3` | 286 |  |

#### `YamaEngine.Rendering.FroxelGrid`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VolumetricFogRenderer.cs:294`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Froxel（视锥体体素）网格管理。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture? DensityVolume` | 300 |  |
| `RHITexture? LightVolume` | 301 |  |
| `RHITexture? ScatteringVolume` | 302 |  |
| `int Width` | 304 |  |
| `int Height` | 305 |  |
| `int Depth` | 306 |  |
| `int TotalCells` | 307 |  |
| `FroxelGrid(RHIDevice device, int width, int height, int depth)` | 309 |  |
| `void Clear()` | 344 | summary>清除体积数据。</summary> |
| `FroxelToWorldParams ComputeWorldParams(` | 352 | summary>计算 froxel 到世界空间的映射参数。</summary> |
| `void Dispose()` | 376 |  |

#### `YamaEngine.Rendering.FroxelToWorldParams`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/VolumetricFogRenderer.cs:385`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Froxel 到世界空间的映射参数。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Matrix4x4 InvViewProj` | 387 |  |
| `Vector3 CameraPos` | 388 |  |
| `float Near, Far, LogNear, LogRange` | 389 |  |
| `int Width, Height, Depth` | 390 |  |
| `float GetDepth(int zSlice)` | 393 | summary>获取 froxel 中心的世界空间深度（对数分布）。</summary> |
| `Vector3 GetWorldPos(int x, int y, int z)` | 400 | summary>获取 froxel 中心的世界空间位置。</summary> |

#### `YamaEngine.Rendering.EpipolarFogSampler`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VolumetricFogRenderer.cs:426`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>Epipolar 体积雾采样器。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `EpipolarFogSampler(RHIDevice device, int rayCount, int samplesPerRay)` | 433 |  |
| `void SampleEpipolar(` | 457 | summary>沿 epipolar 线采样。</summary> |
| `void Reconstruct(RHITexture output, RHITexture depthBuffer)` | 470 | summary>从 epipolar 图像重建全屏雾。</summary> |
| `static (Vector2 Start, Vector2 End)[] GenerateEpipolarLines(` | 482 | summary>CPU 端 epipolar 线生成。</summary> |

### 源文件 `YamaEngine/Rendering/VolumetricFogSystem.cs`

该文件 922 行；下列 12 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.ECS`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.FogVolumeShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/VolumetricFogSystem.cs:47`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>局部雾体积形状。</summary>

#### `YamaEngine.Rendering.FogDensityFalloff`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/VolumetricFogSystem.cs:58`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>雾密度衰减方式。</summary>

#### `YamaEngine.Rendering.FogBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/VolumetricFogSystem.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>雾体积混合模式。</summary>

#### `YamaEngine.Rendering.VolumetricFogComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/VolumetricFogSystem.cs:88`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 体积雾组件。挂到代表“体积雾实体”的实体上。引擎 ECS 的 AddComponent&lt;T&gt; / 约束为 struct，故本组件为 struct。通常场景中只有一个全局体积雾实体；局部雾

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 91 | summary>所属实体 ID。</summary> |
| `bool Enabled` | 93 | summary>是否启用体积雾。</summary> |
| `float DensityScale` | 95 | summary>全局雾密度倍率。</summary> |
| `Vector3 Scattering` | 97 | summary>雾散射系数（RGB，参与介质对光的散射能力）。</summary> |
| `bool EnableTemporalFilter` | 99 | summary>是否启用时间累积滤波（抑制闪烁）。</summary> |
| `bool EnableBilateralFilter` | 101 | summary>是否启用双边滤波。</summary> |
| `bool EnableVolumetricShadows` | 103 | summary>是否启用体积阴影。</summary> |
| `bool EnableGI` | 105 | summary>是否参与 GI。</summary> |
| `Vector3 FroxelResolution` | 107 | summary>Froxel 网格分辨率（X/Y/Z）。</summary> |

#### `YamaEngine.Rendering.FogMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VolumetricFogSystem.cs:119`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 雾材质。描述参与介质的散射、吸收与发光属性，可由美术配置并复用。散射系数 / 决定“雾把光散向相机的程度”，吸收系数决定“雾吃掉光的程度”，发光用于自发光

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Scattering = new(0.02f, 0.02f, 0.02f)` | 122 | summary>散射系数（RGB，1/米）。白色雾约为 0.01~0.05。</summary> |
| `Vector3 Absorption = new(0.005f, 0.005f, 0.005f)` | 124 | summary>吸收系数（RGB，1/米）。</summary> |
| `float PhaseG = 0.2f` | 126 | summary>相函数不对称参数 g（-1 后向, 0 各向同性, 1 前向）。雾通常略前向。</summary> |
| `Vector3 Emission = Vector3.Zero` | 128 | summary>自发光（RGB，用于发光雾）。</summary> |
| `Vector3 Albedo = new(0.9f, 0.9f, 0.9f)` | 130 | summary>反照率（多次散射的等效反射率）。</summary> |
| `float Extinction` | 133 | summary>消光系数 = 散射 + 吸收（标量近似）。</summary> |
| `Vector3 Transmittance(float distance)` | 136 | summary>Beer-Lambert 透射率。</summary> |
| `float Phase(float cosTheta)` | 143 | summary>Henyey-Greenstein 相函数。</summary> |

#### `YamaEngine.Rendering.LocalFogVolume`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VolumetricFogSystem.cs:170`
- 继承/泛型尾缀：`: FogVolume`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 局部雾体积（雾球/雾盒/雾柱）。支持径向/线性密度衰减、局部颜色覆盖与混合。 / 多个局部雾体积按优先级与混合模式叠加到全局雾之上，常用于篝火烟雾、毒气

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FogDensityFalloff Falloff = FogDensityFalloff.Radial` | 173 | summary>密度衰减方式。</summary> |
| `float FalloffRadius = 5f` | 175 | summary>衰减半径（径向/线性模式的有效范围）。</summary> |
| `bool OverrideColor = true` | 177 | summary>是否启用局部颜色覆盖（覆盖全局雾颜色）。</summary> |
| `float EmissionStrength` | 179 | summary>局部自发光强度。</summary> |
| `Vector3 Size` | 181 | summary>体积的包围尺寸（球用半径、盒用半尺寸等）。</summary> |
| `LocalFogVolume()` | 184 | summary>创建默认雾球。</summary> |
| `new float SampleDensity(Vector3 worldPos)` | 191 | summary>采样世界位置处的密度。</summary> |

#### `YamaEngine.Rendering.ExponentialHeightFog`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VolumetricFogSystem.cs:227`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 指数高度雾。传统全局高度雾：密度随高度指数衰减，越靠近地面越浓。作为体积 / 雾的全局基底，注入到 Froxel 网格的每个单元。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Density = 0.02f` | 230 | summary>雾密度（海平面）。</summary> |
| `float HeightFalloff = 0.5f` | 232 | summary>高度衰减系数（越大雾越集中在低处）。</summary> |
| `float StartHeight = 0f` | 234 | summary>雾起始高度。</summary> |
| `float MaxDistance = 4000f` | 236 | summary>最大距离（米，超出后雾不积分）。</summary> |
| `Vector3 Color = new(0.7f, 0.75f, 0.8f)` | 238 | summary>雾颜色（被太阳/天空照亮后呈现的色调）。</summary> |
| `float ScatteringScale = 1f` | 240 | summary>散射系数倍率。</summary> |
| `bool EnableDirectionalInscatter = true` | 242 | summary>是否启用方向光进气（丁达尔效应）。</summary> |
| `float DirectionalInscatterStrength = 1.0f` | 244 | summary>方向光进气强度。</summary> |
| `float SampleDensity(float worldHeight)` | 247 | summary>采样世界高度处的雾密度：d(h) = density·exp(-(h-start)/falloff)。</summary> |
| `Vector3 SampleTransmittance(float worldHeight, float distance)` | 254 | summary>采样透射率（从起点沿距离积分）。</summary> |

#### `YamaEngine.Rendering.FroxelCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/VolumetricFogSystem.cs:268`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Resolution` | 271 | summary>Froxel 分辨率 X/Y/Z。</summary> |
| `float NearClip` | 273 | summary>视锥近平面。</summary> |
| `float FarClip` | 275 | summary>视锥远平面（雾积分最大距离）。</summary> |
| `float DepthExponent` | 277 | summary>深度分布指数（对数分布参数）。</summary> |
| `Matrix4x4 ViewProjection` | 279 | summary>视投影矩阵。</summary> |
| `Matrix4x4 InvViewProjection` | 281 | summary>逆视投影。</summary> |
| `Vector3 CameraPosition` | 283 | summary>相机位置。</summary> |
| `float Time` | 285 | summary>时间。</summary> |
| `float DensityScale` | 287 | summary>全局密度倍率。</summary> |
| `Vector3 Scattering` | 289 | summary>散射系数。</summary> |
| `Vector3 Absorption` | 291 | summary>吸收系数。</summary> |
| `float PhaseG` | 293 | summary>相函数 g。</summary> |
| `float _pad0` | 295 | summary>对齐。</summary> |
| `float _pad1` | 296 |  |

#### `YamaEngine.Rendering.FogLightCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/VolumetricFogSystem.cs:301`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 DirectionOrPosition` | 304 | summary>光源方向（方向光）或位置（点光/聚光）。</summary> |
| `int Type` | 306 | summary>光源类型（0=方向,1=点,2=聚）。</summary> |
| `Vector3 Color` | 308 | summary>光源颜色。</summary> |
| `float Intensity` | 310 | summary>强度。</summary> |
| `float Range` | 312 | summary>范围（点光/聚光）。</summary> |
| `float InnerConeCos` | 314 | summary>内锥角（聚光，余弦）。</summary> |
| `float OuterConeCos` | 316 | summary>外锥角（聚光，余弦）。</summary> |
| `int ShadowMapIndex` | 318 | summary>阴影 SRV 索引。</summary> |
| `Matrix4x4 ShadowMatrix` | 320 | summary>光空间矩阵（方向光/聚光阴影用）。</summary> |
| `float _pad0` | 322 | summary>对齐。</summary> |

#### `YamaEngine.Rendering.VolumetricFogRenderCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/VolumetricFogSystem.cs:327`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Resolution` | 330 | summary>Froxel 分辨率。</summary> |
| `Matrix4x4 ViewProjection` | 332 | summary>视投影矩阵。</summary> |
| `Matrix4x4 InvViewProjection` | 334 | summary>逆视投影。</summary> |
| `Vector3 CameraPosition` | 336 | summary>相机位置。</summary> |
| `float NearClip` | 338 | summary>近平面。</summary> |
| `float FarClip` | 340 | summary>远平面。</summary> |
| `float DepthExponent` | 342 | summary>深度分布指数。</summary> |
| `float Time` | 344 | summary>时间。</summary> |
| `float TemporalBlend` | 346 | summary>时间累积混合因子。</summary> |
| `float BilateralRadius` | 348 | summary>双边滤波半径。</summary> |
| `float _pad0` | 350 | summary>对齐。</summary> |

#### `YamaEngine.Rendering.VolumetricFogRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VolumetricFogSystem.cs:363`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：34
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 体积雾渲染器。基于 Froxel 化的参与介质渲染：把视锥体离散为 3D 网格，逐 / Froxel 累计密度与散射光，再沿视线积分得到最终雾颜色与不透明度。支持体积

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 FroxelResolution = new(160, 90, 64)` | 370 | summary>Froxel 分辨率。</summary> |
| `RHITexture? FroxelGrid` | 372 | summary>Froxel 密度+散射 3D 纹理（RGBA16F：RGB=散射光, A=密度）。</summary> |
| `RHIDescriptorHandle FroxelSRV` | 374 | summary>Froxel SRV。</summary> |
| `RHIDescriptorHandle FroxelUAV` | 376 | summary>Froxel UAV。</summary> |
| `RHITexture? HistoryGrid` | 378 | summary>历史缓冲（时间累积）。</summary> |
| `RHIDescriptorHandle HistorySRV` | 380 | summary>历史 SRV。</summary> |
| `RHIDescriptorHandle HistoryUAV` | 382 | summary>历史 UAV。</summary> |
| `RHITexture? FilteredGrid` | 384 | summary>滤波后结果 3D 纹理（最终雾 LUT）。</summary> |
| `RHIDescriptorHandle FilteredSRV` | 386 | summary>滤波结果 SRV（供场景着色采样）。</summary> |
| `readonly ExponentialHeightFog HeightFog = new()` | 411 | summary>全局指数高度雾（基底）。</summary> |
| `readonly List<LocalFogVolume> LocalVolumes = new()` | 413 | summary>已注册的局部雾体积。</summary> |
| `bool EnableTemporalFilter = true` | 415 | summary>是否启用时间累积。</summary> |
| `bool EnableBilateralFilter = true` | 417 | summary>是否启用双边滤波。</summary> |
| `bool EnableVolumetricShadows = true` | 419 | summary>是否启用体积阴影。</summary> |
| `bool EnableGI = true` | 421 | summary>是否参与 GI。</summary> |
| `float TemporalBlend = 0.1f` | 423 | summary>时间累积混合因子（0=完全用历史, 1=完全用当前）。</summary> |
| `float BilateralRadius = 2f` | 425 | summary>双边滤波半径（Froxel 数）。</summary> |
| `Matrix4x4 ViewProjection` | 427 | summary>当前帧的视投影矩阵（用于重投影）。</summary> |
| `Matrix4x4 PrevViewProjection` | 429 | summary>上一帧视投影矩阵。</summary> |
| `VolumetricFogRenderer(RHIDevice device, AtmosphereRenderer? atmosphere = null)` | 432 | summary>构造，绑定设备与大气渲染器（可选，用于大气散射贡献）。</summary> |
| `void Initialize()` | 439 | summary>初始化 Froxel 网格与 PSO。</summary> |
| `void RegisterLocalVolume(LocalFogVolume volume)` | 598 | summary>注册局部雾体积。</summary> |
| `bool UnregisterLocalVolume(LocalFogVolume volume)` | 600 | summary>注销局部雾体积。</summary> |
| `float SampleWorldDensity(Vector3 worldPos)` | 605 | summary>采样世界位置处的总雾密度（高度雾 + 局部雾）。</summary> |
| `void InjectDensity(RHICommandList cmd, in Matrix4x4 viewProj, in Matrix4x4 invViewProj, Vector3 cameraPos, float near, float far, float time)` | 618 | summary> |
| `void IntegrateLights(RHICommandList cmd, FogLightCB[] lights, RHIDescriptorHandle[] shadowSRVs)` | 649 | summary> |
| `void InjectGI(RHICommandList cmd, RHIDescriptorHandle giIrradianceSRV)` | 675 | summary>GI 注入阶段：采样 ProbeField 探针辐照度，把反弹光散射进雾。</summary> |
| `void InjectParticles(RHICommandList cmd, RHIDescriptorHandle particleSRV)` | 689 | summary>粒子交互阶段：粒子在体积雾中产生额外散射贡献。</summary> |
| `void IntegrateView(RHICommandList cmd)` | 701 | summary>沿视线积分阶段：把 Froxel 散射光沿视线累加，输出雾颜色与透射率。</summary> |
| `void FilterTemporal(RHICommandList cmd)` | 713 | summary>时间累积阶段：当前帧与历史帧按混合因子累积，抑制闪烁。</summary> |
| `void FilterBilateral(RHICommandList cmd)` | 740 | summary>双边滤波阶段：保边空域降噪，平滑噪声同时保留边缘。</summary> |
| `void SwapHistory()` | 754 | summary>交换历史缓冲（时间累积用：当前结果成为下一帧历史）。</summary> |
| `void Render(RHICommandList cmd, in Matrix4x4 viewProj, in Matrix4x4 invViewProj,` | 773 | summary>完整渲染流程：注入 -> 光照 -> GI -> 粒子 -> 积分 -> 时间 -> 双边。</summary> |
| `void Dispose()` | 798 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.VolumetricFogSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VolumetricFogSystem.cs:827`
- 继承/泛型尾缀：`: ISystem, IDisposable`
- 公开/受保护成员：20
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 体积雾 ECS 系统。查询挂有 <see cref="VolumetricFogComponent"/> 的实体，把其 / 配置应用到全局体积雾渲染器，并每帧推进 Froxel 注入、光照积分、GI、粒子交互

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 830 | summary>系统名称。</summary> |
| `VolumetricFogRenderer FogRenderer` | 834 | summary>体积雾渲染器（由本系统持有）。</summary> |
| `AtmosphereRenderer? Atmosphere` | 836 | summary>大气渲染器引用。</summary> |
| `RHICommandList? CommandList` | 838 | summary>主命令列表（由渲染管线注入）。</summary> |
| `Vector3 CameraPosition` | 840 | summary>主相机位置。</summary> |
| `Matrix4x4 ViewProjection` | 842 | summary>当前视投影矩阵。</summary> |
| `Matrix4x4 InvViewProjection` | 844 | summary>逆视投影矩阵。</summary> |
| `float NearClip = 0.1f` | 846 | summary>近平面。</summary> |
| `float FarClip = 4000f` | 848 | summary>远平面。</summary> |
| `float Time` | 850 | summary>当前时间。</summary> |
| `FogLightCB[] Lights = Array.Empty<FogLightCB>()` | 852 | summary>当前光源常量数组（由光照系统填充）。</summary> |
| `RHIDescriptorHandle[] ShadowSRVs = Array.Empty<RHIDescriptorHandle>()` | 854 | summary>阴影图 SRV 数组。</summary> |
| `RHIDescriptorHandle GIIrradianceSRV` | 856 | summary>GI 辐照度 SRV（ProbeField.Result）。</summary> |
| `RHIDescriptorHandle ParticleSRV` | 858 | summary>粒子数据 SRV。</summary> |
| `VolumetricFogSystem(RHIDevice device, AtmosphereRenderer? atmosphere = null)` | 862 | summary>构造，绑定设备与大气渲染器。</summary> |
| `void Initialize()` | 870 | summary>初始化资源。</summary> |
| `void RegisterLocalVolume(LocalFogVolume vol)` | 880 | summary>注册局部雾体积（若渲染器未初始化则暂存）。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 887 | summary>每帧更新：应用组件配置、推进体积雾渲染。</summary> |
| `RHIDescriptorHandle GetFogSRV()` | 912 | summary>获取最终雾 LUT 的 SRV（供场景着色采样）。</summary> |
| `void Dispose()` | 915 | summary>释放资源。</summary> |

### 源文件 `YamaEngine/Rendering/VulkanRenderDevice.cs`

该文件 1065 行；下列 1 个类型声明。
文件级 using（8）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.IO`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.Modeling`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.VulkanRenderDevice`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/VulkanRenderDevice.cs:40`
- 继承/泛型尾缀：`: IResizableRenderDevice, IDisposable`
- 公开/受保护成员：16
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / Vulkan 渲染设备适配器 —— 将简单的 <see cref="IRenderDevice"/> 接口桥接至完整的 / see cref="RHIDevice"/> / <see cref="RHI.Vulkan.VulkanDevice"/> RHI 系统。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIBuffer? VertexBuffer` | 142 | summary>顶点缓冲（交错布局: Position + Normal + UV）。</summary> |
| `RHIBuffer? IndexBuffer` | 145 | summary>索引缓冲（R32_UInt 格式）。</summary> |
| `int VertexCount` | 148 | summary>顶点数量。</summary> |
| `int IndexCount` | 151 | summary>索引数量（= 面数 × 3）。</summary> |
| `Vector3 Position` | 161 |  |
| `Vector3 Normal` | 162 |  |
| `Vector2 UV` | 163 |  |
| `VulkanRenderDevice(RHIDevice? existingDevice = null)` | 183 | summary> |
| `bool IsDeviceAvailable` | 210 | summary> |
| `string Name` | 219 | summary> |
| `RenderDeviceCapabilities Capabilities` | 224 | summary> |
| `void Initialize(IntPtr hwnd, int width, int height)` | 243 | summary> |
| `void InitializeHeadless(int width, int height)` | 280 | summary> |
| `FrameStats Render(IRenderScene scene, float deltaTime)` | 324 | summary> |
| `void Resize(int width, int height)` | 506 | summary> |
| `void Dispose()` | 1012 | summary> |

### 源文件 `YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs`

该文件 530 行；下列 6 个类型声明。
文件级 using（4）：`System`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.Core`

#### `YamaEngine.Rendering.Water.Real.EfficientWaterRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs:13`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering.Water.Real`
- 源码注释摘要：summary> / 高效水面渲染器 - GPU渲染压力极小 / 策略：所有复杂计算在CPU完成，GPU只负责纹理采样和简单颜色混合

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Width` | 33 |  |
| `int Height` | 34 |  |
| `float Size` | 35 |  |
| `EfficientWaterRenderer(ShallowWaterSolver solver, WaterRenderSettings settings)` | 37 |  |
| `void Render(WaterRenderContext context)` | 63 | summary> |
| `byte[] GetHeightFieldTexture()` | 337 | summary> |
| `byte[] GetNormalFieldTexture()` | 367 | summary> |
| `byte[] GetFoamFieldTexture()` | 394 | summary> |

#### `YamaEngine.Rendering.Water.Real.WaterGeometry`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs:422`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering.Water.Real`
- 源码注释摘要：summary> / 水面几何信息 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `readonly int Resolution` | 424 |  |
| `readonly float Spacing` | 425 |  |
| `readonly float Size` | 426 |  |
| `readonly float HalfSize` | 427 |  |
| `WaterGeometry(int resolution, float spacing)` | 429 |  |
| `float GridToWorldX(int gridX)` | 437 |  |
| `float GridToWorldZ(int gridZ)` | 438 |  |
| `int WorldToGridX(float worldX)` | 439 |  |
| `int WorldToGridZ(float worldZ)` | 440 |  |
| `int Width` | 441 |  |
| `int Height` | 442 |  |

#### `YamaEngine.Rendering.Water.Real.WaterRenderContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs:448`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering.Water.Real`
- 源码注释摘要：summary> / 水渲染上下文 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaterRenderData? RenderData` | 450 |  |
| `bool TexturesUploaded` | 451 |  |
| `Vector3 CameraPosition` | 454 |  |
| `Matrix4x4 ViewMatrix` | 455 |  |
| `Matrix4x4 ProjectionMatrix` | 456 |  |
| `float Time` | 457 |  |

#### `YamaEngine.Rendering.Water.Real.WaterRenderData`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs:463`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering.Water.Real`
- 源码注释摘要：summary> / 水渲染数据（GPU接口） / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `IReadOnlyList<WaterVertex> Vertices` | 468 |  |
| `IReadOnlyList<int> Indices` | 469 |  |
| `int VertexCount` | 470 |  |
| `int IndexCount` | 471 |  |
| `void AddVertex(WaterVertex vertex)` | 473 |  |
| `void AddTriangle(int i0, int i1, int i2)` | 478 |  |
| `void Clear()` | 485 |  |

#### `YamaEngine.Rendering.Water.Real.WaterVertex`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs:495`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering.Water.Real`
- 源码注释摘要：summary> / 水面顶点数据（GPU接口） / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position` | 497 |  |
| `Vector3 Normal` | 498 |  |
| `float Height` | 499 |  |
| `float Foam` | 500 |  |
| `float DepthColor` | 501 |  |

#### `YamaEngine.Rendering.Water.Real.WaterRenderSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/Water/Real/EfficientWaterRenderer.cs:507`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering.Water.Real`
- 源码注释摘要：summary> / 水渲染设置 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Size` | 510 | summary>水面大小（米）</summary> |
| `int Resolution` | 513 | summary>水面分辨率</summary> |
| `float GridSpacing` | 516 | summary>水面网格间距（米）</summary> |
| `bool EnableFoam` | 519 | summary>是否启用泡沫效果</summary> |
| `bool EnableNoise` | 522 | summary>是否启用噪点纹理</summary> |
| `bool EnableDepthColor` | 525 | summary>是否启用深度颜色变化</summary> |
| `bool EnableReflection` | 528 | summary>是否启用简单反射</summary> |

### 源文件 `YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs`

该文件 397 行；下列 3 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Rendering.Water.Real.ShallowWaterSolver`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering.Water.Real`
- 源码注释摘要：summary> / 浅水方程求解器 - 基于真实流体力学，但经过GPU优化 / 使用高度场法，复杂度O(n)而非O(n³)，可在CPU上快速求解

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Resolution` | 27 |  |
| `float Spacing` | 28 |  |
| `float CurrentTime` | 29 |  |
| `ShallowWaterSolver(int resolution, float spacing, WaterPhysicsSettings settings)` | 31 |  |
| `void SetTerrain(float[,] terrain, float waterDepth)` | 71 | summary> |
| `void AddWater(float centerX, float centerZ, float radius, float amount)` | 85 | summary> |
| `void AddPerturbation(float centerX, float centerZ, float radius, float strength)` | 116 | summary> |
| `void Step(float deltaTime)` | 145 | summary> |
| `float GetHeight(float worldX, float worldZ)` | 259 | summary> |
| `float[,] GetHeightField()` | 275 | summary> |
| `float[,] GetVelocityField()` | 283 | summary> |
| `bool HasWater(float worldX, float worldZ)` | 291 | summary> |
| `float GetTotalVolume()` | 307 | summary> |
| `float GridToWorldX(int gridX)` | 336 | summary>将网格列坐标转换为世界 X 坐标（测试用公开入口）。</summary> |
| `float GridToWorldZ(int gridZ)` | 338 | summary>将网格行坐标转换为世界 Z 坐标（测试用公开入口）。</summary> |

#### `YamaEngine.Rendering.Water.Real.WaterPhysicsSettings`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs:344`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering.Water.Real`
- 源码注释摘要：summary> / 水物理设置 - 真实的物理参数 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float InitialWaterLevel` | 347 | summary>初始水位（米）</summary> |
| `float WaveSpeed` | 350 | summary>波速（m/s）- 基于 sqrt(g * h)</summary> |
| `float Damping` | 353 | summary>阻尼系数 - 模拟水的粘性</summary> |
| `float Diffusion` | 356 | summary>扩散系数 - 模拟波的能量扩散</summary> |
| `float SurfaceTension` | 359 | summary>表面张力系数</summary> |
| `float Viscosity` | 362 | summary>粘度系数</summary> |

#### `YamaEngine.Rendering.Water.Real.WaterPhysicsConstants`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/Water/Real/ShallowWaterSolver.cs:368`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：19
- 命名空间：`YamaEngine.Rendering.Water.Real`
- 源码注释摘要：summary> / 真实的水物理特性 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const float Gravity = 9.81f;              // 重力加速度 m/s²` | 371 |  |
| `const float WaterDensity = 1000f;         // 水密度 kg/m³` | 372 |  |
| `const float AirDensity = 1.225f;          // 空气密度 kg/m³` | 373 |  |
| `const float SurfaceTension = 0.0728f;     // 表面张力 N/m（20°C）` | 374 |  |
| `const float Viscosity = 0.001f;           // 动力粘度 Pa·s（20°C）` | 375 |  |
| `const float BulkModulus = 2.2e9f;          // 体积模量 Pa` | 376 |  |
| `const float SpecificHeat = 4186f;         // 比热容 J/(kg·K)` | 377 |  |
| `const float ThermalConductivity = 0.6f;  // 热导率 W/(m·K)` | 378 |  |
| `const float RefractiveIndex = 1.333f;     // 折射率` | 381 |  |
| `const float ReflectivityNormal = 0.02f;   // 垂直入射反射率` | 382 |  |
| `const float AbsorptionCoefficient = 0.1f; // 吸收系数` | 383 |  |
| `const float ScatteringCoefficient = 0.1f; // 散射系数` | 384 |  |
| `static readonly Vector3 ShallowWaterColor = new Vector3(0.2f, 0.5f, 0.8f);  // 浅水：蓝绿色` | 387 |  |
| `static readonly Vector3 DeepWaterColor = new Vector3(0.05f, 0.1f, 0.3f);   // 深水：深蓝色` | 388 |  |
| `static readonly Vector3 MurkyWaterColor = new Vector3(0.1f, 0.2f, 0.15f);  // 浑水：浑浊色` | 389 |  |
| `static readonly Vector3 FoamColor = new Vector3(0.9f, 0.95f, 1.0f);    // 泡沫：白色` | 390 |  |
| `const float ShallowDepth = 0.2f;     // 浅水深度` | 393 |  |
| `const float DeepDepth = 10.0f;       // 深水深度` | 394 |  |
| `const float MaxVisibility = 15.0f;   // 最大可见深度` | 395 |  |

### 源文件 `YamaEngine/Rendering/Water/Real/Tests.cs`

该文件 545 行；下列 1 个类型声明。
文件级 using（2）：`System`, `System.Numerics`

#### `YamaEngine.Rendering.Water.Real.Tests.RealWaterEffectTests`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/Water/Real/Tests.cs:9`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering.Water.Real.Tests`
- 源码注释摘要：summary> / 真实水效果测试 - 验证物理正确性和GPU优化效果 / /summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static void TestWaterDropRipple(string tempRoot)` | 14 | summary> |
| `static void TestWaterDamping(string tempRoot)` | 64 | summary> |
| `static void TestDepthColorGradient(string tempRoot)` | 124 | summary> |
| `static void TestFoamGeneration(string tempRoot)` | 179 | summary> |
| `static void TestWaveSuperposition(string tempRoot)` | 253 | summary> |
| `static void TestGPURenderingPressure(string tempRoot)` | 303 | summary> |
| `static void TestRealisticVisualEffects(string tempRoot)` | 386 | summary> |
| `static void RunAllTests(string tempRoot)` | 483 | summary> |

### 源文件 `YamaEngine/Rendering/Water/Real/WaterTextureGenerator.cs`

该文件 280 行；下列 1 个类型声明。
文件级 using（2）：`System`, `YamaEngine.Core`

#### `YamaEngine.Rendering.Water.Real.WaterTextureGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/Water/Real/WaterTextureGenerator.cs:11`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering.Water.Real`
- 源码注释摘要：summary> / 水纹理生成器 - 离线生成所有预计算纹理 / 策略：CPU端生成复杂纹理，GPU运行时只需简单采样

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `byte[] GenerateNoiseTexture(int width, int height)` | 17 | summary> |
| `byte[] GenerateFoamTexture(int width, int height)` | 47 | summary> |
| `byte[] GenerateDepthGradientTexture(int width)` | 81 | summary> |
| `byte[] GenerateNormalMapTexture(int size)` | 106 | summary> |
| `byte[] GenerateHeightFieldTexture(float[,] heightField, float maxHeight = 10.0f)` | 137 | summary> |

### 源文件 `YamaEngine/Rendering/WaterInteractionSystem.cs`

该文件 1059 行；下列 14 个类型声明。
文件级 using（9）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.Core`, `YamaEngine.ECS`, `YamaEngine.Particles`, `YamaEngine.RHI`, `YamaEngine.Shaders`

#### `YamaEngine.Rendering.WaterInteractionType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/WaterInteractionSystem.cs:48`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.WaterBodyType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/WaterInteractionSystem.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>水体类型。影响交互的默认参数与边界行为。</summary>

#### `YamaEngine.Rendering.SplashShape`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/WaterInteractionSystem.cs:76`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>飞溅水花形状。</summary>

#### `YamaEngine.Rendering.WaterInteractionComponent`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WaterInteractionSystem.cs:93`
- 继承/泛型尾缀：`: IComponent`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 水面交互组件。挂到可与水面交互的物体（角色、石头、船只等）实体上。引擎 ECS / 的 AddComponent&lt;T&gt; 约束为 struct，故本组件为 struct。系统每帧读取各交互

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int EntityId` | 96 | summary>所属实体 ID。</summary> |
| `WaterInteractionType Type` | 98 | summary>交互类型（位掩码）。</summary> |
| `bool Enabled` | 100 | summary>是否启用。</summary> |
| `float Radius` | 102 | summary>物体影响半径（米），决定涟漪/扰动范围。</summary> |
| `float RippleStrength` | 104 | summary>涟漪强度倍率。</summary> |
| `float FoamStrength` | 106 | summary>泡沫强度倍率。</summary> |
| `float SplashStrength` | 108 | summary>飞溅强度倍率。</summary> |
| `Vector3 WorldPosition` | 110 | summary>当前世界位置（由系统每帧从 Transform 更新）。</summary> |
| `Vector3 PrevWorldPosition` | 112 | summary>上一帧世界位置（用于计算速度）。</summary> |
| `bool WasAboveWater` | 114 | summary>上一帧是否在水面上方（用于入水检测）。</summary> |

#### `YamaEngine.Rendering.RippleSimCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WaterInteractionSystem.cs:123`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridSize` | 126 | summary>高度场分辨率。</summary> |
| `float CellSize` | 128 | summary>单元格世界尺寸（米）。</summary> |
| `float WaveSpeed` | 130 | summary>波速 c（米/秒）。</summary> |
| `float Damping` | 132 | summary>阻尼系数 γ。</summary> |
| `float DeltaTime` | 134 | summary>时间步长 dt。</summary> |
| `float Time` | 136 | summary>当前时间。</summary> |
| `int ImpulseCount` | 138 | summary>本帧脉冲数量。</summary> |
| `Vector2 FlowDirection` | 140 | summary>流向（河流用，XZ）。</summary> |
| `float _pad0` | 142 | summary>对齐。</summary> |
| `float _pad1` | 143 |  |

#### `YamaEngine.Rendering.RippleImpulse`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WaterInteractionSystem.cs:148`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：3
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Position` | 151 | summary>脉冲世界位置（XZ）。</summary> |
| `float Strength` | 153 | summary>脉冲强度（高度增量）。</summary> |
| `float Radius` | 155 | summary>脉冲半径（单元格数）。</summary> |

#### `YamaEngine.Rendering.FoamSimCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WaterInteractionSystem.cs:160`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridSize` | 163 | summary>泡沫图分辨率。</summary> |
| `float CellSize` | 165 | summary>单元格世界尺寸。</summary> |
| `float GenerateThreshold` | 167 | summary>泡沫生成阈值（扰动超过该值才产泡）。</summary> |
| `float GenerateRate` | 169 | summary>泡沫生成速率。</summary> |
| `float DissipateRate` | 171 | summary>泡沫消散速率（每秒）。</summary> |
| `float SpreadRate` | 173 | summary>泡沫扩散速率。</summary> |
| `float Time` | 175 | summary>时间。</summary> |
| `float DeltaTime` | 177 | summary>时间步长。</summary> |
| `Vector2 FlowDirection` | 179 | summary>流向（泡沫流动方向）。</summary> |
| `float _pad0` | 181 | summary>对齐。</summary> |

#### `YamaEngine.Rendering.WetnessCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WaterInteractionSystem.cs:186`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridSize` | 189 | summary>湿润图分辨率。</summary> |
| `float CellSize` | 191 | summary>单元格世界尺寸。</summary> |
| `float DryRate` | 193 | summary>干燥速率（每秒）。</summary> |
| `float WetnessStrength` | 195 | summary>湿润强度倍率。</summary> |
| `float DeltaTime` | 197 | summary>时间步长。</summary> |
| `float _pad0` | 199 | summary>对齐。</summary> |
| `float _pad1` | 200 |  |
| `float _pad2` | 201 |  |

#### `YamaEngine.Rendering.RippleSimulation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterInteractionSystem.cs:215`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：15
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 涟漪模拟器。在水面上维护一个 2D 高度场网格，用显式有限差分法求解波动方程： / h(t+dt) = 2·h(t) − h(t−dt) + (c·dt/cell)²·∇²h − γ·dt·(h(t) − h(t−dt))

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridSize = 512` | 220 | summary>高度场分辨率（必须为 2 的幂）。</summary> |
| `float CellSize = 0.5f` | 222 | summary>单元格世界尺寸（米）。GridSize × CellSize = 模拟区域世界尺寸。</summary> |
| `float WaveSpeed = 2.0f` | 224 | summary>波速（米/秒）。需满足 CFL 条件 c·dt/cell &lt; 1/√2 保持稳定。</summary> |
| `float Damping = 0.4f` | 226 | summary>阻尼系数（越大涟漪衰减越快）。</summary> |
| `int BoundaryPadding = 16` | 228 | summary>边界衰减带宽度（单元格数），避免边界反射伪影。</summary> |
| `RHITexture? HeightCurrent` | 231 | summary>当前高度图（R16_Float）。</summary> |
| `RHITexture? HeightPrev` | 233 | summary>上一帧高度图（乒乓）。</summary> |
| `RHITexture? NormalMap` | 235 | summary>法线图（R8G8B8A8，供水面着色）。</summary> |
| `RHIDescriptorHandle HeightSRV` | 237 | summary>当前高度图 SRV（供 WaterRenderer 叠加到水面位移）。</summary> |
| `RHIDescriptorHandle NormalSRV` | 239 | summary>法线图 SRV。</summary> |
| `RippleSimulation(RHIDevice device)` | 256 | summary>构造。</summary> |
| `void Initialize()` | 259 | summary>分配 GPU 资源并构建 PSO。</summary> |
| `void AddImpulse(Vector2 worldXZ, float strength, float radius)` | 344 | summary>添加一个涟漪脉冲（物体位置处向下压水面）。</summary> |
| `void Update(RHICommandList cmd, float dt, float time, Vector2 flowDirection)` | 360 | summary>每帧更新：注入脉冲 -> 求解波动方程 -> 计算法线 -> 乒乓交换。</summary> |
| `void Dispose()` | 419 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.SplashParticleGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterInteractionSystem.cs:444`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 飞溅粒子生成器。检测物体入水（上一帧在水面上方、本帧到达/低于水面），根据 / 入水速度/角度/体积发射飞溅粒子（经 <see cref="GPUParticleSystem"/> 模拟），

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `GPUParticleSystem? Particles` | 447 | summary>GPU 粒子系统引用。</summary> |
| `SplashShape Shape = SplashShape.Cone` | 449 | summary>水花默认形状。</summary> |
| `float SplashRate = 1f` | 451 | summary>飞溅发射速率倍率。</summary> |
| `float BubbleRate = 0.5f` | 453 | summary>气泡发射速率倍率。</summary> |
| `float MinEntrySpeed = 1.0f` | 455 | summary>入水速度阈值（低于该速度不发射，避免轻触水）。</summary> |
| `uint MaxSplashPerEntry = 300` | 457 | summary>最大飞溅粒子数（单次入水）。</summary> |
| `uint MaxBubblesPerEntry = 150` | 459 | summary>最大气泡粒子数（单次入水）。</summary> |
| `SplashParticleGenerator()` | 465 | summary>构造。</summary> |
| `bool DetectAndEmit(ref WaterInteractionComponent comp, float waterLevel, float waterHeightAtPos, float dt)` | 475 | summary> |
| `void Update(float dt, Vector3 cameraPos, Matrix4x4 view, Matrix4x4 proj)` | 571 | summary>更新粒子（透传到 GPUParticleSystem.Update，由系统统一调度）。</summary> |
| `void Render(RHICommandList cmd, RHIDescriptorHandle rtv, RHIDescriptorHandle? dsv, RHIViewport viewport)` | 577 | summary>渲染飞溅与气泡粒子。</summary> |

#### `YamaEngine.Rendering.FoamSimulation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterInteractionSystem.cs:592`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 泡沫模拟。维护一张泡沫密度图（R8）：物体扰动区域（涟漪强度超过阈值）积累 / 泡沫，泡沫随时间扩散与消散，并沿水流方向流动。结果叠加到 WaterRenderer 的

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridSize = 512` | 596 | summary>泡沫图分辨率。</summary> |
| `float CellSize = 0.5f` | 598 | summary>单元格世界尺寸。</summary> |
| `float GenerateThreshold = 0.05f` | 600 | summary>泡沫生成阈值（涟漪高度超过该值才产泡）。</summary> |
| `float GenerateRate = 2.0f` | 602 | summary>泡沫生成速率。</summary> |
| `float DissipateRate = 0.5f` | 604 | summary>泡沫消散速率（每秒）。</summary> |
| `float SpreadRate = 0.2f` | 606 | summary>泡沫扩散速率。</summary> |
| `RHITexture? FoamA` | 609 | summary>泡沫密度图（R8，乒乓）。</summary> |
| `RHITexture? FoamB` | 611 | summary>泡沫密度图 B（乒乓）。</summary> |
| `RHIDescriptorHandle FoamSRV` | 613 | summary>泡沫 SRV（供 WaterRenderer 采样）。</summary> |
| `FoamSimulation(RHIDevice device)` | 622 | summary>构造。</summary> |
| `void Initialize()` | 625 | summary>分配资源并构建 PSO。</summary> |
| `void Update(RHICommandList cmd, RHIDescriptorHandle rippleHeightSRV, float dt, float time, Vector2 flowDirection)` | 669 | summary>每帧更新：根据涟漪扰动生成/扩散/消散泡沫。</summary> |
| `void Dispose()` | 703 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.WetnessMap`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterInteractionSystem.cs:724`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 湿润贴图。在岸边/水面附近维护一张湿润度图（R8）：物体离开水面时在其经过 / 区域留下湿润痕迹，湿润度随时间逐渐干燥（蒸发）。结果供岸边/物体材质采样，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int GridSize = 256` | 728 | summary>湿润图分辨率。</summary> |
| `float CellSize = 1.0f` | 730 | summary>单元格世界尺寸。</summary> |
| `float DryRate = 0.08f` | 732 | summary>干燥速率（每秒）。</summary> |
| `float WetnessStrength = 1.0f` | 734 | summary>湿润强度倍率。</summary> |
| `RHITexture? WetnessTex` | 737 | summary>湿润度图（R8）。</summary> |
| `RHIDescriptorHandle WetnessSRV` | 739 | summary>湿润 SRV。</summary> |
| `WetnessMap(RHIDevice device)` | 747 | summary>构造。</summary> |
| `void Initialize()` | 750 | summary>分配资源并构建 PSO。</summary> |
| `void Update(RHICommandList cmd, float dt)` | 781 | summary>每帧更新：蒸发干燥已存在的湿润区域。</summary> |
| `void AddWetSpot(Vector2 worldXZ, float radius)` | 803 | summary>在物体出水位置留下湿润痕迹（CPU 端记录，下帧由着色器写入）。</summary> |
| `void Dispose()` | 810 | summary>释放资源。</summary> |

#### `YamaEngine.Rendering.WaterBodyInteraction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterInteractionSystem.cs:829`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 水体交互配置。针对海洋/河流/池塘的不同特性，调整涟漪波速、阻尼、流向、边界 / 反射与泡沫强度，使同一套交互系统在不同水体上表现合理。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaterBodyType BodyType = WaterBodyType.Ocean` | 832 | summary>水体类型。</summary> |
| `Vector2 FlowDirection = new(1f, 0f)` | 834 | summary>流向（河流用，归一化 XZ）。</summary> |
| `float FlowSpeed = 0f` | 836 | summary>流速（米/秒，影响涟漪漂移与泡沫流动）。</summary> |
| `float RippleSpeedScale = 1f` | 838 | summary>涟漪波速倍率。</summary> |
| `float RippleDampingScale = 1f` | 840 | summary>涟漪阻尼倍率。</summary> |
| `float FoamIntensityScale = 1f` | 842 | summary>泡沫强度倍率。</summary> |
| `float SplashIntensityScale = 1f` | 844 | summary>飞溅强度倍率。</summary> |
| `float BoundaryReflection = 0.3f` | 846 | summary>边界反射强度（池塘/河流两岸，0=吸收, 1=完全反射）。</summary> |
| `WaterBodyInteraction(WaterBodyType type)` | 849 | summary>按水体类型设置默认参数。</summary> |
| `void ApplyDefaults()` | 856 | summary>应用默认参数。</summary> |
| `Vector2 FlowVector` | 889 | summary>获取流向向量（含速度）。</summary> |

#### `YamaEngine.Rendering.WaterInteractionSystem`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterInteractionSystem.cs:902`
- 继承/泛型尾缀：`: ISystem, IDisposable`
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 水面交互 ECS 系统。编排涟漪、飞溅、泡沫、湿润四大子系统：每帧查询挂有 / see cref="WaterInteractionComponent"/> 的物体，读取其世界位置与速度，把扰动

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 905 | summary>系统名称。</summary> |
| `RippleSimulation Ripples` | 909 | summary>涟漪模拟器。</summary> |
| `SplashParticleGenerator Splash = new()` | 911 | summary>飞溅粒子生成器。</summary> |
| `FoamSimulation Foam` | 913 | summary>泡沫模拟器。</summary> |
| `WetnessMap Wetness` | 915 | summary>湿润贴图。</summary> |
| `WaterBodyInteraction Body` | 917 | summary>水体交互配置。</summary> |
| `WaterRenderer? Water` | 920 | summary>WaterRenderer 引用（用于读取水面高度/位移）。</summary> |
| `RHICommandList? CommandList` | 922 | summary>主命令列表。</summary> |
| `Vector3 CameraPosition` | 924 | summary>主相机位置。</summary> |
| `Matrix4x4 ViewMatrix` | 926 | summary>视投影矩阵（粒子渲染用）。</summary> |
| `Matrix4x4 ProjMatrix` | 928 | summary>投影矩阵。</summary> |
| `RHIViewport Viewport` | 930 | summary>视口。</summary> |
| `float Time` | 932 | summary>当前时间。</summary> |
| `WaterInteractionSystem(RHIDevice device, WaterBodyType bodyType = WaterBodyType.Ocean)` | 936 | summary>构造，绑定设备与水体类型。</summary> |
| `void Initialize(GPUParticleSystem? particles = null, WaterRenderer? water = null)` | 948 | summary>初始化子系统资源。</summary> |
| `void ApplyBodyToSubsystems()` | 959 | summary>把水体配置下发到各子系统。</summary> |
| `void Update(float dt, EntityComponentSystem ecs)` | 967 | summary>每帧更新：注入扰动 -> 涟漪求解 -> 飞溅检测 -> 泡沫 -> 湿润。</summary> |
| `void RenderParticles(RHIDescriptorHandle rtv, RHIDescriptorHandle? dsv)` | 1034 | summary>渲染飞溅与气泡粒子（在水面之后、后处理之前）。</summary> |
| `RHIDescriptorHandle GetRippleHeightSRV()` | 1041 | summary>涟漪高度 SRV（供 WaterRenderer 叠加到水面位移）。</summary> |
| `RHIDescriptorHandle GetRippleNormalSRV()` | 1043 | summary>涟漪法线 SRV。</summary> |
| `RHIDescriptorHandle GetFoamSRV()` | 1045 | summary>泡沫 SRV（叠加到 WaterFoamRenderer）。</summary> |
| `RHIDescriptorHandle GetWetnessSRV()` | 1047 | summary>湿润 SRV（供岸边/物体材质采样）。</summary> |
| `void Dispose()` | 1050 | summary>释放资源。</summary> |

### 源文件 `YamaEngine/Rendering/WaterRenderer.cs`

该文件 1476 行；下列 20 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `System.Runtime.InteropServices`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.WaterConstants`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:31`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>水面渲染全局常量。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const int FFTSize = 256` | 34 | summary>FFT 分辨率(必须为 2 的幂)。</summary> |
| `const float OceanPatchSize = 2000.0f` | 37 | summary>海洋补丁世界尺寸(米)。</summary> |
| `const int WaterMeshLODCount = 6` | 40 | summary>水面网格细分层数(LOD)。</summary> |
| `const int WaterMeshGridSize = 128` | 43 | summary>水面网格每层顶点数。</summary> |
| `const float MaxFoamDensity = 1.0f` | 46 | summary>泡沫最大密度。</summary> |
| `const int VolumetricLightSteps = 32` | 49 | summary>体积光采样步数。</summary> |
| `const int SSRMaxSteps = 64` | 52 | summary>SSR 最大步数。</summary> |
| `const int BuoyancySampleGrid = 8` | 55 | summary>浮力采样网格分辨率。</summary> |

#### `YamaEngine.Rendering.WaterMeshType`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:59`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>水面网格类型。</summary>

#### `YamaEngine.Rendering.FoamMethod`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:70`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>泡沫生成方法。</summary>

#### `YamaEngine.Rendering.FFTUpdateMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>FFT 模拟更新模式。</summary>

#### `YamaEngine.Rendering.FFTSimCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:97`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int FFTSize` | 100 | summary>FFT 分辨率。</summary> |
| `float PatchSize` | 102 | summary>海洋补丁世界尺寸。</summary> |
| `float WindSpeed` | 104 | summary>风速(米/秒)。</summary> |
| `Vector2 WindDirection` | 106 | summary>风向(归一化 XZ)。</summary> |
| `float Time` | 108 | summary>当前时间(秒)。</summary> |
| `float AmplitudeScale` | 110 | summary>波浪幅度缩放。</summary> |
| `float Choppiness` | 112 | summary>Choppy 位移强度。</summary> |
| `float Gravity` | 114 | summary>重力加速度。</summary> |
| `float PhillipsDissipation` | 116 | summary>Phillips 谱耗散系数。</summary> |
| `float MinWavelength` | 118 | summary>最小/最大波长限制。</summary> |
| `float MaxWavelength` | 119 |  |
| `int UpdateMode` | 121 | summary>更新模式。</summary> |
| `float _pad0` | 123 | summary>对齐填充。</summary> |
| `float _pad1` | 124 |  |

#### `YamaEngine.Rendering.WaterRenderCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:129`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：26
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 CameraPosition` | 132 | summary>相机位置。</summary> |
| `float Time` | 134 | summary>时间。</summary> |
| `Matrix4x4 ViewProjection` | 136 | summary>视投影矩阵。</summary> |
| `Matrix4x4 InvViewProjection` | 138 | summary>逆视投影。</summary> |
| `float WaterLevel` | 140 | summary>水世界高度(海平面)。</summary> |
| `float MeshSize` | 142 | summary>水面网格世界尺寸。</summary> |
| `Vector3 DeepColor` | 144 | summary>深水颜色。</summary> |
| `Vector3 ShallowColor` | 146 | summary>浅水颜色。</summary> |
| `Vector3 Absorption` | 148 | summary>水的吸收系数(每米)。</summary> |
| `Vector3 Scattering` | 150 | summary>水的散射系数。</summary> |
| `float Fresnel0` | 152 | summary>菲涅尔 0 度反射率。</summary> |
| `Vector3 SunDirection` | 154 | summary>太阳方向。</summary> |
| `Vector3 SunColor` | 156 | summary>太阳颜色。</summary> |
| `float SunSpecularIntensity` | 158 | summary>太阳高光强度。</summary> |
| `float SunSpecularPower` | 160 | summary>太阳高光锐度。</summary> |
| `Vector2 FlowDirection` | 162 | summary>水流方向(XZ)。</summary> |
| `float FlowSpeed` | 164 | summary>水流速度。</summary> |
| `float CausticsIntensity` | 166 | summary>焦散强度。</summary> |
| `float CausticsTiling` | 168 | summary>焦散平铺。</summary> |
| `float FoamIntensity` | 170 | summary>泡沫强度。</summary> |
| `float FoamDissipation` | 172 | summary>泡沫消散速度。</summary> |
| `float ReflectionIntensity` | 174 | summary>反射强度。</summary> |
| `float RefractionIntensity` | 176 | summary>折射强度。</summary> |
| `int MeshType` | 178 | summary>水面网格类型。</summary> |
| `Vector2 ViewportSize` | 180 | summary>视口尺寸。</summary> |
| `float _pad0` | 182 | summary>对齐填充。</summary> |

#### `YamaEngine.Rendering.FFTButterflyCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:187`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Stage` | 190 | summary>当前蝶形阶段。</summary> |
| `int FFTSize` | 192 | summary>FFT 尺寸。</summary> |
| `int Direction` | 194 | summary>方向(0=水平, 1=垂直)。</summary> |
| `float _pad0` | 196 | summary>对齐填充。</summary> |

#### `YamaEngine.Rendering.UnderwaterCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:201`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：14
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int CameraUnderwater` | 204 | summary>相机是否在水下。</summary> |
| `float WaterLevel` | 206 | summary>水世界高度。</summary> |
| `Vector3 FogColor` | 208 | summary>深度雾颜色。</summary> |
| `float FogDensity` | 210 | summary>深度雾密度。</summary> |
| `Vector3 Absorption` | 212 | summary>水的吸收系数。</summary> |
| `float CausticsIntensity` | 214 | summary>焦散强度。</summary> |
| `float CausticsTiling` | 216 | summary>焦散平铺。</summary> |
| `float DistortionStrength` | 218 | summary>扭曲强度。</summary> |
| `float DistortionTiling` | 220 | summary>扭曲平铺。</summary> |
| `Matrix4x4 ViewProjection` | 222 | summary>视投影矩阵。</summary> |
| `Matrix4x4 InvViewProjection` | 224 | summary>逆视投影。</summary> |
| `float Time` | 226 | summary>时间。</summary> |
| `Vector2 ViewportSize` | 228 | summary>视口尺寸。</summary> |
| `float _pad0` | 230 | summary>对齐填充。</summary> |

#### `YamaEngine.Rendering.BuoyancySample`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:235`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 WorldPosition` | 238 | summary>采样点世界位置(已应用波浪位移)。</summary> |
| `Vector3 Normal` | 240 | summary>该点法线。</summary> |
| `Vector3 Velocity` | 242 | summary>该点水流速度。</summary> |
| `float Height` | 244 | summary>该点高度。</summary> |

#### `YamaEngine.Rendering.BuoyancyCB`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:249`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 ObjectCenter` | 252 | summary>物体中心世界位置。</summary> |
| `float ObjectRadius` | 254 | summary>物体半径。</summary> |
| `int SampleGrid` | 256 | summary>采样网格分辨率。</summary> |
| `float SampleSpacing` | 258 | summary>采样间距。</summary> |
| `float WaterDensity` | 260 | summary>水的密度(kg/m^3)。</summary> |
| `float Gravity` | 262 | summary>重力加速度。</summary> |
| `float ObjectMass` | 264 | summary>物体质量。</summary> |
| `float DragCoefficient` | 266 | summary>水的阻力系数。</summary> |
| `float _pad0` | 268 | summary>对齐填充。</summary> |
| `float _pad1` | 269 |  |

#### `YamaEngine.Rendering.FFTWaveSimulator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:281`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：23
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / FFT 波浪模拟器: 基于 Phillips 频谱在海面频率域生成高度场系数, / 经二维 IFFT(Stockham 蝶形, 行/列两阶段)得到空间域位移场。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int Size` | 284 | summary>FFT 分辨率。</summary> |
| `float PatchSize` | 286 | summary>海洋补丁尺寸。</summary> |
| `FFTUpdateMode UpdateMode` | 288 | summary>更新模式。</summary> |
| `RHITexture SpectrumH0` | 291 | summary>初始频谱 h0(k)(复数, R32G32_Float)。</summary> |
| `RHITexture SpectrumH0Conj` | 293 | summary>共轭频谱 h0*(-k)。</summary> |
| `RHITexture SpectrumHT` | 295 | summary>当前时刻频谱 ht(k)(复数)。</summary> |
| `RHITexture DisplacementMap` | 297 | summary>位移场输出(高度 + 水平 Choppy + 雅可比)。</summary> |
| `RHITexture NormalJacobMap` | 299 | summary>法线/雅可比图。</summary> |
| `RHIDescriptorHandle DisplacementSRV` | 301 | summary>位移图 SRV。</summary> |
| `RHIDescriptorHandle NormalJacobSRV` | 303 | summary>法线图 SRV。</summary> |
| `RHIPipelineState PhillipsPSO` | 306 | summary>Phillips 谱生成 PSO。</summary> |
| `RHIPipelineState UpdateSpectrumPSO` | 308 | summary>时刻频谱更新 PSO。</summary> |
| `RHIPipelineState ButterflyPSO` | 310 | summary>FFT 蝶形 PSO。</summary> |
| `RHIPipelineState InverseTransformPSO` | 312 | summary>位移/法线/雅可比计算 PSO。</summary> |
| `RHIRootSignature RootSignature` | 314 | summary>根签名。</summary> |
| `RHIBuffer FFTCBUpload` | 316 | summary>FFT CB 上传缓冲。</summary> |
| `RHIBuffer ButterflyCBUpload` | 318 | summary>蝶形 CB 上传缓冲。</summary> |
| `FFTWaveSimulator(RHIDevice device, int size = WaterConstants.FFTSize, float patchSize = WaterConstants.OceanPatchSize)` | 324 |  |
| `void InitializeSpectrum(RHICommandList cmd, FFTSimCB cb)` | 433 | summary>初始化 Phillips 频谱 h0(k)(仅执行一次)。</summary> |
| `void Update(RHICommandList cmd, FFTSimCB cb)` | 453 | summary>每帧更新: 计算 ht(k) -> IFFT -> 位移/法线/雅可比。</summary> |
| `float SampleDisplacementHeight(Vector2 worldXZ, float time)` | 503 | summary>采样水面位移(CPU 端近似, 用于浮力)。返回世界坐标处的高度偏移。</summary> |
| `Vector3 SampleNormalApprox(Vector2 worldXZ, float time)` | 513 | summary>采样水面法线(CPU 端近似)。</summary> |
| `void Dispose()` | 525 | inheritdoc/> |

#### `YamaEngine.Rendering.WaterMeshGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:552`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 水面网格生成器: 创建跟随相机的平面/网格化水面, 支持无限平面模式与 / Clipmap 模式。顶点位置在 VS 中根据 FFT 位移图偏移。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaterMeshType MeshType` | 555 | summary>网格类型。</summary> |
| `RHIBuffer WaterVB` | 557 | summary>共享水面顶点缓冲(UV 坐标)。</summary> |
| `RHIBuffer WaterIB` | 559 | summary>水面索引缓冲。</summary> |
| `int VertexCount` | 561 | summary>顶点数。</summary> |
| `int IndexCount` | 563 | summary>索引数。</summary> |
| `WaterMeshGenerator(RHIDevice device, int gridSize = WaterConstants.WaterMeshGridSize)` | 568 |  |
| `void Dispose()` | 615 | inheritdoc/> |

#### `YamaEngine.Rendering.WaterMaterial`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:632`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 水面材质: 管理水面着色所需的所有参数与纹理引用, 包括反射/折射目标、 / 焦散图、环境贴图。实际着色在 WaterRenderer 的 PS 中完成。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 DeepColor = new(0.02f, 0.08f, 0.15f)` | 635 | summary>深水颜色。</summary> |
| `Vector3 ShallowColor = new(0.1f, 0.4f, 0.5f)` | 637 | summary>浅水颜色。</summary> |
| `Vector3 Absorption = new(0.5f, 0.2f, 0.05f)` | 639 | summary>水的吸收系数(每米, RGB)。</summary> |
| `Vector3 Scattering = new(0.2f, 0.4f, 0.5f)` | 641 | summary>水的散射系数。</summary> |
| `float Fresnel0 = 0.02f` | 643 | summary>菲涅尔 0 度反射率。</summary> |
| `float ReflectionIntensity = 0.8f` | 645 | summary>反射强度。</summary> |
| `float RefractionIntensity = 0.6f` | 647 | summary>折射强度。</summary> |
| `float CausticsIntensity = 0.6f` | 649 | summary>焦散强度。</summary> |
| `float CausticsTiling = 8.0f` | 651 | summary>焦散平铺。</summary> |
| `float FoamIntensity = 1.0f` | 653 | summary>泡沫强度。</summary> |
| `float FoamDissipation = 0.5f` | 655 | summary>泡沫消散速度。</summary> |
| `float SunSpecularIntensity = 1.0f` | 657 | summary>太阳高光强度。</summary> |
| `float SunSpecularPower = 200.0f` | 659 | summary>太阳高光锐度。</summary> |
| `RHIDescriptorHandle ReflectionSRV` | 661 | summary>反射目标纹理(平面反射渲染结果) SRV。</summary> |
| `RHIDescriptorHandle RefractionSRV` | 663 | summary>折射目标(场景颜色, 不含水) SRV。</summary> |
| `RHIDescriptorHandle SceneDepthSRV` | 665 | summary>场景深度 SRV(用于折射/水下)。</summary> |
| `RHIDescriptorHandle EnvironmentSRV` | 667 | summary>环境贴图(天空) SRV。</summary> |
| `RHIDescriptorHandle CausticsSRV` | 669 | summary>焦散纹理 SRV。</summary> |
| `RHIDescriptorHandle LinearSampler` | 671 | summary>线性采样器。</summary> |
| `RHIDescriptorHandle AnisoSampler` | 673 | summary>各向异性采样器。</summary> |
| `void FillRenderCB(ref WaterRenderCB cb)` | 678 | summary>从材质填充 WaterRenderCB。</summary> |
| `void Dispose()` | 696 | inheritdoc/> |

#### `YamaEngine.Rendering.WaterFoamRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:711`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 水面泡沫渲染器: 基于雅可比行列式(波浪翻转区域)与速度场生成泡沫遮罩, / 支持动态消散与累积。输出泡沫遮罩纹理供水面着色器采样。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `FoamMethod Method` | 714 | summary>泡沫生成方法。</summary> |
| `RHITexture FoamTexture` | 716 | summary>泡沫遮罩纹理(R8)。</summary> |
| `RHIDescriptorHandle FoamSRV` | 718 | summary>泡沫 SRV。</summary> |
| `RHIDescriptorHandle FoamUAV` | 720 | summary>泡沫 UAV。</summary> |
| `RHIPipelineState FoamGenPSO` | 722 | summary>泡沫生成 PSO。</summary> |
| `RHIPipelineState FoamDissipatePSO` | 724 | summary>泡沫消散 PSO。</summary> |
| `RHIRootSignature RootSignature` | 726 | summary>根签名。</summary> |
| `WaterFoamRenderer(RHIDevice device, int size = WaterConstants.FFTSize)` | 731 |  |
| `void Update(RHICommandList cmd, RHITexture normalJacobMap, float intensity, float dissipation, float dt)` | 775 | summary>生成与更新泡沫。</summary> |
| `void Dispose()` | 790 | inheritdoc/> |

#### `YamaEngine.Rendering.WaterFlowField`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:809`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：7
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 水流场: 维护水流方向与流速, 驱动纹理 UV 滚动与浮力方向。 / 支持空间变化的流速场(RG16_Float 纹理)用于河流弯道。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 GlobalFlowDirection` | 812 | summary>全局水流方向(XZ)。</summary> |
| `float GlobalFlowSpeed` | 814 | summary>全局流速(米/秒)。</summary> |
| `RHITexture FlowFieldTexture` | 816 | summary>流速场纹理(RG16_Float, 方向*速度)。</summary> |
| `RHIDescriptorHandle FlowFieldSRV` | 818 | summary>流速场 SRV。</summary> |
| `WaterFlowField(RHIDevice device, int size = 512)` | 823 |  |
| `Vector3 SampleFlowVelocity(Vector2 worldXZ)` | 841 | summary>采样某点流速(CPU 端近似, 用于浮力)。</summary> |
| `void Dispose()` | 847 | inheritdoc/> |

#### `YamaEngine.Rendering.BuoyancyCalculator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:863`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 浮力计算接口: 在物体底部采样水面位移/法线/流速, 计算浮力、阻力与扭矩。 / 供物理引擎(如 Jolt)通过接口获取水面作用力。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float WaterDensity` | 871 | summary>水的密度(kg/m^3)。</summary> |
| `float Gravity` | 873 | summary>重力加速度。</summary> |
| `BuoyancyCalculator(RHIDevice device, FFTWaveSimulator fft, WaterFlowField flow)` | 875 |  |
| `BuoyancySample[] SampleSurface(Vector3 objectCenter, float objectRadius, float time)` | 885 | summary> |
| `(Vector3 Force, Vector3 Center, Vector3 Torque) ComputeBuoyancy(` | 916 | summary> |
| `void Dispose()` | 952 | inheritdoc/> |

#### `YamaEngine.Rendering.WaterSSR`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:967`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 屏幕空间反射水面: 对水面像素按法线反射方向在场景深度缓冲上做光线步进, / 增强近距反射细节(平面反射无法覆盖的局部反射)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture SSRResultTexture` | 970 | summary>SSR 结果纹理(R11G11B10)。</summary> |
| `RHIDescriptorHandle SSRResultSRV` | 972 | summary>SSR SRV。</summary> |
| `RHIDescriptorHandle SSRResultUAV` | 974 | summary>SSR UAV。</summary> |
| `RHIPipelineState SSRPSO` | 976 | summary>SSR PSO。</summary> |
| `RHIRootSignature RootSignature` | 978 | summary>根签名。</summary> |
| `WaterSSR(RHIDevice device, int width, int height)` | 983 |  |
| `void Trace(RHICommandList cmd, RHIBuffer renderCB, RHIDescriptorHandle sceneColorSRV,` | 1023 | summary>执行 SSR 光线步进。</summary> |
| `void Dispose()` | 1037 | inheritdoc/> |

#### `YamaEngine.Rendering.WaterVolumetricScattering`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:1055`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 体积散射: 水下 god rays(光柱)与水上水雾。基于屏幕空间光线步进, / 沿太阳方向累积散射光, 配合相位函数(Henyey-Greenstein)。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHITexture VolumetricTexture` | 1058 | summary>体积散射结果纹理。</summary> |
| `RHIDescriptorHandle VolumetricSRV` | 1060 | summary>体积 SRV。</summary> |
| `RHIDescriptorHandle VolumetricUAV` | 1062 | summary>体积 UAV。</summary> |
| `RHIPipelineState VolumetricPSO` | 1064 | summary>体积散射 PSO。</summary> |
| `RHIRootSignature RootSignature` | 1066 | summary>根签名。</summary> |
| `float PhaseG` | 1068 | summary>Henyey-Greenstein 相位函数 g 参数。</summary> |
| `float Intensity` | 1070 | summary>体积光强度。</summary> |
| `WaterVolumetricScattering(RHIDevice device, int width, int height)` | 1075 |  |
| `void Render(RHICommandList cmd, RHIBuffer renderCB, RHIDescriptorHandle sceneDepthSRV, int width, int height)` | 1113 | summary>执行体积光累积。</summary> |
| `float HenyeyGreenstein(float cosTheta, float g)` | 1126 | summary>Henyey-Greenstein 相位函数。</summary> |
| `void Dispose()` | 1133 | inheritdoc/> |

#### `YamaEngine.Rendering.UnderwaterPostProcess`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:1151`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 水下后处理: 当相机位于水面以下时, 应用深度雾、色散吸收、焦散投影、 / 屏幕扭曲。当相机在水面以上但部分像素在水下时, 对水下区域应用吸收。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIPipelineState UnderwaterPSO` | 1154 | summary>后处理 PSO。</summary> |
| `RHIRootSignature RootSignature` | 1156 | summary>根签名。</summary> |
| `RHIBuffer UnderwaterCBUpload` | 1158 | summary>CB 上传缓冲。</summary> |
| `UnderwaterPostProcess(RHIDevice device)` | 1163 |  |
| `void Apply(RHICommandList cmd, RHIDescriptorHandle sceneColorSRV, RHIDescriptorHandle sceneDepthSRV,` | 1193 | summary>执行水下后处理。</summary> |
| `void Dispose()` | 1208 | inheritdoc/> |

#### `YamaEngine.Rendering.WaterRenderer`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterRenderer.cs:1226`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：30
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / yama水面海洋渲染器主类: 统一管理 FFT 模拟、水面网格、材质、泡沫、 / 水流、浮力、SSR、体积散射与水下后处理。与 RHI 完全对接。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RHIDevice Device` | 1229 | summary>RHI 设备。</summary> |
| `FFTWaveSimulator FFTSimulator` | 1231 | summary>FFT 波浪模拟器。</summary> |
| `WaterMeshGenerator MeshGenerator` | 1233 | summary>水面网格。</summary> |
| `WaterMaterial Material` | 1235 | summary>水面材质。</summary> |
| `WaterFoamRenderer FoamRenderer` | 1237 | summary>泡沫渲染器。</summary> |
| `WaterFlowField FlowField` | 1239 | summary>水流场。</summary> |
| `BuoyancyCalculator Buoyancy` | 1241 | summary>浮力计算器。</summary> |
| `WaterSSR SSR` | 1243 | summary>屏幕空间反射。</summary> |
| `WaterVolumetricScattering Volumetric` | 1245 | summary>体积散射。</summary> |
| `UnderwaterPostProcess Underwater` | 1247 | summary>水下后处理。</summary> |
| `RHIPipelineState WaterPSO` | 1249 | summary>水面渲染 PSO。</summary> |
| `RHIRootSignature RenderRootSig` | 1251 | summary>渲染根签名。</summary> |
| `RHIBuffer RenderCBUpload` | 1253 | summary>渲染 CB 上传缓冲。</summary> |
| `float WindSpeed` | 1256 | summary>风速。</summary> |
| `Vector2 WindDirection` | 1258 | summary>风向。</summary> |
| `float Amplitude` | 1260 | summary>波浪幅度。</summary> |
| `float Choppiness` | 1262 | summary>Choppiness。</summary> |
| `float WaterLevel` | 1264 | summary>海平面高度。</summary> |
| `Vector3 SunDirection` | 1266 | summary>太阳方向。</summary> |
| `Vector3 SunColor` | 1268 | summary>太阳颜色。</summary> |
| `bool EnableSSR` | 1270 | summary>是否启用 SSR。</summary> |
| `bool EnableVolumetric` | 1272 | summary>是否启用体积散射。</summary> |
| `WaterRenderer(RHIDevice device, int width, int height)` | 1277 |  |
| `void Update(RHICommandList cmd, float time)` | 1333 | summary>每帧更新: FFT 模拟 + 泡沫 + SSR + 体积散射。</summary> |
| `void Render(RHICommandList cmd, Vector3 cameraPos, float time, Matrix4x4 viewProj, Matrix4x4 invViewProj,` | 1358 | summary>渲染水面。</summary> |
| `void ApplyUnderwater(RHICommandList cmd, RHIDescriptorHandle sceneColorSRV, RHIDescriptorHandle sceneDepthSRV,` | 1410 | summary>执行水下后处理(若相机在水下)。</summary> |
| `(Vector3 Force, Vector3 Center, Vector3 Torque) ComputeBuoyancy(` | 1433 | summary>计算物体浮力(供物理引擎调用)。</summary> |
| `void SetFlow(Vector2 direction, float speed)` | 1440 | summary>设置水流参数。</summary> |
| `void OnResize(int width, int height)` | 1447 | summary>窗口尺寸变化时重建屏幕空间资源。</summary> |
| `void Dispose()` | 1458 | inheritdoc/> |

### 源文件 `YamaEngine/Rendering/WaterRendering.cs`

该文件 283 行；下列 12 个类型声明。
文件级 using（1）：`YamaEngine.World`

#### `YamaEngine.Rendering.WaterQuality`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/WaterRendering.cs:4`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.WaterRenderMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/WaterRendering.cs:5`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.ShoreBlendMode`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/WaterRendering.cs:6`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.WaterConfig`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WaterRendering.cs:8`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：13
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `float Level = 0; public Vector2 Size = new(10000, 10000)` | 10 |  |
| `int Subdivisions = 64; public WaterQuality Quality = WaterQuality.High` | 11 |  |
| `float WaveAmplitude = 0.5f, WaveFrequency = 0.02f, WaveSpeed = 0.5f, WaveLength = 10f` | 12 |  |
| `int WaveCount = 8; public float WindSpeed = 10, WindDirection = 0` | 13 |  |
| `Vector4 ShallowColor = new(0.2f, 0.5f, 0.7f, 1), DeepColor = new(0, 0.1f, 0.2f, 1)` | 14 |  |
| `float ShoreBlendDist = 5f; public Vector4 ShoreColor = new(0.4f, 0.6f, 0.5f, 1)` | 15 |  |
| `float FresnelPower = 3f, FresnelStrength = 0.5f` | 16 |  |
| `float ReflectionIntensity = 0.3f, RefractionIntensity = 0.1f` | 17 |  |
| `float Roughness = 0.2f, Specular = 0.8f` | 18 |  |
| `float FoamAmount = 0.3f, FoamSpeed = 0.5f` | 19 |  |
| `float Clarity = 5f, Absorption = 2f` | 20 |  |
| `Vector3 FlowDirection = new(1, 0, 0)` | 21 |  |
| `WaterConfig()` | 22 |  |

#### `YamaEngine.Rendering.GerstnerWave`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WaterRendering.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2 Direction; public float Amplitude, Frequency, Speed, Steepness` | 27 |  |
| `float GetHeight(Vector2 pos, float time)` | 28 |  |
| `(Vector3 pos, Vector3 normal) Sample(Vector2 pos, float time)` | 33 |  |
| `int WaveCount` | 47 |  |

#### `YamaEngine.Rendering.WaterWaveSimulation`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterRendering.cs:50`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaterWaveSimulation(WaterConfig cfg)` | 56 |  |
| `void Update(float dt)` | 75 |  |
| `float GetHeight(Vector3 worldPos)` | 77 |  |
| `(Vector3 pos, Vector3 normal) GetSurface(Vector3 worldPos)` | 84 |  |
| `GerstnerWave[] GetWaves()` | 97 |  |

#### `YamaEngine.Rendering.WaterBody`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterRendering.cs:100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：10
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaterConfig Config; public WaterWaveSimulation Waves` | 102 |  |
| `Vector3 Position; public bool Visible, IsUnderwater` | 103 |  |
| `AABB Bounds` | 104 |  |
| `WaterBody(WaterConfig cfg)` | 106 |  |
| `void Update(float dt)` | 113 |  |
| `float WaveHeight(Vector3 worldPos)` | 118 |  |
| `Vector3 WaveNormal(Vector3 worldPos)` | 120 |  |
| `bool TestUnderwater(Vector3 cameraPos)` | 126 |  |
| `float GetOpacity(Vector3 worldPos, float viewDist)` | 132 |  |
| `Vector4 GetWaterColor(Vector3 worldPos, float viewAngle)` | 139 |  |

#### `YamaEngine.Rendering.WaterManager`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterRendering.cs:149`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `WaterManager(WaterConfig? cfg = null)` | 154 |  |
| `WaterBody AddBody(Vector3 position, WaterConfig? config = null)` | 156 |  |
| `void RemoveBody(WaterBody body)` | 163 |  |
| `IReadOnlyList<WaterBody> Bodies` | 164 |  |
| `void Clear()` | 165 |  |
| `void Update(float dt)` | 167 |  |
| `WaterBody? FindNearest(Vector3 pos)` | 172 |  |
| `bool IsUnderwater(Vector3 pos)` | 183 |  |
| `void SetGlobalWaveParams(float amp, float freq, float speed)` | 189 |  |

#### `YamaEngine.Rendering.WaterInteraction`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterRendering.cs:196`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.FloatData`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WaterRendering.cs:198`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int BodyId; public Vector3 Position` | 200 |  |
| `float BuoyancyForce, WaterLevel` | 201 |  |
| `bool IsFloating` | 202 |  |
| `FloatData SampleFloation(Vector3 pos, WaterBody body, float volume, float density = 0.5f)` | 207 |  |
| `Vector3 ApplyBuoyancy(int objId, Vector3 pos, Vector3 vel, WaterBody body, float volume, float linearDrag = 0.5f)` | 217 |  |
| `float ComputeDrag(Vector3 pos, Vector3 vel, WaterBody body, float crossSection, float dragCoeff = 0.5f)` | 226 |  |

#### `YamaEngine.Rendering.ShorelineGenerator`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WaterRendering.cs:237`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.ShorePoint`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WaterRendering.cs:239`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：4
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector3 Position; public float WaveIntensity` | 241 |  |
| `Vector3 Normal; public bool IsEroded` | 242 |  |
| `ShorePoint[] GenerateShoreline(TerrainHeightmap terrain, WaterBody water, int sampleCount = 500, float shoreWidth = 20)` | 245 |  |
| `Vector3[] GenerateFoamPoints(ShorePoint[] shore, float foamWidth = 2)` | 268 |  |

### 源文件 `YamaEngine/Rendering/WorldIntegrationHelper.cs`

该文件 889 行；下列 4 个类型声明。
文件级 using（7）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Linq`, `YamaEngine.MicroCluster`, `YamaEngine.RHI`, `YamaEngine.RHI.RHIFormat = PixelFormat`

#### `YamaEngine.Rendering.RenderPass`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/WorldIntegrationHelper.cs:21`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.RenderPassFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/WorldIntegrationHelper.cs:69`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.WorldIntegrationHelper`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/WorldIntegrationHelper.cs:87`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `static Dictionary<RenderPass, string> GetRenderPassNames()` | 158 | summary> |
| `static string GetRenderPassName(RenderPass pass)` | 166 | summary> |
| `static RenderPassFlags GetRenderPassFlags(RenderPass pass)` | 174 | summary> |
| `static void RegisterMicroClusterWithScene(SceneRendererReal scene, MicroClusterVisibility microclusterVis)` | 188 | summary> |
| `static void RegisterProbeFieldWithScene(SceneRendererReal scene, ProbeFieldIntegration probefield)` | 238 | summary> |
| `static void RegisterTerrainWithWorld(WorldRenderer world, TerrainRenderer terrain)` | 311 | summary> |
| `static void RegisterMaterialsToRenderPipeline(WorldRenderPipeline pipeline, MaterialLibrary library)` | 366 | summary> |
| `static void CreateDefaultRenderPipeline(RHIDevice device, out WorldRenderPipeline pipeline)` | 433 | summary> |

#### `YamaEngine.Rendering.EngineSubsystemRegistry`

- 类别：`public class`
- 声明位置：`YamaEngine/Rendering/WorldIntegrationHelper.cs:526`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：18
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 533 |  |
| `object Instance` | 534 |  |
| `int Priority;        // 初始化优先级 (越小越先初始化)` | 535 |  |
| `List<string> Dependencies; // 依赖的其他子系统名称` | 536 |  |
| `bool IsInitialized` | 537 |  |
| `TimeSpan InitDuration` | 538 |  |
| `EngineSubsystemRegistry()` | 569 |  |
| `void RegisterSubsystem(string name, object subsystem)` | 598 | summary> |
| `void RegisterSubsystem(string name, object subsystem, int priority, string[] dependencies)` | 634 | summary> |
| `T GetSubsystem<T>(string name) where T : class` | 665 | summary> |
| `bool TryGetSubsystem<T>(string name, out T subsystem) where T : class` | 682 | summary> |
| `void InitializeAll()` | 766 | summary> |
| `void ShutdownAll()` | 817 | summary> |
| `string[] GetRegisteredSubsystemNames()` | 858 | summary> |
| `bool IsSubsystemInitialized(string name)` | 866 | summary> |
| `TimeSpan GetSubsystemInitDuration(string name)` | 874 | summary> |
| `int SubsystemCount` | 882 | summary> |
| `int InitializedCount` | 887 | summary> |

### 源文件 `YamaEngine/Rendering/WorldRenderPipeline.cs`

该文件 1229 行；下列 7 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Diagnostics`, `System.Numerics`, `YamaEngine.RHI`

#### `YamaEngine.Rendering.RenderPassClearFlags`

- 类别：`public enum`
- 声明位置：`YamaEngine/Rendering/WorldRenderPipeline.cs:41`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.RenderPassConfig`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WorldRenderPipeline.cs:62`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：12
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 单个渲染 Pass 的配置信息。 / 控制 RT 格式、深度格式、清除行为和是否启用。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 65 | summary>Pass 名称 (仅用于调试/Profile)。</summary> |
| `bool Enabled` | 68 | summary>是否启用此 Pass。</summary> |
| `RHIFormat RenderTargetFormat` | 71 | summary>渲染目标格式。RHIFormat.Unknown 表示无 RT 绑定。</summary> |
| `RHIFormat DepthFormat` | 74 | summary>深度/模板格式。RHIFormat.Unknown 表示无 DSV 绑定。</summary> |
| `RenderPassClearFlags ClearFlags` | 77 | summary>Pass 开始时的清除标志。</summary> |
| `Vector4 ClearColor` | 80 | summary>清除颜色值 (RGBA, 线性空间)。</summary> |
| `float ClearDepth` | 83 | summary>清除深度值。</summary> |
| `byte ClearStencil` | 86 | summary>清除模板值。</summary> |
| `bool RegisterToRenderGraph` | 89 | summary>是否注册到 RenderGraph (需要 RenderGraph 可用时)。</summary> |
| `bool UseAsyncCompute` | 92 | summary>是否需要异步计算队列 (Compute / AsyncCompute)。</summary> |
| `int Priority` | 95 | summary>Pass 优先级 (影响 RenderGraph 拓扑排序)。</summary> |
| `static RenderPassConfig CreateDefault(RenderPass pass)` | 100 | summary> |

#### `YamaEngine.Rendering.RenderPassStats`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WorldRenderPipeline.cs:200`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 单帧内单个 Pass 的渲染统计信息。 / 用于性能分析和自适应质量系统反馈。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string PassName` | 203 | summary>Pass 名称。</summary> |
| `int DrawCallCount` | 205 | summary>DrawCall 数量。</summary> |
| `long TriangleCount` | 207 | summary>三角形数量。</summary> |
| `int InstanceCount` | 209 | summary>实例数量。</summary> |
| `float GPUTimeMs` | 211 | summary>GPU 执行时间 (毫秒)。</summary> |
| `int DispatchCount` | 213 | summary>Dispatch 调用数量 (Compute Shader)。</summary> |
| `long TotalThreadGroups` | 215 | summary>线程组总数。</summary> |
| `int TextureBindCount` | 217 | summary>绑定纹理数。</summary> |
| `int StateChangeCount` | 219 | summary>状态切换次数 (PSO / RootSignature)。</summary> |
| `static RenderPassStats operator +(RenderPassStats a, RenderPassStats b)` | 222 | summary>累计此帧所有 Pass 的 DrawCall 数。</summary> |
| `void Reset()` | 239 | summary>重置统计。</summary> |

#### `YamaEngine.Rendering.RenderTargetDesc`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WorldRenderPipeline.cs:258`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：9
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>渲染目标描述，用于创建 RT/DS 纹理。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `string Name` | 260 |  |
| `RHIFormat Format` | 261 |  |
| `int Width` | 262 |  |
| `int Height` | 263 |  |
| `int MipLevels` | 264 |  |
| `int SampleCount` | 265 |  |
| `bool AllowUAV` | 266 |  |
| `static RenderTargetDesc ColorRT(string name, int w, int h, RHIFormat fmt,` | 269 | summary>创建标准颜色 RT 描述。</summary> |
| `static RenderTargetDesc DepthRT(string name, int w, int h, RHIFormat fmt = RHIFormat.D24_UNorm_S8_UInt)` | 274 | summary>创建深度 RT 描述。</summary> |

#### `YamaEngine.Rendering.WorldRenderContext`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WorldRenderPipeline.cs:286`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：17
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 每帧渲染上下文，由 WorldRenderPipeline.Execute 接收。 / 包含场景数据、相机、分辨率和上一帧历史资源。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `CameraData Camera` | 289 | summary>主相机数据。</summary> |
| `int RenderWidth` | 291 | summary>视口宽度 (渲染分辨率, 可能低于屏幕分辨率)。</summary> |
| `int RenderHeight` | 293 | summary>视口高度 (渲染分辨率)。</summary> |
| `int ScreenWidth` | 295 | summary>屏幕宽度 (显示分辨率)。</summary> |
| `int ScreenHeight` | 297 | summary>屏幕高度 (显示分辨率)。</summary> |
| `float ResolutionScale` | 299 | summary>分辨率缩放因子 (自适应质量系统输出)。</summary> |
| `int FrameIndex` | 301 | summary>帧索引 (用于 TAA Jitter / 伪随机)。</summary> |
| `float DeltaTime` | 303 | summary>帧间隔时间 (秒)。</summary> |
| `Vector2 JitterOffset` | 305 | summary>子像素抖动偏移 (TAA/TSR 用)。</summary> |
| `SceneRendererReal? SceneRenderer` | 307 | summary>场景引用 (用于遍历可见物体)。</summary> |
| `IRenderScene? Scene` | 309 | summary>待渲染的场景。</summary> |
| `RHITexture? HistoryColor` | 311 | summary>上一帧的颜色历史纹理 (TAA/TSR 用)。</summary> |
| `RHITexture? HistoryDepth` | 313 | summary>上一帧的深度历史纹理 (运动矢量用)。</summary> |
| `RHITexture? HistoryMotionVectors` | 315 | summary>上一帧的运动矢量 (TAA/TSR 用)。</summary> |
| `PostProcessSettings? OverridePostProcess` | 317 | summary>外部导入的后处理设置覆盖 (可选)。</summary> |
| `float GPUTimeBudgetMs` | 319 | summary>当前帧 GPU 时间预算 (毫秒)。</summary> |
| `delegate void RenderPassExecuteDelegate(` | 327 | summary>单个 Pass 的执行回调。</summary> |

#### `YamaEngine.Rendering.RenderPassRecord`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WorldRenderPipeline.cs:338`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：6
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary>单个 Pass 的执行记录。</summary>

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `RenderPass Pass` | 340 |  |
| `RenderPassConfig Config` | 341 |  |
| `RenderPassStats Stats` | 342 |  |
| `double StartTimestamp` | 343 |  |
| `double EndTimestamp` | 344 |  |
| `bool Executed` | 345 |  |

#### `YamaEngine.Rendering.WorldRenderPipeline`

- 类别：`public sealed class`
- 声明位置：`YamaEngine/Rendering/WorldRenderPipeline.cs:357`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：44
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 世界渲染管线: 管理完整的帧渲染流程。 / 从 Z-Prepass 到 UI 合成，每个 Pass 可独立配置、启用/禁用，

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `void AttachToRenderGraph(RenderGraph graph)` | 391 | summary>将管线挂接到指定的渲染图, 后续 Pass 将在该图上注册。</summary> |
| `RenderGraph? AttachedGraph` | 397 | summary>当前挂接的渲染图 (可能为 null)。</summary> |
| `WorldRenderPipeline(RHIDevice device)` | 408 | summary>以 RHI 设备构造渲染管线。</summary> |
| `int EnabledPassCount` | 414 | summary>已启用的渲染通道数量。</summary> |
| `void SetRenderTargetFormat(RHIFormat format)` | 417 | summary>设置渲染目标颜色格式。</summary> |
| `void SetDepthStencilFormat(RHIFormat format)` | 420 | summary>设置深度模板格式。</summary> |
| `void SetGeometryBufferFormats(RHIFormat[] formats)` | 423 | summary>设置几何缓冲通道格式。</summary> |
| `void RegisterMaterial(object materialId, object shaderBytecode, object parameterLayout)` | 429 | summary>注册材质到管线。</summary> |
| `void UpdateMaterialShader(object materialId, object shaderCode)` | 435 | summary>更新材质着色器。</summary> |
| `void UpdateMaterialParameter(object materialId, string parameterName, object value)` | 440 | summary>更新材质参数。</summary> |
| `void UpdateMaterialTexture(object materialId, object slot, object texture)` | 445 | summary>更新材质纹理绑定。</summary> |
| `void SetDefaultMaterial(object material)` | 450 | summary>设置默认材质。</summary> |
| `void SetErrorMaterial(object material)` | 453 | summary>设置错误材质。</summary> |
| `void SetDebugMaterial(object material)` | 456 | summary>设置调试材质。</summary> |
| `int CurrentWidth` | 469 | summary>当前分辨率宽度。</summary> |
| `int CurrentHeight` | 471 | summary>当前分辨率高度。</summary> |
| `float ResolutionScale` | 473 | summary>当前分辨率缩放。</summary> |
| `bool IsInitialized` | 475 | summary>是否已初始化。</summary> |
| `RenderGraph? RenderGraph` | 477 | summary>绑定的 RenderGraph (可为 null)。</summary> |
| `bool UseRenderGraph` | 479 | summary>是否使用 RenderGraph 调度。</summary> |
| `RenderPassConfig GetPassConfig(RenderPass pass)` | 488 | summary> |
| `void EnablePass(RenderPass pass)` | 495 |  |
| `void SetParameter(string name, object value)` | 496 |  |
| `T GetParameter<T>(string name, T defaultValue = default)` | 497 |  |
| `RenderPassStats GetPassStats(RenderPass pass)` | 503 | summary> |
| `RenderPassStats GetTotalStats()` | 509 | summary> |
| `ReadOnlySpan<RenderPassRecord> GetPassRecords()` | 521 | summary> |
| `void Initialize(RHIDevice device, SceneRendererReal? sceneRenderer,` | 536 | summary> |
| `void Initialize(RHIDevice device, SceneRendererReal sceneRenderer, RenderGraph? renderGraph = null)` | 581 | summary> |
| `void Execute(RHICommandList cmd, WorldRenderContext ctx)` | 597 | summary> |
| `void SetPassEnabled(RenderPass pass, bool enabled)` | 733 | summary> |
| `bool IsPassEnabled(RenderPass pass)` | 761 | summary> |
| `void SetPassesEnabled(IReadOnlyList<(RenderPass pass, bool enabled)> settings)` | 767 | summary> |
| `void SetResolutionScale(float scale)` | 782 | summary> |
| `void Resize(int width, int height)` | 790 | summary> |
| `void SetPassExecutor(RenderPass pass, RenderPassExecuteDelegate executor)` | 807 | summary> |
| `void ConfigurePass(RenderPass pass, Action<RenderPassConfig> configure)` | 819 | summary> |
| `RHITexture? GetRenderTarget(string name)` | 834 | summary>获取指定名称的渲染目标纹理。</summary> |
| `RHIDescriptorHandle GetRTV(string name)` | 838 | summary>获取指定名称的 RTV 句柄。</summary> |
| `RHIDescriptorHandle GetDSV(string name)` | 842 | summary>获取指定名称的 DSV 句柄。</summary> |
| `RHIDescriptorHandle GetSRV(string name)` | 846 | summary>获取指定名称的 SRV 句柄。</summary> |
| `RHIDescriptorHandle GetUAV(string name)` | 850 | summary>获取指定名称的 UAV 句柄。</summary> |
| `string GetDiagnosticsString()` | 1176 | summary> |
| `void Dispose()` | 1202 |  |

### 源文件 `YamaEngine/Rendering/WorldRenderer.cs`

该文件 197 行；下列 3 个类型声明。
文件级 using（5）：`System`, `System.Collections.Generic`, `System.Numerics`, `YamaEngine.RHI`, `YamaEngine.Rendering`

#### `YamaEngine.Rendering.WorldRenderer`

- 类别：`public class`
- 声明位置：`YamaEngine/Rendering/WorldRenderer.cs:13`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：22
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 世界渲染器 — 管理大规模开放世界的分层渲染。 / 整合地形、水体、大气、植被、建筑等子系统。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int ChunkSize` | 22 |  |
| `int RenderDistance` | 23 |  |
| `float LodDistance0` | 26 |  |
| `float LodDistance1` | 27 |  |
| `float LodDistance2` | 28 |  |
| `float CullDistance` | 29 |  |
| `Vector3 CameraPosition` | 32 |  |
| `Matrix4x4 ViewMatrix` | 33 |  |
| `Matrix4x4 ProjectionMatrix` | 34 |  |
| `string WorldName` | 38 | summary>世界名称。</summary> |
| `event Action<SceneViewInfo>? OnViewChanged` | 41 | summary>视图变更事件 (相机移动/视锥变化时触发)。</summary> |
| `void RegisterSpecialNode(string name, object node)` | 44 | summary>注册特殊场景节点 (如地形根节点)。</summary> |
| `void RegisterCullProvider(string name, CullProviderDelegate provider)` | 53 | summary>注册剔除提供商 (每帧执行视锥剔除)。</summary> |
| `void RegisterRenderProvider(string name, RenderProviderDelegate provider)` | 62 | summary>注册渲染提供商 (在对应通道录制 GPU 命令)。</summary> |
| `void NotifyPhysicsHeightmapChanged(object heightmapData)` | 71 | summary>通知物理系统地形高度场已变更。</summary> |
| `WorldRenderer(RHIDevice device)` | 78 |  |
| `WorldRenderer(RHIDevice device, RenderGraph graph, SceneRendererReal sceneRenderer) : this(device)` | 83 |  |
| `RenderGraph? RenderGraph` | 90 |  |
| `void Initialize(TerrainRenderer terrainRenderer, SceneRendererReal sceneRenderer)` | 92 |  |
| `void UpdateCamera(Vector3 position, Matrix4x4 view, Matrix4x4 proj)` | 100 |  |
| `void RenderFrame(RHICommandList cmd, WorldRenderContext context)` | 136 |  |
| `void Dispose()` | 157 |  |

#### `YamaEngine.Rendering.WorldChunk`

- 类别：`public class`
- 声明位置：`YamaEngine/Rendering/WorldRenderer.cs:166`
- 继承/泛型尾缀：`: IDisposable`
- 公开/受保护成员：8
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `Vector2Int Coordinates` | 168 |  |
| `int Size` | 169 |  |
| `bool IsLoaded` | 170 |  |
| `BoundingBox Bounds` | 171 |  |
| `WorldChunk(Vector2Int coords, int size)` | 173 |  |
| `void Load()` | 182 |  |
| `void Unload()` | 183 |  |
| `void Dispose()` | 184 |  |

#### `YamaEngine.Rendering.Vector2Int`

- 类别：`public struct`
- 声明位置：`YamaEngine/Rendering/WorldRenderer.cs:187`
- 继承/泛型尾缀：`: IEquatable<Vector2Int>`
- 公开/受保护成员：5
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `int X, Y` | 189 |  |
| `Vector2Int(int x, int y)` | 190 |  |
| `bool Equals(Vector2Int other)` | 191 |  |
| `override bool Equals(object? obj)` | 192 |  |
| `override int GetHashCode()` | 193 |  |

### 源文件 `YamaEngine/Rendering/WorldShaders.cs`

该文件 949 行；下列 6 个类型声明。

#### `YamaEngine.Rendering.WorldShaders`

- 类别：`public static class`
- 声明位置：`YamaEngine/Rendering/WorldShaders.cs:25`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：1
- 命名空间：`YamaEngine.Rendering`
- 源码注释摘要：summary> / 世界渲染着色器集 — 静态 HLSL 字符串。 / 每个着色器可由 RHIDevice.CompileShader() 编译后绑定到 PSO。

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string CommonHeader = @"` | 32 | summary>共享常量缓冲区与工具函数定义。</summary> |

#### `YamaEngine.Rendering.GeometryBufferOutput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/WorldShaders.cs:65`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VertexInput`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/WorldShaders.cs:74`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VSOutputDepth`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/WorldShaders.cs:83`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VSOutputGeometryBuffer`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/WorldShaders.cs:89`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：0
- 命名空间：`YamaEngine.Rendering`

#### `YamaEngine.Rendering.VSOutputFullscreen`

- 类别：`internal struct`
- 声明位置：`YamaEngine/Rendering/WorldShaders.cs:100`
- 继承/泛型尾缀：（无）
- 公开/受保护成员：11
- 命名空间：`YamaEngine.Rendering`

| 成员签名 | 行 | 摘要 |
| --- | ---: | --- |
| `const string ZPrepassVS = CommonHeader + @"` | 146 | summary> |
| `const string ZPrepassPS = @"` | 162 | summary> |
| `const string GeometryBufferVS = CommonHeader + @"` | 180 | summary> |
| `const string GeometryBufferPS = CommonHeader + @"` | 216 | summary> |
| `const string LightResolveCS = CommonHeader + @"` | 274 | summary> |
| `const string SSAOCS = CommonHeader + @"` | 448 | summary> |
| `const string ToneMappingPS = CommonHeader + @"` | 554 | summary> |
| `const string FXAAPS = CommonHeader + @"` | 628 | summary> |
| `const string TAAResolvePS = CommonHeader + @"` | 744 | summary> |
| `const string BloomPS = CommonHeader + @"` | 815 | summary> |
| `const string MotionBlurPS = CommonHeader + @"` | 900 | summary> |

