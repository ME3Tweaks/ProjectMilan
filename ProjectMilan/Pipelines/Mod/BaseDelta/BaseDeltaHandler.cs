using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.Json;
using JDiffCS;
using LegendaryExplorerCore.GameFilesystem;
using LegendaryExplorerCore.Helpers;
using LegendaryExplorerCore.Misc;
using LegendaryExplorerCore.Misc.ME3Tweaks;
using LegendaryExplorerCore.Packages;
using ME3TweaksCore.Helpers;
using ProjectMilan.Pipelines.Scaleform;
using ProjectMilan.Utility;
using ProjectMilanCore;

namespace ProjectMilan.Pipelines.Mod.BaseDelta
{
    public static class BaseDeltaHandler
    {
        /// <summary>
        /// Whether package-based targets (SFXGame, etc.) should save uncompressed before diffing/caching.
        /// Uncompressed keeps the vanilla/patched byte layout aligned so JDiff produces small, meaningful
        /// diffs; compressed keeps disk/memory smaller but the diff may be much larger. Untested tradeoff -
        /// flip this to compare once the rest of the system works.
        /// </summary>
        internal const bool UseCompressedPackages = false;

        private const double MANIFEST_VERSION = 0.2;
        private const string MANIFEST_FILENAME = "manifest.json";

        /// <summary>
        /// Subfolder (sibling of the mod's output DLC folder) that the manifest and .jsf patches ship in.
        /// Unlike Checkpoint.DeltaFolder (a dev-only cache), this is real mod content - a modder can edit
        /// the .jsf files here directly to test tweaks without touching the checkpoint.
        /// </summary>
        internal static string MilanDeltaFolder => Path.Combine(Program.Settings.OutputModPath, "..", "MilanDelta");

        /// <summary>
        /// List of patch classes we are using for transformating.
        /// </summary>
        private static readonly IBasePatchClass[] targets = [
            new ScriptPackagePatchTarget("Engine", "Restores client cheat-manager creation and debug messages via PlayerController.IsFinalReleaseBuild"),
            new ScriptPackagePatchTarget("Startup", "Scaleform UI replacements", preBuild: () => ScaleformBuilder.Build("Startup")),
            new ScriptPackagePatchTarget("SFXGame", "SFXGame.pcc class overrides and Scaleform UI replacements", preBuild: () => ScaleformBuilder.Build("SFXGame"), postCompile: package =>
            {
                CheatProfileRegistry.Apply(package);
                SplashStartSoundRouting.Apply(package);
                using var vanilla = MEPackageHandler.OpenMEPackage(GetVanillaCookedFilePath("SFXGame.pcc"));
                PhotoModeRuntimeMetadata.Apply(package, vanilla);
            }),
            new ScriptPackagePatchTarget("SFXOnlineFoundation", "Patches native MPEnemyInfo structs"),
            new PropertyUpdatePatchTarget("SFXGUI_Fonts", "Adds the ME3 MP4 U+2623 hazard glyph to both GUI fonts", preBuild: () => FontPatchBuilder.Build("SFXGUI_Fonts", "GUI_SF_Fonts")),
            new PropertyUpdatePatchTarget("SFXGUI_FontsJPN", "Adds the ME3 MP4 U+2623 hazard glyph to both Japanese GUI fonts", preBuild: () => FontPatchBuilder.Build("SFXGUI_FontsJPN", "GUI_SF_FontsJPN")),
            new CoalescedPatchTarget(),
            .. TLKPatchTarget.CreateAll(), // One per localization (BIOGame_INT.tlk, BIOGame_FRA.tlk, ...)
            new GuidCachePatchTarget() // Built in WriteMilanDeltaOutput
        ];

        /// <summary>
        /// Loads the path of a vanilla file in the LE3 CookedPCConsole folder. Prefers the game backup so
        /// we don't diff against a modded file. Eventually this should hash check.
        /// </summary>
        internal static string GetVanillaCookedFilePath(string gameFile)
        {
            return Path.Combine(GetVanillaPath(), gameFile);
        }
        
        /// <summary>
        /// Returns the directory that we can source files from - preferably backup, falling back to LE3 
        /// </summary>
        /// <returns></returns>
        internal static string GetVanillaPath()
        {
            return LE3Directory.GetCookedPCPath(rootPathOverride: GetVanillaGameRoot());
        }

