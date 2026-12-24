// MILAN CHANGE - 12/04/2026 - Mgamerz
// Sleeping frozen ragdolls can keep velocity above the recovery threshold
// Use our fix from Ragdoll
public function CheckBeginRecovery()
{
    local bool bSleepingRagdoll;
    local RB_BodyInstance RootBody;

    // MILAN CHANGE - 12/04/2026 - Mgamerz
    // Copied from SFXCustomAction_Ragdoll's fix
    if (m_oPawn.Role == ENetRole.ROLE_Authority && !m_oPawn.bIsAPlayer && m_oPawn.Physics == EPhysics.PHYS_RigidBody && m_oPawn.Mesh != None && m_oPawn.Mesh.PhysicsAssetInstance != None)
    {
        RootBody = m_oPawn.Mesh.GetRootBodyInstance();
        if (RootBody != None && RootBody.IsValidBodyInstance())
        {
            bSleepingRagdoll = !RootBody.IsFixed() && !m_oPawn.Mesh.RigidBodyIsAwake();
        }
    }
    if (m_oPawn.IsInState('Downed') || m_oPawn.IsDead() || m_oPawn.bIsInRagdollRecovery || m_oPawn.Role > ENetRole.ROLE_SimulatedProxy && (VSize(m_oPawn.Velocity) < m_oPawn.m_fPhysicsRecoverSpeedThreshold || bSleepingRagdoll))
    // END MILAN CHANGE
    {
        m_oPawn.ClearTimer('CheckBeginRecovery', Self);
        // MILAN CHANGE - 12/05/2026 - Mgamerz
        if (bHeldInRagdoll)
        {
            bHeldInRagdoll = FALSE;
            m_oPawn.DecrementRagdollCount();
        }
        // END MILAN CHANGE
        if (m_oPawn.Role != ENetRole.ROLE_Authority)
        {
            while (m_oPawn.m_nRemainInRagdoll > 0)
            {
                m_oPawn.DecrementRagdollCount();
            }
        }
        m_oPawn.SetTimer(0.100000001, TRUE, 'CheckEndRecovery', Self);
    }
}
