// MILAN CHANGE - 12/05/2026 - Mgamerz
// Track the held ragdoll count
public function HackFreeze()
{
    // MILAN CHANGE - 12/05/2026 - Mgamerz
    if (!bHeldInRagdoll)
    {
        m_oPawn.IncrementRagdollCount();
        bHeldInRagdoll = TRUE;
    }
    // END MILAN CHANGE
    m_oPawn.InitRagdoll();
    m_oPawn.WeldPhysicsAssetInstance();
    m_oPawn.bIsFrozen = TRUE;
    bWelded = TRUE;
}
