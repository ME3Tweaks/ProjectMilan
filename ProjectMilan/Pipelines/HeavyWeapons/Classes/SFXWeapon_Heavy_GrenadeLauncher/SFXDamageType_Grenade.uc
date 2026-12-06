Class SFXDamageType_Grenade extends SFXDamageType_Weapon
    config(Weapon);

// MILAN CHANGE - 12/06/2026 - Mgamerz
// Difficulty scaling exponent
var config float NormalizedDamageExponent;
// END MILAN CHANGE

// MILAN CHANGE - 12/06/2026 - Mgamerz
public static function float GetNormalizedDamageExponent()
{
    return default.NormalizedDamageExponent;
}
// END MILAN CHANGE

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    Begin Template Class=ForceFeedbackWaveform Name=DamagedFFWave
    End Template
    Resistance = {Shield = 1.25, Armour = 1.25, Biotic = 1.25}
    ShieldHitFFWaveform = DamagedFFWave
    DamageRadius = 650.0
    bPartBasedDamageDisabled = TRUE
    bDamagesFriends = TRUE
    bCausesNormalizedDamage = TRUE
    DamagedFFWaveform = DamagedFFWave
    KilledFFWaveform = DamagedFFWave
    RadialDamageImpulse = 4.0
    FracturedMeshDamage = 15.0
    // MILAN CHANGE - 12/06/2026 - Mgamerz
    // We use the config value, so don't trust this one
    NormalizedDamageExponent = 1.0
    // END MILAN CHANGE
}
