using LegendaryExplorerCore.Packages;
using ProjectMilanCore.Config.Store;
using ProjectMilanCore.Utility;

namespace ProjectMilan.Pipelines.Store;

// Promo banner and its entitlement pack. Not available for unlocking via regular packs, used
// by Mod Manager. The packname_unlock must be set in MP Profile for the pack to become visible.
internal sealed record PromoBannerDefinition(MilanStorePackId PackId, string PackName, MilanPlayerVariable CounterId,
    MilanPlayerVariable UnlockId, MilanBannerId EmblemId, MilanPlayerVariable OwnershipId, LocalizedString Title, LocalizedString PackDescription,
    string BannerImage, string PackImage)
{
    public string UniqueName => $"MilanBanner_{PackName}";
    public StorePool Pool => new($"banner_{PackName}");
}

public static partial class StoreCards
{
    // PROMO BANNERS - Only unlock via external means
    private static readonly LocalizedString JedoreTitle = new() {
        [MELocalization.INT] = "Jedore over loudspeaker",
        [MELocalization.JPN] = "拡声器越しのジェドアの声",
        [MELocalization.POL] = "Jedore przez głośnik",
        [MELocalization.FRA] = "Jedore sur haut-parleur",
        [MELocalization.RUS] = "Джедора с Громкоговорителем",
        [MELocalization.DEU] = "Jedore über Lautsprecher",
        [MELocalization.ESN] = "Jedore por megáfono",
        [MELocalization.ITA] = "Jedore sull'altoparlante",
    };
    private static readonly LocalizedString JedorePackDescription = new() {
        [MELocalization.INT] = "Contains the Jedore over Loudspeaker banner, unlocked by having used ModMaker (classic) mods.",
        [MELocalization.JPN] = "ModMaker (クラシック) の MOD を使ったことがあるとアンロックされる「拡声器越しのジェドアの声」バナーが含まれています。",
        [MELocalization.POL] = "Zawiera baner \"Jedore przez głośnik\", odblokowywany za korzystanie z modów ModMaker (wersja klasyczna).",
        [MELocalization.FRA] = "Contient la bannière Jedore sur haut-parleur, débloquée en ayant utilisé des mods ModMaker (classique).",
        [MELocalization.RUS] = "Содержит баннер \"Джедора с Громкоговорителем\", разблокируемый за использование модов ModMaker (классических).",
        [MELocalization.DEU] = "Enthält das Banner \"Jedore über Lautsprecher\", das durch die Verwendung von ModMaker (klassisch) Mods freigeschaltet wird.",
        [MELocalization.ESN] = "Contiene el banner Jedore por megáfono, se desbloquea al haber utilizado mods de ModMaker (clásico).",
        [MELocalization.ITA] = "Contiene lo stendardo Jedore sull'altoparlante, sbloccato per aver utilizzato mod di ModMaker (classico).",
    };
    private static readonly LocalizedString ME1RandomizerTitle = new() {
        [MELocalization.INT] = "Randomizer",
        [MELocalization.JPN] = "ランダマイザー",
        [MELocalization.POL] = "Randomizer",
        [MELocalization.FRA] = "Randomizer",
        [MELocalization.RUS] = "Рандомайзер",
        [MELocalization.DEU] = "Randomizer",
        [MELocalization.ESN] = "Randomizer",
        [MELocalization.ITA] = "Randomizzatore",
    };
    private static readonly LocalizedString ME1RandomizerPackDescription = new() {
        [MELocalization.INT] = "Contains the Randomizer banner, unlocked by having used ME1 Randomizer.",
        [MELocalization.JPN] = "ME1 Randomizer を使ったことがあるとアンロックされる「ランダマイザー」バナーが含まれています。",
        [MELocalization.POL] = "Zawiera baner \"Randomizer\", odblokowywany za korzystanie z ME1 Randomizer.",
        [MELocalization.FRA] = "Contient la bannière Randomizer, débliquée en ayant utilisé ME1 Randomizer.",
        [MELocalization.RUS] = "Содержит баннер \"Рандомайзер\", разблокируемый за использование Рандомайзера ME1.",
        [MELocalization.DEU] = "Enthält das Randomizer-Banner, das durch die Nutzung des ME1-Randomizers freigeschaltet wird.",
        [MELocalization.ESN] = "Contiene el banner del Randomizer, se desbloquea al haber utilizado el Randomizer de ME1.",
        [MELocalization.ITA] = "Contiene lo stendardo Randomizer, sbloccato per aver utilizzato ME1 Randomizer.",
    };
    private static readonly LocalizedString LE2RandomizerTitle = new() {
        [MELocalization.INT] = "Randomizer",
        [MELocalization.JPN] = "ランダマイザー",
        [MELocalization.POL] = "Randomizer",
        [MELocalization.FRA] = "Randomizer",
        [MELocalization.RUS] = "Рандомайзер",
        [MELocalization.DEU] = "Randomizer",
        [MELocalization.ESN] = "Randomizer",
        [MELocalization.ITA] = "Randomizzatore",
    };
    private static readonly LocalizedString LE2RandomizerPackDescription = new() {
        [MELocalization.INT] = "Contains the LE2 Randomizer banner, unlocked by having used LE2 Randomizer.",
        [MELocalization.JPN] = "LE2 Randomizer を使ったことがあるとアンロックされる「LE2 ランダマイザー」バナーが含まれています。",
        [MELocalization.POL] = "Zawiera baner \"LE2 Randomizer\", odblokowywany za korzystanie z LE2 Randomizer.",
        [MELocalization.FRA] = "Contient la bannière Randomizer, débliquée en ayant utilisé LE2 Randomizer.",
        [MELocalization.RUS] = "Содержит баннер LE2 \"Рандомайзер\", разблокируемый за использование Рандомайзера LE2.",
        [MELocalization.DEU] = "Enthält das Randomizer-Banner, das durch die Nutzung des ME2-Randomizers freigeschaltet wird.",
        [MELocalization.ESN] = "Contiene el banner de LE2 Randomizer, se desbloquea al haber utilizado LE2 Randomizer.",
        [MELocalization.ITA] = "Contiene lo stendardo LE2 Randomizer, sbloccato per aver utilizzato LE2 Randomizer",
    };
    private static readonly LocalizedString PinnacleTitle = new() {
        [MELocalization.INT] = "All Pain, No Gain",
        [MELocalization.JPN] = "骨折り損のくたびれ儲け",
        [MELocalization.POL] = "Sam ból, żadnych korzyści",
        [MELocalization.FRA] = "Pas très beau, tout ça",
        [MELocalization.RUS] = "Сплошная Боль, Отдачи Ноль",
        [MELocalization.DEU] = "Nur Schmerzen, kein Gewinn",
        [MELocalization.ESN] = "Todo el dolor, nada de ganancias",
        [MELocalization.ITA] = "All Pain, No Gain",
    };
    private static readonly LocalizedString PinnaclePackDescription = new() {
        [MELocalization.INT] = "Contains the All Pain, No Gain banner, unlocked by completing Pinnacle Station in an LE1 final save.",
        [MELocalization.JPN] = "LE1 のクリアデータでピナクルステーションを終えているとアンロックされる「骨折り損のくたびれ儲け」バナーが含まれています。",
        [MELocalization.POL] = "Zawiera baner \"Sam ból, żadnych korzyści\", odblokowywany za ukończenie Stacji Pinnacle w końcowym zapisie gry LE1.",
        [MELocalization.FRA] = "Contient la bannière Pas très beau, tout ça, débloquée en ayant terminé la station Zénith dans une sauvegarde finale de LE1.",
        [MELocalization.RUS] = "Содержит баннер \"Сплошная Боль, Отдачи Ноль\", разблокируемый за прохождение Станции Вершина в последнем сохранении LE1.",
        [MELocalization.DEU] = "Enthält das Banner \"Nur Schmerzen, kein Gewinn\", das durch den Abschluss von \"Pinnacle Station\" in einem finalen Spielstand von LE1 freigeschaltet wird.",
        [MELocalization.ESN] = "Contiene el banner todo el dolor, nada de ganancias, se desbloquea al completar Estación Pináculo en una partida guardada final de LE1.",
        [MELocalization.ITA] = "Contiene lo stendardo All Pain, No Gain, sbloccato completando Stazione Pinnacle in un salvataggio finale di LE1.",
    };

