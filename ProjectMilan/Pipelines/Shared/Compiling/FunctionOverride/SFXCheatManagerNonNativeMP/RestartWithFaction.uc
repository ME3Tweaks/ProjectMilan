public exec function RestartWithFaction(string Faction)
{
    local int idx;
    local SFXOnlineGameSettings.MPEnemyInfo Info;
    local string WaveClassName;
    local Class<SFXWave> HordeClass;
    
    // MILAN CHANGE - 11/28/2026 - Mgamerz
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    // END MILAN CHANGE
    for (idx = 0; idx < Class'SFXOnlineGameSettings'.default.EnemyTypes.Length; idx++)
    {
        Info = Class'SFXOnlineGameSettings'.default.EnemyTypes[idx];
        if (InStr(Info.WaveClass, Faction, FALSE, TRUE, ) != -1)
        {
            WaveClassName = Info.WaveClass;
            break;
        }
    }
    if (WaveClassName != "")
    {
        HordeClass = Class<SFXWave>(FindObject(WaveClassName, Class'Class'));
        if (HordeClass == None)
        {
            HordeClass = Class<SFXWave>(Class'SFXEngine'.static.GetSeekFreeObject(WaveClassName, Class'Class'));
        }
    }
    if (HordeClass == None)
    {
        Outer.ClientMessage(GetFuncName() @ "could not find valid class for specified faction '" $ Faction $ "'");
        return;
    }
    Outer.ClientMessage("Switching active faction to " $ HordeClass);
    SFXWaveCoordinator_HordeOperation(SFXGRI(Outer.WorldInfo.GRI).WaveCoordinator).GenerateHordeWaveList(HordeClass);
    RestartFromCheckpoint();
}
