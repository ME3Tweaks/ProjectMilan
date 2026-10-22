using LegendaryExplorerCore.GameFilesystem;
using LegendaryExplorerCore.Packages;
using ProjectMilan;
using ProjectMilan.Utility;
using ProjectMilanCore;

namespace ProjectMilan_ExtraContent.Reinforcements.Common
{
    public static class MilanLocator
    {
        /// <summary>
        /// Root of the built Project Milan DLC,
        /// used to resolve <see cref="ESourceExportOrigin.Milan"/> paths.
        /// 
        /// <para/>
        /// <c>ProjectMilan</c> needs to set this to its own output path when it runs the Reinforcements pipelines.
        /// A standalone build leaves it null and falls back to the library-root search in <see cref="MilanPackageRoots"/>.
        /// Either the DLC folder itself or the mod folder containing it may be assigned.
        /// </summary>
        public static string MilanContentRoot { get; set; }

        public static string? GetPath(string package, ESourceExportOrigin origin) => origin switch
        {
            ESourceExportOrigin.LE3 => ResolveLE3Path(package),
            ESourceExportOrigin.Milan => ResolveMilanPath(package),
            ESourceExportOrigin.Pipeline => ResolvePipelinePath(package),
            _ => throw new ArgumentException("invalid origin", nameof(origin)),
        };

        /// <summary>
        /// Resolves a source export path to the export it names,
        /// supplying the containing package from <paramref name="cache"/>.
        /// </summary>
        /// <param name="source">Package/export pair, and where that package lives.</param>
        /// <param name="game">
        /// Game of the package the result will be used from.
        /// External packages are read as this game so that their classes
        /// resolve same-game instead of through cross-game donor resolution.
        /// </param>
        /// <param name="cache">Cache the source packages are routed through.</param>
        /// <returns>The export named by <paramref name="source"/>.</returns>
        /// <exception cref="FileNotFoundException">The package or the export could not be found.</exception>
        public static ExportEntry Resolve(SourceExportPath source, MEGame game, PackageCache cache)
        {
            static string RequirePath(string? path, SourceExportPath source)
            {
                return path ?? throw new FileNotFoundException($@"could not locate {source.Origin} source package '{source.Package}' for export '{source.Export}'");
            }

            IMEPackage package = source.Origin switch
            {
                ESourceExportOrigin.LE3 => OpenPackage(RequirePath(ResolveLE3Path(source.Package), source), game, cache),
                ESourceExportOrigin.Milan => OpenPackage(RequirePath(ResolveMilanPath(source.Package), source), game, cache),
                ESourceExportOrigin.Pipeline => OpenPackage(RequirePath(ResolvePipelinePath(source.Package), source), game, cache),
                _ => throw new ArgumentOutOfRangeException(nameof(source), source.Origin, null),
            } ?? throw new FileNotFoundException($@"could not open {source.Origin} source package '{source.Package}' for export '{source.Export}'");
            ExportEntry? export = package.FindExport(source.Export);

            if (export is null)
            {
                var path = package.FilePath ?? source.Package;
                throw new FileNotFoundException($@"export '{source.Export}' was not found in {path} ({source.Origin})");
            }

            return export;
        }

        #region Path resolution

        /// <summary>
        /// Every place a built Project Milan DLC can be found, orderded in inverse specificity order.
        /// </summary>
        private static IEnumerable<string> MilanPackageRoots()
        {
            var sharedRoot = NormalizeMilanRoot(MilanContentRoot);
            if (sharedRoot is not null) yield return sharedRoot;

            var sharedOutputPath = MilanPipelinesShared.OutputModPath;
            if (!string.IsNullOrWhiteSpace(sharedOutputPath)
                && string.Equals(
                    Path.GetFileName(sharedOutputPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)),
                    MilanShared.DLC_NAME, StringComparison.OrdinalIgnoreCase))
            {
                yield return Path.GetFullPath(sharedOutputPath);
            }

