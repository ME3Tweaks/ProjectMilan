// Source: LE3, Volus_Sentinel_MP
// Initial decompilation: 9/7/2024 5:09:42 PM
// MILAN CHANGE - 12/15/2026 - Mgamerz
// Award a small amount of support points for shields restored to other players
Class SFXGameEffect_ShieldBoostRestore extends SFXGameEffect
    config(Game);

var config float RestoreFrequency;
var SFXPawn Pawn;
var WwiseEvent StartLoopPlayer;
var WwiseEvent StopLoopPlayer;
var WwiseEvent StartLoopNonPlayer;
var WwiseEvent StopLoopNonPlayer;
// MILAN CHANGE - 12/15/2026 - Mgamerz
// Number of points per ally (relative to bronze difficulty)
var config float SupportScorePerAlly;
// Fraction of max shields restored
var transient float SupportShieldFraction;
// END MILAN CHANGE

public event function OnRemoved()
{
    Super.OnRemoved();
    if (Pawn != None)
    {
        Pawn.ClearTimer('RestoreShields', Self);
        if (Pawn.IsLocallyControlled())
        {
            Pawn.PlaySound(StopLoopPlayer, TRUE);
        }
        else
        {
            Pawn.PlaySound(StopLoopNonPlayer, TRUE);
        }
        // MILAN CHANGE - 12/15/2026 - Mgamerz
        AwardSupportScore();
        // END MILAN CHANGE
    }
}
public function OnApplied()
{
    Super.OnApplied();
    Pawn = SFXPawn(Owner);
    if (Pawn != None)
    {
        Pawn.SetTimer(RestoreFrequency, TRUE, 'RestoreShields', Self);
        if (Pawn.IsLocallyControlled())
        {
            Pawn.PlaySound(StartLoopPlayer, TRUE);
        }
        else
        {
            Pawn.PlaySound(StartLoopNonPlayer, TRUE);
        }
    }
}
public final function RestoreShields()
{
    local SFXShield_Base Shields;
    // MILAN CHANGE - 12/15/2026 - Mgamerz
    local float OldShields;
    // END MILAN CHANGE
    
    if (Pawn == None)
    {
        return;
    }
    // MILAN CHANGE - 12/15/2026 - Mgamerz
    // Stop restoring once the target goes down
    if (Pawn.IsInState('Downed', ))
    {
        return;
    }
    // END MILAN CHANGE
    Shields = Pawn.GetShields();
    if (Shields == None)
    {
        return;
    }
    if (Shields.GetMaxShields() - Shields.GetCurrentShields() > float(0))
    {
        // MILAN CHANGE - 12/15/2026 - Mgamerz - Calculate shield offset
        OldShields = Shields.GetCurrentShields();
        Shields.SetCurrentShields(FMin(Shields.GetCurrentShields() + EffectValue * RestoreFrequency, Shields.GetMaxShields()));
        AddSupportShields(OldShields, Shields.GetCurrentShields(), Shields.GetMaxShields());
        // END MILAN CHANGE
    }
}
// MILAN CHANGE - 12/15/2026 - Mgamerz
public final function AddSupportShields(float OldShields, float NewShields, float MaxShields)
{
    if (MaxShields > float(0) && NewShields > OldShields)
    {
        SupportShieldFraction += (NewShields - OldShields) / MaxShields;
    }
}
// Award support score via host
public final function AwardSupportScore()
{
    local SFXPawn_Player Caster;
    local SFXGRI GRI;
    local SFXScoreManager ScoreManager;
    local SFXPRIMP PRI;
    local float Amount;
    
    if (Pawn.Role != ENetRole.ROLE_Authority || Instigator == None || SupportShieldFraction <= float(0))
    {
        // Only run on host
        return;
    }
    Caster = SFXPawn_Player(Instigator.Pawn);
    if (Caster == None || Caster == Pawn || SFXPawn_Player(Pawn) == None)
    {
        return;
    }
    GRI = SFXGRI(Pawn.WorldInfo.GRI);
    if (GRI == None)
    {
        return;
    }
    ScoreManager = GRI.GetScoreManager();
    if (ScoreManager == None)
    {
        return;
    }
    Amount = ScoreManager.AddScore(Caster, SupportScorePerAlly * FMin(SupportShieldFraction, 1.0), 3);
    SupportShieldFraction = 0.0;
    PRI = SFXPRIMP(Caster.PlayerReplicationInfo);
    if (PRI != None && Amount >= 1.0)
    {
        PRI.ClientShowSupportScoreTag(int(Amount));
    }
}
// END MILAN CHANGE

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    RestoreFrequency = 0.25
    StartLoopPlayer = WwiseEvent'Wwise_Power_DLC_ShieldBoost.Play_pwr_DLC_shieldboost_cast_P'
    StopLoopPlayer = WwiseEvent'Wwise_Power_DLC_ShieldBoost.Play_pwr_DLC_shieldboost_stop_P'
    StartLoopNonPlayer = WwiseEvent'Wwise_Power_DLC_ShieldBoost.Play_pwr_DLC_shieldboost_cast_NP'
    StopLoopNonPlayer = WwiseEvent'Wwise_Power_DLC_ShieldBoost.Play_pwr_DLC_shieldboost_stop_NP'
    // MILAN CHANGE - 12/15/2026 - Mgamerz - On Gold this is 200 points.
    SupportScorePerAlly = 41.6666679
    // END MILAN CHANGE
}
