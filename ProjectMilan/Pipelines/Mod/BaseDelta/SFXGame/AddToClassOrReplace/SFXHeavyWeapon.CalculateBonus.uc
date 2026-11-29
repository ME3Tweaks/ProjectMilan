// MILAN CHANGE - 11/28/2026 - Mgamerz
// Heavy weapons do not get damage bonuses
public simulated function CalculateBonus(Object.Vector HitLocation, out SFXDamageType.DamageCalculationAlgorithm DamageCalc, optional Actor HitActor)
{
    Super.CalculateBonus(HitLocation, DamageCalc, HitActor);
    DamageCalc.Weapon_PawnEffectsDamageMultiplier = 0.0;
    DamageCalc.Weapon_StealthDamageMultiplier = 0.0;
    DamageCalc.Weapon_WeaponEffectsDamageMultiplier = 0.0;
}
// END MILAN CHANGE
