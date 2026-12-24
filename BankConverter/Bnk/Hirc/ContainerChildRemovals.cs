namespace BankConverter.Bnk.Hirc;

// ME3 -> LE3 specific fixes
// RanSeq container -> child Sound to remove from it. Sound object is dropped from the bank too
public static class ContainerChildRemovals
{
    private static readonly Dictionary<uint, uint> ChildByContainer = new()
    {
        // FemTurian Vanguard - BioWare put a Death line ("They got me!") in critical health event list
        // ss_mp5_femturian1_player
        [973017042] = 518655253, // SS_ss_mp5_femtur1_player_Instigator_RequireHealing_SpecificType_None_f_Play
        [905387287] = 140550295, // SS_ss_mp5_femtur1_player_Instigator_RequireHealing_SpecificType_None_m_Play
        // ss_mp5_femturian1
        [446748283] = 605742730, // SS_ss_mp5_femtur1_Instigator_RequireHealing_SpecificType_None_f_Play
        [1032695099] = 769023, // SS_ss_mp5_femtur1_Instigator_RequireHealing_SpecificType_None_m_Play
    };

    /// <summary>
    /// If this Sound is a removed child of its parent container
    /// </summary>
    public static bool IsRemovedSound(Sound sound) => ChildByContainer.TryGetValue(sound.NodeBase.DirectParentId, out var childId) && childId == sound.Id;

    /// <summary>
    /// Removes the container's listed child from its children and playlist, if it has one
    /// </summary>
    public static void Apply(RandomSequenceContainer container)
    {
        if (!ChildByContainer.TryGetValue(container.Id, out var childId))
        {
            return;
        }

        container.ChildIds.Remove(childId);
        container.Playlist.RemoveAll(x => x.PlayId == childId);
        container.AvoidRepeatCount = (ushort)Math.Min(container.AvoidRepeatCount, Math.Max(container.ChildIds.Count - 1, 0));
    }
}
