using LegendaryExplorerCore.Gammtek.Extensions;
using LegendaryExplorerCore.Helpers;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Packages.CloningImportingAndRelinking;
using LegendaryExplorerCore.Unreal;
using LegendaryExplorerCore.Unreal.BinaryConverters;
using LegendaryExplorerCore.UnrealScript;
using LegendaryExplorerCore.UnrealScript.Compiling.Errors;

using ProjectMilan;

using ProjectMilan_ExtraContent.Reinforcements.Common;

using ProjectMilanCore;

namespace ProjectMilan_ExtraContent.Reinforcements.Kits
{
    /// <summary>
    /// Builds the Prothean Vanguard (aka Avatar of Tenacity).
    /// </summary>
    public sealed class VanguardProtheanKitBuildPipeline : KitBuildPipeline
    {
        private ExportEntry? _contentPackageExport;
        private ExportEntry? _archetypePackageExport;

        private string CharacterClassName => $"SFXCharacterClassMP_{Metadata.KitName}";
        private string PawnClassName => $"SFXPawn_PlayerMP_{Metadata.KitName}";

        public VanguardProtheanKitBuildPipeline()
        {
            Metadata = new KitMetadata
            {
                KitName = "VanguardProthean",
                KitClass = EKitClass.Vanguard,
                ClassNameRef = 90000200,
                ClassDescRef = 90000201,
                ClassPrimaryDescRef = 90000202,
                ClassSecondaryDescRef = 90000203,
            };
        }

        public override void Execute(IMEPackage package, PackageCache cache)
        {
            CurrentFilePackage = package;
            CurrentCache = cache;

            _contentPackageExport = CurrentFilePackage.CreatePackageExport($"SFXGameContent{MilanShared.REINFORCEMENTS_DLC_NAME}");
            _archetypePackageExport = CurrentFilePackage.CreatePackageExport($"BioChar_{MilanShared.REINFORCEMENTS_DLC_NAME}_Players");

            CreatePlayerPawnClass();
            CreateCharacterClass();
            CreateStuntActorArchetype();
            CreatePawnArchetype();

            // TODO: Post-fix a bunch of shit.

            CurrentFilePackage = null;
            CurrentCache = null;
        }

        private void CreatePlayerPawnClass()
        {
            string code = File.ReadAllText(Path.Combine(GetTemplateDirectory("Pawns"), PawnClassName + ".uc"));
            PoolingClassCompiler compiler = new(CurrentFilePackage!, CurrentCache!);

            compiler.AddSourcePackage(OpenPackage(@"CookedPCConsole/Kits/Asari_Vanguard_MP.pcc", ESourceExportOrigin.Milan, MEGame.LE3)!);

            MessageLog compilerOutput = compiler.Compile(PawnClassName, code, _contentPackageExport!, ["SFXPawn_PlayerMP_Vanguard"]);

            if (compilerOutput.HasErrors)
            {
                MilanLog.Error($"Failed to compile {PawnClassName}.");

                foreach (LogMessage error in compilerOutput.AllErrors)
                {
                    MilanLog.Warning($"  Compiler: {error.Message}");
                }

                Environment.Exit(1);
                return;
            }
        }

        private void CreateCharacterClass()
        {
            string code = File.ReadAllText(Path.Combine(GetTemplateDirectory("Characters"), CharacterClassName + ".uc"));
            PoolingClassCompiler compiler = new(CurrentFilePackage!, CurrentCache!);

            compiler.AddSourcePackage(OpenPackage(@"CookedPCConsole/Kits/AsariCommando_Adept_MP.pcc", ESourceExportOrigin.Milan, MEGame.LE3)!);
            compiler.AddSourcePackage(OpenPackage(@"CookedPCConsole/Kits/Asari_Sentinel_MP.pcc", ESourceExportOrigin.Milan, MEGame.LE3)!);
            compiler.AddSourcePackage(OpenPackage(@"CookedPCConsole/Kits/Asari_Vanguard_MP.pcc", ESourceExportOrigin.Milan, MEGame.LE3)!);
            compiler.AddSourcePackage(OpenPackage(@"CookedPCConsole/Kits/Collector_Adept_MP.pcc", ESourceExportOrigin.Milan, MEGame.LE3)!);
            compiler.AddSourcePackage(OpenPackage(@"CookedPCConsole/Kits/TurianFemale_Vanguard_MP.pcc", ESourceExportOrigin.Milan, MEGame.LE3)!);

            MessageLog compilerOutput = compiler.Compile(CharacterClassName, code, _contentPackageExport!, ["SFXCharacterClass_ContentMP"]);

            if (compilerOutput.HasErrors)
            {
                MilanLog.Error($"Failed to compile {CharacterClassName}.");

                foreach (LogMessage error in compilerOutput.AllErrors)
                {
                    MilanLog.Warning($"  Compiler: {error.Message}");
                }

                Environment.Exit(1);
                return;
            }
        }