            // The EC DLC always lives inside a real mod folder (Program.ValidateSettings requires
            // <OutputModPathREINFORCEMENTS>\..\moddesc.ini). Scan that folder's parent - the LMP mod library - for a
            // mod folder holding the main DLC.
            var libraryRoot = GetLibraryRootFromSettings();
            if (libraryRoot is not null)
            {
                foreach (var candidate in FindMilanDLCUnder(libraryRoot))
                {
                    yield return candidate;
                }
            }

            // ME3Tweaks mod library - the same root EnsureMPCommonCacheChainFromLibrary uses for BIOP_MP_COMMON.pcc.
            // That helper hardcodes <library>\LMP\Project Milan\<DLC>, so look one level down for the LMP library
            // before scanning the library root itself (a builder may keep LMP mods directly in it).
            var modManagerLibrary = Utilities.GetModManagerLibraryPath();
            if (!string.IsNullOrWhiteSpace(modManagerLibrary))
            {
                foreach (var candidate in FindMilanDLCUnder(Path.Combine(modManagerLibrary, "LMP")))
                {
                    yield return candidate;
                }

                foreach (var candidate in FindMilanDLCUnder(modManagerLibrary))
                {
                    yield return candidate;
                }
            }

            // Installed game, as a last resort.
            string? installedDlcPath = null;
            try
            {
                installedDlcPath = Path.Combine(MEDirectories.GetDLCPath(MEGame.LMP), MilanShared.DLC_NAME);
            }
            catch (Exception)
            {
                // LMP may not be configured on a build machine - that is fine, we have other roots.
            }

            if (!string.IsNullOrWhiteSpace(installedDlcPath))
            {
                yield return installedDlcPath;
            }
        }

        private static string? NormalizeMilanRoot(string root)
        {
            if (string.IsNullOrWhiteSpace(root))
            {
                return null;
            }

            string fullPath = Path.GetFullPath(root);
            if (Directory.Exists(Path.Combine(fullPath, "CookedPCConsole")))
            {
                return fullPath;
            }

            string nested = Path.Combine(fullPath, MilanShared.DLC_NAME);
            return Directory.Exists(Path.Combine(nested, "CookedPCConsole")) ? nested : fullPath;
        }

