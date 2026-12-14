using LegendaryExplorerCore.GameFilesystem;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Packages.CloningImportingAndRelinking;
using LegendaryExplorerCore.Packages.NetIndexing;
using LegendaryExplorerCore.Unreal;
using LegendaryExplorerCore.Unreal.BinaryConverters;
using LegendaryExplorerCore.Unreal.Collections;
using ProjectMilan;
using ProjectMilanCore;
using ProjectMilanCore.NetIndexing;

namespace ProjectMilan_ExtraContent.Shared
{
    /// <summary>
    /// Net indexes an EC DLC against the installed game. Installed linkers are copied, the rest are numbered append-only.
    /// </summary>
    internal static class ECConformance
    {
        private const string LOG_CATEGORY = "MILANEC-Conformance";

        /// <summary>
        /// Max problems listed on failure
        /// </summary>
        private const int ListedProblems = 50;

        /// <summary>
        /// Conforms every package in the EC DLC folder
        /// </summary>
        internal static void RunPipeline(string dlcFolder)
        {
            new ConformanceRun(dlcFolder).Run();
        }

        /// <summary>
        /// Installed declarations of a linker
        /// </summary>
        private sealed class InstalledLinker
        {
            public List<(Guid Guid, int Count, string File)> Declarations { get; } = [];
            public Guid Guid { get; set; }

            /// <summary>
            /// Largest installed count, or -1
            /// </summary>
            public int Count { get; set; } = -1;
        }

        /// <summary>
        /// An installed package's declarations and linkers
        /// </summary>
        private sealed record InstalledFile(string Path, string FileName, List<LinkerDeclaration> Declarations, HashSet<string> Linkers, HashSet<string> LocalizedLinkers);

        /// <summary>
        /// Numbering of a linker this DLC owns
        /// </summary>
        private sealed class OwnedLinker(VanillaLinkerInfo? vanilla)
        {
            public VanillaLinkerInfo? Vanilla { get; } = vanilla;
            public Dictionary<string, int> Keys { get; } = new(StringComparer.OrdinalIgnoreCase);
            public HashSet<int> Used { get; } = [];
            public int Max { get; set; } = vanilla?.MaxNetIndex ?? -1;

            public void Take(string key, int netIndex)
            {
                Keys[key] = netIndex;
                if (netIndex >= 0)
                {
                    Used.Add(netIndex);
                    Max = Math.Max(Max, netIndex);
                }
            }
        }

        /// <summary>
        /// An object in one of our packages
        /// </summary>
        private readonly record struct OurObject(string File, string Linker, string Key);

        private sealed class ConformanceRun
        {
            private readonly string dlcFolder;
            private readonly string dlcName;
            private readonly List<string> files;
            private readonly VanillaNetIndexCache cache = VanillaNetIndexCache.Shared;
            private readonly Dictionary<string, Guid> guidMap = LinkerGuids.LoadGuidMap();
            private readonly Dictionary<(string, string), int> vanillaOverrides = new(LinkerKeyComparer.Instance);

