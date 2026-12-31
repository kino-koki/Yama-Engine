# 平台与导出矩阵（对照 Godot 3.5 官方支持列表）

> Godot 3.5 官方：编辑器与导出支持 Windows 7+ / macOS 10.12+ / Linux / HTML5(WebAssembly)；
> 运行导出项目支持 Android 4.4+ / iOS 10+ / 主机 / 无头 Linux+macOS 服务器。
> Yama 远端 `Platform/` 只有 7 个文件、5 个适配层。下表逐平台给真实状态。

| 平台 | Godot 3.5 | Yama 对应 | 渲染后端 | 状态 | 下一步 |
|---|---|---|---|---|---|
| Windows 7+ x64 | ✅ | `Win32Window.cs`(535) / `YamaEditor`(自研 YamaUI) | Vulkan 1.4 | **唯一主目标** | 真机 S3–S12 |
| Windows 32-bit | ✅ | `Platforms=x64`（csproj 固定） | — | ❌ | 若要 32 位需改 csproj |
| macOS 10.12+ (x86/ARM) | ✅ | 仅 `SDL2Window.cs` 通用层 | 无 Metal / 无 GL | ⚠️ CI 编译/自检已过，运行导出缺失 | `macos-latest` 门禁已落地，补适配层 / MoltenVK |
| Linux (x86/ARM) | ✅ | `LinuxAdapter.cs`(831) + SDL2 | 无 GL | ⚠️ 部分 | `ubuntu-latest` 门禁已落地（编译 + 自检 + smoke） |
| HTML5 / WebAssembly | ✅ | 无 | **无 GLES2 后端** | ❌ 阻断 | 先补 GLES2 或砍宣称 |
| Android 4.4+ | ✅ | `AndroidAdapter.cs`(788) | Vulkan(部分设备) | ⚠️ 未出包 | 出包 + 真机安装 |
| iOS 10+ | ✅ | 无适配层 | — | ❌ 缺失 | Xcode 工程 + MoltenVK |
| 主机 PS5/Xbox/Switch | 第三方发行商 | `Platforms/ConsoleSDKAbstraction.cs`(994，74 处 TODO) | — | 占位·NDA | 条件编译隔离，默认不编入 |
| 无头服务器 | ✅ | `YamaCLI smoke 60` | 无 | ✅ 已实现 | 纳入 S1 |
| HarmonyOS | Godot 无 | `HarmonyOSAdapter.cs`(622) | — | 扩展项 | 不计入 Godot 对照 |

## 渲染后端的关键阻断

Godot 3.5 用 **OpenGL ES 2.0（移动 / Web 推荐）+ OpenGL 2.1（桌面推荐）** 双渲染器按平台分级。
Yama csproj 注释明确「D3D12 后端已废弃并整体删除，**唯一图形后端是 Vulkan**」。
这意味着：

- **Web / 低端移动**在补齐 GLES2 之前无法支持（Vulkan 在浏览器不可用，低端 Android 未必有 Vulkan 1.3）。
- 不要再写「跨平台全支持」的宣称，除非先补后端或明确降级目标平台。

## 导出模板清单（本轮补的骨架）

`Templates/Export/<platform>/template.json` 六份，定义「运行时二进制 + 资源根 + 清单 + 启动参数」的契约。
**它们是规格，不是可运行包**；产出真实包需要 `YamaCLI build --platform <p>` + 真机编译。

| 平台 | 模板 | 状态 |
|---|---|---|
| windows | `Templates/Export/windows/template.json` | 规格已补，待实现 |
| linux | `Templates/Export/linux/template.json` | 规格已补，待实现 |
| macos | `Templates/Export/macos/template.json` | 规格已补，缺适配层 |
| web | `Templates/Export/web/template.json` | 规格已补，**缺 GLES2 后端** |
| android | `Templates/Export/android/template.json` | 规格已补，待出包 |
| ios | `Templates/Export/ios/template.json` | 规格已补，缺适配层 |

## 主机 SDK 的处理（NDA 边界）

`ConsoleSDKAbstraction.cs` 里 `PS5SDKStub` / `XboxSDKStub` / `SwitchSDKStub` 都是 TODO，
第 925/932/938 行直接 `throw new PlatformNotSupportedException("... Build with PS5 symbol.")`。
Godot 3 也是靠第三方发行商解决主机。建议：

1. 用 `#if YAMA_WITH_CONSOLE_SDK` 包住这些类型，默认构建**根本不编译**；
2. 文档写「主机需自行取得授权」，删掉任何「支持 PS5」的误导表述；
3. 不要让 stub 出现在 Release 产物里（`capability_audit.py` 加了 `console_stub` 检查）。

## 验收

- S12：`YamaCLI build --platform <p>` 每平台出包，干净机器解压即运行
- 三平台 CI：`windows-2022` / `ubuntu-latest` / `macos-latest` ✅ 已达成（build + 建模/UI/桥自检 + xUnit + smoke 全绿，PR #206）

> **前置阻断已解除（2026-12-31）**：`YamaEngine.Tests` / `YamaRuntime` / `BlenderBridge` 全部降到 `net10.0`，
> `RuntimeIdentifier win-x64` 与 `UseWinUI` 已移除；`YamaEditor` 改用自研 YamaUI，无 Windows App SDK 依赖。
> macOS 最新 runner 为 arm64，矩阵中该平台用 `AnyCPU`，Windows/Ubuntu 用 `x64`。
> 若个别测试确需 Win32 用例，按 `[SupportedOSPlatform("windows")]` 收口。

## 内置建模与自研 UI 的三平台可运行面

YamaModel（双精度 BSP-CSG 内核）与 YamaUI（零依赖保留/即时双模 UI 框架）在三平台门禁中
都执行真实自检而非仅编译：原语体积、精确布尔与水密性、STL/OBJ/GLB 往返、声明式管道严格回滚、
SDF 对偶轮廓闭合、UI 布局/命中/合批/软件光栅像素、3D 视口着色三角形、编辑器无头帧循环与导出。
Vulkan 1.4 彩色三角形闭环**已在真实 GPU 上渲染成功**（`YamaVulkanSandbox` / `YamaEditor/Controls/TriangleRenderer.cs`），
建模内核的网格上传复用同一 `RHIDevice` 路径；逐文件证据与剩余 L4 证据归档项见 `docs/GPU_RENDERING_STATUS.md`。
