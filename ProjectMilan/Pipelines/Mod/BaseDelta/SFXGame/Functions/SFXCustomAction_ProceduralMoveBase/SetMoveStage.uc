public function SetMoveStage(EMoveStage NextStage)
{
    // MILAN CHANGE - 12/19/2026 - Mgamerz
    // Now aligned, stop the timeout
    if (MoveStage == EMoveStage.EMS_Sync && NextStage != EMoveStage.EMS_Sync && m_oPawn != None)
    {
        m_oPawn.ClearTimer('DestTimeout', Self);
    }
    // END MILAN CHANGE
    MoveStage = NextStage;
}