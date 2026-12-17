namespace ProjectMilanCore.Lighting
{
    /// <summary>
    /// How this run handles static lighting: the running executable's settings plus its lighting command line options.
    /// Whichever executable is running (ProjectMilan or Extra Content) fills it in at startup.
    /// </summary>
    public static class StaticLightingConfig
    {
        /// <summary>
        /// Lightmap resolution multiplier for production builds, applied on top of the per-component resolutions
        /// restored from BioWare's bakes. 2x is roughly 4x the lightmap texels (and bake time) of a dev build.
        /// </summary>
        private const float ProductionLightmapResolutionMultiplier = 2f;

        /// <summary>The running executable's settings.</summary>
        public static IStaticLightingSettings Settings { get; set; }

        /// <summary>
        /// Configuration of the UdkInj binaries to bake with, the one the running executable was built alongside. Only the executable
        /// knows: some solution configurations build this library in Debug for a Release executable.
        /// </summary>
        public static string UdkInjConfiguration { get; set; } = "Release";

        /// <summary>
        /// If static lighting should be baked in UDK this run. A production build always bakes, regardless of
        /// <see cref="IStaticLightingSettings.IsStaticLightingBuild"/>, unless it was told to import the cached bakes
        /// (<see cref="UseCachedLighting"/>). Check this rather than the setting directly.
        /// </summary>
        public static bool BuildStaticLighting => (Settings.IsStaticLightingBuild || Settings.ProductionBuild) && !UseCachedLighting;

        /// <summary>
        /// Which Lightmass this build bakes with, and so which cached bakes it writes and imports (--lightmass). See <see cref="StaticLightingCache"/>.
        /// </summary>
        public static LightmassSolver Lightmass { get; private set; } = LightmassSolver.UE4;

        /// <summary>Import each level's cached bake from <see cref="Lightmass"/> rather than baking (--cached-lighting).</summary>
        public static bool UseCachedLighting { get; set; }

        /// <summary>Keep exported UDK maps before Lightmass changes them during a static lighting build.</summary>
        public static bool KeepPreBakeMaps { get; private set; }

        /// <summary>UE4 Lightmass look tuning from the command line (--ue4-*), applied on top of every level's own.</summary>
        public static UE4LightmassOverrides UE4Overrides { get; private set; } = new();

        /// <summary>Scale on the per-component lightmap resolutions for this build's bakes.</summary>
        public static float LightmapResolutionMultiplier => Settings.ProductionBuild ? ProductionLightmapResolutionMultiplier : 1f;

        /// <summary>UDKLightmass.ini DefaultStaticMeshLightingRes for this build's bakes (BioWare's default is 32).</summary>
        public static int DefaultStaticMeshLightingRes => (int)(128 * LightmapResolutionMultiplier);

        /// <summary>
        /// Reads the lighting options from the command line
        /// </summary>
        public static void ApplyOptions(StaticLightingOptions options)
        {
            KeepPreBakeMaps = options.KeepPreBakeMaps;
            if (options.UE4IndirectBounces < 0 || new[] { options.UE4DiffuseBoostScale, options.UE4LocalIndirectScale, options.UE4DirectionalIndirectScale,
                    options.UE4EnvironmentColorScale, options.UE4LocalBrightnessScale, options.UE4LocalRadiusScale }.Any(x => x < 0))
                throw new ArgumentException("--ue4-* lighting tuning values can't be negative");
            var importanceBox = options.UE4ImportanceBox?.ToArray() is { Length: > 0 } box ? box : null;
            if (importanceBox != null && (importanceBox.Length != 6 || importanceBox[0] >= importanceBox[3] || importanceBox[1] >= importanceBox[4] || importanceBox[2] >= importanceBox[5]))
                throw new ArgumentException("--ue4-importance-box takes minX,minY,minZ,maxX,maxY,maxZ with each min below its max");
            UE4Overrides = new UE4LightmassOverrides(options.UE4EnvironmentColorScale, options.UE4DirectionalIndirectScale,
                options.UE4LocalIndirectScale, options.UE4DiffuseBoostScale, options.UE4IndirectBounces, options.UE4LocalBrightnessScale, options.UE4LocalRadiusScale,
                importanceBox);
            UseCachedLighting = options.CachedLighting;
            if (!Enum.TryParse<LightmassSolver>(options.Lightmass, ignoreCase: true, out var lightmass) || !Enum.IsDefined(lightmass))
                throw new ArgumentException($"Unknown --lightmass {options.Lightmass}; use UE3 or UE4");
            Lightmass = lightmass;
        }
    }
}
