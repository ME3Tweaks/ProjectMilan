using LegendaryExplorerCore.Kismet;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal;
using ProjectMilanCore;

namespace ProjectMilan.Pipelines.Levels.BioP_MPCer2;

/// <summary>
/// Glacier Hazard's bee swarm now can be triggered by anyone, and runs on the host only with clients mirroring it
/// </summary>
internal class MPCer2Specific : LevelSpecificFixesBase
{
    private const string HazardPackageName = "BioD_MPCer2_HAZ";

    // WT_Everyone: Stormtrooper aim punishment
    private const string SwarmDamageWhoTriggers = "WT_Everyone";
    
    // InterpActor subclass that powers can impact (see SFXPowerCustomAction.CanImpactActor's BaseDelta).
    // Built into MPCommon
    private const string PowerTargetClass = $"{MilanPackages.SFXGameContentMilan}.MilanPowerTargetInterpActor";

    // UDK can't resolve the Milan class, and the swarm is hidden so it doesn't take part in it anyway, so we just do this here
    public override void PostLightingCorrect(LevelSpecificPipeline pipeline)
    {
        using var package = MEPackageHandler.OpenMEPackage(Path.Combine(pipeline.LevelOutputDir, $"{HazardPackageName}.pcc"), diskIOSyncLock: MilanShared.DiskIOSyncLock);
        MakeSwarmAngerFromAllDamage(package, pipeline.LogCategory);
        MirrorSwarmToClients(package, pipeline.LogCategory);
        package.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
        MilanShared.RefreshMilanFiles = true;
    }

    /// <summary>
    /// Makes the swarm's damage event accept every instigator, and makes the swarm a power target so powers damage it
    /// </summary>
    /// <param name="package">BioD_MPCer2_HAZ, which has the swarm and its Kismet</param>
    /// <param name="logCategory"></param>
    internal static bool MakeSwarmAngerFromAllDamage(IMEPackage package, string logCategory)
    {
        var damageEvent = package.Exports.First(x => x.ClassName == "SeqEvent_TakeDamage");
        var swarm = damageEvent.GetProperty<ObjectProperty>("Originator")?.ResolveToEntry(package) as ExportEntry;

        // Change who triggers
        var components = swarm.GetChildren<ExportEntry>().ToList();
        damageEvent.WriteProperty(new EnumProperty(SwarmDamageWhoTriggers, "EWhoTriggers", package.Game, "WhoTriggers"));
        swarm.Class = MilanLevelTools.GetOrAddForcedExportClassImport(package, PowerTargetClass);
        foreach (var component in components)
        {
            // Change over archetype
            component.Archetype = MilanLevelTools.GetOrAddForcedExportComponentTemplateImport(package, PowerTargetClass, component.Archetype!.ObjectName.Instanced, component.ClassName);
        }

        MilanLog.Information($"Bees now punish stormtrooper aim", customPrefix: logCategory);
        return true;
    }

    /// <summary>
    /// Starts the swarm logic on the host at level load and mirrors the swarm's movement and anger matinees to clients
    /// </summary>
    /// <param name="package">BioD_MPCer2_HAZ</param>
    /// <param name="logCategory"></param>
    internal static bool MirrorSwarmToClients(IMEPackage package, string logCategory)
    {
        var damageEvent = package.Exports.First(x => x.ClassName == "SeqEvent_TakeDamage");
        var swarm = damageEvent.GetProperty<ObjectProperty>("Originator")?.ResolveToEntry(package) ?? throw new Exception($"{HazardPackageName} swarm damage event has no originator");
        var mainSequence = KismetHelper.GetParentSequence(damageEvent);

        // Client side - strip touch event
        var clientStart = KismetHelper.GetSequenceObjects(mainSequence).OfType<ExportEntry>().Single(x => x.ClassName == "SFXSeqEvt_Touch" && x.GetProperty<BoolProperty>("bClientSideOnly")?.Value == true);
        var hostStart = MatineeMirrorFix.CreateHostLevelLoaded(mainSequence);
        foreach (var link in KismetHelper.GetOutputLinksOfNode(clientStart).SelectMany(x => x))
        {
            MatineeMirrorFix.CreateOutputLinkChecked(hostStart, MatineeMirrorFix.LevelLoadedOutLink, (ExportEntry)link.LinkedOp, link.InputLinkIdx);
        }
        KismetHelper.RemoveOutputLinks(clientStart);

        var movement = MatineeMirrorFix.FindInterpsBoundTo(package, swarm);
        var anger = MatineeMirrorFix.FindLinkedInterps(damageEvent);
        MatineeMirrorFix.AddMatineeMirror(mainSequence, hostStart, MatineeMirrorFix.LevelLoadedOutLink, [movement, anger], logCategory);
        MilanLog.Information($"Cer2: Bees now run on host only", customPrefix: logCategory);
        return true;
    }
}
