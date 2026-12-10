using LegendaryExplorerCore.Coalesced;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal;
using ProjectMilan.Pipelines.Store;
using ProjectMilanCore;
using ProjectMilanCore.Config;
using ProjectMilanCore.Config.Store;
using ProjectMilanCore.Utility;

namespace ProjectMilan.Pipelines.HeavyWeapons;

internal static class HeavyWeaponStoreRegistration
{
    // Consumable class is what is used to populate some UI strings
    // So we need to modify it to change to Heavy Weapon Ammo.
    private const string RocketPower = "SFXGameMPContent.SFXPowerCustomActionMP_Consumable_Rocket";

    /// <summary>
    /// The store card's type key (StoreCard.GUIType). Not shown to the player: the reveal screen looks it up in
    /// SFXGUI_MPReinforcementsReveal's CardTypeTextData, whose GUIType string ref is the type label it shows.
    /// </summary>
    private const string CardType = "heavyweapon";

    private const int AmmoName = 335491; // 'Heavy Weapon Ammo'
    private static readonly LocalizedString AmmoDescriptionText = new()
    {
        [MELocalization.INT] = "Ammunition for your equipped heavy weapon.",
        [MELocalization.DEU] = "Munition für deine ausgerüstete schwere Waffe.",
        [MELocalization.ESN] = "Munición de arma pesada equipada.",
        [MELocalization.FRA] = "Munitions pour votre arme lourde équippée.",
        [MELocalization.POL] = "Amunicja do wyposażonej broni ciężkiej.",
        [MELocalization.RUS] = "Боеприпасы для снаряженного тяжелого оружия.",
        [MELocalization.ITA] = "Munizioni per le armi pesanti che hai equipaggiato.",
        [MELocalization.JPN] = "装備中のヘビーウェポン用の弾薬",
    };
    private static readonly LocalizedString GroupedAmmoText = new()
    {
        [MELocalization.INT] = "+<CUSTOM2> Heavy Weapon Ammo",
        [MELocalization.DEU] = "+<CUSTOM2> Schwere Munition",
        [MELocalization.ESN] = "+<CUSTOM2> munición de arma pesada",
        [MELocalization.FRA] = " +<CUSTOM2> Munitions arme lourde",
        [MELocalization.POL] = "+<CUSTOM2> Amunicja do broni ciężkiej",
        [MELocalization.RUS] = "+<CUSTOM2> Боеприпасы Тяжелого Оружия",
        [MELocalization.ITA] = "+<CUSTOM2> Munizioni per le armi pesanti",
        [MELocalization.JPN] = "+<CUSTOM2> ヘビー ウェポン弾薬",
    };
    private static readonly LocalizedString AmmoCapacityText = new()
    {
        [MELocalization.INT] = "Heavy Weapon Ammo Capacity +<CUSTOM2>",
        [MELocalization.DEU] = "Reservemunition für schwere Waffen +<CUSTOM2>",
        [MELocalization.ESN] = "Capazidad de municiónes de arma pesada +<CUSTOM2>",
        [MELocalization.FRA] = "Capacité munitions arme lourde +<CUSTOM2>",
        [MELocalization.POL] = "Pojemność amunicji broni ciężkiej +<CUSTOM2>",
        [MELocalization.RUS] = "Боезапас тяжелого оружия +<CUSTOM2>",
        [MELocalization.ITA] = "Capacità delle munizioni per le armi pesanti +<CUSTOM2>",
        [MELocalization.JPN] = "ヘビーウェポンの予備弾薬 +<CUSTOM2>",
    };
    private static readonly LocalizedString AmmoCapacityDescriptionText = new()
    {
        [MELocalization.INT] = "You can now carry <CUSTOM1> heavy weapon ammo charges into a mission.",
        [MELocalization.DEU] = "Du kannst jetzt <CUSTOM1> Ladungen Munition für schwere Waffen in eine Mission mitnehmen.",
        [MELocalization.ESN] = "Ahora puedes llevar <CUSTOM1> municiónes de arma pesada a una misión.",
        [MELocalization.FRA] = "Vous pouvez désormais porter <CUSTOM1> charges de munitions pour arme lourde en mission.",
        [MELocalization.POL] = "Możesz teraz zabrać ze sobą na misję <CUSTOM1> amunicji broni ciężkiej.",
        [MELocalization.RUS] = "Вы теперь можете брать <CUSTOM1> зарядов тяжелого оружия на миссию.",
        [MELocalization.ITA] = "Ora puoi trasportare  <CUSTOM1> munizioni per le armi pesanti in una missione.",
        [MELocalization.JPN] = "ミッションにヘビーウェポン弾薬を <CUSTOM1> 個持ち込めるようになりました。",
    };
    private static readonly LocalizedString GearDescriptionText = new()
    {
        [MELocalization.INT] = "Stores additional thermal clips and heavy weapon ammo in armored compartments to shield them from incoming fire.\nHeavy Weapon Ammo Capacity: +<CUSTOM3>\nAmmo Capacity: +<CUSTOM0>%",
        [MELocalization.DEU] = "Lagert zusätzliche Thermomagazine und Munition für schwere Waffen in gepanzerten Fächern, um sie vor eingehendem Feuer zu schützen.\nReservemunition für schwere Waffen: +<CUSTOM3>\nReservemunition: +<CUSTOM0>%",
        [MELocalization.ESN] = "Almacena cargadores térmicos adicionales y munición para armas pesadas en compartimentos blindados para protegerlos del fuego enemigo.\nCapacidad de munición para armas pesadas: +<CUSTOM3>\nCapacidad de munición: +<CUSTOM0>%",
        [MELocalization.FRA] = "Emmagasine des cartouches thermiques supplémentaires et des munitions pour arme lourde dans des compartiments armurés pour les protéger contre le feu ennemi.\nCapacité munitions arme lourde : +<CUSTOM3>\nCapacité munitions : +<CUSTOM0> %",
        [MELocalization.POL] = "Przechowuje dodatkowe pochłaniacze ciepła i amunicję do broni ciężkiej w pancernych schowkach, chroniąc je przed ostrzałem. Pojemność amunicji broni ciężkiej: +<CUSTOM3> Pojemność amunicji: +<CUSTOM0>%",
        [MELocalization.RUS] = "Хранит дополнильные термозаряды и боеприпасы тяжелого оружия в бронированных отсеках для защиты от входящего огня.\nБоезапас тяжелого оружия: +<CUSTOM3>\nБоезапас: +<CUSTOM0>%",
        [MELocalization.ITA] = "Immagazzina clip termiche agiuntive e munizioni per le armi pesanti in scomparti corazzati per proteggerle dal fuoco nemico.\nCapacità delle munizioni per le armi pesanti: +<CUSTOM3>\nCapacità delle munizioni: +<CUSTOM0>%",
        [MELocalization.JPN] = "予備のサーマルクリップとヘビーウェポン弾薬を装甲付きの収納部に入れ、敵の攻撃から守ります。\nヘビーウェポンの予備弾薬：+<CUSTOM3>\n予備弾薬：+<CUSTOM0>％",
    };
    private static readonly LocalizedString HiddenText = new()
    {
        [MELocalization.INT] = "Hidden weapons disappear when holstered.",
        [MELocalization.DEU] = "Versteckte Waffen verschwinden beim Verstauen.",
        [MELocalization.ESN] = "Armas ocultas desaparethen cuando estan enfundadas.",
        [MELocalization.FRA] = "Les armes cachées disparaissent lorsqu'elles ne sont pas en main.",
        [MELocalization.POL] = "Ukryta broń znika po jej schowaniu.",
        [MELocalization.RUS] = "Тяжелое оружие скрывается при убирании",
        [MELocalization.ITA] = "Le armi nascoste scompaiono quando riposte.",
        [MELocalization.JPN] = "非表示の武器は、収納すると見えなくなります。",
    };
    private static readonly LocalizedString CobraCardDescriptionText = new()
    {
        [MELocalization.INT] = "Fast, reliable missile launcher that destroys everything within a small radius.",
        [MELocalization.JPN] = "狭い範囲のあらゆるものを破壊する、高速で信頼性の高いミサイルランチャー。",
        [MELocalization.POL] = "Szybka, niezawodna wyrzutnia rakiet, która niszczy wszystko w niewielkim promieniu rażenia.",
        [MELocalization.FRA] = "Lance-missile fiable et rapide capable de tout détruire dans un périmètre restreint.",
        [MELocalization.RUS] = "Быстрый, надежный ракетомет, уничтожающий все в небольшом радиусе.",
        [MELocalization.DEU] = "Schneller, zuverlässiger Raketenwerfer, der alles in einem kleinen Umkreis zerstört.",
        [MELocalization.ESN] = "Lanzamisiles rápido y confiable que destruye todo lo que se encuentra en una área pequeña.",
        [MELocalization.ITA] = "Lanciamissili rapido e affidabile che distrugge ogni cosa nel raggio di una piccola area.",
    };
    private static readonly LocalizedString HiddenCobraTitleText = new()
    {
        [MELocalization.INT] = "Cobra Missile Launcher (Hidden)",
        [MELocalization.DEU] = "Raketenwerfer Cobra (Verborgen)",
        [MELocalization.ESN] = "Lanzamisiles Cobra (oculto)",
        [MELocalization.FRA] = "Lance-missile Cobra (Caché)",
        [MELocalization.POL] = "Wyrzutnia rakiet Cobra (ukryta)",
        [MELocalization.RUS] = "Пусковая установка \"Кобра\" (Скрыто)",
        [MELocalization.ITA] = "Lanciamissili Cobra (nascosto)",
        [MELocalization.JPN] = "コブラミサイルランチャー (非表示)",
    };
    private static readonly LocalizedString CardTypeText = new()
    {
        [MELocalization.INT] = "Heavy Weapon",
        [MELocalization.DEU] = "Schwere Waffe",
        [MELocalization.ESN] = "Arma pesada",
        [MELocalization.FRA] = "Arme lourde",
        [MELocalization.POL] = "Broń ciężka",
        [MELocalization.RUS] = "Тяжелое оружие",
        [MELocalization.ITA] = "Arma pesante",
        [MELocalization.JPN] = "ヘビーウェポン",
    };

