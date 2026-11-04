using ProjectMilan_ExtraContent.Reinforcements.Common;

namespace ProjectMilan_ExtraContent.Reinforcements.Kits.Shared
{
    /// <summary>
    /// The source assets Prothean kits' player pawns are assembled from.
    /// <para/>
    /// Prothean kits share Javik's body, which means the single-player source archetype,
    /// the pawn class defaults and the shipped kit used as the structural reference are the same.
    /// </summary>
    internal static class ProtheanPawnArchetypeRecipe
    {
        /// <summary>
        /// Single-player henchman archetype.
        /// </summary>
        private static readonly SourceExportPath ProtheanHenchmanArchetype = new()
        {
            Package = @"CookedPCConsole/BioH_Prothean_00.pcc",
            Export = @"Char_Henchmen.Archetypes.Prothean.VariantA.ProtheanA_Combat",
            Origin = ESourceExportOrigin.LE3,
        };

        /// <summary>
        /// Single-player pawn <c>ClassDefaultObject</c>.
        /// </summary>
        private static readonly SourceExportPath ProtheanPawnDefaults = new()
        {
            Package = @"CookedPCConsole/BioH_Prothean_00.pcc",
            Export = @"SFXGameContent.Default__SFXPawn_Prothean",
            Origin = ESourceExportOrigin.LE3,
        };

        /// <summary>
        /// Shipped multiplayer kit used as the structural reference for multiplayer stuff.
        /// The "stuff" includes modules, animation graph and weapon animation specs.
        /// </summary>
        private static readonly SourceExportPath ShippedDonorPawnArchetype = new()
        {
            Package = @"CookedPCConsole/Kits/Asari_Vanguard_MP.pcc",
            Export = @"BioChar_MPPlayers.Archetypes.Vanguard.Asari_Vanguard2",
            Origin = ESourceExportOrigin.Milan,
        };

        public static PawnArchetypeRecipe Create(
            string kitName,
            string pawnClassName,
            string playerClassObjectPath,
            string playerClassInstanceName) => new()
            {
                KitName = kitName,
                PawnClassName = pawnClassName,
                PlayerClassObjectPath = playerClassObjectPath,
                PlayerClassInstanceName = playerClassInstanceName,
                ArchetypeSource = ProtheanHenchmanArchetype,
                PawnClassDefaultsSource = ProtheanPawnDefaults,
                DonorPawnArchetype = ShippedDonorPawnArchetype,
            };
    }
}