        private void CreateStuntActorArchetype()
        {
            IMEPackage sourcePackage = OpenPackage(@"CookedPCConsole/BioH_Prothean_00.pcc", ESourceExportOrigin.LE3, MEGame.LE3)!;
            ExportEntry sourceArchetype = sourcePackage.FindExport(@"Char_Henchmen.Archetypes.Prothean.VariantA.ProtheanA_Conversation")!;

            RelinkerOptionsPackage relinkerOptions = new (CurrentCache!)
            {
                TargetGameDonorDB = MilanShared.LE3ObjectDB,
                DestinationCustomImportFileResolver = MilanShared.LE3PackageResolver,
            };

            EntryImporter.ImportAndRelinkEntries(
                EntryImporter.PortingOption.CloneAllDependencies,
                sourceEntry: sourceArchetype,
                destPcc: CurrentFilePackage,
                targetLinkEntry: _archetypePackageExport!,
                shouldRelink: true,
                rop: relinkerOptions,
                out IEntry uiWorldEntry);

            if (uiWorldEntry is ExportEntry uiWorldExport)
            {
                ExportEntry prevArchetypeExport = (uiWorldExport.Archetype as ExportEntry)!;

                uiWorldExport.ObjectName = new NameReference($"{Metadata.KitName}_UIWorld");
                uiWorldExport.WriteProperty(new NameProperty("MPLobbyPawn", "Tag"));

                foreach (ExportEntry child in uiWorldExport.GetChildren<ExportEntry>())
                    child.CondenseArchetypes(removeArchetypeLink: false);
                uiWorldExport.CondenseArchetypes(removeArchetypeLink: false);

                EntryPruner.TrashEntryAndDescendants(prevArchetypeExport);
            }

            MilanLog.Information($"CreateStuntActorArchetype - ported {sourceArchetype.InstancedFullPath} as {uiWorldEntry.InstancedFullPath}");
        }

