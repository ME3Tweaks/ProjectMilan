public exec function KickServer()
{
    local SFXPRIMP PRIMP;
    local SFXPlayerControllerMP PC;
    local SFXPlayerControllerMP localPC;
    
    // MILAN CHANGE - 11/28/2026 - Mgamerz
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    // END MILAN CHANGE
    localPC = SFXPlayerControllerMP(BioWorldInfo(Outer.WorldInfo).GetLocalPlayerController());
    PRIMP = SFXPRIMP(SFXPawn(localPC.Pawn).PlayerReplicationInfo);
    foreach Outer.WorldInfo.AllControllers(Class'SFXPlayerControllerMP', PC)
    {
        if (PC != None && PC != localPC)
        {
            PC.ClientKickPlayer(PRIMP.UniqueId);
            return;
        }
    }
}