            private readonly Dictionary<string, InstalledLinker> installed = new(StringComparer.OrdinalIgnoreCase);
            private readonly HashSet<string> localized = new(StringComparer.OrdinalIgnoreCase);
            private readonly HashSet<string> ourLocalizationFiles = new(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<string, OwnedLinker> owned = new(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<(string, string), int> foreignIndexes = new(LinkerKeyComparer.Instance);
            private readonly List<string> problems = [];

            public ConformanceRun(string dlcFolder)
            {
                this.dlcFolder = Path.GetFullPath(dlcFolder);
                dlcName = Path.GetFileName(this.dlcFolder.TrimEnd(Path.DirectorySeparatorChar));
                files = Directory.GetFiles(this.dlcFolder, "*.pcc", SearchOption.AllDirectories)
                    .Where(p => !Path.GetFileNameWithoutExtension(p).StartsWith("GuidCache", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(p => Path.GetRelativePath(this.dlcFolder, p), StringComparer.OrdinalIgnoreCase)
                    .ToList();

                foreach (var (linker, key, netIndex) in cache.Overrides)
                {
                    vanillaOverrides[(linker, key)] = netIndex;
                }

                localized.UnionWith(cache.LocalizedLinkers);
                ourLocalizationFiles.UnionWith(files.Select(Path.GetFileNameWithoutExtension).Where(x => NetIndexKeys.IsLocalizationFile(x!))!);
            }

            public void Run()
            {
                MilanLog.Information($"Conforming {files.Count} packages of {dlcName} against the installed game", customPrefix: LOG_CATEGORY);

                var installedFiles = ScanInstalledDeclarations();
                var ours = ScanOurPackages();
                ReadInstalledIndexes(installedFiles, ours);
                NumberForeign(ours);
                NumberOwned(ours);

                if (problems.Count > 0)
                {
                    foreach (var problem in problems.Take(ListedProblems))
                    {
                        MilanLog.Error($"  {problem}", customPrefix: LOG_CATEGORY);
                    }

                    MilanLog.Fatal($"{dlcName} can't be net indexed against the installed game: {problems.Count} problem(s){(problems.Count > ListedProblems ? $", first {ListedProblems} listed" : "")}. " +
                                   "New content has to go in packages of its own. This is a fatal error.", customPrefix: LOG_CATEGORY);
                    Environment.Exit(1);
                }

                var guidCacheEntries = WritePackages();
                WriteGuidCache(guidCacheEntries);
            }

            private bool IsServerSideOnly(string linker) => localized.Contains(linker) || ourLocalizationFiles.Contains(linker) || cache.IsLocalizationFileLinker(linker);

            /// <summary>
            /// Forced-export root, or the same-named package
            /// </summary>
            private static bool IsDeclarationRoot(ExportEntry export, string fileName) => NetIndexKeys.IsForcedExportRoot(export) || (export.idxLink == 0 && export.ClassName == "Package" && export.ObjectName.Instanced.Equals(fileName, StringComparison.OrdinalIgnoreCase));

            /// <summary>
            /// Vanilla canonical index, from the object map or overrides
            /// </summary>
            private bool TryGetVanillaIndex(string linker, string key, out int netIndex)
            {
                if (cache.TryGetLinker(linker, out var info) && info.TryGetNetIndex(key, out netIndex))
                {
                    return true;
                }

                return vanillaOverrides.TryGetValue((linker, key), out netIndex);
            }

            /// <summary>
            /// Reads declarations of every installed package outside this DLC
            /// </summary>
            private List<InstalledFile> ScanInstalledDeclarations()
            {
                var root = LMPDirectory.DefaultGamePath;
                if (string.IsNullOrEmpty(root) || !Directory.Exists(root))
                {
                    MilanLog.Fatal("No LMP install was found. EC content builds against the installed game. This is a fatal error.", customPrefix: LOG_CATEGORY);
                    Environment.Exit(1);
                }

                var bioGame = LMPDirectory.GetBioGamePath(root);
                var milanDlc = Path.Combine(bioGame, "DLC", MilanShared.DLC_NAME);
                if (!Directory.Exists(milanDlc))
                {
                    MilanLog.Fatal($"{MilanShared.DLC_NAME} is not installed in {root}. EC content builds against the an installed version of LMP. This is a fatal error.", customPrefix: LOG_CATEGORY);
                    Environment.Exit(1);
                }

                var ownInstall = Path.Combine(bioGame, "DLC", dlcName) + Path.DirectorySeparatorChar;
                var paths = Directory.EnumerateFiles(bioGame, "*", SearchOption.AllDirectories)
                    .Where(p => Path.GetExtension(p).ToLowerInvariant() is ".pcc" or ".upk")
                    .Where(p => !p.StartsWith(ownInstall, StringComparison.OrdinalIgnoreCase))
                    .Where(p => !Path.GetFileNameWithoutExtension(p).StartsWith("GuidCache", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                var scanned = new InstalledFile?[paths.Count];
                Parallel.For(0, paths.Count, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) }, i =>
                {
                    using var package = MEPackageHandler.UnsafePartialLoad(paths[i], x => false);
                    if (package.Game != MEGame.LMP)
                    {
                        return;
                    }

                    var fileName = package.FileNameNoExtension;
                    var declarations = new List<LinkerDeclaration> { new(fileName, package.PackageGuid, ((MEPackage)package).Gen0NetworkedObjectCount, DeclarationSource.PackageFile) };
                    var linkers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    var localizedLinkers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var export in package.Exports)
                    {
                        if (NetIndexKeys.IsForcedExportRoot(export))
                        {
                            var counts = export.GenerationNetObjectCount;
                            declarations.Add(new LinkerDeclaration(export.InstancedFullPath, export.PackageGUID, counts.Length > 0 ? counts[^1] : -1, DeclarationSource.ForcedExportPackage));
                            continue;
                        }

                        var linker = export.GetLinker();
                        linkers.Add(linker);
                        if (export.ObjectFlags.Has(UnrealFlags.EObjectFlags.LocalizedResource))
                        {
                            localizedLinkers.Add(linker);
                        }
                    }

                    scanned[i] = new InstalledFile(paths[i], fileName, declarations, linkers, localizedLinkers);
                });

                var installedFiles = scanned.OfType<InstalledFile>().ToList();
                foreach (var file in installedFiles)
                {
                    localized.UnionWith(file.LocalizedLinkers);
                    if (NetIndexKeys.IsLocalizationFile(file.FileName))
                    {
                        localized.Add(file.FileName);
                    }

                    foreach (var declaration in file.Declarations)
                    {
                        if (!installed.TryGetValue(declaration.Linker, out var linker))
                        {
                            installed[declaration.Linker] = linker = new InstalledLinker();
                        }

                        linker.Declarations.Add((declaration.Guid, declaration.NetObjectCount, Path.GetRelativePath(bioGame, file.Path)));
                    }
                }

                foreach (var (name, linker) in installed)
                {
                    var guids = linker.Declarations.Where(d => d.Guid != Guid.Empty).Select(d => d.Guid).ToList();
                    linker.Guid = guids.Count == 0 ? Guid.Empty : guids.GroupBy(g => g).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).First().Key;
                    linker.Count = linker.Declarations.Max(d => d.Count);
                }

                // Our files must not replace installed ones
                var installedByName = installedFiles.GroupBy(x => x.FileName, StringComparer.OrdinalIgnoreCase).ToDictionary(x => x.Key, x => x.First().Path, StringComparer.OrdinalIgnoreCase);
                var dlcRoot = Path.Combine(bioGame, "DLC") + Path.DirectorySeparatorChar;
                foreach (var file in files)
                {
                    var fileName = Path.GetFileNameWithoutExtension(file);
                    if (!installedByName.TryGetValue(fileName, out var installedPath))
                    {
                        continue;
                    }

                    var relative = Path.GetRelativePath(bioGame, installedPath);
                    if (installedPath.StartsWith(dlcRoot, StringComparison.OrdinalIgnoreCase))
                    {
                        problems.Add($"{Path.GetRelativePath(dlcFolder, file)} replaces installed DLC package {relative}");
                    }
                    else
                    {
                        MilanLog.Warning($"{Path.GetRelativePath(dlcFolder, file)} replaces basegame package {relative}. Its linker is numbered as the installed one", customPrefix: LOG_CATEGORY);
                    }
                }

                MilanLog.Information($"Installed game: {installedFiles.Count} packages declare {installed.Count} linkers ({paths.Count - installedFiles.Count} skipped as not LMP)", customPrefix: LOG_CATEGORY);
                return installedFiles;
            }

            /// <summary>
            /// Every networkable object in our packages
            /// </summary>
            private List<OurObject> ScanOurPackages()
            {
                var objects = new List<OurObject>();
                foreach (var path in files)
                {
                    using var package = MEPackageHandler.UnsafePartialLoad(path, x => false);
                    var fileName = package.FileNameNoExtension;
                    bool localizationFile = NetIndexKeys.IsLocalizationFile(fileName);
                    foreach (var export in package.Exports)
                    {
                        if (IsDeclarationRoot(export, fileName))
                        {
                            continue;
                        }

                        var linker = export.GetLinker();
                        if (export.ObjectFlags.Has(UnrealFlags.EObjectFlags.LocalizedResource))
                        {
                            localized.Add(linker);
                        }

                        if (localizationFile && linker.Equals(fileName, StringComparison.OrdinalIgnoreCase))
                        {
                            continue; // Never networked
                        }

                        objects.Add(new OurObject(path, linker, NetIndexKeys.GetLinkerQualifiedPath(export)));
                    }
                }

                // Localized linkers known only after the full read
                objects.RemoveAll(x => IsServerSideOnly(x.Linker));
                return objects;
            }

            /// <summary>
            /// Reads installed net indexes of our foreign objects. First numbered copy wins.
            /// </summary>
            private void ReadInstalledIndexes(List<InstalledFile> installedFiles, List<OurObject> ours)
            {
                var wanted = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
                foreach (var obj in ours.Where(x => installed.ContainsKey(x.Linker)))
                {
                    if (!wanted.TryGetValue(obj.Linker, out var keys))
                    {
                        wanted[obj.Linker] = keys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    }

                    keys.Add(obj.Key);
                }

                var toRead = installedFiles.Where(x => x.Linkers.Overlaps(wanted.Keys)).ToList();
                var results = new List<(string Linker, string Key, int NetIndex)>[toRead.Count];
                Parallel.For(0, toRead.Count, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) }, i =>
                {
                    var found = new List<(string, string, int)>();
                    using var package = MEPackageHandler.UnsafePartialLoad(toRead[i].Path, x => !NetIndexKeys.IsForcedExportRoot(x) && wanted.ContainsKey(x.GetLinker()));
                    foreach (var export in package.Exports)
                    {
                        if (NetIndexKeys.IsForcedExportRoot(export))
                        {
                            continue;
                        }

                        var linker = export.GetLinker();
                        if (!wanted.TryGetValue(linker, out var keys))
                        {
                            continue;
                        }

                        var key = NetIndexKeys.GetLinkerQualifiedPath(export);
                        if (keys.Contains(key))
                        {
                            found.Add((linker, key, export.NetIndex));
                        }
                    }

                    results[i] = found;
                });

                foreach (var (linker, key, netIndex) in results.SelectMany(x => x))
                {
                    if (!foreignIndexes.TryGetValue((linker, key), out var existing) || (existing < 0 && netIndex >= 0))
                    {
                        foreignIndexes[(linker, key)] = netIndex;
                    }
                }

                MilanLog.Information($"Read {foreignIndexes.Count} installed net indexes of {wanted.Count} foreign linkers from {toRead.Count} installed packages", customPrefix: LOG_CATEGORY);
            }

