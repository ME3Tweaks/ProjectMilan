using LegendaryExplorerCore.GameFilesystem;
using LegendaryExplorerCore.Gammtek.Extensions;
using LegendaryExplorerCore.Gammtek.Extensions.Collections.Generic;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Packages.CloningImportingAndRelinking;
using LegendaryExplorerCore.Pathing;
using LegendaryExplorerCore.Unreal;
using ProjectMilan.Pipelines.Levels.BioP_MPCer2;
using ProjectMilan.Pipelines.Levels.BioP_MPGeth;
using ProjectMilan.Pipelines.Levels.BioP_MPDish2;
using ProjectMilan.Pipelines.Levels.BioP_MPHosp;
using ProjectMilan.Pipelines.Levels.BioP_MPMoon;
using ProjectMilan.Pipelines.Levels.BioP_MPOcean;
using ProjectMilan.Pipelines.Levels.BioP_MPRoad;
using ProjectMilan.Pipelines.Levels.BioP_MPRctr2;
using ProjectMilan.Pipelines.Levels.BioP_MPThes;
using ProjectMilan.Pipelines.Levels.BioP_MPTowr2;
using ProjectMilan.Pipelines.Levels.MPLobby;
using ProjectMilan.Pipelines.Shared;
using ProjectMilan.Pipelines.Startups;
using ProjectMilan.Pipelines.StaticLighting;
using ProjectMilan.Utility;
using ProjectMilanCore;
using ProjectMilanCore.Config;
using ProjectMilanCore.Utility;

namespace ProjectMilan.Pipelines.Levels
{
    /// <summary>
    /// Pipeline for porting levels across from OT to LE (must be made for multiplayer mode!)
    /// </summary>
    internal class MPLevels
    {
        private const string LOG_CATEGORY = "MILAN-Level";

        /// <summary>
        /// Lightmap resolution multiplier for production builds, applied on top of the per-component resolutions
        /// restored from BioWare's bakes. 2x is roughly 4x the lightmap texels (and bake time) of a dev build.
        /// </summary>
        private const float ProductionLightmapResolutionMultiplier = 2f;

        /// <summary>UDKLightmass.ini DefaultStaticMeshLightingRes for this build's bakes (BioWare's default is 32).</summary>
        internal static int DefaultStaticMeshLightingRes => (int)(128 * (Program.Settings.ProductionBuild ? ProductionLightmapResolutionMultiplier : 1f));

        // Only "Random waves"/"Mixed" need fresh TLK strings - the rest reuse their existing vanilla StrRef IDs.
        private static readonly LocalizedString RandomWaveName = new()
        {
            [MELocalization.INT] = "Coalition",
            [MELocalization.DEU] = "Koalition",
            [MELocalization.ESN] = "Coalición",
            [MELocalization.FRA] = "Coalition",
            [MELocalization.POL] = "Koalicja",
            [MELocalization.RUS] = "Коалиция",
            [MELocalization.ITA] = "Coalizione",
            [MELocalization.JPN] = "同盟",
        }; // Random Wave
        private static readonly LocalizedString RandomWaveAllCapsName = new()
        {
            [MELocalization.INT] = "COALITION",
            [MELocalization.DEU] = "KOALITION",
            [MELocalization.ESN] = "COALICIÓN",
            [MELocalization.FRA] = "COALITION",
            [MELocalization.POL] = "KOALICJA",
            [MELocalization.RUS] = "КОАЛИЦИЯ",
            [MELocalization.ITA] = "COALIZIONE",
            [MELocalization.JPN] = "同盟",
        };
        private static readonly LocalizedString MixedName = new()
        {
            [MELocalization.INT] = "Unified",
            [MELocalization.DEU] = "Vereinigt",
            [MELocalization.ESN] = "Unificado",
            [MELocalization.FRA] = "Unifié",
            [MELocalization.POL] = "Zjednoczeni",
            [MELocalization.ITA] = "Unificato",
            [MELocalization.RUS] = "Объединение",
            [MELocalization.JPN] = "混成",
        }; // Mixed
        private static readonly LocalizedString MixedAllCapsName = new()
        {
            [MELocalization.INT] = "UNIFIED",
            [MELocalization.DEU] = "VEREINIGT",
            [MELocalization.ESN] = "UNFICADO",
            [MELocalization.FRA] = "UNIFIÉ",
            [MELocalization.POL] = "ZJEDNOCZENI",
            [MELocalization.ITA] = "UNIFICATO",
            [MELocalization.RUS] = "ОБЪЕДИНЕНИЕ",
            [MELocalization.JPN] = "混成",
        };
#if !SHIPPING_RELEASE
        private static readonly LocalizedString NoEnemiesName = new() {
            [MELocalization.INT] = "None",
            [MELocalization.DEU] = "Keine",
            [MELocalization.ESN] = "Ningún",
            [MELocalization.FRA] = "Aucun",
            [MELocalization.ITA] = "Nessuno",
            [MELocalization.POL] = "Brak",
            [MELocalization.RUS] = "Нет",
            [MELocalization.JPN] = "なし",
        };
        private static readonly LocalizedString NoEnemiesAllCapsName = new() {
            [MELocalization.INT] = "NONE",
            [MELocalization.DEU] = "KEINE",
            [MELocalization.ESN] = "NINGÚN",
            [MELocalization.FRA] = "AUCUN",
            [MELocalization.POL] = "BRAK",
            [MELocalization.ITA] = "NESSUNO",
            [MELocalization.RUS] = "НЕТ",
            [MELocalization.JPN] = "なし",
        };
#endif

        /// <summary>
        /// Folder under ImagePackages\MilanWavelists (built by <see cref="ImagePackageBuilder"/>) holding the faction images.
        /// </summary>
        private const string WavelistImages = "Images";

#if !SHIPPING_RELEASE
        private static readonly LocalizedString DiamondDifficultyName = new() {
            [MELocalization.INT] = "Diamond",
            [MELocalization.DEU] = "Diamant",
            [MELocalization.ESN] = "Diamante",
            [MELocalization.FRA] = "Diamant",
            [MELocalization.POL] = "Diament",
            [MELocalization.RUS] = "Бриллиантовый",
            [MELocalization.ITA] = "Diamante",
            [MELocalization.JPN] = "ダイヤモンド",
        };
        private static readonly LocalizedString DiamondDifficultyAllCapsName = new() {
            [MELocalization.INT] = "DIAMOND",
            [MELocalization.DEU] = "DIAMANT",
            [MELocalization.ESN] = "DIAMANTE",
            [MELocalization.FRA] = "DIAMANT",
            [MELocalization.POL] = "DIAMENT",
            [MELocalization.RUS] = "БРИЛИАНТОВЫЙ",
            [MELocalization.ITA] = "DIAMANTE",
            [MELocalization.JPN] = "ダイヤモンド",
        };
#endif

