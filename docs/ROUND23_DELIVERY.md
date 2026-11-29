# 第二十三轮交付：声明真正被运行时消费 + 扩展名分离

基线 `2fa27165805c`（第二十二轮，develop / main 双绿）｜设计说明 `docs/SCRIPTING_ABI_SPEC.md` 第 6 节

## 为什么要这一轮：上一轮只接了一半

第二十二轮把「YAMA 行为层声明」做成了 schema + 解析器 + 13 项测试，
但本轮先扫了一次全仓引用，结果很直接：

> 引用 `YamaScriptDeclaration` / `CreateBinding` / `TryParse` /
> `yama.script-binding.v1` 的，只有**测试、编辑器命令面、文档、契约与
> 门禁脚本**。`YamaEngine/Scripting/` 运行时（`ScriptRuntime` /
> `ScriptEngine` / `ScriptComponent` / `ScriptRegistry` /
> `NodeScriptSystem`）、`SceneManager`、`AssetDatabase` **一处都没有**。
> `ProjectSystem.cs` 里的 `Content/Scripts` 只是文件夹常量。

也就是说声明文件躺在 `Templates/*/Content/Scripts/` 上，引擎启动或场景
加载时不会去读、不会还原成 `ScriptBinding`、不会挂到任何节点。
第二十二轮补的是「声明能被解析」，不是「声明被运行时消费」——接线只接了
一半，而且当时的措辞没有把这半条链路的边界说透。

再往下看还有两个连带的真问题：

- `yama-script.schema.json` 的 `required` 只有 `schema/typeName/properties`，
  **没有 target**。即便写了加载器，也不知道该绑定到哪个场景对象。
- 声明用 `.yama` 扩展名，和场景 `Main.yama` 同名。第二十二轮只能在
  `RepoContractTests` 里靠 schema 字段分流打补丁，
  `ROUND22_DELIVERY.md` 已如实标为「设计待办」。

## 1. 本轮做了什么

| 产物 | 作用 |
|---|---|
| `*.yscript` 专用扩展名 | 与场景 `.yama` 分离，每个扩展名单一语义；3 个旧 `.yama` 声明在 commit tree 里显式删除 |
| `schemas/yama-script.schema.json` | `required` 4 项（含 `target`）；`target = {objectName, objectId?}`，`additionalProperties=false` |
| 3 个 `Content/Scripts/*.yscript` | `target` 指向各自 `Main.yama` 里**真实存在**的对象（Player / Main Camera / NPC_Agent）及对应 Id |
| `YamaScriptDeclaration.cs` | 解析 `target`；顶层字段与 `TypedValue` 多余字段一律拒绝（与 schema 的 `additionalProperties=false` 对齐） |
| `YamaScriptBindingLoader.cs` | **运行时加载器**：枚举声明 → `TryParse` → 类型已注册校验 → 目标节点解析 → `CreateBinding` → 可选 `Instantiate`；失败全部显式进 `Errors` |
| `ProjectSystem.LoadScriptBindings` | 用项目契约 `scriptBinding` 目录的**显式加载入口**，把「项目契约 → 运行时」串起来 |
| `scripts/check_yama_project.py` | 扫 `.yscript`、拒绝旧 `.yama` 残留、校验 `target.objectName/objectId` 真的在 `startupScene` 的 `Objects` 里 |

`YamaScriptBindingLoadResult` 暴露 `Bindings` / `Instances` / `Errors` /
`LoadedFiles` / `RegisteredLifecycleCount` / `IsClean`。四类失败——
声明非法、类型未注册、目标节点未解析、实例化抛错——都不吞、不跳过、
不产出半吊子 binding，宿主可据此 fail-closed。

**没有动** `SceneSerializer` / `SceneManager` 的强类型路径，零回归。

## 2. 明确没做的（不谎报）

- **不是 VM、不是 DSL 解释器、不执行字节码**；`vmImplemented=false` 仍是硬声明。
- **不自动接入 `EngineSystems` 帧循环**。`LoadScriptBindings` 是显式入口，
  只产出结果集；把结果挂进帧循环并按 `_process` 驱动是下一步。
- `RegisteredLifecycleCount` 只统计真正实现 `IScriptLifecycle` 的实例；
  工厂返回普通 `object` 时不注册、不伪造、调度器保持为空。
- S7 仍未闭合：现在能「还原出绑定」，还不能「挂脚本 → 立方体旋转」。
- 上游 1.8 GB web-only workbench **仍未编译**；**L3 物理裁剪仍未做**；
  Python 独立门禁模板**仍未启用**（token 仅 repo scope，写 workflow 实测 404）。
- G4–G8 未闭合，不宣称已达 SOTA；不宣称零第三方；不宣称精确 LCP/SOCP；
  **未向 `kino-koki/Tuan-CLI` 写入任何文件**（`TUAN.md` 逐次确认）。
- 不删断言、不塞隔离清单、不放宽容差、不吞异常。

## 3. 数字同步

| 项 | 前 | 后 |
|---|---|---|
| 引擎侧命令 | 14 | **14**（不变，仅 payload 更新为 `.yscript` + loader） |
| 受校验配置 | 9 | **9**（不变，重定标 SHA-256） |
| hook 静态核查 | 32 | **34** |
| 反射断言 | 295 | **309**（新增 `YamaScriptBindingLoaderTests` 14 项） |
| `[Fact]` | 16 | **17**（程序集级真链路 `TestRound23RuntimeLoaderConsumesProjectDeclarations`） |
| schema required | 3 | **4**（含 `target`） |

9 个 SHA-256 重新定标，Python `hashlib` 与 C# `Convert.ToHexString`
同口径，LF / CRLF 双视图通过。

## 4. 本地验收覆盖

在「第二十二轮合并视图 + 本轮增量 + 显式删除 3 个旧声明」上跑：
`fetch --check`、9 文件 `--check`、3 个模板 `--project`、
7 类篡改反例（非法 kind / 非法钩子 / 值类型错 / 缺 typeName /
缺 target / target 指向不存在对象 / 顶层未知字段）全部红灯、
unittest、hook 34 项、MCP 往返、CRLF 双口径、C# 括号平衡 /
CS0136 / Python 式误用粗检、9 摘要逐位比对、断言计数 309/17。

## 5. 下一步

把 `YamaScriptBindingLoadResult` 接进 `SceneManager` / 帧循环并驱动
`IScriptLifecycle`（S7 真正闭合）；真机编译并按 `language-profile.json`
做 L3 物理裁剪；网页端启用独立 Python 门禁；S9 调试器接线
（`CodeDebugger.cs` 与 `debug-protocol.schema.json` 已存在，接线待核验）；
零空间投影预条件、精确锥互补、真机 GPU 帧循环。


> 后续（第二十四轮）：扫出「结果集没有任何帧循环消费」这个真缺口，
> 补 `YamaScriptHost` 并真的接进 `EngineSystems.Tick`，S7 的帧循环层闭合；
> 同时核验出 S9 断点钩子全仓无调用者，补帧级 `OnBeforeFrame/OnAfterFrame`。
> 反射断言 309→321、`[Fact]` 17→18、hook 34→36。详见
> `docs/ROUND24_DELIVERY.md`。
