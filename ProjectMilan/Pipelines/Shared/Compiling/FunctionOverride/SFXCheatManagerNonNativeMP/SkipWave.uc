// MILAN CHANGE - 12/07/2026 - Mgamerz
// Public games can only skip once the enemy budget is spent
// This isn't gated like others as this can be used to skip a broken enemy that would otherwise softlock
public exec function SkipWave()
{
    local SFXWave_Horde HordeWave;
    
    // MILAN CHANGE - 12/07/2026 - Mgamerz
    if (SFXPlayerControllerMP(Outer) == None || !SFXPlayerControllerMP(Outer).IsCheatAllowed())
    {
        HordeWave = SFXWave_Horde(SFXGRI(Outer.WorldInfo.GRI).WaveCoordinator.GetWaveOfType('SFXWave_Horde'));
        if (HordeWave == None || HordeWave.EnemyBudgetRemaining())
        {
            return;
        }
    }
    // END MILAN CHANGE
    SFXGRI(Outer.WorldInfo.GRI).WaveCoordinator.FinishActiveWaves();
}