    // Cobra is unlocked by deafult, so it doesn't have anything unlock for it. So we have to fill out the
    // hidden variant
    internal const string HiddenCobraUnlock = "MilanHeavy_Cobra_Hidden";


    internal static void Configure(StoreCatalog catalog)
    {
        int description = MilanPipelinesShared.AssignTLK(AmmoDescriptionText);
        int grouped = MilanPipelinesShared.AssignTLK(GroupedAmmoText);
        int capacity = MilanPipelinesShared.AssignTLK(AmmoCapacityText);
        int capacityDescription = MilanPipelinesShared.AssignTLK(AmmoCapacityDescriptionText);
        int gearDescription = MilanPipelinesShared.AssignTLK(GearDescriptionText);
        for (int i = 0; i < catalog.Cards.Count; i++)
        {
            var card = catalog.Cards[i];
            if (card.UniqueName == RocketPower)
            {
                catalog.Cards[i] = card with
                {
                    GUIName = AmmoName,
                    GUIDescription = description,
                    Pools = card.Pools.Select(p => p.GUIName == 702719 ? p with { GUIName = grouped } : p).ToList()
                };
            }
            else if (card.UniqueName == "MPCapacity_Rocket")
            {
                catalog.Cards[i] = card with { GUIName = capacity, GUIDescription = capacityDescription };
            }
            else if (card.UniqueName == "SFXGameContentDLC_CON_MP4.SFXGameEffect_MatchConsumable_Gear_CobraCapacity")
            {
                catalog.Cards[i] = card with { GUIDescription = gearDescription };
            }
        }
        var section = MilanPipelinesShared.ConfigBundle.GetAsset("BioGame").GetOrAddSection(HeavyWeaponCatalogRegistration.SectionName);
        Set(section, "ammoname", AmmoName);
        Set(section, "ammodescription", description);
        Set(section, "hiddendescriptionsuffix", MilanPipelinesShared.AssignTLK(HiddenText));
        catalog.Cards.Add(HiddenUnlock(HiddenCobraUnlock, MilanPlayerVariable.HeavyUnlock_CobraHidden, MilanPipelinesShared.AssignTLK(HiddenCobraTitleText),
            MilanPipelinesShared.AssignTLK(CobraCardDescriptionText), CobraCardDescriptionText, "GUI_Icons.Weapons.hvy_titan_256x128"));
        foreach (var entry in HeavyWeaponsPipeline.HeavyWeapons)
        {
            var rarity = GetCardRarity(entry);
            int cardDescription = MilanPipelinesShared.AssignTLK(entry.CardDescription);
            catalog.Cards.Add(Unlock(entry.UnlockName, entry.UnlockPlayerVariableId, entry.ResolveName(), cardDescription, entry.GetNotificationImage(), rarity));
            catalog.Cards.Add(HiddenUnlock(entry.HiddenUnlockName, entry.HiddenUnlockPlayerVariableId, entry.HiddenUnlockTitle.Resolve(), cardDescription,
                entry.CardDescription, entry.GetNotificationImage(), rarity) with
            { RequiresCard = entry.UnlockName });
        }
        var engine = MilanPipelinesShared.ConfigBundle.GetAsset("BioEngine").GetOrAddSection("sfxgame.sfxengine");
        foreach (var card in catalog.Cards.Where(c => c.GUIType == CardType))
        {
            engine.AddEntry(new CoalesceProperty("sfxuniqueids", new CoalesceValue(card.UniqueName, CoalesceParseAction.AddUnique)));
        }
        var ui = MilanPipelinesShared.ConfigBundle.GetAsset("BioUI").GetOrAddSection("sfxgamempcontent.sfxgui_mpreinforcementsreveal");
        ui.AddEntry(new CoalesceProperty("cardtypetextdata", new CoalesceValue($"(CardType=\"{CardType}\",GUIType={MilanPipelinesShared.AssignTLK(CardTypeText)})", CoalesceParseAction.AddUnique)));
    }

