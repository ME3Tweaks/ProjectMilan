using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Pathing;
using ProjectMilanCore;
using ProjectMilanCore.Config;
using ProjectMilanCore.Lighting;

namespace ProjectMilan.Pipelines.Levels
{
    public class LevelSpecificPipeline : LitLevel
    {
        /// <summary>
        /// If the result of this pipeline is an SP map
        /// </summary>
        public bool IsSP { get; set; }

        /// <summary>
        /// If level is marked for porting
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// If this level must not be forced on by <see cref="Settings.IMilanSettings.ProductionBuild"/> (prototypes, broken maps)
        /// </summary>
        public bool ExcludeFromProduction { get; set; }

        /// <summary>
        /// If this level should be ported this run: <see cref="Enabled"/>, or forced on by a production build
        /// </summary>
        public bool ShouldBuild => Enabled || (Program.Settings.ProductionBuild && !ExcludeFromProduction);

        /// <summary>
        /// Map-select-UI registration data for this level, or null if it should not appear as a selectable
        /// multiplayer map (e.g. MPLobby, prototypes). Only registered via <see cref="MapListConfigWriter"/>
        /// when <see cref="ShouldBuild"/> is also true, so a disabled level never shows up in-game.
        /// </summary>
        public MapListEntry MapListInfo { get; set; }

        /// <summary>
        /// Contains fixes specific for the level, or null if it has none and uses the generic port
        /// </summary>
        public LevelSpecificFixesBase SpecialFixes { get; set; }

        /// <summary>
        /// Map of filename -> loaded ME3 packages
        /// </summary>
        public Dictionary<string, IMEPackage> ME3Packages { get; } = new();

        /// <summary>
        /// Map of filename -> loaded LE3 packages
        /// </summary>
        public Dictionary<string, IMEPackage> LE3Packages { get; } = new();

        /// <summary>
        /// ME3 Persistent Package for level
        /// </summary>
        public IMEPackage ME3BioP { get; set; }

        /// <summary>
        /// LE3 Persistent Package for level
        /// </summary>
        public IMEPackage LE3BioP { get; set; }

        /// <summary>
        /// Where to place SP start location - for early debugging only
        /// </summary>

        public Point3D SPStartLocation { get; set; }

        /// <summary>
        /// Level output directory
        /// </summary>

        public string LevelOutputDir => Path.Combine(Program.Settings.OutputModPath, @"CookedPCConsole", @"Levels", BioP);

        /// <summary>
        /// List of ME3 Export Entries that do not work in LE3
        /// </summary>
        public List<ExportEntry> MaterialsNeedingDonors { get; } = new();

        /// <summary>
        /// If all shadowmaps on the level should be stripped. This is useful for things like donor testing as shadowmaps in dev appear to be broken.
        /// </summary>
        public bool StripShadowMaps { get; set; }

        /// <summary>
        /// List of level names to not include in a lighting bake. See <see cref="LevelSpecificFixesBase.IgnoredLightingLevels"/>.
        /// </summary>
        public override string[] IgnoredLightingLevels => SpecialFixes?.IgnoredLightingLevels;

        /// <inheritdoc/>
        public override bool KeepPortedLighting(ExportEntry component) => SpecialFixes?.KeepPortedLighting(component) ?? false;

        /// <inheritdoc/>
        public override bool BakeWithVertexLighting(string packageName, string componentPath, string meshPath) =>
            SpecialFixes?.BakeWithVertexLighting(packageName, componentPath, meshPath) ?? false;

        /// <inheritdoc/>
        public override void CorrectUDKExport(IMEPackage udk) => SpecialFixes?.CorrectUDKExport(this, udk);

        /// <summary>
        /// Gets the path that holds donors specific for this level
        /// </summary>
        /// <param name="pipeline"></param>
        /// <returns></returns>
        //public string GetDonorsPath()
        //{
        //    return Path.Combine(MilanShared.PipelineRoot, "Materials", "Build");
        //}

        //public string GetStagingTemporaryDonorPath()
        //{
        //    return Directory.CreateDirectory(Path.Combine(GetDonorsPath(), "Auto")).FullName;
        //}

        /// <summary>
        /// Removes all object references to release memory
        /// </summary>
        public void ClearReferences()
        {
            Cache?.Dispose();
            MaterialsNeedingDonors?.Clear();
            LE3Packages?.Clear();
            ME3Packages?.Clear();
            ME3BioP = null;
            LE3BioP = null;
        }
    }
}
