// NEW to Milan - 12/12/2026 - Mgamerz
// Controller class for Armax Arsenal Arena effects
Class ArmaxController extends Actor
    placeable;

const ARMAX_CLOCK_MAX_SECONDS = 5999;
const ARMAX_SCORE_MAX_DISPLAY = 9999;
// 200K translates to 9999 on the scoreboard in the level
const ARMAX_SCORE_MAX_POINTS = 200000;

// Adjust these as necessary to make the killstreaks not too often
const ARMAX_KILLSTREAK_START = 3;
const ARMAX_KILLSTREAK_MAX = 8;
const ARMAX_KILLSTREAK_WINDOW = 4.0;

const ARMAX_SPAWN_FX_MAX_AGE = 1.0;
// Collision radius that uses the big spawn effect
const ARMAX_BIG_ENEMY_RADIUS = 50.0;

// Arena enemy spawn and despawn effects
var RvrClientEffectInterface SpawnEffect;
var RvrClientEffectInterface SpawnBigEffect;
var RvrClientEffectInterface DeathEffect;

// Array of enemies used for spawn/despawn effects
var transient array<SFXPawn> SeenEnemies;
var transient array<SFXPawn> DeadEnemies;

// Level components looked up at runtime
// Tagged by the map build
var transient array<Emitter> ClockEmitters;
var transient array<Emitter> ScoreBoardEmitters;
var transient array<Emitter> FireworksEmitters;
var transient array<Emitter> KillStreakCounters;
var transient array<InterpActor> KillStreakSigns;
var transient array<InterpActor> KillStreakMaxSigns;
var transient bool bFireworksStarted;
// Killstreak system
var transient array<SFXPawn> CountedDeaths;
var transient int KillStreakCount;
var transient float LastKillTime;
var transient bool bKillStreakShown;
public event simulated function PostBeginPlay()
{
    Super.PostBeginPlay();
    UpdateDisplays();
    SetTimer(1.0, TRUE, 'UpdateDisplays', );
    SetTimer(0.25, TRUE, 'CheckKills', );
}
public event simulated function Tick(float DeltaTime)
{
    Super.Tick(DeltaTime);
    UpdateEnemyEffects();
}
public final simulated function UpdateEnemyEffects()
{
    local SFXPawn EnemyPawn;
    local int Index;

    for (Index = SeenEnemies.Length - 1; Index >= 0; Index--)
    {
        if (SeenEnemies[Index] == None || SeenEnemies[Index].bDeleteMe)
        {
            SeenEnemies.Remove(Index, 1);
        }
    }
    for (Index = DeadEnemies.Length - 1; Index >= 0; Index--)
    {
        if (DeadEnemies[Index] == None || DeadEnemies[Index].bDeleteMe)
        {
            DeadEnemies.Remove(Index, 1);
        }
    }
    foreach WorldInfo.AllPawns(Class'SFXPawn', EnemyPawn)
    {
        if (int(EnemyPawn.GetTeamNum()) == 0)
        {
            continue;
        }
        if (SeenEnemies.Find(EnemyPawn) == -1)
        {
            SeenEnemies.AddItem(EnemyPawn);
            // Already dead when first seen, leave the corpse alone
            if (EnemyPawn.bPlayedDeath)
            {
                DeadEnemies.AddItem(EnemyPawn);
                continue;
            }
            if (WorldInfo.TimeSeconds - EnemyPawn.CreationTime < ARMAX_SPAWN_FX_MAX_AGE)
            {
                PlayEnemyEffect(EnemyPawn, IsBigEnemy(EnemyPawn) ? SpawnBigEffect : SpawnEffect);
            }
        }
        // Death effects are picked before PlayDying
        if (EnemyPawn.bPlayedDeath && DeadEnemies.Find(EnemyPawn) == -1)
        {
            DeadEnemies.AddItem(EnemyPawn);
            if (CanPlayArenaDeath(EnemyPawn))
            {
                PlayEnemyEffect(EnemyPawn, DeathEffect);
            }
        }
    }
}
public final simulated function bool IsBigEnemy(SFXPawn EnemyPawn)
{
    return EnemyPawn.CylinderComponent != None && EnemyPawn.CylinderComponent.CollisionRadius > ARMAX_BIG_ENEMY_RADIUS;
}
// Tests if arena death effect can play (so it doesn't override something else like fire burning them to a crisp)
public final simulated function bool CanPlayArenaDeath(SFXPawn EnemyPawn)
{
    local Class<SFXDamageType> DamageType;
    local SFXModule_GameEffectManager GEM;
    local SFXGameEffect Effect;

    if (EnemyPawn.bCorpseDestroyed || EnemyPawn.bHidden || !EnemyPawn.CanPlayDeathEffect())
    {
        return FALSE;
    }
    DamageType = Class<SFXDamageType>(EnemyPawn.HitDamageType);
    if (DamageType != None && DamageType.default.CE_DeathEffect != None && DamageType.static.CanPlayDeathEffect(EnemyPawn))
    {
        return FALSE;
    }
    GEM = EnemyPawn.GetModule(Class'SFXModule_GameEffectManager');
    if (GEM != None)
    {
        foreach GEM.GameEffects(Effect, )
        {
            if (SFXGameEffect_DeathEffect(Effect) != None)
            {
                return FALSE;
            }
        }
    }
    return TRUE;
}
// Play the given effect on the target pawn
public final simulated function PlayEnemyEffect(SFXPawn EnemyPawn, RvrClientEffectInterface Effect)
{
    local RvrClientEffectTarget TargetInfo;

    if (Effect == None)
    {
        return;
    }
    TargetInfo.Instigator = EnemyPawn;
    Class'RvrClientEffectManager'.static.GetClientEffectManager().PlayOnTarget(Effect, TargetInfo);
}
// Check the amount of kills currently done to see if we have a killstreak (or need to end the current one)
public final simulated function CheckKills()
{
    local SFXPawn DeadPawn;
    local int NewKills;
    local int Index;

    for (Index = CountedDeaths.Length - 1; Index >= 0; Index--)
    {
        if (CountedDeaths[Index] == None || CountedDeaths[Index].bDeleteMe)
        {
            CountedDeaths.Remove(Index, 1);
        }
    }
    foreach WorldInfo.AllPawns(Class'SFXPawn', DeadPawn)
    {
        if (IsTickerKill(DeadPawn) && CountedDeaths.Find(DeadPawn) == -1)
        {
            CountedDeaths.AddItem(DeadPawn);
            NewKills++;
        }
    }
    if (NewKills > 0)
    {
        KillStreakCount = Min(KillStreakCount + NewKills, ARMAX_KILLSTREAK_MAX);
        LastKillTime = WorldInfo.TimeSeconds;
        UpdateKillStreak();
    }
    else if (KillStreakCount > 0 && WorldInfo.TimeSeconds - LastKillTime > ARMAX_KILLSTREAK_WINDOW)
    {
        EndKillStreak();
    }
}
// Checks if the currently dead pawn would have shown up in the kill feed
public final simulated function bool IsTickerKill(SFXPawn DeadPawn)
{
    if (DeadPawn == None || int(DeadPawn.GetTeamNum()) == 0)
    {
        return FALSE;
    }
    if (DeadPawn.ReplicatedDeathInfo.KillerPawn == None || DeadPawn.ReplicatedDeathInfo.LastDamageSource == 0)
    {
        return FALSE;
    }
    return SFXPRI(DeadPawn.ReplicatedDeathInfo.KillerPawn.PlayerReplicationInfo) != None;
}
// Updates the current killstreak effects
public final simulated function UpdateKillStreak()
{
    local int Index;

    if (KillStreakCount < ARMAX_KILLSTREAK_START)
    {
        return;
    }
    if (KillStreakCounters.Length == 0)
    {
        FindDisplayEmitters();
    }
    if (!bKillStreakShown)
    {
        // Turning on
        bKillStreakShown = TRUE;
        SetActorsHidden(KillStreakSigns, FALSE);
        for (Index = 0; Index < KillStreakCounters.Length; Index++)
        {
            if (KillStreakCounters[Index] != None && KillStreakCounters[Index].ParticleSystemComponent != None)
            {
                KillStreakCounters[Index].ParticleSystemComponent.ActivateSystem(FALSE);
            }
        }
    }
    for (Index = 0; Index < KillStreakCounters.Length; Index++)
    {
        if (KillStreakCounters[Index] != None && KillStreakCounters[Index].ParticleSystemComponent != None)
        {
            KillStreakCounters[Index].ParticleSystemComponent.SetFloatParameter('D1', float(KillStreakCount));
        }
    }
    if (KillStreakCount >= ARMAX_KILLSTREAK_MAX)
    {
        SetActorsHidden(KillStreakMaxSigns, FALSE);
    }
}
// Hides kill streak effects
public final simulated function EndKillStreak()
{
    local int Index;

    KillStreakCount = 0;
    if (!bKillStreakShown)
    {
        return;
    }
    bKillStreakShown = FALSE;
    SetActorsHidden(KillStreakSigns, TRUE);
    SetActorsHidden(KillStreakMaxSigns, TRUE);
    for (Index = 0; Index < KillStreakCounters.Length; Index++)
    {
        if (KillStreakCounters[Index] != None && KillStreakCounters[Index].ParticleSystemComponent != None)
        {
            KillStreakCounters[Index].ParticleSystemComponent.DeactivateSystem();
        }
    }
}
public final simulated function SetActorsHidden(array<InterpActor> Actors, bool bNewHidden)
{
    local int Index;

    for (Index = 0; Index < Actors.Length; Index++)
    {
        if (Actors[Index] != None)
        {
            Actors[Index].SetHidden(bNewHidden);
        }
    }
}
public final simulated function UpdateDisplays()
{
    local SFXGRIMP GRI;

    GRI = SFXGRIMP(WorldInfo.GRI);
    if (GRI == None)
    {
        return;
    }
    if (ClockEmitters.Length == 0 || ScoreBoardEmitters.Length == 0)
    {
        FindDisplayEmitters();
    }
    // Clock freezes at game over
    if (!GRI.IsGameOver())
    {
        UpdateClock(Clamp(GRI.ElapsedTime, 0, ARMAX_CLOCK_MAX_SECONDS));
    }
    UpdateScoreBoard(GetLocalScoreDisplay());
    if (!bFireworksStarted && GRI.GameStatus == EGameStatus.GS_MatchOver_Win)
    {
        StartFireworks();
    }
}
// VICTORY!
public final simulated function StartFireworks()
{
    local int Index;

    bFireworksStarted = TRUE;
    for (Index = 0; Index < FireworksEmitters.Length; Index++)
    {
        if (FireworksEmitters[Index] != None && FireworksEmitters[Index].ParticleSystemComponent != None)
        {
            FireworksEmitters[Index].ParticleSystemComponent.ActivateSystem(FALSE);
        }
    }
}
// Dynamically finds emitters that are tagged during EC build. This makes it so we don't have to hardcode
// everything which is really annoying.
public final simulated function FindDisplayEmitters()
{
    local Emitter DisplayEmitter;
    local InterpActor SignActor;

    KillStreakCounters.Length = 0;
    KillStreakSigns.Length = 0;
    KillStreakMaxSigns.Length = 0;
    ClockEmitters.Length = 0;
    ScoreBoardEmitters.Length = 0;
    FireworksEmitters.Length = 0;
    foreach AllActors(Class'Emitter', DisplayEmitter, )
    {
        if (DisplayEmitter.Tag == 'ArmaxClock')
        {
            ClockEmitters.AddItem(DisplayEmitter);
        }
        else if (DisplayEmitter.Tag == 'ArmaxScoreBoard')
        {
            ScoreBoardEmitters.AddItem(DisplayEmitter);
        }
        else if (DisplayEmitter.Tag == 'ArmaxFireworks')
        {
            FireworksEmitters.AddItem(DisplayEmitter);
        }
        else if (DisplayEmitter.Tag == 'ArmaxKillStreakCounter')
        {
            KillStreakCounters.AddItem(DisplayEmitter);
        }
    }
    foreach AllActors(Class'InterpActor', SignActor, )
    {
        if (SignActor.Tag == 'ArmaxKillStreakSign')
        {
            KillStreakSigns.AddItem(SignActor);
        }
        else if (SignActor.Tag == 'ArmaxKillStreakMax')
        {
            KillStreakMaxSigns.AddItem(SignActor);
        }
    }
}
// Gets the value to show on the scoreboard. We only show the current player since IDK what else to show.
public final simulated function int GetLocalScoreDisplay()
{
    local PlayerController PC;
    local SFXPRI PRI;

    PC = GetALocalPlayerController();
    if (PC == None)
    {
        return 0;
    }
    PRI = SFXPRI(PC.PlayerReplicationInfo);
    if (PRI == None)
    {
        return 0;
    }
    return Clamp(int(PRI.GetTotalPoints() * float(ARMAX_SCORE_MAX_DISPLAY) / float(ARMAX_SCORE_MAX_POINTS)), 0, ARMAX_SCORE_MAX_DISPLAY);
}
// Updates the display of the clock.
public final simulated function UpdateClock(int MatchSeconds)
{
    local ParticleSystemComponent PSC;
    local int Index;
    local int Minutes;
    local int Seconds;

    Minutes = MatchSeconds / 60;
    Seconds = MatchSeconds - Minutes * 60;
    for (Index = 0; Index < ClockEmitters.Length; Index++)
    {
        if (ClockEmitters[Index] == None)
        {
            continue;
        }
        PSC = ClockEmitters[Index].ParticleSystemComponent;
        if (PSC == None)
        {
            continue;
        }
        PSC.SetFloatParameter('m1', float(Minutes / 10));
        PSC.SetFloatParameter('m2', float(Minutes - Minutes / 10 * 10));
        PSC.SetFloatParameter('s1', float(Seconds / 10));
        PSC.SetFloatParameter('s2', float(Seconds - Seconds / 10 * 10));
    }
}
// Updates the display of the scoreboard
public final simulated function UpdateScoreBoard(int Value)
{
    local ParticleSystemComponent PSC;
    local int Index;

    for (Index = 0; Index < ScoreBoardEmitters.Length; Index++)
    {
        if (ScoreBoardEmitters[Index] == None)
        {
            continue;
        }
        PSC = ScoreBoardEmitters[Index].ParticleSystemComponent;
        if (PSC == None)
        {
            continue;
        }
        // D4 is the leftmost digit
        PSC.SetFloatParameter('D4', float(Value / 1000));
        PSC.SetFloatParameter('D3', float(Value / 100 - Value / 1000 * 10));
        PSC.SetFloatParameter('D2', float(Value / 10 - Value / 100 * 10));
        PSC.SetFloatParameter('D1', float(Value - Value / 10 * 10));
    }
}

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    SpawnEffect = RvrClientEffect'BioVFX_Exp3_CitSim.VCFX.Spawn_Enemy_VCFX'
    SpawnBigEffect = RvrClientEffect'BioVFX_Exp3_CitSim.VCFX.Spawn_Enemy_Big_VCFX'
    DeathEffect = RvrClientEffect'BioVFX_Exp3_CitSim.VCFX.Destroy_Enemy_VCFX'
    bHidden = TRUE
    bNoDelete = TRUE
    RemoteRole = ENetRole.ROLE_None
}
