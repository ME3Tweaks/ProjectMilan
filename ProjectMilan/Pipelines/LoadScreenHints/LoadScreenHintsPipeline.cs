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
            [MELocalization.JPN] = "チームで協力して目標を達成しましょう。目標を早く達成したチームは、より多くの報酬を得られます。",
            [MELocalization.POL] = "Współpracuj z drużyną, aby zrealizować cele misji. Drużyny, które szybko realizują cele, otrzymują wyższe wynagrodzenie.",
            [MELocalization.FRA] = "Travaillez en équipe pour accomplir des objectifs. Les équipes qui accomplissent des objectifs rapidement sont mieux rémunérées.",
            [MELocalization.RUS] = "Работайте вместе одной командой для выполнения заданий. Команды, выполняющие задания быстро, лучше вознаграждаются.",
            [MELocalization.DEU] = "Arbeitet als Team zusammen, um Ziele zu erreichen. Teams, die ihre Ziele zügig erfüllen, erhalten eine bessere Bezahlung.",
            [MELocalization.ESN] = "Trabajad juntos para completar los objetivos. Los equipos que completan sus objetivos rápidamente reciben una mejor remuneración.",
            [MELocalization.ITA] = "Collaborate come una team per completare gli obiettivi. Le squadre che li completano rapidamente ricevono una ricompensa migliore.",
        };

        private static readonly LocalizedString StairsSyncKill = new() {
            [MELocalization.INT] = "Legend has it that enemies have difficulty executing players on ramps.",
            [MELocalization.JPN] = "スロープの上では、敵がプレイヤーにとどめを刺しにくくなるという噂があります。",
            [MELocalization.POL] = "Legenda głosi, że wrogowie mają trudności z wykonywaniem egzekucji na graczach znajdujących się na pochylniach.",
            [MELocalization.FRA] = "Selon la légende, les ennemis ont du mal à exécuter les joueurs sur les rampes.",
            [MELocalization.RUS] = "Легенда гласит, что врагам труднее наносить смертельные атаки игрокам на наклонных плоскостях.",
            [MELocalization.DEU] = "Einer Legende zufolge haben Feinde Schwierigkeiten, Spieler auf Rampen hinzurichten.",
            [MELocalization.ESN] = "Las leyendas dicen que a los enemigos les resulta difícil ejecutar a los jugadores que se encuentran en rampas.",
            [MELocalization.ITA] = "Leggenda narra che i nemici abbiano difficoltà a giustiziare i giocatori sulle rampe.",
        };

        private static readonly LocalizedString PraetorianBarrier = new() {
            [MELocalization.INT] = "Don't cast abilities on a flying Praetorian! Some enemies put up a barrier that protects them from abilities.",
            [MELocalization.JPN] = "飛行中のプラエトリアンにアビリティを使ってはいけません！一部の敵は、アビリティから守るバリアを張ります。",
            [MELocalization.POL] = "Nie używaj umiejętności na latającym pretorianinie! Niektórzy wrogowie tworzą barierę chroniącą ich przed umiejętnościami.",
            [MELocalization.FRA] = "N'utilisez pas de pouvoir sur les prétoriens en vol ! Certains ennemis lévent des barrières pour les défendre des pouvoirs.",
            [MELocalization.RUS] = "Не используйте способности на летающем Преторианце! Некоторые враги активируют барьер, защищающий их от способностей.",
            [MELocalization.DEU] = "Setze keine Fähigkeiten gegen einen fliegenden Prätorianer ein! Manche Gegner errichten eine Barriere, die sie vor Fähigkeiten schützt.",
            [MELocalization.ESN] = "¡No lances habilidades contra un pretoriano que vuela! Algunos enemigos crean una barrera que les protege de las habilidades.",
            [MELocalization.ITA] = "Non usare poteri su un Pretoriano in volo! Alcuni nemici erigono una barriera che li protegge dai poteri.",
        };

        private static readonly LocalizedString DodgeOffLedges = new() {
            [MELocalization.INT] = "Walk sideways or dodge off ledges to avoid slowly climbing down ladders.",
            [MELocalization.JPN] = "はしごをゆっくり降りるより、横歩きや回避で段差から降りたほうが早いです。",
            [MELocalization.POL] = "Zejdź z krawędzi bokiem lub wykonaj unik, aby uniknąć powolnego schodzenia po drabinach.",
            [MELocalization.FRA] = "Pour éviter de descendre une échelle lentement, marchez latéralement vers le bord ou faites une esquive vers celui-ci.",
            [MELocalization.RUS] = "Перемещайтесь боком или спрыгивайте с уступов для избежания медленного спуска по лестницам.",
            [MELocalization.DEU] = "Gehe seitwärts oder weiche von Vorsprüngen aus, um zu vermeiden, langsam Leitern hinabzuklettern.",
            [MELocalization.ESN] = "Camina de lado o esquiva los bordes para evitar tener que bajar lentamente por las escaleras.",
            [MELocalization.ITA] = "Cammina lateralmente o usa la schivata per scendere dalle sporgenze ed evitare di calarti lentamente dalle scale a pioli",
        };

        private static readonly LocalizedString VolusCloaks = new() {
            [MELocalization.INT] = "The Volus have two cloaks, tied to their light melee and sprint melee. Each has a separate cooldown.",
            [MELocalization.JPN] = "ヴォルスのクロークは 2 つあり、弱近接攻撃とダッシュ中の近接攻撃にそれぞれ対応しています。クールダウンも別々です。",
            [MELocalization.POL] = "Volusowie mają dwa kamuflaże, aktywowane lekkim atakiem wręcz i atakiem wręcz podczas sprintu. Każdy z nich ma osobny czas odnowienia.",
            [MELocalization.FRA] = "Les Volus ont deux camouflages, associés à leur attaques rapprochées légères et en courant. Chacun d'eux a un délai séparé.",
            [MELocalization.RUS] = "У Волусов есть два вида маскировки, привязанной к их атакам ближнего боя, легкой и в рывке. У каждой свое время восстановления.",
            [MELocalization.DEU] = "Die Volus verfügen über zwei Tarnfähigkeiten, die an ihre leichten Nahkampfangriffe beziehungsweise ihre Sturm-Nahkampfangriffe gekoppelt sind. Beide haben eine jeweils eigene Abklingzeit.",
            [MELocalization.ESN] = "Los Volus tienen dos ocultas, asociadas a su ataque ligero cuerpo a cuerpo y a su ataque cuerpo a cuerpo en carrera. Cada una tiene un tiempo de recarga independiente.",
            [MELocalization.ITA] = "I volus dispongono di due occultamenti, legati all'attacco corpo a corpo leggero e a quello in scatto. Ognuno ha un un cooldown separato.",
        };

        private static readonly LocalizedString AbominationHeadshot = new() {
            [MELocalization.INT] = "Gibbing the head of an abomination will prevent them from blowing up.",
            [MELocalization.JPN] = "アボミネーションの頭を破壊すると、自爆を防げます。",
            [MELocalization.POL] = "Roztrzaskanie głowy abominacji zapobiegnie jej eksplozji.",
            [MELocalization.FRA] = "Détruire la tête d'une abomination l'empêche d'exploser.",
            [MELocalization.RUS] = "Отстрел головы отродья предовратит его взрыв.",
            [MELocalization.DEU] = "Wenn man einem Monster den Kopf abtrennt, verhindert man, dass es explodiert.",
            [MELocalization.ESN] = "Si le destrozás la cabeza a una abominación, evitarás que explote.",
            [MELocalization.ITA] = "Distruggere la testa di un Abominio gli impedirà di esplodere",
        };

        private static readonly LocalizedString PowerRankCombos = new() {
            [MELocalization.INT] = "Ranking up your powers increases the strength of their combo explosions, in addition to the listed effects.",
            [MELocalization.JPN] = "アビリティのランクを上げると、説明にある効果のほかに、コンボによる爆発の威力も上がります。",
            [MELocalization.POL] = "Podnoszenie poziomu mocy zwiększa siłę eksplozji ich kombinacji, niezależnie od wymienionych efektów.",
            [MELocalization.FRA] = "Augmenter le rang de vos pouvoirs accroît la force de leurs explosions en combo, en plus des effets notés.",
            [MELocalization.RUS] = "Повышение уровня ваших способностей увеличивает силу их комбинированного применения в дополнение к указанным эффектам.",
            [MELocalization.DEU] = "Durch das Verbessern deiner Fähigkeiten erhöht sich zusätzlich zu den aufgeführten Effekten auch die Stärke ihrer Kombinationsexplosionen.",
            [MELocalization.ESN] = "Al subir de nivel tus poderes, la potencia de sus explosiones combinadas también aumenta, en adición a los efectos indicados.",
            [MELocalization.ITA] = "Far salire di grado i tuoi poteri aumenta l'efficacia delle loro esplosioni combo, oltre agli effetti elencati.",
        };

        private static readonly LocalizedString PeekingCorners = new() {
            [MELocalization.INT] = "Peeking out of corners can be just as effective as taking cover, but it won't protect you from the splash damage of certain attacks.",
            [MELocalization.JPN] = "角からのぞき込んで撃つのは遮蔽物に身を隠すのと同じくらい有効ですが、一部の攻撃の爆風は防げません。",
            [MELocalization.POL] = "Wychylanie się zza narożników może być równie skuteczne jak korzystanie z osłony, ale nie ochroni cię przed obrażeniami obszarowymi niektórych ataków.",
            [MELocalization.FRA] = "Il peut être tout aussi efficace de regarder par un coin que de rester à couvert, mais vous serez vulnérable aux dégâts de zone de certaines attaques.",
            [MELocalization.RUS] = "Выглядывание из-за угла может быть так же эффективно, как нахождение в укрытии, но не защитит вас от урона по площади и некоторых атак.",
            [MELocalization.DEU] = "Hervorlugen aus Ecken kann genauso effektiv sein wie in Deckung zu gehen, doch vor dem Flächenschaden bestimmter Angriffe schützt es dich nicht.",
            [MELocalization.ESN] = "Asomarse por las esquinas puede ser tan eficaz como ponerse a cubierto, pero no te protegerá del daño colateral de ciertos ataques.",
            [MELocalization.ITA] = "Sporgersi dagli angoli può essere efficace quanto mettersi al riparo, ma non ti proteggerà dai danni ad area di certi attacchi.",
        };

        private static readonly LocalizedString LeadEnemiesAway = new() {
            [MELocalization.INT] = "Sometimes the best way to accomplish an objective is to lead enemies away from it.",
            [MELocalization.JPN] = "時には、敵を目標から引き離すのが目標達成の一番の近道になります。",
            [MELocalization.POL] = "Czasami najlepszym sposobem na zrealizowanie celu misji jest odciągnięcie od niego wrogów.",
            [MELocalization.FRA] = "Parfois, la meilleure façon d'accomplir un objectif est d'éloigner les ennemis de la cible en faisant diversion.",
            [MELocalization.RUS] = "Иногда лучший способ завершить задание — это увести врагов подальше.",
            [MELocalization.DEU] = "Manchmal ist der beste Weg, ein Ziel zu erreichen, die Feinde davon wegzulocken.",
            [MELocalization.ESN] = "A veces, la mejor forma de alcanzar un objetivo es alejar a los enemigos de él.",
            [MELocalization.ITA] = "A volte il modo migliore per raggiungere un obiettivo è allontanare da esso i nemici.",
        };

        private static readonly LocalizedString StaggerGrabber = new() {
            [MELocalization.INT] = "Staggering an enemy that has grabbed a teammate will save them from execution.",
            [MELocalization.JPN] = "味方をつかんだ敵をよろめかせれば、味方がとどめを刺されるのを防げます。",
            [MELocalization.POL] = "Wytrącenie z równowagi wroga, który pochwycił członka drużyny, uratuje go przed egzekucją.",
            [MELocalization.FRA] = "Étourdir un ennemi qui a attrapé un coéquipier lui sauvera la vie.",
            [MELocalization.RUS] = "Оглушение врага спасет схваченного им напарника от казни.",
            [MELocalization.DEU] = "Einen Gegner, der einen Teamkameraden gepackt hat, ins Taumeln zu bringen, bewahrt diesen vor einer Hinrichtung.",
            [MELocalization.ESN] = "Aturdir a un enemigo que haya agarrado a un compañero de equipo evitará que lo ejecute.",
            [MELocalization.ITA] = "Stordire un nemico che ha afferrato un compagno di squadra lo salverà dall'esecuzione.",
        };

        // Could list damage bonus amount and duration
        private static readonly LocalizedString ThermalClipPack = new() {
            [MELocalization.INT] = "Using a Thermal Clip Pack refills your ammo and grenades, as well as providing a temporary damage boost.",
            [MELocalization.JPN] = "サーマルクリップパックを使うと、弾薬とグレネードが補充され、一時的にダメージも上がります。",
            [MELocalization.POL] = "Użycie pakietu pochłaniaczy ciepła uzupełnia amunicję i granaty, a także tymczasowo zwiększa zadawane obrażenia.",
            [MELocalization.FRA] = "Les boîtes de cartouches thermiques remplissent vos munitions et grenades, et procurent même une augmentation temporaire des dégâts.",
            [MELocalization.RUS] = "Использование Термозарядного Комплекта восстанавливает ваш боезапас и гранаты, а также даёт временное увеличение урона.",
            [MELocalization.DEU] = "Die Verwendung eines Thermomagazin-Packs füllt deine Munition und Granaten auf und gewährt zudem einen vorübergehenden Schadensbonus.",
            [MELocalization.ESN] = "Al usar un pack de cargadores, se recargan las municiones y las granadas, además de proporcionar un aumento temporal del daño.",
            [MELocalization.ITA] = "L'uso di un pacchetto di clip termiche ripristina munizioni e granate, oltre a fornire un bonus temporaneo ai danni",
        };

        // Could list invulnerability duration
        private static readonly LocalizedString OpsSurvivalPack = new() {
            [MELocalization.INT] = "Ops Survival Pack consumables instantly refill your health and shields while also giving you a brief window of invulnerability.",
            [MELocalization.JPN] = "オプスサバイバルパックを使うと、HPとシールドが即座に全回復し、短い間だけ無敵になります。",
            [MELocalization.POL] = "Pakiety przetrwania natychmiast uzupełniają zdrowie i tarcze, zapewniając również krótkotrwałą niewrażliwość na obrażenia.",
            [MELocalization.FRA] = "Les contenus d'un kit de survie rétablissent votre santé et vos boucliers instantanément tout en vous offrant une brève durée d'invulnérabilité.",
            [MELocalization.RUS] = "Содержимое Комплекта Выживания мгновенно восстанавливает ваше здоровье и щиты, а также даёт временную неуязвимость.",
            [MELocalization.DEU] = "Die Verbrauchsgüter des Operation-Überlebenspacks füllen sofort deine Gesundheit und Schilde wieder auf und gewähren gleichzeitig ein kurzes Zeitfenster der Unverwundbarkeit.",
            [MELocalization.ESN] = "Los packs de supervivencia te permiten recuperar salud y escudos al instante, además de proporcionarte un breve periodo de invulnerabilidad.",
            [MELocalization.ITA] = "I Kit di sopravvivenza ripristinano istantaneamente salute e scudi, conferendo anche una breve finestra di invulnerabilità.",
        };

        private static readonly LocalizedString JuggernautSyncKill = new() {
            [MELocalization.INT] = "The Geth Juggernaut Soldier is immune to being grabbed. Use it to fend off dangerous enemies for your team.",
            [MELocalization.JPN] = "ゲスジャガーノートソルジャーは敵につかまれません。これを活かして、危険な敵からチームを守りましょう。",
            [MELocalization.POL] = "Żołnierz Gethów Juggernaut jest odporny na chwytanie. Wykorzystaj to, by odeprzeć niebezpiecznych wrogów zagrażających twojej drużynie.",
            [MELocalization.FRA] = "Le Mastodonte Geth est immunisé aux attaques de prise. Faites-en usage en protégeant votre équipe des ennemis dangereux.",
            [MELocalization.RUS] = "Солдат-Джаггернаут Гетов обладает иммунитетом к захвату. Используйте его в качестве щита от опасных врагов для вашей команды.",
            [MELocalization.DEU] = "Der Geth-Juggernaut-Soldat ist immun gegen Greifangriffe. Setze ihn ein, um gefährliche Gegner von deinem Team fernzuhalten.",
            [MELocalization.ESN] = "El soldado Juggernaut geth es inmune a los agarres. Úsalo para proteger a tu equipo de enemigos peligrosos.",
            [MELocalization.ITA] = "Il Soldato Geth Juggernaut è immune alle prese. Usalo per tenere a bada i nemici più pericolosi e proteggere la squadra",
        };

        private static readonly LocalizedString HitscanArmor = new() {
            [MELocalization.INT] = "Hitscan weapons deal less damage per hit to armor. Projectile weapons don't have this reduction.",
            [MELocalization.JPN] = "ヒットスキャン武器は、アーマーに与える１発あたりのダメージが下がります。弾速のある武器には、このダメージ減少がありません。",
            [MELocalization.POL] = "Broń trafiająca natychmiastowo zadaje mniejsze obrażenia pancerzowi przy każdym trafieniu. Broń wystrzeliwująca pociski nie podlega tej redukcji.",
            [MELocalization.FRA] = "Les armes à impact instantané produisent moins de dégât par coup aux armures. Les armes à projectile n'ont pas cette réduction.",
            [MELocalization.RUS] = "Оружие с хитсканом наносит меньше урона по броне за попадание. Оружие со снарядами лишено данного недостатка.",
            [MELocalization.DEU] = "Hitscan-Waffen verursachen bei Treffern gegen Panzerung weniger Schaden. Projektilwaffen unterliegen dieser Reduzierung nicht.",
            [MELocalization.ESN] = "Las armas de impacto directo infligen menos daño por impacto a la armadura. Las armas de proyectiles no sufren esta reducción.",
            [MELocalization.ITA] = "Le armi hitscan infliggono meno danni per colpo alle corazze. Le armi a proiettili non subiscono questa riduzione.",
        };

        private static readonly LocalizedString CombatDroneSpam = new() {
            [MELocalization.INT] = "Many large enemies ignore spawned units, such as the Combat Drone. However, they still account for them when choosing when to attack. Use this to your advantage.",
            [MELocalization.JPN] = "多くの大型の敵は、コンバットドローンなどの召喚ユニットを攻撃しません。ただし、召喚ユニットがいると敵の攻撃のタイミングが変わります。これをうまく利用しましょう。",
            [MELocalization.POL] = "Wielu dużych wrogów ignoruje przywołane jednostki, takie jak dron bojowy. Jednak nadal biorą je pod uwagę przy podejmowaniu decyzji o tym, kiedy zaatakować. Wykorzystaj to na swoją korzyść.",
            [MELocalization.FRA] = "De nombreux ennemis de grande taille ignorent les unités produites par les joueurs, tels que les Drones de combat. Néanmoins, ils les prennent en compte au moment de décider quand attaquer. Tirez-en profit.",
            [MELocalization.RUS] = "Многие крупные враги игнорируют призываемых юнитов, таких как Боевой Дрон. Однако, они все равно их учитывают при выборе цели. Используйте это как преимущество.",
            [MELocalization.DEU] = "Viele große Gegner ignorieren erzeugte Einheiten, wie zum Beispiel die Kampfdrohne. Dennoch beziehen sie diese in ihre Überlegungen ein, wenn sie entscheiden, wann sie angreifen. Nutze dies zu deinem Vorteil.",
            [MELocalization.ESN] = "Muchos enemigos grandes ignoran a las unidades generadas, como el dron de combate. Sin embargo, sí que las tienen en cuenta a la hora de decidir cuándo atacar. Aprovecha esto en tu beneficio.",
            [MELocalization.ITA] = "Molti nemici di grandi dimensioni ignorano le unità evocate, come il Drone da combattimento. Tuttavia, ne tengono comunque conto quando decidono quando attaccare. Sfrutta questo aspetto a tuo vantaggio.",
        };

        private static readonly LocalizedString CloakCooldown = new() {
            [MELocalization.INT] = "The cooldown of Tactical Cloak will override the cooldown of any other power that was used during it.",
            [MELocalization.JPN] = "タクティカルクロークの使用中に他のアビリティを使うと、クールダウンはそのアビリティではなく、タクティカルクロークのものが適用されます。",
            [MELocalization.POL] = "Czas odnowienia kamuflażu taktycznego zastępuje czas odnowienia każdej innej mocy użytej podczas jego działania.",
            [MELocalization.FRA] = "Le délai du Camouflage tactique annule le délai de tout autre pouvoir qui fut utilisé pendant son utilisation.",
            [MELocalization.RUS] = "Таймер восстановления Тактической Маскировки замещает таймер любой другой способости, использованной вместе с ней.",
            [MELocalization.DEU] = "Die Abklingzeit der Taktischen Tarnung überschreibt die Abklingzeit jeder anderen Fähigkeit, die währenddessen eingesetzt wurde.",
            [MELocalization.ESN] = "El tiempo de recarga de la ocultación táctica anulará el tiempo de recarga de cualquier otro poder que se haya utilizado mientras estaba activa.",
            [MELocalization.ITA] = "Il cooldown di Occultamento tattico sostituisce quello di qualsiasi altro potere utilizzato mentre è attivo.",
        };

        private static readonly LocalizedString PowersThroughWalls = new() {
            [MELocalization.INT] = "Some powers, such as Shockwave, can travel through walls. Cast them where enemies are to hit them through walls.",
            [MELocalization.JPN] = "ショックウェーブなど、一部のアビリティは壁を貫通します。敵のいる位置に向けて使えば、壁越しに当てられます。",
            [MELocalization.POL] = "Niektóre moce, takie jak fala uderzeniowa, mogą przenikać przez ściany. Używaj ich w kierunku wrogów, aby trafić ich przez ściany.",
            [MELocalization.FRA] = "Certains pouvoirs, comme l'Onde de choc, peuvent passer à travers les murs. Utilisez-les dans la direction des ennemis pour les frapper derrière des murs.",
            [MELocalization.RUS] = "Некоторые способности, такие как Ударная Волна, могут проходить сквозь стены. Используйте их для поражения врагов за стенами.",
            [MELocalization.DEU] = "Einige Fähigkeiten, wie etwa „Schockwelle“, können durch Wände hindurchwirken. Setze sie dort ein, wo sich Gegner befinden, um sie durch Wände hindurch zu treffen.",
            [MELocalization.ESN] = "Algunos poderes, como onda de cheque, pueden atravesar paredes. Lánzalos hacia donde estén los enemigos para alcanzarlos a través de las paredes.",
            [MELocalization.ITA] = "Alcuni poteri, come Onda d'urto, possono attraversare i muri. Usali in direzione dei nemici per colpirli attraverso le pareti.",
        };

        private static readonly LocalizedString InvisibleStillHeard = new() {
            [MELocalization.INT] = "Even if you're invisible, enemies may keep firing at your last known position. Your cloak won't hide you at close range.",
            [MELocalization.JPN] = "姿を消していても、敵は最後に確認した位置を撃ち続けることがあります。近距離ではクロークで姿を隠せません。",
            [MELocalization.POL] = "Nawet jeśli jesteś niewidoczny, wrogowie mogą nadal ostrzeliwać twoją ostatnią znaną pozycję. W bliskiej odległości kamuflaż cię nie ukryje.",
            [MELocalization.FRA] = "Même quand vous êtes invisible, les ennemis continuent parfois à tirer là où ils vous ont vu en dernier. Votre camouflage ne vous dissimule pas à courte portée.",
            [MELocalization.RUS] = "Даже если вы невидимы, враги могут продолжить стрелять по вашей последней известной позиции. Маскировка не скроет вас на близкой дистанции.",
            [MELocalization.DEU] = "Selbst wenn du unsichtbar bist, könnten Gegner weiterhin auf deine zuletzt bekannte Position feuern. Deine Tarnung schützt dich nicht, wenn sie zu nah dran sind.",
            [MELocalization.ESN] = "Aunque estés invisible, es posible que los enemigos sigan disparando hacia tu última posición conocida. Tu camuflaje no te ocultará a corta distancia.",
            [MELocalization.ITA] = "Anche se sei invisibile, i nemici potrebbero continuare a sparare verso la tua ultima posizione nota. L'occultamento non ti nasconderà a distanza ravvicinata.",
        };

        private static readonly LocalizedString MeleeAfterRevive = new() {
            [MELocalization.INT] = "Your melee attacks can be used immediately after being revived. Use them to give yourself some breathing room as you get up.",
            [MELocalization.JPN] = "蘇生された直後から近接攻撃を使えます。起き上がるときに使って、態勢を立て直す余裕を作りましょう。",
            [MELocalization.POL] = "Możesz wykonywać ataki wręcz natychmiast po wskrzeszeniu. Wykorzystaj je, aby dać sobie chwilę wytchnienia podczas wstawania.",
            [MELocalization.FRA] = "Vos attaques au corps à corps peuvent être utilisées immédiatement quand vous êtes ranimé. Faites-en usage pour vous donner un peu d'espace en vous relevant.",
            [MELocalization.RUS] = "Ваши атаки ближнего боя могут быть использованы сразу же после оживления — это пригодится для расчистки пространства вокруг себя.",
            [MELocalization.DEU] = "Nahkampfangriffe kannst du sofort nach deiner Wiederbelebung einsetzen. Nutze sie, um dir beim Aufstehen etwas Luft zu verschaffen.",
            [MELocalization.ESN] = "Puedes utilizar tus ataques cuerpo a cuerpo inmediatamente después de revivirte. Úsalos para ganar un respiro mientras te levantas.",
            [MELocalization.ITA] = "Puoi usare gli attacchi in mischia subito dopo essere stato rianimato. Usali per crearti un po' di spazio mentre ti rialzi.",
        };

        private static readonly LocalizedString PiercingPenalty = new() {
            [MELocalization.INT] = "Piercing mods apply a damage penalty to shots that have passed a target or obstacle. Weapons that pierce on their own are unaffected.",
            [MELocalization.JPN] = "貫通モジュールを付けると、ターゲットや障害物を貫通した弾のダメージが下がります。もともと貫通能力を持つ武器は影響を受けません。",
            [MELocalization.POL] = "Modyfikacje penetracyjne zmniejszają obrażenia zadawane przez pociski, które przebiły cel lub przeszkodę. Nie ma to wpływu na broń, która sama w sobie ma właściwości przebijające.",
            [MELocalization.FRA] = "Les modifications transperçantes appliquent une pénalité de dégât aux tirs qui traversent une cible ou un obstacle. Les armes qui transpercent par elles-mêmes n'ont pas cette pénalité.",
            [MELocalization.RUS] = "Пробивающие моды снижают урон от выстрелов, прошедших сквозь цель или препятствие. Оружие, пробивающее само по себе, этому эффекту не подвержено.",
            [MELocalization.DEU] = "Panzerbrenchende Modifikationen bewirken einen Schadensabzug bei Schüssen, die ein Ziel oder Hindernis durchschlagen haben. Waffen, die von selbst durchdringen, sind davon nicht betroffen.",
            [MELocalization.ESN] = "Las modificaciones de penetración aplican una penalización de daño a los disparos que han sobrepasado un objetivo u obstáculo. Las armas que ya tienen capacidad de penetración por sí mismas no sufren este efecto.",
            [MELocalization.ITA] = "Le mod di perforazione applicano una penalità ai danni per i colpi che hanno attraversato un bersaglio o un ostacolo. Le armi con perforazione integrata non subiscono questo effetto.",
        };

        private static readonly LocalizedString AmmoVsDefenses = new() {
            [MELocalization.INT] = "Ammo upgrades do different damage values to different defenses.",
            [MELocalization.JPN] = "弾薬のアップグレードは、防御の種類によって与えるダメージが変わります。",
            [MELocalization.POL] = "Ulepszenia amunicji zadają różne wartości obrażeń w zależności od rodzaju obrony.",
            [MELocalization.FRA] = "Les améliorations de munitions infligent des valeurs de dégât différentes à des types de défense différents.",
            [MELocalization.RUS] = "Апгрейды боеприпасов дают разный урон против разных типов защиты.",
            [MELocalization.DEU] = "Munitions-Upgrades verursachen bei verschiedenen Verteidigungen unterschiedlich hohe Schadenswerte.",
            [MELocalization.ESN] = "Las bonificaciones de munición infligen distintos daños a las distintas defensas.",
            [MELocalization.ITA] = "I potenziamenti munizioni infliggono danni diversi a seconda del tipo di difesa.",
        };

        private static readonly LocalizedString BansheeGrabInfo = new() {
            [MELocalization.INT] = "Banshees can only pick you up if they're in their aggressive state.",
            [MELocalization.JPN] = "バンシーがプレイヤーをつかみ上げられるのは、攻撃態勢のときだけです。",
            [MELocalization.POL] = "Banshee mogą cię pochwycić wyłącznie w stanie agresji.",
            [MELocalization.FRA] = "Les furies ne vous saisissent que si elles sont dans leur état agressif.",
            [MELocalization.RUS] = "Банши могут поднять вас в воздух, только находясь в агрессивном состоянии.",
            [MELocalization.DEU] = "Banshees können dich nur dann hochheben, wenn sie sich in ihrem aggressiven Zustand befinden.",
            [MELocalization.ESN] = "Las banshees solo pueden llevarte si se encuentran en su estado agresivo.",
            [MELocalization.ITA] = "Le Banshee possono afferrarti solo quando si trovano in stato aggressivo.",
        };

        private static readonly LocalizedString AtlasWeakPoints = new() {
            [MELocalization.INT] = "The Atlas has 5 plates on the front that can be destroyed for bonus damage. Shooting the exhaust port also provides bonus damage.",
            [MELocalization.JPN] = "アトラスの前面には５枚の装甲板があり、破壊するとボーナスダメージを与えられます。排気口を撃ってもボーナスダメージになります。",
            [MELocalization.POL] = "Atlas ma z przodu 5 płyt, które mogą być zniszczone, aby zadać dodatkowe obrażenia. Ostrzeliwanie otworu wylotowego również zadaje dodatkowe obrażenia.",
            [MELocalization.FRA] = "L'Atlas porte 5 plaques à l'avant qui peuvent être détruites pour infliger des dégâts supplémentaires. Tirer sur le pot d'échappement produit également des dégâts bonus.",
            [MELocalization.RUS] = "Атлас имеет 5 пластин спереди, которые можно уничтожить для нанесения дополнительного урона. Стрельба по выхлопному порту также дает дополнительный урон.",
            [MELocalization.DEU] = "Der Atlas verfügt an der Vorderseite über 5 Platten, die zerstört werden können, um Bonusschaden zu verursachen. Auch das Beschießen des Auspuffs gewährt Bonusschaden.",
            [MELocalization.ESN] = "El Atlas tiene 5 placas frontales que pueden destruirse para infligir daño adicional. Disparar al orificio de escape también proporciona daño adicional.",
            [MELocalization.ITA] = "L'Atlas ha 5 piastre frontali che possono essere distrutte per infliggere danni bonus. Anche sparare alla bocchetta di scarico infligge danni bonus.",
        };

        private static readonly LocalizedString IncendiaryStacking = new() {
            [MELocalization.INT] = "Incendiary ammo benefits from continuous fire. Damage increases if the target is already under the effect of incendiary ammo.",
            [MELocalization.JPN] = "インセンディリー弾は撃ち続けるほど効果的です。ターゲットがすでにインセンディリー弾の効果を受けていると、ダメージが上がります。",
            [MELocalization.POL] = "Amunicja zapalająca jest skuteczniejsza przy ciągłym ostrzale. Obrażenia wzrastają, jeśli cel już znajduje się pod wpływem amunicji zapalającej.",
            [MELocalization.FRA] = "Les munitions incendiaires bénéficient des tirs continus. Les dégâts augmentent si la cible est déjà sous l'effet de munitions incendiaires.",
            [MELocalization.RUS] = "Зажигательные боеприпасы наносят дополнительный урон при продолжительном огне. Урон растет, если цель уже горит.",
            [MELocalization.DEU] = "Brandmunition profitiert von Dauerfeuer. Der Schaden erhöht sich, wenn das Ziel bereits unter der Wirkung von Brandmunition steht.",
            [MELocalization.ESN] = "La munición incendiaria resulta más eficaz cuando se dispara de forma continuada. El daño aumenta si el objetivo ya se encuentra bajo el efecto de la munición incendiaria.",
            [MELocalization.ITA] = "Le munizioni incendiarie traggono vantaggio dal fuoco continuo. Il danno aumenta se il bersaglio è già sotto l'effetto di munizioni incendiarie.",
        };

        // Spread increase is 50-60%
        private static readonly LocalizedString SeekerSwarmAccuracy = new() {
            [MELocalization.INT] = "Seeker swarms force you into a cooldown state. Your weapon accuracy is also greatly reduced.",
            [MELocalization.JPN] = "シーカースウォームの攻撃を受けると、アビリティがクールダウン状態になります。武器の命中精度も大きく下がります。",
            [MELocalization.POL] = "Roje poszukiwaczy wymuszają stan odnowy mocy. Celność twojej broni również zostaje znacznie zmniejszona.",
            [MELocalization.FRA] = "Les nuées de drones vous infligeront des délais d'activation. Elles réduisent aussi beaucoup la précision de vos armes.",
            [MELocalization.RUS] = "Рой ищеек отправляет вас в состояние кулдауна. Точность вашего оружия также сильно снижается.",
            [MELocalization.DEU] = "Seeker-Schwärme zwingen dich in einen Abklingzustand. Zudem wird die Präzision deiner Waffe stark verringert.",
            [MELocalization.ESN] = "Los enjambres de buscadores te obligan a entrar en un estado de tiempo de recarga. Además, la precisión de tu arma se reduce considerablemente.",
            [MELocalization.ITA] = "Gli sciami cercatori ti costringono in un cooldown. Inoltre, la precisione della tua arma viene notevolmente ridotta.",
        };

        private static readonly LocalizedString Wave11Camping = new() {
            [MELocalization.INT] = "Enemies converge on player positions. During extraction, the wiser move may be to only get to the LZ when the shuttle arrives.",
            [MELocalization.JPN] = "敵はプレイヤーのいる場所に集まってきます。脱出のときは、シャトルが到着してから到着地点へ向かうほうが賢明な場合もあります。",
            [MELocalization.POL] = "Wrogowie skupiają się wokół pozycji graczy. Podczas ewakuacji rozsądniej może być dotrzeć do strefy lądowania dopiero po przybyciu promu.",
            [MELocalization.FRA] = "Les ennemis convergent vers les positions des joueurs. Au moment d'évacuer, il serait avisé de ne se rendre à la zone d'évacuation que lorsque la navette arrive.",
            [MELocalization.RUS] = "Враги стягиваются к позиции игроков. Во время эвакуации разумнее будет выходить на посадочную площадку только к моменту прибытия шаттла.",
            [MELocalization.DEU] = "Feinde rücken auf die Positionen der Spieler vor. Während der Evakuierung ist es unter Umständen klüger, den Landeplatz erst dann aufzusuchen, wenn das Shuttle eintrifft.",
            [MELocalization.ESN] = "Los enemigos se dirigen hacia las posiciones de los jugadores. Durante la extracción, lo más prudente puede ser llegar a la zona de extracción solo cuando llegue la lanzadera.",
            [MELocalization.ITA] = "I nemici convergono sulle posizioni dei giocatori. Durante l'estrazione, la mossa più saggia potrebbe essere quella di raggiungere la zona di atterraggio (LZ) solo al momento dell'arrivo della navetta.",
        };

        private static readonly LocalizedString LightMeleeStagger = new() {
            [MELocalization.INT] = "Light melee can stagger some enemies. When in a pinch, use a light melee to stagger an enemy that may be about to kill you or an ally.",
            [MELocalization.JPN] = "弱近接攻撃で、一部の敵をよろめかせることができます。危ないときは、自分や味方を倒しそうな敵を弱近接攻撃でよろめかせましょう。",
            [MELocalization.POL] = "Lekki atak wręcz może wytrącić niektórych wrogów z równowagi. W sytuacji krytycznej użyj lekkiego ataku wręcz, aby oszołomić przeciwnika, który może za chwilę zabić ciebie lub twojego sojusznika.",
            [MELocalization.FRA] = "Les attaques au corps à corps rapides peuvent étourdir certains ennemis. Dans une mauvaise passe, faites une attaque rapide pour étourdir un ennemi sur le point de vous tuer ou de tuer un allié.",
            [MELocalization.RUS] = "Легкие атаки ближнего боя могут оглушить некоторых врагов. В опасной ситуации атакуйте в ближнем бою, чтобы оглушить врага, готового убить вас или напарника.",
            [MELocalization.DEU] = "Leichte Nahkampfangriffe können einige Gegner ins Taumeln bringen. Wenn es brenzlig wird, kannst du einen leichten Nahkampfangriff einsetzen, um einen Gegner ins Taumeln zu bringen, der dich oder einen Verbündeten kurz davor ist zu töten.",
            [MELocalization.ESN] = "Los golpes cuerpo a cuerpo ligeros pueden aturdir a algunos enemigos. Cuando te enfrentes a una situación difícil, utiliza un golpe cuerpo a cuerpo ligero para aturdir a un enemigo que esté a punto de matarte a ti o a un compañero.",
            [MELocalization.ITA] = "Gli attacchi in mischia leggeri possono stordire alcuni nemici. Se sei in difficoltà, usa un attacco in mischia leggero per stordire un nemico che sta per uccidere te o un alleato.",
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
