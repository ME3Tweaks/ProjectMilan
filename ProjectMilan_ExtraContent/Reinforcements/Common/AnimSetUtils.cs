using LegendaryExplorerCore.Helpers;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal;
using LegendaryExplorerCore.Unreal.BinaryConverters;

using ProjectMilan;

using ProjectMilanCore;

namespace ProjectMilan_ExtraContent.Reinforcements.Common;


public static class AnimSetUtils
{
    private static bool ExportIsBioAnimSetData(ExportEntry export)
        => export.ClassName == "BioAnimSetData";

    /// <summary>
    /// Repoints <c>m_pBioAnimSetData</c> references,
    /// including dynamic sets, static anim sets and anim sequences,
    /// at one copy per object name.
    /// <para/>
    /// Whenever BIOP_MP_COMMON has the original, an import of it is used.
    /// Otherwise, animsets stay local (as a single object within the package).
    /// </summary>
    /// <remarks>
    /// Engine creates transient <c>G_DYN_*</c> sets from those objects, so a local copy
    /// with the same name but a different pointer makes <c>UBioDynamicAnimSet::MergeInDynamicSet</c>
    /// assert with "cannot merge animsets with different data pointers".
    /// </remarks>
    public static void DeduplicateAnimSetData(IMEPackage package)
    {
        List<ExportEntry> localAnimSetDataExports = [.. package.Exports.Where(ExportIsBioAnimSetData)];

        if (localAnimSetDataExports.IsEmpty())
        {
            return;
        }

        Dictionary<string, ExportEntry> commonLookup = new(StringComparer.OrdinalIgnoreCase);
        foreach (ExportEntry export in MilanShared.GetMPCommonPackage().Exports.Where(ExportIsBioAnimSetData))
        {
            commonLookup.TryAdd(export.ObjectName.Instanced, export);
        }

        // Populate the single canonical entry table.
        Dictionary<string, IEntry> canonicalLookup = new(StringComparer.OrdinalIgnoreCase);
        foreach (ExportEntry export in localAnimSetDataExports)
        {
            if (commonLookup.TryGetValue(export.ObjectName.Instanced, out ExportEntry? commonExport))
            {
                canonicalLookup[export.ObjectName.Instanced] = 
                    CreateImportIfNotExists(package, commonExport.InstancedFullPath, "BioAnimSetData");
            }
            else
            {
                // If the BioAnimSetData is not in MPCommon, use the local export.
                canonicalLookup[export.ObjectName.Instanced] = export;
            }
        }

        int countRepointed = 0;
        int countRemoved = 0;

        // Repoint BioAnimSetData references and prune stale imports.
        {
            foreach (ExportEntry export in package.Exports.ToList())
            {
                try
                {
                    PropertyCollection properties = export.GetProperties();

                    if (properties.GetProp<ObjectProperty>("m_pBioAnimSetData") is ObjectProperty dataReference
                        && package.GetEntry(dataReference.Value) is ExportEntry dataExport
                        && canonicalLookup.TryGetValue(dataExport.ObjectName.Instanced, out IEntry? canonical)
                        && canonical != dataExport)
                    {
                        properties.AddOrReplaceProp(new ObjectProperty(canonical, "m_pBioAnimSetData"));
                        export.WriteProperties(properties);
                        countRepointed++;
                    }
                }
                catch
                {
                    // ...
                }
            }

            foreach (ExportEntry export in localAnimSetDataExports)
            {
                if (canonicalLookup[export.ObjectName.Instanced] is ImportEntry)
                {
                    EntryPruner.TrashEntryAndDescendants(export);
                    countRemoved++;
                }
            }
        }

        MilanLog.Information($"DeduplicateAnimSetData -" +
            $" repointed {countRepointed} anim data reference(s)," +
            $" removed {countRemoved} local copy(ies) =>" +
            $" {canonicalLookup.Count} canonical object(s)");
    }

    /// <summary>
    /// Creates or reuses an import of a seek free object under a local package export.
    /// </summary>
    private static IEntry CreateImportIfNotExists(IMEPackage package, string fullPath, string className)
    {
        string parentPath = string.Empty;
        string objectName = fullPath;

        int separator = fullPath.LastIndexOf('.');
        if (separator > 0)
        {
            parentPath = fullPath[..separator];
            objectName = fullPath[(separator + 1)..];
        }

        ExportEntry? parent = null;
        if (!string.IsNullOrEmpty(parentPath))
        {
            parent = package.FindExport(parentPath, "Package")
                ?? package.CreatePackageExport(parentPath);
        }

        ImportEntry? existingImport = package.Imports.FirstOrDefault(i =>
        {
            return i.ObjectName == objectName
                && i.ClassName == className
                && (parent is null || i.idxLink == parent.UIndex);
        });

        if (existingImport is not null)
        {
            return existingImport;
        }
        else
        {
            ImportEntry import = new(package, parent?.UIndex ?? 0, objectName)
            {
                ClassName = className,
                PackageFile = "Engine",
            };

            package.AddImport(import);
            return import;
        }
    }

    /// <summary>
    /// Renames every AnimSet's <c>m_nmOrigSetName</c> to <c>(kitName)_(original)</c>.
    /// </summary>
    public static void MakeAnimSetNamesUnique(IMEPackage package, string kitName)
    {
        int countRenamed = 0;

        foreach (ExportEntry animSet in package.Exports.Where(e => e.ClassName is "BioDynamicAnimSet" or "AnimSet"))
        {
            try
            {
                PropertyCollection properties = animSet.GetProperties();

                if (properties.GetProp<NameProperty>("m_nmOrigSetName") is NameProperty originalName)
                {
                    string newSetName = $"{kitName}_{originalName.Value.Instanced}";
                    properties.AddOrReplaceProp(new NameProperty(newSetName, "m_nmOrigSetName"));
                    animSet.WriteProperties(properties);
                    countRenamed++;
                }
            }
            catch
            {
                // ...
            }
        }

        MilanLog.Information($"MakeDynamicSetNamesUnique - renamed {countRenamed} AnimSet(s)");
    }
}
