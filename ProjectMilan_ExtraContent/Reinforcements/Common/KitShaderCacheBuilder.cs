using LegendaryExplorerCore.Helpers;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Shaders;
using LegendaryExplorerCore.Unreal;
using LegendaryExplorerCore.Unreal.BinaryConverters;

using ProjectMilan;
using ProjectMilanCore;

namespace ProjectMilan_ExtraContent.Reinforcements.Common
{
    /// <summary>
    /// Copies the shader maps a kit needs into a package-local <c>SeekFreeShaderCache</c>.
    /// </summary>
    /// <remarks>
    /// This must run while the package is still stamped as LE3,
    /// i.e. before <see cref="MilanLicensee.RunPipeline"/> flips it to LMP.
    /// </remarks>
    internal static class KitShaderCacheBuilder
    {
        private const string LogCategory = @"MILANEC-KitShaders";
        private const string ShaderCacheExportName = @"SeekFreeShaderCache";

        /// <summary>
        /// Copies every shader map the package needs but does not have locally
        /// out of the LE3 single-player RefShaderCache into the package-local <c>SeekFreeShaderCache</c>.
        /// </summary>
        /// <param name="package">Kit package being built (must still be stamped as LE3).</param>
        public static void InstallRefShaderMaps(IMEPackage package)
        {
            if (package.Game != MEGame.LE3)
            {
                throw new InvalidOperationException(
                    $"KitShaderCacheBuilder must run on the LE3-stamped kit package " +
                    $"before it is flipped to LMP, but '{package.FilePath}' is {package.Game}.");
            }

            Dictionary<StaticParameterSet, string> requiredParameterSets = CollectRequiredParameterSets(package);

            if (requiredParameterSets.Count == 0)
            {
                MilanLog.Information($"{Label(package)}: no materials require a shader cache.", customPrefix: LogCategory);
                return;
            }

            HashSet<StaticParameterSet> localParameterSets = GetLocalParameterSets(package);
            List<StaticParameterSet> missingParameterSets = [.. requiredParameterSets.Keys.Where(key => !localParameterSets.Contains(key))];

            if (missingParameterSets.IsEmpty())
            {
                MilanLog.Information($"{Label(package)}: all material shader maps are already local.", customPrefix: LogCategory);
                return;
            }

            if (GetLE3RefShaderCachePath() is null)
            {
                throw new InvalidOperationException(
                    $"cannot install shader maps for '{Label(package)}': " +
                    $"the LE3 single-player RefShaderCache was not found.");
            }

            ShaderCache refShaders = ShaderCacheManipulator.GetRefShaders(MEGame.LE3, [.. missingParameterSets]);

            foreach (StaticParameterSet set in missingParameterSets
                .Where(key => !refShaders.MaterialShaderMaps.ContainsKey(key)))
            {
                string requiredMaterialPath = requiredParameterSets[set];
                MilanLog.Warning($"{Label(package)}: " +
                    $"no shader map found in the LE3 RefShaderCache for '{requiredMaterialPath}', " +
                    $"this material will need to be compiled instead.",
                    customPrefix: LogCategory);
            }

            if (refShaders.MaterialShaderMaps.IsEmpty())
            {
                MilanLog.Warning($"{Label(package)}: " +
                    $"none of the {missingParameterSets.Count} missing shader maps exist in the LE3 RefShaderCache;" +
                    $"leaving the local cache unchanged.",
                    customPrefix: LogCategory);
                return;
            }

            ShaderCacheManipulator.AddShadersToFile(package, refShaders);

            switch (package.FindExport(ShaderCacheExportName, "ShaderCache"))
            {
                case ExportEntry export:
                    {
                        ShaderCache cache = ObjectBinary.From<ShaderCache>(export);
                        MilanLog.Information($"{Label(package)}: " +
                            $"installed {refShaders.MaterialShaderMaps.Count} shader maps ({refShaders.Shaders.Count} shaders)" +
                            $"from the LE3 RefShaderCache for {missingParameterSets.Count} missing material keys; " +
                            $"local cache is now {cache.MaterialShaderMaps.Count} maps / {cache.Shaders.Count} shaders.",
                            customPrefix: LogCategory);
                        break;
                    }
                case null:
                    {
                        throw new NotSupportedException();
                    }
            }
        }

        /// <summary>
        /// Collects the <see cref="StaticParameterSet"/>s by which materials
        /// in the package are looked up, mapped to the material's path for logging.
        /// </summary>
        private static Dictionary<StaticParameterSet, string> CollectRequiredParameterSets(IMEPackage package)
        {
            Dictionary<StaticParameterSet, string> keys = [];

            foreach (ExportEntry export in package.Exports)
            {
                if (export.IsDefaultObject || export.ObjectName == ShaderCacheExportName)
                {
                    continue;
                }

                switch (export.ClassName)
                {
                    case "Material":
                    case "DecalMaterial":
                        {
                            if (ObjectBinary.From<Material>(export)?.SM3MaterialResource?.ID is Guid id)
                            {
                                keys.TryAdd((StaticParameterSet)id, export.InstancedFullPath);
                            }

                            break;
                        }
                    case "MaterialInstanceConstant":
                    case "MaterialInstanceTimeVarying":
                        {
                            if (export.GetProperty<BoolProperty>("bHasStaticPermutationResource")?.Value is true
                                && export.Data is { Length: > 0 })
                            {
                                MaterialInstance instance = ObjectBinary.From<MaterialInstance>(export);
                                StaticParameterSet? parameters = instance.SM3StaticParameterSet;

                                if (parameters is null
                                    && instance.SM3StaticPermutationResource is { } resource
                                    && resource.ID != Guid.Empty)
                                {
                                    parameters = (StaticParameterSet)resource.ID;
                                }

                                if (parameters is not null && parameters.BaseMaterialId != Guid.Empty)
                                {
                                    keys.TryAdd(parameters, export.InstancedFullPath);
                                }
                            }

                            break;
                        }
                }
            }

            return keys;
        }

        /// <summary>
        /// Retrieves the <see cref="StaticParameterSet"/> already covered
        /// by the <paramref name="package"/>'s local <c>SeekFreeShaderCache</c>.
        /// </summary>
        private static HashSet<StaticParameterSet> GetLocalParameterSets(IMEPackage package)
        {
            return package.FindExport(ShaderCacheExportName, "ShaderCache") switch
            {
                ExportEntry export => [.. ObjectBinary.From<ShaderCache>(export).MaterialShaderMaps.Keys],
                null => [],
            };
        }

        /// <summary>
        /// Retrieves a path to LE3's single-player RefShaderCache.
        /// </summary>
        private static string? GetLE3RefShaderCachePath()
        {
            try
            {
                string? path = RefShaderCacheReader.ShaderFilePath(MEGame.LE3);
                return path is not null && File.Exists(path) ? path : null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static string Label(IMEPackage package) => Path.GetFileName(package.FilePath);
    }
}

