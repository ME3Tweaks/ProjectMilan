// NEW to MILAN - 11/19/2026 - Mgamerz
// Consumable Flamethrower
Class SFXWeapon_Heavy_ConsumableFirestorm extends SFXWeapon_Heavy_Flamethrower_Player
    placeable
    config(Weapon);

// Afterburn, fire priming and heat stagger
struct FirestormHeat 
{
    var BioPawn Target;
    var float Heat;
    var float LastHitTime;
    var bool bLoggedStaggerFailure;
};
// Burning ground left by the flame
struct FirestormGroundFire 
{
    var Object.Vector FireLocation;
    var byte Id;
};

var transient SFXPowerCustomActionMP_Consumable_Rocket Power;
var transient int FireSerial;
var transient array<FirestormHeat> HeatTargets;
var transient bool bConeHitting;
var config float ConeHalfAngle;
var config int MaxConeTargets;
var config float ConeDamageScale;
var Name BurnCategory;
var config float BurnDamagePerSecond;
var config float BurnDuration;
var config float PrimeDuration;
var config float PrimeRank;
var config float StaggerHeat;
var config float LargeStaggerHeat;
var config float HeatHitWindow;
var config float HeatDecayPerSecond;
var config int RoundsPerShot;
var config float ConeInterval;
var transient float LastConeTime;
var transient int ConeShots;
var repnotify FirestormGroundFire GroundFires[6];
var transient float GroundFireExpiry[6];
var transient byte NextGroundFireId;
var transient float LastGroundFireTime;
var transient Object.Guid GroundFireGuids[6];
var transient byte ShownGroundFireIds[6];
var RvrClientEffectInterface CE_GroundFire;
var Name GroundBurnCategory;
var Name GroundFireCategory;
var config float GroundFireRadius;
var config float GroundFireDuration;
var config float GroundFireSpawnInterval;
var config float GroundFireSpacing;
var config float GroundFireDropHeight;
var config float GroundFireTickInterval;
var config int GroundFireGlobalMax;
var config float GroundFireDamagePerSecond;
var config float GroundBurnDamagePerSecond;
var config float GroundBurnDuration;
var config float GroundFlinchCooldown;

private final simulated function SFXPowerCustomActionMP_Consumable_Rocket GetAmmoPower()
{
    local SFXPawn_Player Player;
    
    if (Power == None && (Role == ENetRole.ROLE_Authority || Instigator != None && Instigator.IsLocallyControlled()))
    {
        Player = SFXPawn_Player(Instigator);
        if (Player != None)
        {
            Power = SFXPowerCustomActionMP_Consumable_Rocket(Player.FindPower('SFXPowerCustomActionMP_Consumable_Rocket'));
        }
    }
    return Power;
}
public simulated function InitializeWeapon()
{
    GetAmmoPower();
    Super(SFXWeapon).InitializeWeapon();
}
public simulated function FireAmmunition()
{
    local int Index;
    
    if (!HasAmmo(CurrentFireMode))
    {
        return;
    }
    if (Role == ENetRole.ROLE_Authority)
    {
        if (GetAmmoPower() == None || !Power.AcceptScaledShot(Self))
        {
            return;
        }
        for (Index = 1; Index < RoundsPerShot; Index++)
        {
            Power.AcceptScaledShot(Self);
        }
    }
    else if (GetAmmoPower() != None)
    {
        Power.PredictScaledShot(Self);
        for (Index = 1; Index < RoundsPerShot && HasAmmo(CurrentFireMode); Index++)
        {
            Power.PredictScaledShot(Self);
        }
    }
    Super.FireAmmunition();
    if (Role == ENetRole.ROLE_Authority)
    {
        ConeShots++;
        if (WorldInfo.TimeSeconds - LastConeTime >= ConeInterval)
        {
            FireCone();
        }
        TrySpawnGroundFire();
    }
    if (Role == ENetRole.ROLE_Authority && Instigator != None && !Instigator.IsLocallyControlled())
    {
        ClientConfirmScaledShots(Power.GetAcceptedScaledShots(Self), 0);
    }
    UpdatePilotLight();
}
public simulated function ConsumeAmmo(byte FireModeNum);

