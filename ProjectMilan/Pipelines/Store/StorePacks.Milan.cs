using LegendaryExplorerCore.Packages;
using ProjectMilanCore;
using ProjectMilanCore.Config;
using ProjectMilanCore.Utility;

namespace ProjectMilan.Pipelines.Store;

public static partial class StorePacks
{
    /// <summary>Free, one-per-player achievement reward containing exactly its associated banner.</summary>
    private static StorePackEntry AchievementPack(AchievementBannerDefinition banner) => new()
    {
        ID = (int)banner.PackId,
        PackName = banner.PackName,
        TitleStrRefId = MilanPipelinesShared.AssignTLK(banner.Title),
        DescriptionStrRefId = MilanPipelinesShared.AssignTLK(banner.PackDescription),
        CreditCost = 0,
        PromoStrRefId = 703324,
        PerPlayerMax = 1,
        PlayerVariableId = (int)banner.CounterId,
        UnlockInfo = new AchievementUnlockInfo
        {
            AchievementId = banner.AchievementId,
            UnlockVariableName = $"{banner.PackName}_unlock",
            UnlockVariableId = (int)banner.UnlockId,
        },
        BannerRewardID = (int)banner.EmblemId,
        Image = banner.PackImage,
        RevealIntroTextureRef = "GUI_MPImages.Creates.Alliance",
        RevealIntroHoloTextureRef = "GUI_MPImages.Creates.AllianceHolo",
        RevealIntroSound = "MPRevealCrate1",
        Contents = [Slot(banner.Pool)],
    };

    /// <summary>
    /// Free, one-per-player promo pack containing exactly its banner. 
    /// Hidden until an external tool sets its unlock variable.
    /// </summary>
    private static StorePackEntry PromoPack(PromoBannerDefinition banner) => new()
    {
        ID = (int)banner.PackId,
        PackName = banner.PackName,
        TitleStrRefId = MilanPipelinesShared.AssignTLK(banner.Title),
        DescriptionStrRefId = MilanPipelinesShared.AssignTLK(banner.PackDescription),
        CreditCost = 0,
        PromoStrRefId = 703324,
        PerPlayerMax = 1,
        PlayerVariableId = (int)banner.CounterId,
        UnlockInfo = new AchievementUnlockInfo
        {
            AchievementId = LEAchievementIds.None,
            UnlockVariableName = $"{banner.PackName}_unlock",
            UnlockVariableId = (int)banner.UnlockId,
        },
        BannerRewardID = (int)banner.EmblemId,
        Image = banner.PackImage,
        RevealIntroTextureRef = "GUI_MPImages.Creates.box",
        RevealIntroHoloTextureRef = "GUI_MPImages.Creates.boxHolo",
        RevealIntroSound = "MPRevealCrate1",
        Contents = [Slot(banner.Pool)],
    };

    private static readonly LocalizedString LegendaryBannerPackTitle = new() {
        [MELocalization.INT] = "Legendary Pack",
        [MELocalization.DEU] = "Legendäres Pack",
        [MELocalization.ESN] = "Pack Legendario",
        [MELocalization.FRA] = "Ensemble légendaire",
        [MELocalization.POL] = "Pakiet legendarny",
        [MELocalization.ITA] = "Pacchetto Leggendario",
        [MELocalization.RUS] = "Легендарный набор",
        [MELocalization.JPN] = "伝説のパック",
    };

    private static readonly LocalizedString LegendaryBannerPackDescription = new() {
        [MELocalization.INT] = "A legendary banner for legendary defenders of the galaxy.",
        [MELocalization.DEU] = "Ein legendäres Banner für legendäre Verteidiger der Galaxie.",
        [MELocalization.ESN] = "Un banner legendario para los defensores legendarios de la galaxia.",
        [MELocalization.FRA] = "Une bannière légendaire pour les légendaires défenseurs de la galaxie.",
        [MELocalization.POL] = "Legendarny sztandar dla legendarnych obrońców galaktyki.",
        [MELocalization.RUS] = "Легендарный баннер для легендарных защитников галактики.",
        [MELocalization.ITA] = "Un banner leggendario per i leggendari difensori della galassia",
        [MELocalization.JPN] = "銀河の伝説的な守護者にふさわしい、伝説のバナー。",
    };

