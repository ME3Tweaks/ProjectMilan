namespace BankConverter.Bnk.Hirc;

/// <summary>
/// eHircType values that are the same in v56 and v134. FxShareSet and FxCustom moved, see HircChunk
/// </summary>
public static class HircType
{
    public const byte State = 0x01;
    public const byte Sound = 0x02;
    public const byte Action = 0x03;
    public const byte Event = 0x04;
    public const byte RandomSequenceContainer = 0x05;
    public const byte SwitchContainer = 0x06;
    public const byte ActorMixer = 0x07;
    public const byte Bus = 0x08;
    public const byte LayerContainer = 0x09;
    public const byte MusicSegment = 0x0A;
    public const byte MusicTrack = 0x0B;
    public const byte Attenuation = 0x0E;
}