            /// <summary>
            /// Foreign objects take the installed or vanilla index. New ones fail the build.
            /// </summary>
            private void NumberForeign(List<OurObject> ours)
            {
                int fromInstall = 0, fromVanilla = 0;
                foreach (var obj in ours)
                {
                    if (!installed.TryGetValue(obj.Linker, out var linker))
                    {
                        continue;
                    }

                    if (linker.Count <= 0)
                    {
                        foreignIndexes[(obj.Linker, obj.Key)] = -1; // Not networked in the installed game
                        continue;
                    }

                    if (foreignIndexes.TryGetValue((obj.Linker, obj.Key), out var netIndex))
                    {
                        fromInstall++;
                    }
                    else if (TryGetVanillaIndex(obj.Linker, obj.Key, out netIndex))
                    {
                        foreignIndexes[(obj.Linker, obj.Key)] = netIndex;
                        fromVanilla++;
                    }
                    else
                    {
                        problems.Add($"{Path.GetRelativePath(dlcFolder, obj.File)}: {obj.Key} is new, but its linker {obj.Linker} is declared by the installed game ({linker.Declarations[0].File})");
                        continue;
                    }

                    if (netIndex >= linker.Count)
                    {
                        problems.Add($"{Path.GetRelativePath(dlcFolder, obj.File)}: {obj.Key} has net index {netIndex}, past installed {obj.Linker}'s count {linker.Count}");
                    }
                }

                MilanLog.Information($"Foreign objects: {fromInstall} took the installed index, {fromVanilla} vanilla's canonical one", customPrefix: LOG_CATEGORY);
            }