        private void CreatePawnArchetype()
        {
            IMEPackage sourcePackage = OpenPackage(@"CookedPCConsole/BioH_Prothean_00.pcc", ESourceExportOrigin.LE3, MEGame.LE3)!;
            ExportEntry sourceArchetype = sourcePackage.FindExport(@"Char_Henchmen.Archetypes.Prothean.VariantA.ProtheanA_Combat")!;
            ExportEntry sourcePawnArchetype = sourcePackage.FindExport(@"SFXGameContent.Default__SFXPawn_Prothean")!;

            RelinkerOptionsPackage relinkerOptions = new (CurrentCache!)
            {
                TargetGameDonorDB = MilanShared.LE3ObjectDB,
                DestinationCustomImportFileResolver = MilanShared.LE3PackageResolver,
                PortExportsAsImportsWhenPossible = false,
            };

            ExportEntry pawnExport = CurrentFilePackage.CreateExport(Metadata.KitName, PawnClassName, _archetypePackageExport, indexed: false);
            pawnExport.AddToObjectReferencer();

            void portPropertyValue(Property sourceProperty)
            {
                var knownExports = new HashSet<IEntry>(CurrentFilePackage!.Exports);

                Relinker.RelinkPropertyCollection(
                    sourcePcc: sourcePackage,
                    destinationPcc: CurrentFilePackage,
                    props: [sourceProperty],
                    rop: relinkerOptions,
                    out _);

                foreach (ExportEntry clonedExport in CurrentFilePackage.Exports
                    .Where(e => !knownExports.Contains(e))
                    .Where(e => e.ClassName is not "Class" and not "Package"))
                {
                    clonedExport.idxLink = pawnExport.UIndex;
                }

                pawnExport.WriteProperty(sourceProperty);
            }

            void portProperty(ExportEntry sourceExport, string propertyName)
                => portPropertyValue(sourceExport.GetProperties().Single(p => p.Name == propertyName));

            {
                ExportEntry customizationInstance = CurrentFilePackage.CreateExport("SFXCustomizationInstance_PlayerMP", "SFXCustomizationInstance_PlayerMP", pawnExport);
                pawnExport.WriteProperty(new ObjectProperty(customizationInstance, "CustomizationMP"));

                pawnExport.WriteProperty(new StrProperty($"{_contentPackageExport!.ObjectName}.{CharacterClassName}", "PlayerClassName"));

                if (sourcePawnArchetype.GetProperties().Single(p => p.Name == "CombatVocVariants") is ArrayPropertyBase combatVocVariants
                    && combatVocVariants.Cast<Property>().Single() is ObjectProperty firstCombatVocVariant
                    && firstCombatVocVariant.Value > 0)
                {
                    ObjectProperty playerCombatVoc = new(firstCombatVocVariant.Value, "PlayerCombatVoc");
                    portPropertyValue(playerCombatVoc);
                    pawnExport.WriteProperty(new ObjectProperty(playerCombatVoc.Value, "GenericPlayerCombatVoc"));
                }

                ExportEntry playerClass = _contentPackageExport!.GetChildren<ExportEntry>().Single(e => e.ObjectName == CharacterClassName);
                pawnExport.WriteProperty(new ObjectProperty(playerClass, "PlayerClass"));

                ExportEntry uiWorldArchetype = _archetypePackageExport!.GetChildren<ExportEntry>().Single(e => e.ObjectName == $"{Metadata.KitName}_UIWorld");
                pawnExport.WriteProperty(new ObjectProperty(uiWorldArchetype, "UIWorldArchetype"));

                portProperty(sourceArchetype, "FootstepForceFeedback");

                List<IntProperty> guid = [new(0), new(0), new(0), new(0)];
                pawnExport.WriteProperty(new StructProperty("Guid", props: [.. guid], "MyGuid", isImmutable: true));

                portProperty(sourceArchetype, "HeadMesh");
                portProperty(sourceArchetype, "m_oHairMesh");
                portProperty(sourceArchetype, "m_oHeadGearMesh");
                portProperty(sourceArchetype, "LightEnvironment");
                portProperty(sourceArchetype, "Mesh");
                portProperty(sourceArchetype, "CylinderComponent");
                portProperty(sourceArchetype, "Modules");

                {
                    var modulesArrayProperty = pawnExport.GetProperty<ArrayProperty<ObjectProperty>>("Modules")!;

                    ExportEntry markerModule = CurrentFilePackage.CreateExport(
                        name: "SFXModule_MarkerObjective0",
                        className: "SFXModule_MarkerPlayer",
                        parent: pawnExport,
                        cache: CurrentCache);

                    ExportEntry markerModuleArchetype = CurrentFilePackage!
                        .Exports.Single(e => e.ObjectName == $"Default__{PawnClassName}")
                        .GetChildren<ExportEntry>().Single(e => e.ObjectName == "SFXModule_MarkerObjective0");

                    markerModule.Archetype = markerModuleArchetype;

                    modulesArrayProperty.Add(new ObjectProperty(markerModule));
                    pawnExport.WriteProperty(modulesArrayProperty);
                }

                pawnExport.WriteProperty(new NameProperty(PawnClassName, "Tag"));
                pawnExport.WriteProperty(new FloatProperty(0, "CreationTime"));

                portProperty(sourceArchetype, "CollisionComponent");
                portProperty(sourceArchetype, "WeaponAnimSpecs");
            }
        }
    }
}
