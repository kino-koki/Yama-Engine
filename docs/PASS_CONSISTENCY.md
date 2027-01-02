# 三表一致性台账

由 `scripts/pass_consistency_gate.py` 静态复算，与 `YamaEngine/Rendering/WorldPassConsistency.cs` 的运行时审计同口径。

- 布局表纹理 / 图声明资源 / 绑定引用：**14 / 14 / 14**
- 同名共享 14，布局侧专有 0，图声明侧专有 0
- Pass 配对 9/9，实际差异 **0** 条，契约登记 0 条
- 未登记 0 / 陈旧 0 / 格式漂移 0 / 孤儿 0 / 分区漂移 0

## 按类别

- ReadOnlyInBinding: 0
- ReadOnlyInGraph: 0
- WriteOnlyInBinding: 0
- WriteOnlyInGraph: 0
- AccessMismatch: 0

## 差异收敛清单（每条均已在契约中登记原因）

| Pass | 类别 | 资源 | 原因 |
| --- | --- | --- | --- |

## 判定

门禁：`PASS`