    /// <summary>
    /// An unlock card. Ultra rare ones join the ultra rare weapon pool, so they drop like the ultra rare guns; the rest
    /// join <see cref="StorePools.GoldPermanent"/>.
    /// </summary>
    private static StoreCard Unlock(string name, MilanPlayerVariable ownershipId, int title, int description, string image, CardRarity rarity = CardRarity.Rare) => new()
    {
        UniqueName = name,
        Kind = ReinforcementKind.PermanentUpgrade,
        Rarity = rarity,
        MaxCount = 1,
        GUIName = title,
        GUIDescription = description,
        GUIType = CardType,
        GUITextureRef = image,
        PlayerVariableIds = [(int)ownershipId],
        Pools = [new(rarity == CardRarity.UltraRare ? StorePools.GoldUltraRare : StorePools.GoldPermanent)]
    };

    /// <summary>
    /// Generates a hidden variants unlock store card (appends hidden text)
    /// </summary>
    private static StoreCard HiddenUnlock(string name, MilanPlayerVariable ownershipId, int title, int description, LocalizedString descriptionText, string image, CardRarity rarity = CardRarity.Rare)
    {
        var card = Unlock(name, ownershipId, title, description, image, rarity) with
        {
            DirectBuyDescription = MilanPipelinesShared.AssignTLK(LocalizedString.Join(descriptionText, "\n\n", HiddenText))
        };
        return card;
    }


