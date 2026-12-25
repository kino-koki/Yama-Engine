// 由 scripts/gen_subsystem_registry.py 生成；子系统注册表门禁回归。
// 纯 CPU、有界循环、不触网、不碰 GPU、不使用 Sleep、不实例化有副作用的类型。
using System;
using System.Collections.Generic;
using YamaEngine.Diagnostics;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class SubsystemRegistryTests
{

    public static void TestSubsystemRegistryShape()
    {
        AssertEqual(1111, SubsystemRegistry.RegisteredCount, "登记总数");
        AssertEqual(1111, SubsystemRegistry.AllTypes().Count, "类型数组长度");
        AssertEqual(1111, SubsystemRegistry.AllNames().Count, "名称数组长度");
        AssertEqual(1111, SubsystemRegistry.AllDomains().Count, "域名数组长度");
        AssertEqual(39, SubsystemRegistry.DomainCount, "域数");
        AssertTrue(SubsystemRegistry.Verify(out string reason), "自校验应通过: " + reason);
    }

    public static void TestSubsystemRegistryTypes_0000_0200()
    {
        var types = SubsystemRegistry.AllTypes();
        var names = SubsystemRegistry.AllNames();
        var doms = SubsystemRegistry.AllDomains();
        var asm = typeof(SubsystemRegistry).Assembly;
        for (int i = 0; i < 200; i++)
        {
            AssertTrue(types[i] != null, "类型不应为空: " + i.ToString());
            AssertTrue(types[i].Assembly == asm, "应属于引擎程序集: " + names[i]);
            AssertEqual(names[i], types[i].FullName, "完整名应一致: " + i.ToString());
            AssertTrue(SubsystemRegistry.Find(names[i]) == types[i], "查找应命中: " + names[i]);
            AssertEqual(i, SubsystemRegistry.IndexOf(types[i]), "下标应一致: " + names[i]);
            AssertTrue(doms[i].Length > 0, "域名不应为空: " + i.ToString());
        }
    }

    public static void TestSubsystemRegistryTypes_0200_0400()
    {
        var types = SubsystemRegistry.AllTypes();
        var names = SubsystemRegistry.AllNames();
        var doms = SubsystemRegistry.AllDomains();
        var asm = typeof(SubsystemRegistry).Assembly;
        for (int i = 200; i < 400; i++)
        {
            AssertTrue(types[i] != null, "类型不应为空: " + i.ToString());
            AssertTrue(types[i].Assembly == asm, "应属于引擎程序集: " + names[i]);
            AssertEqual(names[i], types[i].FullName, "完整名应一致: " + i.ToString());
            AssertTrue(SubsystemRegistry.Find(names[i]) == types[i], "查找应命中: " + names[i]);
            AssertEqual(i, SubsystemRegistry.IndexOf(types[i]), "下标应一致: " + names[i]);
            AssertTrue(doms[i].Length > 0, "域名不应为空: " + i.ToString());
        }
    }

    public static void TestSubsystemRegistryTypes_0400_0600()
    {
        var types = SubsystemRegistry.AllTypes();
        var names = SubsystemRegistry.AllNames();
        var doms = SubsystemRegistry.AllDomains();
        var asm = typeof(SubsystemRegistry).Assembly;
        for (int i = 400; i < 600; i++)
        {
            AssertTrue(types[i] != null, "类型不应为空: " + i.ToString());
            AssertTrue(types[i].Assembly == asm, "应属于引擎程序集: " + names[i]);
            AssertEqual(names[i], types[i].FullName, "完整名应一致: " + i.ToString());
            AssertTrue(SubsystemRegistry.Find(names[i]) == types[i], "查找应命中: " + names[i]);
            AssertEqual(i, SubsystemRegistry.IndexOf(types[i]), "下标应一致: " + names[i]);
            AssertTrue(doms[i].Length > 0, "域名不应为空: " + i.ToString());
        }
    }

    public static void TestSubsystemRegistryTypes_0600_0800()
    {
        var types = SubsystemRegistry.AllTypes();
        var names = SubsystemRegistry.AllNames();
        var doms = SubsystemRegistry.AllDomains();
        var asm = typeof(SubsystemRegistry).Assembly;
        for (int i = 600; i < 800; i++)
        {
            AssertTrue(types[i] != null, "类型不应为空: " + i.ToString());
            AssertTrue(types[i].Assembly == asm, "应属于引擎程序集: " + names[i]);
            AssertEqual(names[i], types[i].FullName, "完整名应一致: " + i.ToString());
            AssertTrue(SubsystemRegistry.Find(names[i]) == types[i], "查找应命中: " + names[i]);
            AssertEqual(i, SubsystemRegistry.IndexOf(types[i]), "下标应一致: " + names[i]);
            AssertTrue(doms[i].Length > 0, "域名不应为空: " + i.ToString());
        }
    }

    public static void TestSubsystemRegistryTypes_0800_1000()
    {
        var types = SubsystemRegistry.AllTypes();
        var names = SubsystemRegistry.AllNames();
        var doms = SubsystemRegistry.AllDomains();
        var asm = typeof(SubsystemRegistry).Assembly;
        for (int i = 800; i < 1000; i++)
        {
            AssertTrue(types[i] != null, "类型不应为空: " + i.ToString());
            AssertTrue(types[i].Assembly == asm, "应属于引擎程序集: " + names[i]);
            AssertEqual(names[i], types[i].FullName, "完整名应一致: " + i.ToString());
            AssertTrue(SubsystemRegistry.Find(names[i]) == types[i], "查找应命中: " + names[i]);
            AssertEqual(i, SubsystemRegistry.IndexOf(types[i]), "下标应一致: " + names[i]);
            AssertTrue(doms[i].Length > 0, "域名不应为空: " + i.ToString());
        }
    }

    public static void TestSubsystemRegistryTypes_1000_1111()
    {
        var types = SubsystemRegistry.AllTypes();
        var names = SubsystemRegistry.AllNames();
        var doms = SubsystemRegistry.AllDomains();
        var asm = typeof(SubsystemRegistry).Assembly;
        for (int i = 1000; i < 1111; i++)
        {
            AssertTrue(types[i] != null, "类型不应为空: " + i.ToString());
            AssertTrue(types[i].Assembly == asm, "应属于引擎程序集: " + names[i]);
            AssertEqual(names[i], types[i].FullName, "完整名应一致: " + i.ToString());
            AssertTrue(SubsystemRegistry.Find(names[i]) == types[i], "查找应命中: " + names[i]);
            AssertEqual(i, SubsystemRegistry.IndexOf(types[i]), "下标应一致: " + names[i]);
            AssertTrue(doms[i].Length > 0, "域名不应为空: " + i.ToString());
        }
    }

    public static void TestSubsystemRegistryFindUnknown()
    {
        AssertTrue(SubsystemRegistry.Find("__not_registered__") == null, "未知名返回 null");
        AssertTrue(SubsystemRegistry.Find(null!) == null, "null 返回 null");
        AssertEqual(-1, SubsystemRegistry.IndexOf(null!), "null 下标为 -1");
        AssertEqual(-1, SubsystemRegistry.IndexOf(typeof(string)), "外部程序集类型未登记");
        AssertEqual(0, SubsystemRegistry.CountIn("__bad__"), "未知域计数为 0");
        AssertEqual(0, SubsystemRegistry.CountIn(null!), "null 域计数为 0");
    }

    public static void TestSubsystemRegistryDomainCounts()
    {
        var d = SubsystemRegistry.DomainCounts();
        AssertEqual(39, d.Count, "域计数表大小");
        int total = 0;
        foreach (var kv in d)
        {
            AssertEqual(kv.Value, SubsystemRegistry.CountIn(kv.Key), "域计数应一致: " + kv.Key);
            total += kv.Value;
        }
        AssertEqual(1111, total, "各域计数合计应等于登记总数");
    }

    public static void TestSubsystemRegistryDomain_AI()
    {
        AssertEqual(71, SubsystemRegistry.CountIn("AI"), "域 AI 登记数");
    }

    public static void TestSubsystemRegistryDomain_Animation()
    {
        AssertEqual(37, SubsystemRegistry.CountIn("Animation"), "域 Animation 登记数");
    }

    public static void TestSubsystemRegistryDomain_Assets()
    {
        AssertEqual(16, SubsystemRegistry.CountIn("Assets"), "域 Assets 登记数");
    }

    public static void TestSubsystemRegistryDomain_Audio()
    {
        AssertEqual(83, SubsystemRegistry.CountIn("Audio"), "域 Audio 登记数");
    }

    public static void TestSubsystemRegistryDomain_Build()
    {
        AssertEqual(60, SubsystemRegistry.CountIn("Build"), "域 Build 登记数");
    }

    public static void TestSubsystemRegistryDomain_Cel2D()
    {
        AssertEqual(20, SubsystemRegistry.CountIn("Cel2D"), "域 Cel2D 登记数");
    }

    public static void TestSubsystemRegistryDiagnostics()
    {
        var text = SubsystemRegistry.Diagnostics();
        AssertTrue(text.Contains("registered=1111"), "诊断应含登记数");
        AssertTrue(text.Contains("assembly="), "诊断应含程序集");
        AssertTrue(text.Contains("YamaEngine"), "程序集名应为 YamaEngine");
    }

}