public simulated function bool HasAmmo(byte FireModeNum, optional int Amount)
{
    return Max(1, Amount) <= GetAmmoCountInMagazine();
}
public simulated function int GetAmmoCountInMagazine()
{
    if (GetAmmoPower() != None)
    {
        return Power.GetScaledRounds(Self);
    }
    return Role == ENetRole.ROLE_Authority || Instigator != None && Instigator.IsLocallyControlled() ? 0 : GetMagazineSize();
}
public simulated function PutDownWeapon()
{
    Super(Weapon).PutDownWeapon();
}
public function DropGun();

public simulated function StartFire(byte FireModeNum)
{
    if (CurrentFireMode == FireModeNum || Instigator == None || Instigator.bNoWeaponFiring)
    {
        return;
    }
    if (Role < ENetRole.ROLE_Authority)
    {
        if (!HasAmmo(FireModeNum))
        {
            ServerPlayNoAmmoEffects();
            BeginFire(FireModeNum);
            return;
        }
        FireSerial++;
        Power.OnHeavyAmmoGranted = SendHeavyAmmoAllowance;
        SendHeavyAmmoAllowance();
    }
    Super.StartFire(FireModeNum);
}
private final simulated function SendHeavyAmmoAllowance()
{
    if (Power != None && !bDeleteMe)
    {
        ServerUpdateHeavyAmmoAllowance(Power.GetScaledChargeAllowance(), FireSerial);
    }
}
public final reliable server function ServerUpdateHeavyAmmoAllowance(int Allowance, int NewFireSerial)
{
    if (GetAmmoPower() != None)
    {
        Power.SetRemoteScaledChargeAllowance(Self, Allowance);
        FireSerial = NewFireSerial;
    }
}
public reliable server function ServerStopFire(byte FireModeNum)
{
    Super.ServerStopFire(FireModeNum);
    if (GetAmmoPower() != None)
    {
        ClientConfirmScaledShots(Power.GetAcceptedScaledShots(Self), FireSerial);
    }
}
public final reliable client function ClientConfirmScaledShots(int AcceptedShots, int StoppedFireSerial)
{
    if (Role == ENetRole.ROLE_Authority || GetAmmoPower() == None)
    {
        return;
    }
    Power.ConfirmScaledShots(Self, AcceptedShots, StoppedFireSerial != 0 && StoppedFireSerial == FireSerial);
    UpdatePilotLight();
    if (StoppedFireSerial == 0 && Instigator != None && Instigator.Weapon != Self)
    {
        ServerCurrentWeapon(Instigator.Weapon);
    }
}
public reliable server function ServerCurrentWeapon(Weapon ClientCurrentWeapon)
{
    local SFXPlayerInventoryManager PlayerInv;
    
    if (ClientCurrentWeapon != None && Instigator != None && Instigator.Weapon != ClientCurrentWeapon)
    {
        PlayerInv = SFXPlayerInventoryManager(InvManager);
        if (PlayerInv != None)
        {
            PlayerInv.SetWeaponIfAvailable(SFXWeapon(ClientCurrentWeapon));
        }
    }
}
public unreliable server function ServerPlayNoAmmoEffects()
{
    IncrementFizzleCount();
    PlayNoAmmoEffects();
}
// Override super cause it throws weapon. No idea why firestorm is the only one that did this.
public simulated function PlayNoAmmoEffects()
{
    Super(SFXWeapon).PlayNoAmmoEffects();
    SteamMuzzle.SetActive(TRUE);
    SkeletalMeshComponent(Mesh).AttachComponentToSocket(SteamMuzzle, 'Flash_1');
}
public simulated function SetAmmoPowerHologramEnabled(bool bEnabled, optional bool bForceEnabled)
{
    Super(SFXWeapon).SetAmmoPowerHologramEnabled(bEnabled, bForceEnabled);
    UpdatePilotLight();
}
// 11/30/2026 - Fix for pilot light being on even when stowed
// We also turn it off if you run out of ammo
public simulated function UpdatePilotLight()
{
    local bool bHeld;
    local bool bLit;
    
    if (PSC_PermanentMuzzle == None)
    {
        return;
    }
    bHeld = Instigator != None && Instigator.Weapon == Self && Instigator.IsHumanControlled() && !bWeaponAndEffectsHidden && (IsInState('Active') || IsInState('WeaponFiring'));
    bLit = bHeld && HasAmmo(0);
    if (PSC_PermanentMuzzle.bIsActive != bLit)
    {
        PSC_PermanentMuzzle.SetActive(bLit);
    }
    if (bHeld && !bLit)
    {
        if (!IsTimerActive('UpdatePilotLight'))
        {
            SetTimer(0.5, TRUE, 'UpdatePilotLight');
        }
    }
    else
    {
        ClearTimer('UpdatePilotLight');
    }
}
public simulated function ProcessInstantHit_Internal(byte FiringMode, Actor.ImpactInfo Impact, optional int NumHits)
{
    local BioPawn Target;
    
    if (Role == ENetRole.ROLE_Authority)
    {
        Target = GetBurnTarget(Impact.HitActor);
        if (Target != None)
        {
            AddHeat(Target, Impact.RayDir);
        }
    }
    Super.ProcessInstantHit_Internal(FiringMode, Impact, NumHits);
    if (Target != None && !Target.IsDead())
    {
        Burn(Target);
    }
}
public simulated function float GetFireModeBaseDamage()
{
    if (bConeHitting)
    {
        return Super.GetFireModeBaseDamage() * ConeDamageScale * float(ConeShots);
    }
    return Super.GetFireModeBaseDamage();
}
// Damage cone (from vorcha). We purposely have it also cover the beam weapon trace so middle gets 2x
private final function FireCone()
{
    local Pawn Candidate;
    local BioPawn Target;
    local array<BioPawn> Targets;
    local array<float> Distances;
    local Object.Vector Start;
    local Object.Vector Aim;
    local Object.Vector ToTarget;
    local float Along;
    local float Radius;
    local float Height;
    local float ConeWidth;
    local int Index;
    local Actor.ImpactInfo Impact;
    
    LastConeTime = WorldInfo.TimeSeconds;
    if (Instigator == None || MaxConeTargets <= 0 || ConeHalfAngle <= 0.0 || ConeShots <= 0)
    {
        ConeShots = 0;
        return;
    }
    Start = Instigator.GetWeaponStartTraceLocation();
    Aim = Vector(GetAdjustedAim(Start));
    ConeWidth = Tan(ConeHalfAngle * DegToRad);
    foreach WorldInfo.AllPawns(Class'Pawn', Candidate, Start, TraceRange + 500.0)
    {
        Target = GetBurnTarget(Candidate);
        if (Target == None)
        {
            continue;
        }
        ToTarget = Target.Location - Start;
        Along = ToTarget Dot Aim;
        Target.GetBoundingCylinder(Radius, Height);
        if (Along <= 0.0 || Along > TraceRange + Radius || VSize(ToTarget - Along * Aim) > Along * ConeWidth + FMax(Radius, Height) || !FastTrace(Target.Location, Start))
        {
            continue;
        }
        Index = 0;
        while (Index < Distances.Length && Distances[Index] <= Along)
        {
            Index++;
        }
        if (Index < MaxConeTargets)
        {
            Targets.Insert(Index, 1);
            Targets[Index] = Target;
            Distances.Insert(Index, 1);
            Distances[Index] = Along;
            if (Targets.Length > MaxConeTargets)
            {
                Targets.Remove(MaxConeTargets, 1);
                Distances.Remove(MaxConeTargets, 1);
            }
        }
    }
    bConeHitting = TRUE;
    for (Index = 0; Index < Targets.Length; Index++)
    {
        Impact.HitActor = Targets[Index];
        Impact.HitLocation = Targets[Index].Location;
        Impact.RayDir = Normal(Targets[Index].Location - Start);
        Impact.HitNormal = -Impact.RayDir;
        Impact.StartTrace = Start;
        ProcessInstantHit_Internal(CurrentFireMode, Impact);
    }
    bConeHitting = FALSE;
    ConeShots = 0;
}
private final function BioPawn GetBurnTarget(Actor HitActor)
{
    local BioPawn Target;
    
    Target = BioPawn(HitActor);
    if (Target == None || Instigator == None || Target.IsDead() || !Target.IsHostile(Instigator))
    {
        return None;
    }
    return Target;
}
// Heat mechnanic is built-up hits that causes effect once it applies
private final function AddHeat(BioPawn Target, Object.Vector HitDirection)
{
    local int Index;
    local float Now;
    local float Elapsed;
    local float Threshold;
    
    Now = WorldInfo.TimeSeconds;
    for (Index = HeatTargets.Length - 1; Index >= 0; Index--)
    {
        Elapsed = Now - HeatTargets[Index].LastHitTime - HeatHitWindow;
        if (HeatTargets[Index].Target == None || HeatTargets[Index].Target.IsDead() || Elapsed > 0.0 && Elapsed * HeatDecayPerSecond >= HeatTargets[Index].Heat)
        {
            HeatTargets.Remove(Index, 1);
        }
    }
    Index = HeatTargets.Find('Target', Target);
    if (Index == -1)
    {
        Index = HeatTargets.Length;
        HeatTargets.Length = Index + 1;
        HeatTargets[Index].Target = Target;
        HeatTargets[Index].LastHitTime = Now;
    }
    Elapsed = Now - HeatTargets[Index].LastHitTime;
    HeatTargets[Index].Heat = FMax(0.0, HeatTargets[Index].Heat - FMax(0.0, Elapsed - HeatHitWindow) * HeatDecayPerSecond) + FMin(Elapsed, HeatHitWindow);
    HeatTargets[Index].LastHitTime = Now;
    Threshold = Target.bUseLargeReactions ? LargeStaggerHeat : StaggerHeat;
    if (HeatTargets[Index].Heat < Threshold)
    {
        return;
    }
    if (Stagger(Target, HitDirection))
    {
        // LogInternal("Firestorm staggered " $ Target.Name $ " resist=" $ Target.ResistanceType $ " large=" $ Target.bUseLargeReactions $ " CA=" $ Target.CurrentCustomAction);
        HeatTargets[Index].Heat = 0.0;
        HeatTargets[Index].bLoggedStaggerFailure = FALSE;
    }
    else if (!HeatTargets[Index].bLoggedStaggerFailure)
    {
        // LogInternal("Firestorm stagger refused " $ Target.Name $ " resist=" $ Target.ResistanceType $ " large=" $ Target.bUseLargeReactions $ " CA=" $ Target.CurrentCustomAction);
        HeatTargets[Index].bLoggedStaggerFailure = TRUE;
    }
}
private final function bool Stagger(BioPawn Target, Vector HitDirection)
{
    local SFXCustomActionTypes.EReactionTypes Reaction;
    
    if (Target.bUseLargeReactions)
    {
        Reaction = EReactionTypes.Reaction_Heavy;
    }
    else
    {
        Reaction = EReactionTypes.Reaction_Medium;
    }
    if (!Target.RequestReaction(Reaction, Instigator.Controller, HitDirection))
    {
        return FALSE;
    }
    Target.ReplicateAnimatedReaction(Target.CurrentCustomAction);
    return TRUE;
}
private final function Burn(BioPawn Target)
{
    local SFXModule_GameEffectManager Manager;
    local SFXGameEffect_PowerCombo_Fire Prime;
    
    ApplyBurn(Target, BurnCategory, BurnDamagePerSecond, BurnDuration);
    if (GetAmmoPower() == None)
    {
        return;
    }
    Manager = Target.GetModule(Class'SFXModule_GameEffectManager');
    if (Manager == None)
    {
        return;
    }
    Prime = SFXGameEffect_PowerCombo_Fire(Manager.GetFirstEffectOfTypeAndCategory(Class'SFXGameEffect_PowerCombo_Fire', Power.Name));
    if (Prime != None)
    {
        Prime.CurrentTime = 0.0;
        return;
    }
    Power.Rank = PrimeRank;
    Power.AddComboEffect(Target, Class'SFXGameEffect_PowerCombo_Fire', PrimeDuration);
}
// Fire DoT, refreshed while burning
private final function ApplyBurn(BioPawn Target, Name Category, float DamagePerSecond, float BurnTime)
{
    local SFXModule_GameEffectManager Manager;
    local SFXGameEffect_FireDamageOverTime BurnEffect;
    
    Manager = Target.GetModule(Class'SFXModule_GameEffectManager');
    if (Manager == None || Target.HasAnyShieldResistance())
    {
        return;
    }
    BurnEffect = SFXGameEffect_FireDamageOverTime(Manager.GetFirstEffectOfTypeAndCategory(Class'SFXGameEffect_FireDamageOverTime', Category));
    if (BurnEffect != None)
    {
        BurnEffect.CurrentTime = 0.0;
        BurnEffect.Duration = BurnTime;
        return;
    }
    BurnEffect = SFXGameEffect_FireDamageOverTime(Manager.CreateEffect(Class'SFXGameEffect_FireDamageOverTime', Category, BurnTime, 1, DamagePerSecond, Instigator.Controller));
    if (BurnEffect != None)
    {
        BurnEffect.bCanCauseCombo = FALSE;
        BurnEffect.OnApplied();
    }
}
// Attempts to spawn ground fire at the beam end. Drops it to the ground. 
// If fire exists already exists, it gets timer refreshed for performance
private final function TrySpawnGroundFire()
{
    local Object.Vector FireLocation;
    local int Index;
    local int Slot;
    local int Oldest;
    local int ActiveCount;
    local float Now;
    
    Now = WorldInfo.TimeSeconds;
    if (GroundFireDuration <= 0.0 || Now - LastGroundFireTime < GroundFireSpawnInterval || !FindGroundFireLocation(FireLocation))
    {
        return;
    }
    LastGroundFireTime = Now;
    Slot = -1;
    Oldest = -1;
    for (Index = 0; Index < 6; Index++)
    {
        if (int(GroundFires[Index].Id) == 0)
        {
            if (Slot == -1)
            {
                Slot = Index;
            }
            continue;
        }
        if (VSize(GroundFires[Index].FireLocation - FireLocation) <= GroundFireSpacing)
        {
            GroundFireExpiry[Index] = Now + GroundFireDuration;
            return;
        }
        ActiveCount++;
        if (Oldest == -1 || GroundFireExpiry[Index] < GroundFireExpiry[Oldest])
        {
            Oldest = Index;
        }
    }
    // Recycle patches if we get too many
    if (Slot == -1 || ActiveCount > 0 && CountServerGroundFires() >= GroundFireGlobalMax)
    {
        Slot = Oldest;
    }
    NextGroundFireId++;
    if (int(NextGroundFireId) == 0)
    {
        NextGroundFireId = 1;
    }
    GroundFires[Slot].FireLocation = FireLocation;
    GroundFires[Slot].Id = NextGroundFireId;
    GroundFireExpiry[Slot] = Now + GroundFireDuration;
    if (!IsTimerActive('TickGroundFires'))
    {
        SetTimer(GroundFireTickInterval, TRUE, 'TickGroundFires', );
    }
    UpdateGroundFireEffects();
}
// Helper method to locate where to put fire on the ground
private final function bool FindGroundFireLocation(out Object.Vector FireLocation)
{
    local Actor HitActor;
    local Object.Vector Start;
    local Object.Vector Aim;
    local Object.Vector Probe;
    local Object.Vector HitLocation;
    local Object.Vector HitNormal;
    
    if (Instigator == None)
    {
        return FALSE;
    }
    Start = Instigator.GetWeaponStartTraceLocation();
    Aim = Vector(GetAdjustedAim(Start));
    Probe = Start + Aim * TraceRange;
    HitActor = Trace(HitLocation, HitNormal, Probe, Start, TRUE, , , );
    if (Pawn(HitActor) != None)
    {
        Probe = HitActor.Location;
    }
    else if (HitActor != None)
    {
        Probe = HitLocation - Aim * 50.0;
    }
    if (Trace(HitLocation, HitNormal, Probe - vect(0.0, 0.0, 1.0) * GroundFireDropHeight, Probe, FALSE, , , ) == None || HitNormal.Z < 0.699999988)
    {
        return FALSE;
    }
    FireLocation = HitLocation;
    return TRUE;
}
private final function int CountServerGroundFires()
{
    local SFXWeapon_Heavy_ConsumableFirestorm Firestorm;
    local int Index;
    local int Count;
    
    foreach DynamicActors(Class'SFXWeapon_Heavy_ConsumableFirestorm', Firestorm, )
    {
        for (Index = 0; Index < 6; Index++)
        {
            if (int(Firestorm.GroundFires[Index].Id) != 0)
            {
                Count++;
            }
        }
    }
    return Count;
}
public function TickGroundFires()
{
    local BioPawn Target;
    local array<BioPawn> Targets;
    local int Index;
    local bool bChanged;
    local bool bActive;
    local float Now;
    
    Now = WorldInfo.TimeSeconds;
    for (Index = 0; Index < 6; Index++)
    {
        if (int(GroundFires[Index].Id) == 0)
        {
            continue;
        }
        if (Now >= GroundFireExpiry[Index])
        {
            GroundFires[Index].Id = 0;
            bChanged = TRUE;
            continue;
        }
        bActive = TRUE;
        foreach VisibleCollidingActors(Class'BioPawn', Target, GroundFireRadius, GroundFires[Index].FireLocation + vect(0.0, 0.0, 32.0), , , , , )
        {
            if (GetBurnTarget(Target) != None && Targets.Find(Target) == -1)
            {
                Targets.AddItem(Target);
            }
        }
    }
    if (bChanged)
    {
        UpdateGroundFireEffects();
    }
    if (!bActive)
    {
        ClearTimer('TickGroundFires');
        return;
    }
    for (Index = 0; Index < Targets.Length; Index++)
    {
        ApplyGroundFire(Targets[Index]);
    }
}
// Applies ground fire damage and DoT to the given target
private final function ApplyGroundFire(BioPawn Target)
{
    local SFXModule_GameEffectManager Manager;
    local SFXGameEffect_FirestormGroundFire Marker;
    
    if (Instigator == None)
    {
        return;
    }
    Target.TakeDamage(GroundFireDamagePerSecond * GroundFireTickInterval, Instigator.Controller, Target.Location, vect(0.0, 0.0, 0.0), Class'SFXDamageType_FirestormGround', , Self);
    if (Target.IsDead())
    {
        return;
    }
    ApplyBurn(Target, GroundBurnCategory, GroundBurnDamagePerSecond, GroundBurnDuration);
    Manager = Target.GetModule(Class'SFXModule_GameEffectManager');
    if (Manager == None)
    {
        return;
    }
    Marker = SFXGameEffect_FirestormGroundFire(Manager.GetFirstEffectOfTypeAndCategory(Class'SFXGameEffect_FirestormGroundFire', GroundFireCategory));
    if (Marker != None)
    {
        Marker.CurrentTime = 0.0;
    }
    else
    {
        Marker = SFXGameEffect_FirestormGroundFire(Manager.CreateAndApplyEffect(Class'SFXGameEffect_FirestormGroundFire', GroundFireCategory, GroundFireTickInterval * 2.5, 1, 0.0, Instigator.Controller));
        if (Marker == None)
        {
            return;
        }
    }
    if (Target.bUseLargeReactions || WorldInfo.TimeSeconds < Marker.NextFlinchTime)
    {
        return;
    }
    if (Target.RequestReaction(EReactionTypes.Reaction_Light, Instigator.Controller, Normal(Target.Location - Instigator.Location)))
    {
        Target.ReplicateAnimatedReaction(Target.CurrentCustomAction);
        Marker.NextFlinchTime = WorldInfo.TimeSeconds + GroundFlinchCooldown;
    }
}
// Replicated fire ground effect updating
public simulated function UpdateGroundFireEffects()
{
    local Object.Vector Params;
    local Object.Vector FireNormal;
    local int Index;
    
    Params.Y = 1.0;
    FireNormal.X = 1.0;
    for (Index = 0; Index < 6; Index++)
    {
        if (int(GroundFires[Index].Id) == int(ShownGroundFireIds[Index]))
        {
            continue;
        }
        if (int(ShownGroundFireIds[Index]) != 0)
        {
            Class'RvrClientEffectManager'.static.GetClientEffectManager().@Stop(CE_GroundFire, GroundFireGuids[Index], TRUE);
        }
        if (int(GroundFires[Index].Id) != 0)
        {
            GroundFireGuids[Index] = Class'RvrClientEffectManager'.static.GetClientEffectManager().StartAtLocation(CE_GroundFire, GroundFires[Index].FireLocation, FireNormal, Params, Instigator);
        }
        ShownGroundFireIds[Index] = GroundFires[Index].Id;
    }
}
public event simulated function ReplicatedEvent(Name VarName)
{
    if (VarName == 'GroundFires')
    {
        UpdateGroundFireEffects();
        return;
    }
    Super.ReplicatedEvent(VarName);
}
public event simulated function Destroyed()
{
    local int Index;
    
    for (Index = 0; Index < 6; Index++)
    {
        if (int(ShownGroundFireIds[Index]) != 0)
        {
            Class'RvrClientEffectManager'.static.GetClientEffectManager().@Stop(CE_GroundFire, GroundFireGuids[Index], TRUE);
            ShownGroundFireIds[Index] = 0;
        }
    }
    ClearTimer('TickGroundFires');
    Super.Destroyed();
}

