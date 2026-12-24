// MILAN CHANGE - 11/30/2026 - Mgamerz
// Once player is downed immediately skip to the lose animation so you don't keep fighting off while downed
public function PlayDownedVictimExit()
{
    m_oPawn.ClearTimer('BodyStanceAnimEndNotification', Self);
    SyncPartner.ClearTimer('StartVictimAnim', Self);
    SyncPartner.CustomActionMessageEvent('CloseAPSWindow', m_oPawn);
    RemoveDamageOverTimeEffect();
    m_oPawn.SetBodyStanceAnimEndNotification(BS_InstigatorStart, FALSE);
    m_oPawn.StopBodyStance(BS_InstigatorStart, 0.200000003);
    m_oPawn.StopBodyStance(BS_InstigatorLoop, 0.200000003);
    m_oPawn.PlayBodyStance(BS_InstigatorEnd, InstigatorPlayRate, 0.200000003, InstigatorBlendOutTime);
    m_oPawn.SetBodyStanceAnimEndNotification(BS_InstigatorEnd, TRUE);
    SyncPartner.StopBodyStance(BS_VictimStart, 0.200000003);
    SyncPartner.StopBodyStance(BS_VictimLoop, 0.200000003);
    SyncPartner.PlayBodyStance(BS_VictimEnd, VictimPlayRate, 0.200000003, VictimBlendOutTime);
    SyncPartner.SetBodyStanceRootBoneAxisOption(BS_VictimEnd, 2, 2, 2);
    LoopState = ECustomActionLoopState.LoopState_End;
}
