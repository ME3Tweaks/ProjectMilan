// NEW to MILAN - 12/02/2026 - Mgamerz
// Damage type that was missing from 1.0.34/36 that is used by MilanHost
Class SFXDamageType_TeamBetrayal extends SFXDamageType
    config(Weapon);

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    bMPKillDamage = TRUE
    bIgnoreShields = TRUE
    bIgnoreDamageGating = TRUE
    bDamagesFriends = TRUE
}
