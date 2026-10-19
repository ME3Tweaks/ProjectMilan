using LegendaryExplorerCore.Packages;
using ProjectMilan_ExtraContent.Reinforcements.Common;
using ProjectMilanCore;

namespace ProjectMilan_ExtraContent.Reinforcements.Kits
{
    public enum EKitClass
    {
        Adept,
        Soldier,
        Engineer,
        Sentinel,
        Infiltrator,
        Vanguard,
    }

    public enum EShieldsKind
    {
        Shields,
        Barrier,
    }

    public record struct KitBloodColor(byte R, byte G, byte B, byte A);

    public record KitBuildParams
    {
        public required string KitName { get; set; }
        public required EKitClass KitClass { get; set; }
        public required int ClassNameRef { get; set; }
        public required int ClassDescRef { get; set; }
        public required int ClassPrimaryDescRef { get; set; }
        public required int ClassSecondaryDescRef { get; set; }
        public required KitBloodColor BloodColor { get; set; }
        public required SourceExportPath[] PowerClasses { get; set; }
        public required SourceExportPath[] DefaultWeapons { get; set; }
        public required SourceExportPath CustomActionsSource { get; set; }
        public required Dictionary<int, SourceExportPath?> CustomActionOverrides { get; set; }
        public required int MaxHealth { get; set; }
        public required int MaxShields { get; set; }
        /// <summary>
        /// Whether this kit uses shields / barriers.
        /// </summary>
        public required EShieldsKind ShieldsKind { get; set; }
        /// <summary>
        /// The <c>SFXPawn</c> source to use for <c>BioChar_(DLC_NAME)Players.(KIT_NAME)</c> archetype pawn.
        /// </summary>
        public required SourceExportPath SFXPawnArchetype { get; set; }
        /// <summary>
        /// The <c>SFXStuntActor</c> source to use for <c>BioChar_(DLC_NAME)Players.(KIT_NAME)_UIWorld</c> stunt actor.
        /// </summary>
        public required SourceExportPath SFXStuntActorArchetype { get; set; }
    }

    internal record BuildContext
    {
        public required IMEPackage Package { get; set; }
        public required PackageCache Cache { get; set; }
        public ExportEntry? ContentPackageExport { get; set; } = null;
        public ExportEntry? ArchetypePackageExport { get; set; } = null;
    }

    public static class KitBuild
    {
        public static void WithLE3Base(in KitBuildParams @params, PackageCache cache)
        {
            var outPath = Path.Combine(Program.Settings.OutputModPathREINFORCEMENTS, @"CookedPCConsole");
            Directory.CreateDirectory(outPath);

            var outPackagePath = Path.Combine(outPath, @params.KitName + ".pcc");
            var outPackage = MEPackageHandler.CreateAndOpenPackage(outPackagePath, MEGame.LE3);

            outPackage.LECLTagData.ImportHintFiles.Add(MilanShared.MP_STARTUP_FILENAME);
            outPackage.LECLTagData.IsPostLoadFile = false;

            BuildKitPackage(@params, new BuildContext { Package = outPackage, Cache = cache });

            outPackage.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
        }

        internal static void BuildKitPackage(in KitBuildParams @params, in BuildContext context)
        {
            context.ContentPackageExport = context.Package.CreatePackageExport($"SFXGameContent{MilanShared.REINFORCEMENTS_DLC_NAME}");
            context.ArchetypePackageExport = context.Package.CreatePackageExport($"BioChar_{MilanShared.REINFORCEMENTS_DLC_NAME}_Players");

            RelinkBasePlayerPawnClass(@params, context);
            CreateEmptyPlayerPawnClass(@params, context);
            CreateCharacterClass(@params, context);
            SetupPlayerPawnClass(@params, context);
            RelinkAndCompressStuntActorArchetype(@params, context);
            RelinkAndCompressPawnArchetype(@params, context);

            // TODO: ...
        }

