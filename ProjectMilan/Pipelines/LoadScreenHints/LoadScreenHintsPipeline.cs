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
            [MELocalization.INT] = "Work together as a team to complete objectives. Teams that complete objectives quickly receive better pay.",
            [MELocalization.JPN] = "チームで協力して目標を達成しよう。目標を早く達成したチームほど、報酬が多くなる",
            [MELocalization.POL] = "Współpracuj z drużyną, aby zrealizować cele misji. Drużyny, które szybko realizują cele, otrzymują wyższe wynagrodzenie.",
            [MELocalization.FRA] = "Travaillez en équipe pour accomplir des objectifs. Les équipes qui accomplissent des objectifs rapidement sont mieux rémunérées.",
            [MELocalization.RUS] = "Работайте вместе одной командой для выполнения заданий. Команды, выполняющие задания, лучше вознаграждаются.",
        };

        private static readonly LocalizedString StairsSyncKill = new() {
            [MELocalization.INT] = "Legend has it that enemies have difficulty executing players on ramps.",
            [MELocalization.JPN] = "スロープの上では、敵がプレイヤーにとどめを刺しにくいという噂だ",
            [MELocalization.POL] = "Legenda głosi, że wrogowie mają trudności z wykonywaniem egzekucji na graczach znajdujących się na pochylniach.",
            [MELocalization.FRA] = "Selon la légende, les ennemis ont du mal à exécuter les joueurs sur les rampes.",
            [MELocalization.RUS] = "Легенда гласит, что врагам труднее поражать игроков на рампах.",
        };

        private static readonly LocalizedString PraetorianBarrier = new() {
            [MELocalization.INT] = "Don't cast abilities on a flying Praetorian! Some enemies put up a barrier that protects them from abilities.",
            [MELocalization.JPN] = "飛行中のプラエトリアンにアビリティを使ってはいけない！一部の敵は、アビリティを防ぐバリアを張る",
            [MELocalization.POL] = "Nie używaj umiejętności na latającym pretorianinie! Niektórzy wrogowie tworzą barierę chroniącą ich przed umiejętnościami.",
            [MELocalization.FRA] = "N'utilisez pas de pouvoir sur les prétoriens en vol ! Certains ennemis lévent des barrières pour les défendre des pouvoirs.",
            [MELocalization.RUS] = "Не используйте способности на летающем Преторианце! Некоторые враги обладают барьером, защищающим их от способностей.",
        };

        private static readonly LocalizedString DodgeOffLedges = new() {
            [MELocalization.INT] = "Walk sideways or dodge off ledges to avoid slowly climbing down ladders.",
            [MELocalization.JPN] = "はしごをゆっくり降りるより、横歩きや回避で段差から降りたほうが早い",
            [MELocalization.POL] = "Zejdź z krawędzi bokiem lub wykonaj unik, aby uniknąć powolnego schodzenia po drabinach.",
            [MELocalization.FRA] = "Pour éviter de descendre une échelle lentement, marchez latéralement vers le bord ou faites une esquive vers celui-ci.",
            [MELocalization.RUS] = "Перемещайтесь боком или спрыгивайте с уступов для избежания медленного спуска по лестницам.",
        };

        private static readonly LocalizedString VolusCloaks = new() {
            [MELocalization.INT] = "The Volus have two cloaks, tied to their light melee and sprint melee. Each has a separate cooldown.",
            [MELocalization.JPN] = "ヴォルスのクロークは 2 つあり、弱近接攻撃とダッシュ中の近接攻撃にそれぞれ対応している。クールダウンも別々だ",
            [MELocalization.POL] = "Volusowie mają dwa kamuflaże, aktywowane lekkim atakiem wręcz i atakiem wręcz podczas sprintu. Każdy z nich ma osobny czas odnowienia.",
            [MELocalization.FRA] = "Les Volus ont deux camouflages, associés à leur attaques rapprochées légères et en courant. Chacun d'eux a un délai séparé.",
            [MELocalization.RUS] = "У Волусов есть два вида маскировки, привязанной к их атакам ближнего боя, легкой и в рывке. У каждой свое время восстановления.",
        };

        private static readonly LocalizedString AbominationHeadshot = new() {
            [MELocalization.INT] = "Gibbing the head of an abomination will prevent them from blowing up.",
            [MELocalization.JPN] = "アボミネーションの頭を吹き飛ばすと、自爆を防げる",
            [MELocalization.POL] = "Roztrzaskanie głowy abominacji zapobiegnie jej eksplozji.",
            [MELocalization.FRA] = "Détruire la tête d'une abomination l'empêche d'exploser.",
            [MELocalization.RUS] = "Острел головы отродья предовратит его взрыв.",
        };

        private static readonly LocalizedString PowerRankCombos = new() {
            [MELocalization.INT] = "Ranking up your powers increases the strength of their combo explosions, in addition to the listed effects.",
            [MELocalization.JPN] = "アビリティのランクを上げると、説明にある効果のほかに、コンボによる爆発の威力も上がる",
            [MELocalization.POL] = "Podnoszenie poziomu mocy zwiększa siłę eksplozji ich kombinacji, niezależnie od wymienionych efektów.",
            [MELocalization.FRA] = "Augmenter le rang de vos pouvoirs accroît la force de leurs explosions en combo, en plus des effets notés.",
            [MELocalization.RUS] = "Повышение уровня ваших способностей увеличивает силу их комбинированного применения в дополнение к указанным эффектам.",
        };

        private static readonly LocalizedString PeekingCorners = new() {
            [MELocalization.INT] = "Peeking out of corners can be just as effective as taking cover, but it won't protect you from the splash damage of certain attacks.",
            [MELocalization.JPN] = "角からのぞき込んで撃つのは遮蔽物に身を隠すのと同じくらい有効だが、一部の攻撃の爆風は防げない",
            [MELocalization.POL] = "Wychylanie się zza narożników może być równie skuteczne jak korzystanie z osłony, ale nie ochroni cię przed obrażeniami obszarowymi niektórych ataków.",
            [MELocalization.FRA] = "Il peut être tout aussi efficace de regarder par un coin que de rester à couvert, mais vous serez vulnérable aux dégâts de zone de certaines attaques.",
            [MELocalization.RUS] = "Выглядывание из-за угла может быть также эффективно как нахождение в укрытии, но не защитит вас от урона по площади и некоторых атак.",
        };

        private static readonly LocalizedString LeadEnemiesAway = new() {
            [MELocalization.INT] = "Sometimes the best way to accomplish an objective is to lead enemies away from it.",
            [MELocalization.JPN] = "時には、敵を目標から引き離すのが目標達成の一番の近道になる",
            [MELocalization.POL] = "Czasami najlepszym sposobem na zrealizowanie celu misji jest odciągnięcie od niego wrogów.",
            [MELocalization.FRA] = "Parfois, la meilleure façon d'accomplir un objectif est d'éloigner les ennemis de la cible en faisant diversion.",
            [MELocalization.RUS] = "Иногда лучший способ завершить задание это увести врагов подальше.",
        };

        private static readonly LocalizedString StaggerGrabber = new() {
            [MELocalization.INT] = "Staggering an enemy that has grabbed a teammate will save them from execution.",
            [MELocalization.JPN] = "味方を掴んだ敵をよろめかせれば、味方がとどめを刺されるのを防げる",
            [MELocalization.POL] = "Wytrącenie z równowagi wroga, który pochwycił członka drużyny, uratuje go przed egzekucją.",
            [MELocalization.FRA] = "Étourdir un ennemi qui a attrapé un coéquipier lui sauvera la vie.",
            [MELocalization.RUS] = "Оглушение врага спасет схваченного им напарника от казни.",
        };

        // Could list damage bonus amount and duration
        private static readonly LocalizedString ThermalClipPack = new() {
            [MELocalization.INT] = "Using a Thermal Clip Pack refills your ammo and grenades, as well as providing a temporary damage boost.",
            [MELocalization.JPN] = "サーマル クリップ パックを使うと、弾薬とグレネードが補充され、一時的にダメージも上がる",
            [MELocalization.POL] = "Użycie pakietu pochłaniaczy ciepła uzupełnia amunicję i granaty, a także tymczasowo zwiększa zadawane obrażenia.",
            [MELocalization.FRA] = "Les boîtes de cartouches thermiques remplissent vos munitions et grenades, et procurent même une augmentation temporaire des dégâts.",
            [MELocalization.RUS] = "Использование Термозарядного Комплекта восстанавливает ваш боезапас и гранаты, а также даёт временное усиление урона.",
        };

        // Could list invulnerability duration
        private static readonly LocalizedString OpsSurvivalPack = new() {
            [MELocalization.INT] = "Ops Survival Pack consumables instantly refill your health and shields while also giving you a brief window of invulnerability.",
            [MELocalization.JPN] = "オプス サバイバル パックを使うと、HP とシールドが即座に全回復し、短い間だけ無敵になる",
            [MELocalization.POL] = "Pakiety przetrwania natychmiast uzupełniają zdrowie i tarcze, zapewniając również krótkotrwałą niewrażliwość na obrażenia.",
            [MELocalization.FRA] = "Les contenus d'un kit de survie rétablissent votre santé et vos boucliers instantanément tout en vous offrant une brève durée d'invulnérabilité.",
            [MELocalization.RUS] = "Содержимое Комплекта Выживания мгновенно восстанавливает ваше здоровье и щиты, а также даёт временную неуязвимость.",
        };

        private static readonly LocalizedString JuggernautSyncKill = new() {
            [MELocalization.INT] = "The Geth Juggernaut Soldier is immune to being grabbed. Use it to fend off dangerous enemies for your team.",
            [MELocalization.JPN] = "ゲス ジャガーノート ソルジャーは敵に掴まれない。これを活かして、危険な敵からチームを守ろう",
            [MELocalization.POL] = "Żołnierz Gethów Juggernaut jest odporny na chwytanie. Wykorzystaj to, by odeprzeć niebezpiecznych wrogów zagrażających twojej drużynie.",
            [MELocalization.FRA] = "Le Mastodonte Geth est immunisé aux attaques de prise. Faites-en usage en protégeant votre équipe des ennemis dangereux.",
            [MELocalization.RUS] = "Солдат-Джаггернаут Гетов обладает иммунитетом к захвату. Используйте его в качестве щита от опасных врагов для вашей команды.",
        };

        private static readonly LocalizedString HitscanArmor = new() {
            [MELocalization.INT] = "Hitscan weapons deal less damage per hit to armor. Projectile weapons don't have this reduction.",
            [MELocalization.JPN] = "ヒットスキャン武器は、アーマーに与える 1 発あたりのダメージが下がる。弾速のある武器には、このダメージ減少がない",
            [MELocalization.POL] = "Broń trafiająca natychmiastowo zadaje mniejsze obrażenia pancerzowi przy każdym trafieniu. Broń wystrzeliwująca pociski nie podlega tej redukcji.",
            [MELocalization.FRA] = "Les armes à impact instantané produisent moins de dégât par coup aux armures. Les armes à projectile n'ont pas cette réduction.",
            [MELocalization.RUS] = "Оружие с хитсканом дает меньше урона по броне за попадание. Оружие со снарядами не имеет данного недостатка.",
        };

        private static readonly LocalizedString CombatDroneSpam = new() {
            [MELocalization.INT] = "Many large enemies ignore spawned units, such as the Combat Drone. However, they still account for them when choosing when to attack. Use this to your advantage.",
            [MELocalization.JPN] = "大型の敵の多くは、コンバット ドローンなどの召喚したユニットを攻撃しない。ただし、ユニットがいると敵の攻撃のタイミングが変わる。これをうまく利用しよう",
            [MELocalization.POL] = "Wielu dużych wrogów ignoruje przywołane jednostki, takie jak dron bojowy. Jednak nadal biorą je pod uwagę przy podejmowaniu decyzji o tym, kiedy zaatakować. Wykorzystaj to na swoją korzyść.",
            [MELocalization.FRA] = "De nombreux ennemis de grande taille ignorent les unités produites par les joueurs, tels que les Drones de combat. Néanmoins, ils les prennent en compte au moment de décider quand attaquer. Tirez-en profit.",
            [MELocalization.RUS] = "Многие враги игнорируют призываемых юнитов, таких как Боевой Дрон. Однако, они все равно их учитывают при выборе цели. Используйте это как преимущество.",
        };

        private static readonly LocalizedString CloakCooldown = new() {
            [MELocalization.INT] = "The cooldown of Tactical Cloak will override the cooldown of any other power that was used during it.",
            [MELocalization.JPN] = "タクティカル クロークの使用中に他のアビリティを使うと、クールダウンはそのアビリティではなく、タクティカル クロークのものが適用される",
            [MELocalization.POL] = "Czas odnowienia kamuflażu taktycznego zastępuje czas odnowienia każdej innej mocy użytej podczas jego działania.",
            [MELocalization.FRA] = "Le délai du Camouflage tactique annule le délai de tout autre pouvoir qui fut utilisé pendant son utilisation.",
            [MELocalization.RUS] = "Таймер восстановления Тактической Маскировки перекрывает таймер любой другой способости, использованной вместе с ней.",
        };

        private static readonly LocalizedString PowersThroughWalls = new() {
            [MELocalization.INT] = "Some powers, such as Shockwave, can travel through walls. Cast them where enemies are to hit them through walls.",
            [MELocalization.JPN] = "ショックウェーブなど、一部のアビリティは壁を貫通する。敵のいる位置に向けて使えば、壁越しに当てられる",
            [MELocalization.POL] = "Niektóre moce, takie jak fala uderzeniowa, mogą przenikać przez ściany. Używaj ich w kierunku wrogów, aby trafić ich przez ściany.",
            [MELocalization.FRA] = "Certains pouvoirs, comme l'Onde de choc, peuvent passer à travers les murs. Utilisez-les dans la direction des ennemis pour les frapper derrière des murs.",
            [MELocalization.RUS] = "Некоторые способности, такие как Ударная Волна, могут проходить сквозь стены. Используйте их для поражения врагов за стенами.",
        };

        private static readonly LocalizedString InvisibleStillHeard = new() {
            [MELocalization.INT] = "Even if you're invisible, enemies may keep firing at your last known position. Your cloak won't hide you at close range.",
            [MELocalization.JPN] = "姿を消していても、敵は最後に確認した位置を撃ち続けることがある。近距離ではクロークで姿を隠せない",
            [MELocalization.POL] = "Nawet jeśli jesteś niewidoczny, wrogowie mogą nadal ostrzeliwać twoją ostatnią znaną pozycję. W bliskiej odległości kamuflaż cię nie ukryje.",
            [MELocalization.FRA] = "Même quand vous êtes invisible, les ennemis continuent parfois à tirer là où ils vous ont vu en dernier. Votre camouflage ne vous dissimule pas à courte portée.",
            [MELocalization.RUS] = "Даже если вы невидимы, враги могут продолжить стрелять туда, где вы были. Маскировка не скроет вас на близкой дистанции.",
        };

        private static readonly LocalizedString MeleeAfterRevive = new() {
            [MELocalization.INT] = "Your melee attacks can be used immediately after being revived. Use them to give yourself some breathing room as you get up.",
            [MELocalization.JPN] = "蘇生された直後から近接攻撃を使える。起き上がるときに使って、態勢を立て直す余裕を作ろう",
            [MELocalization.POL] = "Możesz wykonywać ataki wręcz natychmiast po wskrzeszeniu. Wykorzystaj je, aby dać sobie chwilę wytchnienia podczas wstawania.",
            [MELocalization.FRA] = "Vos attaques au corps à corps peuvent être utilisées immédiatement quand vous êtes ranimé. Faites-en usage pour vous donner un peu d'espace en vous relevant.",
            [MELocalization.RUS] = "Ваши атаки ближнего боя могут быть мгновенно использованы после оживления. Используйте их для расчистки пространства вокруг после подъема. ",
        };

        private static readonly LocalizedString PiercingPenalty = new() {
            [MELocalization.INT] = "Piercing mods apply a damage penalty to shots that have passed a target or obstacle. Weapons that pierce on their own are unaffected.",
            [MELocalization.JPN] = "貫通モジュールを付けると、ターゲットや障害物を貫通した弾のダメージが下がる。もともと貫通する武器は影響を受けない",
            [MELocalization.POL] = "Modyfikacje penetracyjne zmniejszają obrażenia zadawane przez pociski, które przebiły cel lub przeszkodę. Nie ma to wpływu na broń, która sama w sobie ma właściwości przebijające.",
            [MELocalization.FRA] = "Les modifications transperçantes appliquent une pénalité de dégât aux tirs qui traversent une cible ou un obstacle. Les armes qui transpercent par elles-mêmes n'ont pas cette pénalité.",
            [MELocalization.RUS] = "Пробивающие моды снижают урон от выстрелов, прошедших сквозь цель или препятствие. Оружие, пробивающее само по себе, эффекту не подвержено.",
        };

        private static readonly LocalizedString AmmoVsDefenses = new() {
            [MELocalization.INT] = "Ammo upgrades do different damage values to different defenses.",
            [MELocalization.JPN] = "弾薬のアップグレードは、防御の種類によって与えるダメージが変わる",
            [MELocalization.POL] = "Ulepszenia amunicji zadają różne wartości obrażeń w zależności od rodzaju obrony.",
            [MELocalization.FRA] = "Les améliorations de munitions infligent des valeurs de dégât différentes à des types de défense différents.",
            [MELocalization.RUS] = "Апгрейды боеприпасов дают разный урон против разных типов защиты.",
        };

        private static readonly LocalizedString BansheeGrabInfo = new() {
            [MELocalization.INT] = "Banshees can only pick you up if they're in their aggressive state.",
            [MELocalization.JPN] = "バンシーがプレイヤーを掴み上げられるのは、攻撃態勢のときだけだ",
            [MELocalization.POL] = "Banshee mogą cię pochwycić wyłącznie w stanie agresji.",
            [MELocalization.FRA] = "Les furies ne vous saisissent que si elles sont dans leur état agressif.",
            [MELocalization.RUS] = "Банши могут поднять вас в воздух только находясь в агрессивном состоянии.",
        };

        private static readonly LocalizedString AtlasWeakPoints = new() {
            [MELocalization.INT] = "The Atlas has 5 plates on the front that can be destroyed for bonus damage. Shooting the exhaust port also provides bonus damage.",
            [MELocalization.JPN] = "アトラスの前面には 5 枚の装甲板があり、破壊するとボーナス ダメージを与えられる。排気口を撃ってもボーナス ダメージになる",
            [MELocalization.POL] = "Atlas ma z przodu 5 płyt, które mogą być zniszczone, aby zadać dodatkowe obrażenia. Ostrzeliwanie otworu wylotowego również zadaje dodatkowe obrażenia.",
            [MELocalization.FRA] = "L'Atlas porte 5 plaques à l'avant qui peuvent être détruites pour infliger des dégâts supplémentaires. Tirer sur le pot d'échappement produit également des dégâts bonus.",
            [MELocalization.RUS] = "Атлас имеет 5 пластин спереди, которые можно разружить для дополнительного урона. Стрельба по выхлопному порту также дает дополнительный урон.",
        };

        private static readonly LocalizedString IncendiaryStacking = new() {
            [MELocalization.INT] = "Incendiary ammo benefits from continuous fire. Damage increases if the target is already under the effect of incendiary ammo.",
            [MELocalization.JPN] = "インセンディリー バレットは撃ち続けるほど効果的だ。ターゲットがすでにインセンディリー バレットの効果を受けていると、ダメージが上がる",
            [MELocalization.POL] = "Amunicja zapalająca jest skuteczniejsza przy ciągłym ostrzale. Obrażenia wzrastają, jeśli cel już znajduje się pod wpływem amunicji zapalającej.",
            [MELocalization.FRA] = "Les munitions incendiaires bénéficient des tirs continus. Les dégâts augmentent si la cible est déjà sous l'effet de munitions incendiaires.",
            [MELocalization.RUS] = "Зажигательные боеприпасы наносят дополнительный урон при продолжительном огне. Урон растет, если цель уже горит.",
        };

        // Spread increase is 50-60%
        private static readonly LocalizedString SeekerSwarmAccuracy = new() {
            [MELocalization.INT] = "Seeker swarms force you into a cooldown state. Your weapon accuracy is also greatly reduced.",
            [MELocalization.JPN] = "シーカー スウォームを受けると、アビリティがクールダウン状態になる。武器の命中精度も大きく下がる",
            [MELocalization.POL] = "Roje poszukiwaczy wymuszają stan odnowy mocy. Celność twojej broni również zostaje znacznie zmniejszona.",
            [MELocalization.FRA] = "Les nuées de drones vous infligeront des délais d'activation. Elles réduisent aussi beaucoup la précision de vos armes.",
            [MELocalization.RUS] = "Рой ищеек отправляет вас в состояние кулдауна. Точность вашего оружия также сильно снижается.",
        };

        private static readonly LocalizedString Wave11Camping = new() {
            [MELocalization.INT] = "Enemies converge on player positions. During extraction, the wiser move may be to only get to the LZ when the shuttle arrives.",
            [MELocalization.JPN] = "敵はプレイヤーのいる場所に集まってくる。脱出のときは、シャトルが到着してから着陸地点へ向かうほうが賢明な場合もある",
            [MELocalization.POL] = "Wrogowie skupiają się wokół pozycji graczy. Podczas ewakuacji rozsądniej może być dotrzeć do strefy lądowania dopiero po przybyciu promu.",
            [MELocalization.FRA] = "Les ennemis convergent vers les positions des joueurs. Au moment d'évacuer, il serait avisé de ne se rendre à la zone d'évacuation que lorsque la navette arrive.",
            [MELocalization.RUS] = "Враги стремятся на позиции игроков. Во время эвакуации разумнее будет выходить на посадочную площадку только к моменту прибытия шаттла.",
        };

        private static readonly LocalizedString LightMeleeStagger = new() {
            [MELocalization.INT] = "Light melee can stagger some enemies. When in a pinch, use a light melee to stagger an enemy that may be about to kill you or an ally.",
            [MELocalization.JPN] = "弱近接攻撃で、一部の敵をよろめかせることができる。危ないときは、自分や味方を倒しそうな敵を弱近接攻撃でよろめかせよう",
            [MELocalization.POL] = "Lekki atak wręcz może wytrącić niektórych wrogów z równowagi. W sytuacji krytycznej użyj lekkiego ataku wręcz, aby oszołomić przeciwnika, który może za chwilę zabić ciebie lub twojego sojusznika.",
            [MELocalization.FRA] = "Les attaques au corps à corps rapides peuvent étourdir certains ennemis. Dans une mauvaise passe, faites une attaque rapide pour étourdir un ennemi sur le point de vous tuer ou de tuer un allié.",
            [MELocalization.RUS] = "Легкие атаки ближнег боя могут оглушить некоторых врагов. В опасной ситуации атакуйте в ближнем бою, чтобы оглушить врага, готового убить вас или напарника.",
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