    // Promo banners are marked as Rare border but not store rare
    internal static IReadOnlyList<PromoBannerDefinition> PromoBanners { get; } =
    [
        new(MilanStorePackId.Promo_Jedore, "promo_jedore", MilanPlayerVariable.PromoPack_Jedore, MilanPlayerVariable.PromoUnlock_Jedore,
            MilanBannerId.Promo_Jedore, MilanPlayerVariable.PromoBanner_Jedore, JedoreTitle, JedorePackDescription,
            "PromoBanners.Jedore", AchievementBannerDefinition.PlaceholderPackImage), // TODO pack artwork

        new(MilanStorePackId.Promo_ME1Randomizer, "promo_me1randomizer", MilanPlayerVariable.PromoPack_ME1Randomizer, MilanPlayerVariable.PromoUnlock_ME1Randomizer,
            MilanBannerId.Promo_ME1Randomizer, MilanPlayerVariable.PromoBanner_ME1Randomizer, ME1RandomizerTitle, ME1RandomizerPackDescription,
            "PromoBanners.ME1Randomizer", AchievementBannerDefinition.PlaceholderPackImage), // TODO pack artwork

        new(MilanStorePackId.Promo_LE2Randomizer, "promo_le2randomizer", MilanPlayerVariable.PromoPack_LE2Randomizer, MilanPlayerVariable.PromoUnlock_LE2Randomizer,
            MilanBannerId.Promo_LE2Randomizer, MilanPlayerVariable.PromoBanner_LE2Randomizer, LE2RandomizerTitle, LE2RandomizerPackDescription,
            "PromoBanners.LE2Randomizer", AchievementBannerDefinition.PlaceholderPackImage), // TODO pack artwork

        new(MilanStorePackId.Promo_Pinnacle, "promo_pinnacle", MilanPlayerVariable.PromoPack_Pinnacle, MilanPlayerVariable.PromoUnlock_Pinnacle,
            MilanBannerId.Promo_Pinnacle, MilanPlayerVariable.PromoBanner_Pinnacle, PinnacleTitle, PinnaclePackDescription,
            "PromoBanners.Pinnacle", AchievementBannerDefinition.PlaceholderPackImage), // TODO pack artwork
    ];

    private static IEnumerable<StoreCard> PromoBannerCards => PromoBanners.Select(b => Banner(b.EmblemId, b.UniqueName, b.OwnershipId, b.Title, b.BannerImage, CardRarity.Rare, b.Pool));
}
