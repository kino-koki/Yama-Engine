# 依赖锁与可复现性清单（2026-12-23）

> 本文件是**声明式锁清单**，由各 `.csproj` 的 `PackageReference` 与 `global.json` 实测汇总，
> **不是** `packages.lock.json` / `dotnet restore --use-lock-file` 产出的解析式锁文件：生成环境无 .NET SDK，
> 无法产出含传递依赖与内容哈希的官方锁文件。机器可读版见 [`SBOM.json`](SBOM.json)（CycloneDX 1.5）。

## SDK 与运行面

| 项 | 锁定值 | 来源 |
|---|---|---|
| .NET SDK | `10.0.203`，`rollForward: latestFeature` | `global.json` |
| 目标框架 | `net10.0` / `net10.0-windows10.0.19041.0` | 各 csproj |
| Windows App SDK | `1.8.260529003`（构建工具 `10.0.26100.4654`） | `YamaEditor.csproj` |
| Vulkan 驱动 | 1.3+（推荐 1.4） | README 环境要求 |
| NuGet 源 | 华为云 / 腾讯云 / nuget.org，各 30s 超时 | `NuGet.config` |

## NuGet 包（版本显式固定）

| 包 | 版本 | 声明 SPDX | 引用工程 |
|---|---|---|---|
| `ImGui.NET` | `1.90.8.1` | MIT | YamaEngine |
| `LiteNetLib` | `1.3.1` | MIT | YamaEngine |
| `Microsoft.CodeAnalysis` | `4.9.2` | Apache-2.0 | YamaEngine |
| `Microsoft.CodeAnalysis.CSharp` | `4.9.2` | Apache-2.0 | YamaEngine |
| `Microsoft.CodeAnalysis.CSharp.Scripting` | `4.9.2` | Apache-2.0 | YamaEngine |
| `Microsoft.CodeAnalysis.Scripting` | `4.9.2` | Apache-2.0 | YamaEngine |
| `Microsoft.NET.Test.Sdk` | `17.11.1` | MIT | YamaEngine.Tests |
| `Microsoft.Windows.SDK.BuildTools` | `10.0.26100.4654` | UNVERIFIED | YamaEditor |
| `Microsoft.WindowsAppSDK` | `1.8.260529003` | UNVERIFIED | YamaEditor |
| `Silk.NET.Core` | `2.22.0` | MIT | YamaEditor, YamaEngine, YamaVulkanSandbox |
| `Silk.NET.GLFW` | `2.22.0` | UNVERIFIED | YamaVulkanSandbox |
| `Silk.NET.Maths` | `2.22.0` | UNVERIFIED | YamaVulkanSandbox |
| `Silk.NET.Shaderc.Native` | `2.22.0` | UNVERIFIED | YamaCel2DSandbox |
| `Silk.NET.Vulkan` | `2.22.0` | MIT | YamaEditor, YamaEngine, YamaVulkanSandbox |
| `Silk.NET.Vulkan.Extensions.EXT` | `2.22.0` | MIT | YamaEngine, YamaVulkanSandbox |
| `Silk.NET.Vulkan.Extensions.KHR` | `2.22.0` | MIT | YamaEngine, YamaVulkanSandbox |
| `Silk.NET.Windowing` | `2.22.0` | MIT | YamaEngine |
| `Silk.NET.Windowing.Common` | `2.22.0` | UNVERIFIED | YamaVulkanSandbox |
| `Silk.NET.Windowing.Glfw` | `2.22.0` | UNVERIFIED | YamaVulkanSandbox |
| `StbImageSharp` | `2.22.5` | MIT | YamaEngine |
| `Vortice.Mathematics` | `1.9.3` | MIT | YamaEngine |
| `xunit` | `2.9.3` | Apache-2.0 | YamaEngine.Tests |
| `xunit.runner.visualstudio` | `2.8.2` | Apache-2.0 | YamaEngine.Tests |

共 **23** 个直接包引用。SPDX 取自 `docs/THIRD_PARTY_INVENTORY.json`；标 `UNVERIFIED` 的项须在启用解析式锁文件前补核。

## 二进制与子模块

- `third_party/dxc/x64/`：DXC `dxc.exe` / `dxcompiler.dll` / `dxil.dll`（v1.9.2609），随仓库 tracked，由 `Directory.Build.props` 的 `CopyDxcNativeBinaries` 拷入输出目录。再分发时按 DXC 上游许可附许可文本。
- `ide/codeoss/upstream`：submodule 指向 `microsoft/vscode.git` tag `1.148.0`，commit `661626d0e72f97806550790a98fb87116c9db825`，MIT；`compiledInThisRepo=false`。
- `YamaEngineBridge`：C++ vcxproj + Assimp 桥接，需 VS MSBuild，不在 dotnet CLI 构建范围。
- `YamaEngine.Native` / `YamaEngine.Rust`：C++/Rust 语言岛，均不在 CI 构建矩阵。

## 局限

1. 无传递依赖解析图、无内容哈希、无 `packages.lock.json`；版本固定只到直接引用层。
2. 原生二进制（DXC、Assimp、SDL2、OpenAL、Vulkan 运行时）由环境或仓库提供，不在 NuGet 图内。
3. 补 `docs/SBOM.json` 与本清单不等于已完成第三方许可证义务审计；再分发请逐项核对 `NOTICE`。

补齐路径：在具备 .NET 10.0.203 的机器上执行 `dotnet restore --use-lock-file`，把生成的 `packages.lock.json` 纳入版本控制，并用 CycloneDX 工具重生成含传递依赖的 SBOM。
