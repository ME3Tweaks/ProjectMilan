public simulated function OnShieldBreached()
{
    if (CurrentBleedoutState == EBleedoutState.BleedOutState_None)
    {
        CurrentBleedoutState = EBleedoutState.BleedOutState_InBleedOut;
        if (ModuleOwner.WorldInfo.GameTimeSeconds - LastShieldGateTime >= MinShieldGateInterval)
        {
            StartBleedOut();
            LastShieldGateTime = ModuleOwner.WorldInfo.GameTimeSeconds;
        }
        // MILAN CHANGE - 12/15/2026 - Mgamerz
        // Too soon for another shield gate, still show the bleedout screen
        else if (SFXModule_DamagePlayer(Self) != None)
        {
            SFXModule_DamagePlayer(Self).StartBleedoutFX();
        }
        // END MILAN CHANGE
    }
}