        /// <summary>
        /// Game root to source vanilla files from - backup if present, else the LE3 install
        /// </summary>
        internal static string GetVanillaGameRoot()
        {
            var backupPath = ME3TweaksBackups.GetGameBackupPath(MEGame.LE3);
            if (backupPath != null && Directory.Exists(backupPath))
            {
                return backupPath;
            }
            return LE3Directory.DefaultGamePath;
        }

        private static bool restoringFromCheckpoint;
        private static bool writeDebugDelta;

        private sealed class DeltaRecord
        {
            public string GameFile;
            public string Comment;
            public byte[] JsfBytes;
            public long SourceSize;
            public string SourceHash;
            public long DestSize;
            public string DestHash;
            public string? DeltaFormat;
        }

        private static readonly List<DeltaRecord> deltaRecords = new();

        /// <summary>
        /// Root packages (name -> guid) that the package targets added or re-guided relative to vanilla, for
        /// <see cref="GuidCachePatchTarget"/> to add to the GuidCache. Filled as each package target records its delta.
        /// </summary>
        internal static readonly Dictionary<string, Guid> GuidCacheAdditions = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Prepares for a fresh (non-restored) build: registers this class as the source of patched
        /// vanilla LE3 files, then forces the global package cache to build now (so a compile failure
        /// surfaces immediately, before the rest of the pipeline runs), then builds any non-package
        /// targets (which have no cache/order dependency, so they're just built directly).
        /// </summary>
        /// <param name="creatingCheckpoint">
        /// True if a checkpoint is being created this run. In DEBUG builds, each target's transformed
        /// bytes are also written to <see cref="Checkpoint.DebugDeltaFolder"/> as they're built, for
        /// manual inspection (e.g. in PackageEditor).
        /// </param>
        internal static void PrepareForFreshBuild(bool creatingCheckpoint)
        {
            restoringFromCheckpoint = false;
            writeDebugDelta = creatingCheckpoint;
            deltaRecords.Clear();
            GuidCacheAdditions.Clear();
            BaseDeltaNetIndexing.PatchedScans.Clear();
            BaseDeltaVTables.ChangedClasses.Clear();
            RegisterProviderAndBuildCache();
            BuildNonCacheTargets();
        }

        /// <summary>
        /// Same as <see cref="PrepareForFreshBuild"/>, but reconstructs .pcc targets from their
        /// checkpointed .jsf patch instead of rebuilding them from source.
        /// </summary>
        internal static void PrepareForCheckpointRestore()
        {
            restoringFromCheckpoint = true;
            writeDebugDelta = false;
            deltaRecords.Clear();
            GuidCacheAdditions.Clear();
            BaseDeltaNetIndexing.PatchedScans.Clear();
            BaseDeltaVTables.ChangedClasses.Clear();
            RegisterProviderAndBuildCache();
            BuildNonCacheTargets();
        }

        private static void RegisterProviderAndBuildCache()
        {
            MilanLog.Information("Preparing BaseDelta patch targets...");
            MilanShared.LE3PatchedPackageProvider = ResolvePatchedPackage;
            // Force the cache to build now (rather than lazily, whenever something first asks for an
            // LE3 package) so BaseDelta targets are ready before anything downstream might need them.
            MilanShared.GetLE3GlobalPackages();

            // Every patched package is built now, so the vtable changes they make are known.
            BaseDeltaVTables.CheckUnpatchedPackages(targets.Where(IsCacheTarget).Select(x => x.GameFile));
        }

        /// <summary>
        /// Called by MilanShared while it builds the LE3 global package cache, once per vanilla "safe to
        /// import from" filename, in that enumeration's own order. This is what lets a patch target
        /// correctly resolve donors from an earlier, already-patched target as the cache builds itself,
        /// instead of every target seeing vanilla until an after-the-fact overwrite. Returns null for
        /// anything that isn't one of our .pcc targets, so the caller falls back to loading vanilla.
        /// </summary>
        private static IMEPackage ResolvePatchedPackage(string gameFile)
        {
            var target = FindTarget(gameFile);
            if (target == null || !IsCacheTarget(target))
                return null;

            var data = restoringFromCheckpoint ? RestoreFromDelta(target) : BuildAndRecordDelta(target);
            if (data == null)
            {
                return null;
            }

            var package = MEPackageHandler.OpenMEPackageFromStream(new MemoryStream(data), target.GameFile);
            if (restoringFromCheckpoint)
            {
                // A restored target was compiled with its global function overrides when the checkpoint was made
                GlobalFunctionOverrides.RecordAppliedClasses(package);
            }
            return package;
        }