    /// <summary>
    /// Free, one-per-player pack available from the start, containing only the Legendary banner.
    /// </summary>
    private static StorePackEntry LegendaryBannerPack() => new()
    {
        ID = (int)MilanStorePackId.LegendaryBanner,
        PackName = "legendarybanner",
        TitleStrRefId = MilanPipelinesShared.AssignTLK(LegendaryBannerPackTitle),
        DescriptionStrRefId = MilanPipelinesShared.AssignTLK(LegendaryBannerPackDescription),
        CreditCost = 0,
        PromoStrRefId = 703324,
        PerPlayerMax = 1,
        PlayerVariableId = (int)MilanPlayerVariable.Pack_LegendaryBanner,
        BannerRewardID = (int)MilanBannerId.Legendary,
        Image = "Packs.LegendaryBG", // Needs an appropriate background image!
        RevealIntroTextureRef = "GUI_MPImages.Creates.box",
        RevealIntroHoloTextureRef = "GUI_MPImages.Creates.boxHolo",
        RevealIntroSound = "MPRevealCrate1",
        Contents = [Slot(StorePools.LegendaryBanner)],
    };

    private static readonly LocalizedString SaveMassEffectPackTitle = new()
    {
        [MELocalization.INT] = "Save Mass Effect Pack",
        [MELocalization.DEU] = "Rettet-Mass-Effect-Pack",
        [MELocalization.ESN] = "Salva Mass Effect Pack",
        [MELocalization.FRA] = "Ensemble Save Mass Effect",
        [MELocalization.POL] = "Pakiet Ratujmy Mass Effect",
        [MELocalization.ITA] = "Pacchetto Save Mass Effect",
        [MELocalization.RUS] = "Набор \"Спасение Mass Effect\"",
        [MELocalization.JPN] = "Save Mass Effect パック",
    };

    private static readonly LocalizedString SaveMassEffectPackDescription = new()
    {
        [MELocalization.INT] = "Contains the Save Mass Effect banner.",
        [MELocalization.DEU] = "Enthält das Banner \"Rettet Mass Effect\".",
        [MELocalization.ESN] = "Contiene el Salva Mass Effect banner.",
        [MELocalization.FRA] = "Contient la bannière Save Mass Effect.",
        [MELocalization.POL] = "Zawiera baner Ratujmy Mass Effect.",
        [MELocalization.ITA] = "Contiene il banner Save Mass Effect.",
        [MELocalization.RUS] = "Содержит баннер \"Спасение Mass Effect\"",
        [MELocalization.JPN] = "「Save Mass Effect」バナーが含まれています。",
    };

    /// <summary>
    /// Free, one-per-player pack available from the start, containing only the Save Mass Effect banner.
    /// </summary>
    private static StorePackEntry SaveMassEffectPack() => new()
    {
        ID = (int)MilanStorePackId.SaveMassEffect,
        PackName = "savemasseffect",
        TitleStrRefId = MilanPipelinesShared.AssignTLK(SaveMassEffectPackTitle),
        DescriptionStrRefId = MilanPipelinesShared.AssignTLK(SaveMassEffectPackDescription),
        CreditCost = 0,
        PromoStrRefId = 703324,
        PerPlayerMax = 1,
        PlayerVariableId = (int)MilanPlayerVariable.Pack_SaveMassEffect,
        BannerRewardID = (int)MilanBannerId.SaveMassEffect,
        Image = AchievementBannerDefinition.PlaceholderPackImage, // TODO pack artwork
        RevealIntroTextureRef = "GUI_MPImages.Creates.box",
        RevealIntroHoloTextureRef = "GUI_MPImages.Creates.boxHolo",
        RevealIntroSound = "MPRevealCrate1",
        Contents = [Slot(StorePools.SaveMassEffectBanner)],
    };

