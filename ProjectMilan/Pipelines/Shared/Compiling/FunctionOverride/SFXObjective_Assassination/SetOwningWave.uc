// MILAN CHANGE - 11/28/2026 - Mgamerz
// Adds one assassination target per scaling tier
public simulated function SetOwningWave(SFXWave_Operation NewOwner)
{
    local SFXWaveCoordinator_HordeOperation Coord;
    
    Super(SFXOperationObjective).SetOwningWave(NewOwner);
    // MILAN CHANGE - 11/28/2026 - Mgamerz
    // One extra target per scaling tier
    if (OwnerWave != None)
    {
        Coord = SFXWaveCoordinator_HordeOperation(OwnerWave.WaveCoordinator);
        if (Coord != None)
        {
            NumTargetsToKill = default.NumTargetsToKill + Coord.GetScalingTier(Coord.ScalingPlayers);
            LogInternal("[SCALING] Assassination targets" @ NumTargetsToKill @ "for players" @ Coord.ScalingPlayers, );
        }
    }
    // END MILAN CHANGE
    if (Role != ENetRole.ROLE_Authority && bWaitingForWave && OwnerWave != None)
    {
        bWaitingForWave = FALSE;
        NumTargetsKilled = int(ReplicatedAssassinationTargetInfo.NumTargetsKilled);
        DamageReductionBonus = ReplicatedAssassinationTargetInfo.DamageReductionBonus;
        SetCurrentTarget(ReplicatedAssassinationTargetInfo.CurrentTarget);
        SFXPlayerController(WorldInfo.GetALocalPlayerController()).SetScoreHudObjectiveProgress(float(NumTargetsKilled) / float(NumTargetsToKill));
    }
}