        class MPLevelsVars
        {
            /// <summary>
            /// The multiplayer Horde "Enemy" (faction) select list - was previously static XML
            /// (MergedConfig\BioGame.xml's enemytypes), moved here so it builds through the same dynamic
            /// TLK-backed system as the map list.
            /// </summary>
            public readonly List<EnemyTypeEntry> EnemyTypes = new()
            {
                // Random (Faction)
                new EnemyTypeEntry { ID = 0, NameStrRefId = 701523, AllCapsNameStrRefId = 701523, Image = "GUI_MPImages.MatchSettings.OptEmyRandom", WaveClass = "", IsRandomOption = true, XPBonus = 0.15f },
                // Random (Wave) - MUST STAY AT INDEX 1! Logic depends on it being here
                new EnemyTypeEntry { ID = 1, NameStrRefId = MilanPipelinesShared.AssignTLK(RandomWaveName), AllCapsNameStrRefId = MilanPipelinesShared.AssignTLK(RandomWaveAllCapsName), Image = ImagePackageBuilder.Require($"{WavelistImages}.Coalition", "Coalition faction"), WaveClass = "", IsRandomOption = true, XPBonus = 0.10f },
                // Random (Enemy)
                new EnemyTypeEntry { ID = 2, NameStrRefId = MilanPipelinesShared.AssignTLK(MixedName), AllCapsNameStrRefId = MilanPipelinesShared.AssignTLK(MixedAllCapsName), Image =  ImagePackageBuilder.Require($"{WavelistImages}.Unified", "Unified faction"), WaveClass = "SFXGameContent_Milan.SFXWave_Horde_RandomEnemies", IsRandomOption = true, CreditBonus = 0.10f },

                // MP4 Wavelists
                new EnemyTypeEntry { ID = 3, NameStrRefId = 683914, AllCapsNameStrRefId = 683908, Image = "GUI_MPImages_MP4.OptEmyCerberus", WaveClass = "SFXGameContentDLC_CON_MP4_Horde.SFXWave_Horde_Cerberus2" },
                new EnemyTypeEntry { ID = 4, NameStrRefId = 683915, AllCapsNameStrRefId = 683909, Image = "GUI_MPImages_MP4.OptEmyGeth", WaveClass = "SFXGameContentDLC_CON_MP4_Horde.SFXWave_Horde_Geth2" },
                new EnemyTypeEntry { ID = 5, NameStrRefId = 683916, AllCapsNameStrRefId = 683910, Image = "GUI_MPImages.MatchSettings.OptEmyReapers", WaveClass = "SFXGameContentDLC_CON_MP4_Horde.SFXWave_Horde_Reaper2" },
                new EnemyTypeEntry { ID = 6, NameStrRefId = 746075, AllCapsNameStrRefId = 746076, Image = "GUI_MPImages_MP4.OptEmyCollector", WaveClass = "SFXGameContentDLC_CON_MP4_Horde.SFXWave_Horde_Collector" },

#if !SHIPPING_RELEASE
                // Dev-only: loads the level but never starts a wave, for reviewing maps without enemies. ID must match
                // NO_ENEMIES_SETTING_ID in SFXWaveCoordinator_HordeOperation.uc. IsRandomOption keeps it out of the
                // Unknown/Coalition random faction pools.
                new EnemyTypeEntry { ID = 99, NameStrRefId = MilanPipelinesShared.AssignTLK(NoEnemiesName), AllCapsNameStrRefId = MilanPipelinesShared.AssignTLK(NoEnemiesAllCapsName), Image = "GUI_MPImages.MatchSettings.OptEmyRandom", WaveClass = "", IsRandomOption = true },
#endif

                // Classic Wavelists?
            };

            /// <summary>
            /// New difficulty options, appended on top of the existing static challengetypes list
            /// (Bronze/Silver/Gold/Platinum - original ME3-ported values that never change and stay as XML).
            /// </summary>
            public readonly List<DifficultyEntry> Difficulties = new()
            {
#if !SHIPPING_RELEASE
                new DifficultyEntry { ID = 4, NameStrRefId = MilanPipelinesShared.AssignTLK(DiamondDifficultyName), AllCapsNameStrRefId = MilanPipelinesShared.AssignTLK(DiamondDifficultyAllCapsName), Image = "GUI_MPImages.MatchSettings.OptChallgDiamond" },
#endif
            };

            /// <summary>
            /// Map of DLC map names and if they should be ported across
            /// </summary>
            public readonly List<LevelSpecificPipeline> LevelPipelines = CreateLevelPipelines();

