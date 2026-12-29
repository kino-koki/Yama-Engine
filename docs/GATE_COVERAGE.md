# 云端门禁覆盖台账

由 `scripts/gate_coverage_audit.py` 静态解析 workflow 的 `run` 命令生成，非人工宣称。
**口径：`ci/` 副本存在 ≠ 云端生效**；只有 `.github/workflows/*.yml` 中的调用算 active。

云端生效守卫：**0/13**；仅副本待启用：**13**；两处皆无：**0**。

| 守卫 | 说明 | 状态 | 云端生效 | 副本落地 |
|---|---|---|---|---|
| `scripts/path_guard.py` | 路径 / 孤儿 / 治理守卫 | `pending-copy` | 否 | 是 |
| `scripts/capability_audit.py` | 能力台账一致性 | `pending-copy` | 否 | 是 |
| `scripts/verify_package.py` | 契约包验收（--self-test） | `pending-copy` | 否 | 是 |
| `scripts/cli_contract_gate.py` | CLI 契约门禁（真实模板数据 + 源码视图自测） | `pending-copy` | 否 | 是 |
| `scripts/csharp_lex.py` | C# 词法屏蔽共享模块（--self-test） | `pending-copy` | 否 | 是 |
| `scripts/hash_hotspot_gate.py` | SHA-256 热路径防回退门禁（--self-test） | `pending-copy` | 否 | 是 |
| `scripts/crc32_algorithm_gate.py` | CRC32 算法单一来源防回退门禁（--self-test） | `pending-copy` | 否 | 是 |
| `scripts/adler32_algorithm_gate.py` | Adler32 算法与 zlib 结构单一来源门禁（--self-test） | `pending-copy` | 否 | 是 |
| `scripts/nowarn_probe.py` | NoWarn 收敛门禁 | `pending-copy` | 否 | 是 |
| `scripts/pipeline_wiring_gate.py` | 主管线接线层级门禁 | `pending-copy` | 否 | 是 |
| `scripts/gpu_validation_capture.py` | L4 证据契约校验（--self-test） | `pending-copy` | 否 | 是 |
| `scripts/test_inventory_gate.py` | 测试清单漂移门禁（反射 vs 显式清单） | `pending-copy` | 否 | 是 |
| `scripts/assembly_boundary_check.py` | 程序集边界检查（信息项） | `pending-copy` | 否 | 是 |

## 生效范围

正式 workflow：`.github/workflows/build.yml`

落地副本（未生效）：

- `ci/build.matrix.yml`
- `ci/cli-e2e.yml`
- `ci/codeoss-gate.yml`
- `ci/godot3-capability-gate.yml`
- `ci/npc-reality-ci.yml`
- `ci/repo-guards.yml`

## 启用条件

把 `ci/` 副本移入 `.github/workflows/` 需要带 `workflow` scope 的令牌，
或在 GitHub 网页端创建/编辑 workflow 文件；当前 `repo` scope 令牌写入
`.github/workflows/` 会被拒绝。本台账不执行任何写入，只让缺口可机器追问。

注：`ci/cli-e2e.yml` 内三个 C# 命令步骤为 `continue-on-error` 信息项，
启用后仍需真机运行实测才能转成阻断门禁。