        internal static void RelinkBasePlayerPawnClass(in KitBuildParams @params, in BuildContext context)
        {
            // 1.   Relink base class into the package.
            //      The name is SFXPawn_PlayerMP_<KitClassName>. (e.g. Adept/Vanguard/etc)
        }

        internal static void CreateEmptyPlayerPawnClass(in KitBuildParams @params, in BuildContext context)
        {
            // 2.   Create player pawn class (with defaults).
            //      The name is SFXPawn_PlayerMP_<KitName>.
            //      Located under ContentPackageExport.
            //      It must derive from the base class (SFXPawn_PlayerMP_<KitClassName>).
            //      It must declare "config(Game)".
            //      No function overloads necessary for now.
        }

        internal static void CreateCharacterClass(in KitBuildParams @params, in BuildContext context)
        {
            // 3.   Create character class.
            //      The name is SFXCharacterClassMP_<KitName>.
            //      It must derive from SFXCharacterClass_ContentMP (imported).
            //      It must declare "config(Game)".
            //      No function overloads necessary for now.

            // 3.1. Relink the five required PowerCustomAction classes.
            //      They must end up as exports.

            // 3.2. Relink the required weapons (as exports).

            // 3.3. Construct the SFXLoadoutData instance 'MyLoadout0' under Default__SFXCharacterClassMP_<KitName>.
            //      Populate it from weapons and shields/barrier configuration.

            // 3.4. Set simple fields.
            //      className => StrProperty(<KitClassName>)
            //      MappedPowers => ArrayProperty(NameProperty) [empty]
            //      SquadScreenPowerOrder => ArrayProperty(ObjectProperty) [using relinked powers, based on kit params order]
            //      StartingPowerRanks => ArrayProperty(PowerStartingRank) [reference to first power in kit params order, rank 1]
            //      AutoLevelUpInfo => ArrayProperty(StructProperty(PowerAutoLevelUp)) [empty, for now!]
            //      Loadout => ObjectProperty(SFXLoadoutData) [reference to the loadout we created]
            //      srClassName/srClassDesc/srClassPrimaryDesc/srClassSecondaryDesc => IntProperty() [from kit params]
            //      BloodColor => Immutable StructProperty(Color) [from kit params]
            //      RichPresenceContextStringIndex => IntProperty() [always 3, for now!]
            //      ClassType => EnumProperty(ECharacterClass) [based on <KitClassName>]

            // 3.5. Define PowerCustomActionClasses => ArrayProperty(ObjectProperty).
            //      First fill this array with nulls, matching the size of PowerCustomActionClasses in kit params' CustomActionsSource.
            //      Using KitPowerSlots lookup, assign all five powers to their slots in this array (they must all be exports by now).
            //      Statically assign Consumable_ Rocket/Revive/Shield/Ammo and ConsumableAmmoPower to slots 66-70 (as imports).

            // 3.6. Define CustomActionClasses => ArrayProperty(ObjectProperty).
            //      Clone the entire array from kit params' CustomActionsSource (source exports should stay exports).
            //      Iterate kit params' CustomActionOverrides and replace corresponding slots with nulls or exports.
        }

