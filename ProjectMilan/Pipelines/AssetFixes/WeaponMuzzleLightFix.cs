using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Packages.CloningImportingAndRelinking;
using LegendaryExplorerCore.Unreal;
using LegendaryExplorerCore.Unreal.BinaryConverters;
using LegendaryExplorerCore.Unreal.ObjectInfo;
using ProjectMilanCore;

namespace ProjectMilan.Pipelines;

/// <summary>
/// Gives every SFXWeapon class default in the mod its own MuzFlashLight0 subobject.
/// </summary>
/// <remarks>
/// ME3's DLC cooks left some weapon class default objects without one. When instantiated, they can take the class defaults,
/// and when GC runs, it can end up destroying the parent, which if reused, will crash the game.
/// This is a change made in LE3 by BioWare
/// </remarks>
internal static class WeaponMuzzleLightFix
{
    private const string LogCategory = "MILAN-MuzzleLight";
    private const string LightName = "MuzFlashLight0";
    private const string LightProperty = "LC_MuzzleFlashLight";
    private const string WeaponBaseClass = "SFXWeapon";

    // Flags of vanilla component subobjects (e.g. Default__SFXWeapon_AI_Ravager.MuzFlashLight0)
    private const UnrealFlags.EObjectFlags FallbackLightFlags = (UnrealFlags.EObjectFlags)0x0007000400000000;

    public static void Run(string outputModPath)
    {
        using var cache = MilanShared.GetMPCommonTieredPackageCache().ChainNewCache(debugName: "Muzzle light fix cache");
        var weaponClassCache = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
        var files = Directory.EnumerateFiles(outputModPath, "*.pcc", SearchOption.AllDirectories).Order(StringComparer.OrdinalIgnoreCase).ToList();

        var fixedCdoPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var targetFiles = new List<string>();
        foreach (var file in files)
        {
            using var header = MEPackageHandler.UnsafePartialLoad(file, _ => false);
            bool any = false;
            foreach (var cdo in FindCandidates(header, cache, weaponClassCache))
            {
                fixedCdoPaths.Add(cdo.InstancedFullPath);
                any = true;
            }
            if (any)
            {
                targetFiles.Add(file);
            }
        }

        int addedLights = 0, changedPackages = 0;
        foreach (var file in targetFiles)
        {
            using var package = MEPackageHandler.OpenMEPackage(file, forceLoadFromDisk: true);
            int added = 0;
            // Parents first, so a same-file child archetypes the parent's new light
            foreach (var cdo in FindCandidates(package, cache, weaponClassCache).OrderBy(e => ArchetypeDepth(e)))
            {
                if (AddLight(package, cdo, fixedCdoPaths, cache))
                {
                    added++;
                }
            }
            if (added > 0)
            {
                package.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
                MilanShared.RefreshMilanFiles = true;
                changedPackages++;
                addedLights += added;
            }
        }
        MilanLog.Information($"Added {addedLights} weapon muzzle lights in {changedPackages} packages ({fixedCdoPaths.Count} distinct class defaults)", customPrefix: LogCategory);
    }

    /// <summary>
    /// Weapon class defaults in this package that have no MuzFlashLight0 subobject of their own
    /// </summary>
    private static IEnumerable<ExportEntry> FindCandidates(IMEPackage package, PackageCache cache, Dictionary<string, bool> weaponClassCache)
    {
        var lightParents = package.Exports.Where(e => e.ObjectName.Instanced == LightName).Select(e => e.idxLink).ToHashSet();
        return package.Exports.Where(e => e.IsDefaultObject && !lightParents.Contains(e.UIndex) && IsWeaponClass(e.Class, cache, weaponClassCache)).ToList();
    }

    private static bool IsWeaponClass(IEntry? classEntry, PackageCache cache, Dictionary<string, bool> weaponClassCache)
    {
        if (classEntry is null)
        {
            return false;
        }
        string path = classEntry.InstancedFullPath;
        if (weaponClassCache.TryGetValue(path, out bool known))
        {
            return known;
        }

        bool result;
        if (classEntry.ObjectName.Name == WeaponBaseClass)
        {
            result = true;
        }
        else if (classEntry is ExportEntry classExport)
        {
            result = IsWeaponClass(classExport.SuperClass, cache, weaponClassCache);
        }
        else if (GlobalUnrealObjectInfo.GetClasses(MEGame.LE3).ContainsKey(classEntry.ObjectName.Name))
        {
            // Basegame classes are in the class DB
            result = GlobalUnrealObjectInfo.IsA(classEntry.ObjectName.Name, WeaponBaseClass, MEGame.LE3);
        }
        else
        {
            var resolved = EntryImporter.ResolveImport((ImportEntry)classEntry, cache, fileResolver: MilanShared.LE3PackageResolver);
            result = resolved is not null && IsWeaponClass(resolved, cache, weaponClassCache);
        }
        weaponClassCache[path] = result;
        return result;
    }

