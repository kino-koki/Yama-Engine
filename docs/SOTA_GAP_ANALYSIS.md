# 与行业 SOTA 引擎的真实差距（2026-11-26，诚实基线）

> 用户目标：「一直做改进，直到引擎达到行业 SOTA 级别」。
> 本文档给出**可判定的差距清单**，并明确哪些在本环境物理上不可能完成。
> **结论先行：不能宣称达到 SOTA，也不可能在单轮/单会话内达成。**

## 对标对象

| 类别 | 代表 | 关键能力 |
|---|---|---|
| 商业物理 | PhysX 5 / Havok / Jolt / Bullet | 完整旋转 CA、GPU 刚体、有限元破坏、车辆/布料、多线程 job graph |
| 游戏引擎 | Unreal 5 Chaos / RAGE / Unity DOTS | Lumen/Nanite 级渲染、Chaos 破坏、Euphoria 式动画物理、主机 SDK |
| 开源引擎 | Godot 4 (Jolt) / Bevy | 全平台导出、编辑器 UX、脚本 VM、资产库、长期社区验证 |

**专有实现（RAGE / Euphoria / Chaos 内部细节）未公开，任何"复刻"宣称都不成立。**

## 层 0：已具备且云端 CI 可验证（十轮积累）

| 能力 | 证据 | 可验证性 |
|---|---|---|
| 质量/元素/能量/动量四本守恒账本 | `ConservationLedger` + 逐项核算测试 | ✅ CI |
| 刚体角动量 L 作状态量、自由进动 | `RigidBody3D` + 2000 步逐位守恒 | ✅ CI |
| XPBD / PBF 流体 / 热-结构-化学双向耦合 | 第一~三轮 | ✅ CI |
| 15 轴扫掠 SAT + TOI 子步回退 + 纯速度级求解 | 第六轮 | ✅ CI |
| 扫掠 AABB BVH → 增量动态 AABB 树（AVL、自由链表） | 第七/八轮 + parity 硬证明 | ✅ CI |
| Sutherland-Hodgman 面裁剪 → 多面流形 + 接触缩减 | 第七/十轮 | ✅ CI |
| 逐点持久 warm start + 快照向前兼容 + 位级回滚重放 | 第八轮 | ✅ CI |
| 迭代式 Conservative Advancement（线性化） | 第十轮 | ✅ CI |
| 音频 FLAC/Vorbis/MP3 参考一致性、看板清零 | 第九轮 | ✅ CI |
| 81 项能力矩阵 + xUnit 静态契约门禁 | `RepoContractTests` | ✅ CI |
| 迭代式 CA → 完整旋转 CA → 角动量 L 版 CA → 割线加速 CA | 第十~十三轮 | ✅ CI |
| 6D wrench → 18D 接触 Jacobian → 两体有效质量 + 摩擦锥缩减 | 第十一~十三轮 | ✅ CI |
| 完整 3×3 接触有效质量矩阵（Cholesky / Jacobi / K^-1/2 白化） | 第十四轮 | ✅ CI |
| 自研边界审计 + 13 个 PackageReference 全 SPDX 署名 | 第十四轮 | ✅ CI |
| Code - OSS 1.148.0 干净 MIT 内置 + 自研 LSP/DAP 桥接 | 第十四轮 | ✅ CI（配置/桥接层） |
| Tuan-CLI skill/hook/MCP/子命令适配层（Yama 侧） | 第十四轮 | ✅ CI（契约层） |
| 3×3 耦合块求解接进 YrPhysicsPipeline（默认关闭、零回归、trace 可观测） | 第十五轮 | ✅ CI |
| 自研 LSP/DAP 协议面扩展（didChange / completion / 异常断点 / 求值） | 第十五轮 | ✅ CI |
| 耦合质量选点缩减接入 YrNarrowPhase（默认关闭、零回归） | 第十六轮 | ✅ CI |
| 全仓第三方引用清单 + 全文无其他引擎源码 URL 门禁 | 第十六轮 | ✅ CI |
| 单一宿主会话编排器：7 状态确定性状态机 + 可注入传输工厂 + E7/E8/DAP 三通道统一 Tick + 非法转移 fail-closed + 快照/回放；纯 C# 统一调试绑定源（未起真子进程 / 未改 XAML / 未跨进程） | 第二十九轮 | ✅ CI |
| E7 编辑器↔运行时相机 transform 双向同步：逐位 pose + revision LWW + echo suppression + 显式冲突 + 确定性回放 + camera_pose/ack 帧协议，真实例化 EditorCameraController（未接 WinUI 帧循环 / 未跨进程） | 第二十八轮 | ✅ CI |
| E8 远程检查器：运行时属性注册表（改动不持久化）+ debug-protocol 六类消息分发 + 真实 NamedPipe 监听与帧循环 + EditorEngineBridge 公开状态适配器（未起子进程 / 未跑端到端连接） | 第二十七轮 | ✅ CI |
| E3 两项接线：断点 UI 订阅 BreakpointHit / StateChanged；DAP Content-Length 帧 + Stream 通道 + 消息层↔会话层闭环（真实子进程 / 管道监听仍未接线） | 第二十六轮 | ✅ CI |
| 固定步长物理时钟接线：确定性 `FixedStepClock` 指定为脚本 `_physics_process` 唯一入口（调度层、非求解器精度），暂停时冻结时钟；E3 剩余项静态复核仍为空 | 第二十五轮 | ✅ CI |
| 帧循环真正闭合：`YamaScriptHost` 接进 `EngineSystems.Tick`，S9 帧级断点钩子接线（非源码级），E3 口径回漂更正；并修复并行 AI NPC 合入引入的 csproj 编译断裂（恢复 Reality/CodeOss，保留其全部功能改动） | 第二十四轮 | ✅ CI |
| 声明→运行时接线（*.yscript + target 场景对象 + fail-closed 加载器 + 项目系统入口），补齐第二十二轮只接到测试的半条链路 | 第二十三轮 | ✅ CI |
| YAMA 行为层声明接线（schema + 声明→L2 绑定 ABI 真还原 / 非 VM）+ ABI 规格文档口径更正 + 引擎侧 14 命令 | 第二十二轮 | ✅ CI |
| YAMA 主语言面收口（强制项目契约 / 7 个可插拔模块零内置 / 能力面裁剪，L3 物理裁剪如实标未做）+ 引擎侧 12 命令 | 第二十一轮 | ✅ CI |
| Python 门禁语义双实现进 C# xUnit（模板未启用如实标记）+ 引擎侧桥接接线（10 命令 / IsMinimalWebBuild）+ 口径反回漂断言 | 第二十轮 | ✅ CI |
| Code - OSS 1.148.0（最新稳定版）最轻量 web-only 干净 MIT 构建面 + 6 文件 SHA-256 离线校验 | 第十九轮 | ✅ CI |
| Tuan-CLI 真实被调用能力（MCP / 插件 / 独立 CLI 三入口真委派，7 个只读动作） | 第十九轮 | ✅ CI |
| 块线性求解器谱系（Direct/块 Jacobi/块 GS/块 PCG）+ 双判据安全退回 | 第十八轮 | ✅ CI |
| 病态 K 的收敛边界可判定（残差/解漂移/退回/四开关联动） | 第十八轮 | ✅ CI |
| 跨接触点 3m×3m 全局块耦合求解接入（默认关闭、零回归、trace 可观测） | 第十七轮 | ✅ CI |
| 三开关联动验证（全局求解 / 选点缩减 / 单点块解） | 第十七轮 | ✅ CI |
| **387 项反射断言 + 5 个音频用例真实执行** | `build.yml` Test step | ✅ CI |