        internal static void SetupPlayerPawnClass(in KitBuildParams @params, in BuildContext context)
        {
            // 4.   Populate the default object of the class created in step 2.
            //      Anything not written here stays inherited from SFXPawn_PlayerMP_<KitClassName> (step 1) and
            //      SFXPawn_PlayerMP (BIOP_MP_COMMON), which is where most of Milan's pawn behaviour comes from.
            //
            // 4.1. Modules => ArrayProperty(ObjectProperty).
            //      Create one subobject per module under the default object, archetyped to the parent default's
            //      module of the same name (e.g. Archetype = Default__SFXPawn_PlayerMP_<KitClassName>.DmgMod1),
            //      then point the array at the new subobjects.
            //      Shipped set: GEMod0, RadarModule, AimAssistMod, GestMod01, ConvoMod01, LookAtMod01, AudioModule,
            //      TimelineMod0, Locomotion0, DmgMod1, SFXModule_MarkerObjective0, plus BattleDamage0 on the kits
            //      that carry it (11 or 12 entries; never fewer than 11).
            //      Do not copy the source pawn's array wholesale: SP henchmen use SFXModule_DamageParty and can hold
            //      duplicate module names (ProtheanA_Combat has two RadarMod1), which the MP pawn does not expect.
            //
            // 4.2. Components => ArrayProperty(ObjectProperty), 7 entries: CollisionCylinder,
            //      BioLightEnvComponent0, BioPawnSkeletalMeshComponent, HeadMesh0, HairMesh0, GearMesh0, plus the
            //      CollisionComponent / CylinderComponent aliases on the default object. Same pattern as 4.1.
            //
            // 4.3. DmgMod1.MaxHealth => StructProperty(ScaledFloat) { X = Y = @params.MaxHealth }.
            //      This is the only place kit health is stored - set it on the module subobject, not on the
            //      archetype (shipped kits leave the archetype's DmgMod1 without properties).
            //
            // 4.4. Movement / storm tuning: copy the parent default's values rather than hardcoding, then leave them.
            //      Shipped values, for reference: StormSpeed 800, StormSpeedScale 1, StormSpeedScaleTime 3,
            //      StormStartSpeed 0.5, CombatWalkSpeed 250, CombatGroundSpeed 300, CoverGroundSpeed 300,
            //      CoverCrouchGroundSpeed 300, AccelRate 800, bCanRoll false, bCanBeStopped false,
            //      bCanSwatTurn false.
            //
            // 4.5. No PostBeginPlay overload is required. The shipped default already carries StormSpeed = 800, so
            //      the "Super; StormSpeed = 800" function several kits declare is redundant. If a kit ever needs a
            //      different storm speed, set StormSpeed on this default object instead of compiling a function;
            //      an override would have to call Super(SFXPawn_PlayerMP).PostBeginPlay() and would cost a full
            //      CompileClass pass for no behaviour we cannot get from a default property.
            //
            // 4.6. Leave inherited: CustomizationMP (points at an SFXCustomizationInstance_PlayerMP subobject on the
            //      parent default), PowerManager, CoverForceFeedback, FootstepForceFeedback and
            //      CustomActionClasses. Milan only overrides these at class-default level in a minority of kits, and
            //      the kit's real action set lives on the character class (3.6).
            //      Open question: confirm whether CustomizationMP must exist locally for the lobby to dress the kit.
        }

