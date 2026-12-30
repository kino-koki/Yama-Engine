# YamaUI 多轮迭代记录

> 在 `feat/yama-ui-framework` 分支上连续迭代，每轮一个独立 commit，父提交串成一条可回溯的历史。
> 设计参照（均为宽松许可的轻量开源项目，仅借鉴架构思想，**未引入任何第三方源码/二进制**）：
> - Dear ImGui（MIT）：即时模式、ImGuiContext / ImGuiIO、`ImDrawList -> ImDrawData -> 渲染后端` 的绘制管线、字体图集 [citation:3][citation:1][citation:11]
> - Nuklear（MIT / 公有领域）：无全局隐藏状态、「输入状态进 / 绘制命令出」、可选顶点缓冲输出 [citation:2][citation:13]
> - Clay（zlib）：渲染器无关、只输出排序后的渲染指令数组、arena 式低分配内存、FIT/GROW/FIXED/PERCENT 尺寸模型 [citation:4][citation:10]

## 轮 1 — 渲染管线深度开发

从「控件直接追加命令」升级为「命令流 -> 编译 -> 批次 + 顶点缓冲 -> 可插拔 GPU 录制」：

| 新增 | 作用 |
|---|---|
| `UIVertex` / `UIVertexBuffer` | 6 顶点 quad、数组复用、无每帧分配 |
| `UIBatch` / `UICommandBuffer` | 批次表 + 顶点缓冲（对标 ImDrawData） |
| `UIRenderBatcher` | 连续同裁剪/透明度/纹理/类型的命令合批；文本按字形图集 quad 展开 |
| `IUIGpuRecorder` / `UIGpuBackend` | 一行接缝接入 YamaEngine.RHI.Vulkan |
| `UIDirtyRects` | 脏矩形合并与裁剪，供局部重绘 |
| `IUIFontProvider` / `UIBitmapFontProvider` / `UIFontAtlas` | 位图字体图集化，TTF 图集可无缝替换 |

自检：`YamaUI.Demo/IterChecks.cs` 的 `Round1()` 覆盖 quad 布局、合批、裁剪切换、字形 quad、录制器、脏矩形、图集度量。
