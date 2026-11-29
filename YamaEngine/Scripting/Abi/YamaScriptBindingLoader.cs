using System;
using System.Collections.Generic;
using System.IO;

namespace YamaEngine.Scripting.Abi
{
    /// <summary>
    /// 一次项目加载的结果。所有失败都显式进 Errors，宿主可据此 fail-closed；
    /// 不吞异常、不静默跳过、不谎报挂载。
    /// </summary>
    public sealed class YamaScriptBindingLoadResult
    {
        private readonly List<ScriptBinding> _bindings = new List<ScriptBinding>();
        private readonly List<object> _instances = new List<object>();
        private readonly List<string> _errors = new List<string>();
        private readonly List<string> _loadedFiles = new List<string>();
        private int _registeredLifecycleCount;

        internal YamaScriptBindingLoadResult() { }
        internal void AddBinding(ScriptBinding binding) { _bindings.Add(binding); }
        internal void AddInstance(object instance) { _instances.Add(instance); }
        internal void AddError(string message) { _errors.Add(message); }
        internal void AddLoadedFile(string path) { _loadedFiles.Add(path); }
        internal void AddRegisteredLifecycle() { _registeredLifecycleCount++; }

        public IReadOnlyList<ScriptBinding> Bindings => _bindings.AsReadOnly();
        public IReadOnlyList<object> Instances => _instances.AsReadOnly();
        public IReadOnlyList<string> Errors => _errors.AsReadOnly();
        public IReadOnlyList<string> LoadedFiles => _loadedFiles.AsReadOnly();
        public int RegisteredLifecycleCount => _registeredLifecycleCount;

        /// <summary>无错误且至少成功加载一个声明，才算干净。</summary>
        public bool IsClean => _errors.Count == 0 && _loadedFiles.Count > 0;
    }

    /// <summary>
    /// 运行时加载器：把项目 Content/Scripts/*.yscript 还原成一批 L2 绑定 ABI 对象。
    ///
    /// 这是第二十三轮补上的「声明 → 运行时」入口。第二十二轮只做到
    /// 「声明能被解析器与测试消费」，引擎启动/场景加载时并不会去读这些文件。
    ///
    /// 诚实边界（不谎报）：
    ///  - 不启动 VM、不是 DSL 解释器、不执行任何脚本字节码；
    ///  - 不自动接入 EngineSystems 的帧循环；本类只产出结果集，由宿主显式调用；
    ///  - RegisteredLifecycleCount 只统计真正实现 IScriptLifecycle 的实例，
    ///    工厂返回普通 object 时不注册、不伪造；
    ///  - 目标节点解析失败 / 类型未注册 / 声明非法 / 实例化抛错，全部进 Errors。
    /// </summary>
    public static class YamaScriptBindingLoader
    {
        public const string DeclarationExtension = ".yscript";
        public const string DefaultScriptsFolder = "Content/Scripts";

        public static YamaScriptBindingLoadResult LoadProject(
            string projectRoot,
            NodeHandleTable handles,
            ScriptRegistry registry,
            Func<string, object?> nodeResolver,
            LifecycleDispatcher? lifecycle = null)
            => LoadProject(projectRoot, DefaultScriptsFolder, handles, registry,
                           nodeResolver, lifecycle);

        /// <summary>用项目契约里的 scriptBinding 目录加载。</summary>
        public static YamaScriptBindingLoadResult LoadProject(
            string projectRoot,
            string scriptsFolder,
            NodeHandleTable handles,
            ScriptRegistry registry,
            Func<string, object?> nodeResolver,
            LifecycleDispatcher? lifecycle = null)
        {
            if (string.IsNullOrWhiteSpace(projectRoot))
                throw new ArgumentException("Project root is required.", nameof(projectRoot));
            if (string.IsNullOrWhiteSpace(scriptsFolder))
                throw new ArgumentException("Scripts folder is required.", nameof(scriptsFolder));
            if (handles == null) throw new ArgumentNullException(nameof(handles));
            if (registry == null) throw new ArgumentNullException(nameof(registry));
            if (nodeResolver == null) throw new ArgumentNullException(nameof(nodeResolver));

            var result = new YamaScriptBindingLoadResult();
            string dir = Path.Combine(projectRoot,
                scriptsFolder.Replace('/', Path.DirectorySeparatorChar));
            if (!Directory.Exists(dir))
            {
                result.AddError("脚本声明目录不存在: " + dir);
                return result;
            }
            string[] paths;
            try
            {
                paths = Directory.GetFiles(dir, "*" + DeclarationExtension);
                Array.Sort(paths, StringComparer.Ordinal);
            }
            catch (Exception ex)
            {
                result.AddError("枚举声明失败: " + dir + " / " + ex.Message);
                return result;
            }
            if (paths.Length == 0)
            {
                result.AddError("脚本声明目录无 *.yscript 声明: " + dir);
                return result;
            }
            foreach (string path in paths)
                LoadOne(path, handles, registry, nodeResolver, lifecycle, result);
            return result;
        }

        private static void LoadOne(string path,
                                    NodeHandleTable handles,
                                    ScriptRegistry registry,
                                    Func<string, object?> nodeResolver,
                                    LifecycleDispatcher? lifecycle,
                                    YamaScriptBindingLoadResult result)
        {
            string json;
            try { json = File.ReadAllText(path); }
            catch (Exception ex)
            {
                result.AddError(path + " 读取失败: " + ex.Message);
                return;
            }

            YamaScriptDeclaration? maybe = null;
            string? parseError = null;
            if (!YamaScriptDeclaration.TryParse(json, out maybe, out parseError)
                || maybe == null)
            {
                result.AddError(path + " 声明非法: " + (parseError ?? "未知原因"));
                return;
            }
            YamaScriptDeclaration decl = maybe;

            if (registry.Find(decl.TypeName) == null)
            {
                result.AddError(path + " 未注册的脚本类型，拒绝还原: " + decl.TypeName);
                return;
            }

            object? nodeTarget = null;
            try { nodeTarget = nodeResolver(decl.TargetObjectName); }
            catch (Exception ex)
            {
                result.AddError(path + " 目标节点解析抛错: " + decl.TargetObjectName
                                + " / " + ex.Message);
                return;
            }
            if (nodeTarget == null)
            {
                result.AddError(path + " 目标节点未解析: " + decl.TargetObjectName);
                return;
            }

            ScriptBinding binding = null!;
            try { binding = decl.CreateBinding(handles, registry, nodeTarget!); }
            catch (Exception ex)
            {
                result.AddError(path + " 绑定还原失败: " + ex.Message);
                return;
            }
            result.AddBinding(binding);
            result.AddLoadedFile(path);

            // 只对真正实现 IScriptLifecycle 的实例注册；普通 object 不谎报挂载。
            try
            {
                object instance = binding.Instantiate();
                if (instance != null)
                {
                    result.AddInstance(instance);
                    if (lifecycle != null && decl.TryRegisterLifecycle(lifecycle, instance))
                        result.AddRegisteredLifecycle();
                }
            }
            catch (Exception ex)
            {
                result.AddError(path + " 实例化失败: " + ex.Message);
            }
        }
    }
}
