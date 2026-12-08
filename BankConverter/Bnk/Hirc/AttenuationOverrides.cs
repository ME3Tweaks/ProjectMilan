namespace BankConverter.Bnk.Hirc;

// ME3 -> LE3 specific fixes
// Node -> converter-authored attenuation it should use instead of the one it has or inherits
// Added to the bank alongside the node
public static class AttenuationOverrides
{
    // Milan_Vorcha_OverCoverGrab_Atten. The grabber's listener is within ~3 of their own neck, so full volume to 5
    private static readonly Attenuation VorchaOverCoverGrab = Attenuation.Falloff(934784543,
        (0f, 0f), (5f, 0f), (10f, -10f), (15f, -20f), (20f, -35f), (25f, -55f), (30f, -96.3f));

    private static readonly Dictionary<uint, Attenuation> ByNode = new()
    {
        // Wwise_Crt_DLC_MP2_Vorcha
        // Bank's Log3 curves hold near full volume for most of their range
        [132543869] = VorchaOverCoverGrab, // Play_crt_vorcha_overcover_grab switch
        // Play_pwr_vorcha_maul, both Pawn_Is_Player branches
        [1015568276] = VorchaOverCoverGrab, // nonplayer -   394717770 is a shared ShareSet
        [118002038] = VorchaOverCoverGrab, // player layer - listener-relative path, constant 0 dB to 100
        [980136663] = VorchaOverCoverGrab, // player layer - listener-relative path, constant 0 dB to 100
    };

    public static Attenuation? For(uint nodeId) => ByNode.GetValueOrDefault(nodeId);

    /// <summary>
    /// Replaces the node's positioning with emitter positioning on its override attenuation, if it has one
    /// </summary>
    public static void Apply(uint nodeId, NodeBaseParams nodeBase)
    {
        if (For(nodeId) is { } attenuation)
        {
            nodeBase.Positioning = PositioningParams.GameDefined3D(attenuation.Id);
        }
    }
}
