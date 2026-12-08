using LegendaryExplorerCore.Gammtek.Extensions;
using LegendaryExplorerCore.GameFilesystem;
using LegendaryExplorerCore.Helpers;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Packages.CloningImportingAndRelinking;
using LegendaryExplorerCore.Unreal;
using LegendaryExplorerCore.Textures;
using LegendaryExplorerCore.Unreal.BinaryConverters;
using LegendaryExplorerCore.Unreal.Classes;
using LegendaryExplorerCore.UnrealScript;
using LegendaryExplorerCore.UnrealScript.Compiling.Errors;

using ProjectMilan;
using ProjectMilan_ExtraContent.Reinforcements.Common;

using ProjectMilanCore;
using ProjectMilanCore.Config;
using ProjectMilan_ExtraContent.Reinforcements.Kits.Shared;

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

        private IEnumerable<IMEPackage> GetDonorPackages()
        {
            yield return OpenPackage(@"CookedPCConsole/Kits/AsariCommando_Adept_MP.pcc", ESourceExportOrigin.Milan, MEGame.LE3)!;
            yield return OpenPackage(@"CookedPCConsole/Kits/Asari_Sentinel_MP.pcc", ESourceExportOrigin.Milan, MEGame.LE3)!;
            yield return OpenPackage(@"CookedPCConsole/Kits/Asari_Vanguard_MP.pcc", ESourceExportOrigin.Milan, MEGame.LE3)!;
            yield return OpenPackage(@"CookedPCConsole/Kits/Collector_Adept_MP.pcc", ESourceExportOrigin.Milan, MEGame.LE3)!;
            yield return OpenPackage(@"CookedPCConsole/Kits/TurianFemale_Vanguard_MP.pcc", ESourceExportOrigin.Milan, MEGame.LE3)!;
        }

        protected override void ExecuteKit()
        {
            if (CurrentFilePackage is null)
            {
                throw new InvalidOperationException("CurrentFilePackage not set");
            }

            _contentPackageExport = CurrentFilePackage.CreatePackageExport($"SFXGameContent{MilanShared.REINFORCEMENTS_DLC_NAME}");
            _archetypePackageExport = CurrentFilePackage.CreatePackageExport($"BioChar_{MilanShared.REINFORCEMENTS_DLC_NAME}_Players");

            ExportEntry pawnClass = CreatePlayerPawnClass();
            ExportEntry characterClass = CreateCharacterClass();
            ExportEntry uiWorldArchetype = CreateStuntActorArchetype();
            CreatePawnArchetype(uiWorldArchetype, pawnClass);
            CreateBackpackSocket();

            ClonedClassRepair.AlignClonedClassVirtualFunctionTables(CurrentFilePackage, GetDonorPackages());

            TextureUtils.NormalizePortedTextures(CurrentFilePackage);
            AnimSetUtils.DeduplicateAnimSetData(CurrentFilePackage);
            AnimSetUtils.MakeAnimSetNamesUnique(CurrentFilePackage, Metadata.KitName);

            DynamicLoadMappingRegistration.RegisterDynamicLoadMapping(
                objectPath: $"{_archetypePackageExport.ObjectName}.{Metadata.KitName}",
                seekFreePackageName: Metadata.KitName,
                replicate: true);
            ReinforcementsShared.RegisterUniqueID(Metadata.KitName);

            DeduplicateInstancedFullPaths();
        }

        private ExportEntry CreatePlayerPawnClass()
        {
            string code = File.ReadAllText(Path.Combine(GetTemplateDirectory("Pawns"), PawnClassName + ".uc"));

            PoolingClassCompiler compiler = new(CurrentFilePackage!, CurrentCache!, GetDonorPackages());
            var output = compiler.Compile(PawnClassName, code, _contentPackageExport!, ["SFXPawn_PlayerMP_Vanguard"]);

            if (output.HasErrors)
            {
                MilanLog.Error($"Failed to compile {PawnClassName}.");
                foreach (LogMessage error in output.AllErrors)
                {
                    MilanLog.Warning($"  Compiler: {error.Message}");
                }
                Environment.Exit(1);
            }

            return CurrentFilePackage!.Exports.FirstOrDefault(e => e.ObjectName == PawnClassName && e.IsClass)
                ?? throw new InvalidOperationException($"Compiled pawn class {PawnClassName} was not found in the package.");
        }

        private ExportEntry CreateCharacterClass()
        {
            string code = File.ReadAllText(Path.Combine(GetTemplateDirectory("Characters"), CharacterClassName + ".uc"));

            PoolingClassCompiler compiler = new(CurrentFilePackage!, CurrentCache!, GetDonorPackages());
            var output = compiler.Compile(CharacterClassName, code, _contentPackageExport!, ["SFXCharacterClass_ContentMP"]);

            if (output.HasErrors)
            {
                MilanLog.Error($"Failed to compile {CharacterClassName}.");
                foreach (LogMessage error in output.AllErrors)
                {
                    MilanLog.Warning($"  Compiler: {error.Message}");
                }
                Environment.Exit(1);
            }

            return CurrentFilePackage!.Exports.FirstOrDefault(e => e.ObjectName == CharacterClassName && e.IsClass)
                ?? throw new InvalidOperationException($"Compiled character class {CharacterClassName} was not found in the package.");
        }

        private ExportEntry CreateStuntActorArchetype()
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

            if (uiWorldEntry is not ExportEntry uiWorldExport)
            {
                throw new InvalidOperationException( $"CreateStuntActorArchetype - " +
                    $"ported entry '{uiWorldEntry.InstancedFullPath}' is not an export.");
            }

            ExportEntry prevArchetypeExport = (uiWorldExport.Archetype as ExportEntry)!;

            uiWorldExport.ObjectName = new NameReference($"{Metadata.KitName}_UIWorld");
            uiWorldExport.WriteProperty(new NameProperty("MPLobbyPawn", "Tag"));

            foreach (ExportEntry child in uiWorldExport.GetChildren<ExportEntry>())
            {
                child.CondenseArchetypes(removeArchetypeLink: false);
            }

            uiWorldExport.CondenseArchetypes(removeArchetypeLink: false);

            EntryPruner.TrashEntryAndDescendants(prevArchetypeExport);

            MilanLog.Information($"CreateStuntActorArchetype - " +
                $"ported {sourceArchetype.InstancedFullPath} " +
                $"as {uiWorldExport.InstancedFullPath}");

            return uiWorldExport;
        }

        private void CreatePawnArchetype(ExportEntry uiWorldArchetype, ExportEntry pawnClass)
        {
            PawnArchetypeRecipe recipe = ProtheanPawnArchetypeRecipe.Create(
                kitName: Metadata.KitName,
                pawnClassName: PawnClassName,
                playerClassObjectPath: $"{_contentPackageExport!.ObjectName}.{CharacterClassName}",
                playerClassInstanceName: $"{CharacterClassName}_0");

            PawnArchetypeBuilder builder = new(CurrentFilePackage!, CurrentCache!, _archetypePackageExport!);
            builder.Build(recipe, pawnClass, uiWorldArchetype);
        }

        private void CreateBackpackSocket()
        {
            ExportEntry meshExport = CurrentFilePackage!.FindExport("BIOG_PRN_ARM_LGT_R.LGTa.PRN_ARM_LGTa_MDL", className: "SkeletalMesh");
            ExportEntry socketExport = CurrentFilePackage.CreateExport("SkeletalMeshSocket", className: "SkeletalMeshSocket", meshExport, indexed: true);

            var props = socketExport.GetProperties();
            {
                props.Add(new StructProperty(
                    structType: "Vector",
                    props: [
                        new FloatProperty(-7.5931f, "X"),
                        new FloatProperty(15.29f, "Y"),
                        new FloatProperty(-27.086f, "Z")
                    ],
                    name: "RelativeLocation",
                    isImmutable: true
                ));
                props.Add(new StructProperty(
                    structType: "Rotator",
                    props: [
                        new IntProperty(0.0f.DegreesToUnrealRotationUnits(), "Pitch"),
                        new IntProperty(90.0f.DegreesToUnrealRotationUnits(), "Yaw"),
                        new IntProperty(-88.18f.DegreesToUnrealRotationUnits(), "Roll")
                    ],
                    name: "RelativeRotation",
                    isImmutable: true
                ));
                props.Add(new NameProperty(
                    value: "Socket_07",
                    propertyName: "SocketName"
                ));
                props.Add(new NameProperty(
                    value: "Chest2",
                    propertyName: "BoneName"
                ));
            }
            socketExport.WriteProperties(props);

            var socketArray = meshExport.GetProperty<ArrayProperty<ObjectProperty>>("Sockets");
            socketArray.Add(new ObjectProperty(socketExport));
            meshExport.WriteProperty(socketArray);
        }
    }
}
