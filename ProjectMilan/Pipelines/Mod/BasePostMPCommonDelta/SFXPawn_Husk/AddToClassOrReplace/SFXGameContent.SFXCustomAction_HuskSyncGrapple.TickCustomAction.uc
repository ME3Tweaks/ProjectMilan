// MILAN CHANGE - 11/30/2026 - Mgamerz
// End the losing animation early if you're downed and at the time where you're on the floor. We check if you're closing in on the end in case you skip a frame or have desync.
// This makes the losing animation look better
public event function TickCustomAction(float DeltaTime)
{
    Super.TickCustomAction(DeltaTime);
    if (SyncPartner == None || bFinishedCustomAction || !SyncPartner.IsInState('Downed', ) && !SyncPartner.IsDead())
    {
        return;
    }
    if (!bSyncPartnerAligned || !bInstigatorAligned || bTargetBrokeGrapple)
    {
        EndThisCustomAction();
        return;
    }
    if (LoopState != ECustomActionLoopState.LoopState_End)
    {
        // Target is downed, throw them to the floor
        PlayDownedVictimExit();
        return;
    }
    if (SyncPartner.BS_GetTimeLeft(BS_VictimEnd) <= 1.95)
    {
        // Target is downed and now laying on the floor
        EndThisCustomAction();
    }
}