            /// <summary>
            /// The level list on its own: unlike the lists above it assigns no TLK strings, so it can be built outside
            /// a pipeline run.
            /// </summary>
            public static List<LevelSpecificPipeline> CreateLevelPipelines() => new()
            {
                // Maps here are laid out in the order they will appear in the map list
                // Vanilla
                new LevelSpecificPipeline() { BioP="BioP_MPDish", Enabled = true, SpecialFixes = new BasegameLevelSpecific(), BuildLighting = false, // Dagger
                    MapListInfo = new MapListEntry { PackageName="BioP_MPDish", PrettyNameStrRefId=618041, DescriptionStrRefId=618050, GAWMapPositionX=424, GAWMapPositionY=216, GAWMapSubtitleStrRefId=706337, ImageObjectPath="GUI_MPImages.MatchSettings.OptMapDish", ImageSeekFreePackageName="SFXMPImagesMatchSettings" } },
                new LevelSpecificPipeline() { BioP="BioP_MPSlum", Enabled = true, SpecialFixes = new BasegameLevelSpecific(), BuildLighting = false, // Ghost
                    MapListInfo = new MapListEntry { PackageName="BioP_MPSlum", PrettyNameStrRefId=618042, DescriptionStrRefId=618051, GAWMapPositionX=310, GAWMapPositionY=403, GAWMapSubtitleStrRefId=706335, ImageObjectPath="GUI_MPImages.MatchSettings.OptMapSlum", ImageSeekFreePackageName="SFXMPImagesMatchSettings" } },
                new LevelSpecificPipeline() { BioP="BioP_MPTowr3", Enabled = true, // Giant - MP4 version
                    MapListInfo = new MapListEntry { PackageName="BioP_MPTowr3", PrettyNameStrRefId=618043, DescriptionStrRefId=618052, GAWMapPositionX=195, GAWMapPositionY=358, GAWMapSubtitleStrRefId=706332, ImageObjectPath="GUI_MPImages.MatchSettings.OptMapTowr", ImageSeekFreePackageName="SFXMPImagesMatchSettings" } },
                new LevelSpecificPipeline() { BioP="BioP_MPCer3", Enabled = true, // Glacier - MP4 version
                    MapListInfo = new MapListEntry { PackageName="BioP_MPCer3", PrettyNameStrRefId=618047, DescriptionStrRefId=618056, GAWMapPositionX=280, GAWMapPositionY=97, GAWMapSubtitleStrRefId=706333, ImageObjectPath="GUI_MPImages.MatchSettings.OptMapCer", ImageSeekFreePackageName="SFXMPImagesMatchSettings" } },
                new LevelSpecificPipeline() { BioP="BioP_MPRctr", Enabled = true, SpecialFixes = new BasegameLevelSpecific(), BuildLighting = false, // Reactor
                    MapListInfo = new MapListEntry { PackageName="BioP_MPRctr", PrettyNameStrRefId=618044, DescriptionStrRefId=618053, GAWMapPositionX=111, GAWMapPositionY=333, GAWMapSubtitleStrRefId=706336, ImageObjectPath="GUI_MPImages.MatchSettings.OptMapRctr", ImageSeekFreePackageName="SFXMPImagesMatchSettings" } },
                new LevelSpecificPipeline() { BioP="BioP_MPNov3", Enabled = true, // White - MP4 version
                    MapListInfo = new MapListEntry { PackageName="BioP_MPNov3", PrettyNameStrRefId=618048, DescriptionStrRefId=618057, GAWMapPositionX=352, GAWMapPositionY=352, GAWMapSubtitleStrRefId=706334, ImageObjectPath="GUI_MPImages.MatchSettings.OptMapNoveria", ImageSeekFreePackageName="SFXMPImagesMatchSettings" } },

                // The original MPTowr had problems with spawns outside the map; we don't want to use this as a classic map
                // new LevelSpecificPipeline() { BioP="BioP_MPTowr", Enabled = true, SpecialFixes = new BasegameLevelSpecific(), BuildLighting = false}, // Giant

                // MP1 Resurgence
                new LevelSpecificPipeline() { BioP="BioP_MPMoon", Enabled = true, SpecialFixes = new MPMoonSpecific(), // Condor
                    MapListInfo = new MapListEntry { PackageName="BioP_MPMoon", PrettyNameStrRefId=727479, DescriptionStrRefId=null, GAWMapPositionX=170, GAWMapPositionY=420, GAWMapSubtitleStrRefId=506972, ImageObjectPath="DLC_MPImages.Map.OptMapMoon", ImageSeekFreePackageName="MP1Images" } },
                new LevelSpecificPipeline() { BioP="BioP_MPGeth", Enabled = true, SpecialFixes = new MPGethSpecific(), // Hydra
                    MapListInfo = new MapListEntry { PackageName="BioP_MPGeth", PrettyNameStrRefId=728069, DescriptionStrRefId=null, GAWMapPositionX=435, GAWMapPositionY=211, GAWMapSubtitleStrRefId=326824, ImageObjectPath="DLC_MPImages.Map.OptMapGeth", ImageSeekFreePackageName="MP1Images" } },

                // MP2 Rebellion
                new LevelSpecificPipeline() { BioP="BioP_MPJngl", Enabled = true, // Jade
                    MapListInfo = new MapListEntry { PackageName="BioP_MPJngl", PrettyNameStrRefId=728030, DescriptionStrRefId=null, GAWMapPositionX=231, GAWMapPositionY=362, GAWMapSubtitleStrRefId=500264, ImageObjectPath="GUI_MPImages_MP2.OptMapJade", ImageSeekFreePackageName="MP2Images" } },
                new LevelSpecificPipeline() { BioP="BioP_MPThes", Enabled = true, SpecialFixes = new MPThesSpecific(), WorldLightmass = MPThesSpecific.WorldLighting, // Goddess
                    MapListInfo = new MapListEntry { PackageName="BioP_MPThes", PrettyNameStrRefId=728031, DescriptionStrRefId=null, GAWMapPositionX=105, GAWMapPositionY=278, GAWMapSubtitleStrRefId=500427, ImageObjectPath="GUI_MPImages_MP2.OptMapGoddess", ImageSeekFreePackageName="MP2Images" } },

                // MP3 Earth
                new LevelSpecificPipeline() { BioP="BioP_MPOcean", Enabled = true, SpecialFixes = new MPOceanSpecific(), // Rio
                    MapListInfo = new MapListEntry { PackageName="BioP_MPOcean", PrettyNameStrRefId=731650, DescriptionStrRefId=618054, GAWMapPositionX=290, GAWMapPositionY=410, GAWMapSubtitleStrRefId=345696, ImageObjectPath="GUI_MPImages_MP3.OptMapRio", ImageSeekFreePackageName="MP3Images" } },
                new LevelSpecificPipeline() { BioP="BioP_MPHosp", Enabled = true, SpecialFixes = new MPHospSpecific(), // Vancouver
                    MapListInfo = new MapListEntry { PackageName="BioP_MPHosp", PrettyNameStrRefId=728032, DescriptionStrRefId=618054, GAWMapPositionX=290, GAWMapPositionY=410, GAWMapSubtitleStrRefId=345696, ImageObjectPath="GUI_MPImages_MP3.OptMapHosp", ImageSeekFreePackageName="MP3Images" } },
                new LevelSpecificPipeline() { BioP="BioP_MPRoad", Enabled = true, SpecialFixes = new MPRoadSpecific(), // London
                    MapListInfo = new MapListEntry { PackageName="BioP_MPRoad", PrettyNameStrRefId=731651, DescriptionStrRefId=618054, GAWMapPositionX=290, GAWMapPositionY=410, GAWMapSubtitleStrRefId=345696, ImageObjectPath="GUI_MPImages_MP3.OptMapLondon", ImageSeekFreePackageName="MP3Images" } },

                // MP4 Retaliation
                new LevelSpecificPipeline() { BioP="BioP_MPCer2", Enabled = true, SpecialFixes = new MPCer2Specific(), // Glacier - Hazard
                    MapListInfo = new MapListEntry { PackageName="BioP_MPCer2", PrettyNameStrRefId=772398, DescriptionStrRefId=618047, GAWMapPositionX=280, GAWMapPositionY=97, GAWMapSubtitleStrRefId=706333, ImageObjectPath="GUI_MPImages_MP4.OptMapSwarm", ImageSeekFreePackageName="SFXHazardMapImages" } },
                new LevelSpecificPipeline() { BioP="BioP_MPDish2", Enabled = true, SpecialFixes = new MPDish2Specific(), // Dagger - Hazard
                    MapListInfo = new MapListEntry { PackageName="BioP_MPDish2", PrettyNameStrRefId=772393, DescriptionStrRefId=618041, GAWMapPositionX=424, GAWMapPositionY=216, GAWMapSubtitleStrRefId=706337, ImageObjectPath="GUI_MPImages_MP4.OptMapSandstorm", ImageSeekFreePackageName="SFXHazardMapImages" } },
                new LevelSpecificPipeline() { BioP="BioP_MPNov2", Enabled = true, // White - Hazard
                    MapListInfo = new MapListEntry { PackageName="BioP_MPNov2", PrettyNameStrRefId=772316, DescriptionStrRefId=618048, GAWMapPositionX=352, GAWMapPositionY=352, GAWMapSubtitleStrRefId=706334, ImageObjectPath="GUI_MPImages_MP4.OptMapSnowstorm", ImageSeekFreePackageName="SFXHazardMapImages" } },
                new LevelSpecificPipeline() { BioP="BioP_MPRctr2", Enabled = true, SpecialFixes = new MPRctr2Specific(), // Reactor - Hazard
                    MapListInfo = new MapListEntry { PackageName="BioP_MPRctr2", PrettyNameStrRefId=772396, DescriptionStrRefId=618044, GAWMapPositionX=111, GAWMapPositionY=333, GAWMapSubtitleStrRefId=706336, ImageObjectPath="GUI_MPImages_MP4.OptMapMeltdown", ImageSeekFreePackageName="SFXHazardMapImages" } },
                new LevelSpecificPipeline() { BioP="BioP_MPSlum2", Enabled = true, SpecialFixes = new MPSlum2Specific(), // Ghost - Hazard
                    MapListInfo = new MapListEntry { PackageName="BioP_MPSlum2", PrettyNameStrRefId=772394, DescriptionStrRefId=618042, GAWMapPositionX=310, GAWMapPositionY=403, GAWMapSubtitleStrRefId=706335, ImageObjectPath="GUI_MPImages_MP4.OptMapAcid", ImageSeekFreePackageName="SFXHazardMapImages" } },
                new LevelSpecificPipeline() { BioP="BioP_MPTowr2", Enabled = true, SpecialFixes = new MPTowr2Specific(), UE4Lightmass = MPTowr2Specific.BakeTuning, // Giant - Hazard
                    MapListInfo = new MapListEntry { PackageName="BioP_MPTowr2", PrettyNameStrRefId=772399, DescriptionStrRefId=618043, GAWMapPositionX=195, GAWMapPositionY=358, GAWMapSubtitleStrRefId=706332, ImageObjectPath="GUI_MPImages_MP4.OptMapTower", ImageSeekFreePackageName="SFXHazardMapImages" } },
                
                // MP5 Reckoning
                // No maps

                
                // Classic maps
                // We need the dynamic TLK system up and running for these since we need to rename the maps.
                /*
                 new LevelSpecificPipeline() { BioP="BioP_MPCer", Enabled = true, SpecialFixes = new BasegameLevelSpecific(), BuildLighting = false, // Glacier
                    MapListInfo = new MapListEntry { PackageName="BioP_MPCer", PrettyNameStrRefId=618047, DescriptionStrRefId=618056, GAWMapPositionX=280, GAWMapPositionY=97, GAWMapSubtitleStrRefId=706333, ImageObjectPath="GUI_MPImages.MatchSettings.OptMapCer", ImageSeekFreePackageName="SFXMPImagesMatchSettings" } },
                new LevelSpecificPipeline() { BioP="BioP_MPNov", Enabled = true, SpecialFixes = new BasegameLevelSpecific(), BuildLighting = false, // White
                    MapListInfo = new MapListEntry { PackageName="BioP_MPNov", PrettyNameStrRefId=618048, DescriptionStrRefId=618057, GAWMapPositionX=352, GAWMapPositionY=352, GAWMapSubtitleStrRefId=706334, ImageObjectPath="GUI_MPImages.MatchSettings.OptMapNoveria", ImageSeekFreePackageName="SFXMPImagesMatchSettings" } },
                */

                // Prototype and unused maps
                // These are named that were assigned to the maps for ModMaker
                // There are technically 2 additional variations of MPSub if you swap to a different unused BioD
                new LevelSpecificPipeline() { BioP="BioP_MPThes2", Enabled = false, ExcludeFromProduction = true}, // Athena (prototype)
                new LevelSpecificPipeline() { BioP="BioP_MPBrdg", Enabled = false, ExcludeFromProduction = true}, // Gauntlet (prototype)
                new LevelSpecificPipeline() { BioP="BioP_MPFoun", Enabled = false, ExcludeFromProduction = true}, // Dragon (prototype)
                new LevelSpecificPipeline() { BioP="BioP_MPPump", Enabled = false, ExcludeFromProduction = true}, // Forge (prototype)
                new LevelSpecificPipeline() { BioP="BioP_MPRays", Enabled = false, ExcludeFromProduction = true}, // Maelstrom (prototype)
                new LevelSpecificPipeline() { BioP="BioP_MPSub", Enabled = false, ExcludeFromProduction = true}, // Neptune (prototype)
                new LevelSpecificPipeline() { BioP="BioP_MPTest", Enabled = false, ExcludeFromProduction = true}, // Scorpion (prototype)



                // We use MPLobby.pcc level from here
                new LevelSpecificPipeline() { BioP="MPLobby", SpecialFixes = new MPLobbySpecific(), BuildLighting = false}, // This level is always ported and has no map registration since it's not really a map
            };


        }

