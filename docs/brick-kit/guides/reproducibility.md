# 生成器与可复现性

> 手写指南。说明本套资产如何再生、如何核对、以及哪些内容不是自动生成的。

## 一条命令再生

```bash
python3 scripts/gen_brick_kit.py
python3 scripts/gen_api_reference.py
python3 scripts/gen_contract_tests.py
python3 scripts/path_guard.py
```

`gen_brick_kit.py` 是组件目录的单一数据源；`brick_kit_docs.py` 是它的文档/测试生成模块。
产物包括：

| 产物 | 内容 |
| --- | --- |
| `YamaEngine/Gameplay/Bricks/*.cs` | 核心框架 + 全部组件实现（位于 csproj 已覆盖目录） |
| `YamaEngine.Tests/BrickKitTests.cs`、`BrickCatalogWiringTests.cs` | 确定性回归测试（后者逐个执行全 2400 组件） |
| `docs/brick-kit/CATALOG.json` | 机器可读目录（字段、默认值、范围、预算、Hash） |
| `docs/brick-kit/catalog/` | 逐组件规格与字段核对清单 |
| `docs/brick-kit/recipes/` | 搭积木场景食谱 |
| `docs/brick-kit/budget/` | 字段级开销账与操作预算矩阵 |
| `docs/brick-kit/regression/` | 断言映射清单 |
| `docs/brick-kit/performance/OPTIMIZATION_MATRIX.md` | 策略矩阵 |
| `docs/brick-kit/guides/` | 手写指南（本目录，非生成） |

## 同源核对方法

1. 取 `CATALOG.json` 任一组件的 `name` / `fields` / `cost`；
2. 在 `YamaEngine/Gameplay/Bricks/<域>Bricks*.cs` 中找到同名类，比字段默认值与 `EstimateCost`；
3. 在 `docs/brick-kit/catalog/<域>.md` 找到同名节，比字段表与预算；
4. 在 `YamaEngine.Tests/BrickKitTests.cs` 找到对应 `TestBrick_*` 用例，比断言期望值。

四处不一致即说明生成器未重跑或有人手改了生成产物。

## 口径声明

- 预算 = 登记预算，用于预算切片、超额判定与回归断言；不是真机性能实测。
- 策略倍率 = 登记模型推算，用于分帧估算；不是测量收益。
- 组件目录是语义化组合生成（12 域 × 20 概念 × 10 变体），不是把同一段代码复制 N 次：
  每个组件的字段集合、校验规则、序列化键、策略行为与预算都由 `(域, 概念, 变体)` 确定性推导。
- 行数增长代表 API 面、开发范式与治理台账被索引和固化，不代表引擎能力或画质提升。

## 有效代码核对

`python3 scripts/effective_code_audit.py` 会把生成产物按「是否被其他编译文件真实引用」分级。
装配入口落地后，2400 个组件从 C（编译但零引用）升为 A（活跃实现）；`docs/effective_code_ledger.csv`
可按文件核对引用者数量。装配器本身与全目录回归测试同样是有效代码，不是文档台账。
