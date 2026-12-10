using LegendaryExplorerCore.Packages;
using ProjectMilanCore;
using ProjectMilanCore.Config.Store;
using ProjectMilanCore.Utility;

namespace ProjectMilan.Pipelines.Store
{
    public static partial class StoreCards
    {
        internal const string PromotionPointCard = "MPPromotionPoint";

        private static readonly LocalizedString PromotionPointName = new() {
            [MELocalization.INT] = "Promotion Point",
            [MELocalization.JPN] = "昇進ポイント",
            [MELocalization.POL] = "Punkt awansu",
            [MELocalization.FRA] = "Point de promotion",
            [MELocalization.RUS] = "Балл Продвижения",
            [MELocalization.DEU] = "Beförderungspunkt",
            [MELocalization.ESN] = "Punto de promoción",
            [MELocalization.ITA] = "Punti Promozione",
        };
        private static readonly LocalizedString PromotionPointDescription = new() {
            [MELocalization.INT] = "A point for promoting teams to the front lines. What could it be for...?",
            [MELocalization.JPN] = "部隊を昇進させて前線へ送ると得られるポイント。何に使えるのだろう...？",
            [MELocalization.POL] = "Punkt za awansowanie drużyn i wysłanie ich na front. Do czego może to służyć...?",
            [MELocalization.FRA] = "Un point pour promouvoir les équipes au front. À quoi cela peut-il bien servir... ?",
            [MELocalization.RUS] = "Балл за продвижение команд к линиям фронта. Для чего же он нужен?..",
            [MELocalization.DEU] = "Ein Punkt für die Beförderung von Teams an die Front. Wozu der wohl gut sein mag...?",
            [MELocalization.ESN] = "Un punto de promoción por ascender a los equipos a las primeras líneas. ¿Para qué podría servir...?",
            [MELocalization.ITA] = "Un punto ottenuto per aver promosso squadre in prima linea. A cosa potrà mai servire...?",
        };

