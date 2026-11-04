using LegendaryExplorerCore.Gammtek.Extensions;
using LegendaryExplorerCore.Helpers;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Packages.CloningImportingAndRelinking;
using LegendaryExplorerCore.Unreal;

using ProjectMilan;
using ProjectMilan_ExtraContent.Reinforcements.Common;
using ProjectMilanCore;

namespace ProjectMilan_ExtraContent.Reinforcements.Kits.Shared
{
    /// <summary>
    /// Builds a kit's player-pawn archetype from a single-player henchman archetype,
    /// a shipped multiplayer kit archetype and the kit's own compiled pawn class.
    /// 
    /// <para/>
    /// Preconditions, in order:
    /// <list type="bullet">
    /// <item>the kit package and its content/archetype package exports exist;</item>
    /// <item>the kit's pawn class has been compiled (its class default object templates are updated in place);</item>
    /// <item>the kit's lobby <c>_UIWorld</c> archetype has been created (it is referenced by the pawn).</item>
    /// </list>
    /// </summary>
    public sealed class PawnArchetypeBuilder
    {
        /// <summary>
        /// Properties ported from the single-player archetype that make up the player pawn's body.
        /// </summary>
        private static readonly string[] ArchetypeMeshProperties =
        [
            "HeadMesh",
            "m_oHairMesh",
            "m_oHeadGearMesh",
            "LightEnvironment",
            "Mesh",
        ];

        /// <summary>
        /// Archetype components mirrored onto the class default object templates so that the match
        /// spawn path looks the same as the archetype path. See <see cref="MirrorComponentsOntoClassDefaults"/>.
        /// </summary>
        private static readonly string[] DefaultComponentsMirroredToClassDefaults =
        [
            "Mesh",
            "HeadMesh",
            "m_oHairMesh",
            "m_oHeadGearMesh",
            "LightEnvironment",
            "CylinderComponent",
        ];

        private readonly IMEPackage _package;
        private readonly PackageCache _cache;
        private readonly ExportEntry _archetypePackageExport;
        private readonly RelinkerOptionsPackage _relinkerOptions;

        public PawnArchetypeBuilder(IMEPackage package, PackageCache cache, ExportEntry archetypePackageExport)
        {
            ArgumentNullException.ThrowIfNull(package);
            ArgumentNullException.ThrowIfNull(cache);
            ArgumentNullException.ThrowIfNull(archetypePackageExport);

            _package = package;
            _cache = cache;
            _archetypePackageExport = archetypePackageExport;

            _relinkerOptions = new RelinkerOptionsPackage(cache)
            {
                TargetGameDonorDB = MilanShared.LE3ObjectDB,
                DestinationCustomImportFileResolver = MilanShared.LE3PackageResolver,
                PortExportsAsImportsWhenPossible = false,
            };
        }

