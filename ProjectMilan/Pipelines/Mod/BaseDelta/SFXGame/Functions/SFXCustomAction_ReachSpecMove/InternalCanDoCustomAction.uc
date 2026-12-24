protected function bool InternalCanDoCustomAction(BioPawn SyncPawn, bool bForced)
{
    // MILAN CHANGE - 12/19/2026 - Mgamerz
    local SFXCustomReachSpec CustomReachSpec;
    // END MILAN CHANGE
    
    if (MovementPath != None)
    {
        return TRUE;
    }
    else if (m_oPawn.Controller != None && m_oPawn.Controller.CurrentPath != None)
    {
        // MILAN CHANGE - 12/19/2026 - Mgamerz
        // Check if another pawn is already on this path. If it is, we could get stuck trying to use it
        CustomReachSpec = SFXCustomReachSpec(m_oPawn.Controller.CurrentPath);
        if (CustomReachSpec != None && CustomReachSpec.BlockingPawn != None && CustomReachSpec.BlockingPawn != m_oPawn && !CustomReachSpec.BlockingPawn.bDeleteMe && !CustomReachSpec.BlockingPawn.IsDead())
        {
            return FALSE;
        }
        // END MILAN CHANGE
        MovementPath = m_oPawn.Controller.CurrentPath;
        return TRUE;
    }
    return FALSE;
}