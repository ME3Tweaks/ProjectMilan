Class SFXProjectile_Grenade extends SFXProjectile_Explosive
    config(Weapon);

var(Sounds) WwiseEvent FuseSound;
var float ProjectileSpeedMin;
var float ProjectileSpeedMax;
var float RotationsPerSecond;

// MILAN CHANGE - 11/25/2026 - Mgamerz
// Ammo and combo vars
var config float AmmoBulletsPerSecond;
var config array<name> DetonatedCombos;
var config float ComboDetonationRank;
// END MILAN CHANGE
// MILAN CHANGE - 11/28/2026 - Mgamerz
// Impact detonation
var config float ImpactArmDistance;
// END MILAN CHANGE
// MILAN CHANGE - 11/29/2026 - Mgamerz
// Blast radius, damage-taken debuff, ragdoll
var config float ExplosionRadius;
var config float VulnerabilityPerHit;
var config float VulnerabilityMax;
var config float VulnerabilityDuration;
var config float RagdollForce;
var config int MaxRagdollTargets;
var transient int RagdollCount;
// END MILAN CHANGE
// MILAN CHANGE - 12/01/2026 - Mgamerz
// Falcon-style proximity fuse
var config float ProximityRadius;
// END MILAN CHANGE
// MILAN CHANGE - 12/06/2026 - Mgamerz
// Used to tune explosion to the larger version
var RvrClientEffectInterface CE_BlastTemplate;
// END MILAN CHANGE

public simulated function Recycle()
{
    Super.Recycle();
    bReplicateMovement = default.bReplicateMovement;
    bUpdateSimulatedPosition = default.bUpdateSimulatedPosition;
}
public simulated function Tick(float DeltaTime)
{
    local Object.Rotator NewRotator;

    Super(SFXProjectile).Tick(DeltaTime);
    if (!bStopAiming)
    {
        if (ProjEffectsHead != None)
        {
            NewRotator = ProjEffectsHead.Rotation;
            NewRotator.Pitch += int(65000.0 * DeltaTime * RotationsPerSecond * FClamp(VSize(Velocity) / 2000.0, 0.0, 1.0));
            ProjEffectsHead.SetRotation(NewRotator);
        }
    }
    // MILAN CHANGE - 12/01/2026 - Mgamerz
    if (bArmed && Role == ENetRole.ROLE_Authority && ProximityRadius > 0.0)
    {
        TickProximity();
    }
    // END MILAN CHANGE
}
// MILAN CHANGE - 12/01/2026 - Mgamerz
// Explode next to a visible living enemy
private final function TickProximity()
{
    local BioPawn BP;

    if (bShuttingDown || bClientPredictionActive)
    {
        return;
    }
    foreach VisibleCollidingActors(Class'BioPawn', BP, ProximityRadius)
    {
        if (!BP.IsDead() && BP.IsHostile(Instigator))
        {
            ImpactedActor = BP;
            Explode(location, Normal(BP.location - location));
            ImpactedActor = None;
            if (IsShuttingDown() == FALSE)
            {
                ShutDown();
            }
            return;
        }
    }
}
// END MILAN CHANGE
public event singular simulated function Touch(Actor Other, PrimitiveComponent OtherComp, Object.Vector HitLocation, Object.Vector HitNormal)
{
    DelayedExplosion();
}
public function DelayedExplosion()
{
    Explode(location, vect(0.0, 0.0, 0.0));
    // MILAN CHANGE - 11/28/2026 - Mgamerz
    // Don't keep flying after a direct hit
    if (IsShuttingDown() == FALSE)
    {
        ShutDown();
    }
    // END MILAN CHANGE
}
// MILAN CHANGE - 11/28/2026 - Mgamerz
// Explode on walls and floors
public event function HitWall(Object.Vector HitNormal, Actor Wall, PrimitiveComponent WallComp)
{
    if (bShuttingDown || bClientPredictionActive)
    {
        return;
    }
    if (Instigator != None && VSizeSq(location - Instigator.location) < ImpactArmDistance * ImpactArmDistance)
    {
        Super.HitWall(HitNormal, Wall, WallComp);
        return;
    }
    ImpactedActor = Wall;
    Explode(location, HitNormal);
    ImpactedActor = None;
    if (IsShuttingDown() == FALSE)
    {
        ShutDown();
    }
}
// END MILAN CHANGE
// MILAN CHANGE - 11/29/2026 - Mgamerz
public simulated function float GetDamageRadius()
{
    if (ExplosionRadius > 0.0)
    {
        return ExplosionRadius;
    }
    return Super.GetDamageRadius();
}
// Ragdoll cap is per blast so we reset it in our override
public function bool ProjectileHurtRadius(float InDamageAmount, float InDamageRadius, float Momentum, Object.Vector HurtOrigin, Object.Vector HitNormal)
{
    RagdollCount = 0;
    return Super.ProjectileHurtRadius(InDamageAmount, InDamageRadius, Momentum, HurtOrigin, HitNormal);
}
// END MILAN CHANGE
// MILAN CHANGE - 12/06/2026 - Mgamerz
// Spawn Y = 1 plays the frag grenade's 1.4x radius evolution blast
public simulated function SpawnExplosionEffects(Object.Vector HitLocation, Object.Vector HitNormal)
{
    Super.SpawnExplosionEffects(HitLocation, HitNormal);
    if (CE_BlastTemplate != None)
    {
        Class'RvrClientEffectManager'.static.GetClientEffectManager().PlayAtLocation(CE_BlastTemplate, HitLocation, , vect(0.0, 1.0, 0.0));
    }
}
// END MILAN CHANGE