        /// <summary>Gets registered map settings for standalone lighting work without starting a port.</summary>
        internal static LevelSpecificPipeline FindLevelPipeline(string bioP) => MPLevelsVars.CreateLevelPipelines()
            .FirstOrDefault(level => level.BioP.Equals(bioP, StringComparison.OrdinalIgnoreCase));

        public static void RunPipeline()
        {
            var vars = new MPLevelsVars();
            InternalRunPipeline(vars);
        }

        /// <summary>
        /// Imports each lit level's cached bake (<see cref="StaticLightingCache"/>, so the --lightmass one) into the level
        /// packages already in the output mod, replacing the lighting they were built with. Nothing is ported or rebuilt,
        /// and the new lightmaps stay package stored: the texture pipeline that moves them to the Lighting TFC does not run.
        /// </summary>
        /// <param name="onlyLevels">BioP names to import; null or empty imports every lit level.</param>
        internal static void ImportCachedLightingIntoOutputMod(IReadOnlyCollection<string> onlyLevels = null)
        {
            var levels = MPLevelsVars.CreateLevelPipelines().Where(x => x.ShouldBuild && x.BuildLighting).ToList();
            if (onlyLevels is { Count: > 0 })
            {
                foreach (var unknown in onlyLevels.Where(x => !levels.Any(l => l.BioP.Equals(x, StringComparison.OrdinalIgnoreCase))))
                {
                    MilanLog.ErrorWithSummary($"{unknown} is not a lit level; nothing imported for it", customPrefix: LOG_CATEGORY);
                }
                levels = levels.Where(l => onlyLevels.Contains(l.BioP, StringComparer.OrdinalIgnoreCase)).ToList();
            }

            var imported = 0;
            foreach (var level in levels)
            {
                var bioPPath = Path.Combine(level.LevelOutputDir, $"{level.BioP}.pcc");
                if (!File.Exists(bioPPath))
                {
                    MilanLog.ErrorWithSummary($"{level.BioP} is not in the output mod ({bioPPath}); build the mod first", customPrefix: LOG_CATEGORY);
                    continue;
                }

                if (!StaticLightingCache.HasLevel(level.BioP))
                {
                    MilanLog.ErrorWithSummary($"No cached {Program.Lightmass} lighting for {level.BioP} ({StaticLightingCache.GetLevelFolder(level.BioP)}); left as built", customPrefix: LOG_CATEGORY);
                    continue;
                }

                MilanLog.Information($"Importing cached {Program.Lightmass} lighting into {level.BioP}", customPrefix: LOG_CATEGORY);
                using var bioP = MEPackageHandler.OpenMEPackage(bioPPath);
                level.LE3BioP = bioP;
                LevelShared.ImportStaticLighting(level, true);
                // The importer saves the sublevels it changes, but not the package it was handed.
                if (bioP.IsModified)
                {
                    bioP.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
                }
                level.LE3BioP = null;
                imported++;
            }

            MilanLog.Information($"Imported cached {Program.Lightmass} lighting into {imported} level(s) in {Program.Settings.OutputModPath}", customPrefix: LOG_CATEGORY);
        }

