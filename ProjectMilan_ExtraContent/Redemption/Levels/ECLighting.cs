using LegendaryExplorerCore.Packages;
using ProjectMilan;
using ProjectMilan_ExtraContent.Redemption.Levels.CrossGenV;
using ProjectMilan_ExtraContent.Redemption.Levels.MapPack;
using ProjectMilanCore;
using ProjectMilanCore.Lighting;

namespace ProjectMilan_ExtraContent.Redemption.Levels
{
    /// <summary>
    /// Static lighting for Extra Content's levels. Bakes go in the same cache as ProjectMilan's (<see cref="StaticLightingCache"/>),
    /// so a level has one bake no matter which executable built it.
    /// </summary>
    public static class ECLighting
    {
        private const string LOG_CATEGORY = "MILANEC-Lighting";

        /// <summary>
        /// Lighting setup of every Extra Content level. Put per-level tuning here.
        /// </summary>
        private static IEnumerable<LitLevel> CreateLevels()
        {
            foreach (var level in CrossGenVShared.CrossgenLevels)
            {
                // These have terrain, which the UE4 Lightmass bridge can't bake
                yield return new LitLevel { BioP = level.MapName, LogCategory = LOG_CATEGORY, UE4Lightmass = new UE4LightmassSettings { UseUE3 = true } };
            }

            foreach (var manifest in MPMapPackBuild.LoadManifests())
            {
                yield return new LitLevel { BioP = manifest.MasterPackage, LogCategory = LOG_CATEGORY };
            }
        }

        /// <summary>
        /// Finds an Extra Content level's lighting setup by its BioP name. Returns null if it is not one of our levels.
        /// </summary>
        public static LitLevel FindLevel(string bioP) => CreateLevels().FirstOrDefault(x => x.BioP.Equals(bioP, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Bakes or imports the static lighting of levels already built into the output mod.
        /// Run after every level of a set is built, as building one can move another's sublevels into the Shared folder.
        /// </summary>
        /// <param name="bioPs">Names of the built levels</param>
        internal static void LightLevels(IEnumerable<string> bioPs)
        {
            var failedLevels = new List<string>();
            foreach (var bioP in bioPs)
            {
                LightLevel(FindLevel(bioP) ?? throw new ArgumentException($"{bioP} is not an Extra Content level"), failedLevels);
            }
            StaticLightingBuild.LogFailedLevels(failedLevels);
        }

        private static void LightLevel(LitLevel level, List<string> failedLevels)
        {
            var bioPPath = Path.Combine(MilanPipelinesShared.OutputModPath, "CookedPCConsole", "Levels", level.BioP, $"{level.BioP}.pcc");
            if (StaticLightingConfig.BuildStaticLighting)
            {
                using var cache = MilanShared.GetMPCommonTieredPackageCache().ChainNewCache(debugName: $"EC lighting cache ({level.BioP})");
                level.Cache = cache;
                using var exportBioP = MEPackageHandler.OpenMEPackage(bioPPath, diskIOSyncLock: MilanShared.DiskIOSyncLock); // The export changes it, so it isn't the one we save
                var canImport = StaticLightingBuild.BakeLevel(level, exportBioP, failedLevels);
                level.Cache = null;
                if (!canImport)
                {
                    return;
                }
            }

            if (!StaticLightingCache.HasLevel(level.BioP))
            {
                var message = $"No cached {StaticLightingConfig.Lightmass} lighting for {level.BioP} ({StaticLightingCache.GetLevelFolder(level.BioP)}); it keeps its original lighting";
                if (StaticLightingConfig.UseCachedLighting)
                {
                    MilanLog.ErrorWithSummary(message, customPrefix: LOG_CATEGORY);
                }
                else
                {
                    MilanLog.Warning(message, customPrefix: LOG_CATEGORY);
                }
                return;
            }

            MilanLog.Information($"Importing {StaticLightingConfig.Lightmass} lighting into {level.BioP}", customPrefix: LOG_CATEGORY);
            using var bioPPackage = MEPackageHandler.OpenMEPackage(bioPPath, diskIOSyncLock: MilanShared.DiskIOSyncLock);
            StaticLightingBuild.ImportStaticLighting(level, bioPPackage, includeSublevels: true);
            if (bioPPackage.IsModified)
            {
                bioPPackage.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock); // The importer only saves the sublevels
            }
        }
    }
}
