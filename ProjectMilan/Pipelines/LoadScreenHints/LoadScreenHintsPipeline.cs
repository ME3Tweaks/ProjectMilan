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
            [MELocalization.JPN] = "チームで協力して目標を達成しよう。目標を早く達成したチームほど、報酬が多くなる",
        };

        private static readonly LocalizedString StairsSyncKill = new() {
            [MELocalization.INT] = "Legend has it that enemies have difficulty executing players on ramps.",
            [MELocalization.JPN] = "スロープの上では、敵がプレイヤーにとどめを刺しにくいという噂だ",
        };

        private static readonly LocalizedString PraetorianBarrier = new() {
            [MELocalization.INT] = "Don't cast abilities on a flying Praetorian! Some enemies put up a barrier that protects them from abilities.",
            [MELocalization.JPN] = "飛行中のプラエトリアンにアビリティを使ってはいけない！一部の敵は、アビリティを防ぐバリアを張る",
        };

        private static readonly LocalizedString DodgeOffLedges = new() {
            [MELocalization.INT] = "Walk sideways or dodge off ledges to avoid slowly climbing down ladders.",
            [MELocalization.JPN] = "はしごをゆっくり降りるより、横歩きや回避で段差から降りたほうが早い",
        };

        private static readonly LocalizedString VolusCloaks = new() {
            [MELocalization.INT] = "The Volus have two cloaks, tied to their light melee and sprint melee. Each has a separate cooldown.",
            [MELocalization.JPN] = "ヴォルスのクロークは 2 つあり、弱近接攻撃とダッシュ中の近接攻撃にそれぞれ対応している。クールダウンも別々だ",
        };

        private static readonly LocalizedString AbominationHeadshot = new() {
            [MELocalization.INT] = "Gibbing the head of an abomination will prevent them from blowing up.",
            [MELocalization.JPN] = "アボミネーションの頭を吹き飛ばすと、自爆を防げる",
        };

        private static readonly LocalizedString PowerRankCombos = new() {
            [MELocalization.INT] = "Ranking up your powers increases the strength of their combo explosions, in addition to the listed effects.",
            [MELocalization.JPN] = "アビリティのランクを上げると、説明にある効果のほかに、コンボによる爆発の威力も上がる",
        };

        private static readonly LocalizedString PeekingCorners = new() {
            [MELocalization.INT] = "Peeking out of corners can be just as effective as taking cover, but it won't protect you from the splash damage of certain attacks.",
            [MELocalization.JPN] = "角からのぞき込んで撃つのは遮蔽物に身を隠すのと同じくらい有効だが、一部の攻撃の爆風は防げない",
        };

        private static readonly LocalizedString LeadEnemiesAway = new() {
            [MELocalization.INT] = "Sometimes the best way to accomplish an objective is to lead enemies away from it.",
            [MELocalization.JPN] = "時には、敵を目標から引き離すのが目標達成の一番の近道になる",
        };

        private static readonly LocalizedString StaggerGrabber = new() {
            [MELocalization.INT] = "Staggering an enemy that has grabbed a teammate will save them from execution.",
            [MELocalization.JPN] = "味方を掴んだ敵をよろめかせれば、味方がとどめを刺されるのを防げる",
        };

        // Could list damage bonus amount and duration
        private static readonly LocalizedString ThermalClipPack = new() {
            [MELocalization.INT] = "Using a Thermal Clip Pack refills your ammo and grenades, as well as providing a temporary damage boost.",
            [MELocalization.JPN] = "サーマル クリップ パックを使うと、弾薬とグレネードが補充され、一時的にダメージも上がる",
        };

        // Could list invulnerability duration
        private static readonly LocalizedString OpsSurvivalPack = new() {
            [MELocalization.INT] = "Ops Survival Pack consumables instantly refill your health and shields while also giving you a brief window of invulnerability.",
            [MELocalization.JPN] = "オプス サバイバル パックを使うと、HP とシールドが即座に全回復し、短い間だけ無敵になる",
        };

        private static readonly LocalizedString JuggernautSyncKill = new() {
            [MELocalization.INT] = "The Geth Juggernaut Soldier is immune to being grabbed. Use it to fend off dangerous enemies for your team.",
            [MELocalization.JPN] = "ゲス ジャガーノート ソルジャーは敵に掴まれない。これを活かして、危険な敵からチームを守ろう",
        };

        private static readonly LocalizedString HitscanArmor = new() {
            [MELocalization.INT] = "Hitscan weapons deal less damage per hit to armor. Projectile weapons don't have this reduction.",
            [MELocalization.JPN] = "ヒットスキャン武器は、アーマーに与える 1 発あたりのダメージが下がる。弾速のある武器には、このダメージ減少がない",
        };

        private static readonly LocalizedString CombatDroneSpam = new() {
            [MELocalization.INT] = "Many large enemies ignore spawned units, such as the Combat Drone. However, they still account for them when choosing when to attack. Use this to your advantage.",
            [MELocalization.JPN] = "大型の敵の多くは、コンバット ドローンなどの召喚したユニットを攻撃しない。ただし、ユニットがいると敵の攻撃のタイミングが変わる。これをうまく利用しよう",
        };

        private static readonly LocalizedString CloakCooldown = new() {
            [MELocalization.INT] = "The cooldown of Tactical Cloak will override the cooldown of any other power that was used during it.",
            [MELocalization.JPN] = "タクティカル クロークの使用中に他のアビリティを使うと、クールダウンはそのアビリティではなく、タクティカル クロークのものが適用される",
        };

        private static readonly LocalizedString PowersThroughWalls = new() {
            [MELocalization.INT] = "Some powers, such as Shockwave, can travel through walls. Cast them where enemies are to hit them through walls.",
            [MELocalization.JPN] = "ショックウェーブなど、一部のアビリティは壁を貫通する。敵のいる位置に向けて使えば、壁越しに当てられる",
        };

        private static readonly LocalizedString InvisibleStillHeard = new() {
            [MELocalization.INT] = "Even if you're invisible, enemies may keep firing at your last known position. Your cloak won't hide you at close range.",
            [MELocalization.JPN] = "姿を消していても、敵は最後に確認した位置を撃ち続けることがある。近距離ではクロークで姿を隠せない",
        };

        private static readonly LocalizedString MeleeAfterRevive = new() {
            [MELocalization.INT] = "Your melee attacks can be used immediately after being revived. Use them to give yourself some breathing room as you get up.",
            [MELocalization.JPN] = "蘇生された直後から近接攻撃を使える。起き上がるときに使って、態勢を立て直す余裕を作ろう",
        };

        private static readonly LocalizedString PiercingPenalty = new() {
            [MELocalization.INT] = "Piercing mods apply a damage penalty to shots that have passed a target or obstacle. Weapons that pierce on their own are unaffected.",
            [MELocalization.JPN] = "貫通モジュールを付けると、ターゲットや障害物を貫通した弾のダメージが下がる。もともと貫通する武器は影響を受けない",
        };

        private static readonly LocalizedString AmmoVsDefenses = new() {
            [MELocalization.INT] = "Ammo upgrades do different damage values to different defenses.",
            [MELocalization.JPN] = "弾薬のアップグレードは、防御の種類によって与えるダメージが変わる",
        };

        private static readonly LocalizedString BansheeGrabInfo = new() {
            [MELocalization.INT] = "Banshees can only pick you up if they're in their aggressive state.",
            [MELocalization.JPN] = "バンシーがプレイヤーを掴み上げられるのは、攻撃態勢のときだけだ",
        };

        private static readonly LocalizedString AtlasWeakPoints = new() {
            [MELocalization.INT] = "The Atlas has 5 plates on the front that can be destroyed for bonus damage. Shooting the exhaust port also provides bonus damage.",
            [MELocalization.JPN] = "アトラスの前面には 5 枚の装甲板があり、破壊するとボーナス ダメージを与えられる。排気口を撃ってもボーナス ダメージになる",
        };

        private static readonly LocalizedString IncendiaryStacking = new() {
            [MELocalization.INT] = "Incendiary ammo benefits from continuous fire. Damage increases if the target is already under the effect of incendiary ammo.",
            [MELocalization.JPN] = "インセンディリー バレットは撃ち続けるほど効果的だ。ターゲットがすでにインセンディリー バレットの効果を受けていると、ダメージが上がる",
        };

        // Spread increase is 50-60%
        private static readonly LocalizedString SeekerSwarmAccuracy = new() {
            [MELocalization.INT] = "Seeker swarms force you into a cooldown state. Your weapon accuracy is also greatly reduced.",
            [MELocalization.JPN] = "シーカー スウォームを受けると、アビリティがクールダウン状態になる。武器の命中精度も大きく下がる",
        };

        private static readonly LocalizedString Wave11Camping = new() {
            [MELocalization.INT] = "Enemies converge on player positions. During extraction, the wiser move may be to only get to the LZ the shuttle arrives.",
            [MELocalization.JPN] = "敵はプレイヤーのいる場所に集まってくる。脱出のときは、シャトルが到着してから着陸地点へ向かうほうが賢明な場合もある",
        };

        private static readonly LocalizedString LightMeleeStagger = new() {
            [MELocalization.INT] = "Light melee can stagger some enemies. When in a pinch, use a light melee to stagger an enemy that may be about to kill you or an ally.",
            [MELocalization.JPN] = "弱近接攻撃で、一部の敵をよろめかせることができる。危ないときは、自分や味方を倒しそうな敵を弱近接攻撃でよろめかせよう",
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
