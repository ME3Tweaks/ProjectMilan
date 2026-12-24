using ProjectMilanCore.Lighting;

namespace ProjectMilan.Settings
{
    // This is an interface and not a base class because it forces everyone to have all variables defined in their 
    // settings class. If it was a base class, you could easily not see some variables.
    // As items are added please add them to all implementers with a default of false.

    public enum EModInstallPreference
    {
        /// <summary>
        /// Always ask with a 5 second timeout, defaulting to No
        /// </summary>
        Prompt,
        /// <summary>
        /// Always install, do not prompt
        /// </summary>
        Install,
        /// <summary>
        /// Don't install the mod, do not prompt
        /// </summary>
        NoInstall
    }

    /// <summary>
    /// Describes settings for running Project Milan
    /// </summary>
    public interface IMilanSettings : IStaticLightingSettings
    {
        #region Pathing
        /// <summary>
        /// The base output folder for Project Milan. It should point to a DLC_MOD_Milan folder - in game DLC dir, or in mod manager. Contents will be deleted.
        /// </summary>
        public string OutputModPath { get; set; }

        /// <summary>
        /// Directory containing the shared texture upscale workspace (the 'Extracted' folder), laid out as &lt;PackageName&gt;\&lt;RestOfMemoryPath&gt;_0x&lt;CRC&gt;.[tga|dds|png].
        /// If this is null the Upscale pipeline will not run, even if <see cref="RunUpscalePipeline"/> is true.
        /// </summary>
        public string TextureSyncFolder { get; set; }
        #endregion

        #region Content pipelines
        /// <summary>
        /// If persistent classes should be built. You almost always want this on.
        /// </summary>
        bool RunMPCommonPipeline { get; set; }

        /// <summary>
        /// If the NonStartup pipeline should run - things like horde VO, objectives, etc. You typically will need this for MP to work.
        /// </summary>
        bool RunNonStartupPipeline { get; set; }

        /// <summary>
        /// If material donors should be built, to fix things like level, kits, and particle effects
        /// </summary>
        bool RunDonorBuildPipeline { get; set; }

        /// <summary>
        /// If Retaliation enemies should be ported that require custom changes
        /// </summary>
        bool RunMP4EnemiesPipeline { get; set; }

        /// <summary>
        /// If multiplayer archetype kits should be built
        /// </summary>
        bool RunKitsPipeline { get; set; }

        /// <summary>
        /// If multiplayer maps should be built
        /// </summary>
        bool RunLevelsPipeline { get; set; }

        /// <summary>
        /// If MP DLC weapons should be built (they have different code than SP)
        /// </summary>
        bool RunWeaponsPipeline { get; set; }

        /// <summary>
        /// If Rejection enemies content should be built
        /// </summary>
        bool RunRejectionPipeline { get; set; }

        /// <summary>
        /// If Redemption map content should be built
        /// </summary>
        bool RunRedemptionPipeline { get; set; }

        /// <summary>Apply property-only fixes from Pipelines/AssetFixes to generated packages.</summary>
        bool RunAssetFixPipeline { get; set; }

        /// <summary>
        /// If the Conformance pipeline should be run. This doesn't matter that much in local play; but is mandatory for network play
        /// </summary>
        bool RunConformancePipeline { get; }

        /// <summary>
        /// If Mod Manager (a debug build) should be driven at the end of the build to make a base install and generate the
        /// slash manifest for it. Production builds always do this.
        /// </summary>
        bool RunSlashPipeline { get; set; }


        /// <summary>
        /// Location of ff-dec.exe (JPEXS Decompiler). Generally you don't need to set this as it should be detected automatically. <br/>
        /// If null, will attempt to fetch the path from the registry.
        /// </summary>
        string CustomFFDecPath { get; set; }

        #endregion

        #region Content cleanup and optimization
        /// <summary>
        /// If audio should be extracted and converted for use in the resulting mod
        /// </summary>
        bool RunAudioPipeline { get; set; }

        /// <summary>
        /// If texture upscales from <see cref="TextureSyncFolder"/> should be installed over the ported textures.
        /// Requires <see cref="TextureSyncFolder"/> to be set. This runs as part of the texture pipeline, so it does nothing unless
        /// <see cref="RunTexturePipeline"/> is also on.
        /// </summary>
        bool RunUpscalePipeline { get; set; }

        /// <summary>
        /// If TFC data should be built for the resulting mod
        /// </summary>
        bool RunTexturePipeline { get; set; }
        /// <summary>
        /// If packages should be reconstructed at the end of pipelines to be more vanilla-organized.
        /// </summary>
        bool RunResynthesis { get; set; }

        /// <summary>
        /// If shaders should be compiled with the offline compiler and installed
        /// </summary>
        bool RunShaderPipeline { get; set; }

        /// <summary>
        /// Folder of decooked LE3 packages. Cooked materials are always stripped, so the shader pipeline compiles
        /// every material from its decooked copy here (the decooker skips EngineMaterials).
        /// </summary>
        string DecookedLE3Path => null;

        /// <summary>
        /// Folder of decooked LE1 packages, for materials from LE1
        /// </summary>
        string DecookedLE1Path => null;
        #endregion

        #region Performance tuning
        /// <summary>
        /// Maximum number of threads to run. Tune to your system.
        /// </summary>
        int MaxThreads { get; set; }

        /// <summary>
        /// If the mod folder should not be deleted
        /// </summary>
        bool DontDeleteModFolder { get; set; }


        /// <summary>
        /// Makes a copy of the compiled game files after the NonStartup pipeline has finished; when building, if you restore a checkpoint, it will copy them and skip the first few pipelines.
        /// </summary>
        bool UseCheckpointSystem { get; set; }

        /// <summary>
        /// The folder to copy the checkpoint to.
        /// </summary>
        string CheckpointFolder { get; set; }

        EModInstallPreference ModInstallPreference { get; set; }

        #endregion
    }
}
