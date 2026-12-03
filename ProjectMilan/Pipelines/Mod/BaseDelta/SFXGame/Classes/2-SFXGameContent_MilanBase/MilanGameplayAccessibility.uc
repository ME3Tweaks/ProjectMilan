// NEW to Milan - 11/30/2026 - Mgamerz
// Gameplay accessibility settings static class
Class MilanGameplayAccessibility extends Object;

const GAMEPLAY_ACCESSIBILITY_SETTING_ID = 20;
// Append only, NEVER reuse or reorder!
// Bits 0-3: credit multiplier 0 default (1x), 1-10 is 1x-10x
const CREDIT_MULTIPLIER_OFFSET = 0;
const CREDIT_MULTIPLIER_BITS = 4; // Up to 16 options
const MAX_CREDIT_MULTIPLIER = 10;

public static function int GetCreditMultiplier()
{
    local int Stored;

    Stored = Class'MilanProfileBits'.static.Get(GAMEPLAY_ACCESSIBILITY_SETTING_ID, CREDIT_MULTIPLIER_OFFSET, CREDIT_MULTIPLIER_BITS);
    if (Stored <= 0)
    {
        return 1;
    }
    return Clamp(Stored, 1, MAX_CREDIT_MULTIPLIER);
}
public static function float ScaleCredits(float Amount)
{
    return Amount * float(GetCreditMultiplier());
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
}
