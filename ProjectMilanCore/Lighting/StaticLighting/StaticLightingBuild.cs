using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.UDK;
using LegendaryExplorerCore.Unreal;
using LegendaryExplorerCore.Unreal.ObjectInfo;
using ProjectMilan;

namespace ProjectMilanCore.Lighting
{
    /// <summary>
    /// Bakes a built level's static lighting into the shared cache (<see cref="StaticLightingCache"/>) and imports it from there
    /// </summary>
    public static class StaticLightingBuild
    {
        private const string LOG_CATEGORY = "MILAN-StaticLightingBuild";

        /// <summary>
        /// Exports a built level to UDK and bakes its lighting into the cache. This significantly delays a build - it runs UDK!
        /// </summary>
        /// <param name="bioP">The level's persistent package. The export changes it in memory, so don't save it afterwards.</param>
        /// <param name="failedLevels">Gets the level's name if the bake itself failed</param>
        /// <returns>True if the level's cached lighting should be imported now. After a failed bake that is the level's previous one.</returns>
        public static bool BakeLevel(LitLevel level, IMEPackage bioP, ICollection<string> failedLevels)
        {
            // Lightmap texel count - and so bake time and lightmap memory - scales with the square of the resolution.
            var defaultStaticMeshLightingRes = StaticLightingConfig.DefaultStaticMeshLightingRes;
            if (!StaticLightingExport.ExportLevelToUDK(level, bioP, StaticLightingConfig.LightmapResolutionMultiplier, defaultStaticMeshLightingRes))
            {
                MilanLog.Error($"Skipping static lighting build and import for {level.BioP} due to unresolved UDK imports.", customPrefix: LOG_CATEGORY);
                return false;
            }

            try
            {
                StaticLightingCompute.ComputeLighting(bioP.FileNameNoExtension, allowLightmapCompression: false, defaultStaticMeshLightingRes: defaultStaticMeshLightingRes,
                    keepPreBakeMaps: StaticLightingConfig.KeepPreBakeMaps, ue4Lightmass: level.UE4Lightmass);
            }
            catch (Exception ex)
            {
                // A hung, crashed or killed UDK costs this level its new lighting, not the
                // whole build. ComputeLighting only copies a finished bake back, so the
                // import still finds this level's previous lighting.
                MilanLog.Exception(ex, $"Static lighting build failed for {level.BioP}; importing its previous {StaticLightingConfig.Lightmass} bake instead", customPrefix: LOG_CATEGORY);
                MilanLog.ErrorWithSummary($"Static lighting build failed for {level.BioP} (kept its previous lighting): {ex.Message}", customPrefix: LOG_CATEGORY);
                failedLevels.Add(level.BioP);
            }

            return true;
        }

        /// <summary>
        /// Logs the levels whose bakes failed, if any
        /// </summary>
        public static void LogFailedLevels(ICollection<string> failedLevels)
        {
            if (failedLevels.Count > 0)
                MilanLog.Error($"Static lighting builds failed for {failedLevels.Count} level(s), which kept their previous lighting: " +
                    string.Join(", ", failedLevels), customPrefix: LOG_CATEGORY);
        }

        /// <summary>
        /// Imports <paramref name="level"/>'s bake from <paramref name="lightmass"/> (default: this build's) into <paramref name="bioP"/>,
        /// which can be a copy outside the pipeline (e.g. the installed game's). Sublevels are saved; <paramref name="bioP"/> is not.
        /// Returns false if there is no such bake. Passing in ignoredSublevels overrides the level's predefined values.
        /// Sublevels that aren't beside <paramref name="bioP"/> are left alone: other levels use them too, and one package can't hold
        /// more than one level's lighting.
        /// </summary>
        public static bool ImportStaticLighting(LitLevel level, IMEPackage bioP, bool includeSublevels, LightmassSolver? lightmass = null, string[] ignoredSublevels = null)
        {
            if (!StaticLightingCache.HasLevel(level.BioP, lightmass))
                return false;

            var ignored = new List<string>(ignoredSublevels ?? level.IgnoredLightingLevels ?? []);
            if (includeSublevels && bioP is MEPackage mePackage)
            {
                var levelFolder = Path.GetDirectoryName(bioP.FilePath)!;
                foreach (var sublevel in mePackage.AdditionalPackagesToCook.Where(x => !File.Exists(Path.Combine(levelFolder, $"{x}.pcc"))))
                {
                    if (ignored.Contains(sublevel, StringComparer.OrdinalIgnoreCase))
                        continue;
                    MilanLog.Information($"Not importing {level.BioP}'s lighting into {sublevel}: it is not in {levelFolder}", customPrefix: LOG_CATEGORY);
                    ignored.Add(sublevel);
                }
            }

            // Import static lighting
            LightingImportSetup setup = new LightingImportSetup()
            {
                IncludeSubLevels = includeSublevels,
                UDKMapsBasePath = StaticLightingCache.GetLevelFolder(level.BioP, lightmass),
                IgnoredSublevelNames = ignored.ToArray(),
                ShouldKeepLightMap = ShouldKeepPortedLighting(level)
            };

            // Encoded lightmap mips are cached beside the baked maps, so importing this bake again skips the encoding
            using var lightmapMipCache = LightmapMipCache.Attach(setup, level.BioP);
            StaticLightingImporter.ImportStaticLighting(bioP, setup);
            return true;
        }

        /// <summary>
        /// Components that keep their ported lighting when importing <paramref name="level"/>'s bake: authored-unlit
        /// ones (<see cref="IsOriginallyUnlit"/>) and any the level picks (<see cref="LitLevel.KeepPortedLighting"/>).
        /// </summary>
        public static Func<ExportEntry, bool> ShouldKeepPortedLighting(LitLevel level) =>
            component => IsOriginallyUnlit(component) || level.KeepPortedLighting(component);

        /// <summary>
        /// Whether to keep the ported (ME3) lighting on a StaticMeshComponent authored with bAcceptsLights=False instead of installing
        /// the UDK bake. ME3 shipped these with no static lighting (volumetric beams, sky domes, mattes), but the UDK export
        /// strips bAcceptsLights so Lightmass lights them anyway. In LE3 a lit LOD makes FStaticMeshSceneProxy require
        /// MATUSAGE_StaticLighting and, for LMET_Vector, MATUSAGE_VectorLightMaps; their materials lack the latter, so the
        /// engine silently swaps in DefaultMaterial. They are still exported, so any that cast shadows still occlude.
        /// </summary>
        private static bool IsOriginallyUnlit(ExportEntry component) =>
            component.IsA("StaticMeshComponent") && component.GetProperty<BoolProperty>("bAcceptsLights") is { Value: false };
    }
}
