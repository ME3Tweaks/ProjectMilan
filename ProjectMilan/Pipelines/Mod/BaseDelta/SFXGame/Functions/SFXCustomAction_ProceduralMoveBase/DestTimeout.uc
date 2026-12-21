public function DestTimeout()
{
    // MILAN CHANGE - 12/19/2026 - Mgamerz
    // Couldn't reach the start point, e.g. another pawn's reach spec blocker is on it
    if (MoveStage == EMoveStage.EMS_Sync)
    {
        if (m_oAI != None && m_oPawn.Role == ENetRole.ROLE_Authority)
        {
            ResetReachPreciseDestination();
            ResetFacePreciseRotation();
            EndThisCustomAction();
        }
        return;
    }
    // END MILAN CHANGE
    if (MoveStage == EMoveStage.EMS_Loop)
    {
        PlayEndAnimation();
    }
}