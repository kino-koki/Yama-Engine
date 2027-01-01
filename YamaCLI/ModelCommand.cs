using YamaEngine.Modeling;
using YamaModel.Core;
using YamaModel.Export;
using YamaModel.Implicit;
using YamaModel.Pipe;

namespace YamaCLI;

/// <summary>
/// yama model —— 把内置 YamaModel 建模内核接入引擎 CLI 的真实子系统：
/// 声明式管道 -> 精确布尔实体 -> 水密性校验 -> STL/OBJ 或引擎 EditableMesh 资产（含 .shmeta）。
/// 不依赖 GPU、不需要编辑器，CI / AI 智能体 / 脚本均可直接调用。
/// </summary>
internal static class ModelCommand
{
    private const string DefaultPipe = "box(2,2,2) | diff(cylinder(0.6,3), at=(0,0,0))";

    public static int Run(string[] args)
    {
        if (args.Length < 2) { PrintUsage(); return 1; }
        string sub = args[1].ToLowerInvariant();
        switch (sub)
        {
            case "help": PrintUsage(); return 0;
            case "inspect": return Inspect(args);
            case "eval": return Eval(args);
            case "engine": return Engine(args);
            case "convert": return Convert(args);
            case "glb": return Glb(args);
            case "3mf": return ThreeMf(args);
            case "import": return Import(args);
            case "analyze": return Analyze(args);
            case "fingerprint": return Fingerprint(args);
            case "replay": return ReplayLog(args);
            case "log": return MakeLog(args);
            case "sdf": return Sdf(args);
            default:
                Console.Error.WriteLine("未知 model 子命令: " + sub);
                PrintUsage();
                return 1;
        }
    }

    private static int Inspect(string[] args)
    {
        string script = Script(args);
        var ws = new YMPipeWorkspace();
        if (!ws.Eval(script))
        {
            Console.Error.WriteLine("[yama] 管道失败: " + ws.LastMessage);
            foreach (var line in ws.LastResult?.Log ?? new List<string>()) Console.Error.WriteLine("  " + line);
            return 1;
        }
        Console.WriteLine("[yama] " + ws.Inspect());
        var report = YMValidator.Validate(ws.Current!);
        Console.WriteLine("[yama] " + report);
        Console.WriteLine("[yama] YMSelectors side  : " + YMSelectors.Describe(ws.Current!, "side"));
        Console.WriteLine("[yama] YMSelectors vertical edges: " + YMSelectors.Describe(ws.Current!, "vertical"));
        Console.WriteLine("[yama] " + YMAnalysis.Describe(ws.Current!));
        return report.IsWatertight ? 0 : 1;
    }

    private static int Eval(string[] args)
    {
        string script = Script(args);
        string outPath = Out(args, "yama_model.stl");
        var ws = new YMPipeWorkspace();
        if (!ws.Eval(script)) { Console.Error.WriteLine("[yama] 管道失败: " + ws.LastMessage); return 1; }
        var mesh = ws.Current!;
        var report = YMValidator.Validate(mesh);
        if (!report.IsWatertight) { Console.Error.WriteLine("[yama] 拒绝导出: " + report); return 1; }
        YMExporters.WriteStl(outPath, mesh);
        Console.WriteLine("[yama] 已导出 " + outPath + " (" + mesh.TriangleCount + " 三角形, " + report + ")");
        return 0;
    }

    private static int Engine(string[] args)
    {
        string script = Script(args);
        string outPath = System.IO.Path.GetFullPath(Out(args, "yama_model.mesh.json"));
        var ws = new YMPipeWorkspace();
        if (!ws.Eval(script)) { Console.Error.WriteLine("[yama] 管道失败: " + ws.LastMessage); return 1; }
        try
        {
            var em = YamaModelBridge.ToEngineAsset(ws.Current!, outPath);
            var errors = em.Validate();
            if (errors.Count > 0) { Console.Error.WriteLine("[yama] 引擎网格无效: " + string.Join("; ", errors)); return 1; }
            Console.WriteLine("[yama] 引擎资产 " + outPath + " (verts=" + em.Vertices.Count +
                " faces=" + em.Faces.Count + ", 伴生 .shmeta 已生成)");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine("[yama] 引擎资产写出失败: " + ex.Message); return 1; }
    }

