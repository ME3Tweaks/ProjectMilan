using LegendaryExplorerCore.GameFilesystem;
using LegendaryExplorerCore.Gammtek.Extensions;
using LegendaryExplorerCore.Kismet;
using LegendaryExplorerCore.Misc;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Packages.CloningImportingAndRelinking;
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
        // Tags match ArmaxController.uc
        private const string ClockTag = "ArmaxClock";
        private const string ScoreBoardTag = "ArmaxScoreBoard";
        private const string FireworksTag = "ArmaxFireworks";
        private const string KillStreakSignTag = "ArmaxKillStreakSign";
        private const string KillStreakMaxTag = "ArmaxKillStreakMax";
        private const string KillStreakCounterTag = "ArmaxKillStreakCounter";

        // Skybox victory fireworks
        private const string FireworksTemplate = "Fireworks_winning_01";

        // Prefixes for Wwise events for each map
        private const string AmbientPlayPrefix = "Play_amb_citsim_layout";
        private const string AmbientStopPrefix = "Stop_amb_citsim_layout";

        // Simulator Ammo Crate class
        private const string AmmoCrateClassPath = "SFXGameContentDLC_EXP_Pack003.SFXAmmoContainer_Simulator";

        // LE3 Enemy spawn/death effects
        private const string EnemyEffectsDonor = "BioD_CitSim_GthA.pcc";
        private static readonly string[] EnemyEffects =
        [
            "BioVFX_Exp3_CitSim.VCFX.Spawn_Enemy_VCFX",
            "BioVFX_Exp3_CitSim.VCFX.Spawn_Enemy_Big_VCFX",
            "BioVFX_Exp3_CitSim.VCFX.Destroy_Enemy_VCFX",
        ];

        // Skybox prefab link names
        private const string ClockLinkDesc = "Clocks";
        private const string ScoreBoardLinkDesc = "ScoreBoards";
        private const string KillStreakSignLinkDesc = "KillStreakSign";
        private const string KillStreakMaxLinkDesc = "MaxSign";
        private const string KillStreakCounterLinkDesc = "Counter";
        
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
            package.LECLTagData.ImportHintFiles.Add(MilanShared.MP_STARTUP_FILENAME); // ArmaxController uses SFXGRIMP
            package.LECLTagData.IsPostLoadFile = false;

            using var cache = new PackageCache();
            // Must be done before compile as these are referenced by defaults
            PortAssets(package, cache, EnemyEffectsDonor, EnemyEffects, "RvrClientEffect", logCategory);
            PortAssets(package, cache, CitSimLoader, CrowdSounds, "WwiseEvent", logCategory);
            // Stop event only exists in the sound level
            PortAssets(package, cache, SoundLevelSource, [CrowdStop], "WwiseEvent", logCategory);
            PortAssets(package, cache, SoundLevelSource, ArenaMusic, "WwiseEvent", logCategory);
            PortAssets(package, cache, CitSimLoader, ScoreDroneTemplate, "ParticleSystem", logCategory);
            PortAssets(package, cache, CitSimLoader, ScoreDroneMaterials, "MaterialInstanceConstant", logCategory);
            foreach (var portedAudio in package.Exports.Where(x => x.ClassName is "WwiseBank" or "WwiseStream"))
            {
                MilanLog.Warning($"  {portedAudio.InstancedFullPath} was ported into {fileName} instead of imported!!", customPrefix: logCategory);
            }

            var classText = File.ReadAllText(Path.Combine(SharedECPipelines.ECPipelineRoot, "Redemption", "Assets", "Classes", "Armax", "ArmaxController.uc"));
            SharedECPipelines.CompileClass(package, classText, "ArmaxController", cache);
            var controllerClass = package.FindExport("ArmaxController", "Class");
            if (controllerClass == null)
            {
                MilanLog.Error($"  ArmaxController failed to compile into {fileName}", customPrefix: logCategory);
                return;
            }

            if (soundLevelFileName != null)
            {
                // Added after the compile as the EC FileLib can't load it
                package.LECLTagData.ImportHintFiles.Insert(0, soundLevelFileName);
            }

            var persistentLevel = package.GetLevel();
            var controller = new ExportEntry(package, persistentLevel, package.GetNextIndexedName("ArmaxController")) { Class = controllerClass };
            package.AddExport(controller);
            MilanLevelTools.RebuildPersistentLevelChildren(persistentLevel);

            package.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
            copiedFiles[fileName] = levelPath;
        /// <summary>
        /// Moves the shared level to the end of the master's streaming list. Order matters cause
        /// the shared level uses imports for that the level layouts contain
        /// </summary>
        internal static void MoveSharedLevelLast(IMEPackage mapPackage, string logCategory)
        {
            var bwi = mapPackage.GetBioWorldInfo();
            var streamingLevels = bwi.GetProperty<ArrayProperty<ObjectProperty>>("StreamingLevels");
            var sharedLevel = streamingLevels?.FirstOrDefault(x => x.ResolveToEntry(mapPackage) is ExportEntry streamingKismet && streamingKismet.GetProperty<NameProperty>("PackageName")?.Value.Instanced == SharedLevelName);
            if (sharedLevel == null)
            {
                MilanLog.Error($"  {SharedLevelName} is not in the streaming levels of {mapPackage.FileNameNoExtension}", customPrefix: logCategory);
                return;
            }

            streamingLevels.Remove(sharedLevel);
            streamingLevels.Add(sharedLevel);
            bwi.WriteProperty(streamingLevels);
        }
        }

        /// <summary>
        /// Ports assets from a donor file
        /// </summary>
        private static void PortAssets(IMEPackage package, PackageCache cache, string donorFile, string[] assetPaths, string className, string logCategory)
        {
            var donorPath = MELoadedFiles.GetFilesLoadedInGame(MEGame.LE3)[donorFile];
            using var donor = MEPackageHandler.OpenMEPackage(donorPath);
            foreach (var assetPath in assetPaths)
            {
                var source = donor.FindExport(assetPath, className);
                if (source == null)
            {
                    MilanLog.Error($"  {assetPath} not found in {donorFile}", customPrefix: logCategory);
                    continue;
                }
                var issues = EntryExporter.ExportExportToPackage(source, package, out _, cache);
                foreach (var issue in issues)
                {
                    MilanLog.Warning($"  Porting {assetPath}: {issue.Message}", customPrefix: logCategory);
                }
            }
        }

        /// <summary>
        /// Prepares the sublevel based on the Kismet. We tag the actors it touched because we don't want the spagetti that is the original kismet.
        /// </summary>
        internal static void PrepareSublevel(string packagePath, string logCategory)
        {
            using var package = MEPackageHandler.OpenMEPackage(packagePath, diskIOSyncLock: MilanShared.DiskIOSyncLock);
            var changed = TagLinkActors(package, ClockLinkDesc, ClockTag, "Emitter", 4, logCategory)
                          | TagLinkActors(package, ScoreBoardLinkDesc, ScoreBoardTag, "Emitter", 4, logCategory)
                          | TagLinkActors(package, KillStreakSignLinkDesc, KillStreakSignTag, "InterpActor", 4, logCategory)
                          | TagLinkActors(package, KillStreakMaxLinkDesc, KillStreakMaxTag, "InterpActor", 4, logCategory)
                          | TagLinkActors(package, KillStreakCounterLinkDesc, KillStreakCounterTag, "Emitter", 8, logCategory)
                          | TagFireworksEmitters(package, logCategory)
                          | AddLayoutAmbientVolumes(package, logCategory)
                          | FixAmmoCrateReplication(package, logCategory);
            if (changed)
            {
                package.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
            }
        }

        /// <summary>
        /// Recompiles the layout's ammo crate class so clients can see/not see ammo crates at the correct state
        /// </summary>
        /// <returns>True if the class was recompiled</returns>
        private static bool FixAmmoCrateReplication(IMEPackage package, string logCategory)
        {
            var crateClass = package.FindExport(AmmoCrateClassPath, "Class");
            if (crateClass == null)
            {
                return false;
            }

            using var cache = new PackageCache();
            SharedECPipelines.CompileClassOn(crateClass, null, cache, EExtraContent.Redemption, "Armax");
            MilanLog.Information($"  Recompiled {crateClass.ObjectName} in {Path.GetFileName(package.FilePath)}", customPrefix: logCategory);
            return true;
        }

        /// <summary>
        /// Converts kismet ambience controls to a WwiseVolume that is the same as the streaming brush
        /// </summary>
        /// <returns>True if any were added</returns>
        private static bool AddLayoutAmbientVolumes(IMEPackage package, string logCategory)
        {
            var packageName = Path.GetFileName(package.FilePath);
            var count = 0;
            // Look through all touch events...
            foreach (var touch in package.Exports.Where(x => x.ClassName == "SFXSeqEvt_Touch" && x.InstancedFullPath.StartsWith("TheWorld.PersistentLevel.Main_Sequence", StringComparison.OrdinalIgnoreCase)).ToList())
            {
                // Is the trigger a bio trigger volume?
                if (touch.GetProperty<ObjectProperty>("Originator")?.ResolveToEntry(package) is not ExportEntry trigger || trigger.ClassName != "BioTriggerVolume")
                {
                    // No, skip it
                    continue;
                }

                IEntry? playEvent = null;
                IEntry? stopEvent = null;
                foreach (var link in KismetHelper.GetOutputLinksOfNode(touch).SelectMany(x => x))
                {
                    // Is it a WwisePostEvent?
                    if (link.LinkedOp is not ExportEntry postEvent || postEvent.ClassName != "SeqAct_WwisePostEvent")
                    {
                        continue;
                    }

                    // Does it have a WwiseEvent?
                    var wwiseEvent = postEvent.GetProperty<ObjectProperty>("WwiseObject")?.ResolveToEntry(package);
                    if (wwiseEvent == null)
                    {
                        continue;
                    }

                    // Does it start with the prefix?
                    if (wwiseEvent.ObjectName.Name.StartsWith(AmbientPlayPrefix, StringComparison.OrdinalIgnoreCase))
                    {
                        // Yes, start
                        playEvent = wwiseEvent;
                    }
                    else if (wwiseEvent.ObjectName.Name.StartsWith(AmbientStopPrefix, StringComparison.OrdinalIgnoreCase))
                    {
                        // Yes, stop
                        stopEvent = wwiseEvent;
                    }
                }

                if (playEvent == null || stopEvent == null)
                {
                    // We don't have a start and stop. Not what we care about
                    continue;
                }

                // Generate a WwiseVolume for this pair
                var volume = CreateAudioVolumeFromTrigger(trigger);
                volume.WriteProperty(new ArrayProperty<StructProperty>(
                    [
                        new StructProperty("WwiseEventPair", new PropertyCollection
                        {
                            new ObjectProperty(playEvent, "Play"),
                            new ObjectProperty(stopEvent, "Stop"),
                        })
                    ],
                "WwiseEventArray"));
                package.AddToLevelActorsIfNotThere(volume);
                count++;
                MilanLog.Information($"  Audio volume {volume.ObjectName.Instanced} from {trigger.ObjectName.Instanced} playing {playEvent.ObjectName}", customPrefix: logCategory);
            }

            if (count == 0)
            {
                return false;
            }

            MilanLog.Information($"  Added Armax ambience volume to {packageName}", customPrefix: logCategory);
            return true;
        }

        /// <summary>
        /// Clones a trigger volume as a WwiseAudioVolume, keeping its brush and location
        /// </summary>
        private static ExportEntry CreateAudioVolumeFromTrigger(ExportEntry trigger)
        {
            var package = trigger.FileRef;
            var wwiseVolumeClass = package.GetEntryOrAddImport("WwiseAudio.WwiseAudioVolume", "Class", "WwiseAudio");
            var wwiseVolumeDefault = package.GetEntryOrAddImport("WwiseAudio.Default__WwiseAudioVolume", "WwiseAudioVolume", "WwiseAudio");
            var wwiseBrushDefault = package.GetEntryOrAddImport("WwiseAudio.Default__WwiseAudioVolume.BrushComponent0", "BrushComponent", "WwiseAudio");

            var volume = EntryCloner.CloneTree(trigger);
            volume.Class = wwiseVolumeClass;
            volume.Archetype = wwiseVolumeDefault;
            volume.ObjectName = package.GetNextIndexedName("WwiseAudioVolume");

            // Brush is shared with the trigger
            if (volume.GetProperty<ObjectProperty>("BrushComponent")?.ResolveToEntry(package) is ExportEntry brushComponent)
            {
                brushComponent.Archetype = wwiseBrushDefault;
            }

            var tag = trigger.GetProperty<NameProperty>("Tag")?.Value.Instanced ?? trigger.ObjectName.Instanced;
            volume.WriteProperty(new NameProperty($"WAV_{tag}", "Tag"));
            return volume;
        }

        /// <summary>
        /// Tags placed emitters using the victory fireworks template
        /// </summary>
        /// <returns>True if any were tagged</returns>
        private static bool TagFireworksEmitters(IMEPackage package, string logCategory)
        {
            var count = 0;
            foreach (var emitter in package.Exports.Where(x => x.ClassName == "Emitter" && x.InstancedFullPath.StartsWith("TheWorld.", StringComparison.OrdinalIgnoreCase)))
            {
                // Does emitter have a PSC?
                if (emitter.GetProperty<ObjectProperty>("ParticleSystemComponent")?.ResolveToEntry(package) is not ExportEntry psc)
                {
                    continue;
                }

                // Is it's template the fireworks?
                var template = psc.GetProperty<ObjectProperty>("Template") ?? (psc.Archetype as ExportEntry)?.GetProperty<ObjectProperty>("Template");
                if (template?.ResolveToEntry(package)?.ObjectName.Name != FireworksTemplate)
                {
                    continue;
                }

                // Tag it
                emitter.WriteProperty(new NameProperty(FireworksTag, "Tag"));
                count++;
            }

            if (count == 0)
            {
                return false;
            }

            MilanLog.Information($"  Tagged {count} Armax fireworks emitters in {Path.GetFileName(package.FilePath)}", customPrefix: logCategory);
            return true;
        }

        /// <summary>
        /// Tags the actors of one class on one of the skybox prefab's variable links
        /// </summary>
        /// <returns>True if any were tagged</returns>
        private static bool TagLinkActors(IMEPackage package, string linkDesc, string tag, string actorClass, int expectedCount, string logCategory)
        {
            var packageName = Path.GetFileName(package.FilePath);
            var actors = new HashSet<ExportEntry>();
            foreach (var seq in package.Exports.Where(x => x.ClassName is "Sequence" or "SequenceReference" && x.InstancedFullPath.StartsWith("TheWorld.PersistentLevel.Main_Sequence", StringComparison.OrdinalIgnoreCase)))
            {
                var varLinks = seq.GetProperty<ArrayProperty<StructProperty>>("VariableLinks");
                if (varLinks == null)
                {
                    continue;
                }

                foreach (var link in varLinks)
                {
                    if (link.GetProp<StrProperty>("LinkDesc")?.Value != linkDesc)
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
                        if (objValue != null && package.TryGetUExport(objValue.Value, out var actor) && actor.ClassName == actorClass)
                        {
                            actors.Add(actor);
                        }
                    }
                }
            }

            if (actors.Count == 0)
            {
                return false;
            }

            if (actors.Count != expectedCount)
            {
                MilanLog.Warning($"  {packageName} has {actors.Count} Armax {linkDesc} actors, expected {expectedCount}", customPrefix: logCategory);
            }

            foreach (var actor in actors)
            {
                actor.WriteProperty(new NameProperty(tag, "Tag"));
            }

            MilanLog.Information($"  Tagged {actors.Count} Armax {linkDesc} actors in {packageName}", customPrefix: logCategory);
            return true;
        }
    }
}
