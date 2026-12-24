using LegendaryExplorerCore.Coalesced;
using LegendaryExplorerCore.Helpers;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal;
using LegendaryExplorerCore.Unreal.BinaryConverters;
using LegendaryExplorerCore.Unreal.ObjectInfo;
using LegendaryExplorerCore.UnrealScript;
using ProjectMilan.Pipelines.Startups;
using ProjectMilanCore;
using ProjectMilanCore.Config;
using ProjectMilanCore.Utility;
using System.Globalization;
using System.IO.Packaging;

namespace ProjectMilan.Pipelines.HeavyWeapons
{
    /// <summary>
    /// The heavy weapons pipeline copies our pregenerated heavy weapon packages and links them into the game for use.
    /// </summary>
    internal static class HeavyWeaponsPipeline
    {
        private const string LOG_CATEGORY = "MILAN-HeavyWeapons";

        /// <summary>
        /// Every consumable heavy weapon inherits from this.
        /// </summary>
        private const string SFXHeavyWeaponClass = "SFXHeavyWeapon";

        /// <summary>
        /// What makes a heavy weapon a consumable one: a property of this class or a subclass of it, which the weapon finds
        /// the rocket consumable power through to spend its charges.
        /// </summary>
        private const string ConsumablePowerClass = "SFXPowerCustomActionMP_Consumable";

        private static string SourceFolder => Path.Combine(MilanShared.PipelineRoot, "HeavyWeapons");
        private static string OutputFolder => Path.Combine(Program.Settings.OutputModPath, "CookedPCConsole", "HeavyWeapons");

        /// <summary>
        /// Forced export package the heavy weapon icons are built under: images in
        /// Startups\NonStartup\ImagePackages\&lt;any folder&gt;\MilanHeavyWeapons\.
        /// </summary>
        private const string IconPackage = "MilanHeavyWeapons";

        private static readonly LocalizedString NoneName = new()
        {
            [MELocalization.INT] = "None",
            [MELocalization.DEU] = "Keine",
            [MELocalization.ESN] = "Ninguno",
            [MELocalization.FRA] = "Aucune",
            [MELocalization.RUS] = "Отсутствует",
            [MELocalization.ITA] = "Nessuna",
            [MELocalization.POL] = "Brak",
            [MELocalization.JPN] = "なし",
        };
        // Bonuses for the 'No heavy weapon' option
        private const float NoneMovementBonus = 0.10f;
        private const float NoneAmmoBonus = 0.35f;
        private static readonly LocalizedString NoneDescription = new()
        {
            [MELocalization.INT] = "No heavy weapon equipped. Grants +%movementbonus%% movement speed and +%ammobonus%% reserve ammo capacity.",
            [MELocalization.DEU] = "Keine schwere Waffe ausgerüstet. Gewährt +%movementbonus% % Bewegungsgeschwindigkeit und +%ammobonus% % Reservemunitionskapazität.",
            [MELocalization.ESN] = "No hay arma pesada. Otorga +%movementbonus%% a la velozidad de movimiento y +%ammobonus%% capazidad de munición de reserva.",
            [MELocalization.FRA] = "Aucune arme lourde équippée. Accorde +%movementbonus% % de vitesse de mouvement et +%ammobonus% % de capacité de munitions de réserve.",
            [MELocalization.POL] = "Brak ciężkiej broni. Zapewnia +%movementbonus%% prędkości ruchu oraz +%ammobonus%% pojemności zapasu amunicji.",
            [MELocalization.RUS] = "Без тяжёлого оружия. Дает +%movementbonus%% к скорости передвижения и +%ammobonus%% к боезапасу.",
            [MELocalization.ITA] = "Nessuna arma pesante equipaggiata. Conferisce +%movementbonus%% alla velocità di movimento e +%ammobonus%% alla capacità delle munizioni di riserva.",
            [MELocalization.JPN] = "ヘビーウェポンを持たない代わりに、移動速度 +%movementbonus%％、予備弾薬の容量 +%ammobonus%％のボーナスを与えます。",
        };
        private static readonly LocalizedString CategoryName = new()
        {
            [MELocalization.INT] = "Heavy Weapons",
            [MELocalization.DEU] = "Schwere Waffen",
            [MELocalization.ESN] = "Armas pesadas",
            [MELocalization.FRA] = "Armes lourdes",
            [MELocalization.POL] = "Broń ciężka",
            [MELocalization.RUS] = "Тяжелое Оружие",
            [MELocalization.ITA] = "Armi pesanti",
            [MELocalization.JPN] = "ヘビーウェポン",
        };
        private static readonly LocalizedString HiddenCategoryName = new()
        {
            [MELocalization.INT] = "Hidden",
            [MELocalization.DEU] = "Verborgen",
            [MELocalization.ESN] = "Oculto",
            [MELocalization.FRA] = "Cachées",
            [MELocalization.POL] = "Ukryte",
            [MELocalization.RUS] = "Скрытоe",
            [MELocalization.ITA] = "Nascoste",
            [MELocalization.JPN] = "非表示",
        };