    private static int Convert(string[] args)
    {
        string script = Script(args);
        string outPath = System.IO.Path.GetFullPath(Out(args, "yama_model_roundtrip.stl"));
        var ws = new YMPipeWorkspace();
        if (!ws.Eval(script)) { Console.Error.WriteLine("[yama] 管道失败: " + ws.LastMessage); return 1; }
        try
        {
            // 完整双向链路：YMMesh -> EditableMesh -> YMMesh -> STL
            var em = YamaModelBridge.ToEditableMesh(ws.Current!);
            var back = YamaModelBridge.FromEditableMesh(em);
            var report = YMValidator.Validate(back);
            if (!report.IsWatertight) { Console.Error.WriteLine("[yama] 双向转换后非水密: " + report); return 1; }
            YMExporters.WriteStl(outPath, back);
            Console.WriteLine("[yama] 引擎网格往返 -> " + outPath + " (tris=" + back.TriangleCount + ", " + report + ")");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine("[yama] 往返失败: " + ex.Message); return 1; }
    }

    private static int Glb(string[] args)
    {
        string script = Script(args);
        string outPath = System.IO.Path.GetFullPath(Out(args, "yama_model.glb"));
        var ws = new YMPipeWorkspace();
        if (!ws.Eval(script)) { Console.Error.WriteLine("[yama] 管道失败: " + ws.LastMessage); return 1; }
        var mesh = ws.Current!;
        var report = YMValidator.Validate(mesh);
        if (!report.IsWatertight) { Console.Error.WriteLine("[yama] 拒绝导出: " + report); return 1; }
        YMGlb.WriteGlb(outPath, mesh);
        var check = YMGlb.Inspect(System.IO.File.ReadAllBytes(outPath));
        if (!check.Valid || check.TriangleCount != mesh.TriangleCount ||
            System.Math.Abs(check.Volume - mesh.Volume()) > 1e-3)
        {
            Console.Error.WriteLine("[yama] GLB 回读校验失败: " + check);
            return 1;
        }
        Console.WriteLine("[yama] 已导出 " + outPath + " (" + check + ", glTF 2.0 单 mesh)");
        return 0;
    }

    private static int ThreeMf(string[] args)
    {
        string script = Script(args);
        string outPath = System.IO.Path.GetFullPath(Out(args, "yama_model.3mf"));
        var ws = new YMPipeWorkspace();
        if (!ws.Eval(script)) { Console.Error.WriteLine("[yama] 管道失败: " + ws.LastMessage); return 1; }
        var mesh = ws.Current!;
        var report = YMValidator.Validate(mesh);
        if (!report.IsWatertight) { Console.Error.WriteLine("[yama] 拒绝导出: " + report); return 1; }
        YM3mf.Write3mf(outPath, mesh);
        var check = YM3mf.Inspect(System.IO.File.ReadAllBytes(outPath));
        if (!check.Valid || check.TriangleCount != mesh.TriangleCount ||
            System.Math.Abs(check.Volume - mesh.Volume()) > 1e-3)
        {
            Console.Error.WriteLine("[yama] 3MF 回读校验失败: " + check);
            return 1;
        }
        Console.WriteLine("[yama] 已导出 " + outPath + " (" + check + ")");
        return 0;
    }

