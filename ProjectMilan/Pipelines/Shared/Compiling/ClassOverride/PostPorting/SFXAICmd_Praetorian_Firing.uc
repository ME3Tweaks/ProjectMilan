// Source: LE3, SFXPawn_Praetorian
// Initial decompilation: 9/7/2024 3:47:07 PM
// MILAN CHANGE - 12/15/2026 - Mgamerz
// Fix praetorian butt lasers
Class SFXAICmd_Praetorian_Firing extends SFXAICommand_Base_Combat within SFXAI_Praetorian;

var transient int FireCount;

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
        Outer.BeginDefaultCommand();
    }
}
public function Popped()
{
    Super.Popped();
    ResumeRetargeting();
    Outer.LastBlastTime = Outer.WorldInfo.GameTimeSeconds;
    Outer.ResetBlastInterval();
}
public function Pushed()
{
    Super.Pushed();
    Outer.Pawn.Velocity *= 0.0;
    Outer.Pawn.Acceleration *= 0.0;
    Outer.ResetBreachDamage();
}
public function bool IsTargetInFireArc()
{
    local Vector ToTarget;

    ToTarget = Normal(Outer.FireTarget.location - Outer.Pawn.location);
    if (NoZDot(ToTarget, Vector(Outer.Pawn.Rotation)) >= 0.939999998)
    {
        return TRUE;
    }
    return FALSE;
}
public final function bool FaceFireTarget()
{
    if (IsTargetInFireArc())
    {
        return FALSE;
    }
    Outer.Pawn.LockDesiredRotation(FALSE);
    Outer.SetDesiredRotation(Rotator(Outer.FireTarget.location - Outer.Pawn.location));
    return TRUE;
}
public final function ResumeRetargeting()
{
    Outer.SetTimer(0.5 + FRand() * 0.200000003, TRUE, 'SelectTarget', );
}
public final function bool CanSuppressTarget()
{
    local int EnemyIdx;

    if (Outer.FireTarget == None)
    {
        return FALSE;
    }
    if (Outer.InRange(Outer.FireTarget.location, Outer.EnemyDistance_Melee))
    {
        return FALSE;
    }
    if (Outer.m_oPushingPawn != None && Outer.WorldInfo.GameTimeSeconds - Outer.m_fLastPushTime < 5.0 && Outer.InRange(Outer.m_oPushingPawn.location, 500.0))
    {
        return FALSE;
    }
    EnemyIdx = Outer.GetEnemyIndex(Pawn(Outer.FireTarget));
    if (EnemyIdx >= 0 && Outer.TimeSinceEnemyVisible(EnemyIdx) < 3.0)
    {
        return TRUE;
    }
    return FALSE;
}

auto state Combat extends InCombat
{

Begin:
    if (Outer.FireTarget == None)
    {
        while (Outer.SelectTarget() == FALSE)
        {
            Outer.Sleep(1.0);
        }
    }
    if (Outer.IsInFiringMode() == FALSE && CanSuppressTarget())
    {
        Outer.MyBP.StartCustomAction(210);
        Outer.Sleep(Outer.PreBlastDelay);
    }
    while (FireCount < Outer.MaxBlastsToFire)
    {
        if (FireCount > 0)
        {
            Outer.Sleep(Outer.InterBlastDelay);
            Outer.SelectTarget();
        }
        if (CanSuppressTarget() == FALSE)
        {
            break;
        }
        Outer.ClearTimer('SelectTarget');
        if (FaceFireTarget())
        {
            Outer.FinishRotation();
        }
        if (FireCount <= 0 && SFXPawn_Praetorian(Outer.Pawn).bPossessed)
        {
            Outer.MyBP.StartCustomAction(207);
            Outer.Sleep(Outer.PostRocketDelay);
            if (CanSuppressTarget() == FALSE)
            {
                break;
            }
            if (FaceFireTarget())
            {
                Outer.FinishRotation();
            }
        }
        Outer.MyBP.StartCustomAction(206);
        FireCount++;
    }
    ResumeRetargeting();
    Outer.Sleep(0.200000003);
    Outer.BeginDefaultCommand();
    stop;
};

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
}