            /// <summary>
            /// Owned objects: vanilla index, then source file index, then appended
            /// </summary>
            private void NumberOwned(List<OurObject> ours)
            {
                var ownedObjects = ours.Where(x => !installed.ContainsKey(x.Linker)).ToList();
                foreach (var obj in ownedObjects)
                {
                    if (!owned.ContainsKey(obj.Linker))
                    {
                        cache.TryGetLinker(obj.Linker, out var info);
                        owned[obj.Linker] = new OwnedLinker(info);
                    }
                }

                // Canonical first so source indexes can't take them
                int canonical = 0, kept = 0, appended = 0;
                foreach (var obj in ownedObjects)
                {
                    var state = owned[obj.Linker];
                    if (!state.Keys.ContainsKey(obj.Key) && TryGetVanillaIndex(obj.Linker, obj.Key, out var netIndex) && (netIndex < 0 || !state.Used.Contains(netIndex)))
                    {
                        state.Take(obj.Key, netIndex);
                        canonical++;
                    }
                }

                var sourceIndexes = new Dictionary<string, Dictionary<string, int>>(StringComparer.OrdinalIgnoreCase);
                foreach (var obj in ownedObjects)
                {
                    var state = owned[obj.Linker];
                    if (state.Keys.ContainsKey(obj.Key))
                    {
                        continue;
                    }

                    if (!sourceIndexes.TryGetValue(obj.File, out var source))
                    {
                        sourceIndexes[obj.File] = source = ReadSourceIndexes(obj.File);
                    }

                    if (source.TryGetValue(obj.Key, out var netIndex) && (netIndex < 0 || !state.Used.Contains(netIndex)))
                    {
                        state.Take(obj.Key, netIndex);
                        kept++;
                    }
                }

                foreach (var obj in ownedObjects)
                {
                    var state = owned[obj.Linker];
                    if (!state.Keys.ContainsKey(obj.Key))
                    {
                        state.Take(obj.Key, state.Max + 1);
                        appended++;
                    }
                }

                MilanLog.Information($"Owned objects in {owned.Count} linkers: {canonical} canonical, {kept} kept from their source file, {appended} appended", customPrefix: LOG_CATEGORY);
            }