        internal static readonly List<HeavyWeaponEntry> HeavyWeapons =
        [
            // Selection IDs and unlock player variables are in MilanIds.cs

            // M-490 Blackstorm
            new()
            {
                Id = MilanHeavyWeaponId.Blackstorm,
                HiddenId = MilanHeavyWeaponId.BlackstormHidden,
                UnlockName = "MilanHeavy_Blackstorm",
                HiddenUnlockTitle = new LocalizedString {
                    [MELocalization.INT] = "M-490 Blackstorm (Hidden)",
                    [MELocalization.DEU] = "M-490 Blackstorm (Verborgen)",
                    [MELocalization.ESN] = "M-490 Blackstorm (Oculto)",
                    [MELocalization.FRA] = "M-490 Blackstorm (Caché)",
                    [MELocalization.POL] = "M-490 Blackstorm (ukryty)",
                    [MELocalization.RUS] = "M-490 Буря (Скрыто)",
                    [MELocalization.ITA] = "M-490 Blackstorm (nascosta)",
                    [MELocalization.JPN] = "M-490 ブラックストーム (非表示)",
                },
                UnlockPlayerVariableId = MilanPlayerVariable.HeavyUnlock_Blackstorm,
                HiddenUnlockPlayerVariableId = MilanPlayerVariable.HeavyUnlock_BlackstormHidden,
                Rarity = "ultrarare",
                DisplayOrder = 10,
                ClassPath = $"{MilanPackages.SFXGameContentMilan}.SFXWeapon_Heavy_ConsumableBlackstorm",
                NonConsumableClassPath = $"{MilanPackages.SFXGameContentMilan}.SFXHeavyWeapon_Blackstorm",
                Name = 361364, // M-490 Blackstorm
                ShortName = new LocalizedString {
                    [MELocalization.INT] = "M-490 Blackstorm",
                    [MELocalization.DEU] = "M-490 Blackstorm",
                    [MELocalization.ESN] = "M-490 Blackstorm",
                    [MELocalization.FRA] = "M-490 Blackstorm",
                    [MELocalization.POL] = "M-490 Blackstorm",
                    [MELocalization.RUS] = "M-490 Буря",
                    [MELocalization.ITA] = "M-490 Blackstorm",
                    [MELocalization.JPN] = "M-490 ブラックストーム",
                },
                Description = 361363,
                ShortDescription = 344479,
                CardDescription = new LocalizedString {
                    [MELocalization.INT] = "Charge weapon that projects a singularity that pulls enemies and rips them apart.",
                    [MELocalization.JPN] = "シンギュラリティを発射し、敵を引き寄せて引き裂くチャージ式の兵器",
                    [MELocalization.POL] = "Broń ładująca się, która tworzy osobliwość, która przyciąga wrogów i rozrywa ich na strzępy.",
                    [MELocalization.FRA] = "Arme à charge qui projette une singularité capable d'attirer les ennemis et de les mettre en pièces.",
                    [MELocalization.RUS] = "Оружие с зарядом сингулярности, которая притягивает противников и разрывает их на части.",
                    [MELocalization.DEU] = "Eine Ladewaffe, die eine Singularität erzeugt, welche Feinde anzieht und auseinanderreißt.",
                    [MELocalization.ESN] = "Arma de carga que proyecta una singularidad que atrae a los enemigos y los desgarra.",
                    [MELocalization.ITA] = "Arma a caricamento che proietta una singolarità che attira i nemici e li fa a pezzi",
                },
                Image = $"{IconPackage}.Blackstorm_512x256",
                NotificationImage = $"{IconPackage}.Blackstorm_256x128",
                IconResource = "GUI_SF_DLC_PRE_Terminus.ME2_Weap_Blackstorm",
                IconIndex = 2,
            },
            // Reaper Blackstar
            new()
            {
                Id = MilanHeavyWeaponId.Blackstar,
                HiddenId = MilanHeavyWeaponId.BlackstarHidden,
                UnlockName = "MilanHeavy_Blackstar",
                HiddenUnlockTitle = new LocalizedString {
                    [MELocalization.INT] = "Reaper Blackstar (Hidden)",
                    [MELocalization.DEU] = "Reaper Blackstar (Verborgen)",
                    [MELocalization.ESN] = "Estrella Negra segadora (Oculta)",
                    [MELocalization.FRA] = "Étoile noire de Moissonneurs (Caché)",
                    [MELocalization.POL] = "Blackstar Żniwiarzy (ukryty)",
                    [MELocalization.RUS] = "Черная Звезда (Скрыто)",
                    [MELocalization.ITA] = "Blackstar dei Razziatori (nascosta)",
                    [MELocalization.JPN] = "リーパーブラックスター (非表示)",
                },
                UnlockPlayerVariableId = MilanPlayerVariable.HeavyUnlock_Blackstar,
                HiddenUnlockPlayerVariableId = MilanPlayerVariable.HeavyUnlock_BlackstarHidden,
                Rarity = "rare",
                DisplayOrder = 20,
                ClassPath = $"{MilanPackages.SFXGameContentMilan}.SFXWeapon_Heavy_ConsumableBlackstar",
                InheritFrom = "SFXGameContent.SFXWeapon_Heavy_Blackstar",
                // Vanilla has no ShortPrettyName for it
                ShortName = new LocalizedString {
                    [MELocalization.INT] = "Reaper Blackstar",
                    [MELocalization.DEU] = "Reaper Blackstar",
                    [MELocalization.ESN] = "Estrella Negra segadora",
                    [MELocalization.FRA] = "Étoile noire de Moissonneurs",
                    [MELocalization.POL] = "Blackstar Żniwiarzy",
                    [MELocalization.RUS] = "Черная Звезда (Скрыто)",
                    [MELocalization.ITA] = "Blackstar dei Razziatori",
                    [MELocalization.JPN] = "リーパーブラックスター",
                },
                CardDescription = new LocalizedString {
                    [MELocalization.INT] = "Quick charge Reaper weapon that devastates a wide area.",
                    [MELocalization.JPN] = "短いチャージで広い範囲を壊滅させるリーパーの兵器",
                    [MELocalization.POL] = "Szybko ładująca się broń Żniwiarzy, która sieje spustoszenie na dużym obszarze.",
                    [MELocalization.FRA] = "Arme à charge rapide des Moissonneurs capable de dévaster une zone large.",
                    [MELocalization.RUS] = "Оружие Жнецов с быстрым зарядом, разрушающее все в широкой области.",
                    [MELocalization.DEU] = "Schnell aufladbare Reaper-Waffe, die einen weiten Bereich verwüstet.",
                    [MELocalization.ESN] = "Arma Segadora de carga rápida que devasta una amplia zona.",
                    [MELocalization.ITA] = "Arma dei Razziatori a caricamento rapido che devasta un'ampia area",
                },
                IconResource = "GUI_SF_ME2_Weapon_Icons.ME2_Weapon_Icons",
                // TODO: We need an actual short text or move hidden to the top.
            },
            // M-920 Cain
            new()
            {
                Id = MilanHeavyWeaponId.Cain,
                HiddenId = MilanHeavyWeaponId.CainHidden,
                UnlockName = "MilanHeavy_Cain",
                HiddenUnlockTitle = new LocalizedString {
                    [MELocalization.INT] = "M-920 Cain (Hidden)",
                    [MELocalization.DEU] = "M-920 Cain (Verborgen)",
                    [MELocalization.ESN] = "M-920 Cain (Oculto)",
                    [MELocalization.FRA] = "M-920 Cain (Caché)",
                    [MELocalization.POL] = "M-920 Cain (ukryty)",
                    [MELocalization.RUS] = "M-920 Каин (Скрыто)",
                    [MELocalization.ITA] = "M-920 Cain (nascosta)",
                    [MELocalization.JPN] = "M-920 カイン (非表示)",
                },
                UnlockPlayerVariableId = MilanPlayerVariable.HeavyUnlock_Cain,
                HiddenUnlockPlayerVariableId = MilanPlayerVariable.HeavyUnlock_CainHidden,
                // Drop from ultrarare pool, cain is special
                Rarity = "ultrarare",
                DisplayOrder = 30,
                ClassPath = $"{MilanPackages.SFXGameContentMilan}.SFXWeapon_Heavy_ConsumableCain",
                InheritFrom = "SFXGameContent.SFXWeapon_Heavy_Cain",
                ShortName = new LocalizedString {
                    [MELocalization.INT] = "M-920 Cain",
                    [MELocalization.DEU] = "M-920 Cain",
                    [MELocalization.ESN] = "M-920 Cain",
                    [MELocalization.FRA] = "M-920 Cain",
                    [MELocalization.POL] = "M-920 Cain",
                    [MELocalization.RUS] = "M-920 Каин",
                    [MELocalization.ITA] = "M-920 Cain",
                    [MELocalization.JPN] = "M-920 カイン",
                },
                CardDescription = new LocalizedString {
                    [MELocalization.INT] = "Long charge weapon that annihilates everything within a huge blast radius.",
                    [MELocalization.JPN] = "長いチャージのあと、巨大な爆発で範囲内のすべてを消し去る兵器",
                    [MELocalization.POL] = "Długo ładująca się broń, która unicestwia wszystko w ogromnym promieniu rażenia.",
                    [MELocalization.FRA] = "Arme à charge longue capable de tout annihiler dans un périmètre immense.",
                    [MELocalization.RUS] = "Оружие с долгим зарядом, уничтожающее все в огромном радиусе взрыва.",
                    [MELocalization.DEU] = "Waffe mit langer Ladezeit, die alles innerhalb eines riesigen Explosionsradius vernichtet.",
                    [MELocalization.ESN] = "Arma de carga lenta que arrasa con todo lo que se encuentra dentro de un enorme radio de explosión.",
                    [MELocalization.ITA] = "Arma a caricamento lento che annienta tutto in una vasta area",
                },
                IconResource = "GUI_SF_ME2_Weapon_Icons.ME2_Weapon_Icons",
            },
            // M-100 Grenade Launcher
            new()
            {
                Id = MilanHeavyWeaponId.GrenadeLauncher,
                HiddenId = MilanHeavyWeaponId.GrenadeLauncherHidden,
                UnlockName = "MilanHeavy_GrenadeLauncher",
                HiddenUnlockTitle = new LocalizedString {
                    [MELocalization.INT] = "M-100 Grenade Launcher (Hidden)",
                    [MELocalization.JPN] = "M-100 グレネードランチャー (非表示)",
                    [MELocalization.POL] = "Granatnik M-100 (ukryty)",
                    [MELocalization.FRA] = "Lance-grenades M100 (Caché)",
                    [MELocalization.RUS] = "Гранатомет М-100 (Скрыто)",
                    [MELocalization.DEU] = "M-100 Granatwerfer (verborgen)",
                    [MELocalization.ESN] = "Lanzagranadas M-100 (Oculto)",
                    [MELocalization.ITA] = "Lanciagranate M-100 (nascosto)",
                },
                UnlockPlayerVariableId = MilanPlayerVariable.HeavyUnlock_GrenadeLauncher,
                HiddenUnlockPlayerVariableId = MilanPlayerVariable.HeavyUnlock_GrenadeLauncherHidden,
                Rarity = "uncommon",
                DisplayOrder = 40,
                ClassPath = $"{MilanPackages.SFXGameContentMilan}.SFXWeapon_Heavy_ConsumableGrenadeLauncher",
                Name = 212281,
                Description = new LocalizedString {
                    [MELocalization.INT] = "Rapid-fire grenade launcher favored by Blood Pack mercenaries. Its impact grenades carry the user's equipped ammunition into every enemy caught in the blast and make quick work of lightly protected targets. Sustained fire leaves enemies increasingly vulnerable to all damage.\n\nEach heavy weapon ammo provides 5 grenades.",
                    [MELocalization.JPN] = "ブラッドパックの傭兵が好んで使う連射式のグレネードランチャー。着弾で炸裂するグレネードは、爆発に巻き込んだすべての敵に装備中の弾薬の効果を与え、防御の薄い相手をすぐに一掃します。撃ち続けるほど、敵はあらゆるダメージを受けやすくなります。\n\nヘビーウェポン弾薬１個は、グレネード５発分に相当します。",
                    [MELocalization.POL] = "Szybkostrzelny granatnik ceniony przez najemników Krwawej Hordy. Jego granaty wybuchające przy uderzeniu przenoszą efekt założonej amunicji na każdego wroga w promieniu rażenia i błyskawicznie rozprawiają się ze słabo chronionymi celami. Ciągły ostrzał zwiększa podatność wrogów na wszelkie obrażenia.\n\nKażda jednostka amunicji do broni ciężkiej zapewnia 5 granatów.",
                    [MELocalization.FRA] = "Lance-grenades à tir rapide, favori des mercenaires Berserkers. Ses grenades à impact contiennent le type de munition de l'utilisateur et affectent tous les ennemis touchés dans l'explosion, et auront vite raison des ennemis sans grande protection. Des tirs consécutifs rendent les ennemis vulnérables à tous dégâts.\n\nChaque munition d'arme lourde offre 5 grenades.",
                    [MELocalization.RUS] = "Скорострельный гранатомет, предпочитаемый наемниками Кровавой Стаи. Его ударные гранаты поражают врага боеприсами, экипированными пользователем, и эффективны против легкобронированных целей. Непрерывный огонь оставляет врагов уязвимыми ко всем видам урона.\n\nКаждый боеприпас для тяжелого оружия дает 5 гранат.",
                    [MELocalization.DEU] = "Schnellfeuer-Granatwerfer, der bei den Söldnern des Blood Pack beliebt ist. Die Aufprallgranaten schleudern die mitgeführte Munition des Benutzers in jeden Feind, der von der Explosion erfasst wird, und machen kurzen Prozess mit leicht geschützten Zielen. Dauerfeuer macht Gegner zudem zunehmend anfälliger für jeglichen Schaden.\n\nJede Einheit Munition für schwere Waffen liefert 5 Granaten.",
                    [MELocalization.ESN] = "Lanzagranadas de disparo rápido, es el favorito de los mercenarios de la Manada Sangrienta. Sus granadas de impacto lanzan la munición que el usuario tenga equipada contra todos los enemigos atrapados en la explosión y derrotan rápidamente a los enemigos con poca protección. El fuego sostenido hace más vulnerables a los enemigos a todo tipo de daño.\n\nCada munición de arma pesada incluye 5 granadas.",
                    [MELocalization.ITA] = "Lanciagranate a fuoco rapido prediletto dai mercenari del Branco Sanguinario. Le sue granate a impatto trasferiscono gli effetti delle munizioni equipaggiate a ogni nemico coinvolto nell'esplosione e fanno piazza pulita dei bersagli poco protetti. Il fuoco prolungato rende i nemici sempre più vulnerabili a qualsiasi tipo di danno.\n\nOgni munizione per arma pesante fornisce 5 granate.",
                },
                // ShortDescription is not used
                CardDescription = new LocalizedString {
                    [MELocalization.INT] = "Rapid-fire grenade launcher that uses your equipped ammunition to concuss enemies.",
                    [MELocalization.JPN] = "装備中の弾薬の効果を付与して撃ち、敵を脳震盪させる連射式のグレネードランチャー。",
                    [MELocalization.POL] = "Szybkostrzelny granatnik, który wykorzystuje założoną amunicję i ogłusza wrogów.",
                    [MELocalization.FRA] = "Lance-grenades à tir rapide qui utilise votre munition équippée pour étourdir les ennemis.",
                    [MELocalization.RUS] = "Скорострельный гранатомет, использующий ваши текущие боеприпасы для оглушения врагов.",
                    [MELocalization.DEU] = "Schnellfeuer-Granatwerfer, der deine ausgerüstete Munition verwendet, um Gegner zu betäuben.",
                    [MELocalization.ESN] = "Lanzagranadas de disparo rápido que utiliza la munición que llevas equipada para aturdir a los enemigos.",
                    [MELocalization.ITA] = "Lanciagranate a fuoco rapido che utilizza le munizioni in dotazione per stordire i nemici.",
                },
                Image = "GUI_Codex_Weapons_Images.Weapons.hvy_grenade_512x256",
                NotificationImage = "GUI_Icons.Weapons.hvy_grenade_256x128",
                IconResource = "GUI_SF_ME2_Weapon_Icons.ME2_Weapon_Icons",
                IconIndex = 15,
            },
            // M-451 Firestorm
            new()
            {
                Id = MilanHeavyWeaponId.Firestorm,
                HiddenId = MilanHeavyWeaponId.FirestormHidden,
                UnlockName = "MilanHeavy_Firestorm",
                HiddenUnlockTitle = new LocalizedString {
                    [MELocalization.INT] = "M-451 Firestorm (Hidden)",
                    [MELocalization.JPN] = "M-451 ファイアストーム (非表示)",
                    [MELocalization.POL] = "M-451 Ognista Burza (ukryty)",
                    [MELocalization.FRA] = "M-451 Firestorm (Caché)",
                    [MELocalization.RUS] = "M-451 Смерч (Скрыто)",
                    [MELocalization.DEU] = "M-451 Firestorm (verborgen)",
                    [MELocalization.ESN] = "M-451 Firestorm (Oculto)",
                    [MELocalization.ITA] = "M-451 Firestorm (Nascosto)",
                },
                Description = new LocalizedString {
                    [MELocalization.INT] = "Originally developed to counter the regenerative abilities of vorcha and krogan, the Firestorm doesn't rely on a single hit. Its stream of burning fuel clings to targets long after they escape it, and every patch of ground it touches becomes a lethal burning hazard.\n\nEach heavy weapon ammo provides 100 Firestorm ammunition.",
                    [MELocalization.JPN] = "もともとヴォーチャやクローガンの再生能力に対抗するために開発されたファイアストーム兵器は、単発の威力に頼りません。燃えさかる燃料のストリームは、敵が逃げても長くまとわりつき、燃料が触れた地面はどこも燃え盛る致命的な火傷の危険地帯になります。\n\nヘビーウェポン弾薬１個は、ファイアストームの弾薬１００発分に相当します。",
                    [MELocalization.POL] = "Ognista Burza, opracowana została pierwotnie w celu przeciwdziałania zdolnościom regeneracyjnym vorche i krogan, nie opiera się na pojedynczym trafieniu. Strumień płonącego paliwa przywiera do celów jeszcze długo po ich ucieczce, a każdy skrawek ziemi, którego dotknie, staje się śmiertelnym zagrożeniem pożarowym.\n\nKażda jednostka amunicji do broni ciężkiej zapewnia 100 jednostek amunicji do Ognistej Burzy.",
                    [MELocalization.FRA] = "Développé à l'origine pour contrer les pouvoirs de régénération des Vortchas et des Krogans, le Firestorm n'est pas une arme de précision. Son jet continu de carburant brûlant colle longtemps aux cibles, et les surfaces qui en sont recouvertes deviennent un danger incendiaire mortel.\n\nChaque munition d'arme lourde offre 100 munitions Firestorm.",
                    [MELocalization.RUS] = "Первоначально разработанный для противодействия регенеративным способностям ворка и кроганов, Смерч не полагается на одиночный удар. Его поток горящего топлива долго остается на целях даже после того, как они выходят из зоны поражения, и каждый участок земли, которого он касается, становится смертельно опасным из-за огня.\n\nКаждый боеприпас для тяжелого оружия дает 100 зарядов Смерча",
                    [MELocalization.DEU] = "Ursprünglich entwickelt, um den Regenerationsfähigkeiten von Vorcha und Kroganern entgegenzuwirken, ist die Firestorm nicht auf einen einzigen Treffer angewiesen. Der Strom brennenden Treibstoffs haftet noch lange an den Zielen, nachdem diese ihm entkommen sind, und jedes Stück Boden, das er berührt, wird zu einer tödlichen Brandgefahr.\n\nJede Einheit Munition für schwere Waffen liefert 100 Schuss für die Firestorm.",
                    [MELocalization.ESN] = "Desarrollada originalmente para combatir las capacidades regenerativas de los vorcha y los krogan, el Firestorm no depende de un solo impacto. Su chorro combustible arde y se adhiere a los blancos durante mucho tiempo después de que estos hayan escapado, y cada zona del suelo que toca se convierte en un peligro letal con llamas.\n\nCada munición de arma pesada incluye 100 cartuchos de Firestorm.",
                    [MELocalization.ITA] = "Sviluppato originariamente per contrastare le capacità rigenerative di vorcha e krogan, il Firestorm non punta sul singolo colpo. Il suo getto di combustibile ardente aderisce ai bersagli anche dopo che si sono allontanati e trasforma ogni tratto di terreno colpito in una trappola mortale in fiamme.\n\nOgni munizione per arma pesante fornisce 100 proiettili Firestorm.",
                },
                // ShortDescription is not used
                UnlockPlayerVariableId = MilanPlayerVariable.HeavyUnlock_Firestorm,
                HiddenUnlockPlayerVariableId = MilanPlayerVariable.HeavyUnlock_FirestormHidden,
                Rarity = "rare",
                DisplayOrder = 50,
                ClassPath = $"{MilanPackages.SFXGameContentMilan}.SFXWeapon_Heavy_ConsumableFirestorm",
                InheritFrom = "SFXGameContent.SFXWeapon_Heavy_Flamethrower_Player",
                CardDescription = new LocalizedString {
                    [MELocalization.INT] = "Short-range flamethrower that locks down areas and sets enemies ablaze.",
                    [MELocalization.JPN] = "炎で一帯を封じ、敵を燃え上がらせる近距離用の火炎放射器。",
                    [MELocalization.POL] = "Miotacz ognia o krótkim zasięgu, który odcina dostęp do obszarów i podpala wrogów.",
                    [MELocalization.FRA] = "Lance-flammes à courte portée capable de verrouiller un périmètre et de réduire les ennemis en cendres.",
                    [MELocalization.RUS] = "Огнемент для коротких дистанций, блокирующий области и поджигающий врагов.",
                    [MELocalization.DEU] = "Kurzstrecken-Flammenwerfer, der Gebiete abriegelt und Feinde in Brand setzt.",
                    [MELocalization.ESN] = "Lanzallamas de alcance corto que bloquea zonas y envuelve a los enemigos en llamas.",
                    [MELocalization.ITA] = "Lanciafiamme a corto raggio per sbarrare il passaggio e incendiare i nemici.",
                },
                IconResource = "GUI_SF_ME2_Weapon_Icons.ME2_Weapon_Icons",
            },
        ];

