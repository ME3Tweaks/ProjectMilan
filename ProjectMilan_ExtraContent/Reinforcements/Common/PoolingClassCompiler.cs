using LegendaryExplorerCore.Gammtek.Extensions;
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

        public void AddSourcePackage(IMEPackage package) => _sourcePackages.Add(package);
        public void ClearSourcePackages() => _sourcePackages.Clear();

        public MessageLog Compile(string @class, string code, ExportEntry targetExport, IEnumerable<string>? extraClassRefs = null)
        {
            List<string> classReferences = GatherClassReferences(code).ToList();
            if (extraClassRefs is not null) classReferences.AddRange(extraClassRefs);

            foreach (string classReference in classReferences)
            {
                if (_targetFilePackage.Exports.Any(e => e.ObjectName == classReference)
                    || _targetFilePackage.Imports.Any(i => i.ObjectName == classReference))
                {
                    continue;
                }

                IMEPackage? provider = null;
                IEntry? sourceEntry = null;

                foreach (IMEPackage sourcePackage in _sourcePackages)
                {
                    sourceEntry =
                        (IEntry?)sourcePackage.Exports.FirstOrDefault(e => e.ObjectName == classReference)
                            ?? sourcePackage.Imports.FirstOrDefault(i => i.ObjectName == classReference);

                    if (sourceEntry is null)
                    {
                        continue;
                    }

                    provider = sourcePackage;
                    break;
                }

                if (sourceEntry is null || provider is null)
                {
                    MilanLog.Warning($"PoolingClassCompiler - no source package provides '{classReference}'; it will not be linked.");
                    continue;
                }

                MilanLog.Information($"PoolingClassCompiler - relinking '{classReference}' from {provider.FileNameNoExtension} as {(sourceEntry is ExportEntry ? "export" : "import")}.");

                RelinkerOptionsPackage relinkerOptions = new (_cache)
                {
                    TargetGameDonorDB = MilanShared.LE3ObjectDB,
                    DestinationCustomImportFileResolver = MilanShared.LE3PackageResolver,
                    PortExportsAsImportsWhenPossible = false,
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
                            int separator = importContainerName.IndexOf('.');

                            if (separator >= 0)
                            {
                                importContainerName = importContainerName[..separator];
                            }

                            if (string.IsNullOrWhiteSpace(importContainerName))
                            {
                                importContainerName = targetExport.ObjectName.Instanced;
                            }

                            EntryImporter.GetOrAddCrossImportOrPackage(
                                sourceImport.InstancedFullPath,
                                sourcePcc: provider,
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
            MissingObjectResolver = MilanShared.MissingObjectResolver,
            GetVTableFromDonor = MilanShared.GetVTableFromDonor,
            CustomFileResolver = (fileName, cache) =>
                fileName.CaseInsensitiveEquals(MilanShared.MP_STARTUP_FILENAME)
                    ? MilanShared.GetMPCommonPackage()
                    : MilanShared.LE3PackageResolver(fileName, cache),
        };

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