public function DoImpactTrace(Actor InImpactedActor, Controller InInstigatorController, float BaseDamage, float InDamageRadius, float Momentum, Object.Vector HurtOrigin, bool bFullDamage)
{
    local Object.Vector LineDir;
    local Object.Vector OutLocation;
    local Object.Vector OutNormal;
    local Actor.TraceHitInfo HitInfo;
    local Actor.TraceHitInfo BestHitInfo;
    local Actor.TraceHitInfo BodyHitInfo;
    local float Time;
    local float BestTime;
    local int ArmourIndex;
    local int BestIndex;
    local SFXModule_Armour ArmourMod;
    local SFXArmourPiece Piece;
    local BioPawn HitPawn;
    local SFXAI_Core AI;

    ArmourMod = InImpactedActor.GetModule(Class'SFXModule_Armour');
    BestTime = 1.0;
    BestIndex = -1;
    if (ArmourMod != None)
    {
        for (ArmourIndex = 0; ArmourIndex < 12; ArmourIndex++)
        {
            if (ArmourMod.ActiveArmour[ArmourIndex] == None || ArmourMod.ActiveArmour[ArmourIndex].AttachInstance == None)
            {
                continue;
            }
            LineDir = InImpactedActor.location - location;
            if (InImpactedActor.TraceComponent(OutLocation, OutNormal, ArmourMod.ActiveArmour[ArmourIndex].AttachInstance, InImpactedActor.location + LineDir, location - LineDir, vect(0.0, 0.0, 0.0), HitInfo, TRUE) == TRUE)
            {
                Time = VSize(OutLocation - location) / (VSize(InImpactedActor.location - location) + VSize(LineDir) * float(2));
                if (Time < BestTime)
                {
                    BestHitInfo = HitInfo;
                    BestTime = Time;
                    BestIndex = ArmourIndex;
                }
            }
        }
    }
    if (BestIndex == -1 || !ArmourMod.ActiveArmour[BestIndex].bCanBeDamaged)
    {
        DoImpact(InImpactedActor, InInstigatorController, BaseDamage, InDamageRadius, Momentum, HurtOrigin, bFullDamage, BestHitInfo);
        return;
    }
    Piece = ArmourMod.ActiveArmour[BestIndex];
    DoImpact(InImpactedActor, InInstigatorController, BaseDamage, InDamageRadius, Momentum, HurtOrigin, bFullDamage, BodyHitInfo);
    HitPawn = BioPawn(InImpactedActor);
    if (HitPawn != None && HitPawn.IsDead() || Piece.AttachInstance == None || !Piece.bCanBeDamaged)
    {
        return;
    }
    ArmourMod.ApplyDamageToPiece(BestIndex, BaseDamage, InInstigatorController);
    if (Piece.bNotifyOnHit && HitPawn != None)
    {
        AI = SFXAI_Core(HitPawn.Controller);
        if (AI != None)
        {
            AI.NotifyArmourHit(BaseDamage, Piece.ArmourName, InInstigatorController, HurtOrigin, vect(0.0, 0.0, 0.0), GetDamageType(), Self);
        }
    }
}
public function FuseDone()
{
    if (IsShuttingDown() == FALSE)
    {
        Explode(location, vect(0.0, 0.0, 1.0));
        ShutDown();
    }
}