        /// <summary>
        /// Takes an open IMEPackage and prepares it for install into Project Milan
        /// </summary>
        /// <param name="package"></param>
        /// <param name="foundClasses"></param>
        /// <param name="nonConsumableClasses"></param>
        private static void InstallHeavyWeaponPackage(IMEPackage package, Dictionary<string, string> foundClasses, Dictionary<string, string> nonConsumableClasses)
        {
            bool hasConsumable = false;

            var consumableClasses = new List<ExportEntry>();
            foreach (var classExport in package.Exports.Where(x => x.IsClass && !HiddenHeavyWeaponVariants.IsHiddenVariant(x)))
            {
                var kind = GetHeavyWeaponKind(classExport);
                if (kind == HeavyWeaponKind.Consumable)
                {
                    hasConsumable = true;
                    consumableClasses.Add(classExport);
                    AddFoundClass(foundClasses, classExport.InstancedFullPath, package.FileNameNoExtension);
                }
                else if (kind == HeavyWeaponKind.NonConsumable)
                {
                    AddFoundClass(nonConsumableClasses, classExport.InstancedFullPath, package.FileNameNoExtension);
                }
            }

            if (!hasConsumable)
            {
                // Add consumable class

            }

            CompilePreparedClasses(package, consumableClasses);
            GenerateHiddenVariants(package, consumableClasses);
            HeavyWeaponFlameCollision.Apply(package, consumableClasses);
            HeavyWeaponCloakMaterials.Apply(package);
            HeavyWeaponMarketingAnims.Apply(package);

            // Change its licensee to LE3 so TFC compaction doesn't die on it
            var outFile = Path.Combine(OutputFolder, package.FileNameNoExtension + ".pcc");
            package.Save(outFile);
            MilanLicensee.SetGame(outFile, MEGame.LE3);
            MilanLog.Information($"Installed {package.FileNameNoExtension}", customPrefix: LOG_CATEGORY);
        }

