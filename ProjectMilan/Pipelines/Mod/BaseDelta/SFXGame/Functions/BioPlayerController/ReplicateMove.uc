// MILAN CHANGE - Mgamerz - 12/15/2026
// Cap the move RPC rate near 60 Hz so high frame rate clients don't flood the host
public function ReplicateMove(float DeltaTime, Vector newAccel, EDoubleClickDir DoubleClickMove, Rotator DeltaRot)
{
    local SavedMove NewMove;
    local SavedMove LastMove;
    local SavedMoveReplicationInfo RepMoves;
    // MILAN CHANGE - Mgamerz - 12/15/2026
    local int RepDelayFrames;
    // END MILAN CHANGE

    if (!bUsePackedMoves)
    {
        Super.ReplicateMove(DeltaTime, newAccel, DoubleClickMove, DeltaRot);
        return;
    }
    if (Player == None)
    {
        return;
    }
    // MILAN CHANGE - Mgamerz - 12/15/2026
    RepDelayFrames = MOVEREP_DELAY_FRAME;
    if (DeltaTime > 0.0)
    {
        RepDelayFrames = Clamp(int(1.0 / (DeltaTime * 60.0) + 0.5) - 1, MOVEREP_DELAY_FRAME, Max(MOVEREP_DELAY_FRAME, 3));
    }
    // END MILAN CHANGE
    MaxResponseTime = default.MaxResponseTime * WorldInfo.TimeDilation;
    DeltaTime = (Pawn != None ? Pawn.CustomTimeDilation : CustomTimeDilation) * FMin(DeltaTime, MaxResponseTime);
    NewMove = GetFreeMove();
    if (NewMove == None)
    {
        return;
    }
    NewMove.SetMoveFor(Self, DeltaTime, newAccel, DoubleClickMove);
    ProcessMove(NewMove.Delta, NewMove.Acceleration, NewMove.DoubleClickMove, DeltaRot);
    if (Pawn != None)
    {
        Pawn.AutonomousPhysics(NewMove.Delta);
    }
    else
    {
        AutonomousPhysics(NewMove.Delta);
    }
    NewMove.PostUpdate(Self);
    if (SavedMoves == None)
    {
        SavedMoves = NewMove;
    }
    else
    {
        LastMove = SavedMoves;
        while (LastMove.NextMove != None)
        {
            LastMove = LastMove.NextMove;
        }
        LastMove.NextMove = NewMove;
    }
    ClientUpdateTime = WorldInfo.TimeSeconds;
    // MILAN CHANGE - Mgamerz - 12/15/2026
    if (SavedMoves != None && NumberOfFrameSinceLastMoveRep >= RepDelayFrames)
    // END MILAN CHANGE
    {
        RepMoves.PC = Self;
        RepMoves.ReplicatedMoves = SFXSavedMove(SavedMoves);
        if (int(PendingAdjustment.bWarning) != 0)
        {
            if (ComputeClientLocationError(PendingAdjustment.NewLoc, Pawn != None ? Pawn.location : location) > BIO_WARNING_MAX_POSITION_ERROR_SQUARED)
            {
                RepMoves.bForceNewLocation = TRUE;
                RepMoves.ForcedLocation = Pawn != None ? Pawn.location : location;
            }
            PendingAdjustment.bWarning = 0;
        }
        BioServerMove(RepMoves, Pawn == None ? location : Pawn.location);
        NumberOfFrameSinceLastMoveRep = 0;
    }
    else
    {
        NumberOfFrameSinceLastMoveRep++;
    }
}
