using LegendaryExplorerCore.Gammtek.Extensions;
using LegendaryExplorerCore.Misc;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal;
using ProjectMilan;
using ProjectMilan_ExtraContent.Shared;
using ProjectMilanCore;

namespace ProjectMilan_ExtraContent.Redemption.Levels.MapPack
{
    /// <summary>
    /// Build changes that only apply to the Armax Arsenal Arena maps
    /// </summary>
    internal static class Armax
    {
        // Matches ArmaxClock.uc
        private const string ClockTag = "ArmaxClock";

        // Clock emitters per Armax layout
        private const int ClockEmitterCount = 4;
        
        /// <summary>
        /// Armax maps all start with this prefix. DO NOT CHANGE
        /// </summary>
        private const string MapPrefix = "BioP_MPArmax";

        /// <summary>
        /// Shared level name, streamed in by other armax map so we don't have to dupe stuff
        /// </summary>
        internal const string SharedLevelName = "BioD_MPArmax_Shared";

        internal static bool IsArmaxMap(MapManifest manifest) => manifest.MasterPackage.StartsWith(MapPrefix, StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Builds the shared Armax level from scratch and adds in our custom functions for it
        /// </summary>
        internal static void BuildSharedLevel(string outputFolder, CaseInsensitiveDictionary<string> copiedFiles, string logCategory)
        {
            var fileName = $"{SharedLevelName}.pcc";
            if (copiedFiles.ContainsKey(fileName))
            {
                return; // Built for an earlier Armax map
            }

            var sharedFolder = Path.GetFullPath(Path.Combine(outputFolder, "..", "Shared"));
            Directory.CreateDirectory(sharedFolder);
            var levelPath = Path.Combine(sharedFolder, fileName);
            MilanLog.Information($"  Building shared Armax level {fileName}", customPrefix: logCategory);
            MEPackageHandler.CreateEmptyLevel(levelPath, MEGame.LE3);

            using var package = MEPackageHandler.OpenMEPackage(levelPath, diskIOSyncLock: MilanShared.DiskIOSyncLock);
            package.LECLTagData.ImportHintFiles.Add(MilanShared.MP_STARTUP_FILENAME); // ArmaxClock uses SFXGRIMP
            package.LECLTagData.IsPostLoadFile = false;

            using var cache = new PackageCache();
            var classText = File.ReadAllText(Path.Combine(SharedECPipelines.ECPipelineRoot, "Redemption", "Assets", "Classes", "Armax", "ArmaxClock.uc"));
            SharedECPipelines.CompileClass(package, classText, "ArmaxClock", cache);
            var clockClass = package.FindExport("ArmaxClock", "Class");
            if (clockClass == null)
            {
                MilanLog.Error($"  ArmaxClock failed to compile into {fileName}", customPrefix: logCategory);
                return;
            }

            var persistentLevel = package.GetLevel();
            var clock = new ExportEntry(package, persistentLevel, package.GetNextIndexedName("ArmaxClock")) { Class = clockClass };
            package.AddExport(clock);
            MilanLevelTools.RebuildPersistentLevelChildren(persistentLevel);

            package.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
            copiedFiles[fileName] = levelPath;
        }

        /// <summary>
        /// Tags the emitters on the Armax skybox prefab's Clocks link
        /// </summary>
        internal static void TagClockEmitters(string packagePath, string logCategory)
        {
            using var package = MEPackageHandler.OpenMEPackage(packagePath, diskIOSyncLock: MilanShared.DiskIOSyncLock);
            var emitters = new HashSet<ExportEntry>();
            foreach (var seq in package.Exports.Where(x => x.ClassName is "Sequence" or "SequenceReference" && x.InstancedFullPath.StartsWith("TheWorld.PersistentLevel.Main_Sequence", StringComparison.OrdinalIgnoreCase)))
            {
                var varLinks = seq.GetProperty<ArrayProperty<StructProperty>>("VariableLinks");
                if (varLinks == null)
                {
                    continue;
                }

                foreach (var link in varLinks)
                {
                    if (link.GetProp<StrProperty>("LinkDesc")?.Value != "Clocks")
                    {
                        continue;
                    }

                    var linkedVars = link.GetProp<ArrayProperty<ObjectProperty>>("LinkedVariables");
                    if (linkedVars == null)
                    {
                        continue;
                    }

                    foreach (var linkedVar in linkedVars)
                    {
                        if (!package.TryGetUExport(linkedVar.Value, out var seqVar))
                        {
                            continue;
                        }

                        var objValue = seqVar.GetProperty<ObjectProperty>("ObjValue");
                        if (objValue != null && package.TryGetUExport(objValue.Value, out var emitter) && emitter.ClassName == "Emitter")
                        {
                            emitters.Add(emitter);
                        }
                    }
                }
            }

            if (emitters.Count == 0)
            {
                return;
            }

            if (emitters.Count != ClockEmitterCount)
            {
                MilanLog.Warning($"  {Path.GetFileName(packagePath)} has {emitters.Count} Armax clock emitters, expected {ClockEmitterCount}", customPrefix: logCategory);
            }

            foreach (var emitter in emitters)
            {
                emitter.WriteProperty(new NameProperty(ClockTag, "Tag"));
            }

            MilanLog.Information($"  Tagged {emitters.Count} Armax clock emitters in {Path.GetFileName(packagePath)}", customPrefix: logCategory);
            package.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
        }
    }
}
