// MILAN CHANGE - Mgamerz - 12/08/2026
// Melee press within 0.2s of a charged shot storm stop on a kit with a special sprint melee will still execute it
public final exec function MeleePressAction()
{
    local BioPawn oPawn;
    local BioPlayerInput Input;
    local float fElapsed;

    oPawn = BioPawn(Outer.Pawn);
    Input = BioPlayerInput(Outer.PlayerInput);
    if (oPawn == None || Input == None || oPawn.bStorming)
    {
        return;
    }
    fElapsed = Outer.GetTimerCount('ResumeStormIfSprintHeld', Self);
    if (fElapsed < 0.0 || fElapsed > 0.200000001)
    {
        // If we're not in the 0.2s grace window do nothing
        return;
    }
    // Forward still held
    if (Input.MoveStickMag <= 0.800000012 || Input.RawJoyUp <= 0.707000017)
    {
        return;
    }
    // Special sprint melee only
    if (oPawn.CustomActionClasses[73] == oPawn.CustomActionClasses[58])
    {
        // Don't have special sprint melee
        return;
    }
    // Hack - setting timer that we check in a follow up call in the input chain lets this work
    SetTimer(0.349999994, FALSE, 'StormMeleeGrace');
}

// Here because it needs something to call for the timer to actually start. It doesn't do anything, but acts as a variable essentially on the native class
public final function StormMeleeGrace()
{
}