// MILAN CHANGE - 11/25/2026 - Mgamerz
public function DoImpact(Actor InImpactedActor, Controller InInstigatorController, float BaseDamage, float InDamageRadius, float Momentum, Object.Vector HurtOrigin, bool bFullDamage, out Actor.TraceHitInfo HitInfo)
{
    local BioPawn HitPawn;

    HitPawn = BioPawn(InImpactedActor);
    if (HitPawn == None || HitPawn.IsDead() || !HitPawn.IsHostile(Instigator))
    {
        Super.DoImpact(InImpactedActor, InInstigatorController, BaseDamage, InDamageRadius, Momentum, HurtOrigin, bFullDamage, HitInfo);
        return;
    }
    ApplyAmmoPower(HitPawn, HurtOrigin);
    Super.DoImpact(InImpactedActor, InInstigatorController, BaseDamage, InDamageRadius, Momentum, HurtOrigin, bFullDamage, HitInfo);
    DetonateCombo(HitPawn, HurtOrigin);
    if (!HitPawn.IsDead())
    {
        ApplyVulnerability(HitPawn);
        ApplyConcussion(HitPawn, HurtOrigin);
    }
}
// MILAN CHANGE - 11/29/2026 - Mgamerz
// Applies a stacking debuff on enemies
private final function ApplyVulnerability(BioPawn HitPawn)
{
    local SFXModule_GameEffectManager Manager;
    local SFXGameEffect Effect;
    local float Bonus;

    if (VulnerabilityPerHit <= 0.0 || VulnerabilityDuration <= 0.0)
    {
        return;
    }
    Manager = HitPawn.GetModule(Class'SFXModule_GameEffectManager');
    if (Manager == None)
    {
        return;
    }
    Bonus = VulnerabilityPerHit;
    Effect = Manager.GetFirstEffectOfTypeAndCategory(Class'SFXGameEffect_DamageTakenBonus', 'GrenadeLauncherVulnerability');
    if (Effect != None)
    {
        Bonus += Effect.EffectValue;
        Manager.RemoveEffect(Effect);
    }
    Manager.CreateAndApplyEffect(Class'SFXGameEffect_DamageTakenBonus', 'GrenadeLauncherVulnerability', VulnerabilityDuration, EDurationType.DurationType_Temporary, FMin(Bonus, VulnerabilityMax), InstigatorController);
}
// Applies ragdoll (copied from concussive shot)
private final function ApplyConcussion(BioPawn HitPawn, Object.Vector HurtOrigin)
{
    local Object.Vector Direction;
    local Object.Vector Force;
    local float PowerDamage;
    local Actor TargetOverride;
    local Actor.EPowerResistance Resistance;

    if (RagdollForce <= 0.0 || MaxRagdollTargets > 0 && RagdollCount >= MaxRagdollTargets || Instigator == None)
    {
        return;
    }
    Direction = HitPawn.location - HurtOrigin;
    if (VSizeSq(Direction) < 1.0)
    {
        Direction = HitPawn.location - Instigator.location;
    }
    Force = Normal(Direction) * RagdollForce;
    Resistance = HitPawn.GetPowerResistance(Instigator, HurtOrigin, -Normal(Direction), PowerDamage, Force, Class'SFXDamageType_GrenadeConcussive', TargetOverride);
    if (Resistance != EPowerResistance.Resistance_None || TargetOverride != None && TargetOverride != HitPawn)
    {
        return;
    }
    HitPawn.ImpactWithPower(Resistance, Instigator, HurtOrigin, -Normal(Direction), 0.0, Force, Class'SFXDamageType_GrenadeConcussive');
    RagdollCount++;
}
// END MILAN CHANGE

