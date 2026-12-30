namespace YamaBridge.Smoke
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            Console.WriteLine("=== YamaModel / YamaEngine / YamaUI bridge smoke ===");
            return YamaModel.Bridge.YamaModelSceneBinding.SmokeCheck();
        }
    }
}