        /// <summary>
        /// Equipment, capacity upgrades, respec and credits.
        /// </summary>
        private static IEnumerable<StoreCard> Misc =>
        [
            new()
            {
                UniqueName = "MPCredits", Kind = ReinforcementKind.Credits, Rarity = CardRarity.Rare,
                GUIName = 720016, GUIDescription = 720018, GUIType = "bonus", GUITextureRef = "GUI_MPImages.Cards.Credits",
                // Awards PVIncrementBonus credits
                Pools = [new(StorePools.PromotionCredits) { PVIncrementBonus = 250_000 }],
            },
            // Class promotion reward
            new()
            {
                UniqueName = PromotionPointCard, Kind = ReinforcementKind.PermanentUpgrade, Rarity = CardRarity.Rare,
                GUIName = MilanPipelinesShared.AssignTLK(PromotionPointName), GUIDescription = MilanPipelinesShared.AssignTLK(PromotionPointDescription),
                GUIType = "bonus", GUITextureRef = "Cards.PromotionPoint",
                PlayerVariableIds = [(int)MilanPlayerVariable.Card_PromotionPoint], // Stores how many you have
                Pools = [new(StorePools.PromotionPoint)],
            },
            new()
            {
                UniqueName = "MPCapacity_Ammo", Kind = ReinforcementKind.PermanentUpgrade, Rarity = CardRarity.Rare, MaxCount = 6,
                GUIName = 723382, GUIDescription = 723378, GUIType = "capacity", GUITextureRef = "GUI_MPImages.Cards.AddAmmo",
                PlayerVariableIds = [242],
                Pools = [new(StorePools.GoldPermanent)],
            },
            new()
            {
                UniqueName = "MPCapacity_Revive", Kind = ReinforcementKind.PermanentUpgrade, Rarity = CardRarity.Rare, MaxCount = 6,
                GUIName = 723385, GUIDescription = 723381, GUIType = "capacity", GUITextureRef = "GUI_MPImages.Cards.AddRevive",
                PlayerVariableIds = [243],
                Pools = [new(StorePools.GoldPermanent)],
            },
            new()
            {
                UniqueName = "MPCapacity_Rocket", Kind = ReinforcementKind.PermanentUpgrade, Rarity = CardRarity.Rare, MaxCount = 6,
                GUIName = 723384, GUIDescription = 723380, GUIType = "capacity", GUITextureRef = "GUI_MPImages.Cards.AddRockets",
                PlayerVariableIds = [244],
                Pools = [new(StorePools.GoldPermanent)],
            },
            new()
            {
                UniqueName = "MPCapacity_Shield", Kind = ReinforcementKind.PermanentUpgrade, Rarity = CardRarity.Rare, MaxCount = 6,
                GUIName = 723383, GUIDescription = 723379, GUIType = "capacity", GUITextureRef = "GUI_MPImages.Cards.AddShield",
                PlayerVariableIds = [245],
                Pools = [new(StorePools.GoldPermanent)],
            },
            new()
            {
                UniqueName = "MPRespec", Kind = ReinforcementKind.PermanentUpgrade, Rarity = CardRarity.Uncommon, MaxCount = 8,
                GUIName = 708848, GUIType = "respec", GUITextureRef = "GUI_MPImages.Cards.Talent",
                PlayerVariableIds = [246],
                Pools = [new(StorePools.GoldPermanent), new(StorePools.Respec)],
            },
            new()
            {
                UniqueName = "SFXGameMPContent.SFXPowerCustomActionMP_Consumable_Ammo", Kind = ReinforcementKind.InGameConsumable, Rarity = CardRarity.Common, MaxCount = 255,
                GUIName = 661162, GUIDescription = 661163, GUIType = "consumable", GUITextureRef = "GUI_MPImages.Cards.EquipAmmo",
                PlayerVariableIds = [86],
                Pools =
                [
                    new(StorePools.EquipAmmo) { PVIncrementBonus = 4, GUIName = 702717 },
                    new(StorePools.BronzeConsumable),
                    new(StorePools.GoldConsumable) { PVIncrementBonus = 4, GUIName = 702717 },
                    new(StorePools.SilverConsumable) { PVIncrementBonus = 2, GUIName = 702717 },
                    new(StorePools.StarterAmmo),
                ],
            },
            new()
            {
                UniqueName = "SFXGameMPContent.SFXPowerCustomActionMP_Consumable_Revive", Kind = ReinforcementKind.InGameConsumable, Rarity = CardRarity.Common, MaxCount = 255,
                GUIName = 661168, GUIDescription = 661169, GUIType = "consumable", GUITextureRef = "GUI_MPImages.Cards.EquipRevive",
                PlayerVariableIds = [87],
                Pools =
                [
                    new(StorePools.EquipRandom) { PVIncrementBonus = 1, GUIName = 702720 },
                    new(StorePools.EquipRevive) { PVIncrementBonus = 4, GUIName = 702720 },
                    new(StorePools.BronzeConsumable),
                    new(StorePools.GoldConsumable) { PVIncrementBonus = 4, GUIName = 702720 },
                    new(StorePools.SilverConsumable) { PVIncrementBonus = 2, GUIName = 702720 },
                    new(StorePools.StarterRevive),
                ],
            },
            new()
            {
                UniqueName = "SFXGameMPContent.SFXPowerCustomActionMP_Consumable_Rocket", Kind = ReinforcementKind.InGameConsumable, Rarity = CardRarity.Common, MaxCount = 255,
                GUIName = 661166, GUIDescription = 661167, GUIType = "consumable", GUITextureRef = "GUI_MPImages.Cards.EquipRocket",
                PlayerVariableIds = [88],
                Pools =
                [
                    new(StorePools.EquipRandom) { PVIncrementBonus = 1, GUIName = 702719 },
                    new(StorePools.EquipRocket) { PVIncrementBonus = 4, GUIName = 702719 },
                    new(StorePools.BronzeConsumable),
                    new(StorePools.GoldConsumable) { PVIncrementBonus = 4, GUIName = 702719 },
                    new(StorePools.SilverConsumable) { PVIncrementBonus = 2, GUIName = 702719 },
                    new(StorePools.StarterExtra),
                ],
            },
            new()
            {
                UniqueName = "SFXGameMPContent.SFXPowerCustomActionMP_Consumable_Shield", Kind = ReinforcementKind.InGameConsumable, Rarity = CardRarity.Common, MaxCount = 255,
                GUIName = 661164, GUIDescription = 661165, GUIType = "consumable", GUITextureRef = "GUI_MPImages.Cards.EquipShield",
                PlayerVariableIds = [89],
                Pools =
                [
                    new(StorePools.EquipShield) { PVIncrementBonus = 4, GUIName = 702718 },
                    new(StorePools.BronzeConsumable),
                    new(StorePools.GoldConsumable) { PVIncrementBonus = 4, GUIName = 702718 },
                    new(StorePools.SilverConsumable) { PVIncrementBonus = 2, GUIName = 702718 },
                    new(StorePools.StarterExtra),
                ],
            },
        ];
    }
}
