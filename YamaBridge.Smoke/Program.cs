namespace YamaBridge.Smoke
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            Console.WriteLine("=== YamaModel / YamaEngine / YamaUI bridge smoke ===");
            try {
                YamaModel.Bridge.YamaModelSceneBinding.Diagnostics();
                return YamaModel.Bridge.YamaModelSceneBinding.SmokeCheck();
            }
            catch (System.Exception ex)
            {
                string text = ex.ToString().Replace("\r", " ").Replace("\n", " ");
                if (text.Length > 900) text = text.Substring(0, 900);
                Console.WriteLine("::error file=YamaBridge.Smoke/Program.cs,line=1::" + text);
                return 2;
            }
        }
    }
}
