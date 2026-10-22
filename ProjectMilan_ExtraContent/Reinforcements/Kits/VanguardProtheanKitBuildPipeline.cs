using LegendaryExplorerCore.Gammtek.Extensions;
using LegendaryExplorerCore.Helpers;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Packages.CloningImportingAndRelinking;
using LegendaryExplorerCore.Unreal;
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

        }

        private void CreatePawnArchetype()
        {

        }
    }
}