    /// <summary>按扩展名导入 GLB / 3MF / STL，再按 --out 扩展名转出（或仅分析）。</summary>
    private static int Import(string[] args)
    {
        string src = Script(args);
        if (!System.IO.File.Exists(src)) { Console.Error.WriteLine("[yama] 导入文件不存在: " + src); return 1; }
        YMMesh mesh;
        string ext = System.IO.Path.GetExtension(src).ToLowerInvariant();
        try
        {
            byte[] data = System.IO.File.ReadAllBytes(src);
            switch (ext)
            {
                case ".glb":
                    var g = YMGlb.Inspect(data);
                    if (!g.Valid || g.Mesh.Triangles.Count == 0) { Console.Error.WriteLine("[yama] GLB 回读失败: " + g); return 1; }
                    mesh = g.Mesh; break;
                case ".3mf":
                    var m = YM3mf.Inspect(data);
                    if (!m.Valid || m.Mesh.Triangles.Count == 0) { Console.Error.WriteLine("[yama] 3MF 回读失败: " + m); return 1; }
                    mesh = m.Mesh; break;
                case ".stl":
                    mesh = YMImporters.FromStlBinary(data); break;
                default:
                    Console.Error.WriteLine("[yama] 不支持的导入格式: " + ext + "（支持 .glb/.3mf/.stl）");
                    return 1;
            }
        }
        catch (Exception ex) { Console.Error.WriteLine("[yama] 导入失败: " + ex.Message); return 1; }
        var report = YMValidator.Validate(mesh);
        if (!report.IsWatertight) { Console.Error.WriteLine("[yama] 导入网格非水密: " + report); return 1; }
        Console.WriteLine("[yama] 导入 " + src + " -> " + YMAnalysis.Describe(mesh));
        string outPath = Out(args, "");
        if (outPath.Length == 0) return 0;
        outPath = System.IO.Path.GetFullPath(outPath);
        string oe = System.IO.Path.GetExtension(outPath).ToLowerInvariant();
        switch (oe)
        {
            case ".stl": YMExporters.WriteStl(outPath, mesh); break;
            case ".obj": YMExporters.WriteObj(outPath, mesh); break;
            case ".glb": YMGlb.WriteGlb(outPath, mesh); break;
            case ".3mf": YM3mf.Write3mf(outPath, mesh); break;
            case ".json":
                var em = YamaModelBridge.ToEngineAsset(mesh, outPath);
                var errors = em.Validate();
                if (errors.Count > 0) { Console.Error.WriteLine("[yama] 引擎网格无效: " + string.Join("; ", errors)); return 1; }
                break;
            default:
                Console.Error.WriteLine("[yama] 不支持的导出格式: " + oe);
                return 1;
        }
        Console.WriteLine("[yama] 转出 " + outPath + " (" + mesh.TriangleCount + " 三角形, " + report + ")");
        return 0;
    }

