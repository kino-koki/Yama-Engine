# YamaModel 与 Yama 的接入（迭代 6）

## 一条几何数据流

```
YMMesh (double 顶点 + 索引三角形)
   |-- YMValidator / YMRepair        水密性、非流形、严格模式回滚
   |-- YMViewportRenderer           投影 + Lambert 着色 + 背面剔除 + 画家排序
   |     -> UIRenderList(FillTriangle / DrawLine)  ->  软件光栅 / Vulkan 后端 -> 像素
   |-- YamaRhiBridge.ToBuffers      float 位置/法线 + uint 索引
   |     -> IYamaMeshSink.Upload     ->  YamaEngine.RHI 顶点/索引缓冲
   |-- YMExporters                  STL(binary/ascii) / OBJ 文件
```

`YamaUI` 通过 `ProjectReference` 内置 `YamaModel`，`YamaEditor` 同时引用两者；
没有第三方包、没有 native 库、没有第二套渲染栈。

## 3D 视口控件

`UI3DViewport`（`YamaUI.Controls`）是普通 `UIControl`：参与同样的 Measure/Arrange/Render、
命中测试、焦点与裁剪栈。它把 `YMMesh` 交给 `YMViewportRenderer` 生成 2D 命令，
因此软件光栅后端、合批器、脏矩形、PPM 出图全部自动可用。交互：拖拽轨道、滚轮缩放、
Shift+拖拽平移、F 复位、上下键缩放；`Fit()` 按包围盒构图。

## 引擎 RHI 接缝

`IYamaMeshSink.Upload(name, float[] positions, float[] normals, uint[] indices)` 是唯一接入点。
`YMRhiBuffers` 由 `YamaRhiBridge.ToBuffers` 生成（双精度几何在最后一刻才转 float）。
接入 `YamaEngine.RHI.Vulkan` 时实现一个 sink，把数组交给引擎现有缓冲创建/上传函数即可；
框架不引用任何具体 RHI 类型，避免编译期耦合。`YMNullMeshSink` 是无 GPU 环境的记账实现，
保证链路在无头 CI 里也可自检。

## 编辑器接线

`YamaEditor/EditorShell.cs` 用 `UIModelDocument` 管理零件（默认 Bracket = Box - Cylinder，
以及带孔齿轮），Outliner 切换激活件、Inspector 显示三角数/体积/水密性并控制相机与线框、
状态栏显示 `YMValidationReport`。`UIModelCommands` 把 `Model.AddBox / AddCylinder /
CutCylinder / Validate / ExportStl / SubmitRhi / Viewport.Fit` 注册到 `UICommandRegistry`，
菜单、工具栏按钮、Ctrl 快捷键和事件总线共用同一入口；root 的 `KeyDown` 处理器把
`UIKeyEventArgs` 转成命令执行。

## 可运行产物

`YamaEditor` 是无头可运行程序（`dotnet run --project YamaEditor`），每轮显式 Tick 后：

- 断言文档 / 视口 / 命令 / 输入路由接线与水密性
- 导出 `yama_editor_part.stl`、`yama_editor_part.obj`
- 导出 `yama_editor_shell.ppm`（软件光栅出的整帧像素，含 3D 着色三角形）
- 向 `IYamaMeshSink` 提交一次缓冲

`YamaUI.Demo` 的 `IterChecks.Round6()` 覆盖三角形光栅、相机投影、视口命令、RHI 缓冲布局、
文档严格模式与回滚、命令快捷键、导出闭环。

## AI 声明式管道 / 事务 / 隐式建模（迭代 7）

`YMPipe` 解析 Forma-Pipe 风格的文本：
```
box(2,2,2) | diff(cylinder(0.6,3), at=(0,0,0)) | export("part.stl")
```
每一段是原语、布尔（嵌套操作数）、变换或导出；每步后经 `YMValidator` 水密性校验，
失败则该脚本整体失败。`YMPipeWorkspace` 提供 copy-on-write 快照、`Eval` 严格模式回滚、
`Rollback` 与 `Inspect()`（给 AI/CLI 的紧凑 delta-first 观察串）。`YMSelectors` 用
`top` / `side` / `vertical edges` / `top-rim` 等语义标签选面/边/顶点，避免让智能体数索引。

`YMSdf` 提供球/盒/圆柱/螺旋曲面的委托组合与 `SmoothUnion`；`YMSurfaceNets` 用简化对偶轮廓
把 SDF 采样网格化成三角网格（比 Marching Cubes 少一张 256 项表），经 `YMOrientation` 统一绕向。

编辑器侧：`EditorShell.DefaultPipe` 作为默认脚本，`Model.RunPipe` 命令把工作区结果加入
`UIModelDocument` 并同步到 3D 视口；工具栏 "Run Pipe" 按钮与命令注册表接线。
`YamaModel.Demo` 与 `YamaUI.Demo/IterChecks.Round7()` 覆盖管道 → 布尔 → 导出 → 回读 →
视口 → RHI 提交的端到端链路。
