public event function bool IsCustomReachSpecBlocked(SFXCustomReachSpec ReachSpec)
{
    local Object.Vector CollisionLocation;
    local float CollisionRadius;
    local Pawn BlockingPawn;
    
    if (Pawn == None || ReachSpec == None || ReachSpec.End.Actor == None)
    {
        return TRUE;
    }
    if (ReachSpec.BlockingPawn != None && ReachSpec.BlockingPawn != Pawn)
    {
        // MILAN CHANGE - 12/19/2026 - Mgamerz
        // Mark custom action failed as the reachspec is already blocked
        if (SFXAI_Core(Self) != None)
        {
            SFXAI_Core(Self).m_bCustomActionFailed = TRUE;
        }
        // END MILAN CHANGE
        return TRUE;
    }
    CollisionLocation = ReachSpec.End.Actor.location;
    CollisionRadius = Pawn.GetCollisionRadius();
    CollisionRadius *= 1.25;
    foreach Pawn.CollidingActors(Class'Pawn', BlockingPawn, CollisionRadius, CollisionLocation, TRUE, , )
    {
        if (BlockingPawn != Pawn && BlockingPawn.IsDead() == FALSE)
        {
            return TRUE;
        }
    }
    return FALSE;
}