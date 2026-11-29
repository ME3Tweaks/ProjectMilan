using LegendaryExplorerCore.Coalesced;
using LegendaryExplorerCore.Packages;
using ProjectMilanCore;
using ProjectMilanCore.Utility;

namespace ProjectMilan.Pipelines.LoadScreenHints
{
    /// <summary>
    /// Replaces every vanilla random load screen tip with multiplayer specific ones
    /// </summary>
    internal static class LoadScreenHintsPipeline
    {
        private const string LOG_CATEGORY = "MILAN-LoadScreenHints";

        private const string LoadMovieManagerSection = "sfxgame.sfxloadmoviemanager";
        private const string LoadTipsProperty = "loadtips";

        private static readonly LocalizedString ObjectivePlayerCount = new() {
            [MELocalization.INT] = "Work together as a team to complete objectives. Teams that complete objectively quickly receive better pay.",
        };

        private static readonly LocalizedString StairsSyncKill = new() {
            [MELocalization.INT] = "Legend has it that enemies have difficulty executing players on ramps.",
        };

        private static readonly LocalizedString PraetorianBarrier = new() {
            [MELocalization.INT] = "Don't cast abilities on a flying Praetorian! Some enemies put up a barrier that protects them from abilities.",
        };

        private static readonly LocalizedString DodgeOffLedges = new() {
            [MELocalization.INT] = "Walk sideways or dodge off ledges to avoid slowly climbing down ladders.",
        };

        private static readonly LocalizedString VolusCloaks = new() {
            [MELocalization.INT] = "The Volus have two cloaks, tied to their light melee and sprint melee. Each has a separate cooldown.",
        };

        private static readonly LocalizedString AbominationHeadshot = new() {
            [MELocalization.INT] = "Gibbing the head of an abomination will prevent them from blowing up.",
        };

        private static readonly LocalizedString PowerRankCombos = new() {
            [MELocalization.INT] = "Ranking up your powers increases the strength of their combo explosions, in addition to the listed effects.",
        };

        private static readonly LocalizedString PeekingCorners = new() {
            [MELocalization.INT] = "Peeking out of corners can be just as effective as taking cover, but it won't protect you from the splash damage of certain attacks.",
        };

        private static readonly LocalizedString LeadEnemiesAway = new() {
            [MELocalization.INT] = "Sometimes the best way to accomplish an objective is to lead enemies away from it.",
        };

        private static readonly LocalizedString StaggerGrabber = new() {
            [MELocalization.INT] = "Staggering an enemy that has grabbed a teammate will save them from execution.",
        };

        // Could list damage bonus amount and duration
        private static readonly LocalizedString ThermalClipPack = new() {
            [MELocalization.INT] = "Using a Thermal Clip Pack refills your ammo and grenades, as well as providing a temporary damage boost.",
        };

        // Could list invulnerability duration
        private static readonly LocalizedString OpsSurvivalPack = new() {
            [MELocalization.INT] = "Ops Survival Pack consumables instantly refill your health and shields while also giving you a brief window of invulnerability.",
        };

        private static readonly LocalizedString JuggernautSyncKill = new() {
            [MELocalization.INT] = "The Geth Juggernaut Soldier is immune to being grabbed. Use it to fend off dangerous enemies for your team.",
        };

        private static readonly LocalizedString HitscanArmor = new() {
            [MELocalization.INT] = "Hitscan weapons deal less damage per hit to armor. Projectile weapons don't have this reduction.",
        };

        private static readonly LocalizedString CombatDroneSpam = new() {
            [MELocalization.INT] = "Many large enemies ignore spawned units, such as the Combat Drone. However, they still account for them when choosing when to attack. Use this to your advantage.",
        };

        private static readonly LocalizedString CloakCooldown = new() {
            [MELocalization.INT] = "The cooldown of Tactical Cloak will override the cooldown of any other power that was used during it.",
        };

        private static readonly LocalizedString PowersThroughWalls = new() {
            [MELocalization.INT] = "Some powers, such as Shockwave, can travel through walls. Cast them where enemies are to hit them through walls.",
        };

