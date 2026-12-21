// Source: ME3, Patch_Effect_MatchConsumableBase
// Decompiled 11/30/2026 6:22:51 PM
// MILAN CHANGE - 12/20/2026 - Mgamerz
// Add OnCustomEvent, a generic hook so MPCommon code can call into gear/consumable effects by name
Class SFXGameEffect_MatchConsumableBase extends SFXGameEffect
    config(Game);

var config int VersionCount;
var int VersionIdx;
var SFXPawn OwnerPawn;
var bool ShouldDeactivateAfterMatch;

public function Consume()
{
    local SFXEngine Engine;
    local int CurrentValue;
    
    Engine = Class'SFXEngine'.static.GetSFXEngine();
    if (Engine == None)
    {
        return;
    }
    CurrentValue = Engine.GetPlayerVariable(Name(PathName(@Class) $ "_" $ VersionIdx));
    CurrentValue = Max(0, CurrentValue - 1);
    Engine.SetPlayerVariable(Name(PathName(@Class) $ "_" $ VersionIdx), CurrentValue);
    ShouldDeactivateAfterMatch = TRUE;
}
public function OnApplied()
{
    if (Owner == None)
    {
        return;
    }
    OwnerPawn = SFXPawn(Owner);
    if (OwnerPawn == None)
    {
        return;
    }
    VersionIdx = int(EffectValue);
    if (VersionIdx >= VersionCount)
    {
        return;
    }
    Super.OnApplied();
}
// MILAN CHANGE - 12/20/2026 - Mgamerz
// Generic event for subclasses - subclasses should switch on EventName, which can then be used to cast the payloads. Return TRUE if handled.
// Sent to clients by SFXPlayerControllerMP.ClientGameEffectEvent
public simulated function bool OnCustomEvent(Name EventName, optional Object Payload1, optional Object Payload2)
{
    return FALSE;
}
// END MILAN CHANGE

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
}