        private static void InternalRunPipeline(MPLevelsVars levelVars)
        {
            // Chained to the long-lived MPCommon tier so files hit repeatedly across levels (but not globally
            // hot enough to be in MPCommon) get promoted here instead of reopened per-level. Disposed once
            // every level is done, so nothing here outlives the Levels pipeline (which runs last).
            using var parent = MilanShared.GetMPCommonTieredPackageCache().ChainNewCache(canPromoteInto: true, debugName: "MPLevels pipeline cache");
            var failedLightingBuilds = new List<string>();
            foreach (var level in levelVars.LevelPipelines)
            {
#if DEBUG
                // Uncomment to build a specific level
                //if (level.BioP != "BioP_MPOcean")
                //{
                //    continue;
                //}
#endif
                if (!level.ShouldBuild)
                {
                    // This level is not marked for porting currently.
                    MilanLog.Information($"Skipping level {level.BioP}, pipeline is not enabled");
                    continue;
                }

                // Porting imports the cached bake per package and skips a missing one silently, which a build
                // that was told to take its lighting from the cache should not do quietly.
                if (Program.UseCachedLighting && level.BuildLighting && !StaticLightingCache.HasLevel(level.BioP))
                {
                    MilanLog.ErrorWithSummary($"No cached {Program.Lightmass} lighting for {level.BioP} ({StaticLightingCache.GetLevelFolder(level.BioP)}); it keeps the lighting ported from ME3", customPrefix: LOG_CATEGORY);
                }

                if (level.SpecialFixes?.PortLevel(level, parent) != true)
                {
                    BeginPortingGeneric(level, parent);
                }

                // Static lighting does not save the source package, so we are now free to modify it now that the final save has occurred
                if (Program.BuildStaticLighting && level.BuildLighting)
                {
                    // This significantly delay build time - it runs UDK and imports lighting after bake!
                    // Lightmap texel count - and so bake time and lightmap memory - scales with the square of this.
                    var lightmapResolutionMultiplier = Program.Settings.ProductionBuild ? ProductionLightmapResolutionMultiplier : 1f;
                    var defaultStaticMeshLightingRes = DefaultStaticMeshLightingRes;
                    if (StaticLightingExport.ExportLevelToUDK(level, lightmapResolutionMultiplier, defaultStaticMeshLightingRes))
                    {
                        try
                        {
                            StaticLightingCompute.ComputeLighting(level.LE3BioP.FileNameNoExtension, allowLightmapCompression: false, defaultStaticMeshLightingRes: defaultStaticMeshLightingRes, keepPreBakeMaps: Program.KeepPreBakeMaps, ue4Lightmass: level.UE4Lightmass);
                        }
                        catch (Exception ex)
                        {
                            // A hung, crashed or killed UDK costs this level its new lighting, not the
                            // whole build. ComputeLighting only copies a finished bake back, so the
                            // import below still finds this level's previous lighting.
                            MilanLog.Exception(ex, $"Static lighting build failed for {level.BioP}; importing its previous {Program.Lightmass} bake instead", customPrefix: LOG_CATEGORY);
                            MilanLog.ErrorWithSummary($"Static lighting build failed for {level.BioP} (kept its previous lighting): {ex.Message}", customPrefix: LOG_CATEGORY);
                            failedLightingBuilds.Add(level.BioP);
                        }
                        LevelShared.ImportStaticLighting(level, true);
                    }
                    else
                    {
                        MilanLog.Error($"Skipping static lighting build and import for {level.LE3BioP.FileNameNoExtension} due to unresolved UDK imports.", customPrefix: LOG_CATEGORY);
                    }
                }

                // After the bake's export, so these changes only reach the game
                level.SpecialFixes?.PostLightingCorrect(level);

                if (level.MapListInfo != null)
                {
                    MapListConfigWriter.RegisterMap(level.MapListInfo);
                }

                level.ClearReferences();
            }

            if (failedLightingBuilds.Count > 0)
                MilanLog.Error($"Static lighting builds failed for {failedLightingBuilds.Count} level(s), which kept their previous lighting: " +
                    string.Join(", ", failedLightingBuilds), customPrefix: LOG_CATEGORY);

            foreach (var enemyType in levelVars.EnemyTypes)
            {
                EnemyTypeConfigWriter.RegisterEnemyType(enemyType);
            }

            foreach (var difficulty in levelVars.Difficulties)
            {
                DifficultyRegistration.RegisterDifficulty(difficulty);
            }

            // Flush every map/enemy type/difficulty registered above into Default_<DLC_NAME>.bin. Rejection/
            // Redemption (if enabled) run after this stage and may still add their own maps to the same
            // bundle - see their own commit calls.
            MilanPipelinesShared.CommitConfigBundle();
        }

