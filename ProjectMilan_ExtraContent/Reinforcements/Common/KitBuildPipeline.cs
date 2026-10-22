using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.UnrealScript;
using LegendaryExplorerCore.UnrealScript.Lexing;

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

        public abstract void Execute(IMEPackage package, PackageCache cache);

        protected IMEPackage? OpenPackage(string path, ESourceExportOrigin origin, MEGame game)
        {
            if (MilanLocator.GetPath(path, origin) is string resolved)
            {
                return MilanLocator.OpenPackage(resolved, game, CurrentCache!);
            }

            return null;
        }

        protected static string GetTemplateDirectory(string category) =>
            Path.Combine(MilanShared.ExtraContentPipelineRoot, "Reinforcements", "Templates", category);

        // TODO: ...
    }
}
