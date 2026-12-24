using LegendaryExplorerCore.Kismet;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal;
using ProjectMilan.Pipelines.EntryMenu.MenuScenes;
using ProjectMilanCore;

namespace ProjectMilan.Pipelines.Levels;

// Generic helper setup class for Matinees
/// <summary>
/// Plays host Kismet matinees on clients from replicated state rather than the weak UE3 MatineeActor
/// </summary>
internal static class MatineeMirrorFix
{
    // Size of MilanMatineeMirror.States
    private const int MaxChannels = 4;

    public const string LevelLoadedOutLink = "Loaded and Visible";

    /// <summary>
    /// Adds a level loaded event that only fires on the host. Existing ones may be client side or have no output links serialized
    /// </summary>
    public static ExportEntry CreateHostLevelLoaded(ExportEntry sequence)
    {
        var levelLoaded = SequenceObjectCreator.CreateLevelLoaded(sequence, MilanShared.GetLE3GlobalCache());
        KismetHelper.SetComment(levelLoaded, "Host only");
        return levelLoaded;
    }

    /// <summary>
    /// Mirrors each channel's matinees to clients once the start event fires on the host
    /// </summary>
    public static ExportEntry AddMatineeMirror(ExportEntry sequence, ExportEntry startEvent, string startLinkName, IReadOnlyList<IReadOnlyList<ExportEntry>> channels, string logCategory)
    {
        if (channels.Count == 0 || channels.Count > MaxChannels)
        {
            throw new Exception($"Matinee mirror needs 1-{MaxChannels} channels, got {channels.Count}");
        }

        var action = MenuLevelTools.CreateMilanAction(sequence, $"{MilanPackages.SFXGameContentMilan}.SFXSeqAct_MirrorMatinees");
        var channelConfigs = new ArrayProperty<StructProperty>("Channels");
        foreach (var channel in channels)
        {
            if (channel.Count == 0)
            {
                throw new Exception($"Matinee mirror channel {channelConfigs.Count} in {sequence.FileRef.FileNameNoExtension} has no matinees");
            }

            var interps = new ArrayProperty<ObjectProperty>("Interps");
            foreach (var interp in channel)
            {
                interps.Add(new ObjectProperty(interp));
                interp.WriteProperty(new BoolProperty(true, "bClientSideOnly"));
            }
            channelConfigs.Add(new StructProperty("MirrorChannelConfig", new PropertyCollection { interps }));
        }
        action.WriteProperty(channelConfigs);
        CreateOutputLinkChecked(startEvent, startLinkName, action);
        KismetHelper.SetComment(action, "Plays these matinees on clients from host state");

        MilanLog.Information($"Mirroring {channels.Sum(x => x.Count)} matinees in {channels.Count} channel(s) to clients in {sequence.FileRef.FileNameNoExtension}", customPrefix: logCategory);
        return action;
    }

    /// <summary>
    /// Creates and output link, but throws instead of doing nothing when the source has no such output link
    /// </summary>
    public static void CreateOutputLinkChecked(ExportEntry source, string linkName, ExportEntry destination, int inputIndex = 0)
    {
        if (!KismetHelper.GetOutputLinkNames(source).Contains(linkName))
        {
            throw new Exception($"{source.InstancedFullPath} has no '{linkName}' output link");
        }
        KismetHelper.CreateOutputLink(source, linkName, destination, inputIndex);
    }

    /// <summary>
    /// Finds every SeqAct_Interp with a variable link to the actor. Each sequence has its own SeqVar_Object for it
    /// </summary>
    public static List<ExportEntry> FindInterpsBoundTo(IMEPackage package, IEntry actor)
    {
        return package.Exports
            .Where(x => x.ClassName == "SeqVar_Object" && KismetHelper.ResolveObjectVarValue(x) == actor)
            .SelectMany(x => KismetHelper.FindVariableConnectionsToNode(x))
            .Where(x => x.ClassName == "SeqAct_Interp")
            .Distinct()
            .ToList();
    }

    /// <summary>
    /// SeqAct_Interps the node's output links lead to directly
    /// </summary>
    public static List<ExportEntry> FindLinkedInterps(ExportEntry node)
    {
        return KismetHelper.GetOutputLinksOfNode(node)
            .SelectMany(x => x)
            .Select(x => x.LinkedOp)
            .OfType<ExportEntry>()
            .Where(x => x.ClassName == "SeqAct_Interp")
            .Distinct()
            .ToList();
    }
}
