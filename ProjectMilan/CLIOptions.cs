using CommandLine;
using ProjectMilanCore.Lighting;

namespace ProjectMilan
{
    /// <summary>
    /// Defines command line options for ProjectMilan
    /// </summary>
    internal class CLIOptions : StaticLightingOptions
    {
        [Option('c', "config", HelpText = "Specifies which developer configuration to use.", Required = true)]
        public string Config { get; set; } = string.Empty;

        [Option('r', "researchmode", HelpText = "Runs the research mode code path instead of the build path.", Required = false)]
        public bool ResearchMode { get; internal set; }

        [Option("compare-lighting", Separator = ',', HelpText = "Only score the built lightmaps of these BioP maps (comma separated) against ME3's, then exit. Builds nothing.", Required = false)]
        public IEnumerable<string> CompareLighting { get; set; }

        [Option("compare-lighting-levels", HelpText = "Levels folder (one subfolder per BioP) for --compare-lighting. Defaults to the output mod's CookedPCConsole\\Levels.", Required = false)]
        public string CompareLightingLevels { get; set; }

        [Option("import-cached-lighting", HelpText = "Only import each level's cached --lightmass bake into the level packages already in the output mod, then exit. Builds nothing else; the lightmaps stay package stored (not moved to the Lighting TFC).", Required = false)]
        public bool ImportCachedLighting { get; set; }

        [Option("import-cached-lighting-levels", Separator = ',', HelpText = "With --import-cached-lighting: only these BioP maps (comma separated) instead of every lit level.", Required = false)]
        public IEnumerable<string> ImportCachedLightingLevels { get; set; }

        [Option("build-vanilla-netindex-cache", HelpText = "Only regenerate Pipelines\\Finalize\\VanillaNetIndex.bin (and VanillaNetIndexOverrides.txt) by scanning every package LE3 loads, from the ME3Tweaks LE3 backup when there is one, then exit. Builds nothing else.", Required = false)]
        public bool BuildVanillaNetIndexCache { get; set; }

        [Option("check-vanilla-netindex-cache", HelpText = "Only load Pipelines\\Finalize\\VanillaNetIndex.bin, validate it against the LE3 source, and print its load time and size, then exit.", Required = false)]
        public bool CheckVanillaNetIndexCache { get; set; }

        [Option("slash-only", HelpText = "Only run the slash stage (Mod Manager builds a base install, we generate the slash manifest) against the existing output mod, then exit. For when slash generation failed and the build has already exited.", Required = false)]
        public bool SlashOnly { get; set; }

        [Option("compare-lighting-me3",HelpText = "Unpacked ME3 folder to read ME3's levels from for --compare-lighting. Defaults to the installed game.", Required = false)]
        public string CompareLightingME3 { get; set; }
    }
}
