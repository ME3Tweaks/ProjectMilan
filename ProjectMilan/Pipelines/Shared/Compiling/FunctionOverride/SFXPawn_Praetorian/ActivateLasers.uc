// MILAN CHANGE - 12/15/2026 - Mgamerz
// Praetorian can't fire outside the facing cone, which stops "butt lasers"
public simulated function ActivateLasers()
{
    local int idx;
    local SFXAI_Praetorian AI;
    local Vector SocketLoc;
    local Vector Start;
    local Vector End;
    local Vector HitLocation;
    local Vector HitNormal;
    local Vector ToTarget;
    local Rotator SocketRot;
    local Rotator AimRot;
    local SFXPawn_Player P;
    local Vector BeamLoc;
    local SFXPraetorianBeamDummy Dummy;

    AI = SFXAI_Praetorian(Controller);
    if (AI != None && Role == ENetRole.ROLE_Authority)
    {
        LaserTarget = AI.FireTarget;
        if (LaserTarget == None)
        {
            return;
        }
        AI.AimOverrideLoc = LaserTarget.location;
    }
    if (LaserTarget == None)
    {
        return;
    }
    CachedLaserTargetLocation = LaserTarget.location;
    LastLaserTime = WorldInfo.GameTimeSeconds;
    ToTarget = Normal(CachedLaserTargetLocation - location);
    if (NoZDot(ToTarget, Vector(Rotation)) < 0.699999988)
    {
        AimRot = Rotator(ToTarget);
        AimRot.Yaw = Rotation.Yaw;
        ToTarget = Vector(AimRot);
    }
    for (idx = 0; idx < ActiveLasers.Length; idx++)
    {
        ActiveLasers[idx].BeamPSC.SetActive(TRUE);
        if (Mesh.GetSocketWorldLocationAndRotation(ActiveLasers[idx].Socket, SocketLoc, SocketRot))
        {
            Start = SocketLoc + ToTarget * StartOffset;
            End = Start;
            End.Z -= CylinderComponent.CollisionHeight * 2.5;
            if (Trace(HitLocation, HitNormal, End, Start, FALSE, , , ) == None)
            {
                HitLocation = End;
            }
            ActiveLasers[idx].CurrentLoc = HitLocation;
            ActiveLasers[idx].BeamPSC.SetVectorParameter('Impact', HitLocation);
            if (ActiveLasers[idx].WwiseComp == None)
            {
                Dummy = Spawn(Class'SFXPraetorianBeamDummy', Self, 'Dummy');
                ActiveLasers[idx].BeamDummy = Dummy;
                ActiveLasers[idx].WwiseComp = Class'WwiseAudioComponent'.static.CreateComponentFromScript(Dummy);
                ActiveLasers[idx].WwiseComp.bUseOwnerLocation = FALSE;
            }
            if (ActiveLasers[idx].WwiseComp != None)
            {
                ActiveLasers[idx].WwiseComp.SetLocation(HitLocation);
                ActiveLasers[idx].WwiseComp.Play(LaserSound);
            }
            End = SocketLoc + ToTarget * EndOffset;
            ActiveLasers[idx].EndLoc = End;
        }
        if (Role == ENetRole.ROLE_Authority)
        {
            BeamLoc = ActiveLasers[idx].CurrentLoc;
            foreach WorldInfo.AllPawns(Class'SFXPawn_Player', P)
            {
                Start = HitLocation + vect(0.0, 0.0, 50.0);
                if (P != None && P.IsDead() == FALSE && P.PointCheckComponent(P.CylinderComponent, BeamLoc, BeamDamageExtent) && FastTrace(P.location, Start, , ))
                {
                    P.TakeRadiusDamage(Controller, BeamDamage, BeamDamageExtent.X, Class'SFXDamageType_PraetorianLaser', 5.0, location, TRUE, Self);
                }
            }
            ActiveLasers[idx].LastImpact = ActiveLasers[idx].CurrentLoc;
        }
    }
    ActiveLasers[0].TickCount = 1;
    ActiveLasers[1].TickCount = 0;
}