这一层是**确定性、可回放、云端编译并执行**的，属于可信的工程基线。

## 层 1：真机 GPU / 渲染（本环境做不到）

| 缺口 | 为什么沙盒做不到 |
|---|---|
| Vulkan/D3D12 后端真实 GPU 帧、PBR/Lumen 级管线端到端 | 无 GPU、无驱动、无窗口系统 |
| `0xC0000005` 原生崩溃 minidump 定位 | 需要 Windows 真机 + 调试器 |
| 百万粒子 / 1000+ 刚体堆叠压测、帧时间预算 | 需要 GPU + 性能采样器 |
| 多线程 job graph / task stealing | 需要真机并发剖析，CI 单 runner 不能代表 |

## 层 2：平台与导出（本环境做不到）

iOS / Android / Web(WASM) / 主机 SDK（PS5/Xbox/Switch）导出模板、
代码签名、平台 ABI、商店合规 —— 全部需要各平台 SDK 与授权，
仓库里目前只有 5 个适配层占位。

## 层 3：生态与工程化（需要团队与时间）

编辑器 UX 打磨、GDScript/C# 脚本 VM 的完整语义与调试器、资产商店、
文档/教程/示例工程、插件生态、多版本兼容策略、CI 矩阵（多 OS/多编译器）、
长期回归与社区 issue 验证 —— 这些不是"写几个 .cs"能补的。