        /// <summary>
        /// The LMP mod library the Extra Content DLC is being built into: the parent of its mod folder.
        /// Both DLCs are separate mods in this library, so this is also where the main Project Milan DLC is found.
        /// </summary>
        private static string? GetLibraryRootFromSettings()
        {
            if (!string.IsNullOrWhiteSpace(Program.Settings.OutputModPathREINFORCEMENTS))
            {
                var modFolderPath = Path.GetFullPath(Program.Settings.OutputModPathREINFORCEMENTS).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                var modFolder = Path.GetDirectoryName(modFolderPath);

                if (!string.IsNullOrWhiteSpace(modFolder))
                {
                    var libraryFolder = Path.GetDirectoryName(modFolder);

                    if (!string.IsNullOrWhiteSpace(libraryFolder) && Directory.Exists(libraryFolder))
                    {
                        return libraryFolder;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Finds <c>DLC_MOD_ProjectMilan</c> directly under <paramref name="root"/> or under an immediate subfolder.
        /// </summary>
        private static IEnumerable<string> FindMilanDLCUnder(string root)
        {
            if (!string.IsNullOrWhiteSpace(root) && Directory.Exists(root))
            {
                if (Directory.Exists(Path.Combine(root, MilanShared.DLC_NAME)))
                {
                    yield return Path.Combine(root, MilanShared.DLC_NAME);
                }

                var candidates = Directory.EnumerateDirectories(root)
                    .Select(modFolder => new { ModFolder = modFolder, DlcPath = Path.Combine(modFolder, MilanShared.DLC_NAME) })
                    .Where(x => Directory.Exists(x.DlcPath))
                    .OrderByDescending(x => Path.GetFileName(x.ModFolder).Equals("Project Milan", StringComparison.OrdinalIgnoreCase))
                    .ThenBy(x => x.ModFolder, StringComparer.OrdinalIgnoreCase);

                foreach (var candidate in candidates)
                {
                    yield return candidate.DlcPath;
                }
            }
        }

        private static string _resolvedMilanRoot = string.Empty;

        /// <summary>
        /// Resolves a path relative to the Project Milan DLC folder.
        /// </summary>
        private static string? ResolveMilanPath(string relative)
        {
            if (!string.IsNullOrWhiteSpace(_resolvedMilanRoot))
            {
                var candidate = Path.GetFullPath(Path.Combine(_resolvedMilanRoot, relative));

                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }

            foreach (var root in MilanPackageRoots())
            {
                var candidate = Path.GetFullPath(Path.Combine(root, relative));

                if (File.Exists(candidate))
                {
                    _resolvedMilanRoot = root;
                    return candidate;
                }
            }

            return null;
        }

        /// <summary>
        /// Resolves a path relative to the LE3 install's content root (the folder holding <c>CookedPCConsole</c>).
        /// Falls back to a mounted-file lookup by filename so files inside DLC or SFARs are found too.
        /// </summary>
        private static string? ResolveLE3Path(string relative)
        {
            var root = MEDirectories.GetBioGamePath(MEGame.LE3);

            if (!string.IsNullOrWhiteSpace(root))
            {
                var candidate = Path.GetFullPath(Path.Combine(root, relative));

                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }

            var filesLoaded = MELoadedFiles.GetFilesLoadedInGame(MEGame.LE3);
            var fileName = Path.GetFileName(relative);

            if (filesLoaded.TryGetValue(fileName, out var loadedPath)
                && File.Exists(loadedPath))
            {
                return loadedPath;
            }

            MilanLog.Error($@"could not find {relative} in the LE3 install (looked under {root})");
            return null;
        }

        /// <summary>
        /// Resolves a path relative to the ProjectMilan_ExtraContent project root.
        /// </summary>
        private static string? ResolvePipelinePath(string relative)
        {
            var fullPath = Path.GetFullPath(Path.Combine(MilanShared.ExtraContentPipelineRoot, relative));

            if (File.Exists(fullPath))
            {
                return fullPath;
            }

            MilanLog.Error($@"could not find {fullPath} in the ProjectMilan_ExtraContent root");
            return null;
        }

        #endregion

        #region Package opening

        public static IMEPackage? OpenPackage(string path, MEGame destinationGame, PackageCache cache)
        {
            return cache.GetCachedPackage(path, true, p => OpenStampedPackage(p, destinationGame));
        }

        /// <summary>
        /// Opens a package, re-stamping it to <paramref name="game"/> if its licensee differs.
        /// 
        /// <para/>
        /// For example: a built Milan DLC is stamped as LMP while the kit being built is LE3.
        /// Reading it as if it belongs to the destination's <paramref name="game"/> keeps its classes
        /// resolving same-game, the same way <see cref="MilanShared.LoadAndChainMPCommon"/> does
        /// for BIOP_MP_COMMON.
        /// </summary>
        private static IMEPackage OpenStampedPackage(string path, MEGame game)
        {
            MEGame gameActual = MilanLicensee.GetGame(path);

            if (gameActual is MEGame.Unknown || gameActual == game)
            {
                return MEPackageHandler.OpenMEPackage(path);
            }

            var bytes = File.ReadAllBytes(path);
            bytes[0x6] = (byte)(game == MEGame.LMP
                ? MEPackage.LMPLicenseeVersion
                : MEPackage.LE3LicenseeVersion);

            return MEPackageHandler.OpenMEPackageFromStream(new MemoryStream(bytes), path);
        }

        #endregion
    }
}
