using LegendaryExplorerCore.Packages;

using ProjectMilan;

using ProjectMilanCore;

namespace ProjectMilan_ExtraContent.Reinforcements.Common
{
    public enum EKitClass
    {
        Adept,
        Soldier,
        Engineer,
        Sentinel,
        Infiltrator,
        Vanguard,
    }

    public enum EShieldsKind
    {
        Shields,
        Barrier,
    }

    public record struct KitBloodColor(byte R, byte G, byte B, byte A);

    public record struct KitMetadata
    {
        public string KitName { get; set; }
        public EKitClass KitClass { get; set; }
        public int ClassNameRef { get; set; }
        public int ClassDescRef { get; set; }
        public int ClassPrimaryDescRef { get; set; }
        public int ClassSecondaryDescRef { get; set; }
    }


    public abstract class KitBuildPipeline
    {
        public KitMetadata Metadata { get; protected set; }

        protected IMEPackage? CurrentFilePackage { get; set; }
        protected PackageCache? CurrentCache { get; set; }

        public void Execute(IMEPackage package, PackageCache cache)
        {
            CurrentFilePackage = package;
            CurrentCache = cache;

            try
            {
                ExecuteKit();
                InstallLocalShaderCache();
            }
            finally
            {
                CurrentFilePackage = null;
                CurrentCache = null;
            }
        }

        /// <summary>
        /// Kit-specific build steps.
        /// Current package and cache are available through
        /// <see cref="CurrentFilePackage"/> and <see cref="CurrentCache"/>.
        /// </summary>
        protected abstract void ExecuteKit();

        protected static string GetTemplateDirectory(string category) =>
            Path.Combine(MilanShared.ExtraContentPipelineRoot, "Reinforcements", "Templates", category);

        protected IMEPackage? OpenPackage(string path, ESourceExportOrigin origin, MEGame game)
        {
            if (MilanLocator.GetPath(path, origin) is string resolved)
            {
                return MilanLocator.OpenPackage(resolved, game, CurrentCache!);
            }

            return null;
        }

        protected void DeduplicateInstancedFullPaths()
        {
            if (CurrentFilePackage is not null)
            {
                var duplicatePaths = CurrentFilePackage.Exports
                    .Where(e => e.ClassName is not "Package")
                    .GroupBy(e => e.InstancedFullPath, StringComparer.OrdinalIgnoreCase)
                    .Where(g => g.Count() > 1);

                foreach (var duplicates in duplicatePaths)
                {
                    foreach (ExportEntry duplicate in duplicates.Skip(1))
                    {
                        string oldPath = duplicate.InstancedFullPath;
                        duplicate.ObjectName = CurrentFilePackage.GetNextIndexedName(duplicate.ObjectName.Instanced);
                        MilanLog.Warning($"DeduplicateInstancedFullPaths - '{oldPath}' renamed to '{duplicate.InstancedFullPath}'.");
                    }
                }
            }
        }

        protected virtual void InstallLocalShaderCache()
        {
            if (CurrentFilePackage is not null)
            {
                KitShaderCacheBuilder.InstallRefShaderMaps(CurrentFilePackage);
            }
        }
    }
}
