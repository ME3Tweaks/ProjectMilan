using LegendaryExplorerCore.Packages;

namespace ProjectMilanCore.Lighting
{
    /// <summary>
    /// A level as the static lighting code sees it: how it is exported to UDK, baked and imported. ProjectMilan's level
    /// pipelines derive from this; Extra Content uses it as is.
    /// </summary>
    public class LitLevel
    {
        /// <summary>
        /// Name of the persistent level package, without extension
        /// </summary>
        public string BioP { get; set; }

        /// <summary>
        /// Logging category
        /// </summary>
        public string LogCategory { get; set; }

        /// <summary>
        /// Pipeline package cache
        /// </summary>
        public TieredPackageCache Cache { get; set; }

        /// <summary>
        /// If this map supports lighting build. Vanilla SP maps don't use this
        /// </summary>
        public bool BuildLighting { get; set; } = true;

        /// <summary>
        /// How this level's static lighting is solved when UE4 Lightmass is available: forcing UE3, and
        /// look calibration. See <see cref="UE4LightmassSettings"/>.
        /// </summary>
        public UE4LightmassSettings UE4Lightmass { get; set; } = new();

        /// <summary>
        /// Overrides for the bake's world-level Lightmass settings (environment color, bounces). See
        /// <see cref="WorldLightmassSettings"/>.
        /// </summary>
        public WorldLightmassSettings WorldLightmass { get; set; } = new();

        /// <summary>
        /// List of level names to not include in a lighting bake. Some levels have unused sublevels that we include but don't want to corrupt our lighting with.
        /// </summary>
        public virtual string[] IgnoredLightingLevels => null;

        /// <summary>
        /// Return true to keep a component's original lighting (lightmap, shadow maps and IrrelevantLights) instead of
        /// installing the UDK bake on it.
        /// </summary>
        /// <param name="component">Component in the LE3 level package being relit</param>
        public virtual bool KeepPortedLighting(ExportEntry component) => false;

        /// <summary>
        /// Return true to bake a component with vertex lighting instead of a lightmap texture
        /// </summary>
        /// <param name="packageName">The level package the component is in</param>
        /// <param name="componentPath">Instanced full path of the component in the level package</param>
        /// <param name="meshPath">Instanced full path of the component's static mesh</param>
        public virtual bool BakeWithVertexLighting(string packageName, string componentPath, string meshPath) => false;

        /// <summary>
        /// Run after levels are ported to UDK files. This runs on each file.
        /// </summary>
        public virtual void CorrectUDKExport(IMEPackage udk) { }
    }
}
