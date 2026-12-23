# Changelog

本文件遵循 [Keep a Changelog](https://keepachangelog.com/zh-CN/1.1.0/) 与语义化版本。
原型阶段版本号以 `0.x` 表示，**未发布正式版本**；条目以 `main` 分支真实提交为准。

## [Unreleased]

### 修复（2026-12-23 口径与合规收口）

- 全站（中文 11 页 + 英文 9 页）许可证宣称统一为 MITNC-1.0；删除「三后端 / PhysX 集成」「商用无需授权费 / 无法律障碍」等与 `LICENSE`、`PLATFORM_MATRIX.md` 冲突的对外宣称；首页中英 JSON-LD 与 `manifest.webmanifest` 同步。
- `NOTICE` 合入 main，并修正自身许可口径与 Roslyn 的 SPDX 标注（Apache-2.0，非 MIT）。
- 收紧存档组件反序列化：`YamaEngine/Gameplay/SaveSystem.cs` 的 `ResolveComponentType` 只接受编译期白名单类型，删除 `Type.GetType(typeName)` 回落。
- 统一 glTF 外部资源路径口径：`YamaEngine/Assets/glTFImporter.cs` 与严版 `Assets/Importers/glTFImporter.cs` 一致，绝对路径一律拒绝。
- README / 官网 `status` / `index` / `why` / `get-started` / `ARCHITECTURE.md` 的规模快照、GPU 状态、SDK 版本、还原指令与测试双口径对齐实测。
- `CONTRIBUTING.md` 修正仓库名（`Yama-Engine`）、SDK 版本（10.0.203）与 sln 外 3 个工程的还原指令。
- 清理 `docs/website/` 下 5 个无引用的一次性注入/回滚脚本。
- 新增 `docs/STATUS_ALIGNMENT_2026-12-23.md`，集中声明历史状态报告中已过时的 GPU / 规模表述。

### 合入

- 将 `feat/repo-gap-closure` 上已写好但未合流的 `CHANGELOG.md`、`NOTICE`、`SECURITY.md`、`CODE_OF_CONDUCT.md`、`docs/GAP_ANALYSIS_CORRECTED.md`、`scripts/path_guard.py`、`ci/repo-guards.yml` 纳入 main。`ci/repo-guards.yml` 仍为模板，未移入 `.github/workflows/`、未启用。

### 修复（原有条目）

- 移除 `YamaEngine/Audio/VorbisDecoder.cs` 中写死到开发者本机用户目录的调试输出，改为系统临时目录。
- `YamaEngine/DCC/DCCBridge.cs` 的 DCC 自动探测支持环境变量覆盖，不再只能依赖特定安装路径；修正 Assimp 安装提示。
- 修正 README 中 Tests 徽章复用 Build 徽章的问题。
- 修正 `docs/FOUNDATION_STATUS.md` 中 `.NET 8.0.422` 的过时口径，统一为 `global.json` 锁定的 `10.0.203`。

### 新增

- `SECURITY.md`（漏洞上报、原生崩溃 dump、凭据处理规范）。
- `CODE_OF_CONDUCT.md`、`NOTICE`（第三方依赖与许可证）。
- `docs/GAP_ANALYSIS_CORRECTED.md`：以远端 `main` 为基准的差距分析，撤回基于本地残缺副本的误判。
- `ci/repo-guards.yml`（模板，未启用）+ `scripts/path_guard.py`：无需 SDK 的静态仓库守卫（硬编码路径 / 孤儿源码 / 治理文件 / 占位台账）。

## [0.0.1] — 2026-11-18

### 修复

- Vorbis 解码器：修复 MDCT 逆变换就地（in-place）别名覆盖缺陷，参考信号相关系数 0.075 → 0.966（`3411fcf`）。
- 同批次修复 floor1 高邻居未更新、补齐 FLAC / MP3 / Vorbis 解码器实现。

## [0.0.1-pre] — 2026-11-01

### 修复

- 全部托管 C# 项目编译错误清零（`YamaEngine.Tests` 115→0，`2f4f8b8`；`YamaEditor` 56→0，`b900c87`）。
- 历史峰值 1414 个编译错误（2026-08-07）→ 374（2026-08-22）→ 0（2026-11-01）。
- WinUI 3 XAML 框架适配、CS0246 / CS0104 / CS0115 / CS9244 等根因分类修复。

### 新增

- `.github/workflows/build.yml`：`-warnaserror` 构建门禁 + xUnit 1559 用例 + `YamaCLI smoke 60` 无头回归。
- `scripts/build_verify.ps1`：本地可复现构建与真实报告。
- `docs/` 下多份基于真实 `dotnet build` 输出的状态报告。

## [基线] — 2026-08-22

- 首个提交 `fa66f5f`「基线提交：抢救前快照」，仓库纳入版本管理。
- 此前开发以文件时间戳为可考证据，见 `README.md` 的「项目起点」说明。

---

> 说明：本文件由仓库真实提交历史整理。2026-11-15 的构建状态（0 错误 / 0 警告）以 `README.md` 与 CI 输出为准。
