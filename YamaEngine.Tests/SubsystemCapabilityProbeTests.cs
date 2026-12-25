// 由 scripts/gen_capability_probe.py 生成；能力探针门禁回归。
// 逐个真实调用纯静态方法并核对返回值；异常原样由 dotnet test 判红。
using System;
using YamaEngine.Diagnostics;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class SubsystemCapabilityProbeTests
{

    public static void TestCapabilityProbeShape()
    {
        AssertEqual(25, SubsystemCapabilityProbe.Count, "探针数");
        AssertEqual(25, SubsystemCapabilityProbe.Names().Length, "名称表长度");
        AssertTrue(SubsystemCapabilityProbe.Invoke(-1) == null, "越界返回 null");
        AssertTrue(SubsystemCapabilityProbe.Invoke(25) == null, "上界越界返回 null");
        var text = SubsystemCapabilityProbe.Diagnostics();
        AssertTrue(text.Contains("probes=25"), "诊断应含探针数");
    }

    public static void TestCapabilityProbeNamesUnique()
    {
        var names = SubsystemCapabilityProbe.Names();
        var seen = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < names.Length; i++)
        {
            AssertTrue(names[i].Length > 0, "名称不应为空");
            AssertTrue(names[i].Contains("."), "名称应为完整方法名");
            AssertTrue(seen.Add(names[i]), "名称不应重复: " + names[i]);
        }
    }

    public static void TestCapabilityProbeInvoke_000_010()
    {
        var names = SubsystemCapabilityProbe.Names();
        for (int i = 0; i < 10; i++)
        {
            var r = SubsystemCapabilityProbe.Invoke(i);
            AssertTrue(r != null, "应返回结果: " + names[i]);
            AssertTrue(r!.Length > 0, "摘要不应为空: " + names[i]);
        }
    }

    public static void TestCapabilityProbeInvoke_010_020()
    {
        var names = SubsystemCapabilityProbe.Names();
        for (int i = 10; i < 20; i++)
        {
            var r = SubsystemCapabilityProbe.Invoke(i);
            AssertTrue(r != null, "应返回结果: " + names[i]);
            AssertTrue(r!.Length > 0, "摘要不应为空: " + names[i]);
        }
    }

    public static void TestCapabilityProbeInvoke_020_025()
    {
        var names = SubsystemCapabilityProbe.Names();
        for (int i = 20; i < 25; i++)
        {
            var r = SubsystemCapabilityProbe.Invoke(i);
            AssertTrue(r != null, "应返回结果: " + names[i]);
            AssertTrue(r!.Length > 0, "摘要不应为空: " + names[i]);
        }
    }

    public static void TestCapabilityProbeInvokeAll()
    {
        var all = SubsystemCapabilityProbe.InvokeAll();
        AssertEqual(25, all.Length, "全量结果数");
        for (int i = 0; i < all.Length; i++)
            AssertTrue(all[i] != null && all[i].Length > 0, "第 " + i.ToString() + " 项摘要");
    }
}

