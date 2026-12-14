using LegendaryExplorerCore.GameFilesystem;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Packages.CloningImportingAndRelinking;
using LegendaryExplorerCore.Unreal;
using ProjectMilan;

namespace ProjectMilan_ExtraContent.Redemption.Levels.MapPack
{
    /// <summary>
    /// Places the ammo and grenade pickups from the OT mod's own pickup levels (BioD_LevelGrenades_*) in the map's master
    /// </summary>
    internal static class OTPickups
    {
        /// <summary>
        /// Template level we clone out of
        /// </summary>
        private const string DonorLevel = "BioD_MPCer.pcc";

        /// <summary>
        /// Donor objects
        /// </summary>
        private static readonly Dictionary<string, string> DonorActors = new(StringComparer.OrdinalIgnoreCase)
        {
            ["SFXAmmoContainer"] = "TheWorld.PersistentLevel.SFXAmmoContainer_2",
            ["SFXGrenadeContainer"] = "TheWorld.PersistentLevel.SFXGrenadeContainer_0",
        };

        /// <summary>
        /// OT component properties
        /// </summary>
        private static readonly HashSet<string> SkippedProperties = new(StringComparer.OrdinalIgnoreCase) { "AmmoMesh", "GrenadeMesh", "CollisionComponent", "LightEnvironment" };

        /// <summary>
        /// Gets LE3 levels that have ammo containers in the manifest AND exist on disk (not custom made)
        /// </summary>
        public static List<SublevelManifest> GetOTPickupLevels(MapManifest manifest)
        {
            var loadedFiles = MELoadedFiles.GetFilesLoadedInGame(MEGame.LE3);
            return manifest.SublevelData.Where(x => x.PickupContainers.Count > 0 && !loadedFiles.ContainsKey(x.SourceFile)).ToList();
        }

        /// <summary>
        /// Adds the pickups of the manifest's OT-made levels to the master. Doesn't rebuild the level's actor list or save
        /// </summary>
        public static void AddToMaster(MapManifest manifest, IMEPackage master, string logCategory)
        {
            var levels = GetOTPickupLevels(manifest);
            if (levels.Count == 0)
            {
                return;
            }

            var donorPath = MELoadedFiles.GetFilesLoadedInGame(MEGame.LE3)[DonorLevel];
            using var donor = MEPackageHandler.OpenMEPackage(donorPath);
            var templates = new Dictionary<string, ExportEntry>(StringComparer.OrdinalIgnoreCase);
            foreach (var level in levels)
            {
                var count = 0;
                foreach (var pickup in level.PickupContainers)
                {
                    if (!pickup.ObjectName.StartsWith("TheWorld.", StringComparison.OrdinalIgnoreCase))
                    {
                        // Ignore archetype
                        continue;
                    }

                    var donorActor = DonorActors[pickup.ClassName];
                    //if (!DonorActors.TryGetValue(pickup.ClassName, out var donorActor))
                    //{
                    //    MilanLog.Warning($"    {level.PackageName} {pickup.ObjectName}: no donor for {pickup.ClassName}, skipped", customPrefix: logCategory);
                    //    continue;
                    //}

                    ExportEntry actor;
                    if (templates.TryGetValue(pickup.ClassName, out var template))
                    {
                        // Clone template
                        actor = EntryCloner.CloneTree(template);
                    }
                    else
                    {
                        // Port donor
                        var source = donor.FindExport(donorActor);
                        EntryExporter.ExportExportToPackage(source, master, out var ported);
                        actor = (ExportEntry)ported;
                        templates[pickup.ClassName] = actor;
                    }

                    var properties = actor.GetProperties();
                    properties.AddOrReplaceProp(CommonStructs.Vector3Prop(pickup.Location.X, pickup.Location.Y, pickup.Location.Z, "location"));
                    properties.AddOrReplaceProp(CommonStructs.RotatorProp(pickup.Rotation.Pitch, pickup.Rotation.Yaw, pickup.Rotation.Roll, "Rotation"));
                    actor.WriteProperties(properties);

                    var values = pickup.Properties.Where(x => !SkippedProperties.Contains(x.Key)).ToDictionary(x => x.Key, x => x.Value);
                    ManifestLevelEdits.ApplyProperties(actor, values, $"Pickup {level.PackageName} {pickup.ObjectName}");
                    count++;
                }

                MilanLog.Information($"  Placed {count} pickup container(s) from {level.PackageName} in {manifest.MasterPackage}", customPrefix: logCategory);
            }
        }
    }
}
