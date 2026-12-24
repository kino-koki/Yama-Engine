# 签名倒排索引 · `YamaEngine.Runtime.Scripting`

> 53 条公开/受保护成员签名，按成员名排序，便于按方法名反查源码位置。

> 生成口径：本文件由 `scripts/gen_api_reference.py` 逐行扫描 tracked C# 源码自动生成；
> 所有签名、源文件路径、行号与统计值都可在仓库中反查核对，不含手写推测内容。

| 指标 | 值 |
| --- | --- |
| 签名条数 | 53 |
| 不同成员名 | 46 |
| 涉及类型 | 5 |

---

| 成员名 | 所属类型 | 签名 | 源文件 | 行 |
| --- | --- | --- | --- | ---: |
| `AddPreprocessorSymbol` | `ScriptEngine` | `void AddPreprocessorSymbol(string symbol, string value = "1")` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 477 |
| `AddReference` | `ScriptEngine` | `void AddReference(string assemblyPath)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 444 |
| `AddReference` | `ScriptEngine` | `void AddReference(Type typeFromAssembly)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 457 |
| `AllCachedTypes` | `ScriptEngine` | `IReadOnlyList<Type> AllCachedTypes` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 332 |
| `Assembly` | `ScriptCompilationResult` | `Assembly? Assembly` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 156 |
| `Assembly` | `ScriptEngine` | `Assembly Assembly` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 292 |
| `AssemblyName` | `ScriptCompilationException` | `string AssemblyName` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 967 |
| `AssemblyName` | `ScriptCompilationResult` | `string AssemblyName` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 165 |
| `AssemblyName` | `ScriptEngine` | `string AssemblyName` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 290 |
| `CachedAssemblyCount` | `ScriptEngine` | `int CachedAssemblyCount` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 323 |
| `Column` | `ScriptDiagnostic` | `int Column` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 95 |
| `CompileFromSource` | `ScriptEngine` | `ScriptCompilationResult CompileFromSource(string source, string assemblyName)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 567 |
| `CompileScripts` | `ScriptEngine` | `ScriptCompilationResult CompileScripts(List<string> filePaths)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 493 |
| `CompileSingleFile` | `ScriptEngine` | `ScriptCompilationResult CompileSingleFile(string filePath)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 526 |
| `Context` | `ScriptEngine` | `ScriptLoadContext Context` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 291 |
| `CreateScriptInstance` | `ScriptEngine` | `object CreateScriptInstance(Type scriptType)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 744 |
| `Diagnostics` | `ScriptCompilationException` | `IReadOnlyList<ScriptDiagnostic> Diagnostics` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 970 |
| `Diagnostics` | `ScriptCompilationResult` | `IReadOnlyList<ScriptDiagnostic> Diagnostics` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 162 |
| `Dispose` | `ScriptEngine` | `void Dispose()` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 946 |
| `Errors` | `ScriptCompilationResult` | `IEnumerable<ScriptDiagnostic> Errors` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 168 |
| `FilePath` | `ScriptDiagnostic` | `string FilePath` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 89 |
| `FindType` | `ScriptEngine` | `Type? FindType(string fullTypeName)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 839 |
| `GetAssemblyForFile` | `ScriptEngine` | `Assembly? GetAssemblyForFile(string filePath)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 828 |
| `GetCacheKeys` | `ScriptEngine` | `IReadOnlyList<string> GetCacheKeys()` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 936 |
| `GetCachedAssembly` | `ScriptEngine` | `Assembly? GetCachedAssembly(string cacheKey)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 808 |
| `GetCachedTypes` | `ScriptEngine` | `IReadOnlyList<Type> GetCachedTypes(string cacheKey)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 817 |
| `HasErrors` | `ScriptCompilationResult` | `bool HasErrors` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 174 |
| `Id` | `ScriptDiagnostic` | `string Id` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 80 |
| `IsError` | `ScriptDiagnostic` | `bool IsError` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 110 |
| `Key` | `ScriptEngine` | `string Key` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 289 |
| `Line` | `ScriptDiagnostic` | `int Line` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 92 |
| `Load` | `ScriptLoadContext` | `override Assembly? Load(AssemblyName assemblyName)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 248 |
| `LoadUnmanagedDll` | `ScriptLoadContext` | `override IntPtr LoadUnmanagedDll(string unmanagedDllName)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 264 |
| `Message` | `ScriptDiagnostic` | `string Message` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 86 |
| `PreprocessorSymbols` | `ScriptEngine` | `IReadOnlyDictionary<string, string> PreprocessorSymbols` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 347 |
| `ScriptAssemblyEntry` | `ScriptEngine` | `ScriptAssemblyEntry(string key, string assemblyName,` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 295 |
| `ScriptCompilationException` | `ScriptCompilationException` | `ScriptCompilationException(string message, string assemblyName,` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 972 |
| `ScriptDiagnostic` | `ScriptDiagnostic` | `ScriptDiagnostic(string id, ScriptDiagnosticSeverity severity, string message,` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 98 |
| `ScriptEngine` | `ScriptEngine` | `ScriptEngine(OptimizationLevel? optimizationLevel = null, bool allowUnsafe = true)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 359 |
| `ScriptLoadContext` | `ScriptLoadContext` | `ScriptLoadContext(string name, AssemblyLoadContext resolver)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 236 |
| `Severity` | `ScriptDiagnostic` | `ScriptDiagnosticSeverity Severity` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 83 |
| `Success` | `ScriptCompilationResult` | `bool Success` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 153 |
| `ToString` | `ScriptCompilationResult` | `override string ToString()` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 201 |
| `ToString` | `ScriptDiagnostic` | `override string ToString()` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 113 |
| `TryCreateScriptInstance` | `ScriptEngine` | `bool TryCreateScriptInstance(string fullTypeName, out object? instance)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 767 |
| `Types` | `ScriptCompilationResult` | `IReadOnlyList<Type> Types` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 159 |
| `Types` | `ScriptEngine` | `List<Type> Types` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 293 |
| `Unload` | `ScriptEngine` | `bool Unload(string cacheKey)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 862 |
| `UnloadAll` | `ScriptEngine` | `void UnloadAll()` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 888 |
| `UnloadAssembly` | `ScriptEngine` | `bool UnloadAssembly(Assembly assembly)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 876 |
| `UnloadFile` | `ScriptEngine` | `bool UnloadFile(string filePath)` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 868 |
| `Warnings` | `ScriptCompilationResult` | `IEnumerable<ScriptDiagnostic> Warnings` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 171 |
| `class` | `ScriptEngine` | `T CreateScriptInstance<T>(Type scriptType) where T : class` | `YamaEngine/Runtime/Scripting/ScriptEngine.cs` | 796 |
