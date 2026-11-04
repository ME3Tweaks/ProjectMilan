using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal.BinaryConverters;

using ProjectMilan;
using ProjectMilanCore;

namespace ProjectMilan_ExtraContent.Reinforcements.Common
{
    internal static class ClonedClassRepair
    {
        /// <remarks>
        /// Single-player level packages export copies of some base-game classes
        /// (e.g. <c>SFXGameContent.SFXDamageType_BioticExplosion</c>) that were compiled
        /// against unpatched single-player base packages.
        /// <para/>
        /// LMP patches some base classes. For example, <c>SFXGame.SFXDamageType</c>
        /// gains a <c>GetNormalizedDamageExponent</c> virtual function, so a class cloned
        /// from a single-player package would have a stale <see cref="UClass.VirtualFunctionTable"/>
        /// and the running game would not be able to resolve the inherited virtual function on it
        /// which then crashes when the damage module calls it.
        /// <para/>
        /// The multiplayer kit packages on disk carry the patched copies of these classes. This pass re-aligns the
        /// cloned classes with those kit copies.
        /// </remarks>
        public static void AlignClonedClassVirtualFunctionTables(IMEPackage package, IEnumerable<IMEPackage> donorPackages)
        {
            Dictionary<string, ExportEntry> donorClasses = new(StringComparer.OrdinalIgnoreCase);
            foreach (IMEPackage donorPackage in donorPackages)
            {
                if (donorPackage is null)
                {
                    continue;
                }

                foreach (ExportEntry donorClass in donorPackage.Exports.Where(export => export.IsClass))
                {
                    donorClasses.TryAdd(donorClass.InstancedFullPath, donorClass);
                }
            }

            foreach (ExportEntry targetClass in package.Exports.Where(export => export.IsClass).ToList())
            {
                if (!donorClasses.TryGetValue(targetClass.InstancedFullPath, out ExportEntry? donorClass))
                {
                    continue;
                }

                UClass donorBinary = ObjectBinary.From<UClass>(donorClass);
                UClass targetBinary = ObjectBinary.From<UClass>(targetClass);
                int donorLength = donorBinary.VirtualFunctionTable.Length;
                int targetLength = targetBinary.VirtualFunctionTable.Length;

                if (donorLength <= targetLength)
                {
                    continue;
                }

                // Only touch classes whose existing table is an exact prefix of the donor's.
                // That means the only difference allowed is trailing virtual functions added to
                // the (patched) base classes since this copy was compiled.
                //
                // Anything else is a genuinely different layout and must not be rewritten blindly.
                bool matchesDonorPrefix = true;
                for (int i = 0; i < targetLength; i++)
                {
                    string? targetPath = GetEntryPath(package, targetBinary.VirtualFunctionTable[i]);
                    string? donorPath = GetEntryPath(donorClass.FileRef, donorBinary.VirtualFunctionTable[i]);
                    if (!string.Equals(targetPath, donorPath, StringComparison.OrdinalIgnoreCase))
                    {
                        matchesDonorPrefix = false;
                        break;
                    }
                }

                if (!matchesDonorPrefix)
                {
                    continue;
                }

                int[] newVirtualFunctionTable = new int[donorLength];
                Array.Copy(targetBinary.VirtualFunctionTable, newVirtualFunctionTable, targetLength);

                bool failed = false;

                for (int i = targetLength; i < donorLength; i++)
                {
                    IEntry? donorEntry = donorClass.FileRef.GetEntry(donorBinary.VirtualFunctionTable[i]);

                    if (donorEntry is null)
                    {
                        failed = true;
                        break;
                    }

                    IEntry? existing = (IEntry?)package.FindExport(donorEntry.InstancedFullPath)
                        ?? package.FindImport(donorEntry.InstancedFullPath);

                    newVirtualFunctionTable[i] = existing?.UIndex
                        ?? package.GetEntryOrAddImport(donorEntry.InstancedFullPath, donorEntry.ClassName).UIndex;
                }

                if (failed)
                {
                    MilanLog.Warning($"ClonedClassRepair -" +
                        $" could not align {targetClass.InstancedFullPath}:" +
                        $" an inherited virtual function could not be resolved.");
                    continue;
                }

                targetBinary.VirtualFunctionTable = newVirtualFunctionTable;
                targetClass.WriteBinary(targetBinary);

                MilanLog.Information($"ClonedClassRepair - " +
                    $"aligned {targetClass.InstancedFullPath} virtual function table " +
                    $"({targetLength} -> {donorLength} entries, from {donorClass.FileRef.FileNameNoExtension}).");
            }
        }

        private static string? GetEntryPath(IMEPackage package, int uIndex)
        {
            if (uIndex == 0)
            {
                return null;
            }
            return package.GetEntry(uIndex)?.InstancedFullPath;
        }
    }
}
