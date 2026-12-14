using LegendaryExplorerCore.Packages;
using ProjectMilanCore.Utility;

namespace ProjectMilan_ExtraContent.Redemption.Levels.MapPack
{
    /// <summary>
    /// Change-manifest data models shared between RedemptionMapTool (which produces the JSON under
    /// Redemption\Levels\MapPack\ChangeManifests by inspecting the original ME3 mod files) and MPMapPackBuild
    /// (which consumes that JSON to rebuild the maps for LE3). Kept here, in the consuming project, so both
    /// sides serialize/deserialize against the exact same types instead of two hand-synced copies.
    /// </summary>
    public sealed class MapManifest
    {
        public string MasterPackage { get; set; } = "";
        public string SourceFile { get; set; } = "";

        /// <summary>
        /// BioWorldInfo.KillZ from the master - the level master built for this map needs this value applied.
        /// </summary>
        public float KillZ { get; set; }

        /// <summary>
        /// Levels the master streams. Value can be a name or "Source -> NewName" to copy the Source package
        /// under a new name
        /// </summary>
        public List<string> Sublevels { get; set; } = [];

        /// <summary>
        /// Levels streamed by a nested master. We should aim to remove these eventually, but this is how OT redemption did it
        /// </summary>
        public List<string> NestedSublevels { get; set; } = [];

        /// <summary>
        /// Custom property edits to exports
        /// </summary>
        public List<PropertyEdit> PropertyEdits { get; set; } = [];

        /// <summary>
        /// Custom transform edits to exports
        /// </summary>
        public List<TransformEdit> TransformEdits { get; set; } = [];

        /// <summary>
        /// Custom actor deletions
        /// </summary>
        public List<ObjectDeletion> Deletions { get; set; } = [];

        /// <summary>
        /// Meshes to add to the level
        /// </summary>
        public List<AddedStaticMesh> AddedStaticMeshes { get; set; } = [];

        /// <summary>
        /// Custom lights to add to the level
        /// </summary>
        public List<AddedLight> AddedLights { get; set; } = [];
        public List<StartLocationEntry> StartLocations { get; set; } = [];
        public List<SublevelManifest> SublevelData { get; set; } = [];

        /// <summary>
        /// Map-select-UI display text (name/description/GAW subtitle), resolved from the original mod's
        /// Default_DLC_MOD_MPMapPack.bin mastermaplist entry and its own TLK files. Null if this master has
        /// no mastermaplist entry at all (several of the prototype/test maps were never added to the
        /// original mod's selectable map list either).
        /// </summary>
        public MapDisplayInfo? DisplayInfo { get; set; }

        /// <summary>
        /// <see cref="Sublevels"/> as source package -> streamed name
        /// </summary>
        public List<SublevelMapping> GetSublevelMappings() => Sublevels.Select(SublevelMapping.Parse).ToList();
    }

    /// <summary>
    /// Custom change to a copied level
    /// </summary>
    public abstract class LevelEdit
    {
        /// <summary>
        /// Level to change (Source or streamed name)
        /// </summary>
        public string Level { get; set; } = "";

        /// <summary>
        /// Why the change was made, optional
        /// </summary>
        public string? Comment { get; set; }
    }

    /// <summary>
    /// Custom change to one export of a copied level
    /// </summary>
    public abstract class LevelObjectEdit : LevelEdit
    {
        /// <summary>
        /// Instanced full path of the export, e.g. TheWorld.PersistentLevel.StaticMeshCollectionActor_2322.StaticMeshActor_SMC_1
        /// </summary>
        public string Export { get; set; } = "";
    }

    /// <summary>
    /// New static mesh component in a collection actor, cloned from an existing component of the level
    /// </summary>
    public sealed class AddedStaticMesh : LevelEdit
    {
        /// <summary>
        /// StaticMeshComponent in this level to clone
        /// </summary>
        public string? Template { get; set; }

        /// <summary>
        /// Mesh instanced full path. Ported from LE3 through the object DB if the level doesn't have it
        /// </summary>
        public string? StaticMesh { get; set; }

        /// <summary>
        /// Collection actor to add to
        /// </summary>
        public string? CollectionActor { get; set; }

