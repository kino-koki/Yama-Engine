using YamaModel.Boolean;
using YamaModel.Core;
using YamaModel.Export;
using YamaModel.Primitives;

namespace YamaModel.Demo
{
    public static class Program
    {
        private static int _checks;
        private static int _fails;
        private static void Check(bool ok, string what)
        {
            _checks++;
            if (!ok) { _fails++; System.Console.WriteLine("  [FAIL] " + what); }
        }
        private static bool Near(double a, double b, double tol) => System.Math.Abs(a - b) <= tol;

        public static int Main(string[] args)
        {
            System.Console.WriteLine("=== YamaModel self-check ===");
            Round5(args);
            System.Console.WriteLine("checks=" + _checks + " failures=" + _fails);
            return _fails == 0 ? 0 : 1;
        }

        // ---------- 轮 5：内核 / 原语 / 精确布尔 / 导出闭环 ----------
        private static void Round5(string[] args)
        {
            System.Console.WriteLine("-- iter5: kernel, primitives, exact boolean, I/O --");
            var box = YMPrimitives.Box(2, 2, 2);
            Check(box.TriangleCount == 12, "box has 12 triangles");
            Check(Near(box.Volume(), 8.0, 1e-9), "box volume = 8");
            Check(YMValidator.Validate(box).IsWatertight, "box watertight");
            Check(box.Bounds().Size.X == 2.0, "box bounds");

            var sphere = YMPrimitives.Sphere(1.0, 24, 16);
            Check(Near(sphere.Volume(), 4.0 * System.Math.PI / 3.0, 0.15), "sphere volume ~= 4/3 pi");
            Check(YMValidator.Validate(sphere).IsWatertight, "sphere watertight");

            var cyl = YMPrimitives.Cylinder(1.0, 2.0, 32);
            Check(Near(cyl.Volume(), 2.0 * System.Math.PI, 0.1), "cylinder volume ~= 2 pi");
            Check(YMValidator.Validate(cyl).IsWatertight, "cylinder watertight");

            var torus = YMPrimitives.Torus(2.0, 0.5, 32, 16);
            Check(Near(torus.Volume(), 2 * System.Math.PI * System.Math.PI * 2.0 * 0.25, 0.6), "torus volume ~= 2 pi^2 R r^2");
            Check(YMValidator.Validate(torus).IsWatertight, "torus watertight");

            var cut = YMBoolean.Subtract(box, YMPrimitives.Box(1, 1, 1));
            Check(Near(cut.Volume(), 7.0, 1e-6), "box minus inner box = 7 (cavity)");
            Check(YMValidator.Validate(cut).IsWatertight, "boolean difference watertight");

            var uni = YMBoolean.Union(YMPrimitives.Box(1, 1, 1),
                YMPrimitives.Box(1, 1, 1).Translate(new YMVector3(2, 0, 0)));
            Check(Near(uni.Volume(), 2.0, 1e-6), "union of disjoint boxes = 2");
            Check(YMValidator.Validate(uni).IsWatertight, "boolean union watertight");

            var inter = YMBoolean.Intersect(YMPrimitives.Box(2, 2, 2),
                YMPrimitives.Box(2, 2, 2).Translate(new YMVector3(1, 0, 0)));
            Check(Near(inter.Volume(), 4.0, 1e-6), "intersect overlap = 4");
            Check(YMValidator.Validate(inter).IsWatertight, "boolean intersect watertight");

            var gear = YMPrimitives.Gear(12, 1.0, 0.5, 1.0);
            Check(gear.TriangleCount > 100 && YMValidator.Validate(gear).IsWatertight, "gear with bore watertight");

            var stl = YMExporters.ToStlBinary(cut);
            Check(stl.Length == 84 + cut.TriangleCount * 50, "binary STL size");
            var back = YMImporters.FromStlBinary(stl);
            Check(back.TriangleCount == cut.TriangleCount, "STL round-trip triangle count");
            Check(Near(back.Volume(), cut.Volume(), 1e-4), "STL round-trip volume");
            Check(YMExporters.ToObj(cut).Contains("f ") && YMExporters.ToStlAscii(cut).Contains("facet normal"), "OBJ / ASCII STL text");

            var broken = cut.Clone();
            if (broken.Triangles.Count > 0) broken.Triangles.RemoveAt(0);
            Check(YMValidator.Validate(broken).BoundaryEdges > 0, "validator detects hole");
            Check(YMValidator.Strict(cut) && !YMValidator.Strict(broken), "strict mode rejects invalid solid");

            string outPath = args.Length > 0 ? args[0] : "yama_model_demo.stl";
            YMExporters.WriteStl(outPath, gear);
            YMExporters.WriteObj("yama_model_demo.obj", gear);
            System.Console.WriteLine("export -> " + outPath + " (+ .obj), gear tris=" + gear.TriangleCount +
                ", " + YMValidator.Validate(gear));
        }
    }
}
