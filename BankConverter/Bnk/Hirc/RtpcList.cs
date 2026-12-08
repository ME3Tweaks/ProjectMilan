namespace BankConverter.Bnk.Hirc;

public sealed class RtpcCurvePoint
{
    public float From, To;
    public uint Interp;
}

public sealed class RtpcEntry
{
    public uint RtpcId;
    public byte RtpcType; // v134 only; default 0 (GameParameter)
    public byte RtpcAccum; // v134 only; default 0 (None)
    public uint ParamId;
    public uint RtpcCurveId;
    public byte Scaling;
    public List<RtpcCurvePoint> Points = new();
}

/// <summary>SetInitialRTPC_CAkParameterNodeBase_.</summary>
public sealed class RtpcList
{
    /// <summary>
    /// v56 (&lt;=65) AkRTPC_ParameterID wire byte -&gt; the same semantic parameter's v134 wire byte.
    /// These are two independently-numbered enumerations of the same concept (confirmed via the real
    /// v56 engine, decompiled: CAkParameterNodeBase::SetInitialRTPC reads ParamId as a raw
    /// ReadBankData&lt;u32&gt;, and ME3Tweaks.Wwiser's own v56 reader truncates that to a byte and maps it
    /// through this exact table) - v134's byte is simply that parameter's ordinal position in the
    /// v134-era enum (ME3Tweaks.Wwiser.Model.Hierarchy.Enums.ParameterId.RtpcParameterId), which is a
    /// DIFFERENT numbering. Passing the raw v56 byte straight through un-translated (the previous
    /// behavior here) silently re-targets the RTPC at whatever v134 parameter happens to share that
    /// numeric ordinal - confirmed against a pristine reference bank on a real object: v56/pristine-v134
    /// both say BypassFX0 (wire byte 0x18=24), but passing 24 straight through made our own v134 output
    /// say Positioning_Divergence_Center_PCT instead (v134's own ordinal 24) - a real semantic RTPC
    /// hijack, not a display quirk.
    /// </summary>
    private static readonly Dictionary<byte, byte> V56ToV134ParamId = new()
    {
        { 0x00, 0 },  // Volume
        { 0x01, 1 },  // LFE
        { 0x02, 2 },  // Pitch
        { 0x03, 3 },  // LPF
        { 0x04, 15 }, // PlayMechanismSpecialTransitionsValue
        { 0x08, 17 }, // Priority
        { 0x09, 16 }, // MaxNumInstances
        { 0x0A, 0x50 }, // Positioning_Radius_LPF
        { 0x0B, 24 }, // Positioning_Divergence_Center_PCT
        { 0x0C, 25 }, // Positioning_Cone_Attenuation_ON_OFF
        { 0x0D, 26 }, // Positioning_Cone_Attenuation
        { 0x0E, 27 }, // Positioning_Cone_LPF
        { 0x14, 18 }, // Position_PAN_X_2D (v56: Position_PAN_RL)
        { 0x15, 19 }, // Position_PAN_Y_2D (v56: Position_PAN_FR)
        { 0x16, 0x51 }, // Positioning_Radius_SIM_ON_OFF
        { 0x17, 0x52 }, // Positioning_Radius_SIM_Attenuation
        { 0x18, 29 }, // BypassFX0
        { 0x19, 30 }, // BypassFX1
        { 0x1A, 31 }, // BypassFX2
        { 0x1B, 32 }, // BypassFX3
        { 0x1C, 33 }, // BypassAllFX
        { 0x1D, 8 },  // FeedbackVolume
        { 0x1E, 9 },  // FeedbackLowpass
        { 0x1F, 10 }, // FeedbackPitch
    };

    public List<RtpcEntry> Entries = new();

    public static RtpcList ReadV56(BankReader r)
    {
        var list = new RtpcList();
        var count = r.U16();
        for (var i = 0; i < count; i++)
        {
            var e = new RtpcEntry
            {
                RtpcId = r.U32(),
                ParamId = r.U32(),
                RtpcCurveId = r.U32(),
                Scaling = r.U8(),
            };
            var pointCount = r.U16();
            for (var p = 0; p < pointCount; p++)
            {
                e.Points.Add(new RtpcCurvePoint { From = r.F32(), To = r.F32(), Interp = r.U32() });
            }
            list.Entries.Add(e);
        }
        return list;
    }

    /// <summary>
    /// translateParamId: true for every RtpcList attached to a CAkParameterNodeBase-derived object
    /// (Sound/ActorMixer/etc via NodeBaseParams, Bus, LayerContainer) or CAkAttenuation - all of these
    /// target the shared AkRTPC_ParameterID node-property enum (Volume/Pitch/LPF/Cone*/etc), which is
    /// numbered differently between v56 and v134 (see V56ToV134ParamId doc above) and must be translated.
    /// Pass false only for CAkFxBase's own RtpcList (FxBase.cs) - an FX's RTPC subscriptions target that
    /// specific plugin's own internal parameter indices (e.g. Parametric EQ's Band1Gain/Freq/Q), a
    /// completely unrelated numbering with no v56/v134 version skew of its own. Running a raw plugin
    /// param index through the node-property translation table silently reassigns it to whatever
    /// unrelated node property happens to share that ordinal - confirmed as the real cause of a
    /// CAkParameterEQFXParams::SetParam "unknown parameter" AKASSERT/crash under the Debug Wwise build.
    /// </summary>
    public void WriteV134(BankWriter w, bool translateParamId = true)
    {
        w.U16((ushort)Entries.Count);
        foreach (var e in Entries)
        {
            w.U32(e.RtpcId);
            w.U8(e.RtpcType);
            w.U8(e.RtpcAccum);
            var v134ParamId = translateParamId && V56ToV134ParamId.TryGetValue((byte)e.ParamId, out var mapped) ? mapped : (byte)e.ParamId;
            w.Var(v134ParamId);
            w.U32(e.RtpcCurveId);
            w.U8(e.Scaling);
            w.U16((ushort)e.Points.Count);
            foreach (var p in e.Points)
            {
                w.F32(p.From);
                w.F32(CurveScaling.ToV134(e.Scaling, p.To));
                w.U32(p.Interp);
            }
        }
    }
}

/// <summary>
/// v56 -> v134 curve Y-value conversion by AkCurveScaling byte (RTPC and attenuation curves)
/// </summary>
public static class CurveScaling
{
    public static float ToV134(byte scaling, float v56Value) => scaling switch
    {
        // dB_96_3: v56 stores 96.3 * (linear gain - 1), v134 stores linear gain - 1. Shared ShareSet 394717770
        // converts to native LE3's exact values (-0.7488 / -0.6452 = -12 / -9 dB)
        2 => v56Value / 96.3f,
        // Log: the v134 engine applies 10^stored (Ghidra, Debug Wwise build: CAkConversionTable::ApplyCurveScaling
        // -> AkMath::ScalingFromLog -> FastPow10), so store log10(v56). Matches the rest point (log10(20)) of 4
        // pristine LE3 Pitch curves. Non-positive input falls back to 0 (neutral 1x) instead of NaN
        3 => v56Value > 0 ? MathF.Log10(v56Value) : 0f,
        _ => v56Value,
    };

    /// <summary>
    /// Decibels to a v56 dB_96_3 curve value, for converter-authored curves. v134 interpolates these in linear
    /// gain, so a dB slope needs several points
    /// </summary>
    public static float DbToV56(float db) => db <= -96.3f ? -96.3f : 96.3f * (MathF.Pow(10f, db / 20f) - 1f);
}
