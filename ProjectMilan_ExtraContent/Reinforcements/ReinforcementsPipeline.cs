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

            MilanShared.MoveTexturesToTFC("Textures", MilanShared.REINFORCEMENTS_DLC_NAME, false, @"MILANEC-TFC");
            ExtraContentStorage.CompactTFC(EExtraContent.Reinforcements, false);
            ExtraContentStorage.CompactAFC(EExtraContent.Reinforcements);

            MilanLicensee.RunPipeline(MilanPipelinesShared.OutputModPath);

            ExtraContentStorage.SaveContent();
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
            Execute(@params, new VanguardProtheanKitBuildPipeline());

            //KitBuild.WithLE3Base(new KitBuildParams() {
            //    KitName = "VanguardProthean",
            //    KitClass = EKitClass.Vanguard,
            //    ClassNameRef = 90000200,
            //    ClassDescRef = 90000201,
            //    ClassPrimaryDescRef = 90000202,
            //    ClassSecondaryDescRef = 90000203,
            //    BloodColor = new (105, 105, 2, 100),  // TODO: Adjust later.
            //    PowerClasses = [
            //        new ()
            //        {
            //            Package = "CookedPCConsole/Kits/Asari_Sentinel_MP.pcc",
            //            Export = "SFXGameContentDLC_Shared.SFXPowerCustomActionMP_AnnihilationSphere_Shared",
            //            Origin = ESourceExportOrigin.Milan,
            //        },
            //        new ()
            //        {
            //            Package = "CookedPCConsole/Kits/TurianFemale_Vanguard_MP.pcc",
            //            Export = "SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_BioticFocus",
            //            Origin = ESourceExportOrigin.Milan,
            //        },
            //        new ()
            //        {
            //            Package = "CookedPCConsole/Kits/AsariCommando_Adept_MP.pcc",
            //            Export = "SFXGameMPContent.SFXPowerCustomActionMP_Reave",
            //            Origin = ESourceExportOrigin.Milan,
            //        },
            //        new ()
            //        {
            //            Package = "CookedPCConsole/Kits/Collector_Adept_MP.pcc",
            //            Export = "SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_CollectorPassive",
            //            Origin = ESourceExportOrigin.Milan,
            //        },
            //        new ()
            //        {
            //            Package = "CookedPCConsole/Kits/Collector_Adept_MP.pcc",
            //            Export = "SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_ProtheanMeleePassive",
            //            Origin = ESourceExportOrigin.Milan,
            //        },
            //    ],
            //    DefaultWeapons = [
            //        new ()
            //        {
            //            Package = "CookedPCConsole/SFXWeapon_AssaultRifle_Avenger.pcc",
            //            Export = "SFXGameContent.SFXWeapon_AssaultRifle_Avenger",
            //            Origin = ESourceExportOrigin.LE3,
            //        },
            //        new ()
            //        {
            //            Package = "CookedPCConsole/SFXWeapon_Pistol_Predator.pcc",
            //            Export = "SFXGameContent.SFXWeapon_Pistol_Predator",
            //            Origin = ESourceExportOrigin.LE3,
            //        },
            //    ],
            //    CustomActionsSource = new ()
            //    {
            //        Package = "CookedPCConsole/Kits/Asari_Adept_MP.pcc",
            //        Export = "SFXGameMPContent.Default__SFXCharacterClassMP_Adept_Asari",
            //        Origin = ESourceExportOrigin.Milan,
            //    },
            //    CustomActionOverrides = new ()
            //    {
            //        [58] = new ()
            //        {
            //            Package = "CookedPCConsole/Kits/Collector_Adept_MP.pcc",
            //            Export = "SFXGameContentDLC_CON_MP5.SFXCustomAction_ProtheanMeleeOne",
            //            Origin = ESourceExportOrigin.Milan,
            //        },
            //    },
            //    MaxHealth = 500,
            //    MaxShields = 750,
            //    ShieldsKind = EShieldsKind.Barrier,
            //    SFXPawnArchetype = new()
            //    {
            //        Package = "CookedPCConsole/BioH_Prothean_00.pcc",
            //        Export = "TheWorld.PersistentLevel.SFXPawn_Prothean_1",
            //        Origin = ESourceExportOrigin.LE3,
            //    },
            //    SFXStuntActorArchetype = new()
            //    {
            //        Package = "CookedPCConsole/BioH_Prothean_00.pcc",
            //        Export = "Char_Henchmen.Archetypes.Prothean.VariantA.ProtheanA_Conversation",
            //        Origin = ESourceExportOrigin.LE3,
            //    },
            //}, @params.Cache);
        }

        private static void Execute(ReinforcementsParams @params, KitBuildPipeline pipeline)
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
    }
}
