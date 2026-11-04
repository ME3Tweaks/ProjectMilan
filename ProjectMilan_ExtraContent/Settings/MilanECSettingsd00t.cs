
using ProjectMilanCore;

namespace ProjectMilan_ExtraContent.Settings
{
    // Settings for d00t's system build
    internal class MilanECSettingsd00t : IMilanECSettings
    {
        public string OutputModPathREJECTS { get; set; } = @$"E:\Milan\_Library\LMP\Legendary Edition Multiplayer Dev\{MilanShared.REJECTS_DLC_NAME}";
        public string OutputModPathREDEMPTION { get; set; } = @$"E:\Milan\_Library\LMP\Legendary Edition Multiplayer Dev\{MilanShared.REDEMPTION_DLC_NAME}";
        public string OutputModPathREINFORCEMENTS { get; set; } = @$"E:\Milan\_Library\LMP\Project Milan - Reinforcements Pack\{MilanShared.REINFORCEMENTS_DLC_NAME}";
        public bool RunRejectionPipeline { get; set; } = false;
        public bool RunRedemptionPipeline { get; set; } = false;
        public bool RunReinforcementsPipeline { get; set; } = true;

        public bool RunAudioPipeline { get; set; } = true;
        public bool RunTexturePipeline { get; set; } = true;
        public bool RunResynthesis { get; set; } = true;

        public int MaxThreads { get; set; } = 16;
        public bool DontDeleteModFolder { get; set; } = false;
    }
}