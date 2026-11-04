using LegendaryExplorerCore.Gammtek.Extensions;
using LegendaryExplorerCore.GameFilesystem;
using LegendaryExplorerCore.Helpers;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Packages.CloningImportingAndRelinking;
using LegendaryExplorerCore.UnrealScript;
using LegendaryExplorerCore.UnrealScript.Compiling.Errors;
using LegendaryExplorerCore.UnrealScript.Lexing;

using ProjectMilan;
using ProjectMilanCore;

namespace ProjectMilan_ExtraContent.Reinforcements.Common
{
    public sealed class PoolingClassCompiler
    {
        readonly List<IMEPackage> _sourcePackages = [];
        readonly Dictionary<string, ExportEntry> _classContainers = [];
        readonly IMEPackage _targetFilePackage;
        readonly PackageCache _cache;

        public PoolingClassCompiler(IMEPackage filePackage, PackageCache cache)
        {
            _targetFilePackage = filePackage;
            _cache = cache;
        }

        public PoolingClassCompiler(IMEPackage filePackage, PackageCache cache, IEnumerable<IMEPackage> sources)
            : this(filePackage, cache)
        {
            foreach (IMEPackage source in sources)
            {
                AddSourcePackage(source);
            }
        }

        public void AddSourcePackage(IMEPackage package) => _sourcePackages.Add(package);
        public void ClearSourcePackages() => _sourcePackages.Clear();

        public MessageLog Compile(string @class, string code, ExportEntry targetExport, IEnumerable<string>? extraClassRefs = null)
        {
            List<string> classReferences = [.. GatherClassReferences(code)];
            if (extraClassRefs is not null) classReferences.AddRange(extraClassRefs);

            foreach (string classReference in classReferences)
            {
                if (_targetFilePackage.Exports.Any(e => e.ObjectName == classReference)
                    || _targetFilePackage.Imports.Any(i => i.ObjectName == classReference))
                {
                    continue;
                }

                IEntry? sourceEntry = null;
                IMEPackage? sourceEntryPackage = null;

                foreach (IMEPackage sourcePackage in _sourcePackages)
                {
                    ExportEntry? exportedClass = sourcePackage.Exports.FirstOrDefault(e => e.ObjectName == classReference);
                    if (exportedClass is not null)
                    {
                        sourceEntry = exportedClass;
                        sourceEntryPackage = sourcePackage;
                        break;
                    }
                }

                if (sourceEntry is null)
                {
                    foreach (IMEPackage sourcePackage in _sourcePackages)
                    {
                        ImportEntry? importedClass = sourcePackage.Imports.FirstOrDefault(i => i.ObjectName == classReference);
                        if (importedClass is not null)
                        {
                            sourceEntry = importedClass;
                            sourceEntryPackage = sourcePackage;
                            break;
                        }
                    }
                }

                if (sourceEntry is null || sourceEntryPackage is null)
                {
                    MilanLog.Warning($"PoolingClassCompiler - no source package provides '{classReference}', so it will not be linked.");
                    continue;
                }

                MilanLog.Information($"PoolingClassCompiler - relinking '{classReference}'" +
                    $" from {sourceEntryPackage.FileNameNoExtension}" +
                    $" as {(sourceEntry is ExportEntry ? "export" : "import")}.");

                RelinkerOptionsPackage relinkerOptions = new (_cache)
                {
                    TargetGameDonorDB = MilanShared.LE3ObjectDB,
                    DestinationCustomImportFileResolver = MilanShared.LE3PackageResolver,
                    PortExportsAsImportsWhenPossible = true,
                };

                switch (sourceEntry)
                {
                    case ExportEntry sourceExport:
                        {
                            string containerName = sourceExport.Parent is ExportEntry { ClassName: "Package" } parentExport
                                ? parentExport.ObjectName.Instanced : targetExport.ObjectName.Instanced;

                            ExportEntry container = GetClassContainer(containerName);

                            EntryImporter.ImportAndRelinkEntries(
                                EntryImporter.PortingOption.CloneAllDependencies,
                                sourceEntry: sourceExport,
                                destPcc: _targetFilePackage,
                                targetLinkEntry: container,
                                shouldRelink: true,
                                rop: relinkerOptions,
                                out IEntry clonedEntry);

                            if (clonedEntry is ExportEntry clonedClass
                                && clonedClass.GetDefaults() is ExportEntry clonedDefaults
                                && clonedDefaults.idxLink != container.UIndex)
                            {
                                clonedDefaults.idxLink = container.UIndex;
                            }

                            break;
                        }

                    case ImportEntry sourceImport:
                        {
                            string importContainerName = sourceImport.ParentInstancedFullPath ?? string.Empty;

                            if (importContainerName.Contains('.'))
                            {
                                importContainerName = importContainerName[..importContainerName.IndexOf('.')];
                            }

                            if (string.IsNullOrWhiteSpace(importContainerName))
                            {
                                importContainerName = targetExport.ObjectName.Instanced;
                            }

                            IEntry? resolvedImport = null;

                            try
                            {
                                resolvedImport = EntryImporter.ResolveImport(sourceImport, _cache, fileResolver: MilanShared.LE3PackageResolver);
                            }
                            catch (Exception ex)
                            {
                                MilanLog.Warning($"PoolingClassCompiler - could not resolve import '{sourceImport.InstancedFullPath}': {ex.Message}");
                            }

                            if (resolvedImport is ExportEntry resolvedClass)
                            {
                                RelinkerOptionsPackage cloneOptions = new(_cache)
                                {
                                    TargetGameDonorDB = MilanShared.LE3ObjectDB,
                                    DestinationCustomImportFileResolver = MilanShared.LE3PackageResolver,
                                    PortExportsAsImportsWhenPossible = false,
                                };

                                try
                                {
                                    string cloneContainerName = resolvedClass.Parent is ExportEntry { ClassName: "Package" } resolvedParent
                                        ? resolvedParent.ObjectName.Instanced
                                        : importContainerName;

                                    EntryImporter.ImportAndRelinkEntries(
                                        EntryImporter.PortingOption.CloneAllDependencies,
                                        sourceEntry: resolvedClass,
                                        destPcc: _targetFilePackage,
                                        targetLinkEntry: GetClassContainer(cloneContainerName),
                                        shouldRelink: true,
                                        rop: cloneOptions,
                                        out IEntry clonedImportClass);

                                    if (clonedImportClass is ExportEntry clonedClassExport
                                        && clonedClassExport.GetDefaults() is ExportEntry clonedDefaults
                                        && clonedDefaults.idxLink != clonedClassExport.idxLink)
                                    {
                                        clonedDefaults.idxLink = clonedClassExport.idxLink;
                                    }

                                    break;
                                }
                                catch (Exception ex)
                                {
                                    MilanLog.Warning($"PoolingClassCompiler - could not clone '{resolvedClass.InstancedFullPath}', porting as import: {ex.Message}");
                                }
                            }

                            EntryImporter.GetOrAddCrossImportOrPackage(
                                importFullNameInstanced: sourceImport.InstancedFullPath,
                                sourcePcc: sourceEntryPackage,
                                destinationPCC: _targetFilePackage,
                                rop: relinkerOptions,
                                forcedLink: GetClassContainer(importContainerName).UIndex);

                            break;
                        }
                }
            }

            return UnrealScriptCompiler.CompileLooseClasses(
                targetPcc: _targetFilePackage,
                looseClasses: [new (targetExport.ObjectName, [new (@class, code)])],
                usop: ScriptOptions);
        }

