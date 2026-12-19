// NEW to Milan - 12/18/2026 - Mgamerz
// Sync kill chance multiplier for a target - 1 for anything that isn't an SFXPawn
public static final function float GetSyncKillChanceModifierFor(Actor Target)
{
    local SFXPawn PawnTarget;
    
    PawnTarget = SFXPawn(Target);
    if (PawnTarget == None)
    {
        return 1.0;
    }
    return PawnTarget.GetSyncKillChanceModifier();
}