        public VectorDto Location { get; set; } = new();
        public RotatorDto? Rotation { get; set; }

        /// <summary>
        /// Collection matrix scale. Default 1.
        /// </summary>
        public VectorDto? DrawScale3D { get; set; }

        /// <summary>
        /// Component Scale3D, applied on top of the matrix (X = -1 mirrors)
        /// </summary>
        public VectorDto? Scale3D { get; set; }

        /// <summary>
        /// Drops the template's baked lightmap so the level's lights light the mesh at runtime
        /// </summary>
        public bool DynamicLighting { get; set; }

        /// <summary>
        /// Other component property values, typed like <see cref="PropertyEdit.Properties"/>
        /// </summary>
        public Dictionary<string, object?> Properties { get; set; } = new();
    }

    /// <summary>
    /// Property values to set on one export of a copied level
    /// </summary>
    public sealed class PropertyEdit : LevelObjectEdit
    {
        /// <summary>
        /// Property name -> value
        /// </summary>
        public Dictionary<string, object?> Properties { get; set; } = new();
    }

    /// <summary>
    /// New placement for an actor or a collection component. Unset members keep their current value
    /// </summary>
    public sealed class TransformEdit : LevelObjectEdit
    {
        public VectorDto? Location { get; set; }
        public RotatorDto? Rotation { get; set; }

        /// <summary>
        /// Actor DrawScale3D, or a collection component's matrix scale. A component's own Scale3D applies on top
        /// </summary>
        public VectorDto? DrawScale3D { get; set; }
    }

    /// <summary>
    /// Actor or collection component to remove from a copied level
    /// </summary>
    public sealed class ObjectDeletion : LevelObjectEdit
    {
    }

    /// <summary>
    /// A <see cref="MapManifest.Sublevels"/> entry: "Name", or "Source -> Name" when the level is renamed
    /// </summary>
    public sealed record SublevelMapping(string Source, string Name)
    {
        /// <summary>
        /// Indicator of a remap
        /// </summary>
        public const string Separator = "->";

        public bool IsRenamed => !Source.Equals(Name, StringComparison.OrdinalIgnoreCase);

        public static SublevelMapping Parse(string entry)
        {
            var parts = entry.Split(Separator, 2, StringSplitOptions.TrimEntries);
            return parts.Length == 2 ? new SublevelMapping(parts[0], parts[1]) : new SublevelMapping(parts[0], parts[0]);
        }

        public override string ToString() => IsRenamed ? $"{Source} {Separator} {Name}" : Name;
    }

    public sealed class MapDisplayInfo
    {
        public float GAWMapPositionX { get; set; }
        public float GAWMapPositionY { get; set; }

        /// <summary>
        /// Map-select-UI image reference path, e.g. "GUI_MPImages.MatchSettings.OptMapAxWingman".
        /// </summary>
        public string Image { get; set; } = "";

        /// <summary>
        /// The map's display name, resolved per language from the original mod's own TLK files.
        /// </summary>
        public LocalizedString PrettyName { get; set; } = new();
        public LocalizedString Description { get; set; } = new();
        public LocalizedString GAWMapSubtitle { get; set; } = new();
    }

    public sealed class StartLocationEntry
    {
        public int Index { get; set; }
        public VectorDto Location { get; set; } = new();
        public RotatorDto Rotation { get; set; } = new();
    }

    public sealed class SublevelManifest
    {
        public string PackageName { get; set; } = "";
        public string SourceFile { get; set; } = "";

        /// <summary>
        /// Nested master that streams this level, or null if the map's master streams it directly
        /// </summary>
        public string? StreamedBy { get; set; }
        public List<ObjectiveSpawnPointEntry> ObjectiveSpawnPoints { get; set; } = [];
        public List<TriggerVolumeEntry> TriggerVolumes { get; set; } = [];
        public List<EnemySpawnPointEntry> EnemySpawnPoints { get; set; } = [];

        /// <summary>
        /// SFXAmmoContainer/SFXGrenadeContainer actors (the OT mod kept these in BioD_LevelGrenades_* levels)
        /// </summary>
        public List<PickupContainerEntry> PickupContainers { get; set; } = [];
    }

