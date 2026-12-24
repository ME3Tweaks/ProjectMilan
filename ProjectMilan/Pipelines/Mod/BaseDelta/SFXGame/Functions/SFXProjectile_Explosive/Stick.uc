// MILAN CHANGE - 12/04/2026 - Mgamerz
// Sticky grenade is not affected by unscoped sniper damage penalty
public simulated function bool Stick(Actor Other, Object.Vector HitLocation, Object.Vector HitNormal, int BoneIdx, optional int Reaction)
{
    local bool bStuckToPawn;
    local BioPawn oPawn;
    local Object.Rotator BoneRot;
    local Name BoneName;
    local Actor.ImpactInfo Impact;
    local SFXWeapon Weapon;
    local Actor.TraceHitInfo HitInfo;
    local bool bFakeZoom;

    bStopAiming = TRUE;
    SetHardAttach(TRUE);
    oPawn = BioPawn(Other);
    Weapon = SFXWeapon(ProjectileOwner);
    if (Weapon != None)
    {
        Impact.HitActor = Other;
        Impact.HitLocation = HitLocation;
        Impact.HitNormal = HitNormal;
        Impact.RayDir = -HitNormal;
        // MILAN CHANGE - Treat the weapon as zoomed for power projectile impacts (hackjob)
        bFakeZoom = SFXProjectile_PowerCustomAction(Self) != None && !Weapon.bIsZoomed;
        if (bFakeZoom)
        {
            Weapon.bIsZoomed = TRUE;
        }
        Weapon.OnWeaponImpact(Weapon, Impact);
        if (bFakeZoom)
        {
            Weapon.bIsZoomed = FALSE;
        }
        // END MILAN CHANGE
    }
    Velocity = vect(0.0, 0.0, 0.0);
    Acceleration = vect(0.0, 0.0, 0.0);
    if (oPawn != None)
    {
        if (StickShieldImpactSound != None && oPawn.HasAnyShieldResistance())
        {
            if (Instigator != None && Instigator.IsHumanControlled() && Instigator.IsLocallyControlled() || NPStickShieldImpactSound == None)
            {
                SFXGRI(WorldInfo.GRI).PlayTransientSound(StickShieldImpactSound, HitLocation);
            }
            else
            {
                SFXGRI(WorldInfo.GRI).PlayTransientSound(NPStickShieldImpactSound, HitLocation);
            }
        }
        else if (Instigator != None && Instigator.IsHumanControlled() && Instigator.IsLocallyControlled() || NPStickPawnImpactSound == None)
        {
            SFXGRI(WorldInfo.GRI).PlayTransientSound(StickPawnImpactSound, HitLocation);
        }
        else
        {
            SFXGRI(WorldInfo.GRI).PlayTransientSound(NPStickPawnImpactSound, HitLocation);
        }
        BoneName = oPawn.Mesh.GetBoneName(BoneIdx);
        SetLocation(oPawn.Mesh.GetBoneLocation(BoneName), );
        BoneRot = QuatToRotator(oPawn.Mesh.GetBoneQuaternion(BoneName));
        SetBase(oPawn, , oPawn.Mesh, BoneName);
        SetRelativeLocation(HitLocation - oPawn.Mesh.GetBoneLocation(BoneName) << BoneRot);
        SetCollision(FALSE, FALSE, );
        if (Role != ENetRole.ROLE_Authority)
        {
            oPawn.ClientPlayAnimatedReaction(Reaction);
        }
        bStuckToPawn = TRUE;
    }
    else
    {
        if (Instigator != None && Instigator.IsHumanControlled() && Instigator.IsLocallyControlled() || NPStickEnvironmentImpactSound == None)
        {
            SFXGRI(WorldInfo.GRI).PlayTransientSound(StickEnvironmentImpactSound, HitLocation);
        }
        else
        {
            SFXGRI(WorldInfo.GRI).PlayTransientSound(NPStickEnvironmentImpactSound, HitLocation);
        }
        SetLocation(HitLocation, );
        if (Other != None && StaticMeshCollectionActor(Other) == None)
        {
            SetBase(Other, , , );
        }
    }
    bStuck = TRUE;
    StuckTo = Other;
    if (Role != ENetRole.ROLE_Authority)
    {
        DoStickImpact(Other, HitLocation, HitNormal, HitInfo);
    }
    return bStuckToPawn;
}