        /// <summary>
        /// Corrects the grenade/ammo container respawn times for all levels
        /// </summary>
        /// <param name="level"></param>
        private static void CorrectAmmoGrenadeContainers(LevelSpecificPipeline level)
        {
            foreach (var sl in level.LE3Packages.Values)
            {
                CorrectAmmoGrenadeContainers(sl, level.LogCategory);
            }
        }

        /// <summary>
        /// Corrects the grenade/ammo container respawn times in one package
        /// </summary>
        /// <returns>True if anything was changed</returns>
        internal static bool CorrectAmmoGrenadeContainers(IMEPackage package, string logCategory)
        {
            bool changed = false;
            foreach (var export in package.Exports.Where(x => !x.IsDefaultObject))
            {
                if (export.ClassName == "SFXAmmoContainer")
                {
                    MilanLog.Information($"Setting {export.ObjectName.Instanced} respawn time to 3.0s", customPrefix: logCategory);
                    export.WriteProperty(new FloatProperty(3.0f, "RespawnTime"));
                    changed = true;
                }
                // All containers have defaults set so this might not actually be what it should be
                //else if (export.ClassName == "SFXGrenadeContainer")
                //{
                //    MilanLog.Information($"Setting {export.ObjectName.Instanced} respawn time to 8.0s", customPrefix: logCategory);
                //    export.WriteProperty(new FloatProperty(8.0f, "RespawnTime"));
                //}
            }
            return changed;
        }


        /// <summary>
        /// Fixes up the 5 usable basegame MP maps that ship with LE
        /// </summary>
        /// <param name="levelPipeline"></param>
        internal static void BasegameMapPorting(LevelSpecificPipeline levelPipeline, TieredPackageCache parent)
        {
            levelPipeline.LogCategory = $"{LOG_CATEGORY}-{levelPipeline.BioP}";
            MilanLog.Information($@"Beginning generic level port: {levelPipeline.BioP}", customPrefix: levelPipeline.LogCategory);

            // Initialize cache
            levelPipeline.Cache = parent.ChainNewCache(debugName: $"MPLevels basegame level cache ({levelPipeline.BioP})");

            var outputPath = Path.Combine(Program.Settings.OutputModPath, @"CookedPCConsole", @"Levels", levelPipeline.BioP);
            Directory.CreateDirectory(outputPath);

            // Get BioP package
            MilanLog.Information($"Loading ME3 BioP", customPrefix: levelPipeline.LogCategory);
            var me3BioP = MilanShared.GetME3Package($"{levelPipeline.BioP}.pcc");
            levelPipeline.ME3BioP = me3BioP;
            levelPipeline.ME3Packages[levelPipeline.BioP] = me3BioP;
            levelPipeline.LE3BioP = MEPackageHandler.OpenMEPackage(Path.Combine(LE3Directory.CookedPCPath, $@"{levelPipeline.BioP}.pcc"), forceLoadFromDisk: true); // This file is not patched in METR
            levelPipeline.LE3BioP.LECLTagData.ImportHintFiles.Add(MilanShared.MP_STARTUP_FILENAME); // Hint this file

            // Add start locations
            var level = levelPipeline.LE3BioP.GetLevel();
            foreach (var startLoc in me3BioP.Exports.Where(x => !x.IsDefaultObject && x.ClassName == "BioStartLocationMP"))
            {
                var badLinks = EntryImporter.ImportAndRelinkEntries(EntryImporter.PortingOption.CloneAllDependencies,
                    startLoc, level.FileRef, level, true,
                    new RelinkerOptionsPackage()
                    {
                        IsCrossGame = true,
                        TargetGameDonorDB = MilanShared.LE3ObjectDB,
                        Cache = levelPipeline.Cache,
                        PortExportsAsImportsWhenPossible = true,
                        DestinationCustomImportFileResolver = MilanShared.LE3PackageResolver,
                    }, out var _);
            }

            PortSPAutoPersistentObjects(levelPipeline);

            MilanLevelTools.RebuildPersistentLevelChildren(level);
            MilanLevelTools.SetupHordeModes(levelPipeline.LE3BioP, false);


            // These maps skip the ME3 port, but still need the extra draw distance and ammo container fixes
            LevelShared.MultiplyLevelCullingDistances(levelPipeline.LE3BioP, 2f);
            CorrectAmmoGrenadeContainers(levelPipeline.LE3BioP, levelPipeline.LogCategory);
            foreach (var sublevel in LevelShared.GetSublevelPackages(levelPipeline.LE3BioP).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                MELoadedFiles.TryGetHighestMountedFile(MEGame.LE3, $"{sublevel}.pcc", out var sourcePath);
                using var package = MEPackageHandler.OpenMEPackage(sourcePath, forceLoadFromDisk: true, diskIOSyncLock: MilanShared.DiskIOSyncLock);
                bool culled = LevelShared.MultiplyLevelCullingDistances(package, 2f) > 0;
                bool ammoFixed = CorrectAmmoGrenadeContainers(package, levelPipeline.LogCategory);
                if (culled || ammoFixed)
                {
                    // These LE3 sublevels can still branch on SP game classes that do not exist in LMP.
                    var sequence = package.FindExport("TheWorld.PersistentLevel.Main_Sequence");
                    if (sequence != null)
                    {
                        LevelShared.FixSequencing(sequence, levelPipeline);
                    }
                    package.Save(Path.Combine(outputPath, $"{sublevel}.pcc"), diskIOSyncLock: MilanShared.DiskIOSyncLock);
                }
            }

            // Save BioP into folder
            levelPipeline.LE3BioP.Save(Path.Combine(outputPath, Path.GetFileName(levelPipeline.LE3BioP.FilePath)), diskIOSyncLock: MilanShared.DiskIOSyncLock);
            MilanShared.RefreshMilanFiles = true;

            // The basegame BioD lost the extraction shuttle event; the shuttle never flies in without it
            BasegameExtractionShuttleRestore.Apply(levelPipeline);
        }

        /// <summary>
        /// Classes of SP auto persistent objects that are ported: the assets the level itself needs loaded. The SP lists also
        /// carry content for SP-only scenes (BioP_SPRctr's has characters, animations and an ambient performance that drags
        /// in a whole copy of the Avenger's class), which the MP map has no use for.
        /// </summary>
        private static readonly HashSet<string> PortedSPAutoPersistentClasses = new(StringComparer.OrdinalIgnoreCase)
        {
            "Texture2D", "TextureCube", "Material", "MaterialInstanceConstant", "StaticMesh", "WwiseBank", "WwiseEvent"
        };