## 层 4：专有与不可复现

RAGE 的破坏/流体、Euphoria 的主动布娃娃、Chaos 的缓存破坏、
Nanite/Lumen 的几何与光照 —— 均为未公开专有实现，
**不存在公开可对照的验收口径**，因此连"差距"都无法量化。

## 沙盒环境的硬约束（不可绕过）

- 本地无 `.NET` / `csc` / `mono` / `msbuild` / `cargo`；
  所有编译验证都通过**云端 GitHub Actions** 完成（`-warnaserror` + Test + Smoke）。
- 无 GPU、无 Windows 真机、无主机 SDK、无平台签名能力。
- 单人、单会话、无外部用户验证。
- token 为 `repo` 全权限且已出现在聊天记录里，有效期有限。

## 可判定的验收门槛（若真要逼近 SOTA）

| Gate | 判定 | 本环境 |
|---|---|---|
| G0 工程基线 | Build/Test/Smoke 全绿、看板 0 条 | ✅ 已达成 |
| G1 确定性 | 快照回滚重放逐位一致 | ✅ 已达成 |
| G2 守恒 | 质量/元素/能量/动量/角动量可核算 | ✅ 已达成 |
| G3 音频 | 三类解码器与参考一致 | ✅ 已达成（单夹具） |
| G4 GPU 帧 | 真实 GPU 渲染帧与截图比对 | ❌ 需真机 |
| G5 规模 | 1000+ 刚体 / 百万粒子帧预算 | ❌ 需真机 |
| G6 平台 | 5+ 平台导出并实机运行 | ❌ 需 SDK |
| G7 生态 | 脚本 VM 调试器 / 资产库 / 文档 | ❌ 需团队 |
| G8 外部验证 | 第三方 star/fork/issue/复现报告 | ❌ 需时间 |

**G0–G3 已闭合；G4–G8 不是"再写几轮代码"能跨过的，是环境、团队与时间问题。**

## 本轮（第十轮）在 SOTA 方向上的真实增量

- CCD 从「整帧保守膨胀」升级为「迭代式 CA」（行业 CCD 的标准形态，线性化版）
- 接触流形从「单面 + Id 冲突风险」升级为「多面 + `(faceId,pointId)` 分段 + 几何缩减」
- 全部默认关闭、零回归、121 项断言云端真实执行

**这缩小的是「算法层的可判定差距」，没有缩小 G4–G8。**

## 结论

继续改进可以做的是：**把可判定层（G0–G3）做深、做严、做到无假绿**。
「行业 SOTA」需要 G4–G8，本环境物理上不具备条件，因此
**不能宣称，也不应承诺在若干轮内达成**。任何声称"已达到 SOTA"的交付
都会与本文档矛盾，不予采纳。
