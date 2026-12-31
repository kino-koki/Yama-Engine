using YamaUI.Core;
using YamaUI.Rendering;

namespace YamaCLI;

/// <summary>
/// yama ui —— 把自研 YamaUI 的命令流观察面暴露给 CLI / AI 智能体：
/// 构造一帧可复现的 UI 命令流，录成 JSON、回放校验字节保真，并给出紧凑统计串。
/// 不依赖窗口、不依赖 GPU，三平台 CI 可直接执行。
/// </summary>
internal static class UICommand
{
    public static int Run(string[] args)
    {
        if (args.Length < 2) { PrintUsage(); return 1; }
        string sub = args[1].ToLowerInvariant();
        if (sub == "replay") return Replay(args);
        if (sub == "diff") return Diff(args);
        if (sub != "frame") { PrintUsage(); return 1; }
        string outPath = "yama_ui_frame.json";
        for (int i = 2; i < args.Length - 1; i++)
            if (args[i].Equals("--out", StringComparison.OrdinalIgnoreCase)) outPath = args[i + 1];
        outPath = Path.GetFullPath(outPath);

        var frame = new UIRenderList();
        frame.PushClip(new UIRect(0, 0, 320, 200));
        frame.FillRect(new UIRect(0, 0, 320, 200), UIColor.FromRgb(30, 33, 40));
        frame.DrawText("YamaUI", new UIPoint(12, 12), UIColor.White, 7f);
        frame.FillTriangle(new UIPoint(20, 60), new UIPoint(120, 60), new UIPoint(20, 160),
            UIColor.FromRgb(96, 158, 232));
        frame.PopClip();

        string json = UIFrameReplay.Capture(frame);
        if (!UIFrameReplay.TryReplay(json, out var back) ||
            UIFrameReplay.Capture(back) != json)
        {
            Console.Error.WriteLine("[yama] UI 帧录制/回放保真校验失败");
            return 1;
        }
        File.WriteAllText(outPath, json);
        Console.WriteLine("[yama] 已导出 " + outPath);
        Console.WriteLine("[yama] " + UIFrameReplay.Describe(json));
        return frame.Count > 0 ? 0 : 1;
    }

    /// <summary>JSON 帧离线渲染成 PPM（证明回放可出图）。</summary>
    private static int Replay(string[] args)
    {
        string src = args.Length >= 3 ? args[2] : "yama_ui_frame.json";
        if (!File.Exists(src)) { Console.Error.WriteLine("[yama] 帧文件不存在: " + src); return 1; }
        string outPath = Path.GetFullPath(Flag(args, "--out", "yama_ui_replay.ppm"));
        byte[] ppm = UIFrameReplay.RenderToPpm(File.ReadAllText(src));
        if (ppm.Length < 16 || !System.Text.Encoding.ASCII.GetString(ppm, 0, 2).Equals("P6"))
        {
            Console.Error.WriteLine("[yama] 帧回放渲染失败（非法 PPM）");
            return 1;
        }
        File.WriteAllBytes(outPath, ppm);
        Console.WriteLine("[yama] 已渲染 " + outPath + " (" + ppm.Length + " bytes)");
        Console.WriteLine("[yama] " + UIFrameReplay.Describe(File.ReadAllText(src)));
        return 0;
    }

    /// <summary>两帧命令流差分，给 AI 观察 UI 状态变化。</summary>
    private static int Diff(string[] args)
    {
        if (args.Length < 4) { PrintUsage(); return 1; }
        if (!File.Exists(args[2]) || !File.Exists(args[3]))
        { Console.Error.WriteLine("[yama] 帧文件不存在"); return 1; }
        var d = UIFrameReplay.Diff(File.ReadAllText(args[2]), File.ReadAllText(args[3]));
        if (!d.Valid) { Console.Error.WriteLine("[yama] 帧解析失败"); return 1; }
        Console.WriteLine("[yama] " + d);
        return 0;
    }

    private static string Flag(string[] args, string name, string def)
    {
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i].Equals(name, StringComparison.OrdinalIgnoreCase)) return args[i + 1];
        return def;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("yama ui —— 自研 YamaUI 命令流观察面");
        Console.WriteLine("用法:");
        Console.WriteLine("  yama ui frame --out <.json>   录制一帧 UI 命令流为 JSON 并回放保真校验");
        Console.WriteLine("  yama ui replay <帧.json> --out <.ppm>   离线回放渲染出图（软件光栅）");
        Console.WriteLine("  yama ui diff <a.json> <b.json>          两帧命令流差分统计");
    }
}