        /// <summary>
        /// Ports and assembles the archetype.
        /// </summary>
        /// <param name="recipe">Where the archetype is ported from and what it is called.</param>
        /// <param name="compiledPawnClass">The kit's compiled pawn class export.</param>
        /// <param name="uiWorldArchetype">The kit's lobby <c>_UIWorld</c> archetype export.</param>
        public PawnArchetypeBuildResult Build(
            PawnArchetypeRecipe recipe,
            ExportEntry compiledPawnClass,
            ExportEntry uiWorldArchetype)
        {
            ArgumentNullException.ThrowIfNull(recipe);
            ArgumentNullException.ThrowIfNull(compiledPawnClass);
            ArgumentNullException.ThrowIfNull(uiWorldArchetype);

            ExportEntry classDefaultTemplate = compiledPawnClass.GetDefaults()
                ?? _package.Exports.FirstOrDefault(e => e.ObjectName == $"Default__{recipe.PawnClassName}")
                ?? throw new InvalidOperationException($"Pawn class '{compiledPawnClass.InstancedFullPath}' has no class default object.");

            ExportEntry sourceArchetype = MilanLocator.Resolve(recipe.ArchetypeSource, MEGame.LE3, _cache);
            ExportEntry sourcePawnDefaults = MilanLocator.Resolve(recipe.PawnClassDefaultsSource, MEGame.LE3, _cache);
            ExportEntry donorArchetype = MilanLocator.Resolve(recipe.DonorPawnArchetype, MEGame.LE3, _cache);

            // Create the root pawn export.
            ExportEntry pawnExport = _package.CreateExport(recipe.KitName, recipe.PawnClassName, _archetypePackageExport, indexed: false);
            pawnExport.AddToObjectReferencer();

            // Preserve current export set to identify new exports.
            HashSet<IEntry> exportsBeforePorting = [.. _package.Exports];

            // Write some initial scaffolding.
            {
                ExportEntry customizationInstance = _package.CreateExport(
                    name: "CustomizationMP",
                    className: "SFXCustomizationInstance_PlayerMP",
                    parent: pawnExport,
                    cache: _cache);

                pawnExport.WriteProperty(new ObjectProperty(customizationInstance, "CustomizationMP"));
                pawnExport.WriteProperty(new StrProperty(recipe.PlayerClassObjectPath, "PlayerClassName"));

                if (sourcePawnDefaults.GetProperty<ObjectProperty>("PlayerCombatVoc") is ObjectProperty playerCombatVoc)
                {
                    PortPropertyValue(pawnExport, sourcePawnDefaults.FileRef, playerCombatVoc);
                    int pawnPlayerCombatVoc = pawnExport.GetProperty<ObjectProperty>("PlayerCombatVoc")!.Value;
                    pawnExport.WriteProperty(new ObjectProperty(pawnPlayerCombatVoc, "GenericPlayerCombatVoc"));
                }

                ExportEntry playerClassInstance = _package.CreateExport(
                    name: recipe.PlayerClassInstanceName,
                    className: recipe.PlayerClassObjectPath,
                    parent: pawnExport,
                    cache: _cache);

                pawnExport.WriteProperty(new ObjectProperty(playerClassInstance, "PlayerClass"));
                pawnExport.WriteProperty(new ObjectProperty(uiWorldArchetype, "UIWorldArchetype"));
            }

            foreach (string meshPropName in ArchetypeMeshProperties)
            {
                PortProperty(pawnExport, sourceArchetype, meshPropName);
            }

            ApplyMeshAnimGraph(pawnExport, donorArchetype);

            pawnExport.WriteProperty(new NameProperty(recipe.PawnClassName, "Tag"));
            pawnExport.WriteProperty(new StructProperty("Guid", props: [.. new List<IntProperty>([0, 0, 0, 0])], "MyGuid", isImmutable: true));
            pawnExport.WriteProperty(new FloatProperty(0, "CreationTime"));

            PortProperty(pawnExport, sourceArchetype, "FootstepForceFeedback");
            PortProperty(pawnExport, sourceArchetype, "CylinderComponent");
            PortProperty(pawnExport, donorArchetype, "Modules");
            RepairModuleArchetypes(pawnExport, classDefaultTemplate);
            PortProperty(pawnExport, sourceArchetype, "CollisionComponent");
            PortProperty(pawnExport, donorArchetype, "WeaponAnimSpecs");

            IReadOnlyList<ExportEntry> createdExports = MoveExportsUnderArchetype(pawnExport, exportsBeforePorting);
            MirrorComponentsOntoClassDefaults(pawnExport, classDefaultTemplate, recipe);

            // Append four zero bytes (probably some int? idk) to the export.
            pawnExport.Data = [.. pawnExport.Data, 0, 0, 0, 0];

            PawnArchetypeBuildResult buildResult = new(pawnExport, classDefaultTemplate, uiWorldArchetype, createdExports);
            PawnArchetypeBuildContext buildContext = new(_package, _cache, recipe, pawnExport, classDefaultTemplate, uiWorldArchetype, createdExports);

            recipe.PostBuild?.Invoke(buildContext);
            return buildResult;
        }

        private void ApplyMeshAnimGraph(ExportEntry pawnExport, ExportEntry donorArchetype)
        {
            ExportEntry bodyMeshComponent = (ExportEntry)pawnExport.GetProperty<ObjectProperty>("Mesh").ResolveToEntry(_package);
            ExportEntry donorMeshComponent = (ExportEntry)donorArchetype.GetProperty<ObjectProperty>("Mesh").ResolveToEntry(donorArchetype.FileRef);

            foreach (string propName in new[] { "AnimTreeTemplate", "AnimSets" })
            {
                Property donorProperty = donorMeshComponent.GetProperties().Single(p => p.Name == propName);

                Relinker.RelinkPropertyCollection(
                    sourcePcc: donorArchetype.FileRef,
                    destinationPcc: _package,
                    props: [donorProperty],
                    rop: _relinkerOptions,
                    out _);

                bodyMeshComponent.WriteProperty(donorProperty);
            }
        }

