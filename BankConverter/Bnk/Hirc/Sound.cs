namespace BankConverter.Bnk.Hirc;

/// <summary>CAkSound / eHircType 0x02.</summary>
public sealed class Sound
{
    public uint Id;
    public BankSourceData Source = null!;
    public NodeBaseParams NodeBase = null!;

    // v56 only; folded into the v134 PropBundle as Loop(+ranged min/max).
    public short Loop, LoopModMin, LoopModMax;

    // ME3 -> LE3 specific fixes
    // Change volume values for fembot heavy melee
    // These seem to be asari stuff put in a filter so probably don't want them too loud
    // might be why bioware didn't bother either
    private static readonly Dictionary<uint, float> VolumeOverrides = new()
    {
        [13809640] = -4f, [179403519] = -4f, [206269821] = -4f, [224099339] = -4f, [227149206] = -4f,
        [248023457] = -4f, [319276070] = -4f, [375639249] = -4f, [555866137] = -4f, [850103009] = -4f,
        [937756221] = -4f, [954268620] = -4f, [962997130] = -4f, [1066837790] = -4f,

        // Rctr2 hazard reactor alerts (ss_mp_reactor_alerts, vanilla -9 dB)
        // 50% capacity (766438, 766439): +1 dB
        [336100767] = -8f, [302090931] = -8f, [492461595] = -8f, [685038379] = -8f,
        // venting required (766440, 766441): +3 dB
        [719995569] = -6f, [957544632] = -6f, [972356812] = -6f, [572681931] = -6f,
        // vacate area (766442, 766443): +6 dB
        [292742441] = -3f, [1067297400] = -3f, [883717479] = -3f, [184108384] = -3f,
    };

    public static Sound ReadV56(BankReader r)
    {
        var s = new Sound { Id = r.U32() };
        s.Source = BankSourceData.ReadV56(r);
        s.NodeBase = NodeBaseParams.ReadV56(r);
        s.Loop = r.S16();
        s.LoopModMin = r.S16();
        s.LoopModMax = r.S16();
        return s;
    }

    public byte[] WriteV134(Func<uint, uint> remapBusId, Func<uint, uint?>? sourceSizeOverride = null, Func<uint, bool>? isFullyEmbedded = null, Func<uint, bool>? isFxSupported = null)
    {
        var w = new BankWriter();
        w.U32(Id);
        Source.WriteV134(w, sourceSizeOverride?.Invoke(Source.SourceId), isFullyEmbedded?.Invoke(Source.SourceId) ?? false);

        // Loop moved from a dedicated field (v56) into the PropBundle (v134, PropIdV134.Loop). v56's
        // "not looping" default is 1 (Wwise's Loop count convention: 1 = play once, 0 = infinite), not
        // 0 - confirmed against reference v134 banks, which omit this prop entirely for non-looping
        // Sounds. Checking != 0 was injecting an explicit Loop=1 prop into nearly every Sound in the
        // game (v56's default value), which is what almost every real-world Sound actually has.
        //
        // Assigned directly, NOT via SetInt: SetInt drops zero as "default", but here 0 is the meaningful
        // value (infinite) and the default is 1. Going through SetInt converted every infinitely-looping
        // Sound into a play-once one, which the game then re-posts after it ends - an audible gap between
        // "loops" (MPCer2's insect swarm, the shuttle idle). Native LE3 writes Loop=0 explicitly on 705 Sounds.
        if (Loop != 1)
        {
            NodeBase.ExtraProps ??= new PropBundle();
            NodeBase.ExtraProps.Props[PropIdV134.Loop] = PropBundle.FromInt(Loop);
        }
        if (LoopModMin != 0 || LoopModMax != 0)
        {
            NodeBase.ExtraRanges ??= new PropBundle();
            NodeBase.ExtraRanges.SetRangeInt(PropIdV134.Loop, LoopModMin, LoopModMax);
        }

        if (VolumeOverrides.TryGetValue(Id, out var volume)) NodeBase.Volume = volume;
        AttenuationOverrides.Apply(Id, NodeBase);

        NodeBase.WriteV134(w, remapBusId, isFxSupported);
        return w.ToArray();
    }
}
