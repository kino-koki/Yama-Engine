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
        if (args.Length < 2 || !args[1].Equals("frame", StringComparison.OrdinalIgnoreCase))
        {
            PrintUsage();
            return 1;
        }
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

    private static void PrintUsage()
    {
        Console.WriteLine("yama ui —— 自研 YamaUI 命令流观察面");
        Console.WriteLine("用法:");
        Console.WriteLine("  yama ui frame --out <.json>   录制一帧 UI 命令流为 JSON 并回放保真校验");
    }
}
