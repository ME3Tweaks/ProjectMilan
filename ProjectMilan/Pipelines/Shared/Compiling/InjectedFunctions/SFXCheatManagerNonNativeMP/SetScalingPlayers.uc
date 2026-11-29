// NEW TO MILAN 11/27/2026 - Mgamerz
// Debug command for testing scaling
public exec function SetScalingPlayers(int Count)
{
    local SFXWaveCoordinator_HordeOperation Coord;
    
    if (Outer.WorldInfo.NetMode == ENetMode.NM_Client)
    {
        LogInternal(GetFuncName() @ "only works on the host", );
        return;
    }
    if (SFXGRI(Outer.WorldInfo.GRI) == None)
    {
        return;
    }
    Coord = SFXWaveCoordinator_HordeOperation(SFXGRI(Outer.WorldInfo.GRI).WaveCoordinator);
    if (Coord == None)
    {
        LogInternal(GetFuncName() @ "found no horde wave coordinator", );
        return;
    }
    if (!Coord.IsNonPublicMatch())
    {
        LogInternal(GetFuncName() @ "only works in private and friends games", );
        return;
    }
    Coord.DebugScalingPlayers = Clamp(Count, 0, 16);
    LogInternal(GetFuncName() @ "scaling players set to" @ Coord.DebugScalingPlayers, );
}
