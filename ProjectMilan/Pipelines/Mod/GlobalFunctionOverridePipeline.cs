using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.UnrealScript;
using ProjectMilan.Utility;
using ProjectMilanCore;

namespace ProjectMilan.Pipelines.Mod
{
    /// <summary>
    /// Compiles GlobalFunctionOverrides into every output package holding an overridden class. Used to unify some of the override code.
    /// </summary>
    internal static class GlobalFunctionOverridePipeline
    {
        private const string LOG_CATEGORY = "MILAN-GlobalFunctionOverrides";

        public static void RunPipeline()
        {
            if (GlobalFunctionOverrides.ClassPaths.Count == 0)
            {
                MilanLog.Information("No global function overrides specified", customPrefix: LOG_CATEGORY);
                return;
            }

            var cache = new MilanPackageCache();
            int patched = 0;
            foreach (var file in Directory.GetFiles(Program.Settings.OutputModPath, "*.pcc", SearchOption.AllDirectories).Order(StringComparer.OrdinalIgnoreCase))
            {
                if (!HasOverriddenClass(file))
                {
                    continue;
                }

                // Open package and get filelib
                using var package = MEPackageHandler.OpenMEPackage(file);
                var usop = new UnrealScriptOptionsPackage
                {
                    Cache = cache,
                    CustomFileResolver = MilanShared.LE3PackageResolver,
                    GetVTableFromDonor = MilanShared.GetVTableFromDonor,
                    BaseFilesFileLib = LE3FileLibCache.GetBaseFilesFileLibFor(package),
                };
                var fileLib = new FileLib(package);
                if (!fileLib.Initialize(usop))
                {
                    MilanShared.LogFailedFileLibInit(fileLib, $"Failed to initialize FileLib for {package.FileNameNoExtension}", LOG_CATEGORY);
                    MilanLog.Fatal($"Could not apply global function overrides to {package.FileNameNoExtension} - this is a fatal error", customPrefix: LOG_CATEGORY);
                    Environment.Exit(1);
                }

                // Apply overrides
                try
                {
                    GlobalFunctionOverrides.ApplyToPackage(package, fileLib, usop, LOG_CATEGORY);
                }
                catch (MilanCompileException ex)
                {
                    MilanLog.Fatal($"Failed to apply global function overrides to {package.FileNameNoExtension}: {ex.Message} - this is a fatal error", customPrefix: LOG_CATEGORY);
                    Environment.Exit(1);
                }

                package.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
                patched++;
            }
            MilanLog.Information($"Applied global function overrides to {patched} output package(s)", customPrefix: LOG_CATEGORY);

            var unapplied = GlobalFunctionOverrides.GetUnappliedClasses();
            if (unapplied.Count > 0)
            {
                foreach (var classPath in unapplied)
                {
                    MilanLog.Error($"{classPath} has global function overrides but is not used - check folder names", customPrefix: LOG_CATEGORY);
                }
                MilanLog.Fatal($"{unapplied.Count} global function override class(es) were never applied - this is a fatal error.", customPrefix: LOG_CATEGORY);
                Environment.Exit(1);
            }
        }

        private static bool HasOverriddenClass(string file)
        {
            using var package = MEPackageHandler.UnsafePartialLoad(file, x => x.IsClass);
            return package.Exports.Any(x => x.IsClass && GlobalFunctionOverrides.HasClass(x.InstancedFullPath));
        }
    }
}