        public static void RunPipeline()
        {
            Directory.CreateDirectory(OutputFolder);
            var ids = new HashSet<MilanHeavyWeaponId> { MilanHeavyWeaponId.Cobra, MilanHeavyWeaponId.CobraHidden, MilanHeavyWeaponId.None };
            var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var entry in HeavyWeapons)
            {
                if (entry.Id < 0 || entry.HiddenId < 0 || !ids.Add(entry.Id) || !ids.Add(entry.HiddenId)
                    || !paths.Add(entry.ClassPath) || entry.ClassPath.CaseInsensitiveEquals(CobraClassPath))
                    throw new InvalidOperationException($"Invalid/duplicate heavy weapon registration: {entry.ClassPath}");
            }
            var noneName = MilanPipelinesShared.AssignTLK(NoneName);
            var catalog = new List<HeavyWeaponCatalogEntry>
            {
                new() { Id = (int)MilanHeavyWeaponId.None, ClassPath = "", Name = noneName, ShortName = noneName,
                    Description = MilanPipelinesShared.AssignTLK(NoneDescription),
                    Image = "", Icon = "", IconResource = "", IconIndex = 0, NoWeapon = true, Rarity = "", DisplayOrder = -10 }
            };

            // Cobra lives in MPCommon rather than a standalone heavy weapon package.
            var mpCommon = MilanShared.GetMPCommonPackage();
            HeavyWeaponStoreRegistration.ApplyPowerDefaults(mpCommon);
            var cobra = mpCommon.FindExport(CobraClassPath);
            GenerateHiddenVariants(mpCommon, [cobra]);
            RegisterHiddenVariant(CobraClassPath, MilanShared.MP_STARTUP_NAME);
            var cobraDefaults = mpCommon.GetUExport(ObjectBinary.From<UClass>(cobra).Defaults);
            var cobraEntry = new HeavyWeaponCatalogEntry
            {
                Id = (int)MilanHeavyWeaponId.Cobra,
                ClassPath = CobraClassPath,
                DisplayOrder = 0,
                Name = cobraDefaults.GetProperty<StringRefProperty>("PrettyName").Value,
                ShortName = cobraDefaults.GetProperty<StringRefProperty>("ShortPrettyName").Value,
                Description = cobraDefaults.GetProperty<StringRefProperty>("GeneralDescription").Value,
                Image = "GUI_Codex_Weapons_Images.Weapons.hvy_titan_512x256",
                Icon = "GUI_Icons.Weapons.hvy_titan_256x128",
                // Native SFXWeaponUIData: SFXWeapon_Heavy_TitanMissileLauncher uses frame 49.
                IconResource = "GUI_SF_ME2_Weapon_Icons.ME2_Weapon_Icons",
                IconIndex = 49,
            };
            catalog.Add(cobraEntry);
            catalog.Add(cobraEntry with { Id = (int)MilanHeavyWeaponId.CobraHidden, ClassPath = HiddenHeavyWeaponVariants.GetClassPath(CobraClassPath), DisplayOrder = 1, Hidden = true, Rarity = "rare", UnlockVariable = HeavyWeaponStoreRegistration.HiddenCobraUnlock });