        /// <summary>
        /// Targets that aren't in the LE3 global package cache (Coalesced.bin, GuidCache.pcc, ...) have no
        /// build-order dependency on it - just build/restore them directly once the cache above is settled.
        /// Their output only ever ships as a delta in MilanDelta; nothing downstream reads the patched bytes.
        /// </summary>
        private static void BuildNonCacheTargets()
        {
            foreach (var target in targets)
            {
                if (IsCacheTarget(target))
                    continue; // handled via the cache-build hook in ResolvePatchedPackage
                if (target is GuidCachePatchTarget)
                {
                    continue; // Built last, in WriteMilanDeltaOutput
                }

                if (restoringFromCheckpoint)
                    RestoreFromDelta(target);
                else
                    BuildAndRecordDelta(target);
            }
        }

        /// <summary>
        /// BasePostMPCommonDelta is basegame package patches built after MPCommon (BaseDelta is for startup packages before MPCommon)
        /// </summary>
        internal static string BasePostMPCommonDeltaFolder => Path.Combine(MilanShared.PipelineRoot, @"Mod", @"BasePostMPCommonDelta");

        /// <summary>
        /// Builds every BasePostMPCommonDeltaFolder target from source and records its delta
        /// </summary>
        internal static void BuildBasePostMPCommonDeltaTargets()
        {
            var packageNames = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            if (Directory.Exists(BasePostMPCommonDeltaFolder))
            {
                foreach (var folder in Directory.GetDirectories(BasePostMPCommonDeltaFolder))
                {
                    packageNames.Add(Path.GetFileName(folder));
                }
            }

            // Every shipped package holding a globally overridden class is patched, with or without a folder of its own
            foreach (var (file, classPaths) in GetShippedPackageClasses())
            {
                if (FindTarget(file) == null && classPaths.Any(GlobalFunctionOverrides.HasClass) && packageNames.Add(Path.GetFileNameWithoutExtension(file)))
                {
                    MilanLog.Information($"{file} holds a class with global function overrides, adding to BasePostMPCommonDelta");
                }
            }

            var postMPCommonTargets = new List<ScriptPackagePatchTarget>();
            foreach (var packageName in packageNames)
            {
                var gameFile = $"{packageName}.pcc";
                if (FindTarget(gameFile) != null)
                {
                    // We shouldn't have this already!!
                    MilanLog.Fatal($"{gameFile} is a BaseDelta target, so it can't also be a BasePostMPCommonDelta target - this is a fatal error.");
                    Environment.Exit(1);
                }
                if (!LMPShippedPackages.Files.Contains(gameFile, StringComparer.OrdinalIgnoreCase))
                {
                    // Definitely not a spelling error
                    MilanLog.Fatal($"BasePostMPCommonDelta has a folder for {gameFile}, but not marked as shipped - this is a fatal error.");
                    Environment.Exit(1);
                }
                if (MilanShared.GetLE3GlobalCache().GetCachedPackage(gameFile, false) != null)
                {
                    // Earlier stages already imported from the vanilla copy
                    MilanLog.Fatal($"{gameFile} is already in the LE3 global package cache - this is a fatal error.");
                    Environment.Exit(1);
                }

                var vanillaPath = GetHighestMountedFiles()[gameFile];
                postMPCommonTargets.Add(new ScriptPackagePatchTarget(packageName, $"{packageName}.pcc BasePostMPCommonDelta script changes", postCompile: package =>
                {
                    // Frame loops
                    AnimLoopFrameFixes.Apply(package);
                    if (packageName.Equals(BruteRoarPanning.PackageName, StringComparison.OrdinalIgnoreCase))
                    {
                        // Brute roar panning
                        BruteRoarPanning.Apply(package);
                    }
                }, baseDeltaRoot: BasePostMPCommonDeltaFolder, vanillaPath: () => vanillaPath));
            }

            foreach (var target in postMPCommonTargets)
            {
                if (BuildAndRecordDelta(target) == null)
                {
                    MilanLog.Fatal($"Failed to build BasePostMPCommonDelta target {target.GameFile} - this is a fatal error.");
                    Environment.Exit(1);
                }
            }

            CheckBasePostMPCommonClassesAreUnique(postMPCommonTargets);
        }