        UnrealScriptOptionsPackage ScriptOptions => new ()
        {
            Cache = _cache,
            GamePathOverride = LMPGameRootPath,
            MissingObjectResolver = MilanShared.MissingObjectResolver,
            GetVTableFromDonor = MilanShared.GetVTableFromDonor,
            CustomFileResolver = (fileName, cache) =>
            {
                if (fileName.CaseInsensitiveEquals(MilanShared.MP_STARTUP_FILENAME))
                {
                    return MilanShared.GetMPCommonPackage();
                }

                if (LE3BaseFileNames.Contains(fileName))
                {
                    return null;
                }

                return MilanShared.LE3PackageResolver(fileName, cache);
            },
        };

        private static readonly HashSet<string> LE3BaseFileNames =
            new(FileLib.BaseFileNames(MEGame.LE3), StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Game root of the LMP install, which is the base game the compiled content actually runs against.
        /// Falls back to the LE3 SP install if LMP is not configured.
        /// </summary>
        private static string LMPGameRootPath
        {
            get
            {
                string? lmpRoot = MEDirectories.GetDefaultGamePath(MEGame.LMP);
                if (!string.IsNullOrEmpty(lmpRoot) && File.Exists(Path.Combine(MEDirectories.GetCookedPath(MEGame.LMP), "SFXGame.pcc")))
                {
                    return lmpRoot;
                }

                return MEDirectories.GetDefaultGamePath(MEGame.LE3);
            }
        }

        ExportEntry GetClassContainer(string name)
        {
            if (_classContainers.TryGetValue(name, out ExportEntry? existing))
            {
                return existing;
            }

            ExportEntry container = _targetFilePackage?.FindExport(name, "Package")
                ?? _targetFilePackage.CreatePackageExport(name);

            _classContainers[name] = container;
            return container;
        }

        static IEnumerable<string> GatherClassReferences(string classSource)
        {
            ArgumentNullException.ThrowIfNull(classSource);

            var tokens = Lexer.Lex(classSource).ToList();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (var i = 0; i < tokens.Count - 1; i++)
            {
                if (tokens[i + 1].Type != TokenType.NameLiteral)
                {
                    continue;
                }

                if (!string.Equals(tokens[i].Value, "class", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (seen.Add(tokens[i + 1].Value))
                {
                    yield return tokens[i + 1].Value;
                }
            }
        }
    }
}
