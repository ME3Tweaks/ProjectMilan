Class SFXWeapon_Heavy_ConsumableBlackstorm extends SFXHeavyWeapon_Blackstorm
    placeable
    config(Weapon);

var transient SFXPowerCustomActionMP_Consumable_Rocket Power;
var transient int FireSerial;
var transient int ServerShotsAllowed;

private final simulated function SFXPowerCustomActionMP_Consumable_Rocket GetAmmoPower()
{
    local SFXPawn_Player Player;

    if (Power == None && (Role == ENetRole.ROLE_Authority || (Instigator != None && Instigator.IsLocallyControlled())))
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
    Class'SFXProjectile_BlackStorm'.static.GetPrimePower(Instigator);
    Super(SFXWeapon).InitializeWeapon();
    AmmoUsedCount = GetMagazineSize();
}

public simulated function FireAmmunition()
{
    if (IsChargingWeapon() && !bIsCharged)
    {
        return;
    }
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
        if (Instigator != None && !Instigator.IsLocallyControlled())
        {
            ServerShotsAllowed++;
        }
    }
    else if (GetAmmoPower() != None)
    {
        Power.PredictScaledShot(Self);
    }

    Super(SFXWeapon_NativeBase).FireAmmunition();
    if (Role == ENetRole.ROLE_Authority && Instigator != None && !Instigator.IsLocallyControlled())
    {
        ClientConfirmScaledShots(Power.GetAcceptedScaledShots(Self), 0);
    }
}

public reliable server function ServerProjectileFire(Actor Target, Object.Vector ProjLocation, Object.Vector ProjDirection)
{
    if (ServerShotsAllowed <= 0)
    {
        return;
    }
    ServerShotsAllowed--;
    Super(SFXWeapon).ServerProjectileFire(Target, ProjLocation, ProjDirection);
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
    return Role == ENetRole.ROLE_Authority || (Instigator != None && Instigator.IsLocallyControlled()) ? 0 : GetMagazineSize();
}

public simulated function PutDownWeapon()
{
    Super(Weapon).PutDownWeapon();
}

public function DropGun();

public simulated function StartFire(byte FireModeNum)
{
    if (CurrentFireMode == FireModeNum || (Instigator != None && Instigator.bNoWeaponFiring))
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
        ServerStartFire(FireModeNum);
    }
    BeginFire(FireModeNum);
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
    if (StoppedFireSerial == 0 && Instigator != None && Instigator.Weapon != Self)
    {
        ServerCurrentWeapon(Instigator.Weapon);
    }
}

public reliable server function ServerCurrentWeapon(Weapon ClientCurrentWeapon)
{
    local SFXPlayerInventoryManager PlayerInv;

    if (ClientCurrentWeapon != None && Instigator != None && InvManager != None && Instigator.Weapon != ClientCurrentWeapon)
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

defaultproperties
{
    Begin Template Class=SkeletalMeshComponent Name=WeaponMesh
    End Template
    ScaledHeavyAmmoFamily = 'Blackstorm'
    HeavyAmmoRoundsPerCharge = 1
    MagSize = {X = 25.0, Y = 25.0}
    bQuickSwitchEligible = FALSE
    Mesh = WeaponMesh
    DroppedPickupMesh = WeaponMesh
    PickupFactoryMesh = WeaponMesh
    Components = (WeaponMesh)
}
