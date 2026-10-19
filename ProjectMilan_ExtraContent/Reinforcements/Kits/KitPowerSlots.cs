using System.Collections.Frozen;
using ProjectMilan_ExtraContent.Reinforcements.Common;

namespace ProjectMilan_ExtraContent.Reinforcements.Kits
{
    /// <summary>
    /// Maps <c>PowerCustomActionClasses</c> slots to the power classes that can occupy them.
    /// </summary>
    public static class KitPowerSlots
    {
        /// <summary>
        /// Power classes per <c>PowerCustomActionClasses</c> slot.
        /// Slots with no known power are empty.
        /// </summary>
        public static readonly SourceExportPath[][] PowerSlots;

        /// <summary>
        /// Lookup for power slot index within <c>PowerCustomActionClasses</c> by export name (case-insensitive).
        /// </summary>
        public static readonly FrozenDictionary<string, int> PowerSlotIndices;

        static KitPowerSlots()
        {
            var slots = new SourceExportPath[71][];

            for (var i = 0; i < slots.Length; i++)
            {
                slots[i] = [];
            }

            slots[1] =
            [
                new () { Package = @"CookedPCConsole/Kits/AsariCommando_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_Reave_Asari", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Drell_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Reave", Origin = ESourceExportOrigin.Milan },
            ];

            slots[2] =
            [
                new () { Package = @"CookedPCConsole/Kits/Asari_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Throw", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_Throw_N7", Origin = ESourceExportOrigin.Milan },
            ];

            slots[3] =
            [
                new () { Package = @"CookedPCConsole/Kits/AsariCommando_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_Pull_Asari", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Drell_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Pull", Origin = ESourceExportOrigin.Milan },
            ];

            slots[4] =
            [
                new () { Package = @"CookedPCConsole/Kits/Cerberus_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Singularity", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/KroganWarlord_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_TechHammerModal", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Merc_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_MercBowModalTwo", Origin = ESourceExportOrigin.Milan },
            ];

            slots[5] =
            [
                new () { Package = @"CookedPCConsole/Kits/Asari_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Warp", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7Turian_Soldier_MP.pcc", Export = @"SFXGameContentDLC_CON_MP4.SFXPowerCustomActionMP_JetPackCharge", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Volus_Adept2_MP.pcc", Export = @"SFXGameContentDLC_CON_MP4.SFXPowerCustomActionMP_BioticOrbs", Origin = ESourceExportOrigin.Milan },
            ];

            slots[6] =
            [
                new () { Package = @"CookedPCConsole/Kits/Batarian_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_Shockwave_Batarian", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Geth_Soldier_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_Flamer_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Fembot_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_SnapFreeze", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Shockwave", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Vorcha_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP2.SFXPowerCustomActionMP_Flamer", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_ElectricSlash", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Soldier_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomAction_MissileLauncher", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_CryoCone", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Vanguard_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_SonicSlash", Origin = ESourceExportOrigin.Milan },
            ];

            slots[7] =
            [
                new () { Package = @"CookedPCConsole/Kits/Asari_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Stasis", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Collector_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_SeekerSwarm", Origin = ESourceExportOrigin.Milan },
            ];

            slots[10] =
            [
                new () { Package = @"CookedPCConsole/Kits/Krogan_Adept_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_Barrier_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Krogan_Vanguard_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_Barrier_KroganVanguard", Origin = ESourceExportOrigin.Milan },
            ];

            slots[11] =
            [
                new () { Package = @"CookedPCConsole/Kits/Batarian_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_BatarianNet", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/KroganWarlord_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_BioticHammerModal", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Merc_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_MercBowModalOne", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Vorcha_Engineer_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_BatarianNet_Shared", Origin = ESourceExportOrigin.Milan },
            ];

            slots[12] =
            [
                new () { Package = @"CookedPCConsole/Kits/Asari_Vanguard_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_LiftGrenade", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Drell_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_HomingGrenade_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_HomingGrenade", Origin = ESourceExportOrigin.Milan },
            ];

            slots[13] =
            [
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Soldier_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_AdrenalineRush", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/TurianFemale_Vanguard_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_BioticFocus", Origin = ESourceExportOrigin.Milan },
            ];

            slots[14] =
            [
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Soldier_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_ConcussiveShot", Origin = ESourceExportOrigin.Milan },
            ];

            slots[15] =
            [
                new () { Package = @"CookedPCConsole/Kits/Cerberus_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP2.SFXPowerCustomAction_WhipSmash", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/GethDest_Soldier_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_SiegePulse", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/HumanMale_SoldierBF3_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Carnage", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Krogan_Vanguard_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_Carnage_KroganVanguard", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/MQuarian_Soldier_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_Damping_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/QuarianMale_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP2.SFXPowerCustomActionMP_Damping", Origin = ESourceExportOrigin.Milan },
            ];

            slots[16] =
            [
                new () { Package = @"CookedPCConsole/Kits/Asari_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_AnnihilationSphere_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Geth_Soldier_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Fortification", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/GethDest_Soldier_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_HexShield", Origin = ESourceExportOrigin.Milan },
            ];

            slots[23] =
            [
                new () { Package = @"CookedPCConsole/Kits/Batarian_Soldier_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_InfernoGrenade_Batarian", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Krogan_Soldier_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_InfernoGrenade", Origin = ESourceExportOrigin.Milan },
            ];

            slots[24] =
            [
                new () { Package = @"CookedPCConsole/Kits/Drell_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP4.SFXPowerCustomActionMP_ReconMine", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Merc_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_CainMine", Origin = ESourceExportOrigin.Milan },
            ];

            slots[25] =
            [
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Soldier_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_FragGrenade", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_EMPGrenade2", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/QuarianMale_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP2.SFXPowerCustomAction_EMPGrenade", Origin = ESourceExportOrigin.Milan },
            ];

            slots[26] =
            [
                new () { Package = @"CookedPCConsole/Kits/Fembot_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_RepairMatrix", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Infiltrator_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_StickyGrenade", Origin = ESourceExportOrigin.Milan },
            ];

            slots[27] =
            [
                new () { Package = @"CookedPCConsole/Kits/Batarian_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_BioticGrenade", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Soldier_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomAction_MultiFragGrenade", Origin = ESourceExportOrigin.Milan },
            ];

            slots[28] =
            [
                new () { Package = @"CookedPCConsole/Kits/Geth_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_Overload_Geth", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Engineer_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Overload", Origin = ESourceExportOrigin.Milan },
            ];

            slots[29] =
            [
                new () { Package = @"CookedPCConsole/Kits/Collector_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomAction_DarkSingularity", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Engineer_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Incinerate", Origin = ESourceExportOrigin.Milan },
            ];

            slots[30] =
            [
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Infiltrator_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_CryoBlast", Origin = ESourceExportOrigin.Milan },
            ];

            slots[31] =
            [
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Engineer_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_CombatDrone", Origin = ESourceExportOrigin.Milan },
            ];

            slots[32] =
            [
                new () { Package = @"CookedPCConsole/Kits/Geth_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_GethSentryTurret", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/GethDest_Soldier_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_GethSentryTurret_MP5", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_SupplyTurret", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Quarian_Engineer_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_SentryTurret", Origin = ESourceExportOrigin.Milan },
            ];

            slots[33] =
            [
                new () { Package = @"CookedPCConsole/Kits/MQuarian_Soldier_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_AIHacking", Origin = ESourceExportOrigin.Milan },
            ];

            slots[35] =
            [
                new () { Package = @"CookedPCConsole/Kits/N7_Sentinel_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_EnergyDrain", Origin = ESourceExportOrigin.Milan },
            ];

            slots[36] =
            [
                new () { Package = @"CookedPCConsole/Kits/Batarian_Soldier_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_BatarianAttack", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/TurianFemale_Vanguard_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_VenomTippedBlades", Origin = ESourceExportOrigin.Milan },
            ];

            slots[37] =
            [
                new () { Package = @"CookedPCConsole/Kits/Asari_Vanguard_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_BioticCharge", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Krogan_Vanguard_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_BioticCharge_Krogan", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/TurianFemale_Vanguard_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_LineStrike", Origin = ESourceExportOrigin.Milan },
            ];

            slots[38] =
            [
                new () { Package = @"CookedPCConsole/Kits/Asari_Sentinel_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_TechArmor", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Batarian_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_BatarianArmor", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Batarian_Vanguard_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_BatarianArmor_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Krogan_Sentinel_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_TechArmor_Krogan", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/KroganWarlord_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_TechArmor_Warlord", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Soldier_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomAction_DevestatorMode", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_AnnihilationSphere", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7Turian_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP4.SFXPowerCustomActionMP_StimPack", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Turian_Sentinel_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_TechArmor_Turian", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Volus_Adept2_MP.pcc", Export = @"SFXGameContentDLC_CON_MP4.SFXPowerCustomActionMP_ShieldBoost", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Vorcha_Engineer_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_Bloodlust_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Vorcha_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP2.SFXPowerCustomActionMP_Bloodlust", Origin = ESourceExportOrigin.Milan },
            ];

            slots[40] =
            [
                new () { Package = @"CookedPCConsole/Kits/Asari_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP4.SFXPowerCustomActionMP_AsariCloak", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Drell_Infiltrator_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Cloak", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Fembot_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_FembotCloak", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Geth_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_Cloak_Geth", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_Cloak_N7Infiltrator", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7Turian_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP4.SFXPowerCustomActionMP_TurianCloak", Origin = ESourceExportOrigin.Milan },
            ];

            slots[41] =
            [
                new () { Package = @"CookedPCConsole/Kits/Batarian_Adept_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_Lash_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Cerberus_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP2.SFXPowerCustomActionMP_Lash", Origin = ESourceExportOrigin.Milan },
            ];

            slots[42] =
            [
                new () { Package = @"CookedPCConsole/Kits/Asari_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_AsariPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Asari_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP4.SFXPowerCustomActionMP_AsariPassive_Infiltrator", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Asari_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP4.SFXPowerCustomActionMP_AsariPassive_Sentinel", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/AsariCommando_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_AsariCommandoPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Batarian_Adept_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_BatarianPassive_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Batarian_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_BatarianPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Cerberus_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP2.SFXPowerCustomActionMP_WhipManPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Collector_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_CollectorPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Drell_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_DrellPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Fembot_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_FembotPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Geth_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_GethPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Geth_Soldier_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_GethPassive_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/GethDest_Soldier_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_GethDestroyerPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_HumanPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Krogan_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_KroganPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Krogan_Vanguard_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_KroganPassive_Vanguard", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/KroganWarlord_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_WarlordPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Merc_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_MercPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/MQuarian_Soldier_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_MaleQuarianPassive_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_N7AdeptPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_N7EngineerPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_N7InfiltratorPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_N7SentinelPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Soldier_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_N7SoldierPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Vanguard_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_N7VanguardPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7Turian_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP4.SFXPowerCustomActionMP_N7TurianPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Quarian_Engineer_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_FemQuarianPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/QuarianMale_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP2.SFXPowerCustomActionMP_MaleQuarianPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Salar_Engineer_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_SalarianPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Turian_Sentinel_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_TurianPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/TurianFemale_Vanguard_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_FemTurianPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Volus_Adept2_MP.pcc", Export = @"SFXGameContentDLC_CON_MP4.SFXPowerCustomActionMP_VolusPassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Vorcha_Engineer_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_VorchaPassive_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Vorcha_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP2.SFXPowerCustomActionMP_VorchaPassive", Origin = ESourceExportOrigin.Milan },
            ];

            slots[43] =
            [
                new () { Package = @"CookedPCConsole/Kits/Asari_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_AsariMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/AsariCommando_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_AsariMeleePassive_Commando", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Batarian_Adept_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_BatarianMeleePassive_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Batarian_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_BatarianMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Cerberus_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP2.SFXPowerCustomActionMP_WhipManMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Collector_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_ProtheanMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Drell_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_DrellMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Fembot_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_FembotMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Geth_Soldier_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_GethMeleePassive_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Geth_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_GethMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/GethDest_Soldier_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_GethDestroyerMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_HumanMeleePassive_Adept", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Engineer_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_HumanMeleePassive_Engineer", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Infiltrator_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_HumanMeleePassive_Infiltrator", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Sentinel_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_HumanMeleePassive_Sentinel", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Soldier_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_HumanMeleePassive_Soldier", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Vanguard_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_HumanMeleePassive_Vanguard", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Krogan_Adept_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_KroganMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Krogan_Vanguard_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_KroganMeleePassive_Vanguard", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/KroganWarlord_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_WarlordMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Merc_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_MercMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/MQuarian_Soldier_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_MaleQuarianMeleePassive_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_N7AdeptMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_N7EngineerMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_N7InfiltratorMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_N7SentinelMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Soldier_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_N7SoldierMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Vanguard_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_N7VanguardMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7Turian_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP4.SFXPowerCustomActionMP_N7TurianMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Quarian_Engineer_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_FemQuarianMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/QuarianMale_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP2.SFXPowerCustomActionMP_MaleQuarianMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Salar_Engineer_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_SalarianMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Volus_Adept2_MP.pcc", Export = @"SFXGameContentDLC_CON_MP4.SFXPowerCustomActionMP_VolusMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Vorcha_Engineer_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_VorchaMeleePassive_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Vorcha_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP2.SFXPowerCustomActionMP_VorchaMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Turian_Sentinel_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_TurianMeleePassive", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/TurianFemale_Vanguard_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_FemTurianMeleePassive", Origin = ESourceExportOrigin.Milan },
            ];

            slots[48] =
            [
                new () { Package = @"CookedPCConsole/Kits/AsariCommando_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_BubbleShield", Origin = ESourceExportOrigin.Milan },
            ];

            slots[52] =
            [
                new () { Package = @"CookedPCConsole/Kits/Salar_Engineer_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Decoy", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Volus_Sentinel_MP.pcc", Export = @"SFXGameContentDLC_CON_MP4.SFXPowerCustomActionMP_Decoy_Volus", Origin = ESourceExportOrigin.Milan },
            ];

            slots[59] =
            [
                new () { Package = @"CookedPCConsole/Kits/MQuarian_Soldier_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Marksman", Origin = ESourceExportOrigin.Milan },
            ];

            slots[60] =
            [
                new () { Package = @"CookedPCConsole/Kits/Geth_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_ProximityMine_Geth", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Salarian_Infiltrator_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_ProximityMine", Origin = ESourceExportOrigin.Milan },
            ];

            slots[62] =
            [
                new () { Package = @"CookedPCConsole/Kits/N7_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_ShadowStrike", Origin = ESourceExportOrigin.Milan },
            ];

            slots[63] =
            [
                new () { Package = @"CookedPCConsole/Kits/Geth_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP1.SFXPowerCustomActionMP_Supercharge", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Geth_Soldier_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_Supercharge_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Merc_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXCustomAction_MercBow", Origin = ESourceExportOrigin.Milan },
            ];

            slots[64] =
            [
                new () { Package = @"CookedPCConsole/Kits/HumanFemale_Vanguard_MP.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Discharge", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Merc_Engineer_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXCustomAction_MercBow_Charged", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Vanguard_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_PalmBlaster", Origin = ESourceExportOrigin.Milan },
            ];

            slots[65] =
            [
                new () { Package = @"CookedPCConsole/Kits/Asari_Infiltrator_MP.pcc", Export = @"SFXGameContentDLC_Shared.SFXPowerCustomActionMP_DarkChannel2_Shared", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/Collector_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP5.SFXPowerCustomActionMP_DarkChannelProthean", Origin = ESourceExportOrigin.Milan },
                new () { Package = @"CookedPCConsole/Kits/N7_Adept_MP.pcc", Export = @"SFXGameContentDLC_CON_MP3.SFXPowerCustomActionMP_DarkChannel2", Origin = ESourceExportOrigin.Milan },
            ];

            slots[66] =
            [
                new () { Package = @"CookedPCConsole/BIOP_MP_COMMON.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Consumable_Rocket", Origin = ESourceExportOrigin.Milan },
            ];

            slots[67] =
            [
                new () { Package = @"CookedPCConsole/BIOP_MP_COMMON.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Consumable_Revive", Origin = ESourceExportOrigin.Milan },
            ];

            slots[68] =
            [
                new () { Package = @"CookedPCConsole/BIOP_MP_COMMON.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Consumable_Shield", Origin = ESourceExportOrigin.Milan },
            ];

            slots[69] =
            [
                new () { Package = @"CookedPCConsole/BIOP_MP_COMMON.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_Consumable_Ammo", Origin = ESourceExportOrigin.Milan },
            ];

            slots[70] =
            [
                new () { Package = @"CookedPCConsole/BIOP_MP_COMMON.pcc", Export = @"SFXGameMPContent.SFXPowerCustomActionMP_ConsumableAmmoPower", Origin = ESourceExportOrigin.Milan },
            ];

            PowerSlots = slots;


            // Now build the lookup.
            // ----------------------------------------


            Dictionary<string, int> indices = new(StringComparer.OrdinalIgnoreCase);

            foreach ((SourceExportPath[] exports, int index) in slots.Select((e, i) => (e, i)))
            {
                foreach (SourceExportPath source in exports)
                {
                    indices[source.Export] = index;
                }
            }

            PowerSlotIndices = indices.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
        }
    }
}
