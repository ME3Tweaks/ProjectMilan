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
        Outer.m_bClearVelocityAfterMove = FALSE;
        Class'SFXAICmd_MoveToGoal'.static.MoveToGoal(Outer, Outer.FireTarget, Outer.MeleeMoveOffset, FALSE, FALSE);
    }
    else if (Outer.Pawn.FastTrace(Outer.FireTarget.location, Outer.Pawn.location, Outer.Pawn.GetCollisionExtent() * 0.25, ) == FALSE)
    {
        Outer.AILog_Internal("No LOS to enemy, moving...", 'Combat');
        Outer.m_bClearVelocityAfterMove = FALSE;
        Class'SFXAICmd_MoveToGoal'.static.MoveToGoal(Outer, Outer.FireTarget, Outer.MeleeMoveOffset, FALSE, FALSE);
    }
    else
    {
        Outer.bReachedMoveGoal = TRUE;
    }
    if (Outer.bReachedMoveGoal)
    {
        if (CanCharge())
        {
            BioPawn(Outer.FireTarget).SetAbilityTimeStamp(Outer.ChargeAbilityName);
            Outer.MyBP.StartCustomAction(151);
            if (Outer.ShouldRoar(TRUE))
            {
                Outer.SetDesiredRotation(Rotator(Outer.FireTarget.location - Outer.Pawn.location));
                Outer.FinishRotation();
                Outer.Roar();
            }
        }
        if (Outer.IsBruteInRange(Outer.EnemyDistance_Melee) && Outer.ShouldMelee(Outer.FireTarget))
        {
            Outer.SetDesiredRotation(Rotator(Outer.FireTarget.location - Outer.Pawn.location));
            Outer.FinishRotation();
            bMeleed = Outer.MyBP.StartCustomAction(FRand() > 0.5 ? 133 : 134);
        }
        Outer.LastMeleeTime = Outer.WorldInfo.GameTimeSeconds;
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        // Scale by the target's sync kill chance modifier
        if (bMeleed && FRand() <= Outer.SyncKillChance * Class'SFXPawn'.static.GetSyncKillChanceModifierFor(Outer.FireTarget) && Outer.ShouldSyncMelee(Outer.FireTarget) && Outer.IsBruteInRange(Outer.EnemyDistance_SyncMelee))
        {
            Outer.Sleep(0.5);
            if (Outer.ShouldSyncMelee(Outer.FireTarget) && Outer.IsBruteInRange(Outer.EnemyDistance_SyncMelee))
            {
                Outer.MyBP.StartCustomAction(135, BioPawn(Outer.FireTarget));
                Outer.LastSyncMeleeTime = Outer.WorldInfo.GameTimeSeconds;
            }
        }
        // END MILAN CHANGE
        if (Outer.InRange(Outer.FireTarget.location, Outer.EnemyDistance_Short) && Outer.ShouldMelee(Outer.FireTarget))
        {
            bMeleed = FALSE;
            Outer.Sleep(0.100000001);
            goto 'Begin';
        }
    }
    else
    {
        Outer.AILog_Internal("Failed to find path to attack enemy");
    }
    Outer.BeginDefaultCommand();
    stop;
};
