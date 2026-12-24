// Source: LE3, SFXPawn_Praetorian
// Initial decompilation: 9/7/2024 3:47:07 PM
Class SFXAICmd_Base_Praetorian extends SFXAICmd_Base_Melee within SFXAI_Praetorian;

var transient int FireCount;
var transient bool bMeleed;

public function NotifyTakeHit(Controller instigatedBy, Vector HitLocation, int Damage, Class<DamageType> DamageType, Vector Momentum)
{
    Super(SFXAICommand).NotifyTakeHit(instigatedBy, HitLocation, Damage, DamageType, Momentum);
    Outer.BreachDamageTaken += float(Damage);
    Outer.SetTimer(Outer.BreachDamageResetDuration, FALSE, 'ResetBreachDamage', );
    if (Outer.BreachDamageTaken >= Outer.BreachDamageThreshold)
    {
        Outer.PlayBreachAction();
        Outer.ResetBreachDamage();
        Outer.ClearTimer('ResetBreachDamage');
    }
}
public function PeriodicMoveCheck()
{
    Super(SFXAICommand).PeriodicMoveCheck();
    if (Outer.ShouldFireBlast() || Outer.ShouldStartFlying() || CanLeap() || Outer.IsPraetorianInRange(Outer.EnemyDistance_Melee) && Outer.ShouldMelee(Outer.FireTarget))
    {
        Outer.MoveTarget = None;
        Outer.bReachedMoveGoal = TRUE;
    }
}
public function Pushed()
{
    Super(SFXAICommand_Base_Combat).Pushed();
    Outer.ResetBreachDamage();
}
public final function bool CanLeap()
{
    local Vector EndTrace;
    local Vector Extent;
    local BioPawn PawnTarget;
    
    PawnTarget = BioPawn(Outer.FireTarget);
    if (PawnTarget != None && Outer.WorldInfo.GameTimeSeconds - PawnTarget.GetAbilityTimeStamp(Outer.LeapAbilityName) <= Outer.GlobalLeapInterval)
    {
        return FALSE;
    }
    if (Outer.MyBP.IsValidTargetFor(Pawn(Outer.FireTarget).Controller) == FALSE)
    {
        return FALSE;
    }
    if (Outer.InRange(Outer.Enemy.location, Outer.EnemyDistance_Medium) == FALSE || Outer.InRange(Outer.Enemy.location, Outer.EnemyDistance_Short) == TRUE)
    {
        return FALSE;
    }
    EndTrace = Outer.FireTarget.location;
    EndTrace.Z += Outer.Pawn.CylinderComponent.CollisionHeight - PawnTarget.CylinderComponent.CollisionHeight;
    Extent = Outer.MyBP.GetCollisionExtent();
    Extent.Z *= 0.5;
    if (Outer.MyBP.FastTrace(EndTrace, Outer.MyBP.location, Extent, FALSE) == FALSE)
    {
        return FALSE;
    }
    return TRUE;
}

auto state Melee 
{
    
Begin:
    if (Outer.IsFlying())
    {
        Outer.MyBP.StartCustomAction(213);
    }
    else if (Outer.IsInFiringMode())
    {
        Outer.MyBP.StartCustomAction(211);
    }
    if (Outer.FireTarget == None)
    {
        while (Outer.SelectTarget() == FALSE)
        {
            Outer.Sleep(1.0);
        }
    }
    if (Outer.InRange(Outer.FireTarget.location, Outer.EnemyDistance_Melee) == FALSE || IsProtectedByCover(Pawn(Outer.FireTarget)))
    {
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
    if (Outer.ShouldFireBlast())
    {
        Outer.BeginCombatCommand(Class'SFXAICmd_Praetorian_Firing');
    }
    else if (Outer.ShouldStartFlying())
    {
        Outer.SetCombatMood(4);
    }
    else
    {
        if (CanLeap())
        {
            Outer.SetDesiredRotation(Rotator(Outer.FireTarget.location - Outer.Pawn.location));
            Outer.FinishRotation();
            Outer.MyBP.StartCustomAction(208);
            BioPawn(Outer.FireTarget).SetAbilityTimeStamp(Outer.LeapAbilityName);
        }
        bMeleed = FALSE;
        if (Outer.IsPraetorianInRange(Outer.EnemyDistance_Melee) && Outer.ShouldMelee(Outer.FireTarget))
        {
            Outer.SetDesiredRotation(Rotator(Outer.FireTarget.location - Outer.Pawn.location));
            Outer.FinishRotation();
            bMeleed = Outer.MyBP.StartCustomAction(FRand() > 0.5 ? 133 : 134);
        }
        Outer.LastMeleeTime = Outer.WorldInfo.GameTimeSeconds;
        // MILAN CHANGE - 12/18/2026 - Mgamerz
        // Scale by the target's sync kill chance modifier
        if (bMeleed && FRand() <= Outer.SyncKillChance * Class'SFXPawn'.static.GetSyncKillChanceModifierFor(Outer.FireTarget) && Outer.ShouldSyncMelee(Outer.FireTarget) && Outer.IsPraetorianInRange(Outer.EnemyDistance_Sync))
        {
            Outer.Sleep(Outer.PreSyncDelay);
            if (Outer.ShouldSyncMelee(Outer.FireTarget) && Outer.IsPraetorianInRange(Outer.EnemyDistance_Sync))
            {
                Outer.MyBP.StartCustomAction(135, BioPawn(Outer.FireTarget));
                Outer.LastSyncMeleeTime = Outer.WorldInfo.GameTimeSeconds;
            }
        }
        // END MILAN CHANGE
    }
    Outer.Sleep(0.200000003);
    goto 'Begin';
    stop;
};

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
}
