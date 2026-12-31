# YamaUI 即时模式前端：开源轻量框架的二次深度开发

## 定位

YamaUI 原本是保留模式（retained mode）树：`UIElement` + 两阶段布局 + 稀疏属性。
迭代 3 增加了**第二套前端**：即时模式（immediate mode），两者共享同一份 `UIRenderList`、
同一个 `IUIRenderBackend`、同一个合批器与软件光栅。引擎编辑器外壳继续用保留模式，
调试面板 / 性能 HUD / 运行时调参用即时模式，互不干扰。

## 参照的开源轻量框架

| 项目 | 许可 | 借鉴的设计 |
|---|---|---|
| Dear ImGui | MIT | 即时模式范式、`ImGuiContext` 集中状态、`ImGuiIO` 输入契约、`ImDrawList -> ImDrawData -> 渲染后端` 的绘制管线、字体图集 [citation:3][citation:1][citation:11] |
| Nuklear | MIT 或公有领域 | 「输入状态进 / 绘制命令出」、无全局隐藏状态、低内存、可选顶点缓冲输出 [citation:2][citation:13] |
| Clay | zlib | 渲染器无关、只输出排序后的渲染指令数组、arena 式低分配内存 [citation:4][citation:10] |

YamaUI 是 C# 重写与深度改造，**没有引入上述项目的任何源码、二进制或 NuGet 包**，
框架依然零第三方依赖。差异点：

1. **状态不全局**：状态在 `UIImmediate` 实例的稀疏字典里，无 static 上下文；可多实例并存。
2. **ID 用栈路径**：`Tools/Apply` 而不是字符串哈希，无哈希冲突、可人工排查、可持久化。
3. **命令流同源**：即时模式产出的就是保留模式那套 `UIRenderCommand`，因此自动获得
   合批、脏矩形、软件光栅与 Vulkan 接缝，不需要第二套渲染后端。
4. **互补而非替代**：`UIImmediateApp` 与 `UIApp` 都实现同一后端契约，可在一帧里混用。

## 帧生命周期

```
BeginFrame(viewport, pointer, down)  -> 清空命令、推进帧号、绘制背景
  BeginPanel(name, rect)             -> 压 ID 栈、PushClip、设光标
    Button / Slider / Text / ...      -> 命中 + 状态 + 追加命令
  EndPanel()                         -> PopClip、弹 ID 栈
EndFrame()                           -> 返回 UIRenderList
```

`UIImmediateApp.Tick` 把返回的命令流交给 `IUIRenderBackend.Execute`，
与 `UIApp.Tick` 的 `Measure -> Arrange -> Render -> Execute` 并列。

## 控件面

`BeginPanel / EndPanel / SameLine / Separator / Text / Button / Slider / Checkbox / Combo`。
状态只保留交互必需字段（`UIWidgetState`），没有控件对象、没有模板、没有回调注册。
