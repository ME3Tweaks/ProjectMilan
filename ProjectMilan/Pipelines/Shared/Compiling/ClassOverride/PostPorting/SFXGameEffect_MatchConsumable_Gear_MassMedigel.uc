// Source: LE3, SFXMP4Gear
// Initial decompilation: 9/7/2024 3:46:00 PM
// MILAN CHANGE - 12/19/2026 - Mgamerz
// Heal living teammates in range, and provide feedback to show transmitter was used
Class SFXGameEffect_MatchConsumable_Gear_MassMedigel extends SFXGameEffect_MatchConsumable_Gear
    config(Game);

// MILAN CHANGE - 12/20/2026 - Mgamerz
// Tracked info about the transmitter beam
struct MilanTransmitterBeam
{
    var ParticleSystemComponent PSC;
    var Pawn Target;
    var Vector TargetLocation;
    var float EndTime;
};
// END MILAN CHANGE

var config array<float> Range;
// MILAN CHANGE - 12/19/2026 - Mgamerz
// Support: Score and living heals
var config float SupportScorePerRevive;
var config float HealAmount;
// Beam feedback. Beam source end is the attach point, 'Impact' is the target end
var ParticleSystem BeamTemplate;
var Name BeamAttachBoneName;
var float BeamDuration;
var transient array<MilanTransmitterBeam> ActiveBeams;
// END MILAN CHANGE

