using LegendaryExplorerCore.Packages;

using ProjectMilan_ExtraContent.Reinforcements.Common;

namespace ProjectMilan_ExtraContent.Reinforcements.Kits.Shared
{
    /// <summary>
    /// Things which <see cref="PawnArchetypeBuilder"/> needs to build a kit's player pawn archetype.
    /// </summary>
    public sealed record PawnArchetypeRecipe
    {
        /// <summary>
        /// Internal name of the playable character.
        /// Used as the archetype export's object name.
        /// </summary>
        public required string KitName { get; init; }

        /// <summary>
        /// Class of the archetype export.
        /// It must already have been compiled before building the archetype!
        /// </summary>
        public required string PawnClassName { get; init; }

        /// <summary>
        /// Full object path of the kit's character class,
        /// written to <c>PlayerClassName</c> and used for the player class instance
        /// (e.g. <c>SFXGameContentDLC_MOD_ProjectMilan.SFXCharacterClassMP_VanguardProthean</c>).
        /// </summary>
        public required string PlayerClassObjectPath { get; init; }

        /// <summary>
        /// Object name of the player class instance export under the archetype.
        /// </summary>
        public required string PlayerClassInstanceName { get; init; }

        /// <summary>
        /// Single-player henchman archetype whose body, collision and feedback the pawn is ported from.
        /// </summary>
        public required SourceExportPath ArchetypeSource { get; init; }

        /// <summary>
        /// Single-player pawn CDO the <c>PlayerCombatVoc</c> reference is taken from.
        /// </summary>
        public required SourceExportPath PawnClassDefaultsSource { get; init; }

        /// <summary>
        /// Shipped multiplayer kit archetype used as the structural reference
        /// for multiplayer mechanics (modules, animation graph and weapon animation specs).
        /// </summary>
        public required SourceExportPath DonorPawnArchetype { get; init; }

        /// <summary>
        /// Optional override for the components copied from the archetype
        /// onto the pawn class default object templates.
        /// <para/>
        /// Defaults to <c>Mesh, HeadMesh, m_oHairMesh, m_oHeadGearMesh, LightEnvironment, CylinderComponent</c>.
        /// </summary>
        public IReadOnlyList<string>? ComponentsMirroredToClassDefaults { get; init; }

        /// <summary>
        /// Optional kit-specific corrections, to be run after the archetype
        /// has been fully assembled but before <see cref="PawnArchetypeBuilder.Build"/> returns.
        /// </summary>
        public Action<PawnArchetypeBuildContext>? PostBuild { get; init; }
    }

    /// <summary>
    /// Parameters for the <see cref="PawnArchetypeRecipe.PostBuild"/> callback.
    /// </summary>
    public sealed record PawnArchetypeBuildContext(
        IMEPackage Package,
        PackageCache Cache,
        PawnArchetypeRecipe Recipe,
        ExportEntry Archetype,
        ExportEntry ClassDefaultTemplate,
        ExportEntry UiWorldArchetype,
        IReadOnlyList<ExportEntry> CreatedExports);

    /// <summary>
    /// Result of <see cref="PawnArchetypeBuilder.Build"/>.
    /// </summary>
    /// <param name="Archetype">Player-pawn archetype export.</param>
    /// <param name="ClassDefaultTemplate">Pawn class default object whose component templates were updated to mirror the archetype.</param>
    /// <param name="UiWorldArchetype">The kit's lobby <c>_UIWorld</c> archetype the pawn points at.</param>
    /// <param name="CreatedExports">
    /// Every export that was created while building the archetype, including the archetype's
    /// dependencies. Useful for kit-specific post-build corrections.
    /// </param>
    public sealed record PawnArchetypeBuildResult(
        ExportEntry Archetype,
        ExportEntry ClassDefaultTemplate,
        ExportEntry UiWorldArchetype,
        IReadOnlyList<ExportEntry> CreatedExports);
}
