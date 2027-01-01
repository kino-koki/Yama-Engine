# Yama-Engine

C# / .NET 10 从零构建的游戏与建模引擎原型：Vulkan 1.4 单后端、手写渲染与物理，内置自研 UI 框架与双精度建模内核。

![License](https://img.shields.io/badge/license-MITNC--1.0-olive.svg)
![.NET](https://img.shields.io/badge/.NET-10.0--203-512bd4.svg)
![Vulkan](https://img.shields.io/badge/Vulkan-1.4-b71b1b.svg)
![Build](https://github.com/kino-koki/Yama-Engine/actions/workflows/build.yml/badge.svg)

## 当前状态

- 主体为 **约 85.7 万行强有效代码**（业务/框架调用链 + 门禁实际执行的测试码），其余为 HLSL/C++/Rust 辅助源码与少量必要文档。
- 10 个托管项目在三平台矩阵（`windows-2022` / `ubuntu-latest` / `macos-latest`）下以 `-warnaserror` 编译，xUnit 套件、建模/UI/桥接自检、CLI 契约与 `smoke 60` 无头冒烟作为回归门禁。
- **基础渲染闭环已真机验证**：Vulkan 1.4 彩色三角形（交换链、管线、PSO、顶点缓冲、绘制、呈现、FPS 帧循环），证据见 [`docs/GPU_RENDERING_STATUS.md`](docs/GPU_RENDERING_STATUS.md)。
- ReSTIR / SVGF / PathTracer 已接入 `SceneRendererReal.RenderScene` 主循环（L3），**尚缺 L4 GPU command-list 集成**与真机出图/帧时间基线，见 [`docs/PIPELINE_WIRING.md`](docs/PIPELINE_WIRING.md)。
- 已知未定位问题：0xC0000005 在描述符生命周期 / 同步原语 / 资源销毁竞态路径；空 PSO 句柄路径已转为托管异常。

> 口径声明：0 错误 0 警告是 `Directory.Build.props` 显式抑制后口径；静态真实引用不等于运行时每帧执行；仓库内预算数字为登记预算而非实测性能。本仓库已清理生成器产出的索引文档、组件目录、能力台账与门禁覆盖台账等元数据，不再以行数规模作为能力指标。

## 主要模块

| 模块 | 内容 |
|---|---|
| `YamaEngine/` | 引擎核心：Rendering / Physics（手写 GJK-EPA-SAT）/ AI / Audio / Animation / Assets / ECS / RHI / Vulkan |
| `YamaModel/` | 双精度建模内核：BSP-CSG 布尔、水密校验、声明式管道与事务快照、STL/OBJ/GLB/3MF 往返、SDF 表达式前端 + Surface Nets |
| `YamaUI/` | 零 NuGet、零 XAML 的自研 UI：元素树、两阶段布局、保留/即时模式共用命令流、帧录制回放与像素差分 |
| `YamaEditor/` | 基于 YamaUI 的无头编辑器外壳 |
| `YamaCLI/` | `yama model` / `yama ui frame` 等无头出口，产出 AI 可观察的 JSON、PPM、指纹与操作日志 |
| `YamaEngine.Tests/` | xUnit 套件与建模内核集成检查 |

## 环境要求

| 依赖 | 版本 |
|---|---|
| .NET SDK | 10.0.203（`global.json` 锁定） |
| Vulkan 驱动 | 1.3+（推荐 1.4，仅真机 GPU 路径） |
| Visual Studio 2022 | 仅 C++ 原生桥 `YamaEngineBridge` 需要 MSBuild |

## 构建

```powershell
dotnet build YamaEngine\YamaEngine.csproj -c Debug -warnaserror
dotnet build YamaUI\YamaUI.csproj -c Debug -warnaserror
dotnet build YamaModel\YamaModel.csproj -c Debug -warnaserror
dotnet build YamaEditor\YamaEditor.csproj -c Debug -warnaserror
dotnet test YamaEngine.Tests\YamaEngine.Tests.csproj

dotnet run --project YamaCLI\YamaCLI.csproj -- model eval "box(2,2,2) | diff(cylinder(0.6,3))" --out part.stl
dotnet run --project YamaCLI\YamaCLI.csproj -- ui frame --out frame.json
dotnet run --project YamaCLI\YamaCLI.csproj -- ui replay frame.json --out frame.ppm
dotnet run --project YamaCLI\YamaCLI.csproj -- ui diff frame.json frame.json
dotnet run --project YamaCLI\YamaCLI.csproj -- model sdf "sphere(1) & box(0.9,0.9,0.9)" --out sdf.stl
dotnet run --project YamaCLI\YamaCLI.csproj -- model log "box(2,2,2)" --out ops.json
dotnet run --project YamaCLI\YamaCLI.csproj -- model replay ops.json --out replayed.stl
```

`python3 scripts/high_risk_audit.py --gate` 是唯一的静态回归守卫，逐条核对高危修复不得回退。

## 许可证

[MITNC-1.0](./LICENSE)（MIT + NO CLAUDE License，`LicenseRef-MITNC-1.0`）：源码可用、非 OSI 开源，第 2 节排除条款须随所有副本与衍生作品流转。第三方组件各自保留原许可，见 [`NOTICE`](./NOTICE)。
