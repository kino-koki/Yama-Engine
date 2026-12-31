# 内置建模内核与 YamaEngine 的真实接入（迭代 8）

## 之前与现在

迭代 6 的 `IYamaMeshSink` 是抽象接缝（默认 `YMNullMeshSink` 记账）；迭代 8 把它落到引擎真实类型上，
并把建模内核直接编入 `YamaEngine`：

```
YMMesh (YamaModel, 双精度)
  -> YamaModelBridge.ToEditableMesh   -> YamaEngine.Modeling.EditableMesh（引擎资产网格）
  -> YamaModelBridge.ToRenderVertices -> YamaEngine.Rendering.RenderVertex[] (48B)
  -> YamaModelBridge.ToMeshGpuResource -> YamaEngine.Rendering.MeshGpuResource（RHIDevice/Vulkan 缓冲）
  -> SimpleSceneRenderer.AddMesh / SceneRenderer.AddRenderItem
  -> yama model CLI / YamaModel.Bridge / 编辑器文档
```

`YamaEngine.csproj` 增加一个 `ProjectReference` 到 `YamaModel`；新文件放在
`YamaEngine/Modeling/`，由 csproj 已有的 `<Compile Include="Modeling\**\*.cs" />` 自动编入，
无需改动引擎的显式文件清单。`YamaModel` 是纯 C# 零依赖项目，不引用引擎，依赖方向单向、无循环。

## 三层落地

| 层 | 文件 | 真实类型 |
|---|---|---|
| 引擎内桥 | `YamaEngine/Modeling/YamaModelBridge.cs` | `EditableMesh`, `MeshFace`, `RenderVertex`, `MeshGpuResource`, `SimpleSceneRenderer` |
| 接缝实现 | `YamaModel.Bridge/YamaEngineMeshSink.cs` | `IYamaMeshSink`（UI 定义）→ `MeshGpuResource`（引擎） |
| 场景装配 | `YamaModel.Bridge/YamaModelSceneBinding.cs` | `UIModelDocument` + `YMPipe` + `RHIDevice` + `SimpleSceneRenderer` |

`YamaEngineMeshSink.Upload` 把 `YamaRhiBridge` 的 float 位置/法线 + uint 索引组装为
`RenderVertex[]`（UV0=0、Color=白），交给 `MeshGpuResource` 在 `RHIDevice` 上创建 Vulkan
顶点/索引缓冲；`AddAllToScene` 一次性挂进场景渲染器。`YamaModelSceneBinding.BindPipe`
让 AI 管道一句话直接变成场景里的 GPU 网格。

## CLI：不需要 GPU 也能用

`yama model` 由 `YamaCLI/ModelCommand.cs` 提供，走引擎项目（已引用 YamaModel）：

```
yama model inspect "box(2,2,2) | diff(cylinder(0.6,3))"                      # 水密性 + 语义选择器
yama model eval    "..." --out part.stl                                      # 二进制 STL
yama model engine  "..." --out part.mesh.json                                # 引擎 EditableMesh 资产 + .shmeta
yama model convert "..." --out roundtrip.stl                                 # YMMesh<->EditableMesh 往返
```

`engine` 子命令通过 `EditableMesh.Write` 产出引擎自己的网格资产格式与 `.shmeta` 元数据；
`convert` 验证 YMMesh ↔ EditableMesh 双向转换后仍水密，再导出 STL。

## 可运行验证清单（CI 门禁）

- `dotnet run --project YamaBridge.Smoke` — 10 项三方装配断言，无 GPU
- `yama model inspect/eval/engine/convert` — 四步 CLI 门禁
- `dotnet run --project YamaModel.Demo` — 内核/布尔/管道/SDF
- `dotnet run --project YamaUI.Demo` — 7 轮 UI/建模自检
- `dotnet run --project YamaEditor` — 编辑器端到端导出 STL/OBJ/PPM

## 边界

`YamaModel.Bridge` 引用 `YamaEngine`，因此带上了引擎已有的 Silk.NET / Roslyn 等 NuGet 依赖；
`YamaModel`、`YamaUI` 本体仍为零依赖纯托管项目。有 GPU 的上传路径只在传入真实 `RHIDevice`
时发生，无头 CI 完全走数据布局与文件导出路径。