    /// <summary>结构化几何观察（AI 友好 JSON，纯 BCL）。</summary>
    private static int Analyze(string[] args)
    {
        string script = Script(args);
        var ws = new YMPipeWorkspace();
        if (!ws.Eval(script)) { Console.Error.WriteLine("[yama] 管道失败: " + ws.LastMessage); return 1; }
        var r = YMAnalysis.Analyze(ws.Current!);
        var rep = YMValidator.Validate(ws.Current!);
        string json = System.Text.Json.JsonSerializer.Serialize(new
        {
            kind = "yama-model-analysis",
            name = ws.Current!.Name,
            vertices = r.Vertices, triangles = r.Triangles, edges = r.Edges,
            boundaryEdges = r.BoundaryEdges, components = r.Components,
            eulerCharacteristic = r.EulerCharacteristic, genus = r.Genus,
            degenerateTriangles = r.DegenerateTriangles,
            volume = r.Volume, surfaceArea = r.SurfaceArea,
            volumeCentroid = new[] { r.VolumeCentroid.X, r.VolumeCentroid.Y, r.VolumeCentroid.Z },
            boundsSize = new[] { r.BoundsSize.X, r.BoundsSize.Y, r.BoundsSize.Z },
            boundingSphereRadius = r.BoundingSphereRadius,
            watertight = rep.IsWatertight
        }, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine(json);
        string outPath = Out(args, "");
        if (outPath.Length > 0) System.IO.File.WriteAllText(System.IO.Path.GetFullPath(outPath), json);
        return rep.IsWatertight ? 0 : 1;
    }

    /// <summary>网格内容指纹：AI 判断"这一步是否真改变了实体"。</summary>
    private static int Fingerprint(string[] args)
    {
        string script = Script(args);
        var ws = new YMPipeWorkspace();
        if (!ws.Eval(script)) { Console.Error.WriteLine("[yama] 管道失败: " + ws.LastMessage); return 1; }
        string fp = YMFingerprint.Compute(ws.Current!);
        Console.WriteLine("[yama] fingerprint=" + fp);
        Console.WriteLine("[yama] " + YMAnalysis.Describe(ws.Current!));
        string outPath = Out(args, "");
        if (outPath.Length > 0)
            File.WriteAllText(Path.GetFullPath(outPath),
                "{\"kind\":\"yama-model-fingerprint\",\"fingerprint\":\"" + fp + "\"}\n");
        return 0;
    }

    /// <summary>把若干完整管道脚本编成可重放的操作日志 JSON。</summary>
    private static int MakeLog(string[] args)
    {
        string outPath = Path.GetFullPath(Out(args, "yama_model_log.json"));
        var log = new YMPipeLog();
        var scripts = new List<string>();
        for (int i = 2; i < args.Length; i++)
        {
            if (args[i].Equals("--out", StringComparison.OrdinalIgnoreCase)) { i++; continue; }
            scripts.Add(args[i]);
        }
        if (scripts.Count == 0) { Console.Error.WriteLine("[yama] 至少需要一个完整管道脚本"); return 1; }
        foreach (string script in scripts)
        {
            var r = YMPipe.Eval(script);
            if (r == null || !r.Ok || r.Mesh == null || !log.Append(script, r.Mesh))
            {
                Console.Error.WriteLine("[yama] 日志步骤失败: " + script);
                return 1;
            }
        }
        log.Save(outPath);
        Console.WriteLine("[yama] 已保存 " + outPath + " :: " + log.Describe());
        return 0;
    }

    /// <summary>SDF 表达式前端：结构化描述 + 水密性校验 + 按扩展名导出。</summary>
    private static int Sdf(string[] args)
    {
        string expr = args.Length >= 3 ? args[2] : "sphere(1)";
        Console.WriteLine("[yama] " + YMSdfExpr.Describe(expr));
        var mesh = YMSdfExpr.ToMesh(expr, new YMVector3(-2, -2, -2), new YMVector3(2, 2, 2), 24);
        var rep = YMValidator.Validate(mesh);
        Console.WriteLine("[yama] " + rep);
        if (!rep.IsWatertight) { Console.Error.WriteLine("[yama] SDF 表达式网格非水密"); return 1; }
        var obs = YMSdfReport.Build(expr, mesh, new YMVector3(-2, -2, -2), new YMVector3(2, 2, 2), 24);
        Console.WriteLine("[yama] " + YMSdfReport.Describe(obs));
        string reportPath = "";
        for (int i = 2; i < args.Length - 1; i++)
            if (args[i].Equals("--report", StringComparison.OrdinalIgnoreCase))
            { reportPath = args[i + 1]; break; }
        if (reportPath.Length > 0)
        {
            YMSdfReport.Save(Path.GetFullPath(reportPath), obs);
            Console.WriteLine("[yama] 已保存观察报告 " + Path.GetFullPath(reportPath));
        }
        string outPath = Out(args, "");
        if (outPath.Length > 0)
        {
            outPath = Path.GetFullPath(outPath);
            string ext = Path.GetExtension(outPath).ToLowerInvariant();
            switch (ext)
            {
                case ".stl": YMExporters.WriteStl(outPath, mesh); break;
                case ".obj": YMExporters.WriteObj(outPath, mesh); break;
                case ".glb": YMGlb.WriteGlb(outPath, mesh); break;
                case ".3mf": YM3mf.Write3mf(outPath, mesh); break;
                default: Console.Error.WriteLine("[yama] 不支持的导出格式: " + ext); return 1;
            }
            Console.WriteLine("[yama] 已导出 " + outPath + " (" + mesh.TriangleCount + " 三角形)");
        }
        return 0;
    }

    /// <summary>载入管道日志并逐步重放校验指纹，最终按 --out 扩展名导出。</summary>
    private static int ReplayLog(string[] args)
    {
        if (args.Length < 3) { Console.Error.WriteLine("[yama] 用法: yama model replay <log.json> [--out <.stl>]"); return 1; }
        if (!YMPipeLog.TryLoadFile(args[2], out var log))
        { Console.Error.WriteLine("[yama] 日志载入失败: " + args[2]); return 1; }
        if (!log.TryReplay(out var mesh, out string msg))
        { Console.Error.WriteLine("[yama] 重放失败: " + msg); return 1; }
        Console.WriteLine("[yama] " + log.Describe() + " :: " + msg);
        var rep = YMValidator.Validate(mesh);
        if (!rep.IsWatertight) { Console.Error.WriteLine("[yama] 重放结果非水密: " + rep); return 1; }
        string outPath = Out(args, "");
        if (outPath.Length > 0)
        {
            outPath = Path.GetFullPath(outPath);
            string ext = Path.GetExtension(outPath).ToLowerInvariant();
            switch (ext)
            {
                case ".stl": YMExporters.WriteStl(outPath, mesh); break;
                case ".obj": YMExporters.WriteObj(outPath, mesh); break;
                case ".glb": YMGlb.WriteGlb(outPath, mesh); break;
                case ".3mf": YM3mf.Write3mf(outPath, mesh); break;
                default: Console.Error.WriteLine("[yama] 不支持的导出格式: " + ext); return 1;
            }
            Console.WriteLine("[yama] 重放导出 " + outPath + " (" + rep + ")");
        }
        return 0;
    }

    private static string Script(string[] args) =>
        args.Length >= 3 && !args[2].StartsWith("--", StringComparison.Ordinal) ? args[2] : DefaultPipe;

    private static string Out(string[] args, string fallback)
    {
        for (int i = 2; i < args.Length - 1; i++)
            if (args[i].Equals("--out", StringComparison.OrdinalIgnoreCase)) return args[i + 1];
        return fallback;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("yama model —— 内置 3D 建模内核（YamaModel）命令行");
        Console.WriteLine("用法:");
        Console.WriteLine("  yama model inspect <脚本>                    水密性校验 + 语义选择器观察");
        Console.WriteLine("  yama model eval <脚本> --out <.stl>         导出二进制 STL");
        Console.WriteLine("  yama model engine <脚本> --out <.mesh.json> 生成引擎 EditableMesh 资产 + .shmeta");
        Console.WriteLine("  yama model convert <脚本> --out <.stl>      YMMesh<->EditableMesh 往返后导出");
        Console.WriteLine("  yama model glb <脚本> --out <.glb>            导出 GLB 2.0 并回读校验结构/体积");
        Console.WriteLine("  yama model 3mf <脚本> --out <.3mf>            导出 3MF 并回读校验 OPC/水密/体积");
        Console.WriteLine("  yama model import <文件.glb|.3mf|.stl> --out <目标>  导入并按扩展名转出（stl/obj/glb/3mf/mesh.json）");
        Console.WriteLine("  yama model analyze <脚本> --out <.json>       结构化几何观察（AI 友好 JSON）");
        Console.WriteLine("  yama model fingerprint <脚本> --out <.json>   网格内容指纹（几何等价判定）");
        Console.WriteLine("  yama model log <脚本> [<脚本>...] --out <.json>  编成可重放操作日志");
        Console.WriteLine("  yama model replay <log.json> --out <.stl>    管道日志逐步重放 + 指纹校验");
        Console.WriteLine("  yama model sdf <表达式> --out <.stl> [--report <.json>]   SDF 表达式前端 + 结构化观察报告");
        Console.WriteLine("示例脚本: " + DefaultPipe);
        Console.WriteLine("原语: box/cylinder/sphere/cone/torus/gear | 布尔: union/diff/inter | 选项: at=(x,y,z)/rotate/name");
    }
}
