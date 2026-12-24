// MILAN CHANGE - 12/05/2026 - Mgamerz
// Dumps pawn movement info to debug log - used for figuring out why some pawns run in the MPLobby world
public exec function DumpPawns()
{
    local Pawn P;
    local float Speed;
    local int Moving;
    local int Total;
    
    LogInternal("Pawns: dump begin map=" $ Outer.WorldInfo.GetMapName(TRUE) @ "netmode=" $ int(Outer.WorldInfo.NetMode) @ "time=" $ Outer.WorldInfo.TimeSeconds, );
    LogInternal("Pawns: local PC=" $ Outer.Name @ "state=" $ Outer.GetStateName() @ "pawn=" $ Outer.Pawn @ "viewtarget=" $ Outer.ViewTarget @ "run=" $ Outer.bRun, );
    if (Outer.PlayerInput != None)
    {
        LogInternal("Pawns: input forward=" $ Outer.PlayerInput.aForward @ "strafe=" $ Outer.PlayerInput.aStrafe @ "joyup=" $ Outer.PlayerInput.RawJoyUp @ "joyright=" $ Outer.PlayerInput.RawJoyRight, );
    }
    foreach Outer.WorldInfo.AllPawns(Class'Pawn', P)
    {
        Total++;
        Speed = VSize(P.Velocity);
        if (Speed > 1.0 || VSize(P.Acceleration) > 1.0)
        {
            Moving++;
        }
        LogInternal("Pawns:" @ P.Name @ "class=" $ P.Class.Name @ "state=" $ P.GetStateName() @ "role=" $ int(P.Role) @ "physics=" $ int(P.Physics) @ "speed=" $ Speed @ "vel=" $ P.Velocity @ "accel=" $ P.Acceleration @ "loc=" $ P.Location @ "base=" $ P.Base @ "hidden=" $ P.bHidden @ "dead=" $ P.bDeleteMe, );
        if (P.Controller != None)
        {
            LogInternal("Pawns:   controller=" $ P.Controller.Name @ "state=" $ P.Controller.GetStateName() @ "pri=" $ P.PlayerReplicationInfo @ "local=" $ P.IsLocallyControlled(), );
        }
        else
        {
            LogInternal("Pawns:   controller=None pri=" $ P.PlayerReplicationInfo @ "owner=" $ P.Owner, );
        }
        if (P.Mesh != None)
        {
            LogInternal("Pawns:   mesh hidden=" $ P.Mesh.HiddenGame @ "animsPaused=" $ P.Mesh.bPauseAnims @ "animTree=" $ P.Mesh.Animations, );
        }
    }
    LogInternal("Pawns: dump end -" @ Total @ "pawns," @ Moving @ "moving", );
    Outer.ClientMessage("Pawns:" @ Total @ "total," @ Moving @ "moving");
}
// END MILAN CHANGE