        /// <summary>
        /// The basegame MP maps are our own copies with nothing in them, they are missing content from their SP counterparts.
        /// the SP map's m_AutoPersistentObjects (textures, materials, etc that must always be loaded with
        /// the level). Ports the local content (skipping imports) from BioP_SP[mapname] into the MP BioP,
        /// limited to <see cref="PortedSPAutoPersistentClasses"/>.
        /// </summary>
        private static void PortSPAutoPersistentObjects(LevelSpecificPipeline levelPipeline)
        {
            var spBioPName = levelPipeline.BioP.Replace("BioP_MP", "BioP_SP");
            using var spBioP = MilanShared.GetLE3Package($"{spBioPName}.pcc");
            if (spBioP == null)
            {
                MilanLog.Warning($"Could not find {spBioPName}.pcc to port m_AutoPersistentObjects from", customPrefix: levelPipeline.LogCategory);
                return;
            }

            var sourceObjects = spBioP.GetBioWorldInfo()?.GetProperty<ArrayProperty<ObjectProperty>>("m_AutoPersistentObjects");
            if (sourceObjects == null)
                return;

            var target = levelPipeline.LE3BioP;
            var targetBwi = target.GetBioWorldInfo();
            var targetObjects = targetBwi.GetProperty<ArrayProperty<ObjectProperty>>("m_AutoPersistentObjects") ?? new ArrayProperty<ObjectProperty>("m_AutoPersistentObjects");

            foreach (var objProp in sourceObjects)
            {
                // Only bring across the map's own content (textures, materials, material instances, decals, etc) -
                // imports are shared assets that don't need to be explicitly re-added.
                if (objProp.ResolveToEntry(spBioP) is not ExportEntry sourceExport)
                    continue;

                if (!PortedSPAutoPersistentClasses.Contains(sourceExport.ClassName))
                {
                    MilanLog.Information($"Not porting persistent object {sourceExport.InstancedFullPath} ({sourceExport.ClassName}) from {spBioPName}: not a level asset", customPrefix: levelPipeline.LogCategory);
                    continue;
                }

                MilanLog.Information($"Porting persistent object {sourceExport.InstancedFullPath} from {spBioPName}", customPrefix: levelPipeline.LogCategory);
                EntryExporter.ExportExportToPackage(sourceExport, target, out var newObj, levelPipeline.Cache);
                if (targetObjects.All(x => x.Value != newObj.UIndex))
                {
                    targetObjects.Add(new ObjectProperty(newObj));
                }
            }

            targetBwi.WriteProperty(targetObjects);
        }

        private static void BeginPortingGeneric(LevelSpecificPipeline levelPipeline, TieredPackageCache parent)
        {
            levelPipeline.LogCategory = $"{LOG_CATEGORY}-{levelPipeline.BioP}";
            MilanLog.Information($@"Beginning generic level port: {levelPipeline.BioP}", customPrefix: levelPipeline.LogCategory);

            // Initialize cache
            levelPipeline.Cache = parent.ChainNewCache(debugName: $"MPLevels level cache ({levelPipeline.BioP})");

            var outputPath = Path.Combine(Program.Settings.OutputModPath, @"CookedPCConsole", @"Levels", levelPipeline.BioP);
            Directory.CreateDirectory(outputPath);

            // Register donors
            // SharedMaterialDonor.RegisterLocalDonors(levelPipeline.GetDonorsPath());

            // Get BioP package
            MilanLog.Information($"Loading ME3 BioP", customPrefix: levelPipeline.LogCategory);
            var me3BioP = MilanShared.GetME3Package($"{levelPipeline.BioP}.pcc");
            levelPipeline.ME3BioP = me3BioP;
            levelPipeline.ME3Packages[levelPipeline.BioP] = me3BioP;

            // Get list of subpackages
            var subLevels = LevelShared.GetSublevelPackages(me3BioP);
            if (subLevels != null)
            {
                foreach (var level in subLevels)
                {
                    MilanLog.Information($"Loading sublevel package {level}", customPrefix: levelPipeline.LogCategory);
                    levelPipeline.ME3Packages[level] = MilanShared.GetME3Package($"{level}.pcc");
                }
            }

            PrecorrectPackages(levelPipeline);

            // Port levels
            foreach (var level in levelPipeline.ME3Packages)
            {
                var le3Package = LevelShared.PortLevel(levelPipeline, level.Value);
                MilanLevelTools.RebuildPersistentLevelChildren(le3Package.GetLevel());

                // Port LOC files
                MilanShared.PortLocalizations(le3Package.FileNameNoExtension, Directory.GetParent(le3Package.FilePath).FullName, levelPipeline.Cache, levelPipeline.LogCategory);
            }

            ConfigureBioP(levelPipeline);

            // Save BioP
            levelPipeline.LE3BioP.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
            MilanShared.RefreshMilanFiles = true;

            PostcorrectPackages(levelPipeline);

            // Unregister donors
            // SharedMaterialDonor.UnregisterLocalDonors(levelPipeline.GetDonorsPath());

            // Print donors for global shader converter.
            // MilanLog.Information("Material donors required: ", customPrefix: levelPipeline.LogCategory);
            //List<string> shadersListed = new List<string>();
            //foreach (var me3BrokenMat in levelPipeline.MaterialsNeedingDonors)
            //{
            //    ////MilanLog.Warning(me3BrokenMat.InstancedFullPath, customPrefix: levelPipeline.LogCategory);
            //    //var shaderId = SharedMaterialDonor.GetShaderIdString(me3BrokenMat);
            //    //if (!shadersListed.Contains(shaderId))
            //    //{
            //    //    // Seems some materials share shaders...?
            //    //    shadersListed.Add(shaderId);
            //    //    Debug.WriteLine($"// {me3BrokenMat.InstancedFullPath} -> ??? (??)");
            //    //    Debug.WriteLine($"{{\"{shaderId}\", null}},");
            //    //}
            //    DonorTooling.TryMakeDonor(me3BrokenMat, levelPipeline.GetStagingTemporaryDonorPath(), levelPipeline.Cache);
            //}
            // levelPipeline.MaterialsNeedingDonors.Clear();
        }