            // INSTALL PRECOMPILED PACKAGES ----------
            // Class path to the package it is in
            var foundClasses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var nonConsumableClasses = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var sourcePath in Directory.GetFiles(SourceFolder, "*.pcc", SearchOption.TopDirectoryOnly))
            {
                using var package = MEPackageHandler.OpenMEPackage(sourcePath, forceLoadFromDisk: true);
                InstallHeavyWeaponPackage(package, foundClasses, nonConsumableClasses);
            }
            // END PRECOMPILED PACKAGES ----------

            // GAME SOURCED PACKAGES -------------
            // We have to pre-prep packages so these aren't useful
            //foreach (var entry in HeavyWeapons.Where(x => x.SourcePackage != null && !foundClasses.ContainsKey(x.ClassPath)))
            //{
            //    using var package = MilanShared.GetLE3Package(entry.SourcePackage);
            //    InstallHeavyWeaponPackage(package, foundClasses, nonConsumableClasses);
            //}
            // END GAME SOURCED PACKAGES ---------

            // Our images, plus the game's own mapped ones (vanilla weapon art)
            var loadableImages = new HashSet<string>(ImagePackageBuilder.BuiltImages, StringComparer.OrdinalIgnoreCase);
            loadableImages.UnionWith(Store.StoreRegistration.GetDynamicLoadObjects());
            foreach (var (classPath, packageName) in foundClasses)
            {
                var entry = HeavyWeapons.FirstOrDefault(x => x.ClassPath.CaseInsensitiveEquals(classPath));
                if (entry == null)
                {
                    MilanLog.Warning($"Consumable heavy weapon {classPath} in {packageName} has no registration.");
                    continue;
                }
                var resolved = RegisterHeavyWeapon(entry, packageName, nonConsumableClasses, loadableImages);
                catalog.Add(resolved);
                catalog.Add(resolved with { Id = (int)entry.HiddenId, ClassPath = entry.HiddenClassPath, DisplayOrder = entry.DisplayOrder + 1, Hidden = true, UnlockVariable = entry.HiddenUnlockName });
            }

            foreach (var entry in HeavyWeapons.Where(x => !foundClasses.ContainsKey(x.ClassPath)))
            {
                throw new InvalidOperationException($"Registered consumable class {entry.ClassPath} has no package in {SourceFolder}.");
            }

