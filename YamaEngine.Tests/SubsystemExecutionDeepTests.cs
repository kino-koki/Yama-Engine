// 由 scripts/gen_runtime_deep.py 生成；深度执行层门禁回归。
// 分段真实执行全部条目并核对结果；异常原样由 dotnet test 判红。
using System;
using YamaEngine.Runtime;
using static YamaEngine.Tests.TestHelpers;

namespace YamaEngine.Tests;

public static class SubsystemExecutionDeepTests
{
    public static void TestDeepShape()
    {
        AssertEqual(466, SubsystemExecutionDeep.Count, "深度条目数");
        AssertEqual(466, SubsystemExecutionDeep.Names().Count, "名称表");
        AssertTrue(SubsystemExecutionDeep.Verify(out string reason), "自校验: " + reason);
        AssertTrue(SubsystemExecutionDeep.Execute(-1) == null, "下界越界");
        AssertTrue(SubsystemExecutionDeep.Execute(466) == null, "上界越界");
    }

    public static void TestDeepKindCounts()
    {
        var k = SubsystemExecutionDeep.KindCounts();
        AssertEqual(327, k["im"], "方式 im 条目数");
        AssertEqual(100, k["ip"], "方式 ip 条目数");
        AssertEqual(39, k["sm"], "方式 sm 条目数");
        AssertEqual(3, k.Count, "方式种类数");
        var d = SubsystemExecutionDeep.DomainCounts();
        int total = 0;
        foreach (var kv in d)
        {
            AssertTrue(kv.Value > 0, "域计数应为正: " + kv.Key);
            AssertEqual(kv.Value, SubsystemExecutionDeep.ExecuteDomain(kv.Key).Length,
                       "域执行结果数: " + kv.Key);
            total += kv.Value;
        }
        AssertEqual(466, total, "各域合计");
    }

    public static void TestDeepRun_000_010()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 0; i < 10; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_010_020()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 10; i < 20; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_020_030()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 20; i < 30; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_030_040()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 30; i < 40; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_040_050()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 40; i < 50; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_050_060()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 50; i < 60; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_060_070()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 60; i < 70; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_070_080()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 70; i < 80; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_080_090()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 80; i < 90; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_090_100()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 90; i < 100; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_100_110()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 100; i < 110; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_110_120()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 110; i < 120; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_120_130()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 120; i < 130; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_130_140()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 130; i < 140; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_140_150()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 140; i < 150; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_150_160()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 150; i < 160; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_160_170()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 160; i < 170; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_170_180()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 170; i < 180; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_180_190()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 180; i < 190; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_190_200()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 190; i < 200; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_200_210()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 200; i < 210; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_210_220()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 210; i < 220; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_220_230()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 220; i < 230; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_230_240()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 230; i < 240; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_240_250()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 240; i < 250; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_250_260()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 250; i < 260; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_260_270()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 260; i < 270; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_270_280()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 270; i < 280; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_280_290()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 280; i < 290; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_290_300()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 290; i < 300; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_300_310()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 300; i < 310; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_310_320()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 310; i < 320; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_320_330()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 320; i < 330; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_330_340()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 330; i < 340; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_340_350()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 340; i < 350; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_350_360()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 350; i < 360; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_360_370()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 360; i < 370; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_370_380()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 370; i < 380; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_380_390()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 380; i < 390; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_390_400()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 390; i < 400; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_400_410()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 400; i < 410; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_410_420()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 410; i < 420; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_420_430()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 420; i < 430; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_430_440()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 430; i < 440; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_440_450()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 440; i < 450; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_450_460()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 450; i < 460; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepRun_460_466()
    {
        var names = SubsystemExecutionDeep.Names();
        for (int i = 460; i < 466; i++)
        {
            var r = SubsystemExecutionDeep.Execute(i);
            AssertTrue(r != null && r!.Length > 0, "应返回结果: " + names[i]);
        }
    }

    public static void TestDeepSecondRunDoesNotThrow()
    {
        // 弱幂等性：每个非 void 条目二次执行仍应返回结果且不抛异常。
        // 不比较字符串相等（部分返回值含实例态摘要），避免静态判定假阴性。
        var first = SubsystemExecutionDeep.ExecuteAll();
        var second = SubsystemExecutionDeep.ExecuteAll();
        AssertEqual(466, first.Length, "首次结果数");
        AssertEqual(466, second.Length, "二次结果数");
        for (int i = 0; i < first.Length; i++)
        {
            AssertTrue(first[i].Length > 0, "首次第 " + i.ToString() + " 项");
            AssertTrue(second[i].Length > 0, "二次第 " + i.ToString() + " 项");
        }
    }

    public static void TestDeepRunAllAndDiagnostics()
    {
        var all = SubsystemExecutionDeep.ExecuteAll();
        AssertEqual(466, all.Length, "全量执行结果数");
        for (int i = 0; i < all.Length; i++)
            AssertTrue(all[i] != null && all[i].Length > 0, "第 " + i.ToString() + " 项");
        var t = SubsystemExecutionDeep.Diagnostics();
        AssertTrue(t.Contains("deep-entries=466"), "诊断应含条目数");
        AssertTrue(SubsystemExecutionDeep.Executions >= 466, "累计执行次数");
    }
}