        internal static void RelinkAndCompressPawnArchetype(KitBuildParams @params, BuildContext context)
        {
            // 5.   Create the kit's pawn archetype: BioChar_<DLC_NAME>_Players.<KitName>.
            //      Milan splits this role across a spawnable archetype (BioChar_*) and an appearance archetype
            //      (BIOG_*_MP_Appr); we emit one compressed export that carries both, so nothing has to reference a
            //      second object. Target shape is otherwise identical to a shipped kit's spawnable archetype.
            //
            // 5.1. Clone the source archetype (@params.SFXPawnArchetype - for an LE3 henchman this is e.g.
            //      char_henchmen.Archetypes.Prothean.VariantA.ProtheanA_Combat, class SFXPawn_Prothean) into our
            //      package with its subobjects, using EntryImporter.ImportAndRelinkEntries(CloneAllDependencies, ...)
            //      so Mesh/HeadMesh/Modules/etc. point at copies inside our package instead of BioH_<...>_00.pcc.
            //
            // 5.2. Compress the cloned chain: the source's own Archetype is the SP appearance master
            //      (e.g. BIOG_PTY_PRO_Appr_L.Prothean_ARC_MTR_Combat), which is where MyGuid/CreationTime live.
            //      Because the clone is now in our package, ExportEntry.CondenseArchetypes() folds that master's
            //      properties into the clone and severs the link - object references survive because they are local.
            //      This is the step that replaces Milan's separate appearance archetype.
            //
            // 5.3. Re-parent to our pawn class: Archetype = Default__SFXPawn_PlayerMP_<KitName>. The class default
            //      stays the template (4.x), this export carries only the per-kit values.
            //
            // 5.4. Replace the module/component wiring with ours: point Modules/Components at the subobjects created
            //      in 4.1/4.2 (or re-archetype the cloned ones to those), so the pawn runs the MP module set rather
            //      than the SP one, and so the condensation in 5.2 does not leave SP modules in place.
            //
            // 5.5. Add the properties Milan keeps on the appearance archetype, since we no longer have one:
            //      PlayerClass       => ObjectProperty, a new SFXCharacterClassMP_<KitName> instance created under
            //                           this export (name SFXCharacterClassMP_<KitName>_0, no properties of its own).
            //      PlayerClassName   => StrProperty "SFXGameContent<DLC_NAME>.SFXCharacterClassMP_<KitName>".
            //      UIWorldArchetype  => ObjectProperty, the stunt actor built in step 6 (which now runs first).
            //      Tag               => NameProperty <KitName> (Milan uses the class name on the appearance object).
            //      bIsFemale         => copy from the source when present (it is not serialized on the sampled SP
            //                           henchmen, so usually absent).
            //      PlayerCombatVoc / GenericPlayerCombatVoc => copy from @params.SFXPawnArchetype when it carries
            //                           them. Do not borrow them from another kit: if the pawn source has none, leave
            //                           the properties unset and let them stay inherited. SP's ExplorationVoc /
            //                           StealthVoc are not on our target class and are dropped in 5.6.
            //      MyGuid / CreationTime => arrive with the condensation in 5.2; generate a fresh Guid if the source
            //                           chain has none.
            //
            // 5.6. Filter everything written through the target class schema (property exists on
            //      SFXPawn_PlayerMP_<KitName>) so an SP source cannot inject properties we do not support:
            //      drop ArmorBonuses, ExplorationVoc, StealthVoc, ControllerClass, BloodColor (it comes from
            //      @params.BloodColor at character-class level) and any location/level-instance leftovers.
            //
            // 5.7. Keep WeaponAnimSpecs and FootstepForceFeedback from the source: both exist on SP spawnable
            //      archetypes (they are part of what makes a henchman's weapons animate) and on MP spawnables.
        }

        internal static void RelinkAndCompressStuntActorArchetype(KitBuildParams @params, BuildContext context)
        {
            // 6.   Create the lobby stunt actor: BioChar_<DLC_NAME>_Players.<KitName>_UIWorld, class SFXStuntActor.
            //      Milan splits this role too (stunt master under BIOG_*_MP_Appr, instance under BioChar_*); we emit
            //      one compressed export, referenced by the pawn archetype's UIWorldArchetype (5.5).
            //
            // 6.1. Clone @params.SFXStuntActorArchetype (for an LE3 henchman this is the matching
            //      char_henchmen...<Name>A_Conversation) with its subobjects:
            //      5 mesh/component children (BodySMC, HeadSMC, HairSMC, GearSMC, BioLightEnv0, CollisionCylinder)
            //      and 6 modules (GestMod01, ConvoMod01, LookAtMod01, WrinkleModule, AudioModule,
            //      SFXSimpleUseModule_0).
            //
            // 6.2. Compress the cloned chain the same way as 5.2 (CondenseArchetypes once the clone is local), then
            //      re-parent to Default__SFXStuntActor so the export is standalone.
            //
            // 6.3. Copy the seven properties a shipped UIWorld carries, rebound to the clones:
            //      BodyMesh, HeadMesh, HairMesh, HeadGearMesh, LightEnvironment, Modules, CollisionComponent.
            //
            // 6.4. SP sources are already the right shape - ProtheanA_Conversation has exactly those seven
            //      properties - so this is a straight clone + condense. If a source carries extra properties, filter
            //      through the SFXStuntActor schema the same way as 5.6.
            //
            // 6.5. Nothing to wire from here: the pawn archetype is built after this step and sets its
            //      UIWorldArchetype to this export in 5.5.
        }
    }
}
