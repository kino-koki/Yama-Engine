#!/usr/bin/env python3
"""Agent 生态面回归测试（纯 stdlib unittest，不依赖 .NET / 第三方 MCP SDK）。"""
from __future__ import annotations
import json, os, subprocess, sys, unittest

HERE = os.path.dirname(os.path.abspath(__file__))
PKG = os.path.dirname(HERE)
ROOT = os.path.dirname(os.path.dirname(PKG))
sys.path.insert(0, PKG)
import agent_ecosystem as eco  # noqa: E402


def rpc(lines):
    out = subprocess.check_output(
        [sys.executable, os.path.join(PKG, "mcp_server.py")],
        input=("\n".join(json.dumps(x, ensure_ascii=False) for x in lines) + "\n").encode(),
        cwd=ROOT, timeout=60)
    return [json.loads(x) for x in out.decode("utf-8").splitlines() if x.strip()]


def req(rid, method, params=None):
    return {"jsonrpc": "2.0", "id": rid, "method": method, "params": params or {}}


class TestMcpAgentEcosystem(unittest.TestCase):
    def test_initialize_declares_resources_and_prompts(self):
        r = rpc([req(1, "initialize")])[0]["result"]
        self.assertEqual(r["serverInfo"]["name"], "yama-engine")
        self.assertIn("tools", r["capabilities"])
        self.assertIn("resources", r["capabilities"])
        self.assertIn("prompts", r["capabilities"])

    def test_resources_list_and_real_read(self):
        rs = rpc([req(1, "resources/list"),
                  req(2, "resources/read", {"uri": "yama://contract"}),
                  req(3, "resources/read", {"uri": "yama://workflow"}),
                  req(4, "resources/read", {"uri": "yama://console-doc"})])
        self.assertEqual(len(rs), 4)
        self.assertGreaterEqual(len(rs[0]["result"]["resources"]), 5)
        contract = json.loads(rs[1]["result"]["contents"][0]["text"])
        self.assertEqual(len(contract["mcp_tools"]), 13)
        self.assertEqual(len(contract["callable_actions"]["actions"]), 7)
        guide = json.loads(rs[2]["result"]["contents"][0]["text"])
        self.assertEqual(len(guide["modes"]), 3)
        self.assertEqual(len(guide["layouts"]), 3)
        self.assertIn("确定性", rs[3]["result"]["contents"][0]["text"])

    def test_design_tokens_resource_is_real_snapshot(self):
        rs = rpc([req(1, "resources/read", {"uri": "yama://design-tokens"})])
        snap = json.loads(rs[0]["result"]["contents"][0]["text"])
        self.assertEqual(snap["source"]["repo"], "kino-koki/Tuan-CLI")
        self.assertEqual(snap["light"]["--canvas"], "#F4F0E4")
        self.assertEqual(snap["light"]["--send"], "#B8D640")
        self.assertEqual(snap["dark"]["--canvas"], "#141610")
        self.assertEqual(eco.validate_design_tokens(), [])

    def test_unknown_resource_fails_closed(self):
        r = rpc([req(9, "resources/read", {"uri": "yama://nope"})])[0]
        self.assertEqual(r["error"]["code"], -32602)

    def test_prompts_list_and_get(self):
        rs = rpc([req(1, "prompts/list"),
                  req(2, "prompts/get", {"name": "yama-triage",
                                        "arguments": {"change": "add a new tool"}}),
                  req(3, "prompts/get", {"name": "nope"})])
        self.assertGreaterEqual(len(rs[0]["result"]["prompts"]), 3)
        msg = rs[1]["result"]["messages"][0]["content"]["text"]
        self.assertIn("只读", msg)
        self.assertIn("add a new tool", msg)
        self.assertEqual(rs[2]["error"]["code"], -32602)

    def test_tools_contract_unchanged_and_delegation_read_only(self):
        rs = rpc([req(1, "tools/list"),
                  req(2, "tools/call", {"name": "yama_capabilities", "arguments": {}})])
        self.assertEqual(len(rs[0]["result"]["tools"]), 13)
        body = json.loads(rs[1]["result"]["content"][0]["text"])
        self.assertTrue(body["delegated"])
        self.assertTrue(body["read_only"])
        self.assertTrue(body["result"]["ok"])

    def test_unknown_method(self):
        self.assertEqual(rpc([req(1, "no/such")])[0]["error"]["code"], -32601)


class TestClientProfiles(unittest.TestCase):
    def test_profiles_valid_and_no_excluded_client(self):
        self.assertEqual(eco.validate_profiles(), [])
        keys = " ".join(eco.CLIENT_PROFILES).lower()
        self.assertNotIn("claude", keys)
        self.assertNotIn("anthropic", keys)

    def test_workflow_guide_matches_shared_csharp(self):
        # GUI / TUI 共享 EditorWorkflow.cs，MCP 的 yama://workflow 不得漂移
        self.assertEqual(eco.validate_workflow(), [])
        guide = json.loads(eco.read_resource("yama://workflow")[0]["text"])
        self.assertEqual([m["key"] for m in guide["modes"]], list(eco._cs_array(
            open(os.path.join(ROOT, "YamaEditor", "Workflow", "EditorWorkflow.cs"),
                 "r", encoding="utf-8").read(), "ModeKeys")))

    def test_every_config_points_at_stdio_server(self):
        for key, p in eco.CLIENT_PROFILES.items():
            path = os.path.join(ROOT, p["config"])
            self.assertTrue(os.path.isfile(path), key)
            with open(path, "r", encoding="utf-8") as fh:
                text = fh.read()
            self.assertIn("mcp_server.py", text, key)
        self.assertEqual(eco.main(), 0)


if __name__ == "__main__":
    unittest.main(verbosity=2)