    /// <summary>
    /// The super-big PSP pack.
    /// </summary>
    /// <returns></returns>
    private static StorePackEntry BigBadSbectreBack() => new()
    {
        ID = (int)MilanStorePackId.SpectreShipment,
        PackName = "grindbreakerspectre",
        TitleStrRefId = MilanPipelinesShared.AssignTLK(new()
        {
            [MELocalization.INT] = "Black-Market Shipment",
            [MELocalization.DEU] = "Schwarzmarkt-Lieferung",
            [MELocalization.ESN] = "Cargamiento de mercado negro",
            [MELocalization.FRA] = "Cargaison marché noir",
            [MELocalization.POL] = "Przemyt z czarnego rynku",
            [MELocalization.RUS] = "Груз \"Черный Рынок\"",
            [MELocalization.ITA] = "Consegna del mercato nero",
            [MELocalization.JPN] = "ブラックマーケットの積荷",
        }),
        DescriptionStrRefId = MilanPipelinesShared.AssignTLK(new()
        {
            [MELocalization.INT] = "A mysteriously colossal shipment of high-tier gear, elite operatives, and heavy-duty ordnance, likely to completely revolutionize your loadout. Includes 100 items.",
            [MELocalization.DEU] = "Eine geheimnisvoll riesige Lieferung hochwertiger Ausrüstung, Elite-Operativer und schweren Kriegsgeräts, die dein Loadout wahrscheinlich komplett revolutionieren wird. Enthält 100 Gegenstände.",
            [MELocalization.ESN] = "Un envío sospechosamente colosal de equipo de alot nivel, agentes de élite y armamentos de gran potencia. Probablemente por completo revolucionará tu equipo. Incluye 100 artículos.",
            [MELocalization.FRA] = "Une cargaison curieusement massive, d'équipement de haute volée, d'agents d'élite, et d'atouts destructeurs, fort susceptible de révolutionner complètement vos personnages. Contient 100 objets.",
            [MELocalization.POL] = "Tajemnicza, ogromna dostawa najwyższej klasy wyposażenia, elitarnych agentów i ciężkiej broni, która prawdopodobnie całkowicie przeobrazi twój ekwipunek. Zawiera 100 przedmiotów.",
            [MELocalization.RUS] = "Невероятно загадочный и масштабный груз с первоклассным снаряжением, элитными оперативниками и мощным вооружением — всё это способно полностью преобразить ваш арсенал. Включает 100 предметов.",
            [MELocalization.ITA] = "Una misteriosa consegna colossale di equipaggiamento di alto livello, agenti elite e armamenti di grande potenza. Probabilmente rivoluzionerà il tuo equipaggiamento. Include 100 articoli.",
            [MELocalization.JPN] = "上位の装備や精鋭の兵士、強力な兵器を詰め込んだ謎めいた巨大な積荷。装備構成をがらりと変えてくれるだろう。100 個のアイテムが含まれています。",
        }),
        CreditCost = 1_400_000,
        Image = "Packs.grindbreakerBG",
        RevealIntroTextureRef = "Crates.grindbreakerBox",
        RevealIntroHoloTextureRef = "Crates.grindbreakerBoxHolo",
        RevealIntroSound = "MPRevealCrate4",
        Contents = [
            Slot(20, StorePools.SilverCommon, (StorePools.BronzeConsumable, 0.4f), (StorePools.SilverConsumable, 0.4f), (StorePools.GoldConsumable, 0.2f)),

            Slot(10, StorePools.SilverCommon, (StorePools.SilverCommonWeapon, 0.35f), (StorePools.SilverCommon, 0.4f), (StorePools.XPChar, 0.25f)),
            Slot(10, StorePools.GoldCommon, (StorePools.GoldCommonWeapon, 0.25f), (StorePools.StarterBanner, 0.05f), (StorePools.Respec, 0.05f), (StorePools.GoldCommon, 0.4f), (StorePools.GoldXPChar, 0.25f)),

            Slot(10, StorePools.SilverCommon, (StorePools.SilverMod, 0.4f), (StorePools.SilverGear, 0.3f), (StorePools.BronzeChar, 0.15f), (StorePools.GoldPermanent, 0.15f)),
            Slot(10, StorePools.GoldCommon, (StorePools.GoldMod, 0.375f), (StorePools.RareBanner, 0.025f), (StorePools.SilverGear, 0.35f), (StorePools.SilverChar, 0.15f), (StorePools.GoldPermanent, 0.1f)),

            Slot(20, StorePools.SilverBackup, (StorePools.SilverGear, 0.275f), (StorePools.SilverWeapon, 0.275f), (StorePools.SilverChar, 0.275f), (StorePools.GoldUltraRare, 0.05f), (StorePools.GoldPermanent, 0.125f)),
            Slot(20, StorePools.GoldBackup, (StorePools.GoldGear, 0.15f), (StorePools.GoldWeapon, 0.4f), (StorePools.GoldChar, 0.275f), (StorePools.GoldUltraRare, 0.075f), (StorePools.UltraRareChar, 0.09f), (StorePools.UltraRareBanner, 0.01f)),
        ],
    };

