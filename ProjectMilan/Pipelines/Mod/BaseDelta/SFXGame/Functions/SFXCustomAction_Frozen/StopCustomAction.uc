// MILAN CHANGE - 12/05/2026 - Mgamerz
// Copy SFXCustomAction_Ragdoll behavior
public function StopCustomAction()
{
    Super.StopCustomAction();
    if (bWelded)
    {
        UnWeldPhysicsAssetInstance();
    }
    m_oPawn.bIsFrozen = FALSE;
    // MILAN CHANGE - 12/05/2026 - Mgamerz
    if (m_oPawn != None)
    {
        m_oPawn.ClearTimer('HackFreeze', Self);
        m_oPawn.ClearTimer('StartRagdollPhase', Self);
        m_oPawn.ClearTimer('CheckBeginRecovery', Self);
        m_oPawn.ClearTimer('CheckEndRecovery', Self);
        if (bHeldInRagdoll)
        {
            bHeldInRagdoll = FALSE;
            m_oPawn.DecrementRagdollCount();
            if (m_oPawn.Role != ENetRole.ROLE_Authority)
            {
                while (m_oPawn.m_nRemainInRagdoll > 0)
                {
                    m_oPawn.DecrementRagdollCount();
                }
            }
        }
    }
    // END MILAN CHANGE
}