    public sealed class PickupContainerEntry
    {
        /// <summary>
        /// SFXAmmoContainer or SFXGrenadeContainer
        /// </summary>
        public string ClassName { get; set; } = "";
        public string ObjectName { get; set; } = "";
        public VectorDto Location { get; set; } = new();
        public RotatorDto Rotation { get; set; } = new();

        /// <summary>
        /// Remaining own property overrides, converted the same way as <see cref="EnemySpawnPointEntry.Properties"/>
        /// </summary>
        public Dictionary<string, object?> Properties { get; set; } = new();
    }

    public sealed class EnemySpawnPointEntry
    {
        /// <summary>
        /// Full instanced path within the package, e.g. "TheWorld.PersistentLevel.SFXEnemySpawnPoint_3".
        /// Object names/indices aren't consistent between the OT and LE versions of a level, so this is
        /// only useful for identifying this specific instance within THIS file, not for cross-game matching.
        /// </summary>
        public string ObjectName { get; set; } = "";
        public VectorDto Location { get; set; } = new();
        public RotatorDto Rotation { get; set; } = new();

        /// <summary>
        /// Every other own property override present on this instance (Tag, Weight, SupportedReachSpecs,
        /// SupportedCustomActions, etc.), generically converted. A referenced sub-object owned by this actor
        /// (e.g. its CylinderComponent, which is where a resized collision cylinder actually lives) is inlined
        /// as a nested object rather than just a name, since per-instance edits like "size of cylinder" live there.
        /// </summary>
        public Dictionary<string, object?> Properties { get; set; } = new();
    }

    public sealed class ObjectiveSpawnPointEntry
    {
        public string Tag { get; set; } = "";
        public List<string> SupportedSpawnTags { get; set; } = [];

        /// <summary>
        /// EObjectiveLocation enum member name (e.g. EObjectiveLocation_Table/_Floor) - not a coordinate.
        /// </summary>
        public string SpawnLocation { get; set; } = "";
        public VectorDto Location { get; set; } = new();
        public RotatorDto Rotation { get; set; } = new();
    }

    public sealed class TriggerVolumeEntry
    {
        public string Tag { get; set; } = "";
        public int LocationNameStrref { get; set; }
        public VectorDto Location { get; set; } = new();
        public RotatorDto Rotation { get; set; } = new();
        public VectorDto DrawScale3D { get; set; } = new();
    }

    /// <summary>
    /// A new light actor to add to a level
    /// </summary>
    public sealed class AddedLight : LevelEdit
    {
        /// <summary>
        /// Engine light actor class. Default PointLight
        /// </summary>
        public string Class { get; set; } = "PointLight";

        /// <summary>
        /// Actor object name
        /// </summary>
        public string? Name { get; set; }

        public VectorDto Location { get; set; } = new();
        public RotatorDto? Rotation { get; set; }

        public float? Radius { get; set; }
        public float? Brightness { get; set; }
        public ColorDto? LightColor { get; set; }
        public float? FalloffExponent { get; set; }

        /// <summary>
        /// Spot lights inner cone
        /// </summary>
        public float? InnerConeAngle { get; set; }
        /// <summary>
        /// Spot lights outer cone
        /// </summary>
        public float? OuterConeAngle { get; set; }

        /// <summary>
        /// LightmassSettings.LightSourceRadius (point and spot lights)
        /// </summary>
        public float? LightSourceRadius { get; set; }

        /// <summary>
        /// LightingChannels fields to set (BSP, Static, Dynamic, ...)
        /// </summary>
        public Dictionary<string, bool>? LightingChannels { get; set; }

        /// <summary>
        /// Other light component property values, typed like <see cref="PropertyEdit.Properties"/>
        /// </summary>
        public Dictionary<string, object?> Properties { get; set; } = new();
    }

    /// <summary>
    /// An sRGB color, as Color properties store it. A defaults to 255
    /// </summary>
    public sealed class ColorDto
    {
        public byte R { get; set; }
        public byte G { get; set; }
        public byte B { get; set; }
        public byte A { get; set; } = 255;
    }

    public sealed class VectorDto
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
    }

    public sealed class RotatorDto
    {
        public int Pitch { get; set; }
        public int Yaw { get; set; }
        public int Roll { get; set; }
    }
}
