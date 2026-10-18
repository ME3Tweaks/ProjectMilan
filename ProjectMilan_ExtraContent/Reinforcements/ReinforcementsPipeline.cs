using ProjectMilan_ExtraContent.Shared;
using ProjectMilanCore;

namespace ProjectMilan_ExtraContent.Reinforcements
{
    internal class ReinforcementsParams
    {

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

            // In EC we should move textures to TFC as well as compact them
            MilanShared.MoveTexturesToTFC("Textures", MilanShared.REINFORCEMENTS_DLC_NAME, false, @"MILANEC-TFC");
            ExtraContentStorage.CompactTFC(EExtraContent.Reinforcements, false); // Pull textures
            ExtraContentStorage.CompactAFC(EExtraContent.Reinforcements);

            // Convert the licensee version on packages.
            MilanLicensee.RunPipeline(MilanPipelinesShared.OutputModPath);

            ExtraContentStorage.SaveContent();
        }

        /// <summary>
        /// Runs the pipeline, assuming folder is already prepared for mod use. This is what is called by Project Milan's main project.
        /// </summary>
        public static void RunPipeline()
        {
            Directory.CreateDirectory(CookedPCFolder);
            InternalRunPipeline(new ReinforcementsParams());
            MilanPipelinesShared.CommitConfigBundle();
        }

        private static void InternalRunPipeline(ReinforcementsParams @params)
        {

        }
    }
}
