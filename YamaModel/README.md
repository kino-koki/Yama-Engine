# YamaModel — 内置轻量高精度 3D 建模内核

> 纯 C# / `net10.0`，零 NuGet 依赖、零 native 库、零 GPU 需求。
> 双精度几何 + 精确 BSP-CSG 布尔 + 水密性校验 + STL/OBJ 往返，产物单个托管 DLL。

## 开源参照与许可证说明（二次深度开发）

| 参照项目 | 许可 | 借鉴的范式 |
|---|---|---|
| Forma / Sculta（wrong-nebula/forma，约 1.2 MB 纯 Rust，专为 AI 智能体的双精度多面体 B-rep 内核） | GPL-3.0 | 声明式管道建模、语义选择器、事务快照、严格模式水密性校验、STL/3MF/GLB 导出 [citation:20][citation:21] |
| Manifold（elalish/manifold） | Apache-2.0 | 「保证流形输出」目标、鲁棒布尔、SDF level set 网格化、零必需依赖 [citation:1][citation:5][citation:8] |
| BSP-CSG 谱系（csg.js 等） | MIT | ClipTo / Invert / Build 三操作组合出 Union/Subtract/Intersect 的经典算法 |
| Fidget（mkeeter/fidget） | MPL-2.0 | 隐式曲面表达式、区间剪枝、Manifold Dual Contouring 网格化思路 [citation:16][citation:25] |

**YamaModel 是 C# 重写与深度改造，没有 vendor 上述项目的任何源码、二进制或包**，
因此不受 GPL-3.0 / MPL-2.0 的 copyleft 传染，可随 Yama-Engine 一起闭源/商用分发（保留各自致谢即可）。
差异：不搞 JIT 与 SIMD 指令集绑定（跨平台确定性优先）；状态在实例内；布尔结果统一收敛到 `YMMesh`
并经过 `YMRepair.Clean` + `YMValidator`，而非隐式假设输入已流形。

## 架构

```
Primitives/   Box/Sphere/Cylinder/Cone/Torus/Gear/Extrude/Revolve（解析式、双精度、朝外）
Boolean/      YMPlane/YMPolygon/YMBspNode/YMBoolean（精确多边形裁剪 + 三角化 + weld）
Core/         YMVector3/YMMatrix4/YMMesh/YMValidator/YMRepair
Export/       STL binary/ascii、OBJ、STL 回读
Pipe/         YMPipe 声明式管道 + YMPipeWorkspace 事务 + YMSelectors 语义选择器
Implicit/     YMSdf + YMSurfaceNets 对偶轮廓网格化 + YMOrientation 绕向统一
```

所有路径收敛到 `YMMesh`（双精度顶点 + 索引三角形），再由桥接层喂给
`YamaEngine.RHI` 的顶点/索引缓冲或 `YamaUI` 的 3D 视口控件。

## 快速开始

```csharp
var part = YMBoolean.Subtract(
    YMPrimitives.Box(2, 2, 2),
    YMPrimitives.Cylinder(0.6, 3.0, 32));
var report = YMValidator.Validate(part);   // 必须 water-tight 才能导出
if (report.IsWatertight) YMExporters.WriteStl("part.stl", part);
```

## 与引擎的真实接入（迭代 8）

`YamaEngine.csproj` 引用本内核；`YamaEngine/Modeling/YamaModelBridge.cs` 把 `YMMesh` 转成引擎的
`EditableMesh` / `RenderVertex[]` / `MeshGpuResource` 并挂进 `SimpleSceneRenderer`。
CLI 用 `yama model inspect/eval/engine/convert "<脚本>"` 直接产出 STL 或引擎 `.mesh.json` 资产。
有 GPU 时 `YamaModel.Bridge/YamaEngineMeshSink` 实现 `IYamaMeshSink` 上传 Vulkan 缓冲。
详见 `docs/YAMA_MODEL_ENGINE_BRIDGE.md`。

## AI 友好入口

```
box(2,2,2) | diff(cylinder(0.6,3), at=(0,0,0)) | export("part.stl")
```
`YMPipe.Eval` 步步校验水密性，`YMPipeWorkspace` 提供事务快照/回滚/紧凑观察串，
`YMSelectors` 用语义标签选面边点，`YMSurfaceNets` 把 SDF 隐式曲面网格化。
编辑器通过 `Model.RunPipe` 命令把脚本结果送进 `UIModelDocument` 与 3D 视口。

## 自检

`YamaModel.Demo` 是无窗口自检：原语体积、水密性、布尔体积（挖腔/并/交）、齿轮带孔、
STL 二进制往返、OBJ/ASCII STL 文本、严格模式拒绝破面，并导出一份齿轮 STL/OBJ。

```
dotnet run --project YamaModel.Demo -- part.stl
```