    private static int ArchetypeDepth(ExportEntry cdo)
    {
        int depth = 0;
        for (IEntry? e = cdo.Archetype;e is ExportEntry parent; e = parent.Archetype)
        {
            depth++;
        }
        return depth;
    }

    /// <summary>
    /// Adds a light component to the class defaults
    /// </summary>
    /// <param name="package"></param>
    /// <param name="cdo"></param>
    /// <param name="fixedCdoPaths"></param>
    /// <param name="cache"></param>
    /// <returns></returns>
    private static bool AddLight(IMEPackage package, ExportEntry cdo, HashSet<string> fixedCdoPaths, PackageCache cache)
    {
        var props = cdo.GetProperties();
        if (props.GetProp<ObjectProperty>(LightProperty) is { } explicitLight)
        {
            MilanLog.Information($"{package.FileNameNoExtension}: {cdo.InstancedFullPath} sets {LightProperty} = {explicitLight.ResolveToEntry(package)?.InstancedFullPath ?? "None"}, skipping", customPrefix: LogCategory);
            return false;
        }

        var template = GetParentTemplate(package, cdo, fixedCdoPaths, cache);
        if (template is null)
        {
            return false;
        }

        var lightClass = package.GetEntryOrAddImport("Engine.PointLightComponent", "Class", "Engine");
        var sibling = package.Exports.FirstOrDefault(e => e.idxLink == cdo.UIndex && e.ClassName.EndsWith("Component", StringComparison.Ordinal));

        var prePropBinary = new byte[16];
        BitConverter.TryWriteBytes(prePropBinary.AsSpan(4), package.FindNameOrAdd(LightName));
        var light = new ExportEntry(package, cdo, LightName, prePropBinary)
        {
            Class = lightClass,
            Archetype = template,
            ObjectFlags = sibling?.ObjectFlags ?? FallbackLightFlags,
            ExportFlags = cdo.ExportFlags,
        };
        package.AddExport(light);
        light.WriteBinary(ObjectBinary.Create(lightClass.ObjectName.Name, package.Game));

        props.AddOrReplaceProp(new ObjectProperty(light, LightProperty));
        cdo.WriteProperties(props);

        if (cdo.Class is ExportEntry classExport)
        {
            var classBinary = ObjectBinary.From<UClass>(classExport);
            classBinary.ComponentNameToDefaultObjectMap.Add(new NameReference(LightName), light.UIndex);
            classExport.WriteBinary(classBinary);
        }
        else
        {
            MilanLog.Warning($"{package.FileNameNoExtension}: {cdo.InstancedFullPath} has no class export, ComponentNameToDefaultObjectMap not updated", customPrefix: LogCategory);
        }

        MilanLog.Information($"{package.FileNameNoExtension}: added {light.InstancedFullPath} (archetype {template.InstancedFullPath})", customPrefix: LogCategory);
        return true;
    }

    /// <summary>
    /// Gets the parent defaults' MuzFlashLight0
    /// </summary>
    private static IEntry? GetParentTemplate(IMEPackage package, ExportEntry cdo, HashSet<string> fixedCdoPaths, PackageCache cache)
    {
        var parentCdo = cdo.Archetype;
        if (parentCdo is null)
        {
            MilanLog.Warning($"{package.FileNameNoExtension}: {cdo.InstancedFullPath} has no archetype, skipping", customPrefix: LogCategory);
            return null;
        }
        string templatePath = $"{parentCdo.InstancedFullPath}.{LightName}";

        if (parentCdo is ExportEntry)
        {
            var local = package.FindExport(templatePath);
            if (local is null)
            {
                MilanLog.Warning($"{package.FileNameNoExtension}: parent {parentCdo.InstancedFullPath} has no {LightName}, skipping {cdo.InstancedFullPath}", customPrefix: LogCategory);
            }
            return local;
        }

        if (!fixedCdoPaths.Contains(parentCdo.InstancedFullPath))
        {
            var resolvedParent = EntryImporter.ResolveImport((ImportEntry)parentCdo, cache, fileResolver: MilanShared.LE3PackageResolver);
            if (resolvedParent?.FileRef.FindExport(templatePath) is null)
            {
                MilanLog.Warning($"{package.FileNameNoExtension}: could not find {templatePath}, skipping {cdo.InstancedFullPath}", customPrefix: LogCategory);
                return null;
            }
        }
        return package.GetEntryOrAddImport(templatePath, "PointLightComponent", "Engine");
    }
}