    /// <summary>
    /// The super-big JEP pack.
    /// </summary>
    /// <returns></returns>
    private static StorePackEntry BigBadEquibmentBack() => new()
    {
        ID = (int)MilanStorePackId.SpectreShipmentEquipment,
        PackName = "grindbreakerequipment",
        TitleStrRefId = MilanPipelinesShared.AssignTLK(new()
        {
            [MELocalization.INT] = "Spectre Shipment",
            [MELocalization.DEU] = "Spectre-Lieferung",
            [MELocalization.ESN] = "Cargamiento de Espectro",
            [MELocalization.FRA] = "Cargaison Spectre",
            [MELocalization.POL] = "Przesyłka Widm",
            [MELocalization.RUS] = "Груз \"Спектр\"",
            [MELocalization.ITA] = "Consegna degli Spettri",
            [MELocalization.JPN] = "スペクターの積荷",
        }),
        DescriptionStrRefId = MilanPipelinesShared.AssignTLK(new()
        {
            [MELocalization.INT] = "A platoon's worth of equipment shipped straight to your doorstep. Includes 200 random items ranging from supplies to rares.",
            [MELocalization.DEU] = "Eine ganze Zugstärke an Ausrüstung, direkt vor deine Haustür geliefert. Enthält 200 zufällige Gegenstände - von Nachschub bis zu seltenen Items.",
            [MELocalization.ESN] = "Todo el equipamiento de un pelotón enviado directamente a tu puerta. Incluye 200 objetos aleatorios, desde munición hasta objetos raros.",
            [MELocalization.FRA] = "Assez pour équipper tout un régiment, livré à votre porte. Contient 200 objets aléatoires, des fournitures aux raretés.",
            [MELocalization.POL] = "Wyposażenie dla całego plutonu dostarczane bezpośrednio pod Twoje drzwi. Zawiera 200 losowych przedmiotów - od środków zaopatrzenia po rzadkie przedmioty.",
            [MELocalization.RUS] = "Снаряжение целого взвода — прямо к вашему порогу. В комплекте 200 случайных предметов: от припасов до редких находок.",
            [MELocalization.ITA] = "Una consegna di equipaggiamento degna di un plotone direttamente alla tua porta. Include 200 oggetti casuali che vanno dalle munizioni agli oggetti rari.",
            [MELocalization.JPN] = "小隊分の装備をお手元に直送。物資から希少レベルまで、ランダムな 200 個のアイテムが含まれています。",
        }),
        CreditCost = 400_000,
        Image = "Packs.grindbreakerequipmentBG",
        RevealIntroTextureRef = "Crates.grindbreakerequipmentBox",
        RevealIntroHoloTextureRef = "Crates.grindbreakerequipmentBoxHolo",
        RevealIntroSound = "MPRevealCrate5",
        Contents = [
            Slot(40, StorePools.BronzeCommon, (StorePools.EquipAmmo, 0.475f), (StorePools.EquipShield, 0.475f), (StorePools.BronzeMod, 0.05f)),
            Slot(40, StorePools.SilverCommon, (StorePools.EquipRevive, 0.475f), (StorePools.EquipRocket, 0.475f), (StorePools.SilverMod, 0.05f)),
            Slot(120, StorePools.SilverCommon, (StorePools.BronzeCommon, 0.3f), (StorePools.SilverCommon, 0.3f), (StorePools.GoldCommon, 0.3f), (StorePools.EquipRandom, 0.1f)),
        ],
    };

