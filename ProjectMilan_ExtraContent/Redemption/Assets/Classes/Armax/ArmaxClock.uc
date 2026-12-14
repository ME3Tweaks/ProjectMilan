// NEW to Milan - 12/14/2026 - Mgamerz
// Shows the match time on the Armax arena skybox clocks, used by the shared armax level
Class ArmaxClock extends Actor
    placeable;

const ARMAX_CLOCK_MAX_SECONDS = 5999;

// Tagged by the map build
var transient array<Emitter> ClockEmitters;

public event simulated function PostBeginPlay()
{
    Super.PostBeginPlay();
    UpdateClock();
    SetTimer(1.0, TRUE, 'UpdateClock', );
}
public final simulated function UpdateClock()
{
    local SFXGRIMP GRI;
    
    GRI = SFXGRIMP(WorldInfo.GRI);
    if (GRI == None)
    {
        return;
    }
    if (GRI.IsGameOver())
    {
        ClearTimer('UpdateClock');
        return;
    }
    // Same start as the end screen match time
    UpdateDisplay(Clamp(GRI.ElapsedTime, 0, ARMAX_CLOCK_MAX_SECONDS));
}
public final simulated function FindClockEmitters()
{
    local Emitter ClockEmitter;
    
    foreach AllActors(Class'Emitter', ClockEmitter, )
    {
        if (ClockEmitter.Tag == 'ArmaxClock')
        {
            ClockEmitters.AddItem(ClockEmitter);
        }
    }
}
public final simulated function UpdateDisplay(int MatchSeconds)
{
    local ParticleSystemComponent PSC;
    local int Index;
    local int Minutes;
    local int Seconds;
    
    // Layouts may stream in late so we must find them
    if (ClockEmitters.Length == 0)
    {
        FindClockEmitters();
    }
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

//class default properties can be edited in the Properties tab for the class's Default__ object.
defaultproperties
{
    bHidden = TRUE
    bNoDelete = TRUE
    RemoteRole = ENetRole.ROLE_None
}