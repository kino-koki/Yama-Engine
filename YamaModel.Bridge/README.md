# YamaModel.Bridge — 建模内核 / 引擎 / UI 三方装配

只做接线，不实现几何算法，不引入新 NuGet 包。

```
YamaModel (YMMesh, 双精度内核)
   ├── YamaEngine/Modeling/YamaModelBridge.cs   (引擎内，随 Modeling\**\*.cs 自动编入)
   │      YMMesh <-> EditableMesh <-> RenderVertex[]/uint[] <-> MeshGpuResource <-> SceneRenderer
   ├── YamaUI/Modeling/IYamaMeshSink.cs        (UI 侧抽象接缝)
   └── YamaModel.Bridge/YamaEngineMeshSink.cs  (接缝的真实 Vulkan 实现)
```

## 真实接入点

| 引擎类型 | 用途 |
|---|---|
| `YamaEngine.Modeling.EditableMesh` | 引擎建模/资产网格，`Write/Read` 产出 `.mesh.json` + `.shmeta` |
| `YamaEngine.Rendering.RenderVertex` | 48B GPU 顶点（Position/Normal/TexCoord/Color） |
| `YamaEngine.Rendering.MeshGpuResource` | `RHIDevice` 上创建 Default 堆顶点/索引缓冲并上传初始数据 |
| `YamaEngine.Rendering.SimpleSceneRenderer.AddMesh` | 挂进场景渲染列表 |
| `YamaEngine.Rendering.RenderItem` | `SceneRenderer.AddRenderItem` 的渲染项 |

## 有 GPU 时的用法

```csharp
var sink = new YamaEngineMeshSink(device);
doc.SubmitTo(sink);            // UIModelDocument -> 真实 GPU 缓冲
sink.AddAllToScene(renderer);  // 或 YamaModelSceneBinding.Bind(doc, device, renderer)
// AI 管道一步到位：
YamaModelSceneBinding.BindPipe("box(2,2,2) | diff(cylinder(0.6,3))", device, renderer);
```

`YamaRhiBridge`（YamaUI）产出的 float 位置/法线 + uint 索引被组装成 `RenderVertex[]`，
双精度几何只在最后一刻转 float，布尔与校验始终留在 YamaModel 内核。

## 无 GPU 的可运行验证

- `dotnet run --project YamaBridge.Smoke` → `YamaModelSceneBinding.SmokeCheck()` 10 项数据布局/往返/装配断言
- `yama model inspect/eval/engine/convert "<脚本>"` → CLI 直接产出 STL / 引擎网格资产
- `dotnet run --project YamaModel.Demo`、`YamaUI.Demo`、`YamaEditor` → 内核/UI/编辑器自检与导出

依赖方向单向：`YamaModel` ← `YamaEngine` ← `YamaModel.Bridge`，`YamaUI` 不引用引擎，无循环。
