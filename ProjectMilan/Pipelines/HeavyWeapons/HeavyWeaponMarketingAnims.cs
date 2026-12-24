using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal;

namespace ProjectMilan.Pipelines.HeavyWeapons;

/// <summary>
/// Makes the grenade launcher use its promotional _Marketing animations, which fully extend the weapon
/// </summary>
internal static class HeavyWeaponMarketingAnims
{
    private const string LOG_CATEGORY = "MILAN-HeavyWeapons";

    private const string AnimSetPath = "biog_wpn_a.WPN_GRE_Main";
    private const string MarketingSuffix = "_Marketing";

    /// <summary>
    /// Sequence names to swap
    /// </summary>
    private static readonly string[] SequenceNames = ["BasePose", "WPN_Collapse", "WPN_Collapsed", "WPN_Expand"];

    /// <summary>
    /// Swaps the names of the normal and marketing sequences
    /// </summary>
    internal static void Apply(IMEPackage package)
    {
        var animSet = package.FindExport(AnimSetPath, "AnimSet");
        if (animSet == null)
        {
            // Not applicable. This method runs on all heavy weapon packages so must be gated
            return;
        }
        var sequences = animSet.GetProperty<ArrayProperty<ObjectProperty>>("Sequences").Select(x => x.ResolveToEntry(package)).OfType<ExportEntry>().ToDictionary(x => x.GetProperty<NameProperty>("SequenceName").Value.Instanced, StringComparer.OrdinalIgnoreCase);
        foreach (var name in SequenceNames)
        {
            var marketingName = name + MarketingSuffix;
            var normal = sequences[name];
            var marketing = sequences[marketingName];
            Swap(normal, marketing);
        }
        MilanLog.Information($"{package.FileNameNoExtension}: {AnimSetPath} patched to use marketing animations", customPrefix: LOG_CATEGORY);
    }

    /// <summary>
    /// Swaps the normal and marketing animation names
    /// </summary>
    /// <param name="normal"></param>
    /// <param name="marketing"></param>
    private static void Swap(ExportEntry normal, ExportEntry marketing)
    {
        var normalProps = normal.GetProperties();
        var marketingProps = marketing.GetProperties();

        // Swap the names
        var normalName = normalProps.GetProp<NameProperty>("SequenceName").Value;
        var marketingName = marketingProps.GetProp<NameProperty>("SequenceName").Value;
        normalProps.AddOrReplaceProp(new NameProperty(marketingName, "SequenceName"));
        marketingProps.AddOrReplaceProp(new NameProperty(normalName, "SequenceName"));

        if (normalProps.GetProp<ArrayProperty<StructProperty>>("Notifies") is { } notifies)
        {
            // Add the notifies for audio
            marketingProps.AddOrReplaceProp(notifies);
            normalProps.RemoveNamedProperty("Notifies");
        }

        // Update animation length to the original
        if (normalProps.GetProp<FloatProperty>("RateScale") is { } rateScale)
        {
            float normalLength = normalProps.GetProp<FloatProperty>("SequenceLength").Value;
            float marketingLength = marketingProps.GetProp<FloatProperty>("SequenceLength").Value;
            marketingProps.AddOrReplaceProp(new FloatProperty(rateScale.Value * marketingLength / normalLength, "RateScale"));
        }

        normal.WriteProperties(normalProps);
        marketing.WriteProperties(marketingProps);
    }
}