// Tech combos only
private final function DetonateCombo(BioPawn HitPawn, Object.Vector HurtOrigin)
{
    local SFXPawn_Player Player;
    local SFXPowerCustomAction Detonator;
    local SFXModule_GameEffectManager Manager;
    local SFXGameEffect Effect;
    local SFXGameEffect_PowerCombo ComboEffect;
    local SFXGameEffect_PowerCombo LatestComboEffect;
    local float DetonatorRank;
    local name ComboClassName;
    local name ComboCategory;
    local int Index;

    Player = SFXPawn_Player(Instigator);
    if (Role != ENetRole.ROLE_Authority || Player == None || DetonatedCombos.Length == 0)
    {
        return;
    }
    Detonator = SFXPowerCustomAction(Player.FindPower('SFXPowerCustomActionMP_Consumable_Rocket'));
    Manager = HitPawn.GetModule(Class'SFXModule_GameEffectManager');
    if (Detonator == None || Manager == None)
    {
        return;
    }
    foreach Manager.GameEffects(Effect)
    {
        ComboEffect = SFXGameEffect_PowerCombo(Effect);
        if (ComboEffect != None && ComboEffect.SourcePower != None && DetonatedCombos.Find(ComboEffect.Class.Name) != -1
            && ComboEffect.SourcePower.PowerName != Detonator.PowerName && (!ComboEffect.bOnlyOnDeath || HitPawn.IsDead()))
        {
            if (LatestComboEffect == None || ComboEffect.CurrentTime < LatestComboEffect.CurrentTime)
            {
                LatestComboEffect = ComboEffect;
            }
        }
    }
    if (LatestComboEffect == None)
    {
        return;
    }
    ComboClassName = LatestComboEffect.Class.Name;
    ComboCategory = LatestComboEffect.Name;
    DetonatorRank = Detonator.Rank;
    Detonator.Rank = ComboDetonationRank;
    Detonator.DoPowerCombo(LatestComboEffect, HitPawn, HurtOrigin, Normal(HitPawn.location - HurtOrigin), TRUE);
    Detonator.Rank = DetonatorRank;

    // Explosion kills DoT so two more shots trigger another explosion
    if (ComboClassName == 'SFXGameEffect_PowerCombo_Fire')
    {
        for (Index = Manager.GameEffects.Length - 1; Index >= 0; Index--)
        {
            Effect = Manager.GameEffects[Index];
            if (Effect != None && Effect.Class.Name == 'SFXGameEffect_FireDamageOverTime' && Effect.Category != ComboCategory)
            {
                Manager.RemoveEffectAt(Index);
            }
        }
    }
}

