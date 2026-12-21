public function StartCustomAction()
{
    if (bAlignPawnBeforeMove == TRUE && !bForceLocalSimulation)
    {
        bDelayReplication = TRUE;
    }
    else
    {
        bDelayReplication = FALSE;
    }
    Super.StartCustomAction();
    bPlayedEndAnim = FALSE;
    if (bAlignPawnBeforeMove && (m_oPawn.Role > ENetRole.ROLE_SimulatedProxy || bForceLocalSimulation))
    {
        SetMoveStage(0);
        // MILAN CHANGE - 12/19/2026 - Mgamerz
        // Fix alignment never timing out
        m_oPawn.SetTimer(5.0, FALSE, 'DestTimeout', Self);
        // END MILAN CHANGE
        PreAlignPawnLocation();
    }
    else
    {
        PlayStartAnimation();
    }
}