        private static void ConfigureBioP(LevelSpecificPipeline levelPipeline)
        {
            MilanLog.Information($@"Configuring LE3 BioP", customPrefix: levelPipeline.LogCategory);

            // Add SP start location for testing.
            if (levelPipeline.IsSP)
            {
                MilanShared.CreateSPStartLocation(levelPipeline.LE3BioP, levelPipeline.SPStartLocation);
            }

            int lskIndex = 1;
            var destPersistentLevel = levelPipeline.LE3BioP.GetLevel();

            // Add all LSKs for items that are in our level cache
            foreach (var ol in levelPipeline.ME3Packages.Where(x => x.Value != levelPipeline.ME3BioP))
            {
                var itemToClone = levelPipeline.ME3BioP.Exports.FirstOrDefault(x => x.ClassName == @"LevelStreamingKismet");
                EntryImporter.ImportAndRelinkEntries(EntryImporter.PortingOption.CloneAllDependencies,
                    itemToClone,
                    levelPipeline.LE3BioP, destPersistentLevel, true, new RelinkerOptionsPackage(),
                    out var portedLSK);
                portedLSK.indexValue += 1 + lskIndex++;
                (portedLSK as ExportEntry).WriteProperty(new NameProperty(MilanLevelTools.GetLevelFileName(ol.Key), "PackageName"));
            }
            MilanLevelTools.RebuildStreamingLevels(levelPipeline.LE3BioP, levelPipeline.LogCategory);

            // Port over the BioTriggerStream
            var bts = levelPipeline.ME3BioP.Exports.FirstOrDefault(x => x.ClassName == @"BioTriggerStream");
            if (bts != null)
            {
                EntryImporter.ImportAndRelinkEntries(EntryImporter.PortingOption.CloneAllDependencies, bts,
                    levelPipeline.LE3BioP, destPersistentLevel, true, new RelinkerOptionsPackage(), out var portedBts);
            }

            // Set the KillZ
            var sourceKillZ = levelPipeline.ME3BioP.GetBioWorldInfo().GetProperty<FloatProperty>("KillZ");
            if (sourceKillZ != null)
            {
                levelPipeline.LE3BioP.FindExport(@"TheWorld.PersistentLevel.BioWorldInfo_2").WriteProperty(sourceKillZ);
            }

            // Set game modes
            if (!levelPipeline.IsSP)
            {
                MilanLevelTools.SetupHordeModes(levelPipeline.LE3BioP, levelPipeline.BioP == "MPLobby");
            }

            // Default post processing
            var ppStruct = levelPipeline.ME3BioP.GetBioWorldInfo().GetProperty<StructProperty>("DefaultPostProcessSettings");
            if (ppStruct != null)
            {
                levelPipeline.LE3BioP.GetBioWorldInfo().WriteProperty(ppStruct);
            }

            // Set AdditionalPackagesToCook
            (levelPipeline.LE3BioP as MEPackage).AdditionalPackagesToCook.ReplaceAll(levelPipeline.LE3Packages.Where(x => x.Value != levelPipeline.ME3BioP).Select(x => x.Value.FileNameNoExtension));

            MilanLevelTools.RebuildPersistentLevelChildren(destPersistentLevel);
        }



        /// <summary>
        /// Makes changes in ME3 packages before attempting to port them over
        /// </summary>
        /// <param name="levelPipeline"></param>
        private static void PrecorrectPackages(LevelSpecificPipeline levelPipeline)
        {
            if (levelPipeline.IsSP)
            {
                foreach (var package in levelPipeline.ME3Packages)
                {
                    MilanLog.Information($@"Precorrecting {package.Key}", customPrefix: levelPipeline.LogCategory);

                    // SP maps should not set this property.
                    package.Value.GetBioWorldInfo().RemoveProperty("GameTypesSupportedOnThisMap");

                    if (BioTier.IsPersistentPackage(package.Value.FileNameNoExtension + ".pcc"))
                    {
                        // Change to SP for testing
                        var startLoc1 = package.Value.Exports.FirstOrDefault(x => !x.IsDefaultObject && x.ClassName == "BioStartLocationMP");
                        if (startLoc1 == null) startLoc1 = package.Value.Exports.FirstOrDefault(x => !x.IsDefaultObject && x.ClassName == "PlayerStart"); // Hydra uses this. idk why
                        levelPipeline.SPStartLocation = LevelTools.GetLocation(startLoc1);

                        var level = package.Value.GetLevelBinary();
                        for (int i = level.Actors.Count - 1; i > 0; i--)
                        {
                            if (level.Actors[i] == 0)
                                continue; // Skip.
                            var entry = package.Value.GetUExport(level.Actors[i]);
                            if (entry.ClassName == "BioStartLocationMP")
                            {
                                MilanLog.Information($"Stripping BioStartLocationMP {entry.InstancedFullPath}", customPrefix: levelPipeline.LogCategory);
                                level.Actors.RemoveAt(i);
                            }
                        }
                    }
                }
            }
            else
            {
                // MP mode

                // 08/31/2026 - is this still necessary?

                // Convert game modes to imports as that's how they will be in the target game
                var biop = levelPipeline.ME3BioP;
                var bwi = biop.GetBioWorldInfo();
                var gameTypes = bwi.GetProperty<ArrayProperty<ObjectProperty>>("GameTypesSupportedOnThisMap");
                if (gameTypes != null)
                {
                    List<IEntry> newTypes = new List<IEntry>();
                    foreach (var gameType in gameTypes)
                    {
                        var entry = gameType.ResolveToEntry(biop);
                        if (entry is ImportEntry)
                            continue; // Don't care
                        if (entry is ExportEntry exp)
                        {
                            newTypes.Add(EntryImporter.ConvertExportToImport(exp));
                        }
                    }

                    // Write it back
                    bwi.WriteProperty(new ArrayProperty<ObjectProperty>("GameTypesSupportedOnThisMap")
                    { Values = newTypes.Select(x => new ObjectProperty(x)).ToList() });
                }
            }

            levelPipeline.SpecialFixes?.PreCorrect(levelPipeline);
        }

        /// <summary>
        /// Makes changes to the ported LE3 packages after the level has been ported and saved, then saves any that were modified
        /// </summary>
        /// <param name="levelPipeline"></param>
        private static void PostcorrectPackages(LevelSpecificPipeline levelPipeline)
        {
            FogTranslucencySortFix.Apply(levelPipeline);
            foreach (var package in levelPipeline.LE3Packages.Values)
            {
                ExtractionShuttleVisibilityFix.Apply(package, levelPipeline.LogCategory);
                ExtractionShuttleLightEnvironmentFix.Apply(package, levelPipeline.LogCategory);
            }
            levelPipeline.SpecialFixes?.PostCorrect(levelPipeline);

            CorrectAmmoGrenadeContainers(levelPipeline);

            foreach (var package in levelPipeline.LE3Packages.Values)
            {
                if (package.IsModified)
                {
                    MilanLog.Information($"  Saving postcorrected package {package.FileNameNoExtension}.pcc", customPrefix: levelPipeline.LogCategory);
                    package.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
                    MilanShared.RefreshMilanFiles = true;
                }
            }
        }
    }
}