        /// <summary>
        /// Ported module instances still point at the donor kit's archetypes,
        /// so re-point them at the kit's own class default templates.
        /// </summary>
        private void RepairModuleArchetypes(ExportEntry pawnExport, ExportEntry classDefaultTemplate)
        {
            foreach (ObjectProperty moduleReference in pawnExport.GetProperty<ArrayProperty<ObjectProperty>>("Modules")!)
            {
                if (moduleReference.ResolveToEntry(_package) is ExportEntry module
                    && module.Archetype is not null
                    && module.Archetype.FileRef == _package)
                {
                    module.Archetype = classDefaultTemplate.GetChildren<ExportEntry>()
                        .FirstOrDefault(e => e.ObjectName == module.ObjectName);
                }
            }
        }

        private List<ExportEntry> MoveExportsUnderArchetype(ExportEntry pawnExport, HashSet<IEntry> initialExports)
        {
            List<ExportEntry> freshExports = [.. _package.Exports.Where(e => !initialExports.Contains(e))];
            HashSet<IEntry> freshExportsSet = [.. freshExports];

            static bool ExportShouldMove(ExportEntry e) =>
                e.ClassName is not ("Class" or "Package" or "ScriptStruct" or "State" or "Function")
                && !e.ClassName.EndsWith("Property", StringComparison.OrdinalIgnoreCase)
                && !e.ObjectName.ToString().StartsWith("Default__", StringComparison.OrdinalIgnoreCase);

            foreach (ExportEntry export in freshExports
                .Where(ExportShouldMove)
                .Where(e => e.Parent is null || !freshExportsSet.Contains(e.Parent))
                .Where(e => e.Parent != pawnExport))
            {
                export.idxLink = pawnExport.UIndex;
            }

            return freshExports;
        }

        /// <summary>
        /// Mirrors the archetype components onto class default templates,
        /// with the parent/light references pointed at the template's own components.
        /// </summary>
        private void MirrorComponentsOntoClassDefaults(
            ExportEntry pawnExport,
            ExportEntry classDefaultTemplate,
            PawnArchetypeRecipe recipe)
        {
            ExportEntry? templateMeshComponent = classDefaultTemplate.GetChildren<ExportEntry>().FirstOrDefault(c => c.ObjectName == "BioPawnSkeletalMeshComponent");
            ExportEntry? templateLightEnvironment = classDefaultTemplate.GetChildren<ExportEntry>().FirstOrDefault(c => c.ObjectName == "BioLightEnvComponent0");

            IReadOnlyList<string> componentProperties = recipe.ComponentsMirroredToClassDefaults ?? DefaultComponentsMirroredToClassDefaults;
            foreach (string componentProperty in componentProperties)
            {
                if (pawnExport.GetProperty<ObjectProperty>(componentProperty)?.ResolveToEntry(_package) is ExportEntry archetypeComponent)
                {
                    ExportEntry? templateComponent = classDefaultTemplate.GetChildren<ExportEntry>()
                        .FirstOrDefault(c => c.ObjectName == archetypeComponent.ObjectName);

                    if (templateComponent is null)
                    {
                        continue;
                    }

                    PropertyCollection templateProps = archetypeComponent.GetProperties();

                    if (templateMeshComponent is not null && templateComponent != templateMeshComponent)
                    {
                        templateProps.AddOrReplaceProp(new ObjectProperty(templateMeshComponent, "ParentAnimComponent"));
                        templateProps.AddOrReplaceProp(new ObjectProperty(templateMeshComponent, "ShadowParent"));
                    }

                    if (templateLightEnvironment is not null)
                    {
                        templateProps.AddOrReplaceProp(new ObjectProperty(templateLightEnvironment, "LightEnvironment"));
                    }

                    templateComponent.WriteProperties(templateProps);
                }
            }
        }

        private void PortPropertyValue(ExportEntry destination, IMEPackage sourcePackage, Property sourceProperty)
        {
            Relinker.RelinkPropertyCollection(
                sourcePcc: sourcePackage,
                destinationPcc: _package,
                props: [sourceProperty],
                rop: _relinkerOptions,
                out _);

            destination.WriteProperty(sourceProperty);
        }

        private void PortProperty(ExportEntry destination, ExportEntry sourceExport, string sourcePropertyName)
        {
            Property sourceProperty = sourceExport.GetProperties().FirstOrDefault(p => p.Name == sourcePropertyName)
                ?? throw new InvalidOperationException($"Property '{sourcePropertyName}' was not found on '{sourceExport.InstancedFullPath}'.");

            PortPropertyValue(destination, sourceExport.FileRef, sourceProperty);
        }
    }
}