    /// <summary>
    /// The card rarity for a registration's <see cref="HeavyWeaponEntry.Rarity"/>.
    /// </summary>
    private static CardRarity GetCardRarity(HeavyWeaponEntry entry) => entry.Rarity switch
    {
        "common" => CardRarity.Common,
        "uncommon" => CardRarity.Uncommon,
        "rare" => CardRarity.Rare,
        "ultrarare" => CardRarity.UltraRare,
        _ => throw new InvalidOperationException($"Heavy weapon {entry.ClassPath} has an unknown rarity '{entry.Rarity}'"),
    };

    private static void Set(CoalesceSection section, string name, int id)
    {
        section.Remove(name);
        section.AddEntry(new CoalesceProperty(name, new CoalesceValue(id.ToString(), CoalesceParseAction.New)));
    }

    internal static void ApplyPowerDefaults(IMEPackage package)
    {
        var section = MilanPipelinesShared.ConfigBundle.GetAsset("BioGame").Sections[HeavyWeaponCatalogRegistration.SectionName];
        var defaults = package.FindExport("SFXGameMPContent.Default__SFXPowerCustomActionMP_Consumable_Rocket") ?? throw new InvalidOperationException("MPCommon is missing the shared heavy ammo power.");
        defaults.WriteProperty(new StringRefProperty(int.Parse(section["ammoname"][0].Value!), "DisplayName"));
        int description = int.Parse(section["ammodescription"][0].Value!);
        defaults.WriteProperty(new StringRefProperty(description, "Description"));
        defaults.WriteProperty(new StringRefProperty(description, "TalentDescription"));
    }
}