// Apply ammo power from kit
private final function ApplyAmmoPower(BioPawn HitPawn, Object.Vector HurtOrigin)
{
    local SFXWeapon Launcher;
    local SFXWeapon Source;
    local Actor.ImpactInfo Impact;
    local SFXGameEffect_MatchConsumable_AmmoPower Consumable;
    local float ConsumableRate;
    local SFXGameEffect_MatchConsumable_AmmoPower_Disruptor Disruptor;
    local float LastStunTime;

    Launcher = SFXWeapon(Owner);
    Source = GetAmmoSourceWeapon();
    if (Launcher == None || Source == None)
    {
        return;
    }
    Impact.HitActor = HitPawn;
    Impact.HitLocation = HurtOrigin;
    Impact.HitNormal = Normal(HurtOrigin - HitPawn.location);
    Impact.RayDir = -Impact.HitNormal;

    // Proc chances are per second of fire, so roll at our rate rather than the gun's
    Consumable = GetConsumableAmmoPower();
    if (Consumable != None)
    {
        ConsumableRate = Consumable.BulletsPerSecond;
        Consumable.BulletsPerSecond = AmmoBulletsPerSecond;
    }
    // Disruptor stuns share a 1s cooldown across all targets
    // We purposely ignore it here
    Disruptor = SFXGameEffect_MatchConsumable_AmmoPower_Disruptor(Consumable);
    if (Disruptor != None)
    {
        LastStunTime = Disruptor.LastStunTime;
        Disruptor.LastStunTime = WorldInfo.GameTimeSeconds - 2.0;
    }
    Source.OnWeaponImpact(Launcher, Impact);
    if (Consumable != None)
    {
        Consumable.BulletsPerSecond = ConsumableRate;
    }
    if (Disruptor != None)
    {
        Disruptor.LastStunTime = LastStunTime;
    }
}
private final function SFXWeapon GetAmmoSourceWeapon()
{
    local SFXPawn_Player Player;
    local SFXWeapon Weapon;

    Player = SFXPawn_Player(Instigator);
    if (Player == None || Player.InvManager == None)
    {
        return None;
    }
    Weapon = SFXWeapon(Player.WeaponOnDeck);
    if (HasAmmoPower(Weapon))
    {
        return Weapon;
    }
    foreach Player.InvManager.InventoryActors(Class'SFXWeapon', Weapon)
    {
        if (HasAmmoPower(Weapon))
        {
            return Weapon;
        }
    }
    return None;
}
private final function bool HasAmmoPower(SFXWeapon Weapon)
{
    return Weapon != None && SFXHeavyWeapon(Weapon) == None && Weapon.OnWeaponImpact != None;
}
private final function SFXGameEffect_MatchConsumable_AmmoPower GetConsumableAmmoPower()
{
    local BioPawn Player;
    local SFXModule_GameEffectManager Manager;
    local SFXGameEffect Effect;

    Player = BioPawn(Instigator);
    if (Player == None)
    {
        return None;
    }
    Manager = Player.GetModule(Class'SFXModule_GameEffectManager');
    if (Manager == None)
    {
        return None;
    }
    foreach Manager.GameEffects(Effect)
    {
        if (SFXGameEffect_MatchConsumable_AmmoPower(Effect) != None)
        {
            return SFXGameEffect_MatchConsumable_AmmoPower(Effect);
        }
    }
    return None;
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    Begin Template Class=CylinderComponent Name=CollisionCylinder
        ReplacementPrimitive = None
    End Template
    Begin Template Class=PointLightComponent Name=EffectLight0
    End Template
    ProjectileSpeedMin = 750.0
    ProjectileSpeedMax = 2000.0
    // MILAN CHANGE - 12/05/2026 - Mgamerz
    // LE2 canister flies nose-first
    RotationsPerSecond = 0.0
    // END MILAN CHANGE
    // MILAN CHANGE - 11/25/2026 - Mgamerz
    ImpactArmDistance = 300.0
    ExplosionRadius = 500.0
    VulnerabilityPerHit = 0.100000001
    VulnerabilityMax = 0.300000012
    VulnerabilityDuration = 4.0
    RagdollForce = 300.0
    MaxRagdollTargets = 2
    ProximityRadius = 100.0
    AmmoBulletsPerSecond = 1.0
    DetonatedCombos = ('SFXGameEffect_PowerCombo_Electric', 'SFXGameEffect_PowerCombo_Fire', 'SFXGameEffect_PowerCombo_Cryo')
    ComboDetonationRank = 4.0
    // END MILAN CHANGE
    LC_EffectLight = EffectLight0
    // MILAN CHANGE - 12/05/2026 - Mgamerz
    // Frag grenade blast instead of the Falcon's
    ExplosionSound = WwiseEvent'Wwise_Power_Soldier_FragGren.Play_power_soldier_P_fraggren_impact'
    AdditionalExplosionSound = WwiseEvent'Wwise_Generic_Explosions.Play_power_soldier_P_fraggren_distant'
    CE_BlastTemplate = RvrClientEffect'BioVFX_C_Grenades.Generic.VCFX.FragGrenade_Imp_VCFX'
    // END MILAN CHANGE
    fFuseLength = 1.5
    // MILAN CHANGE - 12/01/2026 - Mgamerz
    TossZ = 0.0
    // END MILAN CHANGE
    ExplosionParticleLifetime = 4.0
    bDuckAudio = TRUE
    // MILAN CHANGE - 12/05/2026 - Mgamerz
    // LE2 grenade launcher canister and smoke trail
    ProjEffectsTrailTemplate = ParticleSystem'BioVFX_C_Grenades.Generic.Particles.GrenadeLauncher_ProjTrail'
    ProjEffectsHeadTemplate = ParticleSystem'BioVFX_C_Grenades.Generic.Particles.GrenadeLauncher_ProjBase'
    // END MILAN CHANGE
    BounceSound = WwiseEvent'Wwise_Weapons_S_GrenLauncher.Play_wep_s_grenadelauncher_bounce'
    CoefficientOfRestitution = 0.75
    // MILAN CHANGE - 12/01/2026 - Mgamerz
    bArcing = FALSE
    // END MILAN CHANGE
    bBouncing = TRUE
    CylinderComponent = CollisionCylinder
    // MILAN CHANGE - 12/05/2026 - Mgamerz
    // Launcher speed (LE2 was 3500, felt terrible)
    Speed = 6000.0
    MaxSpeed = 6000.0
    // END MILAN CHANGE
    MomentumTransfer = 0.0
    Components = (CollisionCylinder)
    CollisionComponent = CollisionCylinder
    LifeSpan = 4.0
}