            /// <summary>
            /// Net indexes of the package's source file, re-keyed to the copy's name
            /// </summary>
            private Dictionary<string, int> ReadSourceIndexes(string path)
            {
                var indexes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                if (!ECNetIndexSources.TryGetSource(path, out var sourcePath))
                {
                    return indexes;
                }

                using var source = MEPackageHandler.OpenMEPackage(sourcePath, forceLoadFromDisk: true);
                var scan = PackageNetScan.FromPackage(source, sourcePath);
                if (scan.Error != null)
                {
                    MilanLog.Warning($"Could not net index scan {sourcePath}, the source of {Path.GetFileName(path)}: {scan.Error}. Its objects are numbered as new.", customPrefix: LOG_CATEGORY);
                    return indexes;
                }

                var sourceName = scan.FileName;
                var destName = Path.GetFileNameWithoutExtension(path);
                foreach (var observation in scan.Exports)
                {
                    var key = observation.Linker.Equals(sourceName, StringComparison.OrdinalIgnoreCase) && observation.Key.StartsWith(sourceName + ".", StringComparison.OrdinalIgnoreCase)
                        ? destName + observation.Key.Substring(sourceName.Length)
                        : observation.Key;

                    // First wins, unless it was unnumbered
                    if (!indexes.TryAdd(key, observation.NetIndex) && indexes[key] < 0)
                    {
                        indexes[key] = observation.NetIndex;
                    }
                }

                return indexes;
            }

            /// <summary>
            /// Final guid and count of a linker. Value is -1 count if server-side only
            /// </summary>
            private (Guid Guid, int Count) FinalDeclaration(string linker)
            {
                if (installed.TryGetValue(linker, out var foreign))
                {
                    return (foreign.Guid, foreign.Count);
                }

                if (IsServerSideOnly(linker))
                {
                    return (Guid.Empty, -1);
                }

                owned.TryGetValue(linker, out var state);
                cache.TryGetLinker(linker, out var info);
                int count = Math.Max(Math.Max((state?.Max ?? info?.MaxNetIndex ?? -1) + 1, info?.MaxDeclaredCount ?? -1), 0);

                if (!guidMap.TryGetValue(linker, out var guid) || guid == Guid.Empty)
                {
                    if (!LinkerGuids.TryGetVanillaConsensus(cache, linker, out guid))
                    {
                        guid = LinkerGuids.Derive(linker);
                    }
                }

                return (guid, count);
            }

            private int NetIndexOf(ExportEntry export, string fileName, bool localizationFile)
            {
                var linker = export.GetLinker();
                if (IsServerSideOnly(linker) || (localizationFile && linker.Equals(fileName, StringComparison.OrdinalIgnoreCase)))
                {
                    return -1;
                }

                var key = NetIndexKeys.GetLinkerQualifiedPath(export);
                if (foreignIndexes.TryGetValue((linker, key), out var netIndex))
                {
                    return netIndex;
                }

                if (owned.TryGetValue(linker, out var state) && state.Keys.TryGetValue(key, out netIndex))
                {
                    return netIndex;
                }

                throw new InvalidOperationException($"{export.InstancedFullPath} in {fileName} was not numbered");
            }

