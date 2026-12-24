using System.Numerics;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal;
using LegendaryExplorerCore.Unreal.BinaryConverters;

namespace ProjectMilan.Pipelines;

// HUSK CURSED KNOWLEDGE
/// <summary>
/// Trims looping AnimSequences whose last frame repeats frame 0
/// </summary>
internal static class AnimLoopFrameFixes
{
    private const string LogCategory = "MILAN-AnimLoopFix";

    /// <summary>
    /// BioFixed48 quantization tolerance
    /// </summary>
    private const float MaxRotationDegrees = 0.25f;

    private const float MaxTranslation = 0.01f;

    /// <summary>
    /// Vanilla assets that have animations that loop but have a duplicated frame repeated at the end
    /// </summary>
    private static readonly HashSet<string> Sequences = new(StringComparer.OrdinalIgnoreCase)
    {
        // Husk
        "BIOG_CBT_A.RPR.RPR_HSK_CB_Husk_CB_Run",
        "BIOG_CBT_A.RPR.RPR_HSK_CB_Entrances_CB_ClimbUpLoop",
        // Abomination
        "BIOG_DLC_MP4_CBT_A.RPR.RPR_ABM_CB_Husk_CB_Run",
        "BIOG_DLC_MP4_CBT_A.RPR.RPR_ABM_CB_Entrances_CB_ClimbUpLoop",
    };

    internal static bool HasFixes => Sequences.Count > 0;

    internal static bool IsTarget(ExportEntry export)
    {
        return export.ClassName == "AnimSequence" && Sequences.Contains(export.InstancedFullPath);
    }

    /// <summary>
    /// Trims every listed sequence in the package, returning the number of sequences changed
    /// </summary>
    internal static int Apply(IMEPackage package)
    {
        int trimmed = 0;
        foreach (var export in package.Exports.Where(IsTarget).ToArray())
        {
            if (TrimDuplicateEndFrame(export))
            {
                trimmed++;
                MilanLog.Information($"{package.FileNameNoExtension}: trimmed duplicate loop frame from {export.InstancedFullPath}", customPrefix: LogCategory);
            }
        }
        return trimmed;
    }

    /// <summary>
    /// Drops the last frame if it matches frame 0
    /// </summary>
    internal static bool TrimDuplicateEndFrame(ExportEntry export)
    {
        var seq = export.GetBinaryData<AnimSequence>();
        seq.DecompressAnimationData();
        int numFrames = seq.NumFrames;
        if (numFrames < 3 || !EndFrameMatchesStart(seq))
        {
            MilanLog.Warning($"{export.FileRef.FileNameNoExtension}: {export.InstancedFullPath} - not a duplicate loop, skipping", customPrefix: LogCategory);
            return false;
        }

        // Check if any notifies are on the final frame
        var props = export.GetProperties();
        float newLength = seq.SequenceLength * (numFrames - 1) / numFrames;
        var notifies = props.GetProp<ArrayProperty<StructProperty>>("Notifies");
        if (notifies != null && notifies.Any(n => n.GetProp<FloatProperty>("Time")?.Value > newLength))
        {
            MilanLog.Warning($"{export.FileRef.FileNameNoExtension}: {export.InstancedFullPath} has notifies past the trimmed length, not trimming", customPrefix: LogCategory);
            return false;
        }

        foreach (var track in seq.RawAnimationData)
        {
            if (track.Positions.Count > 1)
            {
                track.Positions.RemoveAt(numFrames - 1);
            }
            if (track.Rotations.Count > 1)
            {
                track.Rotations.RemoveAt(numFrames - 1);
            }
        }

        seq.CompressedAnimationData = [];
        seq.SequenceLength = newLength;
        seq.NumFrames = numFrames - 1;
        seq.UpdateProps(props, export.Game, AnimationCompressionFormat.ACF_BioFixed48, forceUpdate: true);
        export.WriteProperties(props);
        export.WriteBinary(seq);
        return true;
    }

    private static bool EndFrameMatchesStart(AnimSequence seq)
    {
        int last = seq.NumFrames - 1;
        foreach (var track in seq.RawAnimationData)
        {
            if (track.Positions.Count > 1)
            {
                if (track.Positions.Count != seq.NumFrames || Vector3.Distance(track.Positions[0], track.Positions[last]) > MaxTranslation)
                {
                    return false;
                }
            }
            if (track.Rotations.Count > 1)
            {
                if (track.Rotations.Count != seq.NumFrames || AngleDegrees(track.Rotations[0], track.Rotations[last]) > MaxRotationDegrees)
                {
                    return false;
                }
            }
        }
        return true;
    }

    private static float AngleDegrees(Quaternion a, Quaternion b)
    {
        float dot = MathF.Min(1f, MathF.Abs(Quaternion.Dot(Quaternion.Normalize(a), Quaternion.Normalize(b))));
        return 2f * MathF.Acos(dot) * 180f / MathF.PI;
    }
}
