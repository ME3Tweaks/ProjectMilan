// Source: LE3, SFXPawn_Scion
// Initial decompilation: 9/7/2024 3:46:44 PM
Class SFXAICmd_Scion_Melee extends SFXAICmd_Base_Melee within SFXAI_Scion;

var transient bool bMeleed;

public function NotifyTakeHit(Controller instigatedBy, Vector HitLocation, int Damage, Class<DamageType> DamageType, Vector Momentum)
{
    Super(SFXAICommand).NotifyTakeHit(instigatedBy, HitLocation, Damage, DamageType, Momentum);
    Outer.BreachDamageTaken += float(Damage);
    Outer.SetTimer(Outer.BreachDamageResetDuration, FALSE, 'ResetBreachDamage', );
    if (Outer.BreachDamageTaken >= Outer.BreachDamageThreshold)
    {
        if (Outer.MyBP.StartCustomAction(207))
        {
            Outer.MyBP.ReplicateAnimatedReaction(Outer.MyBP.CurrentCustomAction);
        }
        Outer.ResetBreachDamage();
        Outer.ClearTimer('ResetBreachDamage');
        Outer.BeginDefaultCommand();
    }
}
public function PeriodicMoveCheck()
{
    Super(SFXAICommand).PeriodicMoveCheck();
    if (Outer.IsScionInRange(Outer.EnemyDistance_Melee) && Outer.ShouldMelee(Outer.FireTarget))
    {
        Outer.MoveGoal = None;
        Outer.bReachedMoveGoal = TRUE;
    }
}

auto state Melee 
{
    
Begin:
    if (Outer.FireTarget == None)
    {
        while (Outer.SelectTarget() == FALSE)
        {
            Outer.Sleep(1.0);
        }
    }
    if (Outer.InRange(Outer.FireTarget.location, Outer.EnemyDistance_Melee) == FALSE || IsProtectedByCover(Pawn(Outer.FireTarget)))
    {
        SetupTimeout();
        Outer.m_bClearVelocityAfterMove = FALSE;
        Class'SFXAICmd_MoveToGoal'.static.MoveToGoal(Outer, Outer.FireTarget, Outer.MeleeMoveOffset, FALSE, FALSE);
    }
    else if (Outer.Pawn.FastTrace(Outer.FireTarget.location, Outer.Pawn.location, Outer.Pawn.GetCollisionExtent() * 0.25, ) == FALSE)
    {
        Outer.m_bClearVelocityAfterMove = FALSE;
        Class'SFXAICmd_MoveToGoal'.static.MoveToGoal(Outer, Outer.FireTarget, Outer.MeleeMoveOffset, FALSE, FALSE);
    }
    else
    {
        Outer.bReachedMoveGoal = TRUE;
    }
    if (Outer.bReachedMoveGoal)
    {
        if (Outer.IsScionInRange(Outer.EnemyDistance_Melee) && Outer.ShouldMelee(Outer.FireTarget))
        {
            Outer.SetDesiredRotation(Rotator(Outer.FireTarget.location - Outer.Pawn.location));
            Outer.FinishRotation();
            bMeleed = Outer.MyBP.StartCustomAction(133);
        }
        Outer.LastMeleeTime = Outer.WorldInfo.GameTimeSeconds;
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        // Scale by the target's sync kill chance modifier
        if (bMeleed && FRand() <= Outer.SyncKillChance * Class'SFXPawn'.static.GetSyncKillChanceModifierFor(Outer.FireTarget) && Outer.ShouldSyncMelee(Outer.FireTarget) && Outer.IsScionInRange(Outer.EnemyDistance_SyncMelee))
        {
            Outer.Sleep(0.200000003);
            if (Outer.ShouldSyncMelee(Outer.FireTarget) && Outer.IsScionInRange(Outer.EnemyDistance_SyncMelee))
            {
                Outer.MyBP.StartCustomAction(135, BioPawn(Outer.FireTarget));
                Outer.LastSyncMeleeTime = Outer.WorldInfo.GameTimeSeconds;
            }
        }
        // END MILAN CHANGE
    }
    Outer.BeginDefaultCommand();
    stop;
};

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
}