// Override state so you don't slow down when using it
state WeaponFiring 
{
    public simulated function BeginState(Name PreviousStateName)
    {
        FireStartTime = WorldInfo.GameTimeSeconds;
        Super(SFXWeapon).BeginState(PreviousStateName);
        WeaponPlayWwiseEvent(PowerUpSound1);
    }
    public simulated function EndState(Name NextStateName)
    {
        // Don't lose the shots since the last cone
        if (Role == ENetRole.ROLE_Authority && ConeShots > 0)
        {
            FireCone();
        }
        SteamMuzzle.SetActive(FALSE);
        WeaponPlayWwiseEvent(PowerDownSound1);
        Super(SFXWeapon).EndState(NextStateName);
    }
    
    stop;
};
state Active 
{
    public simulated function BeginState(Name PreviousStateName)
    {
        Super(SFXWeapon).BeginState(PreviousStateName);
        UpdatePilotLight();
    }
    
    stop;
};

replication
{
    if (Role == ENetRole.ROLE_Authority && bNetDirty)
        GroundFires;
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    Begin Template Class=SkeletalMeshComponent Name=WeaponMesh
    End Template
    ScaledHeavyAmmoFamily = 'Firestorm'
    HeavyAmmoRoundsPerCharge = 100
    BurnCategory = 'Firestorm'
    BurnDamagePerSecond = 100.0
    BurnDuration = 3.0
    PrimeDuration = 5.0
    // Highest primer rank
    PrimeRank = 6.0
    StaggerHeat = 2.0
    LargeStaggerHeat = 4.0
    HeatHitWindow = 0.600000024
    HeatDecayPerSecond = 1.0
    ConeHalfAngle = 15.0
    MaxConeTargets = 4
    ConeDamageScale = 1.0
    RoundsPerShot = 2
    ConeInterval = 0.5
    CE_GroundFire = RvrClientEffect'BioVFX_C_NapalmGrenade.VCFX.Grenade_Imp_fire_ground_VCFX'
    GroundBurnCategory = 'FirestormGround'
    GroundFireCategory = 'FirestormGroundFire'
    GroundFireRadius = 200.0
    GroundFireDuration = 5.0
    GroundFireSpawnInterval = 0.349999994
    GroundFireSpacing = 150.0
    GroundFireDropHeight = 400.0
    GroundFireTickInterval = 0.25
    GroundFireGlobalMax = 24
    GroundFireDamagePerSecond = 75.0
    GroundBurnDamagePerSecond = 50.0
    GroundBurnDuration = 1.5
    GroundFlinchCooldown = 4.0
    bWeaponCanBeReloaded = FALSE
    bQuickSwitchEligible = FALSE
    Mesh = WeaponMesh
    DroppedPickupMesh = WeaponMesh
    PickupFactoryMesh = WeaponMesh
    Components = (WeaponMesh)
}