            /// <summary>
            /// Writes net indexes and declarations. Returns GuidCache entries.
            /// </summary>
            private SortedDictionary<string, Guid> WritePackages()
            {
                var guidCacheEntries = new SortedDictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
                int createdPackages = 0;
                foreach (var path in files)
                {
                    using var package = (MEPackage)MEPackageHandler.OpenMEPackage(path, forceLoadFromDisk: true);
                    var fileName = package.FileNameNoExtension;
                    bool localizationFile = NetIndexKeys.IsLocalizationFile(fileName);

                    if (!localizationFile && package.FindExport(fileName, "Package") == null)
                    {
                        // Same-named package export, as Conformance makes
                        ExportCreator.CreatePackageExport(package, NameReference.FromInstancedString(fileName));
                        createdPackages++;
                    }

                    ExportEntry? sameNamedExp = null;
                    foreach (var export in package.Exports)
                    {
                        if (!IsDeclarationRoot(export, fileName))
                        {
                            export.NetIndex = NetIndexOf(export, fileName, localizationFile);
                            continue;
                        }

                        export.NetIndex = -1;
                        if (!localizationFile)
                        {
                            export.PackageFlags = UnrealFlags.EPackageFlags.AllowDownload | UnrealFlags.EPackageFlags.NoExportsData;
                        }

                        var linker = export.InstancedFullPath;
                        if (linker.Equals(fileName, StringComparison.OrdinalIgnoreCase))
                        {
                            sameNamedExp = export;
                        }

                        var (guid, count) = FinalDeclaration(linker);
                        if (count < 0)
                        {
                            export.GenerationNetObjectCount = [];
                            continue;
                        }

                        export.GenerationNetObjectCount = [count];
                        export.PackageGUID = guid;
                        if (count > 0 && !installed.ContainsKey(linker))
                        {
                            guidCacheEntries[linker] = guid;
                        }
                    }

                    if (sameNamedExp != null && EntryExporter.IsLevelFile(fileName))
                    {
                        sameNamedExp.PackageFlags = UnrealFlags.EPackageFlags.AllowDownload |
                                                    UnrealFlags.EPackageFlags.NoExportsData |
                                                    UnrealFlags.EPackageFlags.Cooked |
                                                    UnrealFlags.EPackageFlags.Map |
                                                    UnrealFlags.EPackageFlags.DisallowLazyLoading |
                                                    UnrealFlags.EPackageFlags.RequireImportsAlreadyLoaded |
                                                    UnrealFlags.EPackageFlags.Protected;
                        package.setFlags(sameNamedExp.PackageFlags);
                    }

                    // The file's own linker
                    if (localizationFile)
                    {
                        package.Gen0NetworkedObjectCount = 0;
                    }
                    else
                    {
                        var (guid, count) = FinalDeclaration(fileName);
                        package.Gen0NetworkedObjectCount = Math.Max(count, 0);
                        if (count >= 0)
                        {
                            package.PackageGuid = guid;
                        }

                        if (count > 0 && !installed.ContainsKey(fileName))
                        {
                            guidCacheEntries[fileName] = guid;
                        }
                    }

                    package.Gen0NameCount = package.Names.Count;
                    package.Gen0ExportCount = package.Exports.Count;

                    if (package.IsModified)
                    {
                        package.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
                    }
                }

                MilanLog.Information($"Wrote net indexes and declarations to {files.Count} packages ({createdPackages} same-named packages created)", customPrefix: LOG_CATEGORY);
                return guidCacheEntries;
            }

            /// <summary>
            /// Writes GuidCache_[DLC].pcc for the linkers this DLC adds
            /// </summary>
            private void WriteGuidCache(SortedDictionary<string, Guid> entries)
            {
                var path = Path.Combine(dlcFolder, "CookedPCConsole", $"GuidCache_{dlcName}.pcc");
                using var guidCacheP = MEPackageHandler.CreateAndOpenPackage(path, MEGame.LE3);
                var guidCache = ExportCreator.CreateExport(guidCacheP, "GuidCache", "GuidCache", indexed: false);

                var map = new UMultiMap<NameReference, Guid>();
                foreach (var entry in entries)
                {
                    map.TryAddUnique(NameReference.FromInstancedString(entry.Key), entry.Value);
                }

                guidCache.WriteBinary(new GuidCache { PackageGuidMap = map });
                guidCacheP.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
                MilanLog.Information($"GuidCache_{dlcName} lists {entries.Count} linkers", customPrefix: LOG_CATEGORY);
            }
        }

        private sealed class LinkerKeyComparer : IEqualityComparer<(string Linker, string Key)>
        {
            internal static readonly LinkerKeyComparer Instance = new();

            public bool Equals((string Linker, string Key) x, (string Linker, string Key) y) =>
                StringComparer.OrdinalIgnoreCase.Equals(x.Linker, y.Linker) && StringComparer.OrdinalIgnoreCase.Equals(x.Key, y.Key);

            public int GetHashCode((string Linker, string Key) obj) =>
                HashCode.Combine(StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Linker), StringComparer.OrdinalIgnoreCase.GetHashCode(obj.Key));
        }
    }
}