        /// <summary>
        /// TEMP - Checks all modified classes in postMPCommon aren't shipped in other, non-patched files, or we would
        /// have memory consistency issues
        /// </summary>
        private static void CheckBasePostMPCommonClassesAreUnique(List<ScriptPackagePatchTarget> postMPCommonTargets)
        {
            var edited = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            // Build list of modified classes mapped to the files that modify them. A class may be patched in several files
            // as long as every shipped file containing it is patched
            foreach (var target in postMPCommonTargets)
            {
                foreach (var classPath in target.EditedClasses)
                {
                    if (!edited.TryGetValue(classPath, out var owners))
                    {
                        owners = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        edited[classPath] = owners;
                    }
                    owners.Add(target.GameFile);
                }
            }

            var problems = new List<string>();
            // For every package we copy from LE3 -> LMP...
            foreach (var (file, classPaths) in GetShippedPackageClasses())
            {
                foreach (var classPath in classPaths)
                {
                    if (edited.TryGetValue(classPath, out var owners) && !owners.Contains(file))
                    {
                        if (GlobalFunctionOverrides.HasClass(classPath) && FindTarget(file) is ScriptPackagePatchTarget)
                        {
                            continue; // BaseDelta targets compile global function overrides too
                        }

                        // Edited in one file but not another - we need to change how this pipeline works later to account for this
                        problems.Add($"{classPath} is edited in {string.Join(", ", owners)} but is also in {file}");
                    }
                }
            }

            if (problems.Count > 0)
            {
                foreach (var problem in problems)
                {
                    MilanLog.Error(problem);
                }
                MilanLog.Fatal($"{problems.Count} classes BasePostMPCommonDelta edits are also in other LE3 packages Milan ships - this is a fatal error.");
                Environment.Exit(1);
            }
        }

        private static List<(string File, List<string> ClassPaths)>? shippedPackageClasses;

        /// <summary>
        /// The class paths in each package Milan copies from LE3 to LMP, read from the highest mounted vanilla copy
        /// </summary>
        private static List<(string File, List<string> ClassPaths)> GetShippedPackageClasses()
        {
            if (shippedPackageClasses == null)
            {
                var result = new List<(string File, List<string> ClassPaths)>();
                foreach (var file in LMPShippedPackages.Files)
                {
                    if (!GetHighestMountedFiles().TryGetValue(file, out var path))
                    {
                        continue; // Localized fallbacks have no script
                    }

                    using var package = MEPackageHandler.UnsafePartialLoad(path, x => x.IsClass);
                    result.Add((file, package.Exports.Where(x => x.IsClass).Select(x => x.InstancedFullPath).ToList()));
                }
                shippedPackageClasses = result;
            }
            return shippedPackageClasses;
        }

        private static CaseInsensitiveDictionary<string>? highestMountedFiles;

        /// <summary>
        /// Gets highest mounted file in LE3, preferring backup copy if available
        /// </summary>
        private static CaseInsensitiveDictionary<string> GetHighestMountedFiles()
        {
            if (highestMountedFiles == null)
            {
                highestMountedFiles = MELoadedFiles.GetFilesLoadedInGame(MEGame.LE3, forceReload: true, gameRootOverride: GetVanillaGameRoot(), includeModDLC: false);
            }
            return highestMountedFiles;
        }

        private static IBasePatchClass FindTarget(string gameFile)
        {
            var name = Path.GetFileName(gameFile);
            foreach (var target in targets)
            {
                if (target.GameFile.CaseInsensitiveEquals(name))
                    return target;
            }
            return null;
        }

        /// <summary>
        /// If the target is a vanilla package in the LE3 global package cache, which later stages import
        /// from, so it has to be patched as the cache builds. Other targets are standalone.
        /// </summary>
        private static bool IsCacheTarget(IBasePatchClass target) => target is ScriptPackagePatchTarget;

