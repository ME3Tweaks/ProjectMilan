// MILAN CHANGE - 12/18/2026 - Mgamerz
// Sync kill roll scaled by the target's modifier
auto state Melee 
{
    
Begin:
    if (Outer.FireTarget == None)
    {
        Outer.AILog_Internal("Lost enemy.  Re-acquiring target", 'Combat');
        while (Outer.SelectTarget() == FALSE)
        {
            Outer.Sleep(1.0);
        }
    }
    if (Outer.InRange(Outer.FireTarget.location, Outer.EnemyDistance_Melee) == FALSE || IsProtectedByCover(Pawn(Outer.FireTarget)))
    {
        Outer.AILog_Internal("Enemy not in range or can't melee effectively (target protected by cover)", 'Combat');
        SetupTimeout();
        Class'SFXAICmd_MoveToGoal'.static.MoveToGoal(Outer, Outer.FireTarget, Outer.MeleeMoveOffset, , FALSE);
    }
    else if (Outer.Pawn.FastTrace(Outer.FireTarget.location, Outer.Pawn.location, , ) == FALSE)
    {
        Outer.AILog_Internal("No LOS to enemy, moving...", 'Combat');
        Class'SFXAICmd_MoveToGoal'.static.MoveToGoal(Outer, Outer.FireTarget, Outer.MeleeMoveOffset, , FALSE);
    }
    else
    {
        Outer.bReachedMoveGoal = TRUE;
    }
    if (Outer.ShouldTeleport())
    {
        ResetTeleportData();
        do {
            if (TeleportCount > 0)
            {
                Outer.Sleep(FRand());
            }
            Outer.Focus = Outer.FireTarget;
            Outer.MyBP.StartCustomAction(172);
            TeleportCount++;
        } until (TeleportCount >= Outer.MaxTeleports || IsInBansheeMeleeRange() || Outer.bReachedMoveGoal == FALSE || HasTeleportFailed());
        Outer.CachedPath.Length = 0;
        Outer.Sleep(0.5);
        Outer.LastTeleportTime = Outer.WorldInfo.GameTimeSeconds;
        if (Outer.MyBP.bHidden)
        {
            Outer.MyBP.SetHidden(FALSE);
        }
    }
    if (Outer.bReachedMoveGoal)
    {
        if (IsInBansheeMeleeRange())
        {
            // MILAN CHANGE - 12/18/2026 - Mgamerz
            // Scale by the target's sync kill chance modifier
            if (FRand() <= Outer.SyncKillChance * Class'SFXPawn'.static.GetSyncKillChanceModifierFor(Outer.FireTarget) && Outer.ShouldSyncMelee(Outer.FireTarget))
            {
                Outer.SetDesiredRotation(Rotator(Outer.FireTarget.location - Outer.Pawn.location));
                Outer.FinishRotation();
                if (IsInBansheeMeleeRange() && Outer.ShouldSyncMelee(Outer.FireTarget))
                {
                    Outer.MyBP.StartCustomAction(135, Pawn(Outer.FireTarget));
                    Outer.LastSyncMeleeTime = Outer.WorldInfo.GameTimeSeconds;
                }
            }
            else if (Outer.ShouldMelee(Outer.FireTarget))
            {
                Outer.SetDesiredRotation(Rotator(Outer.FireTarget.location - Outer.Pawn.location));
                Outer.FinishRotation();
                Outer.MyBP.StartCustomAction(133);
                Outer.LastMeleeTime = Outer.WorldInfo.GameTimeSeconds;
            }
            // END MILAN CHANGE
        }
    }
    else
    {
        Outer.AILog_Internal("Failed to find path to attack enemy");
    }
    Outer.Sleep(0.200000003);
    goto 'Begin';
    stop;
};
