using ProjectMilan.Utility;

using LegendaryExplorerCore.Packages;

using ProjectMilan_ExtraContent.Reinforcements.Common;
using ProjectMilan_ExtraContent.Shared;

using ProjectMilanCore;
using ProjectMilan_ExtraContent.Reinforcements.Kits;

namespace ProjectMilan_ExtraContent.Reinforcements
{
    internal class ReinforcementsParams
    {
        public required PackageCache Cache { get; set; }
    };

    public static class ReinforcementsPipeline
    {
        private static string CookedPCFolder => Path.Combine(MilanPipelinesShared.OutputModPath, "CookedPCConsole");

        /// <summary>
        /// Prepares the mod folder and then runs the pipeline. Runs when you are only building EC.
        /// </summary>
        public static void RunPipelineEC()
        {
            ExtraContentStorage.PrepareContent(EExtraContent.Reinforcements);

            RunPipeline();

            SharedECPipelines.MergeConfig(EExtraContent.Reinforcements);
            MilanPipelinesShared.LoadConfigBundle();

            MilanShared.MoveTexturesToTFC("Textures", MilanShared.REINFORCEMENTS_DLC_NAME, false, @"MILANEC-TFC");
            ExtraContentStorage.CompactTFC(EExtraContent.Reinforcements, false);
            ExtraContentStorage.CompactAFC(EExtraContent.Reinforcements);

            MilanLicensee.RunPipeline(MilanPipelinesShared.OutputModPath);
            ExtraContentStorage.SaveContent(mergeStaticTLK: true);
        }

        /// <summary>
        /// Runs the pipeline, assuming folder is already prepared for mod use. This is what is called by Project Milan's main project.
        /// </summary>
        public static void RunPipeline()
        {
            Directory.CreateDirectory(CookedPCFolder);

            using MilanPackageCache cache = new () { DebugName = "Reinforcements source cache" };
            InternalRunPipeline(new ReinforcementsParams() { Cache = cache });

            MilanPipelinesShared.CommitConfigBundle();
        }

        private static void InternalRunPipeline(ReinforcementsParams @params)
        {
            VanguardProtheanKitBuildPipeline pipeline = new();

            {
                var outPath = Path.Combine(Program.Settings.OutputModPathREINFORCEMENTS, @"CookedPCConsole");
                Directory.CreateDirectory(outPath);

                var outPackagePath = Path.Combine(outPath, pipeline.Metadata.KitName + ".pcc");
                var outPackage = MEPackageHandler.CreateAndOpenPackage(outPackagePath, MEGame.LE3);

                outPackage.LECLTagData.ImportHintFiles.Add(MilanShared.MP_STARTUP_FILENAME);
                outPackage.LECLTagData.IsPostLoadFile = false;

                pipeline.Execute(outPackage, @params.Cache);

                outPackage.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
            }

            KitImageUtils.RegisterKitImage(pipeline.Metadata.KitName);
            KitImageUtils.SavePackage();
        }
    }
}