        /// <summary>
        /// Builds a target fresh from source, diffs vanilla against the result, and records the delta
        /// (for the MilanDelta manifest, written at the end of the run). Also mirrors the .jsf into
        /// Checkpoint.DeltaFolder if a checkpoint folder is configured, for faster future restores.
        /// </summary>
        private static byte[] BuildAndRecordDelta(IBasePatchClass target)
        {
            MilanLog.Information($"Building patches for {target.GameFile}");
            byte[] vanilla, patched;
            try
            {
                vanilla = target.GetVanillaBytes();
                patched = target.BuildPatchTarget();
            }
            catch (Exception ex)
            {
                MilanLog.Error($"Failed to build patch target '{target.GameFile}': {ex}");
                return null;
            }

#if DEBUG
            if (writeDebugDelta && !string.IsNullOrWhiteSpace(Program.Settings.CheckpointFolder))
            {
                WriteDebugDelta(target.GameFile, target.RestoreFileBytes(patched));
            }
#endif

            var jsf = ComputeDelta(target.GameFile, vanilla, patched);
            RecordDelta(target, vanilla, patched, jsf);

            if (!string.IsNullOrWhiteSpace(Program.Settings.CheckpointFolder))
            {
                Directory.CreateDirectory(Checkpoint.DeltaFolder);
                File.WriteAllBytes(Path.Combine(Checkpoint.DeltaFolder, GetDeltaFileName(target)), jsf);
            }

            return target.RestoreFileBytes(patched);
        }

        private static string GetDeltaFileName(IBasePatchClass target) =>
            target.GameFile + (target.DeltaFormat == null ? "" : "." + target.DeltaFormat) + ".jsf";

#if DEBUG
        /// <summary>
        /// Writes the raw transformed bytes for a target to Checkpoint.DebugDeltaFolder as it's built,
        /// so it can be manually inspected (e.g. in PackageEditor). DEBUG-only; not part of the
        /// checkpoint's real contract - nothing restores from this folder.
        /// </summary>
        private static void WriteDebugDelta(string gameFile, byte[] patched)
        {
            Directory.CreateDirectory(Checkpoint.DebugDeltaFolder);
            File.WriteAllBytes(Path.Combine(Checkpoint.DebugDeltaFolder, gameFile), patched);
            MilanLog.Information($"Wrote debug copy of {gameFile} to {Checkpoint.DebugDeltaFolder}");
        }
#endif

        /// <summary>
        /// Reconstructs a target's bytes from its checkpointed .jsf patch via JPatch, instead of
        /// rebuilding it from source, and records the delta (reusing the existing .jsf as-is - the
        /// checkpoint is always the source of truth for restore; MilanDelta's copy is a modder's
        /// editable playground, never read back). Falls back to a fresh build if no checkpointed
        /// patch is found.
        /// </summary>
        private static byte[] RestoreFromDelta(IBasePatchClass target)
        {
            if (string.IsNullOrWhiteSpace(Program.Settings.CheckpointFolder) || !Directory.Exists(Checkpoint.DeltaFolder))
            {
                MilanLog.Warning($"No checkpoint delta available for '{target.GameFile}'; falling back to a fresh build.");
                return BuildAndRecordDelta(target);
            }

            var deltaFile = Path.Combine(Checkpoint.DeltaFolder, GetDeltaFileName(target));
            if (!File.Exists(deltaFile))
            {
                MilanLog.Warning($"No checkpointed patch found for '{target.GameFile}'; falling back to a fresh build.");
                return BuildAndRecordDelta(target);
            }

            MilanLog.Information($"Restoring {target.GameFile} from checkpointed patch");

            byte[] vanilla;
            try
            {
                vanilla = target.GetVanillaBytes();
            }
            catch (Exception ex)
            {
                MilanLog.Error($"Failed to load vanilla bytes for '{target.GameFile}': {ex}");
                return null;
            }

            var jsf = File.ReadAllBytes(deltaFile);
            using var vanillaStream = new MemoryStream(vanilla);
            using var patchStream = new MemoryStream(jsf);
            using var outStream = new MemoryStream();
            JPatch.ApplyJPatch(vanillaStream, patchStream, outStream);
            var patched = outStream.ToArray();

            RecordDelta(target, vanilla, patched, jsf);
            return target.RestoreFileBytes(patched);
        }

        /// <summary>
        /// Diffs vanilla against patched with JDiff and returns the resulting .jsf bytes.
        /// </summary>
        private static byte[] ComputeDelta(string gameFile, byte[] vanilla, byte[] patched)
        {
            using var vanillaStream = new MemoryStream(vanilla);
            using var patchedStream = new MemoryStream(patched);
            using var deltaStream = new MemoryStream();

            MilanLog.Information($"Diffing {gameFile} against vanilla...");
            var progressTimer = Stopwatch.StartNew();
            var options = JDiffOptions.Default;
            options.ProgressChanged = progress =>
            {
                if (progressTimer.Elapsed.TotalSeconds < 3)
                    return;
                progressTimer.Restart();
                MilanLog.Information($"Diffing {gameFile}: {progress:P0}");
            };

            JDiffLib.Run(vanillaStream, patchedStream, deltaStream, options);
            MilanLog.Information($"Diffing {gameFile} complete");
            return deltaStream.ToArray();
        }

