public exec function RestartFromWave(int nWave)
{
    // MILAN CHANGE - 11/28/2026 - Mgamerz
    if (!CanUseCheat(GetFuncName()))
    {
        return;
    }
    // END MILAN CHANGE
    SFXWaveCoordinator_HordeOperation(SFXGRI(Outer.WorldInfo.GRI).WaveCoordinator).GoToWave(nWave);
}