            CompileResolver(mpCommon, catalog);
            mpCommon.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
            HeavyWeaponCatalogRegistration.Register(catalog,
                MilanPipelinesShared.AssignTLK(CategoryName),
                MilanPipelinesShared.AssignTLK(HiddenCategoryName));
            var catalogSection = MilanPipelinesShared.ConfigBundle.GetAsset("BioGame").GetOrAddSection(HeavyWeaponCatalogRegistration.SectionName);
            SetConfigValue(catalogSection, "noweaponmovementbonus", NoneMovementBonus.ToString(CultureInfo.InvariantCulture));
            SetConfigValue(catalogSection, "noweaponammobonus", NoneAmmoBonus.ToString(CultureInfo.InvariantCulture));
            MilanShared.RefreshMilanFiles = true;
            MilanPipelinesShared.CommitConfigBundle();
        }

        internal const string CobraClassPath = "SFXGameMPContent.SFXWeapon_Heavy_ConsumableRocketLauncher";

        internal static void CompileResolver(IMEPackage package, IEnumerable<HeavyWeaponCatalogEntry> catalog)
        {
            var source = HeavyWeaponResolverSource.Build(catalog);
            var function = package.FindExport($"{MilanPackages.SFXGameContentMilan}.SFXMilanHeavyWeaponCatalog.ResolveClass");
            using var cache = MilanShared.GetMPCommonTieredPackageCache().ChainNewCache(debugName: "Heavy resolver");
            var options = new UnrealScriptOptionsPackage { Cache = cache, CustomFileResolver = MilanShared.LE3PackageResolver };
            using var library = new FileLib(package);
            if (!library.Initialize(options))
            {
                throw new InvalidOperationException($"Cannot initialize heavy resolver: {string.Join(Environment.NewLine, library.InitializationLog.AllErrors)}");
            }
            var (_, log) = UnrealScriptCompiler.CompileFunction(function, source, library, options);
            if (log.HasErrors)
            {
                throw new InvalidOperationException($"Cannot compile heavy resolver: {string.Join(Environment.NewLine, log.AllErrors)}");
            }
        }

        private static void CompilePreparedClasses(IMEPackage package, IReadOnlyCollection<ExportEntry> consumables)
        {
            // Overrides of other classes in the package (projectiles, damage types) go in a folder named after it
            var supportFolder = Path.Combine(SourceFolder, "Classes", package.FileNameNoExtension);
            var supporting = package.Exports.Where(x => x.IsClass && !consumables.Contains(x)).Select(supportClass => (Class: supportClass, Path: Path.Combine(supportFolder, supportClass.ObjectName.Name + ".uc")));
            var sources = supporting.Concat(consumables.Select(weaponClass => (Class: weaponClass, Path: Path.Combine(SourceFolder, "Classes", weaponClass.ObjectName.Name + ".uc"))))
                .Where(source => File.Exists(source.Path)).ToList();

            // Support sources with no class in the package yet are new classes
            List<string> newSources = [];
            if (Directory.Exists(supportFolder))
            {
                var supportUcs = Directory.GetFiles(supportFolder, "*.uc");
                newSources = supportUcs.Where(path => !package.Exports.Any(x => x.IsClass && x.ObjectName.Name.Equals(Path.GetFileNameWithoutExtension(path), StringComparison.OrdinalIgnoreCase))).ToList();
            }

            if (sources.Count == 0 && newSources.Count == 0)
            {
                return;
            }

            using var cache = MilanShared.GetMPCommonTieredPackageCache().ChainNewCache(debugName: $"Heavy weapon classes ({package.FileNameNoExtension})");
            var options = new UnrealScriptOptionsPackage
            {
                Cache = cache,
                CustomFileResolver = MilanShared.LE3PackageResolver,
                MissingObjectResolver = MilanShared.MissingObjectResolver,
            };
            using var library = new FileLib(package);
            // Port in new dependency classes first
            if (newSources.Count > 0)
            {
                var parent = consumables.FirstOrDefault()?.Parent ?? throw new InvalidOperationException($"{package.FileNameNoExtension} has new classes but no consumable weapon to place them next to");
                foreach (var sourcePath in newSources)
                {
                    var className = Path.GetFileNameWithoutExtension(sourcePath);
                    if (!(library.IsInitialized ? library.ReInitializeFile(options) : library.Initialize(options)))
                    {
                        throw new InvalidOperationException($"Cannot initialize {package.FileNameNoExtension}: {string.Join(Environment.NewLine, library.InitializationLog.AllErrors)}");
                    }
                    var (_, log) = UnrealScriptCompiler.CompileClass(package, File.ReadAllText(sourcePath), library, options, parent: parent);
                    if (log.HasErrors)
                    {
                        throw new InvalidOperationException($"Cannot create {className} in {package.FileNameNoExtension}: {string.Join(Environment.NewLine, log.AllErrors)}");
                    }
                    var created = package.FindExport($"{parent.InstancedFullPath}.{className}");
                    if (created is not { IsClass: true })
                    {
                        throw new InvalidOperationException($"{sourcePath} failed to create class {parent.InstancedFullPath}.{className}");
                    }
                    created.AddToObjectReferencer();
                    MilanLog.Information($"Created {created.InstancedFullPath} from {Path.GetFileName(sourcePath)}", customPrefix: LOG_CATEGORY);
                }
            }
            foreach (var (weaponClass, sourcePath) in sources)
            {
                // Earlier compiles leave the binary cache stale
                if (!(library.IsInitialized ? library.ReInitializeFile(options) : library.Initialize(options)))
                {
                    throw new InvalidOperationException($"Cannot initialize {package.FileNameNoExtension}: {string.Join(Environment.NewLine, library.InitializationLog.AllErrors)}");
                }
                var (_, log) = UnrealScriptCompiler.CompileClass(package, File.ReadAllText(sourcePath), library, options, export: weaponClass, parent: weaponClass.Parent, intendedClassName: weaponClass.ObjectName.Name);
                if (log.HasErrors)
                {
                    throw new InvalidOperationException($"Cannot compile {weaponClass.InstancedFullPath}: {string.Join(Environment.NewLine, log.AllErrors)}");
                }
                MilanLog.Information($"Compiled {weaponClass.InstancedFullPath} from {Path.GetFileName(sourcePath)}", customPrefix: LOG_CATEGORY);
            }
        }

        private static void GenerateHiddenVariants(IMEPackage package, IEnumerable<ExportEntry> consumables)
        {
            using var cache = MilanShared.GetMPCommonTieredPackageCache()
                .ChainNewCache(debugName: $"Hidden heavy weapons ({package.FileNameNoExtension})");
            var options = new UnrealScriptOptionsPackage
            {
                Cache = cache,
                CustomFileResolver = MilanShared.LE3PackageResolver,
                MissingObjectResolver = MilanShared.MissingObjectResolver,
                GetVTableFromDonor = MilanShared.GetVTableFromDonor,
            };
            var variants = HiddenHeavyWeaponVariants.Generate(package, consumables, options);
            foreach (var (original, variant) in variants)
            {
                MilanLog.Information($"Generated {variant.InstancedFullPath} from {original}", customPrefix: LOG_CATEGORY);
            }

            // Copy superclass templates so they actually apply to us too
            using var library = new FileLib(package);
            if (!library.Initialize(options))
            {
                throw new InvalidOperationException($"Could not initialize {package.FileNameNoExtension} for heavy weapon templates: {string.Join(Environment.NewLine, library.InitializationLog.AllErrors)}");
            }
            foreach (var weaponClass in consumables.Where(x => !HiddenHeavyWeaponVariants.IsHiddenVariant(x)).Concat(variants.Values))
            {
                var added = InheritedSubobjectTemplates.Apply(weaponClass, library, options);
                if (added.Count == 0)
                {
                    continue;
                }
                MilanLog.Information($"Templated {weaponClass.InstancedFullPath}'s inherited subobjects: {string.Join(", ", added)}", customPrefix: LOG_CATEGORY);
                if (!library.ReInitializeFile(options))
                {
                    throw new InvalidOperationException($"Could not refresh {package.FileNameNoExtension} after templating {weaponClass.InstancedFullPath}");
                }
            }
        }

        private static void RegisterHiddenVariant(string originalClassPath, string packageName)
        {
            var hiddenClassPath = HiddenHeavyWeaponVariants.GetClassPath(originalClassPath);
            DynamicLoadMappingRegistration.RegisterDynamicLoadMapping(hiddenClassPath, packageName, replicate: true);
            MilanPipelinesShared.ConfigBundle.GetAsset("BioGame").GetOrAddSection("sfxgamempcontent.sfxprimp")
                .AddEntry(new CoalesceProperty("defaultloadclasses", new CoalesceValue(hiddenClassPath, CoalesceParseAction.AddUnique)));

            // Copy the registered tuning and UI overrides; the subclass inherits the weapon's other defaults.
            var asset = MilanPipelinesShared.ConfigBundle.GetAsset("BioWeapon");
            var original = asset.GetOrAddSection(originalClassPath.ToLowerInvariant());
            var hidden = asset.GetOrAddSection(hiddenClassPath.ToLowerInvariant());
            hidden.Clear();
            foreach (var (name, property) in original)
            {
                hidden.Add(name, new CoalesceProperty(name, property.ToList()));
            }
            MilanLog.Information($"Registered {hiddenClassPath} in {packageName}", customPrefix: LOG_CATEGORY);
        }

        private static void AddFoundClass(Dictionary<string, string> foundClasses, string classPath, string packageName)
        {
            if (foundClasses.TryGetValue(classPath, out var otherPackage))
            {
                MilanLog.Error($"{classPath} is in both {otherPackage} and {packageName}", customPrefix: LOG_CATEGORY);
                return;
            }
            foundClasses[classPath] = packageName;
        }

        /// <param name="nonConsumableClasses">Every non-consumable heavy weapon class found, to the package it is in.</param>
        /// <param name="loadableImages">Images built in this pipeline session</param>
        private static HeavyWeaponCatalogEntry RegisterHeavyWeapon(HeavyWeaponEntry entry, string packageName, Dictionary<string, string> nonConsumableClasses, IReadOnlySet<string> loadableImages)
        {
            // Weapon classes are replicated, as every MP weapon's mapping is in vanilla
            DynamicLoadMappingRegistration.RegisterDynamicLoadMapping(entry.ClassPath, packageName, replicate: true);

            // Only mapped, which is all the GiveItem console command needs to find it
            if (entry.NonConsumableClassPath != null)
            {
                if (nonConsumableClasses.TryGetValue(entry.NonConsumableClassPath, out var nonConsumablePackage))
                    DynamicLoadMappingRegistration.RegisterDynamicLoadMapping(entry.NonConsumableClassPath, nonConsumablePackage, replicate: true);
                else
                    MilanLog.Error($"{entry.ClassPath}'s {nameof(entry.NonConsumableClassPath)} {entry.NonConsumableClassPath} is not a non-consumable heavy weapon in any installed package", customPrefix: LOG_CATEGORY);
            }

            // Every player loads every heavy weapon before spawning, until each player selects one and
            // SFXPRIMP.GetAsyncLoadingStatus loads just that
            MilanPipelinesShared.ConfigBundle.GetAsset("BioGame").GetOrAddSection("sfxgamempcontent.sfxprimp")
                .AddEntry(new CoalesceProperty("defaultloadclasses", new CoalesceValue(entry.ClassPath, CoalesceParseAction.AddUnique)));

            var image = entry.GetImage();
            var icon = entry.GetNotificationImage();
            if (!loadableImages.Contains(image) || !loadableImages.Contains(icon))
            {
                throw new InvalidOperationException($"{entry.ClassPath}'s images {image} / {icon} aren't built or dynamic load mapped.");
            }
            var name = entry.ResolveName();
            var description = entry.ResolveDescription();
            var shortName = entry.ResolveShortName(name);
            // Written even when inherited, as the catalog and hidden variant copy them from here
            var section = MilanPipelinesShared.ConfigBundle.GetAsset("BioWeapon").GetOrAddSection(entry.ClassPath.ToLowerInvariant());
            SetConfigValue(section, "prettyname", name.ToString());
            SetConfigValue(section, "shortprettyname", shortName.ToString());
            SetConfigValue(section, "generaldescription", description.ToString());
            SetConfigValue(section, "shortdescription", entry.ResolveShortDescription(description).ToString());
            SetConfigValue(section, "guiimage", image);
            SetConfigValue(section, "notificationimage", icon);

            RegisterHiddenVariant(entry.ClassPath, packageName);
            MilanLog.Information($"Registered {entry.ClassPath} in {packageName}", customPrefix: LOG_CATEGORY);
            return new HeavyWeaponCatalogEntry
            {
                Id = (int)entry.Id,
                ClassPath = entry.ClassPath,
                DisplayOrder = entry.DisplayOrder,
                Name = name,
                ShortName = shortName,
                Description = description,
                Image = image,
                Icon = icon,
                IconResource = entry.IconResource,
                IconIndex = entry.GetIconIndex(),
                Rarity = entry.Rarity,
                UnlockVariable = entry.UnlockName
            };
        }

        private static void SetConfigValue(CoalesceSection section, string propertyName, string value)
        {
            section.AddEntry(new CoalesceProperty(propertyName, new CoalesceValue(value, CoalesceParseAction.New)));
        }

        private enum HeavyWeaponKind
        {
            None,
            NonConsumable,
            Consumable,
        }

        /// <summary>
        /// Whether <paramref name="classExport"/> is a concrete heavy weapon, and if it spends consumables. Walks its
        /// superclasses in the package, as the class info only knows the game's own classes, until one is
        /// <see cref="SFXHeavyWeaponClass"/> or an import that inherits from it. The <see cref="ConsumablePowerClass"/>
        /// property has to be on one of the package's own classes.
        /// </summary>
        private static HeavyWeaponKind GetHeavyWeaponKind(ExportEntry classExport)
        {
            if (classExport.ObjectName.Name.CaseInsensitiveEquals(SFXHeavyWeaponClass)
                || ObjectBinary.From<UClass>(classExport).ClassFlags.Has(UnrealFlags.EClassFlags.Abstract))
                return HeavyWeaponKind.None;

            bool hasConsumablePower = false;
            IEntry current = classExport;
            while (current != null)
            {
                if (current.ObjectName.Name.CaseInsensitiveEquals(SFXHeavyWeaponClass)
                    || (current is ImportEntry && GlobalUnrealObjectInfo.IsA(current.ObjectName.Name, SFXHeavyWeaponClass, MEGame.LE3)))
                    return hasConsumablePower ? HeavyWeaponKind.Consumable : HeavyWeaponKind.NonConsumable;

                if (current is not ExportEntry currentExport)
                    return HeavyWeaponKind.None;

                hasConsumablePower |= DeclaresConsumablePower(currentExport);
                current = currentExport.SuperClass;
            }

            return HeavyWeaponKind.None;
        }

        private static bool DeclaresConsumablePower(ExportEntry classExport)
        {
            foreach (var property in classExport.GetChildren<ExportEntry>().Where(x => x.ClassName == "ObjectProperty"))
            {
                var propertyClass = classExport.FileRef.GetEntry(ObjectBinary.From<UObjectProperty>(property).ObjectRef);
                if (propertyClass != null && (propertyClass.ObjectName.Name.StartsWith(ConsumablePowerClass, StringComparison.OrdinalIgnoreCase)
                                              || GlobalUnrealObjectInfo.IsA(propertyClass.ObjectName.Name, ConsumablePowerClass, MEGame.LE3)))
                    return true;
            }

            return false;
        }
    }

    /// <summary>
    /// What a consumable heavy weapon needs registered alongside its class: its strings and icons.
    /// </summary>
    internal class HeavyWeaponEntry
    {
        /// <summary>Permanent visible/hidden selection IDs; never assign from collection order.</summary>
        public required MilanHeavyWeaponId Id { get; init; }
        public required MilanHeavyWeaponId HiddenId { get; init; }
        public required string UnlockName { get; init; }
        public string HiddenUnlockName => UnlockName + "_Hidden";
        /// <summary>Title of the hidden variant's store unlock card.</summary>
        public required HeavyWeaponString HiddenUnlockTitle { get; init; }
        public required MilanPlayerVariable UnlockPlayerVariableId { get; init; }
        public required MilanPlayerVariable HiddenUnlockPlayerVariableId { get; init; }
        public int DisplayOrder { get; init; }

        /// <summary>Indexed Scaleform weapon icon, separate from the notification texture.</summary>
        public required string IconResource { get; init; }

        /// <summary>Frame in <see cref="IconResource"/>. <see cref="InheritFrom"/>'s IconRef if not set.</summary>
        public int? IconIndex { get; init; }
        /// <summary>
        /// Valid values are common, uncommon, rare, ultrarare
        /// </summary>
        public string Rarity { get; init; } = "common";

        /// <summary>
        /// Class path of a vanilla weapon, e.g. SFXGameContent.SFXWeapon_Heavy_Blackstar, whose basegame BioWeapon section
        /// supplies every name, description, image and <see cref="IconIndex"/> not set here. In game, a consumable class
        /// that extends that weapon also inherits the rest of its config (tuning) from that section.
        /// </summary>
        public string? InheritFrom { get; init; }

        /// <summary>
        /// Full path of the consumable weapon class, e.g. SFXGameContent_Milan.SFXWeapon_Heavy_ConsumableBlackstorm.
        /// </summary>
        public required string ClassPath { get; init; }

        /// <summary>The generated concealed version, for the heavy weapon selector.</summary>
        public string HiddenClassPath => HiddenHeavyWeaponVariants.GetClassPath(ClassPath);

        /// <summary>
        /// Full path of the weapon's ordinary heavy weapon class, which <see cref="ClassPath"/> usually extends, e.g.
        /// SFXGameContent_Milan.SFXHeavyWeapon_Blackstorm. If set, it is dynamic load mapped, so the GiveItem console
        /// command can spawn it. It doesn't spend consumables.
        /// </summary>
        public string? NonConsumableClassPath { get; init; }

        /// <summary>
        /// PrettyName. <see cref="InheritFrom"/>'s if not set.
        /// </summary>
        public HeavyWeaponString? Name { get; init; }

        /// <summary>
        /// ShortPrettyName. <see cref="InheritFrom"/>'s, then <see cref="Name"/>, if not set.
        /// </summary>
        public HeavyWeaponString? ShortName { get; init; }

        /// <summary>
        /// GeneralDescription. <see cref="InheritFrom"/>'s if not set.
        /// </summary>
        public HeavyWeaponString? Description { get; init; }

        /// <summary>
        /// ShortDescription. <see cref="InheritFrom"/>'s, then <see cref="Description"/>, if not set.
        /// </summary>
        public HeavyWeaponString? ShortDescription { get; init; }

        /// <summary>
        /// Store and reveal card description
        /// </summary>
        public required LocalizedString CardDescription { get; init; }

        /// <summary>
        /// GUIImage: the 512x256 weapon image. Object path of an image built from Startups\NonStartup\ImagePackages, or
        /// a dynamic load mapped vanilla one. <see cref="InheritFrom"/>'s if not set.
        /// </summary>
        public string? Image { get; init; }

        /// <summary>
        /// NotificationImage: the 256x128 weapon image, from the same places as <see cref="Image"/>.
        /// <see cref="InheritFrom"/>'s if not set.
        /// </summary>
        public string? NotificationImage { get; init; }

        // Each call with new text assigns a new TLK ID, as HeavyWeaponString.Resolve does
        public int ResolveName() => Name?.Resolve() ?? InheritedInt("prettyname") ?? throw Missing(nameof(Name));
        public int ResolveShortName(int name) => ShortName?.Resolve() ?? InheritedInt("shortprettyname") ?? name;
        public int ResolveDescription() => Description?.Resolve() ?? InheritedInt("generaldescription") ?? throw Missing(nameof(Description));
        public int ResolveShortDescription(int description) => ShortDescription?.Resolve() ?? InheritedInt("shortdescription") ?? description;
        public string GetImage() => Image ?? Inherited("guiimage") ?? throw Missing(nameof(Image));
        public string GetNotificationImage() => NotificationImage ?? Inherited("notificationimage") ?? throw Missing(nameof(NotificationImage));
        public int GetIconIndex() => IconIndex ?? InheritedInt("iconref") ?? throw Missing(nameof(IconIndex));

        private string? Inherited(string property) => InheritFrom == null ? null : VanillaWeaponConfig.Get(InheritFrom, property);
        private int? InheritedInt(string property) => Inherited(property) is { } value ? int.Parse(value) : null;

        private InvalidOperationException Missing(string field) => new(InheritFrom == null
            ? $"Heavy weapon {ClassPath} has no {field}"
            : $"Heavy weapon {ClassPath} has no {field}, and {InheritFrom}'s basegame BioWeapon section doesn't have one either");
    }

    /// <summary>
    /// The basegame BioWeapon config (Mod\BaseConfig\BioWeapon.xml), which the DLC config bundle doesn't hold.
    /// </summary>
    internal static class VanillaWeaponConfig
    {
        // Section (class path) -> property -> first value
        private static readonly Lazy<Dictionary<string, Dictionary<string, string>>> Sections = new(Load);

        /// <returns>The first value of <paramref name="property"/> in <paramref name="classPath"/>'s section, or null.</returns>
        public static string? Get(string classPath, string property)
        {
            if (!Sections.Value.TryGetValue(classPath, out var section))
            {
                throw new InvalidOperationException($"The basegame BioWeapon config has no {classPath} section");
            }
            return section.GetValueOrDefault(property);
        }

        private static Dictionary<string, Dictionary<string, string>> Load()
        {
            var path = Path.Combine(MilanShared.PipelineRoot, "Mod", "BaseConfig", "BioWeapon.xml");
            var sections = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            foreach (var section in System.Xml.Linq.XDocument.Load(path).Descendants("Section"))
            {
                var properties = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var property in section.Elements("Property"))
                    properties.TryAdd(property.Attribute("name")!.Value, property.Value);
                sections[section.Attribute("name")!.Value] = properties;
            }
            return sections;
        }
    }

    /// <summary>
    /// A heavy weapon TLK string: either an existing string ID to reuse, or new text in each language, which gets an ID
    /// assigned when the weapon is registered. Converts from either, so entries can be written as <c>Name = 344477</c> or
    /// <c>Name = new LocalizedString { [MELocalization.INT] = "..." }</c>.
    /// </summary>
    internal class HeavyWeaponString
    {
        private readonly int? ExistingId;
        private readonly LocalizedString? Text;

        private HeavyWeaponString(int? existingId, LocalizedString? text)
        {
            ExistingId = existingId;
            Text = text;
        }

        public static implicit operator HeavyWeaponString(int existingId) => new(existingId, null);
        public static implicit operator HeavyWeaponString(LocalizedString text) => new(null, text);

        /// <summary>
        /// The string's ID: the existing one, or a newly assigned one for its text. Only call once per string, as each call
        /// with text assigns a new ID.
        /// </summary>
        public int Resolve() => ExistingId ?? MilanPipelinesShared.AssignTLK(Text!); // One of the two is always set
    }
}