        private static readonly LocalizedString InvisibleStillHeard = new() {
            [MELocalization.INT] = "Even if you're invisible, enemies may keep firing at your last known position. Your cloak won't hide you at close range.",
        };

        private static readonly LocalizedString MeleeAfterRevive = new() {
            [MELocalization.INT] = "Your melee attacks can be used immediately after being revived. Use them to give yourself some breathing room as you get up.",
        };

        private static readonly LocalizedString PiercingPenalty = new() {
            [MELocalization.INT] = "Piercing mods apply a damage penalty to shots that have passed a target or obstacle. Weapons that pierce on their own are unaffected.",
        };

        private static readonly LocalizedString AmmoVsDefenses = new() {
            [MELocalization.INT] = "Ammo upgrades do different damage values to different defenses.",
        };

        private static readonly LocalizedString BansheeGrabInfo = new() {
            [MELocalization.INT] = "Banshees can only pick you up if they're in their aggressive state.",
        };

        private static readonly LocalizedString AtlasWeakPoints = new() {
            [MELocalization.INT] = "The Atlas has 5 plates on the front that can be destroyed for bonus damage. Shooting the exhaust port also provides bonus damage.",
        };

        private static readonly LocalizedString IncendiaryStacking = new() {
            [MELocalization.INT] = "Incendiary ammo benefits from continuous fire. Damage increases if the target is already under the effect of incendiary ammo.",
        };

        // Spread increase is 50-60%
        private static readonly LocalizedString SeekerSwarmAccuracy = new() {
            [MELocalization.INT] = "Seeker swarms force you into a cooldown state. Your weapon accuracy is also greatly reduced.",
        };

        private static readonly LocalizedString Wave11Camping = new() {
            [MELocalization.INT] = "Enemies converge on player positions. During extraction, the wiser move may be to only get to the LZ the shuttle arrives.",
        };

        private static readonly LocalizedString LightMeleeStagger = new() {
            [MELocalization.INT] = "Light melee can stagger some enemies. When in a pinch, use a light melee to stagger an enemy that may be about to kill you or an ally.",
        };

        /// <summary>
        /// Hints in the random rotation
        /// </summary>
        private static readonly List<LocalizedString> Hints =
        [
            ObjectivePlayerCount,
            StairsSyncKill,
            PraetorianBarrier,
            DodgeOffLedges,
            VolusCloaks,
            AbominationHeadshot,
            PowerRankCombos,
            PeekingCorners,
            LeadEnemiesAway,
            StaggerGrabber,
            ThermalClipPack,
            OpsSurvivalPack,
            JuggernautSyncKill,
            HitscanArmor,
            CombatDroneSpam,
            CloakCooldown,
            PowersThroughWalls,
            InvisibleStillHeard,
            MeleeAfterRevive,
            PiercingPenalty,
            AmmoVsDefenses,
            BansheeGrabInfo,
            AtlasWeakPoints,
            IncendiaryStacking,
            SeekerSwarmAccuracy,
            Wave11Camping,
            LightMeleeStagger,
        ];

        public static void RunPipeline()
        {
            var ids = new List<int>();
            foreach(var hint in Hints)
            {
                ids.Add(MilanPipelinesShared.AssignTLK(hint));
            }

            // We have to type 1 the array. Type 0 doesn't seem to properly clear it for the engine on this specific one for some reason
            var section = MilanPipelinesShared.ConfigBundle.GetAsset("BioGame").GetOrAddSection(LoadMovieManagerSection);
            section.Remove(LoadTipsProperty);
            var property = new CoalesceProperty(LoadTipsProperty, new CoalesceValue("null", CoalesceParseAction.RemoveProperty));
            foreach (var id in ids)
            {
                property.Add(new CoalesceValue($"(GenericTip={id})", CoalesceParseAction.AddUnique));
            }
            section.AddEntry(property);
            MilanPipelinesShared.CommitConfigBundle();
            MilanLog.Information($"Replaced load screen tips with {ids.Count} hint(s)", customPrefix: LOG_CATEGORY);
        }
    }
}
