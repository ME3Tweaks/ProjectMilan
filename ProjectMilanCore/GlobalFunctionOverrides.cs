using System.Collections.Concurrent;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.UnrealScript;
using ProjectMilan;

namespace ProjectMilanCore
{
    /// <summary>
    /// Handles function overrides globally - used during compile and copy steps
    /// </summary>
    public static class GlobalFunctionOverrides
    {
        private static Dictionary<string, List<string>>? index;
        private static readonly object IndexLock = new();

        /// <summary>
        /// Class path to the packages its overrides were compiled into for the end of build check
        /// </summary>
        private static readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> AppliedIn = new(StringComparer.OrdinalIgnoreCase);

        public static string Folder => Path.Combine(MilanShared.PipelineRoot, "Shared", "Compiling", "GlobalFunctionOverrides");

        private static Dictionary<string, List<string>> GetIndex()
        {
            if (index != null)
            {
                return index;
            }

            lock (IndexLock)
            {
                if (index == null)
                {
                    var built = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
                    if (Directory.Exists(Folder))
                    {
                        foreach (var file in Directory.GetFiles(Folder, "*.uc", SearchOption.AllDirectories).OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
                        {
                            var parts = Path.GetRelativePath(Folder, file).Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                            if (parts.Length != 3)
                            {
                                throw new MilanCompileException($"Global function override {file} must be at <Package>/<Class>/<Function>.uc");
                            }

                            var classPath = $"{parts[0]}.{parts[1]}";
                            if (!built.TryGetValue(classPath, out var files))
                            {
                                files = new List<string>();
                                built[classPath] = files;
                            }
                            files.Add(file);
                        }
                    }

                    CheckForConflicts(built);
                    index = built;
                }
            }

            return index;
        }

        /// <summary>
        /// Checks if there's another conflicitng override in Project Milan already
        /// </summary>
        private static void CheckForConflicts(Dictionary<string, List<string>> built)
        {
            var problems = new List<string>();
            foreach (var (classPath, files) in built)
            {
                var className = classPath[(classPath.LastIndexOf('.') + 1)..];
                var classOverride = MilanShared.GetClassOverride(className);
                if (classOverride != null)
                {
                    problems.Add($"{classPath} has global function overrides and a ClassOverride ({classOverride})");
                }

                foreach (var functionOverride in MilanShared.GetFunctionOverridesForClass(className))
                {
                    var funcName = Path.GetFileNameWithoutExtension(functionOverride);
                    if (files.Any(x => Path.GetFileNameWithoutExtension(x).Equals(funcName, StringComparison.OrdinalIgnoreCase)))
                    {
                        problems.Add($"{classPath}.{funcName} is in both GlobalFunctionOverrides and FunctionOverride ({functionOverride})");
                    }
                }
            }

            if (problems.Count > 0)
            {
                foreach (var problem in problems)
                {
                    MilanLog.Error(problem);
                }
                throw new MilanCompileException($"{problems.Count} global function override conflict(s) - each function can only be overridden in one place!");
            }
        }

        public static IReadOnlyCollection<string> ClassPaths => GetIndex().Keys;

        public static bool HasClass(string classPath) => GetIndex().ContainsKey(classPath);

        /// <summary>
        /// The override file for a function (State.Function for a state function), or null if there isn't one
        /// </summary>
        public static string? GetOverrideFile(string classPath, string funcName)
        {
            if (!GetIndex().TryGetValue(classPath, out var files))
            {
                return null;
            }
            return files.FirstOrDefault(x => Path.GetFileNameWithoutExtension(x).Equals(funcName, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Records that a package already holds this class's overrides, for a package restored from a checkpoint rather than compiled
        /// </summary>
        public static void RecordApplied(string classPath, string packageName)
        {
            AppliedIn.GetOrAdd(classPath, _ => new ConcurrentDictionary<string, byte>(StringComparer.OrdinalIgnoreCase))[packageName] = 0;
        }

        /// <summary>
        /// Records every overridden class in a package as applied
        /// </summary>
        public static void RecordAppliedClasses(IMEPackage package)
        {
            foreach (var classExport in package.Exports.Where(x => x.IsClass && HasClass(x.InstancedFullPath)))
            {
                RecordApplied(classExport.InstancedFullPath, package.FileNameNoExtension);
            }
        }

        /// <summary>
        /// Override classes that were never compiled into any package, which usually means a misnamed folder
        /// </summary>
        public static List<string> GetUnappliedClasses()
        {
            return GetIndex().Keys.Where(x => !AppliedIn.ContainsKey(x)).Order(StringComparer.OrdinalIgnoreCase).ToList();
        }

        /// <summary>
        /// Compiles the overrides of every overridden class in this package. Each target function must already exist.
        /// </summary>
        /// <returns>The class and function path of each function compiled</returns>
        public static List<(string ClassPath, string MemberPath)> ApplyToPackage(IMEPackage package, FileLib fileLib, UnrealScriptOptionsPackage usop, string logCategory)
        {
            var compiled = new List<(string ClassPath, string MemberPath)>();
            var classes = package.Exports.Where(x => x.IsClass && HasClass(x.InstancedFullPath)).ToList();
            foreach (var classExport in classes)
            {
                var classPath = classExport.InstancedFullPath;
                foreach (var file in GetIndex()[classPath])
                {
                    var memberPath = $"{classPath}.{Path.GetFileNameWithoutExtension(file)}";
                    if (package.FindExport(memberPath) is not { ClassName: "Function" })
                    {
                        throw new MilanCompileException($"{package.FileNameNoExtension} has no function {memberPath} for global function override {file}");
                    }

                    // Earlier overrides must be visible
                    if (!fileLib.ReInitializeFile(usop))
                    {
                        MilanShared.LogFailedFileLibInit(fileLib, $"Failed to re-initialize the FileLib for {package.FileNameNoExtension} before global function override {memberPath}", logCategory);
                        throw new MilanCompileException($"Could not re-initialize the FileLib for {package.FileNameNoExtension}");
                    }

                    // Vtables aren't rebuilt yet, so recompiling the whole class fails on its other functions' stale calls
                    MilanShared.CompileFunctionOverride(package, classExport, file, fileLib, usop, logCategory, existingOnly: true);
                    compiled.Add((classPath, memberPath));
                }
                RecordApplied(classPath, package.FileNameNoExtension);
            }
            return compiled;
        }
    }
}
