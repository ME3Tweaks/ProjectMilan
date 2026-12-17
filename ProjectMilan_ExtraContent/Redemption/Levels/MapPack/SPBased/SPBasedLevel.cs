using LegendaryExplorerCore.GameFilesystem;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Packages.CloningImportingAndRelinking;
using LegendaryExplorerCore.Unreal;
using LegendaryExplorerCore.Unreal.BinaryConverters;
using ProjectMilan;
using ProjectMilanCore;
using ProjectMilan_ExtraContent.Shared;

namespace ProjectMilan_ExtraContent.Redemption.Levels.MapPack.SPBased
{
    /// <summary>
    /// Base class for porting LE3 SP-based levels (like Mars)
    /// </summary>
    internal abstract class SPBasedLevel
    {
        /// <summary>
        /// Maps built by an LE3 SP-based pipeline
        /// </summary>
        private static readonly SPBasedLevel[] Levels =
        [
            new MPMars(),
            new MPSnct(),
            // Add more as we progress
        ];

        /// <summary>
        /// Finds the SPBasedLevel with the given name
        /// </summary>
        /// <param name="masterPackage"></param>
        /// <returns></returns>
        public static SPBasedLevel? Find(string masterPackage) => Levels.FirstOrDefault(x => x.MapName.Equals(masterPackage, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Map Master name
        /// </summary>
        public abstract string MapName { get; }

        /// <summary>
        /// Name of the original LE3 BioP. Data from this gets copied to the new MP Master
        /// </summary>
        public abstract string SourceBioP { get; }

        /// <summary>
        /// LE3 level package -> LMP package name, from the manifest's Sublevels list ("Source -> Name" entries rename)
        /// </summary>
        protected IReadOnlyDictionary<string, string> LevelMap { get; private set; } = new Dictionary<string, string>();

        protected string LogCategory => $"MILAN-ExtraContent-{MapName}";

        protected string OutputFolder => Path.Combine(MilanPipelinesShared.OutputModPath, "CookedPCConsole", "Levels", MapName);

        protected string GetLevelPath(string lmpName) => Path.Combine(OutputFolder, $"{lmpName}.pcc");

        /// <summary>
        /// Builds the level from the given Redemption manifest
        /// </summary>
        /// <param name="manifest"></param>
        public void Build(MapManifest manifest)
        {
            MilanLog.Information($"Building SP-based level {MapName} from {SourceBioP}", customPrefix: LogCategory);
            LevelMap = manifest.GetSublevelMappings().ToDictionary(x => x.Source, x => x.Name, StringComparer.OrdinalIgnoreCase);
            Directory.CreateDirectory(OutputFolder);
            MPMapPackBuild.TrackBuiltLevelFolder(OutputFolder);

            CopyLevels(manifest);
            var masterPath = MPMapPackBuild.BuildLevelMaster(manifest, OutputFolder, LevelMap.Values.ToList());
            PortSourceBioPObjects(masterPath);
            ApplyManifest(manifest, masterPath);
            PostBuild(manifest);

            // Add selector image
            MPMapPackBuild.CopyMapImage(manifest);
            // Register map for use
            MPMapPackBuild.RegisterMap(manifest);
        }

        /// <summary>
        /// Level specific changes, run after the levels are copied and the manifest applied
        /// </summary>
        protected virtual void PostBuild(MapManifest manifest) { }

        /// <summary>
        /// Copies each LE3 level under its LMP name with its SP Kismet removed and the manifest's level edits applied
        /// </summary>
        private void CopyLevels(MapManifest manifest)
        {
            ManifestLevelEdits.WarnUnmatched(manifest, LevelMap.Select(x => new SublevelMapping(x.Key, x.Value)), LogCategory);
            var loadedFiles = MELoadedFiles.GetFilesLoadedInGame(MEGame.LE3);
            foreach (var (source, lmpName) in LevelMap)
            {
                if (!loadedFiles.TryGetValue($"{source}.pcc", out var sourcePath))
                {
                    throw new FileNotFoundException($"{MapName}: LE3 level {source}.pcc not found");
                }

                MilanLog.Information($"  Copying {source} -> {lmpName}", customPrefix: LogCategory);
                var destPath = GetLevelPath(lmpName);
                File.Copy(sourcePath, destPath, true);
                ECNetIndexSources.Register(destPath, sourcePath);
                ExtraContentStorage.AddMissingAFCs(destPath, LogCategory);
                using (var package = MEPackageHandler.OpenMEPackage(destPath, diskIOSyncLock: MilanShared.DiskIOSyncLock))
                {
                    // Update self-naming export
                    RenameSelfPackage(package, source);
                    package.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
                }

                // Nuke Kismet and streaming
                MPMapPackBuild.StripSPLevel(destPath);
                ManifestLevelEdits.Apply(manifest, source, lmpName, destPath, LogCategory);
            }

            MilanShared.RefreshMilanFiles = true;
        }

        /// <summary>
        /// Renames the package's own Package export, if it has one, to its new file name
        /// </summary>
        private static void RenameSelfPackage(IMEPackage package, string originalName)
        {
            var self = package.FindExport(originalName, "Package"); // This might not work for things like BioD_ProMar_100. Need to figure that one out.
            if (self != null)
            {
                self.ObjectName = new NameReference(package.FileNameNoExtension);
            }
        }

        /// <summary>
        /// Copies the source BioP's exports that the original sublevels levels import into the new master
        /// </summary>
        private void PortSourceBioPObjects(string masterPath)
        {
            if (!MELoadedFiles.TryGetHighestMountedFile(MEGame.LE3, $"{SourceBioP}.pcc", out var sourceBioPPath))
            {
                throw new FileNotFoundException($"{MapName}: LE3 BioP {SourceBioP}.pcc not found");
            }

            using var sourceBioP = MEPackageHandler.OpenMEPackage(sourceBioPPath, diskIOSyncLock: MilanShared.DiskIOSyncLock);
            var needed = new Dictionary<string, ExportEntry>(StringComparer.OrdinalIgnoreCase);
            foreach (var lmpName in LevelMap.Values)
            {
                using var level = MEPackageHandler.UnsafePartialLoad(GetLevelPath(lmpName), _ => false);
                foreach (var import in level.Imports)
                {
                    // For each import
                    if (sourceBioP.FindExport(import.InstancedFullPath) is { } export && export.ClassName != "Package")
                    {
                        // Mark as needed
                        needed.TryAdd(export.InstancedFullPath, export);
                    }
                }
            }

            if (needed.Count == 0)
            {
                // Nothing needed to port
                return;
            }

            using var master = MEPackageHandler.OpenMEPackage(masterPath, diskIOSyncLock: MilanShared.DiskIOSyncLock);
            var referenced = new List<int>();
            foreach (var export in needed.Values.OrderBy(x => x.InstancedFullPath))
            {
                if (export.IsClass)
                {
                    MilanLog.Warning($"  {SourceBioP} class {export.InstancedFullPath} is imported by a sublevel - classes aren't ported by this step right now!", customPrefix: LogCategory);
                    continue;
                }

                if (master.FindExport(export.InstancedFullPath) is { } existing)
                {
                    referenced.Add(existing.UIndex); // Came over with an earlier one
                    continue;
                }

                EntryExporter.ExportExportToPackage(export, master, out var newEntry);
                MarkTopLevelForced(newEntry);
                referenced.Add(newEntry.UIndex);
            }

            // Keep them loaded for the sublevels
            var theWorld = master.FindExport("TheWorld");
            ObjectBinary.EditBinary<World>(theWorld, bin => bin.ExtraReferencedObjects = bin.ExtraReferencedObjects.Union(referenced).ToArray());
            master.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
            MilanLog.Information($"  Ported {referenced.Count} object(s) into new level master from {SourceBioP}", customPrefix: LogCategory);
        }

        /// <summary>
        /// Force top level packages to load forced export
        /// </summary>
        private static void MarkTopLevelForced(IEntry entry)
        {
            while (entry.Parent != null)
            {
                entry = entry.Parent;
            }

            if (entry is ExportEntry { ClassName: "Package" } topLevel)
            {
                topLevel.SetForcedExportFlag(true);
            }
        }

        /// <summary>
        /// Applies the Redemption manifest to the levels
        /// </summary>
        private void ApplyManifest(MapManifest manifest, string masterPath)
        {
            foreach (var sublevel in manifest.SublevelData)
            {
                var source = Path.GetFileNameWithoutExtension(sublevel.SourceFile);
                string destPath;
                if (source.Equals(SourceBioP, StringComparison.OrdinalIgnoreCase))
                {
                    destPath = masterPath;
                }
                else if (LevelMap.TryGetValue(source, out var lmpName))
                {
                    destPath = GetLevelPath(lmpName);
                }
                else
                {
                    // OT-made levels' pickups are in the master
                    if (sublevel.EnemySpawnPoints.Count + sublevel.ObjectiveSpawnPoints.Count > 0)
                    {
                        // NEED TO FIX THIS!!
                        MilanLog.Error($"  {sublevel.PackageName} ({source}) isn't in the level map - sublevel data will not be applied", customPrefix: LogCategory);
                    }
                    continue;
                }

                if (sublevel.EnemySpawnPoints.Count > 0)
                {
                    // Need to also have required reach specs!
                    MPMapPackBuild.ConvertEnemySpawnPoints(destPath, sublevel.EnemySpawnPoints);
                }

                if (sublevel.ObjectiveSpawnPoints.Count > 0)
                {
                    MPMapPackBuild.CreateObjectiveSpawnPoints(destPath, sublevel.ObjectiveSpawnPoints);
                }

                // Todo: Turret points, other types that got changed and/or moved
            }
        }
    }
}
