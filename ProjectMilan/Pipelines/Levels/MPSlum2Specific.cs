using LegendaryExplorerCore.Kismet;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal;

namespace ProjectMilan.Pipelines.Levels;

public sealed class MPSlum2Specific : LevelSpecificFixesBase
{
    private const string HazardPackageName = "BioD_MPSlum2_haz";

    /// <summary>
    /// Fixes the car mesh using wrong material and being pink, and mirrors the rain to clients
    /// </summary>
    /// <param name="pipeline"></param>
    public override void PostCorrect(LevelSpecificPipeline pipeline)
    {
        if (pipeline.LE3Packages.Values.FirstOrDefault(x => x.FileNameNoExtension.Equals(HazardPackageName, StringComparison.OrdinalIgnoreCase)) is { } hazard)
        {
            MirrorRainToClients(hazard, pipeline.LogCategory);
        }

        foreach (var package in pipeline.LE3Packages.Values)
        {
            var car = package.FindExport("biot_humanslumACID.SLUM_ACID_CAR2");
            if (car == null)
            {
                // Not in this level
                continue;
            }

            // Use new Milan parameter that is baked into MIC
            var values = car.GetProperty<ArrayProperty<StructProperty>>("ScalarParameterValues") ?? new ArrayProperty<StructProperty>("ScalarParameterValues");
            var tint = values.FirstOrDefault(v => v.GetProp<NameProperty>("ParameterName")?.Value.Name == "Milan_KeepDiffuseTint");
            if (tint == null)
            {
                // Add tint
                values.Add(new StructProperty("ScalarParameterValue", new PropertyCollection
                {
                    new NameProperty("Milan_KeepDiffuseTint", "ParameterName"),
                    new FloatProperty(1f, "ParameterValue")
                }));
            }
            else
            {
                tint.Properties.AddOrReplaceProp(new FloatProperty(1f, "ParameterValue"));
            }
            car.WriteProperty(values);
        }
    }

    /// <summary>
    /// Mirrors the rain matinees to clients from the host's state in a more reliable way than vanilla
    /// </summary>
    /// <param name="package">BioD_MPSlum2_haz</param>
    /// <param name="logCategory"></param>
    internal static bool MirrorRainToClients(IMEPackage package, string logCategory)
    {
        var rain = package.Exports.Where(x => x.ClassName == "SeqAct_Interp" && KismetHelper.GetVariableLinksOfNode(x).Any(l => l.LinkDesc == "RainFlat" && l.LinkedNodes.Count > 0)).ToList();
        
        // Adjust client-side level load to drop rain init
        var clientLoaded = package.Exports.Single(x => x.ClassName == "SeqEvent_LevelLoaded" && MatineeMirrorFix.FindLinkedInterps(x).Any(rain.Contains));
        var mainSequence = KismetHelper.GetParentSequence(clientLoaded);
        var hostLoaded = MatineeMirrorFix.CreateHostLevelLoaded(mainSequence);
        var clientLinks = KismetHelper.GetOutputLinksOfNode(clientLoaded);
        foreach (var link in clientLinks.SelectMany(x => x).Where(x => rain.Contains(x.LinkedOp as ExportEntry)).ToList())
        {
            MatineeMirrorFix.CreateOutputLinkChecked(hostLoaded, MatineeMirrorFix.LevelLoadedOutLink, (ExportEntry)link.LinkedOp, link.InputLinkIdx);
        }
        foreach (var links in clientLinks)
        {
            links.RemoveAll(x => rain.Contains(x.LinkedOp as ExportEntry));
        }
        KismetHelper.WriteOutputLinksToNode(clientLoaded, clientLinks);

        MatineeMirrorFix.AddMatineeMirror(mainSequence, hostLoaded, MatineeMirrorFix.LevelLoadedOutLink, [rain], logCategory);
        return true;
    }
}