    /// <summary>
    /// Pack awarded on class promotion. Read by SFXGUI_MPSelectKit_DLC from config.
    /// </summary>
    internal const string ClassPromotionPack = "classpromotion";

    private static readonly LocalizedString ClassPromotionPackTitle = new()
    {
        [MELocalization.INT] = "Promotion Pack",
        [MELocalization.JPN] = "昇進パック",
        [MELocalization.POL] = "Pakiet awansu",
        [MELocalization.FRA] = "Ensemble promotionnel",
        [MELocalization.RUS] = "Набор продвижения",
        [MELocalization.DEU] = "Beförderungspaket",
        [MELocalization.ESN] = "Pack promocional",
        [MELocalization.ITA] = "Pacchetto Promozione",
    };

    /// <summary>
    /// This is not used, but we populate it anyways
    /// </summary>
    private static readonly LocalizedString ClassPromotionPackDescription = new()
    {
        [MELocalization.INT] = "Awarded for promoting a team to the front lines.",
        [MELocalization.JPN] = "部隊を昇進させて前線へ送ると受け取れます。",
        [MELocalization.POL] = "Przyznawane za skierowanie oddziału na linię frontu.",
        [MELocalization.FRA] = "Offert pour avoir promu une équipe au front.",
        [MELocalization.RUS] = "Дается за продвижение команды к линиям фронта.",
        [MELocalization.DEU] = "Verliehen für die Beförderung eines Teams an die Front.",
        [MELocalization.ESN] = "Concedida por haber ascendido a un equipo a primera línea.",
        [MELocalization.ITA] = "Ottenuto per aver promosso una squadra in prima linea.",
    };

    /// <summary>
    /// Unlisted pack awarded on class promotion
    /// </summary>
    private static StorePackEntry ClassPromotionRewardPack() => new()
    {
        ID = (int)MilanStorePackId.ClassPromotion,
        PackName = ClassPromotionPack,
        TitleStrRefId = MilanPipelinesShared.AssignTLK(ClassPromotionPackTitle),
        DescriptionStrRefId = MilanPipelinesShared.AssignTLK(ClassPromotionPackDescription),
        Unlisted = true,
        Image = AchievementBannerDefinition.PlaceholderPackImage, // TODO pack artwork
        RevealIntroTextureRef = "GUI_MPImages.Creates.box4",
        RevealIntroHoloTextureRef = "GUI_MPImages.Creates.box4Holo",
        RevealIntroSound = "MPRevealCrate4",
        Contents = [
            // Guaranteed ultra rare
            Slot(1, StorePools.GoldBackup, (StorePools.GoldUltraRare, 0.6f), (StorePools.UltraRareChar, 0.4f)),
            Slot(StorePools.PromotionCredits),
            Slot(StorePools.PromotionPoint),
            // 85% rare, 15% ultra rare, 2 rolls
            Slot(2, StorePools.GoldBackup,
                (StorePools.GoldWeapon, 0.35f), 
                (StorePools.GoldChar, 0.25f), 
                (StorePools.GoldGear, 0.15f), 
                (StorePools.GoldMod, 0.05f), 
                (StorePools.RareBanner, 0.05f),
                (StorePools.GoldUltraRare, 0.05f), 
                (StorePools.UltraRareChar, 0.04f), 
                (StorePools.UltraRareBanner, 0.01f)),
        ],
    };

    private static IReadOnlyList<StorePackEntry> GetMilanPacks() =>
    [
        // Evaluated during registration because titles/descriptions assign TLK entries.
        ..StoreCards.AchievementBanners.Select(AchievementPack),
        ..StoreCards.PromoBanners.Select(PromoPack),
        LegendaryBannerPack(),
        SaveMassEffectPack(),
        BigBadSbectreBack(),
        BigBadEquibmentBack(),
        ClassPromotionRewardPack(),
    ];
}