public function OnApplied()
{
    local SFXPawn_Player PlayerPawn;
    local SFXPowerCustomActionMP_Consumable_Revive RevivePower;

    if (EffectValue >= float(0))
    {
        Super.OnApplied();
    }
    if (EffectValue < float(0) && OwnerPawn != None && OwnerPawn.WorldInfo != None)
    {
        // MILAN CHANGE - 12/19/2026 - Mgamerz
        // Heal first so newly revived teammates don't get two beams
        if (OwnerPawn.Role == ENetRole.ROLE_Authority)
        {
            HealTeammates();
        }
        // END MILAN CHANGE
        foreach OwnerPawn.WorldInfo.AllPawns(Class'SFXPawn_Player', PlayerPawn, OwnerPawn.location, Range[CurrentLevel])
        {
            if (PlayerPawn == OwnerPawn || PlayerPawn.PowerManager == None || PlayerPawn.bIsDowned == FALSE || PlayerPawn.bIsDead == TRUE)
            {
                continue;
            }
            RevivePower = SFXPowerCustomActionMP_Consumable_Revive(PlayerPawn.PowerManager.GetPowerByClass(Class'SFXPowerCustomActionMP_Consumable_Revive'));
            if (RevivePower != None)
            {
                RevivePower.OnImpact(0, PlayerPawn, 0, PlayerPawn.location, Normal(Vector(PlayerPawn.Rotation)));
                // MILAN CHANGE - 12/19/2026 - Mgamerz
                if (OwnerPawn.Role == ENetRole.ROLE_Authority && SFXPawn_PlayerMP(PlayerPawn) != None && SFXPawn_PlayerMP(PlayerPawn).bRecentlyResurrected)
                {
                    AwardTransmitterRevive(SFXPawn_PlayerMP(PlayerPawn));
                }
                // END MILAN CHANGE
            }
        }
    }
}
// MILAN CHANGE - 12/19/2026 - Mgamerz
// Heals living teammates in the radius
public final function HealTeammates()
{
    local SFXPawn_PlayerMP Teammate;
    local SFXModule_DamagePlayer DamageModule;
    local float OldHealth;

    if (HealAmount <= float(0))
    {
        return;
    }
    foreach OwnerPawn.WorldInfo.AllPawns(Class'SFXPawn_PlayerMP', Teammate, OwnerPawn.location, Range[CurrentLevel])
    {
        if (Teammate == OwnerPawn || Teammate.bIsDowned || Teammate.bIsDead || Teammate.IsDead())
        {
            continue;
        }
        DamageModule = Teammate.GetModule(Class'SFXModule_DamagePlayer');
        if (DamageModule == None)
        {
            continue;
        }
        OldHealth = DamageModule.GetCurrentHealth();
        if (OldHealth <= float(0))
        {
            continue;
        }
        DamageModule.SetCurrentHealth(FMin(DamageModule.GetMaxHealth(), OldHealth + HealAmount), TRUE);
        if (DamageModule.GetCurrentHealth() > OldHealth)
        {
            BroadcastTransmitterEffect(Teammate, FALSE);
        }
    }
}
// Grant points for reviving a teammate so that transmitter feels better to use in a group setting
public final function AwardTransmitterRevive(SFXPawn_PlayerMP Revived)
{
    local SFXPawn_Player Caster;
    local SFXScoreManager ScoreManager;
    local SFXPRIMP PRI;
    local float Amount;

    Caster = SFXPawn_Player(OwnerPawn);
    if (Caster == None || SFXGRI(OwnerPawn.WorldInfo.GRI) == None)
    {
        return;
    }
    ScoreManager = SFXGRI(OwnerPawn.WorldInfo.GRI).GetScoreManager();
    if (ScoreManager != None)
    {
        ScoreManager.IncrementMedalStanding(Caster, 13);
        Amount = ScoreManager.AddScore(Caster, SupportScorePerRevive, 3);
        PRI = SFXPRIMP(Caster.PlayerReplicationInfo);
        if (PRI != None && Amount >= 1.0)
        {
            PRI.ClientShowSupportScoreTag(int(Amount));
        }
    }
    BroadcastTransmitterEffect(Revived, TRUE);
}
// runs on host only
public final function BroadcastTransmitterEffect(SFXPawn_PlayerMP Target, bool bRevived)
{
    local SFXPlayerControllerMP PC;
    local Name EventName;

    if (Target == None || OwnerPawn.PlayerReplicationInfo == None || Target.PlayerReplicationInfo == None)
    {
        return;
    }
    EventName = 'TransmitterHeal';
    if (bRevived)
    {
        EventName = 'TransmitterRevive';
    }
    foreach OwnerPawn.WorldInfo.AllControllers(Class'SFXPlayerControllerMP', PC)
    {
        PC.ClientGameEffectEvent(OwnerPawn, Class.Name, EventName, Target, Target.PlayerReplicationInfo);
    }
}
// MILAN CHANGE - 12/20/2026 - Mgamerz
// Custom Event RPC - Payload1 = teammate Pawn, Payload2 = teammate PRI
// Used to replicate how the beam should work on clients
public simulated function bool OnCustomEvent(Name EventName, optional Object Payload1, optional Object Payload2)
{
    if (EventName == 'TransmitterRevive')
    {
        ShowReviveTicker(PlayerReplicationInfo(Payload2));
        ShowTransmitterBeam(Pawn(Payload1));
        return TRUE;
    }
    if (EventName == 'TransmitterHeal')
    {
        ShowTransmitterBeam(Pawn(Payload1));
        return TRUE;
    }
    return Super.OnCustomEvent(EventName, Payload1, Payload2);
}
public final simulated function ShowReviveTicker(PlayerReplicationInfo RevivedPRI)
{
    local SFXGRI GRI;

    if (OwnerPawn == None || OwnerPawn.PlayerReplicationInfo == None || RevivedPRI == None)
    {
        return;
    }
    GRI = SFXGRI(OwnerPawn.WorldInfo.GRI);
    if (GRI == None)
    {
        return;
    }
    ClearCustomTokens();
    SetCustomToken(0, OwnerPawn.PlayerReplicationInfo.PlayerName);
    SetCustomToken(1, RevivedPRI.PlayerName);
    GRI.GetEventTicker().AddTickerEntry(GetTokenisedString(Class'SFXPawn_PlayerMP'.default.srPlayerRevived));
}
// Turns on the beam from the user to nearby teammates
public final simulated function ShowTransmitterBeam(Pawn Target)
{
    local MilanTransmitterBeam Beam;
    local RvrClientEffectInterface Crust;
    local RvrClientEffectInterface.RvrClientEffectTarget CETarget;

    if (OwnerPawn == None || OwnerPawn.Mesh == None || Target == None || Target.Mesh == None)
    {
        return;
    }
    Crust = Class'SFXPowerCustomActionMP_Consumable_Revive'.default.CE_CasterCrustTemplate;
    if (Crust != None)
    {
        CETarget.SpawnValue.X = 1.0;
        CETarget.Instigator = Target;
        Class'RvrClientEffectManager'.static.GetClientEffectManager().PlayOnTarget(Crust, CETarget);
    }
    if (BeamTemplate == None || OwnerPawn.WorldInfo.MyEmitterPool == None)
    {
        return;
    }
    Beam.PSC = OwnerPawn.WorldInfo.MyEmitterPool.SpawnEmitterMeshAttachment(BeamTemplate, OwnerPawn.Mesh, BeamAttachBoneName);
    if (Beam.PSC == None)
    {
        return;
    }
    Beam.PSC.SetDepthPriorityGroup(OwnerPawn.Mesh.DepthPriorityGroup);
    Beam.Target = Target;
    Beam.TargetLocation = Target.Mesh.GetBoneLocation(BeamAttachBoneName);
    Beam.EndTime = OwnerPawn.WorldInfo.TimeSeconds + BeamDuration;
    Beam.PSC.SetVectorParameter('Impact', Beam.TargetLocation);
    ActiveBeams.AddItem(Beam);
    OwnerPawn.SetTimer(0.02, TRUE, 'UpdateTransmitterBeams', Self);
}
public simulated function UpdateTransmitterBeams()
{
    local int idx;
    local float Now;

    if (OwnerPawn == None)
    {
        // Caster just left! We must clean it up
        ActiveBeams.Length = 0;
        return;
    }
    Now = OwnerPawn.WorldInfo.TimeSeconds;
    for (idx = ActiveBeams.Length - 1; idx >= 0; idx--)
    {
        if (ActiveBeams[idx].PSC == None || Now >= ActiveBeams[idx].EndTime)
        {
            if (ActiveBeams[idx].PSC != None)
            {
                ActiveBeams[idx].PSC.DeactivateSystem();
            }
            ActiveBeams.Remove(idx, 1);
            continue;
        }
        if (ActiveBeams[idx].Target != None && ActiveBeams[idx].Target.Mesh != None)
        {
            ActiveBeams[idx].TargetLocation = ActiveBeams[idx].Target.Mesh.GetBoneLocation(BeamAttachBoneName);
        }
        ActiveBeams[idx].PSC.SetVectorParameter('Impact', ActiveBeams[idx].TargetLocation);
    }
    if (ActiveBeams.Length == 0)
    {
        OwnerPawn.ClearTimer('UpdateTransmitterBeams', Self);
    }
}
// END MILAN CHANGE

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    Range = (1000.0, 1500.0, 2000.0, 2500.0, 3000.0)
    // MILAN CHANGE - 12/19/2026 - Mgamerz
    SupportScorePerRevive = 600.0 // 1200 on platinum
    HealAmount = 500.0 // Not a ton, but not nothing.
    // Pink copy of the Geth turret heal beam, added by MedigelTransmitterFX
    BeamTemplate = ParticleSystem'BioVFX_DLC_MP1_Geth.Particles.ShieldGen_Medigel_Beam'
    BeamAttachBoneName = 'Chest'
    BeamDuration = 1.0
    // END MILAN CHANGE
}