        private static void RecordDelta(IBasePatchClass target, byte[] vanilla, byte[] patched, byte[] jsf)
        {
            if (target is ScriptPackagePatchTarget)
            {
                GuidCachePatchTarget.InventoryPackages(target.GameFile, vanilla, patched, GuidCacheAdditions);
            }

            if (target is ScriptPackagePatchTarget or PropertyUpdatePatchTarget)
            {
                // Runs on the patched bytes, so a checkpoint restore (which never calls BuildPatchTarget) sees the same
                // net indexes a fresh build does. Conformance reads these instead of re-running the build.
                BaseDeltaNetIndexing.Observe(target.GameFile, patched);
            }

            if (target is ScriptPackagePatchTarget)
            {
                // Same for vtables: later packages and the unpatched-package check need to know what this one changed.
                BaseDeltaVTables.Observe(target.GameFile, vanilla, patched);
            }

            deltaRecords.Add(new DeltaRecord
            {
                GameFile = target.GameFile,
                Comment = target.Comment,
                JsfBytes = jsf,
                SourceSize = vanilla.LongLength,
                SourceHash = Utilities.CalculateHash(new MemoryStream(vanilla), "sha256"),
                DestSize = patched.LongLength,
                DestHash = Utilities.CalculateHash(new MemoryStream(patched), "sha256"),
                DeltaFormat = target.DeltaFormat,
            });
        }

        /// <summary>
        /// Builds GuidCache.pcc, then writes every recorded delta's .jsf plus a manifest.json into <see cref="MilanDeltaFolder"/>.
        /// Called once the build has actually completed successfully, so a mid-build failure never
        /// leaves stale/partial patch files sitting alongside the rest of the mod output.
        /// </summary>
        internal static void WriteMilanDeltaOutput()
        {
            // Always fresh, even on a checkpoint restore: restored targets refill GuidCacheAdditions too
            if (BuildAndRecordDelta(targets.OfType<GuidCachePatchTarget>().Single()) == null)
            {
                MilanLog.Fatal("Failed to build GuidCache.pcc - this is a fatal error.");
                Environment.Exit(1);
            }

            if (deltaRecords.Count == 0)
            {
                MilanLog.Warning("No BaseDelta patches were recorded this run; skipping MilanDelta output.");
                return;
            }

            Directory.CreateDirectory(MilanDeltaFolder);

            var manifestDeltas = new List<object>();
            foreach (var record in deltaRecords)
            {
                var deltaFileName = record.GameFile + (record.DeltaFormat == null ? "" : "." + record.DeltaFormat) + ".jsf";
                File.WriteAllBytes(Path.Combine(MilanDeltaFolder, deltaFileName), record.JsfBytes);

                var entry = new Dictionary<string, object>
                {
                    ["comment"] = record.Comment,
                    ["filename"] = record.GameFile,
                    ["delta"] = deltaFileName,
                    ["sourcesize"] = record.SourceSize,
                    ["sourcehash"] = record.SourceHash,
                    ["destsize"] = record.DestSize,
                    ["desthash"] = record.DestHash
                };
                if (record.DeltaFormat != null)
                    entry["format"] = record.DeltaFormat;
                manifestDeltas.Add(entry);
            }

            // Signature covers the manifest body (everything but itself), so a consumer can detect
            // tampering/corruption of the manifest independent of the individual file hashes above.
            var body = new { milan = true, version = MANIFEST_VERSION, deltas = manifestDeltas };
            var bodyJson = JsonSerializer.Serialize(body);
            var signature = Utilities.CalculateHash(new MemoryStream(Encoding.UTF8.GetBytes(bodyJson)), "sha256");

            var manifest = new { milan = true, version = MANIFEST_VERSION, deltas = manifestDeltas, signature };
            var manifestJson = JsonSerializer.Serialize(manifest, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(Path.Combine(MilanDeltaFolder, MANIFEST_FILENAME), manifestJson);

            MilanLog.Information($"Wrote MilanDelta manifest with {deltaRecords.Count} delta(s) to {MilanDeltaFolder}");
        }
    }
}
