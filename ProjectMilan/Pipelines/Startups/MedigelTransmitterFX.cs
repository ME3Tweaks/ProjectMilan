using LegendaryExplorerCore.Helpers;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal;
using ProjectMilan.Utility;
using ProjectMilanCore;

namespace ProjectMilan.Pipelines.Startups
{
    /// <summary>
    /// Adds the medigel transmitter beam to SFXMP4Gear
    /// </summary>
    internal static class MedigelTransmitterFX
    {
        private const string LOG_CATEGORY = "MILAN-MedigelTransmitterFX";

        /// <summary>
        /// NonStartup package that holds the transmitter gear class
        /// </summary>
        internal const string GearPackageName = "SFXMP4Gear";

        /// <summary>
        /// IFP of the transmitter beam we copy
        /// </summary>
        private const string SourceBeamPath = "BioVFX_DLC_MP1_Geth.Particles.ShieldGen_Gth_Beam";

        /// <summary>
        /// New name of the particle effect copy. Keep in sync with SFXGameEffect_MatchConsumable_Gear_MassMedigel.BeamTemplate name!
        /// </summary>
        internal const string BeamName = "ShieldGen_Medigel_Beam";

        internal static string BeamPath => $"BioVFX_DLC_MP1_Geth.Particles.{BeamName}";

        /// <summary>
        /// Ports in the geth turret beam and sets up the package for class override to reference the asset
        /// </summary>
        public static void ApplyToGearPackage(IMEPackage pcc)
        {
            if (pcc.FindExport(BeamPath) != null)
            {
                return;
            }

            MilanLog.Information($"Porting {SourceBeamPath} as {BeamName}", customPrefix: LOG_CATEGORY);
            var beam = PortSourceBeam(pcc) ?? throw new InvalidOperationException($"Could not port {SourceBeamPath} into {pcc.FileNameNoExtension}");
            beam.ObjectName = new NameReference(BeamName);

            int recolored = 0;
            foreach (var module in pcc.Exports.Where(x => x.ClassName == "ParticleModuleColorOverLife" && x.IsDescendantOf(beam)))
            {
                // Make it pink
                if (RecolorModule(module))
                {
                    recolored++;
                }
            }
            MilanLog.Information($"Recolored {recolored} color module(s) in {BeamPath}", customPrefix: LOG_CATEGORY);
            // Should be pulled in automatically by the build
            //if (!PackageTools.AddToObjectReferencer(beam))
            //{
            //    throw new InvalidOperationException($"{pcc.FileNameNoExtension} has no ObjectReferencer for {BeamPath}");
            //}
        }

        /// <summary>
        /// Ports source beam into the target package
        /// </summary>
        private static ExportEntry? PortSourceBeam(IMEPackage pcc)
        {
            var donors = MilanShared.ME3ObjectDB.GetFilesContainingObject(SourceBeamPath, pcc.Localization);
            if (donors == null)
            {
                return null;
            }
            donors = donors.Select(Path.GetFileName).ToList();
            donors.Sort(new ObjectSourceTierComparer(MEGame.ME3, pcc.FilePath));
            foreach (var donorFile in donors)
            {
                var donorEntry = MilanShared.GetME3Package(donorFile)?.FindExport(SourceBeamPath);
                if (donorEntry != null)
                {
                    MilanLog.Information($"  Using {donorFile}", customPrefix: LOG_CATEGORY);
                    return MilanShared.PortDonorIntoPackage(MilanShared.ME3MissingObjectCache, donorEntry, pcc, LOG_CATEGORY, true) as ExportEntry;
                }
            }
            return null;
        }

        /// <summary>
        /// Colorizes the module to pink instead of blue
        /// </summary>
        private static bool RecolorModule(ExportEntry module)
        {
            var color = module.GetProperty<StructProperty>("ColorOverLifeRw");
            var table = color?.GetProp<ArrayProperty<StructProperty>>("LookupTable");
            if (color == null || table == null || table.Count == 0)
            {
                return false;
            }
            foreach (var entry in table)
            {
                var x = entry.GetProp<FloatProperty>("X");
                var y = entry.GetProp<FloatProperty>("Y");
                var z = entry.GetProp<FloatProperty>("Z");
                if (x == null || y == null || z == null)
                {
                    continue;
                }
                (x.Value, y.Value, z.Value) = ToPink(x.Value, y.Value, z.Value);
            }
            module.WriteProperty(color);
            return true;
        }

        /// <summary>
        /// Rotates RGB so blue becomes magenta-pink at the same intensity (R,G,B) -> (B,R,G)
        /// </summary>
        private static (float R, float G, float B) ToPink(float r, float g, float b) => (b, r, g);
    }
}
